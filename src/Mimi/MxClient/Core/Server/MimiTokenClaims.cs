using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Server;

public sealed class MimiTokenClaims : IEquatable<MimiTokenClaims>
{

	[CompilerGenerated]
	private Type EtVy9UmQZJR
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Server.MimiTokenClaims).TypeHandle);
		}
	}

	public string KeyId { get; init; }

	public string Device { get; init; }

	public string Plan { get; init; }

	public long ExpiresAt { get; init; }

	public long LicenseExpiresAt { get; init; }

	public int Epoch { get; init; }

	public int GraceSeconds { get; init; }

	public bool Expired { get; init; }

	public IReadOnlyList<string> Features { get; init; }

	public MimiTokenClaims(string KeyId, string Device, string Plan, long ExpiresAt, long LicenseExpiresAt, int Epoch, int GraceSeconds, bool Expired, IReadOnlyList<string> Features)
	{
		this.KeyId = KeyId;
		this.Device = Device;
		this.Plan = Plan;
		this.ExpiresAt = ExpiresAt;
		this.LicenseExpiresAt = LicenseExpiresAt;
		this.Epoch = Epoch;
		this.GraceSeconds = GraceSeconds;
		this.Expired = Expired;
		this.Features = Features;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TianjiTokenClaims");
		stringBuilder.Append(" { ");
		if (WCTy9jWZJ6N(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool WCTy9jWZJ6N(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("KeyId = ");
		P_0.Append((object?)KeyId);
		P_0.Append(", Device = ");
		P_0.Append((object?)Device);
		P_0.Append(", Plan = ");
		P_0.Append((object?)Plan);
		P_0.Append(", ExpiresAt = ");
		P_0.Append(ExpiresAt.ToString());
		P_0.Append(", LicenseExpiresAt = ");
		P_0.Append(LicenseExpiresAt.ToString());
		P_0.Append(", Epoch = ");
		P_0.Append(Epoch.ToString());
		P_0.Append(", GraceSeconds = ");
		P_0.Append(GraceSeconds.ToString());
		P_0.Append(", Expired = ");
		P_0.Append(Expired.ToString());
		P_0.Append(", Features = ");
		P_0.Append(Features);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(MimiTokenClaims? left, MimiTokenClaims? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(MimiTokenClaims? left, MimiTokenClaims? right)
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
		return ((((((((EqualityComparer<Type>.Default.GetHashCode(EtVy9UmQZJR) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.KeyId)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Device)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Plan)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.ExpiresAt)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.LicenseExpiresAt)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Epoch)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.GraceSeconds)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Expired)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.Features);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as MimiTokenClaims);
	}

	[CompilerGenerated]
	public bool Equals(MimiTokenClaims? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && EtVy9UmQZJR == other.EtVy9UmQZJR && EqualityComparer<string>.Default.Equals(this.KeyId, other.KeyId) && EqualityComparer<string>.Default.Equals(this.Device, other.Device) && EqualityComparer<string>.Default.Equals(this.Plan, other.Plan) && EqualityComparer<long>.Default.Equals(this.ExpiresAt, other.ExpiresAt) && EqualityComparer<long>.Default.Equals(this.LicenseExpiresAt, other.LicenseExpiresAt) && EqualityComparer<int>.Default.Equals(this.Epoch, other.Epoch) && EqualityComparer<int>.Default.Equals(this.GraceSeconds, other.GraceSeconds) && EqualityComparer<bool>.Default.Equals(this.Expired, other.Expired))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.Features, other.Features);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private MimiTokenClaims(MimiTokenClaims original)
	{
		this.KeyId = original.KeyId;
		this.Device = original.Device;
		this.Plan = original.Plan;
		this.ExpiresAt = original.ExpiresAt;
		this.LicenseExpiresAt = original.LicenseExpiresAt;
		this.Epoch = original.Epoch;
		this.GraceSeconds = original.GraceSeconds;
		this.Expired = original.Expired;
		this.Features = original.Features;
	}

	[CompilerGenerated]
	public void Deconstruct(out string KeyId, out string Device, out string Plan, out long ExpiresAt, out long LicenseExpiresAt, out int Epoch, out int GraceSeconds, out bool Expired, out IReadOnlyList<string> Features)
	{
		KeyId = this.KeyId;
		Device = this.Device;
		Plan = this.Plan;
		ExpiresAt = this.ExpiresAt;
		LicenseExpiresAt = this.LicenseExpiresAt;
		Epoch = this.Epoch;
		GraceSeconds = this.GraceSeconds;
		Expired = this.Expired;
		Features = this.Features;
	}

	static MimiTokenClaims()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
