using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Integrity;

public sealed class ReleaseDecision : IEquatable<ReleaseDecision>
{

	[CompilerGenerated]
	private Type Kv28IS0GqI
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Integrity.ReleaseDecision).TypeHandle);
		}
	}

	public ReleaseVerdict Verdict { get; init; }

	public string Detail { get; init; }

	public bool Allow => Verdict == ReleaseVerdict.Ok;

	public ReleaseDecision(ReleaseVerdict Verdict, string Detail)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Verdict = Verdict;
		this.Detail = Detail;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ReleaseDecision");
		stringBuilder.Append(" { ");
		if (Bnm8BJw5BV(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Bnm8BJw5BV(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Verdict = ");
		P_0.Append(Verdict.ToString());
		P_0.Append(", Detail = ");
		P_0.Append((object?)Detail);
		P_0.Append(", Allow = ");
		P_0.Append(Allow.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ReleaseDecision? left, ReleaseDecision? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ReleaseDecision? left, ReleaseDecision? right)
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
		return (EqualityComparer<Type>.Default.GetHashCode(Kv28IS0GqI) * -1521134295 + EqualityComparer<ReleaseVerdict>.Default.GetHashCode(this.Verdict)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Detail);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ReleaseDecision);
	}

	[CompilerGenerated]
	public bool Equals(ReleaseDecision? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && Kv28IS0GqI == other.Kv28IS0GqI && EqualityComparer<ReleaseVerdict>.Default.Equals(this.Verdict, other.Verdict))
			{
				return EqualityComparer<string>.Default.Equals(this.Detail, other.Detail);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ReleaseDecision(ReleaseDecision original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Verdict = original.Verdict;
		this.Detail = original.Detail;
	}

	[CompilerGenerated]
	public void Deconstruct(out ReleaseVerdict Verdict, out string Detail)
	{
		Verdict = this.Verdict;
		Detail = this.Detail;
	}

	static ReleaseDecision()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
