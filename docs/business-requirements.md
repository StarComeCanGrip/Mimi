# Mimi 业务需求与验收清单

基线为公开提交 `3fe7b53` 及对应的本地完整工程。按用户能观察到的结果划分，而不是按类名推断功能是否可用。下表为静态盘点和迁移验收要求，不表示已逐项实机验收。文件名默认在 `src/Mimi/MxClient` 下查找；战斗规则位于 `Core/Combat`，界面位于 `UI`。另见[依赖与迁移路线](migration-architecture.md)。

## 启动、游戏与桌面

| 编号 | 业务要求和验收条件 | 入口或依据 |
|---|---|---|
| H01 | 启动进入本地版主界面；已有配置升级后也只自动展示一次致谢。学习声明、许可、帮助、致谢可重开。 | `ApplicationStartup`、`GameForm.Help`、`AcknowledgmentsForm` |
| H02 | 登录页、扫码入口、账号切换和游戏加载分阶段处理；刷新重登可恢复，失败显示所在阶段。不得把本机账号配置写入源码或诊断样本。 | `GameForm.Account`、`GameForm.Login`、`GameForm.Loading`、`QrCodeLoginForm` |
| H03 | 保留 Flash 容器、页面桥接、窗口焦点、缩放、场景列表、房间切换、场景跳转、返回与应急操作。切换场景不得遗留上一场战斗状态。 | `ClientSurfaceForm`、`FlashEventSink`、`JsBridge`、`SceneListForm`、`EmergencyActionsForm` |
| H04 | 经典和紧凑布局切换应保留选中功能；紧凑隐藏娱乐与回放底栏项，另从常用操作进入完整页面。扩展面板可收起。 | `GameForm.Features`、`CommonActionsPanel`、`UI/Layout` |
| H05 | 播报、双方队伍总览可分离或合并到右侧；突出在场和阵亡宠物。打印调用当前页面并允许取消。 | `GameForm.MergedWindows`、`TeamBattleOverviewForm`、`GameForm.Printing` |
| H06 | 主题、壁纸、亮度、剧院背景、渲染后端、目标帧率、流畅策略、缩放及音乐开关按设置恢复。回放变速不能影响实战。 | `GameForm.Theme`、`GameForm.Music`、`GeneralSettingsPanel`、`UI/Wallpaper`、`Core/Audio` |
| H07 | 多开上限按现有说明为四窗；关闭单窗要释放其计时器、后台工作和资源，不影响其他窗口。验证关闭中断及重复关闭。 | `GameForm.Lifetime`、`GameForm.BackgroundTasks`、`GameForm.ResourceLifecycle` |
| H08 | 提供缓存清理、旧指南缓存修复、资源清理、内存优化和诊断导出。限定清理目标，失败可重试；图片异步缓存，失败退避，不阻塞绘制。 | `Core/Behavior`、`Core/Resources`、`Core/Diagnostics`、`GameForm.ResourceLifecycle` |

## 资料、队伍与辅助操作

