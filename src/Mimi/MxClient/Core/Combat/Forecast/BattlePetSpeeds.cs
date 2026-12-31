using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal readonly record struct BattlePetSpeeds(ushort? OwnPanel, double? RivalNeutral, double? RivalMaximum)
{
    internal static double FullSpeed(double speciesSpeed) => Math.Floor((speciesSpeed * 2 + 99) * 11 / 10);

    internal static int? Maximum(SpiritState pet, CombatCatalog? catalog) =>
        pet.Level == 100 && catalog?.Spirit(pet.Id)?.Stats.Spd is > 0 and var speed ? (int)FullSpeed(speed) : null;

    internal readonly record struct SpeedRange(int Low, int High)
    {
        public override string ToString() => Low == High ? Low.ToString() : $"{Low}～{High}";
    }

    internal static SpeedRange Effective(SpiritState pet, int panel)
    {
        double multiplier = BattleDamageCalculator.StageMultiplier(pet.Stages[4]);
        int normal = (int)(panel * multiplier);
        if (pet.Id != 3300 || pet.CrystalExcited == false || pet.TalentId != 0 && !BloodRules.HasAwakenedTalent(pet, 105))
            return new(normal, normal);
        // Magnetic Excitation adds to the base ability before speed stages are applied.
        int excited = (int)((panel + 150) * multiplier);
        return pet.CrystalExcited == true && BloodRules.HasAwakenedTalent(pet, 105)
            ? new(excited, excited) : new(normal, excited);
    }

    internal static int FieldPanel(SpiritState pet,int panel,int field,CombatCatalog? catalog) =>
        field==15 && catalog?.Spirit(pet.Id)?.Features.Contains(17)==true ? panel/2 :
        field==9 && catalog?.Spirit(pet.Id)?.Features.Any(x=>x is 3 or 5 or 6)==true ? panel*7/10 : panel;

    private static SpeedRange InField(BattleState state,CombatCatalog? catalog,SpiritState pet,int panel) =>
        Effective(pet,FieldPanel(pet,panel,state.Weather.ActiveId,catalog));

    private static bool? Gale(BattleState state, CombatCatalog? catalog)
    {
        if (state.Weather.ActiveId != 6 || state.ForcedMineFirst != null || state.MyActive is not { Died: false } mine ||
            state.RivalActive is not { Died: false } rival || catalog?.Spirit(mine.Id) is not { } own ||
            catalog.Spirit(rival.Id) is not { } enemy) return null;
        bool wing = own.Features.Contains(10);
        return wing == enemy.Features.Contains(10) ? null : wing;
    }

    // Only resolve ordinary equal-priority races when even the slowest own branch beats the rival ceiling.
    internal static bool HasSpeedEdge(BattleState state, CombatCatalog? catalog) =>
        Gale(state, catalog) ?? state.Weather.ActiveId != 7 && state.ForcedMineFirst == null &&
        state.MyActive is { Died: false, OwnPanelSpeed: > 0 } mine && state.RivalActive is { Died: false } rival &&
        Maximum(rival, catalog) is int maximum && InField(state,catalog,mine,mine.OwnPanelSpeed.Value).Low > InField(state,catalog,rival,maximum).High;

    internal static string? Compare(BattleState state, CombatCatalog? catalog)
    {
        if (Gale(state, catalog) is bool wing) return wing ? "疾风同先手我方翼系优先" : "疾风同先手对方翼系优先";
        if (state.MyActive is not { Died: false, OwnPanelSpeed: > 0 } mine || state.RivalActive is not { Died: false } rival ||
            Maximum(rival, catalog) is not int maximum) return null;
        if (state.ForcedMineFirst is bool first) return first ? "强制我方先动" : "强制对方先动";
        var own = InField(state,catalog,mine,mine.OwnPanelSpeed.Value);
        var other = InField(state,catalog,rival,maximum);
        string order = state.Weather.ActiveId == 7 ? "梦境反序，复核实际顺序" :
            own.Low > other.High ? "常规我方有抢先优势" :
            own.Low != own.High || other.Low != other.High ? "形态或血脉未定，分支判断" :
            own.Low == other.Low ? "对方满速可同速，未满可抢先" : "对方满速可先动，实际配速未知";
        return $"同先手时我方约{own}，敌满速估{other}，{order}，另查速度修正";
    }

    internal static BattlePetSpeeds FromBattle(BattleState state, CombatCatalog? catalog)
    {
        ushort? ownPanel = state.MyActive?.OwnPanelSpeed;
        var rival = state.RivalActive;
        if (rival == null || catalog?.Spirit(rival.Id)?.Stats.Spd is not double speciesSpeed || speciesSpeed <= 0)
            return new(ownPanel, null, null);

        double neutral = speciesSpeed * 2 + 36 + 63;
        return new(ownPanel, neutral, FullSpeed(speciesSpeed));
    }
}
