using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace Mimi.Huiying;

public sealed record ArchiveIdentity
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(ArchiveIdentity);
		}
	}

	public string Nickname { get; init; }

	public int RoleLevel { get; init; }

	public int TrainerLevel { get; init; }

	public uint TrainerExp { get; init; }

	public uint GuardianPetId { get; init; }

	public uint GuardianPetLevel { get; init; }

	public DateTimeOffset ObservedAt { get; init; }

	public string Source { get; init; }

	public ArchiveIdentity(string Nickname, int RoleLevel, int TrainerLevel, uint TrainerExp, uint GuardianPetId, uint GuardianPetLevel, DateTimeOffset ObservedAt, string Source)
	{
		this.Nickname = Nickname;
		this.RoleLevel = RoleLevel;
		this.TrainerLevel = TrainerLevel;
		this.TrainerExp = TrainerExp;
		this.GuardianPetId = GuardianPetId;
		this.GuardianPetLevel = GuardianPetLevel;
		this.ObservedAt = ObservedAt;
		this.Source = Source;
	}

	[CompilerGenerated]
	private ArchiveIdentity(ArchiveIdentity original)
	{
		Nickname = original.Nickname;
		RoleLevel = original.RoleLevel;
		TrainerLevel = original.TrainerLevel;
		TrainerExp = original.TrainerExp;
		GuardianPetId = original.GuardianPetId;
		GuardianPetLevel = original.GuardianPetLevel;
		ObservedAt = original.ObservedAt;
		Source = original.Source;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Nickname, out int RoleLevel, out int TrainerLevel, out uint TrainerExp, out uint GuardianPetId, out uint GuardianPetLevel, out DateTimeOffset ObservedAt, out string Source)
	{
		Nickname = this.Nickname;
		RoleLevel = this.RoleLevel;
		TrainerLevel = this.TrainerLevel;
		TrainerExp = this.TrainerExp;
		GuardianPetId = this.GuardianPetId;
		GuardianPetLevel = this.GuardianPetLevel;
		ObservedAt = this.ObservedAt;
		Source = this.Source;
	}

	static ArchiveIdentity()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