| 编号 | 业务要求和验收条件 | 入口或依据 |
|---|---|---|
| D01 | 宠物、技能、技能说明、血脉、道具、战斗道具、天气按表读取。外置同名表优先，缺表回退内置；坏 JSON 指出具体文件，不静默覆盖。 | `DataStore`、`CombatCatalog`、`Core/Data/Update` |
| D02 | 手动更新先暂存、回读校验七表与清单，成功后备份、交换、热重载。待重启切换保留不兼容版本，隔离坏目录，准确报告是否恢复。保留无关文件；验证并发互斥、取消、交换失败恢复。 | `GameForm.DatabaseUpdate`、`UpdateService`、`CombatTableWriter`、`DataStore.Promotion` |
| P01 | 阵容方案支持预览、保存、重命名、删除、装载和一键入库；兼容未记录装备的旧方案。异步保存不得串号、串宠；写入失败时内存与原文件不变。 | `GameForm.TeamPlans`、`GameForm.TeamOperations`、`TeamPlanStore`、`TeamPlanSnapshot`、`TeamCarryRunner` |
| P02 | 按范围选择、穿戴及批量卸装；恢复阵容时按方案决定是否穿戴。目标变动、取消或失败后重新核对队伍与库存。 | `EquipmentManagementForm`、`EquipRunner` |
| P03 | 保留亲密培养、天赋改造、努力分配和宠物技能资料；切换账号或宠物后不得沿用上个目标。 | `GameForm.Pets`、`GameForm.Intimacy`、`SpiritTrainRunner`、`PetSkillCache` |
| P04 | 保留战后自动回血选项、压防控、压精力、自定义压血、1 HP、压 PP、微操及计划编辑。验证战斗、匹配、回放和其他例程的互斥，取消后恢复界面。 | `HealPolicy`、`GameForm.BattleRoutines`、`GameForm.HealthPressure`、`GameForm.OneHpPressure`、`MicroOperationAssistantForm` |
| P05 | 娱乐入口单独核对模拟对战、征召、动画简化、在线时长校准、返回上个场景和保留登录的房间退出；不能把占位按钮当作已实现操作。 | `GameForm.Entertainment`、`BattleSimulationPanel`、`RecruitBoard`、`BanPickForm` |

## 对战状态与规则

| 编号 | 业务要求和验收条件 | 入口或依据 |
|---|---|---|
| B01 | 开局区分阵营、战斗代次、双方各六个队伍位置和各四个技能槽。首发、替补、未知技能、镜像物种及同物种不同槽要独立。 | `CombatRound.Start`、`BattleState`、`SpiritState` |
| B02 | 迟到旧回合不回滚；同回合新证据可补齐。分片只合并尾首重叠，区分重复包和同包内真实重复攻击。 | `CombatRound`、`FightBlockOccurrenceTracker`、`FightSettlementContext` |
| B03 | 主动出招、附带效果、续招、换宠、未命中、暴击与阵亡分开记；保留攻击顺序、先后手、技能盲及回合末补结算。 | `CombatEventCollector`、`ContinuationMechanics`、`ExplicitContinuationMechanics`、`ImplicitContinuationTracker` |
| B04 | 跟踪当前/最大精力、护盾、伤害与回复事件。区分场上/场下、固定/百分比、禁疗/回复倒置，快照重放不得重复触发死亡。 | `CombatModel`、`HealingBlockMechanics`、`HealingRateWindowMechanics`、`HealingAmountEstimator` |
| B05 | 区分四槽未知、确知、估算与选择后的临时预扣。重复预扣不累加，确认只清对应槽，估算不冒充确知，复制快照后互不污染。 | `SpiritState`、`CombatModel.Pp`、`BattleActionRequestTracker` |
| B06 | 对账顺序涵盖动作确认、整轮 PP 报告和缺报推算。区分单删本回合、单删最近、群删、加耗、免删与不可回复；回 PP 不超过上限，续招不得重复删。 | `CombatModel.Pp`、`SpecialPpPlans`、`PpImmunity`、`ContinuationRefund` |
| B07 | 强化、锁强、异常、免疫、驱逐、技能盲、登场保护、永久与限时防控分别计时。换下、倒下、重登场及下一决策验证到期边界。 | `GuardLifecycleMechanics`、`SkillBlindMechanics`、`GuardConditionalRules`、`CombatRules` |
| B08 | 区分攻击块天气、回合初天气、当前场地。非零场地且结束回合大于当前回合才有剩余；编号 100 不向提示和 AI 局面展示。资料缺失显示编号。 | `BattleState`、`CombatWeather`、`AdviceBoard` |
| B09 | 血脉是否觉醒、是否已公开和当前资源分开。己方/敌方及标记来源不能混淆；关闭显示只改视图，不清状态。 | `BloodRules`、`SpeciesBloodlineCatalog`、`BloodlineDisclosurePolicy`、`TalentDisplayMark` |
| B10 | 霜刺 3448：每次登场首招先按 `1 + 对手正强化级数之和` 分配剑气或剑意；剑气敌方合计上限 6，已满时转移存活替补各一层。剑意上限 6，换下清除。 | `FrostSwordRules`、`FrostSwordSkillDisplay` |
| B11 | 霜刺 12 速由自身剑意判必中，首段单删本回合 3 PP；两段或三段要区分，第三段奖励只结一次。15 速区分转换与阵亡重置，11 速区分场下阵亡印记转移与全队伤害。 | `FrostSwordRules.TrackCombo`、`ObserveFrostSwordConversion`、`OnFrostSwordFaint`、`CombatModel.Pp` |
| B12 | 碎镜冰龙王 3447：首发加 6 霜契，场下冰系威力技可积累；8 速保留已有冰霜并再积累，下次登场才消耗冰霜。10 速超过 12 层时回首格，提示核对 8→10 而非强制插入 15。 | `FrostDragonRules`、`FrostDragonSkillDisplay` |
| B13 | 帽兜小玉 3431：帽、衣、鞋跟随实际持有方，技能条件、删 PP 与续航对应显示；泷景 3380：灵能、灵露、驱逐次数、免驱逐、可替补和回 PP 分开判断。 | `XiaoyuSkillDisplay`、`LongjingSkillDisplay`、`PetBattleMarks` |
| B14 | 阴阳 2/2 保留至匹配主动技能；灵芽全队授予与灵露上限、数据演算及加鲁鲁耗弹需要覆盖重复回包、零资源和结算超时。 | `YinYangChecks`、`LingYaChecks`、`DataComputationMechanics`、`GaruruMissileMechanics` |
| B15 | 其他专属规则按机制逐项迁移，不凭显示名合并。包括共鸣、怒火、折射、回溯、望月、双生冰、魂链、守护、印记归属与场地资源。完整实现索引见下方。 | `RuleBook`、`CombatRules`、`Core/Combat/Rules/Pets` |

