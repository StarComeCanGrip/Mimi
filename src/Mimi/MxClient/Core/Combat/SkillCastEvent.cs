using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed record SkillCastEvent : BattleEvent
{
	[CompilerGenerated]
	protected override Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(SkillCastEvent);
		}
	}

	public uint Round { get; init; }

	public int Order { get; init; }

	public uint CasterUin { get; init; }

	public byte CasterType { get; init; }

	public byte CasterIndex { get; init; }

	public uint SkillId { get; init; }

	public byte SkillType { get; init; }

	public uint TargetUin { get; init; }

	public byte TargetIndex { get; init; }

	public bool IsMiss { get; init; }

	public bool IsShaut { get; init; }

	public bool IsHurt { get; init; }

	public byte Weather { get; init; }

	public byte SuperformType { get; init; }

	public byte Hits { get; init; }

	public IReadOnlyList<StatusAppliedEvent>? AppliedStatuses { get; init; }

	public bool HasAffects { get; init; }

	[CompilerGenerated]
	private bool JYagYNGlYZe;

	public byte? CasterLock { get; set; }

	public byte? TargetLock { get; set; }

	[CompilerGenerated]
	private bool Ra8gYkKoRZe;

	public bool HolyFieldLock { get; set; }

	public HolyLockReadout? HolyLock { get; init; }

	public int? WanxiangUses { get; init; }

	public int? ImplicitPhase { get; init; }

	public bool ImplicitContinuation { get; init; }

	public bool IsImplicitExpiry { get; init; }

	public int? ContinuationSpeed { get; init; }

	public bool ShowActivePhase { get; init; }

	public bool ContinuationPhaseUnknown { get; init; }

	[CompilerGenerated]
	private int? LL8g4gi6iKx;

	public BroadcastContinuationKind ContinuationKind { get; set; }

	public bool SuppressContinuationCast { get; init; }

	public SkillCastEvent(uint Round, int Order, uint CasterUin, byte CasterType, byte CasterIndex, uint SkillId, byte SkillType, uint TargetUin, byte TargetIndex, bool IsMiss, bool IsShaut, bool IsHurt, byte Weather, byte SuperformType, byte Hits = 0)
	{
		this.Round = Round;
		this.Order = Order;
		this.CasterUin = CasterUin;
		this.CasterType = CasterType;
		this.CasterIndex = CasterIndex;
		this.SkillId = SkillId;
		this.SkillType = SkillType;
		this.TargetUin = TargetUin;
		this.TargetIndex = TargetIndex;
		this.IsMiss = IsMiss;
		this.IsShaut = IsShaut;
		this.IsHurt = IsHurt;
		this.Weather = Weather;
		this.SuperformType = SuperformType;
		this.Hits = Hits;
	}

	[SpecialName]
	[CompilerGenerated]
	internal bool dZbgY4D4b3m()
	{
		return JYagYNGlYZe;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void VHqgYeEWqcc(bool P_0)
	{
		JYagYNGlYZe = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal bool nB1gYFnX8UE()
	{
		return Ra8gYkKoRZe;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void EcsgY7DA83h(bool P_0)
	{
		Ra8gYkKoRZe = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	internal int? w31gYaBj8bN()
	{
		return LL8g4gi6iKx;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void lrlgY3v39MF(int? P_0)
	{
		LL8g4gi6iKx = P_0;
	}

	[CompilerGenerated]
	public void Deconstruct(out uint Round, out int Order, out uint CasterUin, out byte CasterType, out byte CasterIndex, out uint SkillId, out byte SkillType, out uint TargetUin, out byte TargetIndex, out bool IsMiss, out bool IsShaut, out bool IsHurt, out byte Weather, out byte SuperformType, out byte Hits)
	{
		Round = this.Round;
		Order = this.Order;
		CasterUin = this.CasterUin;
		CasterType = this.CasterType;
		CasterIndex = this.CasterIndex;
		SkillId = this.SkillId;
		SkillType = this.SkillType;
		TargetUin = this.TargetUin;
		TargetIndex = this.TargetIndex;
		IsMiss = this.IsMiss;
		IsShaut = this.IsShaut;
		IsHurt = this.IsHurt;
		Weather = this.Weather;
		SuperformType = this.SuperformType;
		Hits = this.Hits;
	}

	static SkillCastEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
