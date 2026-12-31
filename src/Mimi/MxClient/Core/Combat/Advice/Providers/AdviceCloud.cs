using System;
using System.Linq;

namespace MxClient.Core.Combat;

// Evaluate the known command history before predicting a new dodge window.
internal static class AdviceCloud
{
    private static int Ready(SpiritState pet, ushort skill)
    {
        int slot = Array.IndexOf(pet.SkillIds, skill);
        return slot >= 0 && pet.KnownPpAt(slot) != 0 ? slot + 1 : 0;
    }

    internal static bool NoElements(SpiritState pet) =>
        pet.Id == 2579 && FixedDamageForecast.Protected(pet, 2343);

    private static (ushort Last, ushort Previous) History(BattleState state)
    {
        var history = state.RivalHistory.Current(state.Round, state.RivalActive!);
        return (history.Last != 0 ? history.Last : (ushort)Math.Min(ushort.MaxValue, state.LastRivalSkillId), history.Previous);
    }

    internal static bool ExistingDodge(BattleState state)
    {
        if (state.RivalActive is not { Id: 2579, Died: false } rival) return false;
        var (last, previous) = History(state);
        // The five-turn protection is only supporting evidence for a freshly cast guard.
        // A preceding Scarlet Mist command prevents this cast from creating dodge.
        return previous != 2345 && (last == 2343 || last == 0) &&
            rival.Guards.Any(g => g.SkillId == 2343 && (g.Turns == 5 || g.CountdownUnknown));
    }

    internal static bool CanDodgeNext(BattleState state, int priority)
    {
        if (state.RivalActive is not { Id: 2579, Died: false } rival ||
            Ready(rival, 2343) == 0 || History(state).Last == 2345) return false;
        if (state.ForcedMineFirst is bool first) return !first;
        return state.Weather.ActiveId == 7 ? 15 < priority : 15 > priority;
    }

    internal static string? HitRisk(BattleState state, CombatSkill skill, CombatCatalog? catalog = null)
    {
        if (state.MyActive is not { } mine || state.RivalActive is not { Id: 2579 } rival ||
            BattleAccuracy.Rule(skill, mine, rival, state.Weather.ActiveId, state, catalog) == HitRule.Guaranteed) return null;
        if (ExistingDodge(state)) return "丹成旧闪避可能持续到对手下次出招";
        return CanDodgeNext(state, skill.Speed) ? "15丹成可先回盾取闪避，非稳杀" : null;
    }

    internal static bool Relay(BattleState state) => state.MyActive is { Id: 3300, Died: false } mine &&
        mine.Stages[0] >= 1 && mine.Stages[1] >= 1 && mine.Stages[3] >= 1 &&
        (ExistingDodge(state) || CanDodgeNext(state, 10));

    internal static string? Describe(BattleState state)
    {
        if (state.RivalActive is not { Id: 2579, Died: false }) return null;
        string dodge = ExistingDodge(state) ? "丹成旧闪避待确认，10泰山先于9朱红时仍可能落空" :
            CanDodgeNext(state, 10) ? "敌仍可15丹成抢先回血取闪避，不把当前泰山估伤当稳杀" :
            History(state).Last == 2345 ? "敌上轮主动赤云，本轮丹成不再新取闪避，仍核对赤云净化所得旧闪避" :
            "按实际出招和命中记录核对闪避，不从护盾或五回合免控推断";
        string relay = Relay(state) ? "；水晶已取物攻双防，可保留强化下场，比较有13防控的巨魔接手，核对8速换前承伤" : "";
        string troll = state.MyActive?.Id == 3446 ?
            "；13招魂是必中威力防控，可穿闪压血；赤云读13时按威力招定删招魂至多4PP，必须算斫骨回补与再次防控余量" : "";
        return dodge + relay + troll;
    }
}
