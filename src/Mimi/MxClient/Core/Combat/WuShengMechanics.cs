using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;

using MxClient.Core.Combat.Recovered;


namespace MxClient.Core.Combat;

public sealed class WuShengMechanics
{
	private  struct Counter : IEquatable<Counter>
	{
		[CompilerGenerated]
		private  int oAOuAsdrw6s;

		[CompilerGenerated]
		private  int ISsuATDyki4;

		[CompilerGenerated]
		private  int k9CuAAOZnZh;

		[CompilerGenerated]
		private  int AsOuA1oBLuP;

		[CompilerGenerated]
		private  bool HL4uAfaFGnA;

		[CompilerGenerated]
		private  bool hhkuAz73C4y;

		public Counter(int P_0, int P_1, int P_2, int P_3, bool P_4, bool P_5)
		{
			oAOuAsdrw6s = P_0;
			ISsuATDyki4 = P_1;
			k9CuAAOZnZh = P_2;
			AsOuA1oBLuP = P_3;
			HL4uAfaFGnA = P_4;
			hhkuAz73C4y = P_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public int aOEuAvWTSo3()
		{
			return oAOuAsdrw6s;
		}

		[SpecialName]
		[CompilerGenerated]
		public void AgGuAB7364M(int P_0)
		{
			oAOuAsdrw6s = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int au1uAZltpw3()
		{
			return ISsuATDyki4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void IdIuAUA5uWt(int P_0)
		{
			ISsuATDyki4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int Tr1uAtWRlGH()
		{
			return k9CuAAOZnZh;
		}

		[SpecialName]
		[CompilerGenerated]
		public void EXTuAwjV6pO(int P_0)
		{
			k9CuAAOZnZh = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int qmVuAhn49ld()
		{
			return AsOuA1oBLuP;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tIVuAXp4lRF(int P_0)
		{
			AsOuA1oBLuP = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool FDZuAQgMdPO()
		{
			return HL4uAfaFGnA;
		}

		[SpecialName]
		[CompilerGenerated]
		public void QYeuANYckC5(bool P_0)
		{
			HL4uAfaFGnA = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool rfbuA9QfpWT()
		{
			return hhkuAz73C4y;
		}

		[SpecialName]
		[CompilerGenerated]
		public void dTOuAkMFNu7(bool P_0)
		{
			hhkuAz73C4y = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Counter");
			stringBuilder.Append(" { ");
			if (CUpuAWvk6CZ(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool CUpuAWvk6CZ(StringBuilder P_0)
		{
			P_0.Append("Layers = ");
			P_0.Append(aOEuAvWTSo3().ToString());
			P_0.Append(", Actions = ");
			P_0.Append(au1uAZltpw3().ToString());
			P_0.Append(", Resists = ");
			P_0.Append(Tr1uAtWRlGH().ToString());
			P_0.Append(", Weak = ");
			P_0.Append(qmVuAhn49ld().ToString());
			P_0.Append(", Expelled = ");
			P_0.Append(FDZuAQgMdPO().ToString());
			P_0.Append(", Passive = ");
			P_0.Append(rfbuA9QfpWT().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Counter P_0, Counter P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Counter P_0, Counter P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<int>.Default.GetHashCode(oAOuAsdrw6s) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ISsuATDyki4)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(k9CuAAOZnZh)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(AsOuA1oBLuP)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(HL4uAfaFGnA)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(hhkuAz73C4y);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Counter)
			{
				return Equals((Counter)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Counter P_0)
		{
			if (EqualityComparer<int>.Default.Equals(oAOuAsdrw6s, P_0.oAOuAsdrw6s) && EqualityComparer<int>.Default.Equals(ISsuATDyki4, P_0.ISsuATDyki4) && EqualityComparer<int>.Default.Equals(k9CuAAOZnZh, P_0.k9CuAAOZnZh) && EqualityComparer<int>.Default.Equals(AsOuA1oBLuP, P_0.AsOuA1oBLuP) && EqualityComparer<bool>.Default.Equals(HL4uAfaFGnA, P_0.HL4uAfaFGnA))
			{
				return EqualityComparer<bool>.Default.Equals(hhkuAz73C4y, P_0.hhkuAz73C4y);
			}
			return false;
		}

		[CompilerGenerated]
		public void VWSuAqCTcCx(out int P_0, out int P_1, out int P_2, out int P_3, out bool P_4, out bool P_5)
		{
			P_0 = aOEuAvWTSo3();
			P_1 = au1uAZltpw3();
			P_2 = Tr1uAtWRlGH();
			P_3 = qmVuAhn49ld();
			P_4 = FDZuAQgMdPO();
			P_5 = rfbuA9QfpWT();
		}

		static Counter()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class GlowGrant : IEquatable<GlowGrant>
	{

		[CompilerGenerated]
		private Type VEhu1ERduu3
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.WuShengMechanics.GlowGrant).TypeHandle);
			}
		}

		public SpiritState Target { get; init; }

		[CompilerGenerated]
		private  bool cYku1LAkiNt;

		[CompilerGenerated]
		private  int hlFu18JePJG;

		[CompilerGenerated]
		private  uint XJgu1ODvi7U;

		public GlowGrant(SpiritState P_0, bool P_1, int P_2, uint P_3)
		{
			this.Target = P_0;
			cYku1LAkiNt = P_1;
			hlFu18JePJG = P_2;
			XJgu1ODvi7U = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool RKPu1PY3PGh()
		{
			return cYku1LAkiNt;
		}

		[SpecialName]
		[CompilerGenerated]
		public void SwPu1G9SBFI(bool P_0)
		{
			cYku1LAkiNt = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int RFeu1onu7Cr()
		{
			return hlFu18JePJG;
		}

		[SpecialName]
		[CompilerGenerated]
		public void mT8u1MqYVgx(int P_0)
		{
			hlFu18JePJG = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint XFRu1xWc3LY()
		{
			return XJgu1ODvi7U;
		}

		[SpecialName]
		[CompilerGenerated]
		public void h9eu1cRFsv9(uint P_0)
		{
			XJgu1ODvi7U = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("GlowGrant");
			stringBuilder.Append(" { ");
			if (IDou1yEg4tr(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool IDou1yEg4tr(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Target = ");
			P_0.Append(Target);
			P_0.Append(", Marked = ");
			P_0.Append(RKPu1PY3PGh().ToString());
			P_0.Append(", SurvivalSource = ");
			P_0.Append(RFeu1onu7Cr().ToString());
			P_0.Append(", GlowRound = ");
			P_0.Append(XFRu1xWc3LY().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(GlowGrant? P_0, GlowGrant? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(GlowGrant? P_0, GlowGrant? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(VEhu1ERduu3) * -1521134295 + EqualityComparer<SpiritState>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(cYku1LAkiNt)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(hlFu18JePJG)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(XJgu1ODvi7U);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as GlowGrant);
		}

		[CompilerGenerated]
		public bool Equals(GlowGrant? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && VEhu1ERduu3 == P_0.VEhu1ERduu3 && EqualityComparer<SpiritState>.Default.Equals(this.Target, P_0.Target))
				{
					if (EqualityComparer<bool>.Default.Equals(cYku1LAkiNt, P_0.cYku1LAkiNt) && EqualityComparer<int>.Default.Equals(hlFu18JePJG, P_0.hlFu18JePJG))
					{
						return EqualityComparer<uint>.Default.Equals(XJgu1ODvi7U, P_0.XJgu1ODvi7U);
					}
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public GlowGrant WZqu1gmve0m()
		{
			return new GlowGrant(this);
		}

		[CompilerGenerated]
		private GlowGrant(GlowGrant P_0)
		{
			this.Target = P_0.Target;
			cYku1LAkiNt = P_0.cYku1LAkiNt;
			hlFu18JePJG = P_0.hlFu18JePJG;
			XJgu1ODvi7U = P_0.XJgu1ODvi7U;
		}

		[CompilerGenerated]
		public void qmQu1Hb0Tpq(out SpiritState P_0, out bool P_1, out int P_2, out uint P_3)
		{
			P_0 = Target;
			P_1 = RKPu1PY3PGh();
			P_2 = RFeu1onu7Cr();
			P_3 = XFRu1xWc3LY();
		}

		static GlowGrant()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private  struct WanxiangEntry : IEquatable<WanxiangEntry>
	{
		[CompilerGenerated]
		private  uint hc6u1nh4HCQ;

		[CompilerGenerated]
		private  int? e4Xu1alLL4H;

		public WanxiangEntry(uint P_0, int? P_1)
		{
			hc6u1nh4HCQ = P_0;
			e4Xu1alLL4H = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint MExu1Y68BVZ()
		{
			return hc6u1nh4HCQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void S9tu14R46CP(uint P_0)
		{
			hc6u1nh4HCQ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int? tIfu1i4Hwmm()
		{
			return e4Xu1alLL4H;
		}

		[SpecialName]
		[CompilerGenerated]
		public void RK9u1F0BEmC(int? P_0)
		{
			e4Xu1alLL4H = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("WanxiangEntry");
			stringBuilder.Append(" { ");
			if (Auju1JEyILR(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Auju1JEyILR(StringBuilder P_0)
		{
			P_0.Append("Species = ");
			P_0.Append(MExu1Y68BVZ().ToString());
			P_0.Append(", Uses = ");
			P_0.Append(tIfu1i4Hwmm().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(WanxiangEntry P_0, WanxiangEntry P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(WanxiangEntry P_0, WanxiangEntry P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<uint>.Default.GetHashCode(hc6u1nh4HCQ) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(e4Xu1alLL4H);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is WanxiangEntry)
			{
				return Equals((WanxiangEntry)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(WanxiangEntry P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(hc6u1nh4HCQ, P_0.hc6u1nh4HCQ))
			{
				return EqualityComparer<int?>.Default.Equals(e4Xu1alLL4H, P_0.e4Xu1alLL4H);
			}
			return false;
		}

		[CompilerGenerated]
		public void gBSu1d509Dk(out uint P_0, out int? P_1)
		{
			P_0 = MExu1Y68BVZ();
			P_1 = tIfu1i4Hwmm();
		}

		static WanxiangEntry()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public sealed class Readout : IEquatable<Readout>
	{

		[CompilerGenerated]
		private Type bfHu1lbj6r0
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.WuShengMechanics.Readout).TypeHandle);
			}
		}

		public string Count { get; init; }

		public string Tip { get; init; }

		public string? Summary { get; init; }

		public Readout(string Count, string Tip, string? Summary = null)
		{
			this.Count = Count;
			this.Tip = Tip;
			this.Summary = Summary;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Readout");
			stringBuilder.Append(" { ");
			if (hESu13NhU6s(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool hESu13NhU6s(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Count = ");
			P_0.Append((object?)Count);
			P_0.Append(", Tip = ");
			P_0.Append((object?)Tip);
			P_0.Append(", Summary = ");
			P_0.Append((object?)Summary);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Readout? left, Readout? right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Readout? left, Readout? right)
		{
			if ((object)left == right)
			{
				return true;
			}
			return left?.Equals(right) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(bfHu1lbj6r0) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Count)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Tip)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Summary);
		}

		[CompilerGenerated]
		public override bool Equals(object? obj)
		{
			return Equals(obj as Readout);
		}

		[CompilerGenerated]
		public bool Equals(Readout? other)
		{
			if ((object)this != other)
			{
				if ((object)other != null && bfHu1lbj6r0 == other.bfHu1lbj6r0 && EqualityComparer<string>.Default.Equals(this.Count, other.Count) && EqualityComparer<string>.Default.Equals(this.Tip, other.Tip))
				{
					return EqualityComparer<string>.Default.Equals(this.Summary, other.Summary);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		private Readout(Readout original)
		{
			this.Count = original.Count;
			this.Tip = original.Tip;
			this.Summary = original.Summary;
		}

		[CompilerGenerated]
		public void Deconstruct(out string Count, out string Tip, out string? Summary)
		{
			Count = this.Count;
			Tip = this.Tip;
			Summary = this.Summary;
		}

		static Readout()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope39_0
	{
		public SpiritState gexufFo4H5M;

		public CallbackScope39_0()
		{
		}

		static CallbackScope39_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope43_0
	{
		public HashSet<uint> h2bufnw09sP;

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
		public uint B3OufV15DUj;

		public AttackResInfo pQ0ufl3SV6T;

		public CallbackScope43_1()
		{
		}

		static CallbackScope43_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope53_0
	{
		public int[] LanufWhUABN;

		public bool heJufqjj4Vn;

		public CallbackScope53_0()
		{
		}

		static CallbackScope53_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_0
	{
		public int FmyufZrwuSo;

		public bool SdWufUAfj3J;

		public AttackResInfo yxfufmlY8jR;

		public AttackResInfo D7kuft98VD1;

		public WuShengMechanics fBVufwOjiOc;

		public (bool, int) FB2ufCedP7o;

		public SpiritState UPAufh288wL;

		public SpiritState JxNufXUlAXe;

		public byte[] pm0ufR1mVO4;

		public CombatCatalog rEJufQVUNVF;

		public bool q0kufNlttuh;

		public bool PeRuf2WxTl1;

		public CallbackScope55_0()
		{
		}

		internal IEnumerable<Counter> LDOufB0YNuV(IEnumerable<Counter> states)
		{
			if (!SdWufUAfj3J)
			{
				return states;
			}
			return states.SelectMany((Counter s) => wbLHiWnVLjJ(s, yxfufmlY8jR, D7kuft98VD1, fBVufwOjiOc.myUHi2tHwUN.GetValueOrDefault(FB2ufCedP7o), UPAufh288wL, JxNufXUlAXe, pm0ufR1mVO4, rEJufQVUNVF, q0kufNlttuh, PeRuf2WxTl1));
		}

		static CallbackScope55_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_1
	{
		public (int[], bool) TDGufkkHZMy;

		public CallbackScope55_1()
		{
		}

		static CallbackScope55_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_2
	{
		public (int[], bool) xXdufsk5QZ0;

		public CallbackScope55_2()
		{
		}

		static CallbackScope55_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_3
	{
		public (int[], bool) F6KufAOj9H7;

		public CallbackScope55_3()
		{
		}

		static CallbackScope55_3()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_4
	{
		public (int[], bool) ksYuffqZeDq;

		public CallbackScope55_4()
		{
		}

		static CallbackScope55_4()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope58_0
	{
		public bool KTxuzbhTLIa;

		public Counter PAcuzyhPlsS;

		public CallbackScope58_0()
		{
		}

		static CallbackScope58_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope62_0
	{
		public int pdSuz0clJIi;

		public int ycLuzEKbw7j;

		public CallbackScope62_0()
		{
		}

		internal string BHUuzH2hINH(int states)
		{
			if (ycLuzEKbw7j == 1)
			{
				return "不累计";
			}
			int num = states & 3;
			string result;
			switch (num)
			{
			case 1:
				result = "0";
				break;
			default:
				result = "未知";
				break;
			case 2:
				result = "1";
				break;
			case 3:
				result = "未知（0或1）";
				break;
			}
			return result;
		}

		static CallbackScope62_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope62_1
	{
		public int Gm8uzKEEJsm;

		public CallbackScope62_1()
		{
		}

		static CallbackScope62_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class ActiveOutcomeIterator : IEnumerable<Counter>, IEnumerable, IEnumerator<Counter>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Counter _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private AttackResInfo a;

		public AttackResInfo _003C_003E3__a;

		private Counter s;

		public Counter _003C_003E3__s;

		private AttackResInfo enemy;

		public AttackResInfo _003C_003E3__enemy;

		private bool enemyBefore;

		public bool _003C_003E3__enemyBefore;

		private SpiritState caster;

		public SpiritState _003C_003E3__caster;

		private SpiritState target;

		public SpiritState _003C_003E3__target;

		private byte[] targetPps;

		public byte[] _003C_003E3__targetPps;

		private CombatCatalog cat;

		public CombatCatalog _003C_003E3__cat;

		private bool npcTarget;

		public bool _003C_003E3__npcTarget;

		private bool observedGlow;

		public bool _003C_003E3__observedGlow;

		private Counter _003Cgained_003E5__2;

		private IEnumerator<Counter> _003C_003E7__wrap2;

		Counter IEnumerator<Counter>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public ActiveOutcomeIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -2:
			case -1:
			case 0:
				return;
			case -4:
			case 2:
				try
				{
					return;
				}
				finally
				{
					_003C_003Em__Finally2();
				}
			default:
				return;
			case -5:
			case 3:
				break;
			case -3:
			case 1:
				{
					int num = 11;
					while (true)
					{
						switch (num)
						{
						case 991:
							break;
						case 11:
							try
							{
								return;
							}
							finally
							{
								_003C_003Em__Finally1();
							}
						default:
							goto end_IL_0003;
						case 0:
							goto end_IL_0050;
						case 2:
							return;
						}
						continue;
						end_IL_0003:
						break;
					}
					goto case -4;
				}
				end_IL_0050:
				break;
			}
			try
			{
			}
			finally
			{
				_003C_003Em__Finally3();
			}
		}

		private bool MoveNext()
		{
			bool result;
			try
			{
				Counter current2;
				Counter current3;
				switch (_003C_003E1__state)
				{
				case 1:
					_003C_003E1__state = -3;
					goto IL_009d;
				default:
				{
					result = false;
					break;
				}
				case 0:
				{
					_003C_003E1__state = -1;
					uint skillId = a.SkillId;
					if ((skillId == 3695 || skillId == 3698) ? true : false)
					{
						_003C_003E7__wrap2 = sTvHiqJvMhY(s, a, enemy, enemyBefore, caster, target, targetPps, cat, npcTarget, observedGlow).GetEnumerator();
						_003C_003E1__state = -3;
						goto IL_009d;
					}
					_003Cgained_003E5__2 = tJFHiDInjEU(s);
					_003C_003E7__wrap2 = sTvHiqJvMhY(_003Cgained_003E5__2, a, enemy, enemyBefore, caster, target, targetPps, cat, npcTarget).GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_006d;
				}
				case 2:
					_003C_003E1__state = -4;
					goto IL_006d;
				case 3:
					{
						_003C_003E1__state = -5;
						goto IL_01ac;
					}
					IL_00d1:
					result = false;
					break;
					IL_009d:
					if (!_003C_003E7__wrap2.MoveNext())
					{
						_003C_003Em__Finally1();
						_003C_003E7__wrap2 = null;
						result = false;
					}
					else
					{
						Counter current = _003C_003E7__wrap2.Current;
						_003C_003E2__current = tJFHiDInjEU(current);
						_003C_003E1__state = 1;
						result = true;
					}
					break;
					IL_006d:
					if (!_003C_003E7__wrap2.MoveNext())
					{
						_003C_003Em__Finally2();
						_003C_003E7__wrap2 = null;
						if (_003Cgained_003E5__2.aOEuAvWTSo3() == s.aOEuAvWTSo3() || a.SkillId != 3697)
						{
							goto IL_00d1;
						}
						_003C_003E7__wrap2 = sTvHiqJvMhY(s, a, enemy, enemyBefore, caster, target, targetPps, cat, npcTarget).GetEnumerator();
						_003C_003E1__state = -5;
						goto IL_01ac;
					}
					current2 = _003C_003E7__wrap2.Current;
					_003C_003E2__current = current2;
					_003C_003E1__state = 2;
					result = true;
					break;
					IL_01ac:
					if (!_003C_003E7__wrap2.MoveNext())
					{
						_003C_003Em__Finally3();
						_003C_003E7__wrap2 = null;
						goto IL_00d1;
					}
					current3 = _003C_003E7__wrap2.Current;
					_003C_003E2__current = tJFHiDInjEU(current3);
					_003C_003E1__state = 3;
					result = true;
					break;
				}
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		private void _003C_003Em__Finally3()
		{
			_003C_003E1__state = -1;
			if (_003C_003E7__wrap2 != null)
			{
				_003C_003E7__wrap2.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<Counter> IEnumerable<Counter>.GetEnumerator()
		{
			ActiveOutcomeIterator _003CActiveOutcome_003Ed__60;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CActiveOutcome_003Ed__60 = this;
			}
			else
			{
				_003CActiveOutcome_003Ed__60 = new ActiveOutcomeIterator(0);
			}
			_003CActiveOutcome_003Ed__60.s = _003C_003E3__s;
			_003CActiveOutcome_003Ed__60.a = _003C_003E3__a;
			_003CActiveOutcome_003Ed__60.enemy = _003C_003E3__enemy;
			_003CActiveOutcome_003Ed__60.enemyBefore = _003C_003E3__enemyBefore;
			_003CActiveOutcome_003Ed__60.caster = _003C_003E3__caster;
			_003CActiveOutcome_003Ed__60.target = _003C_003E3__target;
			_003CActiveOutcome_003Ed__60.targetPps = _003C_003E3__targetPps;
			_003CActiveOutcome_003Ed__60.cat = _003C_003E3__cat;
			_003CActiveOutcome_003Ed__60.npcTarget = _003C_003E3__npcTarget;
			_003CActiveOutcome_003Ed__60.observedGlow = _003C_003E3__observedGlow;
			return _003CActiveOutcome_003Ed__60;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Counter>)this).GetEnumerator();
		}

		static ActiveOutcomeIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class ConsumeIterator : IEnumerable<Counter>, IEnumerable, IEnumerator<Counter>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private Counter _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private AttackResInfo a;

		public AttackResInfo _003C_003E3__a;

		private Counter s;

		public Counter _003C_003E3__s;

		private AttackResInfo enemy;

		public AttackResInfo _003C_003E3__enemy;

		private CombatCatalog cat;

		public CombatCatalog _003C_003E3__cat;

		private bool enemyBefore;

		public bool _003C_003E3__enemyBefore;

		private bool npcTarget;

		public bool _003C_003E3__npcTarget;

		private SpiritState target;

		public SpiritState _003C_003E3__target;

		private byte[] targetPps;

		public byte[] _003C_003E3__targetPps;

		private bool observedGlow;

		public bool _003C_003E3__observedGlow;

		private int? _003CenemyKind_003E5__2;

		private bool? _003Cenough_003E5__3;

		Counter IEnumerator<Counter>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public ConsumeIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			int num = 47;
			byte? b = default(byte?);
			bool flag3 = default(bool);
			while (true)
			{
				int num2 = _003C_003E1__state;
				while (true)
				{
					IL_0147:
					switch (num2)
					{
					case 6:
						_003C_003E1__state = -1;
						goto IL_03a0;
					case 5:
						_003C_003E1__state = -1;
						goto IL_0264;
					case 9:
						_003C_003E1__state = -1;
						goto IL_03db;
					case 3:
						_003C_003E1__state = -1;
						goto IL_00f9;
					case 2:
						_003C_003E1__state = -1;
						goto IL_0451;
					case 7:
						_003C_003E1__state = -1;
						goto IL_02bf;
					case 1:
						_003C_003E1__state = -1;
						goto IL_0198;
					case 8:
						_003C_003E1__state = -1;
						goto IL_0463;
					default:
						goto IL_049e;
					case 0:
						_003C_003E1__state = -1;
						while (true)
						{
							IL_0311:
							if (a.SkillType == 1)
							{
								while (!a.IsMiss)
								{
									while (a.DefenseId != a.OffenseId && a.DefenseIndex != 0)
									{
										bool flag = enemy != null && enemy.OffenseId == a.DefenseId && enemy.OffenseIndex == a.DefenseIndex;
										while (true)
										{
											IL_0575:
											int? num3;
											int? num4;
											if (flag)
											{
												b = enemy?.SkillType;
												num3 = b;
												if (num3 == 1)
												{
													CombatCatalog combatCatalog = cat;
													if (combatCatalog == null)
													{
														num3 = null;
														num4 = num3;
													}
													else
													{
														CombatSkill? combatSkill = combatCatalog.Skill(enemy.SkillId);
														if (combatSkill == null)
														{
															num3 = null;
															num4 = num3;
														}
														else
														{
															num4 = combatSkill.DamageType;
														}
													}
													goto IL_0615;
												}
											}
											num3 = null;
											num4 = num3;
											goto IL_0615;
											IL_0615:
											_003CenemyKind_003E5__2 = num4;
											while (true)
											{
												IL_03dd:
												if (!(((a.SkillId == 3697) & enemyBefore) && flag))
												{
													goto IL_00fb;
												}
												b = enemy?.SkillType;
												goto IL_0425;
												IL_0115:
												if (s.FDZuAQgMdPO())
												{
													goto IL_00fb;
												}
												goto IL_0279;
												IL_01a7:
												_003C_003E1__state = 2;
												goto IL_033e;
												IL_033e:
												return true;
												IL_0279:
												if (s.aOEuAvWTSo3() > 0)
												{
													if (_003CenemyKind_003E5__2 == 3)
													{
														goto IL_0233;
													}
													goto IL_02fc;
												}
												num = 7;
												goto IL_00fb;
												IL_00fb:
												Counter jejAoQuAIbNdU51kWjL10;
												while (true)
												{
													IL_00fb_2:
													if (a.SkillId != 3698)
													{
														goto IL_03a2;
													}
													goto IL_03c8;
													IL_03a2:
													bool? flag2;
													if (a.SkillId == 3695)
													{
														num = 28;
														while (s.aOEuAvWTSo3() == 4)
														{
															_003Cenough_003E5__3 = (observedGlow ? new bool?(true) : uSSHilY3TXM(a, enemy, cat));
															flag2 = _003Cenough_003E5__3;
															num = 15;
															while (true)
															{
																switch (num)
																{
																case 1036:
																	break;
																case 31:
																	goto end_IL_000b;
																case 5:
																	goto end_IL_00fb;
																case 7:
																	goto IL_00fb_2;
																case 27:
																	goto IL_0115;
																case 40:
																	goto IL_0127;
																case 46:
																	goto IL_0147;
																case 43:
																	goto IL_017a;
																case 14:
																	goto IL_0198;
																case 1:
																	goto IL_01a7;
																case 3:
																	goto IL_01bb;
																case 35:
																	if (flag2 == flag3)
																	{
																		goto IL_02bf;
																	}
																	goto case 32;
																case 30:
																	_003C_003E1__state = 7;
																	goto case 16;
																case 34:
																case 38:
																	goto IL_0264;
																case 45:
																	goto IL_0279;
																case 28:
																	goto IL_028e;
																case 29:
																	goto IL_02b1;
																case 0:
																case 2:
																	goto IL_02bf;
																case 47:
																	goto end_IL_0148;
																default:
																	goto IL_02fc;
																case 36:
																	goto IL_0311;
																case 39:
																	goto IL_0321;
																case 24:
																	goto IL_033e;
																case 16:
																	return true;
																case 18:
																	goto IL_035a;
																case 9:
																	goto IL_0366;
																case 26:
																	goto IL_0380;
																case 37:
																	goto end_IL_0127;
																case 44:
																	goto IL_03bf;
																case 41:
																	goto IL_03c8;
																case 42:
																	goto IL_03db;
																case 12:
																	goto IL_03dd;
																case 22:
																	goto IL_0417;
																case 6:
																	goto IL_0425;
																case 48:
																	goto IL_0446;
																case 8:
																	goto IL_0451;
																case 25:
																	goto IL_0463;
																case 19:
																	goto IL_0476;
																case 33:
																	goto IL_049e;
																case 10:
																	goto IL_04ac;
																case 13:
																	goto IL_04bc;
																case 21:
																	goto IL_04ea;
																case 20:
																	goto IL_0504;
																case 23:
																	goto IL_0521;
																case 15:
																	flag3 = false;
																	goto case 35;
																case 32:
																	jejAoQuAIbNdU51kWjL10 = s;
																	jejAoQuAIbNdU51kWjL10.AgGuAB7364M(0);
																	_003C_003E2__current = jejAoQuAIbNdU51kWjL10;
																	goto case 30;
																case 11:
																	goto IL_0575;
																case 55:
																	goto IL_0633;
																case 4:
																	goto IL_0646;
																}
																continue;
																end_IL_000b:
																break;
															}
															goto IL_00ed;
															IL_028e:;
														}
													}
													_003C_003E2__current = s;
													goto IL_0521;
													IL_00ed:
													_003C_003E1__state = 4;
													return true;
													IL_0321:
													_003C_003E2__current = s;
													goto IL_00ed;
													IL_03c8:
													if (s.aOEuAvWTSo3() != 4)
													{
														goto IL_03a2;
													}
													goto IL_04ac;
													IL_04ac:
													if (npcTarget)
													{
														goto IL_0321;
													}
													_003Cenough_003E5__3 = ((target != null && target.SkillIds.All((ushort id) => id != 0) && targetPps != null && targetPps.Length >= 4) ? new bool?(targetPps.Take(4).Count((byte pp) => pp == 0) >= 2) : ((bool?)null));
													flag2 = _003Cenough_003E5__3;
													flag3 = false;
													goto IL_0504;
													IL_02b1:
													return true;
													IL_0521:
													_003C_003E1__state = 9;
													goto IL_02b1;
													IL_0366:
													jejAoQuAIbNdU51kWjL10 = s;
													jejAoQuAIbNdU51kWjL10.AgGuAB7364M(2);
													_003C_003E2__current = jejAoQuAIbNdU51kWjL10;
													_003C_003E1__state = 5;
													return true;
													IL_0504:
													if (flag2 == flag3)
													{
														goto IL_0264;
													}
													goto IL_0366;
													end_IL_00fb:
													break;
												}
												break;
												IL_0425:
												if (!b.HasValue)
												{
													num3 = null;
													goto IL_0476;
												}
												num = 55;
												goto IL_0633;
												IL_02fc:
												if (_003CenemyKind_003E5__2.HasValue)
												{
													goto IL_00fb;
												}
												goto IL_0233;
												IL_0633:
												int? num5 = b.GetValueOrDefault();
												goto IL_063f;
												IL_0233:
												jejAoQuAIbNdU51kWjL10 = s;
												jejAoQuAIbNdU51kWjL10.AgGuAB7364M(s.aOEuAvWTSo3() - 1);
												jejAoQuAIbNdU51kWjL10.QYeuANYckC5(true);
												_003C_003E2__current = jejAoQuAIbNdU51kWjL10;
												goto IL_01a7;
												IL_0476:
												num5 = num3;
												goto IL_063f;
												IL_063f:
												num3 = num5;
												if (num3 != 1)
												{
													goto IL_00fb;
												}
												goto IL_0115;
											}
											break;
										}
										goto end_IL_0311;
										end_IL_0127:
										break;
										IL_0127:;
									}
									break;
									IL_0380:;
								}
							}
							_003C_003E2__current = s;
							goto IL_03bf;
							IL_0417:
							return true;
							IL_03bf:
							_003C_003E1__state = 1;
							goto IL_0417;
							end_IL_0311:
							break;
						}
						goto IL_00f9;
					case 4:
						{
							_003C_003E1__state = -1;
							goto IL_0646;
						}
						IL_01bb:
						return true;
						IL_0646:
						return false;
						IL_049e:
						return false;
						IL_0198:
						return false;
						IL_02bf:
						if (_003Cenough_003E5__3 == true)
						{
							goto IL_0463;
						}
						_003C_003E2__current = s;
						goto IL_017a;
						IL_0463:
						return false;
						IL_017a:
						_003C_003E1__state = 8;
						goto IL_0446;
						IL_0446:
						return true;
						IL_0451:
						if (_003CenemyKind_003E5__2.HasValue)
						{
							goto IL_00f9;
						}
						goto IL_04bc;
						IL_04bc:
						_003C_003E2__current = s;
						goto IL_035a;
						IL_035a:
						_003C_003E1__state = 3;
						return true;
						IL_00f9:
						return false;
						IL_03db:
						return false;
						IL_0264:
						if (_003Cenough_003E5__3 == true)
						{
							goto IL_03a0;
						}
						_003C_003E2__current = s;
						goto IL_04ea;
						IL_03a0:
						return false;
						IL_04ea:
						_003C_003E1__state = 6;
						goto IL_01bb;
						end_IL_0148:
						break;
					}
					break;
				}
			}
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<Counter> IEnumerable<Counter>.GetEnumerator()
		{
			ConsumeIterator _003CConsume_003Ed__61;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				_003CConsume_003Ed__61 = this;
			}
			else
			{
				_003CConsume_003Ed__61 = new ConsumeIterator(0);
			}
			_003CConsume_003Ed__61.s = _003C_003E3__s;
			_003CConsume_003Ed__61.a = _003C_003E3__a;
			_003CConsume_003Ed__61.enemy = _003C_003E3__enemy;
			_003CConsume_003Ed__61.enemyBefore = _003C_003E3__enemyBefore;
			_003CConsume_003Ed__61.target = _003C_003E3__target;
			_003CConsume_003Ed__61.targetPps = _003C_003E3__targetPps;
			_003CConsume_003Ed__61.cat = _003C_003E3__cat;
			_003CConsume_003Ed__61.npcTarget = _003C_003E3__npcTarget;
			_003CConsume_003Ed__61.observedGlow = _003C_003E3__observedGlow;
			return _003CConsume_003Ed__61;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<Counter>)this).GetEnumerator();
		}

		static ConsumeIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly CombatModel HUoHimKFiuT;

	private readonly Dictionary<(bool, int), HashSet<Counter>> MVYHitN80it;

	private readonly Dictionary<uint, AttackResInfo> UsmHiwQHDV5;

	private readonly HashSet<uint> Y2IHiClVoIs;

	private readonly HashSet<string> RVcHih6Lk2O;

	private readonly HashSet<string> mOdHiXrythN;

	private readonly HashSet<(uint, int, uint, int, uint)> IFWHiRqrobD;

	private readonly Dictionary<(uint, int), byte[]> nl0HiQH7AOU;

	private readonly Dictionary<(bool, int), Counter[]> vEnHiNTCanS;

	private readonly Dictionary<(bool, int), bool> myUHi2tHwUN;

	private readonly Dictionary<(bool, int), AttackResInfo> DjUHi9svltX;

	private readonly Dictionary<(bool, int), byte[]?> yEOHikhQCbm;

	private readonly Dictionary<(bool, int), (string, bool)> HRQHipjHtkQ;

	private readonly Dictionary<(bool, int), List<(int[], bool)>> VJ6HisRMq0L;

	private readonly Dictionary<(bool, int), GlowGrant> wQdHiTPUfke;

	private readonly Dictionary<(bool, int), (bool, int?)> a5JHiAilQ54;

	private readonly HashSet<(bool, int)> a9xHi1SEHx0;

	private readonly HashSet<(uint, int, uint)> FteHifF9IUQ;

	private readonly Dictionary<(bool, int), (uint, int, uint)> HvhHizUa5nl;

	private readonly Dictionary<(bool, int), WanxiangEntry> YRXHFbXpmmP;

	private readonly Dictionary<(uint, byte, byte), int?> RD7HFynHbWB;

	private bool MeQHFgxP8ov;

	private bool Y1mHFHTHVvQ;

	private int D8SHF0mW0C9;

	private int eVWHFEtRwr0;

	private uint aXTHFuZBA51;

	public WuShengMechanics(CombatModel model)
	{
		MVYHitN80it = new Dictionary<(bool, int), HashSet<Counter>>();
		UsmHiwQHDV5 = new Dictionary<uint, AttackResInfo>();
		Y2IHiClVoIs = new HashSet<uint>();
		RVcHih6Lk2O = new HashSet<string>(StringComparer.Ordinal);
		mOdHiXrythN = new HashSet<string>(StringComparer.Ordinal);
		IFWHiRqrobD = new HashSet<(uint, int, uint, int, uint)>();
		nl0HiQH7AOU = new Dictionary<(uint, int), byte[]>();
		vEnHiNTCanS = new Dictionary<(bool, int), Counter[]>();
		myUHi2tHwUN = new Dictionary<(bool, int), bool>();
		DjUHi9svltX = new Dictionary<(bool, int), AttackResInfo>();
		yEOHikhQCbm = new Dictionary<(bool, int), byte[]>();
		HRQHipjHtkQ = new Dictionary<(bool, int), (string, bool)>();
		VJ6HisRMq0L = new Dictionary<(bool, int), List<(int[], bool)>>();
		wQdHiTPUfke = new Dictionary<(bool, int), GlowGrant>();
		a5JHiAilQ54 = new Dictionary<(bool, int), (bool, int?)>();
		a9xHi1SEHx0 = new HashSet<(bool, int)>();
		FteHifF9IUQ = new HashSet<(uint, int, uint)>();
		HvhHizUa5nl = new Dictionary<(bool, int), (uint, int, uint)>();
		YRXHFbXpmmP = new Dictionary<(bool, int), WanxiangEntry>();
		RD7HFynHbWB = new Dictionary<(uint, byte, byte), int?>();
		HUoHimKFiuT = model;
	}

	public void Reset()
	{
		MVYHitN80it.Clear();
		a9xHi1SEHx0.Clear();
		FteHifF9IUQ.Clear();
		MeQHFgxP8ov = (Y1mHFHTHVvQ = false);
		YRXHFbXpmmP.Clear();
		D8SHF0mW0C9 = (eVWHFEtRwr0 = 0);
		aXTHFuZBA51 = 0u;
		ULMHidOjt57();
		foreach (SpiritState item in HUoHimKFiuT.MySpirits.Concat(HUoHimKFiuT.RivalSpirits))
		{
			vjxHi8VAa5E(item);
		}
	}

	public void SyncActive()
	{
		kFBHiLOHbEF(vlwHicjFZVT(true, HUoHimKFiuT.MyActiveIndex), vlwHicjFZVT(false, HUoHimKFiuT.RivalActiveIndex));
	}

	private SpiritState? lIcHiS6Xq6w(bool P_0, int P_1)
	{
		return BattleState.Find(P_0 ? HUoHimKFiuT.MySpirits : HUoHimKFiuT.RivalSpirits, P_1);
	}

	public void OnReplace(ReplaceSpirit change)
	{
		bool flag = change.Id == HUoHimKFiuT.MyUin;
		if ((flag || change.Id == HUoHimKFiuT.RivalUin) && change.OldIndex != change.NewIndex)
		{
			SpiritState spiritState = lIcHiS6Xq6w(flag, change.NewIndex);
			if (spiritState != null && spiritState.Id != 0)
			{
				FGFHixldyYR(flag, change.NewIndex, change.OldIndex, true);
			}
		}
	}

	private void FGFHixldyYR(bool P_0, int P_1, int P_2, bool P_3 = false)
	{
		int num = (P_0 ? D8SHF0mW0C9 : eVWHFEtRwr0);
		if (P_3 && num != P_1)
		{
			SpiritState spiritState = lIcHiS6Xq6w(P_0, P_1);
			if (spiritState != null && spiritState.Id != 0)
			{
				YRXHFbXpmmP[(P_0, P_1)] = new WanxiangEntry(spiritState.Id, 0);
			}
		}
		if (P_2 >= 1 && P_2 <= 6 && P_2 != P_1)
		{
			a9xHi1SEHx0.Add((P_0, P_2));
		}
		if (num >= 1 && num <= 6 && num != P_1)
		{
			a9xHi1SEHx0.Add((P_0, num));
		}
		a9xHi1SEHx0.Remove((P_0, P_1));
		kFBHiLOHbEF(P_0 ? P_1 : D8SHF0mW0C9, P_0 ? eVWHFEtRwr0 : P_1);
	}

	private int vlwHicjFZVT(bool P_0, int P_1)
	{
		if (!a9xHi1SEHx0.Contains((P_0, P_1)))
		{
			return P_1;
		}
		if (!P_0)
		{
			return eVWHFEtRwr0;
		}
		return D8SHF0mW0C9;
	}

	private bool XIwHiro0ZPE(AttackResInfo P_0)
	{
		int num = 2;
		while (true)
		{
			byte skillType = P_0.SkillType;
			while (true)
			{
				if (skillType == 1 || skillType == 5)
				{
					goto IL_0049;
				}
				goto IL_004d;
				IL_0058:
				if (CombatModel.t4ggvr3bS3v(P_0))
				{
					goto IL_0062;
				}
				goto IL_008c;
				IL_0049:
				bool flag = true;
				goto IL_0051;
				IL_0051:
				if (!flag)
				{
					num = 12;
					while (true)
					{
						switch (num)
						{
						case 993:
							break;
						case 1:
							goto end_IL_0007;
						default:
							goto end_IL_0034;
						case 4:
							goto IL_0049;
						case 3:
							goto IL_004d;
						case 0:
							goto IL_0058;
						case 5:
							goto IL_0062;
						case 12:
							goto IL_008c;
						}
						continue;
						end_IL_0007:
						break;
					}
					continue;
				}
				goto IL_0058;
				IL_0062:
				return a9xHi1SEHx0.Contains((P_0.OffenseId == HUoHimKFiuT.MyUin, P_0.OffenseIndex));
				IL_008c:
				return false;
				IL_004d:
				flag = false;
				goto IL_0051;
				end_IL_0034:
				break;
			}
		}
	}

	private int sSqHi54IsMQ(bool P_0, int P_1, bool P_2)
	{
		int num2 = (P_0 ? D8SHF0mW0C9 : eVWHFEtRwr0);
		if (P_2 && P_1 != num2)
		{
			SpiritState spiritState = lIcHiS6Xq6w(P_0, P_1);
			if (spiritState != null && spiritState.Id != 0)
			{
				FGFHixldyYR(P_0, P_1, num2);
			}
		}
		return vlwHicjFZVT(P_0, P_1);
	}

	private void kFBHiLOHbEF(int P_0, int P_1)
	{
		(bool, int, int)[] array = new(bool, int, int)[2]
		{
			(true, D8SHF0mW0C9, P_0),
			(false, eVWHFEtRwr0, P_1)
		};
		int i = 0;
		for (; i < array.Length; i++)
		{
			(bool, int, int) tuple = array[i];
			bool item = tuple.Item1;
			int item2 = tuple.Item2;
			int item3 = tuple.Item3;
			if (item2 != item3)
			{
				YRXHFbXpmmP.Remove((item, item2));
				MVYHitN80it.Remove((item, item2));
				vEnHiNTCanS.Remove((item, item2));
				myUHi2tHwUN.Remove((item, item2));
				DjUHi9svltX.Remove((item, item2));
				yEOHikhQCbm.Remove((item, item2));
				HRQHipjHtkQ.Remove((item, item2));
				HvhHizUa5nl.Remove((item, item2));
				VJ6HisRMq0L.Remove((item, item2));
				a5JHiAilQ54.Remove((item, item2));
				SpiritState spiritState = lIcHiS6Xq6w(item, item2);
				if (spiritState != null)
				{
					spiritState.ZhanYeStates = 0;
					int zhanYe = (spiritState.ZhanActions = 0);
					spiritState.ZhanYe = zhanYe;
					vjxHi8VAa5E(spiritState);
				}
			}
			SpiritState spiritState2 = lIcHiS6Xq6w(item, item3);
			if (spiritState2 != null)
			{
				WanxiangEntry value;
				if (spiritState2.Id == 0)
				{
				}
				else if (!YRXHFbXpmmP.TryGetValue((item, item3), out value) || value.MExu1Y68BVZ() != spiritState2.Id)
				{
					YRXHFbXpmmP[(item, item3)] = new WanxiangEntry(spiritState2.Id, (item2 == 0 && HUoHimKFiuT.Round == 0 && HUoHimKFiuT.StartedAt != default(DateTime)) ? new int?(0) : ((int?)null));
				}
			}
			if (RuleBook.Is(spiritState2, PassiveKind.WuSheng) && !MVYHitN80it.ContainsKey((item, item3)))
			{
				bool flag = ((IEnumerable<ushort>)spiritState2.SkillIds).Contains((ushort)3694);
				HashSet<Counter> hashSet = new HashSet<Counter>
				{
					new Counter(0, 0, 0, 0, false, flag)
				};
				if (!flag && spiritState2.SkillIds.Any((ushort id) => id == 0))
				{
					hashSet.Add(new Counter(0, 0, 0, 0, false, true));
				}
				MVYHitN80it[(item, item3)] = hashSet;
			}
		}
		D8SHF0mW0C9 = P_0;
		eVWHFEtRwr0 = P_1;
		Refresh();
	}

	public void Refresh()
	{
		foreach (KeyValuePair<(bool, int), HashSet<Counter>> item in MVYHitN80it)
		{
			item.Deconstruct(out var key, out var value);
			(bool, int) tuple = key;
			HashSet<Counter> source = value;
			CallbackScope39_0 CS_0024_003C_003E8__locals10 = new CallbackScope39_0();
			CS_0024_003C_003E8__locals10.gexufFo4H5M = lIcHiS6Xq6w(tuple.Item1, tuple.Item2);
			if (CS_0024_003C_003E8__locals10.gexufFo4H5M != null)
			{
				CS_0024_003C_003E8__locals10.gexufFo4H5M.ZhanYeStates = source.Aggregate(0, (int mask, Counter s) => mask | (1 << s.aOEuAvWTSo3()));
				CS_0024_003C_003E8__locals10.gexufFo4H5M.ZhanYe = Enumerable.Range(0, 5).First((int n) => (CS_0024_003C_003E8__locals10.gexufFo4H5M.ZhanYeStates & (1 << n)) != 0);
				CS_0024_003C_003E8__locals10.gexufFo4H5M.ZhanActions = source.Min((Counter s) => s.au1uAZltpw3());
				CS_0024_003C_003E8__locals10.gexufFo4H5M.ZhanPassiveStates = source.Aggregate(0, (int mask, Counter s) => mask | ((!s.rfbuA9QfpWT()) ? 1 : 2));
				Counter[] source2 = source.Where((Counter s) => s.rfbuA9QfpWT()).ToArray();
				CS_0024_003C_003E8__locals10.gexufFo4H5M.ZhanActionProgressStates = source2.Aggregate(0, (int mask, Counter s) => mask | (1 << s.au1uAZltpw3()));
				CS_0024_003C_003E8__locals10.gexufFo4H5M.ZhanResistProgressStates = source2.Aggregate(0, (int mask, Counter s) => mask | (1 << s.Tr1uAtWRlGH()));
				CS_0024_003C_003E8__locals10.gexufFo4H5M.ZhanWeakProgressStates = source2.Aggregate(0, (int mask, Counter s) => mask | (1 << s.qmVuAhn49ld()));
			}
		}
	}

	private static void vjxHi8VAa5E(SpiritState P_0)
	{
		int num = (P_0.ZhanPassiveStates = 0);
		int num3 = (P_0.ZhanWeakProgressStates = num);
		int zhanActionProgressStates = (P_0.ZhanResistProgressStates = num3);
		P_0.ZhanActionProgressStates = zhanActionProgressStates;
	}

	private void qWIHiO2HMtA((bool, int) P_0, Func<Counter, IEnumerable<Counter>> change)
	{
		if (MVYHitN80it.TryGetValue(P_0, out HashSet<Counter> value))
		{
			MVYHitN80it[P_0] = value.SelectMany(change).ToHashSet();
		}
	}

	private static Counter tJFHiDInjEU(Counter P_0)
	{
		if (!P_0.rfbuA9QfpWT())
		{
			return P_0;
		}
		Counter result = P_0;
		result.IdIuAUA5uWt((P_0.au1uAZltpw3() + 1) % 2);
		result.AgGuAB7364M(Math.Min(4, P_0.aOEuAvWTSo3() + ((P_0.au1uAZltpw3() == 1) ? 1 : 0)));
		return result;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat)
	{
		CallbackScope43_0 CS_0024_003C_003E8__locals19 = new CallbackScope43_0();
		if (result.Round < aXTHFuZBA51)
		{
			return;
		}
		(bool, int)[] array;
		int i;
		if (result.Round > aXTHFuZBA51)
		{
			if (result.Round - aXTHFuZBA51 > 1)
			{
				array = YRXHFbXpmmP.Keys.ToArray();
				i = 0;
				for (; i < array.Length; i++)
				{
					(bool, int) key = array[i];
					Dictionary<(bool, int), WanxiangEntry> yRXHFbXpmmP = YRXHFbXpmmP;
					WanxiangEntry value = YRXHFbXpmmP[key];
					value.RK9u1F0BEmC(null);
					yRXHFbXpmmP[key] = value;
				}
			}
			aXTHFuZBA51 = result.Round;
			ULMHidOjt57();
			(uint, List<SpiritState>)[] array2 = new(uint, List<SpiritState>)[2]
			{
				(HUoHimKFiuT.MyUin, HUoHimKFiuT.MySpirits),
				(HUoHimKFiuT.RivalUin, HUoHimKFiuT.RivalSpirits)
			};
			for (i = 0; i < array2.Length; i++)
			{
				(uint, List<SpiritState>) tuple = array2[i];
				var (item, _) = tuple;
				foreach (SpiritState item3 in tuple.Item2.Where((SpiritState s) => s.PpKnown))
				{
					nl0HiQH7AOU[(item, item3.Index)] = (byte[])item3.Pps.Clone();
				}
			}
		}
		SyncActive();
		AkWHiFRJK0L(result, cat);
		CS_0024_003C_003E8__locals19.h2bufnw09sP = new HashSet<uint>();
		foreach (FightBlock block in result.Blocks)
		{
			if (!(block.Value is AttackResInfo { SkillType: var skillType } attackResInfo))
			{
				continue;
			}
			if (skillType < 1 || skillType > 4 || XIwHiro0ZPE(attackResInfo) || (attackResInfo.OffenseId != HUoHimKFiuT.MyUin && attackResInfo.OffenseId != HUoHimKFiuT.RivalUin))
			{
				continue;
			}
			if (UsmHiwQHDV5.TryAdd(attackResInfo.OffenseId, attackResInfo))
			{
				CS_0024_003C_003E8__locals19.h2bufnw09sP.Add(attackResInfo.OffenseId);
			}
			else
			{
				if (Y2IHiClVoIs.Contains(attackResInfo.OffenseId))
				{
					continue;
				}
				AttackResInfo attackResInfo2 = UsmHiwQHDV5[attackResInfo.OffenseId];
				if (attackResInfo2 != null && attackResInfo2.SkillType == 1 && attackResInfo.SkillType == 1 && attackResInfo.OffenseIndex == attackResInfo2.OffenseIndex && !SpZHi70eTev(attackResInfo, attackResInfo2))
				{
					if (CombatModel.t4ggvr3bS3v(attackResInfo2) && !CombatModel.t4ggvr3bS3v(attackResInfo))
					{
						UsmHiwQHDV5[attackResInfo.OffenseId] = attackResInfo;
						CS_0024_003C_003E8__locals19.h2bufnw09sP.Add(attackResInfo.OffenseId);
					}
				}
			}
		}
		array = (from p in DjUHi9svltX
			where CS_0024_003C_003E8__locals19.h2bufnw09sP.Contains(p.Value.DefenseId)
			select p.Key).ToArray();
		i = 0;
		for (; i < array.Length; i++)
		{
			(bool, int) tuple3 = array[i];
			ovTHi3bFd51(tuple3, cat);
		}
		foreach (FightBlock block2 in result.Blocks)
		{
			CallbackScope43_1 CS_0024_003C_003E8__locals21 = new CallbackScope43_1();
			if (!(block2.Value is AttackResInfo attackResInfo3))
			{
				continue;
			}
			bool flag = attackResInfo3.OffenseId == HUoHimKFiuT.MyUin;
			if ((!flag && attackResInfo3.OffenseId != HUoHimKFiuT.RivalUin) || XIwHiro0ZPE(attackResInfo3))
			{
				continue;
			}
			int num4;
			int num5;
			if (attackResInfo3.SkillType == 2)
			{
				uint skillId = attackResInfo3.SkillId;
				if (skillId >= 1 && skillId <= 6)
				{
					SpiritState spiritState = lIcHiS6Xq6w(flag, (int)attackResInfo3.SkillId);
					if (spiritState != null && spiritState.Id != 0)
					{
						num4 = (int)attackResInfo3.SkillId;
						if (num4 <= 0)
						{
							goto IL_065b;
						}
						num5 = num4;
						goto IL_0d58;
					}
				}
			}
			num4 = 0;
			goto IL_065b;
			IL_0d58:
			int item2 = num5;
			if (num4 > 0)
			{
				FGFHixldyYR(flag, num4, attackResInfo3.OffenseIndex, true);
			}
			byte skillType2 = attackResInfo3.SkillType;
			bool flag2 = ((skillType2 == 1 || skillType2 == 5) ? true : false);
			bool flag3 = flag2 && !CombatModel.t4ggvr3bS3v(attackResInfo3);
			int num6 = sSqHi54IsMQ(true, HUoHimKFiuT.pgCgvcQMYPb(attackResInfo3, HUoHimKFiuT.MyUin, D8SHF0mW0C9), flag3);
			int num7 = sSqHi54IsMQ(false, HUoHimKFiuT.pgCgvcQMYPb(attackResInfo3, HUoHimKFiuT.RivalUin, eVWHFEtRwr0), flag3);
			if (RVcHih6Lk2O.Add(JsonSerializer.Serialize(new { attackResInfo3.OffenseId, attackResInfo3.OffenseIndex, attackResInfo3.DefenseId, attackResInfo3.DefenseIndex, attackResInfo3.SkillType, attackResInfo3.SkillId })))
			{
				kFBHiLOHbEF((num6 > 0) ? num6 : D8SHF0mW0C9, (num7 > 0) ? num7 : eVWHFEtRwr0);
			}
			AttackResInfo value2;
			bool flag4 = UsmHiwQHDV5.TryGetValue(attackResInfo3.OffenseId, out value2) && SpZHi70eTev(attackResInfo3, value2);
			bool flag5 = flag4 && Y2IHiClVoIs.Add(attackResInfo3.OffenseId);
			CS_0024_003C_003E8__locals21.B3OufV15DUj = (flag ? HUoHimKFiuT.RivalUin : HUoHimKFiuT.MyUin);
			bool value3 = Y2IHiClVoIs.Contains(CS_0024_003C_003E8__locals21.B3OufV15DUj);
			(bool, int) tuple4 = (flag, item2);
			jV6HiJtm1fK(attackResInfo3, tuple4, flag5);
			flag2 = attackResInfo3.SkillId == 3694;
			if (flag2)
			{
				skillType2 = attackResInfo3.SkillType;
				bool flag6 = ((skillType2 == 1 || skillType2 == 5) ? true : false);
				flag2 = flag6;
			}
			if (flag2 && MVYHitN80it.TryGetValue(tuple4, out HashSet<Counter> value4))
			{
				MVYHitN80it[tuple4] = value4.Select(delegate(Counter s)
				{
					Counter result2 = s;
					result2.dTOuAkMFNu7(true);
					return result2;
				}).ToHashSet();
				if (vEnHiNTCanS.TryGetValue(tuple4, out Counter[] value5))
				{
					vEnHiNTCanS[tuple4] = value5.Select(delegate(Counter s)
					{
						Counter result2 = s;
						result2.dTOuAkMFNu7(true);
						return result2;
					}).ToArray();
				}
			}
			foreach (AttackAffect attackAffect2 in attackResInfo3.AttackAffects)
			{
				if (attackAffect2.IsPp)
				{
					nl0HiQH7AOU[(attackAffect2.Id, attackAffect2.Index)] = (byte[])attackAffect2.PpVar.Clone();
				}
			}
			if (flag5 && MVYHitN80it.TryGetValue(tuple4, out HashSet<Counter> value6))
			{
				vEnHiNTCanS[tuple4] = value6.ToArray();
				myUHi2tHwUN[tuple4] = value3;
				VJ6HisRMq0L[tuple4] = new List<(int[], bool)>();
				yEOHikhQCbm[tuple4] = ((attackResInfo3.SkillId != 3698 && nl0HiQH7AOU.TryGetValue((CS_0024_003C_003E8__locals21.B3OufV15DUj, attackResInfo3.DefenseIndex), out byte[] value7)) ? ((byte[])value7.Clone()) : null);
				(uint, int, uint) tuple5 = KXOHi4qXAh4(CS_0024_003C_003E8__locals21.B3OufV15DUj, attackResInfo3.DefenseIndex);
				if (FteHifF9IUQ.Contains(tuple5))
				{
					HvhHizUa5nl[tuple4] = tuple5;
				}
				else
				{
					HvhHizUa5nl.Remove(tuple4);
				}
			}
			if (flag4 && vEnHiNTCanS.ContainsKey(tuple4))
			{
				if (!DjUHi9svltX.TryGetValue(tuple4, out CS_0024_003C_003E8__locals21.pQ0ufl3SV6T))
				{
					Dictionary<(bool, int), AttackResInfo> djUHi9svltX = DjUHi9svltX;
					AttackResInfo obj = new AttackResInfo
					{
						OffenseId = attackResInfo3.OffenseId,
						OffenseIndex = attackResInfo3.OffenseIndex,
						DefenseId = attackResInfo3.DefenseId,
						DefenseIndex = attackResInfo3.DefenseIndex,
						OffenseType = attackResInfo3.OffenseType,
						DefenseType = attackResInfo3.DefenseType,
						SkillType = attackResInfo3.SkillType,
						SkillId = attackResInfo3.SkillId,
						IsMiss = attackResInfo3.IsMiss
					};
					AttackResInfo value8 = obj;
					CS_0024_003C_003E8__locals21.pQ0ufl3SV6T = obj;
					djUHi9svltX[tuple4] = value8;
				}
				CS_0024_003C_003E8__locals21.pQ0ufl3SV6T.IsMiss |= attackResInfo3.IsMiss;
				if (CS_0024_003C_003E8__locals21.pQ0ufl3SV6T.DefenseIndex == 0 && attackResInfo3.DefenseIndex > 0)
				{
					CS_0024_003C_003E8__locals21.pQ0ufl3SV6T.DefenseId = attackResInfo3.DefenseId;
					CS_0024_003C_003E8__locals21.pQ0ufl3SV6T.DefenseIndex = attackResInfo3.DefenseIndex;
				}
				if (CS_0024_003C_003E8__locals21.pQ0ufl3SV6T.SkillId != 3698)
				{
					AttackAffect attackAffect = attackResInfo3.AttackAffects.LastOrDefault(delegate(AttackAffect af)
					{
						return af.Id == CS_0024_003C_003E8__locals21.B3OufV15DUj && af.Index == CS_0024_003C_003E8__locals21.pQ0ufl3SV6T.DefenseIndex && af.IsPp;
					});
					if (attackAffect != null)
					{
						yEOHikhQCbm[tuple4] = (byte[])attackAffect.PpVar.Clone();
					}
				}
				else
				{
					NZYHiY0UTKj(tuple4, attackResInfo3, CS_0024_003C_003E8__locals21.pQ0ufl3SV6T, CS_0024_003C_003E8__locals21.B3OufV15DUj);
				}
				xueHiaYAYOm(tuple4, attackResInfo3);
				ovTHi3bFd51(tuple4, cat);
			}
			foreach (AttackAffect attackAffect3 in attackResInfo3.AttackAffects)
			{
				if (attackAffect3.IsPp)
				{
					AsAHii664p5(attackAffect3.Id, attackAffect3.Index, attackAffect3.PpVar);
				}
			}
			if (!flag4 || attackResInfo3.SkillType != 1)
			{
				continue;
			}
			CombatSkill combatSkill = cat?.Skill(attackResInfo3.SkillId);
			if (combatSkill == null)
			{
			}
			else
			{
				if (combatSkill.PowerValue <= 0 || attackResInfo3.IsMiss)
				{
					continue;
				}
				using List<AttackAffect>.Enumerator enumerator3 = attackResInfo3.AttackAffects.GetEnumerator();
				while (enumerator3.MoveNext())
				{
					AttackAffect current5 = enumerator3.Current;
					if (current5.Id != CS_0024_003C_003E8__locals21.B3OufV15DUj || current5.Index != attackResInfo3.DefenseIndex)
					{
						continue;
					}
					if (current5.HpVar.HitTimes == 0 || (current5.HpVar.HpV >= 0 && !attackResInfo3.IsHurt))
					{
						continue;
					}
					uint skillId = attackResInfo3.SkillId;
					if ((skillId - 3695 <= 1 || skillId == 3698) ? true : false)
					{
						if (current5.HpVar.HpV > 0 || !IFWHiRqrobD.Add((attackResInfo3.OffenseId, attackResInfo3.OffenseIndex, attackResInfo3.DefenseId, attackResInfo3.DefenseIndex, attackResInfo3.SkillId)))
						{
							continue;
						}
					}
					if (mOdHiXrythN.Add(JsonSerializer.Serialize(new { attackResInfo3.OffenseId, attackResInfo3.OffenseIndex, attackResInfo3.SkillType, attackResInfo3.SkillId, attackResInfo3.DefenseId, attackResInfo3.DefenseIndex, current5.Id, current5.Index, current5.HpVar, current5.RestrainType })))
					{
						int[] counts = ((current5.HpVar.HitTimes <= 1) ? new int[1] { 1 } : new int[2]
						{
							1,
							current5.HpVar.HitTimes
						});
						sbyte restrainType = current5.RestrainType;
						if ((uint)(restrainType - -3) <= 1u)
						{
							Aq8HinXEbXc(tuple4, counts, true, cat);
						}
						restrainType = current5.RestrainType;
						if ((uint)(restrainType - 2) <= 1u)
						{
							Aq8HinXEbXc((!flag, current5.Index), counts, false, cat);
						}
						else
						{
						}
					}
				}
			}
			continue;
			IL_065b:
			num5 = attackResInfo3.OffenseIndex;
			goto IL_0d58;
		}
		Refresh();
	}

	private void jV6HiJtm1fK(AttackResInfo action, (bool, int) P_1, bool P_2)
	{
		bool flag = action.SkillId != 3696;
		if (!flag)
		{
			byte skillType = action.SkillType;
			bool flag2;
			if (skillType != 1 && skillType != 5)
			{
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			flag = !flag2;
		}
		if (flag)
		{
			return;
		}
		WanxiangEntry value;
		int? num2 = ((YRXHFbXpmmP.TryGetValue(P_1, out value) && lIcHiS6Xq6w(P_1.Item1, P_1.Item2)?.Id == value.MExu1Y68BVZ()) ? value.tIfu1i4Hwmm() : ((int?)null));
		if (P_2 && action.SkillType == 1)
		{
			int? num4;
			if (!num2.HasValue)
			{
				int? num3 = null;
				num4 = num3;
			}
			else
			{
				int valueOrDefault = num2.GetValueOrDefault();
				num4 = valueOrDefault + 1;
			}
			num2 = num4;
			SpiritState spiritState = lIcHiS6Xq6w(P_1.Item1, P_1.Item2);
			if (spiritState != null && spiritState.Id != 0)
			{
				YRXHFbXpmmP[P_1] = new WanxiangEntry(spiritState.Id, num2);
			}
		}
		RD7HFynHbWB.TryAdd((action.OffenseId, action.OffenseIndex, action.SkillType), num2);
	}

	public SkillCastEvent WithWanxiangReadout(SkillCastEvent cast)
	{
		int? value;
		if (cast.SkillId == 3696)
		{
			return cast with
			{
				WanxiangUses = ((cast.Round == aXTHFuZBA51 && RD7HFynHbWB.TryGetValue((cast.CasterUin, cast.CasterIndex, cast.SkillType), out value)) ? value : ((int?)null))
			};
		}
		return cast;
	}

	private void ULMHidOjt57()
	{
		UsmHiwQHDV5.Clear();
		Y2IHiClVoIs.Clear();
		RVcHih6Lk2O.Clear();
		mOdHiXrythN.Clear();
		nl0HiQH7AOU.Clear();
		IFWHiRqrobD.Clear();
		vEnHiNTCanS.Clear();
		myUHi2tHwUN.Clear();
		DjUHi9svltX.Clear();
		yEOHikhQCbm.Clear();
		HRQHipjHtkQ.Clear();
		VJ6HisRMq0L.Clear();
		wQdHiTPUfke.Clear();
		a5JHiAilQ54.Clear();
		HvhHizUa5nl.Clear();
		RD7HFynHbWB.Clear();
	}

	private void NZYHiY0UTKj((bool, int) key, AttackResInfo P_1, AttackResInfo P_2, uint P_3)
	{
		(string, bool) value;
		bool flag = HRQHipjHtkQ.TryGetValue(key, out value);
		int num2 = -1;
		for (int i = 0; i < P_1.AttackAffects.Count; i++)
		{
			AttackAffect attackAffect = P_1.AttackAffects[i];
			if (attackAffect.Id == P_3 && attackAffect.Index == P_2.DefenseIndex && attackAffect.HpVar.HitTimes != 0 && attackAffect.HpVar.HpV <= 0 && (attackAffect.HpVar.HpV != 0 || P_1.IsHurt))
			{
				string text = JsonSerializer.Serialize(attackAffect.HpVar);
				if (!flag)
				{
					HRQHipjHtkQ[key] = (text, attackAffect.HpVar.HpLeft > 0);
				}
				if (!flag || (value.Item2 && value.Item1 == text))
				{
					num2 = i;
				}
				break;
			}
		}
		int num3 = ((num2 >= 0) ? (num2 + 1) : ((!HRQHipjHtkQ.ContainsKey(key)) ? P_1.AttackAffects.Count : 0));
		for (int j = 0; j < num3; j++)
		{
			AttackAffect attackAffect2 = P_1.AttackAffects[j];
			if (attackAffect2.Id != P_3 || attackAffect2.Index != P_2.DefenseIndex || !attackAffect2.IsPp)
			{
				continue;
			}
			AsAHii664p5(attackAffect2.Id, attackAffect2.Index, attackAffect2.PpVar);
			if (attackAffect2.PpVar.Length >= 4 && attackAffect2.PpVar.Take(4).Any((byte n) => n > 0))
			{
				HvhHizUa5nl[key] = KXOHi4qXAh4(attackAffect2.Id, attackAffect2.Index);
			}
			if (attackAffect2.Id != HUoHimKFiuT.RivalUin)
			{
				goto IL_02d6;
			}
			if (!MeQHFgxP8ov)
			{
				if (Y1mHFHTHVvQ)
				{
					goto IL_02d6;
				}
			}
			bool flag2 = !d3lHieTGpAA(key, attackAffect2.Id, attackAffect2.Index);
			goto IL_02df;
			IL_02d6:
			flag2 = false;
			goto IL_02df;
			IL_02df:
			yEOHikhQCbm[key] = ((attackAffect2.PpVar.Length >= 4 && !flag2) ? ((byte[])attackAffect2.PpVar.Clone()) : null);
		}
	}

	private (uint, int, uint) KXOHi4qXAh4(uint P_0, int P_1)
	{
		return (P_0, P_1, lIcHiS6Xq6w(P_0 == HUoHimKFiuT.MyUin, P_1)?.Id ?? 0);
	}

	private bool d3lHieTGpAA((bool, int) P_0, uint P_1, int P_2)
	{
		if (HvhHizUa5nl.TryGetValue(P_0, out var value))
		{
			(uint, int, uint) tuple = value;
			(uint, int, uint) tuple2 = KXOHi4qXAh4(P_1, P_2);
			if (tuple.Item1 == tuple2.Item1 && tuple.Item2 == tuple2.Item2)
			{
				return tuple.Item3 == tuple2.Item3;
			}
			return false;
		}
		return false;
	}

	private void AsAHii664p5(uint P_0, int P_1, byte[] P_2)
	{
		if ((P_0 == HUoHimKFiuT.MyUin || P_0 == HUoHimKFiuT.RivalUin) && P_2.Length >= 4)
		{
			if (P_2.Take(4).Any((byte n) => n > 0))
			{
				FteHifF9IUQ.Add(KXOHi4qXAh4(P_0, P_1));
			}
		}
	}

	private void AkWHiFRJK0L(FightResult P_0, CombatCatalog? cat)
	{
		int num = 24;
		bool flag = default(bool);
		(bool, int) tuple3 = default((bool, int));
		AttackResInfo attackResInfo2 = default(AttackResInfo);
		byte[] valueOrDefault = default(byte[]);
		bool flag2 = default(bool);
		int num2 = default(int);
		KeyValuePair<(bool, int), AttackResInfo>[] array2 = default(KeyValuePair<(bool, int), AttackResInfo>[]);
		(uint, List<SpiritState>)[] array = default((uint, List<SpiritState>)[]);
		byte combatType = default(byte);
		KeyValuePair<(bool, int), AttackResInfo> keyValuePair2 = default(KeyValuePair<(bool, int), AttackResInfo>);
		IEnumerator<SpiritState> enumerator = default(IEnumerator<SpiritState>);
		uint item = default(uint);
		while (true)
		{
			switch (num)
			{
			case 1023:
				break;
			case 17:
				flag = MeQHFgxP8ov;
				goto case 25;
			case 29:
				ovTHi3bFd51(tuple3, cat);
				goto IL_00c4;
			case 12:
				if (attackResInfo2.DefenseId != HUoHimKFiuT.RivalUin)
				{
					goto IL_00c4;
				}
				goto case 6;
			case 2:
				if (valueOrDefault == null || valueOrDefault.Length < 4 || !valueOrDefault.Take(4).All((byte n) => n == 0))
				{
					goto IL_00c4;
				}
				goto case 31;
			case 7:
				flag2 = Y1mHFHTHVvQ;
				combatType = HUoHimKFiuT.CombatType;
				if ((uint)combatType <= 17u)
				{
					goto case 30;
				}
				goto case 33;
			case 30:
				if (combatType == 3)
				{
					goto case 28;
				}
				goto case 4;
			case 15:
				if (num2 < array2.Length)
				{
					goto case 18;
				}
				return;
			case 1:
			case 22:
				flag = false;
				goto case 5;
			case 34:
				if (attackResInfo2.SkillId != 3698)
				{
					goto IL_00c4;
				}
				goto case 12;
			case 24:
				array = new(uint, List<SpiritState>)[2]
				{
					(HUoHimKFiuT.MyUin, HUoHimKFiuT.MySpirits),
					(HUoHimKFiuT.RivalUin, HUoHimKFiuT.RivalSpirits)
				};
				goto case 23;
			case 23:
				num2 = 0;
				goto case 14;
			case 35:
				if (!Y1mHFHTHVvQ)
				{
					goto case 27;
				}
				goto case 21;
			case 9:
				if (d3lHieTGpAA(tuple3, attackResInfo2.DefenseId, attackResInfo2.DefenseIndex))
				{
					goto IL_00c4;
				}
				valueOrDefault = yEOHikhQCbm.GetValueOrDefault(tuple3);
				goto case 2;
			case 6:
				if (MeQHFgxP8ov)
				{
					ovTHi3bFd51(tuple3, cat);
					goto IL_00c4;
				}
				goto case 9;
			case 27:
				array2 = DjUHi9svltX.ToArray();
				goto case 3;
			case 28:
				flag = true;
				goto case 5;
			case 25:
				combatType = HUoHimKFiuT.CombatType;
				if ((uint)(combatType - 1) <= 1u)
				{
					goto case 10;
				}
				goto case 16;
			case 10:
				flag2 = true;
				num = 42;
				goto case 11;
			case 32:
				(tuple3, attackResInfo2) = (KeyValuePair<(bool, int), AttackResInfo>)(keyValuePair2);
				goto case 34;
			case 16:
			case 20:
				flag2 = false;
				goto case 11;
			case 31:
				yEOHikhQCbm[tuple3] = null;
				goto case 29;
			case 14:
				if (num2 >= array.Length)
				{
					goto case 17;
				}
				goto case 0;
			case 8:
			case 19:
				return;
			case 21:
				if (!MeQHFgxP8ov)
				{
					return;
				}
				goto case 27;
			case 4:
				if (combatType != 17)
				{
					goto case 1;
				}
				goto case 28;
			case 33:
				if (combatType != 21 && combatType != 23)
				{
					goto case 1;
				}
				goto case 28;
			case 3:
				num2 = 0;
				goto case 15;
			default:
				try
				{
					while (enumerator.MoveNext())
					{
						SpiritState current = enumerator.Current;
						AsAHii664p5(item, current.Index, current.Pps);
					}
				}
				finally
				{
					enumerator?.Dispose();
				}
				num2++;
				goto case 14;
			case 18:
				keyValuePair2 = array2[num2];
				goto case 32;
			case 0:
			{
				(uint, List<SpiritState>) tuple = array[num2];
				item = tuple.Item1;
				enumerator = tuple.Item2.Where((SpiritState s) => s.PpKnown).GetEnumerator();
				goto default;
			}
			case 11:
			case 42:
				MeQHFgxP8ov = flag | (flag2 || P_0.Blocks.Any(delegate(FightBlock fightBlock)
				{
					if (!(fightBlock.Value is AttackResInfo attackResInfo3))
					{
						return false;
					}
					if (attackResInfo3.OffenseId == HUoHimKFiuT.RivalUin)
					{
						if (attackResInfo3.OffenseType == 2)
						{
							goto IL_0033;
						}
					}
					if (attackResInfo3.DefenseId != HUoHimKFiuT.RivalUin || attackResInfo3.DefenseType != 2)
					{
						return attackResInfo3.AttackAffects.Any((AttackAffect attackAffect) => attackAffect.Id == HUoHimKFiuT.RivalUin && attackAffect.Type == 2);
					}
					goto IL_0033;
					IL_0033:
					return true;
				}));
				goto case 7;
			case 5:
			case 13:
				{
					Y1mHFHTHVvQ = flag2 | (flag || P_0.Blocks.Any(delegate(FightBlock fightBlock)
					{
						if (!(fightBlock.Value is AttackResInfo attackResInfo3))
						{
							return false;
						}
						if (attackResInfo3.OffenseId != HUoHimKFiuT.RivalUin || attackResInfo3.OffenseType != 3)
						{
							if (attackResInfo3.DefenseId == HUoHimKFiuT.RivalUin)
							{
								if (attackResInfo3.DefenseType == 3)
								{
									goto IL_0028;
								}
							}
							return attackResInfo3.AttackAffects.Any((AttackAffect attackAffect) => attackAffect.Id == HUoHimKFiuT.RivalUin && attackAffect.Type == 3);
						}
						goto IL_0028;
						IL_0028:
						return true;
					}));
					goto case 35;
				}
				IL_00c4:
				num2++;
				goto case 15;
			}
		}
	}

	private static bool SpZHi70eTev(AttackResInfo P_0, AttackResInfo P_1)
	{
		if (P_0.OffenseId == P_1.OffenseId && P_0.OffenseIndex == P_1.OffenseIndex && P_0.SkillType == P_1.SkillType)
		{
			return P_0.SkillId == P_1.SkillId;
		}
		return false;
	}

	private void Aq8HinXEbXc((bool, int) P_0, int[] counts, bool P_2, CombatCatalog? cat)
	{
		CallbackScope53_0 CS_0024_003C_003E8__locals6 = new CallbackScope53_0();
		CS_0024_003C_003E8__locals6.LanufWhUABN = counts;
		CS_0024_003C_003E8__locals6.heJufqjj4Vn = P_2;
		if (vEnHiNTCanS.ContainsKey(P_0) && VJ6HisRMq0L.TryGetValue(P_0, out List<(int[], bool)> value) && DjUHi9svltX.ContainsKey(P_0))
		{
			value.Add((CS_0024_003C_003E8__locals6.LanufWhUABN, CS_0024_003C_003E8__locals6.heJufqjj4Vn));
			ovTHi3bFd51(P_0, cat);
		}
		else
		{
			qWIHiO2HMtA(P_0, (Counter s) => kFPHiIQaXA9(s, CS_0024_003C_003E8__locals6.LanufWhUABN, CS_0024_003C_003E8__locals6.heJufqjj4Vn));
		}
	}

	private void xueHiaYAYOm((bool, int) P_0, AttackResInfo chunk)
	{
		if (chunk.SkillId != 3695 || chunk.SkillType != 1)
		{
			return;
		}
		(bool, int?) valueOrDefault = a5JHiAilQ54.GetValueOrDefault(P_0);
		foreach (AttackAffect attackAffect in chunk.AttackAffects)
		{
			if (attackAffect.HpVar.HitTimes != 0 && !attackAffect.IsPp)
			{
				if (attackAffect.Id == chunk.DefenseId && attackAffect.Index == chunk.DefenseIndex && attackAffect.HpVar.HpV < 0)
				{
					valueOrDefault.Item1 = true;
				}
				if (valueOrDefault.Item1 && attackAffect.Id == chunk.OffenseId && attackAffect.Index == chunk.OffenseIndex && attackAffect.HpVar.HpV == 80)
				{
					valueOrDefault.Item2 = ((chunk.MyDetreat == 0) ? 100 : chunk.MyDetreat);
				}
			}
		}
		a5JHiAilQ54[P_0] = valueOrDefault;
	}

	private void ovTHi3bFd51((bool, int) P_0, CombatCatalog? cat)
	{
		CallbackScope55_0 CS_0024_003C_003E8__locals60 = new CallbackScope55_0();
		CS_0024_003C_003E8__locals60.fBVufwOjiOc = this;
		CS_0024_003C_003E8__locals60.FB2ufCedP7o = P_0;
		CS_0024_003C_003E8__locals60.rEJufQVUNVF = cat;
		if (!MVYHitN80it.ContainsKey(CS_0024_003C_003E8__locals60.FB2ufCedP7o) || !vEnHiNTCanS.TryGetValue(CS_0024_003C_003E8__locals60.FB2ufCedP7o, out Counter[] value) || !DjUHi9svltX.TryGetValue(CS_0024_003C_003E8__locals60.FB2ufCedP7o, out CS_0024_003C_003E8__locals60.yxfufmlY8jR) || !VJ6HisRMq0L.TryGetValue(CS_0024_003C_003E8__locals60.FB2ufCedP7o, out List<(int[], bool)> value2))
		{
			return;
		}
		uint key = (CS_0024_003C_003E8__locals60.FB2ufCedP7o.Item1 ? HUoHimKFiuT.RivalUin : HUoHimKFiuT.MyUin);
		UsmHiwQHDV5.TryGetValue(key, out CS_0024_003C_003E8__locals60.D7kuft98VD1);
		CS_0024_003C_003E8__locals60.UPAufh288wL = lIcHiS6Xq6w(CS_0024_003C_003E8__locals60.FB2ufCedP7o.Item1, CS_0024_003C_003E8__locals60.FB2ufCedP7o.Item2);
		CS_0024_003C_003E8__locals60.JxNufXUlAXe = lIcHiS6Xq6w(!CS_0024_003C_003E8__locals60.FB2ufCedP7o.Item1, CS_0024_003C_003E8__locals60.yxfufmlY8jR.DefenseIndex);
		CS_0024_003C_003E8__locals60.pm0ufR1mVO4 = yEOHikhQCbm.GetValueOrDefault(CS_0024_003C_003E8__locals60.FB2ufCedP7o);
		CS_0024_003C_003E8__locals60.q0kufNlttuh = MeQHFgxP8ov && CS_0024_003C_003E8__locals60.yxfufmlY8jR.DefenseId == HUoHimKFiuT.RivalUin;
		CS_0024_003C_003E8__locals60.PeRuf2WxTl1 = false;
		if (CS_0024_003C_003E8__locals60.q0kufNlttuh)
		{
			if (CS_0024_003C_003E8__locals60.yxfufmlY8jR.SkillId == 3695)
			{
				if (CS_0024_003C_003E8__locals60.yxfufmlY8jR.SkillType == 1 && !CS_0024_003C_003E8__locals60.yxfufmlY8jR.IsMiss && value.Length != 0 && value.All((Counter s) => s.aOEuAvWTSo3() == 4) && CS_0024_003C_003E8__locals60.UPAufh288wL != null && CS_0024_003C_003E8__locals60.UPAufh288wL.SkillIds.All((ushort id) => id != 0) && !((IEnumerable<ushort>)CS_0024_003C_003E8__locals60.UPAufh288wL.SkillIds).Contains((ushort)3697) && a5JHiAilQ54.TryGetValue(CS_0024_003C_003E8__locals60.FB2ufCedP7o, out var value3))
				{
					int? item = value3.Item2;
					if (item.HasValue)
					{
						CS_0024_003C_003E8__locals60.FmyufZrwuSo = item.GetValueOrDefault();
						IEnumerable<Counter> source = value.Select(delegate(Counter s)
						{
							Counter jejAoQuAIbNdU51kWjL10 = s;
							jejAoQuAIbNdU51kWjL10.AgGuAB7364M(0);
							return tJFHiDInjEU(jejAoQuAIbNdU51kWjL10);
						}).ToArray();
						using (List<(int[], bool)>.Enumerator enumerator = value2.GetEnumerator())
						{
							while (enumerator.MoveNext())
							{
								CallbackScope55_1 CS_0024_003C_003E8__locals59 = new CallbackScope55_1();
								CS_0024_003C_003E8__locals59.TDGufkkHZMy = enumerator.Current;
								source = source.SelectMany((Counter s) => kFPHiIQaXA9(s, CS_0024_003C_003E8__locals59.TDGufkkHZMy.Item1, CS_0024_003C_003E8__locals59.TDGufkkHZMy.Item2)).ToArray();
							}
						}
						CS_0024_003C_003E8__locals60.PeRuf2WxTl1 = source.All((Counter s) => 100 + 5 * s.aOEuAvWTSo3() == CS_0024_003C_003E8__locals60.FmyufZrwuSo);
					}
				}
			}
		}
		else
		{
		}
		if (CS_0024_003C_003E8__locals60.yxfufmlY8jR.SkillType == 2)
		{
			uint skillId = CS_0024_003C_003E8__locals60.yxfufmlY8jR.SkillId;
			if (skillId >= 1 && skillId <= 6)
			{
				SpiritState spiritState = lIcHiS6Xq6w(CS_0024_003C_003E8__locals60.FB2ufCedP7o.Item1, (int)CS_0024_003C_003E8__locals60.yxfufmlY8jR.SkillId);
				if (spiritState != null && spiritState.Id != 0)
				{
					goto IL_05e9;
				}
			}
		}
		if (CS_0024_003C_003E8__locals60.yxfufmlY8jR.SkillType == 3)
		{
			goto IL_05e9;
		}
		int sdWufUAfj3J = ((CS_0024_003C_003E8__locals60.yxfufmlY8jR.SkillType == 1 && CS_0024_003C_003E8__locals60.yxfufmlY8jR.SkillId != 0) ? 1 : 0);
		goto IL_05ea;
		IL_05ea:
		CS_0024_003C_003E8__locals60.SdWufUAfj3J = (byte)sdWufUAfj3J != 0;
		IEnumerable<Counter> source2 = CS_0024_003C_003E8__locals60.LDOufB0YNuV(value).ToArray();
		using (List<(int[], bool)>.Enumerator enumerator = value2.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				CallbackScope55_2 CS_0024_003C_003E8__locals62 = new CallbackScope55_2();
				CS_0024_003C_003E8__locals62.xXdufsk5QZ0 = enumerator.Current;
				source2 = source2.SelectMany((Counter s) => kFPHiIQaXA9(s, CS_0024_003C_003E8__locals62.xXdufsk5QZ0.Item1, CS_0024_003C_003E8__locals62.xXdufsk5QZ0.Item2)).ToArray();
			}
		}
		HashSet<Counter> hashSet = source2.ToHashSet();
		if (CS_0024_003C_003E8__locals60.yxfufmlY8jR.SkillId == 3697 && value2.Any<(int[], bool)>(((int[] Counts, bool Resisted) d) => d.Resisted))
		{
			IEnumerable<Counter> enumerable = value;
			using (IEnumerator<(int[], bool)> enumerator2 = value2.Where<(int[], bool)>(((int[] Counts, bool Resisted) d) => d.Resisted).GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					CallbackScope55_3 CS_0024_003C_003E8__locals63 = new CallbackScope55_3();
					CS_0024_003C_003E8__locals63.F6KufAOj9H7 = enumerator2.Current;
					enumerable = enumerable.SelectMany((Counter s) => kFPHiIQaXA9(s, CS_0024_003C_003E8__locals63.F6KufAOj9H7.Item1, true)).ToArray();
				}
			}
			enumerable = CS_0024_003C_003E8__locals60.LDOufB0YNuV(enumerable).ToArray();
			using (IEnumerator<(int[], bool)> enumerator2 = value2.Where<(int[], bool)>(((int[] Counts, bool Resisted) d) => !d.Resisted).GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					CallbackScope55_4 CS_0024_003C_003E8__locals64 = new CallbackScope55_4();
					CS_0024_003C_003E8__locals64.ksYuffqZeDq = enumerator2.Current;
					enumerable = enumerable.SelectMany((Counter s) => kFPHiIQaXA9(s, CS_0024_003C_003E8__locals64.ksYuffqZeDq.Item1, false)).ToArray();
				}
			}
			hashSet.UnionWith(enumerable);
		}
		MVYHitN80it[CS_0024_003C_003E8__locals60.FB2ufCedP7o] = hashSet;
		DaLHiVO6rGo(CS_0024_003C_003E8__locals60.FB2ufCedP7o, value, CS_0024_003C_003E8__locals60.yxfufmlY8jR, CS_0024_003C_003E8__locals60.D7kuft98VD1, CS_0024_003C_003E8__locals60.JxNufXUlAXe, CS_0024_003C_003E8__locals60.rEJufQVUNVF, CS_0024_003C_003E8__locals60.PeRuf2WxTl1);
		return;
		IL_05e9:
		sdWufUAfj3J = 1;
		goto IL_05ea;
	}

	private void DaLHiVO6rGo((bool, int) key, Counter[] before, AttackResInfo action, AttackResInfo? P_3, SpiritState? P_4, CombatCatalog? P_5, bool P_6)
	{
		if (action.SkillId != 3695 || P_4 == null)
		{
			return;
		}
		if (action.SkillType != 1 || action.IsMiss || action.DefenseId == action.OffenseId || action.DefenseId != (key.Item1 ? HUoHimKFiuT.RivalUin : HUoHimKFiuT.MyUin) || action.DefenseIndex <= 0 || before.Length == 0 || !before.All((Counter s) => s.aOEuAvWTSo3() == 4))
		{
			goto IL_0050;
		}
		if (!P_6)
		{
			if (uSSHilY3TXM(action, P_3, P_5) != true)
			{
				goto IL_0050;
			}
		}
		if (!wQdHiTPUfke.ContainsKey(key))
		{
			wQdHiTPUfke[key] = new GlowGrant(P_4, P_4.WuShengMarked, P_4.WuShengSurvivalSourceIndex, P_4.WuShengGlowRound);
		}
		P_4.WuShengMarked = true;
		P_4.WuShengSurvivalSourceIndex = 0;
		P_4.WuShengGlowRound = aXTHFuZBA51;
		return;
		IL_0050:
		if (wQdHiTPUfke.TryGetValue(key, out GlowGrant value) && P_4 == value.Target && P_4.WuShengGlowRound == aXTHFuZBA51)
		{
			P_4.WuShengMarked = value.RKPu1PY3PGh();
			P_4.WuShengSurvivalSourceIndex = value.RFeu1onu7Cr();
			P_4.WuShengGlowRound = value.XFRu1xWc3LY();
			wQdHiTPUfke.Remove(key);
		}
	}

	private static bool? uSSHilY3TXM(AttackResInfo action, AttackResInfo? P_1, CombatCatalog? P_2)
	{
		if (P_1 != null && P_1.SkillType != 1)
		{
			return false;
		}
		int? num2;
		int? num3;
		bool flag;
		if (P_1 != null)
		{
			if (P_1.OffenseId == action.DefenseId && P_1.OffenseIndex == action.DefenseIndex)
			{
				num2 = P_2?.Skill(action.SkillId)?.DamageType;
				int? obj;
				if (P_2 != null)
				{
					obj = P_2.Skill(P_1.SkillId)?.DamageType;
				}
				else
				{
					obj = null;
				}
				num3 = obj;
				if (num2.HasValue)
				{
					int valueOrDefault = num2.GetValueOrDefault();
					if ((uint)(valueOrDefault - 1) <= 2u)
					{
						flag = true;
						goto IL_016a;
					}
				}
				flag = false;
				goto IL_016a;
			}
		}
		return null;
		IL_016a:
		bool flag2 = !flag;
		if (flag2)
		{
			goto IL_015e;
		}
		bool flag3;
		if (num3.HasValue)
		{
			int valueOrDefault2 = num3.GetValueOrDefault();
			if ((uint)(valueOrDefault2 - 1) <= 2u)
			{
				flag3 = true;
				goto IL_018a;
			}
		}
		flag3 = false;
		goto IL_018a;
		IL_018a:
		flag2 = !flag3;
		goto IL_015e;
		IL_015e:
		if (!flag2)
		{
			return num2 == 3 == (num3 == 3);
		}
		return null;
	}

	private static IEnumerable<Counter> kFPHiIQaXA9(Counter P_0, int[] P_1, bool P_2)
	{
		CallbackScope58_0 CS_0024_003C_003E8__locals13 = new CallbackScope58_0();
		CS_0024_003C_003E8__locals13.KTxuzbhTLIa = P_2;
		CS_0024_003C_003E8__locals13.PAcuzyhPlsS = P_0;
		if (!CS_0024_003C_003E8__locals13.PAcuzyhPlsS.rfbuA9QfpWT())
		{
			return new Counter[1] { CS_0024_003C_003E8__locals13.PAcuzyhPlsS };
		}
		return P_1.Select(delegate(int n)
		{
			Counter result;
			if (CS_0024_003C_003E8__locals13.KTxuzbhTLIa)
			{
				result = CS_0024_003C_003E8__locals13.PAcuzyhPlsS;
				result.AgGuAB7364M(Math.Min(4, CS_0024_003C_003E8__locals13.PAcuzyhPlsS.aOEuAvWTSo3() + (CS_0024_003C_003E8__locals13.PAcuzyhPlsS.Tr1uAtWRlGH() + n) / 2));
				result.EXTuAwjV6pO((CS_0024_003C_003E8__locals13.PAcuzyhPlsS.Tr1uAtWRlGH() + n) % 2);
				return result;
			}
			result = CS_0024_003C_003E8__locals13.PAcuzyhPlsS;
			result.AgGuAB7364M(Math.Min(4, CS_0024_003C_003E8__locals13.PAcuzyhPlsS.aOEuAvWTSo3() + (CS_0024_003C_003E8__locals13.PAcuzyhPlsS.qmVuAhn49ld() + n) / 2));
			result.tIVuAXp4lRF((CS_0024_003C_003E8__locals13.PAcuzyhPlsS.qmVuAhn49ld() + n) % 2);
			return result;
		});
	}

	[IteratorStateMachine(typeof(ActiveOutcomeIterator))]
	private static IEnumerable<Counter> wbLHiWnVLjJ(Counter P_0, AttackResInfo a, AttackResInfo? P_2, bool P_3, SpiritState? P_4, SpiritState? P_5, byte[]? P_6, CombatCatalog? P_7, bool P_8, bool P_9)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new ActiveOutcomeIterator(-2)
		{
			_003C_003E3__s = P_0,
			_003C_003E3__a = a,
			_003C_003E3__enemy = P_2,
			_003C_003E3__enemyBefore = P_3,
			_003C_003E3__caster = P_4,
			_003C_003E3__target = P_5,
			_003C_003E3__targetPps = P_6,
			_003C_003E3__cat = P_7,
			_003C_003E3__npcTarget = P_8,
			_003C_003E3__observedGlow = P_9
		};
	}

	[IteratorStateMachine(typeof(ConsumeIterator))]
	private static IEnumerable<Counter> sTvHiqJvMhY(Counter P_0, AttackResInfo a, AttackResInfo? P_2, bool P_3, SpiritState? P_4, SpiritState? P_5, byte[]? P_6, CombatCatalog? P_7, bool P_8, bool P_9 = false)
	{
		//yield-return decompiler failed: Unable to find new state assignment for yield return
		return new ConsumeIterator(-2)
		{
			_003C_003E3__s = P_0,
			_003C_003E3__a = a,
			_003C_003E3__enemy = P_2,
			_003C_003E3__enemyBefore = P_3,
			_003C_003E3__target = P_5,
			_003C_003E3__targetPps = P_6,
			_003C_003E3__cat = P_7,
			_003C_003E3__npcTarget = P_8,
			_003C_003E3__observedGlow = P_9
		};
	}

	public static Readout? Describe(SpiritState sp)
	{
		CallbackScope62_0 CS_0024_003C_003E8__locals9 = new CallbackScope62_0();
		if (!RuleBook.Is(sp, PassiveKind.WuSheng))
		{
			return null;
		}
		CS_0024_003C_003E8__locals9.pdSuz0clJIi = sp.ZhanYeStates & 0x1F;
		int[] array = (from n in Enumerable.Range(0, 5)
			where (CS_0024_003C_003E8__locals9.pdSuz0clJIi & (1 << n)) != 0
			select n).ToArray();
		string count = PetSlotListFormatter.gKtgCpeKWUS(array);
		string text = ((array.Length == 0) ? "未知（等待完整开战/动作信息）" : (((array.Length == 1) ? (array[0] + "/4") : ("可能为 " + string.Join("/", array) + " 层")) + "（按已收到的主动行动与伤害推断）"));
		CS_0024_003C_003E8__locals9.ycLuzEKbw7j = sp.ZhanPassiveStates & 3;
		string text2;
		switch (CS_0024_003C_003E8__locals9.ycLuzEKbw7j)
		{
		case 1:
			text2 = "涤尘净心：确认未携带，三项不累计。";
			break;
		case 2:
			text2 = "涤尘净心：已确认携带。";
			break;
		default:
			text2 = "涤尘净心：携带状态未知，等待完整技能信息。";
			break;
		case 3:
			text2 = "涤尘净心：携带状态未知，以下为携带时的进度候选。";
			break;
		}
		string text3 = text2;
		string text4 = "斩业" + PetSlotListFormatter.tXVgCTWAK91(array, 4);
		if (CS_0024_003C_003E8__locals9.ycLuzEKbw7j != 1)
		{
			text4 = text4 + ((CS_0024_003C_003E8__locals9.ycLuzEKbw7j != 2) ? "·携带时" : "") + "·行动" + GG9HiUJsbPb(sp.ZhanActionProgressStates) + "·克制" + GG9HiUJsbPb(sp.ZhanWeakProgressStates) + "·抵抗" + GG9HiUJsbPb(sp.ZhanResistProgressStates);
		}
		return new Readout(count, "斩业之力\n当前斩业：" + text + "\n" + text3 + "\n行动次数：" + CS_0024_003C_003E8__locals9.BHUuzH2hINH(sp.ZhanActionProgressStates) + "\n受克制：" + CS_0024_003C_003E8__locals9.BHUuzH2hINH(sp.ZhanWeakProgressStates) + "\n造成抵抗：" + CS_0024_003C_003E8__locals9.BHUuzH2hINH(sp.ZhanResistProgressStates) + "\n三项分别每满2次各得1层，各自保留余数，不合并为0.5层；换下清空。\n次数只记0或1；某项为1时，该条件再触发一次才加层，不是下回合自动加层。\n主动行动包括主动换上、主动技能和使用道具；仅补位通知不计次数。" + ((array.Length > 1) ? "\n技能/PP或同块得层与消耗时序不足，保留候选值。" : ""), text4);
	}

	[CompilerGenerated]
	private bool CBQHivFfYvm(FightBlock P_0)
	{
		if (!(P_0.Value is AttackResInfo attackResInfo))
		{
			return false;
		}
		if (attackResInfo.OffenseId == HUoHimKFiuT.RivalUin)
		{
			if (attackResInfo.OffenseType == 2)
			{
				goto IL_0033;
			}
		}
		if (attackResInfo.DefenseId != HUoHimKFiuT.RivalUin || attackResInfo.DefenseType != 2)
		{
			return attackResInfo.AttackAffects.Any((AttackAffect attackAffect) => attackAffect.Id == HUoHimKFiuT.RivalUin && attackAffect.Type == 2);
		}
		goto IL_0033;
		IL_0033:
		return true;
	}

	[CompilerGenerated]
	private bool t8qHiBGbGad(AttackAffect P_0)
	{
		if (P_0.Id == HUoHimKFiuT.RivalUin)
		{
			return P_0.Type == 2;
		}
		return false;
	}

	[CompilerGenerated]
	private bool djVHijQdWrd(FightBlock P_0)
	{
		if (!(P_0.Value is AttackResInfo attackResInfo))
		{
			return false;
		}
		if (attackResInfo.OffenseId != HUoHimKFiuT.RivalUin || attackResInfo.OffenseType != 3)
		{
			if (attackResInfo.DefenseId == HUoHimKFiuT.RivalUin)
			{
				if (attackResInfo.DefenseType == 3)
				{
					goto IL_0028;
				}
			}
			return attackResInfo.AttackAffects.Any((AttackAffect attackAffect) => attackAffect.Id == HUoHimKFiuT.RivalUin && attackAffect.Type == 3);
		}
		goto IL_0028;
		IL_0028:
		return true;
	}

	[CompilerGenerated]
	private bool aKvHiZ5pjJa(AttackAffect P_0)
	{
		if (P_0.Id == HUoHimKFiuT.RivalUin)
		{
			return P_0.Type == 3;
		}
		return false;
	}

	[CompilerGenerated]
	internal static string GG9HiUJsbPb(int P_0)
	{
		CallbackScope62_1 CS_0024_003C_003E8__locals2 = new CallbackScope62_1();
		CS_0024_003C_003E8__locals2.Gm8uzKEEJsm = P_0;
		return PetSlotListFormatter.gKtgCpeKWUS(from n in Enumerable.Range(0, 2)
			where (CS_0024_003C_003E8__locals2.Gm8uzKEEJsm & (1 << n)) != 0
			select n);
	}

	static WuShengMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
