using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Pet;

public sealed class SpiritTrainRunResult : IEquatable<SpiritTrainRunResult>
{

	[CompilerGenerated]
	private Type SIOyz2FecHu
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Pet.SpiritTrainRunResult).TypeHandle);
		}
	}

	public bool Ok { get; init; }

	public string Summary { get; init; }

	public int Used { get; init; }

	public int Skipped { get; init; }

	public int Failed { get; init; }

	public SpiritTrainState? Before { get; init; }

	public SpiritTrainState? After { get; init; }

	public SpiritTrainResult? Commit { get; set; }

	public int Rounds { get; init; }

	public bool RelationMatched { get; init; }

	public int TargetType { get; init; }

	public SpiritTrainRunResult(bool Ok, string Summary, int Used, int Skipped, int Failed, SpiritTrainState? Before, SpiritTrainState? After, SpiritTrainResult? Commit, int Rounds = 1, bool RelationMatched = false, int TargetType = 0)
	{
		this.Ok = Ok;
		this.Summary = Summary;
		this.Used = Used;
		this.Skipped = Skipped;
		this.Failed = Failed;
		this.Before = Before;
		this.After = After;
		this.Commit = Commit;
		this.Rounds = Rounds;
		this.RelationMatched = RelationMatched;
		this.TargetType = TargetType;
	}

	public static SpiritTrainRunResult Fail(string why, SpiritTrainState? before = null)
	{
		return new SpiritTrainRunResult(Ok: false, why, 0, 0, 0, before, null, null);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SpiritTrainRunResult");
		stringBuilder.Append(" { ");
		if (f3GyzQV8FNJ(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool f3GyzQV8FNJ(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Ok = ");
		P_0.Append(Ok.ToString());
		P_0.Append(", Summary = ");
		P_0.Append((object?)Summary);
		P_0.Append(", Used = ");
		P_0.Append(Used.ToString());
		P_0.Append(", Skipped = ");
		P_0.Append(Skipped.ToString());
		P_0.Append(", Failed = ");
		P_0.Append(Failed.ToString());
		P_0.Append(", Before = ");
		P_0.Append(Before);
		P_0.Append(", After = ");
		P_0.Append(After);
		P_0.Append(", Commit = ");
		P_0.Append(Commit);
		P_0.Append(", Rounds = ");
		P_0.Append(Rounds.ToString());
		P_0.Append(", RelationMatched = ");
		P_0.Append(RelationMatched.ToString());
		P_0.Append(", TargetType = ");
		P_0.Append(TargetType.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SpiritTrainRunResult? left, SpiritTrainRunResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SpiritTrainRunResult? left, SpiritTrainRunResult? right)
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
		return ((((((((((EqualityComparer<Type>.Default.GetHashCode(SIOyz2FecHu) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Ok)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Summary)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Used)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Skipped)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Failed)) * -1521134295 + EqualityComparer<SpiritTrainState>.Default.GetHashCode(this.Before)) * -1521134295 + EqualityComparer<SpiritTrainState>.Default.GetHashCode(this.After)) * -1521134295 + EqualityComparer<SpiritTrainResult>.Default.GetHashCode(this.Commit)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Rounds)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.RelationMatched)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.TargetType);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SpiritTrainRunResult);
	}

	[CompilerGenerated]
	public bool Equals(SpiritTrainRunResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && SIOyz2FecHu == other.SIOyz2FecHu && EqualityComparer<bool>.Default.Equals(this.Ok, other.Ok) && EqualityComparer<string>.Default.Equals(this.Summary, other.Summary))
			{
				if (EqualityComparer<int>.Default.Equals(this.Used, other.Used) && EqualityComparer<int>.Default.Equals(this.Skipped, other.Skipped) && EqualityComparer<int>.Default.Equals(this.Failed, other.Failed) && EqualityComparer<SpiritTrainState>.Default.Equals(this.Before, other.Before) && EqualityComparer<SpiritTrainState>.Default.Equals(this.After, other.After) && EqualityComparer<SpiritTrainResult>.Default.Equals(this.Commit, other.Commit))
				{
					if (EqualityComparer<int>.Default.Equals(this.Rounds, other.Rounds) && EqualityComparer<bool>.Default.Equals(this.RelationMatched, other.RelationMatched))
					{
						return EqualityComparer<int>.Default.Equals(this.TargetType, other.TargetType);
					}
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private SpiritTrainRunResult(SpiritTrainRunResult original)
	{
		this.Ok = original.Ok;
		this.Summary = original.Summary;
		this.Used = original.Used;
		this.Skipped = original.Skipped;
		this.Failed = original.Failed;
		this.Before = original.Before;
		this.After = original.After;
		this.Commit = original.Commit;
		this.Rounds = original.Rounds;
		this.RelationMatched = original.RelationMatched;
		this.TargetType = original.TargetType;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Ok, out string Summary, out int Used, out int Skipped, out int Failed, out SpiritTrainState? Before, out SpiritTrainState? After, out SpiritTrainResult? Commit, out int Rounds, out bool RelationMatched, out int TargetType)
	{
		Ok = this.Ok;
		Summary = this.Summary;
		Used = this.Used;
		Skipped = this.Skipped;
		Failed = this.Failed;
		Before = this.Before;
		After = this.After;
		Commit = this.Commit;
		Rounds = this.Rounds;
		RelationMatched = this.RelationMatched;
		TargetType = this.TargetType;
	}

	static SpiritTrainRunResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	public SpiritTrainRunResult Clone() => new SpiritTrainRunResult(this);
}
