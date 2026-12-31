# Mimi 模块依赖与渐进迁移

对应[业务验收清单](business-requirements.md)。迁移以行为为单位，一次只切换一个状态的写入方。先验证候选，再换掉旧实现；不同时运行两套实战结算，不在绘制线程做对照。

## 现有工程与边界

范围是整个微端，不以宠物数量衡量进度。见[模块盘点](project-inventory.md)：覆盖三个生产项目，分别列出主程序模块、独立进程、安全项目和配套工程。目录与文件命名见[主程序目录导读](主程序目录导读.md)。在仓库根目录运行 `dotnet run -c Release --project tools/ProjectInventory` 可以复核。词法引用用于定位待查的代码，不等于运行时调用图或完成率。

| 模块 | 当前依赖与数据 | 迁移决策 |
|---|---|---|
| `Mimi.sln` / `src/Mimi` | WinForms、.NET 8 Windows x64；项目引用 `Mimi.Security`，另构建 `ReplayVideoWorker`，不把后者当类库引用 | 先保留宿主和打包边界。公开源码不含全部外部资源，不能用单独构建测试工具代替主程序构建。 |
| `Startup`、`Interop`、`UI/GameForm.*` | 配置、WebView2、Flash、图形、窗口消息、后台工作及生命周期 | 宿主负责启停和 UI 线程切换。首批不动登录、通信、安全组件或原生桥接。 |
| `Core/Net`、`Core/Sniff`、`Core/Replay` | 实时与回放是两种输入；`BattleWatcher`、`BattleReplay` 进入共同的 `CombatRound` 路径 | 保留接入层。回放只能产生离线结果，不能开启实战副作用。 |
| `Core/Combat/CombatSession` | 另有 `DecodeFightResult → Model.ApplyRound → RoundSettled` 入口 | 修改结算前要用相同输入核对两条路径，不假设所有调用都过 `CombatRound`。 |
| `Core/Data`、`Core/Resources` | `DataStore`、目录查询、资料更新、图片和图标缓存 | 资料读取与缓存由边界提供；规则只接收所需属性，未知不等于零。 |
| `Core/Combat` | `CombatModel`、`CombatRules`、`BattleState`、`SpiritState`、机制表与事件；部分 `Reporting/BattleWatcherDisplayState` 反向引用 UI | 在原程序集先抽出无 UI 和 I/O 依赖的状态模型。后续将显示适配移出领域层，不直接移动整个旧目录。 |
| `UI/BattleAssistant`、`UI/Rendering` | 消费战斗快照、显示设置、目录与图标。`Core/Behavior/PpReadout` 是显示文本解析，不是结算来源 | 保留显示键及历史配置。仅消费快照，布局变化和重绘不得再次结算。详见[卡片设计](../src/Mimi/MxClient/UI/BattleAssistant/README.md)。 |
| 建议与经验 | `AdviceBoard`、`BattleForecast`、`BattleAdvisor`、`AdviceSession`、`BattleExperienceSession` 依赖状态投影；AI 进程和经验存储是独立副作用 | 本地判断与外部模型解耦。只读投影，执行前重新校验。模型失败不影响战斗。 |
| 队伍、例程与维护 | `Core/Pet`、`Core/Behavior`、`Core/Diagnostics`、`UI/Pets`、`UI/Automation` | 先抽出计划和条件判断，再处理可取消的操作；遗留运营方服务继续隔离。 |
| 录像与视频 | `Core/Diagnostics/Reports`、`Core/Replay`、`Core/Media`、`content/replay-video`、独立视频进程 | 不改变文件格式、存储根、导入导出和进程协议。对照测试只用本地副本。 |

## 整体目标与迁移顺序

`GameForm` 负责窗口装配和 UI 调度；功能入口把用户意图交给应用流程，流程调用可独立测试的规则和已有的存储、系统或设备接口。规则不访问窗口句柄、全局计时器和文件路径。先在现有项目内切断反向依赖，等入口和测试稳定后再考虑拆程序集。不要用空接口包装旧类，也不要以改名代替业务验收。

