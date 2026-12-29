# 离线对战模拟

在仓库根目录运行，依赖 .NET 8 SDK。无需启动微端，不调用模型，不会读写账号、录像或网络包。默认编译到 artifacts/BattleLab，只有测试工程引用模拟器。改 C# 或内嵌 Skill 后重新编译一次，只改样例时可加 -NoBuild。

```powershell
.\scripts\Simulate-Battle.ps1 -Check
.\scripts\Simulate-Battle.ps1 -NoBuild -Summary
.\scripts\Simulate-Battle.ps1 -NoBuild -Matrix -Summary
.\scripts\Simulate-Battle.ps1 -NoBuild -Plan tests/CombatRecoveryChecks/Simulation/from-record.json
.\scripts\Simulate-Battle.ps1 -NoBuild -Json | ForEach-Object { ConvertFrom-Json $_ }
```

- 默认运行 [violet.json](violet.json)，八条路线都从同一个初始局面重新开始。去掉 -Summary 看逐回合行动，-Matrix 独立枚举双方前台有已知 PP 的招式组合，同先手同速度时分别推演两种顺序。矩阵不枚举换宠，换宠用指定路线。
- [from-record.json](from-record.json) 从本机 12 月 28 日败局的第 3 步分支。Match 填脱敏成品文件的时间前缀，Step 从 1 开始，同回合可能有多个步骤。读取该步 Before 和此前已发生的行动，后续由模拟结果推进。没有这局时可改成其他本机前缀及相应配招。
- 结果中血量按原阵位，技能、PP、盾、强化和状态为前台数据。PP 的 -1 表示未知或没有对应技能。全队净损为初始总血量减去当前总血量，回血可能为负，不含护盾。不同结束回合的总量不能直接比较胜负。
- -Json 输出每个步骤一行 JSON。路线遇到非法操作、未知 PP、未实现的主动技能或 Expect 断言失败时会报错，其他路线继续。命令最终返回失败。调用方可用退出状态做回归检查。

## 写一个实验

复制样例并保留一方一到六只宠物。Mine 和 Rival 数组位置就是阵位，第一只首发。Species、Hp、Skills 必填，Skills 是技能编号列表，最多四个。空数组可以用来模拟只参与波及的后排。MaxHp 默认等于 Hp，Pp 默认按技能最大值，Speed、Panel、Talent、Excited、Shield 可覆盖面板和状态。历史模式与自定义队伍二选一。

每条 Lines 中填 Name 和 Turns。每一步用 [我方操作, 敌方操作] 表示。

| 输入 | 含义 |
|---|---|
| 正数 | 实际技能编号，例如 3650 是电荷，3651 是极矩，同先手招不混用 |
| 负数 | 按阵位换人，-5 表示换入五号。正常换宠 8 速，阵亡补位独立一步，另一侧填 0，不推进回合 |
| 我方 0 | 基于本分支当前状态重新运行本地推荐。禁锢停动时忽略该方选择 |

每条路线可单独设置 Roll，0 为低伤、1 为高伤，默认 0.5。MineWinsTie 默认 true。MissMine 和 MissRival 是要模拟未中的路线步号数组，从 1 开始。Paralyzed 指定已中麻醉的宠物在何步停动，默认保留能动分支。各宠共用 BattleAccuracy。解析未写命中条件时默认必中，必闪和模拟未中均不能挡。明确要求命中时正常判定，条件必中在结算时检查，只有附效必中时单独检查威力段。ThroughDodge 仅允许给条件未明的招式指定穿闪假设。NewShieldImmediate 控制当轮新生成的水晶盾能否在恶灵判定时提供免疫，默认采用不能及时提供的风险分支。

在路线末尾加 Expect 可固定需要守住的结果，支持 Round、MineHp、RivalHp、MinePp、RivalPp、MineLock 和 RivalLock。先用原路线验证能还原哪些指标，再只改一个选择，保存原路线用于后续回归。若模拟与实际对不上，先检查配招、观测缺失和结算顺序。

巨魔内战配装和加点见[对线测试](../对线测试.md)。专项搜索使用 TrollMirror.cs，独立推演四招同场的追击、清强和斫骨后效。下列限制针对通用路线模拟。

## 专项内战

先运行上面的 `-Check`，再用 CPU 复现指定配招和先后手。列车长样例通过 MineDraws 和 RivalDraws 固定随机分支。刀妹样例对照第三轮三种回应，第四轮分别核对暗月定删与半月拦截回防。

```powershell
.\scripts\Simulate-Battle.ps1 -NoBuild -Plan tests/CombatRecoveryChecks/Simulation/veil.json
.\scripts\Simulate-Battle.ps1 -NoBuild -Plan tests/CombatRecoveryChecks/Simulation/dis.json
.\scripts\Simulate-Battle.ps1 -NoBuild -Plan tests/CombatRecoveryChecks/Simulation/luna.json
```

专项搜索需要 Windows x64、NVIDIA 驱动、兼容 GPU 和可加载的 CUDA 12 NVRTC。每条命令独立构建，GPU 枚举指定起点和深度的四招组合，CPU 反向求解双方同时选招的收益矩阵。

```powershell
.\scripts\Simulate-Battle.ps1 -CudaMirror Veil
.\scripts\Simulate-Battle.ps1 -CudaMirror Dis
.\scripts\Simulate-Battle.ps1 -CudaMirror Luna
```

结果只比较对应面板、配招和结算假设。列车长的标记、回补与降项采用指定分支，迪斯须计吞月续段，刀妹须核对天魔自伤扣盾、血月回复和圆月回补顺序。有限回合评分不能换算成实战胜率，也未穷尽任意装备、随机序列或中途换宠。

[论坛资料](Forum/README.md)供对战 Skill 查阅。原帖与手写规则冲突时沿用用户核实的机制。资料收录与主动技能执行分开维护。

## 模型边界

- 当前主动规则覆盖水晶 3650、3651、3652、1768，紫罗 2397、2398、2399，巨魔 3993–3996，史小韵 1401 和 2592，列车长 3817–3819、3008，迪斯 3907、3908、2399、1112，刀妹 1952、1953、1955、1429。已有阿努内战搜索、俄尔音阶与其他专项检查仍用 [对线测试](../对线测试.md)。尚不支持任意实战完整六对六自动推演。
- 伤害用项目的威力公式和已知面板。未知攻防用种族估值，缺失速度按满速估计。示例紫罗速度 390 仅作试验，魔攻 486 是与 704 血、寒音每只 119 相符的一种假设。RivalMagic、RivalSpeed 可覆盖敌方前台。历史样例 RivalExtraActions 设为 3，用于复核连续三轮额耗的已知分支，不代表每次电子标记都还有三次。PriorColdHit 可指定起始有上轮寒音闪避。
- 尚未完整还原暴击、混乱随机结果、装备、所有天气倍率、部分入场血脉、形态转换、基态极矩续段、吞光复读追击、浴火清强追伤和斫骨后续效果。特殊效果以条件实验为准。电子来源、前一招、倒疗等历史记录未完整提供的状态可能有误差。极矩可穿寒音闪避，威力命中也会触发寒音的其他槽回补。
- 修改通用动作顺序与状态用 BattleSimulation.cs，技能结算用 BattleSimulation.Moves.cs，同时登记 Supported。在 BattleLabChecks.cs 加边界样例，运行 -Check 后再回放历史。共用的命中、先手、场地和紫罗公式放在微端 Core/Combat。不要将模拟推演写回线上战斗状态。
