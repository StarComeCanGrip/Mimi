using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private struct MedeaState
    {
        internal int NextShield, TeamPower;
        internal bool UsedFarewell;
        internal bool? PhysicalHint;
    }

    private bool MedeaPhysicalDefense(SpiritState pet)
    {
        // 223359 R54 黯月凝风回复398后自扣1，后续威力按魔攻、魔防结算。
        // 只使用已结算的提示，实测双防优先，不能用本回合末血量反推。
        if(pet.OwnStats is not {Defense:>0,MagicDefense:>0} &&
            Fx(pet).Medea.PhysicalHint is bool known)return known;
        var panel=Fx(pet).Panel;
        return panel.Defense>=panel.Resist;
    }

    // R48/50/54 agree at about 475–476 magic: 166 group healing at 35%
    // and 142 splash at 30%, converted to healing by Pandora. Use the
    // equipped panel before applying stages.
    private int MedeaBaseMagic(SpiritState pet) => Fx(pet).Panel.Magic;

    // 都比较含装备和守护兽、不计强化的能力值。
    private int FarewellPower(SpiritState caster) =>
        Fx(caster).Panel.Defense>=Fx(caster).Panel.Resist ? -12 : 12;

    private double FarewellMultiplier(SpiritState attacker,SpiritState defender)
    {
        double factor=1;
        if(Fx(attacker).Medea.TeamPower>0 && Fx(attacker).Ladder.BlessThrough<=State.Round)
            factor*=1.12;
        if(Fx(defender).Medea.TeamPower<0 && TeamPowerRetained(defender)==10000)
            factor*=.88;
        return factor;
    }

    private void MedeaEntry(bool mine, SpiritState next)
    {
        foreach (var ally in Team(mine))
        {
            ref int pending = ref Fx(ally).Medea.NextShield;
            if (pending == 0) continue;
            if (next != ally) Shield(next, pending);
            pending = 0;
        }
    }

    private void RestoreMedeaHistory(SimEvent? history)
    {
        for (int side=0; side<2; side++)
        {
            bool mine=side==0;
            foreach (var p in Team(mine).Where(q=>MedeaMechanics.IsMedea(q.Id) || q.SkillIds.Contains((ushort)2647)))
            {
                ref var state=ref Fx(p).Medea;
                SimEvent? earliestFarewell=null;
                SimEvent? freshEntry=null;
                bool stillWaiting=true;
                bool afterEntry=false;
                int marks=0;
                for (var ev=history; ev!=null; ev=ev.Previous)
                {
                    // 204024 R15 补位、223359 R57 后手主动换宠均未显示传盾。
                    // 仅在刚进场且没有后续动作时补上，不能覆盖已有盾或重复发盾。
                    if (!afterEntry && ev.Move<0 && ev.Mine==mine && ev.Actor==p.Index &&
                        ev.Round>=State.Round && -ev.Move==Lead(mine).Index)
                        freshEntry=ev;
                    if (ev.Move!=0) afterEntry=true;
                    if (ev.Mine!=mine || ev.Follow) continue;
                    if (ev.Move<0 && ev!=freshEntry) stillWaiting=false;
                    if (ev.Actor!=p.Index || ev.Missed && ev.Move!=2648) continue;
                    if (ev.Move==2646)state.PhysicalHint??=ev.Receipt?.MedeaPhysical;
                    if (ev.Move==2648) marks+=ev.MedeaDrainGain;
                    if (ev.Move!=2647) continue;
                    if (stillWaiting && ev.EarlierOpponentCast()==null && ev.MedeaFarewellHeal is >0 and var heal)
                    {
                        int amount=Math.Min(240,heal);
                        if (freshEntry==null) state.NextShield=amount;
                        else if (Lead(mine).AbsorbingShield==0) Shield(Lead(mine),amount);
                    }
                    stillWaiting=false;
                    earliestFarewell=ev;
                }
                if (!p.Died && p.MedeaMarks==0) p.MedeaMarks=marks;
                if (earliestFarewell==null) continue;
                state.UsedFarewell=true;
                if (earliestFarewell.MedeaFarewellPp is 0 or 1)
                    foreach (var q in Team(mine)) Fx(q).Medea.TeamPower=FarewellPower(p);
            }
        }
    }

    private void MedeaMove(SpiritState p, SpiritState t, bool mine, CombatSkill move, int enemy, bool miss, bool first)
    {
        var team = Team(mine);
        var reserves = team.Where(q => q != p && !q.Died);
        var cast = new MoveEffects(this, p, t, move, miss);
        ref var state = ref Fx(p).Medea;
        switch (move.Id)
        {
            case 2646:
            {
                Heal(p, Math.Min(600, p.MaxHp * 60 / 100));
                Cleanse(p);
                // 先确定低于半血的存活队友，第一段群疗越过半血也不能丢掉额外回复。
                var injured=reserves.Where(q=>2*q.Hp<q.MaxHp).ToArray();
                cast.HealTeam(MedeaBaseMagic(p) * 35 / 100);
                int extra=50*injured.Length;
                if(extra>0)Bench(!mine,extra);
                foreach(var ally in injured)Heal(ally,extra);
                // 13:06 R56 雾影灵仙 308→519，基础群疗和低血加疗均先于新瘴气的减疗。
                Summon(8,6);
                Guard(p,2646,6,false);
                if (MedeaPhysicalDefense(p)) Heal(p, 1);
                else Damage(p, 1, self: true);
                break;
            }
            case 2647:
            {
                cast.Protect(3);
                int restored = Heal(p, Math.Clamp((p.MaxHp - p.Hp) / 2, 150, 300));
                if(first)state.NextShield=Math.Min(240,restored);
                if (!first)
                {
                    Slot(t, Fx(t).LastActiveRound == State.Round + 1 ? Fx(t).LastActive : 0, -4);
                    cast.Fixed(restored);
                }
                // 204024 R13：扣费后剩 2 PP，目标是 654 上限的塞勒姆，而非 719 上限的阿努拉尼。
                int remaining=Math.Clamp(PpOf(p,2647),0,2);
                var ally = remaining==2 ? reserves.MinBy(q => q.MaxHp) : reserves.MinBy(q => q.Hp);
                if (ally != null)
                {
                    Heal(ally, ally.MaxHp * (2 + remaining) / 4);
                    for (int i = 0; i < ally.SkillIds.Length; i++)
                    {
                        int skill = ally.SkillIds[i];
                        if (catalog.Skill((uint)skill) is { } known && Refundable(skill))
                            Change(ally, i, (known.PpMax * (25 + 5 * remaining) + 99) / 100);
                    }
                    Up(ally, 0);
                    Up(ally, 0, -1);
                }
                if (!state.UsedFarewell && remaining<=1)
                {
                    int power=FarewellPower(p);
                    foreach (var q in team) Fx(q).Medea.TeamPower = power;
                    if (power<0) Heal(p, 12);
                    else cast.Fixed(12);
                }
                state.UsedFarewell = true;
                break;
            }
            case 2648:
                MedeaDrain(p, t, mine, cast, miss);
                break;
            case 2649:
                MedeaBlade(p, t, mine, move, enemy, miss, first);
                break;
        }
    }

    private void MedeaDrain(SpiritState p, SpiritState t, bool mine, MoveEffects cast, bool miss)
    {
        int allies = Team(mine).Count(q => q.Died);
        int fallen = allies + Team(!mine).Count(q => q.Died);
        if (MedeaMechanics.Backlash(p, fallen))
        {
            Damage(p, 1314, self: true);
            return;
        }

        var corpse = Team(mine).Where(q => q.Died)
            .Select(q => (Pet: q, Pp: MedeaMechanics.DrainablePp(q, catalog)))
            .Where(q => q.Pp.Remain > 0)
            .OrderByDescending(q => q.Pp.Remain).ThenBy(q => q.Pet.Index).FirstOrDefault();
        int gain = corpse.Pet == null ? 0 : corpse.Pp.Remain * 2 > corpse.Pp.Max ? 3 :
            corpse.Pp.Remain * 5 > corpse.Pp.Max ? 2 : 1;
        int ordinaryDelete = miss ? 0 : Math.Min(2, (fallen + 3) / 4);
        cast.Delete(Math.Min(3, ordinaryDelete + Math.Min(2, gain)));
        if (!miss)
        {
            cast.Fixed((p.MaxHp - p.Hp) * 35 / 100);
            cast.Fixed(Fx(p).LastHit * 4 / 10 + 25 * Empty(p));
        }
        int magic = MedeaBaseMagic(p);
        cast.HealTeam(Math.Min(p.MaxHp / 2, magic * (2 + allies) / 10));
        if (corpse.Pet == null) return;

        for (int i = 0; i < corpse.Pet.SkillIds.Length; i++)
        {
            int skill = corpse.Pet.SkillIds[i];
            if (skill != 0 && !PpImmunity.Contains((uint)skill) && !NonDeletableStore.Contains(skill))
                Change(corpse.Pet, i, -255);
        }
        OtherPp(p, 2648, Math.Min(2, gain));
        if (gain == 3 && Array.IndexOf(p.SkillIds, (ushort)2647) is >= 0 and var slot)
            Change(p, slot, 1, recycle: true);
        Bench(!mine, magic * Math.Min(3, 1 + allies) / 10);
        p.MedeaMarks += gain;
        Heal(p, gain);
    }

    private bool MedeaResistant(SpiritState t, byte status) =>
        status == 4 && Element(t, 6) || status is 1 or 8 && t.Id == 2399 ||
        AdviceControl.Immune(t, status, Field) || SalemImmune(t, status) || JadeImmune(t, status) ||
        WuStatusImmune(t, status) || JanImmune(t, status) || ladder && LadderImmuneWithoutCost(t, status);

    private void MedeaBlade(SpiritState p, SpiritState t, bool mine, CombatSkill move, int enemy, bool miss, bool first)
    {
        var roster = Team(mine).Concat(Team(!mine));
        int fallen = roster.Count(q => q.Died);
        if (MedeaMechanics.Backlash(p, fallen))
        {
            Power(p, t, move, 180 - move.PowerValue);
            Damage(p, 1314, self: true);
            return;
        }

        int raw = 0;
        if (!miss)
        {
            p.Stages[2] = Math.Min(1, p.Stages[2]);
            int basis = 180 + 20 * Math.Min(7, roster.Count(q => Element(q, 8)) + fallen);
            int gaps = 0;
            if (!Element(t, 8) && !t.Buffs.Any(b => b.Id == 6) && !RejectStatus(t, 6))
            {
                t.Buffs.Add(new BuffInfo(6, 1, 0));
                if (!MedeaResistant(t, 1)) gaps++;
                if (!MedeaResistant(t, 4)) gaps++;
                if (!MedeaResistant(t, 8)) gaps++;
                Slot(t, enemy, -2 * (1 + gaps));
            }
            // 缺抗加的是威力。血线和缺抗一起算，最后才向下取整。
            int power = (int)((long)basis * Math.Max(10 * t.Hp, 7 * t.MaxHp) * (3 + gaps) /
                Math.Max(1, 30 * t.MaxHp));
            raw = PowerRoll(p, t, move, power - move.PowerValue);
            ApplyPower(p, t, move, raw);
        }
        if (t.Died) return;
        if (t.Hp * 4 > t.MaxHp * 3) OtherPp(t, 0, -2);
        else if (t.Hp * 10 > t.MaxHp * 3)
        {
            Clear(t, force: true);
            // R52 潘多拉减伤后掉147，美狄亚回复78。群疗按减免前威力伤害，含施法者。
            if (raw > 0)
                foreach (var ally in Team(mine)) Heal(ally, raw * 35 / 100);
        }
        else if (first) Fx(t).Reverse = true;
    }
}
