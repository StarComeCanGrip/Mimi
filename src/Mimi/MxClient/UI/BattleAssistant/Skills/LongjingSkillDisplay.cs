using System;
using System.Linq;
using MxClient.Core.Combat;
using static MxClient.UI.BattleAssistant.SkillCondition;

namespace MxClient.UI.BattleAssistant;

internal static class LongjingSkillDisplay
{
	internal static bool IsLongjing(SpiritState? pet) => pet is { Died: false } &&
		(pet.Id == 3380 || BloodRules.HasAwakenedTalent(pet, 123));

	internal static bool ShowMarks(BattleState state, bool showEnergy, bool showDew) =>
		(showEnergy && (IsLongjing(state.MyActive) || IsLongjing(state.RivalActive) || state.MyLingYa || state.RivalLingYa)) ||
		(showDew && (state.MyActive?.LingLu > 0 || state.RivalActive?.LingLu > 0));

	internal static string Marks(SpiritState pet, bool hasBud, bool facingLongjing, bool showEnergy, bool showDew)
	{
		string marks = "";
		if (showEnergy && IsLongjing(pet))
		{
			marks = $"灵能{pet.LingNeng}/3 强化{pet.LingNengCount}/4";
			if (pet.LingNeng > 0 && pet.LingNengCount == 3) marks += "\n★ 下次全技能+2PP";
		}
		string target = showEnergy && hasBud ? "灵芽✓" : "";
		if (showDew && (hasBud || pet.LingLu > 0 || facingLongjing))
			target += (target.Length > 0 ? " " : "") + $"灵露{pet.LingLu}/3";
		if (target.Length > 0) marks += (marks.Length > 0 ? "\n" : "") + target;
		return marks;
	}

	internal static string GetEffectLabel(ushort skillId, SpiritState pet, SpiritState opponent, bool budGiven)
	{
		if (skillId == 0 || !IsLongjing(pet)) return "";
		int energy = pet.LingNeng;
		int dew = opponent.LingLu;
		int count = pet.LingNengCount;
		bool charged = energy > 0;
		bool expel = !charged && dew > 0 && !pet.DaiShanExpelUsed;
		bool release = charged && count == 3;
		string name = skillId switch
		{
			3846 => "14速·云腴显露",
			3847 => "11速·黛山拾翠",
			3848 => "9速·碧云引风",
			3849 => "8速·甘茗涤虑",
			_ => ""
		};
		if (name.Length == 0) return release ? "★ 血脉全技能+2PP" : "";
		string label = name;
		if (release)
			label += "\n★ 血脉全技能+2PP\n清灵能，回复100精力";
		else if (skillId == 3847 && charged && count == 2)
			label += "\n未受伤叠满：全+2PP";
		else if (charged)
			label += $"\n再强化{4 - count}次全+2PP";
		if (skillId == 3849)
			label += charged ? (release ? "\n★ 其他技能合计+3PP" : "\n★ 其他技能+1PP") : "\n○ 有灵能才回其他PP";
		if (skillId == 3847)
		{
			if (expel)
			{
				label += "\n" + Line(!opponent.ImmuneExpel, opponent.ImmuneExpel ? "对手免驱逐" : "可踢人（驱逐）");
				label += "\n★ 清露回其他+1PP\n驱逐失败群删2PP";
			}
			else
				label += "\n" + Line(false, pet.DaiShanExpelUsed ? "本次登场驱逐已用" : charged ? "灵能未耗尽" : "对手无灵露");
		}
		if (!charged && dew > 0 && !(skillId == 3847 && expel) && BloodRules.HasAwakenedTalent(pet, 123))
			label += $"\n对敌结算后灵能+{4 - dew}";
		if (skillId is 3846 or 3847)
		{
			if (!budGiven && BloodRules.HasAwakenedTalent(pet, 123)) label += "\n首次变化：全敌灵芽";
			if (charged) label += $"\n后手首段反伤{30 + energy * 10}%";
		}
		else if (charged)
			label += $"\n先手+{(energy + 1) / 2}，威力+{energy * 20}";
		string effects = skillId switch
		{
			3846 => string.Join('\n',
				"净化，回复50%精力",
				$"固伤{Math.Min(200, 30 + opponent.Hp / 5)}，阴雨免异6回",
				$"威力限伤{50 - 5 * energy}%",
				"固伤≥200减70%",
				Line(charged, charged ? $"全队回复{20 * energy}精力" : "1层：全队回血"),
				Line(energy >= 2, "2层：免疫负强"),
				Line(energy >= 3, "3层：敌多耗1PP")),
			3847 => string.Join('\n',
				"免异1回，沉睡对手",
				"单删最近3PP",
				Line(charged, $"回复{50 * energy}精力"),
				$"固伤威力{100 * energy}减回血",
				Line(charged, "未受伤：强化再+1"),
				Line(charged, "未受伤：护盾+80")),
			3848 => WindLabel(pet, opponent),
			3849 => string.Join('\n',
				"下次变化先手+1",
				"群删1PP",
				"回伤害一半，至多150",
				"回血≤80：加60盾",
				"并额外群删1PP",
				Line(energy >= 2, "2层：无视正物防"),
				Line(energy >= 3, "3层：神草系")),
			_ => ""
		};
		return label + "\n" + effects;
	}

	private static string WindLabel(SpiritState pet, SpiritState opponent)
	{
		int hits = opponent.Stages.Sum(stage => Math.Max(0, stage)) >= 2 ? 2 : 1;
		bool empty = false;
		for (int slot = 0; slot < opponent.SkillIds.Length; slot++)
			if (opponent.SkillIds[slot] != 0 && opponent.KnownPpAt(slot) == 0) empty = true;
		return string.Join('\n',
			"先手必中，命中后：",
			Line(pet.Stages[0] < 1, "物攻置为+1"),
			$"先手固伤{40 * pet.LingNeng}×{hits}",
			$"后手固伤{30 * pet.LingNeng}×{hits}",
			"后手双减疗25%三回",
			Line(pet.Shield > 0, "清盾阴雨4回"),
			Line(pet.Shield > 0, "单删本回合2PP"),
			Line(empty, empty ? "敌空PP可驱逐" : "未见敌空PP"),
			"驱逐失败增伤15%一次");
	}
}
