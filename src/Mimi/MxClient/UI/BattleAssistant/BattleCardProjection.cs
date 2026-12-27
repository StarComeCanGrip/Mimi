using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.UI.Recovered;

namespace MxClient.UI;

internal static class BattleCardProjection
{
	internal static void MarkHealingTargets(List<SpiritState> team, List<BattlePetCardViewModel> cards, int activeIndex)
	{
		int activeSlot = team.FindIndex(pet => pet.Index == activeIndex);
		var active = activeSlot >= 0 ? team[activeSlot] : null;
		var plans = new List<(int, HealPlan)>();
		for (int slot = 0; slot < cards.Count; slot++)
		{
			var pet = team[slot];
			if (pet.Died) continue;
			HealPlan? best = null;
			for (int skillSlot = 0; skillSlot < pet.SkillIds.Length; skillSlot++)
			{
				ushort skill = pet.SkillIds[skillSlot];
				if (skill == 0) continue;
				int targetSlot = -1;
				if (skill == 3748 && BloodRules.HasAwakenedTalent(pet, 114))
				{
					int targetIndex = pet.Index != activeIndex && active is { Id: > 0, Hp: > 0 } ? active.Index : pet.snwgizw4o2L();
					if (targetIndex > 0) targetSlot = team.FindIndex(candidate => candidate.Index == targetIndex);
				}
				int pp = (int?)pet.KnownPpAt(skillSlot) ?? -1;
				var plan = HealPolicy.PpPlanFor(skill, pp, pet.Index == activeIndex && pet.ExtraPp, targetSlot);
				if (plan.Scope == HealScope.Ally && (best == null || (!best.Value.Specific && plan.Specific)))
					best = plan;
			}
			if (best.HasValue) plans.Add((slot, best.Value));
		}
		if (plans.Count == 0) return;
		var candidates = team.Take(cards.Count).Select((pet, slot) =>
			new HealCandidate(slot, pet.HpPercent, pet.MaxHp, !pet.Died && pet.Hp > 0, pet.Hp)).ToList();
		var (first, second) = HealPolicy.PickPpTargets(candidates, plans, activeSlot);
		if (first >= 0) cards[first].IsHealingTarget = true;
		if (second >= 0) cards[second].IsHealingTarget = true;
	}

