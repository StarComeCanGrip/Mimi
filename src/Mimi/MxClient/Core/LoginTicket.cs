using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core;

public sealed class LoginTicket : IEquatable<LoginTicket>
{

	[CompilerGenerated]
	private Type DtMyjlhkASM
	{
		[CompilerGenerated]
		get
		{
			return typeof(LoginTicket);
		}
	}

	public string Uin { get; init; }

	public string AngelUin { get; init; }

	public string AngelKey { get; set; }

	public string Skey { get; init; }

	public string Pskey { get; init; }

	public string Raw { get; init; }

	public LoginTicket(string Uin, string AngelUin, string AngelKey, string Skey, string Pskey, string Raw)
	{
		this.Uin = Uin;
		this.AngelUin = AngelUin;
		this.AngelKey = AngelKey;
		this.Skey = Skey;
		this.Pskey = Pskey;
		this.Raw = Raw;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LoginTicket");
		stringBuilder.Append(" { ");
		if (NRHyj3pIuMj(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool NRHyj3pIuMj(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Uin = ");
		P_0.Append((object?)Uin);
		P_0.Append(", AngelUin = ");
		P_0.Append((object?)AngelUin);
		P_0.Append(", AngelKey = ");
		P_0.Append((object?)AngelKey);
		P_0.Append(", Skey = ");
		P_0.Append((object?)Skey);
		P_0.Append(", Pskey = ");
		P_0.Append((object?)Pskey);
		P_0.Append(", Raw = ");
		P_0.Append((object?)Raw);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(LoginTicket? left, LoginTicket? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(LoginTicket? left, LoginTicket? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((EqualityComparer<Type>.Default.GetHashCode(DtMyjlhkASM) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Uin)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.AngelUin)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.AngelKey)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Skey)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Pskey)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Raw);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as LoginTicket);
	}

	[CompilerGenerated]
	public bool Equals(LoginTicket? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && DtMyjlhkASM == other.DtMyjlhkASM && EqualityComparer<string>.Default.Equals(this.Uin, other.Uin) && EqualityComparer<string>.Default.Equals(this.AngelUin, other.AngelUin) && EqualityComparer<string>.Default.Equals(this.AngelKey, other.AngelKey) && EqualityComparer<string>.Default.Equals(this.Skey, other.Skey) && EqualityComparer<string>.Default.Equals(this.Pskey, other.Pskey))
			{
				return EqualityComparer<string>.Default.Equals(this.Raw, other.Raw);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private LoginTicket(LoginTicket original)
	{
		this.Uin = original.Uin;
		this.AngelUin = original.AngelUin;
		this.AngelKey = original.AngelKey;
		this.Skey = original.Skey;
		this.Pskey = original.Pskey;
		this.Raw = original.Raw;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Uin, out string AngelUin, out string AngelKey, out string Skey, out string Pskey, out string Raw)
	{
		Uin = this.Uin;
		AngelUin = this.AngelUin;
		AngelKey = this.AngelKey;
		Skey = this.Skey;
		Pskey = this.Pskey;
		Raw = this.Raw;
	}

	static LoginTicket()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	public LoginTicket Clone()
	{
		return new LoginTicket(this);
	}
}
