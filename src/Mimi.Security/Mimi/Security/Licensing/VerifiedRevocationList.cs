using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Licensing;

public sealed class VerifiedRevocationList : IEquatable<VerifiedRevocationList>
{
	[CompilerGenerated]
	private sealed class CallbackScope21_0
	{
		public string RImeBQY0ED;

		public CallbackScope21_0()
		{
			SecurityRuntimeInitializationStub.meGW3LfG2Y();
		}

		static CallbackScope21_0()
		{
			SecurityObfuscationRuntime.PYHwOQkJ5s();
		}
	}

	[CompilerGenerated]
	private Type e4vyXmJkLG
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Licensing.VerifiedRevocationList).TypeHandle);
		}
	}

	public string Issuer { get; init; }

	public long IssuedAt { get; init; }

	public long NextUpdate { get; init; }

	public IReadOnlyList<RevocationEntry> Entries { get; init; }

	public VerifiedRevocationList(string Issuer, long IssuedAt, long NextUpdate, IReadOnlyList<RevocationEntry> Entries)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Issuer = Issuer;
		this.IssuedAt = IssuedAt;
		this.NextUpdate = NextUpdate;
		this.Entries = Entries;
	}

	public bool IsStale(long nowUnix)
	{
		if (NextUpdate > 0)
		{
			return nowUnix > NextUpdate;
		}
		return false;
	}

	public bool IsRevoked(string? licenseId, int tokenEpoch)
	{
		if (string.IsNullOrWhiteSpace(licenseId))
		{
			return false;
		}
		foreach (RevocationEntry entry in Entries)
		{
			if (string.Equals(entry.Sub, licenseId, StringComparison.Ordinal))
			{
				if (tokenEpoch <= entry.Epoch)
				{
					return true;
				}
			}
		}
		return false;
	}

	public RevocationEntry? Find(string? licenseId)
	{
		CallbackScope21_0 CS_0024_003C_003E8__locals3 = new CallbackScope21_0();
		CS_0024_003C_003E8__locals3.RImeBQY0ED = licenseId;
		if (string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals3.RImeBQY0ED))
		{
			return null;
		}
		return Entries.FirstOrDefault((RevocationEntry e) => string.Equals(e.Sub, CS_0024_003C_003E8__locals3.RImeBQY0ED, StringComparison.Ordinal));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("VerifiedRevocationList");
		stringBuilder.Append(" { ");
		if (DKEGzbDZ6r(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool DKEGzbDZ6r(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Issuer = ");
		P_0.Append((object?)Issuer);
		P_0.Append(", IssuedAt = ");
		P_0.Append(IssuedAt.ToString());
		P_0.Append(", NextUpdate = ");
		P_0.Append(NextUpdate.ToString());
		P_0.Append(", Entries = ");
		P_0.Append(Entries);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(VerifiedRevocationList? left, VerifiedRevocationList? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(VerifiedRevocationList? left, VerifiedRevocationList? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(e4vyXmJkLG) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Issuer)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.IssuedAt)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.NextUpdate)) * -1521134295 + EqualityComparer<IReadOnlyList<RevocationEntry>>.Default.GetHashCode(this.Entries);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as VerifiedRevocationList);
	}

	[CompilerGenerated]
	public bool Equals(VerifiedRevocationList? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && e4vyXmJkLG == other.e4vyXmJkLG && EqualityComparer<string>.Default.Equals(this.Issuer, other.Issuer) && EqualityComparer<long>.Default.Equals(this.IssuedAt, other.IssuedAt))
			{
				if (EqualityComparer<long>.Default.Equals(this.NextUpdate, other.NextUpdate))
				{
					return EqualityComparer<IReadOnlyList<RevocationEntry>>.Default.Equals(this.Entries, other.Entries);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private VerifiedRevocationList(VerifiedRevocationList original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Issuer = original.Issuer;
		this.IssuedAt = original.IssuedAt;
		this.NextUpdate = original.NextUpdate;
		this.Entries = original.Entries;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Issuer, out long IssuedAt, out long NextUpdate, out IReadOnlyList<RevocationEntry> Entries)
	{
		Issuer = this.Issuer;
		IssuedAt = this.IssuedAt;
		NextUpdate = this.NextUpdate;
		Entries = this.Entries;
	}

	static VerifiedRevocationList()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