| 业务域 | 已切换或保留的边界 | 下一步与验收条件 |
|---|---|---|
| H01–H08 启动与桌面 | `AppConfig.Storage` 分离主副窗口配置。`GameForm.Startup`、`WatcherStartup`、`Scale`、`Lifetime` 分别负责装配、订阅、缩放和清理。`WindowRuntime`、`DesktopNative`、`GameForm.Maintenance` 负责桌面运行、系统调用及快照派发。登录和 Flash 容器仍沿用原实现。 | 真机验证首次启动、升级、切换账号、多窗、热键冲突、句柄重建、前后台、最小化与关闭期间回调。 |
| D01–D02 资料与资源 | `GameData` 一次发布图鉴、说明和状态；`DataStore.Validation` 检查目录与行数，`DataStore.Promotion` 处理待重启切换。手动更新在后台读表，窗口各自在 UI 线程接收新目录。位图和图标共用 `ImageCacheFile`，校验及失败冷却各自独立。 | 真机验证多窗口同时更新、更新中关闭、旧窗口恢复和读盘期间的绘制延迟。 |
| P01–P05 队伍与例程 | `TeamPlanStore` 和 `TeamPlanSnapshot` 分别处理方案提交和身份复核。`TeamCarryRunner` 编排交换；`EquipRunner.Plans`、`SpiritTrainRules`、`RoutineGuard` 和 `HealPolicy` 分离装备、培养、例程准入及治疗目标。`GameForm.Entertainment` 绑定面板事件，`RecruitBoard` 负责选禁规则。 | 实机验证断连、取消、换号、重叠操作、双人征召与部分装载；不替换底层通信。 |
| B01–B15 战斗领域 | `CombatRound` 按收报、换宠、结算、投影、播报拆分。`CombatSession` 管理状态转换、重入和事件队列。`CombatRules` 分离罡气、防控动作、计时和显示。 | 保留解码器和两条独立结算入口。继续校验隐式续招、专属防控公式及其余专属规则，不能把两个入口叠加运行。 |
| V01–V03 可视化 | 快照队列合并与节流，回调在锁外执行。`WorkspaceCardLayout` 计算布局，`GameForm.WorkspaceCards` 管显隐和归位，`BattleCardProjection` 生成技能、治疗目标、标记顺序及摘要。 | 核对显示配置、缩放、遮挡、帧耗、窗口合并和分离；重绘不得改变状态。 |
| A01–A04 建议与经验 | `AdviceSession` 编排异步请求和本地回退；`AdviceEligibility` 复核换宠、技能、资源和风险。保留模型适配、授权开关和经验格式。 | 模拟响应不证明实战推荐正确。继续验证排序和持久化；回放不执行操作、不写经验。 |
| R01–R04 回放与媒体 | 普通和镜像共用视角入口；批量删除逐项复核活动路径。`ReplayVideoPublication` 负责视频与附属文件的失败恢复。录屏调度、帧时序和存储策略独立验证。 | 验证账号隔离、迁移、活动文件保护、取消、磁盘不足和重试；完整视频须实际解码并检查帧数与画面变化。 |
| X01–X04 隔离与发布 | 旧服务、隐藏入口维持现状。保留底层安全、原生、登录与通信组件，单独核对项目引用和交付边界。 | 每批审查变更清单，验证禁用项、依赖和隐私；发布仅含允许的源码、夹具、工具与文档，不带本机资源和报告。 |

优先顺序：主窗口生命周期和数据刷新 → 队伍与后台作业 → 战斗通用调度 → 界面和建议投影 → 录像与独立进程端到端验收。表中记录的是本地源码进度，不是公开版盘点或整行验收结果。每批单独构建和对照，全部完成后统一提交和推送。

## 方案与窗口生命周期

- 队伍刷新仅在当前窗口和连接仍有效时更新面板。保存方案先按账号取得队伍，按槽位升序记录；读取装备后和覆盖确认后重新核对账号、对战状态、物种与捕获时间。装备读取失败仍允许保存宠物，成功提示标明未记录装备。恢复装备只对同账号下匹配个体的槽位执行，未找到时沿用原有跳过行为。
- 方案保留旧 `TeamConfig.json` 路径、顺序和可选装备字段。新增、覆盖、重命名、删除先写同目录临时文件，替换成功再更新内存。导入只在本地文件不存在时尝试；本地文件损坏不自动导入或覆盖。
- 启动先订阅快照再启动观察器；关闭时释放窗口持有的回调。窗口缩放策略和卡片几何不写战斗状态。`WindowStartupChecks` 仅检查静态调用点和顺序；`HoverAnimationChecks` 使用离线控件验证按钮销毁、主题重复应用、浮动和归位，不代替实机拖动。
- 带宠最多六只，换入前后核对队伍并区分部分完成。装备操作与方案装载互斥，每次卸装或穿戴前重新核对账号、槽位、物种和捕获时间。培养的数值判定和操作执行分开。例程在租约准备好后进入忙碌状态，恢复失败也必须在 `finally` 释放状态；模拟异常不代表服务器已实际恢复。
- `HealDescription` 先识别精力回复，排除仅限定候选人血量的 PP 描述。`HealPolicy` 单独处理 PP 门槛、预治疗封顶、阵亡和在场排除、额外目标去重；百分比最低、当前精力最低和上限最低不可互换。

