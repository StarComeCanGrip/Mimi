using System;
using System.Text.RegularExpressions;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private const uint MoonSpecies = 3219;
    private const int MoonHail = 3;
    private const uint MoonOath = 3378;

    private void MoonHistory(SpiritState actor, SpiritState target, SimEvent action, bool first)
    {
        if (actor.Id != MoonSpecies || action.Follow) return;
        ref var state = ref Fx(actor).Ladder;
        ref var visit = ref state.Visit;
        if (action.Move < 0)
        {
            state.Moon = action.FieldBefore == MoonHail ? 2 : 0;
            return;
        }
        if (action.Move == MoonOath && !action.Missed)
        {
            state.Moon = 5;
            return;
        }
        if (!Attack(action.Move)) return;

        visit.MoonFast = false;
        if (!action.Missed)
        {
            // Only visible casts are replayed here. Live marks can resolve
            // extra spends from the oath's defensive effects.
            if (action.Move == 3379 && state.Moon > 0)
            {
                state.Moon--;
                if (state.Moon <= 1 && action.Round == State.Round)
                    Fx(target).Ladder.Visit.MoonHeavyCut = 1;
            }
            if (action.Move == 3382)
            {
                visit.MoonFast = true;
                if (state.Moon > 0 && action.FieldBefore is not (0 or MoonHail or 21 or 100))
                    state.Moon--;
            }
        }
        if (!MoonTalent(actor)) return;
        if (state.Moon == 0) visit.MoonBoost = Math.Min(3, visit.MoonBoost + 1);
        if (!action.Missed)
        {
            visit.MoonSolid = Math.Min(3, visit.MoonSolid + 1);
            visit.MoonCut = Math.Min(5, visit.MoonCut + 1);
            if (action.Move == 3382 && !first) visit.MoonCut = Math.Min(5, visit.MoonCut + 1);
        }
    }

    private void RestoreMoon(SpiritState pet)
    {
        ref var state = ref Fx(pet).Ladder;
        ref var visit = ref state.Visit;
        if (pet.Id == MoonSpecies && pet.TalentDisplayMarks.TryGetValue("moon/self", out var observed))
        {
            var tip = observed.Tip;
            state.Moon = ReadMoonValue(tip, @"(?m)^望月：(\d+)层", 0, 5) ?? state.Moon;
            if (MoonTalent(pet))
            {
                visit.MoonBoost = ReadMoonValue(tip, @"(?m)^无望月累计增幅：(\d+) / 3次", 0, 3) ?? visit.MoonBoost;
                visit.MoonSolid = ReadMoonValue(tip, @"(?m)^血脉固伤：(\d+) / 3层", 0, 3) ?? visit.MoonSolid;
                int? rate = ReadMoonValue(tip, @"(?m)^血脉自身回复效果：(\d+)%", 50, 100);
                if (rate.HasValue && rate.Value % 10 == 0) visit.MoonCut = (100 - rate.Value) / 10;
                state.Revived |= tip.Contains("首次复起：已观察复起；复活额外固伤+30", StringComparison.Ordinal);
            }
            if (tip.Contains("下次主动威力先手+1：已准备", StringComparison.Ordinal)) visit.MoonFast = true;
            if (tip.Contains("下次主动威力先手+1：无", StringComparison.Ordinal)) visit.MoonFast = false;
            int? protection = ReadMoonValue(tip, @"(?m)^雪域誓约保护：还剩(\d+)回合", 1, 7);
            if (protection.HasValue && (pet == Mine || pet == Rival) && !Has(pet, MoonOath))
                RestoreMoonOath(pet, protection.Value);
        }

        if (pet != Mine && pet != Rival) return;
        if (pet.Id == MoonSpecies && !Has(pet, MoonOath))
        {
            bool mine = pet == Mine;
            for (var ability = State.SimHistory; ability != null; ability = ability.Previous)
            {
                if (ability.Mine != mine || ability.Actor != pet.Index || ability.Follow) continue;
                if (ability.Move < 0) break;
                if (ability.Move != MoonOath || ability.Missed) continue;
                long left = 7L + ability.Round - State.Round;
                if (left is > 0 and <= 7) RestoreMoonOath(pet, (int)left);
                break;
            }
        }

        foreach (var mark in pet.TalentDisplayMarks)
        {
            if (!mark.Key.StartsWith("moon/healing/", StringComparison.Ordinal) || !mark.Value.FlatHealingReduction ||
                !int.TryParse(mark.Value.Count, out int left) || left <= 0) continue;
            if (mark.Value.Tip.StartsWith("精力回复量降低50点", StringComparison.Ordinal))
                visit.MoonHealCut = Math.Clamp(left, 1, 3);
            else if (mark.Value.Tip.StartsWith("精力回复量降低100点", StringComparison.Ordinal))
                visit.MoonHeavyCut = 1;
        }
    }

    private static int? ReadMoonValue(string tip, string pattern, int minimum, int maximum)
    {
        var match = Regex.Match(tip, pattern, RegexOptions.CultureInvariant);
        return int.TryParse(match.Groups[1].Value, out int amount) && amount >= minimum && amount <= maximum ? amount : null;
    }

    private static void RestoreMoonOath(SpiritState pet, int turns)
    {
        var oath = pet.GetOrCreateGuard(MoonOath);
        oath.SetDuration(turns);
        oath.Scope = "None";
    }
}
