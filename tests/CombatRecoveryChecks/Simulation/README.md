# 离线对战模拟

在仓库根目录运行，依赖 .NET 8 SDK。无需启动微端，不调用模型，不会读写账号、录像或网络包。默认编译到 artifacts/BattleLab，模拟器与微端共用 src/Mimi/MxClient/Core/Combat/Simulation 下的实现。改 C# 或内嵌 Skill 后重新编译一次，只改样例时可加 -NoBuild。

```powershell
.\scripts\Simulate-Battle.ps1 -Check
.\scripts\Simulate-Battle.ps1 -NoBuild -Summary
.\scripts\Simulate-Battle.ps1 -NoBuild -Matrix -Summary
.\scripts\Simulate-Battle.ps1 -NoBuild -Plan tests/CombatRecoveryChecks/Simulation/from-record.json
.\scripts\Simulate-Battle.ps1 -NoBuild -Json | ForEach-Object { ConvertFrom-Json $_ }
.\scripts\Simulate-Battle.ps1 -TwoPly -Plan tests/CombatRecoveryChecks/Simulation/poison-duel.json
.\scripts\Simulate-Battle.ps1 -TwoPlyCuda -Plan tests/CombatRecoveryChecks/Simulation/poison-duel.json
```

两回合搜索枚举双方当前可用招式与存活换宠选项，逐个分支用 `BattleSimulation` 推进第一回合，再从所得状态枚举第二回合。结果按我方 maximin 展示首回合动作、最坏对方回应和该分支下一回合的稳健动作。同速两种顺序等权，换人按 8 速实际结算，换下清防并失去本次出招机会。因阵亡补位不消耗回合。GPU 负责并行求第二回合小矩阵的 maximin 值，CPU 结算状态并逐矩阵对照 CUDA 结果。当前输出为纯动作稳健值，未把随机混合策略、暴击随机、完整六宠所有专属机制当作精确胜率。

- 默认运行 [violet.json](violet.json)，八条路线都从同一个初始局面重新开始。去掉 -Summary 看逐回合行动，-Matrix 独立枚举双方前台有已知 PP 的招式组合，同先手同速度时分别推演两种顺序。矩阵不枚举换宠，换宠用指定路线。
- [from-record.json](from-record.json) 从本机 12 月 28 日败局的第 3 步分支。Match 填脱敏成品文件的时间前缀，Step 从 1 开始，同回合可能有多个步骤。读取该步 Before 和此前已发生的行动，后续由模拟结果推进。没有这局时可改成其他本机前缀及相应配招。
- 结果中血量按原阵位，技能、PP、盾、强化和状态为前台数据。PP 的 -1 表示未知或没有对应技能。全队净损为初始总血量减去当前总血量，回血可能为负，不含护盾。不同结束回合的总量不能直接比较胜负。
- -Json 输出每个步骤一行 JSON。路线遇到非法操作、未知 PP 或 Expect 断言失败时会报错，其他路线继续。命令最终返回失败。调用方可用退出状态做回归检查。

## 本地cuda推理

在「AI助手 → 推荐来源」选择「本地 CUDA 推理」。每次只交付当前动作，并通过原有的技能栏和换宠复核。首发时仅对仍未获得完整防控的对手，把可用的非条件全异常保护（至少 3 回合）和其他动作分组，各取最坏回应，权重暂为 75% 和 25%。只有一组时直接使用该组。后续回合采用纯策略保底值。CPU 负责技能结算和 alpha-beta 剪枝。CUDA 归约第二回合收益矩阵，并为更深的搜索预计算双方后排的对位风险。查表覆盖存活组合、威胁组合和单只宠物的技能可用性变化。多只宠物的可用技能同时变化时，按原公式在 CPU 上算。第五至第八回合和分支较多的第四回合按首招和对方回应并行，最多 8 个工作线程，各自复用独立的模拟状态。双方前台和深度相同时优先尝试先前有利的动作，仅调整顺序。从第四回合起，每完成一层就根据相邻层的节点增长率、耗时和可用线程判断是否继续，最高八回合。当前行动算第一回合，补位免费。加深阶段最多约 1500 万节点，搜索时间预算约 15 秒，未完成的层不参与选招。联动选招和阵亡补位从首次开栏起计时，本地 CUDA 等待上限 16.5 秒，其他 AI 仍为 8 秒。在节点余量充足时，首次启动并行工作线程的耗时对下一层预测的影响会降低。双方前台和后排的实际技能都进入同一搜索。专用结算之外，按种族和技能编号读取内嵌详解、技能描述和防控规则，在创建模拟快照时解析一次。未完全识别的技能会标明“部分效果”，只计算已识别部分。只有伤害或降速方向而没有数值时，按最小变化推演，再对两回合搜索分别测试最小变化和满幅变化。完全不能量化的技能保留对应矩阵格，搜索止于施放时的局面，不允许另一方多打一招。此时显示的回合数表示搜索上限，分数只代表已知效果。