- 普通微操按物种与捕获时间恢复个体，只有当前选项缺少捕获时间时才按同物种同槽位匹配。宠物或技能消失时禁止自动改选其他目标。刷新抛错或返回失败任务时，旧版异常逃逸并锁住按钮；新版允许重新刷新，禁用过期技能。`MicroOperationFormChecks` 对照正常路径，故障路径分别断言两种行为。专用流程独立核对技能、PP 和限制条件。
- 征召界面只发出选择意图，`RecruitBoard.Apply` 先核对阶段、轮次、编号、重复、互斥及魔力预留，成功后才推进。`BanPickFormChecks` 使用合成候选列表和假回调验证取消、发送失败与完成顺序，不代表两台客户端已联机验收。

## 资料与图片生命周期

- 待重启切换与手动更新分开。`next` 或 `current` 的清单版本不兼容时保留目录；候选校验或条数策略不通过时隔离 `next`。验证通过才移动 `current`，可加载的旧目录成为 `prev`，损坏目录单独隔离。只有实际恢复旧目录后才报告 `RolledBack`；首次切换失败或恢复失败报告 `Rejected`。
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
4. `CombatRound.Settle` 先取经验快照，再调用单次 `Settlement.Run`：关闭旧回合、补齐入场、观察规则、解析换宠、投影出招、处理致盲与死亡、按序播报。结算成功才记录经验。下一决策必须刷新所有机制，不用短路布尔表达式跳过后续更新。
5. 新代码先放 `Core/Combat/State`，由 `SpiritState`、`BattleState` 兼容旧接口。拟按 `Settlement`（证据和次序）、`Rules`（公共规则及专属机制）、`Projection`（展示与建议输入）逐步迁移。有实际调用和测试后再建目录，不提前制造空接口。

## 战斗子系统已切换的部分

| 批次 | 对应需求 | 边界与验证 |
|---|---|---|
| 1 | B05 | `SkillPpState` 统一四槽确认掩码、估算、预扣、修正和深拷贝。保留 `Pps` 数组兼容直接写入。`PpMigrationChecks` 比较两版；不改 B06 的技能特例和回包优先级。 |
| 2 | B08 | `FieldWeather` 统一有效期与 `ActiveId`、`DisplayId`。状态保留原始字段和复制行为，内部评分仍可见有效的 100，展示与 AI 投影隐藏。`WeatherMigrationChecks` 分别验证两版。 |
| 3 | B01–B04、B06 | 已切换 `CombatRound.ReceiveReport` 分片入口、`FightBlockOccurrenceTracker` 按次去重和 `PpSettlementLedger` 对账。未把各专属消耗公式合并成通用扣费。 |
| 4 | B07、B09–B15 的部分规则 | 已将霜刺与冰龙资源规则拆至 `Core/Combat/Rules/Pets`，`CombatModel` 负责阵营、出招资格和数据目录适配。其他专属规则仍需逐项核对。 |
| 5 | B01–B07、V03 | `CombatRound.Entries`、`Settlement`、`Readout` 和 `Rendering` 分别维护换宠证据、结算顺序、只读结果和播报。对照 720 回合、60 次重复回报、15 次换宠的 1,635 份流水线快照。 |
| 6 | B01–B04 | `CombatSession` 封装通知 FIFO、同步重入和动画完成事件。保留 `Model.ApplyRound` 独立入口，不二次运行 `CombatRound`。`CombatSessionChecks` 验证 13 组状态及事件行为。 |
| 7 | V01、A02 | 同一轮卡片组装共用显示配置，技能和治疗目标不需要创建窗口。建议同回合补充局面时复核已有答案，跨回合取消旧请求，完成时再次检查请求身份。 |
| 8 | B03、B07、B09、V03 | `CombatRules.GangQi` 按动作顺序读取血量、换宠及复活证据，先记齐运时长再转移罡气。`GuardRulesChecks`、`GangQiChecks` 分别对照防控状态与罡气。 |
| 9 | B07、V03 | `ControlGuard` 负责替换、暂停、文本识别与摘要。`GuardConditionalRules` 根据完整队伍和属性算持续时间。`SummaryGuardTracker` 只维护展示依据，不补写实际防控。 |
| 10 | B03、B07 | `ImplicitContinuationCatalog` 分离续段分类、触发证据和结算窗口。双窗口保持原顺序；技能固定时长不随通用目录变化。`ImplicitCatalogChecks` 对照技能和掩码，`ImplicitLifecycleChecks` 核对重复结算、换宠、通知与重开。 |
| 11 | B03、V03 | `ExplicitContinuationMechanics` 区分本轮首个行动、本次回报读数和跨轮周期。仅跟踪 1097、1693、1750、2817；1750 单独处理换下、阵亡和永久通知。`ExplicitContinuationChecks` 和 `BroadcastLifecycleChecks` 对照公开读数及播报。 |

