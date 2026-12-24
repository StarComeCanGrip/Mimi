using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class BuffInfo : IEquatable<BuffInfo>
{

	[CompilerGenerated]
	private Type UTaglsquoYQ
	{
		[CompilerGenerated]
		get
		{
			return typeof(BuffInfo);
		}
	}

	public byte Id { get; init; }

	public byte BuffType { get; init; }

	public byte Cause { get; init; }

	public SourceMark Source { get; init; }

	public BuffInfo(byte Id, byte BuffType, byte Cause)
	{
		this.Id = Id;
		this.BuffType = BuffType;
		this.Cause = Cause;
		this.Source = SourceMark.Server;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BuffInfo");
		stringBuilder.Append(" { ");
		if (HCQglks8u4b(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool HCQglks8u4b(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Id = ");
		P_0.Append(Id.ToString());
		P_0.Append(", BuffType = ");
		P_0.Append(BuffType.ToString());
		P_0.Append(", Cause = ");
		P_0.Append(Cause.ToString());
		P_0.Append(", Source = ");
		P_0.Append(Source.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BuffInfo? left, BuffInfo? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(BuffInfo? left, BuffInfo? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(UTaglsquoYQ) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(this.BuffType)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(this.Cause)) * -1521134295 + EqualityComparer<SourceMark>.Default.GetHashCode(this.Source);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as BuffInfo);
	}

	[CompilerGenerated]
	public bool Equals(BuffInfo? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && UTaglsquoYQ == other.UTaglsquoYQ && EqualityComparer<byte>.Default.Equals(this.Id, other.Id) && EqualityComparer<byte>.Default.Equals(this.BuffType, other.BuffType) && EqualityComparer<byte>.Default.Equals(this.Cause, other.Cause))
			{
				return EqualityComparer<SourceMark>.Default.Equals(this.Source, other.Source);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private BuffInfo(BuffInfo original)
	{
		this.Id = original.Id;
		this.BuffType = original.BuffType;
		this.Cause = original.Cause;
		this.Source = original.Source;
	}

	[CompilerGenerated]
	public void Deconstruct(out byte Id, out byte BuffType, out byte Cause)
	{
		Id = this.Id;
		BuffType = this.BuffType;
		Cause = this.Cause;
	}

	static BuffInfo()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
