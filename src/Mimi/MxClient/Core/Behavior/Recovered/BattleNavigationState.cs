using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior.Recovered;

internal  struct BattleNavigationState : IEquatable<BattleNavigationState>
{
	[CompilerGenerated]
	private  uint yPlHld6AKw7;

	[CompilerGenerated]
	private  int KI9HlYDYoPv;

	[CompilerGenerated]
	private  int QUlHl4BmJ3g;

	[CompilerGenerated]
	private  int JMnHleMdda2;

	[CompilerGenerated]
	private  ushort EvmHlipWNJT;

	[CompilerGenerated]
	private  bool i5SHlF88GJ2;

	[CompilerGenerated]
	private  bool kklHl7uRAjk;

	[CompilerGenerated]
	private  bool hmUHlnmkhhP;

	[CompilerGenerated]
	private  bool TJ7HlaGSJTd;

	[CompilerGenerated]
	private  bool DGCHl3PxMHl;

	public BattleNavigationState(uint P_0, int P_1, int P_2, int P_3, ushort P_4, bool P_5, bool P_6, bool P_7, bool P_8, bool P_9)
	{
		yPlHld6AKw7 = P_0;
		KI9HlYDYoPv = P_1;
		QUlHl4BmJ3g = P_2;
		JMnHleMdda2 = P_3;
		EvmHlipWNJT = P_4;
		i5SHlF88GJ2 = P_5;
		kklHl7uRAjk = P_6;
		hmUHlnmkhhP = P_7;
		TJ7HlaGSJTd = P_8;
		DGCHl3PxMHl = P_9;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint UJTHV9PSNPX()
	{
		return yPlHld6AKw7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void zHfHVkXs6i9(uint P_0)
	{
		yPlHld6AKw7 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Jl3HVsU8XJG()
	{
		return KI9HlYDYoPv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Ah7HVT691JO(int P_0)
	{
		KI9HlYDYoPv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int L3ZHV12xmtc()
	{
		return QUlHl4BmJ3g;
	}

	[SpecialName]
	[CompilerGenerated]
	public void yy5HVfhLOp8(int P_0)
	{
		QUlHl4BmJ3g = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int Ee2HlbmwPAt()
	{
		return JMnHleMdda2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void kHIHlyQj7Ue(int P_0)
	{
		JMnHleMdda2 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort rVFHlHNFMt2()
	{
		return EvmHlipWNJT;
	}

	[SpecialName]
	[CompilerGenerated]
	public void XIJHl0U9Q7C(ushort P_0)
	{
		EvmHlipWNJT = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool JTeHluDN3ri()
	{
		return i5SHlF88GJ2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void wKrHlKXP9cL(bool P_0)
	{
		i5SHlF88GJ2 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool FcdHlGlZqgo()
	{
		return kklHl7uRAjk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void qd4Hl63h8c7(bool P_0)
	{
		kklHl7uRAjk = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool QdeHlMhLda9()
	{
		return hmUHlnmkhhP;
	}

	[SpecialName]
	[CompilerGenerated]
	public void XePHlSDtmbK(bool P_0)
	{
		hmUHlnmkhhP = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool Fl4Hlc7n50y()
	{
		return TJ7HlaGSJTd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void awCHlr5vAry(bool P_0)
	{
		TJ7HlaGSJTd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool yNlHlLIoIbc()
	{
		return DGCHl3PxMHl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void z3yHl8BOnsU(bool P_0)
	{
		DGCHl3PxMHl = P_0;
	}

	public bool ElUHVwC85qa(BattleNavigationState P_0)
	{
		if (UJTHV9PSNPX() != 0 && UJTHV9PSNPX() == P_0.UJTHV9PSNPX() && Jl3HVsU8XJG() == P_0.Jl3HVsU8XJG())
		{
			return L3ZHV12xmtc() == P_0.L3ZHV12xmtc();
		}
		return false;
	}

	public bool e6EHVCHUHcY(BattleNavigationState P_0)
	{
		if (ElUHVwC85qa(P_0))
		{
			return Ee2HlbmwPAt() == P_0.Ee2HlbmwPAt();
		}
		return false;
	}

	[SpecialName]
	public bool zamHlDWLNBT()
	{
		if (UJTHV9PSNPX() != 0 && JTeHluDN3ri() && rVFHlHNFMt2() != 0 && !FcdHlGlZqgo())
		{
			return !QdeHlMhLda9();
		}
		return false;
	}

	public bool r9JHVhtihdW(BattleNavigationState P_0)
	{
		if (zamHlDWLNBT() && e6EHVCHUHcY(P_0))
		{
			return rVFHlHNFMt2() == P_0.rVFHlHNFMt2();
		}
		return false;
	}

	public bool ahFHVXeEb2j(BattleNavigationState P_0, ushort P_1)
	{
		if (ElUHVwC85qa(P_0) && Ee2HlbmwPAt() != P_0.Ee2HlbmwPAt())
		{
			return YsJHVQsuoVp(P_1);
		}
		return false;
	}

	public bool doJHVRxPDgO(BattleNavigationState P_0)
	{
		if (e6EHVCHUHcY(P_0))
		{
			return YsJHVQsuoVp(P_0.rVFHlHNFMt2());
		}
		return false;
	}

	private bool YsJHVQsuoVp(ushort P_0)
	{
		if (JTeHluDN3ri())
		{
			if (rVFHlHNFMt2() == P_0 && Fl4Hlc7n50y() && !QdeHlMhLda9())
			{
				if (!FcdHlGlZqgo())
				{
					return yNlHlLIoIbc();
				}
				return true;
			}
		}
		return false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleNavigationState");
		stringBuilder.Append(" { ");
		if (MaPHVNFGuxV(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool MaPHVNFGuxV(StringBuilder P_0)
	{
		P_0.Append("Account = ");
		P_0.Append(UJTHV9PSNPX().ToString());
		P_0.Append(", Room = ");
		P_0.Append(Jl3HVsU8XJG().ToString());
		P_0.Append(", ConnectionEpoch = ");
		P_0.Append(L3ZHV12xmtc().ToString());
		P_0.Append(", Generation = ");
		P_0.Append(Ee2HlbmwPAt().ToString());
		P_0.Append(", Scene = ");
		P_0.Append(rVFHlHNFMt2().ToString());
		P_0.Append(", SceneReady = ");
		P_0.Append(JTeHluDN3ri().ToString());
		P_0.Append(", InBattle = ");
		P_0.Append(FcdHlGlZqgo().ToString());
		P_0.Append(", OpeningPending = ");
		P_0.Append(QdeHlMhLda9().ToString());
		P_0.Append(", Wild = ");
		P_0.Append(Fl4Hlc7n50y().ToString());
		P_0.Append(", Settled = ");
		P_0.Append(yNlHlLIoIbc().ToString());
		P_0.Append(", CanNavigate = ");
		P_0.Append(zamHlDWLNBT().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BattleNavigationState P_0, BattleNavigationState P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(BattleNavigationState P_0, BattleNavigationState P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((((EqualityComparer<uint>.Default.GetHashCode(yPlHld6AKw7) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(KI9HlYDYoPv)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(QUlHl4BmJ3g)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(JMnHleMdda2)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(EvmHlipWNJT)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(i5SHlF88GJ2)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(kklHl7uRAjk)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(hmUHlnmkhhP)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(TJ7HlaGSJTd)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(DGCHl3PxMHl);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is BattleNavigationState)
		{
			return Equals((BattleNavigationState)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(BattleNavigationState P_0)
	{
		if (EqualityComparer<uint>.Default.Equals(yPlHld6AKw7, P_0.yPlHld6AKw7) && EqualityComparer<int>.Default.Equals(KI9HlYDYoPv, P_0.KI9HlYDYoPv) && EqualityComparer<int>.Default.Equals(QUlHl4BmJ3g, P_0.QUlHl4BmJ3g) && EqualityComparer<int>.Default.Equals(JMnHleMdda2, P_0.JMnHleMdda2) && EqualityComparer<ushort>.Default.Equals(EvmHlipWNJT, P_0.EvmHlipWNJT) && EqualityComparer<bool>.Default.Equals(i5SHlF88GJ2, P_0.i5SHlF88GJ2))
		{
			if (EqualityComparer<bool>.Default.Equals(kklHl7uRAjk, P_0.kklHl7uRAjk) && EqualityComparer<bool>.Default.Equals(hmUHlnmkhhP, P_0.hmUHlnmkhhP) && EqualityComparer<bool>.Default.Equals(TJ7HlaGSJTd, P_0.TJ7HlaGSJTd))
			{
				return EqualityComparer<bool>.Default.Equals(DGCHl3PxMHl, P_0.DGCHl3PxMHl);
			}
		}
		return false;
	}

	[CompilerGenerated]
	public void FS3HV25nU0i(out uint P_0, out int P_1, out int P_2, out int P_3, out ushort P_4, out bool P_5, out bool P_6, out bool P_7, out bool P_8, out bool P_9)
	{
		P_0 = UJTHV9PSNPX();
		P_1 = Jl3HVsU8XJG();
		P_2 = L3ZHV12xmtc();
		P_3 = Ee2HlbmwPAt();
		P_4 = rVFHlHNFMt2();
		P_5 = JTeHluDN3ri();
		P_6 = FcdHlGlZqgo();
		P_7 = QdeHlMhLda9();
		P_8 = Fl4Hlc7n50y();
		P_9 = yNlHlLIoIbc();
	}

	static BattleNavigationState()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
