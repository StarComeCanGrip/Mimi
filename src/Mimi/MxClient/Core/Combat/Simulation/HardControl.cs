namespace MxClient.Core.Combat;

internal static class HardControl
{
    internal const int Duration=4;
    internal static bool IsHard(byte id) => id is 1 or 4 or 8;
    // Under Mirage a sleep icon is pending until the opponent acts. A faster
    // cleanse is legal. Freeze and fear still deny the command immediately.
    internal static bool PendingSleep(BattleState state,SpiritState pet) =>
        state.Weather.ActiveId==19 && pet.Buffs.Exists(b=>b.Id==1) && !pet.Buffs.Exists(b=>b.Id is 4 or 8);
    internal static bool StopsCommand(BattleState state,SpiritState pet) => Active(pet) && !PendingSleep(state,pet);
    internal static bool Active(SpiritState pet) => pet.Buffs.Exists(b=>IsHard(b.Id));
}
