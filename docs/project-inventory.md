# 项目模块盘点

范围为 `src` 下三个项目的 `.cs`，排除 `obj`、`bin` 和文件系统链接。行数包含空行及注释，资源模块只计 C#。

| 模块 | 文件数 | 行数 | 最大文件（行数） |
| --- | ---: | ---: | --- |
| Core / Audio | 2 | 314 | `src/Mimi/MxClient/Core/Audio/SessionMute.cs`（248） |
| Core / Behavior | 77 | 7016 | `src/Mimi/MxClient/Core/Behavior/Cache/PetSkillCache.cs`（661） |
| Core / Chat | 6 | 1389 | `src/Mimi/MxClient/Core/Chat/ChatSession.cs`（942） |
| Core / Combat / Advice | 22 | 3364 | `src/Mimi/MxClient/Core/Combat/Advice/Providers/CodexBattleAdvisor.cs`（462） |
| Core / Combat / Automation | 36 | 5071 | `src/Mimi/MxClient/Core/Combat/Automation/Plans/BattlePlanRecorder.cs`（799） |
| Core / Combat / BattleAssistant | 21 | 4375 | `src/Mimi/MxClient/Core/Combat/BattleAssistant/TalentMarkDisplayPolicy.cs`（920） |
| Core / Combat / Catalog | 16 | 1763 | `src/Mimi/MxClient/Core/Combat/Catalog/SpeciesBloodlineCatalog.cs`（567） |
| Core / Combat / Events | 18 | 1199 | `src/Mimi/MxClient/Core/Combat/Events/SkillCastEvent.cs`（168） |
| Core / Combat / Forecast | 11 | 1867 | `src/Mimi/MxClient/Core/Combat/Forecast/BattleForecast.cs`（580） |
| Core / Combat / History | 5 | 773 | `src/Mimi/MxClient/Core/Combat/History/BattleWatcherFileReader.cs`（259） |
| Core / Combat / Matchmaking | 12 | 1341 | `src/Mimi/MxClient/Core/Combat/Matchmaking/LadderMatchRetryPolicy.cs`（310） |
| Core / Combat / Protocol | 35 | 3219 | `src/Mimi/MxClient/Core/Combat/Protocol/CombatModeWire.cs`（912） |
| Core / Combat / Recruitment | 4 | 586 | `src/Mimi/MxClient/Core/Combat/Recruitment/RecruitWire.cs`（264） |
| Core / Combat / Reporting | 17 | 7722 | `src/Mimi/MxClient/Core/Combat/Reporting/BattleBroadcast.cs`（6707） |
| Core / Combat / Rules | 126 | 106996 | `src/Mimi/MxClient/Core/Combat/Rules/Continuation/ImplicitContinuationTracker.cs`（7323） |
| Core / Combat / Session | 11 | 914 | `src/Mimi/MxClient/Core/Combat/Session/BattleRecovery.cs`（257） |
| Core / Combat / Settlement | 8 | 2367 | `src/Mimi/MxClient/Core/Combat/Settlement/FightSettlementContext.cs`（1292） |
| Core / Combat / Simulation | 29 | 5582 | `src/Mimi/MxClient/Core/Combat/Simulation/BattleSimulation.RosterMoves.cs`（671） |
| Core / Combat / State | 14 | 5738 | `src/Mimi/MxClient/Core/Combat/State/CombatModel.cs`（3942） |
| Core / Combat / Teams | 8 | 959 | `src/Mimi/MxClient/Core/Combat/Teams/BloodGiftWire.cs`（229） |
| Core / Combat / Tools | 17 | 1779 | `src/Mimi/MxClient/Core/Combat/Tools/ResistSwapRefreshGate.cs`（314） |
| Core / Data | 12 | 965 | `src/Mimi/MxClient/Core/Data/CombatTableBuilder.cs`（410） |
| Core / Data / Update | 20 | 2699 | `src/Mimi/MxClient/Core/Data/Update/AngelUpdateClient.cs`（1110） |
| Core / Diagnostics | 19 | 5478 | `src/Mimi/MxClient/Core/Diagnostics/Performance/PerformanceHistoryStore.cs`（904） |
| Core / Live | 3 | 1446 | `src/Mimi/MxClient/Core/Live/LiveRunner.cs`（863） |
| Core / Media | 10 | 1308 | `src/Mimi/MxClient/Core/Media/GameRecorder.Native.cs`（430） |
| Core / Motorcade | 11 | 1895 | `src/Mimi/MxClient/Core/Motorcade/MotorcadeAuto.cs`（745） |
| Core / Net | 47 | 19352 | `src/Mimi/MxClient/Core/Net/Relay/AdfRelay.cs`（3861） |
| Core / Pet | 52 | 6211 | `src/Mimi/MxClient/Core/Pet/Training/SpiritTrainCredentialsScanner.cs`（973） |
| Core / Privacy | 1 | 32 | `src/Mimi/MxClient/Core/Privacy/LocalTestPrivacy.cs`（32） |
| Core / Replay | 21 | 5259 | `src/Mimi/MxClient/Core/Replay/Archive/HuiyingProfileCollector.cs`（1362） |
| Core / Server | 45 | 13536 | `src/Mimi/MxClient/Core/Server/Identity/MimiServerLicense.cs`（1457） |
| Core / Sniff | 8 | 10762 | `src/Mimi/MxClient/Core/Sniff/BattleWatcher.cs`（5492） |
| Core / Update | 7 | 2749 | `src/Mimi/MxClient/Core/Update/AutoUpdate.cs`（1151） |
| Core / 基础 | 6 | 1015 | `src/Mimi/MxClient/Core/AppConfig.cs`（542） |
| UI / AI | 7 | 1026 | `src/Mimi/MxClient/UI/AI/GameForm.AdviceActions.cs`（335） |
| UI / Audio | 3 | 363 | `src/Mimi/MxClient/UI/Audio/GameForm.Music.cs`（170） |
| UI / Automation | 8 | 3118 | `src/Mimi/MxClient/UI/Automation/BattlePlanEditorForm.cs`（1844） |
| UI / BattleAssistant | 38 | 13205 | `src/Mimi/MxClient/UI/BattleAssistant/Rendering/BattlePetCardRenderer.cs`（1730） |
| UI / Community | 4 | 2474 | `src/Mimi/MxClient/UI/Community/MotorcadeManagementForm.cs`（1389） |
| UI / Controls | 34 | 5898 | `src/Mimi/MxClient/UI/Controls/FlashActiveXHost.cs`（782） |
| UI / Dialogs | 6 | 2086 | `src/Mimi/MxClient/UI/Dialogs/ReleaseNotesForm.cs`（679） |
| UI / Layout | 12 | 1609 | `src/Mimi/MxClient/UI/Layout/ClientControlLayoutDefaults.cs`（664） |
| UI / Login | 6 | 1871 | `src/Mimi/MxClient/UI/Login/GroupVerificationForm.cs`（715） |
| UI / Main | 19 | 2309 | `src/Mimi/MxClient/UI/Main/GameForm.Loading.cs`（357） |
| UI / Pets | 15 | 6330 | `src/Mimi/MxClient/UI/Pets/TeamManagementPanel.cs`（2980） |
| UI / Rendering | 14 | 1335 | `src/Mimi/MxClient/UI/Rendering/HoverAnimationPainter.cs`（197） |
| UI / Replay | 11 | 3797 | `src/Mimi/MxClient/UI/Replay/LocalBattleHistoryForm.cs`（1102） |
| UI / Settings | 15 | 7660 | `src/Mimi/MxClient/UI/Settings/Resources/ResourceReplacementForm.cs`（1359） |
| UI / Theming | 12 | 4447 | `src/Mimi/MxClient/UI/Theming/ClientThemeManager.cs`（1333） |
| UI / Wallpaper | 6 | 1992 | `src/Mimi/MxClient/UI/Wallpaper/VideoWallpaperPlayer.cs`（621） |
| UI / 主窗口与启动 | 3 | 48678 | `src/Mimi/MxClient/UI/GameForm.cs`（44613） |
| 启动 | 4 | 4613 | `src/Mimi/MxClient/Startup/ApplicationStartup.cs`（4367） |
| 安全项目 | 90 | 13634 | — |
| 应用 / Deobfuscation | 11 | 6022 | `src/Mimi/Mimi/Deobfuscation/EmbeddedAssemblyResolver.cs`（2815） |
| 应用 / Editions | 1 | 8 | `src/Mimi/MxClient/Editions/EditionInfo.cs`（8） |
| 应用 / Huiying | 28 | 2506 | `src/Mimi/Mimi/Huiying/ArchiveSummary.cs`（168） |
| 应用 / Interop | 6 | 1055 | `src/Mimi/MxClient/Interop/ImportAddressTableHook.cs`（430） |
| 应用 / 项目属性 | 1 | 20 | `src/Mimi/Properties/AssemblyInfo.cs`（20） |
| 独立进程 / ReplayVideoWorker | 2 | 69 | `src/ReplayVideoWorker/NativeVideoMuxer.cs`（68） |
| 资源 / Core.Resources | 18 | 4103 | `src/Mimi/MxClient/Core/Resources/BattleMarkImageResources.cs`（1008） |

