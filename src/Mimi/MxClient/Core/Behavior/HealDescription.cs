using System;
using System.Text.RegularExpressions;

namespace MxClient.Core.Behavior;

internal static class HealDescription
{
    private static readonly Regex ClauseBoundary = new("[。；;！!，,]|并|同时|且|则", RegexOptions.Compiled);
    private static readonly Regex SelfRecovery = new("(回复|恢复)自身(?![与和及、]|队友)", RegexOptions.Compiled);
    private static readonly string[] Recovery = ["回复", "恢复", "治疗", "医治", "回血"];
    private static readonly string[] ExplicitHealing = ["治疗", "医治", "回血"];
    private static readonly string[] Hp = ["精力", "生命", "HP", "血量", "血"];
    private static readonly string[] Blocked = ["不可恢复", "无法恢复", "不可回复", "无法回复"];
    private static readonly string[] Drain = ["汲取", "吸取"];
    private static readonly string[] Opponents = ["对手", "对方", "敌方"];
    private static readonly string[] Allies = ["队友", "己方", "我方"];
    private static readonly string[] Targets = ["队友", "场下", "全体", "全员", "宠物"];
    private static readonly string[] Single = ["一只", "一名", "单个", "特定", "指定"];
    private static readonly string[] Team = ["全体", "全员"];
    private static readonly string[] Counts = ["队友数", "队友数量", "数量", "个数", "数目"];
    private static readonly string[] LowestMax = ["最大生命值最低", "最大精力最低", "生命上限最低", "精力上限最低", "血量上限最低"];
    private static readonly string[] LowestValue = ["当前血量最低", "当前精力最低", "当前生命值最低", "当前生命最低"];
    private static readonly string[] HighestMax = ["精力上限最高", "血量上限最高", "生命上限最高", "上限最高"];
    private static readonly string[] Lowest = ["血量最低", "血量最少", "生命最低", "生命最少", "精力最低", "精力最少",
        "受伤最重", "最虚弱", "重伤", "危急", "濒死", "精力不济"];
    private static readonly string[] Highest = ["精力最高", "血量最高", "生命最高"];
    private static readonly string[] Qualifiers = [.. LowestMax, .. LowestValue, .. HighestMax, "首位", .. Lowest, .. Highest];

    internal static HealPlan Parse(string? description)
    {
        if (string.IsNullOrWhiteSpace(description)) return HealPlan.None;
        var best = HealPlan.None;
        foreach (string clause in ClauseBoundary.Split(description))
        {
            if (!ContainsAny(clause, Recovery) || ContainsAny(clause, Blocked)) continue;
            var candidate = ParseClause(clause.Replace("自身全体", "自身", StringComparison.Ordinal));
            if (Rank(candidate) > Rank(best)) best = candidate;
        }
        return best;
    }

    private static int Rank(HealPlan plan) => plan.Specific ? 4 : (int)plan.Scope;

    private static HealPlan ParseClause(string text)
    {
        if (!ContainsAny(text, ExplicitHealing))
        {
            string effect = text;
            foreach (string qualifier in Qualifiers)
                effect = effect.Replace(qualifier, "", StringComparison.Ordinal);
            if (!ContainsAny(effect, Hp)) return HealPlan.None;
        }

        var self = new HealPlan(HealScope.SelfOnly, HealPick.Static, BenchOnly: false);
        if (ContainsAny(text, Drain) || SelfRecovery.IsMatch(text)) return self;
        if (ContainsAny(text, Opponents) && !ContainsAny(text, Allies)) return HealPlan.None;
        if (!ContainsAny(text, Targets)) return self;

        var pick = SelectPick(text);
        bool bench = text.Contains("场下", StringComparison.Ordinal);
        if (pick == HealPick.Static && (ContainsAny(text, Team) || (bench && !ContainsAny(text, Single))))
            return new HealPlan(HealScope.Team, pick, BenchOnly: false);
        return new HealPlan(HealScope.Ally, pick, bench);
    }

    private static HealPick SelectPick(string text)
    {
        if (ContainsAny(text, Counts)) return HealPick.Static;
        if (ContainsAny(text, LowestMax)) return HealPick.LowestMaxHp;
        if (ContainsAny(text, LowestValue)) return HealPick.LowestHpValue;
        if (text.Contains("首位", StringComparison.Ordinal)) return HealPick.First;
        if (ContainsAny(text, Lowest)) return HealPick.LowestHp;
        if (ContainsAny(text, HighestMax)) return HealPick.HighestMaxHp;
        if (ContainsAny(text, Highest)) return HealPick.HighestHp;
        return HealPick.Static;
    }

    private static bool ContainsAny(string text, string[] words)
    {
        foreach (string word in words)
            if (text.Contains(word, StringComparison.Ordinal)) return true;
        return false;
    }
}
