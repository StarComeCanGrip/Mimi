using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using MxClient.Core.Behavior;
using MxClient.Core.Replay;

namespace MxClient.Core;

public sealed partial class AppConfig
{
	private int _windowScalePercent;

	public const string DefaultQqGroupUrl = "mqqapi://card/show_pslcard?src_type=internal&version=1&uin=1084767128&card_type=group&source=qrcode";

	public bool AttributeEquation { get; set; }

	public bool ElementalEater { get; set; }

	public bool FlowerPicker { get; set; }

	public bool GangQiRecorder { get; set; }

	public long BackgroundSceneCode { get; set; }

	public int CombatModeData { get; set; }

	public long CombatRecordFlags { get; set; }

	public int ConciseState { get; set; }

	public bool LiveModeEnabled { get; set; }

	public int DefaultQuality { get; set; }

	public int FrameRateMode { get; set; }

	public int IdealWorkingSize { get; set; }

	public bool IsAutoContinuation { get; set; }

	public bool IsAutoManagement { get; set; }

	public bool IsAutoRecovery { get; set; }

	public bool AntiBanAfterLadder { get; set; }

	public ushort AntiBanWildScene { get; set; }

	public uint AntiBanWildRivalId { get; set; }

	public bool IsCombatMode { get; set; }

	public bool ExtremeSmooth { get; set; }

	public string ExtremeSmoothBackground { get; set; }

	public string ExtremeBackgroundImageId { get; set; }

	public bool IsCombatRecordEnabled { get; set; }

	public bool IsDetectEnabled { get; set; }

	public bool IsDetectionFloating { get; set; }

	public bool IsBroadcastFloating { get; set; }

	public bool IsBroadcastExpanded { get; set; }

	public float BroadcastFontPt { get; set; }

	public bool IsStuckMonitor { get; set; }

	public bool IsMatchGuard { get; set; }

	public bool MicroPreparationCheck { get; set; }

	public bool IsCardModelProbe { get; set; }

	public bool IsSwapFix { get; set; }

	public bool IsEmergencyScheduled { get; set; }

	public bool IsNonDeletableMl { get; set; }

	public bool IsNonDeletableBlock { get; set; }

	public bool IsMachineLearning { get; set; }

	public bool IsMediaMuted { get; set; }

	public bool IsPreparednessEnabled { get; set; }

	public bool IsQuickTooltip { get; set; }

	public bool IsToolBarShown { get; set; }

	public bool IsVipImitationEnabled { get; set; }

	public bool IsVirtualMovement { get; set; }

	public bool RejectStallChallenges { get; set; }

	public bool UiAutoScale { get; set; }

	public bool MorphStrictMode { get; set; }

	public bool CombatCountdownFix { get; set; }

	public bool LegacyCombatUi48 { get; set; }

	public string PressurePlansJson { get; set; }

	[JsonPropertyName("CustomPressurePreferencesJson")]
	public string CustomPressurePreferencesJson { get; set; }

	[JsonPropertyName("SkillPressurePreferences")]
	public Dictionary<uint, JsonElement> SkillPressurePreferences { get; set; }

	public bool RecordBattles
	{
		get
		{
			return true;
		}
		set
		{
		}
	}

	public Dictionary<uint, SharedDataAcceptance> SharedDataAcceptances { get; set; }

	public HashSet<uint> SharedDataDefaultsHandled { get; set; }

	public Dictionary<uint, HuiyingAcceptance> HuiyingAcceptances { get; set; }

	public DateTimeOffset? AccessVerifiedUntil { get; set; }

	public uint AccessVerifiedQq { get; set; }

	public string? AccessVerifiedDevice { get; set; }

	public string? PreferredLicenseBaseUrl { get; set; }

	public DateTimeOffset? PreferredLicenseBaseUrlAt { get; set; }

	public bool RecordLadder { get; set; }

	public bool RecordElement { get; set; }

	public bool RecordFree { get; set; }

	public bool RecordWild { get; set; }

	public bool EnablePacketRoutines { get; set; }

	public double UiScale { get; set; }

	public int WindowScalePercent
	{
		get => _windowScalePercent;
		set => _windowScalePercent = value is 75 or 100 or 125 or 150 or 175 or 200 ? value : 100;
	}

	public bool EnforceQqMatch { get; set; }

	public bool IsWatcherEnabled { get; set; }

	public bool IsWebBrowserSilent { get; set; }

	[JsonPropertyName("TianjiChatEnabled")]
	public bool MimiChatEnabled { get; set; }

	[JsonPropertyName("TianjiChatDefaultApplied")]
	public bool MimiChatDefaultApplied { get; set; }

	[JsonPropertyName("TianjiChatOptInMigrated")]
	public bool MimiChatOptInMigrated { get; set; }

	public bool ReplayOnly { get; set; }

	public bool BattleLowerQuality { get; set; }

	public int TheaterMode { get; set; }

	public double TheaterScene { get; set; }

	public int TheaterSceneVer { get; set; }

	public bool OfflineMode { get; set; }

