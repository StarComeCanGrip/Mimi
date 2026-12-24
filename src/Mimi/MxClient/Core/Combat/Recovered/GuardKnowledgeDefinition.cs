using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat.Recovered;

internal  struct GuardKnowledgeDefinition : IEquatable<GuardKnowledgeDefinition>
{
	[CompilerGenerated]
	private readonly uint hoagTpy8toq;

	[CompilerGenerated]
	private readonly string IFfgTs0brcA;

	[CompilerGenerated]
	private  int KxjgTTFUsHI;

	[CompilerGenerated]
	private readonly string VvRgTAKXE4K;

	[CompilerGenerated]
	private  string Jr3gT1fdRnY;

	public uint Id
	{
		[CompilerGenerated]
		get
		{
			return hoagTpy8toq;
		}
		[CompilerGenerated]
		init
		{
			hoagTpy8toq = value;
		}
	}

	public string Name
	{
		[CompilerGenerated]
		get
		{
			return IFfgTs0brcA;
		}
		[CompilerGenerated]
		init
		{
			IFfgTs0brcA = value;
		}
	}

	public string Source
	{
		[CompilerGenerated]
		get
		{
			return VvRgTAKXE4K;
		}
		[CompilerGenerated]
		init
		{
			VvRgTAKXE4K = value;
		}
	}

	public GuardKnowledgeDefinition(uint P_0, string P_1, int P_2, string P_3, string P_4)
	{
		hoagTpy8toq = P_0;
		IFfgTs0brcA = P_1;
		KxjgTTFUsHI = P_2;
		VvRgTAKXE4K = P_3;
		Jr3gT1fdRnY = P_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public int PFHgThvmiJA()
	{
		return KxjgTTFUsHI;
	}

	[SpecialName]
	[CompilerGenerated]
	public void JUAgTXPKh5P(int P_0)
	{
		KxjgTTFUsHI = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string wuvgT2FddU2()
	{
		return Jr3gT1fdRnY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void I6KgT9KBdHH(string P_0)
	{
		Jr3gT1fdRnY = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GuardKnowledgeDefinition");
		stringBuilder.Append(" { ");
		if (xXXgTZj6W1m(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool xXXgTZj6W1m(StringBuilder P_0)
	{
		P_0.Append("Id = ");
		P_0.Append(Id.ToString());
		P_0.Append(", Name = ");
		P_0.Append((object?)Name);
		P_0.Append(", Turns = ");
		P_0.Append(PFHgThvmiJA().ToString());
		P_0.Append(", Source = ");
		P_0.Append((object?)Source);
		P_0.Append(", Scope = ");
		P_0.Append((object?)wuvgT2FddU2());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(GuardKnowledgeDefinition P_0, GuardKnowledgeDefinition P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(GuardKnowledgeDefinition P_0, GuardKnowledgeDefinition P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<uint>.Default.GetHashCode(hoagTpy8toq) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(IFfgTs0brcA)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(KxjgTTFUsHI)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(VvRgTAKXE4K)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Jr3gT1fdRnY);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is GuardKnowledgeDefinition)
		{
			return Equals((GuardKnowledgeDefinition)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(GuardKnowledgeDefinition P_0)
	{
		if (EqualityComparer<uint>.Default.Equals(hoagTpy8toq, P_0.hoagTpy8toq) && EqualityComparer<string>.Default.Equals(IFfgTs0brcA, P_0.IFfgTs0brcA) && EqualityComparer<int>.Default.Equals(KxjgTTFUsHI, P_0.KxjgTTFUsHI) && EqualityComparer<string>.Default.Equals(VvRgTAKXE4K, P_0.VvRgTAKXE4K))
		{
			return EqualityComparer<string>.Default.Equals(Jr3gT1fdRnY, P_0.Jr3gT1fdRnY);
		}
		return false;
	}

	[CompilerGenerated]
	public void WXPgTUVSiyJ(out uint P_0, out string P_1, out int P_2, out string P_3, out string P_4)
	{
		P_0 = Id;
		P_1 = Name;
		P_2 = PFHgThvmiJA();
		P_3 = Source;
		P_4 = wuvgT2FddU2();
	}

	static GuardKnowledgeDefinition()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
