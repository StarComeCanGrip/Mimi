using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Data;
using MxClient.UI.Recovered;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private sealed partial class BattlePetCardBuilder
	{
		private void AddSpeciesMarks(BattlePetCardViewModel card, SpiritState pet, List<SpiritState> team, AppConfig config,
			SpiritReadout readout, int activeIndex, bool mine, SharedNumericEnum disclosure, ushort[] talentCandidates, bool showPandora)
		{
			bool CanShowTalent(ushort talent) => BloodlineDisclosurePolicy.WGeHIDUBy3d(disclosure, pet.TalentId, talentCandidates, talent);
			if (!card.IsDefeated)
			{
				var mode = OrpheusMechanics.DescribeMode(pet);
				if (mode != null && mode.Count != "?")
				{
					card.Badges.Add(BattleBadgeViewModel.Mark(mode.Key, mode.Tip, mode.Count));
				}
				OrpheusMechanics.Readout meter = OrpheusMechanics.Describe(pet);
				if (meter != null)
				{
					card.Badges.Add(BattleBadgeViewModel.Mark(meter.Key, meter.Tip, meter.Count, meter.NearLimit ? MarkWarningColor : null, null, hoverOnly: false, meter.Summary));
				}
			}
			if ((pet.BloodKey == "shiyuan" && config.MarkShiYuan && CanShowTalent(24)) || (pet.BloodKey == "chongneng" && config.MarkChongNeng && CanShowTalent(31)) || (pet.BloodKey == "qingfu" && CanShowTalent(121)))
			{
				string bloodKey = pet.BloodKey;
				string? count = ((pet.BloodCount > 0 || (pet.BloodKey == "shiyuan" && pet.BloodCount == 0)) ? pet.BloodCount.ToString() : null);
				card.Badges.Add(BattleBadgeViewModel.Mark(summary: pet.BloodSummary, key: bloodKey, label: pet.BloodTip, count: count, countColor: null, tip: null, hoverOnly: true));
			}
			if (pet.QingFu > 0)
			{
				string label = $"青蚨 {pet.QingFu}/4" + ((pet.QingFu >= 4) ? "（对方玄龟下次威力技能会回收）" : "") + "（推断）";
				card.Badges.Add(BattleBadgeViewModel.Mark("qingfu", label, pet.QingFu.ToString(), (pet.QingFu >= 4) ? MarkWarningColor : null));
			}
			if (config.MarkEquation && pet.BloodKey == "equation" && CanShowTalent(59))
			{
				string summary = EquationMarkSummary.Build(pet, catalog?.Skill(3148u)?.PowerValue ?? 120);
				card.Badges.Add(BattleBadgeViewModel.Mark("equation", pet.BloodTip, pet.BloodCount.ToString(), summary: summary));
			}
			var bud = readout.Bud;
			if (BattleDisplayOptionCatalog.IsMarkEnabled(config, "bud"))
			{
				if (!bud.Harvested)
				{
					if (bud.Nourish > 0)
					{
						card.Badges.Add(BattleBadgeViewModel.Mark(bud.Nourish switch
						{
							2 => "bud_2", 
							1 => "bud", 
							_ => "bud_3", 
						}, $"花蕾：滋养 {bud.Nourish} 次"));
					}
				}
				else
				{
					card.Badges.Add(BattleBadgeViewModel.Mark("bud_done", "花蕾：已采撷"));
				}
			}
			int layer = readout.Layer;
			if (config.MarkLayer && layer > 0)
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("layer", $"层岚 {layer}/3", layer.ToString()));
			}
			if (pet.GangA >= 0 && !string.IsNullOrEmpty(pet.GangTip))
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("gangqi", pet.GangTip, hoverOnly: true));
			}
			if (pet.GangB > 0)
			{
				string key = ((pet.GangB == 1) ? "gangqi_b" : "gangqi_b_2");
				card.Badges.Add(BattleBadgeViewModel.Mark(key, $"罡气：{pet.GangB} 层"));
			}
			owner.AddDancePartnerMarks(card, pet, mine, state);
			bool activeKuangShi = RuleBook.Is(pet, PassiveKind.KuangShi) && !pet.Died && pet.Index == activeIndex;
			if (pet.DouQi > 0 || activeKuangShi)
			{
				string tip = FormatFightingSpiritTip(pet, team);
				string count = ((pet.DouQi >= 100) ? "满" : pet.DouQi.ToString());
				card.Badges.Add(BattleBadgeViewModel.Mark("douqi", tip, count, (pet.DouQi >= 100) ? MarkHighlightColor : null));
			}
			if (pet.BaiDuo > 0 || activeKuangShi)
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("baiduo", FormatBaiDuoTip(pet), pet.BaiDuo.ToString(), (pet.BaiDuo >= 5) ? MarkWarningColor : ((pet.BaiDuo >= 2) ? MarkHighlightColor : null)));
			}
			if (pet.SealTurns > 0)
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("seal", $"禁锢 {pet.SealTurns} 回合：无法主动行动（可穿透反弹效果）", pet.SealTurns.ToString()));
			}
			if (pet.Died && pet.YouHun)
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("youhun", "游魂：被鏖斗的相邻固伤打死\n胁天怼灵 PP 枯竭时会复活它（回复 50×白堕 精力）（推断）"));
			}
			if (BattleDisplayOptionCatalog.ReadToggle(config, "entry_immunity", config.MarkKuangShi) && RuleBook.Is(pet, PassiveKind.KuangShi))
			{
				var immunity = EntryImmunityDisplay.KB4HWoImvt3(pet, !pet.Died && pet.Index == activeIndex);
				if (immunity != null)
				{
					card.Badges.Add(BattleBadgeViewModel.Mark(immunity.Key, immunity.Tip, hoverOnly: true, summary: immunity.Summary));
				}
			}
			if (BattleDisplayOptionCatalog.ReadToggle(config, "entry_immunity", config.MarkTalentResources) && (pet.RabbitEntryUses > 0 || pet.RabbitEntryLastUseRound != 0))
			{
				var immunity = EntryImmunityDisplay.KB4HWoImvt3(pet, pet.Index == activeIndex);
				if (immunity != null)
				{
					card.Badges.Add(BattleBadgeViewModel.Mark(immunity.Key, immunity.Tip, hoverOnly: true, summary: immunity.Summary));
				}
			}
			PetBattleMarks.AddTo(card.Badges, pet, config, disclosure, snapshot.InBattle && pet.Index == activeIndex, mine, MarkHighlightColor);
			if (showPandora || pet.Demon > 0)
			{
				string label = $"魔能：{pet.Demon}（上限4）";
				card.Badges.Add(BattleBadgeViewModel.Mark("demon_energy", label, pet.Demon.ToString(), summary: label));
			}
			if (pet.PandoraShadow)
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("pandora_shadow", "厄影", summary: "厄影"));
			}
			if (config.MarkZhanYe)
			{
				var zhanye = WuShengMechanics.Describe(pet);
				if (zhanye != null)
				{
					card.Badges.Add(BattleBadgeViewModel.Mark("zhanye", zhanye.Tip, zhanye.Count, summary: zhanye.Summary));
				}
			}
		}

		private void AddFireAndMedeaMarks(BattlePetCardViewModel card, SpiritState pet, AppConfig config, ushort displayTalent)
		{
			if (config.MarkRuinQi && !card.IsDefeated && BloodRules.HasAwakenedTalent(pet, 33))
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("ruin_qi", $"墟之气 {pet.RuinQi}/10（推算）", hoverOnly: true));
			}
			else if (!card.IsDefeated && BloodRules.HasAwakenedTalent(pet, 40))
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("fire_feathers", $"火羽印记 {pet.FireFeathers}/5（推算）", hoverOnly: true));
			}
			if (!card.IsDefeated && pet.HeavenFire > 0)
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("heaven_fire", $"天火印记 {pet.HeavenFire}/5（推算）", pet.HeavenFire.ToString()));
			}
			if (config.MarkMedea && !card.IsDefeated && MedeaMechanics.IsMedea(pet.Id))
			{
				int totalDeaths = state.MySpirits.Count((SpiritState s) => s.Died) + state.RivalSpirits.Count((SpiritState s) => s.Died);
				bool backlash = MedeaMechanics.Backlash(pet, totalDeaths);
				string medeaTip = $"遗音印记 {pet.MedeaMarks} 枚\n远信遗音每次汲取获得 1～3 枚，换下保留。";
				if (backlash)
				{
					medeaTip += "\n再次使用远信遗音或鸩羽长锋将触发反噬。";
				}
				card.MedeaBadge = BattleBadgeViewModel.Mark("medea", medeaTip, pet.MedeaMarks.ToString(), backlash ? Color.OrangeRed : null);
				if (displayTalent == 0)
				{
					var icon = card.MedeaBadge.Icon;
					if (icon != null)
					{
						card.TalentIconPath = icon;
						card.ShowTalentPlaceholder = false;
					}
				}
			}
		}

		private static void AddStatusMarks(BattlePetCardViewModel card, SpiritState pet, AppConfig config)
		{
			if (config.MarkStages)
			{
				for (int stage = 0; stage < pet.Stages.Length && stage < StageNames.Length; stage++)
				{
					if (pet.Stages[stage] != 0)
					{
						bool raised = pet.Stages[stage] > 0;
						int levels = Math.Abs(pet.Stages[stage]);
						string stageKey = StageMarkKeys[stage];
						string stageLabel = MarkIcons.NameOf(stageKey) + (raised ? " +" : " -") + levels;
						string count = (raised ? levels.ToString() : $"-{levels}");
						card.Badges.Add(BattleBadgeViewModel.Mark(stageKey, stageLabel, count, raised ? PositiveStageColor : Color.White));
					}
				}
			}
			if (BattleDisplayOptionCatalog.IsMarkEnabled(config, "suoqiang"))
			{
				if (!card.IsDefeated && pet.IntensifyLock != 0)
				{
					card.Badges.Add(BattleBadgeViewModel.Mark("suoqiang", FormatStageLock(pet.IntensifyLock)));
				}
				else if (!card.IsDefeated && pet.StageLockTurns > 0)
				{
					string label = (pet.StageLockUntilTargetLeaves ? "锁强：持续至本宠换下（披甲错戈，推断）" : $"锁强 {pet.StageLockTurns} 回合：强化等级被锁定（披甲错戈，推断）");
					card.Badges.Add(BattleBadgeViewModel.Mark(count: pet.StageLockUntilTargetLeaves ? "∞" : pet.StageLockTurns.ToString(), key: "suoqiang", label: label));
				}
			}
			if (!card.IsDefeated && pet.ImmuneStatus != 0 && (config.MarkImmuneStatus ?? config.MarkStatus))
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("status_immune", FormatStatusImmunity(pet.ImmuneStatus)));
			}
			if (!card.IsDefeated && pet.ImmuneDebuff && (config.MarkImmuneDebuff ?? config.MarkStatus))
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("status_immune_debuff", "免疫负面强化：对方的降低能力等级对它无效"));
			}
			if (!card.IsDefeated && (config.MarkExtraPp ?? config.MarkStatus))
			{
				var extraPp = TimedTargetMechanics.ExtraPpDisplay(pet);
				if (extraPp != null)
				{
					card.Badges.Add(BattleBadgeViewModel.Mark(extraPp.Key, extraPp.Tip, extraPp.Count));
				}
			}
			if (!card.IsDefeated && pet.ImmuneExpel && (config.MarkImmuneExpel ?? config.MarkStatus))
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("status_immune_expel", "免疫驱逐：不会被强制换下"));
			}
			if (!card.IsDefeated && pet.Shield > 0 && (config.MarkShield ?? config.MarkStatus))
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("status_shield", "护盾值：" + pet.Shield));
			}
			if (pet.Buffs.Count > 0)
			{
				foreach (BuffInfo buff in (from x in pet.Buffs
					group x by x.Id into x
					select x.First()).OrderBy(buff => BattleMarkGroupCatalog.GetGroupPriority(GetBuffMarkKey(buff.Id), config)).ThenBy((BuffInfo x) => (!BuffNames.IsControl(x.Id)) ? 1 : 0).ThenBy((BuffInfo x) => x.Id))
				{
					string markKey = GetBuffMarkKey(buff.Id);
					bool visible = markKey != null ? BattleDisplayOptionCatalog.IsMarkEnabled(config, markKey)
						: (BuffNames.IsControl(buff.Id) ? config.MarkControlStatus : config.MarkOtherStatus) ?? config.MarkStatus;
					if (!TalentMarkDisplayPolicy.ShouldShowBuff(card.IsDefeated, buff.Id, P_2: true, P_3: true) || !visible)
					{
						continue;
					}
					string label = GetBuffLabel(buff.Id);
					if (label.Length == 0)
					{
						continue;
					}
					string icon = GetBuffIcon(buff.Id);
					BattleBadgeViewModel badge = ((icon == null) ? BattleBadgeViewModel.FromText(label, StatusTextColor, label) : BattleBadgeViewModel.FromIcon(icon, label)) with { ActualStatus = true, Key = markKey };
					if (BattleMarkGroupCatalog.IsPortraitGroup(BattleMarkGroupCatalog.GetGroupKey(markKey)))
					{
						if (BattleMarkGroupCatalog.IsMarkGroupVisible(markKey, config.MarkGroupVisibility))
						{
							card.PortraitBadges.Add(badge);
						}
					}
					else
					{
						card.Badges.Add(badge);
					}
				}
			}
		}

		private void AddObservedMarks(BattlePetCardViewModel card, SpiritState pet, List<SpiritState> team, AppConfig config, bool showPandora)
		{
			foreach (var observed in pet.TalentDisplayMarks.Values)
			{
				var mark = BattleDisplayOptionCatalog.GetVisibleTalentMark(config, observed, pet.HealingRate.HasValue);
				if (mark == null) continue;
				if (mark.TimeWheel?.Display != null) card.TimeWheel = mark.TimeWheel;
				PetBattleMarks.AddTalentBadge(card.Badges, mark);
			}
			var healing = HealingRateDisplay.hdBHq51iJiX(pet.HealingRate, pet.TalentDisplayMarks.Values);
			if (healing != null && BattleDisplayOptionCatalog.IsMarkEnabled(config, healing.Key))
				card.Badges.Add(BattleBadgeViewModel.Mark(healing.Key, healing.Tip, healing.Count, summary: healing.Summary));
			if (showPandora && pet.PandoraShadowUnlocked)
			{
				string tip = FormatPandoraTeammates(pet, team, catalog);
				card.Badges.Add(BattleBadgeViewModel.Mark("pandora_shadow", tip, hoverOnly: true, summary: tip));
			}
		}
	}
}
