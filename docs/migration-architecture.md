# Mimi 模块依赖与渐进迁移

对应[业务验收清单](business-requirements.md)。迁移以行为为单位，一次只切换一个状态的写入方。先验证候选，再换掉旧实现；不同时运行两套实战结算，不在绘制线程做对照。

## 现有工程与边界

基线 `3fe7b53`：本地 `src` 有 1,013 个非生成目录下的 C# 文件（排除 `bin`、`obj`）；公开版另有两个零字节初始化器。主程序 921 个文件，安全项目 90 个，视频进程 2 个。公开版基线另有 29 个测试项目、14 个工具项目。不把目录数量当成功能完成度。

| 模块 | 当前依赖与数据 | 迁移决策 |
|---|---|---|
| `Mimi.sln` / `src/Mimi` | WinForms、.NET 8 Windows x64；项目引用 `Mimi.Security`，另构建 `ReplayVideoWorker`，不把后者当类库引用 | 先保留宿主和打包边界。公开源码不含全部外部资源，不能用单独构建测试工具代替主程序构建。 |
| `Startup`、`Interop`、`UI/GameForm.*` | 配置、WebView2、Flash、图形、窗口消息、后台工作及生命周期 | 宿主负责启停和 UI 线程切换。首批不动登录、通信、安全组件或原生桥接。 |
| `Core/Net`、`Core/Sniff`、`Core/Replay` | 实时与回放是两种输入；`BattleWatcher`、`BattleReplay` 进入共同的 `CombatRound` 路径 | 保留接入层。回放只能产生离线结果，不能开启实战副作用。 |
| `Core/Combat/CombatSession` | 另有 `DecodeFightResult → Model.ApplyRound → RoundSettled` 入口 | 修改结算前要用相同输入核对两条路径，不假设所有调用都过 `CombatRound`。 |
| `Core/Data`、`Core/Resources` | `DataStore`、目录查询、资料更新、图片和图标缓存 | 资料读取与缓存由边界提供；规则只接收所需属性，未知不等于零。 |
| `Core/Combat` | `CombatModel`、`CombatRules`、`BattleState`、`SpiritState`、机制表与事件；部分 `Recovered/BattleWatcher*` 反向引用 UI | 在原程序集先抽出无 UI 和 I/O 依赖的状态模型。后续将显示适配移出领域层，不直接移动整个旧目录。 |
| `UI/BattleAssistant`、`UI/Rendering` | 消费战斗快照、显示设置、目录与图标。`Core/Behavior/PpReadout` 是显示文本解析，不是结算来源 | 保留显示键及历史配置。仅消费快照，布局变化和重绘不得再次结算。详见[卡片设计](../src/Mimi/MxClient/UI/BattleAssistant/README.md)。 |
| 建议与经验 | `AdviceBoard`、`BattleForecast`、`BattleAdvisor`、`AdviceSession`、`BattleExperienceSession` 依赖状态投影；AI 进程和经验存储是独立副作用 | 本地判断与外部模型解耦。只读投影，执行前重新校验。模型失败不影响战斗。 |
| 队伍、例程与维护 | `Core/Pet`、`Core/Behavior`、`Core/Diagnostics`、`UI/Recovered` | 先抽出计划和条件判断，再处理可取消的操作；遗留运营方服务继续隔离。 |
| 录像与视频 | `Core/Diag`、`Core/Replay`、`Core/Media`、`content/replay-video`、独立视频进程 | 不改变文件格式、存储根、导入导出和进程协议。对照测试只用本地副本。 |

## 结算时序与目标结构

```text
实时输入 / 文件回放 → 旧解码器 → 分片合并与动作证据 → 回合调度
                                                    ↓
资料目录 → 回合初快照 → 动作、换宠、血脉、续招、回合末规则 → 领域状态
                                                    ↓
           卡片与播报 ← 只读快照 → 本地建议 / 已授权的模型建议
                              → 已启用的本地经验存储
```

1. 开局建立战斗代次；宠物身份使用阵营与队伍槽位，技能使用槽位及技能 ID，回合号本身不能作为唯一事件键。
2. 先处理迟到、分片和重放。分片拼接只消除最长尾首重叠；块按出现次数去重。保留同回合追加的证据与合法连段。HP、动作确认、换宠各有生命周期，不共享一个去重集合。
3. 保存开场场地、出战方、守护及死亡上下文。按动作顺序区分主动、附加和续招；血脉的结算前与结算后效果分开。动作序号包含未生成技能事件的攻击块。
4. `CombatRound.SettleCore` 协调 `CombatModel`、`CombatRules.OnRound`、派生状态和播报；`Settle` 成功后记录经验。换宠走独立事件。下一决策需执行所有机制的刷新，不能以短路布尔表达式跳过后续更新。
5. 新代码先放 `Core/Combat/State`，由 `SpiritState`、`BattleState` 兼容旧接口。拟按 `Settlement`（证据和次序）、`Rules`（公共规则及专属机制）、`Projection`（展示与建议输入）逐步迁移。有实际调用和测试后再建目录，不提前制造空接口。

