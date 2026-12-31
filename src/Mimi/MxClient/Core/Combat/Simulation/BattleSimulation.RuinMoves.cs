using System;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void RuinMove(SpiritState p, SpiritState t, CombatSkill m, int enemy, bool miss)
    {
        if (miss) return;
        var cast = new MoveEffects(this, p, t, m, false);

        if (m.Id == 1102)
        {
            if (t.StageLockTurns == 0 && !t.ImmuneDebuff)
            {
                for (int stat = 0; stat < 5; stat++)
                    if (t.Stages[stat] > 0) t.Stages[stat] = 0;
            }
            cast.Hit();
            cast.Delete(2);
            return;
        }

        ref var actor = ref Fx(p).Ladder;
        ref var visit = ref actor.Visit;
        int openingPp = visit.RuinPp;
        Heal(p, p.MaxHp * (31 - actor.Ash) / 100);
        bool burned = !Element(t, 2) && !t.Buffs.Exists(b => b.Id == 3) && !RejectStatus(t, 3);
        if (burned) t.Buffs.Add(new BuffInfo(3, 1, 0));
        else visit.RuinPowerTurns = 4;

        Slot(t, enemy, -Math.Min(3, openingPp + 1));
        cast.Fixed(Math.Min(100, 50 + p.AbsorbingShield * 3 / 10));
        if (p.AbsorbingShield > 0)
        {
            for (int i = 0; i < p.SkillIds.Length; i++)
            {
                if (p.SkillIds[i] is 0 or 2690 || p.KnownPpAt(i) is not > 0) continue;
                cast.Refund(openingPp / 2);
                break;
            }
        }
        else
        {
            Shield(p, Math.Min(150, openingPp * 50));
        }

        int duration = (openingPp * 7 + 9) / 10;
        Heal(p, duration);
        visit.RuinNeutralTurns = duration;

        int slot = Array.IndexOf(p.SkillIds, (ushort)m.Id);
        if (slot >= 0) p.SetKnownPp(slot, (byte)(burned ? 1 : 0));
    }
}
