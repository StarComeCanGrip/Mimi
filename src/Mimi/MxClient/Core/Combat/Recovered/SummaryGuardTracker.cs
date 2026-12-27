using System;
using System.Linq;

namespace MxClient.Core.Combat.Recovered;

internal static class SummaryGuardTracker
{
	internal readonly record struct OpeningField(int Weather, int MyIndex, ushort? MyImmunity, int RivalIndex, ushort? RivalImmunity);
	private readonly record struct ActionEvidence(int Weather, bool Healed, bool Acknowledged, bool Tracked, bool Gained, bool PriorThought, bool SpeedBoost);

	private static bool IsFullImmunity(ushort mask) => mask == 8191 || (mask & 0x8000) != 0;

	internal static OpeningField CaptureOpening(BattleState state, uint round)
	{
		ushort? KnownMask(SpiritState? spirit) => state.Round < round && spirit is { FieldStatusKnown: true } ? spirit.ImmuneStatus : null;
		return new OpeningField(state.WeatherEndRound > round ? state.WeatherId : 0,
			state.MyActiveIndex, KnownMask(state.ActiveOf(true)), state.RivalActiveIndex, KnownMask(state.ActiveOf(false)));
	}

	internal static string? Describe(SpiritState spirit)
	{
		if (spirit.Died || !spirit.FieldStatusKnown || !IsFullImmunity(spirit.ImmuneStatus) || spirit.GuardReceipts.Length == 0) return null;
		if (spirit.GuardReceipts.Any(receipt => !receipt.Exact)) return "防控";
		return $"防控{spirit.GuardReceipts.Max(receipt => receipt.EndsAt) - spirit.GuardReceiptRound}回合";
	}

	internal static void Observe(FightResult result, CombatModel model, CombatRules rules, BattleBroadcast broadcast, OpeningField opening)
	{
		if (result.Round == 0) return;
		var mine = model.State.ActiveOf(true);
		var rival = model.State.ActiveOf(false);
		bool myThought = HasPriorThought(mine, result.Round);
		bool rivalThought = HasPriorThought(rival, result.Round);
		Advance(mine, model.MyUin, result, rules);
		Advance(rival, model.RivalUin, result, rules);

		int order = 0;
		int weather = opening.Weather;
		ushort? myImmunity = opening.MyIndex == mine?.Index ? opening.MyImmunity : null;
		ushort? rivalImmunity = opening.RivalIndex == rival?.Index ? opening.RivalImmunity : null;
		foreach (var block in result.Blocks)
		{
			if (block.Value is not AttackResInfo action) continue;
			order++;
			bool myAction = action.OffenseId == model.MyUin;
			if (!myAction && action.OffenseId != model.RivalUin) continue;
			var caster = myAction ? mine : rival;
			var defender = myAction ? rival : mine;
			ushort? before = myAction ? myImmunity : rivalImmunity;
			int previousWeather = weather;
			if (action.Weather != 0) weather = action.Weather;
			if (defender?.Index == action.DefenseIndex)
			{
				if (myAction) rivalImmunity = action.OtherImbuff;
				else myImmunity = action.OtherImbuff;
			}
			if (caster == null || caster.Index != action.OffenseIndex) continue;
			if (action.SkillType == 2 && action.SkillId is >= 1 and <= 6 && action.SkillId != caster.Index)
				caster.GuardReceipts = Array.Empty<SummaryGuardReceipt>();
			if (myAction) myImmunity = action.MyImbuff;
			else rivalImmunity = action.MyImbuff;

			if (action.SkillType != 1 || caster.Died || !IsFullImmunity(action.MyImbuff) || !IsFullImmunity(caster.ImmuneStatus) ||
				result.wi2gqyHa9Yj?.B8VgUVEvgv7(order) == true) continue;
			bool healed = action.AttackAffects.Any(effect => IsSelf(effect, action) && effect.HpVar is { HitTimes: > 0, HpV: > 0 });
			bool acknowledged = myAction && model.GetActionRequestTracker().HasMatchingAck(result.Round, action.OffenseIndex, action.SkillId);
			bool tracked = rules.Continuations.KX8gwRO20Jt(action, order);
			bool gained = before.HasValue && !IsFullImmunity(before.Value);
			bool priorThought = action.SkillId == 3915 && (myAction ? myThought : rivalThought);
			bool speedBoost = action.SkillId == 3962 && !action.IsMiss && healed && action.AttackAffects.Any(effect =>
				IsSelf(effect, action) && effect.ProVars.Ve > 0);
			var evidence = new ActionEvidence(previousWeather, healed, acknowledged, tracked, gained, priorThought, speedBoost);
			int turns = ResolveDuration(action, rules, broadcast, result.Round, order, evidence);
			if (turns > 0) Record(caster, new(action.SkillId, result.Round + (uint)turns, true));
			else if (speedBoost) Record(caster, new(action.SkillId, result.Round + 6, false));
			else if (action is { SkillId: 2622, SuperformType: 1 or 3, MyImdebuff: > 0 } && caster.Id == 2930 && gained && healed)
				Record(caster, new(action.SkillId, result.Round + 3, false));
			else if (action.SkillId == 3915 && healed && (gained || priorThought) && !rules.Computation.Q9ogRESXq8X(action.OffenseId, action.OffenseIndex))
				Record(caster, new(action.SkillId, result.Round + (gained ? 2u : 1u), false));
		}
	}

