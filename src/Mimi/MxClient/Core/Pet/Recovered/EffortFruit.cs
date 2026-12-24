using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Pet.Recovered;

internal  struct EffortFruit : IEquatable<EffortFruit>
{
	[CompilerGenerated]
	private  uint LfxyA1BipcH;

	[CompilerGenerated]
	private  int uMfyAfI6Q95;

	[CompilerGenerated]
	private  int K6FyAzJiXEv;

	public EffortFruit(uint P_0, int P_1, int P_2)
	{
		LfxyA1BipcH = P_0;
		uMfyAfI6Q95 = P_1;
		K6FyAzJiXEv = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint j8jyAQLUAK6()
	{
		return LfxyA1BipcH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void t8HyANoSoBn(uint P_0)
	{
		LfxyA1BipcH = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int v6UyA92E76P()
	{
		return uMfyAfI6Q95;
	}

	[SpecialName]
	[CompilerGenerated]
	public void T8QyAk0Hkjn(int P_0)
	{
		uMfyAfI6Q95 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int IROyAsU9FVW()
	{
		return K6FyAzJiXEv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void oBsyATnyoUM(int P_0)
	{
		K6FyAzJiXEv = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("EffortFruit");
		stringBuilder.Append(" { ");
		if (HK5yAXO7Q9W(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool HK5yAXO7Q9W(StringBuilder P_0)
	{
		P_0.Append("ItemId = ");
		P_0.Append(j8jyAQLUAK6().ToString());
		P_0.Append(", Count = ");
		P_0.Append(v6UyA92E76P().ToString());
		P_0.Append(", Stat = ");
		P_0.Append(IROyAsU9FVW().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(EffortFruit P_0, EffortFruit P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(EffortFruit P_0, EffortFruit P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<uint>.Default.GetHashCode(LfxyA1BipcH) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(uMfyAfI6Q95)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(K6FyAzJiXEv);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is EffortFruit)
		{
			return Equals((EffortFruit)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(EffortFruit P_0)
	{
		if (EqualityComparer<uint>.Default.Equals(LfxyA1BipcH, P_0.LfxyA1BipcH) && EqualityComparer<int>.Default.Equals(uMfyAfI6Q95, P_0.uMfyAfI6Q95))
		{
			return EqualityComparer<int>.Default.Equals(K6FyAzJiXEv, P_0.K6FyAzJiXEv);
		}
		return false;
	}

	[CompilerGenerated]
	public void kJhyAR1msOK(out uint P_0, out int P_1, out int P_2)
	{
		P_0 = j8jyAQLUAK6();
		P_1 = v6UyA92E76P();
		P_2 = IROyAsU9FVW();
	}

	static EffortFruit()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
