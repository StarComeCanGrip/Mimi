using System;
using System.Collections.Generic;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Rules;

namespace MxClient.UI.BattleAssistant;

internal static class FrostSwordSkillDisplay
{
    internal static bool ShowMarks(SpiritState? pet) => pet is { Died: false } &&
        (pet.FrostSwordQi > 0 || pet.FrostSwordIntent > 0 || RuleBook.Is(pet, PassiveKind.FrostSword));

    internal static string GetEffectLabel(ushort skillId, SpiritState pet, SpiritState opponent, IReadOnlyList<SpiritState> enemies)
    {
        if (skillId is < 4002 or > 4005) return "";
        int intent = pet.FrostSwordIntent;
        int qi = opponent.FrostSwordQi;
        bool power = skillId is 4004 or 4005;
        bool entryMove = pet.FrostSwordEntrySkillId == 0;
        string entry = "";
        if (entryMove)
        {
            int layers = FrostSwordRules.EntryLayers(opponent);
            if (power)
            {
                int gain = FrostSwordRules.QiGain(enemies, opponent, layers);
                entry = $"首招敌气+{gain}";
                qi += gain;
            }
            else
            {
                int gain = FrostSwordRules.IntentGain(intent, layers);
                entry = $"首招剑意+{gain}";
                intent += gain;
            }
        }
        if (pet.FrostSwordEntrySkillId == skillId || entry.Length > 0)
            entry = (entry.Length > 0 ? "\n" + entry : "") + $"\n免异减伤{FrostSwordRules.DamageReduction(intent)}% · 5回合";

        string blood = power
            ? qi > 0 ? $"威力+{20 + 10 * qi} · 物攻+1" : "无威力和物攻加成"
            : intent > 0 ? "召唤曙光4回合" : "不召唤曙光";
        string effect = skillId switch
        {
            4002 => Conversion(intent, qi) + "\n净化 · 回血50%\n敌阵亡清气重置首招",
            4003 => Drain(opponent, enemies, intent, qi),
            4004 => $"{(intent > 0 ? "必中 · 强制清强" : "非必中 · 不清强")}\n" +
                $"首回单删本回合3PP\n回复{80 + 10 * intent}精力\n" +
                $"{(qi > 0 ? $"固伤{Math.Min(150, 60 + 20 * qi)}" : "无追伤")} · {(pet.Stages[0] <= 1 ? "攻+1" : "不加攻")}\n" +
                "敌≥12速连3回\n曙光4回 · 全PP+1\n" +
                (FrostSwordRules.RewardsIntent(intent, qi) ? intent == 6 ? "第3回合剑意已满" : "第3回合剑意+1" : $"第3回合敌气+{FrostSwordRules.QiGain(enemies, opponent, 1)}"),
            4005 => (qi >= intent ? "清除场上环境" : "回血 · 闪避1回合") + "\n" +
                (intent > 0 && qi > 0 ? "额外群删+物攻固伤" : "无额外群删和固伤") + "\n恐惧 · 吸全技能PP",
            _ => ""
        };
        if (entryMove && entry.Length > 0)
        {
            effect = string.Concat("血脉优先结算", Environment.NewLine, entry, Environment.NewLine, effect);
            entry = string.Empty;
        }
        return effect + "\n" + blood + (entryMove && entry.Length > 0 ? "\n血脉首招" + entry : "");
    }

    private static string Conversion(int intent, int qi) => (intent, qi) switch
    {
        (>= 2, 0) => "剑意转气 · 固伤100\n需先手受后手固伤",
        (0, >= 2) => "剑气转意 · 回血100\n需先手受后手固伤",
        (> 0, > 0) => "气意都有 · 不转换",
        _ => "层数不足 · 不转换"
    };

    private static string Drain(SpiritState opponent, IReadOnlyList<SpiritState> enemies, int intent, int qi)
    {
        int transfer = 0, drain = 0;
        foreach (var enemy in enemies)
        {
            if (enemy.FrostSwordQi <= 0) continue;
            if (!enemy.Died) drain += 40 + 20 * enemy.FrostSwordQi;
            else if (enemy.Index != opponent.Index) transfer += enemy.FrostSwordQi;
        }
        qi += transfer;
        string healing = qi > 0 ? $"减疗{20 + 10 * qi}" : "无减疗";
        return $"{(intent > 0 ? "负强减半" : "负强正常")} · {healing}\n" +
            $"持续4回合 · 群吸{drain}\n" +
            (transfer == 0 ? "无阵亡剑气可转" : $"转{transfer}层 · 追加{80 + 30 * transfer}固伤") +
            "\n首击60+物防25%";
    }
}