实战未确认的 PP 优先沿用微端估计，仍缺失时只在模拟副本中假设可用上限。当前回合实际动作仍须通过原有行动栏和 PP 复核。已确认的 0 不会覆盖。完整性检查可运行 `CombatRecoveryChecks.dll <微端目录> --simulate --catalog-check`，报告写入微端目录的 `catalog-check.tsv` 和 `loadout-check.tsv`。前者在固定对手和种族下逐招试放，后者按战报中的种族和编号逐对试放。试放检验分支能否执行，不能证明效果与游戏完全一致。

胜负优先于单宠存活。对方全灭且我方仍有存活者计 +100000，反之为 −100000，双方全灭暂按平局。其余局面使用双方剩余资源与对位价值之差。存活基础分由 250 调至 200，每槽 PP 按 2.5×余量、前 3 点各加 8、仍可用加 24 计。上述参数都是估值假设。首发防控分组权重保持不变。

每次决策先对双方存活宠物逐对用同一模拟器展开一轮可用技能，按单招的最坏净收益估算接手能力，同速取两序均值。对位分为 60 加净收益的五分之一，限制在 0 到 120。搜索树在末端根据谁还活着、哪些槽仍有 PP，给每个仍可出招的敌宠匹配最好的接手和备选。以 120 减接手能力作为风险。同一只宠在最难替代的对位保留全额优势，其他对位只算它比备选强出的部分的一半。敌我对称，换宠代价由实际搜索承担。对位表在本轮搜索内固定，预估对位时没有再递归评估整队，不代表后续所有局面都能打赢。

主动换宠先扣 350 分。换入当回合算第一回合，同一只换入宠存活并在五回合内击杀对位宠，或四回合内存活并逼退对手，才返还。双方同归于尽按实际阵容损失评价，终局胜负仍优先。逼退按对手掉血盾至少四分之一最大血量、掉血且剩半血以内或原可用技能中至少两槽耗尽来估计。双换、驱逐、阵亡补位不算逼退，驱逐与补位免换宠成本。

群疗按实际血量结算，普通回血直接评分为零。同一对手上回合先手击杀，本回合又先手打到原本致死的血线，靠群疗存活且没有被控住时加 100 分。雕龙按实际受益者计算关键技能补给，未覆盖的最高单宠需求减去已覆盖需求，正差最多扣 300 分。两档给同一只只计一次覆盖。双方适用同一估值。

可用 `--simulate --depth-review 战报时间前缀:下标:下标` 串行比较四至八回合，某层没有完成就停止该局面的加深测试。换用 `--adaptive-review` 测默认入口。下标从零开始，两种模式分别写入 `depth.jsonl` 和 `adaptive.jsonl`，记录耗时和实际完成深度。两种测试都要求 CUDA 生效。SearchNodes 含未完成层已访问的节点，allocated 为累计托管分配字节数。

用 `--simulate --verify-acceleration 战报时间前缀:下标:深度` 对照同深度动作、最低分、防控组与其他回应组的得分及综合分。可空格分隔传入多个样本。串行基准逐节点复制整队、只用 CPU，离线时限为 60 秒。加速组使用独立快照和线上搜索时限。任一组深度不足则检查失败。另对每个阵位的 16 种技能可用组合及部分阵亡、多人 PP 变化进行评分对照。

本地搜索会评估单轮估伤标为危险的合法动作，包括能换掉对方最后一宠的牺牲。仍检查同一局面、行动栏、PP、控制、换宠目标和最后一宠自损限制。其他推荐方式及超时回退保留原有复核。

睡眠、冰冻、恐惧按四次停动推演。先手打断本轮已选动作时本轮算第一次，后手控已行动的目标从下轮起算。硬控期间不能出招或主动换宠，不扣被拦动作的主动 PP，独立删 PP 照常结算。重复施控不重置同一次连续停动。阵亡补位独立进行。实读状态优先，连续记录只扣已跳过的行动，缺少历史时按四次估算。麻醉、迷惑、束缚和技能独有禁锢另算。估值只扣未兑现的停动，每次暂取 100 分，与禁锢重叠只取较长部分。