## 战斗显示、建议与经验

| 编号 | 业务要求和验收条件 | 入口或依据 |
|---|---|---|
| V01 | 双方卡片展示精力、护盾、PP、技能、异常、血脉、强化与标记。头像、计数、悬停说明、播报摘要保留设置键、别名、分组和顺序。 | `GameForm.PetCards`、`GameForm.CardMarks`、`BattleDisplayOptionCatalog`、`BattleMarkGroupCatalog` |
| V02 | 联动提示位于对应技能上方，多行显示，满足的条件单独高亮。核对分辨率、缩放、文字裁切、遮挡与连续刷新，不在绘制时推进状态。 | `GameForm.BattleDisplay`、`SkillCondition`、`BattlePetCardRenderer`、`UI/Rendering` |
| V03 | 播报支持连段、隐式结算、防控、阵亡和双方摘要；计数、命中统计、延迟与卡秒提示区分未知值。 | `BattleBroadcast`、`BattleReportForm`、`SkillAccuracyStatisticsForm`、`RoundDelayMonitor` |
| A01 | 推荐关闭、本地、AI 三态同步两个入口。区分敌我确认与估算 PP、防控余量、范围和附带伤害。比较留场、换入承伤与控制、全队克制点、换子和波及收益。保留速度、增减伤、天气、发育和斩杀风险判断。AI 随请求加载内置 `mimi-battle-turn` Skill，不扫描个人技能或历史战绩。 | `BattleAdvisor`、`BattleForecast`、`AdviceControl`、`AdviceGuard`、`AdviceStrategy`、`BattleMatchup`、`BattleDamageCalculator` |
| A02 | AI 仅本次授权；先本地后异步更新。开局计划可复用，局面补齐不反复请求；换宠、新回合、结束、关闭时丢弃过期建议。超时、非法选项或失败回退。 | `AdviceSession`、`AdviceBoard`、`CodexBattleAdvisor`、`AdviceConsole` |
| A03 | 默认手动。单步仅执行当前建议一次。AI 联动经确认后在当前窗口跨局保持，每局结束清除预约并等待手动开局。可随时停止，最小化暂停点选。每回合最多一次普通行动，阵亡补位按阵亡槽位单独去重。回放、例程、估算 PP 等不可执行。 | `GameForm.AdviceActions`、`AdviceActionGate` |
| A04 | 仅已启用且正常收到结算的实时玩家对局入本地经验库；区分胜、负、逃跑、未知。保留换宠、主动/续招、前后快照、估算值。不含身份、原始通信或自动上传。 | `BattleExperienceSession`、`BattleExperienceStore`、`RecordingStorageSettingsForm` |

