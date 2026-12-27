using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public static partial class ControlGuard
{
	public static bool ReplacesGuard(uint skillId, uint previousSkillId) => (skillId, previousSkillId) switch
	{
		(1838, 1839) or (1839, 1838) => true,
		(2227, 2228) or (2228, 2227) => true,
		(2393, 2394) or (2394, 2393) => true,
		(3069, 3070) or (3070, 3069) => true,
		(3240, 3241) or (3241, 3240) => true,
		(3942, 3943) or (3943, 3942) => true,
		(2861, 2859) or (3189, 3188) => true,
		_ => false
	};

	public static bool PersistsOnBench(uint skillId) => skillId is 1604 or 3383;

	public static bool KeepsGuardOnLeave(uint skillId) => skillId == 2622 || PersistsOnBench(skillId);

	public static bool PausesWhenInterrupted(uint skillId) => skillId is
		1541 or 1604 or 1605 or 2682 or 2710 or 2891 or 3037 or 3044 or 3146 or 3180 or 3183 or 3240 or
		3267 or 3383 or 3402 or 3489 or 3490 or 3495 or 3497 or 3598 or 3615 or 3673 or 3694 or 3768 or
		3790 or 3807 or 3810 or 3811 or 3910;

	public static bool PausesAfterMiss(uint skillId) => skillId == 3240;

	public static int KnownVariableTurns(uint skillId, SpiritState? caster) => skillId == 2393 && caster?.IsOpeningEntry == true ? 2 : 0;

	public static string DurationLabel(GuardState? guard) => guard switch
	{
		{ Permanent: true } => "永久",
		{ CountdownUnknown: true } => "未定",
		{ Turns: > 0 } => guard.Turns.ToString(),
		_ => "无"
	};

	public static string ScopeLabel(string scope)
	{
		return scope switch
		{
			"ControlExceptBindAndDebuff" => "睡眠、冰冻、恐惧、麻醉、迷惑、混乱与负面强化",
			"PureShield" => "冰冻、睡眠、烧伤、中毒、寄生",
			"NonControl" => "烧伤、诅咒、寄生、中毒、剧毒",
			"ControlOnly" => "睡眠、冰冻、恐惧、麻醉、迷惑、混乱、束缚",
			"AllExceptBurn" => "除烧伤外的异常状态",
			"AllExceptPoisonParasite" => "除中毒、剧毒、寄生外的异常状态",
			"ControlAndCurse" => "七种控制异常与诅咒",
			"SleepFreezeFear" => "睡眠、冰冻、恐惧",
			"SleepFreezeFearBindAndDebuff" => "睡眠、冰冻、恐惧、束缚与负面强化",
			"AllExceptCurse" => "除诅咒外的异常状态",
			"ControlExceptBind" => "睡眠、冰冻、恐惧、麻醉、迷惑、混乱",
			"ConfusionAndCurse" => "混乱、诅咒",
			"ControlExceptConfusion" => "睡眠、冰冻、恐惧、麻醉、迷惑、束缚",
			_ => "所有异常状态",
		};
	}

	public static string ShortScopeLabel(string scope) => scope switch
	{
		"ControlExceptBindAndDebuff" => "六控及负面免疫",
		"PureShield" => "冰冻睡眠及三种掉血异常免疫",
		"NonControl" => "部分免疫",
		"ControlOnly" => "控制免疫",
		"AllExceptBurn" => "异常免疫（烧伤除外）",
		"AllExceptPoisonParasite" => "异常免疫（毒与寄生除外）",
		"ControlAndCurse" => "控制及诅咒免疫",
		"SleepFreezeFear" => "睡眠、冰冻、恐惧免疫",
		"SleepFreezeFearBindAndDebuff" => "四控及负面免疫",
		"AllExceptCurse" => "异常免疫（诅咒除外）",
		"ControlExceptBind" => "控制免疫（束缚除外）",
		"ConfusionAndCurse" => "混乱诅咒免疫",
		"ControlExceptConfusion" => "控制免疫（混乱除外）",
		_ => "防控"
	};

	public static string ActiveSummary(SpiritState pet)
	{
		if (pet.Died) return "";
		bool partialImmunity = pet.FieldStatusKnown && pet.ImmuneStatus is not (0 or 8191) && (pet.ImmuneStatus & 0x8000) == 0;
		var active = pet.Guards.Where(guard => guard.Active && !(partialImmunity && guard.SkillId == 1097 && guard.Scope == "AllAbnormal")).ToArray();
		var full = active.Where(guard => guard.Scope == "AllAbnormal").ToArray();
		if (full.All(guard => !guard.Permanent && guard.CountdownUnknown && pet.GuardReceipts.Any(receipt =>
			receipt.Skill == guard.SkillId && receipt.Exact)))
		{
			string? summary = SummaryGuardTracker.Describe(pet);
			if (summary != null) return summary;
		}
		var displayed = full.Length == 0 ? active : full;
		var labels = displayed.GroupBy(guard => guard.Scope)
			.OrderBy(group => group.Key == "NonControl").ThenBy(group => group.Key)
			.Where(group => !group.Any(guard => guard.Permanent))
			.Select(group => ShortScopeLabel(group.Key) + GroupDuration(group));
		if (pet.Id == 2806 && displayed.Any(guard => guard.SkillId == 2429 && (guard.Turns > 0 || (guard.CountdownUnknown && guard.MinimumTurns > 0))))
			labels = labels.Append("轮回");
		return string.Join("·", labels);
	}

	private static string GroupDuration(IEnumerable<GuardState> effects)
	{
		int minimum = 0;
		int maximum = 0;
		foreach (var effect in effects)
		{
			if (effect.CountdownUnknown && effect.MaximumTurns <= 0) return "";
			minimum = System.Math.Max(minimum, effect.CountdownUnknown ? effect.MinimumTurns : effect.Turns);
			maximum = System.Math.Max(maximum, effect.CountdownUnknown ? effect.MaximumTurns : effect.Turns);
		}
		return minimum == maximum ? $"{minimum}回合" : "";
	}

	public static bool ExpiringSoon(int turnsLeft, bool actedFirst)
	{
		return turnsLeft == 1 && actedFirst;
	}

	public static string ExpiringText(bool mine)
	{
		return "⚠ " + (mine ? "我方" : "对方") + "防控即将消失（剩 1 回合，先手出手后消失）";
	}

	public static string Describe(int myTurns, int rivalTurns)
	{
		if (rivalTurns <= 0)
		{
			return $"防控：对方无（可控）· 我方 {myTurns}";
		}
		return $"防控：对方 {rivalTurns} 回合（免疫中）· 我方 {myTurns}";
	}
}
