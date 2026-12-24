using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace Mimi.Huiying;

public sealed record ArchiveProfile
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Huiying.ArchiveProfile).TypeHandle);
		}
	}

	public ArchiveIdentity? Identity { get; init; }

	public ArchiveLadder? Ladder { get; init; }

	public ArchiveElementBest? ElementBest { get; init; }

	public ArchiveRoleDetails? Details { get; init; }

	public ArchiveProfile(ArchiveIdentity? Identity = null, ArchiveLadder? Ladder = null, ArchiveElementBest? ElementBest = null, ArchiveRoleDetails? Details = null)
	{
		this.Identity = Identity;
		this.Ladder = Ladder;
		this.ElementBest = ElementBest;
		this.Details = Details;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ArchiveProfile");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("Identity = ");
		builder.Append(Identity);
		builder.Append(", Ladder = ");
		builder.Append(Ladder);
		builder.Append(", ElementBest = ");
		builder.Append(ElementBest);
		builder.Append(", Details = ");
		builder.Append(Details);
		return true;
	}

	[CompilerGenerated]
	private ArchiveProfile(ArchiveProfile original)
	{
		Identity = original.Identity;
		Ladder = original.Ladder;
		ElementBest = original.ElementBest;
		Details = original.Details;
	}

	[CompilerGenerated]
	public void Deconstruct(out ArchiveIdentity? Identity, out ArchiveLadder? Ladder, out ArchiveElementBest? ElementBest, out ArchiveRoleDetails? Details)
	{
		Identity = this.Identity;
		Ladder = this.Ladder;
		ElementBest = this.ElementBest;
		Details = this.Details;
	}

	static ArchiveProfile()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
