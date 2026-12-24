using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Data.Update;

public sealed class PromoteResult : IEquatable<PromoteResult>
{

	[CompilerGenerated]
	private Type TLTg8Bbepb2
	{
		[CompilerGenerated]
		get
		{
			return typeof(PromoteResult);
		}
	}

	public PromoteOutcome Outcome { get; init; }

	public string Message { get; init; }

	public DataManifest? Manifest { get; init; }

	public PromoteResult(PromoteOutcome Outcome, string Message, DataManifest? Manifest = null)
	{
		this.Outcome = Outcome;
		this.Message = Message;
		this.Manifest = Manifest;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PromoteResult");
		stringBuilder.Append(" { ");
		if (X3Og8qnXaqy(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool X3Og8qnXaqy(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Outcome = ");
		P_0.Append(Outcome.ToString());
		P_0.Append(", Message = ");
		P_0.Append((object?)Message);
		P_0.Append(", Manifest = ");
		P_0.Append(Manifest);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PromoteResult? left, PromoteResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PromoteResult? left, PromoteResult? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(TLTg8Bbepb2) * -1521134295 + EqualityComparer<PromoteOutcome>.Default.GetHashCode(this.Outcome)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Message)) * -1521134295 + EqualityComparer<DataManifest>.Default.GetHashCode(this.Manifest);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PromoteResult);
	}

	[CompilerGenerated]
	public bool Equals(PromoteResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && TLTg8Bbepb2 == other.TLTg8Bbepb2 && EqualityComparer<PromoteOutcome>.Default.Equals(this.Outcome, other.Outcome) && EqualityComparer<string>.Default.Equals(this.Message, other.Message))
			{
				return EqualityComparer<DataManifest>.Default.Equals(this.Manifest, other.Manifest);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PromoteResult(PromoteResult original)
	{
		this.Outcome = original.Outcome;
		this.Message = original.Message;
		this.Manifest = original.Manifest;
	}

	[CompilerGenerated]
	public void Deconstruct(out PromoteOutcome Outcome, out string Message, out DataManifest? Manifest)
	{
		Outcome = this.Outcome;
		Message = this.Message;
		Manifest = this.Manifest;
	}

	static PromoteResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
