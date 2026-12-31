using System;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private int Colors(bool side,bool livingOnly=false)
    {
        int count=0;
        foreach(var q in Team(side))
            if(Fx(q).Painted && (!livingOnly || !q.Died)) count++;
        return count;
    }

    private static int Energy(SpiritState p) =>
        Array.IndexOf(p.SkillIds,(ushort)3748) is >=0 and var slot ? p.KnownPpAt(slot)??0 : 0;

    private void AddEnergy(SpiritState p)
    {
        int slot=Array.IndexOf(p.SkillIds,(ushort)3748);
        if(slot>=0 && p.KnownPpAt(slot)!=null) Change(p,slot,1);
    }

    private void Supply(SpiritState pet,int percent,int flat=0)
    {
        for(int i=0;i<4;i++)
        {
            ushort id=pet.SkillIds[i];
            if(id==0 || pet.KnownPpAt(i) is not byte before || catalog.Skill(id) is not {} skill) continue;
            Slot(pet,id,flat+(percent*skill.PpMax+99)/100);
            if(before==0 && pet.KnownPpAt(i)>0)
            {
                ref var fx=ref Fx(pet);
                fx.Supplied|=1<<i;
                fx.SuppliedAt=turn;
            }
        }
    }

    private void FinishPainting(bool mine,SpiritState artist,SpiritState target,CombatSkill move)
    {
        int count=Colors(!mine);
        if(move.DamageType is 1 or 2)
        {
            if(count<3 && !Fx(target).Painted)
            {
                Fx(target).Painted=true;
                count++;
            }
            if(Fx(target).Painted) AddEnergy(artist);
        }
        foreach(var ally in Team(mine))
            if(ally!=artist) Heal(ally,80);
        if(!artist.Died) artist.Hp=(ushort)Math.Min(artist.MaxHp,artist.Hp+count);
    }
}
