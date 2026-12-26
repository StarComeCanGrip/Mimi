# Mimi 模块依赖与渐进迁移

对应[业务验收清单](business-requirements.md)。迁移以行为为单位，一次只切换一个状态的写入方。先验证候选，再换掉旧实现；不同时运行两套实战结算，不在绘制线程做对照。

## 现有工程与边界

范围是整个微端，不以宠物数量衡量进度。见[公开版模块盘点](project-inventory.md)：覆盖三个生产项目，分别列出主程序模块、独立进程、安全项目和配套工程。公开版有两个额外的零字节初始化器，测试和工具目录也与本地开发环境不同。在仓库根目录运行 `dotnet run -c Release --project tools/ProjectInventory` 可以复核。词法引用用于定位待查的代码，不等于运行时调用图或完成率。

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

## 整体目标与迁移顺序

`GameForm` 负责窗口装配和 UI 调度；功能入口把用户意图交给应用流程，流程调用可独立测试的规则和已有的存储、系统或设备接口。规则不访问窗口句柄、全局计时器和文件路径。先在现有项目内切断反向依赖，等入口和测试稳定后再考虑拆程序集。不要用空接口包装旧类，也不要以改名代替业务验收。

| 业务域 | 已切换或保留的边界 | 下一步与验收条件 |
|---|---|---|
| H01–H08 启动与桌面 | `WindowRuntime` 管理重绘、热键、窗口句柄和播放预设；`DesktopNative` 集中系统调用；内存决策使用注入时钟与工作集。`GameForm.Maintenance` 分离维护和快照派发。登录和 Flash 容器仍沿用原实现。 | 先拆配置、主题和布局恢复，再拆窗口初始化与关闭。验证首次启动、升级、切换账号、多窗、热键冲突、句柄重建、前后台、最小化与关闭期间回调。 |
| D01–D02 资料与资源 | `GameData` 一次发布图鉴、说明和状态；`DataStore.Validation` 独立检查目录与行数。手动更新在后台读表，窗口各自在 UI 线程接收新目录。位图和图标共用 `ImageCacheFile`，校验及失败冷却各自独立。 | 真机验证多窗口同时更新、更新中关闭、旧窗口恢复和读盘期间的绘制延迟。继续拆分旧版待重启目录的切换和异常隔离。 |
| P01–P05 队伍与例程 | `TeamOrderPlan` 保存身份和目标顺序；`TeamCarryRunner` 在开始前及每次交换后核对完整队伍。已有通信和战斗互斥条件保持不变。 | 复用身份验证到方案恢复、装备、培养及压血流程；区分列表顺序与按槽位排序。核对取消、中途换队、同种不同个体、失去目标及旧方案。 |
| B01–B15 战斗领域 | PP、场地、部分分片与资源规则已拆分，详见下节。解码、两条结算入口和通用回合调度仍在。 | 优先处理共享的行动证据、换宠、续招、血量和状态生命周期，按真实输入与合成边界对照，不为每个物种复制一套引擎。 |
| V01–V03 可视化 | 快照队列独立合并与节流，回调在锁外执行；按钮销毁后的悬停有专项回归。卡片和播报仍由原界面绘制。 | 抽取卡片、摘要和播报的只读投影。核对显示配置、缩放、遮挡、帧耗、窗口合并和分离；重绘不得改变状态。 |
| A01–A04 建议与经验 | 保留已有本地估算、模型适配、授权开关和经验格式。快照回归不代表推荐正确。 | 分离候选动作、排序、时效检查与持久化；用模拟响应检查超时、过期、切换和取消。回放不执行操作、不写经验。 |
| R01–R04 回放与媒体 | 播放器和导出器共享首场定位；普通和镜像共用视角入口。存储层负责批量删除，逐项复核活动路径。独立视频进程和已有文件格式保留。 | 继续拆录制、导出作业和路径迁移。验证账号隔离、活动文件保护、取消、磁盘不足和重试；完整视频须实际解码并检查帧数与画面变化。 |
| X01–X04 隔离与发布 | 旧服务、隐藏入口维持现状。保留底层安全、原生、登录与通信组件，单独核对项目引用和交付边界。 | 每批审查变更清单，验证禁用项、依赖和隐私；发布仅含允许的源码、夹具、工具与文档，不带本机资源和报告。 |

