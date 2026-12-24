using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Licensing;

public sealed class TokenClaims : IEquatable<TokenClaims>
{
	[CompilerGenerated]
	private sealed class CallbackScope61_0
	{
		public string plmejEpMK4;

		public CallbackScope61_0()
		{
			SecurityRuntimeInitializationStub.meGW3LfG2Y();
		}

		static CallbackScope61_0()
		{
			SecurityObfuscationRuntime.PYHwOQkJ5s();
		}
	}

	[CompilerGenerated]
	private Type g1lyfXfQEJ
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Licensing.TokenClaims).TypeHandle);
		}
	}

	public string Subject { get; init; }

	public string Device { get; init; }

	public string Plan { get; init; }

	public string Issuer { get; init; }

	public long IssuedAt { get; init; }

	public long NotBefore { get; init; }

	public long ExpiresAt { get; init; }

	public long LicenseExpiresAt { get; init; }

	public int Epoch { get; init; }

	public int GraceSeconds { get; init; }

	public string Jti { get; init; }

	public IReadOnlyList<string> Features { get; init; }

	public string Edition { get; init; }

	public string MinClient { get; init; }

	public TokenClaims(string Subject, string Device, string Plan, string Issuer, long IssuedAt, long NotBefore, long ExpiresAt, long LicenseExpiresAt, int Epoch, int GraceSeconds, string Jti, IReadOnlyList<string> Features, string Edition, string MinClient)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Subject = Subject;
		this.Device = Device;
		this.Plan = Plan;
		this.Issuer = Issuer;
		this.IssuedAt = IssuedAt;
		this.NotBefore = NotBefore;
		this.ExpiresAt = ExpiresAt;
		this.LicenseExpiresAt = LicenseExpiresAt;
		this.Epoch = Epoch;
		this.GraceSeconds = GraceSeconds;
		this.Jti = Jti;
		this.Features = Features;
		this.Edition = Edition;
		this.MinClient = MinClient;
	}

	public bool IsExpiredAt(long nowUnix)
	{
		return ExpiresAt <= nowUnix;
	}

	public bool IsNotYetValidAt(long nowUnix)
	{
		return NotBefore > nowUnix;
	}

	public bool HasFeature(string feature)
	{
		CallbackScope61_0 CS_0024_003C_003E8__locals2 = new CallbackScope61_0();
		CS_0024_003C_003E8__locals2.plmejEpMK4 = feature;
		return Features.Any((string f) => string.Equals(f, CS_0024_003C_003E8__locals2.plmejEpMK4, StringComparison.OrdinalIgnoreCase));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TokenClaims");
		stringBuilder.Append(" { ");
		if (wHYyU5Mb0g(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool wHYyU5Mb0g(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Subject = ");
		P_0.Append((object?)Subject);
		P_0.Append(", Device = ");
		P_0.Append((object?)Device);
		P_0.Append(", Plan = ");
		P_0.Append((object?)Plan);
		P_0.Append(", Issuer = ");
		P_0.Append((object?)Issuer);
		P_0.Append(", IssuedAt = ");
		P_0.Append(IssuedAt.ToString());
		P_0.Append(", NotBefore = ");
		P_0.Append(NotBefore.ToString());
		P_0.Append(", ExpiresAt = ");
		P_0.Append(ExpiresAt.ToString());
		P_0.Append(", LicenseExpiresAt = ");
		P_0.Append(LicenseExpiresAt.ToString());
		P_0.Append(", Epoch = ");
		P_0.Append(Epoch.ToString());
		P_0.Append(", GraceSeconds = ");
		P_0.Append(GraceSeconds.ToString());
		P_0.Append(", Jti = ");
		P_0.Append((object?)Jti);
		P_0.Append(", Features = ");
		P_0.Append(Features);
		P_0.Append(", Edition = ");
		P_0.Append((object?)Edition);
		P_0.Append(", MinClient = ");
		P_0.Append((object?)MinClient);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TokenClaims? left, TokenClaims? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TokenClaims? left, TokenClaims? right)
	{
		if ((object)left == right)
		{
			return true;
		}
		return left?.Equals(right) ?? false;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((((((((((EqualityComparer<Type>.Default.GetHashCode(g1lyfXfQEJ) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Subject)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Device)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Plan)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Issuer)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.IssuedAt)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.NotBefore)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.ExpiresAt)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.LicenseExpiresAt)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Epoch)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.GraceSeconds)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Jti)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.Features)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Edition)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.MinClient);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TokenClaims);
	}

	[CompilerGenerated]
	public bool Equals(TokenClaims? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null)
			{
				if (g1lyfXfQEJ == other.g1lyfXfQEJ && EqualityComparer<string>.Default.Equals(this.Subject, other.Subject))
				{
					if (EqualityComparer<string>.Default.Equals(this.Device, other.Device) && EqualityComparer<string>.Default.Equals(this.Plan, other.Plan) && EqualityComparer<string>.Default.Equals(this.Issuer, other.Issuer) && EqualityComparer<long>.Default.Equals(this.IssuedAt, other.IssuedAt) && EqualityComparer<long>.Default.Equals(this.NotBefore, other.NotBefore) && EqualityComparer<long>.Default.Equals(this.ExpiresAt, other.ExpiresAt) && EqualityComparer<long>.Default.Equals(this.LicenseExpiresAt, other.LicenseExpiresAt) && EqualityComparer<int>.Default.Equals(this.Epoch, other.Epoch) && EqualityComparer<int>.Default.Equals(this.GraceSeconds, other.GraceSeconds) && EqualityComparer<string>.Default.Equals(this.Jti, other.Jti) && EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.Features, other.Features) && EqualityComparer<string>.Default.Equals(this.Edition, other.Edition))
					{
						return EqualityComparer<string>.Default.Equals(this.MinClient, other.MinClient);
					}
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private TokenClaims(TokenClaims original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Subject = original.Subject;
		this.Device = original.Device;
		this.Plan = original.Plan;
		this.Issuer = original.Issuer;
		this.IssuedAt = original.IssuedAt;
		this.NotBefore = original.NotBefore;
		this.ExpiresAt = original.ExpiresAt;
		this.LicenseExpiresAt = original.LicenseExpiresAt;
		this.Epoch = original.Epoch;
		this.GraceSeconds = original.GraceSeconds;
		this.Jti = original.Jti;
		this.Features = original.Features;
		this.Edition = original.Edition;
		this.MinClient = original.MinClient;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Subject, out string Device, out string Plan, out string Issuer, out long IssuedAt, out long NotBefore, out long ExpiresAt, out long LicenseExpiresAt, out int Epoch, out int GraceSeconds, out string Jti, out IReadOnlyList<string> Features, out string Edition, out string MinClient)
	{
		Subject = this.Subject;
		Device = this.Device;
		Plan = this.Plan;
		Issuer = this.Issuer;
		IssuedAt = this.IssuedAt;
		NotBefore = this.NotBefore;
		ExpiresAt = this.ExpiresAt;
		LicenseExpiresAt = this.LicenseExpiresAt;
		Epoch = this.Epoch;
		GraceSeconds = this.GraceSeconds;
		Jti = this.Jti;
		Features = this.Features;
		Edition = this.Edition;
		MinClient = this.MinClient;
	}

	static TokenClaims()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
