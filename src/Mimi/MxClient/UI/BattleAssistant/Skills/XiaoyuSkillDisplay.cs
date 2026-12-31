using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Combat;
using static MxClient.UI.BattleAssistant.SkillCondition;

namespace MxClient.UI.BattleAssistant;

internal static class XiaoyuSkillDisplay
{
    private const uint XiaoyuSpecies = 3431;

    internal static bool ShowMarks(SpiritState? pet) => pet is { Died: false } &&
        (pet.Id == XiaoyuSpecies || pet.XiaoyuHat || pet.XiaoyuClothes || pet.XiaoyuShoes);

    internal static string Clothing(SpiritState pet) =>
        ((pet.XiaoyuHat ? "帽子✓ " : "") + (pet.XiaoyuClothes ? "衣裳✓ " : "") + (pet.XiaoyuShoes ? "鞋子✓" : "")).TrimEnd();

    private static int CountClothing(SpiritState pet) =>
        (pet.XiaoyuHat ? 1 : 0) + (pet.XiaoyuClothes ? 1 : 0) + (pet.XiaoyuShoes ? 1 : 0);

    internal static string GetEffectLabel(ushort skillId, SpiritState pet, SpiritState opponent, IReadOnlyList<SpiritState> enemies)
    {
        if (pet.Id != XiaoyuSpecies || skillId is < 3983 or > 3986) return "";
        int worn = CountClothing(opponent);
        int bench = 0, dressedBench = 0;
        foreach (var enemy in enemies)
        {
            if (enemy.Index == opponent.Index) continue;
            bench += CountClothing(enemy);
            if (enemy.XiaoyuClothes) dressedBench++;
        }
        bool negative = opponent.Stages.Any(stage => stage < 0);
        bool lowHp = pet.MaxHp > 0 && pet.Hp * 2 <= pet.MaxHp;
        int afterClothes = worn + (opponent.XiaoyuClothes ? 0 : 1);
        return skillId switch
        {
            3983 => string.Join('\n',
                $"15速·对手服饰{worn}/3",
                "净化，回复50%精力",
                "免异＋冰雹6回合",
                "防控期：每段伤害-80",
                "先手威力额外-30",
                "后手固伤额外-30",
                Line(opponent.XiaoyuHat, "帽子：回复-20%"),
                Line(opponent.XiaoyuClothes, "衣裳：正强减半"),
                Line(opponent.XiaoyuShoes, "鞋子：先手-1"),
                Line(worn == 0, "首次搭配：群删1PP"),
                Line(worn == 0, "首次搭配：我全+1PP")),
            3984 => string.Join('\n',
                "10速·配顶帽子",
                Line(opponent.XiaoyuHat, "对手已戴帽子"),
                "首回先手：戴帽续2回",
                "冰冻，强制正强减半",
                $"现有服饰共{worn + bench}件",
                $"魔法固伤威力{50 + 10 * (worn + bench)}",
                "每回净化并等量回复",
                "末回闪避后手技能",
                Line(worn == 3, "末回齐3件：下次反强")),
            3985 => string.Join('\n',
                "11速·换件衣裳",
                Line(opponent.XiaoyuClothes, "对手已穿衣裳"),
                $"穿衣后威力+{20 * afterClothes + 10 * bench}",
                "单删最近：最大PP",
                "30%（向上取整）",
                "实删＜3：其他威力技",
                "各回1PP",
                "出手前未受伤：魔防-1",
                Line(dressedBench >= 1, $"穿衣后{dressedBench + 1}只，≥2强降")),
            3986 => string.Join('\n',
                "10速·穿双鞋子",
                Line(opponent.XiaoyuShoes, "对手已穿鞋子"),
                "以下效果需命中",
                "后手穿鞋，魔攻+1",
                "群删1PP，其他+1PP",
                Line(negative, "负强额外群删1PP"),
                $"当前{worn}件：固伤{40 + 30 * worn}" +
                    (opponent.XiaoyuShoes ? "" : $"\n后手穿鞋：固伤{40 + 30 * (worn + 1)}"),
                Line(worn == 3, worn == 2 && !opponent.XiaoyuShoes ? "后手补齐：冰雹6回合" : "齐3件：冰雹6回合"),
                Line(lowHp, "精力≤50%：额外固伤"),
                Line(lowHp, $"固伤{pet.MaxHp / 5}点，回复{pet.MaxHp / 5}点")),
            _ => ""
        };
    }
}
