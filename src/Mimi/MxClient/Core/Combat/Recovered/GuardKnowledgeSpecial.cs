using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat.Recovered;

internal readonly struct GuardKnowledgeSpecial : IEquatable<GuardKnowledgeSpecial>
{
	[CompilerGenerated]
	private readonly uint MCsgA6BttkD;

	[CompilerGenerated]
	private readonly string GU4gAoLu4Tn;

	[CompilerGenerated]
	private readonly string KB9gAMKStWM;

	[CompilerGenerated]
	private readonly string mpugASHqpi4;

	public uint Id
	{
		[CompilerGenerated]
		get
		{
			return MCsgA6BttkD;
		}
		[CompilerGenerated]
		init
		{
			MCsgA6BttkD = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return GU4gAoLu4Tn;
		}
		[CompilerGenerated]
		init
		{
			GU4gAoLu4Tn = value;
		}
	}

	public string Kind
	{
		[CompilerGenerated]
		get
		{
			return KB9gAMKStWM;
		}
		[CompilerGenerated]
		init
		{
			KB9gAMKStWM = value;
		}
	}

	public string Source
	{
		[CompilerGenerated]
		get
		{
			return mpugASHqpi4;
		}
		[CompilerGenerated]
		init
		{
			mpugASHqpi4 = value;
		}
	}

	public GuardKnowledgeSpecial(uint P_0, string P_1, string P_2, string P_3)
	{
		MCsgA6BttkD = P_0;
		GU4gAoLu4Tn = P_1;
		KB9gAMKStWM = P_2;
		mpugASHqpi4 = P_3;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GuardKnowledgeSpecial");
		stringBuilder.Append(" { ");
		if (qErgAbyTAuk(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool qErgAbyTAuk(StringBuilder P_0)
	{
		P_0.Append("Id = ");
		P_0.Append(Id.ToString());
		P_0.Append(", Name = ");
		P_0.Append((object?)Name);
		P_0.Append(", Kind = ");
		P_0.Append((object?)Kind);
		P_0.Append(", Source = ");
		P_0.Append((object?)Source);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(GuardKnowledgeSpecial P_0, GuardKnowledgeSpecial P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(GuardKnowledgeSpecial P_0, GuardKnowledgeSpecial P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<uint>.Default.GetHashCode(MCsgA6BttkD) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(GU4gAoLu4Tn)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(KB9gAMKStWM)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(mpugASHqpi4);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is GuardKnowledgeSpecial)
		{
			return Equals((GuardKnowledgeSpecial)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(GuardKnowledgeSpecial P_0)
	{
		if (EqualityComparer<uint>.Default.Equals(MCsgA6BttkD, P_0.MCsgA6BttkD) && EqualityComparer<string>.Default.Equals(GU4gAoLu4Tn, P_0.GU4gAoLu4Tn) && EqualityComparer<string>.Default.Equals(KB9gAMKStWM, P_0.KB9gAMKStWM))
		{
			return EqualityComparer<string>.Default.Equals(mpugASHqpi4, P_0.mpugASHqpi4);
		}
		return false;
	}

	[CompilerGenerated]
	public void xvtgAyl9lgN(out uint P_0, out string P_1, out string P_2, out string P_3)
	{
		P_0 = Id;
		P_1 = Name;
		P_2 = Kind;
		P_3 = Source;
	}

	static GuardKnowledgeSpecial()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
