using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net.Recovered;

internal  struct HostsMutationResult : IEquatable<HostsMutationResult>
{
	[CompilerGenerated]
	private  bool NrJgEuMykML;

	[CompilerGenerated]
	private  bool npOgEKxlspb;

	[CompilerGenerated]
	private  string uC4gEP4g43x;

	public HostsMutationResult(bool P_0, bool P_1, string P_2)
	{
		NrJgEuMykML = P_0;
		npOgEKxlspb = P_1;
		uC4gEP4g43x = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool TJPg01yjmEm()
	{
		return NrJgEuMykML;
	}

	[SpecialName]
	[CompilerGenerated]
	public void I8ag0fA8reu(bool P_0)
	{
		NrJgEuMykML = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool TQRgEbKXWbP()
	{
		return npOgEKxlspb;
	}

	[SpecialName]
	[CompilerGenerated]
	public void jWZgEye9nN4(bool P_0)
	{
		npOgEKxlspb = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string EkOgEHhOthL()
	{
		return uC4gEP4g43x;
	}

	[SpecialName]
	[CompilerGenerated]
	public void VMVgE0YvxJN(string P_0)
	{
		uC4gEP4g43x = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HostsMutationResult");
		stringBuilder.Append(" { ");
		if (K27g0TmG5QL(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool K27g0TmG5QL(StringBuilder P_0)
	{
		P_0.Append("Success = ");
		P_0.Append(TJPg01yjmEm().ToString());
		P_0.Append(", NeedsElevation = ");
		P_0.Append(TQRgEbKXWbP().ToString());
		P_0.Append(", Error = ");
		P_0.Append((object?)EkOgEHhOthL());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(HostsMutationResult P_0, HostsMutationResult P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(HostsMutationResult P_0, HostsMutationResult P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<bool>.Default.GetHashCode(NrJgEuMykML) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(npOgEKxlspb)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(uC4gEP4g43x);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is HostsMutationResult)
		{
			return Equals((HostsMutationResult)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(HostsMutationResult P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(NrJgEuMykML, P_0.NrJgEuMykML) && EqualityComparer<bool>.Default.Equals(npOgEKxlspb, P_0.npOgEKxlspb))
		{
			return EqualityComparer<string>.Default.Equals(uC4gEP4g43x, P_0.uC4gEP4g43x);
		}
		return false;
	}

	[CompilerGenerated]
	public void UkAg0AlDVVZ(out bool P_0, out bool P_1, out string P_2)
	{
		P_0 = TJPg01yjmEm();
		P_1 = TQRgEbKXWbP();
		P_2 = EkOgEHhOthL();
	}

	static HostsMutationResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
