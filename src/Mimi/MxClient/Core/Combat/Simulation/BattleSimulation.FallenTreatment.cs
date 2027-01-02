namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void UseFallenTreatment(SpiritState p, SpiritState foe, bool first)
    {
        TransferFallenDebuffs(p, foe);
        if (!first) return;
        Fx(p).FallenTreatment = true;
        if (State.CombatType != 2) Fx(p).ReverseIncoming = 1;
    }

    private void FinishFallenTreatment(SpiritState p, SpiritState foe)
    {
        ref var fx = ref Fx(p);
        if (!fx.FallenTreatment) return;
        fx.FallenTreatment = false;
        if (State.CombatType != 2) fx.ReverseIncoming = 0;
        if (!p.Died) TransferFallenDebuffs(p, foe);
    }

    private void TransferFallenDebuffs(SpiritState p, SpiritState foe)
    {
        for (int i = 0; i < p.Stages.Length; i++)
            if (p.Stages[i] < 0) TransferFallenStage(p, foe, i, p.Stages[i]);
        foreach (var buff in p.Buffs) ApplyFallenAilment(foe, buff, Fx(p).DeepSleep);
        if (Fx(p).Paralyzed && !p.Buffs.Exists(b => b.Id == 2)) ApplyFallenAilment(foe, new(2, 1, 0));
        if (Fx(p).Confused > 0 && !p.Buffs.Exists(b => b.Id is 7 or 11)) ApplyFallenAilment(foe, new(7, 1, 0));
        ClearAbnormal(p);
    }

    private void TransferFallenStage(SpiritState p, SpiritState foe, int i, int stage)
    {
        p.Stages[i] = 0;
        if (!foe.Died && !foe.ImmuneDebuff && foe.StageLockTurns == 0) Up(foe, i, stage);
    }

    private bool TryTransferFallenAilment(SpiritState p, byte status, bool deepSleep=false)
    {
        if (!Fx(p).FallenTreatment) return false;
        ApplyFallenAilment(p == Mine ? Rival : Mine, new(status, 1, 0),deepSleep);
        return true;
    }

    private void ApplyFallenAilment(SpiritState foe, BuffInfo buff, bool deepSleep=false)
    {
        if (foe.Died) return;
        if (buff.Id == BindRules.Status)
        {
            Bind(foe);
            return;
        }
        if (RejectStatus(foe, buff.Id,deepSleep)) return;
        if (HardControl.IsHard(buff.Id)) Stop(foe, buff.Id,deepSleep);
        else if (buff.Id == 2) Fx(foe).Paralyzed = true;
        else if (buff.Id is 7 or 11) Fx(foe).Confused = 1;
        else if (!foe.Buffs.Exists(b => b.Id == buff.Id)) foe.Buffs.Add(buff);
    }
}
