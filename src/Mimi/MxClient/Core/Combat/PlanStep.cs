using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class PlanStep : IEquatable<PlanStep>
{

	[CompilerGenerated]
	private Type V8DgXn3iaxd
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.PlanStep).TypeHandle);
		}
	}

	public string Kind { get; init; }

	public string Detail { get; init; }

	public PlanOp? Operation { get; init; }

	public PlanStep(string Kind, string Detail, PlanOp? Operation = null)
	{
		this.Kind = Kind;
		this.Detail = Detail;
		this.Operation = Operation;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlanStep");
		stringBuilder.Append(" { ");
		if (oNwgXF2Zh5k(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool oNwgXF2Zh5k(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Kind = ");
		P_0.Append((object?)Kind);
		P_0.Append(", Detail = ");
		P_0.Append((object?)Detail);
		P_0.Append(", Operation = ");
		P_0.Append(Operation);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PlanStep? left, PlanStep? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PlanStep? left, PlanStep? right)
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
		return ((EqualityComparer<Type>.Default.GetHashCode(V8DgXn3iaxd) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Detail)) * -1521134295 + EqualityComparer<PlanOp>.Default.GetHashCode(this.Operation);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PlanStep);
	}

	[CompilerGenerated]
	public bool Equals(PlanStep? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && V8DgXn3iaxd == other.V8DgXn3iaxd && EqualityComparer<string>.Default.Equals(this.Kind, other.Kind) && EqualityComparer<string>.Default.Equals(this.Detail, other.Detail))
			{
				return EqualityComparer<PlanOp>.Default.Equals(this.Operation, other.Operation);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PlanStep(PlanStep original)
	{
		this.Kind = original.Kind;
		this.Detail = original.Detail;
		this.Operation = original.Operation;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Kind, out string Detail, out PlanOp? Operation)
	{
		Kind = this.Kind;
		Detail = this.Detail;
		Operation = this.Operation;
	}

	static PlanStep()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
