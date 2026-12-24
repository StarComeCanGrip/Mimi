using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Behavior;
using MxClient.Core.Data;
using MxClient.Startup;
using MxClient.UI.Recovered;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private static SpiritState? FindLivingDancer(List<SpiritState> team)
	{
		return team.FirstOrDefault((SpiritState x) => RuleBook.Is(x, PassiveKind.Dance) && x.Hp > 0);
	}

	private static int GetDanceSkillPp(SpiritState pet)
	{
		int slot = Array.IndexOf(pet.SkillIds, (ushort)3615);
		return (int?)pet.KnownPpAt(slot) ?? -1;
	}

	private static string FormatDanceStance(int skillPp)
	{
		switch (skillPp)
		{
		case 1:
			return "裁虹之姿：作用目标为敌方的技能之前召唤疾风天气 3 回合";
		case 2:
			return "烬羽之姿：下造成的威力伤害提升 20%";
		default:
			return "妙舞凝睇 PP 未知";
		case 0:
			return "妙舞凝睇 PP 已耗尽（没有姿态；上场时 PP=0 免疫异常 2 回合）";
		}
	}

	private void AddDancePartnerMarks(BattlePetCardViewModel card, SpiritState pet, bool mine, BattleState state)
	{
		List<SpiritState> mySpirits = state.MySpirits;
		List<SpiritState> rivalSpirits = state.RivalSpirits;
		SpiritState ownDancer = FindLivingDancer(mySpirits);
		SpiritState rivalDancer = FindLivingDancer(rivalSpirits);
		if (pet.Died) return;
		AddPartnerBadge(ownDancer, true);
		AddPartnerBadge(rivalDancer, false);

		void AddPartnerBadge(SpiritState? dancer, bool ownDancerSide)
		{
			if (dancer == null) return;
			DancePartners partners = state.PartnersOf(ownDancerSide);
			bool ally = ownDancerSide == mine;
			int partnerSlot = (ally ? partners.Ally : partners.Enemy);
			if (partnerSlot == 0 || partnerSlot != pet.Index) return;
			string sourceName = (ownDancerSide ? "我方" : "对方") + "希柯莉";
			StringBuilder tip = new StringBuilder();
			string count = null;
			Color? countColor = null;
			if (!ally)
			{
				tip.Append("舞伴（被").Append(sourceName).Append("标记）");
				tip.Append("\n旋裳卷星：场上对手已是舞伴时，对手有异常 / 负面就把它驱逐下场（每次在场 1 次）");
				tip.Append("\n裁虹篝影 / 烬羽谢幕：对它额外造成按舞伴属性计算的固伤");
				count = "3/3";
				countColor = DancePartnerColor;
			}
			else
			{
				bool inferredTalent = !ownDancerSide && dancer.TalentId == 0;
				bool hasDanceTalent = BloodRules.HasAwakenedTalent(dancer, 102) || inferredTalent;
				int skillPp = GetDanceSkillPp(dancer);
				tip.Append("舞伴（").Append(sourceName).Append("的队友）");
				if (hasDanceTalent)
				{
					tip.Append("\n共舞：舞伴下一次主动用威力技能后");
					if (skillPp > 0)
					{
						int value = 60 + 10 * skillPp;
						tip.Append("追加 ").Append(value).Append(" 点固伤（60+10×妙舞凝睇PP ")
							.Append(skillPp)
							.Append("），并删除妙舞凝睇 1PP");
						count = value.ToString();
						countColor = DanceTalentColor;
					}
					else if (skillPp == 0)
					{
						tip.Append("：妙舞凝睇回 2PP、其他技能回 1PP，希柯莉魔攻 +1");
						count = "+";
						countColor = DanceTalentColor;
					}
					else
					{
						tip.Append("：妙舞凝睇 PP 未知，算不出");
					}
					if (inferredTalent)
					{
						tip.Append("\n（对方血脉看不到，按共舞推算）");
					}
				}
				if (pet.DanceGift == 1)
				{
					tip.Append("\n裁虹之姿退场赠礼：护盾 100（受击后视为用掉）");
				}
				else if (pet.DanceGift == 2)
				{
					tip.Append("\n烬羽之姿退场赠礼：首次造成的伤害 +20 威力");
				}
			}
			tip.Append("\n己方和敌方各可有一名舞伴。换下保留，同侧新舞伴接替旧舞伴，阵亡后解除。");
			card.Badges.Add(BattleBadgeViewModel.Mark("dance", "舞伴 · " + sourceName, count, countColor, tip.ToString()) with { Origin = ally ? MarkOrigin.Ally : MarkOrigin.Enemy });
		}
		if ((mine ? rivalDancer : ownDancer) != null)
		{
			Dictionary<int, int> opposingHits = (mine ? state.RivalDanceHits : state.MyDanceHits);
			if (state.PartnersOf(!mine).Enemy != pet.Index && opposingHits.TryGetValue(pet.Index, out var hitCount) && hitCount > 0)
			{
				card.Badges.Add(BattleBadgeViewModel.Mark("dance", "舞伴进度", $"{hitCount}/3", DanceProgressColor, $"{(mine ? "对方" : "我方")}希柯莉已对它用了 {hitCount}/3 次对敌技能。\n满 3 次成为舞伴，未满时任一方换下都会清零。") with { Origin = MarkOrigin.Enemy });
			}
		}
		if (!RuleBook.Is(pet, PassiveKind.Dance))
		{
			return;
		}
		int stance = GetDanceSkillPp(pet);
		DancePartners currentPartners = state.PartnersOf(mine);
		StringBuilder stanceTip = new StringBuilder(FormatDanceStance(stance));
		List<string> partnerNames = new List<string>(2);
		AddPartnerName(true);
		AddPartnerName(false);

		void AddPartnerName(bool allyPartner)
		{
			int partnerIndex = (allyPartner ? currentPartners.Ally : currentPartners.Enemy);
			if (partnerIndex != 0)
			{
				SpiritState partner = ((mine == allyPartner) ? mySpirits : rivalSpirits).FirstOrDefault((SpiritState x) => x.Index == partnerIndex);
				string partnerName = ((partner == null) ? ("#" + partnerIndex) : (_battleWatcher?.Catalog?.Spirit(partner.Id)?.Name ?? ("#" + partner.Id)));
				partnerNames.Add((allyPartner ? "己方 " : "敌方 ") + partnerName);
			}
		}
		if (partnerNames.Count == 0)
		{
			stanceTip.Append("\n当前没有舞伴");
		}
		else
		{
			stanceTip.Append("\n当前舞伴：").Append(string.Join("、", partnerNames));
		}
		var hits = mine ? state.MyDanceHits : state.RivalDanceHits;
		var opposingTeam = mine ? rivalSpirits : mySpirits;
		var progressLabels = new List<string>();
		foreach (var (index, hitCount) in hits)
		{
			if (hitCount <= 0) continue;
			var target = opposingTeam.FirstOrDefault(member => member.Index == index);
			string name = target == null ? "#" + index : _battleWatcher?.Catalog?.Spirit(target.Id)?.Name ?? "#" + target.Id;
			progressLabels.Add($"{name} {hitCount}/3");
		}
		if (progressLabels.Count > 0)
		{
			stanceTip.Append("\n成为舞伴进度：").Append(string.Join("，", progressLabels));
		}
		if (BloodRules.HasAwakenedTalent(pet, 102) || (pet.TalentId == 0 && !mine))
			stanceTip.Append("\n共舞：裁虹之姿退场 → 舞伴护盾 100；烬羽之姿退场 → 舞伴首次伤害 +20 威力");
		string key = stance switch { 1 => "caihong", 2 => "jinyu", _ => "dance" };
		string label = stance switch
		{
			2 => "烬羽之姿", 
			1 => "裁虹之姿", 
			_ => "希柯莉", 
		};
		card.Badges.Add(BattleBadgeViewModel.Mark(key, label, (stance >= 0) ? stance.ToString() : null, null, stanceTip.ToString(), hoverOnly: true));
	}

	private static int CountDefeatedNeighbors(SpiritState pet, List<SpiritState> team)
	{
		return team.Count((SpiritState x) => (x.Index == pet.Index - 1 || x.Index == pet.Index + 1) && x.Died);
	}

	private static int CountLivingNeighbors(SpiritState pet, List<SpiritState> team)
	{
		return team.Count((SpiritState x) => (x.Index == pet.Index - 1 || x.Index == pet.Index + 1) && !x.Died && x.MaxHp > 0);
	}

	private static string FormatFightingSpiritTip(SpiritState pet, List<SpiritState> team)
	{
		int defeated = CountDefeatedNeighbors(pet, team);
		int living = CountLivingNeighbors(pet, team);
		double bonus = 10 * defeated + pet.DouQi * 0.3;
		string tip = $"斗气 {pet.DouQi}/100\n威力伤害 +{bonus:0.#}%（10×相邻阵亡 {defeated} + 斗气×0.3）\n"
			+ $"受到威力伤害：相邻存活 {living} 只各吃 50 固伤，斗气 +{10 * living}\n下场消耗一半（-{pet.DouQi / 2}）";
		if (pet.DouQi >= 100)
		{
			tip += "\n已满 100：凌阵躐敌会召唤沃土环境 4 回合";
		}
		return tip;
	}

	private static string FormatBaiDuoTip(SpiritState pet)
	{
		string text = $"白堕 {pet.BaiDuo}/5\n每次使用技能回复 {pet.BaiDuo} 精力\n新目标 +1｜对手阵亡 +2｜相邻队友被固伤打死 +2｜白堕≤1 时变化技能 +1";
		if (pet.BaiDuo >= 2)
		{
			text += "\n≥2：回 PP 的变化技能会多消耗 1 层，额外回复目标技能 1PP";
		}
		if (pet.BaiDuo >= 5)
		{
			text += "\n已满 5：胁天怼灵消耗 2 层，禁锢对手 2 回合";
		}
		if (pet.KsEntryUses > 0)
		{
			text += $"\n上场减伤还剩 {pet.KsEntryUses} 次主动技能后解除";
		}
		return text;
	}

	private static string FormatStageLock(byte mask)
	{
		if (mask == byte.MaxValue)
		{
			return "锁定强化：所有能力等级都无法提升";
		}
		string[] names = { "物攻", "物防", "魔攻", "魔防", "速度", "命中", "闪避", "暴击" };
		var locked = new List<string>();
		for (int index = 0; index < names.Length; index++)
		{
			if ((mask & (1 << index)) != 0)
				locked.Add(names[index]);
		}
		return "锁定强化：" + string.Join("、", locked) + " 无法提升";
	}

	private static string FormatStatusImmunity(ushort mask)
	{
		if (((mask >> 15) & 1) == 1 || mask == 8191)
		{
			return "免疫异常：所有异常状态";
		}
		List<string> list = new List<string>();
		for (byte b = 0; b < 13; b++)
		{
			if (((mask >> (int)b) & 1) == 1)
			{
				list.Add(GetBuffLabel((byte)(b + 1)));
			}
		}
		return "免疫异常：" + string.Join("、", list);
	}

	private static string GetBuffLabel(byte value) => value switch
	{
		1 => "睡眠",
		2 => "麻醉",
		3 => "烧伤",
		4 => "冰冻",
		5 => "中毒",
		6 => "剧毒",
		7 => "混乱",
		8 => "恐惧",
		9 => "寄生",
		10 => "诅咒",
		11 => "迷惑",
		12 => "恶梦",
		13 => "束缚",
		_ => ""
	};

	private static string? GetBuffMarkKey(byte value) => value switch
	{
		1 => "status_sleep",
		2 => "status_paralysis",
		3 => "status_burn",
		4 => "status_freeze",
		5 => "status_poison",
		6 => "status_toxic",
		7 => "status_confusion",
		8 => "status_fear",
		9 => "status_parasite",
		10 => "status_curse",
		11 => "status_charm",
		12 => "status_nightmare",
		13 => "status_bind",
		_ => null
	};

	private static string? GetBuffIcon(byte statusId)
	{
		string text = GetBuffMarkKey(statusId);
		if (text == null)
		{
			return null;
		}
		return MarkIcons.PathOf(text);
	}

	private static string GetAffiliationName(byte value) => value switch
	{
		1 => "亲密",
		2 => "不弃",
		3 => "形影",
		4 => "灵犀",
		5 => "友好",
		6 => "初始",
		_ => ""
	};

	private static string BuildTalentTooltip(BattlePetCardViewModel card)
	{
		string text = card.MarkSummary.Length > 0 ? card.MarkSummary : "暂无标记";
		string disclosure = BloodlineDisclosurePolicy.f06HIJ7D4x1(card.TalentDisclosure);
		if (card.KnownTalentId != 0 || (card.TalentDisclosure == (SharedNumericEnum)1 && card.TalentCandidates.Length != 0))
			disclosure = TalentPolicy.MultiTip(card.TalentCandidates, id => Codex.TalentDesc(id)?.Name, card.KnownTalentId != 0) + "\n" + disclosure;
		if (disclosure.Length > 0) text = disclosure + "\n\n" + text;
		var ghost = card.Badges.Find(badge => badge.Key == "youling");
		string details = ghost == null ? "" : BattleMarkTextNormalizer.eqZHI9t2mUv(ghost.Tip);
		return details.Length > 0 ? text + "\n\n" + details : text;
	}

	private static string FormatPandoraTeammates(SpiritState pet, IEnumerable<SpiritState> team, CombatCatalog? catalog)
	{
		var names = team.Where(member => member.Index != pet.Index && member.PandoraShadow)
			.OrderBy(member => member.Index)
			.Select(member => (catalog?.Spirit(member.Id)?.Name ?? member.Id.ToString()) + (member.Died ? "（已阵亡）" : ""));
		string list = string.Join("，", names);
		return "厄影队友：" + (list.Length > 0 ? list : "无");
	}

	private static string FormatBattlePetSummary(string side, BattlePetCardViewModel? pet, string speed)
	{
		if (pet == null)
			return "";

		var config = ApplicationStartup.GetConfig();
		string marks = BattleSummaryCatalog.FormatSummary(pet.SummaryEntries, config.BattleSummaryOrder, config.BattleSummaryVisibility);
		var wheel = pet.TimeWheel;
		if (wheel?.Display is string display && wheel.BonusText is { Length: > 0 } bonus)
		{
			string marker = "时轮值:" + display;
			marks = marks.Replace(marker, marker + " " + bonus.Replace("威力", "").Replace(" · ", " / "), StringComparison.Ordinal);
		}

		string header = $"{side} · #{pet.TeamIndex} {pet.PetName}";
		if (speed.Length > 0)
			header += " · " + speed;
		return header + "\n" + (marks.Length > 0 ? marks : "暂无标记");
	}
}
