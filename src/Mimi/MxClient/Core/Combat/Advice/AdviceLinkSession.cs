using System;

namespace MxClient.Core.Combat;

// Enabled belongs to the window. Only the current live battle may receive actions.
internal sealed class AdviceLinkSession
{
    private (int Generation, DateTime Start)? _battle;
    internal bool Enabled { get; private set; }
    internal bool Linked => _battle.HasValue;

    internal void Arm()
    {
        _battle = null;
        Enabled = true;
    }

    internal void Stop()
    {
        Enabled = false;
        _battle = null;
    }

    internal bool SameBattle(BattleSnapshot snapshot) =>
        _battle == (snapshot.BroadcastGeneration, snapshot.State.StartedAt);

    internal bool Matches(BattleSnapshot snapshot) => snapshot.InBattle && snapshot.State.Finished == 0 && SameBattle(snapshot);

    internal void Observe(BattleSnapshot snapshot, bool current, bool allowed)
    {
        if (!Enabled) return;
        if (!allowed) { Stop(); return; }
        if (!current) return;
        _battle = snapshot.InBattle && snapshot.State.Finished == 0
            ? (snapshot.BroadcastGeneration, snapshot.State.StartedAt) : null;
    }
}
