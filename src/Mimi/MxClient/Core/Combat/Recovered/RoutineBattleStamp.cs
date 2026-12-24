using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal struct RoutineBattleStamp(long P_0, int P_1, uint P_2) : IEquatable<RoutineBattleStamp>
{
	[CompilerGenerated]
	private long L4EHotE8fmi = P_0;

	[CompilerGenerated]
	private int aHbHowZRN1c = P_1;

	[CompilerGenerated]
	private uint FGXHoCZPXYu = P_2;

	[SpecialName]
	[CompilerGenerated]
	public long I02HoIGH2Iw()
	{
		return L4EHotE8fmi;
	}

	[SpecialName]
	[CompilerGenerated]
	public void kiLHoWSg8SI(long P_0)
	{
		L4EHotE8fmi = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int v2cHovw5kp8()
	{
		return aHbHowZRN1c;
	}

	[SpecialName]
	[CompilerGenerated]
	public void mnoHoBWvBXj(int P_0)
	{
		aHbHowZRN1c = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint sUSHoZtveBX()
	{
		return FGXHoCZPXYu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void nTbHoUpG6B7(uint P_0)
	{
		FGXHoCZPXYu = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RoutineBattleStamp");
		stringBuilder.Append(" { ");
		if (lA9HoVeyPvh(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool lA9HoVeyPvh(StringBuilder P_0)
	{
		P_0.Append("StartedAt = ");
		P_0.Append(I02HoIGH2Iw().ToString());
		P_0.Append(", Generation = ");
		P_0.Append(v2cHovw5kp8().ToString());
		P_0.Append(", Account = ");
		P_0.Append(sUSHoZtveBX().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RoutineBattleStamp P_0, RoutineBattleStamp P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RoutineBattleStamp P_0, RoutineBattleStamp P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<long>.Default.GetHashCode(L4EHotE8fmi) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(aHbHowZRN1c)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(FGXHoCZPXYu);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is RoutineBattleStamp)
		{
			return Equals((RoutineBattleStamp)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RoutineBattleStamp P_0)
	{
		if (EqualityComparer<long>.Default.Equals(L4EHotE8fmi, P_0.L4EHotE8fmi) && EqualityComparer<int>.Default.Equals(aHbHowZRN1c, P_0.aHbHowZRN1c))
		{
			return EqualityComparer<uint>.Default.Equals(FGXHoCZPXYu, P_0.FGXHoCZPXYu);
		}
		return false;
	}

	[CompilerGenerated]
	public void mlIHoldRnEr(out long P_0, out int P_1, out uint P_2)
	{
		P_0 = I02HoIGH2Iw();
		P_1 = v2cHovw5kp8();
		P_2 = sUSHoZtveBX();
	}

	static RoutineBattleStamp()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
