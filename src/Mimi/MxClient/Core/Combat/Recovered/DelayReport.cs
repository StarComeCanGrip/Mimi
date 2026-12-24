using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal sealed class DelayReport : IEquatable<DelayReport>
{
	[CompilerGenerated]
	private uint aNLgr1eKufx;

	[CompilerGenerated]
	private Type iu7grhpUnpT
	{
		[CompilerGenerated]
		get
		{
			return typeof(DelayReport);
		}
	}

	public string Name { get; init; }

	[CompilerGenerated]
	private int XPCgrzqyrZ2;

	[CompilerGenerated]
	private DateTime xdQg5biwlFu;

	public DelayReport(uint P_0, string P_1, int P_2, DateTime P_3)
	{
		aNLgr1eKufx = P_0;
		this.Name = P_1;
		XPCgrzqyrZ2 = P_2;
		xdQg5biwlFu = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint ULlgrXDy1pB()
	{
		return aNLgr1eKufx;
	}

	[SpecialName]
	[CompilerGenerated]
	public void mGPgrRiUvVc(uint P_0)
	{
		aNLgr1eKufx = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int ODVgr9Ci6Io()
	{
		return XPCgrzqyrZ2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void qUjgrkaDe1o(int P_0)
	{
		XPCgrzqyrZ2 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public DateTime ytCgrsbDIQZ()
	{
		return xdQg5biwlFu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void tcCgrTqvoNE(DateTime P_0)
	{
		xdQg5biwlFu = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("DelayReport");
		stringBuilder.Append(" { ");
		if (NuIgrmk3v5W(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool NuIgrmk3v5W(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Opponent = ");
		P_0.Append(ULlgrXDy1pB().ToString());
		P_0.Append(", Name = ");
		P_0.Append((object?)Name);
		P_0.Append(", Count = ");
		P_0.Append(ODVgr9Ci6Io().ToString());
		P_0.Append(", At = ");
		P_0.Append(ytCgrsbDIQZ().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(DelayReport? P_0, DelayReport? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(DelayReport? P_0, DelayReport? P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<Type>.Default.GetHashCode(iu7grhpUnpT) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(aNLgr1eKufx)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(XPCgrzqyrZ2)) * -1521134295 + EqualityComparer<DateTime>.Default.GetHashCode(xdQg5biwlFu);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as DelayReport);
	}

	[CompilerGenerated]
	public bool Equals(DelayReport? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && iu7grhpUnpT == P_0.iu7grhpUnpT && EqualityComparer<uint>.Default.Equals(aNLgr1eKufx, P_0.aNLgr1eKufx) && EqualityComparer<string>.Default.Equals(this.Name, P_0.Name) && EqualityComparer<int>.Default.Equals(XPCgrzqyrZ2, P_0.XPCgrzqyrZ2))
			{
				return EqualityComparer<DateTime>.Default.Equals(xdQg5biwlFu, P_0.xdQg5biwlFu);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public DelayReport FGsgrtd5M6c()
	{
		return new DelayReport(this);
	}

	[CompilerGenerated]
	private DelayReport(DelayReport P_0)
	{
		aNLgr1eKufx = P_0.aNLgr1eKufx;
		this.Name = P_0.Name;
		XPCgrzqyrZ2 = P_0.XPCgrzqyrZ2;
		xdQg5biwlFu = P_0.xdQg5biwlFu;
	}

	[CompilerGenerated]
	public void SkFgrwnZp5P(out uint P_0, out string P_1, out int P_2, out DateTime P_3)
	{
		P_0 = ULlgrXDy1pB();
		P_1 = Name;
		P_2 = ODVgr9Ci6Io();
		P_3 = ytCgrsbDIQZ();
	}

	static DelayReport()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
