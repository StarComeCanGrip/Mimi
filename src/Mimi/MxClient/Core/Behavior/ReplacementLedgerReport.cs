using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public sealed class ReplacementLedgerReport : IEquatable<ReplacementLedgerReport>
{

	[CompilerGenerated]
	private Type olOHBXR0yN2
	{
		[CompilerGenerated]
		get
		{
			return typeof(ReplacementLedgerReport);
		}
	}

	public bool Succeeded { get; set; }

	public bool IndexSaved { get; init; }

	public int Tracked { get; init; }

	public int Committed { get; init; }

	public int Removed { get; init; }

	public int Missing { get; init; }

	public int Failed { get; init; }

	public string Error { get; set; }

	public ReplacementLedgerReport(bool Succeeded, bool IndexSaved, int Tracked, int Committed = 0, int Removed = 0, int Missing = 0, int Failed = 0, string Error = "")
	{
		this.Succeeded = Succeeded;
		this.IndexSaved = IndexSaved;
		this.Tracked = Tracked;
		this.Committed = Committed;
		this.Removed = Removed;
		this.Missing = Missing;
		this.Failed = Failed;
		this.Error = Error;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ReplacementLedgerReport");
		stringBuilder.Append(" { ");
		if (cYFHBCcv22B(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool cYFHBCcv22B(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Succeeded = ");
		P_0.Append(Succeeded.ToString());
		P_0.Append(", IndexSaved = ");
		P_0.Append(IndexSaved.ToString());
		P_0.Append(", Tracked = ");
		P_0.Append(Tracked.ToString());
		P_0.Append(", Committed = ");
		P_0.Append(Committed.ToString());
		P_0.Append(", Removed = ");
		P_0.Append(Removed.ToString());
		P_0.Append(", Missing = ");
		P_0.Append(Missing.ToString());
		P_0.Append(", Failed = ");
		P_0.Append(Failed.ToString());
		P_0.Append(", Error = ");
		P_0.Append((object?)Error);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ReplacementLedgerReport? left, ReplacementLedgerReport? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ReplacementLedgerReport? left, ReplacementLedgerReport? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(olOHBXR0yN2) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Succeeded)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.IndexSaved)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Tracked)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Committed)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Removed)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Missing)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Failed)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Error);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ReplacementLedgerReport);
	}

	[CompilerGenerated]
	public bool Equals(ReplacementLedgerReport? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && olOHBXR0yN2 == other.olOHBXR0yN2 && EqualityComparer<bool>.Default.Equals(this.Succeeded, other.Succeeded) && EqualityComparer<bool>.Default.Equals(this.IndexSaved, other.IndexSaved) && EqualityComparer<int>.Default.Equals(this.Tracked, other.Tracked) && EqualityComparer<int>.Default.Equals(this.Committed, other.Committed) && EqualityComparer<int>.Default.Equals(this.Removed, other.Removed) && EqualityComparer<int>.Default.Equals(this.Missing, other.Missing) && EqualityComparer<int>.Default.Equals(this.Failed, other.Failed))
			{
				return EqualityComparer<string>.Default.Equals(this.Error, other.Error);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ReplacementLedgerReport(ReplacementLedgerReport original)
	{
		this.Succeeded = original.Succeeded;
		this.IndexSaved = original.IndexSaved;
		this.Tracked = original.Tracked;
		this.Committed = original.Committed;
		this.Removed = original.Removed;
		this.Missing = original.Missing;
		this.Failed = original.Failed;
		this.Error = original.Error;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Succeeded, out bool IndexSaved, out int Tracked, out int Committed, out int Removed, out int Missing, out int Failed, out string Error)
	{
		Succeeded = this.Succeeded;
		IndexSaved = this.IndexSaved;
		Tracked = this.Tracked;
		Committed = this.Committed;
		Removed = this.Removed;
		Missing = this.Missing;
		Failed = this.Failed;
		Error = this.Error;
	}

	static ReplacementLedgerReport()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	public ReplacementLedgerReport Clone()
	{
		return new ReplacementLedgerReport(this);
	}
}
