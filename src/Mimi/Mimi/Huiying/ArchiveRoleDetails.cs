using System;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace Mimi.Huiying;

public sealed record ArchiveRoleDetails
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ArchiveRoleDetails);
		}
	}

	public uint BirthTime { get; init; }

	public uint Stamina { get; init; }

	public uint Wisdom { get; init; }

	public uint Charm { get; init; }

	public int TitleId { get; init; }

	public int TitleLevel { get; init; }

	public DateTimeOffset ObservedAt { get; init; }

	public string Source { get; init; }

	public ArchiveRoleDetails(uint BirthTime, uint Stamina, uint Wisdom, uint Charm, int TitleId, int TitleLevel, DateTimeOffset ObservedAt, string Source)
	{
		this.BirthTime = BirthTime;
		this.Stamina = Stamina;
		this.Wisdom = Wisdom;
		this.Charm = Charm;
		this.TitleId = TitleId;
		this.TitleLevel = TitleLevel;
		this.ObservedAt = ObservedAt;
		this.Source = Source;
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("BirthTime = ");
		builder.Append(BirthTime.ToString());
		builder.Append(", Stamina = ");
		builder.Append(Stamina.ToString());
		builder.Append(", Wisdom = ");
		builder.Append(Wisdom.ToString());
		builder.Append(", Charm = ");
		builder.Append(Charm.ToString());
		builder.Append(", TitleId = ");
		builder.Append(TitleId.ToString());
		builder.Append(", TitleLevel = ");
		builder.Append(TitleLevel.ToString());
		builder.Append(", ObservedAt = ");
		builder.Append(ObservedAt.ToString());
		builder.Append(", Source = ");
		builder.Append((object?)Source);
		return true;
	}

	[CompilerGenerated]
	private ArchiveRoleDetails(ArchiveRoleDetails original)
	{
		BirthTime = original.BirthTime;
		Stamina = original.Stamina;
		Wisdom = original.Wisdom;
		Charm = original.Charm;
		TitleId = original.TitleId;
		TitleLevel = original.TitleLevel;
		ObservedAt = original.ObservedAt;
		Source = original.Source;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint BirthTime, out uint Stamina, out uint Wisdom, out uint Charm, out int TitleId, out int TitleLevel, out DateTimeOffset ObservedAt, out string Source)
	{
		BirthTime = this.BirthTime;
		Stamina = this.Stamina;
		Wisdom = this.Wisdom;
		Charm = this.Charm;
		TitleId = this.TitleId;
		TitleLevel = this.TitleLevel;
		ObservedAt = this.ObservedAt;
		Source = this.Source;
	}

	static ArchiveRoleDetails()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
