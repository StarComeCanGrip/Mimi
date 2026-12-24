using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Pet.Recovered;

internal sealed class GuardianSelection : IEquatable<GuardianSelection>
{
	[CompilerGenerated]
	private  uint gXfgTVWWt1J;

	[CompilerGenerated]
	private  uint itFgTlAeK6A;

	[CompilerGenerated]
	private Type drwgTekPAxF
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Pet.Recovered.GuardianSelection).TypeHandle);
		}
	}

	public GuardianSelection(uint P_0, uint P_1)
	{
		gXfgTVWWt1J = P_0;
		itFgTlAeK6A = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint a6cgTiqWJAy()
	{
		return gXfgTVWWt1J;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vyegTFF6EUf(uint P_0)
	{
		gXfgTVWWt1J = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint AvygTnaKGNd()
	{
		return itFgTlAeK6A;
	}

	[SpecialName]
	[CompilerGenerated]
	public void rS7gTaPUUnU(uint P_0)
	{
		itFgTlAeK6A = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("GuardianSelection");
		stringBuilder.Append(" { ");
		if (c18gTJ6R8y4(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool c18gTJ6R8y4(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Species = ");
		P_0.Append(a6cgTiqWJAy().ToString());
		P_0.Append(", Level = ");
		P_0.Append(AvygTnaKGNd().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(GuardianSelection? P_0, GuardianSelection? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(GuardianSelection? P_0, GuardianSelection? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(drwgTekPAxF) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(gXfgTVWWt1J)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(itFgTlAeK6A);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as GuardianSelection);
	}

	[CompilerGenerated]
	public bool Equals(GuardianSelection? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && drwgTekPAxF == P_0.drwgTekPAxF && EqualityComparer<uint>.Default.Equals(gXfgTVWWt1J, P_0.gXfgTVWWt1J))
			{
				return EqualityComparer<uint>.Default.Equals(itFgTlAeK6A, P_0.itFgTlAeK6A);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public GuardianSelection hIBgTdOZbiH()
	{
		return new GuardianSelection(this);
	}

	[CompilerGenerated]
	private GuardianSelection(GuardianSelection P_0)
	{
		gXfgTVWWt1J = P_0.gXfgTVWWt1J;
		itFgTlAeK6A = P_0.itFgTlAeK6A;
	}

	[CompilerGenerated]
	public void AvSgTYabtNU(out uint P_0, out uint P_1)
	{
		P_0 = a6cgTiqWJAy();
		P_1 = AvygTnaKGNd();
	}

	static GuardianSelection()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
