# 项目模块盘点

范围为 `src` 下三个项目的 `.cs`，排除 `obj`、`bin` 和文件系统链接。行数包含空行及注释，资源模块只计 C#。

| 模块 | 文件数 | 行数 | 最大文件（行数） |
| --- | ---: | ---: | --- |
| Core / Audio | 2 | 314 | `src/Mimi/MxClient/Core/Audio/SessionMute.cs`（248） |
| Core / Behavior | 76 | 7923 | `src/Mimi/MxClient/Core/Behavior/HealPolicy.cs`（768） |
| Core / Chat | 6 | 1389 | `src/Mimi/MxClient/Core/Chat/ChatSession.cs`（942） |
| Core / Combat | 341 | 156757 | `src/Mimi/MxClient/Core/Combat/Recovered/ImplicitContinuationTracker.cs`（7323） |
| Core / Data | 11 | 763 | `src/Mimi/MxClient/Core/Data/CombatTableBuilder.cs`（410） |
| Core / Data / Update | 19 | 3053 | `src/Mimi/MxClient/Core/Data/Update/AngelUpdateClient.cs`（1261） |
| Core / Diag | 11 | 2862 | `src/Mimi/MxClient/Core/Diag/PerformanceSample.cs`（888） |
| Core / Diagnostics | 8 | 2616 | `src/Mimi/MxClient/Core/Diagnostics/PerformanceHistoryStore.cs`（904） |
| Core / Media | 6 | 1516 | `src/Mimi/MxClient/Core/Media/GameRecorder.cs`（988） |
| Core / Motorcade | 11 | 1895 | `src/Mimi/MxClient/Core/Motorcade/MotorcadeAuto.cs`（745） |
| Core / Net | 41 | 17955 | `src/Mimi/MxClient/Core/Net/AdfRelay.cs`（3861） |
| Core / Pet | 47 | 9582 | `src/Mimi/MxClient/Core/Pet/EquipRunner.cs`（1312） |
| Core / Privacy | 1 | 32 | `src/Mimi/MxClient/Core/Privacy/LocalTestPrivacy.cs`（32） |
| Core / Replay | 20 | 5374 | `src/Mimi/MxClient/Core/Replay/Recovered/HuiyingProfileCollector.cs`（1362） |
| Core / Server | 39 | 13074 | `src/Mimi/MxClient/Core/Server/MimiServerLicense.cs`（1457） |
| Core / Sniff | 6 | 11142 | `src/Mimi/MxClient/Core/Sniff/BattleWatcher.cs`（6261） |
| Core / Update | 7 | 2749 | `src/Mimi/MxClient/Core/Update/AutoUpdate.cs`（1151） |
| Core / 基础 | 22 | 4897 | `src/Mimi/MxClient/Core/AppConfig.cs`（905） |
| UI / BattleAssistant | 25 | 6664 | `src/Mimi/MxClient/UI/BattleAssistant/Rendering/BattlePetCardRenderer.cs`（1730） |
| UI / Controls | 28 | 5753 | `src/Mimi/MxClient/UI/Controls/FlashActiveXHost.cs`（795） |
| UI / Layout | 11 | 1669 | `src/Mimi/MxClient/UI/Layout/ClientControlLayoutDefaults.cs`（664） |
| UI / Recovered | 50 | 31465 | `src/Mimi/MxClient/UI/Recovered/TeamManagementPanel.cs`（2980） |
| UI / Rendering | 13 | 1251 | `src/Mimi/MxClient/UI/Rendering/HoverAnimationPainter.cs`（197） |
| UI / Theming | 12 | 4447 | `src/Mimi/MxClient/UI/Theming/ClientThemeManager.cs`（1333） |
| UI / Wallpaper | 6 | 1992 | `src/Mimi/MxClient/UI/Wallpaper/VideoWallpaperPlayer.cs`（621） |
| UI / 主窗口与通用界面 | 23 | 53023 | `src/Mimi/MxClient/UI/GameForm.cs`（50706） |
| UI / 启动与登录 | 4 | 4423 | `src/Mimi/MxClient/UI/LauncherForm.cs`（3785） |
| UI / 回放 | 5 | 916 | `src/Mimi/MxClient/UI/GameForm.InGameReplay.cs`（257） |
| UI / 宠物 | 3 | 531 | `src/Mimi/MxClient/UI/GameForm.Intimacy.cs`（286） |
| UI / 战斗操作 | 6 | 1476 | `src/Mimi/MxClient/UI/GameForm.BattleRoutines.cs`（512） |
| UI / 音频 | 3 | 363 | `src/Mimi/MxClient/UI/GameForm.Music.cs`（170） |
| 启动 | 4 | 4613 | `src/Mimi/MxClient/Startup/ApplicationStartup.cs`（4367） |
| 安全项目 | 90 | 13634 | — |
| 应用 / Deobfuscation | 13 | 6022 | `src/Mimi/Mimi/Deobfuscation/EmbeddedAssemblyResolver.cs`（2815） |
| 应用 / Editions | 1 | 8 | `src/Mimi/MxClient/Editions/EditionInfo.cs`（8） |
| 应用 / Huiying | 28 | 2506 | `src/Mimi/Mimi/Huiying/ArchiveSummary.cs`（168） |
| 应用 / Interop | 6 | 1055 | `src/Mimi/MxClient/Interop/ImportAddressTableHook.cs`（430） |
| 应用 / 项目属性 | 1 | 20 | `src/Mimi/Properties/AssemblyInfo.cs`（20） |
| 独立进程 / ReplayVideoWorker | 2 | 69 | `src/ReplayVideoWorker/NativeVideoMuxer.cs`（68） |
| 资源 / Core.Resources | 18 | 4103 | `src/Mimi/MxClient/Core/Resources/BattleMarkImageResources.cs`（1008） |

