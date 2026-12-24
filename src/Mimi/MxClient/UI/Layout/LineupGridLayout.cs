using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.UI.Layout;

internal  struct LineupGridLayout : IEquatable<LineupGridLayout>
{
	[CompilerGenerated]
	private  int GP9HvaVd6ov;

	[CompilerGenerated]
	private  int CGaHv30FkDe;

	[CompilerGenerated]
	private  int lVWHvVeN26o;

	public LineupGridLayout(int P_0, int P_1, int P_2)
	{
		GP9HvaVd6ov = P_0;
		CGaHv30FkDe = P_1;
		lVWHvVeN26o = P_2;
	}

	[SpecialName]
	[CompilerGenerated]
	public int mJsHvLxR1cW()
	{
		return GP9HvaVd6ov;
	}

	[SpecialName]
	[CompilerGenerated]
	public void v3rHv8ddAej(int P_0)
	{
		GP9HvaVd6ov = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int wqtHvDxho8S()
	{
		return CGaHv30FkDe;
	}

	[SpecialName]
	[CompilerGenerated]
	public void CfKHvJMsT1j(int P_0)
	{
		CGaHv30FkDe = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int ceWHvYc8GbN()
	{
		return lVWHvVeN26o;
	}

	[SpecialName]
	[CompilerGenerated]
	public void XNoHv4mimpv(int P_0)
	{
		lVWHvVeN26o = P_0;
	}

	[SpecialName]
	internal int qt8HviUZwWM()
	{
		return (6 + wqtHvDxho8S() - 1) / wqtHvDxho8S();
	}

	[SpecialName]
	internal int IKkHv7CLNPN()
	{
		return 22 + (128 + ceWHvYc8GbN()) * qt8HviUZwWM() + 4 * (qt8HviUZwWM() + 1);
	}

	internal static LineupGridLayout J0IHvMh3pqB(int P_0)
	{
		return new LineupGridLayout(340, 2, Math.Max(0, P_0));
	}

	internal static LineupGridLayout UvuHvSKus6O(int P_0, float P_1, int P_2)
	{
		int num = Math.Max(160, (int)Math.Floor((float)P_0 / P_1));
		int num2 = Math.Clamp((num - 4 + 4) / 160, 1, 6);
		return new LineupGridLayout(num, num2, Math.Max(0, P_2));
	}

	internal Size YrXHvx9JdJo(float P_0)
	{
		return new Size((int)Math.Round((float)mJsHvLxR1cW() * P_0), (int)Math.Round((float)IKkHv7CLNPN() * P_0));
	}

	internal Rectangle PQHHvcrrXf9(int P_0)
	{
		P_0 = Math.Clamp(P_0, 0, 5);
		int num2 = P_0 / wqtHvDxho8S();
		int num3 = P_0 % wqtHvDxho8S();
		return new Rectangle((mJsHvLxR1cW() - (wqtHvDxho8S() * 156 + (wqtHvDxho8S() - 1) * 4)) / 2 + num3 * 160, 26 + num2 * (128 + ceWHvYc8GbN() + 4), 156, 128 + ceWHvYc8GbN());
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LineupGridLayout");
		stringBuilder.Append(" { ");
		if (A0FHvrNPkdx(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool A0FHvrNPkdx(StringBuilder P_0)
	{
		P_0.Append("Width = ");
		P_0.Append(mJsHvLxR1cW().ToString());
		P_0.Append(", Columns = ");
		P_0.Append(wqtHvDxho8S().ToString());
		P_0.Append(", ExtraHeight = ");
		P_0.Append(ceWHvYc8GbN().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(LineupGridLayout P_0, LineupGridLayout P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(LineupGridLayout P_0, LineupGridLayout P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<int>.Default.GetHashCode(GP9HvaVd6ov) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(CGaHv30FkDe)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(lVWHvVeN26o);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is LineupGridLayout)
		{
			return Equals((LineupGridLayout)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(LineupGridLayout P_0)
	{
		if (EqualityComparer<int>.Default.Equals(GP9HvaVd6ov, P_0.GP9HvaVd6ov) && EqualityComparer<int>.Default.Equals(CGaHv30FkDe, P_0.CGaHv30FkDe))
		{
			return EqualityComparer<int>.Default.Equals(lVWHvVeN26o, P_0.lVWHvVeN26o);
		}
		return false;
	}

	[CompilerGenerated]
	public void s3SHv5qtXX9(out int P_0, out int P_1, out int P_2)
	{
		P_0 = mJsHvLxR1cW();
		P_1 = wqtHvDxho8S();
		P_2 = ceWHvYc8GbN();
	}

	static LineupGridLayout()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