覆盖核对：模块合计 **1131** 个文件 / **377269** 行，`src` 独立枚举 **1131** 个文件，文件集合一致性检查**通过**。

## 主程序跨模块引用线索

括号内是命中目标的源文件数，每个文件对同一目标只计一次。Roslyn 按名称匹配类型和委托，跳过 `using`、本模块、跨模块同名声明。未做语义绑定，同名成员可能误报；别名、隐式类型、条件编译、跨模块 partial 类型和传递依赖可能漏计。独立进程和安全项目只计规模。

| 来源 | 目标（命中文件数） |
| --- | --- |
| Core / Audio | Core / Replay（1） |
| Core / Behavior | Core / Combat / Rules（3）、Core / Combat / Protocol（2）、Core / Combat / State（2）、Core / Replay（2）、Core / Combat / Teams（1）、Core / Diagnostics（1）、Core / Update（1）、Core / 基础（1）、UI / Pets（1）、应用 / Deobfuscation（1） |
| Core / Chat | Core / Server（1） |
| Core / Combat / Advice | Core / Combat / State（15）、Core / Combat / Rules（14）、Core / Combat / Catalog（13）、Core / Combat / Forecast（11）、Core / Combat / Simulation（7）、Core / Update（6）、Core / Behavior（3）、Core / Combat / Reporting（3）、Core / Replay（3）、Core / Combat / Protocol（2）、Core / Diagnostics（2）、Core / Motorcade（1） |
| Core / Combat / Automation | Core / Combat / Teams（10）、Core / Combat / Protocol（8）、Core / Combat / Rules（4）、Core / Replay（4）、Core / Combat / Catalog（3）、Core / Combat / State（2）、Core / Combat / Tools（2）、Core / Combat / Session（1）、Core / Combat / Simulation（1）、Core / Net（1）、Core / Pet（1）、Core / Sniff（1） |
| Core / Combat / BattleAssistant | Core / Combat / Rules（6）、Core / 基础（5）、Core / Combat / Catalog（4）、Core / Combat / State（3）、Core / Replay（3）、Core / Combat / Teams（2）、Core / Motorcade（2）、应用 / Deobfuscation（2）、Core / Behavior（1）、Core / Combat / Reporting（1） |
| Core / Combat / Catalog | Core / Data（3）、Core / Combat / BattleAssistant（1）、Core / Combat / Forecast（1）、Core / Combat / Rules（1）、Core / Combat / State（1）、Core / Update（1）、Core / 基础（1） |
| Core / Combat / Events | Core / Combat / Protocol（10）、Core / Combat / State（3）、Core / Combat / BattleAssistant（1）、Core / Combat / Reporting（1）、Core / Combat / Rules（1） |
| Core / Combat / Forecast | Core / Combat / State（9）、Core / Combat / Catalog（7）、Core / Combat / Rules（6）、Core / Combat / Advice（4）、Core / Combat / Reporting（2）、Core / Combat / Simulation（2）、Core / Behavior（1）、Core / Combat / BattleAssistant（1）、Core / Combat / Session（1）、Core / Combat / Teams（1）、Core / Update（1） |
| Core / Combat / History | Core / Combat / Protocol（3）、Core / Combat / Rules（3）、Core / Combat / Reporting（2）、Core / Combat / State（2）、Core / Replay（2）、Core / Behavior（1）、Core / Combat / Advice（1）、Core / Combat / Catalog（1）、Core / Combat / Forecast（1）、Core / Combat / Settlement（1）、Core / Combat / Simulation（1）、Core / Motorcade（1）、Core / 基础（1）、UI / BattleAssistant（1）、资源 / Core.Resources（1） |
| Core / Combat / Matchmaking | Core / Server（3）、Core / Combat / Reporting（1）、Core / Combat / State（1）、Core / Net（1）、Core / Update（1）、应用 / Deobfuscation（1） |
| Core / Combat / Protocol | Core / Combat / Catalog（5）、Core / Combat / State（5）、Core / Combat / Forecast（2）、Core / Combat / Reporting（2）、Core / Combat / Settlement（1）、Core / Net（1） |
| Core / Combat / Recruitment | Core / Replay（1） |
| Core / Combat / Reporting | Core / Combat / Catalog（3）、Core / Combat / State（3）、Core / Combat / Protocol（2）、Core / Combat / Rules（2）、Core / Replay（2）、Core / Behavior（1）、Core / Combat / Advice（1）、Core / Combat / BattleAssistant（1）、Core / Combat / Events（1）、Core / Combat / Forecast（1）、Core / Combat / Settlement（1）、Core / Update（1）、UI / BattleAssistant（1） |
| Core / Combat / Rules | Core / Combat / State（82）、Core / Combat / Protocol（78）、Core / Combat / Catalog（61）、Core / Combat / BattleAssistant（46）、Core / Update（26）、Core / Combat / Reporting（21）、Core / Combat / Settlement（16）、Core / Behavior（10）、Core / Combat / Events（10）、Core / Replay（10）、Core / Combat / Forecast（8）、Core / Combat / Advice（3）、应用 / Deobfuscation（3）、Core / Combat / Session（2）、Core / Combat / Teams（2）、Core / Combat / Automation（1）、Core / Combat / History（1） |
| Core / Combat / Session | Core / Combat / Protocol（3）、Core / Combat / Catalog（2）、Core / Combat / Events（2）、Core / Combat / State（2）、Core / Combat / Automation（1）、Core / Diagnostics（1）、Core / Motorcade（1）、Core / Net（1）、Core / Update（1）、Core / 基础（1） |
| Core / Combat / Settlement | Core / Combat / Rules（6）、Core / Combat / Protocol（5）、Core / Combat / State（5）、Core / Update（5）、Core / Combat / Events（4）、Core / Combat / Reporting（4）、Core / Combat / Catalog（2）、Core / Combat / Simulation（2）、Core / Behavior（1）、Core / Combat / Advice（1） |
| Core / Combat / Simulation | Core / Combat / State（24）、Core / Combat / Rules（20）、Core / Combat / Catalog（16）、Core / Update（15）、Core / Combat / Advice（14）、Core / Replay（13）、Core / Combat / Forecast（9）、Core / Behavior（6）、Core / Combat / Protocol（6）、Core / Combat / History（5）、Core / Combat / BattleAssistant（2）、Core / Combat / Reporting（1）、Core / Server（1） |
| Core / Combat / State | Core / Combat / Rules（9）、Core / Update（7）、Core / Combat / Protocol（5）、Core / Combat / Catalog（4）、Core / Combat / Forecast（4）、Core / Combat / Reporting（4）、Core / Behavior（2）、Core / Combat / BattleAssistant（2）、Core / Combat / Session（2）、Core / Combat / Advice（1）、Core / Combat / Events（1）、Core / Combat / Settlement（1）、Core / Combat / Simulation（1）、Core / Replay（1） |
| Core / Combat / Teams | Core / Combat / Protocol（4）、Core / Combat / Rules（3）、Core / Combat / Automation（1）、Core / Combat / Reporting（1） |
| Core / Combat / Tools | Core / Combat / Protocol（6）、Core / Combat / Rules（2）、Core / Net（2）、Core / Behavior（1）、Core / Combat / State（1）、Core / Media（1）、Core / Pet（1）、Core / 基础（1） |
| Core / Data | Core / Replay（3） |
| Core / Data / Update | Core / Replay（6）、Core / Data（4）、Core / Combat / Catalog（2）、Core / Privacy（1）、Core / Update（1）、UI / Pets（1） |
| Core / Diagnostics | Core / Replay（7）、Core / Combat / Protocol（4）、Core / Behavior（3）、Core / Combat / Rules（3）、Core / Net（2）、Core / Server（2）、Core / Combat / Session（1）、Core / Privacy（1）、Core / 基础（1）、UI / Dialogs（1）、UI / Pets（1）、启动（1）、应用 / Deobfuscation（1）、应用 / Huiying（1） |
| Core / Live | Core / Media（2）、Core / Combat / Automation（1）、Core / Combat / Catalog（1）、Core / Combat / Events（1）、Core / Combat / Rules（1）、Core / Combat / Session（1）、Core / Combat / State（1）、Core / Diagnostics（1）、Core / Net（1）、Core / Replay（1）、Core / 基础（1） |
| Core / Media | Core / Replay（3）、Core / Combat / Catalog（2）、Core / Combat / History（2）、Core / Combat / Rules（2）、Core / Combat / State（2）、Core / Update（2）、Core / Combat / Protocol（1）、Core / Data（1）、Core / 基础（1） |
| Core / Motorcade | Core / Replay（3）、Core / Combat / Protocol（2）、Core / Diagnostics（2）、Core / Behavior（1）、Core / 基础（1） |
| Core / Net | Core / Combat / Rules（7）、Core / Replay（7）、Core / Combat / Forecast（6）、资源 / Core.Resources（6）、Core / 基础（3）、Core / Behavior（2）、Core / Combat / Protocol（2）、Core / Data（2）、Core / Data / Update（2）、Core / Server（2）、UI / Pets（2）、启动（2）、Core / Combat / Matchmaking（1）、Core / Combat / Reporting（1）、Core / Combat / Teams（1）、Core / Diagnostics（1）、Core / Live（1）、应用 / Interop（1） |
| Core / Pet | Core / Combat / Rules（52）、Core / Combat / Teams（7）、Core / Replay（4）、Core / Combat / Catalog（3）、Core / Combat / Protocol（3）、Core / Behavior（2）、Core / Combat / Matchmaking（2）、Core / 基础（2）、Core / Combat / Automation（1）、Core / Motorcade（1）、资源 / Core.Resources（1） |
| Core / Replay | Core / Combat / Protocol（10）、应用 / Huiying（4）、Core / Behavior（3）、Core / Combat / Rules（3）、Core / Combat / Catalog（2）、Core / Combat / Reporting（2）、Core / Combat / State（2）、Core / Diagnostics（2）、Core / Net（2）、Core / Combat / Matchmaking（1）、Core / Combat / Teams（1）、Core / Server（1）、Core / Update（1）、Core / 基础（1）、应用 / Deobfuscation（1） |
| Core / Server | Core / Privacy（11）、Core / Combat / Protocol（5）、Core / Replay（5）、Core / Combat / Rules（3）、Core / 基础（3）、Core / Media（2）、UI / Pets（2）、Core / Chat（1）、Core / Combat / Matchmaking（1）、Core / Combat / Teams（1）、Core / Diagnostics（1）、Core / Net（1）、Core / Update（1）、应用 / Deobfuscation（1）、应用 / Huiying（1） |
| Core / Sniff | Core / Net（5）、Core / Combat / Matchmaking（4）、Core / Combat / Protocol（4）、Core / Diagnostics（4）、Core / Replay（4）、Core / Server（4）、Core / Behavior（3）、Core / Combat / History（3）、Core / Combat / Rules（3）、Core / Combat / State（3）、Core / Update（3）、Core / Combat / Advice（2）、Core / Combat / Automation（2）、Core / Combat / Recruitment（2）、Core / Combat / Teams（2）、Core / Combat / Tools（2）、Core / Live（2）、Core / Pet（2）、Core / 基础（2）、启动（2）、Core / Combat / BattleAssistant（1）、Core / Combat / Catalog（1）、Core / Combat / Forecast（1）、Core / Combat / Reporting（1）、Core / Combat / Session（1）、Core / Combat / Settlement（1）、Core / Media（1）、应用 / Deobfuscation（1）、应用 / Interop（1） |
| Core / Update | Core / Combat / Rules（2）、Core / Privacy（2）、Core / Server（2）、Core / Replay（1） |
| Core / 基础 | Core / Net（2）、Core / Replay（2）、Core / Behavior（1）、Core / Combat / Advice（1）、Core / Combat / Catalog（1）、Core / Combat / Tools（1）、Core / Data / Update（1）、UI / BattleAssistant（1） |
| UI / AI | Core / Combat / Advice（6）、Core / Combat / Rules（4）、启动（3）、Core / Combat / Protocol（2）、Core / Diagnostics（2）、Core / Sniff（2）、Core / Update（2）、UI / Controls（2）、Core / Behavior（1）、Core / Combat / History（1）、Core / Combat / Simulation（1）、Core / Combat / State（1）、Core / Server（1）、Core / 基础（1）、UI / Layout（1）、UI / Theming（1） |
| UI / Audio | Core / Audio（1）、UI / Controls（1）、UI / Layout（1）、UI / Theming（1）、启动（1） |
| UI / Automation | Core / Combat / Rules（3）、Core / Pet（3）、UI / Controls（3）、Core / Combat / Automation（2）、Core / Combat / Protocol（2）、Core / Combat / Teams（2）、UI / Theming（2）、UI / 主窗口与启动（2）、Core / Behavior（1）、Core / Combat / Session（1）、Core / Combat / State（1）、Core / Media（1）、Core / Net（1）、Core / Replay（1）、Core / Sniff（1）、Core / 基础（1）、UI / Dialogs（1）、UI / Pets（1）、启动（1） |
| UI / BattleAssistant | Core / Combat / Rules（26）、UI / Theming（16）、Core / Combat / BattleAssistant（14）、Core / Combat / State（13）、UI / 主窗口与启动（12）、启动（12）、Core / 基础（11）、UI / Controls（11）、UI / Layout（10）、UI / Rendering（9）、应用 / Deobfuscation（8）、Core / Behavior（7）、Core / Combat / Catalog（6）、Core / Combat / Reporting（6）、Core / Pet（6）、Core / Update（6）、资源 / Core.Resources（6）、Core / Combat / Teams（4）、Core / Replay（4）、Core / Sniff（4）、Core / Combat / Tools（3）、Core / Diagnostics（3）、Core / Server（3）、Core / Combat / Forecast（2）、Core / Combat / Protocol（2）、Core / Combat / Recruitment（2）、UI / AI（2）、UI / Dialogs（2）、UI / Settings（2）、应用 / Interop（2）、Core / Combat / Advice（1）、Core / Combat / History（1）、Core / Combat / Simulation（1）、Core / Data（1）、Core / Media（1）、Core / Net（1） |
| UI / Community | Core / Combat / Rules（4）、UI / Rendering（3）、UI / Theming（3）、UI / 主窗口与启动（3）、UI / Controls（2）、UI / Dialogs（2）、应用 / Interop（2）、Core / Chat（1）、Core / Data / Update（1）、Core / Diagnostics（1）、Core / Motorcade（1）、UI / Settings（1）、应用 / Deobfuscation（1） |
| UI / Controls | UI / Rendering（19）、Core / Combat / Rules（18）、UI / Theming（18）、UI / BattleAssistant（9）、UI / Layout（9）、UI / Settings（6）、Core / Combat / Advice（2）、Core / Behavior（1）、Core / Combat / Catalog（1）、Core / Combat / Protocol（1）、Core / Combat / State（1）、Core / Net（1）、Core / Replay（1）、Core / Server（1）、UI / 主窗口与启动（1）、启动（1） |
| UI / Dialogs | UI / Theming（6）、UI / 主窗口与启动（6）、Core / Combat / Rules（3）、UI / Layout（2）、Core / Update（1）、UI / BattleAssistant（1）、UI / Controls（1）、UI / Rendering（1） |
| UI / Layout | UI / Controls（1） |
| UI / Login | Core / Combat / Rules（5）、UI / Theming（4）、Core / Server（3）、Core / 基础（3）、UI / 主窗口与启动（3）、Core / Diagnostics（2）、UI / Controls（2）、Core / Live（1）、Core / Media（1）、Core / Net（1）、Core / Sniff（1）、启动（1） |
| UI / Main | 启动（12）、UI / Theming（8）、Core / 基础（7）、UI / Layout（7）、UI / Controls（6）、Core / Net（4）、Core / Behavior（3）、资源 / Core.Resources（3）、Core / Diagnostics（2）、Core / Replay（2）、UI / BattleAssistant（2）、UI / Dialogs（2）、UI / Rendering（2）、UI / 主窗口与启动（2）、Core / Audio（1）、Core / Combat / History（1）、Core / Combat / Rules（1）、Core / Combat / Session（1）、Core / Combat / State（1）、Core / Combat / Teams（1）、Core / Combat / Tools（1）、Core / Data / Update（1）、Core / Media（1）、Core / Server（1）、Core / Sniff（1）、UI / Automation（1）、UI / Settings（1）、UI / Wallpaper（1）、应用 / Interop（1） |
| UI / Pets | Core / Pet（10）、UI / 主窗口与启动（9）、Core / Combat / Rules（8）、UI / Theming（8）、Core / Combat / Teams（6）、Core / Combat / Automation（4）、Core / Sniff（4）、Core / Replay（3）、UI / Controls（3）、UI / Layout（3）、启动（3）、Core / Combat / Protocol（2）、Core / Net（2）、UI / Automation（2）、UI / Rendering（2）、应用 / Huiying（2）、Core / Combat / State（1）、Core / Live（1）、Core / Motorcade（1）、Core / 基础（1）、UI / Dialogs（1）、资源 / Core.Resources（1） |
| UI / Rendering | Core / Combat / Rules（9）、UI / Theming（5）、Core / Behavior（3）、UI / Controls（3）、Core / Replay（1）、UI / BattleAssistant（1）、应用 / Deobfuscation（1） |
| UI / Replay | Core / Replay（10）、UI / Theming（7）、Core / Combat / Rules（4）、Core / Media（4）、启动（4）、Core / Combat / Protocol（3）、Core / Diagnostics（3）、Core / Sniff（3）、UI / Controls（3）、UI / Layout（3）、UI / 主窗口与启动（3）、Core / Combat / History（2）、Core / Net（2）、UI / Rendering（2）、Core / Combat / Catalog（1）、UI / BattleAssistant（1）、UI / Dialogs（1） |
| UI / Settings | UI / Theming（13）、UI / Controls（12）、UI / 主窗口与启动（10）、Core / Combat / Rules（9）、Core / Replay（7）、UI / Dialogs（7）、Core / Net（6）、Core / Behavior（4）、Core / Combat / Protocol（4）、UI / Layout（4）、启动（4）、Core / Data（3）、Core / 基础（3）、UI / Rendering（3）、UI / BattleAssistant（2）、UI / Wallpaper（2）、资源 / Core.Resources（2）、Core / Combat / Catalog（1）、Core / Combat / Tools（1）、Core / Diagnostics（1）、Core / Pet（1）、UI / Pets（1） |
| UI / Theming | Core / Combat / Rules（8）、Core / 基础（6）、UI / BattleAssistant（6）、UI / Rendering（3）、UI / Controls（2）、Core / Combat / Protocol（1）、Core / Replay（1）、Core / Update（1）、启动（1） |
| UI / Wallpaper | Core / Combat / Rules（4）、Core / Replay（4）、Core / Combat / Protocol（2）、Core / Diagnostics（1）、Core / 基础（1）、UI / 主窗口与启动（1）、资源 / Core.Resources（1） |
| UI / 主窗口与启动 | UI / Rendering（3）、UI / Theming（3）、Core / Combat / Rules（2）、Core / Diagnostics（2）、Core / Replay（2）、Core / Server（2）、Core / Update（2）、Core / 基础（2）、UI / BattleAssistant（2）、UI / Controls（2）、UI / Dialogs（2）、UI / Layout（2）、UI / Login（2）、UI / Pets（2）、UI / Settings（2）、UI / Wallpaper（2）、启动（2）、Core / Audio（1）、Core / Behavior（1）、Core / Chat（1）、Core / Combat / Automation（1）、Core / Combat / BattleAssistant（1）、Core / Combat / Catalog（1）、Core / Combat / Forecast（1）、Core / Combat / History（1）、Core / Combat / Matchmaking（1）、Core / Combat / Protocol（1）、Core / Combat / Recruitment（1）、Core / Combat / Reporting（1）、Core / Combat / Session（1）、Core / Combat / State（1）、Core / Combat / Teams（1）、Core / Combat / Tools（1）、Core / Data（1）、Core / Live（1）、Core / Media（1）、Core / Motorcade（1）、Core / Net（1）、Core / Pet（1）、Core / Privacy（1）、Core / Sniff（1）、UI / AI（1）、UI / Automation（1）、UI / Community（1）、UI / Main（1）、UI / Replay（1）、应用 / Deobfuscation（1）、应用 / Huiying（1）、应用 / Interop（1）、资源 / Core.Resources（1） |
| 启动 | Core / Diagnostics（3）、Core / 基础（3）、Core / Net（2）、Core / Privacy（2）、Core / Server（2）、UI / Login（2）、UI / 主窗口与启动（2）、应用 / Interop（2）、Core / Behavior（1）、Core / Chat（1）、Core / Combat / Catalog（1）、Core / Combat / Forecast（1）、Core / Combat / Protocol（1）、Core / Combat / Reporting（1）、Core / Combat / Rules（1）、Core / Combat / Teams（1）、Core / Combat / Tools（1）、Core / Data / Update（1）、Core / Live（1）、Core / Media（1）、Core / Pet（1）、Core / Replay（1）、Core / Sniff（1）、Core / Update（1）、UI / AI（1）、UI / BattleAssistant（1）、UI / Community（1）、UI / Controls（1）、UI / Dialogs（1）、UI / Layout（1）、UI / Pets（1）、UI / Rendering（1）、应用 / Deobfuscation（1） |
| 应用 / Huiying | Core / Combat / Rules（6）、Core / Combat / Protocol（2）、Core / Update（1） |
| 应用 / Interop | Core / Replay（2） |
| 资源 / Core.Resources | Core / Net（4）、Core / Replay（3）、Core / Combat / Forecast（2）、Core / Combat / Rules（2）、Core / 基础（2）、UI / Layout（2）、Core / Behavior（1）、Core / Combat / BattleAssistant（1）、Core / Combat / Catalog（1）、UI / Pets（1） |