	public bool CompatModeHidden { get; set; }

	public bool VipImitation { get; set; }

	public int AnimBlock { get; set; }

	public bool AutoContinueMatch { get; set; }

	public bool ElementAutoManagement { get; set; }

	public bool LockLadderInElementMode { get; set; }

	public bool RecruitMagic { get; set; }

	public bool RecordVideo { get; set; }

	public bool TeamRecordEquip { get; set; }

	public int RecordVideoFps { get; set; }

	public int RecordVideoQuality { get; set; }

	public bool VipDefaultApplied { get; set; }

	public string QqGroupUrl { get; set; }

	public bool FoldToolbar { get; set; }

	public bool CompactUi { get; set; }

	public bool HelpShownOnce { get; set; }

	public bool AcknowledgmentsShownOnce { get; set; }

	public bool ParallelView { get; set; }

	public string QqGroup { get; set; }

	public string QqGroupKey { get; set; }

	public bool WindowSnap { get; set; }

	public bool MisclickGuard { get; set; }

	public bool MisclickGuardDefaultApplied { get; set; }

	public bool SuppressErrors { get; set; }

	public bool TheaterFree { get; set; }

	public bool GameRelay { get; set; }

	public bool ResistSwapRefresh { get; set; }

	public bool IsDedupDeath { get; set; }

	public bool ResPrefetch { get; set; }

	public bool ResPrefetchDefaultApplied { get; set; }

	public bool UseLocalProxy { get; set; }

	public bool UseMitm { get; set; }

	public bool ProxyRetired { get; set; }

	public bool QuickHide { get; set; }

	public int OptimizationCycle { get; set; }

	public int Scale { get; set; }

	public decimal SpeedFactor { get; set; }

	public bool PlaybackSpeedMigrated { get; set; }

	public int GamePresentationRate { get; set; }

	public RifeLoadProfile GameInterpolationLoad { get; set; }

	public bool GameReducedInferenceSize { get; set; }

	public GameFrameBackend GameFrameBackend { get; set; }

	public bool MusicBounceEnabled { get; set; } = true;

	public bool MarkNaiWei { get; set; }

	public bool MarkDance { get; set; }

	public bool MarkYinYang { get; set; }

	public bool MarkDemon { get; set; }

	public bool MarkKuangShi { get; set; }

	public bool MarkLingYa { get; set; }

	public bool MarkSalem { get; set; }

	public bool MarkZhanYe { get; set; }

	public bool MarkXiaoyu { get; set; }

	public bool ShowBattleAdvice { get; set; } = true;

	public bool AutoExtractBattleExperience { get; set; } = true;

	[JsonIgnore]
	internal Combat.AdviceProviders? AdviceProviders { get; set; }

	[JsonIgnore]
	public bool UseCodexAdvice => AdviceProviders != null;

	public bool MarkStages { get; set; }

	public bool MarkStatus { get; set; }

	public bool? MarkControlStatus { get; set; }

	public bool? MarkOtherStatus { get; set; }

	public bool? MarkImmuneStatus { get; set; }

	public bool? MarkImmuneDebuff { get; set; }

	public bool? MarkImmuneExpel { get; set; }

	public bool? MarkExtraPp { get; set; }

	public bool? MarkShield { get; set; }

	public bool MarkEquation { get; set; }

	public bool MarkBud { get; set; }

	public bool MarkLayer { get; set; }

	public bool MarkGangQi { get; set; }

	public bool MarkGuard { get; set; }

	public bool? MarkGuardReadouts { get; set; }

	public bool MarkQiYun { get; set; }

	public bool MarkShiYuan { get; set; }

	public bool MarkChongNeng { get; set; }

	public bool MarkQingFu { get; set; }

	public bool MarkHeavenFire { get; set; }

	public bool MarkRuinQi { get; set; }

	public bool MarkMedea { get; set; }

	public bool MarkOrpheus { get; set; }

	public bool MarkTalentResources { get; set; }

	public Dictionary<string, bool> BattleDisplayMarks { get; set; }

	public List<string> MarkDisplayOrder { get; set; }

	public List<string>? MarkGroupDisplayOrder { get; set; }

	public Dictionary<string, bool>? MarkGroupVisibility { get; set; }

	public bool FixedMarkBarHeight { get; set; }

	[JsonPropertyName("TianjiCounterDisplayOrder")]
	public List<string>? MimiCounterDisplayOrder { get; set; }

	public List<string>? BloodlineMarkDisplayOrder { get; set; }

	public List<string> BattleSummaryOrder { get; set; }

	public Dictionary<string, bool> BattleSummaryVisibility { get; set; }

	public bool MarkHealingBlock { get; set; }

	public bool MarkHits { get; set; }

	public bool MarkWeather { get; set; }

	public bool MarkShieldBreak { get; set; }

	public bool MarkPpUsed { get; set; }

	public bool MarkHpSum { get; set; }

	public string Version { get; set; }

	public string UiFontFamily { get; set; }

	public float UiFontSize { get; set; }

