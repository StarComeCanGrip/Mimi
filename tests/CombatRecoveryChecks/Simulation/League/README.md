# 恶魔、毒、翼六宠模拟

在项目根目录用 PowerShell 依次执行。需要 Python 3、MSVC x64、CUDA Toolkit 与支持 CUDA 的设备。运行会覆盖 `artifacts/League` 里的同名模拟文件。

```powershell
$dir = 'tests/CombatRecoveryChecks/Simulation/League'
py -3.13 "$dir/prepare.py"
& "$dir/build.cmd"
& artifacts/League/league.exe 6
& artifacts/League/teams.exe
& artifacts/League/teams.exe queen
& artifacts/League/teams.exe switches
& artifacts/League/teams.exe pivots
& artifacts/League/teams.exe moves
py -3.13 "$dir/report.py"
```

检查每步退出码为 0 再继续。只改组队逻辑时可使用 `build.cmd teams` 和已完成的六回合矩阵。配招、面板或共享结算变更后要从头重跑。可用 `teams.exe test` 对抽样队伍做快速测试。

## 后排接场测试

在项目根目录单独运行下面的命令。这个测试使用 MSVC 和 OpenMP，不需要启动游戏。配装和冰咆哮在测试进程中替换，不修改组队配招文件。

```powershell
$dir = 'tests/CombatRecoveryChecks/Simulation/League'
py -3.13 -X utf8 "$dir/prepare.py"
& "$dir/build.cmd" entries
& artifacts/League/entries.exe
& artifacts/League/entries.exe deep
py -3.13 -X utf8 "$dir/entry_report.py"
```

两轮和三轮分别生成 `entries.csv`、`entries3.csv`。两份都完成后生成 `artifacts/League/后上对位.md`。每行是我方后上、敌方在场的一个情景。gear 的低两位分别表示我方和敌方是否改穿魔抗装。state 为 0、1、2 时分别取第一种起手、替代起手和六成血无盾短保护。详见报告。主动换入先单独模拟换人一拍，再向前看一轮。补位搜索只对双方留场的招式做最坏回应比较，敌方首轮撤退另列。不要把资源分换算成胜率。

## 德罗拉单宠内战

编译后单独执行 `artifacts/League/league.exe delora`。独立使用截图的 100 级面板（精力 618，魔攻 520，魔防 299，速度 401），不会替换组队数据或覆盖原对位矩阵。双方觉醒翱翔。只算当前一对宠物，无后排、切换、暴击和未确认的护盾。采用论坛测试的钻石风暴和项目的伤害公式，疾风先出、冰雹冰系按 1.3 倍算。默认风暴续段在主动招之前，再按行动结算冰晶。重开风暴会重新起算。

- `delora.csv` 比较双方各 2、3、4 回合所有四槽序列。G 为幻影神行，R 为怒翼击，D 为钻石风暴，B 为冰咆哮，S 为冰天雪地。每对序列跑 256 组配对种子，交换伤害随机数及逐轮同速顺序。每对抽一个种子做 CPU 和 GPU 对照。提前终局不再出招，已选招被删空仍能用，选择时已空才计 invalid。双倒计 trade，未决计 open，不按血差判胜。固定序列重复包含相同终局前缀，不能汇总为真人胜率。
- `delora_turn3.csv` 用 CPU 对我方 DBG 和对方每条三轮路线各跑 4096 组。early 表示两轮内结束，first、last 只统计确实进入第三轮后的我方先手和后手。没有进入第三轮的样本不能当作先手胜场。
- flags 0 为双方同面板、可命中招均命中。分别改动一项，1 对手冰天雪地，2 双方物防装的 90 点换为魔防，8 非必中招加入约两成落空压力，16 风暴续段后置，32 敌速度 365，64 锁场，128 双方冰咆哮强制落空但保留强化。落空情景用来检验分支，未由截图推算命中率。

## 如何读结果

- 蔓羽毒后 2378 双方默认满速 383，按蔷薇四招、常驻六免算。六免不挡束缚、负强和删 PP。CUDA 遇到毒后时，每轮按情景种子抽同速先后手，成对情景用互补顺序。对方毒后不降速。整局用与预测分离的随机数逐回合判同速。
- 双方每轮比较留场、不同后排换入与对方撤退。按当前血盾、PP、保护和对位差筛选接手，针对可用招检查旧宠与新宠的风险。预测撤退只看局面和可能接手，不读本轮对方实际操作。双方可同时切换。仍采用有限前瞻，可能因对方有潜在拦截手段而保守放弃换宠。
- `teams.exe queen` 从已完成初筛的 30,750 个带毒后方案中再次筛选，并比较领先无毒后阵容的合法单宠替换和不同首发。与主赛共用对手与随机种子，结果写到 `queen_control_*.csv`。在其后执行 `teams.exe switches` 复现独立样本，记录双方主动换宠和对面有无毒后，生成 `switches.csv` 与首轮换宠示例。统计排除阵亡补位和被动驱逐。

