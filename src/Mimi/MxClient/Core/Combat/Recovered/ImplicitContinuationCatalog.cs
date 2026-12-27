using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat.Recovered;

internal static partial class ImplicitContinuationCatalog
{
	internal enum ActivationCondition
	{
		Hit,
		Always,
		FreezeImmune,
		NegativeTarget,
		MagicAboveTwo,
		Lightning,
		BloodMoon,
		Rose,
		PreviousPower,
		SuperEffectiveHit,
		ResistedPower,
		Unresolved,
		Rate70,
		NegativeImmune,
		AfterTargetAction,
		GodTarget,
		OwnGuard,
		OwnNegativeGuard,
		CharmedTargetReduction,
		NoPriorDamageReduction,
		ExtraPp,
		HealingDrops25,
		PotionHealingReduction,
		FirePowerBoost,
		FirePpPair,
		FireWeakening,
		DemonShieldDefense,
		LowerAfterRecovery,
		LowerCurrentHp,
		DragonHorseOpening,
		PuppetMaskOpening,
		ArmorShieldOpening,
		DawnFlowOpening,
		RhythmExtraPp,
		A101Overdrive,
		ShirleyFogReduction,
		ShirleyFogWeakness,
		KaliArgumentOpening,
		PurpleBarrierExtraPp,
		FearImmuneRefund,
		LionStageLock,
		OwnStageLock
	}

	internal sealed record Window(string Effect, int Turns, ActivationCondition Trigger = ActivationCondition.Hit,
		bool TargetBound = true, bool HealingReceipt = false, bool MissApplies = false, bool EmptyStart = false,
		bool GuardReceipt = false, int MinimumTurns = 0, BroadcastContinuationKind Kind = BroadcastContinuationKind.ImplicitSettlement,
		bool TargetActionReceipt = false, bool IncomingDamageReceipt = false, bool UseGuardDuration = false)
	{
		internal bool CanSettleImplicitly() => Kind == BroadcastContinuationKind.ImplicitSettlement && Effect is
			"damage-reduction-or-immunity" or "resisted-healing-reduction" or "weakness-and-healing" or "damage-cap" or
			"power-damage-boost" or "weakness-and-switch-lock" or "self-weakness" or "potion-healing-reduction" or
			"power-damage-reduction" or "lion-stage-lock" or "self-stage-lock" or "soul-prison" or "lemon-accuracy" or
			"weakness" or "self-recovery";
	}

	private static readonly IReadOnlyDictionary<uint, int> GuardDurations = GuardKnowledgeCatalog.NS4gA5VsMbk
		.GroupBy(definition => definition.Id)
		.ToDictionary(group => group.Key, group => group.Max(definition => definition.PFHgThvmiJA()));

	internal static int GuardDuration(uint skillId) => GuardDurations.GetValueOrDefault(skillId);

	internal static bool IsImplicitOnly(uint skillId) => skillId is 3296 or 3398 or 3448 or 3874;

	internal static bool IsContinuousSkill(uint skillId) => !IsImplicitOnly(skillId) &&
		(ContinuationDefinitionCatalog.ApTgtvAYRix.ContainsKey(skillId) || skillId == 1750);

	internal static bool HasKnownGuardPhase(GuardState guard) => !guard.CountdownUnknown || guard.MinimumTurns > 0;

	internal static bool CountsOpeningPhase(uint skillId) => skillId is not (3268 or 3909) && IsContinuousSkill(skillId);

	internal static int GuardPhase(GuardState guard) => HasKnownGuardPhase(guard)
		? Math.Max(0, guard.ElapsedTurns - (CountsOpeningPhase(guard.SkillId) ? 0 : 1)) : 0;

	internal static bool HasSeparateSettlement(uint skillId) => skillId is
		1400 or 1438 or 2398 or 2437 or 2591 or 2623 or 3198 or 3229 or 3791 or 3909 or 3911;

	internal static BroadcastContinuationKind ClassifyCast(SkillCastEvent cast)
	{
		if (cast.ContinuationKind != BroadcastContinuationKind.Unspecified) return cast.ContinuationKind;
		if (IsImplicitOnly(cast.SkillId) || cast.SkillId is 1750 or 3309) return BroadcastContinuationKind.ImplicitSettlement;
		if (cast.SkillId == 2331) return BroadcastContinuationKind.Unspecified;
		if (IsContinuousSkill(cast.SkillId)) return BroadcastContinuationKind.ContinuousSkill;
		if ((SkillEffectClassificationTable.GetFlags(cast.SkillId) & SkillEffectFlags.ImplicitSettlementMask) != 0)
			return BroadcastContinuationKind.ImplicitSettlement;
		return cast.ImplicitPhase.HasValue ? BroadcastContinuationKind.ContinuousSkill : BroadcastContinuationKind.Unspecified;
	}

	internal static bool IsEmptyFollowUp(SkillCastEvent cast) =>
		cast is { SkillType: 5, HasAffects: false, IsMiss: false, ImplicitPhase: null or <= 0 } && cast.SkillId is
			300 or 464 or 1569 or 1636 or 1771 or 2105 or 2857 or 2997 or 3069 or 3070 or 3482 or 3498 or 3666 or
			3675 or 3677 or 3746 or 3915 or 3940;

	// weakness 效果窗口的默认持续回合数；未登记的技能返回 0。
	internal static int GetWeaknessDuration(uint skillId)
	{
		return skillId switch
		{
			1148u => 2, // 牺牲
			1247u => 3, // 压迫
			1252u => 2, // 干扰
			1388u => 3, // 摄魂之拥
			1400u => 3, // 忏悔
			1405u => 3, // 篡改数据
			1409u => 3, // 神罚
			1415u => 4, // 灵缚
			1426u => 3, // 瞬间萌化
			1437u => 2, // Vs23天花
			1438u => 3, // 虚弱无力
			1453u => 2, // 捧杀
			1455u => 3, // 寒冰裁决
			1490u => 1, // 青木脉轮
			1513u => 4, // 一骑讨
			1640u => 1, // 因与果
			1646u => 3, // 灵魂爆裂
			1674u => 3, // 新月乱舞
			1725u => 3, // 爆裂碎击
			1744u => 3, // 繁星之轮
			1762u => 1, // 幻魅之瞳
			1791u => 3, // 君临天下
			1933u => 3, // 电能效应
			2008u => 3, // 安魂终曲
			2302u => 3, // 以退为进
			2600u => 3, // 银心
			2625u => 3, // 翳月沉雾
			2675u => 1, // 折锐摧矜
			2903u => 2, // 虚构天机
			2963u => 2, // 奔逸绝尘
			3308u => 3, // 敲锣放炮
			3437u => 3, // 迷滞毒尾
			3457u => 3, // 怪力乱神
			3484u => 1, // 萌态可掬
			3723u => 3, // 无光突袭
			3886u => 3, // 寒芒星点
			_ => 0,
		};
	}
}