	public string UiFontFile { get; set; }

	public int UiFontScale { get; set; }

	public int UiTextOffset { get; set; }

	public string ColorCard { get; set; }

	public string ThemeArtworkId { get; set; }

	public string ThemeChromeStyle { get; set; }

	public ClientUiSkin? ClientUiTheme { get; set; }

	public BuiltInTheme? SelectedBuiltInTheme { get; set; }

	[JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingDefault)]
	public bool ClientUiCardWorkspace { get; set; }

	public string ColorCardHover { get; set; }

	public string? ColorCardActive { get; set; }

	[JsonIgnore]
	public string EffectiveCardActiveColor => ColorCardActive ?? ColorCardHover ?? "";

	public string ColorMilkName { get; set; }

	public string ToolbarHidden { get; set; }

	public bool ThemeGuofeng { get; set; }

	public bool ThemeDark { get; set; }

	public bool TrayIcon { get; set; }

	public string LastUin { get; set; }

	public AppConfig()
	{
		AttributeEquation = true;
		ElementalEater = true;
		FlowerPicker = true;
		BackgroundSceneCode = 10682369L;
		CombatModeData = 1;
		DefaultQuality = 2;
		FrameRateMode = 1;
		IdealWorkingSize = 400;
		IsAutoContinuation = true;
		IsAutoManagement = true;
		IsAutoRecovery = true;
		AntiBanAfterLadder = true;
		AntiBanWildScene = 18;
		AntiBanWildRivalId = 10u;
		IsCombatMode = true;
		ExtremeSmoothBackground = "";
		ExtremeBackgroundImageId = "";
		IsDetectEnabled = true;
		BroadcastFontPt = 10.5f;
		IsStuckMonitor = true;
		IsMatchGuard = true;
		IsCardModelProbe = true;
		IsSwapFix = true;
		IsNonDeletableMl = true;
		IsMachineLearning = true;
		IsMediaMuted = true;
		IsPreparednessEnabled = true;
		IsQuickTooltip = true;
		IsToolBarShown = true;
		IsVipImitationEnabled = true;
		RejectStallChallenges = true;
		UiAutoScale = true;
		CombatCountdownFix = true;
		PressurePlansJson = "";
		CustomPressurePreferencesJson = "";
		SkillPressurePreferences = new Dictionary<uint, JsonElement>();
		SharedDataAcceptances = new Dictionary<uint, SharedDataAcceptance>();
		SharedDataDefaultsHandled = new HashSet<uint>();
		HuiyingAcceptances = new Dictionary<uint, HuiyingAcceptance>();
		RecordLadder = true;
		RecordElement = true;
		RecordFree = true;
		EnablePacketRoutines = true;
		_windowScalePercent = 100;
		EnforceQqMatch = true;
		IsWatcherEnabled = true;
		IsWebBrowserSilent = true;
		BattleLowerQuality = true;
		TheaterMode = 2;
		TheaterScene = 163.1;
		RecordVideoFps = 24;
		QqGroupUrl = "";
		QqGroup = "1084767128";
		QqGroupKey = "";
		MisclickGuard = true;
		SuppressErrors = true;
		ResistSwapRefresh = true;
		ResPrefetch = true;
		OptimizationCycle = 60000;
		Scale = 1;
		SpeedFactor = 1.00m;
		GamePresentationRate = 24;
		GameInterpolationLoad = RifeLoadProfile.Balanced;
		MarkNaiWei = true;
		MarkDance = true;
		MarkYinYang = true;
		MarkDemon = true;
		MarkKuangShi = true;
		MarkLingYa = true;
		MarkSalem = true;
		MarkZhanYe = true;
		MarkXiaoyu = true;
		MarkStages = true;
		MarkStatus = true;
		MarkEquation = true;
		MarkBud = true;
		MarkLayer = true;
		MarkGangQi = true;
		MarkGuard = true;
		MarkQiYun = true;
		MarkShiYuan = true;
		MarkChongNeng = true;
		MarkQingFu = true;
		MarkHeavenFire = true;
		MarkRuinQi = true;
		MarkMedea = true;
		MarkOrpheus = true;
		MarkTalentResources = true;
		BattleDisplayMarks = new Dictionary<string, bool>(StringComparer.Ordinal);
		MarkDisplayOrder = new List<string>();
		BattleSummaryOrder = new List<string>();
		BattleSummaryVisibility = new Dictionary<string, bool>(StringComparer.Ordinal);
		MarkHealingBlock = true;
		MarkHits = true;
		MarkWeather = true;
		MarkShieldBreak = true;
		MarkPpUsed = true;
		MarkHpSum = true;
		Version = "4.6.6";
		UiFontFamily = "";
		UiFontSize = 9f;
		UiFontFile = "";
		UiFontScale = 100;
		ColorCard = "";
		ThemeArtworkId = "";
		ThemeChromeStyle = "";
		ColorCardHover = "";
		ColorMilkName = "";
		ToolbarHidden = string.Empty;
		LastUin = "";
	}
}