## 配套工程

不计入生产代码总量。列出独立 `.csproj`，脚本和仅有测试夹具的目录不等于可独立运行的工程。

- `tests`（76）：`AppConfigMigrationChecks/AppConfigMigrationChecks.csproj`、`BanPickFormChecks/BanPickFormChecks.csproj`、`BattleCardProjectionChecks/BattleCardProjectionChecks.csproj`、`BattleRoutineQueryChecks/BattleRoutineQueryChecks.csproj`、`BitmapCacheChecks/BitmapCacheChecks.csproj`、`BrandingChecks/BrandingChecks.csproj`、`BroadcastLifecycleChecks/BroadcastLifecycleChecks.csproj`、`BroadcastRenderingChecks/BroadcastRenderingChecks.csproj`、`CombatHpChecks/CombatHpChecks.csproj`、`CombatRecoveryChecks/CombatRecoveryChecks.csproj`、`CombatSessionChecks/CombatSessionChecks.csproj`、`CompilerWarningChecks/CompilerWarningChecks.csproj`、`ConstantLookupChecks/ConstantLookupChecks.csproj`、`ContinuationRecoveryChecks/ContinuationRecoveryChecks.csproj`、`ControlGuardChecks/ControlGuardChecks.csproj`、`DataDirectoryChecks/DataDirectoryChecks.csproj`、`DesktopRuntimeChecks/DesktopRuntimeChecks.csproj`、`DispatchBehaviorChecks/DispatchBehaviorChecks.csproj`、`DispatchRecoveryFixtures/DispatchRecoveryFixtures.csproj`、`EmergencyActionsChecks/EmergencyActionsChecks.csproj`、`EquipmentMigrationChecks/EquipmentMigrationChecks.csproj`、`ExplicitContinuationChecks/ExplicitContinuationChecks.csproj`、`FastReplayVideoChecks/FastReplayVideoChecks.csproj`、`FrostDragonChecks/FrostDragonChecks.csproj`、`FrostSwordChecks/FrostSwordChecks.csproj`、`GameDataChecks/GameDataChecks.csproj`、`GangQiChecks/GangQiChecks.csproj`、`GuardFormulaChecks/GuardFormulaChecks.csproj`、`GuardInterruptionChecks/GuardInterruptionChecks.csproj`、`GuardRulesChecks/GuardRulesChecks.csproj`、`HealPolicyChecks/HealPolicyChecks.csproj`、`HoverAnimationChecks/HoverAnimationChecks.csproj`、`IconPathChecks/IconPathChecks.csproj`、`ImplicitCatalogChecks/ImplicitCatalogChecks.csproj`、`ImplicitContinuationChecks/ImplicitContinuationChecks.csproj`、`ImplicitLifecycleChecks/ImplicitLifecycleChecks.csproj`、`LingYaChecks/LingYaChecks.csproj`、`MicroOperationFormChecks/MicroOperationFormChecks.csproj`、`NativeSendChecks/NativeSendChecks.csproj`、`PpMigrationChecks/PpMigrationChecks.csproj`、`PpSettlementChecks/PpSettlementChecks.csproj`、`PressurePlanFormChecks/PressurePlanFormChecks.csproj`、`PrintingChecks/PrintingChecks.csproj`、`PrivacyChecks/PrivacyChecks.csproj`、`ProtocolAndUpdateChecks/ProtocolAndUpdateChecks.csproj`、`RecordedHistoryChecks/RecordedHistoryChecks.csproj`、`RecorderSettingsChecks/RecorderSettingsChecks.csproj`、`RecordingLibraryChecks/RecordingLibraryChecks.csproj`、`RecordingPolicyChecks/RecordingPolicyChecks.csproj`、`RecordingReaderMigrationChecks/RecordingReaderMigrationChecks.csproj`、`RecordingStorageChecks/RecordingStorageChecks.csproj`、`RecoveryBehaviorChecks/RecoveryBehaviorChecks.csproj`、`RecruitBoardChecks/RecruitBoardChecks.csproj`、`ReplayAssemblyChecks/ReplayAssemblyChecks.csproj`、`ReplayCoreChecks/ReplayCoreChecks.csproj`、`ReplayListingChecks/ReplayListingChecks.csproj`、`ReplayRefreshChecks/ReplayRefreshChecks.csproj`、`ReplayVideoChecks/ReplayVideoChecks.csproj`、`RoundMigrationChecks/RoundMigrationChecks.csproj`、`RoutineCleanupChecks/RoutineCleanupChecks.csproj`、`RoutineGuardChecks/RoutineGuardChecks.csproj`、`ScaffoldingChecks/ScaffoldingChecks.csproj`、`SimulationPanelChecks/SimulationPanelChecks.csproj`、`SourceRecoveryChecks/SourceRecoveryChecks.csproj`、`SpecialRoutinePanelChecks/SpecialRoutinePanelChecks.csproj`、`SpiritTrainingChecks/SpiritTrainingChecks.csproj`、`SummaryGuardChecks/SummaryGuardChecks.csproj`、`TeamCarryChecks/TeamCarryChecks.csproj`、`TeamOrderChecks/TeamOrderChecks.csproj`、`TheaterPolicyChecks/TheaterPolicyChecks.csproj`、`VerConfigChecks/VerConfigChecks.csproj`、`VideoPublicationChecks/VideoPublicationChecks.csproj`、`VideoRetentionChecks/VideoRetentionChecks.csproj`、`WeatherMigrationChecks/WeatherMigrationChecks.csproj`、`WindowStartupChecks/WindowStartupChecks.csproj`、`YinYangChecks/YinYangChecks.csproj`
- `tools`（16）：`AnalyzeBattleCapture/AnalyzeBattleCapture.csproj`、`CleanCompilerWarnings/CleanCompilerWarnings.csproj`、`ExportBattleVideo/ExportBattleVideo.csproj`、`ExportCombatCache/ExportCombatCache.csproj`、`ProjectInventory/ProjectInventory.csproj`、`PruneGeneratedTypes/PruneGeneratedTypes.csproj`、`RemoveDeadStateLocals/RemoveDeadStateLocals.csproj`、`RemoveUnusedScaffolding/RemoveUnusedScaffolding.csproj`、`RenameIdentifiers/RenameIdentifiers.csproj`、`RepairRecoveredMembers/RepairRecoveredMembers.csproj`、`RestoreAsyncMethods/RestoreAsyncMethods.csproj`、`RestoreConstantLookup/RestoreConstantLookup.csproj`、`RestoreControlFlow/RestoreControlFlow.csproj`、`RestoreMemberSyntax/RestoreMemberSyntax.csproj`、`SourceRecovery/SourceRecovery.csproj`、`StageRecoveredTypes/StageRecoveredTypes.csproj`
