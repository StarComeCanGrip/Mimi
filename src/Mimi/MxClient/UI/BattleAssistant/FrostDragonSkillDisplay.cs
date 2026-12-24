using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Combat;
using static MxClient.UI.BattleAssistant.SkillCondition;

namespace MxClient.UI.BattleAssistant;

internal static class FrostDragonSkillDisplay
{
	internal static bool ShowMarks(SpiritState? pet) => pet is { Died: false } &&
		(pet.Id == 3447 || pet.FrostPact > 0 || pet.FrostDragonIceFrost);

	internal static string GetEffectLabel(ushort skillId, SpiritState pet, SpiritState opponent,
		IReadOnlyList<SpiritState> ownTeam, uint round)
	{
		if (pet.Id != 3447 || skillId is < 3997 or > 4001) return "";
		int iceBench = ownTeam.Count(item => item.Hp > 0 && item.Index != pet.Index && item.Id != 3447);
		bool inMirror = pet.FrostDragonComboStart > 0 && round + 1 < pet.FrostDragonComboStart + pet.FrostDragonComboLength;
		string label = skillId switch
		{
			3997 => string.Join('\n',
				$"霜契档位：{pet.FrostDragonEntryTier}｜强化上限{(pet.FrostDragonEntryTier >= 12 ? 1 : pet.FrostDragonEntryTier >= 6 ? 2 : 3)}",
				$"固伤-70｜克制威力-{Math.Min(40, iceBench * 10)}",
				"净化｜回复50%精力｜异常免疫+冰雹6回合",
				"首格技能：回复其他技能PP",
				"威力技：无天气时霜契+2｜按霜契回复精力"),
			3998 => string.Join('\n',
				"8速·冰冻净化＋固伤",
				Line(true, pet.FrostDragonIceFrost ? "留冰霜，霜契+1" : "获得冰霜"),
				Line(pet.SkillIds[0] == 3998 && pet.SkillIds.Contains((ushort)3997), "首格被动：其他+1PP"),
				$"记录威力：{pet.FrostDragonRecordedPower}",
				"≥6层：冰系队友回PP",
				"每回一只消耗4层",
				Line(pet.Hp is > 0 and <= 200, "≤200血：霜契+2"),
				Line(pet.Hp is > 0 and <= 200, "≤200血：其他+1PP")),
			3999 => string.Join('\n',
				$"连续3回合｜{(pet.FrostDragonComboStart == 0 ? "首回合" : "进行中")}",
				"每回合群删1PP",
				"先手额外群删1PP",
				pet.FrostDragonComboStart == 0 ? "首回合：按魔攻能力值提升威力" : "后续：威力伤害失效，按对手精力追加固伤",
				"末回合：下次威力技先手+1｜魔攻+1｜转化场下冰系队友强化"),
			4000 => MountainLabel(pet.FrostPact, opponent, inMirror),
			4001 => string.Join('\n',
				$"冰系场下队友{iceBench}名：{(iceBench >= 3 ? "必中" : "非必中")}",
				"先手：回复自身其他技能PP",
				pet.FrostDragonBonusPending ? "下次裂镜封川：额外获得1层霜契" : "下次裂镜封川未记录额外霜契",
				"非裂镜：群删1PP",
				"冰系队友全阵亡霜契+2"),
			_ => ""
		};
		if (skillId is 3998 or 4000 && LoopHint(pet, true) is { Length: > 0 } hint)
			label += "\n" + Line(true, hint.TrimEnd('✓'));
		return label;
	}
	private static string MountainLabel(int pact, SpiritState opponent, bool inMirror)
	{
		int reduced = opponent.Stages.Sum(stage => Math.Max(0, stage - 1));
		return string.Join('\n',
			$"10速·霜契{pact}/15",
			Line(pact > 0, $"威力+{Math.Min(120, pact * 10)}"),
			Line(!inMirror, "非裂镜：以下两项"),
			Line(!inMirror, "单删本回合3PP"),
			Line(!inMirror, "该技后3次必失"),
			Line(reduced > 0, reduced > 0 ? $"压强至1，霜契+{reduced}" : "正强＞1时压强叠契"),
			Line(pact >= 6, pact >= 6 ? $"≥6层：固伤{Math.Min(150, 30 + pact * 10)}" : "≥6层：追加固伤"),
			Line(pact > 12, pact > 12 ? $"霜契{pact}→12" : "＞12层：消耗溢出"),
			Line(pact > 12, "额外单删本回合1PP"),
			Line(pact > 12, "首格回1PP"));
	}

	internal static string LoopHint(SpiritState pet, bool active)
	{
		if (pet.Id != 3447 || pet.Died || pet.SkillIds[0] != 3998 || !pet.SkillIds.Contains((ushort)4000) ||
			!pet.SkillIds.Contains((ushort)3997) || pet.KnownPpAt(0) == 0 || pet.ExtraPp) return "";
		int pact = pet.FrostPact + (pet.Hp is > 0 and <= 200 ? 2 : 0);
		bool now = active && pact + (pet.FrostDragonIceFrost ? 1 : 0) > 12;
		bool next = pet.FrostDragonIceFrost && pact > 12;
		if (now && next) return "当前及下次8→10永动✓";
		if (now) return "当前8→10永动✓";
		return next ? "下次上场8→10永动✓" : "";
	}
}
