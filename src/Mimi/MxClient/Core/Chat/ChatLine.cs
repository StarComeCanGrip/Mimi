using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Chat;

internal sealed class ChatLine : IEquatable<ChatLine>
{

	[CompilerGenerated]
	private Type t57HndxRQ11
	{
		[CompilerGenerated]
		get
		{
			return typeof(ChatLine);
		}
	}

	public long Id { get; init; }

	[CompilerGenerated]
	private bool S4HHnWRCIAN;

	[CompilerGenerated]
	private string tiIHnqBwe0v;

	[CompilerGenerated]
	private long IpTHnvjHsbk;

	public ChatLine(long P_0, bool P_1, string P_2, long P_3)
	{
		this.Id = P_0;
		S4HHnWRCIAN = P_1;
		tiIHnqBwe0v = P_2;
		IpTHnvjHsbk = P_3;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool yfsHneOf2i8()
	{
		return S4HHnWRCIAN;
	}

	[SpecialName]
	[CompilerGenerated]
	public void OD9HnividZ8(bool P_0)
	{
		S4HHnWRCIAN = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string wL6Hn730IE8()
	{
		return tiIHnqBwe0v;
	}

	[SpecialName]
	[CompilerGenerated]
	public void ttTHnne5GZA(string P_0)
	{
		tiIHnqBwe0v = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public long DB4Hn3S2mcU()
	{
		return IpTHnvjHsbk;
	}

	[SpecialName]
	[CompilerGenerated]
	public void XEIHnVHheg3(long P_0)
	{
		IpTHnvjHsbk = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ChatLine");
		stringBuilder.Append(" { ");
		if (BY6Hn8bGG43(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool BY6Hn8bGG43(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Id = ");
		P_0.Append(Id.ToString());
		P_0.Append(", Mine = ");
		P_0.Append(yfsHneOf2i8().ToString());
		P_0.Append(", Body = ");
		P_0.Append((object?)wL6Hn730IE8());
		P_0.Append(", At = ");
		P_0.Append(DB4Hn3S2mcU().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ChatLine? P_0, ChatLine? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(ChatLine? P_0, ChatLine? P_1)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(t57HndxRQ11) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(S4HHnWRCIAN)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(tiIHnqBwe0v)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(IpTHnvjHsbk);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as ChatLine);
	}

	[CompilerGenerated]
	public bool Equals(ChatLine? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && t57HndxRQ11 == P_0.t57HndxRQ11 && EqualityComparer<long>.Default.Equals(this.Id, P_0.Id) && EqualityComparer<bool>.Default.Equals(S4HHnWRCIAN, P_0.S4HHnWRCIAN) && EqualityComparer<string>.Default.Equals(tiIHnqBwe0v, P_0.tiIHnqBwe0v))
			{
				return EqualityComparer<long>.Default.Equals(IpTHnvjHsbk, P_0.IpTHnvjHsbk);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public ChatLine HcHHnOV0r0T()
	{
		return new ChatLine(this);
	}

	[CompilerGenerated]
	private ChatLine(ChatLine P_0)
	{
		this.Id = P_0.Id;
		S4HHnWRCIAN = P_0.S4HHnWRCIAN;
		tiIHnqBwe0v = P_0.tiIHnqBwe0v;
		IpTHnvjHsbk = P_0.IpTHnvjHsbk;
	}

	[CompilerGenerated]
	public void bDqHnDRlghL(out long P_0, out bool P_1, out string P_2, out long P_3)
	{
		P_0 = Id;
		P_1 = yfsHneOf2i8();
		P_2 = wL6Hn730IE8();
		P_3 = DB4Hn3S2mcU();
	}

	static ChatLine()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
