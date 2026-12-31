using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private static bool MoonTalent(SpiritState p)=>p.Id==MoonSpecies && Talent(p,91);

    private int MoonBad(SpiritState p)
    {
        ref var f=ref Fx(p);
        int count=Bad(p);
        if(f.Confused>0 && !p.Buffs.Exists(x=>x.Id is 7 or 11))count++;
        if(f.Paralyzed && !p.Buffs.Exists(x=>x.Id==2))count++;
        return count;
    }

    private bool MoonAbnormal(SpiritState p)=>p.Buffs.Count!=0 || Fx(p).Confused>0 || Fx(p).Paralyzed;
    private bool MoonImmune(SpiritState p,byte status)=>
        status==9 && Carries(p,3378) ||
        MoonTalent(p) && BuffNames.IsControl(status) && (Fx(p).Ladder.Moon>0 || MoonAbnormal(p));

    // The displayed point per remaining mark and the inverted ailment ticks
    // ignore all healing multipliers and flat cuts.
    private static void MoonDisplayHeal(SpiritState p,int amount)
    {
        if(!p.Died && amount>0)p.Hp=(ushort)Math.Min(p.MaxHp,p.Hp+amount);
    }
    private bool SpendMoon(SpiritState p)
    {
        ref int moon=ref Fx(p).Ladder.Moon;
        if(moon<=0)return false;
        MoonDisplayHeal(p,--moon);
        return true;
    }

    private bool MoonConvert(SpiritState p,byte status)
    {
        if(!BuffNames.IsControl(status) || !Has(p,MoonOath))return false;
        ref var v=ref Fx(p).Ladder.Visit;
        if(v.MoonConverted || !SpendMoon(p))return false;
        v.MoonConverted=true;
        int draw=SkillRoll is int roll?roll%4:Sample(p==Mine,4,3378);
        byte replacement=draw switch {0=>3,1=>5,2=>6,_=>10};
        if(!p.Buffs.Exists(b=>b.Id==replacement))p.Buffs.Add(new BuffInfo(replacement,1,0));
        return true;
    }

    private void MoonPowerEnd(SpiritState p,SpiritState t)
    {
        ref var v=ref Fx(p).Ladder.Visit;
        v.MoonSolid=Math.Min(3,v.MoonSolid+1);
        for(int i=0;i<v.MoonSolid && !t.Died && !p.Died;i++)
            Damage(t,40+10*v.MoonBoost);
        v.MoonCut=Math.Min(5,v.MoonCut+1);
    }

    private void MoonRebirth(SpiritState p)
    {
        ref var a=ref Fx(p).Ladder;
        if(!p.Died || a.Revived || !MoonTalent(p))return;
        a.Revived=true;
        p.Hp=(ushort)Math.Min(p.MaxHp,200+50*a.Moon);
        if(!p.Buffs.Exists(x=>x.Id==10))p.Buffs.Add(new BuffInfo(10,1,0));
    }

    private double MoonRate(SpiritState p)
    {
        int dummy=100;
        return HealingMultiplier(p,ref dummy,applyField:Field!=8);
    }
}
