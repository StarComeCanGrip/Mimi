using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class SkillBlindMechanics
{
	private enum SkillSelectionBasis
	{
		Current,
		Previous,
		Recent,
		RecentOrPrevious,
		Changes,
		PowerKind
	}

	private enum SkillBlindCondition
	{
		Hit,
		IceBench,
		FreezeImmune,
		ConfuseFailed,
		Damaged,
		TargetChange,
		PreviousChange,
		SpeedSix,
		ShieldBefore,
		WeatherBefore,
		HailBefore,
		Unobserved,
		Effect,
		SolidBelow
	}

	private sealed class Rule : IEquatable<Rule>
	{
		[CompilerGenerated]
		private int RZZun8ZlVG8;

		[CompilerGenerated]
		private SkillSelectionBasis jJNunOw8lXj;

		[CompilerGenerated]
		private SkillBlindCondition iTGunDhH7Hr;

		[CompilerGenerated]
		private bool U1munJrLotZ;

		[CompilerGenerated]
		private bool Rx7undnG1Lq;

		[CompilerGenerated]
		private int tRaunYxi7Wl;

		[CompilerGenerated]
		private Type qDNunbFbGAI
		{
			[CompilerGenerated]
			get
			{
				return typeof(Rule);
			}
		}

		public Rule(int P_0, SkillSelectionBasis P_1, SkillBlindCondition P_2, bool P_3 = false, bool P_4 = false, int P_5 = 0)
		{
			RZZun8ZlVG8 = P_0;
			jJNunOw8lXj = P_1;
			iTGunDhH7Hr = P_2;
			U1munJrLotZ = P_3;
			Rx7undnG1Lq = P_4;
			tRaunYxi7Wl = P_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public int vIOunymcXLY()
		{
			return RZZun8ZlVG8;
		}

		[SpecialName]
		[CompilerGenerated]
		public void qS2ung9whP2(int P_0)
		{
			RZZun8ZlVG8 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SkillSelectionBasis B3jun0QSHna()
		{
			return jJNunOw8lXj;
		}

		[SpecialName]
		[CompilerGenerated]
		public void KYBunEuqslS(SkillSelectionBasis P_0)
		{
			jJNunOw8lXj = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public SkillBlindCondition tCEunKv0hUm()
		{
			return iTGunDhH7Hr;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bfLunPwQryR(SkillBlindCondition P_0)
		{
			iTGunDhH7Hr = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool oKLun6MrBVU()
		{
			return U1munJrLotZ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void iYsunoGQLKB(bool P_0)
		{
			U1munJrLotZ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool CaCunSuGhBQ()
		{
			return Rx7undnG1Lq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void TD7unxDhmf1(bool P_0)
		{
			Rx7undnG1Lq = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int UMYunrwjinf()
		{
			return tRaunYxi7Wl;
		}

		[SpecialName]
		[CompilerGenerated]
		public void pZFun5EfswO(int P_0)
		{
			tRaunYxi7Wl = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Rule");
			stringBuilder.Append(" { ");
			if (q2iu7Ane8Lw(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool q2iu7Ane8Lw(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Uses = ");
			P_0.Append(vIOunymcXLY().ToString());
			P_0.Append(", Scope = ");
			P_0.Append(B3jun0QSHna().ToString());
			P_0.Append(", Trigger = ");
			P_0.Append(tCEunKv0hUm().ToString());
			P_0.Append(", BossLimited = ");
			P_0.Append(oKLun6MrBVU().ToString());
			P_0.Append(", FirstOnly = ");
			P_0.Append(CaCunSuGhBQ().ToString());
			P_0.Append(", Rounds = ");
			P_0.Append(UMYunrwjinf().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Rule? P_0, Rule? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Rule? P_0, Rule? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(qDNunbFbGAI) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(RZZun8ZlVG8)) * -1521134295 + EqualityComparer<SkillSelectionBasis>.Default.GetHashCode(jJNunOw8lXj)) * -1521134295 + EqualityComparer<SkillBlindCondition>.Default.GetHashCode(iTGunDhH7Hr)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(U1munJrLotZ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Rx7undnG1Lq)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(tRaunYxi7Wl);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Rule);
		}

		[CompilerGenerated]
		public bool Equals(Rule? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && qDNunbFbGAI == P_0.qDNunbFbGAI && EqualityComparer<int>.Default.Equals(RZZun8ZlVG8, P_0.RZZun8ZlVG8) && EqualityComparer<SkillSelectionBasis>.Default.Equals(jJNunOw8lXj, P_0.jJNunOw8lXj) && EqualityComparer<SkillBlindCondition>.Default.Equals(iTGunDhH7Hr, P_0.iTGunDhH7Hr) && EqualityComparer<bool>.Default.Equals(U1munJrLotZ, P_0.U1munJrLotZ) && EqualityComparer<bool>.Default.Equals(Rx7undnG1Lq, P_0.Rx7undnG1Lq))
				{
					return EqualityComparer<int>.Default.Equals(tRaunYxi7Wl, P_0.tRaunYxi7Wl);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Rule oTKu718emYZ()
		{
			return new Rule(this);
		}

		[CompilerGenerated]
		private Rule(Rule P_0)
		{
			RZZun8ZlVG8 = P_0.RZZun8ZlVG8;
			jJNunOw8lXj = P_0.jJNunOw8lXj;
			iTGunDhH7Hr = P_0.iTGunDhH7Hr;
			U1munJrLotZ = P_0.U1munJrLotZ;
			Rx7undnG1Lq = P_0.Rx7undnG1Lq;
			tRaunYxi7Wl = P_0.tRaunYxi7Wl;
		}

		[CompilerGenerated]
		public void Yopu7fbWtdO(out int P_0, out SkillSelectionBasis P_1, out SkillBlindCondition P_2, out bool P_3, out bool P_4, out int P_5)
		{
			P_0 = vIOunymcXLY();
			P_1 = B3jun0QSHna();
			P_2 = tCEunKv0hUm();
			P_3 = oKLun6MrBVU();
			P_4 = CaCunSuGhBQ();
			P_5 = UMYunrwjinf();
		}

		static Rule()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint jptunlaV35o = P_0;

		[CompilerGenerated]
		private byte qwrunIW36NB = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint zMlunFGoWpN()
		{
			return jptunlaV35o;
		}

		[SpecialName]
		[CompilerGenerated]
		public void fU4un70Zeyq(uint P_0)
		{
			jptunlaV35o = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte j4BunaBveDU()
		{
			return qwrunIW36NB;
		}

		[SpecialName]
		[CompilerGenerated]
		public void vJ2un3YGKCu(byte P_0)
		{
			qwrunIW36NB = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (nkVune9uSgK(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool nkVune9uSgK(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(zMlunFGoWpN().ToString());
			P_0.Append(", Index = ");
			P_0.Append(j4BunaBveDU().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(jptunlaV35o) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(qwrunIW36NB);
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
			if (EqualityComparer<uint>.Default.Equals(jptunlaV35o, P_0.jptunlaV35o))
			{
				return EqualityComparer<byte>.Default.Equals(qwrunIW36NB, P_0.qwrunIW36NB);
			}
			return false;
		}

		[CompilerGenerated]
		public void vsxunioyydw(out uint P_0, out byte P_1)
		{
			P_0 = zMlunFGoWpN();
			P_1 = j4BunaBveDU();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Use(uint P_0, uint P_1, bool P_2 = false) : IEquatable<Use>
	{
		[CompilerGenerated]
		private uint koyunXFcfN7 = P_0;

		[CompilerGenerated]
		private uint BjZunRrwnMA = P_1;

		[CompilerGenerated]
		private bool ReIunQfB26D = P_2;

		[SpecialName]
		[CompilerGenerated]
		public uint o0ounBaHHUG()
		{
			return koyunXFcfN7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void rOYunjXuq0t(uint P_0)
		{
			koyunXFcfN7 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint btpunUfWUyc()
		{
			return BjZunRrwnMA;
		}

		[SpecialName]
		[CompilerGenerated]
		public void dqFunmdT8uc(uint P_0)
		{
			BjZunRrwnMA = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool QTOunwyphV5()
		{
			return ReIunQfB26D;
		}

		[SpecialName]
		[CompilerGenerated]
		public void s2WunCQtUNP(bool P_0)
		{
			ReIunQfB26D = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Use");
			stringBuilder.Append(" { ");
			if (mGqunqNTntT(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool mGqunqNTntT(StringBuilder P_0)
		{
			P_0.Append("Round = ");
			P_0.Append(o0ounBaHHUG().ToString());
			P_0.Append(", Skill = ");
			P_0.Append(btpunUfWUyc().ToString());
			P_0.Append(", ActiveChange = ");
			P_0.Append(QTOunwyphV5().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Use P_0, Use P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Use P_0, Use P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<uint>.Default.GetHashCode(koyunXFcfN7) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(BjZunRrwnMA)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ReIunQfB26D);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Use)
			{
				return Equals((Use)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Use P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(koyunXFcfN7, P_0.koyunXFcfN7) && EqualityComparer<uint>.Default.Equals(BjZunRrwnMA, P_0.BjZunRrwnMA))
			{
				return EqualityComparer<bool>.Default.Equals(ReIunQfB26D, P_0.ReIunQfB26D);
			}
			return false;
		}

		[CompilerGenerated]
		public void N9RunvtAL2O(out uint P_0, out uint P_1, out bool P_2)
		{
			P_0 = o0ounBaHHUG();
			P_1 = btpunUfWUyc();
			P_2 = QTOunwyphV5();
		}

		static Use()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Pending : IEquatable<Pending>
	{
		[CompilerGenerated]
		private uint k61uaMjMxnh;

		[CompilerGenerated]
		private byte GlNuaSxiKiy;

		[CompilerGenerated]
		private uint AQouaxccyUc;

		[CompilerGenerated]
		private uint jGVuacaoDVm;

		[CompilerGenerated]
		private byte QT4uariNArI;

		[CompilerGenerated]
		private Type VjuunsOZwX1
		{
			[CompilerGenerated]
			get
			{
				return typeof(Pending);
			}
		}

		public Rule Rule { get; init; }

		public Pending(uint P_0, byte P_1, uint P_2, uint P_3, byte P_4, Rule P_5)
		{
			k61uaMjMxnh = P_0;
			GlNuaSxiKiy = P_1;
			AQouaxccyUc = P_2;
			jGVuacaoDVm = P_3;
			QT4uariNArI = P_4;
			this.Rule = P_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint i4GunTYnUYT()
		{
			return k61uaMjMxnh;
		}

		[SpecialName]
		[CompilerGenerated]
		public void e0punAMYFkp(uint P_0)
		{
			k61uaMjMxnh = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte x4Hunf6KTJV()
		{
			return GlNuaSxiKiy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void WCnunzwwByl(byte P_0)
		{
			GlNuaSxiKiy = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint YQ9uayWSO1J()
		{
			return AQouaxccyUc;
		}

		[SpecialName]
		[CompilerGenerated]
		public void uOcuagJHSkQ(uint P_0)
		{
			AQouaxccyUc = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint f2yua0kJHZL()
		{
			return jGVuacaoDVm;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xPDuaE6J7Vj(uint P_0)
		{
			jGVuacaoDVm = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte ifeuaKQyKKv()
		{
			return QT4uariNArI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bJiuaP1prmn(byte P_0)
		{
			QT4uariNArI = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pending");
			stringBuilder.Append(" { ");
			if (r6Mun24WFAA(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool r6Mun24WFAA(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("SourceUin = ");
			P_0.Append(i4GunTYnUYT().ToString());
			P_0.Append(", SourceIndex = ");
			P_0.Append(x4Hunf6KTJV().ToString());
			P_0.Append(", SourceSkill = ");
			P_0.Append(YQ9uayWSO1J().ToString());
			P_0.Append(", TargetUin = ");
			P_0.Append(f2yua0kJHZL().ToString());
			P_0.Append(", TargetIndex = ");
			P_0.Append(ifeuaKQyKKv().ToString());
			P_0.Append(", Rule = ");
			P_0.Append(Rule);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Pending? P_0, Pending? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Pending? P_0, Pending? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(VjuunsOZwX1) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(k61uaMjMxnh)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(GlNuaSxiKiy)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(AQouaxccyUc)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(jGVuacaoDVm)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(QT4uariNArI)) * -1521134295 + EqualityComparer<Rule>.Default.GetHashCode(this.Rule);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Pending);
		}

		[CompilerGenerated]
		public bool Equals(Pending? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && VjuunsOZwX1 == P_0.VjuunsOZwX1 && EqualityComparer<uint>.Default.Equals(k61uaMjMxnh, P_0.k61uaMjMxnh) && EqualityComparer<byte>.Default.Equals(GlNuaSxiKiy, P_0.GlNuaSxiKiy) && EqualityComparer<uint>.Default.Equals(AQouaxccyUc, P_0.AQouaxccyUc) && EqualityComparer<uint>.Default.Equals(jGVuacaoDVm, P_0.jGVuacaoDVm) && EqualityComparer<byte>.Default.Equals(QT4uariNArI, P_0.QT4uariNArI))
				{
					return EqualityComparer<Rule>.Default.Equals(this.Rule, P_0.Rule);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Pending tcfun9BZ1ad()
		{
			return new Pending(this);
		}

		[CompilerGenerated]
		private Pending(Pending P_0)
		{
			k61uaMjMxnh = P_0.k61uaMjMxnh;
			GlNuaSxiKiy = P_0.GlNuaSxiKiy;
			AQouaxccyUc = P_0.AQouaxccyUc;
			jGVuacaoDVm = P_0.jGVuacaoDVm;
			QT4uariNArI = P_0.QT4uariNArI;
			this.Rule = P_0.Rule;
		}

		[CompilerGenerated]
		public void TSXunkx3T1D(out uint P_0, out byte P_1, out uint P_2, out uint P_3, out byte P_4, out Rule P_5)
		{
			P_0 = i4GunTYnUYT();
			P_1 = x4Hunf6KTJV();
			P_2 = YQ9uayWSO1J();
			P_3 = f2yua0kJHZL();
			P_4 = ifeuaKQyKKv();
			P_5 = Rule;
		}

		static Pending()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class SkillBlindSourceState
	{
		public required Pending LkAua8yajZO;

		public readonly HashSet<uint> aFouaORiFlR;

		public SkillBlindSourceState()
		{
			aFouaORiFlR = new HashSet<uint>();
		}

		static SkillBlindSourceState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class SkillBlindObservation
	{
		public int UWAuaJfGEce;

		public int xcouadQ1Ffj;

		public int alOuaYT5X8D;

		public int[] gVLua4DUbKf;

		public readonly HashSet<byte> m2wuaevc8Re;

		public SkillBlindObservation()
		{
			gVLua4DUbKf = new int[8];
			m2wuaevc8Re = new HashSet<byte>();
		}

		static SkillBlindObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal sealed class PendingSkillBlindChanges
	{
		private readonly List<(int, Action<List<SkillBlindChangedEvent>>)> P9puanuABVt;

		internal readonly HashSet<(int, uint, byte, uint)> n0HuaamFOb4;

		internal readonly HashSet<(uint, byte, uint)> gLXua3yE2dv;

		internal void yiHuaFu1q6T(int P_0, Action<List<SkillBlindChangedEvent>> P_1)
		{
			P9puanuABVt.Add((P_0, P_1));
		}

		internal IReadOnlyList<SkillBlindChangedEvent> GyIua7EXD6L()
		{
			List<SkillBlindChangedEvent> list = new List<SkillBlindChangedEvent>();
			foreach (var item in P9puanuABVt.OrderBy<(int, Action<List<SkillBlindChangedEvent>>), int>(((int Order, Action<List<SkillBlindChangedEvent>> Apply) s) => s.Order))
			{
				item.Item2(list);
			}
			P9puanuABVt.Clear();
			return (from c in list
				group c by (Order: c.Order, OwnerUin: c.OwnerUin, Index: c.Index, SkillId: c.SkillId, Kind: c.Kind) into @group
				select @group.Last()).ToArray();
		}

		public PendingSkillBlindChanges()
		{
			P9puanuABVt = new List<(int, Action<List<SkillBlindChangedEvent>>)>();
			n0HuaamFOb4 = new HashSet<(int, uint, byte, uint)>();
			gLXua3yE2dv = new HashSet<(uint, byte, uint)>();
		}

		static PendingSkillBlindChanges()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope50_0
	{
		public SkillBlindMechanics HJpu3bjp7lr;

		public uint irbu3yRweJ7;

		public int v0Xu3gHxCpW;

		public uint tC7u3HLqLWl;

		public byte HZOu305nLcJ;

		public byte y9Zu3EUpxFp;

		static CallbackScope50_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope53_0
	{
		public SkillBlindMechanics yX0u3MY04PN;

		public FightResult QFWu3SQT2dE;

		public PendingSkillBlindChanges h8Su3xdMOE2;

		static CallbackScope53_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope53_1
	{
		public Pet SUpu3rwMf0G;

		public AttackResInfo diRu354p2MI;

		public int zVXu3LKXY4Z;

		public Use VIwu38wEmiP;

		public CallbackScope53_0 oiau3Oo5QFQ;

		static CallbackScope53_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope54_0
	{
		public Pet Frmu3JSAE4g;

		static CallbackScope54_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope57_0
	{
		public Pet SoUu3YfiwXs;

		public uint tiau34ItSuI;

		static CallbackScope57_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope58_0
	{
		public PendingSkillBlindChanges TIBu3iXbPeZ;

		public int odIu3FhWXmh;

		public Pet MZCu37iJwS0;

		public uint wP2u3nnj8D3;

		public int LC8u3aZSFZp;

		public SkillBlindMechanics X4fu33epn7D;

		public uint fTHu3VrYxjc;

		public CombatCatalog BRSu3lnwCvo;

		static CallbackScope58_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope59_0
	{
		public bool dCou3WHN3TN;

		public PendingSkillBlindChanges LmCu3qWsg7g;

		public uint GYqu3vk6l9n;

		public byte cwwu3BX9Whg;

		public uint Hk6u3jhm8CU;

		public SkillBlindMechanics cjvu3ZNXB4n;

		public Pet hAHu3UILsQ4;

		public int ct6u3mYNyEY;

		public uint CLsu3tuH8pA;

		public int QUIu3wOwGVD;

		public CombatCatalog I1ku3C8F5On;

		static CallbackScope59_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope64_0
	{
		public uint Vmwu3XFUrjU;

		public int GV6u3RISYJ2;

		static CallbackScope64_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope70_0
	{
		public SkillBlindMechanics WGAu39U75Dy;

		public Pending x8Uu3kqug4q;

		public uint Qpju3pcNJrr;

		public int emJu3sKrXYO;

		public CombatCatalog d0Uu3TOYVC6;

		public Pet jUMu3AUUcgl;

		public uint FTju315PXY0;

		static CallbackScope70_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope73_0
	{
		public AttackResInfo LsiuV0c6PEi;

		public Pet JV4uVEtsWeC;

		public SkillBlindObservation S2euVuvgoEK;

		public Pet i4FuVKjFtVN;

		public SkillBlindMechanics FSPuVPCUMgF;

		public CombatCatalog RGJuVGRRdnG;

		internal bool qgjuVg8yZ6Z(byte status)
		{
			CallbackScope73_1 CS_0024_003C_003E8__locals5 = new CallbackScope73_1();
			CS_0024_003C_003E8__locals5.XeOuVSZfNfy = this;
			CS_0024_003C_003E8__locals5.o7luVMiIWMi = status;
			return LsiuV0c6PEi.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals5.XeOuVSZfNfy.JV4uVEtsWeC.zMlunFGoWpN() && af.Index == CS_0024_003C_003E8__locals5.XeOuVSZfNfy.JV4uVEtsWeC.j4BunaBveDU() && af.ImmunityVars.Any((ImmunityInfo im) => im.TypeId == CS_0024_003C_003E8__locals5.o7luVMiIWMi));
		}

		internal bool vyTuVH9PGAT(byte status)
		{
			if (!qgjuVg8yZ6Z(status))
			{
				return S2euVuvgoEK.m2wuaevc8Re.Contains(status);
			}
			return true;
		}

		static CallbackScope73_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope73_1
	{
		public byte o7luVMiIWMi;

		public CallbackScope73_0 XeOuVSZfNfy;

		static CallbackScope73_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope73_2
	{
		public CombatSkill WBfuVrGFKlV;

		public CallbackScope73_0 UrvuV5XaenJ;

		static CallbackScope73_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope74_0
	{
		public Pet UFAuV8j4vVe;

		static CallbackScope74_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope75_0
	{
		public Pet mAduVDA8epe;

		static CallbackScope75_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope78_0
	{
		public Pet tpCuVdEopfK;

		static CallbackScope78_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly CombatModel BpSHrhLrIgO;

	private readonly SkillBlindStore ferHrXBLocO;

	private static readonly Dictionary<uint, Rule> f0jHrRqrWo1;

	private readonly Dictionary<Pet, SkillBlindObservation> r0vHrQIiAHd;

	private readonly Dictionary<Pet, Use> AKFHrNdsKbP;

	private readonly Dictionary<Pet, Use> iKiHr2g2nfj;

	private readonly HashSet<Pet> SB7Hr9hcRMC;

	private readonly Dictionary<(Pet, uint), (uint, int, int)> I2SHrkI3XZV;

	private readonly Dictionary<(Pet, uint), (uint, int)> CotHrpAXnaD;

	private readonly Dictionary<(Pet, uint), uint> n0IHrsRVJgA;

	private readonly Dictionary<(Pet, uint), int> TcjHrTPL9o4;

	private readonly Dictionary<(Pet, uint), Pet> xvYHrAHyeAn;

	private readonly Dictionary<int, (uint, byte, uint, int, bool)> EKVHr1E8EtQ;

	private readonly HashSet<(Pet, uint, uint)> uviHrf0kQMx;

	private readonly HashSet<(Pet, uint, int)> m2sHrzZCNk3;

	private readonly List<SkillCastEvent> tARH5bmZNJy;

	private readonly Dictionary<uint, AttackResInfo> nKxH5yl2aFA;

	private readonly HashSet<uint> OKAH5go4po3;

	private readonly HashSet<(Pet, uint)> r9mH5HmpJsS;

	private readonly HashSet<string> pPWH504CORY;

	private readonly HashSet<string> UdoH5EvK0cg;

	private readonly HashSet<string> E8mH5uQAvYx;

	private readonly List<Pending> GljH5KoCODq;

	private readonly List<SkillBlindSourceState> achH5PLC2r7;

	private readonly Dictionary<uint, byte> MpNH5G3t5B4;

	private readonly Dictionary<Pet, uint> Y4IH56LabMu;

	private readonly HashSet<(Pet, byte)> KvMH5oug0Xb;

	private readonly Dictionary<Pet, uint> kVsH5MmocM3;

	private uint ivfH5S92Vi2;

	private bool PoXH5xoJgQb;

	private int XmXH5cFs2M1;

	private readonly Dictionary<Pet, int> A2KH5rvBAek;

	private static readonly SpiritProps mgtH55pYln3;

	public SkillBlindMechanics(CombatModel model)
	{
		r0vHrQIiAHd = new Dictionary<Pet, SkillBlindObservation>();
		AKFHrNdsKbP = new Dictionary<Pet, Use>();
		iKiHr2g2nfj = new Dictionary<Pet, Use>();
		SB7Hr9hcRMC = new HashSet<Pet>();
		I2SHrkI3XZV = new Dictionary<(Pet, uint), (uint, int, int)>();
		CotHrpAXnaD = new Dictionary<(Pet, uint), (uint, int)>();
		n0IHrsRVJgA = new Dictionary<(Pet, uint), uint>();
		TcjHrTPL9o4 = new Dictionary<(Pet, uint), int>();
		xvYHrAHyeAn = new Dictionary<(Pet, uint), Pet>();
		EKVHr1E8EtQ = new Dictionary<int, (uint, byte, uint, int, bool)>();
		uviHrf0kQMx = new HashSet<(Pet, uint, uint)>();
		m2sHrzZCNk3 = new HashSet<(Pet, uint, int)>();
		tARH5bmZNJy = new List<SkillCastEvent>();
		nKxH5yl2aFA = new Dictionary<uint, AttackResInfo>();
		OKAH5go4po3 = new HashSet<uint>();
		r9mH5HmpJsS = new HashSet<(Pet, uint)>();
		pPWH504CORY = new HashSet<string>(StringComparer.Ordinal);
		UdoH5EvK0cg = new HashSet<string>(StringComparer.Ordinal);
		E8mH5uQAvYx = new HashSet<string>(StringComparer.Ordinal);
		GljH5KoCODq = new List<Pending>();
		achH5PLC2r7 = new List<SkillBlindSourceState>();
		MpNH5G3t5B4 = new Dictionary<uint, byte>();
		Y4IH56LabMu = new Dictionary<Pet, uint>();
		KvMH5oug0Xb = new HashSet<(Pet, byte)>();
		kVsH5MmocM3 = new Dictionary<Pet, uint>();
		A2KH5rvBAek = new Dictionary<Pet, int>();
		BpSHrhLrIgO = model;
		ferHrXBLocO = new SkillBlindStore(model);
	}

	internal int? mY1Hrrm2UWA(uint P_0, byte P_1, uint P_2, uint P_3)
	{
		(Pet, uint) key = (new Pet(P_0, P_1), P_2);
		if (n0IHrsRVJgA.ContainsKey(key) && CotHrpAXnaD.TryGetValue(key, out var value) && value.Item1 == P_3 && value.Item2 > 0 && TcjHrTPL9o4.TryGetValue(key, out var value2))
		{
			return Math.Max(0, value2 - value.Item2);
		}
		return null;
	}

	public void Reset()
	{
		ferHrXBLocO.Reset();
		r0vHrQIiAHd.Clear();
		AKFHrNdsKbP.Clear();
		iKiHr2g2nfj.Clear();
		SB7Hr9hcRMC.Clear();
		I2SHrkI3XZV.Clear();
		nKxH5yl2aFA.Clear();
		OKAH5go4po3.Clear();
		r9mH5HmpJsS.Clear();
		pPWH504CORY.Clear();
		UdoH5EvK0cg.Clear();
		E8mH5uQAvYx.Clear();
		GljH5KoCODq.Clear();
		achH5PLC2r7.Clear();
		MpNH5G3t5B4.Clear();
		Y4IH56LabMu.Clear();
		ivfH5S92Vi2 = 0u;
		XmXH5cFs2M1 = 0;
		PoXH5xoJgQb = false;
		A2KH5rvBAek.Clear();
		CotHrpAXnaD.Clear();
		n0IHrsRVJgA.Clear();
		TcjHrTPL9o4.Clear();
		EKVHr1E8EtQ.Clear();
		uviHrf0kQMx.Clear();
		xvYHrAHyeAn.Clear();
		m2sHrzZCNk3.Clear();
		KvMH5oug0Xb.Clear();
		kVsH5MmocM3.Clear();
		tARH5bmZNJy.Clear();
	}

	private SpiritState? NxhHr5x3xbx(uint P_0, byte P_1)
	{
		if (P_0 != BpSHrhLrIgO.MyUin)
		{
			if (P_0 != BpSHrhLrIgO.RivalUin)
			{
				return null;
			}
			return BattleState.Find(BpSHrhLrIgO.RivalSpirits, P_1);
		}
		return BattleState.Find(BpSHrhLrIgO.MySpirits, P_1);
	}

	private bool qpZHrLwVmLO(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != BpSHrhLrIgO.MyUin)
			{
				return P_0 == BpSHrhLrIgO.RivalUin;
			}
			return true;
		}
		return false;
	}

	private static SkillBlindObservation Snapshot(SpiritState sp)
	{
		SkillBlindObservation skillBlindObservation = new SkillBlindObservation
		{
			UWAuaJfGEce = sp.Hp,
			xcouadQ1Ffj = sp.MaxHp,
			alOuaYT5X8D = sp.Shield,
			gVLua4DUbKf = (int[])sp.Stages.Clone()
		};
		foreach (BuffInfo buff in sp.Buffs)
		{
			skillBlindObservation.m2wuaevc8Re.Add(buff.Id);
		}
		return skillBlindObservation;
	}

	private void vPkHr882mdX(uint P_0)
	{
		ivfH5S92Vi2 = P_0;
		OKAH5go4po3.Clear();
		nKxH5yl2aFA.Clear();
		r9mH5HmpJsS.Clear();
		pPWH504CORY.Clear();
		GljH5KoCODq.Clear();
		EKVHr1E8EtQ.Clear();
		uviHrf0kQMx.Clear();
		m2sHrzZCNk3.Clear();
		tARH5bmZNJy.Clear();
		UdoH5EvK0cg.Clear();
		E8mH5uQAvYx.Clear();
		iKiHr2g2nfj.Clear();
		KvMH5oug0Xb.Clear();
		foreach (KeyValuePair<Pet, Use> item in AKFHrNdsKbP)
		{
			iKiHr2g2nfj.Add(item.Key, item.Value);
		}
		SB7Hr9hcRMC.Clear();
		r0vHrQIiAHd.Clear();
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(BpSHrhLrIgO.MyUin, BpSHrhLrIgO.MySpirits),
			(BpSHrhLrIgO.RivalUin, BpSHrhLrIgO.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item2 in tuple.Item2)
			{
				r0vHrQIiAHd[new Pet(p_, (byte)item2.Index)] = Snapshot(item2);
			}
		}
		MpNH5G3t5B4[BpSHrhLrIgO.MyUin] = (byte)BpSHrhLrIgO.MyActiveIndex;
		MpNH5G3t5B4[BpSHrhLrIgO.RivalUin] = (byte)BpSHrhLrIgO.RivalActiveIndex;
		XmXH5cFs2M1 = ((BpSHrhLrIgO.State.WeatherEndRound > P_0) ? BpSHrhLrIgO.State.WeatherId : 0);
		A2KH5rvBAek.Clear();
	}

	private void KxEHrOhKro8(uint P_0, byte P_1, uint P_2, int P_3, PendingSkillBlindChanges P_4)
	{
		CallbackScope50_0 CS_0024_003C_003E8__locals43 = new CallbackScope50_0();
		CS_0024_003C_003E8__locals43.HJpu3bjp7lr = this;
		CS_0024_003C_003E8__locals43.irbu3yRweJ7 = P_2;
		CS_0024_003C_003E8__locals43.v0Xu3gHxCpW = P_3;
		CS_0024_003C_003E8__locals43.tC7u3HLqLWl = P_0;
		CS_0024_003C_003E8__locals43.y9Zu3EUpxFp = P_1;
		bool flag = !qpZHrLwVmLO(CS_0024_003C_003E8__locals43.tC7u3HLqLWl);
		if (!flag)
		{
			bool flag2 = ((CS_0024_003C_003E8__locals43.y9Zu3EUpxFp < 1 || CS_0024_003C_003E8__locals43.y9Zu3EUpxFp > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = NxhHr5x3xbx(CS_0024_003C_003E8__locals43.tC7u3HLqLWl, CS_0024_003C_003E8__locals43.y9Zu3EUpxFp);
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals43.HZOu305nLcJ = MpNH5G3t5B4.GetValueOrDefault(CS_0024_003C_003E8__locals43.tC7u3HLqLWl);
		if (CS_0024_003C_003E8__locals43.HZOu305nLcJ != 0 && CS_0024_003C_003E8__locals43.HZOu305nLcJ != CS_0024_003C_003E8__locals43.y9Zu3EUpxFp)
		{
			Y4IH56LabMu[new Pet(CS_0024_003C_003E8__locals43.tC7u3HLqLWl, CS_0024_003C_003E8__locals43.HZOu305nLcJ)] = Math.Max(ivfH5S92Vi2, BpSHrhLrIgO.Round) + 1;
			P_4.yiHuaFu1q6T(CS_0024_003C_003E8__locals43.v0Xu3gHxCpW, delegate(List<SkillBlindChangedEvent> changes)
			{
				changes.AddRange(CS_0024_003C_003E8__locals43.HJpu3bjp7lr.ferHrXBLocO.OnSwitch(CS_0024_003C_003E8__locals43.irbu3yRweJ7, CS_0024_003C_003E8__locals43.v0Xu3gHxCpW, CS_0024_003C_003E8__locals43.tC7u3HLqLWl, CS_0024_003C_003E8__locals43.HZOu305nLcJ, CS_0024_003C_003E8__locals43.y9Zu3EUpxFp));
			});
			if (r0vHrQIiAHd.TryGetValue(new Pet(CS_0024_003C_003E8__locals43.tC7u3HLqLWl, CS_0024_003C_003E8__locals43.HZOu305nLcJ), out var value))
			{
				value.alOuaYT5X8D = 0;
				value.m2wuaevc8Re.Remove(10);
			}
			(Pet, uint)[] array = I2SHrkI3XZV.Keys.Where<(Pet, uint)>(((Pet Pet, uint Skill) k) => k.Pet.zMlunFGoWpN() == CS_0024_003C_003E8__locals43.tC7u3HLqLWl && k.Pet.j4BunaBveDU() == CS_0024_003C_003E8__locals43.HZOu305nLcJ).ToArray();
			(Pet, uint)[] array2 = array;
			foreach ((Pet, uint) key in array2)
			{
				I2SHrkI3XZV.Remove(key);
			}
			array = CotHrpAXnaD.Keys.Where<(Pet, uint)>(((Pet Pet, uint Skill) k) => k.Pet.zMlunFGoWpN() == CS_0024_003C_003E8__locals43.tC7u3HLqLWl && k.Pet.j4BunaBveDU() == CS_0024_003C_003E8__locals43.HZOu305nLcJ).ToArray();
			(Pet, uint)[] array3 = array;
			foreach ((Pet, uint) key2 in array3)
			{
				CotHrpAXnaD.Remove(key2);
			}
			array = n0IHrsRVJgA.Keys.Where<(Pet, uint)>(((Pet Pet, uint Skill) k) => k.Pet.zMlunFGoWpN() == CS_0024_003C_003E8__locals43.tC7u3HLqLWl && k.Pet.j4BunaBveDU() == CS_0024_003C_003E8__locals43.HZOu305nLcJ).ToArray();
			(Pet, uint)[] array4 = array;
			foreach ((Pet, uint) key3 in array4)
			{
				n0IHrsRVJgA.Remove(key3);
			}
			array = TcjHrTPL9o4.Keys.Where<(Pet, uint)>(((Pet Pet, uint Skill) k) => k.Pet.zMlunFGoWpN() == CS_0024_003C_003E8__locals43.tC7u3HLqLWl && k.Pet.j4BunaBveDU() == CS_0024_003C_003E8__locals43.HZOu305nLcJ).ToArray();
			(Pet, uint)[] array5 = array;
			foreach ((Pet, uint) key4 in array5)
			{
				TcjHrTPL9o4.Remove(key4);
			}
			array = xvYHrAHyeAn.Keys.Where<(Pet, uint)>(((Pet Pet, uint Skill) k) => (k.Pet.zMlunFGoWpN() == CS_0024_003C_003E8__locals43.tC7u3HLqLWl && k.Pet.j4BunaBveDU() == CS_0024_003C_003E8__locals43.HZOu305nLcJ) || (k.Skill == 2436 && CS_0024_003C_003E8__locals43.HJpu3bjp7lr.xvYHrAHyeAn[k] == new Pet(CS_0024_003C_003E8__locals43.tC7u3HLqLWl, CS_0024_003C_003E8__locals43.HZOu305nLcJ))).ToArray();
			(Pet, uint)[] array6 = array;
			foreach ((Pet, uint) key5 in array6)
			{
				xvYHrAHyeAn.Remove(key5);
				n0IHrsRVJgA.Remove(key5);
				TcjHrTPL9o4.Remove(key5);
				CotHrpAXnaD.Remove(key5);
			}
		}
		MpNH5G3t5B4[CS_0024_003C_003E8__locals43.tC7u3HLqLWl] = CS_0024_003C_003E8__locals43.y9Zu3EUpxFp;
		Y4IH56LabMu.Remove(new Pet(CS_0024_003C_003E8__locals43.tC7u3HLqLWl, CS_0024_003C_003E8__locals43.y9Zu3EUpxFp));
	}

	public IReadOnlyList<SkillBlindChangedEvent> OnReplace(ReplaceSpirit change, uint round)
	{
		PendingSkillBlindChanges pendingSkillBlindChanges = new PendingSkillBlindChanges();
		if (!MpNH5G3t5B4.ContainsKey(change.Id))
		{
			MpNH5G3t5B4[change.Id] = change.OldIndex;
		}
		KxEHrOhKro8(change.Id, change.NewIndex, round, 0, pendingSkillBlindChanges);
		return pendingSkillBlindChanges.GyIua7EXD6L();
	}

	public IReadOnlyList<SkillBlindChangedEvent> ObserveRound(FightResult result, CombatCatalog? catalog, Action<string>? trace = null)
	{
		return KyKHrD9BNR8(result, catalog, trace).GyIua7EXD6L();
	}

	internal PendingSkillBlindChanges KyKHrD9BNR8(FightResult P_0, CombatCatalog? catalog, Action<string>? trace, SkillEffectEvidenceTracker? control = null)
	{
		Pending[] array = null;
		Pending pending = null;
		(uint, int, int) tuple = default((uint, int, int));
		(Pet, uint) key = default((Pet, uint));
		KeyValuePair<(Pet, uint), (uint, int, int)>[] array2 = null;
		KeyValuePair<(Pet, uint), (uint, int)>[] array3 = null;
		KeyValuePair<(Pet, uint), (uint, int, int)> keyValuePair = default(KeyValuePair<(Pet, uint), (uint, int, int)>);
		(Pet, uint) key2 = default((Pet, uint));
		(uint, int, int) value = default((uint, int, int));
		int num = 0;
		HashSet<Pet> hashSet = null;
		List<FightBlock>.Enumerator enumerator = default(List<FightBlock>.Enumerator);
		(Pet, uint) key3 = default((Pet, uint));
		uint value2 = 0u;
		SkillBlindObservation skillBlindObservation = null;
		Pet key4 = default(Pet);
		KeyValuePair<(Pet, uint), Pet>[] array4 = null;
		(Pet, uint) key5 = default((Pet, uint));
		KeyValuePair<(Pet, uint), Pet> keyValuePair2 = default(KeyValuePair<(Pet, uint), Pet>);
		(uint, int) tuple2 = default((uint, int));
		uint value3 = 0u;
		Rule value4 = null;
		uint value5 = 0u;
		(uint, int) value6 = default((uint, int));
		while (true)
		{
			CallbackScope53_0 CS_0024_003C_003E8__locals173 = new CallbackScope53_0();
			while (true)
			{
				CS_0024_003C_003E8__locals173.yX0u3MY04PN = this;
				while (true)
				{
					CS_0024_003C_003E8__locals173.QFWu3SQT2dE = P_0;
					while (true)
					{
						IL_21ff:
						CS_0024_003C_003E8__locals173.h8Su3xdMOE2 = new PendingSkillBlindChanges();
						while (true)
						{
							IL_0108:
							if (CS_0024_003C_003E8__locals173.QFWu3SQT2dE.Round >= BpSHrhLrIgO.Round)
							{
								while (CS_0024_003C_003E8__locals173.QFWu3SQT2dE.Round >= ivfH5S92Vi2)
								{
									tARH5bmZNJy.Clear();
									while (true)
									{
										IL_0147:
										if (CS_0024_003C_003E8__locals173.QFWu3SQT2dE.Round > ivfH5S92Vi2)
										{
											goto IL_016d;
										}
										goto IL_0193;
										IL_0193:
										while (true)
										{
											IL_0193_2:
											if (!PoXH5xoJgQb)
											{
												goto IL_01d1;
											}
											goto IL_01a6;
											IL_01a6:
											if (CS_0024_003C_003E8__locals173.QFWu3SQT2dE.Round != ivfH5S92Vi2 + 1)
											{
												goto IL_01d1;
											}
											goto IL_0422;
											IL_0422:
											array2 = I2SHrkI3XZV.ToArray();
											int num2 = 0;
											goto IL_0434;
											IL_0434:
											int num3;
											if (num2 >= array2.Length)
											{
												array3 = CotHrpAXnaD.ToArray();
												num3 = 30;
												goto IL_0531;
											}
											goto IL_045d;
											IL_04b0:
											num2 = 0;
											goto IL_04b5;
											IL_0531:
											int num4 = num3;
											while (true)
											{
												switch (num4)
												{
												case 7:
													break;
												case 45:
													goto IL_0108;
												case 33:
													goto IL_0147;
												case 32:
													goto IL_016d;
												case 22:
													goto IL_0193_2;
												case 10:
													goto IL_01a6;
												case 46:
													goto IL_01d1;
												case 19:
													goto IL_03cf;
												case 3:
													goto IL_03e1;
												default:
													goto IL_0422;
												case 16:
												case 23:
													goto IL_0434;
												case 0:
													goto IL_045d;
												case 37:
													goto IL_046a;
												case 41:
													goto IL_0476;
												case 35:
													goto IL_047c;
												case 4:
													goto IL_048c;
												case 1:
													goto IL_04b0;
												case 18:
												case 38:
													goto IL_04b5;
												case 50:
													goto IL_04f8;
												case 25:
													if (n0IHrsRVJgA.TryGetValue(key3, out value2))
													{
														goto case 13;
													}
													goto case 6;
												case 17:
													skillBlindObservation = r0vHrQIiAHd.GetValueOrDefault(key4);
													goto case 12;
												case 34:
												case 36:
													if (num2 < array4.Length)
													{
														goto case 2;
													}
													goto IL_2173;
												case 5:
													if (key5.Item2 == 2436)
													{
														goto case 17;
													}
													goto case 31;
												case 14:
													if (skillBlindObservation.UWAuaJfGEce != 0)
													{
														goto case 31;
													}
													goto case 29;
												case 30:
													num2 = 0;
													goto case 28;
												case 2:
												case 44:
													keyValuePair2 = array4[num2];
													goto case 26;
												case 51:
													if (tuple2.Item1 + 1 == ivfH5S92Vi2 && tuple2.Item2 < TcjHrTPL9o4.GetValueOrDefault(key3))
													{
														goto case 25;
													}
													goto case 6;
												case 31:
													num2++;
													goto case 34;
												case 13:
													n0IHrsRVJgA[key3] = value2 + 1;
													goto case 11;
												case 52:
													I2SHrkI3XZV.Remove(key5);
													goto case 31;
												case 49:
													if (!PoXH5xoJgQb)
													{
														goto IL_2173;
													}
													goto case 8;
												case 60:
													try
													{
														while (enumerator.MoveNext())
														{
															FightBlock current = enumerator.Current;
															CallbackScope53_1 CS_0024_003C_003E8__locals181 = new CallbackScope53_1();
															CS_0024_003C_003E8__locals181.oiau3Oo5QFQ = CS_0024_003C_003E8__locals173;
															if (!(current.Value is BuffAffect buffAffect))
															{
																object value7 = current.Value;
																CS_0024_003C_003E8__locals181.diRu354p2MI = value7 as AttackResInfo;
																if (CS_0024_003C_003E8__locals181.diRu354p2MI == null)
																{
																	continue;
																}
																num++;
																if (!qpZHrLwVmLO(CS_0024_003C_003E8__locals181.diRu354p2MI.OffenseId) || !pPWH504CORY.Add(JsonSerializer.Serialize(CS_0024_003C_003E8__locals181.diRu354p2MI)) || (CS_0024_003C_003E8__locals181.diRu354p2MI.SkillType != 2 && Y4IH56LabMu.TryGetValue(new Pet(CS_0024_003C_003E8__locals181.diRu354p2MI.OffenseId, CS_0024_003C_003E8__locals181.diRu354p2MI.OffenseIndex), out value5) && value5 >= CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round && MpNH5G3t5B4.GetValueOrDefault(CS_0024_003C_003E8__locals181.diRu354p2MI.OffenseId) != CS_0024_003C_003E8__locals181.diRu354p2MI.OffenseIndex))
																{
																	continue;
																}
																uint skillId;
																if (CS_0024_003C_003E8__locals181.diRu354p2MI.SkillType != 2)
																{
																	KxEHrOhKro8(CS_0024_003C_003E8__locals181.diRu354p2MI.OffenseId, CS_0024_003C_003E8__locals181.diRu354p2MI.OffenseIndex, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round, num, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.h8Su3xdMOE2);
																}
																else
																{
																	skillId = CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId;
																	if (skillId >= 1 && skillId <= 6)
																	{
																		KxEHrOhKro8(CS_0024_003C_003E8__locals181.diRu354p2MI.OffenseId, (byte)CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round, num, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.h8Su3xdMOE2);
																	}
																}
																if (qpZHrLwVmLO(CS_0024_003C_003E8__locals181.diRu354p2MI.DefenseId) && (!Y4IH56LabMu.TryGetValue(new Pet(CS_0024_003C_003E8__locals181.diRu354p2MI.DefenseId, CS_0024_003C_003E8__locals181.diRu354p2MI.DefenseIndex), out var value8) || value8 < CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round || MpNH5G3t5B4.GetValueOrDefault(CS_0024_003C_003E8__locals181.diRu354p2MI.DefenseId) == CS_0024_003C_003E8__locals181.diRu354p2MI.DefenseIndex))
																{
																	KxEHrOhKro8(CS_0024_003C_003E8__locals181.diRu354p2MI.DefenseId, CS_0024_003C_003E8__locals181.diRu354p2MI.DefenseIndex, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round, num, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.h8Su3xdMOE2);
																}
																AttackResInfo value9;
																bool flag = nKxH5yl2aFA.TryGetValue(CS_0024_003C_003E8__locals181.diRu354p2MI.OffenseId, out value9) && UHUHraseXkA(value9, CS_0024_003C_003E8__locals181.diRu354p2MI);
																CS_0024_003C_003E8__locals181.SUpu3rwMf0G = new Pet(CS_0024_003C_003E8__locals181.diRu354p2MI.OffenseId, CS_0024_003C_003E8__locals181.diRu354p2MI.OffenseIndex);
																if (flag && CS_0024_003C_003E8__locals181.diRu354p2MI != null && CS_0024_003C_003E8__locals181.diRu354p2MI.SkillType == 1 && CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId == 3677 && (QOFHrnrexco(CS_0024_003C_003E8__locals181.diRu354p2MI) || CS_0024_003C_003E8__locals181.diRu354p2MI.Weather != 0))
																{
																	A2KH5rvBAek.TryAdd(CS_0024_003C_003E8__locals181.SUpu3rwMf0G, XmXH5cFs2M1);
																}
																int num5;
																if (CS_0024_003C_003E8__locals181.diRu354p2MI.SkillType != 1 || CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId == 0)
																{
																	num5 = 0;
																}
																else
																{
																	SpiritState spiritState = NxhHr5x3xbx(CS_0024_003C_003E8__locals181.SUpu3rwMf0G.zMlunFGoWpN(), CS_0024_003C_003E8__locals181.SUpu3rwMf0G.j4BunaBveDU());
																	num5 = ((spiritState != null) ? ((spiritState.Id != 0) ? 1 : 0) : 0);
																}
																bool flag2 = (byte)(num5 & (flag ? 1 : 0)) != 0;
																bool flag3;
																if (flag2)
																{
																	skillId = CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId;
																	flag3 = ((skillId == 2436 || skillId == 3351) ? true : false);
																	flag2 = (flag3 ? tZSHr7y1LoE(CS_0024_003C_003E8__locals181.diRu354p2MI) : QOFHrnrexco(CS_0024_003C_003E8__locals181.diRu354p2MI));
																}
																int num6 = (flag2 ? (OKAH5go4po3.Add(CS_0024_003C_003E8__locals181.diRu354p2MI.OffenseId) ? 1 : 0) : 0);
																bool flag4 = (byte)num6 != 0;
																int num7 = (flag4 ? gIDHrjMjxhu(CS_0024_003C_003E8__locals181.diRu354p2MI, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round, catalog) : 0);
																int num8 = num7;
																skillId = CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId;
																flag2 = ((skillId == 2436 || skillId == 3351) ? true : false);
																flag3 = flag2;
																if (flag3)
																{
																	byte skillType = CS_0024_003C_003E8__locals181.diRu354p2MI.SkillType;
																	bool flag5 = ((skillType == 1 || skillType == 5) ? true : false);
																	flag3 = flag5;
																}
																if (flag3)
																{
																	SpiritState spiritState = NxhHr5x3xbx(CS_0024_003C_003E8__locals181.SUpu3rwMf0G.zMlunFGoWpN(), CS_0024_003C_003E8__locals181.SUpu3rwMf0G.j4BunaBveDU());
																	if (spiritState != null && spiritState.Id != 0)
																	{
																		skillBlindObservation = r0vHrQIiAHd.GetValueOrDefault(CS_0024_003C_003E8__locals181.SUpu3rwMf0G);
																		if (skillBlindObservation != null && skillBlindObservation.UWAuaJfGEce > 0 && (tZSHr7y1LoE(CS_0024_003C_003E8__locals181.diRu354p2MI) || (CS_0024_003C_003E8__locals181.diRu354p2MI.SkillType == 5 && CS_0024_003C_003E8__locals181.diRu354p2MI.AttackAffects.Count == 0 && n0IHrsRVJgA.TryGetValue((CS_0024_003C_003E8__locals181.SUpu3rwMf0G, CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId), out value3) && (CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId != 2436 || xvYHrAHyeAn.GetValueOrDefault((CS_0024_003C_003E8__locals181.SUpu3rwMf0G, CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId)) == new Pet(CS_0024_003C_003E8__locals181.diRu354p2MI.DefenseId, CS_0024_003C_003E8__locals181.diRu354p2MI.DefenseIndex)) && CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round >= value3 && CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round - value3 < (uint)((CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId == 2436) ? 4 : TcjHrTPL9o4.GetValueOrDefault((CS_0024_003C_003E8__locals181.SUpu3rwMf0G, CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId), 3)))))
																		{
																			qjtHrJkBXxZ(CS_0024_003C_003E8__locals181.diRu354p2MI, CS_0024_003C_003E8__locals181.SUpu3rwMf0G, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round, num, flag4, num8, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.h8Su3xdMOE2, catalog, control);
																		}
																	}
																}
																skillId = CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId;
																if ((skillId != 0 && skillId != 2436 && skillId != 3351) || 1 == 0)
																{
																	FightSettlementContext wi2gqyHa9Yj = CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.wi2gqyHa9Yj;
																	if (wi2gqyHa9Yj == null || wi2gqyHa9Yj.xrRgUqoOviR(num, CS_0024_003C_003E8__locals181.SUpu3rwMf0G.zMlunFGoWpN(), CS_0024_003C_003E8__locals181.SUpu3rwMf0G.j4BunaBveDU(), CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId))
																	{
																		if (flag4)
																		{
																			NpPHrYvTVwy(CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.h8Su3xdMOE2, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round, num, CS_0024_003C_003E8__locals181.SUpu3rwMf0G, CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId, catalog, (num8 > 1) ? num8 : 0);
																		}
																		else
																		{
																			byte skillType = CS_0024_003C_003E8__locals181.diRu354p2MI.SkillType;
																			flag3 = ((skillType == 1 || skillType == 5) ? true : false);
																			if (flag3 && value9?.SkillId != CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId)
																			{
																				skillBlindObservation = r0vHrQIiAHd.GetValueOrDefault(CS_0024_003C_003E8__locals181.SUpu3rwMf0G);
																				if (skillBlindObservation != null && skillBlindObservation.UWAuaJfGEce > 0 && (CS_0024_003C_003E8__locals181.diRu354p2MI.IsMiss || CS_0024_003C_003E8__locals181.diRu354p2MI.AttackAffects.Any((AttackAffect f) => f.HpVar.HitTimes > 0 || f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0 || f.ProVars != mgtH55pYln3)))
																				{
																					NpPHrYvTVwy(CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.h8Su3xdMOE2, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round, num, CS_0024_003C_003E8__locals181.SUpu3rwMf0G, CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId, catalog, -1);
																				}
																			}
																		}
																	}
																}
																flag3 = CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId == 2950;
																if (flag3)
																{
																	byte skillType = CS_0024_003C_003E8__locals181.diRu354p2MI.SkillType;
																	flag2 = ((skillType == 1 || skillType == 5) ? true : false);
																	flag3 = flag2;
																}
																bool flag6 = flag3 && !CS_0024_003C_003E8__locals181.diRu354p2MI.IsMiss && CS_0024_003C_003E8__locals181.diRu354p2MI.AttackAffects.Count > 0 && WM9HrBLoQ6b(CS_0024_003C_003E8__locals181.SUpu3rwMf0G, CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round);
																uint num9 = ((CS_0024_003C_003E8__locals181.SUpu3rwMf0G.zMlunFGoWpN() == BpSHrhLrIgO.MyUin) ? BpSHrhLrIgO.RivalUin : BpSHrhLrIgO.MyUin);
																uint num10 = num9;
																Pet pet = new Pet(num10, MpNH5G3t5B4.GetValueOrDefault(num10));
																uint value10;
																int num11 = ((CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId == 3641 && kVsH5MmocM3.TryGetValue(CS_0024_003C_003E8__locals181.SUpu3rwMf0G, out value10)) ? ((CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round <= value10) ? 1 : 0) : 0);
																bool flag7 = (byte)num11 != 0;
																if (!flag7 && flag4 && CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId == 3641 && num8 == 1 && tCkHrqqWF3D(CS_0024_003C_003E8__locals181.diRu354p2MI, pet) >= 200)
																{
																	kVsH5MmocM3[CS_0024_003C_003E8__locals181.SUpu3rwMf0G] = CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round + 3;
																}
																if ((flag4 || flag6) && !flag7 && f0jHrRqrWo1.TryGetValue(CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId, out value4) && (!value4.CaCunSuGhBQ() || num8 == 1) && r9mH5HmpJsS.Add((CS_0024_003C_003E8__locals181.SUpu3rwMf0G, CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId)))
																{
																	Pet pet2 = pet;
																	int num12;
																	if (value4.tCEunKv0hUm() != SkillBlindCondition.TargetChange || X5WHrFVHCJQ(pet2) != 0)
																	{
																		num12 = 0;
																	}
																	else
																	{
																		Rule rule = value4.oTKu718emYZ();
																		rule.bfLunPwQryR(SkillBlindCondition.Hit);
																		num12 = (Ve7HrI832Ly(rule, CS_0024_003C_003E8__locals181.diRu354p2MI, CS_0024_003C_003E8__locals181.SUpu3rwMf0G, pet2, hashSet, catalog) ? 1 : 0);
																	}
																	bool flag8 = (byte)num12 != 0;
																	if (!flag8 && !Ve7HrI832Ly(value4, CS_0024_003C_003E8__locals181.diRu354p2MI, CS_0024_003C_003E8__locals181.SUpu3rwMf0G, pet2, hashSet, catalog))
																	{
																		trace?.Invoke($"skill-blind not-confirmed round={CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round} source={CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId} caster={CS_0024_003C_003E8__locals181.SUpu3rwMf0G.j4BunaBveDU()}");
																	}
																	else
																	{
																		Pending pending2 = new Pending(CS_0024_003C_003E8__locals181.SUpu3rwMf0G.zMlunFGoWpN(), CS_0024_003C_003E8__locals181.SUpu3rwMf0G.j4BunaBveDU(), CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId, pet2.zMlunFGoWpN(), pet2.j4BunaBveDU(), value4);
																		bool flag9 = !flag8 && mEWHr3luT8l(pending2, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round, num, catalog, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.h8Su3xdMOE2);
																		if (flag8)
																		{
																			GljH5KoCODq.Add(pending2);
																		}
																		else if (!flag9)
																		{
																			if (value4.B3jun0QSHna() != SkillSelectionBasis.Current)
																			{
																				trace?.Invoke($"skill-blind no-target round={CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round} source={CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId} caster={CS_0024_003C_003E8__locals181.SUpu3rwMf0G.j4BunaBveDU()}");
																			}
																			else if (value4.UMYunrwjinf() != 0)
																			{
																				trace?.Invoke($"skill-blind no-target round={CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round} source={CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId} caster={CS_0024_003C_003E8__locals181.SUpu3rwMf0G.j4BunaBveDU()}");
																			}
																			else
																			{
																				GljH5KoCODq.Add(pending2);
																			}
																		}
																	}
																}
																if (flag4)
																{
																	CS_0024_003C_003E8__locals181.VIwu38wEmiP = new Use(CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round, CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId);
																	AKFHrNdsKbP[CS_0024_003C_003E8__locals181.SUpu3rwMf0G] = CS_0024_003C_003E8__locals181.VIwu38wEmiP;
																	CS_0024_003C_003E8__locals181.zVXu3LKXY4Z = num;
																	if (num8 == 1 && catalog != null && catalog.Skill(CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId)?.DamageType == 3 && !EKVHr1E8EtQ.GetValueOrDefault(CS_0024_003C_003E8__locals181.zVXu3LKXY4Z).Item5)
																	{
																		FightSettlementContext wi2gqyHa9Yj2 = CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.wi2gqyHa9Yj;
																		if (wi2gqyHa9Yj2 == null || wi2gqyHa9Yj2.xrRgUqoOviR(CS_0024_003C_003E8__locals181.zVXu3LKXY4Z, CS_0024_003C_003E8__locals181.SUpu3rwMf0G.zMlunFGoWpN(), CS_0024_003C_003E8__locals181.SUpu3rwMf0G.j4BunaBveDU(), CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId))
																		{
																			CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.h8Su3xdMOE2.yiHuaFu1q6T(CS_0024_003C_003E8__locals181.zVXu3LKXY4Z, delegate
																			{
																				if (!CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.h8Su3xdMOE2.n0HuaamFOb4.Contains((CS_0024_003C_003E8__locals181.zVXu3LKXY4Z, CS_0024_003C_003E8__locals181.SUpu3rwMf0G.zMlunFGoWpN(), CS_0024_003C_003E8__locals181.SUpu3rwMf0G.j4BunaBveDU(), CS_0024_003C_003E8__locals181.diRu354p2MI.SkillId)))
																				{
																					Dictionary<Pet, Use> aKFHrNdsKbP = CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.yX0u3MY04PN.AKFHrNdsKbP;
																					Pet key6 = CS_0024_003C_003E8__locals181.SUpu3rwMf0G;
																					Use value12 = CS_0024_003C_003E8__locals181.VIwu38wEmiP;
																					value12.s2WunCQtUNP(P_0: true);
																					aKFHrNdsKbP[key6] = value12;
																				}
																			});
																		}
																	}
																}
																FightSettlementContext wi2gqyHa9Yj3 = CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.wi2gqyHa9Yj;
																if (wi2gqyHa9Yj3 == null || wi2gqyHa9Yj3.xrRgUqoOviR(num, CS_0024_003C_003E8__locals181.SUpu3rwMf0G.zMlunFGoWpN(), CS_0024_003C_003E8__locals181.SUpu3rwMf0G.j4BunaBveDU(), 2436u))
																{
																	fJLHrif8WM6(CS_0024_003C_003E8__locals181.diRu354p2MI, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.QFWu3SQT2dE.Round, num, catalog, CS_0024_003C_003E8__locals181.oiau3Oo5QFQ.h8Su3xdMOE2);
																}
																rDqHrwEsB7s(CS_0024_003C_003E8__locals181.diRu354p2MI, hashSet);
															}
															else
															{
																J5tHrUrlKKu(buffAffect, hashSet);
																BuffAffect other = buffAffect.Other;
																if (other != null)
																{
																	J5tHrUrlKKu(other, hashSet);
																}
															}
														}
													}
													finally
													{
														((IDisposable)enumerator).Dispose();
													}
													goto case 49;
												case 15:
													CotHrpAXnaD.Remove(key5);
													goto case 52;
												case 11:
													CotHrpAXnaD[key3] = (ivfH5S92Vi2, tuple2.Item2);
													goto case 6;
												case 12:
													if (skillBlindObservation != null)
													{
														goto case 14;
													}
													goto case 31;
												case 26:
												{
													keyValuePair2.Deconstruct(out key2, out var value11);
													key5 = key2;
													key4 = value11;
													goto case 5;
												}
												case 6:
												case 20:
													num2++;
													goto case 28;
												case 27:
													TcjHrTPL9o4.Remove(key5);
													goto case 15;
												case 8:
													array4 = xvYHrAHyeAn.ToArray();
													num2 = 0;
													goto case 34;
												case 42:
													key3 = key2;
													tuple2 = value6;
													goto case 51;
												case 29:
													xvYHrAHyeAn.Remove(key5);
													n0IHrsRVJgA.Remove(key5);
													goto case 27;
												case 24:
												{
													KeyValuePair<(Pet, uint), (uint, int)> keyValuePair3 = array3[num2];
													keyValuePair3.Deconstruct(out key2, out value6);
													goto case 42;
												}
												case 28:
												case 40:
													if (num2 >= array3.Length)
													{
														goto IL_01d1;
													}
													goto case 24;
												case 1041:
													continue;
												case 21:
													goto IL_2197;
												case 9:
													goto IL_21bc;
												case 43:
													goto end_IL_21bc;
												case 39:
													goto IL_21ff;
												case 47:
													goto end_IL_00e0;
												case 48:
													goto end_IL_2215;
													IL_2173:
													return CS_0024_003C_003E8__locals173.h8Su3xdMOE2;
												}
												break;
											}
											break;
											IL_04b5:
											if (num2 >= array.Length)
											{
												num = 0;
												hashSet = SB7Hr9hcRMC;
												enumerator = CS_0024_003C_003E8__locals173.QFWu3SQT2dE.Blocks.GetEnumerator();
												num3 = 60;
												goto IL_0531;
											}
											pending = array[num2];
											goto IL_04f8;
											IL_01d1:
											if (CS_0024_003C_003E8__locals173.QFWu3SQT2dE.Round != ivfH5S92Vi2 || r0vHrQIiAHd.Count == 0)
											{
												vPkHr882mdX(CS_0024_003C_003E8__locals173.QFWu3SQT2dE.Round);
											}
											PoXH5xoJgQb = CS_0024_003C_003E8__locals173.QFWu3SQT2dE.wi2gqyHa9Yj?.ghFgUQqgkFF() ?? false;
											foreach (AttackResInfo item in CS_0024_003C_003E8__locals173.QFWu3SQT2dE.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
											{
												if (!qpZHrLwVmLO(item.OffenseId))
												{
													continue;
												}
												byte skillType = item.SkillType;
												if (skillType >= 1 && skillType <= 4 && !nKxH5yl2aFA.TryAdd(item.OffenseId, item))
												{
													AttackResInfo attackResInfo = nKxH5yl2aFA[item.OffenseId];
													uint skillId2 = attackResInfo.SkillId;
													bool flag10 = ((skillId2 == 2436 || skillId2 == 3351) ? tZSHr7y1LoE(attackResInfo) : QOFHrnrexco(attackResInfo));
													skillId2 = item.SkillId;
													bool flag11 = ((skillId2 == 2436 || skillId2 == 3351) ? tZSHr7y1LoE(item) : QOFHrnrexco(item));
													if (UHUHraseXkA(attackResInfo, item) && !flag10 && flag11)
													{
														nKxH5yl2aFA[item.OffenseId] = item;
													}
												}
											}
											array = GljH5KoCODq.ToArray();
											goto IL_04b0;
											IL_04f8:
											if (!mEWHr3luT8l(pending, CS_0024_003C_003E8__locals173.QFWu3SQT2dE.Round, 0, catalog, CS_0024_003C_003E8__locals173.h8Su3xdMOE2))
											{
												goto IL_2197;
											}
											goto IL_03cf;
											IL_046a:
											num2++;
											goto IL_0434;
											IL_03e1:
											if (tuple.Item2 < tuple.Item3)
											{
												I2SHrkI3XZV[key] = (ivfH5S92Vi2, tuple.Item2, tuple.Item3);
											}
											goto IL_046a;
											IL_2197:
											num2++;
											goto IL_04b5;
											IL_045d:
											keyValuePair = array2[num2];
											goto IL_047c;
											IL_03cf:
											GljH5KoCODq.Remove(pending);
											goto IL_2197;
											IL_0476:
											key = key2;
											goto IL_048c;
											IL_047c:
											keyValuePair.Deconstruct(out key2, out value);
											goto IL_0476;
											IL_048c:
											tuple = value;
											if (tuple.Item1 + 1 == ivfH5S92Vi2)
											{
												goto IL_03e1;
											}
											goto IL_046a;
										}
										break;
										IL_016d:
										CS_0024_003C_003E8__locals173.h8Su3xdMOE2.yiHuaFu1q6T(0, delegate(List<SkillBlindChangedEvent> output)
										{
											output.AddRange(CS_0024_003C_003E8__locals173.yX0u3MY04PN.ferHrXBLocO.AdvanceRound(CS_0024_003C_003E8__locals173.QFWu3SQT2dE.Round));
										});
										goto IL_0193;
									}
									goto end_IL_0108;
									end_IL_21bc:
									break;
									IL_21bc:;
								}
							}
							return CS_0024_003C_003E8__locals173.h8Su3xdMOE2;
							end_IL_0108:
							break;
						}
						break;
					}
					continue;
					end_IL_00e0:
					break;
				}
				continue;
				end_IL_2215:
				break;
			}
		}
	}

	private void qjtHrJkBXxZ(AttackResInfo P_0, Pet P_1, uint P_2, int P_3, bool P_4, int P_5, PendingSkillBlindChanges P_6, CombatCatalog? catalog, SkillEffectEvidenceTracker? control)
	{
		CallbackScope54_0 CS_0024_003C_003E8__locals11 = new CallbackScope54_0();
		CS_0024_003C_003E8__locals11.Frmu3JSAE4g = P_1;
		(Pet, uint) key = (CS_0024_003C_003E8__locals11.Frmu3JSAE4g, P_0.SkillId);
		bool flag = !P_4 || P_5 > 1;
		int num = (P_4 ? P_5 : 0);
		if (P_0.SkillId == 3351)
		{
			bool flag2 = CS_0024_003C_003E8__locals11.Frmu3JSAE4g.zMlunFGoWpN() == BpSHrhLrIgO.MyUin;
			(uint, int) value;
			bool flag3 = CotHrpAXnaD.TryGetValue(key, out value) && value.Item1 == P_2 && n0IHrsRVJgA.GetValueOrDefault(key) != P_2;
			bool flag4 = flag2 && P_0.SkillType == 1 && BpSHrhLrIgO.GetActionRequestTracker().HasMatchingAck(P_2, CS_0024_003C_003E8__locals11.Frmu3JSAE4g.j4BunaBveDU(), P_0.SkillId) && n0IHrsRVJgA.GetValueOrDefault(key) != P_2;
			bool flag5 = value.Item1 + 1 == P_2 && value.Item2 > 0 && value.Item2 < TcjHrTPL9o4.GetValueOrDefault(key) && control != null && control.tt9gCjyVH0G(P_0) && !P_0.AttackAffects.Any((AttackAffect f) => f.IsPp && f.Id == CS_0024_003C_003E8__locals11.Frmu3JSAE4g.zMlunFGoWpN() && f.Index == CS_0024_003C_003E8__locals11.Frmu3JSAE4g.j4BunaBveDU());
			int num2 = (P_0.IsMiss ? 1 : ((!flag4 && (!P_4 || flag3 || flag5 || (flag2 && BpSHrhLrIgO.GetActionRequestTracker().HasDifferentAck(P_2, CS_0024_003C_003E8__locals11.Frmu3JSAE4g.j4BunaBveDU(), P_0.SkillId)))) ? 1 : 0));
			flag = (byte)num2 != 0;
			num = ((!flag) ? 1 : 0);
		}
		if (flag && CotHrpAXnaD.TryGetValue(key, out var value2))
		{
			if (value2.Item1 != P_2)
			{
				if (value2.Item1 + 1 == P_2 && value2.Item2 > 0 && (P_0.SkillId != 3351 || value2.Item2 < TcjHrTPL9o4.GetValueOrDefault(key)))
				{
					num = value2.Item2 + 1;
				}
			}
			else
			{
				num = value2.Item2;
			}
		}
		if (P_0.SkillId == 3351 && flag && num == 0 && n0IHrsRVJgA.TryGetValue(key, out var value3) && P_2 >= value3 && P_2 - value3 >= TcjHrTPL9o4[key])
		{
			return;
		}
		EKVHr1E8EtQ[P_3] = (CS_0024_003C_003E8__locals11.Frmu3JSAE4g.zMlunFGoWpN(), CS_0024_003C_003E8__locals11.Frmu3JSAE4g.j4BunaBveDU(), P_0.SkillId, num, flag);
		if (!flag)
		{
			if (P_0.SkillId != 3351 && P_0.OtherDetreat != 65)
			{
				SpiritState spiritState = NxhHr5x3xbx(P_0.DefenseId, P_0.DefenseIndex);
				if (spiritState == null || !spiritState.TalentDisplayMarks.Values.Any((TalentDisplayMark m) => m.Key == "ileana_lock" && m.Count == null))
				{
					goto IL_0353;
				}
			}
			n0IHrsRVJgA[key] = P_2;
		}
		goto IL_0353;
		IL_0353:
		if (!flag)
		{
			TcjHrTPL9o4[key] = ((P_0.SkillId == 2436) ? 4 : 3);
			xvYHrAHyeAn[key] = new Pet(P_0.DefenseId, P_0.DefenseIndex);
		}
		CotHrpAXnaD[key] = (P_2, num);
		if (uviHrf0kQMx.Add((CS_0024_003C_003E8__locals11.Frmu3JSAE4g, P_0.SkillId, n0IHrsRVJgA.GetValueOrDefault(key))))
		{
			NpPHrYvTVwy(P_6, P_2, P_3, CS_0024_003C_003E8__locals11.Frmu3JSAE4g, P_0.SkillId, catalog);
		}
	}

	private bool v1mHrdU1rvg(Pet P_0, uint P_1, int P_2)
	{
		CallbackScope57_0 CS_0024_003C_003E8__locals8 = new CallbackScope57_0();
		CS_0024_003C_003E8__locals8.SoUu3YfiwXs = P_0;
		CS_0024_003C_003E8__locals8.tiau34ItSuI = P_1;
		if (P_2 == -1 && m2sHrzZCNk3.Any<(Pet, uint, int)>(((Pet Pet, uint Skill, int Phase) k) => k.Pet == CS_0024_003C_003E8__locals8.SoUu3YfiwXs && k.Skill == CS_0024_003C_003E8__locals8.tiau34ItSuI))
		{
			return false;
		}
		if (m2sHrzZCNk3.Add((CS_0024_003C_003E8__locals8.SoUu3YfiwXs, CS_0024_003C_003E8__locals8.tiau34ItSuI, P_2)))
		{
			if (P_2 != -1)
			{
				return !m2sHrzZCNk3.Remove((CS_0024_003C_003E8__locals8.SoUu3YfiwXs, CS_0024_003C_003E8__locals8.tiau34ItSuI, -1));
			}
			return true;
		}
		return false;
	}

	private void NpPHrYvTVwy(PendingSkillBlindChanges P_0, uint P_1, int P_2, Pet P_3, uint P_4, CombatCatalog? cat, int P_6 = 0)
	{
		CallbackScope58_0 CS_0024_003C_003E8__locals32 = new CallbackScope58_0();
		CS_0024_003C_003E8__locals32.TIBu3iXbPeZ = P_0;
		CS_0024_003C_003E8__locals32.odIu3FhWXmh = P_2;
		CS_0024_003C_003E8__locals32.MZCu37iJwS0 = P_3;
		CS_0024_003C_003E8__locals32.wP2u3nnj8D3 = P_4;
		CS_0024_003C_003E8__locals32.LC8u3aZSFZp = P_6;
		CS_0024_003C_003E8__locals32.X4fu33epn7D = this;
		CS_0024_003C_003E8__locals32.fTHu3VrYxjc = P_1;
		CS_0024_003C_003E8__locals32.BRSu3lnwCvo = cat;
		CS_0024_003C_003E8__locals32.TIBu3iXbPeZ.yiHuaFu1q6T(CS_0024_003C_003E8__locals32.odIu3FhWXmh, delegate(List<SkillBlindChangedEvent> output)
		{
			if (!CS_0024_003C_003E8__locals32.TIBu3iXbPeZ.n0HuaamFOb4.Contains((CS_0024_003C_003E8__locals32.odIu3FhWXmh, CS_0024_003C_003E8__locals32.MZCu37iJwS0.zMlunFGoWpN(), CS_0024_003C_003E8__locals32.MZCu37iJwS0.j4BunaBveDU(), CS_0024_003C_003E8__locals32.wP2u3nnj8D3)) && (CS_0024_003C_003E8__locals32.LC8u3aZSFZp == 0 || CS_0024_003C_003E8__locals32.X4fu33epn7D.v1mHrdU1rvg(CS_0024_003C_003E8__locals32.MZCu37iJwS0, CS_0024_003C_003E8__locals32.wP2u3nnj8D3, CS_0024_003C_003E8__locals32.LC8u3aZSFZp)))
			{
				CS_0024_003C_003E8__locals32.X4fu33epn7D.sHVHrVM9Eas(CS_0024_003C_003E8__locals32.MZCu37iJwS0, CS_0024_003C_003E8__locals32.wP2u3nnj8D3, CS_0024_003C_003E8__locals32.fTHu3VrYxjc, CS_0024_003C_003E8__locals32.odIu3FhWXmh, CS_0024_003C_003E8__locals32.BRSu3lnwCvo, output);
				output.AddRange(CS_0024_003C_003E8__locals32.X4fu33epn7D.ferHrXBLocO.Consume(CS_0024_003C_003E8__locals32.fTHu3VrYxjc, CS_0024_003C_003E8__locals32.odIu3FhWXmh, CS_0024_003C_003E8__locals32.MZCu37iJwS0.zMlunFGoWpN(), CS_0024_003C_003E8__locals32.MZCu37iJwS0.j4BunaBveDU(), CS_0024_003C_003E8__locals32.wP2u3nnj8D3));
			}
		});
	}

	internal void qNvHr4SgGJM(PendingSkillBlindChanges P_0, uint P_1, int P_2, uint P_3, byte P_4, uint P_5, int P_6, CombatCatalog? cat, bool P_8 = false, bool P_9 = false)
	{
		CallbackScope59_0 CS_0024_003C_003E8__locals53 = new CallbackScope59_0();
		CS_0024_003C_003E8__locals53.dCou3WHN3TN = P_9;
		CS_0024_003C_003E8__locals53.LmCu3qWsg7g = P_0;
		CS_0024_003C_003E8__locals53.GYqu3vk6l9n = P_3;
		CS_0024_003C_003E8__locals53.cwwu3BX9Whg = P_4;
		CS_0024_003C_003E8__locals53.Hk6u3jhm8CU = P_5;
		CS_0024_003C_003E8__locals53.cjvu3ZNXB4n = this;
		CS_0024_003C_003E8__locals53.ct6u3mYNyEY = P_6;
		CS_0024_003C_003E8__locals53.CLsu3tuH8pA = P_1;
		CS_0024_003C_003E8__locals53.QUIu3wOwGVD = P_2;
		CS_0024_003C_003E8__locals53.I1ku3C8F5On = cat;
		bool flag = CS_0024_003C_003E8__locals53.CLsu3tuH8pA != ivfH5S92Vi2;
		if (!flag)
		{
			uint num = CS_0024_003C_003E8__locals53.Hk6u3jhm8CU;
			bool flag2 = ((num == 0 || num == 2436 || num == 3351) ? true : false);
			flag = flag2;
		}
		if (flag || CS_0024_003C_003E8__locals53.ct6u3mYNyEY == 0 || !qpZHrLwVmLO(CS_0024_003C_003E8__locals53.GYqu3vk6l9n))
		{
			return;
		}
		SpiritState spiritState = NxhHr5x3xbx(CS_0024_003C_003E8__locals53.GYqu3vk6l9n, CS_0024_003C_003E8__locals53.cwwu3BX9Whg);
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals53.hAHu3UILsQ4 = new Pet(CS_0024_003C_003E8__locals53.GYqu3vk6l9n, CS_0024_003C_003E8__locals53.cwwu3BX9Whg);
		if (!CS_0024_003C_003E8__locals53.dCou3WHN3TN)
		{
			CS_0024_003C_003E8__locals53.LmCu3qWsg7g.gLXua3yE2dv.Add((CS_0024_003C_003E8__locals53.GYqu3vk6l9n, CS_0024_003C_003E8__locals53.cwwu3BX9Whg, CS_0024_003C_003E8__locals53.Hk6u3jhm8CU));
		}
		if (P_8)
		{
			CS_0024_003C_003E8__locals53.LmCu3qWsg7g.n0HuaamFOb4.Add((CS_0024_003C_003E8__locals53.QUIu3wOwGVD, CS_0024_003C_003E8__locals53.GYqu3vk6l9n, CS_0024_003C_003E8__locals53.cwwu3BX9Whg, CS_0024_003C_003E8__locals53.Hk6u3jhm8CU));
		}
		CS_0024_003C_003E8__locals53.LmCu3qWsg7g.yiHuaFu1q6T(CS_0024_003C_003E8__locals53.QUIu3wOwGVD, delegate(List<SkillBlindChangedEvent> output)
		{
			if ((!CS_0024_003C_003E8__locals53.dCou3WHN3TN || !CS_0024_003C_003E8__locals53.LmCu3qWsg7g.gLXua3yE2dv.Contains((CS_0024_003C_003E8__locals53.GYqu3vk6l9n, CS_0024_003C_003E8__locals53.cwwu3BX9Whg, CS_0024_003C_003E8__locals53.Hk6u3jhm8CU))) && CS_0024_003C_003E8__locals53.cjvu3ZNXB4n.v1mHrdU1rvg(CS_0024_003C_003E8__locals53.hAHu3UILsQ4, CS_0024_003C_003E8__locals53.Hk6u3jhm8CU, CS_0024_003C_003E8__locals53.dCou3WHN3TN ? (-1) : CS_0024_003C_003E8__locals53.ct6u3mYNyEY))
			{
				CS_0024_003C_003E8__locals53.cjvu3ZNXB4n.sHVHrVM9Eas(CS_0024_003C_003E8__locals53.hAHu3UILsQ4, CS_0024_003C_003E8__locals53.Hk6u3jhm8CU, CS_0024_003C_003E8__locals53.CLsu3tuH8pA, CS_0024_003C_003E8__locals53.QUIu3wOwGVD, CS_0024_003C_003E8__locals53.I1ku3C8F5On, output);
				output.AddRange(CS_0024_003C_003E8__locals53.cjvu3ZNXB4n.ferHrXBLocO.Consume(CS_0024_003C_003E8__locals53.CLsu3tuH8pA, CS_0024_003C_003E8__locals53.QUIu3wOwGVD, CS_0024_003C_003E8__locals53.GYqu3vk6l9n, CS_0024_003C_003E8__locals53.cwwu3BX9Whg, CS_0024_003C_003E8__locals53.Hk6u3jhm8CU));
			}
		});
	}

	public SkillCastEvent WithImplicitReadout(SkillCastEvent cast)
	{
		if (cast.Round != ivfH5S92Vi2)
		{
			return cast;
		}
		if (!EKVHr1E8EtQ.TryGetValue(cast.Order, out var value) || value.Item1 != cast.CasterUin || value.Item2 != cast.CasterIndex || value.Item3 != cast.SkillId)
		{
			(Pet, uint) key = (new Pet(cast.CasterUin, cast.CasterIndex), 3351u);
			bool flag = cast.SkillId == 3351;
			if (flag)
			{
				byte skillType = cast.SkillType;
				bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
				flag = flag2;
			}
			if (flag && n0IHrsRVJgA.TryGetValue(key, out var value2) && cast.Round >= value2 && cast.Round - value2 >= TcjHrTPL9o4[key])
			{
				return cast with
				{
					IsImplicitExpiry = true
				};
			}
			if (cast.SkillId == 2436 && cast.SkillType == 5 && !cast.HasAffects && !cast.IsMiss && n0IHrsRVJgA.TryGetValue((new Pet(cast.CasterUin, cast.CasterIndex), 2436u), out var value3) && cast.Round >= value3 && cast.Round - value3 >= 4)
			{
				return cast with
				{
					IsImplicitExpiry = true
				};
			}
			return cast;
		}
		return cast with
		{
			ImplicitPhase = value.Item4,
			ImplicitContinuation = value.Item5
		};
	}

	public bool HasImplicitUse(uint round, int order, AttackResInfo a)
	{
		if (round == ivfH5S92Vi2 && EKVHr1E8EtQ.TryGetValue(order, out var value) && value.Item1 == a.OffenseId && value.Item2 == a.OffenseIndex)
		{
			return value.Item3 == a.SkillId;
		}
		return false;
	}

	public bool StartsImplicitCycle(uint round, int order, AttackResInfo a)
	{
		if (HasImplicitUse(round, order, a))
		{
			return !EKVHr1E8EtQ[order].Item5;
		}
		return false;
	}

	internal int? EnsHreXbZ6K(AttackResInfo P_0, int P_1)
	{
		if (P_0.SkillId == 3351 && HasImplicitUse(ivfH5S92Vi2, P_1, P_0))
		{
			(uint, byte, uint, int, bool) tuple = EKVHr1E8EtQ[P_1];
			if (tuple.Item5 && tuple.Item4 > 0 && mY1Hrrm2UWA(P_0.OffenseId, P_0.OffenseIndex, P_0.SkillId, ivfH5S92Vi2) == 0)
			{
				return tuple.Item4;
			}
		}
		return null;
	}

	public IEnumerable<SkillCastEvent> FoldedSettlements(uint round, int order)
	{
		CallbackScope64_0 CS_0024_003C_003E8__locals4 = new CallbackScope64_0();
		CS_0024_003C_003E8__locals4.Vmwu3XFUrjU = round;
		CS_0024_003C_003E8__locals4.GV6u3RISYJ2 = order;
		return tARH5bmZNJy.Where((SkillCastEvent s) => s.Round == CS_0024_003C_003E8__locals4.Vmwu3XFUrjU && s.Order == CS_0024_003C_003E8__locals4.GV6u3RISYJ2);
	}

	private void fJLHrif8WM6(AttackResInfo P_0, uint P_1, int P_2, CombatCatalog? catalog, PendingSkillBlindChanges P_4)
	{
		Pet pet = new Pet(P_0.OffenseId, P_0.OffenseIndex);
		(Pet, uint) key = (pet, 2436u);
		bool flag = P_0.SkillId == 2436;
		if (!flag)
		{
			byte skillType = P_0.SkillType;
			bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
			flag = !flag2;
		}
		if (!flag && P_0.OtherDetreat == 65 && tZSHr7y1LoE(P_0))
		{
			SkillBlindObservation valueOrDefault = r0vHrQIiAHd.GetValueOrDefault(pet);
			if (valueOrDefault != null && valueOrDefault.UWAuaJfGEce > 0 && n0IHrsRVJgA.TryGetValue(key, out var value) && !(xvYHrAHyeAn.GetValueOrDefault(key) != new Pet(P_0.DefenseId, P_0.DefenseIndex)) && MpNH5G3t5B4.GetValueOrDefault(P_0.DefenseId) == P_0.DefenseIndex && P_1 > value && P_1 - value < 4 && uviHrf0kQMx.Add((pet, 2436u, value)))
			{
				int num = (int)(P_1 - value + 1);
				CotHrpAXnaD[key] = (P_1, num);
				NpPHrYvTVwy(P_4, P_1, P_2, pet, 2436u, catalog);
				tARH5bmZNJy.Add(new SkillCastEvent(P_1, P_2, P_0.OffenseId, P_0.OffenseType, P_0.OffenseIndex, 2436u, 5, P_0.DefenseId, P_0.DefenseIndex, IsMiss: false, IsShaut: false, IsHurt: false, P_0.Weather, P_0.SuperformType, 0)
				{
					ImplicitPhase = num,
					ImplicitContinuation = true
				});
			}
		}
	}

	private uint X5WHrFVHCJQ(Pet P_0)
	{
		AttackResInfo value;
		bool flag = nKxH5yl2aFA.TryGetValue(P_0.zMlunFGoWpN(), out value) && value.SkillType == 1 && value.OffenseIndex == P_0.j4BunaBveDU();
		if (flag)
		{
			uint skillId = value.SkillId;
			bool flag2 = ((skillId == 2436 || skillId == 3351) ? true : false);
			bool flag3 = (flag2 ? tZSHr7y1LoE(value) : QOFHrnrexco(value));
			flag = flag3;
		}
		if (!flag)
		{
			return 0u;
		}
		return value.SkillId;
	}

	private static bool tZSHr7y1LoE(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any((AttackAffect f) => f.HpVar.HitTimes > 0 || !f.IsPp || f.HasAllHp || f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0 || f.ProVars != mgtH55pYln3);
		}
		return true;
	}

	private static bool QOFHrnrexco(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Count > 0;
		}
		return true;
	}

	private static bool UHUHraseXkA(AttackResInfo P_0, AttackResInfo P_1)
	{
		if (P_0.OffenseId == P_1.OffenseId && P_0.OffenseIndex == P_1.OffenseIndex && P_0.SkillType == P_1.SkillType)
		{
			return P_0.SkillId == P_1.SkillId;
		}
		return false;
	}

	private bool mEWHr3luT8l(Pending P_0, uint P_1, int P_2, CombatCatalog? catalog, PendingSkillBlindChanges P_4)
	{
		CallbackScope70_0 CS_0024_003C_003E8__locals48 = new CallbackScope70_0();
		CS_0024_003C_003E8__locals48.WGAu39U75Dy = this;
		Use value = default(Use);
		CS_0024_003C_003E8__locals48.x8Uu3kqug4q = P_0;
		CS_0024_003C_003E8__locals48.Qpju3pcNJrr = P_1;
		CS_0024_003C_003E8__locals48.emJu3sKrXYO = P_2;
		CS_0024_003C_003E8__locals48.d0Uu3TOYVC6 = catalog;
		CS_0024_003C_003E8__locals48.jUMu3AUUcgl = new Pet(CS_0024_003C_003E8__locals48.x8Uu3kqug4q.f2yua0kJHZL(), CS_0024_003C_003E8__locals48.x8Uu3kqug4q.ifeuaKQyKKv());
		SpiritState spiritState = NxhHr5x3xbx(CS_0024_003C_003E8__locals48.jUMu3AUUcgl.zMlunFGoWpN(), CS_0024_003C_003E8__locals48.jUMu3AUUcgl.j4BunaBveDU());
		if (spiritState != null && spiritState.Id != 0)
		{
			if (CS_0024_003C_003E8__locals48.x8Uu3kqug4q.Rule.tCEunKv0hUm() == SkillBlindCondition.TargetChange)
			{
				CombatCatalog combatCatalog = CS_0024_003C_003E8__locals48.d0Uu3TOYVC6;
				if (combatCatalog == null || combatCatalog.Skill(X5WHrFVHCJQ(CS_0024_003C_003E8__locals48.jUMu3AUUcgl))?.DamageType != 3)
				{
					return false;
				}
			}
			uint fTju315PXY = CS_0024_003C_003E8__locals48.x8Uu3kqug4q.Rule.B3jun0QSHna() switch
			{
				SkillSelectionBasis.RecentOrPrevious => CZIHrvh3HOo(CS_0024_003C_003E8__locals48.jUMu3AUUcgl, CS_0024_003C_003E8__locals48.Qpju3pcNJrr), 
				SkillSelectionBasis.Previous => (iKiHr2g2nfj.TryGetValue(CS_0024_003C_003E8__locals48.jUMu3AUUcgl, out value) && value.o0ounBaHHUG() + 1 == CS_0024_003C_003E8__locals48.Qpju3pcNJrr) ? value.btpunUfWUyc() : 0u, 
				SkillSelectionBasis.Recent => AKFHrNdsKbP.GetValueOrDefault(CS_0024_003C_003E8__locals48.jUMu3AUUcgl).btpunUfWUyc(), 
				SkillSelectionBasis.Current => X5WHrFVHCJQ(CS_0024_003C_003E8__locals48.jUMu3AUUcgl), 
				_ => 0u, 
			};
			CS_0024_003C_003E8__locals48.FTju315PXY0 = fTju315PXY;
			if (CS_0024_003C_003E8__locals48.x8Uu3kqug4q.Rule.B3jun0QSHna() != SkillSelectionBasis.Changes)
			{
				if (CS_0024_003C_003E8__locals48.FTju315PXY0 != 0)
				{
					if (CS_0024_003C_003E8__locals48.x8Uu3kqug4q.Rule.UMYunrwjinf() > 0)
					{
						P_4.yiHuaFu1q6T(CS_0024_003C_003E8__locals48.emJu3sKrXYO, delegate(List<SkillBlindChangedEvent> changes)
						{
							changes.AddRange(CS_0024_003C_003E8__locals48.WGAu39U75Dy.ferHrXBLocO.ApplyRounds(CS_0024_003C_003E8__locals48.Qpju3pcNJrr, CS_0024_003C_003E8__locals48.emJu3sKrXYO, CS_0024_003C_003E8__locals48.x8Uu3kqug4q.i4GunTYnUYT(), CS_0024_003C_003E8__locals48.x8Uu3kqug4q.x4Hunf6KTJV(), CS_0024_003C_003E8__locals48.x8Uu3kqug4q.YQ9uayWSO1J(), CS_0024_003C_003E8__locals48.jUMu3AUUcgl.zMlunFGoWpN(), CS_0024_003C_003E8__locals48.jUMu3AUUcgl.j4BunaBveDU(), CS_0024_003C_003E8__locals48.FTju315PXY0, CS_0024_003C_003E8__locals48.x8Uu3kqug4q.Rule.UMYunrwjinf()));
						});
						return true;
					}
					P_4.yiHuaFu1q6T(CS_0024_003C_003E8__locals48.emJu3sKrXYO, delegate(List<SkillBlindChangedEvent> changes)
					{
						changes.AddRange(CS_0024_003C_003E8__locals48.WGAu39U75Dy.ferHrXBLocO.Apply(CS_0024_003C_003E8__locals48.Qpju3pcNJrr, CS_0024_003C_003E8__locals48.emJu3sKrXYO, CS_0024_003C_003E8__locals48.x8Uu3kqug4q.i4GunTYnUYT(), CS_0024_003C_003E8__locals48.x8Uu3kqug4q.x4Hunf6KTJV(), CS_0024_003C_003E8__locals48.x8Uu3kqug4q.YQ9uayWSO1J(), CS_0024_003C_003E8__locals48.jUMu3AUUcgl.zMlunFGoWpN(), CS_0024_003C_003E8__locals48.jUMu3AUUcgl.j4BunaBveDU(), CS_0024_003C_003E8__locals48.FTju315PXY0, CS_0024_003C_003E8__locals48.x8Uu3kqug4q.Rule.vIOunymcXLY(), CS_0024_003C_003E8__locals48.x8Uu3kqug4q.YQ9uayWSO1J() == 2894));
					});
					return true;
				}
				return false;
			}
			CallbackScope70_0 c0euVywfm3f = CS_0024_003C_003E8__locals48;
			uint[] dC9uVbjAOO9 = ((IEnumerable<ushort>)spiritState.SkillIds).Select((Func<ushort, uint>)((ushort x) => x)).Append(X5WHrFVHCJQ(c0euVywfm3f.jUMu3AUUcgl)).Distinct()
				.ToArray();
			P_4.yiHuaFu1q6T(c0euVywfm3f.emJu3sKrXYO, delegate(List<SkillBlindChangedEvent> changes)
			{
				c0euVywfm3f.WGAu39U75Dy.achH5PLC2r7.RemoveAll((SkillBlindSourceState c) => c.LkAua8yajZO.i4GunTYnUYT() == c0euVywfm3f.x8Uu3kqug4q.i4GunTYnUYT() && c.LkAua8yajZO.x4Hunf6KTJV() == c0euVywfm3f.x8Uu3kqug4q.x4Hunf6KTJV() && c.LkAua8yajZO.YQ9uayWSO1J() == c0euVywfm3f.x8Uu3kqug4q.YQ9uayWSO1J() && c.LkAua8yajZO.f2yua0kJHZL() == c0euVywfm3f.x8Uu3kqug4q.f2yua0kJHZL() && c.LkAua8yajZO.ifeuaKQyKKv() == c0euVywfm3f.x8Uu3kqug4q.ifeuaKQyKKv());
				SkillBlindSourceState skillBlindSourceState = new SkillBlindSourceState
				{
					LkAua8yajZO = c0euVywfm3f.x8Uu3kqug4q
				};
				c0euVywfm3f.WGAu39U75Dy.achH5PLC2r7.Add(skillBlindSourceState);
				uint[] array = dC9uVbjAOO9;
				foreach (uint p_ in array)
				{
					c0euVywfm3f.WGAu39U75Dy.aJyHrli1iyw(skillBlindSourceState, p_, c0euVywfm3f.Qpju3pcNJrr, c0euVywfm3f.emJu3sKrXYO, c0euVywfm3f.d0Uu3TOYVC6, changes);
				}
			});
			return true;
		}
		return false;
	}

	private void sHVHrVM9Eas(Pet P_0, uint P_1, uint P_2, int P_3, CombatCatalog? cat, List<SkillBlindChangedEvent> P_5)
	{
		foreach (SkillBlindSourceState item in achH5PLC2r7)
		{
			if (item.LkAua8yajZO.f2yua0kJHZL() == P_0.zMlunFGoWpN() && item.LkAua8yajZO.ifeuaKQyKKv() == P_0.j4BunaBveDU())
			{
				aJyHrli1iyw(item, P_1, P_2, P_3, cat, P_5);
			}
		}
	}

	private void aJyHrli1iyw(SkillBlindSourceState P_0, uint P_1, uint P_2, int P_3, CombatCatalog? cat, List<SkillBlindChangedEvent> P_5)
	{
		Pending lkAua8yajZO = P_0.LkAua8yajZO;
		if (P_1 != 0)
		{
			object obj = cat?.Skill(P_1);
			CombatSkill combatSkill = (CombatSkill)obj;
			if (combatSkill != null && combatSkill.DamageType == 3 && (lkAua8yajZO.YQ9uayWSO1J() != 2684 || !SkillBlindImmunityCatalog.nwfHrEgUTmx(P_1)) && P_0.aFouaORiFlR.Add(P_1))
			{
				P_5.AddRange(ferHrXBLocO.Apply(P_2, P_3, lkAua8yajZO.i4GunTYnUYT(), lkAua8yajZO.x4Hunf6KTJV(), lkAua8yajZO.YQ9uayWSO1J(), lkAua8yajZO.f2yua0kJHZL(), lkAua8yajZO.ifeuaKQyKKv(), P_1, lkAua8yajZO.Rule.vIOunymcXLY()));
			}
		}
	}

	private bool Ve7HrI832Ly(Rule P_0, AttackResInfo P_1, Pet P_2, Pet P_3, HashSet<Pet> P_4, CombatCatalog? cat)
	{
		Use value = default(Use);
		CallbackScope73_0 callbackScope73_ = new CallbackScope73_0();
		callbackScope73_.LsiuV0c6PEi = P_1;
		callbackScope73_.JV4uVEtsWeC = P_3;
		callbackScope73_.i4FuVKjFtVN = P_2;
		callbackScope73_.FSPuVPCUMgF = this;
		callbackScope73_.RGJuVGRRdnG = cat;
		if (r0vHrQIiAHd.TryGetValue(callbackScope73_.i4FuVKjFtVN, out var value2) && r0vHrQIiAHd.TryGetValue(callbackScope73_.JV4uVEtsWeC, out callbackScope73_.S2euVuvgoEK))
		{
			if (P_0.oKLun6MrBVU() && !RecordPolicy.IsPlayer(BpSHrhLrIgO.CombatType, BpSHrhLrIgO.RivalUin))
			{
				return false;
			}
			if (!callbackScope73_.LsiuV0c6PEi.IsMiss || P_0.tCEunKv0hUm() == SkillBlindCondition.Effect)
			{
				CallbackScope73_2 CS_0024_003C_003E8__locals28 = new CallbackScope73_2();
				CS_0024_003C_003E8__locals28.UrvuV5XaenJ = callbackScope73_;
				bool result;
				bool flag;
				switch (P_0.tCEunKv0hUm())
				{
				case SkillBlindCondition.FreezeImmune:
					result = CS_0024_003C_003E8__locals28.UrvuV5XaenJ.qgjuVg8yZ6Z(4);
					break;
				case SkillBlindCondition.HailBefore:
				{
					int num8;
					if (XmXH5cFs2M1 == 0)
					{
						num8 = 0;
					}
					else
					{
						CombatCatalog combatCatalog2 = CS_0024_003C_003E8__locals28.UrvuV5XaenJ.RGJuVGRRdnG;
						if (combatCatalog2 == null)
						{
							num8 = 0;
						}
						else
						{
							bool? flag3 = combatCatalog2.Weather(XmXH5cFs2M1)?.Tooltip.Contains("冰雹", StringComparison.Ordinal);
							bool? flag4 = flag3;
							num8 = ((flag4 == true) ? 1 : 0);
						}
					}
					result = (byte)num8 != 0;
					break;
				}
				case SkillBlindCondition.SolidBelow:
				{
					int num2 = tCkHrqqWF3D(CS_0024_003C_003E8__locals28.UrvuV5XaenJ.LsiuV0c6PEi, CS_0024_003C_003E8__locals28.UrvuV5XaenJ.JV4uVEtsWeC);
					int num3 = ((num2 > 0 && num2 < 200) ? 1 : 0);
					result = (byte)num3 != 0;
					break;
				}
				case SkillBlindCondition.ConfuseFailed:
				{
					bool flag2 = ((CS_0024_003C_003E8__locals28.UrvuV5XaenJ.LsiuV0c6PEi.SkillId != 2573) ? CS_0024_003C_003E8__locals28.UrvuV5XaenJ.qgjuVg8yZ6Z(11) : a6fHrWpXE0C(CS_0024_003C_003E8__locals28.UrvuV5XaenJ.LsiuV0c6PEi, CS_0024_003C_003E8__locals28.UrvuV5XaenJ.JV4uVEtsWeC, CS_0024_003C_003E8__locals28.UrvuV5XaenJ.S2euVuvgoEK));
					result = flag2;
					break;
				}
				case SkillBlindCondition.ShieldBefore:
				{
					int num4 = ((value2.alOuaYT5X8D > 0 && CS_0024_003C_003E8__locals28.UrvuV5XaenJ.S2euVuvgoEK.xcouadQ1Ffj > 0) ? ((CS_0024_003C_003E8__locals28.UrvuV5XaenJ.S2euVuvgoEK.UWAuaJfGEce > 100 + 50 * Math.Max(0, value2.gVLua4DUbKf.Max())) ? 1 : 0) : 0);
					result = (byte)num4 != 0;
					break;
				}
				case SkillBlindCondition.IceBench:
				{
					CS_0024_003C_003E8__locals28.WBfuVrGFKlV = CS_0024_003C_003E8__locals28.UrvuV5XaenJ.RGJuVGRRdnG?.Skill(CS_0024_003C_003E8__locals28.UrvuV5XaenJ.LsiuV0c6PEi.SkillId);
					int num5;
					if (CS_0024_003C_003E8__locals28.WBfuVrGFKlV == null)
					{
						num5 = 0;
					}
					else
					{
						List<SpiritState> source = ((CS_0024_003C_003E8__locals28.UrvuV5XaenJ.i4FuVKjFtVN.zMlunFGoWpN() == BpSHrhLrIgO.MyUin) ? BpSHrhLrIgO.MySpirits : BpSHrhLrIgO.RivalSpirits);
						num5 = (source.Any((SpiritState sp) => sp.Index != CS_0024_003C_003E8__locals28.UrvuV5XaenJ.i4FuVKjFtVN.j4BunaBveDU() && CS_0024_003C_003E8__locals28.UrvuV5XaenJ.FSPuVPCUMgF.r0vHrQIiAHd.TryGetValue(new Pet(CS_0024_003C_003E8__locals28.UrvuV5XaenJ.i4FuVKjFtVN.zMlunFGoWpN(), (byte)sp.Index), out var value3) && value3.UWAuaJfGEce > 0 && (CS_0024_003C_003E8__locals28.UrvuV5XaenJ.RGJuVGRRdnG.Spirit(sp.Id)?.Features.Contains(CS_0024_003C_003E8__locals28.WBfuVrGFKlV.Property) ?? false)) ? 1 : 0);
					}
					result = (byte)num5 != 0;
					break;
				}
				case SkillBlindCondition.TargetChange:
				{
					CombatCatalog combatCatalog = CS_0024_003C_003E8__locals28.UrvuV5XaenJ.RGJuVGRRdnG;
					int num6 = ((combatCatalog != null && combatCatalog.Skill(X5WHrFVHCJQ(CS_0024_003C_003E8__locals28.UrvuV5XaenJ.JV4uVEtsWeC))?.DamageType == 3) ? 1 : 0);
					result = (byte)num6 != 0;
					break;
				}
				case SkillBlindCondition.WeatherBefore:
				{
					int num2 = A2KH5rvBAek.GetValueOrDefault(CS_0024_003C_003E8__locals28.UrvuV5XaenJ.i4FuVKjFtVN);
					if (num2 >= 22)
					{
						if (num2 <= 24)
						{
							goto IL_05ed;
						}
					}
					else if (num2 >= 1 && num2 <= 20)
					{
						goto IL_05ed;
					}
					flag = false;
					goto IL_067a;
				}
				case SkillBlindCondition.PreviousChange:
				{
					int num7 = ((iKiHr2g2nfj.TryGetValue(CS_0024_003C_003E8__locals28.UrvuV5XaenJ.i4FuVKjFtVN, out value) && value.o0ounBaHHUG() + 1 == ivfH5S92Vi2) ? (value.QTOunwyphV5() ? 1 : 0) : 0);
					result = (byte)num7 != 0;
					break;
				}
				case SkillBlindCondition.SpeedSix:
				{
					int num = ((value2.gVLua4DUbKf[4] == 6) ? (CS_0024_003C_003E8__locals28.UrvuV5XaenJ.vyTuVH9PGAT(11) ? 1 : 0) : 0);
					result = (byte)num != 0;
					break;
				}
				case SkillBlindCondition.Hit:
				case SkillBlindCondition.Effect:
					result = true;
					break;
				default:
					result = false;
					break;
				case SkillBlindCondition.Damaged:
					{
						result = P_4.Contains(CS_0024_003C_003E8__locals28.UrvuV5XaenJ.i4FuVKjFtVN);
						break;
					}
					IL_05ed:
					flag = true;
					goto IL_067a;
					IL_067a:
					result = flag;
					break;
				}
				return result;
			}
			return false;
		}
		return false;
	}

	private bool a6fHrWpXE0C(AttackResInfo P_0, Pet P_1, SkillBlindObservation P_2)
	{
		CallbackScope74_0 CS_0024_003C_003E8__locals6 = new CallbackScope74_0();
		CS_0024_003C_003E8__locals6.UFAuV8j4vVe = P_1;
		AttackAffect[] source = P_0.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals6.UFAuV8j4vVe.zMlunFGoWpN() && f.Index == CS_0024_003C_003E8__locals6.UFAuV8j4vVe.j4BunaBveDU()).ToArray();
		if (!source.Any((AttackAffect f) => f.BuffVars.Any((BuffInfo b) => b.Id == 7 && b.BuffType == 1)))
		{
			if (source.Any((AttackAffect f) => f.ImmunityVars.Any((ImmunityInfo i) => i.TypeId == 7)))
			{
				return true;
			}
			if (P_0.DefenseId == CS_0024_003C_003E8__locals6.UFAuV8j4vVe.zMlunFGoWpN() && P_0.DefenseIndex == CS_0024_003C_003E8__locals6.UFAuV8j4vVe.j4BunaBveDU() && (P_0.OtherImbuff & 0x8040) != 0)
			{
				return true;
			}
			if (P_2.m2wuaevc8Re.Contains(7))
			{
				return !KvMH5oug0Xb.Contains((CS_0024_003C_003E8__locals6.UFAuV8j4vVe, 7));
			}
			return false;
		}
		return false;
	}

	private static int tCkHrqqWF3D(AttackResInfo P_0, Pet P_1)
	{
		CallbackScope75_0 CS_0024_003C_003E8__locals3 = new CallbackScope75_0();
		CS_0024_003C_003E8__locals3.mAduVDA8epe = P_1;
		return P_0.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals3.mAduVDA8epe.zMlunFGoWpN() && f.Index == CS_0024_003C_003E8__locals3.mAduVDA8epe.j4BunaBveDU() && f.HpVar.HpV < 0).Sum((AttackAffect f) => -f.HpVar.HpV);
	}

	private uint CZIHrvh3HOo(Pet P_0, uint P_1)
	{
		if (AKFHrNdsKbP.TryGetValue(P_0, out var value) && value.o0ounBaHHUG() == P_1 && value.btpunUfWUyc() != 0)
		{
			return value.btpunUfWUyc();
		}
		if (!iKiHr2g2nfj.TryGetValue(P_0, out var value2) || value2.o0ounBaHHUG() + 1 != P_1)
		{
			return 0u;
		}
		return value2.btpunUfWUyc();
	}

	private bool WM9HrBLoQ6b(Pet P_0, uint P_1, uint P_2)
	{
		if (I2SHrkI3XZV.TryGetValue((P_0, P_1), out var value) && value.Item1 + 1 == P_2)
		{
			return value.Item2 < value.Item3;
		}
		return false;
	}

	private int gIDHrjMjxhu(AttackResInfo P_0, uint P_1, CombatCatalog? cat)
	{
		CallbackScope78_0 CS_0024_003C_003E8__locals3 = new CallbackScope78_0();
		CS_0024_003C_003E8__locals3.tpCuVdEopfK = new Pet(P_0.OffenseId, P_0.OffenseIndex);
		(Pet, uint) key = (CS_0024_003C_003E8__locals3.tpCuVdEopfK, P_0.SkillId);
		if (I2SHrkI3XZV.TryGetValue(key, out var value) && value.Item1 + 1 == P_1 && value.Item2 < value.Item3)
		{
			I2SHrkI3XZV[key] = (P_1, value.Item2 + 1, value.Item3);
			return value.Item2 + 1;
		}
		(Pet, uint)[] array = I2SHrkI3XZV.Keys.Where<(Pet, uint)>(((Pet Pet, uint Skill) k) => k.Pet == CS_0024_003C_003E8__locals3.tpCuVdEopfK).ToArray();
		foreach ((Pet, uint) key2 in array)
		{
			I2SHrkI3XZV.Remove(key2);
		}
		uint skillId = P_0.SkillId;
		int num;
		if (skillId <= 2950)
		{
			if (skillId > 2332)
			{
				if (skillId != 2434)
				{
					if (skillId == 2639)
					{
						goto IL_0307;
					}
					if (skillId != 2950)
					{
						goto IL_02df;
					}
					num = ((!P_0.IsMiss) ? 1 : 2);
				}
				else
				{
					num = 4;
				}
				goto IL_02b2;
			}
			if (skillId != 1912 && skillId != 2332)
			{
				goto IL_02df;
			}
		}
		else if (skillId > 3351)
		{
			if (skillId != 3491 && skillId != 3911)
			{
				if (skillId != 3927)
				{
					goto IL_02df;
				}
				goto IL_0307;
			}
		}
		else if (skillId != 3089)
		{
			if (skillId != 3268)
			{
				if (skillId != 3351)
				{
					goto IL_02df;
				}
				num = 1;
			}
			else
			{
				num = Math.Clamp(2 + ((P_0.OffenseId == BpSHrhLrIgO.MyUin) ? BpSHrhLrIgO.RivalSpirits : BpSHrhLrIgO.MySpirits).Sum((SpiritState sp) => sp.GangB), 2, 5);
			}
			goto IL_02b2;
		}
		num = 3;
		goto IL_02b2;
		IL_02df:
		num = W5mHrZc9iYc(cat?.Skill(P_0.SkillId)?.Description);
		goto IL_02b2;
		IL_0307:
		num = 2;
		goto IL_02b2;
		IL_02b2:
		int num2 = num;
		if (num2 > 1)
		{
			I2SHrkI3XZV[key] = (P_1, 1, num2);
		}
		return 1;
	}

	private static int W5mHrZc9iYc(string? P_0)
	{
		if (string.IsNullOrEmpty(P_0))
		{
			return 1;
		}
		Match match = Regex.Match(P_0, "(?:连续([2-9二三四五六七八九])回合发动|连续发动(?:本?技能)?([2-9二三四五六七八九])回合)");
		if (!match.Success)
		{
			return 1;
		}
		Group obj = ((!match.Groups[1].Success) ? match.Groups[2] : match.Groups[1]);
		char c = obj.Value[0];
		if (!char.IsAsciiDigit(c))
		{
			return "〇一二三四五六七八九".IndexOf(c);
		}
		return c - 48;
	}

	private void J5tHrUrlKKu(BuffAffect P_0, HashSet<Pet> P_1)
	{
		if (!E8mH5uQAvYx.Add(JsonSerializer.Serialize(new
		{
			Kind = "buff",
			Id = P_0.Id,
			Index = P_0.Index,
			BuffId = P_0.BuffId,
			HpVar = P_0.HpVar,
			ProVars = P_0.ProVars,
			IsRemove = P_0.IsRemove
		})))
		{
			return;
		}
		Pet pet = new Pet(P_0.Id, P_0.Index);
		if (r0vHrQIiAHd.TryGetValue(pet, out var value))
		{
			ocnHrttTqWw(pet, value, P_0.HpVar, P_1);
			UyUHrmOXZvr(value, P_0.ProVars);
			if (P_0.IsRemove != 0)
			{
				value.m2wuaevc8Re.Remove(P_0.BuffId);
				return;
			}
			value.m2wuaevc8Re.Add(P_0.BuffId);
			KvMH5oug0Xb.Add((pet, P_0.BuffId));
		}
	}

	private static void UyUHrmOXZvr(SkillBlindObservation P_0, SpiritProps P_1)
	{
		int[] array = new int[8] { P_1.Pa, P_1.Pd, P_1.Ma, P_1.Md, P_1.Ve, P_1.Sp, P_1.Dp, P_1.Crit };
		for (int i = 0; i < array.Length; i++)
		{
			P_0.gVLua4DUbKf[i] = Math.Clamp(P_0.gVLua4DUbKf[i] + array[i], (i == 5) ? (-12) : (-6), 6);
		}
	}

	private static void ocnHrttTqWw(Pet P_0, SkillBlindObservation P_1, HpVar P_2, HashSet<Pet> P_3)
	{
		if (P_2.HitTimes != 0 || P_2.HpV != 0)
		{
			if (P_2.HpV < 0 || P_2.HpLeft < P_1.UWAuaJfGEce)
			{
				P_3.Add(P_0);
			}
			P_1.UWAuaJfGEce = P_2.HpLeft;
		}
	}

	private void rDqHrwEsB7s(AttackResInfo P_0, HashSet<Pet> P_1)
	{
		int P_2 = 0;
		int P_3 = 0;
		if (!UdoH5EvK0cg.Add(JsonSerializer.Serialize(new { P_0.OffenseId, P_0.OffenseIndex, P_0.DefenseId, P_0.DefenseIndex, P_0.SkillType, P_0.SkillId, P_0.MyProxy, P_0.OtherProxy, P_0.Weather })))
		{
			goto IL_0061;
		}
		if (P_0.SkillType == 2)
		{
			uint skillId = P_0.SkillId;
			if (skillId >= 1 && skillId <= 6)
			{
				SpiritState spiritState = NxhHr5x3xbx(P_0.OffenseId, (byte)P_0.SkillId);
				if (spiritState != null && spiritState.Id != 0)
				{
					goto IL_001a;
				}
			}
		}
		if (r0vHrQIiAHd.TryGetValue(new Pet(P_0.OffenseId, P_0.OffenseIndex), out var value))
		{
			value.alOuaYT5X8D = P_0.MyProxy;
		}
		goto IL_001a;
		IL_0061:
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (!E8mH5uQAvYx.Add(JsonSerializer.Serialize(new
			{
				P_0.OffenseId, P_0.OffenseIndex, P_0.SkillType, P_0.SkillId, attackAffect.Id, attackAffect.Index, attackAffect.HpVar, attackAffect.ProVars, attackAffect.HasAllHp, attackAffect.AllSpiritsHp,
				attackAffect.BuffVars
			})))
			{
				continue;
			}
			Pet pet = new Pet(attackAffect.Id, attackAffect.Index);
			if (r0vHrQIiAHd.TryGetValue(pet, out var value2))
			{
				(Pet, uint) key = (pet, 3351u);
				bool flag = P_0.SkillId == 3351 && pet == new Pet(P_0.OffenseId, P_0.OffenseIndex);
				byte skillType = P_0.SkillType;
				bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
				bool flag3 = flag2 && P_0.OffenseId != pet.zMlunFGoWpN() && pet == new Pet(P_0.DefenseId, P_0.DefenseIndex);
				if ((flag || flag3) && n0IHrsRVJgA.TryGetValue(key, out var value3) && value3 == ivfH5S92Vi2 && TcjHrTPL9o4[key] == 3 && cUvHrCpVfG2(attackAffect, value2, flag, ref P_2, ref P_3))
				{
					TcjHrTPL9o4[key] = 4;
				}
				ocnHrttTqWw(pet, value2, attackAffect.HpVar, P_1);
				UyUHrmOXZvr(value2, attackAffect.ProVars);
				foreach (BuffInfo buffVar in attackAffect.BuffVars)
				{
					if (buffVar.BuffType == 2)
					{
						value2.m2wuaevc8Re.Remove(buffVar.Id);
					}
					else if (buffVar.BuffType == 1)
					{
						value2.m2wuaevc8Re.Add(buffVar.Id);
						KvMH5oug0Xb.Add((pet, buffVar.Id));
					}
				}
			}
			if (!attackAffect.HasAllHp)
			{
				continue;
			}
			for (int i = 0; i < attackAffect.AllSpiritsHp.Count && i < 6; i++)
			{
				if (r0vHrQIiAHd.TryGetValue(new Pet(attackAffect.Id, (byte)(i + 1)), out var value4))
				{
					if (attackAffect.AllSpiritsHp[i] < value4.UWAuaJfGEce)
					{
						P_1.Add(new Pet(attackAffect.Id, (byte)(i + 1)));
					}
					value4.UWAuaJfGEce = attackAffect.AllSpiritsHp[i];
				}
			}
		}
		return;
		IL_001a:
		if (r0vHrQIiAHd.TryGetValue(new Pet(P_0.DefenseId, P_0.DefenseIndex), out var value5))
		{
			value5.alOuaYT5X8D = P_0.OtherProxy;
		}
		if (P_0.Weather != 0)
		{
			XmXH5cFs2M1 = P_0.Weather;
		}
		goto IL_0061;
	}

	private static bool cUvHrCpVfG2(AttackAffect P_0, SkillBlindObservation P_1, bool P_2, ref int P_3, ref int P_4)
	{
		foreach (BuffInfo buffVar in P_0.BuffVars)
		{
			byte id = buffVar.Id;
			if (id >= 1 && id <= 13 && 0 == 0)
			{
				int num = 1 << (int)buffVar.Id;
				if (!P_2 && buffVar.BuffType == 1)
				{
					P_3 |= num;
				}
				if (buffVar.BuffType == 2 && (P_2 || (P_3 & num) != 0))
				{
					return true;
				}
			}
		}
		SpiritProps proVars = P_0.ProVars;
		if (!(proVars == mgtH55pYln3))
		{
			InlineArray8<int> buffer = default(InlineArray8<int>);
			buffer[0] = proVars.Pa;
			buffer[1] = proVars.Pd;
			buffer[2] = proVars.Ma;
			buffer[3] = proVars.Md;
			buffer[4] = proVars.Ve;
			buffer[5] = proVars.Sp;
			buffer[6] = proVars.Dp;
			buffer[7] = proVars.Crit;
			ReadOnlySpan<int> readOnlySpan = buffer;
			int num2 = 0;
			while (true)
			{
				if (num2 >= readOnlySpan.Length)
				{
					return false;
				}
				if (!P_2 && readOnlySpan[num2] < 0 && P_1.gVLua4DUbKf[num2] + readOnlySpan[num2] < 0)
				{
					P_4 |= 1 << num2;
				}
				if (P_1.gVLua4DUbKf[num2] < 0 && P_1.gVLua4DUbKf[num2] + readOnlySpan[num2] == 0 && (P_2 || (P_4 & (1 << num2)) != 0))
				{
					break;
				}
				num2++;
			}
			return true;
		}
		return false;
	}

	static SkillBlindMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		f0jHrRqrWo1 = new Dictionary<uint, Rule>
		{
			[24u] = new Rule(5, SkillSelectionBasis.Current, SkillBlindCondition.Hit),
			[1601u] = new Rule(4, SkillSelectionBasis.Current, SkillBlindCondition.Hit),
			[1664u] = new Rule(3, SkillSelectionBasis.Current, SkillBlindCondition.IceBench, P_3: true),
			[1912u] = new Rule(3, SkillSelectionBasis.Recent, SkillBlindCondition.Hit, P_3: false, P_4: true),
			[1998u] = new Rule(2, SkillSelectionBasis.Previous, SkillBlindCondition.FreezeImmune),
			[2086u] = new Rule(1, SkillSelectionBasis.Recent, SkillBlindCondition.Unobserved),
			[2332u] = new Rule(3, SkillSelectionBasis.RecentOrPrevious, SkillBlindCondition.Hit, P_3: false, P_4: true),
			[2424u] = new Rule(3, SkillSelectionBasis.PowerKind, SkillBlindCondition.Unobserved),
			[2573u] = new Rule(3, SkillSelectionBasis.Current, SkillBlindCondition.ConfuseFailed),
			[2639u] = new Rule(3, SkillSelectionBasis.Current, SkillBlindCondition.Hit, P_3: false, P_4: true),
			[2651u] = new Rule(3, SkillSelectionBasis.Current, SkillBlindCondition.Damaged),
			[2684u] = new Rule(3, SkillSelectionBasis.Changes, SkillBlindCondition.TargetChange),
			[2699u] = new Rule(3, SkillSelectionBasis.Current, SkillBlindCondition.FreezeImmune, P_3: true),
			[2711u] = new Rule(3, SkillSelectionBasis.Current, SkillBlindCondition.Damaged),
			[2894u] = new Rule(3, SkillSelectionBasis.Current, SkillBlindCondition.Hit),
			[2950u] = new Rule(2, SkillSelectionBasis.Current, SkillBlindCondition.SpeedSix, P_3: true),
			[2971u] = new Rule(2, SkillSelectionBasis.Changes, SkillBlindCondition.PreviousChange),
			[2999u] = new Rule(0, SkillSelectionBasis.Current, SkillBlindCondition.Effect, P_3: false, P_4: false, 3),
			[3089u] = new Rule(3, SkillSelectionBasis.Recent, SkillBlindCondition.Hit, P_3: false, P_4: true),
			[3095u] = new Rule(5, SkillSelectionBasis.Current, SkillBlindCondition.Unobserved, P_3: true),
			[3160u] = new Rule(1, SkillSelectionBasis.Current, SkillBlindCondition.HailBefore),
			[3166u] = new Rule(3, SkillSelectionBasis.Current, SkillBlindCondition.ConfuseFailed),
			[3631u] = new Rule(2, SkillSelectionBasis.Current, SkillBlindCondition.ShieldBefore),
			[3641u] = new Rule(0, SkillSelectionBasis.Current, SkillBlindCondition.SolidBelow, P_3: false, P_4: true, 3),
			[3677u] = new Rule(3, SkillSelectionBasis.Current, SkillBlindCondition.WeatherBefore),
			[3927u] = new Rule(1, SkillSelectionBasis.Current, SkillBlindCondition.Hit, P_3: false, P_4: true)
		};
		mgtH55pYln3 = new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0);
	}
}
