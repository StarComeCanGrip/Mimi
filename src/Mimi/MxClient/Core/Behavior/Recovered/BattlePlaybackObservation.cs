using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior.Recovered;

internal  struct BattlePlaybackObservation : IEquatable<BattlePlaybackObservation>
{
	[CompilerGenerated]
	private readonly int q1NgSPEmFP6;

	[CompilerGenerated]
	private  uint FbUgSGOKMfp;

	[CompilerGenerated]
	private  long mnjgS6ZyrVQ;

	[CompilerGenerated]
	private  long? i0WgSoAo5m1;

	[CompilerGenerated]
	private  long? z2VgSM5aPVo;

	public int Match
	{
		[CompilerGenerated]
		get
		{
			return q1NgSPEmFP6;
		}
		[CompilerGenerated]
		init
		{
			q1NgSPEmFP6 = value;
		}
	}

	public BattlePlaybackObservation(int P_0, uint P_1, long P_2, long? P_3, long? P_4)
	{
		q1NgSPEmFP6 = P_0;
		FbUgSGOKMfp = P_1;
		mnjgS6ZyrVQ = P_2;
		i0WgSoAo5m1 = P_3;
		z2VgSM5aPVo = P_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint FylgMA0xtpU()
	{
		return FbUgSGOKMfp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void wtngM1xICty(uint P_0)
	{
		FbUgSGOKMfp = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long WG5gMznhaul()
	{
		return mnjgS6ZyrVQ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void CdpgSbFsria(long P_0)
	{
		mnjgS6ZyrVQ = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long? VUhgSgBYNPa()
	{
		return i0WgSoAo5m1;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Gv5gSHVQhJx(long? P_0)
	{
		i0WgSoAo5m1 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long? IuZgSEAwLGm()
	{
		return z2VgSM5aPVo;
	}

	[SpecialName]
	[CompilerGenerated]
	public void T78gSu2nc6V(long? P_0)
	{
		z2VgSM5aPVo = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattlePlaybackObservation");
		stringBuilder.Append(" { ");
		if (t6YgMkW2VXL(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool t6YgMkW2VXL(StringBuilder P_0)
	{
		P_0.Append("Match = ");
		P_0.Append(Match.ToString());
		P_0.Append(", Round = ");
		P_0.Append(FylgMA0xtpU().ToString());
		P_0.Append(", SettledAt = ");
		P_0.Append(WG5gMznhaul().ToString());
		P_0.Append(", MovieEndAt = ");
		P_0.Append(VUhgSgBYNPa().ToString());
		P_0.Append(", ReadyAt = ");
		P_0.Append(IuZgSEAwLGm().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BattlePlaybackObservation P_0, BattlePlaybackObservation P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(BattlePlaybackObservation P_0, BattlePlaybackObservation P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<int>.Default.GetHashCode(q1NgSPEmFP6) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(FbUgSGOKMfp)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(mnjgS6ZyrVQ)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(i0WgSoAo5m1)) * -1521134295 + EqualityComparer<long?>.Default.GetHashCode(z2VgSM5aPVo);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is BattlePlaybackObservation)
		{
			return Equals((BattlePlaybackObservation)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(BattlePlaybackObservation P_0)
	{
		if (EqualityComparer<int>.Default.Equals(q1NgSPEmFP6, P_0.q1NgSPEmFP6) && EqualityComparer<uint>.Default.Equals(FbUgSGOKMfp, P_0.FbUgSGOKMfp) && EqualityComparer<long>.Default.Equals(mnjgS6ZyrVQ, P_0.mnjgS6ZyrVQ) && EqualityComparer<long?>.Default.Equals(i0WgSoAo5m1, P_0.i0WgSoAo5m1))
		{
			return EqualityComparer<long?>.Default.Equals(z2VgSM5aPVo, P_0.z2VgSM5aPVo);
		}
		return false;
	}

	[CompilerGenerated]
	public void xlmgMpp6coe(out int P_0, out uint P_1, out long P_2, out long? P_3, out long? P_4)
	{
		P_0 = Match;
		P_1 = FylgMA0xtpU();
		P_2 = WG5gMznhaul();
		P_3 = VUhgSgBYNPa();
		P_4 = IuZgSEAwLGm();
	}

	static BattlePlaybackObservation()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