冰咆哮落空没有强化、提速或主动伤害。已启动的钻石风暴独立按实时魔攻、魔抗和减伤计算威力。搜索终点对未来第一、第二个未结算续段分别按当前威力估伤的 50%、25% 计分，以目标剩余血盾为上限，受硬控时不提前计分。该折扣是估值假设。月龙轮尾连续命中会累计增威，命中时目标血量低于 300 才触发 999 固伤。

在仓库根目录构建后可用以下命令复查。首条走本地推荐入口，第二条对当天毒后对伯爵的首发快照逐格计算双方四回合搜索，第三条关闭剪枝，遍历每轮双方所有合法动作。两份结果分别存到 artifacts/BattleLab 下的 tree 和 full 报告。输出路径均为计算结果，未指定出招。此处遍历覆盖技能、换宠、补位和同速顺序。伤害浮动、命中随机与血脉随机采用给定情景。

```powershell
dotnet tests/CombatRecoveryChecks/bin/Release/net8.0-windows/CombatRecoveryChecks.dll artifacts/BattleLab --simulate --local-cuda 20261229 --all
dotnet tests/CombatRecoveryChecks/bin/Release/net8.0-windows/CombatRecoveryChecks.dll artifacts/BattleLab --simulate --entry-comparison 20261229 4
dotnet tests/CombatRecoveryChecks/bin/Release/net8.0-windows/CombatRecoveryChecks.dll artifacts/BattleLab --simulate --entry-comparison 20261229 4 --full
dotnet tests/CombatRecoveryChecks/bin/Release/net8.0-windows/CombatRecoveryChecks.dll artifacts/BattleLab --simulate --entry-survival 20261229
```

最后一条另存 survival 报告，单独检验冰马留场四回合能否存活。分开比较伯爵留场、首轮开防和敌方自由换宠，检查中值及高伤情景。每条路径只跟踪冰马的血量，不能拿这个值代替双方自由换人的全队收益。

若保留调整前的同日全量 local 报告为 `artifacts/BattleLab/before-trade-local-yyyyMMdd.md`，可在新报告生成后用 `--simulate --trade-review 20261229` 对照。该命令核对记录的局次和回合，对发生变化的候选用新版规则逐个重算四回合，输出 trade 报告。历史对局原本的输赢不能作为新建议的实战结果。

## 逐局复算

在仓库根目录执行 `powershell -NoProfile -ExecutionPolicy Bypass -File scripts/Simulate-Battle.ps1 -TodayCuda`。改用 `-TodaySearch` 可运行 CPU 版。日期按北京时间的对局结束时间筛选。已构建时也可运行 `dotnet tests/CombatRecoveryChecks/bin/Release/net8.0-windows/CombatRecoveryChecks.dll artifacts/BattleLab --simulate --today-cuda 20261229` 指定日期。

结果保存在 `artifacts/BattleLab/choices-yyyyMMdd.md`。程序按各步骤的 Before 和此前的已知出招恢复状态，算完再对比记录。对方补位时我方等待。没有己方明确操作的步骤只展示试算。双方都有技能且首个技能没有记录暴击或未中时，再按实际招式回算一轮，统计原前台宠物的血量误差。

2026-12-29 样本覆盖 23 种宠物、91 个技能。额外主动规则见 BattleSimulation.RosterMoves.cs。独立试放检验每个技能能走完一次结算，不能证明还原了全部联动。评分用全队存活、血盾、强化、可用 PP、虚弱、束缚和保护等启发式权重。实读面板优先，否则按平衡性格、31 天赋估算。形影、灵犀、亲密、不弃分别预设物攻、魔攻、物防、魔抗努力 252。百级未指定的防御项按 320，守护和装备另加。百级精力努力按最大精力扣除种族基础、守护、装备、亲密后每点折算 4 努力，剩余预算优先速度。旧记录缺字段或数值冲突时不认定精力努力，按平衡性格估速度上限。随机标记、软控、续段触发和驱逐选人取简化情景，化羽按反伤近似，演算努力值、路西法形态、柴可表情、冰龙被动、跨回合血脉和场地仍有缺项。离线结果仅供候选比较。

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

## 每轮资源估价与复核

本地推理根据本轮开局盘面，比较双方每只存活宠物对敌方各宠的技能保底收益，估计其他队友能否替代。每个技能的 PP 价格还考虑防控、回血、回招和最大 PP。价格仅在本次搜索内固定，下一轮按实况重算。终局胜负优先。首回合实际打断对方已选的防踢保护，额外计 50,000 分。对方自行改招不计。还有队友的防踢辅助本体不计直接收益，实际攻击和团队免驱仍结算。