- `prepare.py` 固定本期 18 只候选，生成 `roster.json` 和编译用常量。宠物按主系分组，每组 6 只，技能克制仍计副属性。空谷只模拟已确认的三个技能。没有针对背包实际装备、具体对手出场频率校准。
- `battle.h` 由 CPU 和 GPU 共用。`league.cpp` 先算内战，再算双方方向的外战。每个方向有 6 个固定情景，覆盖同速先后手、对手速度变化、部分非必中落空与随机血脉。每个情景枚举 16⁶ 条双方选招序列，含提前结束和非法分支，按 PP 排除非法选择。终局以击倒优先，未击倒按血盾、强化、保护与 PP 等估值。用各情景中最低的保底分选开局，同分看均值。`matrix.txt` 每行依次为首招槽、平均估值、最差情景对应的回应槽与最低估值，槽位从 0 开始。
- `teams.cpp` 使用 OpenMP 计算整局。每回合双方分别权衡最坏和平均回应，预测用的随机数与结算分开。六回合结果用于开局加分和选择替补。允许 8 速主动换宠、阵亡补位与技能驱逐。群疗按存活后排的实际缺血计算，波及最低留 1 血。后排同血按排列顺序处理。
- `screen.csv` 对所有合法队伍的六种首发做首轮抽样，`semis.csv` 复筛并为每种首发保留名额。`neighbors.csv` 复查领先八队所有合法替换一只的队伍和不同首发。`final.csv` 对每支对手抽一种首发。`all_openers.csv` 对入围的 16 个方案逐一跑完 15,375 支对手的全部六种首发，按总胜率排序。
- `repeat.csv` 使用新随机种子复测，`leads.csv` 用相同复测对手替换冠军首发，`elite.csv` 仅打前十六个方案，每个方案 600 局，包含镜像。`validation.csv` 保存复测对手和种子。`win.csv` 和 `loss.csv` 是样例，负数动作表示换入的宠物编号，选定动作可能被打断。
- `first_moves.csv` 将第一名的首招逐一固定，对所有敌方首发各跑 5,125 局。动作 0 指自动选招。统计的是同一批对手、同一批随机种子下的整局胜率。

## 毒后长回合专项

在根目录使用已有的 `artifacts/League/data.h`、`depth.txt` 和六回合 `matrix.txt`。重新生成先验时按文首运行 prepare 和 league。专项在 CPU 上运行。

```powershell
$dir = 'tests/CombatRecoveryChecks/Simulation/League'
& "$dir/build.cmd" teams
& artifacts/League/teams.exe suo
& "$dir/build.cmd" suo
& artifacts/League/suo.exe suo
& artifacts/League/suo.exe suo dec29
& artifacts/League/suo.exe suo dec29r5
py -3.13 -X utf8 "$dir/suo_report.py"
```

输出 `artifacts/League/毒后长回合对位.md` 和四份 `queen_suo*.csv`。study 0 为娑儿、1 为后排资源对照、2 为恶豹、3 为毒后内战。mask 的 1、2、4 位权分别表示我方恶豹、敌方恶豹、敌方毒后已倒。guard 对娑儿为 0 无保护、1 瘴满雾、2 萌生枝，对恶豹的 1 表示已有孤爪和蓄力。n 后均为各组累计值，turns 为所有对局的回合数之和，duel 仅统计第一次碰面。脚本和面板见 `queen_suo.h`，今日两套面板按技能编号映射槽位，复跑不需要读取私人记录。

## 适用边界

`teams.exe pivots` 让对方在六回合对位估值低于 -200 时将换宠带来的对位改善权重翻倍，刚换上且未行动时除外。用与独立复测相同的对手和种子测试决赛队与毒后专项候选的并集，输出 `pivots.csv`。这是换宠策略的敏感性测试。

固定情景用于比较决策，对局中的非必中技能在一半样本中加入约两成随机落空压力，未按实战命中率标定。部分控制以当回合停动近似，部分持续效果、装备、形态和换下保留规则有简化。队伍采用相同的有限前瞻策略，后排未全排列。所有对手等权，不代表匹配频率。模拟胜率用于挑选候选队伍，无法证明必胜或全局最优。
