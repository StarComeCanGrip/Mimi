using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed partial class CombatRules
{
	private readonly CombatModel _model;

	public BloodRules Blood { get; }

	public OrpheusMechanics Orpheus { get; }

	public WuShengMechanics WuSheng { get; }

	public BudMechanics Buds { get; }

	public FlatHealingMechanics FlatHealing { get; }

	public HealingBlockMechanics HealingBlock { get; }

	public TimedTargetMechanics TimedTargets { get; }

	public PercentageHealingMechanics PercentageHealing { get; }

	public HealingRateWindowMechanics HealingRateWindow { get; }

	public SoulChainMechanics SoulChain { get; }

	public ImmortalSealMechanics ImmortalSeals { get; }

	internal ContinuationClosureTracker ContinuationClosures { get; }

	public PermanentTargetMarkMechanics PermanentTargets { get; }

	internal XuanwuReversalMechanics Xuanwu { get; }

	public SkillBlindMechanics Blindness { get; }

	public PhotographyMechanics Photography { get; }

	public DataComputationMechanics Computation { get; }

	public CraneResonanceMechanics Crane { get; }

	internal FairytalePetalMechanics Fairytale { get; }

	internal VeilStanceMechanics Veil { get; }

	internal RedJadeEnergyMechanics RedJade { get; }

	internal JinyaoSleepMechanics Jinyao { get; }

	public YoulingMechanics Youling { get; }

	public GaruruMissileMechanics Garuru { get; }

	public DianaMoonEclipseMechanics Diana { get; }

	public SeaMomentumMechanics Sea { get; }

	public TwinIceMechanics TwinIce { get; }

	public YakRageMechanics YakRage { get; }

	public MorpheusMechanics Morpheus { get; }

	public DragonSoulMechanics DragonSoul { get; }

	public GuardFormulaObserver GuardFormula { get; }

	public A101GuardMechanics A101Guard { get; }

	public DessertGuardMechanics DessertGuard { get; }

	public CrownGuardMechanics CrownGuard { get; }

	public DawnGuardMechanics DawnGuard { get; }

	public GuardLifecycleMechanics GuardLifecycle { get; }

	public TimeRewindMechanics TimeRewind { get; }

	public ShadowRewindMechanics ShadowRewind { get; }

	public SandGoldMechanics SandGold { get; }

	public ThunderAngelMechanics ThunderAngel { get; }

	public RefractionMechanics Refraction { get; }

	public MoonFluxMechanics MoonFlux { get; }

	public FieldResourceMechanics FieldResources { get; }

	public PanlongMechanics Panlong { get; }

	public ExplicitContinuationMechanics ExplicitContinuations { get; }

	public ContinuationMechanics Continuations { get; }

	internal BattleExperienceSession? Experience { get; set; }

	public FlightDanceMechanics FlightDance { get; }

	public MirrorPhoenixMechanics MirrorPhoenix { get; }

	public SatietyMechanics Satiety { get; }

	public SpiritLureMechanics SpiritLure { get; }

	public PandoraTorrentMechanics PandoraTorrent { get; }

	public NightKingMechanics NightKing { get; }

	public LieMarkMechanics Lies { get; }

	public RoundDelayMonitor Delay { get; }
	internal DecisionPhase Phase { get; set; }
	internal long DecisionRevision { get; set; }
	internal long? DecisionOpenedAtMs { get; set; }

	public const uint QiYunSkill = 3268u;

	public CombatRules(CombatModel model)
	{
		Delay = new RoundDelayMonitor();
		_model = model;
		Blood = new BloodRules(model);
		Orpheus = new OrpheusMechanics(model);
		WuSheng = new WuShengMechanics(model);
		Buds = new BudMechanics(model);
		FlatHealing = new FlatHealingMechanics(model, Buds);
		HealingBlock = new HealingBlockMechanics(model);
		PercentageHealing = new PercentageHealingMechanics(model);
		HealingRateWindow = new HealingRateWindowMechanics(model);
		SoulChain = new SoulChainMechanics(model);
		ImmortalSeals = new ImmortalSealMechanics(model);
		ContinuationClosures = new ContinuationClosureTracker(model);
		PermanentTargets = new PermanentTargetMarkMechanics(model);
		Xuanwu = new XuanwuReversalMechanics(model);
		Blindness = new SkillBlindMechanics(model);
		FlatHealing.yX9gka3tBk1 = Blindness.mY1Hrrm2UWA;
		Photography = new PhotographyMechanics(model);
		Computation = new DataComputationMechanics(model);
		Crane = new CraneResonanceMechanics(model);
		Fairytale = new FairytalePetalMechanics(model);
		Veil = new VeilStanceMechanics(model);
		RedJade = new RedJadeEnergyMechanics(model);
		Jinyao = new JinyaoSleepMechanics(model);
		Youling = new YoulingMechanics(model);
		Garuru = new GaruruMissileMechanics(model);
		Diana = new DianaMoonEclipseMechanics(model);
		Sea = new SeaMomentumMechanics(model);
		TwinIce = new TwinIceMechanics(model);
		YakRage = new YakRageMechanics(model, Buds);
		Morpheus = new MorpheusMechanics(model);
		DragonSoul = new DragonSoulMechanics(model);
		GuardFormula = new GuardFormulaObserver(model);
		TimedTargets = new TimedTargetMechanics(model, GuardFormula);
		A101Guard = new A101GuardMechanics(model);
		DessertGuard = new DessertGuardMechanics(model);
		CrownGuard = new CrownGuardMechanics(model);
		DawnGuard = new DawnGuardMechanics(model);
		GuardLifecycle = new GuardLifecycleMechanics(model)
		{
			ConfirmedPrimary = GuardFormula.IsConfirmedPrimary,
			ConfirmedPrimaryAttempt = GuardFormula.IsConfirmedPrimaryAttempt,
			FirstActor = GuardFormula.IsFirstActor
		};
		TimeRewind = new TimeRewindMechanics(model);
		ShadowRewind = new ShadowRewindMechanics(model);
		SandGold = new SandGoldMechanics(model);
		ThunderAngel = new ThunderAngelMechanics(model);
		Refraction = new RefractionMechanics(model);
		MoonFlux = new MoonFluxMechanics(model);
		FieldResources = new FieldResourceMechanics(model);
		Panlong = new PanlongMechanics(model);
		ExplicitContinuations = new ExplicitContinuationMechanics(model);
		Continuations = new ContinuationMechanics(model);
		FlightDance = new FlightDanceMechanics(model, Continuations);
		MirrorPhoenix = new MirrorPhoenixMechanics(model, Continuations);
		Satiety = new SatietyMechanics(model);
		SpiritLure = new SpiritLureMechanics(model);
		PandoraTorrent = new PandoraTorrentMechanics(model, Continuations);
		NightKing = new NightKingMechanics(model);
		Lies = new LieMarkMechanics(model);
	}

	private readonly List<byte[]> _reports = new();
	private uint? _reportRound;
	private readonly Dictionary<(bool Mine, int Index), int> _layers = new();

	internal bool WnIgj0KIDWu(uint round, byte[] payload) =>
		_reportRound == round && _reports.Any(seen => seen.AsSpan().SequenceEqual(payload));

	internal void GergjEhE5Ni(uint round, byte[] payload)
	{
		if (_reportRound != round)
		{
			_reports.Clear();
			_reportRound = round;
		}
		_reports.Add((byte[])payload.Clone());
	}

	private List<SpiritState> Team(bool mine) => mine ? _model.MySpirits : _model.RivalSpirits;
	private uint Owner(bool mine) => mine ? _model.MyUin : _model.RivalUin;
	private int ActiveIndex(bool mine) => mine ? _model.MyActiveIndex : _model.RivalActiveIndex;
	private IEnumerable<SpiritState> AllSpirits => _model.MySpirits.Concat(_model.RivalSpirits);

	private bool TrySide(uint owner, out bool mine)
	{
		mine = owner == _model.MyUin;
		return mine || owner == _model.RivalUin;
	}

	public void Reset()
	{
		Phase = DecisionPhase.Ready;
		DecisionRevision = 0;
		DecisionOpenedAtMs = null;
		Experience = null;
		Buds.Reset();
		FlatHealing.Reset();
		HealingBlock.Reset();
		TimedTargets.Reset();
		PercentageHealing.Reset();
		HealingRateWindow.Reset();
		SoulChain.Reset();
		ImmortalSeals.Reset();
		ContinuationClosures.bBnHx8qlata();
		PermanentTargets.Reset();
		Xuanwu.Cj3HFGcGuNg();
		Blindness.Reset();
		Photography.Reset();
		Computation.Reset();
		Crane.Reset();
		Fairytale.YUig21W6yLr();
		Veil.yivHe7wNjMx();
		RedJade.hcSHG7Ai4bl();
		Jinyao.EOPgzLy55Bk();
		Youling.Reset();
		Garuru.Reset();
		Diana.Reset();
		Sea.Reset();
		TwinIce.Reset();
		YakRage.Reset();
		Morpheus.Reset();
		DragonSoul.Reset();
		GuardFormula.Reset();
		A101Guard.Reset();
		DessertGuard.Reset();
		CrownGuard.Reset();
		DawnGuard.Reset();
		GuardLifecycle.Reset();
		TimeRewind.Reset();
		ShadowRewind.Reset();
		SandGold.Reset();
		ThunderAngel.Reset();
		Refraction.Reset();
		MoonFlux.Reset();
		FieldResources.Reset();
		Panlong.Reset();
		ExplicitContinuations.Reset();
		Continuations.Reset();
		FlightDance.Reset();
		MirrorPhoenix.Reset();
		Satiety.Reset();
		SpiritLure.Reset();
		PandoraTorrent.Reset();
		NightKing.Reset();
		Lies.Reset();
		_layers.Clear();
		ResetGangQi();
		ClearGuardRound();
		_guardNotices.Clear();
		_guardRound = null;
		_reports.Clear();
		_reportRound = null;
		foreach (var spirit in AllSpirits)
		{
			spirit.GuardEffects.Clear();
			spirit.Guard.Clear();
			spirit.TalentDisplayMarks.Remove("a101/guard-timing");
			spirit.TalentDisplayMarks.Remove("guard/permanent");
		}
		Blood.Reset();
		Orpheus.Reset();
		WuSheng.Reset();
	}

	public BudState BudOf(bool mine, int index) => Buds.Of(mine, index);
	public int LayerOf(bool mine, int index) => _layers.GetValueOrDefault((mine, index));

	public void OnBattleStart(CombatCatalog? catalog = null)
	{
		Photography.Begin();
		FlatHealing.Begin();
		HealingBlock.Begin();
		TimedTargets.Begin(catalog);
		PercentageHealing.Begin();
		HealingRateWindow.Begin();
		SoulChain.Begin();
		ImmortalSeals.Begin();
		PermanentTargets.Begin();
		Xuanwu.h7bHF6RRRNU();
		Computation.Begin();
		Crane.Begin();
		Fairytale.MEwg2fwa6kV();
		Veil.DkiHenuHv5v();
		RedJade.UMIHGncJxSN();
		Jinyao.b3Kgz89pNR4();
		Youling.Begin();
		Garuru.Begin();
		Diana.Begin();
		Sea.Begin();
		TwinIce.Begin();
		YakRage.Begin();
		Morpheus.Begin();
		DragonSoul.Begin();
		DessertGuard.Begin();
		CrownGuard.Begin();
		TimeRewind.Begin();
		ShadowRewind.Begin();
		SandGold.Begin();
		ThunderAngel.Begin();
		Refraction.Begin();
		MoonFlux.Begin();
		FieldResources.Begin();
		Panlong.Begin();
		ExplicitContinuations.Begin();
		Continuations.Begin();
		FlightDance.Begin();
		MirrorPhoenix.Begin();
		Satiety.Begin();
		SpiritLure.Begin();
		PandoraTorrent.Begin();
		NightKing.Begin();
		Lies.Begin();
		Orpheus.Begin();
		WuSheng.SyncActive();
		Buds.SyncActive();
		BeginGangQi();
		RefreshGang(null);
		GuardLifecycle.Apply(null);
		RefreshGuardMarks();
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		Photography.OnReplace(cs);
		FlatHealing.OnReplace(cs);
		HealingBlock.OnReplace(cs);
		TimedTargets.OnReplace(cs);
		PercentageHealing.OnReplace(cs);
		HealingRateWindow.OnReplace(cs);
		SoulChain.OnReplace(cs);
		ImmortalSeals.OnReplace(cs);
		ContinuationClosures.pWcHxYEGBre(cs);
		PermanentTargets.OnReplace(cs);
		Computation.OnReplace(cs);
		Crane.OnReplace(cs);
		Fairytale.dVIg9bQs116(cs);
		Veil.Uv4He3i93he(cs);
		RedJade.zoRHG35R7JY(cs);
		Jinyao.ImagzDhh57f(cs);
		Youling.OnReplace(cs);
		Garuru.OnReplace(cs);
		Diana.OnReplace(cs);
		Sea.OnReplace(cs);
		TwinIce.OnReplace(cs);
		YakRage.OnReplace(cs);
		Morpheus.OnReplace(cs);
		DragonSoul.OnReplace(cs);
		GuardFormula.OnReplace(cs);
		A101Guard.OnReplace(cs);
		DessertGuard.OnReplace(cs);
		CrownGuard.OnReplace(cs);
		DawnGuard.OnReplace(cs);
		GuardLifecycle.OnReplace(cs);
		TimeRewind.OnReplace(cs);
		ShadowRewind.OnReplace(cs);
		SandGold.OnReplace(cs);
		ThunderAngel.OnReplace(cs);
		Refraction.OnReplace(cs);
		MoonFlux.OnReplace(cs);
		FieldResources.OnReplace(cs);
		Panlong.OnReplace(cs);
		ExplicitContinuations.OnReplace(cs);
		Continuations.OnReplace(cs);
		bool replaced = TrySide(cs.Id, out bool mine) && cs.OldIndex != cs.NewIndex;
		if (replaced && BattleState.Find(Team(mine), cs.OldIndex) is { } outgoing)
		{
			outgoing.QiYunTurns = 0;
		}
		FlightDance.OnReplace(cs);
		MirrorPhoenix.OnReplace(cs);
		Satiety.OnReplace(cs);
		SpiritLure.OnReplace(cs);
		PandoraTorrent.OnReplace(cs);
		NightKing.OnReplace(cs);
		Lies.OnReplace(cs);
		Orpheus.OnReplace();
		WuSheng.OnReplace(cs);
		Buds.SyncActive();
		if (replaced) ClearGangProgress(mine, cs.OldIndex);
		RefreshGang(null);
		RefreshPermanentGuards(null);
		GuardLifecycle.Apply(null);
		RefreshGuardMarks();
	}

	public void OnRound(FightResult res, CombatCatalog? cat, Action<string>? trace)
	{
		WuSheng.SyncActive();
		ObserveLayers(res);
		RefreshGang(cat);
		RefreshQiYun(true);
		RefreshQiYun(false);
		Blood.Trace = trace;
		Blood.OnRound(res, cat);
		Morpheus.Refresh(cat);
		DragonSoul.Refresh(cat);
	}

	private void RefreshQiYun(bool mine)
	{
		uint owner = Owner(mine);
		int active = ActiveIndex(owner == _model.MyUin);
		foreach (var spirit in Team(mine))
		{
			spirit.QiYunTurns = !spirit.Died && spirit.Index == active
				? Continuations.r77gwXFYjH1(owner, (byte)spirit.Index) : 0;
		}
	}

	private void ObserveLayers(FightResult result)
	{
		foreach (var block in result.Blocks)
		{
			if (block.Value is not AttackResInfo action || RuleBook.Skill(action.SkillId)?.Has(SkillEffectKind.Layer) != true ||
				action.OffenseId == action.DefenseId || !TrySide(action.OffenseId, out _) || !TrySide(action.DefenseId, out bool mine)) continue;
			int index = action.DefenseIndex;
			if (BattleState.Find(Team(mine), index) is not { Id: > 0 }) continue;
			if (action.SkillType == 1 || (action.SkillType == 5 && action.AttackAffects.Any(effect =>
				effect.Id == action.DefenseId && effect.Index == index)))
			{
				_layers[(mine, index)] = LayerPolicy.Add(LayerOf(mine, index));
			}
		}
	}
}
