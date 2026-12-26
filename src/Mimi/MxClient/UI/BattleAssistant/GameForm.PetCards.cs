using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Data;
using MxClient.Core.Diagnostics;
using MxClient.Core.Pet;
using MxClient.Core.Pet.Recovered;
using MxClient.Core.Resources;
using MxClient.Core.Sniff;
using MxClient.Startup;
using MxClient.UI.Recovered;
using MxClient.UI.Rendering;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private sealed partial class BattlePetCardBuilder(GameForm owner, BattleSnapshot snapshot, CombatCatalog? catalog)
	{
		private readonly BattleState state = snapshot.State;

		internal BattlePetCardViewModel[] BuildCards(List<SpiritState> team, bool mine, bool activeOnly)
		{
			int activeIndex = mine ? state.MyActiveIndex : state.RivalActiveIndex;
			int conversionSlot = ApplicationStartup.GetConfig().MarkMedea ? MedeaMechanics.PickConversionCorpse(state, catalog, mine) : -1;
			var cards = new List<BattlePetCardViewModel>(Math.Min(6, team.Count));
			for (int slot = 0; slot < Math.Min(6, team.Count); slot++)
			{
				if (!activeOnly || team[slot].Index == activeIndex)
					cards.Add(BuildCard(team, slot, conversionSlot, activeIndex, mine, activeOnly));
			}
			if (!activeOnly && ApplicationStartup.GetConfig().MarkNaiWei && cards.Count > 0)
				MarkHealingTargets(team, cards, activeIndex);
			return cards.ToArray();
		}

		private static void MarkHealingTargets(List<SpiritState> team, List<BattlePetCardViewModel> cards, int activeIndex)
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

		private BattlePetCardViewModel BuildCard(List<SpiritState> team, int slot, int conversionSlot, int activeIndex, bool mine, bool activeOnly)
		{
			var pet = team[slot];
			var config = ApplicationStartup.GetConfig();
			var species = catalog?.Spirit(pet.Id);
			string name = species?.Name ?? pet.Id.ToString();
			string sex = pet.Sex switch { 1 => "♂  ", 2 => "♀  ", _ => "" };
			string affiliation = GetAffiliationName(pet.Affiliation);
			bool hasTalent = TalentPolicy.Ch5HOYAwHnn(pet.TalentId);
			if (hasTalent)
			{
				PetTalentCache.H5CyYKK2U2A(pet.Id, pet.TalentId);
			}
			var talentCandidates = TalentPolicy.ResolveCandidates(pet.TalentId, (pet.TalentId == 0) ? PetTalentCache.zb7yYG2I6WR(pet.Id) : null);
			bool knownNoTalent = TalentCatalog.KnownNone(pet.Id) && talentCandidates.Length == 0;
			var disclosure = BloodlineDisclosurePolicy.BS2HILN0lNG(mine, pet.TalentId, pet.TalentLevel, knownNoTalent);
			ushort displayTalent = BloodlineDisclosurePolicy.tAXHI8S4i4v(disclosure, pet.TalentId, talentCandidates);
			if (owner._loggedPetAffiliations.Add((pet.Id, mine)))
			{
				qtOILAAUid($"blood id=0x{pet.Id:X} aff={pet.Affiliation} name='{affiliation}' talent={pet.TalentId} mine={mine} idx={pet.Index}");
			}
			bool showGuard = config.MarkGuardReadouts ?? config.MarkGuard;
			var card = new BattlePetCardViewModel
			{
				IsConversionTarget = (slot == conversionSlot),
				TeamIndex = pet.Index,
				PetName = name,
				GuardTurns = ((!pet.Died && showGuard) ? pet.Guard.Turns : 0),
				GuardSummary = (showGuard ? ControlGuard.ActiveSummary(pet) : ""),
				DisplayName = sex + ((affiliation.Length > 0) ? ("[" + affiliation + "] ") : "") + name,
				HealthText = pet.Hp + "/" + pet.MaxHp,
				IsDefeated = pet.Died,
				HealthPercent = pet.DisplayPercent,
				KnownTalentId = (ushort)(hasTalent ? pet.TalentId : 0),
				TalentCandidates = talentCandidates,
				SpeciesId = pet.Id,
				KnownNoTalent = knownNoTalent,
				TalentDisclosure = disclosure,
				ShowTalentPlaceholder = BloodlineDisclosurePolicy.bLrHIOHg69R(disclosure),
				BaseIconKey = (activeOnly ? null : PetIconCache.Shared.RequestBaseIcon((int)pet.Id, species?.IconSrc, owner.r2xaEwDaOt)),
				SkinIconKey = (activeOnly ? null : PetIconCache.Shared.RequestSkinIcon(pet.Id, pet.SkinNumber, owner.r2xaEwDaOt)),
				IsHighlighted = (!pet.Died && (pet.Index == activeIndex || (state.HighlightUin != 0 && pet.Index == state.HighlightIndex && (mine ? state.MyUin : state.RivalUin) == state.HighlightUin)))
			};
			for (int equipSlot = 0; equipSlot < 3 && equipSlot < pet.Equips.Count; equipSlot++)
			{
				var equipInfo = pet.Equips[equipSlot];
				card.EquipmentIcons[equipSlot] = EquipmentIconCache.VGOYscHjhT(equipInfo.ServerId, equipSlot, owner.rjDaKCheOG);
				card.EquipmentTips[equipSlot] = EquipText.Describe(equipInfo);
			}
			var readout = snapshot.ReadoutOf(mine, pet.Index);
			bool showPandora = PandoraMechanics.rrNHH7Kgl8D(pet, mine);
			AddSpeciesMarks(card, pet, team, config, readout, activeIndex, mine, disclosure, talentCandidates, showPandora);
			ApplyTalentIcon(card, pet, displayTalent);
			AddFireAndMedeaMarks(card, pet, config, displayTalent);
			if (talentCandidates.Length == 0 && owner._loggedMissingTalents.Add(pet.Id))
				qtOILAAUid($"talent-missing id=0x{pet.Id:X} blood={pet.Affiliation} mine={mine} idx={pet.Index}");
			AddStatusMarks(card, pet, config);
			FillSkills(card, pet, config, mine);
			if (pet.Died && config.MarkMedea)
				card.CorpseDrainLabel = MedeaMechanics.CorpseDrainPercent(pet, catalog) is int percent ? $"{percent}%" : "—";
			AddObservedMarks(card, pet, team, config, showPandora);
			FinalizeCardSummary(card, pet, config, readout.Bud);
			return card;
		}

		private void ApplyTalentIcon(BattlePetCardViewModel card, SpiritState pet, ushort displayTalent)
		{
			card.HasReceivedHealing = pet.Healed > 0;
			if (displayTalent == 0) return;
			card.TalentIcon = PetTalentCache.nfEyYoQn068(displayTalent, owner.rjDaKCheOG);
			if (card.TalentIcon == null)
				card.TalentFallbackText = TalentPolicy.FallbackChar(Codex.TalentDesc(displayTalent)?.Name);
		}

		private void FillSkills(BattlePetCardViewModel card, SpiritState pet, AppConfig config, bool mine)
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
					var opponent = CombatModel.Find(mine ? state.RivalSpirits : state.MySpirits, mine ? state.RivalActiveIndex : state.MyActiveIndex);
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

		private static void FinalizeCardSummary(BattlePetCardViewModel card, SpiritState pet, AppConfig config, BudState bud)
		{
			bool Enabled(BattleBadgeViewModel badge) => BattleDisplayOptionCatalog.IsBadgeEnabled(config, badge.Key, badge.HoverOnly);
			card.Badges = card.Badges.Where(Enabled).OrderBy(badge => badge.Priority).ToList();
			if (card.BloodlineBadge is { } bloodline && !Enabled(bloodline)) card.BloodlineBadge = null;
			if (card.MedeaBadge is { } medea && !Enabled(medea)) card.MedeaBadge = null;

			var summaryBadges = card.EnumerateBadges().OrderBy(badge => badge.Priority)
				.Where(badge => BattleMarkTextNormalizer.IsSummaryKey(badge.Key) || badge.Key == "healing_block").ToArray();
			string self = BattleMarkTextNormalizer.FormatMarkText(null, card.SelfMarkDetails);
			static string Label(BattleBadgeViewModel badge) => badge.Tip.Length > 0 ? badge.Tip : badge.Text;
			card.MarkSummary = BattleMarkTextNormalizer.JoinSummaryLines(summaryBadges.Select(badge =>
				BattleMarkTextNormalizer.FormatMarkText(badge.Key, Label(badge), badge.Count, badge.Summary)).Append(self));
			card.TalentTooltip = BuildTalentTooltip(card);
			card.SummaryEntries = summaryBadges.Select(badge => (
				BattleSummaryCatalog.GetSummaryCategory(badge.Key, badge.HoverOnly, pet.Id, badge.Origin),
				BattleSummaryCatalog.FormatSummaryText(badge.Key, Label(badge), badge.Count, badge.Summary)))
				.Prepend(("guard", card.GuardSummary)).Append(("self", self)).ToList();
			if (bud.Harvests > 0 && BattleDisplayOptionCatalog.IsMarkEnabled(config, "bud_self"))
				card.SummaryEntries.Add(("self", $"花蕾{bud.Harvests}朵"));
		}
	}
}
