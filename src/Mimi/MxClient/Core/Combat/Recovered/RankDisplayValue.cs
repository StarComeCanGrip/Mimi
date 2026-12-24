using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core;


namespace MxClient.Core.Combat.Recovered;

internal  struct RankDisplayValue : IEquatable<RankDisplayValue>
{
	[CompilerGenerated]
	private  int? bRVHG0pxIVv;

	[CompilerGenerated]
	private  QueryStar? qfOHGEVgalB;

	[CompilerGenerated]
	private  DateTimeOffset jGcHGuI4ELB;

	public RankDisplayValue(int? P_0, QueryStar? P_1, DateTimeOffset P_2)
	{
		bRVHG0pxIVv = P_0;
		qfOHGEVgalB = P_1;
		jGcHGuI4ELB = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public int? PffHPTHUwN0()
	{
		return bRVHG0pxIVv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void mjUHPAiIfuv(int? P_0)
	{
		bRVHG0pxIVv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public QueryStar? EfBHPfEkBw7()
	{
		return qfOHGEVgalB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Ad6HPzXWKFo(QueryStar? P_0)
	{
		qfOHGEVgalB = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTimeOffset m5LHGyQfatL()
	{
		return jGcHGuI4ELB;
	}

	[SpecialName]
	[CompilerGenerated]
	public void LskHGgXKk83(DateTimeOffset P_0)
	{
		jGcHGuI4ELB = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RankDisplayValue");
		stringBuilder.Append(" { ");
		if (cgdHPpVO8E9(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool cgdHPpVO8E9(StringBuilder P_0)
	{
		P_0.Append("RankLevel = ");
		P_0.Append(PffHPTHUwN0().ToString());
		P_0.Append(", MaxStar = ");
		P_0.Append(EfBHPfEkBw7().ToString());
		P_0.Append(", ObservedAt = ");
		P_0.Append(m5LHGyQfatL().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RankDisplayValue P_0, RankDisplayValue P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(RankDisplayValue P_0, RankDisplayValue P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<int?>.Default.GetHashCode(bRVHG0pxIVv) * -1521134295 + EqualityComparer<QueryStar?>.Default.GetHashCode(qfOHGEVgalB)) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(jGcHGuI4ELB);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is RankDisplayValue)
		{
			return Equals((RankDisplayValue)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RankDisplayValue P_0)
	{
		if (EqualityComparer<int?>.Default.Equals(bRVHG0pxIVv, P_0.bRVHG0pxIVv) && EqualityComparer<QueryStar?>.Default.Equals(qfOHGEVgalB, P_0.qfOHGEVgalB))
		{
			return EqualityComparer<DateTimeOffset>.Default.Equals(jGcHGuI4ELB, P_0.jGcHGuI4ELB);
		}
		return false;
	}

	[CompilerGenerated]
	public void MneHPsXOuMs(out int? P_0, out QueryStar? P_1, out DateTimeOffset P_2)
	{
		P_0 = PffHPTHUwN0();
		P_1 = EfBHPfEkBw7();
		P_2 = m5LHGyQfatL();
	}

	static RankDisplayValue()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
