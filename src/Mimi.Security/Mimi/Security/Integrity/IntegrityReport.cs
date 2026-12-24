using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Integrity;

public sealed class IntegrityReport : IEquatable<IntegrityReport>
{

	[CompilerGenerated]
	private Type yhH8VRdn1O
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Integrity.IntegrityReport).TypeHandle);
		}
	}

	public IntegrityStatus Status { get; init; }

	public bool AllowStart { get; init; }

	public string Summary { get; init; }

	public IReadOnlyList<IntegrityEntry> Entries { get; init; }

	public IReadOnlyList<string> Alerts { get; init; }

	public int Failed => Entries.Count((IntegrityEntry e) => e.Status != EntryStatus.Ok);

	public bool IsPerfect => Status == IntegrityStatus.Ok;

	public IntegrityReport(IntegrityStatus Status, bool AllowStart, string Summary, IReadOnlyList<IntegrityEntry> Entries, IReadOnlyList<string> Alerts)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = Status;
		this.AllowStart = AllowStart;
		this.Summary = Summary;
		this.Entries = Entries;
		this.Alerts = Alerts;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("IntegrityReport");
		stringBuilder.Append(" { ");
		if (Y9G8vBHGun(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Y9G8vBHGun(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Status = ");
		P_0.Append(Status.ToString());
		P_0.Append(", AllowStart = ");
		P_0.Append(AllowStart.ToString());
		P_0.Append(", Summary = ");
		P_0.Append((object?)Summary);
		P_0.Append(", Entries = ");
		P_0.Append(Entries);
		P_0.Append(", Alerts = ");
		P_0.Append(Alerts);
		P_0.Append(", Failed = ");
		P_0.Append(Failed.ToString());
		P_0.Append(", IsPerfect = ");
		P_0.Append(IsPerfect.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(IntegrityReport? left, IntegrityReport? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(IntegrityReport? left, IntegrityReport? right)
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
		return ((((EqualityComparer<Type>.Default.GetHashCode(yhH8VRdn1O) * -1521134295 + EqualityComparer<IntegrityStatus>.Default.GetHashCode(this.Status)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.AllowStart)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Summary)) * -1521134295 + EqualityComparer<IReadOnlyList<IntegrityEntry>>.Default.GetHashCode(this.Entries)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.Alerts);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as IntegrityReport);
	}

	[CompilerGenerated]
	public bool Equals(IntegrityReport? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null)
			{
				if (yhH8VRdn1O == other.yhH8VRdn1O && EqualityComparer<IntegrityStatus>.Default.Equals(this.Status, other.Status) && EqualityComparer<bool>.Default.Equals(this.AllowStart, other.AllowStart) && EqualityComparer<string>.Default.Equals(this.Summary, other.Summary) && EqualityComparer<IReadOnlyList<IntegrityEntry>>.Default.Equals(this.Entries, other.Entries))
				{
					return EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.Alerts, other.Alerts);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private IntegrityReport(IntegrityReport original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = original.Status;
		this.AllowStart = original.AllowStart;
		this.Summary = original.Summary;
		this.Entries = original.Entries;
		this.Alerts = original.Alerts;
	}

	[CompilerGenerated]
	public void Deconstruct(out IntegrityStatus Status, out bool AllowStart, out string Summary, out IReadOnlyList<IntegrityEntry> Entries, out IReadOnlyList<string> Alerts)
	{
		Status = this.Status;
		AllowStart = this.AllowStart;
		Summary = this.Summary;
		Entries = this.Entries;
		Alerts = this.Alerts;
	}

	static IntegrityReport()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
