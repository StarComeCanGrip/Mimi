# 本地 AI 对局搜索架构

本文介绍 Mimi 实时推荐使用的「本地 CUDA 推理」搜索器，重点是最多八个自然回合的双方对弈搜索。它不是灿灿号窗口里的 ZeroTrial 神经网络搜索，也不是 CNN。本文只描述当前代码中的实现，不代表 AI 每次都能搜满八回合或保证必胜。

## 先说清楚它是什么

- 搜索目标是赢下整局。搜索允许我方宠物阵亡，只要该分支最终获胜或整体收益更高。
- 每次推荐都从当前微端对局快照重新开始搜索。使用双方全队宠物、技能、PP、血量、强化、防控、控制、天气和已知面板等信息。
- 搜索采用有限深度的对抗 minimax。首层遍历双方合法动作组合，再逐层加深，最大目标深度是 8 个自然回合。
- 「八回合」是深度上限，不代表实际每次都能搜满。决策默认有约 15 秒时间预算，并根据分支增长预测提前结束加深。
- CUDA 批量计算评分矩阵与替补覆盖表。完整技能结算仍由 CPU 上的同一套 BattleSimulation 执行。它是 CPU 状态搜索加 CUDA 批量评分，并非把完整战斗模拟器和所有状态树放进 GPU。

## 运行路径

1. AdviceBoard 收集当前对局资料。
2. LocalBattleInput.Decide 检查快照回合、开战时间和双方当前宠物，避免对过期状态推理。
3. 把快照复制为 BattleSimulation。PP 缺失时只在模拟副本中估算，不改写实时对局状态。
4. BattleSimulation.PrepareOutlook 计算当前双方宠物的对位、技能资源价格和替补覆盖。
5. TwoPlyBattleSearch 穷举双方首层合法动作，展开第二自然回合动作表。
6. CUDA 可并行计算第二回合矩阵的 maximin 值，也可批量计算替补暴露成本。
7. BattleSearch 从第 3 层迭代加深，直到目标深度 8 或者预算不足以完整计算下一层。
8. 最终动作由 AdviceActionGate 按当前操作栏再次复核，合法后才交给推荐执行流程。
9. NVIDIA 驱动或 NVRTC 不可用时，CPU 使用相同模拟器和搜索逻辑回退。

## 关键代码位置

| 部件 | 文件 | 职责 |
| --- | --- | --- |
| 当前快照与入口检查 | Advice/AdviceBoard.cs、Advice/AdviceSession.cs | 收集回合数据并确认输入仍然有效 |
| 实时决策入口 | Simulation/LocalBattleInput.cs | 补全模拟副本、启动 CUDA 搜索、校验结果和 CPU 回退 |
| 首两回合搜索 | Simulation/Search/TwoPlyBattleSearch.cs | 遍历双方动作组合，生成小型回应矩阵 |
| 深度搜索 | Simulation/Search/BattleSearch.cs | 迭代加深、minimax、alpha-beta 和时间预算 |
| 结算与估分 | Simulation/BattleSimulation*.cs | 执行技能机制、状态变化、伤害和局面评分 |
| CUDA 主机接口 | Simulation/Search/CudaSearch.cs | 初始化设备和 NVRTC，打包输入并取回计算结果 |
| CUDA 内核 | Simulation/Search/PoisonTreeSearch.cu | 计算动作矩阵 maximin 和替补暴露评分 |
| 深度审计 | tests/CombatRecoveryChecks/Simulation/DecisionAudit.cs | 对比深度、节点数、耗时、动作和 CPU/CUDA 结果 |

## 首层与第二回合

TwoPlyBattleSearch 先取得我方和敌方合法动作集合。每一对首层动作都复制状态并调用 BattleSimulation.Advance，随后对该首层组合的第二自然回合继续展开。

- 普通分支展开双方第二回合动作表，计算每个我方动作对每个敌方回应的评分。
- 同速分支分别模拟我方先手与敌方先手，然后按模拟规则合并结果。
- 技能触发 PP 回补时，枚举模拟器提供的回补掷签结果。
- 若首回合产生阵亡，先展开免费补位组合，再继续模拟下一次自然回合。
- 已结束或出现未定效果的分支停止继续展开，直接以当前局面计分或标记未定。
- CPU 创建并结算这些小矩阵。GPU 对每个矩阵求我方行最大值中的最大值，其中每一行先取敌方列最小值。

CUDA 内核 tree_minimax 一块处理一个矩阵，线程并行处理我方行。当前矩阵边长上限是 16。GPU 回传的数值会与 CPU 纯 minimax 结果逐项比较，差异超过容差就报错。

## 第三到第八回合

BattleSearch 以已完成的两回合结果为起点，从深度 3 开始迭代到最大深度 8。

每个搜索节点都是双方同时动作的零和选择结构。我方在合法动作中选择收益最大的动作，敌方选择令我方收益最低的回应。alpha-beta 上下界会裁掉已不可能影响最佳结果的分支。分支顺序优先检查前一层的最佳动作与当前具体对位的最佳回应，提高剪枝机会。

搜索帧按深度复用，减少 BattleSimulation 状态复制。达到较深层时允许多 CPU worker 并行，每个 worker 有自己的模拟帧和动作排序提示，公共根状态保持只读。

深度按自然回合计数。BattleSimulation.Advance 在阵亡补位时返回未推进回合，搜索深度不会减少。这样不会把免费补位当成一整回合，也能继续搜索替补上场后的下一次行动。

## 随机分支

- 同速动作将两种先手情况分别模拟，按规则计算平均值。
- PP 回补由当前技能触发的掷签掩码决定，搜索枚举可能结果并纳入不利回应。
- 每个分支从自己的模拟状态开始，不会拿实际对局未来才发生的随机结果偷看。
- 没有完整数值或规则未实现时，BattleSimulation 可以把路线标记为未定。搜索在该节点停止延伸并报告信息，不臆测未实现效果。

