using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class DragonSoulMechanics
{
	private  struct Pet : IEquatable<Pet>
	{
		[CompilerGenerated]
		private  uint qn5ElhqM57p;

		[CompilerGenerated]
		private  byte jxWElXEs9lM;

		public Pet(uint P_0, byte P_1)
		{
			qn5ElhqM57p = P_0;
			jxWElXEs9lM = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint DjjElZsF5uJ()
		{
			return qn5ElhqM57p;
		}

		[SpecialName]
		[CompilerGenerated]
		public void gUgElU6AZS4(uint P_0)
		{
			qn5ElhqM57p = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte t7mEltTPOcM()
		{
			return jxWElXEs9lM;
		}

		[SpecialName]
		[CompilerGenerated]
		public void jVaElwS7eZJ(byte P_0)
		{
			jxWElXEs9lM = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (e2MElB676Lr(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool e2MElB676Lr(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(DjjElZsF5uJ().ToString());
			P_0.Append(", Index = ");
			P_0.Append(t7mEltTPOcM().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Pet P_0, Pet P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Pet P_0, Pet P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<uint>.Default.GetHashCode(qn5ElhqM57p) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(jxWElXEs9lM);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Pet)
			{
				return Equals((Pet)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Pet P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(qn5ElhqM57p, P_0.qn5ElhqM57p))
			{
				return EqualityComparer<byte>.Default.Equals(jxWElXEs9lM, P_0.jxWElXEs9lM);
			}
			return false;
		}

		[CompilerGenerated]
		public void zODElj9yHGY(out uint P_0, out byte P_1)
		{
			P_0 = DjjElZsF5uJ();
			P_1 = t7mEltTPOcM();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private  struct Plan : IEquatable<Plan>
	{
		[CompilerGenerated]
		private  int VsWElASAK6L;

		[CompilerGenerated]
		private  bool H1NEl1vAjhg;

		public Plan(int P_0, bool P_1 = false)
		{
			VsWElASAK6L = P_0;
			H1NEl1vAjhg = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public int HpFEl20R8QG()
		{
			return VsWElASAK6L;
		}

		[SpecialName]
		[CompilerGenerated]
		public void YexEl9AWrSJ(int P_0)
		{
			VsWElASAK6L = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool GBvElpRPhxL()
		{
			return H1NEl1vAjhg;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tpsElstjBC2(bool P_0)
		{
			H1NEl1vAjhg = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Plan");
			stringBuilder.Append(" { ");
			if (AZEElQDv5fg(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool AZEElQDv5fg(StringBuilder P_0)
		{
			P_0.Append("Layers = ");
			P_0.Append(HpFEl20R8QG().ToString());
			P_0.Append(", Reflect = ");
			P_0.Append(GBvElpRPhxL().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Plan P_0, Plan P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Plan P_0, Plan P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(VsWElASAK6L) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(H1NEl1vAjhg);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Plan)
			{
				return Equals((Plan)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Plan P_0)
		{
			if (EqualityComparer<int>.Default.Equals(VsWElASAK6L, P_0.VsWElASAK6L))
			{
				return EqualityComparer<bool>.Default.Equals(H1NEl1vAjhg, P_0.H1NEl1vAjhg);
			}
			return false;
		}

		[CompilerGenerated]
		public void JPuElNvfZP4(out int P_0, out bool P_1)
		{
			P_0 = HpFEl20R8QG();
			P_1 = GBvElpRPhxL();
		}

		static Plan()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ConfirmedSwitch : IEquatable<ConfirmedSwitch>
	{
		[CompilerGenerated]
		private  uint S74EIryJi1w;

		[CompilerGenerated]
		private  byte frTEI5Agi6t;

		[CompilerGenerated]
		private  byte qJDEILtKX3S;

		[CompilerGenerated]
		private  uint DTeEI81H6jp;

		[CompilerGenerated]
		private Type SCkEIHkRebi
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.DragonSoulMechanics.ConfirmedSwitch).TypeHandle);
			}
		}

		public ConfirmedSwitch(uint P_0, byte P_1, byte P_2, uint P_3)
		{
			S74EIryJi1w = P_0;
			frTEI5Agi6t = P_1;
			qJDEILtKX3S = P_2;
			DTeEI81H6jp = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint Qg3EI0WQteq()
		{
			return S74EIryJi1w;
		}

		[SpecialName]
		[CompilerGenerated]
		public void cgfEIEUbbcr(uint P_0)
		{
			S74EIryJi1w = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte EiDEIKwAfGU()
		{
			return frTEI5Agi6t;
		}

		[SpecialName]
		[CompilerGenerated]
		public void SKWEIP4faWj(byte P_0)
		{
			frTEI5Agi6t = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte IcqEI6WYFQl()
		{
			return qJDEILtKX3S;
		}

		[SpecialName]
		[CompilerGenerated]
		public void QttEIonJyRJ(byte P_0)
		{
			qJDEILtKX3S = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint qpvEISIXraI()
		{
			return DTeEI81H6jp;
		}

		[SpecialName]
		[CompilerGenerated]
		public void cPZEIx89Q8l(uint P_0)
		{
			DTeEI81H6jp = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ConfirmedSwitch");
			stringBuilder.Append(" { ");
			if (RX0ElzlbcoL(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool RX0ElzlbcoL(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Uin = ");
			P_0.Append(Qg3EI0WQteq().ToString());
			P_0.Append(", From = ");
			P_0.Append(EiDEIKwAfGU().ToString());
			P_0.Append(", To = ");
			P_0.Append(IcqEI6WYFQl().ToString());
			P_0.Append(", RetiredUntil = ");
			P_0.Append(qpvEISIXraI().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(ConfirmedSwitch? P_0, ConfirmedSwitch? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(ConfirmedSwitch? P_0, ConfirmedSwitch? P_1)
		{
			if ((object)P_0 == P_1)
			{
				return true;
			}
			return P_0?.Equals(P_1) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Type>.Default.GetHashCode(SCkEIHkRebi) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(S74EIryJi1w)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(frTEI5Agi6t)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(qJDEILtKX3S)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(DTeEI81H6jp);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as ConfirmedSwitch);
		}

		[CompilerGenerated]
		public bool Equals(ConfirmedSwitch? P_0)
		{
			int num = 1;
			while ((object)this != P_0)
			{
				while (true)
				{
					IL_00bb:
					if ((object)P_0 != null && SCkEIHkRebi == P_0.SCkEIHkRebi)
					{
						while (true)
						{
							IL_0096:
							if (!EqualityComparer<uint>.Default.Equals(S74EIryJi1w, P_0.S74EIryJi1w))
							{
								num = 10;
								while (true)
								{
									switch (num)
									{
									case 991:
										break;
									case 3:
										goto end_IL_000a;
									case 10:
										goto end_IL_0096;
									case 2:
										goto IL_0096;
									default:
										goto end_IL_00bb;
									case 0:
										goto IL_00bb;
									}
									continue;
									end_IL_000a:
									break;
								}
							}
							if (!EqualityComparer<byte>.Default.Equals(frTEI5Agi6t, P_0.frTEI5Agi6t) || !EqualityComparer<byte>.Default.Equals(qJDEILtKX3S, P_0.qJDEILtKX3S))
							{
								break;
							}
							return EqualityComparer<uint>.Default.Equals(DTeEI81H6jp, P_0.DTeEI81H6jp);
							end_IL_0096:
							break;
						}
					}
					return false;
					end_IL_00bb:
					break;
				}
			}
			return true;
		}

		[CompilerGenerated]
		public ConfirmedSwitch cQXEIbNHlRi()
		{
			return new ConfirmedSwitch(this);
		}

		[CompilerGenerated]
		private ConfirmedSwitch(ConfirmedSwitch P_0)
		{
			S74EIryJi1w = P_0.S74EIryJi1w;
			frTEI5Agi6t = P_0.frTEI5Agi6t;
			qJDEILtKX3S = P_0.qJDEILtKX3S;
			DTeEI81H6jp = P_0.DTeEI81H6jp;
		}

		[CompilerGenerated]
		public void zdeEIyKlNnj(out uint P_0, out byte P_1, out byte P_2, out uint P_3)
		{
			P_0 = Qg3EI0WQteq();
			P_1 = EiDEIKwAfGU();
			P_2 = IcqEI6WYFQl();
			P_3 = qpvEISIXraI();
		}

		static ConfirmedSwitch()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope37_0
	{
		public uint hfYEWERpgt8;

		public CallbackScope37_0()
		{
		}

		static CallbackScope37_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope40_0
	{
		public Dictionary<(string, Pet, ushort), int> RuKEWKUKBN2;

		public DragonSoulMechanics z55EWP30ShV;

		public CallbackScope40_0()
		{
		}

		static CallbackScope40_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope40_1
	{
		public AttackResInfo UcaEWMPUmBI;

		public CallbackScope40_0 J6aEWSom8Ue;

		public CallbackScope40_1()
		{
		}

		internal void wqDEW62LP2Y(Pet target, ushort status, int count)
		{
			(string, Pet, ushort) key = (Head(UcaEWMPUmBI), target, status);
			int valueOrDefault = J6aEWSom8Ue.RuKEWKUKBN2.GetValueOrDefault(key);
			for (int i = valueOrDefault; i < count; i++)
			{
				J6aEWSom8Ue.z55EWP30ShV.drogNLbipXS[target] = J6aEWSom8Ue.z55EWP30ShV.NB7gNuUerRl(target).Select(delegate(Plan p)
				{
					if (!p.GBvElpRPhxL() && p.HpFEl20R8QG() != 0)
					{
						Plan result = p;
						result.YexEl9AWrSJ(p.HpFEl20R8QG() - 1);
						return result;
					}
					return p;
				}).ToHashSet();
			}
			J6aEWSom8Ue.RuKEWKUKBN2[key] = Math.Max(valueOrDefault, count);
		}

		static CallbackScope40_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope40_2
	{
		public AttackAffect M4UEWrvQYuP;

		public CallbackScope40_2()
		{
		}

		static CallbackScope40_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope42_0
	{
		public List<SpiritState> HAgEWLDBtwV;

		public CallbackScope42_0()
		{
		}

		static CallbackScope42_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope42_1
	{
		public int xZJEWOoVpuT;

		public CallbackScope42_1()
		{
		}

		static CallbackScope42_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope43_0
	{
		public IEnumerable<int> XJVEWJm9ip6;

		public uint aIBEWdC8CYn;

		public CallbackScope43_0()
		{
		}

		static CallbackScope43_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope43_1
	{
		public Plan DZ0EW4w0hCK;

		public CallbackScope43_0 zaeEWeHt1sv;

		public CallbackScope43_1()
		{
		}

		static CallbackScope43_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel AyJgN504BLh;

	public const uint Species = 3039u;

	public const uint Call = 2939u;

	public const uint Wrath = 2940u;

	public const uint Star = 2941u;

	public const ushort Talent = 44;

	private readonly Dictionary<Pet, HashSet<Plan>> drogNLbipXS;

	private readonly Dictionary<Pet, HashSet<Plan>> nATgN8iZ5Oo;

	private readonly Dictionary<uint, byte> NKUgNOWdplp;

	private readonly Dictionary<uint, byte> C50gNDFGK0T;

	private readonly Dictionary<Pet, uint> uU9gNJoOY0K;

	private readonly Dictionary<Pet, uint> KZygNdal1ut;

	private readonly Dictionary<Pet, uint> iw7gNYZ5kAN;

	private readonly Dictionary<Pet, uint> Rl2gN4S75si;

	private readonly List<object> riQgNeq7ClN;

	private readonly HashSet<string> pXggNiLH4gt;

	private uint hQqgNFk3Cks;

	private bool GxugN77b4cG;

	private bool rQLgNnX1Lvf;

	private CombatCatalog? KKFgNakhSRn;

	public DragonSoulMechanics(CombatModel model)
	{
		AyJgN504BLh = model;
		drogNLbipXS = new Dictionary<Pet, HashSet<Plan>>();
		nATgN8iZ5Oo = new Dictionary<Pet, HashSet<Plan>>();
		NKUgNOWdplp = new Dictionary<uint, byte>();
		C50gNDFGK0T = new Dictionary<uint, byte>();
		uU9gNJoOY0K = new Dictionary<Pet, uint>();
		KZygNdal1ut = new Dictionary<Pet, uint>();
		iw7gNYZ5kAN = new Dictionary<Pet, uint>();
		Rl2gN4S75si = new Dictionary<Pet, uint>();
		riQgNeq7ClN = new List<object>();
		pXggNiLH4gt = new HashSet<string>(StringComparer.Ordinal);
	}

	private bool OYJgNyxa6I7(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != AyJgN504BLh.MyUin)
			{
				return P_0 == AyJgN504BLh.RivalUin;
			}
			return true;
		}
		return false;
	}

	private List<SpiritState> V9wgNgUceu9(uint P_0)
	{
		if (P_0 != AyJgN504BLh.MyUin)
		{
			return AyJgN504BLh.RivalSpirits;
		}
		return AyJgN504BLh.MySpirits;
	}

	private SpiritState? AfagNH1UlO4(Pet P_0)
	{
		if (!OYJgNyxa6I7(P_0.DjjElZsF5uJ()))
		{
			return null;
		}
		return BattleState.Find(V9wgNgUceu9(P_0.DjjElZsF5uJ()), P_0.t7mEltTPOcM());
	}

	private bool uIxgN0hMwoa(Pet P_0)
	{
		SpiritState spiritState = AfagNH1UlO4(P_0);
		if (spiritState != null)
		{
			if (!BloodRules.HasAwakenedTalent(spiritState, 44))
			{
				if (P_0.DjjElZsF5uJ() == AyJgN504BLh.RivalUin && spiritState.Id == 3039)
				{
					return spiritState.TalentId == 0;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private bool pSYgNEKuJ0h(Pet P_0)
	{
		return BloodRules.HasAwakenedTalent(AfagNH1UlO4(P_0), 44);
	}

	private HashSet<Plan> NB7gNuUerRl(Pet P_0)
	{
		if (!drogNLbipXS.TryGetValue(P_0, out HashSet<Plan> value))
		{
			Dictionary<Pet, HashSet<Plan>> dictionary = drogNLbipXS;
			IEnumerable<int> source;
			if (!rQLgNnX1Lvf)
			{
				source = Enumerable.Range(0, 6);
			}
			else
			{
				IEnumerable<int> enumerable = new int[1];
				source = enumerable;
			}
			value = (dictionary[P_0] = source.Select((int n) => new Plan(n)).ToHashSet());
		}
		return value;
	}

	public void Reset()
	{
		foreach (SpiritState item in AyJgN504BLh.MySpirits.Concat(AyJgN504BLh.RivalSpirits))
		{
			item.TalentDisplayMarks.Remove("dragon_soul/self");
		}
		drogNLbipXS.Clear();
		nATgN8iZ5Oo.Clear();
		NKUgNOWdplp.Clear();
		C50gNDFGK0T.Clear();
		uU9gNJoOY0K.Clear();
		KZygNdal1ut.Clear();
		iw7gNYZ5kAN.Clear();
		Rl2gN4S75si.Clear();
		riQgNeq7ClN.Clear();
		pXggNiLH4gt.Clear();
		hQqgNFk3Cks = 0u;
		GxugN77b4cG = (rQLgNnX1Lvf = false);
		KKFgNakhSRn = null;
	}

	public void Begin()
	{
		if (GxugN77b4cG)
		{
			return;
		}
		GxugN77b4cG = true;
		rQLgNnX1Lvf = AyJgN504BLh.Round == 0;
		NKUgNOWdplp[AyJgN504BLh.MyUin] = (byte)AyJgN504BLh.MyActiveIndex;
		NKUgNOWdplp[AyJgN504BLh.RivalUin] = (byte)AyJgN504BLh.RivalActiveIndex;
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(AyJgN504BLh.MyUin, AyJgN504BLh.MySpirits),
			(AyJgN504BLh.RivalUin, AyJgN504BLh.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (num2, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				Pet qOwDkBElvFMvg0mK9QUx = new Pet(num2, (byte)item.Index);
				if (uIxgN0hMwoa(qOwDkBElvFMvg0mK9QUx))
				{
					NB7gNuUerRl(qOwDkBElvFMvg0mK9QUx);
				}
			}
		}
		VwegNGom0wd(AyJgN504BLh.Round);
		Refresh(null);
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		bool flag = !OYJgNyxa6I7(cs.Id) || cs.OldIndex == cs.NewIndex;
		if (!flag)
		{
			byte newIndex = cs.NewIndex;
			bool flag2 = ((newIndex < 1 || newIndex > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = AfagNH1UlO4(new Pet(cs.Id, cs.NewIndex));
		if (spiritState != null && spiritState.Id != 0)
		{
			if (!GxugN77b4cG)
			{
				Begin();
			}
			byte valueOrDefault = NKUgNOWdplp.GetValueOrDefault(cs.Id, cs.OldIndex);
			if (valueOrDefault != cs.NewIndex)
			{
				riQgNeq7ClN.Add(new ConfirmedSwitch(cs.Id, valueOrDefault, cs.NewIndex, Math.Max(hQqgNFk3Cks, AyJgN504BLh.Round) + 1));
				vvugNos6CQf();
				Refresh(KKFgNakhSRn);
			}
		}
	}

	private bool mjJgNKdZXVc(Pet P_0)
	{
		if (iw7gNYZ5kAN.TryGetValue(P_0, out var value))
		{
			return value >= hQqgNFk3Cks;
		}
		return false;
	}

	private static string Head(AttackResInfo a)
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 6);
		defaultInterpolatedStringHandler.AppendFormatted(a.OffenseId);
		defaultInterpolatedStringHandler.AppendLiteral("/");
		defaultInterpolatedStringHandler.AppendFormatted(a.OffenseIndex);
		defaultInterpolatedStringHandler.AppendLiteral("/");
		defaultInterpolatedStringHandler.AppendFormatted(a.DefenseId);
		defaultInterpolatedStringHandler.AppendLiteral("/");
		defaultInterpolatedStringHandler.AppendFormatted(a.DefenseIndex);
		defaultInterpolatedStringHandler.AppendLiteral("/");
		defaultInterpolatedStringHandler.AppendFormatted(a.SkillType);
		defaultInterpolatedStringHandler.AppendLiteral("/");
		defaultInterpolatedStringHandler.AppendFormatted(a.SkillId);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	private static bool yGlgNPYc6MA(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect af)
			{
				int num = 7;
				SpiritProps proVars = default(SpiritProps);
				while (true)
				{
					IL_0071:
					if (af.HpVar.HitTimes > 0)
					{
						num = 20;
						while (true)
						{
							switch (num)
							{
							case 1001:
								break;
							case 9:
								goto end_IL_0007;
							case 7:
								goto IL_0071;
							case 11:
								goto IL_0083;
							case 2:
								goto IL_0091;
							case 3:
								goto IL_00ba;
							case 8:
								goto IL_00d8;
							case 1:
								goto IL_00e2;
							default:
								goto IL_00ed;
							case 0:
								goto IL_00f8;
							case 13:
								goto IL_0108;
							case 10:
								goto IL_0113;
							case 12:
								goto IL_011e;
							case 4:
							case 6:
							case 20:
								goto end_IL_0071;
							}
							continue;
							end_IL_0007:
							break;
						}
						goto IL_005a;
					}
					goto IL_00d8;
					IL_0113:
					if (proVars.Ve == 0)
					{
						goto IL_0108;
					}
					goto IL_011e;
					IL_0108:
					if (proVars.Sp == 0)
					{
						goto IL_00e2;
					}
					goto IL_011e;
					IL_00d8:
					if (!af.IsPp && af.HpVar.HpV != 0)
					{
						break;
					}
					goto IL_00ba;
					IL_00e2:
					if (proVars.Dp == 0)
					{
						goto IL_0091;
					}
					goto IL_011e;
					IL_00ba:
					if (af.HasAllHp)
					{
						break;
					}
					goto IL_00f8;
					IL_00f8:
					if (af.BuffVars.Count > 0 || af.ImmunityVars.Count > 0)
					{
						break;
					}
					proVars = af.ProVars;
					if ((object)proVars != null)
					{
						goto IL_0083;
					}
					goto IL_011e;
					IL_0091:
					int num2 = ((proVars.Crit == 0) ? 1 : 0);
					goto IL_011f;
					IL_011e:
					num2 = 0;
					goto IL_011f;
					IL_0083:
					if (proVars.Pa == 0)
					{
						goto IL_005a;
					}
					goto IL_011e;
					IL_005a:
					if (proVars.Pd == 0 && proVars.Ma == 0)
					{
						goto IL_00ed;
					}
					goto IL_011e;
					IL_011f:
					return num2 == 0;
					IL_00ed:
					if (proVars.Md == 0)
					{
						goto IL_0113;
					}
					goto IL_011e;
					end_IL_0071:
					break;
				}
				return true;
			});
		}
		return true;
	}

	private void VwegNGom0wd(uint P_0)
	{
		CallbackScope37_0 CS_0024_003C_003E8__locals3 = new CallbackScope37_0();
		CS_0024_003C_003E8__locals3.hfYEWERpgt8 = P_0;
		int num3 = default(int);
		Dictionary<uint, byte>.Enumerator enumerator2 = default(Dictionary<uint, byte>.Enumerator);
		Pet[] array = default(Pet[]);
		Dictionary<Pet, uint>.Enumerator enumerator4 = default(Dictionary<Pet, uint>.Enumerator);
		Pet key2 = default(Pet);
		while (true)
		{
			hQqgNFk3Cks = CS_0024_003C_003E8__locals3.hfYEWERpgt8;
			riQgNeq7ClN.Clear();
			while (true)
			{
				pXggNiLH4gt.Clear();
				while (true)
				{
					IL_01fc:
					nATgN8iZ5Oo.Clear();
					Dictionary<Pet, HashSet<Plan>>.Enumerator enumerator = drogNLbipXS.GetEnumerator();
					int num = 5;
					while (true)
					{
						switch (num)
						{
						case 1002:
							break;
						case 9:
							num3++;
							goto case 7;
						case 6:
							goto end_IL_0007;
						case 13:
							num3 = 0;
							goto case 7;
						case 12:
							C50gNDFGK0T.Clear();
							enumerator2 = NKUgNOWdplp.GetEnumerator();
							goto default;
						case 3:
							goto end_IL_006c;
						case 11:
							KZygNdal1ut.Clear();
							goto case 10;
						default:
							try
							{
								while (enumerator2.MoveNext())
								{
									KeyValuePair<uint, byte> current = enumerator2.Current;
									C50gNDFGK0T[current.Key] = current.Value;
								}
							}
							finally
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
							goto case 11;
						case 7:
							if (num3 >= array.Length)
							{
								Rl2gN4S75si.Clear();
								enumerator4 = iw7gNYZ5kAN.GetEnumerator();
								goto case 0;
							}
							num = 22;
							goto case 22;
						case 8:
							return;
						case 10:
							foreach (KeyValuePair<Pet, uint> item in uU9gNJoOY0K)
							{
								KZygNdal1ut[item.Key] = item.Value;
							}
							goto case 4;
						case 0:
							try
							{
								while (enumerator4.MoveNext())
								{
									KeyValuePair<Pet, uint> current3 = enumerator4.Current;
									Rl2gN4S75si[current3.Key] = current3.Value;
								}
								return;
							}
							finally
							{
								((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
							}
						case 14:
							goto IL_01fc;
						case 5:
							try
							{
								while (enumerator.MoveNext())
								{
									var (key, source) = (KeyValuePair<Pet, HashSet<Plan>>)(enumerator.Current);
									nATgN8iZ5Oo[key] = source.Select((Plan x) => new Plan(x.HpFEl20R8QG())).ToHashSet();
								}
							}
							finally
							{
								((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
							}
							goto case 12;
						case 1:
							iw7gNYZ5kAN.Remove(key2);
							goto case 9;
						case 22:
							key2 = array[num3];
							goto case 1;
						case 4:
							array = (from x in iw7gNYZ5kAN
								where x.Value < CS_0024_003C_003E8__locals3.hfYEWERpgt8
								select x.Key).ToArray();
							goto case 13;
						}
						continue;
						end_IL_0007:
						break;
					}
					break;
				}
				continue;
				end_IL_006c:
				break;
			}
		}
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		if (result.Round < hQqgNFk3Cks || result.Round < AyJgN504BLh.Round)
		{
			return;
		}
		if (GxugN77b4cG)
		{
		}
		else
		{
			Begin();
		}
		KKFgNakhSRn = cat ?? KKFgNakhSRn;
		if (result.Round != hQqgNFk3Cks)
		{
			VwegNGom0wd(result.Round);
		}
		bool flag = false;
		foreach (AttackResInfo item in result.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			if (!OYJgNyxa6I7(item.OffenseId) || !pXggNiLH4gt.Add(JsonSerializer.Serialize(item)))
			{
				continue;
			}
			while (true)
			{
				riQgNeq7ClN.Add(item);
				int num2 = 11;
				while (true)
				{
					switch (num2)
					{
					case 991:
						break;
					default:
						goto end_IL_0009;
					case 0:
					case 1:
						goto end_IL_0031;
					case 11:
						flag = true;
						goto end_IL_0031;
					case 2:
						goto end_IL_0061;
					}
					continue;
					end_IL_0009:
					break;
				}
				continue;
				end_IL_0031:
				break;
			}
			continue;
			end_IL_0061:
			break;
		}
		if (flag)
		{
			vvugNos6CQf();
		}
		Refresh(KKFgNakhSRn);
		if (trace != null)
		{
			trace($"dragon-soul round={hQqgNFk3Cks} tracked={drogNLbipXS.Count}");
		}
	}

	private void ao8gN6ipwV9(uint P_0, byte P_1)
	{
		bool flag = !OYJgNyxa6I7(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = AfagNH1UlO4(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = NKUgNOWdplp.GetValueOrDefault(P_0);
		if (valueOrDefault != P_1)
		{
			if (valueOrDefault > 0)
			{
				Pet key = new Pet(P_0, valueOrDefault);
				drogNLbipXS[key] = new HashSet<Plan>
				{
					new Plan(0)
				};
				uU9gNJoOY0K.Remove(key);
			}
			NKUgNOWdplp[P_0] = P_1;
		}
	}

	private void vvugNos6CQf()
	{
		int num = 12;
		List<AttackResInfo>.Enumerator enumerator6 = default(List<AttackResInfo>.Enumerator);
		Dictionary<uint, AttackResInfo> dictionary2 = default(Dictionary<uint, AttackResInfo>);
		Dictionary<Pet, uint> dictionary = default(Dictionary<Pet, uint>);
		List<AttackResInfo> list = default(List<AttackResInfo>);
		HashSet<string> hashSet3 = default(HashSet<string>);
		List<object>.Enumerator enumerator5 = default(List<object>.Enumerator);
		HashSet<uint> hashSet2 = default(HashSet<uint>);
		while (true)
		{
			CallbackScope40_0 _003C_003Ec__DisplayClass40_3 = new CallbackScope40_0();
			while (true)
			{
				_003C_003Ec__DisplayClass40_3.z55EWP30ShV = this;
				while (true)
				{
					drogNLbipXS.Clear();
					num = 23;
					while (true)
					{
						IL_023e:
						foreach (KeyValuePair<Pet, HashSet<Plan>> item in nATgN8iZ5Oo)
						{
							var (key, collection) = (KeyValuePair<Pet, HashSet<Plan>>)(item);
							drogNLbipXS[key] = new HashSet<Plan>(collection);
						}
						NKUgNOWdplp.Clear();
						Dictionary<uint, byte>.Enumerator enumerator2 = C50gNDFGK0T.GetEnumerator();
						while (true)
						{
							IL_0304:
							try
							{
								while (enumerator2.MoveNext())
								{
									KeyValuePair<uint, byte> current2 = enumerator2.Current;
									NKUgNOWdplp[current2.Key] = current2.Value;
								}
							}
							finally
							{
								((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
							}
							while (true)
							{
								IL_0dc9:
								uU9gNJoOY0K.Clear();
								foreach (KeyValuePair<Pet, uint> item2 in KZygNdal1ut)
								{
									uU9gNJoOY0K[item2.Key] = item2.Value;
								}
								iw7gNYZ5kAN.Clear();
								while (true)
								{
									IL_02f0:
									Dictionary<Pet, uint>.Enumerator enumerator4 = Rl2gN4S75si.GetEnumerator();
									num = 10;
									while (true)
									{
										switch (num)
										{
										case 1004:
											break;
										case 9:
											try
											{
												while (enumerator6.MoveNext())
												{
													AttackResInfo current6 = enumerator6.Current;
													Pet key3 = new Pet(current6.OffenseId, current6.OffenseIndex);
													bool flag2 = current6.SkillType == 1 && current6.SkillId == 2940 && KZygNdal1ut.GetValueOrDefault(key3) >= hQqgNFk3Cks;
													if (dictionary2.TryGetValue(current6.OffenseId, out var value2))
													{
														if (value2.SkillId == 2940 && KZygNdal1ut.GetValueOrDefault(new Pet(value2.OffenseId, value2.OffenseIndex)) >= hQqgNFk3Cks)
														{
															if (flag2)
															{
															}
															else if (Head(value2) != Head(current6))
															{
																dictionary2[current6.OffenseId] = current6;
															}
														}
													}
													else
													{
														dictionary2[current6.OffenseId] = current6;
													}
												}
											}
											finally
											{
												((IDisposable)enumerator6/*cast due to constrained. prefix*/).Dispose();
											}
											goto case 6;
										case 2:
											goto end_IL_000d;
										case 23:
											goto IL_023e;
										case 11:
											goto end_IL_022d;
										case 1:
											dictionary = new Dictionary<Pet, uint>(Rl2gN4S75si);
											list = new List<AttackResInfo>();
											goto case 13;
										case 12:
											goto end_IL_025d;
										case 7:
											hashSet3 = new HashSet<string>(StringComparer.Ordinal);
											num = 5;
											goto case 5;
										case 14:
											goto IL_02f0;
										case 3:
											goto IL_0304;
										case 16:
											return;
										case 4:
											try
											{
												while (enumerator5.MoveNext())
												{
													object current5 = enumerator5.Current;
													if (!(current5 is ConfirmedSwitch ibf2otElfvEsMJc1jExS2))
													{
														AttackResInfo attackResInfo = (AttackResInfo)current5;
														Pet key2 = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
														byte skillType = attackResInfo.SkillType;
														bool flag = ((skillType < 1 || skillType > 4) ? true : false);
														if (!flag && (!dictionary.TryGetValue(key2, out var value) || value < hQqgNFk3Cks) && (attackResInfo.SkillType != 1 || yGlgNPYc6MA(attackResInfo)))
														{
															list.Add(attackResInfo);
														}
													}
													else
													{
														dictionary[new Pet(ibf2otElfvEsMJc1jExS2.Qg3EI0WQteq(), ibf2otElfvEsMJc1jExS2.EiDEIKwAfGU())] = ibf2otElfvEsMJc1jExS2.qpvEISIXraI();
														dictionary.Remove(new Pet(ibf2otElfvEsMJc1jExS2.Qg3EI0WQteq(), ibf2otElfvEsMJc1jExS2.IcqEI6WYFQl()));
													}
												}
											}
											finally
											{
												((IDisposable)enumerator5/*cast due to constrained. prefix*/).Dispose();
											}
											goto case 15;
										case 15:
											dictionary2 = new Dictionary<uint, AttackResInfo>();
											enumerator6 = list.GetEnumerator();
											goto case 9;
										case 8:
											goto IL_0dc9;
										case 10:
											try
											{
												while (enumerator4.MoveNext())
												{
													KeyValuePair<Pet, uint> current4 = enumerator4.Current;
													iw7gNYZ5kAN[current4.Key] = current4.Value;
												}
											}
											finally
											{
												((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
											}
											goto case 1;
										default:
											_003C_003Ec__DisplayClass40_3.RuKEWKUKBN2 = new Dictionary<(string, Pet, ushort), int>();
											goto case 7;
										case 6:
											hashSet2 = new HashSet<uint>();
											goto default;
										case 5:
										{
											foreach (object item3 in riQgNeq7ClN)
											{
												CallbackScope40_1 CS_0024_003C_003E8__locals51 = new CallbackScope40_1();
												CS_0024_003C_003E8__locals51.J6aEWSom8Ue = _003C_003Ec__DisplayClass40_3;
												Pet qOwDkBElvFMvg0mK9QUx2;
												uint offenseId;
												int num5;
												byte skillType;
												if (!(item3 is ConfirmedSwitch ibf2otElfvEsMJc1jExS3))
												{
													CS_0024_003C_003E8__locals51.UcaEWMPUmBI = (AttackResInfo)item3;
													qOwDkBElvFMvg0mK9QUx2 = new Pet(CS_0024_003C_003E8__locals51.UcaEWMPUmBI.OffenseId, CS_0024_003C_003E8__locals51.UcaEWMPUmBI.OffenseIndex);
													skillType = CS_0024_003C_003E8__locals51.UcaEWMPUmBI.SkillType;
													if (skillType < 1 || skillType > 4 || mjJgNKdZXVc(qOwDkBElvFMvg0mK9QUx2) || (CS_0024_003C_003E8__locals51.UcaEWMPUmBI.SkillType == 1 && !yGlgNPYc6MA(CS_0024_003C_003E8__locals51.UcaEWMPUmBI)) || !hashSet3.Add(Head(CS_0024_003C_003E8__locals51.UcaEWMPUmBI)))
													{
														goto IL_0658;
													}
													offenseId = CS_0024_003C_003E8__locals51.UcaEWMPUmBI.OffenseId;
													if (CS_0024_003C_003E8__locals51.UcaEWMPUmBI.SkillType == 2)
													{
														uint skillId = CS_0024_003C_003E8__locals51.UcaEWMPUmBI.SkillId;
														if (skillId >= 1 && skillId <= 6)
														{
															num5 = (byte)CS_0024_003C_003E8__locals51.UcaEWMPUmBI.SkillId;
															goto IL_0b94;
														}
													}
													num5 = CS_0024_003C_003E8__locals51.UcaEWMPUmBI.OffenseIndex;
													goto IL_0b94;
												}
												ao8gN6ipwV9(ibf2otElfvEsMJc1jExS3.Qg3EI0WQteq(), ibf2otElfvEsMJc1jExS3.IcqEI6WYFQl());
												Pet key4 = new Pet(ibf2otElfvEsMJc1jExS3.Qg3EI0WQteq(), ibf2otElfvEsMJc1jExS3.EiDEIKwAfGU());
												drogNLbipXS[key4] = new HashSet<Plan>
												{
													new Plan(0)
												};
												uU9gNJoOY0K.Remove(key4);
												iw7gNYZ5kAN[key4] = ibf2otElfvEsMJc1jExS3.qpvEISIXraI();
												iw7gNYZ5kAN.Remove(new Pet(ibf2otElfvEsMJc1jExS3.Qg3EI0WQteq(), ibf2otElfvEsMJc1jExS3.IcqEI6WYFQl()));
												continue;
												IL_0b94:
												ao8gN6ipwV9(offenseId, (byte)num5);
												if (!mjJgNKdZXVc(new Pet(CS_0024_003C_003E8__locals51.UcaEWMPUmBI.DefenseId, CS_0024_003C_003E8__locals51.UcaEWMPUmBI.DefenseIndex)))
												{
													ao8gN6ipwV9(CS_0024_003C_003E8__locals51.UcaEWMPUmBI.DefenseId, CS_0024_003C_003E8__locals51.UcaEWMPUmBI.DefenseIndex);
												}
												goto IL_0658;
												IL_0c38:
												foreach (IGrouping<Pet, AttackAffect> item4 in from af in CS_0024_003C_003E8__locals51.UcaEWMPUmBI.AttackAffects
													where af.Id != CS_0024_003C_003E8__locals51.UcaEWMPUmBI.OffenseId && CS_0024_003C_003E8__locals51.J6aEWSom8Ue.z55EWP30ShV.OYJgNyxa6I7(af.Id)
													group af by new Pet(af.Id, af.Index))
												{
													Pet key5 = item4.Key;
													if (!uIxgN0hMwoa(key5))
													{
														continue;
													}
													if (mjJgNKdZXVc(key5))
													{
														continue;
													}
													Dictionary<ushort, int> dictionary3 = (from im in item4.SelectMany((AttackAffect af) => af.ImmunityVars).Where(delegate(ImmunityInfo im)
														{
															ushort typeId = im.TypeId;
															return typeId >= 1 && typeId <= 13;
														})
														group im by im.TypeId).ToDictionary((IGrouping<ushort, ImmunityInfo> g) => g.Key, (IGrouping<ushort, ImmunityInfo> g) => g.Count());
													Dictionary<ushort, int> dictionary4 = item4.SelectMany((AttackAffect af) => af.BuffVars).Where(delegate(BuffInfo b)
													{
														if (b.BuffType == 1)
														{
															byte id = b.Id;
															if (id >= 1)
															{
																return id <= 13;
															}
															return false;
														}
														return false;
													}).GroupBy((Func<BuffInfo, ushort>)((BuffInfo b) => b.Id))
														.ToDictionary((IGrouping<ushort, BuffInfo> g) => g.Key, (IGrouping<ushort, BuffInfo> g) => g.Count());
													foreach (ushort item5 in dictionary3.Keys.Concat(dictionary4.Keys).Distinct())
													{
														CS_0024_003C_003E8__locals51.wqDEW62LP2Y(key5, item5, Math.Max(dictionary3.GetValueOrDefault(item5), dictionary4.GetValueOrDefault(item5)));
													}
												}
												continue;
												IL_0be0:
												HashSet<Plan> source;
												bool flag3 = CS_0024_003C_003E8__locals51.UcaEWMPUmBI.AttackAffects.Count == 0 && CS_0024_003C_003E8__locals51.UcaEWMPUmBI.OtherImbuff == 0 && source.All((Plan p) => p.HpFEl20R8QG() == 1);
												int num8;
												Pet qOwDkBElvFMvg0mK9QUx3;
												if (((uint)num8 | (flag3 ? 1u : 0u)) != 0)
												{
													CS_0024_003C_003E8__locals51.wqDEW62LP2Y(qOwDkBElvFMvg0mK9QUx3, 11, 1);
												}
												goto IL_0c38;
												IL_0658:
												if (CS_0024_003C_003E8__locals51.UcaEWMPUmBI.SkillType == 1 && !mjJgNKdZXVc(qOwDkBElvFMvg0mK9QUx2) && yGlgNPYc6MA(CS_0024_003C_003E8__locals51.UcaEWMPUmBI) && dictionary2.TryGetValue(CS_0024_003C_003E8__locals51.UcaEWMPUmBI.OffenseId, out var value3) && Head(value3) == Head(CS_0024_003C_003E8__locals51.UcaEWMPUmBI) && hashSet2.Add(CS_0024_003C_003E8__locals51.UcaEWMPUmBI.OffenseId) && uIxgN0hMwoa(qOwDkBElvFMvg0mK9QUx2))
												{
													bool flag4 = CS_0024_003C_003E8__locals51.UcaEWMPUmBI.SkillId == 2940 && KZygNdal1ut.GetValueOrDefault(qOwDkBElvFMvg0mK9QUx2) >= hQqgNFk3Cks;
													bool flag5 = list.Any((AttackResInfo x) => x.OffenseId == CS_0024_003C_003E8__locals51.UcaEWMPUmBI.OffenseId && x.SkillId != 2940);
													Y4HgNx6h2SS(qOwDkBElvFMvg0mK9QUx2, CS_0024_003C_003E8__locals51.UcaEWMPUmBI.SkillId, flag4 && !flag5);
													if (CS_0024_003C_003E8__locals51.UcaEWMPUmBI.SkillId == 2940)
													{
														uU9gNJoOY0K[qOwDkBElvFMvg0mK9QUx2] = hQqgNFk3Cks + 2;
													}
												}
												skillType = CS_0024_003C_003E8__locals51.UcaEWMPUmBI.SkillType;
												bool flag = ((skillType == 1 || skillType == 5) ? true : false);
												if (!flag || CS_0024_003C_003E8__locals51.UcaEWMPUmBI.IsMiss)
												{
													continue;
												}
												qOwDkBElvFMvg0mK9QUx3 = new Pet(CS_0024_003C_003E8__locals51.UcaEWMPUmBI.DefenseId, CS_0024_003C_003E8__locals51.UcaEWMPUmBI.DefenseIndex);
												if (CS_0024_003C_003E8__locals51.UcaEWMPUmBI == null)
												{
												}
												else if (CS_0024_003C_003E8__locals51.UcaEWMPUmBI.SkillId == 1002 && CS_0024_003C_003E8__locals51.UcaEWMPUmBI.SkillType == 1 && CS_0024_003C_003E8__locals51.UcaEWMPUmBI.IsHurt && qOwDkBElvFMvg0mK9QUx3.DjjElZsF5uJ() != qOwDkBElvFMvg0mK9QUx2.DjjElZsF5uJ() && NKUgNOWdplp.GetValueOrDefault(qOwDkBElvFMvg0mK9QUx3.DjjElZsF5uJ()) == qOwDkBElvFMvg0mK9QUx3.t7mEltTPOcM() && uIxgN0hMwoa(qOwDkBElvFMvg0mK9QUx3) && !mjJgNKdZXVc(qOwDkBElvFMvg0mK9QUx3))
												{
													CallbackScope40_2 CS_0024_003C_003E8__locals52 = new CallbackScope40_2();
													source = NB7gNuUerRl(qOwDkBElvFMvg0mK9QUx3);
													if ((CS_0024_003C_003E8__locals51.UcaEWMPUmBI.OtherImbuff & 0x8000) != 0 && CS_0024_003C_003E8__locals51.UcaEWMPUmBI.AttackAffects.Count == 1)
													{
														CS_0024_003C_003E8__locals52.M4UEWrvQYuP = CS_0024_003C_003E8__locals51.UcaEWMPUmBI.AttackAffects[0];
														if (CS_0024_003C_003E8__locals52.M4UEWrvQYuP != null && !CS_0024_003C_003E8__locals52.M4UEWrvQYuP.IsPp)
														{
															HpVar hpVar = CS_0024_003C_003E8__locals52.M4UEWrvQYuP.HpVar;
															if ((object)hpVar != null && hpVar.HitTimes == 1)
															{
																short hpV = hpVar.HpV;
																if (hpV > 0)
																{
																	if (hpV < 5 && CS_0024_003C_003E8__locals52.M4UEWrvQYuP.Id == qOwDkBElvFMvg0mK9QUx3.DjjElZsF5uJ())
																	{
																		if (CS_0024_003C_003E8__locals52.M4UEWrvQYuP.Index == qOwDkBElvFMvg0mK9QUx3.t7mEltTPOcM())
																		{
																			num8 = (source.All((Plan p) => p.HpFEl20R8QG() == CS_0024_003C_003E8__locals52.M4UEWrvQYuP.HpVar.HpV + 1) ? 1 : 0);
																			goto IL_0be0;
																		}
																	}
																}
															}
														}
													}
													num8 = 0;
													goto IL_0be0;
												}
												goto IL_0c38;
											}
											return;
										}
										case 13:
											enumerator5 = riQgNeq7ClN.GetEnumerator();
											goto case 4;
										}
										continue;
										end_IL_000d:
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
					continue;
					end_IL_022d:
					break;
				}
				continue;
				end_IL_025d:
				break;
			}
		}
	}

	internal static int TPUgNMH5eDA(int P_0)
	{
		return (int)Math.Min(5L, (Math.Abs((long)P_0 - 10L) + 1) / 2);
	}

	private int? oVxgNSnYXUD(Pet P_0)
	{
		CallbackScope42_0 CS_0024_003C_003E8__locals7 = new CallbackScope42_0();
		if (KKFgNakhSRn == null || !OYJgNyxa6I7(P_0.DjjElZsF5uJ()))
		{
			return null;
		}
		CS_0024_003C_003E8__locals7.HAgEWLDBtwV = V9wgNgUceu9(P_0.DjjElZsF5uJ());
		int count = CS_0024_003C_003E8__locals7.HAgEWLDBtwV.Count;
		bool flag;
		if (count >= 1 && count <= 6)
		{
			flag = false;
		}
		else
		{
			flag = true;
		}
		if (flag || Enumerable.Range(1, CS_0024_003C_003E8__locals7.HAgEWLDBtwV.Count).Any(delegate(int i)
		{
			CallbackScope42_1 CS_0024_003C_003E8__locals8 = new CallbackScope42_1();
			CS_0024_003C_003E8__locals8.xZJEWOoVpuT = i;
			return CS_0024_003C_003E8__locals7.HAgEWLDBtwV.Count((SpiritState sp) => sp.Index == CS_0024_003C_003E8__locals8.xZJEWOoVpuT && sp.Id != 0) != 1;
		}))
		{
			return null;
		}
		int num2 = 0;
		int? result = default(int?);
		bool flag2 = default(bool);
		foreach (SpiritState item in CS_0024_003C_003E8__locals7.HAgEWLDBtwV)
		{
			CombatSpirit? combatSpirit = KKFgNakhSRn.Spirit(item.Id);
			if (combatSpirit == null)
			{
				goto IL_01c2;
			}
			object obj = combatSpirit.Features;
			goto IL_01ca;
			IL_01ca:
			int[] array = (int[])obj;
			int num3 = 22;
			while (true)
			{
				IL_0195:
				flag = array == null;
				if (!flag)
				{
					while (true)
					{
						IL_0158:
						count = array.Length;
						if (count < 1)
						{
							num3 = 5;
							while (true)
							{
								switch (num3)
								{
								case 2:
									return result;
								case 1002:
									break;
								case 10:
									goto end_IL_00d2;
								case 3:
									goto IL_0153;
								case 1:
									goto IL_0158;
								default:
									goto IL_015f;
								case 0:
								case 6:
									goto IL_0165;
								case 5:
									goto IL_016f;
								case 7:
								case 9:
									goto IL_0174;
								case 22:
									goto IL_0195;
								case 12:
									goto IL_019e;
								case 4:
									goto end_IL_0195;
								case 8:
									goto IL_01c2;
								case 13:
									goto IL_01d2;
								case 14:
									goto end_IL_01b3;
								}
								continue;
								end_IL_00d2:
								break;
							}
							break;
						}
						goto IL_015f;
						IL_016f:
						flag2 = true;
						goto IL_0174;
						IL_0174:
						flag = flag2;
						goto IL_014a;
						IL_015f:
						if (count <= 2)
						{
							goto IL_0153;
						}
						goto IL_016f;
						IL_0153:
						flag2 = false;
						goto IL_0174;
					}
					goto IL_0126;
				}
				goto IL_014a;
				IL_0165:
				return null;
				IL_014a:
				if (flag)
				{
					goto IL_0165;
				}
				goto IL_01d2;
				IL_01d2:
				if (array.Any((int f) => (f < 1 || f > 21) ? true : false))
				{
					goto IL_0165;
				}
				goto IL_019e;
				IL_0126:
				num2++;
				num3 = 4;
				break;
				IL_019e:
				if (!array.Contains(15))
				{
					break;
				}
				goto IL_0126;
				end_IL_0195:
				break;
			}
			continue;
			IL_01c2:
			obj = null;
			goto IL_01ca;
			end_IL_01b3:
			break;
		}
		return num2;
	}

	private void Y4HgNx6h2SS(Pet P_0, uint P_1, bool P_2)
	{
		CallbackScope43_0 CS_0024_003C_003E8__locals15 = new CallbackScope43_0();
		CS_0024_003C_003E8__locals15.aIBEWdC8CYn = P_1;
		CombatSkill combatSkill = KKFgNakhSRn?.Skill(CS_0024_003C_003E8__locals15.aIBEWdC8CYn);
		if (CS_0024_003C_003E8__locals15.aIBEWdC8CYn != 2939 && CS_0024_003C_003E8__locals15.aIBEWdC8CYn != 2940 && (combatSkill == null || combatSkill.DamageType != 3))
		{
			return;
		}
		if (CS_0024_003C_003E8__locals15.aIBEWdC8CYn == 2939)
		{
			int? num2 = oVxgNSnYXUD(P_0);
			IEnumerable<int> xJVEWJm9ip;
			if (num2.HasValue)
			{
				int valueOrDefault = num2.GetValueOrDefault();
				IEnumerable<int> enumerable = new int[1] { TPUgNMH5eDA(Math.Min(15, 13 + valueOrDefault)) };
				xJVEWJm9ip = enumerable;
			}
			else
			{
				xJVEWJm9ip = Enumerable.Range(13, 3).Select(TPUgNMH5eDA).Distinct();
			}
			CS_0024_003C_003E8__locals15.XJVEWJm9ip6 = xJVEWJm9ip;
		}
		else if (combatSkill != null)
		{
			CS_0024_003C_003E8__locals15.XJVEWJm9ip6 = new int[1] { TPUgNMH5eDA(combatSkill.Speed) };
		}
		else if (CS_0024_003C_003E8__locals15.aIBEWdC8CYn == 2940)
		{
			CS_0024_003C_003E8__locals15.XJVEWJm9ip6 = new int[1] { TPUgNMH5eDA(11) };
		}
		else
		{
			CS_0024_003C_003E8__locals15.XJVEWJm9ip6 = Enumerable.Range(0, 6);
		}
		HashSet<Plan> hashSet = NB7gNuUerRl(P_0);
		HashSet<Plan> hashSet2 = hashSet.SelectMany(delegate(Plan p)
		{
			CallbackScope43_1 CS_0024_003C_003E8__locals19 = new CallbackScope43_1();
			CS_0024_003C_003E8__locals19.zaeEWeHt1sv = CS_0024_003C_003E8__locals15;
			CS_0024_003C_003E8__locals19.DZ0EW4w0hCK = p;
			return CS_0024_003C_003E8__locals15.XJVEWJm9ip6.Select((int g) => new Plan(Math.Min(5, CS_0024_003C_003E8__locals19.DZ0EW4w0hCK.HpFEl20R8QG() + g + ((CS_0024_003C_003E8__locals19.zaeEWeHt1sv.aIBEWdC8CYn == 2939) ? 3 : 0)), CS_0024_003C_003E8__locals19.DZ0EW4w0hCK.GBvElpRPhxL() || CS_0024_003C_003E8__locals19.zaeEWeHt1sv.aIBEWdC8CYn == 2940));
		}).ToHashSet();
		if (P_2 || !pSYgNEKuJ0h(P_0))
		{
			hashSet2.UnionWith(hashSet);
		}
		drogNLbipXS[P_0] = hashSet2;
	}

	public bool Refresh(CombatCatalog? cat)
	{
		KKFgNakhSRn = cat ?? KKFgNakhSRn;
		bool flag = false;
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(AyJgN504BLh.MyUin, AyJgN504BLh.MySpirits),
			(AyJgN504BLh.RivalUin, AyJgN504BLh.RivalSpirits)
		};
		int num = 0;
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default(DefaultInterpolatedStringHandler);
		while (num < array.Length)
		{
			(uint, List<SpiritState>) tuple = array[num];
			var (num2, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				Pet qOwDkBElvFMvg0mK9QUx = new Pet(num2, (byte)item.Index);
				if (!uIxgN0hMwoa(qOwDkBElvFMvg0mK9QUx))
				{
					goto IL_00f1;
				}
				while (true)
				{
					IL_0181:
					int[] array2 = (from p in NB7gNuUerRl(qOwDkBElvFMvg0mK9QUx)
						select p.HpFEl20R8QG()).Distinct().Order().ToArray();
					while (true)
					{
						IL_00e1:
						if (array2.Length != 1)
						{
							goto IL_0126;
						}
						defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 1);
						defaultInterpolatedStringHandler.AppendLiteral("龙魂 ");
						goto IL_00d4;
						IL_01ca:
						object obj;
						string text = (string)obj;
						while (true)
						{
							IL_00a1:
							TalentDisplayMark talentDisplayMark = new TalentDisplayMark("dragon_soul", text + "\n主动变化获得⌈|实际技能先手值−10|×0.5⌉层；唤魂龙谕额外获得3层。\n持有时免疫异常，每次被施加异常消耗1层；圣怒逆鳞首段反弹不消耗。自身换下清零。", null, HoverOnly: true, text);
							TalentDisplayMark value;
							while (!item.TalentDisplayMarks.TryGetValue("dragon_soul/self", out value) || value != talentDisplayMark)
							{
								item.TalentDisplayMarks["dragon_soul/self"] = talentDisplayMark;
								int num3 = 6;
								while (true)
								{
									switch (num3)
									{
									case 999:
										break;
									default:
										goto end_IL_0035;
									case 2:
										goto IL_00a1;
									case 5:
										goto IL_00d4;
									case 0:
										goto IL_00e1;
									case 19:
										goto IL_00f1;
									case 6:
										flag = true;
										goto end_IL_0154;
									case 9:
										goto IL_0126;
									case 1:
										goto IL_0154;
									case 8:
									case 11:
										goto end_IL_0154;
									case 10:
										goto IL_0181;
									case 4:
										goto IL_01c3;
									case 3:
										goto end_IL_016b;
									}
									continue;
									end_IL_0035:
									break;
								}
								goto IL_0090;
								end_IL_0154:
								break;
								IL_0154:;
							}
							break;
						}
						break;
						IL_0126:
						obj = "龙魂";
						goto IL_01ca;
						IL_00d4:
						defaultInterpolatedStringHandler.AppendFormatted(array2[0]);
						goto IL_0090;
						IL_0090:
						defaultInterpolatedStringHandler.AppendLiteral("/5");
						goto IL_01c3;
						IL_01c3:
						obj = defaultInterpolatedStringHandler.ToStringAndClear();
						goto IL_01ca;
					}
					break;
				}
				continue;
				IL_00f1:
				flag |= item.TalentDisplayMarks.Remove("dragon_soul/self");
				continue;
				end_IL_016b:
				break;
			}
			num++;
		}
		return flag;
	}

	internal (int, int)? fwegNc09YRU(uint P_0, byte P_1)
	{
		if (!drogNLbipXS.TryGetValue(new Pet(P_0, P_1), out HashSet<Plan> value))
		{
			return null;
		}
		return (value.Min((Plan p) => p.HpFEl20R8QG()), value.Max((Plan p) => p.HpFEl20R8QG()));
	}

	internal byte BHEgNrlgl7A(uint P_0)
	{
		return NKUgNOWdplp.GetValueOrDefault(P_0);
	}

	static DragonSoulMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
