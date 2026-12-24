using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Resources;

internal  struct ResourceResetResult : IEquatable<ResourceResetResult>
{
	[CompilerGenerated]
	private  bool gaUgK7dpGZY;

	[CompilerGenerated]
	private  string WThgKn4ZErV;

	public ResourceResetResult(bool P_0, string P_1)
	{
		gaUgK7dpGZY = P_0;
		WThgKn4ZErV = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool s6NgKdbSn1A()
	{
		return gaUgK7dpGZY;
	}

	[SpecialName]
	[CompilerGenerated]
	public void AG0gKYg5dV1(bool P_0)
	{
		gaUgK7dpGZY = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string aYtgKeOnUXj()
	{
		return WThgKn4ZErV;
	}

	[SpecialName]
	[CompilerGenerated]
	public void f3kgKi1ulhC(string P_0)
	{
		WThgKn4ZErV = P_0;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ResourceResetResult");
		stringBuilder.Append(" { ");
		if (BffgKDLlyTO(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool BffgKDLlyTO(StringBuilder P_0)
	{
		P_0.Append("Success = ");
		P_0.Append(s6NgKdbSn1A().ToString());
		P_0.Append(", Message = ");
		P_0.Append((object?)aYtgKeOnUXj());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ResourceResetResult P_0, ResourceResetResult P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(ResourceResetResult P_0, ResourceResetResult P_1)
	{
		return P_0.Equals(P_1);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return EqualityComparer<bool>.Default.GetHashCode(gaUgK7dpGZY) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(WThgKn4ZErV);
	}

	[CompilerGenerated]
	public override bool Equals(object P_0)
	{
		if (P_0 is ResourceResetResult)
		{
			return Equals((ResourceResetResult)P_0);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(ResourceResetResult P_0)
	{
		if (EqualityComparer<bool>.Default.Equals(gaUgK7dpGZY, P_0.gaUgK7dpGZY))
		{
			return EqualityComparer<string>.Default.Equals(WThgKn4ZErV, P_0.WThgKn4ZErV);
		}
		return false;
	}

	[CompilerGenerated]
	public void G6UgKJGA5Xs(out bool P_0, out string P_1)
	{
		P_0 = s6NgKdbSn1A();
		P_1 = aYtgKeOnUXj();
	}

	static ResourceResetResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
