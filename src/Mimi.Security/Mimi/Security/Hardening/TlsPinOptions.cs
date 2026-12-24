using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Hardening;

public sealed class TlsPinOptions : IEquatable<TlsPinOptions>
{

	[CompilerGenerated]
	private Type BhOxCYkv2i
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Hardening.TlsPinOptions).TypeHandle);
		}
	}

	public IReadOnlyCollection<string> SpkiPins { get; init; }

	public bool RequireValidChain { get; init; }

	public TimeSpan? Timeout { get; init; }

	public bool HasPins => SpkiPins.Count > 0;

	public TlsPinOptions(IReadOnlyCollection<string> SpkiPins, bool RequireValidChain = true, TimeSpan? Timeout = null)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.SpkiPins = SpkiPins;
		this.RequireValidChain = RequireValidChain;
		this.Timeout = Timeout;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TlsPinOptions");
		stringBuilder.Append(" { ");
		if (iihxLOaCxs(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool iihxLOaCxs(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("SpkiPins = ");
		P_0.Append(SpkiPins);
		P_0.Append(", RequireValidChain = ");
		P_0.Append(RequireValidChain.ToString());
		P_0.Append(", Timeout = ");
		P_0.Append(Timeout.ToString());
		P_0.Append(", HasPins = ");
		P_0.Append(HasPins.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TlsPinOptions? left, TlsPinOptions? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TlsPinOptions? left, TlsPinOptions? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(BhOxCYkv2i) * -1521134295 + EqualityComparer<IReadOnlyCollection<string>>.Default.GetHashCode(this.SpkiPins)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.RequireValidChain)) * -1521134295 + EqualityComparer<TimeSpan?>.Default.GetHashCode(this.Timeout);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TlsPinOptions);
	}

	[CompilerGenerated]
	public bool Equals(TlsPinOptions? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && BhOxCYkv2i == other.BhOxCYkv2i && EqualityComparer<IReadOnlyCollection<string>>.Default.Equals(this.SpkiPins, other.SpkiPins) && EqualityComparer<bool>.Default.Equals(this.RequireValidChain, other.RequireValidChain))
			{
				return EqualityComparer<TimeSpan?>.Default.Equals(this.Timeout, other.Timeout);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private TlsPinOptions(TlsPinOptions original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.SpkiPins = original.SpkiPins;
		this.RequireValidChain = original.RequireValidChain;
		this.Timeout = original.Timeout;
	}

	[CompilerGenerated]
	public void Deconstruct(out IReadOnlyCollection<string> SpkiPins, out bool RequireValidChain, out TimeSpan? Timeout)
	{
		SpkiPins = this.SpkiPins;
		RequireValidChain = this.RequireValidChain;
		Timeout = this.Timeout;
	}

	static TlsPinOptions()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