这里的「最坏回应」指搜索器假设对手从可行动作里选出对我方最不利的回应。它不会拟合真实玩家出招概率。

## 局面评分与资源价值

每个叶节点调用 BattleSimulation.Score。终局胜负优先级最高，赢局和输局给出大幅正负分，较早结束有小幅奖励。非终局按双方团队分值相减。

当前评分大体包含：

- 存活宠物的基础价值、当前精力、护盾和强化。
- 剩余技能 PP 的价值。每个技能 PP 的边际价值参考当前对位伤害、独特性、防控、续航、回 PP 能力和队伍是否还有替代解答。
- 真实可兑现的防控、控制剩余回合、束缚、待结算伤害和有限续航。
- 对位覆盖。若同一威胁还可以由其他队友处理，失去某一只宠物的代价相应降低。
- 防踢辅助宠物提供的团队保护贡献，与宠物本身能否战斗分别计算。
- 开局对防控回应单独统计，并按较高权重与其他回应合并，降低对手普遍开防控时我方封印动作被误判高收益的概率。
- 威胁换位、PP 消耗和行动收益都随对局重新计算，避免给所有宠物固定、相同的换宠分数。

在当前实现中，部分基础量是显式的。例如存活宠物有基础身体分，血量与护盾加分，强化项按总级数转换，技能库存由 Price 根据 matchup 计算。详细实现位于 BattleSimulation.Roster.cs 与 BattleSimulation.Outlook.cs。参数调整要在对照战报上验证，不应只按宠物名字硬编码。

## CUDA 边界

CudaSearch 通过 Windows NVIDIA Driver API 加载 nvcuda.dll，使用 NVRTC 运行时编译 PoisonTreeSearch.cu。普通 CPU 模拟不要求 CUDA。

CUDA 目前主要计算两种批次。

1. 首两回合的评分矩阵。完整状态效果由 CPU 模拟后，把小矩阵打包传入 GPU 并批量求 min-max。
2. 全队替补暴露表。CPU 生成双方存活宠物对位以及技能可用 PP 掩码的价格，GPU 批量求宠物组合变化和单个 PP 掩码变化后的覆盖成本。

第三到第八回合的完整技能状态树仍由 CPU BattleSearch 搜索，BattleSimulation 结算。8 GB 显存不表示整棵对局树会被放进 GPU。是否要增大 CUDA 批次要看实测的深度、节点数、耗时与内存，而不是显存容量本身。

## 实时状态校准

每次建议都从当前状态重建模拟副本。这会包含前一回合刚发生的死亡、补位、技能 PP、强化、天气、护盾和防控变化。它不会把上回合搜索树中的未来状态直接沿用到下一回合。

- 输入快照的回合号、对局开始标记与当前双方宠物不匹配时，推理拒绝使用过时快照。
- 我方动作必须同时满足模拟器合法性与当前操作栏的 AdviceActionGate 校验。
- 可见但未同步的 PP 会注明估算。不可见 PP 在模拟副本中按技能上限估算，并在解释中标出。
- 存在不完整效果时，额外用最小与最大变化做两回合敏感性比较，提示首选是否改变。
- CUDA 不可用时标注 CPU 回退，避免把 CPU 结果描述成 GPU 搜索。

这套系统做的是回合快照校准和规则搜索，不是在线学习。权重或机制修改需要基于同一版技能库与战报进行复测。

## 搜索预算和实际深度

- 最大目标深度为 8 个自然回合。
- 默认墙钟时间预算约 15 秒，搜索尽可能返回一个完整迭代层的结果。
- 搜索带有节点硬预算，并以最近层的分支增长率预测下一层是否能在剩余预算内完成。
- 搜索层数增加后可使用 1 到 8 个 CPU worker。
- 最终建议应查看实际 SearchDepth、SearchNodes 和 Limited 标记。配置的最大深度不能当作每次实际完成深度。
- 在关键回合若想提高质量，可以提高节点或时间预算，但需要留出请求派发与动作复核的时间。

## 复核命令

从仓库根目录 PowerShell 构建并运行通用检查：

~~~powershell
dotnet build src/ReplayVideoWorker/ReplayVideoWorker.csproj -c Debug
dotnet build src/Mimi/Mimi.csproj -c Debug -p:Optimize=true -o artifacts/BattleLabCancan
dotnet build tests/CombatRecoveryChecks/CombatRecoveryChecks.csproj -c Release '-p:MimiBuildDir=../../artifacts/BattleLabCancan' -o artifacts/ZeroCheck
dotnet artifacts/ZeroCheck/CombatRecoveryChecks.dll artifacts/BattleLabCancan --simulate --check
dotnet artifacts/ZeroCheck/CombatRecoveryChecks.dll artifacts/BattleLabCancan --advice
~~~

DecisionAudit.cs 现有命令可用于不同深度审计与 CUDA/CPU 对照。具体参数应查 Program.cs 的命令分发，不同审计分支对本地战报和 CUDA 驱动有依赖。

## 和灿灿号窗口的区别

灿灿号本地人机对弈窗口位于 tests/CombatRecoveryChecks/Simulation/Zero。微端选择「灿灿号系别版」时，与窗口共用 Simulation/Zero 中的网络和树搜索代码。另一路多回合推荐使用 BattleSearch、TwoPlyBattleSearch 和可选的 CudaSearch。两条路径共用 BattleSimulation 结算对局。

窗口的人机战报可以帮助观察问题、提炼假设和复盘，但不能把窗口模型的一次出招当成八回合 CUDA 搜索器的结果。
