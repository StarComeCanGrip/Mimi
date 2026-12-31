using System;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void MoonMove(SpiritState p, SpiritState t, CombatSkill m, int enemy, bool first, bool miss)
    {
        if (miss) return;
        bool mine = p == Mine;
        ref var actor = ref Fx(p).Ladder;
        ref var visit = ref actor.Visit;
        ref var defender = ref Fx(t).Ladder.Visit;
        var cast = new MoveEffects(this, p, t, m, false);

        switch (m.Id)
        {
            case 3378:
            {
                int conditions = MoonBad(p);
                Heal(p, Math.Min(500, p.MaxHp / 2 + 50 * conditions));
                if (conditions > 0) OtherPp(p, 0, Math.Min(3, 1 + conditions / 2));
                Cleanse(p);
                actor.Moon = 5;
                RestoreMoonOath(p,7);
                CallField(p, 3, 7);
                break;
            }
            case 3379:
            {
                cast.Control(4);
                cast.Delete();
                visit.MoonPierce = MoonBad(p) > 0;
                if (p.Hp < t.Hp) defender.MoonHealCut = 3;

                int bonus = 0;
                bool extraHit = false;
                if (SpendMoon(p))
                {
                    CallField(p, 3, Math.Max(1, actor.Moon));
                    if (actor.Moon <= 2)
                    {
                        bonus = m.PowerValue;
                        extraHit = true;
                    }
                    if (actor.Moon <= 1)
                    {
                        cast.Delete();
                        defender.MoonHeavyCut = 2;
                    }
                }
                cast.Hit(bonus);
                visit.MoonPierce = false;
                if (extraHit) cast.Fixed(Math.Min(150, 50 + (t.MaxHp - t.Hp) * 15 / 100));
                break;
            }
            case 3380:
            {
                Slot(t, enemy, -3);
                Slot(p, p.SkillIds[0], 1);
                double healingRate = MoonRate(p);
                if (healingRate <= 0.70 + 1e-8 && t.AbsorbingShield > 0) t.Shield = 0;
                cast.Fixed(Math.Min(150, 40 + 25 * (MoonBad(p) + MoonBad(t))));

                int bonus = 0;
                if (!t.Died && p.Hp >= t.Hp)
                {
                    int inflicted = Damage(p, p.Hp * 15 / 100, self: true);
                    bonus = m.PowerValue * Math.Min(80, inflicted) / 100;
                }
                if (p.Died) break;

                int extra = 0;
                if (healingRate <= 0.80 + 1e-8)
                {
                    int missing = p.MaxHp - p.Hp;
                    int heal = Math.Min(180, missing * 3 / 10);
                    Heal(p, heal);
                    cast.HealTeam(heal);
                    extra = Math.Min(150, missing * 4 / 10);
                }
                if (healingRate <= 0.70 + 1e-8 && MoonBad(p) > 0)
                {
                    OtherPp(p, 0, 1);
                    Cleanse(p);
                }
                cast.Hit(bonus);
                if (extra > 0) cast.Fixed(extra);
                break;
            }
            case 3382:
            {
                int bonus = Math.Min(120, t.Hp / 10);
                int heal = p.Hp * 15 / 100;
                Heal(p, heal);
                cast.HealTeam(heal);
                if (actor.Moon > 0 && Field is not (0 or 3 or 21 or 100))
                {
                    SetField(0, 0);
                    if (SpendMoon(p)) Slot(p, Fx(p).Previous, 2);
                }
                cast.Hit(bonus);
                visit.MoonFast = true;
                if (first)
                {
                    visit.MoonFixedGuard = 30 + 10 * actor.Moon;
                }
                else if (MoonTalent(p))
                {
                    visit.MoonCut = Math.Min(5, visit.MoonCut + 1);
                    Heal(p, 10 * visit.MoonBoost);
                    cast.HealTeam(50);
                }
                break;
            }
        }
    }
}
