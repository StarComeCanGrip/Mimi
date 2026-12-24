using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat.Recovered;

internal readonly struct BenchDamageSourceDefinition : IEquatable<BenchDamageSourceDefinition>
{
	[CompilerGenerated]
	private readonly uint lhZgn1YDTKE;

	[CompilerGenerated]
	private readonly string WVQgnf610xC;

	[CompilerGenerated]
	private readonly string s8ngnzlxaNa;

	public uint Id
	{
		[CompilerGenerated]
		get
		{
			return lhZgn1YDTKE;
		}
		[CompilerGenerated]
		init
		{
			lhZgn1YDTKE = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return WVQgnf610xC;
		}
		[CompilerGenerated]
		init
		{
			WVQgnf610xC = value;
		}
	}

	public string Source
	{
		[CompilerGenerated]
		get
		{
			return s8ngnzlxaNa;
		}
		[CompilerGenerated]
		init
		{
			s8ngnzlxaNa = value;
		}
	}

	public BenchDamageSourceDefinition(uint P_0, string P_1, string P_2)
	{
		lhZgn1YDTKE = P_0;
		WVQgnf610xC = P_1;
		s8ngnzlxaNa = P_2;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BenchDamageSourceDefinition");
		stringBuilder.Append(" { ");
		if (QW5gnNW3AMM(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool QW5gnNW3AMM(StringBuilder P_0)
	{
		P_0.Append("Id = ");
		P_0.Append(Id.ToString());
		P_0.Append(", Name = ");
		P_0.Append((object?)Name);
		P_0.Append(", Source = ");
		P_0.Append((object?)Source);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BenchDamageSourceDefinition P_0, BenchDamageSourceDefinition P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(BenchDamageSourceDefinition P_0, BenchDamageSourceDefinition P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<uint>.Default.GetHashCode(lhZgn1YDTKE) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(WVQgnf610xC)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(s8ngnzlxaNa);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is BenchDamageSourceDefinition)
		{
			return Equals((BenchDamageSourceDefinition)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(BenchDamageSourceDefinition P_0)
	{
		if (EqualityComparer<uint>.Default.Equals(lhZgn1YDTKE, P_0.lhZgn1YDTKE) && EqualityComparer<string>.Default.Equals(WVQgnf610xC, P_0.WVQgnf610xC))
		{
			return EqualityComparer<string>.Default.Equals(s8ngnzlxaNa, P_0.s8ngnzlxaNa);
		}
		return false;
	}

	[CompilerGenerated]
	public void lebgn2sl0Ct(out uint P_0, out string P_1, out string P_2)
	{
		P_0 = Id;
		P_1 = Name;
		P_2 = Source;
	}

	static BenchDamageSourceDefinition()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