优先顺序：主窗口生命周期和数据刷新 → 队伍与后台作业 → 战斗通用调度 → 界面和建议投影 → 录像与独立进程端到端验收。每批都要单独构建、对比和提交。模块可以分批交付；表中一处入口切换不代表整行验收完成。

## 资料与图片生命周期

- 资料以文件为单位选择外置或内置版本。技能与精灵至少各有一个有效 ID。读取时保留重复行的总数，按 ID 查询取最后一条。首次加载失败时保持未就绪；已有可用资料时，强制重载失败返回 `false`，保留原目录、图鉴和说明，并通过状态报告失败。订阅者在发布锁外单独调用，单个窗口回调抛错不改变加载结果。
- 手动更新沿用跨进程文件锁，另外限制同一进程只有一个更新窗口。先复制原目录中的文件，再写表和清单、回读校验，最后备份原目录并切换。取消检查放在复制期间及提交前；目录切换开始后必须完成或尝试恢复，不能在两次移动之间取消。磁盘已保存但内存重新加载失败时，不自动删除新文件或备份。
- `AsyncBitmapCache` 按磁盘、内嵌、下载的顺序找有效 PNG；同一编号共享加载任务，30 秒后可重试。已解码的图片在持久化失败时仍可使用。`IconPathCache` 返回文件名键或已就绪路径，保留同步只读模式；普通图标立即允许重试，皮肤失败等待 60 秒。两者都先完成临时文件写入再替换目标，并在锁外通知绘制方。

## 战斗子系统的结算时序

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

## 战斗子系统已切换的部分

| 批次 | 对应需求 | 边界与验证 |
|---|---|---|
| 1 | B05 | `SkillPpState` 统一四槽确认掩码、估算、预扣、修正和深拷贝。保留 `Pps` 数组兼容直接写入。`PpMigrationChecks` 比较两版；不改 B06 的技能特例和回包优先级。 |
| 2 | B08 | `FieldWeather` 统一有效期与 `ActiveId`、`DisplayId`。状态保留原始字段和复制行为，内部评分仍可见有效的 100，展示与 AI 投影隐藏。`WeatherMigrationChecks` 分别验证两版。 |
| 3 | B01–B04、B06 | 已切换 `CombatRound.ReceiveReport` 分片入口、`FightBlockOccurrenceTracker` 按次去重和 `PpSettlementLedger` 对账。现有 `SettleCore`、换宠、隐式续招与各专属消耗公式仍保留，后续分开迁移。 |
| 4 | B07、B09–B15 的部分规则 | 已将霜刺与冰龙资源规则拆至 `Core/Combat/Rules`，`CombatModel` 负责阵营、出招资格和数据目录适配。其他专属规则和通用防控仍在旧路径。 |

## 离线验证与回退

先用完整的 Windows 开发环境保存两份不同目录的构建（含 `Mimi.dll` 与依赖），不要覆盖旧版。只使用本机可信构建。以下脚本从临时目录运行检查，任一测试失败或对照不一致即返回非零；默认不读取玩家记录。需要 .NET 8 SDK、Windows 桌面运行时、Python 3 和项目所需的本地依赖。

```powershell
py -3 tests/Test-ModuleMigration.py $oldDirectory $newDirectory
py -3 tests/Test-ModuleMigration.py $oldDirectory $newDirectory --records $records
```

脚本对比两版桌面刷新、回放核心、回放库、血量、资料更新、目录切换、图鉴与位图缓存结果。回放核心只排除因新版入口增加而变化的断言总数，仍逐项检查观测。新版另跑内存控制、活动文件保护、队伍排序、按钮销毁、热重载和图标路径检查。PP 和天气可选取本地样本。临时文件只含合成用例及测试输出。不要用这些结果替代真机 Flash、实际热键、登录、多窗口和完整视频导出的验收。

`GameDataChecks --reload` 故意引入错误表和抛错的订阅者，恢复后再切换；`DataDirectoryChecks` 用临时目录检验旧文件、备份、取消、写入冲突和校验失败。`BitmapCacheChecks` 和 `IconPathChecks` 只用合成图片与假下载；没有注入时钟的旧版位图缓存需要实际等待 30 秒。`ProtocolAndUpdateChecks` 的下载响应由测试提供，不访问在线资料源。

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