覆盖核对：模块合计 **1026** 个文件 / **389896** 行，`src` 独立枚举 **1026** 个文件，文件集合一致性检查**通过**。

## 主程序跨模块引用线索

括号内是命中目标的源文件数，每个文件对同一目标只计一次。Roslyn 按名称匹配类型和委托，跳过 `using`、本模块、跨模块同名声明。未做语义绑定，同名成员可能误报；别名、隐式类型、条件编译、跨模块 partial 类型和传递依赖可能漏计。独立进程和安全项目只计规模。

| 来源 | 目标（命中文件数） |
| --- | --- |
| Core / Audio | Core / Replay（1） |
| Core / Behavior | Core / Combat（9）、Core / Replay（2）、Core / Diagnostics（1）、Core / Update（1）、Core / 基础（1）、UI / Recovered（1）、应用 / Deobfuscation（1） |
| Core / Chat | Core / Server（1） |
| Core / Combat | Core / Update（40）、Core / Replay（24）、Core / 基础（18）、Core / Behavior（17）、应用 / Deobfuscation（6）、Core / Motorcade（5）、Core / Data（3）、Core / Net（2）、Core / Pet（2）、UI / BattleAssistant（2）、Core / Diag（1）、Core / Media（1）、Core / Server（1）、Core / Sniff（1）、资源 / Core.Resources（1） |
| Core / Data | Core / Replay（2） |
| Core / Data / Update | Core / Replay（5）、Core / Data（4）、Core / Combat（2）、Core / Privacy（1）、Core / Update（1）、UI / Recovered（1） |
| Core / Diag | Core / Combat（4）、Core / Replay（4）、Core / Server（2）、Core / 基础（2）、Core / Behavior（1）、Core / Privacy（1）、启动（1） |
| Core / Diagnostics | Core / Combat（4）、Core / Diag（3）、Core / Replay（3）、Core / Behavior（2）、Core / 基础（2）、UI / Recovered（2）、应用 / Deobfuscation（1）、应用 / Huiying（1） |
| Core / Media | Core / Replay（3）、Core / Combat（2）、Core / Update（2）、Core / Data（1）、Core / 基础（1） |
| Core / Motorcade | Core / Replay（3）、Core / Combat（2）、Core / Diag（2）、Core / Behavior（1）、Core / 基础（1） |
| Core / Net | Core / Combat（12）、Core / 基础（8）、Core / Replay（6）、资源 / Core.Resources（6）、Core / Behavior（2）、Core / Data / Update（2）、UI / Recovered（2）、启动（2）、Core / Diag（1）、应用 / Interop（1） |
| Core / Pet | Core / Combat（47）、Core / Replay（3）、Core / Behavior（2）、Core / 基础（2）、资源 / Core.Resources（1） |
| Core / Replay | Core / Combat（12）、应用 / Huiying（4）、Core / Behavior（3）、Core / 基础（3）、Core / Diag（1）、Core / Diagnostics（1）、Core / Net（1）、Core / Update（1）、应用 / Deobfuscation（1） |
| Core / Server | Core / Privacy（11）、Core / 基础（11）、Core / Combat（8）、Core / Replay（5）、Core / Media（2）、UI / Recovered（2）、Core / Chat（1）、Core / Diagnostics（1）、Core / Net（1）、Core / Update（1）、应用 / Deobfuscation（1）、应用 / Huiying（1） |
| Core / Sniff | Core / 基础（5）、Core / Combat（4）、Core / Replay（4）、Core / Net（3）、Core / Server（3）、Core / Behavior（2）、Core / Diag（2）、Core / Diagnostics（2）、Core / Pet（2）、启动（2）、Core / Media（1）、Core / Update（1）、应用 / Deobfuscation（1）、应用 / Interop（1） |
| Core / Update | Core / Combat（2）、Core / Privacy（2）、Core / Server（2）、Core / Replay（1） |
| Core / 基础 | Core / Combat（9）、Core / Replay（4）、Core / Media（2）、Core / Behavior（1）、Core / Data / Update（1）、Core / Diag（1）、Core / Net（1）、Core / Server（1）、UI / Recovered（1） |
| UI / BattleAssistant | Core / Combat（24）、启动（10）、Core / 基础（9）、UI / Controls（6）、UI / Theming（6）、应用 / Deobfuscation（6）、Core / Behavior（5）、UI / Layout（5）、资源 / Core.Resources（5）、Core / Pet（4）、UI / Recovered（4）、Core / Update（3）、Core / Replay（2）、Core / Sniff（2）、UI / 主窗口与通用界面（2）、Core / Diagnostics（1）、Core / Server（1） |
| UI / Controls | Core / Combat（18）、UI / Theming（18）、UI / Recovered（12）、UI / Layout（9）、UI / Rendering（5）、UI / 主窗口与通用界面（2）、Core / Behavior（1）、Core / Net（1）、Core / Replay（1）、Core / 基础（1）、UI / BattleAssistant（1） |
| UI / Layout | UI / Controls（1） |
| UI / Recovered | Core / Combat（42）、UI / Theming（40）、UI / 主窗口与通用界面（37）、UI / Controls（28）、Core / Replay（15）、UI / Layout（15）、启动（8）、Core / Net（7）、Core / Pet（7）、Core / 基础（7）、Core / Behavior（6）、Core / Server（4）、应用 / Interop（4）、Core / Diag（3）、Core / Update（3）、应用 / Deobfuscation（3）、资源 / Core.Resources（3）、UI / Rendering（2）、UI / Wallpaper（2）、UI / 战斗操作（2）、Core / Chat（1）、Core / Data / Update（1）、Core / Diagnostics（1）、Core / Media（1）、Core / Motorcade（1）、UI / BattleAssistant（1）、UI / 启动与登录（1）、UI / 宠物（1） |
| UI / Rendering | Core / Combat（8）、UI / Theming（5）、Core / Behavior（3）、UI / Controls（2）、Core / Replay（1）、UI / BattleAssistant（1）、应用 / Deobfuscation（1） |
| UI / Theming | Core / Combat（9）、Core / 基础（6）、UI / Recovered（6）、UI / Controls（2）、Core / Replay（1）、Core / Update（1）、UI / Rendering（1）、启动（1） |
| UI / Wallpaper | Core / Combat（4）、Core / Replay（4）、Core / Diagnostics（1）、Core / 基础（1）、UI / 启动与登录（1）、资源 / Core.Resources（1） |
| UI / 主窗口与通用界面 | 启动（11）、Core / 基础（9）、UI / Theming（9）、Core / Combat（7）、UI / Controls（7）、UI / Layout（5）、UI / Recovered（5）、UI / Rendering（4）、Core / Behavior（3）、Core / Net（3）、Core / Audio（2）、Core / Diagnostics（2）、Core / Media（2）、Core / Replay（2）、UI / Wallpaper（2）、UI / 启动与登录（2）、应用 / Interop（2）、资源 / Core.Resources（2）、Core / Chat（1）、Core / Data（1）、Core / Data / Update（1）、Core / Diag（1）、Core / Motorcade（1）、Core / Pet（1）、Core / Privacy（1）、Core / Server（1）、Core / Sniff（1）、Core / Update（1）、UI / BattleAssistant（1）、UI / 宠物（1）、UI / 战斗操作（1）、应用 / Deobfuscation（1）、应用 / Huiying（1） |
| UI / 启动与登录 | Core / 基础（4）、Core / Diagnostics（3）、Core / Combat（2）、Core / Net（2）、Core / Server（2）、Core / Sniff（2）、UI / Controls（2）、UI / Theming（2）、UI / 主窗口与通用界面（2）、启动（2）、Core / Behavior（1）、Core / Diag（1）、Core / Media（1）、Core / Replay（1）、Core / Update（1）、UI / Layout（1）、UI / Recovered（1）、UI / Wallpaper（1）、资源 / Core.Resources（1） |
| UI / 回放 | Core / Replay（5）、Core / Sniff（3）、Core / Combat（2）、Core / Diag（2）、Core / Media（2）、Core / 基础（2）、UI / Recovered（2）、UI / Theming（2）、启动（2）、UI / Controls（1） |
| UI / 宠物 | Core / Pet（2）、Core / Sniff（2）、Core / 基础（2）、Core / Combat（1）、Core / Motorcade（1）、启动（1） |
| UI / 战斗操作 | Core / Combat（4）、UI / 主窗口与通用界面（3）、Core / Pet（2）、UI / Recovered（2）、应用 / Huiying（2）、Core / Media（1）、Core / Replay（1）、Core / Sniff（1）、UI / Theming（1） |
| UI / 音频 | Core / Audio（1）、UI / Controls（1）、UI / Layout（1）、UI / Theming（1）、启动（1） |
| 启动 | Core / Diagnostics（3）、Core / 基础（3）、UI / Recovered（3）、Core / Privacy（2）、Core / Server（2）、UI / 启动与登录（2）、应用 / Interop（2）、Core / Behavior（1）、Core / Chat（1）、Core / Combat（1）、Core / Data / Update（1）、Core / Media（1）、Core / Net（1）、Core / Pet（1）、Core / Replay（1）、Core / Sniff（1）、Core / Update（1）、UI / BattleAssistant（1）、UI / Controls（1）、UI / Layout（1）、应用 / Deobfuscation（1） |
| 应用 / Huiying | Core / Combat（6）、Core / Update（1） |
| 应用 / Interop | Core / Replay（2） |
| 资源 / Core.Resources | Core / Combat（5）、Core / Net（4）、Core / Replay（3）、Core / 基础（2）、UI / Layout（2）、Core / Behavior（1）、UI / Recovered（1） |

