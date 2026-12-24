using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat.Recovered;

internal  struct SummaryGuardReceipt : IEquatable<SummaryGuardReceipt>
{
	[CompilerGenerated]
	private  uint vHug1xipDcN;

	[CompilerGenerated]
	private  uint hXLg1cjimE5;

	[CompilerGenerated]
	private  bool Nmwg1r46T9k;

	[CompilerGenerated]
	private  bool RPvg15aqgdh;

	public SummaryGuardReceipt(uint P_0, uint P_1, bool P_2, bool P_3 = false)
	{
		vHug1xipDcN = P_0;
		hXLg1cjimE5 = P_1;
		Nmwg1r46T9k = P_2;
		RPvg15aqgdh = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint TDJg1gX68NJ()
	{
		return vHug1xipDcN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void vVAg1HN5r5M(uint P_0)
	{
		vHug1xipDcN = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint IZug1EfYBgq()
	{
		return hXLg1cjimE5;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Gcdg1ueysLR(uint P_0)
	{
		hXLg1cjimE5 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool kPkg1PUdlSp()
	{
		return Nmwg1r46T9k;
	}

	[SpecialName]
	[CompilerGenerated]
	public void uClg1GeDGDl(bool P_0)
	{
		Nmwg1r46T9k = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool VSZg1onJOEg()
	{
		return RPvg15aqgdh;
	}

	[SpecialName]
	[CompilerGenerated]
	public void oksg1MXhpV4(bool P_0)
	{
		RPvg15aqgdh = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SummaryGuardReceipt");
		stringBuilder.Append(" { ");
		if (NZbg1bOSHPD(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool NZbg1bOSHPD(StringBuilder P_0)
	{
		P_0.Append("Skill = ");
		P_0.Append(TDJg1gX68NJ().ToString());
		P_0.Append(", EndsAt = ");
		P_0.Append(IZug1EfYBgq().ToString());
		P_0.Append(", Exact = ");
		P_0.Append(kPkg1PUdlSp().ToString());
		P_0.Append(", FromThoughtModel = ");
		P_0.Append(VSZg1onJOEg().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SummaryGuardReceipt P_0, SummaryGuardReceipt P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(SummaryGuardReceipt P_0, SummaryGuardReceipt P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<uint>.Default.GetHashCode(vHug1xipDcN) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(hXLg1cjimE5)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Nmwg1r46T9k)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(RPvg15aqgdh);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is SummaryGuardReceipt)
		{
			return Equals((SummaryGuardReceipt)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(SummaryGuardReceipt P_0)
	{
		if (EqualityComparer<uint>.Default.Equals(vHug1xipDcN, P_0.vHug1xipDcN) && EqualityComparer<uint>.Default.Equals(hXLg1cjimE5, P_0.hXLg1cjimE5) && EqualityComparer<bool>.Default.Equals(Nmwg1r46T9k, P_0.Nmwg1r46T9k))
		{
			return EqualityComparer<bool>.Default.Equals(RPvg15aqgdh, P_0.RPvg15aqgdh);
		}
		return false;
	}

	[CompilerGenerated]
	public void CmMg1yeYpMJ(out uint P_0, out uint P_1, out bool P_2, out bool P_3)
	{
		P_0 = TDJg1gX68NJ();
		P_1 = IZug1EfYBgq();
		P_2 = kPkg1PUdlSp();
		P_3 = VSZg1onJOEg();
	}

	static SummaryGuardReceipt()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
