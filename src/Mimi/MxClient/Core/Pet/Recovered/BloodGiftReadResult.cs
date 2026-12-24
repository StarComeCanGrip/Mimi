using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Pet.Recovered;


namespace MxClient.Core.Pet.Recovered;

internal  struct BloodGiftReadResult : IEquatable<BloodGiftReadResult>
{
	[CompilerGenerated]
	private  uint? mloyfzetmyG;

	[CompilerGenerated]
	private readonly BloodGiftReadStatus tU6yzb3ZQPH;

	public BloodGiftReadStatus Status
	{
		[CompilerGenerated]
		get
		{
			return tU6yzb3ZQPH;
		}
		[CompilerGenerated]
		init
		{
			tU6yzb3ZQPH = value;
		}
	}

	public BloodGiftReadResult(uint? P_0, BloodGiftReadStatus P_1)
	{
		mloyfzetmyG = P_0;
		tU6yzb3ZQPH = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public uint? CSUyfstD171()
	{
		return mloyfzetmyG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void b8KyfTZeJod(uint? P_0)
	{
		mloyfzetmyG = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BloodGiftReadResult");
		stringBuilder.Append(" { ");
		if (C0XyfkbUUpy(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool C0XyfkbUUpy(StringBuilder P_0)
	{
		P_0.Append("Index = ");
		P_0.Append(CSUyfstD171().ToString());
		P_0.Append(", Status = ");
		P_0.Append(Status.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BloodGiftReadResult P_0, BloodGiftReadResult P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(BloodGiftReadResult P_0, BloodGiftReadResult P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<uint?>.Default.GetHashCode(mloyfzetmyG) * -1521134295 + EqualityComparer<BloodGiftReadStatus>.Default.GetHashCode(tU6yzb3ZQPH);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is BloodGiftReadResult)
		{
			return Equals((BloodGiftReadResult)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(BloodGiftReadResult P_0)
	{
		if (EqualityComparer<uint?>.Default.Equals(mloyfzetmyG, P_0.mloyfzetmyG))
		{
			return EqualityComparer<BloodGiftReadStatus>.Default.Equals(tU6yzb3ZQPH, P_0.tU6yzb3ZQPH);
		}
		return false;
	}

	[CompilerGenerated]
	public void GUvyfpQVAod(out uint? P_0, out BloodGiftReadStatus P_1)
	{
		P_0 = CSUyfstD171();
		P_1 = Status;
	}

	static BloodGiftReadResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