## 配套工程

不计入生产代码总量。列出独立 `.csproj`，脚本和仅有测试夹具的目录不等于可独立运行的工程。

- `tests`（42）：`BattleRoutineQueryChecks/BattleRoutineQueryChecks.csproj`、`BitmapCacheChecks/BitmapCacheChecks.csproj`、`BrandingChecks/BrandingChecks.csproj`、`BroadcastRenderingChecks/BroadcastRenderingChecks.csproj`、`CombatHpChecks/CombatHpChecks.csproj`、`CombatRecoveryChecks/CombatRecoveryChecks.csproj`、`CompilerWarningChecks/CompilerWarningChecks.csproj`、`ConstantLookupChecks/ConstantLookupChecks.csproj`、`ContinuationRecoveryChecks/ContinuationRecoveryChecks.csproj`、`DataDirectoryChecks/DataDirectoryChecks.csproj`、`DesktopRuntimeChecks/DesktopRuntimeChecks.csproj`、`DispatchBehaviorChecks/DispatchBehaviorChecks.csproj`、`DispatchRecoveryFixtures/DispatchRecoveryFixtures.csproj`、`FastReplayVideoChecks/FastReplayVideoChecks.csproj`、`FrostDragonChecks/FrostDragonChecks.csproj`、`FrostSwordChecks/FrostSwordChecks.csproj`、`GameDataChecks/GameDataChecks.csproj`、`GuardFormulaChecks/GuardFormulaChecks.csproj`、`HoverAnimationChecks/HoverAnimationChecks.csproj`、`IconPathChecks/IconPathChecks.csproj`、`ImplicitContinuationChecks/ImplicitContinuationChecks.csproj`、`LingYaChecks/LingYaChecks.csproj`、`NativeSendChecks/NativeSendChecks.csproj`、`PpMigrationChecks/PpMigrationChecks.csproj`、`PpSettlementChecks/PpSettlementChecks.csproj`、`PressurePlanFormChecks/PressurePlanFormChecks.csproj`、`PrintingChecks/PrintingChecks.csproj`、`PrivacyChecks/PrivacyChecks.csproj`、`ProtocolAndUpdateChecks/ProtocolAndUpdateChecks.csproj`、`RecordingLibraryChecks/RecordingLibraryChecks.csproj`、`RecordingReaderMigrationChecks/RecordingReaderMigrationChecks.csproj`、`RecoveryBehaviorChecks/RecoveryBehaviorChecks.csproj`、`ReplayAssemblyChecks/ReplayAssemblyChecks.csproj`、`ReplayCoreChecks/ReplayCoreChecks.csproj`、`ReplayVideoChecks/ReplayVideoChecks.csproj`、`RoundMigrationChecks/RoundMigrationChecks.csproj`、`ScaffoldingChecks/ScaffoldingChecks.csproj`、`SourceRecoveryChecks/SourceRecoveryChecks.csproj`、`TeamOrderChecks/TeamOrderChecks.csproj`、`VerConfigChecks/VerConfigChecks.csproj`、`WeatherMigrationChecks/WeatherMigrationChecks.csproj`、`YinYangChecks/YinYangChecks.csproj`
- `tools`（15）：`AnalyzeBattleCapture/AnalyzeBattleCapture.csproj`、`CleanCompilerWarnings/CleanCompilerWarnings.csproj`、`ExportBattleVideo/ExportBattleVideo.csproj`、`ExportCombatCache/ExportCombatCache.csproj`、`ProjectInventory/ProjectInventory.csproj`、`PruneGeneratedTypes/PruneGeneratedTypes.csproj`、`RemoveDeadStateLocals/RemoveDeadStateLocals.csproj`、`RemoveUnusedScaffolding/RemoveUnusedScaffolding.csproj`、`RenameIdentifiers/RenameIdentifiers.csproj`、`RepairRecoveredMembers/RepairRecoveredMembers.csproj`、`RestoreAsyncMethods/RestoreAsyncMethods.csproj`、`RestoreConstantLookup/RestoreConstantLookup.csproj`、`RestoreMemberSyntax/RestoreMemberSyntax.csproj`、`SourceRecovery/SourceRecovery.csproj`、`StageRecoveredTypes/StageRecoveredTypes.csproj`