虚弱剩余回合不直接加分。比较施加虚弱后的实际威力伤害、换入宠物的存活和后续强化。回 PP 计入对应技能，针对低价值目标的回招需扣除同轮追删造成的代价。群疗照常结算血量。对后排分别推演本轮有群疗和没有群疗时下次开防的恢复量，取一次可用防控的最佳结果，重叠部分最高折价 85%。低血时保留接入价值。

给原有模拟计划附加 `--pp-review` 可对照双方按计划出招后的 PP 分差，再分别固定己方第一步重算各候选四回合的保底分。该模式只读取各路线的指令，使用默认随机情景。用 `--decision-review yyyyMMdd-HHmmssfff` 按本地已完成战报的文件时间前缀逐轮复核。示例中的目录和计划路径可替换。

```powershell
dotnet tests/CombatRecoveryChecks/bin/Release/net8.0-windows/CombatRecoveryChecks.dll artifacts/BattleLab --simulate artifacts/pp-scenario.json --pp-review
dotnet tests/CombatRecoveryChecks/bin/Release/net8.0-windows/CombatRecoveryChecks.dll artifacts/BattleLab --simulate --decision-review 20261229-100253411
```

复核按每轮开局重取实况，只输入此前已经结算的事件。对手实际招式只参与上一条路线的伤害与阵位对照。历史对局没有逐击数据时不将整轮净损血当成单击样本。评分是局面估值，不能解释成胜率。

## 模型边界

- 当前主动规则覆盖水晶 3650、3651、3652、1768，紫罗 2397、2398、2399，巨魔 3993–3996，史小韵 1401 和 2592，列车长 3817–3819、3008，迪斯 3907、3908、2399、1112，刀妹 1952、1953、1955、1429。已有阿努内战搜索、俄尔音阶与其他专项检查仍用 [对线测试](../对线测试.md)。尚不支持任意实战完整六对六自动推演。
- 伤害用项目的威力公式和已知面板。未知攻防用种族估值，缺失速度按满速估计。示例紫罗速度 390 仅作试验，魔攻 486 是与 704 血、寒音每只 119 相符的一种假设。RivalMagic、RivalSpeed 可覆盖敌方前台。历史样例 RivalExtraActions 设为 3，用于复核连续三轮额耗的已知分支，不代表每次电子标记都还有三次。PriorColdHit 可指定起始有上轮寒音闪避。
- 尚未完整还原暴击、混乱随机结果、装备、所有天气倍率、部分入场血脉、形态转换、基态极矩续段、吞光复读追击、浴火清强追伤和斫骨后续效果。特殊效果以条件实验为准。电子来源、前一招、倒疗等历史记录未完整提供的状态可能有误差。极矩可穿寒音闪避，威力命中也会触发寒音的其他槽回补。
- 修改通用动作顺序与状态用 BattleSimulation.cs，技能结算用 BattleSimulation.Moves.cs，同时登记 Supported。在 BattleLabChecks.cs 加边界样例，运行 -Check 后再回放历史。共用的命中、先手、场地和紫罗公式放在微端 Core/Combat。不要将模拟推演写回线上战斗状态。

### 恶灵标记和避匿次数

实时推演只读本轮行动前的快照和已结算事件。微端的雾灵、仗剑图标是推算值。结合本次在场的恶魔招、可区分先手的对招、后手暴击、非选中槽的 PP 变化及囚界增疗校准。备选标记只进入推演副本，离场清空标记。同一回合新增的 15% 倍率与持有标记增疗分开计算。

当前自然回合按两种恶魔先手、四个机械回补槽和有证据的备选标记分支比较。同一分支内先平均同速顺序，再取保守分。后续回合的抽取、降项及随机上场使用可复现采样。显式实验可用 MineDraws、RivalDraws、MineDrops、RivalDrops、ExpelChoice 指定结果。

避匿计数跟随本方血脉持有者，在本局的不同上场期间保留。两空先回血脉 PP，双方行动结算完后再分别检查能否被驱逐。主动换下、阵亡补位和其他驱逐不消耗次数。同轮回补和双方被踢只计一次，累计两次后停止全技能回补与驱逐，机械系自身的随机单槽回补仍然有效。旧战报如果没有保存换位或可区分的 PP 变化，次数可能低估。

使用 --simulate --check 运行 SkillMechanicsChecks 的标记、先后手、切换、禁疗和多段反伤检查。用 --simulate --decision-review 加战报前缀复算。原线血差是按当时实招复算的误差，不能当成新建议打出来的血量。
