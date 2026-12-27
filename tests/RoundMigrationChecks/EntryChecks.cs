using System.Collections;
using System.Reflection;

sealed partial class RoundChecks
{
    private const string PlayerEntry = "\u6211\u65B91\u5BA0\u5207\u6362\u4E3A2\u5BA0";
    private const string RivalEntry = "\u5BF9\u65B9\u53EC\u55242\u5BA0";

    private void CheckRepeatedEntry()
    {
        var battle = NewBattle(withReserves: true);
        Set(battle.Broadcast, "ShowExtras", true);
        Switch(battle, Player, 1, 2);
        Switch(battle, Player, 1, 2);
        ExpectActiveSlots(battle, 2, 1);
        Ready(battle);
        Ready(battle);
        ExpectEqual("Ready leaves the report round at zero", 0u, Get(battle.Model, "Round"));
        ExpectEqual("entry before settlement", 0, EntryCount(battle, PlayerEntry));

        // A round jump flushes the deferred entry even without a matching switch block.
        Receive(battle, PipelineReport(2, complete: true));
        ExpectEqual("first entry after round jump", 1, EntryCount(battle, PlayerEntry));
        Receive(battle, PipelineReport(2, complete: true));
        Ready(battle);
        ExpectEqual("entry after replay and Ready", 1, EntryCount(battle, PlayerEntry));

        Switch(battle, Player, 2, 1);
        Switch(battle, Player, 1, 2);
        Receive(battle, PipelineReport(4, complete: true));
        ExpectEqual("same transition in a later round", 2, EntryCount(battle, PlayerEntry));
        ExpectActiveSlots(battle, 2, 1);
    }

    private void CheckKnockoutEntry()
    {
        var battle = NewBattle(withReserves: true);
        Set(battle.Broadcast, "ShowExtras", true);
        QueueKnockout(battle);
        Switch(battle, Rival, 1, 2);
        ExpectBattle(battle, 2, DamagedHp, 0);
        ExpectActiveSlots(battle, 1, 2);
        ExpectEqual("replacement HP", InitialHp, Get(Get(battle.Model, "RivalActive"), "Hp"));
        ExpectEqual("immediate replacement announcement", 1, EntryCount(battle, RivalEntry));
        Ready(battle);
        Ready(battle);
        ExpectEqual("replacement announcement after repeated Ready", 1, EntryCount(battle, RivalEntry));
        ExpectBattle(battle, 2, DamagedHp, 0);
    }

    private void CheckEntryReset()
    {
        var battle = NewBattle(withReserves: true);
        Set(battle.Broadcast, "ShowExtras", true);
        Switch(battle, Player, 1, 2);
        Start(battle, withReserves: true);
        ExpectActiveSlots(battle, 1, 1);
        Ready(battle);
        Receive(battle, PipelineReport(2, complete: true));
        ExpectEqual("old deferred entry after restart", 0, EntryCount(battle, PlayerEntry));

        Start(battle, withReserves: true);
        Switch(battle, Player, 1, 2);
        Receive(battle, PipelineReport(2, complete: true));
        ExpectEqual("new entry at reused round", 1, EntryCount(battle, PlayerEntry));
        ExpectActiveSlots(battle, 2, 1);
    }

    private void Switch(PipelineBattle battle, uint owner, byte oldIndex, byte newIndex)
    {
        var change = Payload("ReplaceSpirit", "Id", owner);
        Set(change, "OldIndex", oldIndex);
        Set(change, "NewIndex", newIndex);
        Set(change, "CanCombat", (byte)1);
        CombatType("CombatRound").GetMethod("Switch", BindingFlags.Public | BindingFlags.Static)!
            .Invoke(null, [battle.Model, battle.Rules, battle.Broadcast, change, null, ReportTime + 50]);
    }

    private static int EntryCount(PipelineBattle battle, string prefix) =>
        ((IEnumerable)Get(battle.Broadcast, "Lines")).Cast<string>()
            .Count(line => line.Contains(prefix, StringComparison.Ordinal));

    private static void ExpectActiveSlots(PipelineBattle battle, int player, int rival)
    {
        ExpectEqual("player active slot", player, Get(battle.Model, "MyActiveIndex"));
        ExpectEqual("rival active slot", rival, Get(battle.Model, "RivalActiveIndex"));
    }
}
