using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.UI.Layout;

internal struct WorkspaceCardLayout(WorkspaceCardPlacement P_0, int P_1, int P_2) : IEquatable<WorkspaceCardLayout>
{
	[CompilerGenerated]
	private WorkspaceCardPlacement mkXHZBukuxv = P_0;

	[CompilerGenerated]
	private int B9YHZjbltLA = P_1;

	[CompilerGenerated]
	private int LIvHZZFHZiE = P_2;

	[SpecialName]
	[CompilerGenerated]
	public WorkspaceCardPlacement kXwHZnLtg2g()
	{
		return mkXHZBukuxv;
	}

	[SpecialName]
	[CompilerGenerated]
	public void X5WHZa0IEEy(WorkspaceCardPlacement P_0)
	{
		mkXHZBukuxv = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int w8QHZVFKdT9()
	{
		return B9YHZjbltLA;
	}

	[SpecialName]
	[CompilerGenerated]
	public void e7iHZlVRrS3(int P_0)
	{
		B9YHZjbltLA = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int lT2HZW98oyd()
	{
		return LIvHZZFHZiE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void jURHZqoZ3TA(int P_0)
	{
		LIvHZZFHZiE = P_0;
	}

	internal static WorkspaceCardLayout Plan(bool open, bool pinned, bool live, int workWidth, int gameWidth, int gap, int minimumRailWidth, int preferredRailWidth, int cardHeight, int availableBelow)
	{
		int num = Math.Max(0, workWidth - gameWidth - gap);
		int p_ = ((!live && num >= minimumRailWidth) ? Math.Min(num, preferredRailWidth) : 0);
		if (!open)
		{
			return new WorkspaceCardLayout(WorkspaceCardPlacement.Closed, p_, 0);
		}
		if (pinned && availableBelow > 0)
		{
			return new WorkspaceCardLayout(WorkspaceCardPlacement.Bottom, p_, Math.Min(cardHeight, availableBelow));
		}
		return new WorkspaceCardLayout(WorkspaceCardPlacement.Floating, p_, 0);
	}

	internal static Point QkFHZ43G0CQ(Point P_0, Size P_1, Rectangle P_2)
	{
		return new Point(Math.Clamp(P_0.X, P_2.Left, Math.Max(P_2.Left, P_2.Right - P_1.Width)), Math.Clamp(P_0.Y, P_2.Top, Math.Max(P_2.Top, P_2.Bottom - P_1.Height)));
	}

	internal static bool v5LHZeLah6q(Rectangle P_0, Rectangle P_1, int P_2)
	{
		if (Math.Abs(P_0.Left - P_1.Left) <= P_2)
		{
			return Math.Abs(P_0.Top - P_1.Top) <= P_2;
		}
		return false;
	}

	internal static int ei2HZi5l1Y4(int P_0, int P_1, int P_2, int P_3)
	{
		int num = Math.Min(P_0, P_2);
		return Math.Clamp(P_0 - P_1, num, Math.Max(num, P_0 - P_3));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("WorkspaceCardLayout");
		stringBuilder.Append(" { ");
		if (QKdHZFhM1T8(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool QKdHZFhM1T8(StringBuilder P_0)
	{
		P_0.Append("Placement = ");
		P_0.Append(kXwHZnLtg2g().ToString());
		P_0.Append(", RailWidth = ");
		P_0.Append(w8QHZVFKdT9().ToString());
		P_0.Append(", BottomHeight = ");
		P_0.Append(lT2HZW98oyd().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(WorkspaceCardLayout P_0, WorkspaceCardLayout P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(WorkspaceCardLayout P_0, WorkspaceCardLayout P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<WorkspaceCardPlacement>.Default.GetHashCode(mkXHZBukuxv) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(B9YHZjbltLA)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(LIvHZZFHZiE);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is WorkspaceCardLayout)
		{
			return Equals((WorkspaceCardLayout)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(WorkspaceCardLayout P_0)
	{
		if (EqualityComparer<WorkspaceCardPlacement>.Default.Equals(mkXHZBukuxv, P_0.mkXHZBukuxv) && EqualityComparer<int>.Default.Equals(B9YHZjbltLA, P_0.B9YHZjbltLA))
		{
			return EqualityComparer<int>.Default.Equals(LIvHZZFHZiE, P_0.LIvHZZFHZiE);
		}
		return false;
	}

	[CompilerGenerated]
	public void fRjHZ7jDPqV(out WorkspaceCardPlacement P_0, out int P_1, out int P_2)
	{
		P_0 = kXwHZnLtg2g();
		P_1 = w8QHZVFKdT9();
		P_2 = lT2HZW98oyd();
	}

	static WorkspaceCardLayout()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
