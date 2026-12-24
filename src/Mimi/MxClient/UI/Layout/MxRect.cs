using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.UI.Layout;

internal  struct MxRect : IEquatable<MxRect>
{
	[CompilerGenerated]
	private  int oxjygZX4T5x;

	[CompilerGenerated]
	private  int k5iygU53Vhm;

	[CompilerGenerated]
	private  int Ei4ygm4BOkd;

	[CompilerGenerated]
	private  int j9VygtuMunE;

	public int X
	{
		[CompilerGenerated]
		get
		{
			return oxjygZX4T5x;
		}
		[CompilerGenerated]
		set
		{
			oxjygZX4T5x = value;
		}
	}

	public Rectangle R => new Rectangle(X, tFbygaisTh2(), OoNyglinggY(), QEHygqGmodx());

	public MxRect(int P_0, int P_1, int P_2, int P_3)
	{
		oxjygZX4T5x = P_0;
		k5iygU53Vhm = P_1;
		Ei4ygm4BOkd = P_2;
		j9VygtuMunE = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public int tFbygaisTh2()
	{
		return k5iygU53Vhm;
	}

	[SpecialName]
	[CompilerGenerated]
	public void FMvyg3OmU3d(int P_0)
	{
		k5iygU53Vhm = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int OoNyglinggY()
	{
		return Ei4ygm4BOkd;
	}

	[SpecialName]
	[CompilerGenerated]
	public void UpyygISkVl5(int P_0)
	{
		Ei4ygm4BOkd = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int QEHygqGmodx()
	{
		return j9VygtuMunE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void ruIygvePaXk(int P_0)
	{
		j9VygtuMunE = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MxRect");
		stringBuilder.Append(" { ");
		if (oTaygigKmv7(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool oTaygigKmv7(StringBuilder P_0)
	{
		P_0.Append("X = ");
		P_0.Append(X.ToString());
		P_0.Append(", Y = ");
		P_0.Append(tFbygaisTh2().ToString());
		P_0.Append(", W = ");
		P_0.Append(OoNyglinggY().ToString());
		P_0.Append(", H = ");
		P_0.Append(QEHygqGmodx().ToString());
		P_0.Append(", R = ");
		P_0.Append(R.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MxRect P_0, MxRect P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(MxRect P_0, MxRect P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((EqualityComparer<int>.Default.GetHashCode(oxjygZX4T5x) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(k5iygU53Vhm)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Ei4ygm4BOkd)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(j9VygtuMunE);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is MxRect)
		{
			return Equals((MxRect)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(MxRect P_0)
	{
		if (EqualityComparer<int>.Default.Equals(oxjygZX4T5x, P_0.oxjygZX4T5x) && EqualityComparer<int>.Default.Equals(k5iygU53Vhm, P_0.k5iygU53Vhm) && EqualityComparer<int>.Default.Equals(Ei4ygm4BOkd, P_0.Ei4ygm4BOkd))
		{
			return EqualityComparer<int>.Default.Equals(j9VygtuMunE, P_0.j9VygtuMunE);
		}
		return false;
	}

	[CompilerGenerated]
	public void sbrygFj6aCw(out int P_0, out int P_1, out int P_2, out int P_3)
	{
		P_0 = X;
		P_1 = tFbygaisTh2();
		P_2 = OoNyglinggY();
		P_3 = QEHygqGmodx();
	}

	static MxRect()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