## 回放、录制与分发

| 编号 | 业务要求和验收条件 | 入口或依据 |
|---|---|---|
| R01 | 对局录制总开关固定开启，按天梯、系别、自由、野怪/NPC 分类选择。账号隔离，本地历史、战绩、搜索、JSONL 导入导出、坏文件提示和战报导出分别验收。 | `BattleRecordingPanel.Layout`、`ReplayAccountStorage`、`BattleRecordingReader`、`BattleReportDocxExporter` |
| R02 | 支持普通战报和游戏画面回放，镜像、暂停、回合快进、宠物/特效简化。画面卡住可从对应回合续播战报；回放不得触发实时操作或经验落库。 | `GameForm.InGameReplay`、`GameForm.ReplayPlayback`、`ReplayPerspectiveTransformer` |
| R03 | 屏幕录像配置帧率、分辨率和存储；完成后可导出、打开目录、丢弃。另可从对局记录直接生成无声视频，缺资源、取消及进程异常要可恢复。 | `GameRecorder`、`RecordingCompletionForm`、`GameForm.ReplayVideoExport`、`ReplayVideoWorker`、`content/replay-video` |
| R04 | 回放与录屏路径分开。改路径只影响新文件；迁移核对后才可清理原件，容量策略避开活动文件；经验库不参与迁移或清理。 | `RecordingStorage`、`RecordingStorageMigrator`、`GameForm.ReplayLibrary` |
| X01 | 运营方验证、心跳、聊天、云查询、上传、同步、自动更新和远程停用维持关闭。官方游戏、手动资料更新及授权推荐不是同一通道。 | `LocalTestPrivacy`、`Core/Server`、`Core/Chat`、`Core/Update` |
| X02 | 改模策略关闭；查询助手、外观助手、社群、折叠顶栏隐藏。定格状态、体验改进等占位不列入功能交付。旧帮助文本不作为启用证据。 | `ClientFeaturePolicy`、`GameForm.Features`、`BattleSimulationPanel` |
| X03 | 历史车队、农场、回影档案和旧服务模型保留隔离；仅有源码不代表当前有可达入口。重新接入须独立确认。 | `Core/Motorcade`、`Mimi/Huiying`、`Core/Replay/Archive` |
| X04 | 公开源码与本机可运行包分开。保留来源和许可说明；不提交私有运行资源、凭证、证书、账号、日志、数据库、对局文件或二进制。 | `README.md`、`docs/许可与来源说明.md`、`PrivacyChecks` |

## 核查方法与未决项

在仓库根目录运行下列命令可追踪实际入口，而不依赖手写列表随版本更新。基线 `Core/Combat` 共 336 个 C# 文件，其中 53 个以 `Mechanics.cs` 结尾；并非 53 只宠物，部分机制共享，另有 `CombatModel` 分部类与目录表。

```powershell
rg --files src/Mimi/MxClient/Core/Combat -g '*Mechanics.cs' -g 'CombatModel*.cs' -g '*Catalog.cs'
rg -n 'AddPetMark\(|AddOption\(|AddToggle\(' src/Mimi/MxClient/Core/Combat/BattleAssistant/BattleDisplayOptionCatalog.cs
rg --files src/Mimi/MxClient/UI -g '*Panel*.cs' -g '*Form*.cs'
rg --files tests tools -g '*.csproj'
```

对具体技能数值、对战时序和 UI 流畅度，静态清单只能确定待验收项。历史说明、旧单测和技能文本冲突时保留反例，先补独立断言再改行为。不能用旧版输出相同证明游戏规则正确，也不能用经验快照证明原始结算无误。