	private static bool IsSelf(AttackAffect effect, AttackResInfo action) => effect.Id == action.OffenseId && effect.Index == action.OffenseIndex;

	private static int ResolveDuration(AttackResInfo action, CombatRules rules, BattleBroadcast broadcast, uint round, int order, ActionEvidence evidence)
	{
		var (weather, healed, acknowledged, tracked, gained, priorThought, speedBoost) = evidence;
		bool normalWeather = weather is > 0 and not (21 or 100);
		bool activated = tracked || acknowledged || gained;
		var effects = action.AttackAffects;
		return action.SkillId switch
		{
			2024 when normalWeather && !action.IsMiss && effects.Any(effect => effect.Id == action.DefenseId && effect.IsPp) => 2,
			2041 when activated && healed => 3,
			2103 when (activated || (action.Weather == 22 && action.SkillBgFlag == 6)) &&
				(healed || effects.Any(effect => IsSelf(effect, action) && effect.BuffVars.Any(buff => buff.BuffType == 2 && buff.Id is >= 1 and <= 13))) => 5,
			2228 when healed && (acknowledged || rules.GuardFormula.IsConfirmedPrimaryAttempt(action.OffenseId, action.OffenseIndex, action.SkillId) || gained) => 6,
			2432 when gained && weather is > 0 and not (17 or 100) && action.Weather == 0 && !action.IsMiss => 1,
			2479 when normalWeather && action.Weather == 100 && effects.Any(effect => IsSelf(effect, action) && effect.ProVars.Ma > 0) => 3,
			2797 when acknowledged || tracked => rules.GuardFormula.NUlgsZZl9ct(action),
			3044 when healed && (acknowledged || broadcast.yjwgDpqxGkb(round, order, action) || (action.Weather == 19 && action.SkillBgFlag == 6)) => 6,
			3746 when healed && effects.Any(effect => effect.Id == action.OffenseId && effect.HasAllHp) =>
				!action.IsMiss && gained ? 3 : rules.GuardFormula.NUlgsZZl9ct(action),
			3915 when priorThought && !action.IsMiss && effects.Any(effect => IsSelf(effect, action) && effect.ProVars.Pa == 1) &&
				effects.Any(effect => IsSelf(effect, action) && effect.ProVars.Ma == 1) && effects.Any(effect => IsSelf(effect, action) && effect.IsPp) => 2,
			3962 when action.Weather == 1 && action.SkillBgFlag is 6 or 8 && healed => action.SkillBgFlag,
			3962 when speedBoost => rules.GuardFormula.NUlgsZZl9ct(action),
			_ => 0
		};
	}

	private static bool HasPriorThought(SpiritState? spirit, uint round) => spirit != null && spirit.GuardReceiptRound + 1 == round &&
		spirit.GuardReceipts.Any(receipt => receipt.Skill == 3915 && !receipt.FromThoughtModel && receipt.EndsAt >= round);

	private static void Advance(SpiritState? spirit, uint owner, FightResult result, CombatRules rules)
	{
		uint round = result.Round;
		if (spirit == null || spirit.GuardReceiptRound > round) return;
		bool immune = !spirit.Died && IsFullImmunity(spirit.ImmuneStatus);
		if (!immune || !spirit.FieldStatusKnown || round - spirit.GuardReceiptRound > 1 || result.wi2gqyHa9Yj?.ghFgUQqgkFF() == true)
			spirit.GuardReceipts = Array.Empty<SummaryGuardReceipt>();
		else if (spirit.GuardReceipts.Any(receipt => receipt.EndsAt <= round))
			spirit.GuardReceipts = spirit.GuardReceipts.Where(receipt => receipt.EndsAt > round).ToArray();
		spirit.GuardReceiptRound = round;
		if (immune && rules.Computation.Q9ogRESXq8X(owner, (byte)spirit.Index))
		{
			int? turns = rules.Computation.yc5gR0U1Obw(owner, (byte)spirit.Index);
			Record(spirit, new(3915, round + (uint)(turns ?? 1), turns.HasValue, FromThoughtModel: true));
		}
		else if (spirit.GuardReceipts.Any(receipt => receipt.FromThoughtModel))
			spirit.GuardReceipts = spirit.GuardReceipts.Where(receipt => !receipt.FromThoughtModel).ToArray();
	}

	private static void Record(SpiritState spirit, SummaryGuardReceipt receipt)
	{
		if (spirit.GuardReceipts.Contains(receipt)) return;
		spirit.GuardReceipts = spirit.GuardReceipts.Where(previous => previous.Skill != receipt.Skill).Append(receipt).ToArray();
	}
}
