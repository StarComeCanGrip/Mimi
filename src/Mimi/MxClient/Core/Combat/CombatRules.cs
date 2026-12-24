using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class CombatRules
{
	[CompilerGenerated]
	private sealed class CallbackScope184_0
	{
		public byte[] KBkExcxN821;

		static CallbackScope184_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope196_0
	{
		public AttackResInfo j0REx5VWgp3;

		static CallbackScope196_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope197_0
	{
		public bool PLtEx8alDtE;

		public int PS1ExOA8hIo;

		static CallbackScope197_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CallbackScope198_0
	{
		public CombatRules cgfExDD1Nld;

		public Dictionary<(bool, int), ushort> tFkExJBBle8;

		public int dcwExdODqvv;

		public int soeExYuVsWI;
	}

	[CompilerGenerated]
	private sealed class CallbackScope198_1
	{
		public uint ET0ExeBN0sA;

		public AttackResInfo UOsExiUDtiQ;

		static CallbackScope198_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope203_0
	{
		public AttackResInfo znuExaKbITW;

		public int O5oEx3UKfFE;

		public bool j6JExVL5t2a;

		static CallbackScope203_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope203_1
	{
		public AttackResInfo Q5TExWJeT6W;

		static CallbackScope203_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope204_0
	{
		public uint MrkExva2xGX;

		static CallbackScope204_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly CombatModel TbfgjafcsI4;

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

	[CompilerGenerated]
	private readonly ContinuationClosureTracker cUHgjmAbas9;

	public PermanentTargetMarkMechanics PermanentTargets { get; }

	[CompilerGenerated]
	private readonly XuanwuReversalMechanics CBogjw6lGNI;

	public SkillBlindMechanics Blindness { get; }

	public PhotographyMechanics Photography { get; }

	public DataComputationMechanics Computation { get; }

	public CraneResonanceMechanics Crane { get; }

	[CompilerGenerated]
	private readonly FairytalePetalMechanics S0FgjQgEyND;

	[CompilerGenerated]
	private readonly VeilStanceMechanics lurgjNsCDuQ;

	[CompilerGenerated]
	private readonly RedJadeEnergyMechanics wIMgj2MMNn4;

	[CompilerGenerated]
	private readonly JinyaoSleepMechanics pbngj9wiaAC;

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

	public FlightDanceMechanics FlightDance { get; }

	public MirrorPhoenixMechanics MirrorPhoenix { get; }

	public SatietyMechanics Satiety { get; }

	public SpiritLureMechanics SpiritLure { get; }

	public PandoraTorrentMechanics PandoraTorrent { get; }

	public NightKingMechanics NightKing { get; }

	public LieMarkMechanics Lies { get; }

	public RoundDelayMonitor Delay { get; }

	private readonly Dictionary<(bool, int), int> qPkgZYtreUV;

	private readonly Dictionary<(bool, int), int> FMagZ441dTV;

	private readonly Dictionary<(bool, int), int> uJAgZeFX3Gd;

	private readonly HashSet<(bool, int, int)> hj7gZiRnRct;

	private readonly HashSet<uint> X5mgZFxXBYE;

	private readonly HashSet<(bool, int)> LQXgZ73HuJZ;

	private uint? IAjgZnE3APm;

	private readonly Dictionary<AttackResInfo, int> o6VgZaKgjNG;

	private bool zOfgZ3FtmhW;

	private readonly Dictionary<(bool, int), int> xZvgZV0Mfyg;

	private readonly HashSet<uint> bHpgZlxdBWe;

	private readonly Dictionary<(uint, byte, uint), int> f6agZIyhnSr;

	private readonly HashSet<(uint, byte, uint)> n2KgZW046sR;

	private readonly HashSet<uint> OHUgZqnwLwj;

	private readonly HashSet<(uint, int)> DLugZvaa13h;

	private readonly List<ContinuationEffectNotice> RJngZBu4Tlf;

	private uint? no4gZjIioZi;

	private readonly List<byte[]> f6wgZZAJwRT;

	private uint? dV8gZUB9gHi;

	public const uint QiYunSkill = 3268u;

	public CombatRules(CombatModel model)
	{
		this.Delay = new RoundDelayMonitor();
		qPkgZYtreUV = new Dictionary<(bool, int), int>();
		FMagZ441dTV = new Dictionary<(bool, int), int>();
		uJAgZeFX3Gd = new Dictionary<(bool, int), int>();
		hj7gZiRnRct = new HashSet<(bool, int, int)>();
		X5mgZFxXBYE = new HashSet<uint>();
		LQXgZ73HuJZ = new HashSet<(bool, int)>();
		o6VgZaKgjNG = new Dictionary<AttackResInfo, int>();
		xZvgZV0Mfyg = new Dictionary<(bool, int), int>();
		bHpgZlxdBWe = new HashSet<uint>();
		f6agZIyhnSr = new Dictionary<(uint, byte, uint), int>();
		n2KgZW046sR = new HashSet<(uint, byte, uint)>();
		OHUgZqnwLwj = new HashSet<uint>();
		DLugZvaa13h = new HashSet<(uint, int)>();
		RJngZBu4Tlf = new List<ContinuationEffectNotice>();
		f6wgZZAJwRT = new List<byte[]>();
		TbfgjafcsI4 = model;
		this.Blood = new BloodRules(model);
		this.Orpheus = new OrpheusMechanics(model);
		this.WuSheng = new WuShengMechanics(model);
		this.Buds = new BudMechanics(model);
		this.FlatHealing = new FlatHealingMechanics(model, Buds);
		this.HealingBlock = new HealingBlockMechanics(model);
		this.PercentageHealing = new PercentageHealingMechanics(model);
		this.HealingRateWindow = new HealingRateWindowMechanics(model);
		this.SoulChain = new SoulChainMechanics(model);
		this.ImmortalSeals = new ImmortalSealMechanics(model);
		cUHgjmAbas9 = new ContinuationClosureTracker(model);
		this.PermanentTargets = new PermanentTargetMarkMechanics(model);
		CBogjw6lGNI = new XuanwuReversalMechanics(model);
		this.Blindness = new SkillBlindMechanics(model);
		FlatHealing.yX9gka3tBk1 = Blindness.mY1Hrrm2UWA;
		this.Photography = new PhotographyMechanics(model);
		this.Computation = new DataComputationMechanics(model);
		this.Crane = new CraneResonanceMechanics(model);
		S0FgjQgEyND = new FairytalePetalMechanics(model);
		lurgjNsCDuQ = new VeilStanceMechanics(model);
		wIMgj2MMNn4 = new RedJadeEnergyMechanics(model);
		pbngj9wiaAC = new JinyaoSleepMechanics(model);
		this.Youling = new YoulingMechanics(model);
		this.Garuru = new GaruruMissileMechanics(model);
		this.Diana = new DianaMoonEclipseMechanics(model);
		this.Sea = new SeaMomentumMechanics(model);
		this.TwinIce = new TwinIceMechanics(model);
		this.YakRage = new YakRageMechanics(model, Buds);
		this.Morpheus = new MorpheusMechanics(model);
		this.DragonSoul = new DragonSoulMechanics(model);
		this.GuardFormula = new GuardFormulaObserver(model);
		this.TimedTargets = new TimedTargetMechanics(model, GuardFormula);
		this.A101Guard = new A101GuardMechanics(model);
		this.DessertGuard = new DessertGuardMechanics(model);
		this.CrownGuard = new CrownGuardMechanics(model);
		this.DawnGuard = new DawnGuardMechanics(model);
		this.GuardLifecycle = new GuardLifecycleMechanics(model)
		{
			ConfirmedPrimary = GuardFormula.IsConfirmedPrimary,
			ConfirmedPrimaryAttempt = GuardFormula.IsConfirmedPrimaryAttempt,
			FirstActor = GuardFormula.IsFirstActor
		};
		this.TimeRewind = new TimeRewindMechanics(model);
		this.ShadowRewind = new ShadowRewindMechanics(model);
		this.SandGold = new SandGoldMechanics(model);
		this.ThunderAngel = new ThunderAngelMechanics(model);
		this.Refraction = new RefractionMechanics(model);
		this.MoonFlux = new MoonFluxMechanics(model);
		this.FieldResources = new FieldResourceMechanics(model);
		this.Panlong = new PanlongMechanics(model);
		this.ExplicitContinuations = new ExplicitContinuationMechanics(model);
		this.Continuations = new ContinuationMechanics(model);
		this.FlightDance = new FlightDanceMechanics(model, Continuations);
		this.MirrorPhoenix = new MirrorPhoenixMechanics(model, Continuations);
		this.Satiety = new SatietyMechanics(model);
		this.SpiritLure = new SpiritLureMechanics(model);
		this.PandoraTorrent = new PandoraTorrentMechanics(model, Continuations);
		this.NightKing = new NightKingMechanics(model);
		this.Lies = new LieMarkMechanics(model);
	}

	[SpecialName]
	[CompilerGenerated]
	internal ContinuationClosureTracker LAdgj8I7Zf6()
	{
		return cUHgjmAbas9;
	}

	[SpecialName]
	[CompilerGenerated]
	internal XuanwuReversalMechanics hUJgjDdg2ql()
	{
		return CBogjw6lGNI;
	}

	[SpecialName]
	[CompilerGenerated]
	internal FairytalePetalMechanics AUAgjdj971t()
	{
		return S0FgjQgEyND;
	}

	[SpecialName]
	[CompilerGenerated]
	internal VeilStanceMechanics tcvgj4IyNQF()
	{
		return lurgjNsCDuQ;
	}

	[SpecialName]
	[CompilerGenerated]
	internal RedJadeEnergyMechanics KY4gjinaItc()
	{
		return wIMgj2MMNn4;
	}

	[SpecialName]
	[CompilerGenerated]
	internal JinyaoSleepMechanics LpSgj7PHJv7()
	{
		return pbngj9wiaAC;
	}

	internal bool WnIgj0KIDWu(uint P_0, byte[] P_1)
	{
		CallbackScope184_0 CS_0024_003C_003E8__locals2 = new CallbackScope184_0();
		CS_0024_003C_003E8__locals2.KBkExcxN821 = P_1;
		if (dV8gZUB9gHi == P_0)
		{
			return f6wgZZAJwRT.Any((byte[] seen) => seen.AsSpan().SequenceEqual(CS_0024_003C_003E8__locals2.KBkExcxN821));
		}
		return false;
	}

	internal void GergjEhE5Ni(uint P_0, byte[] P_1)
	{
		if (dV8gZUB9gHi != P_0)
		{
			f6wgZZAJwRT.Clear();
			dV8gZUB9gHi = P_0;
		}
		f6wgZZAJwRT.Add((byte[])P_1.Clone());
	}

	public void Reset()
	{
		Buds.Reset();
		FlatHealing.Reset();
		HealingBlock.Reset();
		TimedTargets.Reset();
		PercentageHealing.Reset();
		HealingRateWindow.Reset();
		SoulChain.Reset();
		ImmortalSeals.Reset();
		LAdgj8I7Zf6().bBnHx8qlata();
		PermanentTargets.Reset();
		hUJgjDdg2ql().Cj3HFGcGuNg();
		Blindness.Reset();
		Photography.Reset();
		Computation.Reset();
		Crane.Reset();
		AUAgjdj971t().YUig21W6yLr();
		tcvgj4IyNQF().yivHe7wNjMx();
		KY4gjinaItc().hcSHG7Ai4bl();
		LpSgj7PHJv7().EOPgzLy55Bk();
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
		qPkgZYtreUV.Clear();
		FMagZ441dTV.Clear();
		uJAgZeFX3Gd.Clear();
		hj7gZiRnRct.Clear();
		X5mgZFxXBYE.Clear();
		LQXgZ73HuJZ.Clear();
		IAjgZnE3APm = null;
		o6VgZaKgjNG.Clear();
		zOfgZ3FtmhW = false;
		xZvgZV0Mfyg.Clear();
		bHpgZlxdBWe.Clear();
		f6agZIyhnSr.Clear();
		n2KgZW046sR.Clear();
		OHUgZqnwLwj.Clear();
		DLugZvaa13h.Clear();
		RJngZBu4Tlf.Clear();
		no4gZjIioZi = null;
		f6wgZZAJwRT.Clear();
		dV8gZUB9gHi = null;
		foreach (SpiritState item in TbfgjafcsI4.MySpirits.Concat(TbfgjafcsI4.RivalSpirits))
		{
			item.GuardEffects.Clear();
			item.Guard.Clear();
			item.TalentDisplayMarks.Remove("a101/guard-timing");
			item.TalentDisplayMarks.Remove("guard/permanent");
		}
		Blood.Reset();
		Orpheus.Reset();
		WuSheng.Reset();
	}

	public BudState BudOf(bool mine, int index)
	{
		return Buds.Of(mine, index);
	}

	public int LayerOf(bool mine, int index)
	{
		if (!xZvgZV0Mfyg.TryGetValue((mine, index), out var value))
		{
			return 0;
		}
		return value;
	}

	public string GangQiLabel(bool mine, int index)
	{
		if (!FMagZ441dTV.TryGetValue((mine, index), out var value) || value <= 0)
		{
			return "";
		}
		int value2;
		return GangQiPolicy.Label(value, uJAgZeFX3Gd.TryGetValue((mine, index), out value2) ? value2 : 2);
	}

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
		hUJgjDdg2ql().h7bHF6RRRNU();
		Computation.Begin();
		Crane.Begin();
		AUAgjdj971t().MEwg2fwa6kV();
		tcvgj4IyNQF().DkiHenuHv5v();
		KY4gjinaItc().UMIHGncJxSN();
		LpSgj7PHJv7().b3Kgz89pNR4();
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
		(bool, List<SpiritState>)[] array = new(bool, List<SpiritState>)[2]
		{
			(true, TbfgjafcsI4.MySpirits),
			(false, TbfgjafcsI4.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(bool, List<SpiritState>) tuple = array[i];
			var (item, _) = tuple;
			foreach (SpiritState item2 in tuple.Item2)
			{
				if (BloodRules.HasAwakenedTalent(item2, 78) || BloodRules.HasAwakenedTalent(item2, 79))
				{
					qPkgZYtreUV[(item, item2.Index)] = 6;
				}
			}
		}
		zOfgZ3FtmhW = true;
		RefreshGang(null);
		GuardLifecycle.Apply(null);
		a8wgjSXBbyq();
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
		LAdgj8I7Zf6().pWcHxYEGBre(cs);
		PermanentTargets.OnReplace(cs);
		Computation.OnReplace(cs);
		Crane.OnReplace(cs);
		AUAgjdj971t().dVIg9bQs116(cs);
		tcvgj4IyNQF().Uv4He3i93he(cs);
		KY4gjinaItc().zoRHG35R7JY(cs);
		LpSgj7PHJv7().ImagzDhh57f(cs);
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
		if (cs.OldIndex != cs.NewIndex && (cs.Id == TbfgjafcsI4.MyUin || cs.Id == TbfgjafcsI4.RivalUin))
		{
			SpiritState spiritState = BattleState.Find((cs.Id == TbfgjafcsI4.MyUin) ? TbfgjafcsI4.MySpirits : TbfgjafcsI4.RivalSpirits, cs.OldIndex);
			if (spiritState != null)
			{
				spiritState.QiYunTurns = 0;
			}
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
		bool flag = cs.Id == TbfgjafcsI4.MyUin;
		if ((flag || cs.Id == TbfgjafcsI4.RivalUin) && cs.OldIndex != cs.NewIndex)
		{
			IpcgjPFE8vY(flag, cs.OldIndex);
		}
		RefreshGang(null);
		iiYgjceACH1(null);
		GuardLifecycle.Apply(null);
		a8wgjSXBbyq();
	}

	public void OnRound(FightResult res, CombatCatalog? cat, Action<string>? trace)
	{
		WuSheng.SyncActive();
		IxTgjKg1CNK(res);
		RefreshGang(cat);
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(TbfgjafcsI4.MyUin, TbfgjafcsI4.MySpirits),
			(TbfgjafcsI4.RivalUin, TbfgjafcsI4.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (num, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				item.QiYunTurns = ((!item.Died && item.Index == ((num == TbfgjafcsI4.MyUin) ? TbfgjafcsI4.MyActiveIndex : TbfgjafcsI4.RivalActiveIndex)) ? Continuations.r77gwXFYjH1(num, (byte)item.Index) : 0);
			}
		}
		Blood.Trace = trace;
		Blood.OnRound(res, cat);
		Morpheus.Refresh(cat);
		DragonSoul.Refresh(cat);
	}

	public int FoeGangB(bool casterMine)
	{
		int num = 0;
		foreach (KeyValuePair<(bool, int), int> item in FMagZ441dTV)
		{
			if (item.Key.Item1 == !casterMine)
			{
				num += item.Value;
			}
		}
		return num;
	}

	internal int? ovDgjuSHh55(AttackResInfo P_0)
	{
		if (!o6VgZaKgjNG.TryGetValue(P_0, out var value))
		{
			return null;
		}
		return value;
	}

	private void IxTgjKg1CNK(FightResult P_0)
	{
		foreach (FightBlock block in P_0.Blocks)
		{
			CallbackScope196_0 CS_0024_003C_003E8__locals17 = new CallbackScope196_0();
			object value = block.Value;
			CS_0024_003C_003E8__locals17.j0REx5VWgp3 = value as AttackResInfo;
			if (CS_0024_003C_003E8__locals17.j0REx5VWgp3 == null)
			{
				continue;
			}
			SkillRule skillRule = RuleBook.Skill(CS_0024_003C_003E8__locals17.j0REx5VWgp3.SkillId);
			if (skillRule == null || !skillRule.Has(SkillEffectKind.Layer) || CS_0024_003C_003E8__locals17.j0REx5VWgp3.OffenseId == CS_0024_003C_003E8__locals17.j0REx5VWgp3.DefenseId || (CS_0024_003C_003E8__locals17.j0REx5VWgp3.OffenseId != TbfgjafcsI4.MyUin && CS_0024_003C_003E8__locals17.j0REx5VWgp3.OffenseId != TbfgjafcsI4.RivalUin))
			{
				continue;
			}
			bool flag = CS_0024_003C_003E8__locals17.j0REx5VWgp3.DefenseId == TbfgjafcsI4.MyUin;
			if (flag || CS_0024_003C_003E8__locals17.j0REx5VWgp3.DefenseId == TbfgjafcsI4.RivalUin)
			{
				SpiritState spiritState = BattleState.Find(flag ? TbfgjafcsI4.MySpirits : TbfgjafcsI4.RivalSpirits, CS_0024_003C_003E8__locals17.j0REx5VWgp3.DefenseIndex);
				if (spiritState != null && spiritState.Id != 0 && (CS_0024_003C_003E8__locals17.j0REx5VWgp3.SkillType == 1 || (CS_0024_003C_003E8__locals17.j0REx5VWgp3.SkillType == 5 && CS_0024_003C_003E8__locals17.j0REx5VWgp3.AttackAffects.Any((AttackAffect affect) => affect.Id == CS_0024_003C_003E8__locals17.j0REx5VWgp3.DefenseId && affect.Index == CS_0024_003C_003E8__locals17.j0REx5VWgp3.DefenseIndex))))
				{
					(bool, byte) tuple = (flag, CS_0024_003C_003E8__locals17.j0REx5VWgp3.DefenseIndex);
					Dictionary<(bool, int), int> dictionary = xZvgZV0Mfyg;
					(bool, byte) tuple2 = tuple;
					dictionary[(tuple2.Item1, tuple2.Item2)] = LayerPolicy.Add(LayerOf(flag, CS_0024_003C_003E8__locals17.j0REx5VWgp3.DefenseIndex));
				}
			}
		}
	}

	private void IpcgjPFE8vY(bool P_0, int P_1)
	{
		CallbackScope197_0 CS_0024_003C_003E8__locals4 = new CallbackScope197_0();
		CS_0024_003C_003E8__locals4.PLtEx8alDtE = P_0;
		CS_0024_003C_003E8__locals4.PS1ExOA8hIo = P_1;
		hj7gZiRnRct.RemoveWhere(((bool Mine, int Owner, int Target) key) => key.Mine == CS_0024_003C_003E8__locals4.PLtEx8alDtE && key.Owner == CS_0024_003C_003E8__locals4.PS1ExOA8hIo);
	}

	public void ObserveGangQiRound(FightResult res, CombatCatalog? cat)
	{
		CallbackScope198_0 P_ = new CallbackScope198_0
		{
			cgfExDD1Nld = this
		};
		o6VgZaKgjNG.Clear();
		uint? iAjgZnE3APm = IAjgZnE3APm;
		if (iAjgZnE3APm.HasValue)
		{
			uint valueOrDefault = iAjgZnE3APm.GetValueOrDefault();
			if (res.Round < valueOrDefault)
			{
				return;
			}
		}
		if (IAjgZnE3APm != res.Round)
		{
			if (res.Round > IAjgZnE3APm.GetValueOrDefault() + 1)
			{
				zOfgZ3FtmhW = false;
			}
			IAjgZnE3APm = res.Round;
			X5mgZFxXBYE.Clear();
		}
		if (qPkgZYtreUV.Count == 0 && !res.Blocks.Any((FightBlock block) => block.Value is AttackResInfo attackResInfo && attackResInfo.SkillId == 3268))
		{
			return;
		}
		P_.dcwExdODqvv = TbfgjafcsI4.MyActiveIndex;
		P_.soeExYuVsWI = TbfgjafcsI4.RivalActiveIndex;
		P_.tFkExJBBle8 = new Dictionary<(bool, int), ushort>();
		(bool, List<SpiritState>)[] array = new(bool, List<SpiritState>)[2]
		{
			(true, TbfgjafcsI4.MySpirits),
			(false, TbfgjafcsI4.RivalSpirits)
		};
		for (int num = 0; num < array.Length; num++)
		{
			(bool, List<SpiritState>) tuple = array[num];
			var (item, _) = tuple;
			foreach (SpiritState item2 in tuple.Item2)
			{
				P_.tFkExJBBle8[(item, item2.Index)] = item2.Hp;
			}
		}
		foreach (FightBlock block in res.Blocks)
		{
			CallbackScope198_1 CS_0024_003C_003E8__locals32 = new CallbackScope198_1();
			if (block.Value is BuffAffect buffAffect)
			{
				Ewegj5vefcC(buffAffect, ref P_);
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					Ewegj5vefcC(other, ref P_);
				}
				continue;
			}
			object value = block.Value;
			CS_0024_003C_003E8__locals32.UOsExiUDtiQ = value as AttackResInfo;
			if (CS_0024_003C_003E8__locals32.UOsExiUDtiQ == null)
			{
				continue;
			}
			bool P_2;
			bool flag = S8CgjrZ7CGJ(CS_0024_003C_003E8__locals32.UOsExiUDtiQ.OffenseId, out P_2, ref P_);
			if (flag)
			{
				if (CS_0024_003C_003E8__locals32.UOsExiUDtiQ.SkillType == 2)
				{
					uint skillId = CS_0024_003C_003E8__locals32.UOsExiUDtiQ.SkillId;
					if (skillId >= 1 && skillId <= 6)
					{
						cuegjLxd3er(P_2, (int)CS_0024_003C_003E8__locals32.UOsExiUDtiQ.SkillId, ref P_);
						goto IL_046d;
					}
				}
				if (CS_0024_003C_003E8__locals32.UOsExiUDtiQ.SkillType == 1)
				{
					cuegjLxd3er(P_0: true, TbfgjafcsI4.pgCgvcQMYPb(CS_0024_003C_003E8__locals32.UOsExiUDtiQ, TbfgjafcsI4.MyUin, P_.dcwExdODqvv), ref P_);
					cuegjLxd3er(P_0: false, TbfgjafcsI4.pgCgvcQMYPb(CS_0024_003C_003E8__locals32.UOsExiUDtiQ, TbfgjafcsI4.RivalUin, P_.soeExYuVsWI), ref P_);
				}
			}
			goto IL_046d;
			IL_054c:
			CS_0024_003C_003E8__locals32.ET0ExeBN0sA = (P_2 ? TbfgjafcsI4.RivalUin : TbfgjafcsI4.MyUin);
			(bool, int) key = (P_2, CS_0024_003C_003E8__locals32.UOsExiUDtiQ.OffenseIndex);
			(bool, int) tuple3 = (!P_2, CS_0024_003C_003E8__locals32.UOsExiUDtiQ.DefenseIndex);
			bool flag2 = flag && CS_0024_003C_003E8__locals32.UOsExiUDtiQ.DefenseId == CS_0024_003C_003E8__locals32.ET0ExeBN0sA && P_.tFkExJBBle8.GetValueOrDefault(tuple3) > 0;
			int num2;
			if ((num2 & (flag2 ? 1 : 0)) != 0 && CS_0024_003C_003E8__locals32.UOsExiUDtiQ.SkillType == 1 && qPkgZYtreUV.ContainsKey(key))
			{
				rc1gj6mkVaL(P_2, CS_0024_003C_003E8__locals32.UOsExiUDtiQ, cat);
			}
			int num3 = ((flag2 && CS_0024_003C_003E8__locals32.UOsExiUDtiQ.SkillId != 0 && (CS_0024_003C_003E8__locals32.UOsExiUDtiQ.SkillType == 1 || CS_0024_003C_003E8__locals32.UOsExiUDtiQ.SkillType == 5) && qPkgZYtreUV.ContainsKey(key)) ? (CS_0024_003C_003E8__locals32.UOsExiUDtiQ.AttackAffects.Any((AttackAffect affect) => affect.Id == CS_0024_003C_003E8__locals32.ET0ExeBN0sA && affect.Index == CS_0024_003C_003E8__locals32.UOsExiUDtiQ.DefenseIndex && affect.HpVar.HpV < 0 && affect.HpVar.HpLeft == 0 && (affect.HpVar.HitTimes > 0 || !affect.IsPp)) ? 1 : 0) : 0);
			bool flag3 = (byte)num3 != 0;
			bool flag4 = false;
			for (int num4 = 0; num4 < CS_0024_003C_003E8__locals32.UOsExiUDtiQ.AttackAffects.Count; num4++)
			{
				AttackAffect attackAffect = CS_0024_003C_003E8__locals32.UOsExiUDtiQ.AttackAffects[num4];
				if (!S8CgjrZ7CGJ(attackAffect.Id, out var P_3, ref P_))
				{
					continue;
				}
				(bool, int) tuple4 = (P_3, attackAffect.Index);
				if (!P_.tFkExJBBle8.TryGetValue(tuple4, out var value2))
				{
					continue;
				}
				if (value2 > 0)
				{
					HpVar hpVar = attackAffect.HpVar;
					if ((object)hpVar != null && hpVar.HpV < 0 && hpVar.HpLeft == 0 && (attackAffect.HpVar.HitTimes > 0 || !attackAffect.IsPp) && !LQXgZ73HuJZ.Contains(tuple4))
					{
						SpiritState spiritState = BattleState.Find(P_3 ? TbfgjafcsI4.MySpirits : TbfgjafcsI4.RivalSpirits, attackAffect.Index);
						if (spiritState != null && spiritState.Id == 3219 && BloodRules.HasAwakenedTalent(spiritState, 91) && rtpgjG1C86A(CS_0024_003C_003E8__locals32.UOsExiUDtiQ.AttackAffects, num4))
						{
							LQXgZ73HuJZ.Add(tuple4);
							(bool, int) tuple5 = tuple4;
							(bool, int) tuple6 = tuple3;
							if (tuple5.Item1 == tuple6.Item1 && tuple5.Item2 == tuple6.Item2)
							{
								flag4 = true;
							}
						}
					}
				}
				if ((attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0)) && (!TbfgjafcsI4.DedupDeath || P_.tFkExJBBle8[tuple4] != 0 || attackAffect.HpVar.HitTimes == 0 || attackAffect.HpVar.HpV > 0))
				{
					P_.tFkExJBBle8[tuple4] = attackAffect.HpVar.HpLeft;
				}
				if (attackAffect.HasAllHp && attackAffect.AllSpiritsHp.Count >= 6)
				{
					int num5 = 0;
					do
					{
						P_.tFkExJBBle8[(P_3, num5 + 1)] = attackAffect.AllSpiritsHp[num5];
						num5++;
					}
					while (num5 < 6);
				}
			}
			if (flag3 && (P_.tFkExJBBle8[tuple3] == 0 || flag4) && qPkgZYtreUV.TryGetValue(key, out var value3) && FMagZ441dTV.Remove(tuple3, out var value4))
			{
				qPkgZYtreUV[key] = value3 + value4;
				uJAgZeFX3Gd.Remove(tuple3);
			}
			continue;
			IL_046d:
			bool flag5 = flag && CS_0024_003C_003E8__locals32.UOsExiUDtiQ != null && CS_0024_003C_003E8__locals32.UOsExiUDtiQ.SkillType == 1 && CS_0024_003C_003E8__locals32.UOsExiUDtiQ.SkillId == 3268;
			if (flag5 && zOfgZ3FtmhW && (res.Round == 1 || P_2 || !TbfgjafcsI4.RivalSpirits.Any((SpiritState sp) => sp.Id == 3172 && sp.TalentId == 0)))
			{
				o6VgZaKgjNG.TryAdd(CS_0024_003C_003E8__locals32.UOsExiUDtiQ, GangQiPolicy.QiYunLength(FoeGangB(P_2)));
			}
			if (flag)
			{
				byte skillType = CS_0024_003C_003E8__locals32.UOsExiUDtiQ.SkillType;
				if (skillType >= 1 && skillType <= 4 && (!flag5 || !Continuations.nCWgw2FZXrQ(CS_0024_003C_003E8__locals32.UOsExiUDtiQ, res.Round)))
				{
					num2 = (X5mgZFxXBYE.Add(CS_0024_003C_003E8__locals32.UOsExiUDtiQ.OffenseId) ? 1 : 0);
					goto IL_054c;
				}
			}
			num2 = 0;
			goto IL_054c;
		}
	}

	private static bool rtpgjG1C86A(List<AttackAffect> P_0, int P_1)
	{
		AttackAffect attackAffect = P_0[P_1];
		bool flag = false;
		int num = P_1 + 1;
		while (true)
		{
			if (num >= P_0.Count)
			{
				return false;
			}
			AttackAffect attackAffect2 = P_0[num];
			if (attackAffect2.Id == attackAffect.Id && attackAffect2.Index == attackAffect.Index)
			{
				HpVar hpVar = attackAffect2.HpVar;
				if (hpVar.HitTimes > 0 || (!attackAffect2.IsPp && hpVar.HpV != 0))
				{
					if (flag || hpVar.HpV <= 0 || hpVar.HpLeft != hpVar.HpV)
					{
						break;
					}
					flag = true;
				}
				if (flag && attackAffect2.BuffVars.Any((BuffInfo b) => (object)b != null && b.Id == 10 && b.BuffType == 1 && b.Cause == 1))
				{
					return true;
				}
			}
			num++;
		}
		return false;
	}

	private void rc1gj6mkVaL(bool P_0, AttackResInfo P_1, CombatCatalog? cat)
	{
		object obj = cat?.Skill(P_1.SkillId);
		CombatSkill combatSkill = (CombatSkill)obj;
		if (combatSkill == null || (combatSkill.DamageType == 3 && P_1.SkillId != 3268))
		{
			return;
		}
		SpiritState spiritState = BattleState.Find(P_0 ? TbfgjafcsI4.MySpirits : TbfgjafcsI4.RivalSpirits, P_1.OffenseIndex);
		SpiritState spiritState2 = BattleState.Find(P_0 ? TbfgjafcsI4.RivalSpirits : TbfgjafcsI4.MySpirits, P_1.DefenseIndex);
		if (spiritState == null || spiritState2 == null)
		{
			return;
		}
		int num = GangQiPolicy.CapForTalent(spiritState.TalentId);
		(bool, int) key = (!P_0, P_1.DefenseIndex);
		int valueOrDefault = FMagZ441dTV.GetValueOrDefault(key);
		(bool, int, int) item = (P_0, P_1.OffenseIndex, P_1.DefenseIndex);
		var (attr, attr2) = nc9gjo86iES(spiritState2, cat);
		if (!GangQiPolicy.SameElement(combatSkill.Property, attr) && !GangQiPolicy.SameElement(combatSkill.Property, attr2) && !hj7gZiRnRct.Remove(item))
		{
			hj7gZiRnRct.Add(item);
			return;
		}
		(bool, int) key2 = (P_0, P_1.OffenseIndex);
		int num2 = qPkgZYtreUV[key2];
		if (GangQiPolicy.CanApply(num2, valueOrDefault, num))
		{
			qPkgZYtreUV[key2] = num2 - 1;
			FMagZ441dTV[key] = valueOrDefault + 1;
			uJAgZeFX3Gd[key] = num;
		}
	}

	private static (int, int) nc9gjo86iES(SpiritState? P_0, CombatCatalog? P_1)
	{
		int[] array = ((P_0 == null) ? null : P_1?.Spirit(P_0.Id)?.Features);
		if (array != null && array.Length != 0)
		{
			return (array[0], (array.Length > 1) ? array[1] : 0);
		}
		return (0, 0);
	}

	public void RefreshGang(CombatCatalog? cat)
	{
		bool[] array = new bool[2] { true, false };
		bool[] array2 = array;
		foreach (bool flag in array2)
		{
			List<SpiritState> list = (flag ? TbfgjafcsI4.MySpirits : TbfgjafcsI4.RivalSpirits);
			List<SpiritState> list2 = list;
			SpiritState spiritState = BattleState.Find(flag ? TbfgjafcsI4.RivalSpirits : TbfgjafcsI4.MySpirits, flag ? TbfgjafcsI4.RivalActiveIndex : TbfgjafcsI4.MyActiveIndex);
			int num = 0;
			foreach (KeyValuePair<(bool, int), int> item in FMagZ441dTV)
			{
				if (item.Key.Item1 == !flag)
				{
					num += item.Value;
				}
			}
			foreach (SpiritState item2 in list2)
			{
				item2.GangB = (FMagZ441dTV.TryGetValue((flag, item2.Index), out var value) ? value : 0);
				item2.GangCap = (uJAgZeFX3Gd.TryGetValue((flag, item2.Index), out var value2) ? value2 : 2);
				item2.GangA = -1;
				item2.GangTip = "";
				if (!qPkgZYtreUV.TryGetValue((flag, item2.Index), out var value3))
				{
					continue;
				}
				int num2 = GangQiPolicy.CapForTalent(item2.TalentId);
				item2.GangA = value3;
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("剩余罡气：").Append(value3).Append(" 层\n");
				stringBuilder.Append("罡气·").Append((num2 == 1) ? "寸劲" : "彻甲").Append('\n');
				stringBuilder.Append("对手全体标记B ").Append(num).Append("（单只上限 ")
					.Append(num2)
					.Append("）\n");
				stringBuilder.Append("精力回复 +").Append(value3 * 5).Append("%｜护盾上限 ")
					.Append(value3 * 7)
					.Append("% 最大精力");
				if (spiritState != null)
				{
					int value4;
					int num3 = (FMagZ441dTV.TryGetValue((!flag, spiritState.Index), out value4) ? value4 : 0);
					int value5 = (hj7gZiRnRct.Contains((flag, item2.Index, spiritState.Index)) ? 1 : 0);
					stringBuilder.Append("\n当前对手 ").Append(cat?.Spirit(spiritState.Id)?.Name ?? ("#" + spiritState.Id)).Append("：B=")
						.Append(num3)
						.Append("/")
						.Append(num2)
						.Append("，累计 ")
						.Append(value5)
						.Append("/2 次");
					if (num3 > 0)
					{
						stringBuilder.Append("\n威力技能 +").Append(num3 * 50).Append("% 伤害、免疫异常 1 回合、无视双攻双防强化");
					}
					if (num2 == 2 && num3 >= 2)
					{
						stringBuilder.Append("\n彻甲：对手已满 2 层 → 威力技能后回复 40 精力，对手打不出克制 / 抵抗伤害");
					}
				}
				item2.GangTip = stringBuilder.ToString();
			}
		}
	}

	public void UpdateGuards(FightResult res, CombatCatalog? cat, Action<string>? trace, IReadOnlySet<uint>? interruptedOwners = null)
	{
		uint num = 0u;
		uint num2 = 0u;
		IEnumerator<AttackResInfo> enumerator = null;
		while (true)
		{
			RJngZBu4Tlf.Clear();
			while (true)
			{
				uint? num3 = no4gZjIioZi;
				while (true)
				{
					IL_0031:
					if (num3.HasValue)
					{
						num = num3.GetValueOrDefault();
						goto IL_004c;
					}
					goto IL_0064;
					IL_004c:
					if (res.Round < num)
					{
						return;
					}
					goto IL_0064;
					IL_0064:
					IEnumerator<SpiritState> enumerator2 = TbfgjafcsI4.MySpirits.Concat(TbfgjafcsI4.RivalSpirits).GetEnumerator();
					while (true)
					{
						IL_1fb0:
						try
						{
							while (enumerator2.MoveNext())
							{
								enumerator2.Current.r8GgiCgmaD6();
							}
						}
						finally
						{
							enumerator2?.Dispose();
						}
						num3 = no4gZjIioZi;
						while (true)
						{
							IL_00ce:
							if (!num3.HasValue)
							{
								goto IL_0100;
							}
							num2 = num3.GetValueOrDefault();
							goto IL_1f93;
							IL_014a:
							OHUgZqnwLwj.Clear();
							DLugZvaa13h.Clear();
							goto IL_016c;
							IL_1f93:
							uint num4 = res.Round - num2;
							goto IL_00ef;
							IL_00ef:
							if (num4 != 0)
							{
								goto IL_0106;
							}
							goto IL_016c;
							IL_016c:
							while (true)
							{
								IL_016c_2:
								if (interruptedOwners != null)
								{
									OHUgZqnwLwj.UnionWith(interruptedOwners);
								}
								HashSet<GuardState> hashSet = new HashSet<GuardState>();
								while (true)
								{
									IL_0195:
									HashSet<GuardState> hashSet2 = new HashSet<GuardState>();
									int num5 = 0;
									while (true)
									{
										IL_01a6:
										List<FightBlock>.Enumerator enumerator3 = res.Blocks.GetEnumerator();
										while (true)
										{
											IL_01bb:
											try
											{
												while (enumerator3.MoveNext())
												{
													FightBlock current = enumerator3.Current;
													CallbackScope203_0 CS_0024_003C_003E8__locals108 = new CallbackScope203_0();
													object value = current.Value;
													CS_0024_003C_003E8__locals108.znuExaKbITW = value as AttackResInfo;
													if (CS_0024_003C_003E8__locals108.znuExaKbITW == null)
													{
														continue;
													}
													num5++;
													FightSettlementContext wi2gqyHa9Yj = res.wi2gqyHa9Yj;
													if (wi2gqyHa9Yj != null && wi2gqyHa9Yj.B8VgUVEvgv7(num5))
													{
														continue;
													}
													List<SpiritState> list = ((CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId == TbfgjafcsI4.MyUin) ? TbfgjafcsI4.MySpirits : ((CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId == TbfgjafcsI4.RivalUin) ? TbfgjafcsI4.RivalSpirits : null));
													if (list == null)
													{
														continue;
													}
													CS_0024_003C_003E8__locals108.O5oEx3UKfFE = ((CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId == TbfgjafcsI4.MyUin) ? TbfgjafcsI4.MyActiveIndex : TbfgjafcsI4.RivalActiveIndex);
													int? num6;
													bool flag;
													(uint, byte, uint) tuple;
													SpiritState spiritState;
													CombatSkill combatSkill;
													SkillRule skillRule;
													int num9;
													int? num10;
													bool flag2;
													uint skillId;
													if (!CombatModel.RRygvoGfYoa(CS_0024_003C_003E8__locals108.znuExaKbITW) || (CS_0024_003C_003E8__locals108.znuExaKbITW.SkillType == 1 && CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId == TbfgjafcsI4.MyUin && TbfgjafcsI4.GetActionRequestTracker().HasMatchingAck(res.Round, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex, CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId)))
													{
														num6 = GuardFormula.Resolve(CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex, CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
														flag = GuardFormula.IsConfirmedPrimary(CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex, CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
														if (CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId == 2622)
														{
															num6 = A101Guard.Resolve(CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex);
															flag = A101Guard.IsConfirmedPrimary(CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex);
														}
														else if (CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId != 2509)
														{
															skillId = CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId;
															if (skillId - 2103 <= 1)
															{
																num6 = DawnGuard.ResolveDuration(CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex, CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
																flag = DawnGuard.IsConfirmedPrimary(CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex, CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
															}
														}
														else
														{
															num6 = CrownGuard.ResolveDuration(CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex);
															flag = CrownGuard.IsConfirmedPrimary(CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex);
														}
														skillId = CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId;
														flag2 = ((skillId == 2622 || skillId == 3383) ? true : false);
														CS_0024_003C_003E8__locals108.j6JExVL5t2a = flag2 && flag;
														tuple = (CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex, CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
														int value2;
														bool flag3 = flag && num6.HasValue && (!f6agZIyhnSr.TryGetValue(tuple, out value2) || value2 != num6.Value);
														byte skillType = CS_0024_003C_003E8__locals108.znuExaKbITW.SkillType;
														bool flag4 = skillType >= 1 && skillType <= 4 && ((CS_0024_003C_003E8__locals108.znuExaKbITW.SkillType != 1 || CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex == CS_0024_003C_003E8__locals108.O5oEx3UKfFE) | CS_0024_003C_003E8__locals108.j6JExVL5t2a) && bHpgZlxdBWe.Add(CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId);
														skillType = CS_0024_003C_003E8__locals108.znuExaKbITW.SkillType;
														if (skillType != 1 && skillType != 5)
														{
															continue;
														}
														if (CS_0024_003C_003E8__locals108.znuExaKbITW.IsMiss)
														{
															DLugZvaa13h.Add((CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex));
														}
														if (CS_0024_003C_003E8__locals108.znuExaKbITW.SkillType != 1 || (!(flag4 || flag3) && (!flag || num6.HasValue)))
														{
															GuardState guardState = list.FirstOrDefault((SpiritState s) => s.Index == CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex)?.GuardEffects.GetValueOrDefault(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
															if (guardState != null && guardState.Active)
															{
																hashSet2.Add(guardState);
															}
															continue;
														}
														spiritState = list.FirstOrDefault((SpiritState s) => s.Index == CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex && ((s.Index == CS_0024_003C_003E8__locals108.O5oEx3UKfFE) | CS_0024_003C_003E8__locals108.j6JExVL5t2a) && !s.Died);
														if (spiritState != null)
														{
															uint[] array = spiritState.GuardEffects.Keys.Where((uint id) => ControlGuard.ReplacesGuard(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId, id)).ToArray();
															uint[] array2 = array;
															foreach (uint num8 in array2)
															{
																trace?.Invoke($"guard-replaced old=0x{num8:X} by=0x{CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId:X} round={res.Round}");
																spiritState.MIPgiXwUrC4(num8);
															}
														}
														combatSkill = cat?.Skill(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
														skillRule = RuleBook.Skill(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
														num9 = ControlGuard.KnownVariableTurns(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId, spiritState);
														num10 = GuardConditionalRules.ResolveTeamDuration(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId, TbfgjafcsI4, cat, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex);
														if (skillRule != null && skillRule.GuardTurns > 0)
														{
															SourceMark source = skillRule.Source;
															if ((uint)(source - 2) <= 1u)
															{
																flag2 = true;
																goto IL_0ac6;
															}
														}
														flag2 = false;
														goto IL_0ac6;
													}
													GuardState guardState2 = BattleState.Find(list, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex)?.GuardEffects.GetValueOrDefault(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
													if (guardState2 != null && guardState2.Active)
													{
														hashSet2.Add(guardState2);
													}
													continue;
													IL_0a53:
													bool flag5;
													bool flag6;
													int num11;
													int num12;
													if (num9 <= 0)
													{
														if (flag5 || flag6)
														{
															num11 = skillRule.GuardTurns;
														}
														else
														{
															if (GuardKnowledgeCatalog.MkNgAr3KnyQ(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId))
															{
																num12 = 0;
																goto IL_0b2a;
															}
															num11 = ControlGuard.SpecifiedTurns(combatSkill?.Description);
														}
													}
													else
													{
														num11 = num9;
													}
													num12 = num11;
													goto IL_0b2a;
													IL_0ac6:
													flag5 = flag2 && skillRule.GuardKnowledgeSource.Length == 0;
													if (skillRule != null && skillRule.GuardTurns > 0)
													{
														string guardKnowledgeSource = skillRule.GuardKnowledgeSource;
														if (guardKnowledgeSource != null)
														{
															flag6 = guardKnowledgeSource.Length > 0;
															goto IL_0a53;
														}
													}
													flag6 = false;
													goto IL_0a53;
													IL_0b2a:
													skillId = CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId;
													if (skillId != 3121 && skillId != 3303)
													{
														if (CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId != 2393)
														{
															if (CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId != 3915)
															{
																if (!GuardFormulaObserver.Supports(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId) && CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId != 2622)
																{
																	skillId = CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId;
																	if (skillId - 2103 <= 1 || skillId == 2509)
																	{
																		num12 = num6.GetValueOrDefault();
																	}
																}
																else
																{
																	num12 = num6.GetValueOrDefault();
																}
															}
															else
															{
																num12 = Computation.yc5gR0U1Obw(CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex).GetValueOrDefault();
															}
														}
														else
														{
															num12 = num6 ?? num9;
														}
													}
													else
													{
														num12 = num10.GetValueOrDefault();
													}
													if (num12 > 0)
													{
														SourceMark sourceMark = ((num6.HasValue || num10.HasValue) ? SourceMark.Inferred : ((num9 > 0) ? SourceMark.Verified : ((!flag5) ? SourceMark.Inferred : skillRule.Source)));
														if (CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex != CS_0024_003C_003E8__locals108.O5oEx3UKfFE && !CS_0024_003C_003E8__locals108.j6JExVL5t2a)
														{
															continue;
														}
														string text = combatSkill?.Name ?? skillRule?.Name ?? "";
														foreach (SpiritState item in list)
														{
															if (item.Index != CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex || item.Died)
															{
																continue;
															}
															int num13 = num12;
															SkillEffect skillEffect = skillRule?.Effect(SkillEffectKind.Guard);
															flag2 = !GuardFormulaObserver.Supports(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId) && CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId != 2622;
															if (flag2)
															{
																skillId = CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId;
																bool flag7 = ((skillId - 2103 <= 1 || skillId == 2509) ? true : false);
																flag2 = !flag7;
															}
															if (flag2 && (object)skillEffect != null && skillEffect.Value > 0 && item.PpKnown)
															{
																int num14 = Array.IndexOf(item.SkillIds, (ushort)CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
																if (num14 >= 0 && item.Pps[num14] == 0)
																{
																	num13 = skillEffect.Value;
																}
															}
															GuardState guardState3 = item.DhhgihspGPI(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
															guardState3.StartedAtRound = res.Round;
															guardState3.ElapsedTurns = 1;
															guardState3.RefreshedAtRound = ((guardState3.Active && guardState3.Skill == text) ? res.Round : 0u);
															guardState3.Turns = num13;
															guardState3.Permanent = false;
															int num15 = (guardState3.MaximumTurns = 0);
															int minimumTurns = num15;
															guardState3.MinimumTurns = minimumTurns;
															guardState3.CountdownUnknown = CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId == 2622 && item.Index != CS_0024_003C_003E8__locals108.O5oEx3UKfFE;
															guardState3.Skill = text;
															guardState3.SkillId = CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId;
															guardState3.Scope = (GuardFormulaObserver.Supports(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId) ? GuardFormulaObserver.Scope(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId) : (skillRule?.GuardKnowledgeScope ?? "AllAbnormal"));
															guardState3.LastSettledRound = res.Round;
															GuardState guardState4 = guardState3;
															GuardSource source2 = ((sourceMark == SourceMark.Verified) ? GuardSource.Verified : ((sourceMark != SourceMark.Server) ? GuardSource.Inferred : GuardSource.Server));
															guardState4.Source = source2;
															hashSet.Add(guardState3);
															if (num6.HasValue)
															{
																f6agZIyhnSr[tuple] = num13;
															}
															if (flag)
															{
																n2KgZW046sR.Add(tuple);
															}
															trace?.Invoke($"guard-skill 0x{CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId:X} '{combatSkill?.Name}' turns={num13} round={res.Round}");
														}
														continue;
													}
													if (flag && num6 == 0 && n2KgZW046sR.Remove(tuple))
													{
														spiritState?.MIPgiXwUrC4(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
													}
													if (!flag || num6.HasValue || CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId != 2035)
													{
														if (flag && !num6.HasValue && spiritState != null)
														{
															SpiritState spiritState2 = spiritState;
															GuardState guardState5 = spiritState2.DhhgihspGPI(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
															guardState5.StartedAtRound = res.Round;
															guardState5.ElapsedTurns = 1;
															guardState5.Turns = 0;
															guardState5.CountdownUnknown = true;
															(int, int)? tuple2 = GuardFormula.ResolveRange(CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseId, CS_0024_003C_003E8__locals108.znuExaKbITW.OffenseIndex, CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
															guardState5.MinimumTurns = tuple2?.Item1 ?? 0;
															guardState5.MaximumTurns = tuple2?.Item2 ?? 0;
															guardState5.Permanent = false;
															guardState5.SkillId = CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId;
															guardState5.Skill = combatSkill?.Name ?? skillRule?.Name ?? "";
															guardState5.Source = GuardSource.Inferred;
															guardState5.Scope = (GuardFormulaObserver.Supports(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId) ? GuardFormulaObserver.Scope(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId) : (skillRule?.GuardKnowledgeScope ?? "AllAbnormal"));
															f6agZIyhnSr.Remove(tuple);
															hashSet.Add(guardState5);
															n2KgZW046sR.Add(tuple);
															guardState5.LastSettledRound = res.Round;
														}
													}
													else
													{
														spiritState?.MIPgiXwUrC4(CS_0024_003C_003E8__locals108.znuExaKbITW.SkillId);
													}
												}
											}
											finally
											{
												((IDisposable)enumerator3).Dispose();
											}
											while (true)
											{
												IL_13ad:
												CombatResultInfo combatResInfo = res.CombatResInfo;
												while (true)
												{
													IL_13bc:
													if (combatResInfo != null)
													{
														goto IL_1f0c;
													}
													goto IL_13d0;
													IL_13d0:
													bool flag8 = false;
													goto IL_13dd;
													IL_13dd:
													while (true)
													{
														IL_13dd_2:
														enumerator2 = TbfgjafcsI4.MySpirits.Concat(TbfgjafcsI4.RivalSpirits).GetEnumerator();
														int num17 = 11;
														while (true)
														{
															IL_140a:
															int num18 = num17;
															while (true)
															{
																switch (num18)
																{
																case 27:
																	break;
																case 22:
																	goto IL_0031;
																case 14:
																	goto IL_004c;
																case 18:
																	goto IL_00ce;
																case 15:
																	goto IL_00ef;
																case 2:
																	goto IL_0100;
																case 0:
																	goto IL_0106;
																case 7:
																	goto IL_011a;
																case 35:
																	goto IL_012c;
																case 19:
																	goto IL_013b;
																case 17:
																	goto IL_014a;
																case 25:
																	goto IL_016c_2;
																case 8:
																	goto IL_0195;
																case 16:
																	goto IL_01a6;
																case 20:
																	goto IL_01bb;
																case 21:
																	goto IL_13ad;
																case 13:
																	goto IL_13bc;
																case 26:
																	goto IL_13dd_2;
																case 10:
																	enumerator2 = TbfgjafcsI4.MySpirits.Concat(TbfgjafcsI4.RivalSpirits).GetEnumerator();
																	num17 = 3;
																	goto IL_140a;
																case 24:
																	try
																	{
																		while (enumerator.MoveNext())
																		{
																			CallbackScope203_1 CS_0024_003C_003E8__locals109 = new CallbackScope203_1();
																			CS_0024_003C_003E8__locals109.Q5TExWJeT6W = enumerator.Current;
																			bool flag9 = CS_0024_003C_003E8__locals109.Q5TExWJeT6W.SkillId == 2622;
																			if (flag9)
																			{
																				byte skillType2 = CS_0024_003C_003E8__locals109.Q5TExWJeT6W.SkillType;
																				bool flag10 = ((skillType2 == 1 || skillType2 == 5) ? true : false);
																				flag9 = flag10;
																			}
																			bool flag11 = flag9;
																			if (flag11)
																			{
																				byte superformType = CS_0024_003C_003E8__locals109.Q5TExWJeT6W.SuperformType;
																				bool flag12 = ((superformType == 2 || superformType == 4) ? true : false);
																				flag11 = flag12;
																			}
																			if (flag11 && !A101Guard.IsConfirmedPrimary(CS_0024_003C_003E8__locals109.Q5TExWJeT6W.OffenseId, CS_0024_003C_003E8__locals109.Q5TExWJeT6W.OffenseIndex))
																			{
																				SpiritState spiritState3 = ((CS_0024_003C_003E8__locals109.Q5TExWJeT6W.OffenseId == TbfgjafcsI4.MyUin) ? TbfgjafcsI4.MySpirits : ((CS_0024_003C_003E8__locals109.Q5TExWJeT6W.OffenseId == TbfgjafcsI4.RivalUin) ? TbfgjafcsI4.RivalSpirits : null))?.FirstOrDefault((SpiritState sp) => sp.Index == CS_0024_003C_003E8__locals109.Q5TExWJeT6W.OffenseIndex);
																				if (spiritState3 != null && spiritState3.Id == 2930)
																				{
																					spiritState3.MIPgiXwUrC4(2622u);
																				}
																			}
																		}
																	}
																	finally
																	{
																		enumerator?.Dispose();
																	}
																	goto case 9;
																case 11:
																	try
																	{
																		while (enumerator2.MoveNext())
																		{
																			SpiritState current3 = enumerator2.Current;
																			GuardState[] array3 = current3.GuardEffects.Values.ToArray();
																			GuardState[] array4 = array3;
																			int num15;
																			foreach (GuardState guardState6 in array4)
																			{
																				if ((guardState6.Turns <= 0 && (!guardState6.CountdownUnknown || guardState6.MaximumTurns <= 0)) || hashSet.Contains(guardState6) || flag8)
																				{
																					continue;
																				}
																				int num20 = (TbfgjafcsI4.MySpirits.Contains(current3) ? TbfgjafcsI4.MyActiveIndex : TbfgjafcsI4.RivalActiveIndex);
																				if (ControlGuard.PersistsOnBench(guardState6.SkillId) && current3.Index != num20)
																				{
																					continue;
																				}
																				uint num21 = num4;
																				uint num22 = (TbfgjafcsI4.MySpirits.Contains(current3) ? TbfgjafcsI4.MyUin : TbfgjafcsI4.RivalUin);
																				if (!ControlGuard.PausesWhenInterrupted(guardState6.SkillId) && !OHUgZqnwLwj.Contains(num22))
																				{
																					if (num21 != 0)
																					{
																						goto IL_1ba9;
																					}
																					goto IL_1959;
																				}
																				if (res.Round <= guardState6.LastSettledRound)
																				{
																					continue;
																				}
																				bool flag13 = ControlGuard.PausesAfterMiss(guardState6.SkillId) && DLugZvaa13h.Contains((num22, current3.Index));
																				if (!hashSet2.Contains(guardState6))
																				{
																					if (!flag13 && current3.Index == num20 && guardState6.StartedAtRound != 0)
																					{
																						FightSettlementContext wi2gqyHa9Yj2 = res.wi2gqyHa9Yj;
																						if (wi2gqyHa9Yj2 != null && wi2gqyHa9Yj2.I5mgUI3YUQl(num22, (byte)current3.Index, guardState6.SkillId) == true)
																						{
																							goto IL_1b95;
																						}
																					}
																					int num23 = ((num4 == 0) ? 1 : (OHUgZqnwLwj.Contains(num22) ? 1 : 0));
																					if ((num23 | (flag13 ? 1 : 0)) != 0)
																					{
																						continue;
																					}
																				}
																				goto IL_1b95;
																				IL_1b95:
																				guardState6.LastSettledRound = res.Round;
																				num21 = 1u;
																				goto IL_1ba9;
																				IL_1ba9:
																				guardState6.LastSettledRound = res.Round;
																				goto IL_1959;
																				IL_1959:
																				if (guardState6.ElapsedTurns > 0)
																				{
																					guardState6.ElapsedTurns += (int)num21;
																				}
																				if (guardState6.SkillId == 3268 && !guardState6.CountdownUnknown && guardState6.ElapsedTurns > 1 && num21 != 0 && num21 <= (uint)guardState6.Turns && current3.Index == num20 && !current3.Died)
																				{
																					RJngZBu4Tlf.Add(new ContinuationEffectNotice(res.Round, num5, num22, (byte)current3.Index, guardState6.SkillId, ImplicitContinuationCatalog.OTFHDqtTUMT(guardState6), Permanent: false, IsGuard: true));
																				}
																				if (guardState6.CountdownUnknown && guardState6.MaximumTurns > 0)
																				{
																					if (num21 >= (uint)guardState6.MaximumTurns)
																					{
																						guardState6.Clear();
																						continue;
																					}
																					guardState6.MinimumTurns = Math.Max(0, guardState6.MinimumTurns - (int)num21);
																					guardState6.MaximumTurns -= (int)num21;
																					if (guardState6.MinimumTurns == guardState6.MaximumTurns)
																					{
																						guardState6.Turns = guardState6.MinimumTurns;
																						guardState6.CountdownUnknown = false;
																						num15 = (guardState6.MaximumTurns = 0);
																						int minimumTurns2 = num15;
																						guardState6.MinimumTurns = minimumTurns2;
																					}
																				}
																				else if (num21 >= (uint)guardState6.Turns)
																				{
																					if (guardState6.SkillId == 1605 && guardState6.ElapsedTurns == 3 && num4 == 1 && num5 > 0 && current3.Index == num20 && !current3.Died && !hashSet2.Contains(guardState6))
																					{
																						RJngZBu4Tlf.Add(new ContinuationEffectNotice(res.Round, num5, num22, (byte)current3.Index, guardState6.SkillId, ImplicitContinuationCatalog.OTFHDqtTUMT(guardState6), Permanent: false, IsGuard: true));
																					}
																					guardState6.Clear();
																				}
																				else
																				{
																					guardState6.Turns -= (int)num21;
																				}
																			}
																			uint num25 = (TbfgjafcsI4.MySpirits.Contains(current3) ? TbfgjafcsI4.MyUin : TbfgjafcsI4.RivalUin);
																			uint p_ = num25;
																			int? num26 = Computation.yc5gR0U1Obw(p_, (byte)current3.Index);
																			if (!num26.HasValue || num26.GetValueOrDefault() <= 0)
																			{
																				if (!num26.HasValue || num26 == 0)
																				{
																					current3.MIPgiXwUrC4(3915u);
																				}
																				continue;
																			}
																			GuardState guardState7 = current3.DhhgihspGPI(3915u);
																			guardState7.Turns = num26.Value;
																			num15 = (guardState7.MaximumTurns = 0);
																			int minimumTurns3 = num15;
																			guardState7.MinimumTurns = minimumTurns3;
																			guardState7.Permanent = false;
																			guardState7.CountdownUnknown = false;
																			guardState7.SkillId = 3915u;
																			guardState7.Skill = cat?.Skill(3915u)?.Name ?? "思维跳跃";
																			guardState7.Source = GuardSource.Inferred;
																			guardState7.Scope = "AllAbnormal";
																			guardState7.LastSettledRound = res.Round;
																		}
																	}
																	finally
																	{
																		enumerator2?.Dispose();
																	}
																	goto case 6;
																case 5:
																	try
																	{
																		while (enumerator2.MoveNext())
																		{
																			SpiritState current4 = enumerator2.Current;
																			uint uid = (TbfgjafcsI4.MySpirits.Contains(current4) ? TbfgjafcsI4.MyUin : TbfgjafcsI4.RivalUin);
																			if (DessertGuard.WasTerminated(uid, current4.Index))
																			{
																				current4.MIPgiXwUrC4(3761u);
																			}
																		}
																	}
																	finally
																	{
																		enumerator2?.Dispose();
																	}
																	goto case 1;
																case 9:
																	iiYgjceACH1(cat);
																	GuardLifecycle.Apply(cat);
																	GuardFormula.ApplyPrisonRemaining(res.Round, flag8);
																	goto case 10;
																case 6:
																	enumerator2 = TbfgjafcsI4.MySpirits.Concat(TbfgjafcsI4.RivalSpirits).GetEnumerator();
																	goto case 5;
																case 1:
																	enumerator = res.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>().GetEnumerator();
																	goto case 24;
																default:
																	try
																	{
																		while (enumerator2.MoveNext())
																		{
																			enumerator2.Current.urqgiRjMxhD();
																		}
																	}
																	finally
																	{
																		enumerator2?.Dispose();
																	}
																	a8wgjSXBbyq();
																	return;
																case 1016:
																	continue;
																case 4:
																	goto IL_1f0c;
																case 12:
																	goto IL_1f93;
																case 23:
																	goto IL_1fb0;
																case 28:
																	goto end_IL_0022;
																}
																break;
															}
															break;
														}
														break;
													}
													break;
													IL_1f0c:
													if (combatResInfo.Finished != 0)
													{
														flag8 = !res.Blocks.Any((FightBlock b) => (b.Value is AttackResInfo { SkillType: var skillType3 } && (skillType3 == 1 || skillType3 == 5)) || b.Value is BuffAffect);
														goto IL_13dd;
													}
													goto IL_13d0;
												}
												break;
											}
											break;
										}
										break;
									}
									break;
								}
								break;
							}
							break;
							IL_0100:
							num4 = 1u;
							goto IL_0106;
							IL_0106:
							no4gZjIioZi = res.Round;
							goto IL_011a;
							IL_011a:
							bHpgZlxdBWe.Clear();
							goto IL_012c;
							IL_012c:
							f6agZIyhnSr.Clear();
							goto IL_013b;
							IL_013b:
							n2KgZW046sR.Clear();
							goto IL_014a;
						}
						break;
					}
					break;
				}
				continue;
				end_IL_0022:
				break;
			}
		}
	}

	internal IEnumerable<ContinuationEffectNotice> vvqgjMcPwNF(uint P_0)
	{
		CallbackScope204_0 CS_0024_003C_003E8__locals2 = new CallbackScope204_0();
		CS_0024_003C_003E8__locals2.MrkExva2xGX = P_0;
		return RJngZBu4Tlf.Where((ContinuationEffectNotice notice) => notice.Round == CS_0024_003C_003E8__locals2.MrkExva2xGX);
	}

	internal void a8wgjSXBbyq()
	{
		foreach (SpiritState item in TbfgjafcsI4.MySpirits.Concat(TbfgjafcsI4.RivalSpirits))
		{
			if (item.Guard.SkillId == 2622 && item.Guard.CountdownUnknown)
			{
				item.TalentDisplayMarks["a101/guard-timing"] = new TalentDisplayMark("a101_guard", "暴走免疫计时\n原文明确退场保留暴走形态与免疫；场下计时是否暂停缺少明确依据，未把上次时长当作当前精确值。\n不延续提升威力伤害与减免固伤的退场效果。", null, HoverOnly: true, "暴走免疫计时未定");
			}
			else
			{
				item.TalentDisplayMarks.Remove("a101/guard-timing");
			}
			if (!item.Guard.Permanent)
			{
				bool flag = item.Guard.CountdownUnknown;
				if (flag)
				{
					uint skillId = item.Guard.SkillId;
					bool flag2 = ((skillId == 2104 || skillId == 2509) ? true : false);
					flag = flag2;
				}
				if (!flag)
				{
					item.TalentDisplayMarks.Remove("guard/permanent");
				}
				else
				{
					item.TalentDisplayMarks["guard/permanent"] = new TalentDisplayMark("guard_permanent", "永久防控状态未定\n当前动作不能唯一判定永久分支或主动退出，不把候选冒充永久生效。", null, HoverOnly: true, "永久防控状态未定");
				}
			}
			else
			{
				item.TalentDisplayMarks["guard/permanent"] = new TalentDisplayMark("guard_permanent", ControlGuard.ShortScopeLabel(item.Guard.Scope) + "永久\n来源：" + item.Guard.Skill + "\n免疫范围：" + ControlGuard.ScopeLabel(item.Guard.Scope), null, HoverOnly: true, (item.Guard.SkillId == 3309 && item.Guard.Scope == "ControlOnly") ? "七控免疫" : (ControlGuard.ShortScopeLabel(item.Guard.Scope) + " 永久"));
			}
		}
	}

	private static void S77gjxxQ6pA(SpiritState P_0, uint P_1, bool? P_2, CombatCatalog? cat)
	{
		if (!P_2.HasValue && P_1 == 2104)
		{
			P_0.MIPgiXwUrC4(2103u);
		}
		GuardState guardState = P_0.DhhgihspGPI(P_1);
		if (P_2 == true)
		{
			guardState.Turns = 0;
			guardState.Permanent = true;
			guardState.CountdownUnknown = false;
			int num = (guardState.MaximumTurns = 0);
			int minimumTurns = num;
			guardState.MinimumTurns = minimumTurns;
			guardState.SkillId = P_1;
			guardState.Skill = cat?.Skill(P_1)?.Name ?? ((P_1 == 2509) ? "七彩王冠" : "曦光霁曙");
			guardState.Source = GuardSource.Inferred;
			guardState.Scope = "AllAbnormal";
		}
		else if (P_2 != false)
		{
			guardState.Turns = 0;
			guardState.Permanent = false;
			guardState.CountdownUnknown = true;
			int num = (guardState.MaximumTurns = 0);
			int minimumTurns2 = num;
			guardState.MinimumTurns = minimumTurns2;
			guardState.SkillId = P_1;
			guardState.Skill = cat?.Skill(P_1)?.Name ?? ((P_1 == 2509) ? "七彩王冠" : "曦光霁曙");
			guardState.Source = GuardSource.Inferred;
			guardState.Scope = "AllAbnormal";
		}
		else if (guardState.Permanent || guardState.CountdownUnknown)
		{
			guardState.Clear();
		}
	}

	private void iiYgjceACH1(CombatCatalog? P_0)
	{
		foreach (SpiritState item in TbfgjafcsI4.MySpirits.Concat(TbfgjafcsI4.RivalSpirits))
		{
			uint uid = (TbfgjafcsI4.MySpirits.Contains(item) ? TbfgjafcsI4.MyUin : TbfgjafcsI4.RivalUin);
			if (item.Id == 2829 || ((IEnumerable<ushort>)item.SkillIds).Contains((ushort)2509) || item.Guard.SkillId == 2509)
			{
				S77gjxxQ6pA(item, 2509u, CrownGuard.KnownPermanent(uid, item.Index), P_0);
			}
			if (item.Id == 2585 || item.SkillIds.Any((ushort id) => (uint)(id - 2103) <= 1u) || item.Guard.SkillId == 2104)
			{
				S77gjxxQ6pA(item, 2104u, DawnGuard.KnownPermanent(uid, item.Index), P_0);
			}
		}
	}

	[CompilerGenerated]
	private bool S8CgjrZ7CGJ(uint P_0, out bool P_1, ref CallbackScope198_0 P_2)
	{
		P_1 = P_0 == TbfgjafcsI4.MyUin;
		if (!P_1)
		{
			return P_0 == TbfgjafcsI4.RivalUin;
		}
		return true;
	}

	[CompilerGenerated]
	private void Ewegj5vefcC(BuffAffect P_0, ref CallbackScope198_0 P_1)
	{
		if (S8CgjrZ7CGJ(P_0.Id, out var P_2, ref P_1) && (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpLeft > 0))
		{
			P_1.tFkExJBBle8[(P_2, P_0.Index)] = P_0.HpVar.HpLeft;
		}
	}

	[CompilerGenerated]
	private void cuegjLxd3er(bool P_0, int P_1, ref CallbackScope198_0 P_2)
	{
		ref int reference = ref P_0 ? ref P_2.dcwExdODqvv : ref P_2.soeExYuVsWI;
		List<SpiritState> list = (P_0 ? TbfgjafcsI4.MySpirits : TbfgjafcsI4.RivalSpirits);
		if (P_1 != reference)
		{
			SpiritState spiritState = BattleState.Find(list, P_1);
			if (spiritState != null && spiritState.Id != 0)
			{
				IpcgjPFE8vY(P_0, reference);
				reference = P_1;
			}
		}
	}

	static CombatRules()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
