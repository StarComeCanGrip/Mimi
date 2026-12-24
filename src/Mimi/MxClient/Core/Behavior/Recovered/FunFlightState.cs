using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior.Recovered;

internal  struct FunFlightState : IEquatable<FunFlightState>
{
	[CompilerGenerated]
	private  bool DoXHqg7A5CR;

	[CompilerGenerated]
	private  bool VdSHqHnesbt;

	public FunFlightState(bool P_0, bool P_1)
	{
		DoXHqg7A5CR = P_0;
		VdSHqHnesbt = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool DTrHWAjvrVA()
	{
		return DoXHqg7A5CR;
	}

	[SpecialName]
	[CompilerGenerated]
	public void smkHW1cjq5F(bool P_0)
	{
		DoXHqg7A5CR = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool QBXHWzNMM9P()
	{
		return VdSHqHnesbt;
	}

	[SpecialName]
	[CompilerGenerated]
	public void g2IHqbypr2s(bool P_0)
	{
		VdSHqHnesbt = P_0;
	}

	internal static bool WtSHWpXTpSw(string? P_0, out FunFlightState P_1)
	{
		P_1 = default(FunFlightState);
		bool flag = P_0 == null || P_0.Length != 24 || !P_0.StartsWith("<string>1|1|", StringComparison.Ordinal) || !P_0.EndsWith("</string>", StringComparison.Ordinal) || P_0[13] != '|';
		if (!flag)
		{
			char c = P_0[12];
			bool flag2 = ((c == '0' || c == '1') ? true : false);
			flag = !flag2;
		}
		bool flag3 = flag;
		if (!flag3)
		{
			char c = P_0[14];
			bool flag2;
			if (c == '0' || c == '1')
			{
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			flag3 = !flag2;
		}
		if (flag3)
		{
			return false;
		}
		P_1 = new FunFlightState(P_0[12] == '1', P_0[14] == '1');
		return true;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("FunFlightState");
		stringBuilder.Append(" { ");
		if (Vo9HWsJH5qO(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Vo9HWsJH5qO(StringBuilder P_0)
	{
		P_0.Append("Flying = ");
		P_0.Append(DTrHWAjvrVA().ToString());
		P_0.Append(", CanChange = ");
		P_0.Append(QBXHWzNMM9P().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(FunFlightState P_0, FunFlightState P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(FunFlightState P_0, FunFlightState P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(DoXHqg7A5CR) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(VdSHqHnesbt);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is FunFlightState)
		{
			return Equals((FunFlightState)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(FunFlightState P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(DoXHqg7A5CR, P_0.DoXHqg7A5CR))
		{
			return EqualityComparer<bool>.Default.Equals(VdSHqHnesbt, P_0.VdSHqHnesbt);
		}
		return false;
	}

	[CompilerGenerated]
	public void PHPHWTLjQiB(out bool P_0, out bool P_1)
	{
		P_0 = DTrHWAjvrVA();
		P_1 = QBXHWzNMM9P();
	}

	static FunFlightState()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