## 切换顺序与通过标准

| 批次 | 对应需求 | 边界与验证 |
|---|---|---|
| 1 | B05 | `SkillPpState` 统一四槽确认掩码、估算、预扣、修正和深拷贝。保留 `Pps` 数组兼容直接写入。`PpMigrationChecks` 比较两版；不改 B06 的技能特例和回包优先级。 |
| 2 | B08 | `FieldWeather` 统一有效期与 `ActiveId`、`DisplayId`。状态保留原始字段和复制行为，内部评分仍可见有效的 100，展示与 AI 投影隐藏。`WeatherMigrationChecks` 分别验证两版。 |
| 3 | B01–B04、B06 | 已切换 `CombatRound.ReceiveReport` 分片入口、`FightBlockOccurrenceTracker` 按次去重和 `PpSettlementLedger` 对账。现有 `SettleCore`、换宠、隐式续招与各专属消耗公式仍保留，后续分开迁移。 |
| 4 | B07、B09–B15 | 已将霜刺与冰龙资源规则拆至 `Core/Combat/Rules`，`CombatModel` 负责阵营、出招资格和数据目录适配。下一组为小玉、泷景。其他专属规则和通用防控仍按机制逐项迁移。 |
| 5 | V01–V03、A01–A04 | 先迁移卡片、摘要和建议投影，再切换 UI。对比技能槽、换宠合法性、建议时效、显示开关与事件次数；用模拟回复，不在回归中调用在线模型或点击游戏。另做窗口缩放、帧耗与 Flash 稳定性实测。 |
| 6 | D、P、R、H、X | 数据、队伍、回放、录像、外壳按独立提交迁移。核对 `ProtocolAndUpdateChecks`、`RecordingLibraryChecks`、`ReplayCoreChecks`、`ReplayVideoChecks`、`PrivacyChecks` 和人工登录/关窗清单。禁用项不恢复。 |

## 离线验证与回退

在完整本地工程中先保存改动前的 Release 构建，另建候选输出。只加载自己构建且可信的程序集。如下 `$old`、`$new` 均为 `Mimi.dll` 路径；PP 状态和天气测试的本地经验目录可省略，省略时运行合成用例。这些测试项目无需引用主程序即可编译。

```powershell
$records = Join-Path $env:LOCALAPPDATA 'Mimi/BattleExperience'
dotnet run --project tests/PpMigrationChecks -c Release -- $old $new $records
dotnet run --project tests/WeatherMigrationChecks -c Release -- $old $records
dotnet run --project tests/WeatherMigrationChecks -c Release -- $new $records
foreach ($assembly in $old, $new) {
    dotnet run --project tests/RoundMigrationChecks -c Release -- $assembly
    dotnet run --project tests/PpSettlementChecks -c Release -- $assembly
    dotnet run --project tests/FrostSwordChecks -c Release -- $assembly
    dotnet run --project tests/FrostDragonChecks -c Release -- $assembly
}
```

- PP 检查从每步 `Before` 重建双方四槽，尝试按唯一技能 ID 预扣，比较确知值、显示值和建议可选性；`After` 独立按记录校正。未匹配动作单独计数，必须审查，不能把跳过当作覆盖。
- 天气检查从剩余回合重建结束回合，核对状态、无资料显示和推荐输入。合成用例额外区分过期、零、非战斗和编号 100。它不验证上游技能是否应该召唤天气。
- 分片检查覆盖迟到、击倒挂起、最长尾首重叠、重复次数、部分枚举、就绪及重开。另用相同数据运行两版 `ContinuationRecoveryChecks` 和 `CombatHpChecks`，分别逐字节比较输出，核对换宠、续招、事件顺序和血量。
- 对账检查覆盖分槽回报、确认、预扣、未知 PP、霜刺首段和续招。整局重置所有证据；新回合只清阵营行动记录。同回合非技能行动也会占用本方对账机会，但不扣技能 PP；无效类型不占用。单次报告的首动作与整回合的对账机会分别记录。
- 霜刺通过双方的真实回合入口检查首招、全队上限、阵亡转移、双向转换与续段奖励。预览剑气不得扣除来源层数；减伤预测和战斗提示使用相同的剑意公式。
- 冰龙检查需要各版程序集旁的 `data` 目录，使用相同图鉴。登场先取档再消耗；8 速先按已有冰霜加层，再按实际回复的队友扣契，最后计算低血加层；10 速先结算无天气增量再检查溢出。有明确槽位回报时不另加估算。循环提示仅按快照判断，不保证对方干扰后的结果。
- 快照缺少完整动作确认、分片、伤害来源和所有中间状态，不能替代原始事件回放。若版本结果不同，先保留最小合成反例并确认需求，再决定是否修正旧行为。
- 每批只提交通过测试的源码、测试及文档；本地记录、目录和二进制不入库。异常时回退对应迁移提交并重建；不改持久化格式，不要求用户删除配置或对局记录。
