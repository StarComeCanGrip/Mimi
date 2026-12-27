using System.Collections;

sealed partial class RoundChecks
{
    private const uint Player = 10000001;
    private const uint Rival = 10000002;
    private const ushort InitialHp = 100;
    private const ushort DamagedHp = 70;
    private const long ReportTime = 10_000;

    private void CheckLateReport()
    {
        var battle = NewBattle();
        ExpectEqual("new report accepted", true, Receive(battle, PipelineReport(3, complete: true)));
        ExpectEqual("settled round", 3u, Get(battle.Model, "Round"));
        ExpectEqual("stale report rejected", false, Receive(battle,
            PipelineReport(2, complete: true, Damage(Rival, 0))));
        ExpectBattle(battle, 3, InitialHp, InitialHp);
    }

    private void CheckPendingMerge()
    {
        var battle = NewBattle();
        QueueKnockout(battle);
        ExpectEqual("report older than pending round rejected", false, Receive(battle,
            PipelineReport(1, complete: true)));
        ExpectBattle(battle, 0, InitialHp, InitialHp);

        ExpectEqual("same-round partial follow-up accepted", true, Receive(battle,
            PipelineReport(2, complete: false, Damage(Rival, 0))));
        ExpectBattle(battle, 0, InitialHp, InitialHp);

        ExpectEqual("same-round completion accepted", true, Receive(battle,
            PipelineReport(2, complete: true, Damage(Rival, 0))));
        ExpectBattle(battle, 2, DamagedHp, 0);
    }

    private void CheckReadyFlush()
    {
        var battle = NewBattle();
        QueueKnockout(battle);
        ExpectEqual("Ready reports a change", true, Ready(battle));
        ExpectBattle(battle, 2, DamagedHp, 0);
        ExpectEqual("previous round remains stale", false, Receive(battle, PipelineReport(1, complete: true)));
    }

    private void CheckStartReset()
    {
        var battle = NewBattle();
        QueueKnockout(battle);
        Start(battle);
        Ready(battle);
        ExpectBattle(battle, 0, InitialHp, InitialHp);
        ExpectEqual("new battle accepts an earlier round", true, Receive(battle, PipelineReport(1, complete: true)));
        ExpectBattle(battle, 1, InitialHp, InitialHp);
    }

    private void QueueKnockout(PipelineBattle battle)
    {
        ExpectEqual("partial knockout accepted", true, Receive(battle,
            PipelineReport(2, complete: false, Damage(Player, DamagedHp), Damage(Rival, 0))));
        ExpectBattle(battle, 0, InitialHp, InitialHp);
    }

    private PipelineBattle NewBattle(bool withReserves = false)
    {
        var model = Activator.CreateInstance(CombatType("CombatModel"))!;
        var rules = Activator.CreateInstance(CombatType("CombatRules"), model)!;
        var broadcast = Activator.CreateInstance(CombatType("BattleBroadcast"))!;
        var battle = new PipelineBattle(model, rules, broadcast);
        Start(battle, withReserves);
        return battle;
    }

    private void Start(PipelineBattle battle, bool withReserves = false)
    {
        var opening = Payload("StartResponse", "CombatType", (byte)1);
        Set(opening, "CanCombat", (byte)1);
        AddLead(Get(opening, "MyInfo"), Player, 1);
        AddLead(Get(opening, "RivalInfo"), Rival, 2);
        if (withReserves)
        {
            AddSpirit(Get(opening, "MyInfo"), 3, 2);
            AddSpirit(Get(opening, "RivalInfo"), 4, 2);
        }
        CombatType("CombatRound").GetMethod("Start", StaticMethods)!
            .Invoke(null, [battle.Model, battle.Rules, battle.Broadcast, opening, null]);
    }

    private void AddLead(object side, uint owner, uint spiritId)
    {
        Set(side, "Id", owner);
        Set(side, "CIndex", (byte)1);
        AddSpirit(side, spiritId, 1);
    }

    private void AddSpirit(object side, uint spiritId, int index)
    {
        var spirit = Payload("SpiritInfo", "Id", spiritId);
        Set(spirit, "Index", index);
        Set(spirit, "CurHp", InitialHp);
        Set(spirit, "MaxHp", InitialHp);
        ((IList)Get(side, "Spirits")).Add(spirit);
    }

    private object Damage(uint target, ushort hpLeft)
    {
        uint attacker = target == Player ? Rival : Player;
        var attack = Payload("AttackResInfo", "SkillId", 101u);
        Set(attack, "SkillType", (byte)1);
        Set(attack, "OffenseId", attacker);
        Set(attack, "OffenseIndex", (byte)1);
        Set(attack, "DefenseId", target);
        Set(attack, "DefenseIndex", (byte)1);
        Set(attack, "IsHurt", true);
        var effect = Payload("AttackAffect", "Id", target);
        Set(effect, "Index", (byte)1);
        Set(effect, "HpVar", Activator.CreateInstance(CombatType("HpVar"),
            (byte)1, (short)(hpLeft - InitialHp), hpLeft)!);
        ((IList)Get(attack, "AttackAffects")).Add(effect);
        return Block(1, "Attack", attack);
    }

    private object PipelineReport(uint round, bool complete, params object[] blocks)
    {
        var report = Result(round, blocks);
        Set(report, "Spirit0Uid", Player);
        Set(report, "Spirit1Uid", Rival);
        if (complete)
        {
            Set(report, "CombatResInfo", Payload("CombatResultInfo", "CanCombat", (byte)1));
        }

        return report;
    }

    private bool Receive(PipelineBattle battle, object report)
    {
        var receive = FindMethod(CombatType("CombatRound"), StaticMethods, "ReceiveReport", "f3hgBfBRxt0",
            battle.Model.GetType(), battle.Rules.GetType(), battle.Broadcast.GetType(), report.GetType(),
            CombatType("CombatCatalog"), typeof(Action<string>), typeof(long?));
        return (bool)receive.Invoke(null, [battle.Model, battle.Rules, battle.Broadcast, report, null, null, ReportTime])!;
    }

    private bool Ready(PipelineBattle battle) =>
        (bool)CombatType("CombatRound").GetMethod("Ready", StaticMethods)!
            .Invoke(null, [battle.Model, battle.Rules, battle.Broadcast, null, ReportTime + 100])!;

    private static void ExpectBattle(PipelineBattle battle, uint round, ushort playerHp, ushort rivalHp)
    {
        ExpectEqual("model round", round, Get(battle.Model, "Round"));
        ExpectEqual("player HP", playerHp, Get(((IList)Get(battle.Model, "MySpirits"))[0]!, "Hp"));
        ExpectEqual("rival HP", rivalHp, Get(((IList)Get(battle.Model, "RivalSpirits"))[0]!, "Hp"));
    }

    private sealed record PipelineBattle(object Model, object Rules, object Broadcast);
}
