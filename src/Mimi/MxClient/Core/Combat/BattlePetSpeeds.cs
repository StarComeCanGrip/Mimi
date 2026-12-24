using System;

namespace MxClient.Core.Combat;

internal readonly record struct BattlePetSpeeds(ushort? OwnPanel, double? RivalNeutral, double? RivalMaximum)
{
    internal static BattlePetSpeeds FromBattle(BattleState state, CombatCatalog? catalog)
    {
        ushort? ownPanel = state.MyActive?.OwnPanelSpeed;
        var rival = state.RivalActive;
        if (rival == null || catalog?.Spirit(rival.Id)?.Stats.Spd is not double speciesSpeed || speciesSpeed <= 0)
            return new(ownPanel, null, null);

        double neutral = speciesSpeed * 2 + 36 + 63;
        return new(ownPanel, neutral, Math.Floor(neutral * 11 / 10));
    }
}
