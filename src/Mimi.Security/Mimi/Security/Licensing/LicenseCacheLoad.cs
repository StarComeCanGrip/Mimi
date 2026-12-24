using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Licensing;

public sealed class LicenseCacheLoad : IEquatable<LicenseCacheLoad>
{

	[CompilerGenerated]
	private Type Uh9G1eoj3i
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Licensing.LicenseCacheLoad).TypeHandle);
		}
	}

	public CacheStatus Status { get; init; }

	public LicenseCacheRecord? Record { get; init; }

	public string Detail { get; init; }

	public bool IsOk
	{
		get
		{
			if (Status == CacheStatus.Ok)
			{
				return Record != null;
			}
			return false;
		}
	}

	public LicenseCacheLoad(CacheStatus Status, LicenseCacheRecord? Record, string Detail)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = Status;
		this.Record = Record;
		this.Detail = Detail;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LicenseCacheLoad");
		stringBuilder.Append(" { ");
		if (aUMGKSZv6y(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool aUMGKSZv6y(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Status = ");
		P_0.Append(Status.ToString());
		P_0.Append(", Record = ");
		P_0.Append(Record);
		P_0.Append(", Detail = ");
		P_0.Append((object?)Detail);
		P_0.Append(", IsOk = ");
		P_0.Append(IsOk.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(LicenseCacheLoad? left, LicenseCacheLoad? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(LicenseCacheLoad? left, LicenseCacheLoad? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(Uh9G1eoj3i) * -1521134295 + EqualityComparer<CacheStatus>.Default.GetHashCode(this.Status)) * -1521134295 + EqualityComparer<LicenseCacheRecord>.Default.GetHashCode(this.Record)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Detail);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as LicenseCacheLoad);
	}

	[CompilerGenerated]
	public bool Equals(LicenseCacheLoad? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && Uh9G1eoj3i == other.Uh9G1eoj3i && EqualityComparer<CacheStatus>.Default.Equals(this.Status, other.Status))
			{
				if (EqualityComparer<LicenseCacheRecord>.Default.Equals(this.Record, other.Record))
				{
					return EqualityComparer<string>.Default.Equals(this.Detail, other.Detail);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private LicenseCacheLoad(LicenseCacheLoad original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = original.Status;
		this.Record = original.Record;
		this.Detail = original.Detail;
	}

	[CompilerGenerated]
	public void Deconstruct(out CacheStatus Status, out LicenseCacheRecord? Record, out string Detail)
	{
		Status = this.Status;
		Record = this.Record;
		Detail = this.Detail;
	}

	static LicenseCacheLoad()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