新回合重置防控动作与中断记录，同回合追加证据不清空。纯结束包跳过普通倒计时，仍需同步思维跳跃和永久分支。确认零回合和未定时长不可互换；仅有免疫证据而无确切时长时不显示猜测数字。`ControlGuardChecks`、`GuardInterruptionChecks` 与 `SummaryGuardChecks` 分别检查规则、场上阵亡与显示依据。流水线快照按类型和旧字段名对齐重命名后的值，不忽略字段，不修改存档基线。

## 录像与录屏

- 回放导出先核对三份临时文件，依次发布说明、时间轴和 MP4。遇到异常或取消时逆序恢复；恢复未成功的备份保留供检查。这是进程内失败补偿，不是跨文件原子提交，不保证突然断电后的恢复。
- 对局录屏只写单个 MP4，不需要回放的附属文件。`GameForm.Recording` 管理开关、对局身份、最小化和结束通知；`RecordingPolicy` 与 `RecordingTimeline` 计算尺寸、帧号和容量余量。暂停期间不写帧，恢复后沿用实际经过时间。原生画面采集和编码与策略测试分开。
- `RecordingStorage.Merge` 仅覆盖当前窗口已改的字段，重新校验两个目录不得互相包含。迁移要求旧配置未被其他窗口修改。清理只枚举指定目录中的自动 MP4，按写入时间和文件名排序；必须独占打开才可删除，默认目录之外不清理缺少 GUID 的旧式文件。

## 离线验证与回退

先用完整的 Windows 开发环境保存两份不同目录的构建（含 `Mimi.dll` 与依赖），不要覆盖旧版。只使用本机可信构建。以下脚本从临时目录运行检查，任一测试失败或对照不一致即返回非零；默认不读取玩家记录。需要 .NET 8 SDK、Windows 桌面运行时、Python 3 和项目所需的本地依赖。

```powershell
py -3 tests/Test-ModuleMigration.py $oldDirectory $newDirectory
py -3 tests/Test-ModuleMigration.py $oldDirectory $newDirectory --records $records
```

脚本对比两版桌面刷新、回放核心、回放库、血量、资料更新、目录切换、图鉴与位图缓存结果。回放核心只排除因新版入口增加而变化的断言总数，仍逐项检查观测。两版分别运行 `TeamOrderChecks`，覆盖排序、旧方案和文件操作，新版另查写入失败后的内存一致性、账号、槽位和装备归属。新版另跑内存控制、活动文件保护、按钮销毁、热重载和图标路径检查。PP 和天气可选取本地样本。临时文件只含合成用例及测试输出。不要用这些结果替代真机 Flash、实际热键、登录、多窗口和完整视频导出的验收。

两版需带相同的 `data` 图鉴。`HealPolicyChecks` 比较技能说明和合成队伍的目标，`BattleCardProjectionChecks` 对照技能、PP 和治疗标记。`RoutineCleanupChecks` 从当前工作区源码提取两个例程编译，使用假对象注入 13 组故障，不是对两份 DLL 的比较。`RecordingPolicyChecks`、`RecordingStorageChecks --merge` 与 `VideoPublicationChecks` 仅检查新版；不启动录屏、不操作游戏窗口。建议生命周期另由 `CombatRecoveryChecks --advice` 使用模拟结果验证。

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
- 分批保留可回退的本地基线，异常时复核差异并重建。统一提交时只纳入通过测试的源码、测试及文档；本地记录、目录和二进制不入库。不改持久化格式，不要求用户删除配置或对局记录。
