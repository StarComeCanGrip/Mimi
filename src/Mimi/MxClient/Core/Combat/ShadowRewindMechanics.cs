using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class ShadowRewindMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint OG5uFu4JhQW = P_0;

		[CompilerGenerated]
		private byte qw2uFKnoAiV = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint lgruFbIKV7x()
		{
			return OG5uFu4JhQW;
		}

		[SpecialName]
		[CompilerGenerated]
		public void TItuFylouHN(uint P_0)
		{
			OG5uFu4JhQW = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte DU6uFHmCWNT()
		{
			return qw2uFKnoAiV;
		}

		[SpecialName]
		[CompilerGenerated]
		public void JyhuF01rZis(byte P_0)
		{
			qw2uFKnoAiV = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (bk3uif8Xjwq(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool bk3uif8Xjwq(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(lgruFbIKV7x().ToString());
			P_0.Append(", Index = ");
			P_0.Append(DU6uFHmCWNT().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(OG5uFu4JhQW) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(qw2uFKnoAiV);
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
			if (EqualityComparer<uint>.Default.Equals(OG5uFu4JhQW, P_0.OG5uFu4JhQW))
			{
				return EqualityComparer<byte>.Default.Equals(qw2uFKnoAiV, P_0.qw2uFKnoAiV);
			}
			return false;
		}

		[CompilerGenerated]
		public void GP1uizFerg4(out uint P_0, out byte P_1)
		{
			P_0 = lgruFbIKV7x();
			P_1 = DU6uFHmCWNT();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Plan(bool P_0, byte P_1, byte P_2, bool P_3) : IEquatable<Plan>
	{
		[CompilerGenerated]
		private bool Mo4uFd4LOcQ = P_0;

		[CompilerGenerated]
		private byte pIYuFY1UKfk = P_1;

		[CompilerGenerated]
		private byte JxZuF4bsDM6 = P_2;

		[CompilerGenerated]
		private bool xDGuFeCAoyn = P_3;

		[SpecialName]
		[CompilerGenerated]
		public bool DSCuFoQXjjc()
		{
			return Mo4uFd4LOcQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void LWpuFM65NpD(bool P_0)
		{
			Mo4uFd4LOcQ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte FdJuFxqhAUE()
		{
			return pIYuFY1UKfk;
		}

		[SpecialName]
		[CompilerGenerated]
		public void A7BuFcuFDm9(byte P_0)
		{
			pIYuFY1UKfk = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte yyXuF579Ubj()
		{
			return JxZuF4bsDM6;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HcLuFLyJd99(byte P_0)
		{
			JxZuF4bsDM6 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool kpuuFOaTFYA()
		{
			return xDGuFeCAoyn;
		}

		[SpecialName]
		[CompilerGenerated]
		public void dEVuFDV4Eb5(bool P_0)
		{
			xDGuFeCAoyn = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Plan");
			stringBuilder.Append(" { ");
			if (LxGuFG2iJAT(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool LxGuFG2iJAT(StringBuilder P_0)
		{
			P_0.Append("Enabled = ");
			P_0.Append(DSCuFoQXjjc().ToString());
			P_0.Append(", Remaining = ");
			P_0.Append(FdJuFxqhAUE().ToString());
			P_0.Append(", Shade = ");
			P_0.Append(yyXuF579Ubj().ToString());
			P_0.Append(", Used = ");
			P_0.Append(kpuuFOaTFYA().ToString());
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
			return ((EqualityComparer<bool>.Default.GetHashCode(Mo4uFd4LOcQ) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(pIYuFY1UKfk)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(JxZuF4bsDM6)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(xDGuFeCAoyn);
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
			if (EqualityComparer<bool>.Default.Equals(Mo4uFd4LOcQ, P_0.Mo4uFd4LOcQ) && EqualityComparer<byte>.Default.Equals(pIYuFY1UKfk, P_0.pIYuFY1UKfk) && EqualityComparer<byte>.Default.Equals(JxZuF4bsDM6, P_0.JxZuF4bsDM6))
			{
				return EqualityComparer<bool>.Default.Equals(xDGuFeCAoyn, P_0.xDGuFeCAoyn);
			}
			return false;
		}

		[CompilerGenerated]
		public void s8FuF6HtJ8a(out bool P_0, out byte P_1, out byte P_2, out bool P_3)
		{
			P_0 = DSCuFoQXjjc();
			P_1 = FdJuFxqhAUE();
			P_2 = yyXuF579Ubj();
			P_3 = kpuuFOaTFYA();
		}

		static Plan()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class RewindCounterSnapshot
	{
		public int JtDuFFcy2Ea;

		public bool dHRuF7vUTUT;

		public int[] twOuFnPlNRf;

		public RewindCounterSnapshot()
		{
			twOuFnPlNRf = new int[8];
		}

		static RewindCounterSnapshot()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class RewindRoundState
	{
		public uint AH2uFlF9MFk;

		public uint fxWuFIkZ4k1;

		public uint cV2uFWEj9F3;

		public bool CuAuFqoHIq6;

		public bool AZruFv2G1tY;

		public bool utQuFB5sB8m;

		public bool CnbuFj0wAE1;

		public bool uyDuFZ8tOsp;

		public int? EmbuFUce0df;

		public int? CTTuFmaFJVn;

		public int[]? SftuFtZRkWd;

		public int[]? KKtuFwBS89G;

		public HashSet<Plan> UiruFCVIVhj;

		public byte bSJuFh9aUAD;

		public int[]? Jj7uFXvIgmx;

		public bool WuuuFREuu8I;

		public int lmkuFQqY63w;

		public bool q2yuFND28Pl;

		[SpecialName]
		public int? MVFuF3ijDBy()
		{
			if (lmkuFQqY63w != 300 && (lmkuFQqY63w <= 0 || q2yuFND28Pl || uyDuFZ8tOsp))
			{
				return null;
			}
			return lmkuFQqY63w;
		}

		public RewindRoundState()
		{
			UiruFCVIVhj = new HashSet<Plan>();
		}

		static RewindRoundState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope33_0
	{
		public bool kyWu7hTkPgd;

		static CallbackScope33_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope39_0
	{
		public FightResult yDSu7ReoxuY;

		static CallbackScope39_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope39_1
	{
		public Plan HPeu72SESrS;

		static CallbackScope39_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope53_0
	{
		public string[] KOnu7kxPEmv;

		static CallbackScope53_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint Species = 3309u;

	public const ushort Talent = 110;

	public const ushort PassiveSkill = 3678;

	private readonly CombatModel YbFHcRkbaa8;

	private readonly Dictionary<Pet, RewindRoundState> R3AHcQkCL8a;

	private readonly Dictionary<Pet, RewindCounterSnapshot> UVAHcN9TyxF;

	private readonly Dictionary<uint, byte> Fd7Hc2BE38T;

	private readonly Dictionary<uint, AttackResInfo> bYLHc9vu7hk;

	private readonly Dictionary<Pet, (uint, uint, int, int)> aWwHckem2RQ;

	private readonly HashSet<Pet> I0vHcpsEsw1;

	private readonly HashSet<uint> iDtHcshuR7p;

	private readonly HashSet<string> N1PHcTon8ia;

	private readonly HashSet<string> dcRHcAnCyTW;

	private readonly Dictionary<uint, (byte, byte, uint)> Gd1Hc1Ukplt;

	private readonly HashSet<(uint, byte, uint, byte, byte, uint)> X2THcfV5W5E;

	private readonly Dictionary<Pet, uint> ksZHczMeGd4;

	private uint XQ7HrbipcE0;

	private uint Vb1HryV87H2;

	private bool tK5Hrgn7GYi;

	public ShadowRewindMechanics(CombatModel model)
	{
		R3AHcQkCL8a = new Dictionary<Pet, RewindRoundState>();
		UVAHcN9TyxF = new Dictionary<Pet, RewindCounterSnapshot>();
		Fd7Hc2BE38T = new Dictionary<uint, byte>();
		bYLHc9vu7hk = new Dictionary<uint, AttackResInfo>();
		aWwHckem2RQ = new Dictionary<Pet, (uint, uint, int, int)>();
		I0vHcpsEsw1 = new HashSet<Pet>();
		iDtHcshuR7p = new HashSet<uint>();
		N1PHcTon8ia = new HashSet<string>(StringComparer.Ordinal);
		dcRHcAnCyTW = new HashSet<string>(StringComparer.Ordinal);
		Gd1Hc1Ukplt = new Dictionary<uint, (byte, byte, uint)>();
		X2THcfV5W5E = new HashSet<(uint, byte, uint, byte, byte, uint)>();
		ksZHczMeGd4 = new Dictionary<Pet, uint>();
		YbFHcRkbaa8 = model;
	}

	public void Reset()
	{
		foreach (SpiritState item in YbFHcRkbaa8.MySpirits.Concat(YbFHcRkbaa8.RivalSpirits))
		{
			item.TalentDisplayMarks.Remove("shadow_rewind/self");
		}
		R3AHcQkCL8a.Clear();
		UVAHcN9TyxF.Clear();
		Fd7Hc2BE38T.Clear();
		bYLHc9vu7hk.Clear();
		aWwHckem2RQ.Clear();
		I0vHcpsEsw1.Clear();
		iDtHcshuR7p.Clear();
		N1PHcTon8ia.Clear();
		dcRHcAnCyTW.Clear();
		Gd1Hc1Ukplt.Clear();
		X2THcfV5W5E.Clear();
		ksZHczMeGd4.Clear();
		XQ7HrbipcE0 = (Vb1HryV87H2 = 0u);
		tK5Hrgn7GYi = false;
	}

	public void Begin()
	{
		tK5Hrgn7GYi = true;
		Fd7Hc2BE38T[YbFHcRkbaa8.MyUin] = (byte)YbFHcRkbaa8.MyActiveIndex;
		Fd7Hc2BE38T[YbFHcRkbaa8.RivalUin] = (byte)YbFHcRkbaa8.RivalActiveIndex;
		UvjHcmSwMDu();
	}

	private bool KC3HciuRob8(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != YbFHcRkbaa8.MyUin)
			{
				return P_0 == YbFHcRkbaa8.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? gZkHcFT8dU5(Pet P_0)
	{
		if (P_0.lgruFbIKV7x() != YbFHcRkbaa8.MyUin)
		{
			if (P_0.lgruFbIKV7x() != YbFHcRkbaa8.RivalUin)
			{
				return null;
			}
			return BattleState.Find(YbFHcRkbaa8.RivalSpirits, P_0.DU6uFHmCWNT());
		}
		return BattleState.Find(YbFHcRkbaa8.MySpirits, P_0.DU6uFHmCWNT());
	}

	private static bool UfBHc7lDNuK(SpiritState P_0)
	{
		if (P_0.Id != 3309)
		{
			return P_0.TalentId == 110;
		}
		return true;
	}

	private bool? mKhHcnwJFo1(Pet P_0, SpiritState P_1)
	{
		bool? flag;
		if (P_1.TalentId == 0)
		{
			flag = ((P_0.lgruFbIKV7x() == YbFHcRkbaa8.MyUin) ? new bool?(false) : ((bool?)null));
		}
		else
		{
			int num = ((P_1.TalentId == 110 && P_1.TalentLevel > 0) ? 1 : 0);
			flag = (byte)num != 0;
		}
		bool? flag2 = flag;
		bool? flag3 = ((!I0vHcpsEsw1.Contains(P_0) && !((IEnumerable<ushort>)P_1.SkillIds).Contains((ushort)3678)) ? ((!P_1.SkillIds.Any((ushort id) => id == 0)) ? new bool?(false) : ((bool?)null)) : new bool?(true));
		bool? flag4 = flag3;
		if (flag2 == false || flag4 == false)
		{
			return false;
		}
		if (flag2 == true && flag4 == true)
		{
			return true;
		}
		return null;
	}

	private RewindRoundState cjDHca6gPPL(Pet P_0, SpiritState P_1)
	{
		if (!R3AHcQkCL8a.TryGetValue(P_0, out var value) || value.AH2uFlF9MFk != P_1.Id)
		{
			value = new RewindRoundState
			{
				AH2uFlF9MFk = P_1.Id,
				uyDuFZ8tOsp = !tK5Hrgn7GYi
			};
			bool? flag = mKhHcnwJFo1(P_0, P_1);
			object obj;
			if (flag.HasValue)
			{
				bool valueOrDefault = flag == true;
				obj = new bool[1] { valueOrDefault };
			}
			else
			{
				obj = new bool[2] { false, true };
			}
			bool[] array = (bool[])obj;
			foreach (bool p_ in array)
			{
				byte[] array2 = (tK5Hrgn7GYi ? new byte[1] { 3 } : new byte[4] { 0, 1, 2, 3 });
				foreach (byte p_2 in array2)
				{
					value.UiruFCVIVhj.Add(new Plan(p_, p_2, 0, P_3: false));
				}
			}
			R3AHcQkCL8a[P_0] = value;
		}
		else
		{
			CallbackScope33_0 CS_0024_003C_003E8__locals2 = new CallbackScope33_0();
			bool? flag2 = mKhHcnwJFo1(P_0, P_1);
			if (flag2.HasValue)
			{
				CS_0024_003C_003E8__locals2.kyWu7hTkPgd = flag2 == true;
				HashSet<Plan> hashSet = value.UiruFCVIVhj.Where((Plan p) => p.DSCuFoQXjjc() == CS_0024_003C_003E8__locals2.kyWu7hTkPgd).ToHashSet();
				if (hashSet.Count > 0)
				{
					value.UiruFCVIVhj = hashSet;
				}
			}
		}
		return value;
	}

	private void PWIHc3xtpti(uint P_0, byte P_1, uint P_2)
	{
		bool flag = !KC3HciuRob8(P_0);
		if (!flag)
		{
			flag = ((P_1 < 1 || P_1 > 6) ? true : false);
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = gZkHcFT8dU5(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = Fd7Hc2BE38T.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		if (valueOrDefault > 0)
		{
			ksZHczMeGd4[new Pet(P_0, valueOrDefault)] = P_2;
		}
		ksZHczMeGd4.Remove(new Pet(P_0, P_1));
		if (valueOrDefault > 0)
		{
			Pet key = new Pet(P_0, valueOrDefault);
			if (R3AHcQkCL8a.TryGetValue(key, out var value))
			{
				value.CuAuFqoHIq6 = false;
				value.bSJuFh9aUAD = 0;
				value.Jj7uFXvIgmx = null;
			}
			aWwHckem2RQ.Remove(key);
			if (UfBHc7lDNuK(spiritState))
			{
				RewindRoundState rewindRoundState = cjDHca6gPPL(new Pet(P_0, P_1), spiritState);
				rewindRoundState.fxWuFIkZ4k1 = (rewindRoundState.cV2uFWEj9F3 = P_2);
				rewindRoundState.CuAuFqoHIq6 = true;
				rewindRoundState.AZruFv2G1tY = false;
				rewindRoundState.EmbuFUce0df = (rewindRoundState.CTTuFmaFJVn = null);
				rewindRoundState.SftuFtZRkWd = (rewindRoundState.KKtuFwBS89G = null);
				rewindRoundState.utQuFB5sB8m = (rewindRoundState.CnbuFj0wAE1 = false);
				rewindRoundState.UiruFCVIVhj = rewindRoundState.UiruFCVIVhj.Select(delegate(Plan p)
				{
					Plan result = p;
					result.dEVuFDV4Eb5(P_0: false);
					return result;
				}).ToHashSet();
			}
		}
		Fd7Hc2BE38T[P_0] = P_1;
	}

	public void OnReplace(ReplaceSpirit change)
	{
		if (KC3HciuRob8(change.Id) && change.OldIndex != change.NewIndex)
		{
			if (!Fd7Hc2BE38T.ContainsKey(change.Id))
			{
				Fd7Hc2BE38T[change.Id] = change.OldIndex;
			}
			uint num = YbFHcRkbaa8.Round + 1;
			PWIHc3xtpti(change.Id, change.NewIndex, num);
			Gd1Hc1Ukplt[change.Id] = (change.OldIndex, change.NewIndex, num);
			UvjHcmSwMDu();
		}
	}

	private void jl1HcVIHEfZ(uint P_0, byte P_1, uint P_2)
	{
		if ((!Gd1Hc1Ukplt.TryGetValue(P_0, out var value) || value.Item3 < P_2 || Fd7Hc2BE38T.GetValueOrDefault(P_0) != value.Item2 || P_1 != value.Item1) && (Fd7Hc2BE38T.GetValueOrDefault(P_0) == P_1 || ksZHczMeGd4.GetValueOrDefault(new Pet(P_0, P_1)) < P_2))
		{
			PWIHc3xtpti(P_0, P_1, P_2);
		}
	}

	private bool NivHclasvmC(uint P_0)
	{
		bool result = false;
		foreach (RewindRoundState value in R3AHcQkCL8a.Values)
		{
			if (value.CuAuFqoHIq6 && !value.AZruFv2G1tY && P_0 > value.fxWuFIkZ4k1)
			{
				value.CTTuFmaFJVn = value.EmbuFUce0df;
				value.KKtuFwBS89G = ((value.SftuFtZRkWd == null) ? null : ((int[])value.SftuFtZRkWd.Clone()));
				value.AZruFv2G1tY = true;
				result = true;
			}
		}
		return result;
	}

	public bool BeginDecision(uint round)
	{
		if (round >= Math.Max(XQ7HrbipcE0, Vb1HryV87H2))
		{
			Vb1HryV87H2 = round;
			bool flag = NivHclasvmC(round);
			return UvjHcmSwMDu() || flag;
		}
		return false;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		CallbackScope39_0 CS_0024_003C_003E8__locals27 = new CallbackScope39_0();
		CS_0024_003C_003E8__locals27.yDSu7ReoxuY = result;
		AttackResInfo value = null;
		RewindRoundState value2 = null;
		if ((R3AHcQkCL8a.Count == 0 && !YbFHcRkbaa8.MySpirits.Any(UfBHc7lDNuK) && !YbFHcRkbaa8.RivalSpirits.Any(UfBHc7lDNuK)) || CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round < YbFHcRkbaa8.Round || CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round < XQ7HrbipcE0)
		{
			return;
		}
		NivHclasvmC(CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round);
		if (CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round != XQ7HrbipcE0 || UVAHcN9TyxF.Count == 0)
		{
			if (XQ7HrbipcE0 == 0 && CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round > 1)
			{
				foreach (RewindRoundState value4 in R3AHcQkCL8a.Values)
				{
					value4.q2yuFND28Pl = true;
				}
			}
			if (XQ7HrbipcE0 != 0 && CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round > XQ7HrbipcE0 + 1)
			{
				foreach (RewindRoundState value5 in R3AHcQkCL8a.Values)
				{
					value5.uyDuFZ8tOsp = true;
					value5.UiruFCVIVhj = value5.UiruFCVIVhj.SelectMany(delegate(Plan p)
					{
						CallbackScope39_1 CS_0024_003C_003E8__locals34 = new CallbackScope39_1();
						CS_0024_003C_003E8__locals34.HPeu72SESrS = p;
						return Enumerable.Range(0, (!CS_0024_003C_003E8__locals34.HPeu72SESrS.DSCuFoQXjjc()) ? 1 : (CS_0024_003C_003E8__locals34.HPeu72SESrS.FdJuFxqhAUE() + 1)).Select(delegate(int n)
						{
							Plan result2 = CS_0024_003C_003E8__locals34.HPeu72SESrS;
							result2.A7BuFcuFDm9(CS_0024_003C_003E8__locals34.HPeu72SESrS.DSCuFoQXjjc() ? ((byte)n) : CS_0024_003C_003E8__locals34.HPeu72SESrS.FdJuFxqhAUE());
							result2.HcLuFLyJd99(CS_0024_003C_003E8__locals34.HPeu72SESrS.DSCuFoQXjjc() ? ((byte)Math.Min(3, CS_0024_003C_003E8__locals34.HPeu72SESrS.yyXuF579Ubj() + CS_0024_003C_003E8__locals34.HPeu72SESrS.FdJuFxqhAUE() - n)) : CS_0024_003C_003E8__locals34.HPeu72SESrS.yyXuF579Ubj());
							return result2;
						});
					}).ToHashSet();
				}
			}
			XQ7HrbipcE0 = CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round;
			bYLHc9vu7hk.Clear();
			iDtHcshuR7p.Clear();
			N1PHcTon8ia.Clear();
			dcRHcAnCyTW.Clear();
			UVAHcN9TyxF.Clear();
			X2THcfV5W5E.Clear();
			Pet[] array = ksZHczMeGd4.Where(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Value < CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round;
			}).Select(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Key;
			}).ToArray();
			foreach (Pet key in array)
			{
				ksZHczMeGd4.Remove(key);
			}
			(uint, List<SpiritState>)[] array2 = new(uint, List<SpiritState>)[2]
			{
				(YbFHcRkbaa8.MyUin, YbFHcRkbaa8.MySpirits),
				(YbFHcRkbaa8.RivalUin, YbFHcRkbaa8.RivalSpirits)
			};
			for (int num = 0; num < array2.Length; num++)
			{
				(uint, List<SpiritState>) tuple = array2[num];
				var (p_, _) = tuple;
				foreach (SpiritState item in tuple.Item2)
				{
					UVAHcN9TyxF[new Pet(p_, (byte)item.Index)] = new RewindCounterSnapshot
					{
						JtDuFFcy2Ea = item.Hp,
						dHRuF7vUTUT = (item.MaxHp > 0),
						twOuFnPlNRf = (int[])item.Stages.Clone()
					};
				}
			}
		}
		foreach (AttackResInfo item2 in CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			if (!KC3HciuRob8(item2.OffenseId))
			{
				continue;
			}
			byte skillType = item2.SkillType;
			if (skillType >= 1 && skillType <= 4 && (item2.SkillType != 1 || item2.OffenseId != YbFHcRkbaa8.MyUin || !YbFHcRkbaa8.GetActionRequestTracker().HasDifferentAck(CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round, item2.OffenseIndex, item2.SkillId)) && !bYLHc9vu7hk.TryAdd(item2.OffenseId, item2))
			{
				AttackResInfo p_2 = bYLHc9vu7hk[item2.OffenseId];
				if (KnHHcvAuCwT(p_2, item2) && !cmwHcqFYVWh(p_2) && cmwHcqFYVWh(item2))
				{
					bYLHc9vu7hk[item2.OffenseId] = item2;
				}
			}
		}
		foreach (FightBlock block in CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Blocks)
		{
			if (!(block.Value is BuffAffect buffAffect))
			{
				if (!(block.Value is AttackResInfo attackResInfo) || !KC3HciuRob8(attackResInfo.OffenseId) || !N1PHcTon8ia.Add(JsonSerializer.Serialize(attackResInfo)))
				{
					continue;
				}
				byte skillType2 = attackResInfo.SkillType;
				if (skillType2 >= 1 && skillType2 <= 4 && X2THcfV5W5E.Add((attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.DefenseId, attackResInfo.DefenseIndex, attackResInfo.SkillType, attackResInfo.SkillId)))
				{
					if (attackResInfo.SkillType != 2)
					{
						jl1HcVIHEfZ(attackResInfo.OffenseId, attackResInfo.OffenseIndex, CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round);
					}
					else
					{
						uint skillId = attackResInfo.SkillId;
						if (skillId >= 1 && skillId <= 6)
						{
							Pet key2 = new Pet(attackResInfo.OffenseId, (byte)attackResInfo.SkillId);
							PWIHc3xtpti(key2.lgruFbIKV7x(), key2.DU6uFHmCWNT(), CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round);
							if (R3AHcQkCL8a.TryGetValue(key2, out value2) && value2.CuAuFqoHIq6 && value2.fxWuFIkZ4k1 == CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round)
							{
								value2.cV2uFWEj9F3 = CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round + 1;
							}
							Gd1Hc1Ukplt.Remove(key2.lgruFbIKV7x());
						}
					}
					if (KC3HciuRob8(attackResInfo.DefenseId) && (attackResInfo.SkillType == 2 || Fd7Hc2BE38T.GetValueOrDefault(attackResInfo.OffenseId) == attackResInfo.OffenseIndex))
					{
						jl1HcVIHEfZ(attackResInfo.DefenseId, attackResInfo.DefenseIndex, CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round);
					}
				}
				Pet pet = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				SpiritState spiritState = gZkHcFT8dU5(pet);
				int num2 = ((spiritState != null && UfBHc7lDNuK(spiritState) && attackResInfo.SkillId == 3678) ? 1 : 0);
				bool flag = (byte)num2 != 0;
				if (flag)
				{
					skillType2 = attackResInfo.SkillType;
					bool flag2 = ((skillType2 == 1 || skillType2 == 5) ? true : false);
					flag = flag2;
				}
				if (flag && cmwHcqFYVWh(attackResInfo))
				{
					I0vHcpsEsw1.Add(pet);
				}
				bool flag3 = attackResInfo.SkillType == 1 && cmwHcqFYVWh(attackResInfo) && bYLHc9vu7hk.TryGetValue(attackResInfo.OffenseId, out value) && KnHHcvAuCwT(value, attackResInfo) && iDtHcshuR7p.Add(attackResInfo.OffenseId);
				int num3 = ((spiritState != null && UfBHc7lDNuK(spiritState)) ? 1 : 0);
				if (((uint)num3 & (flag3 ? 1u : 0u)) != 0 && fKPHcIN9iW6(pet, attackResInfo, CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round))
				{
					RewindRoundState rewindRoundState = cjDHca6gPPL(pet, spiritState);
					int num4 = (int)((rewindRoundState.CuAuFqoHIq6 && CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round >= rewindRoundState.cV2uFWEj9F3) ? (CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round - rewindRoundState.cV2uFWEj9F3 + 1) : 0);
					if (num4 == 3)
					{
						rewindRoundState.utQuFB5sB8m = rewindRoundState.UiruFCVIVhj.Any((Plan p) => p.DSCuFoQXjjc());
						rewindRoundState.CnbuFj0wAE1 = rewindRoundState.UiruFCVIVhj.All((Plan p) => p.DSCuFoQXjjc());
					}
					if ((uint)num4 >= 4u && rewindRoundState.UiruFCVIVhj.Any((Plan p) => p.DSCuFoQXjjc() && !p.kpuuFOaTFYA() && p.FdJuFxqhAUE() > 0))
					{
						rewindRoundState.UiruFCVIVhj = rewindRoundState.UiruFCVIVhj.Select(delegate(Plan p)
						{
							if (!p.DSCuFoQXjjc() || p.kpuuFOaTFYA() || p.FdJuFxqhAUE() <= 0)
							{
								return p;
							}
							Plan result2 = p;
							result2.A7BuFcuFDm9((byte)(p.FdJuFxqhAUE() - 1));
							result2.HcLuFLyJd99((byte)Math.Min(3, p.yyXuF579Ubj() + 1));
							result2.dEVuFDV4Eb5(P_0: true);
							return result2;
						}).ToHashSet();
						trace?.Invoke($"shadow-rewind round={CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round} side={((pet.lgruFbIKV7x() == YbFHcRkbaa8.MyUin) ? "my" : "rival")} index={pet.DU6uFHmCWNT()} candidates={rewindRoundState.UiruFCVIVhj.Count}");
					}
					if (attackResInfo.SkillId == 3680 && !attackResInfo.IsMiss)
					{
						VO9HcWJ8xJA(pet, rewindRoundState, attackResInfo);
					}
				}
				u7YHcB4EtG0(attackResInfo);
			}
			else
			{
				xLEHcjJOOUt(buffAffect);
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					xLEHcjJOOUt(other);
				}
			}
		}
		ocJHcUMwtjy(CS_0024_003C_003E8__locals27.yDSu7ReoxuY);
		foreach (KeyValuePair<Pet, RewindRoundState> item3 in R3AHcQkCL8a)
		{
			if (item3.Value.CuAuFqoHIq6 && item3.Value.fxWuFIkZ4k1 == CS_0024_003C_003E8__locals27.yDSu7ReoxuY.Round && Fd7Hc2BE38T.GetValueOrDefault(item3.Key.lgruFbIKV7x()) == item3.Key.DU6uFHmCWNT() && UVAHcN9TyxF.TryGetValue(item3.Key, out var value3))
			{
				item3.Value.EmbuFUce0df = (value3.dHRuF7vUTUT ? new int?(value3.JtDuFFcy2Ea) : ((int?)null));
				item3.Value.SftuFtZRkWd = (int[])value3.twOuFnPlNRf.Clone();
			}
		}
		UvjHcmSwMDu();
	}

	private bool fKPHcIN9iW6(Pet P_0, AttackResInfo P_1, uint P_2)
	{
		if (!aWwHckem2RQ.TryGetValue(P_0, out var value) || value.Item1 != P_1.SkillId || value.Item2 + 1 != P_2 || value.Item3 >= value.Item4 || (P_0.lgruFbIKV7x() == YbFHcRkbaa8.MyUin && YbFHcRkbaa8.GetActionRequestTracker().HasMatchingAck(P_2, P_0.DU6uFHmCWNT(), P_1.SkillId)))
		{
			aWwHckem2RQ.Remove(P_0);
			if (P_1.SkillId == 3681)
			{
				uint num = ((P_0.lgruFbIKV7x() != YbFHcRkbaa8.MyUin) ? YbFHcRkbaa8.MyUin : YbFHcRkbaa8.RivalUin);
				uint num2 = num;
				Pet key = new Pet(num2, Fd7Hc2BE38T.GetValueOrDefault(num2));
				if (UVAHcN9TyxF.TryGetValue(key, out var value2))
				{
					aWwHckem2RQ[P_0] = (P_1.SkillId, P_2, 1, Math.Min(4, 2 + value2.twOuFnPlNRf.Where((int n) => n > 0).Sum() / 2));
				}
			}
			return true;
		}
		aWwHckem2RQ[P_0] = (value.Item1, P_2, value.Item3 + 1, value.Item4);
		return false;
	}

	private void VO9HcWJ8xJA(Pet P_0, RewindRoundState P_1, AttackResInfo P_2)
	{
		uint num = ((P_0.lgruFbIKV7x() == YbFHcRkbaa8.MyUin) ? YbFHcRkbaa8.RivalUin : YbFHcRkbaa8.MyUin);
		uint num2 = num;
		byte valueOrDefault = Fd7Hc2BE38T.GetValueOrDefault(num2);
		if (valueOrDefault != 0 && P_1.bSJuFh9aUAD != valueOrDefault && UVAHcN9TyxF.TryGetValue(new Pet(num2, valueOrDefault), out var value))
		{
			P_1.bSJuFh9aUAD = valueOrDefault;
			P_1.Jj7uFXvIgmx = (int[])value.twOuFnPlNRf.Clone();
			int[] array = P_1.UiruFCVIVhj.Select((Plan p) => (p.yyXuF579Ubj() < 2) ? 1 : 2).Distinct().ToArray();
			P_1.WuuuFREuu8I = array.Length != 1;
			SpiritState spiritState = gZkHcFT8dU5(new Pet(num2, valueOrDefault));
			if (spiritState != null && (spiritState.IntensifyLock & 0x20) == 0 && array.Length == 1)
			{
				P_1.Jj7uFXvIgmx[5] = array[0];
			}
		}
	}

	private static bool cmwHcqFYVWh(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Count > 0;
		}
		return true;
	}

	private static bool KnHHcvAuCwT(AttackResInfo P_0, AttackResInfo P_1)
	{
		if (P_0.OffenseId == P_1.OffenseId && P_0.OffenseIndex == P_1.OffenseIndex && P_0.SkillType == P_1.SkillType)
		{
			return P_0.SkillId == P_1.SkillId;
		}
		return false;
	}

	private void u7YHcB4EtG0(AttackResInfo P_0)
	{
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			string text = JsonSerializer.Serialize(new
			{
				P_0.OffenseId, P_0.OffenseIndex, P_0.SkillType, P_0.SkillId, attackAffect.Id, attackAffect.Index, attackAffect.IsPp, attackAffect.HpVar, attackAffect.ProVars, attackAffect.HasAllHp,
				attackAffect.AllSpiritsHp
			});
			int num = (dictionary[text] = dictionary.GetValueOrDefault(text) + 1);
			int value = num;
			if (!dcRHcAnCyTW.Add($"{value}:{text}"))
			{
				continue;
			}
			khlHcZDGNlo(new Pet(attackAffect.Id, attackAffect.Index), attackAffect.HpVar, attackAffect.ProVars, attackAffect.IsPp);
			if (!attackAffect.HasAllHp)
			{
				continue;
			}
			for (int i = 0; i < attackAffect.AllSpiritsHp.Count && i < 6; i++)
			{
				if (UVAHcN9TyxF.TryGetValue(new Pet(attackAffect.Id, (byte)(i + 1)), out var value2))
				{
					value2.JtDuFFcy2Ea = attackAffect.AllSpiritsHp[i];
					value2.dHRuF7vUTUT = true;
				}
			}
		}
	}

	private void xLEHcjJOOUt(BuffAffect P_0)
	{
		if (dcRHcAnCyTW.Add(JsonSerializer.Serialize(new
		{
			Kind = "buff",
			Id = P_0.Id,
			Index = P_0.Index,
			BuffId = P_0.BuffId,
			IsRemove = P_0.IsRemove,
			HpVar = P_0.HpVar,
			ProVars = P_0.ProVars
		})))
		{
			khlHcZDGNlo(new Pet(P_0.Id, P_0.Index), P_0.HpVar, P_0.ProVars);
		}
	}

	private void khlHcZDGNlo(Pet P_0, HpVar P_1, SpiritProps P_2, bool P_3 = false)
	{
		if (!UVAHcN9TyxF.TryGetValue(P_0, out var value))
		{
			return;
		}
		if (P_1.HitTimes > 0 || (!P_3 && (P_1.HpV != 0 || P_1.HpLeft > 0)))
		{
			value.JtDuFFcy2Ea = P_1.HpLeft;
			value.dHRuF7vUTUT = true;
		}
		int[] array = new int[8] { P_2.Pa, P_2.Pd, P_2.Ma, P_2.Md, P_2.Ve, P_2.Sp, P_2.Dp, P_2.Crit };
		if (R3AHcQkCL8a.TryGetValue(P_0, out var value2) && value2.UiruFCVIVhj.Any((Plan p) => p.DSCuFoQXjjc() && p.yyXuF579Ubj() > 0))
		{
			int num = array.Where((int n) => n < 0).Sum((int n) => -n);
			if (num > 0)
			{
				if (value2.UiruFCVIVhj.All((Plan p) => p.DSCuFoQXjjc() && p.yyXuF579Ubj() > 0))
				{
					value2.lmkuFQqY63w = Math.Min(300, value2.lmkuFQqY63w + 20 * num);
					for (int num2 = 0; num2 < array.Length; num2++)
					{
						if (array[num2] < 0 && value.twOuFnPlNRf[num2] + array[num2] <= ((num2 == 5) ? (-12) : (-6)))
						{
							value2.q2yuFND28Pl = true;
						}
					}
				}
				else
				{
					value2.q2yuFND28Pl = true;
				}
			}
		}
		for (int num3 = 0; num3 < 8; num3++)
		{
			value.twOuFnPlNRf[num3] = Math.Clamp(value.twOuFnPlNRf[num3] + array[num3], (num3 == 5) ? (-12) : (-6), 6);
		}
	}

	private void ocJHcUMwtjy(FightResult P_0)
	{
		RewindCounterSnapshot value = null;
		if (P_0.CombatResInfo == null || P_0.Spirit0Uid == P_0.Spirit1Uid)
		{
			return;
		}
		(uint, SpiritProps8)[] array = new(uint, SpiritProps8)[2]
		{
			(P_0.Spirit0Uid, P_0.Spirit0Base),
			(P_0.Spirit1Uid, P_0.Spirit1Base)
		};
		for (int i = 0; i < array.Length; i++)
		{
			var (num, spiritProps) = array[i];
			if (UVAHcN9TyxF.TryGetValue(new Pet(num, Fd7Hc2BE38T.GetValueOrDefault(num)), out value))
			{
				value.twOuFnPlNRf = new int[8] { spiritProps.Pa, spiritProps.Pd, spiritProps.Ma, spiritProps.Md, spiritProps.Ve, spiritProps.Sp, spiritProps.Dp, spiritProps.Crit };
			}
		}
	}

	private bool UvjHcmSwMDu()
	{
		bool flag = false;
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(YbFHcRkbaa8.MyUin, YbFHcRkbaa8.MySpirits),
			(YbFHcRkbaa8.RivalUin, YbFHcRkbaa8.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				if (UfBHc7lDNuK(item))
				{
					Pet p_2 = new Pet(p_, (byte)item.Index);
					RewindRoundState p_3 = cjDHca6gPPL(p_2, item);
					TalentDisplayMark talentDisplayMark = new TalentDisplayMark("shadow_rewind", rGmHchV7kjj(p_3), null, HoverOnly: true, FuqHcwejEXV(p_3));
					flag |= item.TalentDisplayMarks.GetValueOrDefault("shadow_rewind/self") != talentDisplayMark;
					item.TalentDisplayMarks["shadow_rewind/self"] = talentDisplayMark;
				}
				else
				{
					flag |= item.TalentDisplayMarks.Remove("shadow_rewind/self");
				}
			}
		}
		return flag;
	}

	private string JMsHct7Soaa(RewindRoundState P_0)
	{
		if (P_0.CuAuFqoHIq6 && !P_0.UiruFCVIVhj.All((Plan p) => !p.DSCuFoQXjjc() || p.yyXuF579Ubj() == 3))
		{
			if (P_0.UiruFCVIVhj.All((Plan p) => p.kpuuFOaTFYA()))
			{
				return "已回溯";
			}
			if (P_0.uyDuFZ8tOsp || P_0.UiruFCVIVhj.Any((Plan p) => !p.DSCuFoQXjjc() || p.kpuuFOaTFYA() || p.FdJuFxqhAUE() == 0))
			{
				return "";
			}
			uint num = Math.Max(Math.Max(XQ7HrbipcE0, Vb1HryV87H2), P_0.cV2uFWEj9F3);
			uint num2 = P_0.cV2uFWEj9F3 + 3;
			if (num < num2)
			{
				return $"回溯剩{num2 - num}回合";
			}
			return "可回溯";
		}
		return "";
	}

	private string FuqHcwejEXV(RewindRoundState P_0)
	{
		int[] p_ = ((IEnumerable<Plan>)P_0.UiruFCVIVhj).Select((Func<Plan, int>)((Plan p) => p.yyXuF579Ubj())).Distinct().ToArray();
		string text = JMsHct7Soaa(P_0);
		string text2 = ((text.Length > 0) ? (text + " · ") : "") + "湮影 " + PetSlotListFormatter.tXVgCTWAK91(p_, 3);
		int? num = P_0.MVFuF3ijDBy();
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			text2 += $" · 物攻增益 +{valueOrDefault}";
		}
		return text2;
	}

	private static string LFMHcC0yUIl(IEnumerable<int> P_0, int P_1)
	{
		int[] array = P_0.Distinct().Order().ToArray();
		return ((array.Length == 1) ? array[0].ToString() : ("可能为" + string.Join('、', array))) + "/" + P_1;
	}

	private string rGmHchV7kjj(RewindRoundState P_0)
	{
		StringBuilder stringBuilder = new StringBuilder("暗影回溯（按已观察动作推断）\n回溯次数：").Append(LFMHcC0yUIl(((IEnumerable<Plan>)P_0.UiruFCVIVhj).Select((Func<Plan, int>)((Plan p) => p.FdJuFxqhAUE())), 3)).Append("\n湮影：").Append(LFMHcC0yUIl(((IEnumerable<Plan>)P_0.UiruFCVIVhj).Select((Func<Plan, int>)((Plan p) => p.yyXuF579Ubj())), 3))
			.Append("\n回溯次数与湮影全局有效，换下保留。");
		if (P_0.UiruFCVIVhj.All((Plan p) => !p.DSCuFoQXjjc()))
		{
			stringBuilder.Append("\n本局血脉未启用或未携带啸月呼星，不触发暗影回溯。");
		}
		else if (P_0.UiruFCVIVhj.Any((Plan p) => !p.DSCuFoQXjjc()))
		{
			stringBuilder.Append("\n血脉或啸月呼星未公开，保留未启用候选。");
		}
		if (P_0.CuAuFqoHIq6)
		{
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(21, 2, stringBuilder2);
			handler.AppendLiteral("\n本次入场：第");
			handler.AppendFormatted(P_0.fxWuFIkZ4k1);
			handler.AppendLiteral("自然回合；从第");
			handler.AppendFormatted(P_0.cV2uFWEj9F3);
			handler.AppendLiteral("回合开始计时。");
			stringBuilder2.Append(ref handler);
			stringBuilder.Append("\n入场自然回合末记录：精力").Append((!P_0.AZruFv2G1tY) ? "待回合结束确认" : (P_0.CTTuFmaFJVn?.ToString() ?? "未知"));
			int[] kKtuFwBS89G = P_0.KKtuFwBS89G;
			if (kKtuFwBS89G != null)
			{
				stringBuilder.Append("；强化：").Append(aCvHcX1pVhJ(kKtuFwBS89G));
			}
			if (P_0.utQuFB5sB8m)
			{
				stringBuilder.Append(P_0.CnbuFj0wAE1 ? "\n第3回合主动用技前强化条件：已触发。" : "\n第3回合强化：是否启用待确认。");
			}
			stringBuilder.Append("\n本次回溯：").Append(P_0.UiruFCVIVhj.All((Plan p) => p.kpuuFOaTFYA()) ? "已用一次" : (P_0.UiruFCVIVhj.Any((Plan p) => p.kpuuFOaTFYA()) ? "是否已触发待确认" : "尚未观察到触发"));
		}
		else
		{
			stringBuilder.Append("\n本次未建立非首发入场计划（首发或已换下）。");
		}
		if (P_0.bSJuFh9aUAD > 0)
		{
			StringBuilder stringBuilder3 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler2 = new StringBuilder.AppendInterpolatedStringHandler(22, 1, stringBuilder3);
			handler2.AppendLiteral("\n砺爪记录：对方第");
			handler2.AppendFormatted(P_0.bSJuFh9aUAD);
			handler2.AppendLiteral("位（仅保存在自身记录中）。");
			stringBuilder3.Append(ref handler2);
			int[] jj7uFXvIgmx = P_0.Jj7uFXvIgmx;
			if (jj7uFXvIgmx != null)
			{
				stringBuilder.Append("\n记录强化：").Append(aCvHcX1pVhJ(jj7uFXvIgmx));
			}
			if (P_0.WuuuFREuu8I)
			{
				stringBuilder.Append("；其中命中等级待确认");
			}
		}
		stringBuilder.Append("\n").Append(JMsHct7Soaa(P_0));
		int? num = P_0.MVFuF3ijDBy();
		if (num.HasValue)
		{
			int valueOrDefault = num.GetValueOrDefault();
			StringBuilder stringBuilder4 = stringBuilder;
			StringBuilder.AppendInterpolatedStringHandler handler3 = new StringBuilder.AppendInterpolatedStringHandler(49, 1, stringBuilder4);
			handler3.AppendLiteral("\n啸月被动物攻能力值增益：+");
			handler3.AppendFormatted(valueOrDefault);
			handler3.AppendLiteral("，上限300，换下保留。\n强化每降低一级，计算伤害时的物攻增加20点。");
			stringBuilder4.Append(ref handler3);
		}
		if (P_0.uyDuFZ8tOsp)
		{
			stringBuilder.Append("\n缺少开局或中间回合，回溯读数保留候选。");
		}
		stringBuilder.Append("\n暮云额外耗PP沿用服务端状态；本模块不新增对手图案。");
		return stringBuilder.ToString();
	}

	private static string aCvHcX1pVhJ(int[] P_0)
	{
		CallbackScope53_0 CS_0024_003C_003E8__locals2 = new CallbackScope53_0();
		CS_0024_003C_003E8__locals2.KOnu7kxPEmv = new string[8] { "物攻", "物防", "魔攻", "魔防", "速度", "命中", "闪避", "暴击" };
		string[] array = (from p in P_0.Select((int n, int i) => (n: n, i: i))
			where p.n != 0
			select p).Select(delegate((int n, int i) p)
		{
			string obj = CS_0024_003C_003E8__locals2.KOnu7kxPEmv[p.i];
			string obj2 = ((p.n > 0) ? "+" : "");
			(int, int) tuple = p;
			return obj + obj2 + tuple.Item1;
		}).ToArray();
		if (array.Length != 0)
		{
			return string.Join('、', array);
		}
		return "全0";
	}

	static ShadowRewindMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
