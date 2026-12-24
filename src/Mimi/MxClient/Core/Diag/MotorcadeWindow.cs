using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Diag;

internal sealed record MotorcadeWindow
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Diag.MotorcadeWindow).TypeHandle);
		}
	}

	public int Slot { get; init; }

	public uint Account { get; init; }

	public string Name { get; init; }

	public string Status { get; init; }

	public string Lineup { get; init; }

	public string Rank { get; init; }

	public string PeakRank { get; init; }

	public MotorcadeWindow(int Slot, uint Account, string Name, string Status, string Lineup, string Rank, string PeakRank)
	{
		this.Slot = Slot;
		this.Account = Account;
		this.Name = Name;
		this.Status = Status;
		this.Lineup = Lineup;
		this.Rank = Rank;
		this.PeakRank = PeakRank;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("MotorcadeWindow");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		else
		{
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Slot = ");
		builder.Append(Slot.ToString());
		builder.Append(", Account = ");
		builder.Append(Account.ToString());
		builder.Append(", Name = ");
		builder.Append((object?)Name);
		builder.Append(", Status = ");
		builder.Append((object?)Status);
		builder.Append(", Lineup = ");
		builder.Append((object?)Lineup);
		builder.Append(", Rank = ");
		builder.Append((object?)Rank);
		builder.Append(", PeakRank = ");
		builder.Append((object?)PeakRank);
		return true;
	}

	[CompilerGenerated]
	private MotorcadeWindow(MotorcadeWindow original)
	{
		Slot = original.Slot;
		Account = original.Account;
		Name = original.Name;
		Status = original.Status;
		Lineup = original.Lineup;
		Rank = original.Rank;
		PeakRank = original.PeakRank;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Slot, out uint Account, out string Name, out string Status, out string Lineup, out string Rank, out string PeakRank)
	{
		Slot = this.Slot;
		Account = this.Account;
		Name = this.Name;
		Status = this.Status;
		Lineup = this.Lineup;
		Rank = this.Rank;
		PeakRank = this.PeakRank;
	}

	static MotorcadeWindow()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
