using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Net;

public sealed class HostsStatus : IEquatable<HostsStatus>
{

	[CompilerGenerated]
	private Type qHCg0wvrlYK
	{
		[CompilerGenerated]
		get
		{
			return typeof(HostsStatus);
		}
	}

	public bool Readable { get; init; }

	public int OwnedLines { get; init; }

	public string[] OtherMappings { get; init; }

	public string Error { get; init; }

	public string Path { get; init; }

	public bool Missing { get; init; }

	public bool Known
	{
		get
		{
			if (!Readable)
			{
				return Missing;
			}
			return true;
		}
	}

	public HostsStatus(bool Readable, int OwnedLines, string[] OtherMappings, string Error, string Path, bool Missing)
	{
		this.Readable = Readable;
		this.OwnedLines = OwnedLines;
		this.OtherMappings = OtherMappings;
		this.Error = Error;
		this.Path = Path;
		this.Missing = Missing;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("HostsStatus");
		stringBuilder.Append(" { ");
		if (Lpyg0mXSaQr(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Lpyg0mXSaQr(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Readable = ");
		P_0.Append(Readable.ToString());
		P_0.Append(", OwnedLines = ");
		P_0.Append(OwnedLines.ToString());
		P_0.Append(", OtherMappings = ");
		P_0.Append(OtherMappings);
		P_0.Append(", Error = ");
		P_0.Append((object?)Error);
		P_0.Append(", Path = ");
		P_0.Append((object?)Path);
		P_0.Append(", Missing = ");
		P_0.Append(Missing.ToString());
		P_0.Append(", Known = ");
		P_0.Append(Known.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(HostsStatus? left, HostsStatus? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(HostsStatus? left, HostsStatus? right)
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
		return (((((EqualityComparer<Type>.Default.GetHashCode(qHCg0wvrlYK) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Readable)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.OwnedLines)) * -1521134295 + EqualityComparer<string[]>.Default.GetHashCode(this.OtherMappings)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Error)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Path)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Missing);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as HostsStatus);
	}

	[CompilerGenerated]
	public bool Equals(HostsStatus? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && qHCg0wvrlYK == other.qHCg0wvrlYK && EqualityComparer<bool>.Default.Equals(this.Readable, other.Readable) && EqualityComparer<int>.Default.Equals(this.OwnedLines, other.OwnedLines) && EqualityComparer<string[]>.Default.Equals(this.OtherMappings, other.OtherMappings) && EqualityComparer<string>.Default.Equals(this.Error, other.Error) && EqualityComparer<string>.Default.Equals(this.Path, other.Path))
			{
				return EqualityComparer<bool>.Default.Equals(this.Missing, other.Missing);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private HostsStatus(HostsStatus original)
	{
		this.Readable = original.Readable;
		this.OwnedLines = original.OwnedLines;
		this.OtherMappings = original.OtherMappings;
		this.Error = original.Error;
		this.Path = original.Path;
		this.Missing = original.Missing;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Readable, out int OwnedLines, out string[] OtherMappings, out string Error, out string Path, out bool Missing)
	{
		Readable = this.Readable;
		OwnedLines = this.OwnedLines;
		OtherMappings = this.OtherMappings;
		Error = this.Error;
		Path = this.Path;
		Missing = this.Missing;
	}

	static HostsStatus()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