	internal static void FillSkills(BattlePetCardViewModel card, SpiritState pet, AppConfig config, SpiritState? opponent, CombatCatalog? catalog)
	{
		for (int slot = 0; slot < card.SkillNames.Length; slot++)
		{
			ushort id = pet.SkillIds[slot];
			if (id == 0)
			{
				card.SkillNames[slot] = card.SkillPpLabels[slot] = "";
				continue;
			}
			var skill = catalog?.Skill(id);
			card.SkillNames[slot] = skill?.Name ?? "";
			if (BattleDisplayOptionCatalog.IsMarkEnabled(config, "skill_blind"))
				(card.BlindUses[slot], card.BlindRounds[slot]) = SkillBlindDisplay.UjdHjwXlGHG(id, SkillBlindStore.Remaining(pet, id), SkillBlindStore.RemainingRounds(pet, id));
			int power = skill?.PowerValue ?? 0;
			card.SkillPower[slot] = power;
			card.IsDamagingSkill[slot] = power > 0;
			card.IsControlSkill[slot] = SkillTraits.IsHardControl(id, skill?.Description);
			string tip = "";
			if (skill != null)
			{
				var powerLine = SkillTraits.PowerLine(id, power, pet, opponent, skillId =>
					catalog?.Skill(skillId) is { } known ? (known.Name, known.PowerValue) : null);
				tip = SkillTraits.Tip(skill.Name, skill.PpMax, skill.Speed, powerLine.Text, SkillTraits.KindText(skill.Property, skill.DamageType), skill.Description, card.IsControlSkill[slot]);
				if (RuleBook.Is(pet, PassiveKind.FrostSword))
				{
					string? frostSwordTip = id switch
					{
						4002 => "霜刺血脉：登场首次使用变化技能时获得剑意；主动使用变化技能后，若持有剑意则召唤曙光天气4回合。",
						4003 => "霜刺血脉：对场上对手及带剑气的敌方造成固伤，并回复等量精力；可转移阵亡队友的剑气。",
						4004 => "霜刺血脉：首回合额外单删本回合3PP；对手先手值≥12时延长1回合、召唤曙光天气并回复全技能1PP。",
						4005 => "霜刺血脉：登场首次使用威力技能时赋予对手剑气；主动威力技能后，若对手有剑气则提高威力并强化物攻。",
						_ => null
					};
					if (frostSwordTip != null) tip += "\n" + frostSwordTip;
				}
				if (config.MarkShiYuan && pet.PowerBonus > 0 && power > 0)
					tip += $"\n噬元械龙加成：威力 {power} → {power + pet.PowerBonus}（推断）";
				if (config.MarkEquation && skill.Name == "能源倾泻" && pet.EquationNote.Length > 0)
					tip += "\n" + pet.EquationNote;
				if (skill.DamageType is 1 or 2 && BattleDisplayOptionCatalog.IsMarkEnabled(config, "panlong") &&
					pet.TalentDisplayMarks.GetValueOrDefault("panlong/resource")?.Panlong is { } panlong && panlong.NextPowerMin == panlong.NextPowerMax)
					tip += $"\n力释惊天·下次主动威力：{power + panlong.NextPowerMin}（本招结束才增加攻击层）";
			}
			string blind = SkillBlindDisplay.Tip(card.BlindUses[slot], card.BlindRounds[slot]);
			if (!string.IsNullOrEmpty(blind)) tip += (tip.Length > 0 ? "\n" : "") + blind;
			card.SkillTips[slot] = tip;
			string pp = pet.DisplayPpAt(slot)?.ToString() ?? "—";
			card.SkillPpLabels[slot] = skill?.PpMax > 0 ? $"{pp}/{skill.PpMax}" : pp;
		}
	}

	internal static void FinalizeCardSummary(BattlePetCardViewModel card, SpiritState pet, AppConfig config, BudState bud)
	{
		bool Enabled(BattleBadgeViewModel badge) => BattleDisplayOptionCatalog.IsBadgeEnabled(config, badge.Key, badge.HoverOnly);
		int Priority(BattleBadgeViewModel badge) => BattleMarkCatalog.GetDisplayPriority(badge.Key, badge.HoverOnly, badge.ActualStatus, config);
		card.Badges = card.Badges.Where(Enabled).OrderBy(Priority).ToList();
		if (card.BloodlineBadge is { } bloodline && !Enabled(bloodline)) card.BloodlineBadge = null;
		if (card.MedeaBadge is { } medea && !Enabled(medea)) card.MedeaBadge = null;

		var summaryBadges = card.EnumerateBadges().OrderBy(Priority)
			.Where(badge => BattleMarkTextNormalizer.IsSummaryKey(badge.Key) || badge.Key == "healing_block").ToArray();
		string self = BattleMarkTextNormalizer.FormatMarkText(null, card.SelfMarkDetails);
		static string Label(BattleBadgeViewModel badge) => badge.Tip.Length > 0 ? badge.Tip : badge.Text;
		card.MarkSummary = BattleMarkTextNormalizer.JoinSummaryLines(summaryBadges.Select(badge =>
			BattleMarkTextNormalizer.FormatMarkText(badge.Key, Label(badge), badge.Count, badge.Summary)).Append(self));
		card.SummaryEntries = summaryBadges.Select(badge => (
			BattleSummaryCatalog.GetSummaryCategory(badge.Key, badge.HoverOnly, pet.Id, badge.Origin),
			BattleSummaryCatalog.FormatSummaryText(badge.Key, Label(badge), badge.Count, badge.Summary)))
			.Prepend(("guard", card.GuardSummary)).Append(("self", self)).ToList();
		if (bud.Harvests > 0 && BattleDisplayOptionCatalog.IsMarkEnabled(config, "bud_self"))
			card.SummaryEntries.Add(("self", $"花蕾{bud.Harvests}朵"));
	}
}
