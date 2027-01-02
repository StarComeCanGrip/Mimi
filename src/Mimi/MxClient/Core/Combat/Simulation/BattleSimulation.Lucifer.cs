using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // Kept on the pet's simulation slot. The bloodline and form survive switches,
    // unlike the guard, the corruption target and the effects applied to a victim.
    private struct LuciferState
    {
        internal bool Star, Sly, Seen, Fallen, NoDecay, ActedFirst, Lured, Delay;
        internal int Marks, LureTarget, LureMove, LureLeft, HealCut;
        internal uint DelayRound;
    }

    internal (bool Fallen,int Marks,bool Lured) LuciferOf(SpiritState pet)
    {
        ref var f=ref Fx(pet).Lucifer;
        return (f.Fallen,f.Marks,f.Lured);
    }

    private void EnterLucifer(SpiritState p,bool replay=false)
    {
        ref var f=ref Fx(p).Lucifer;
        if(!f.Star && !f.Sly)return;
        if(!f.Seen)
        {
            f.Seen=true;
            if(f.Star)
            {
                f.Marks=0;
                if(!replay)p.Shield=p.MaxHp;
            }
            else if(f.Sly)
            {
                f.Marks=3;
                if(!replay)Heal(p,3);
            }
        }
        else if(f.Fallen && f.Marks==0)GainSly(p,replay);
    }

    private void GainSly(SpiritState p,bool replay=false)
    {
        ref var f=ref Fx(p).Lucifer;
        if(!f.Sly || f.Marks==3 || !replay && p.Died)return;
        f.Marks++;
        if(f.Star) f.Fallen=true;
        if(!replay)
        {
            Heal(p,f.Marks);
            log?.Add($"狡黠{f.Marks}/3"+(f.Fallen?"·堕落":""));
        }
    }

    private void LeaveLucifer(SpiritState p,SpiritState other)
    {
        ref var f=ref Fx(p).Lucifer;
        f.ActedFirst=f.Lured=f.Delay=false;
        f.HealCut=f.LureLeft=0;
        Fx(other).Lucifer.LureLeft=0;
        Fx(other).Lucifer.Delay=false;
    }

    private void ContinueLure(bool mine,SpiritState p,SpiritState t,int reply)
    {
        ref var f=ref Fx(p).Lucifer;
        if(f.LureTarget!=t.Index){f.LureLeft=0;return;}
        f.LureLeft--;
        if(f.LureMove>0 && reply==f.LureMove && !Fx(t).Duel.Repeat && t.Eagle?.Continuing(State.Round)!=true)
        {
            f.LureLeft=0;
            Fx(t).Lucifer.Lured=true;
            Heal(t,40+t.MaxHp*3/10);
            OtherPp(t,0,-2);
            Summon(5,6);
            OtherPp(p,3670,2);
            log?.Add("腐化蛊惑成功");
            return;
        }
        int damage=40;
        foreach(bool side in new[]{true,false})
        foreach(var q in Team(side))
        {
            if(Element(q,16)||Element(q,18))damage+=20;
            if(side!=mine && q!=t && q.Died)damage+=15;
        }
        Damage(t,Math.Min(150,damage));
        // 追伤按加魔攻之前的正强计算，影响瘴满雾的动态减伤。
        if(p.StageLockTurns==0)Up(p,2);
    }

    private int PowerRelation(SpiritState p,SpiritState target,CombatSkill move,int property,int field,int newMark=0,bool? actorCharmed=null)
    {
        if(Has(target,1460) || ladder && Fx(target).Ladder.Visit.Forest>0)return 0;
        if(ladder && !AttrChart.IsGod(move.Property) &&
            (Fx(p).Ladder.Visit.RuinNeutralTurns>0 || Fx(target).Ladder.Visit.RuinNeutralTurns>0))return 0;
        ref var a=ref Fx(p).Lucifer;
        ref var b=ref Fx(target).Lucifer;
        bool active=Fx(p).LastSkill==move.Id && !Fx(p).Duel.Repeat;
        if(active && (a.Star && !a.Fallen && Has(p,3669) && Element(target,16) ||
            b.Star && !b.Fallen && Has(target,3669) && Element(p,16)))return 1;
        if(move.Id==3672 && field==5 && a.Fallen)property=16;
        int changed=JanNormalDefendingType(target);
        int relation=changed!=0 ? BattleMatchup.Relation(property,changed,
            catalog.Spirit(target.Id)?.Features is [_,var secondary,..]?secondary:null,field,false) :
            BattleMatchup.Relation(property,catalog.Spirit(target.Id),field,p.Id==Salem && Talent(p,118));
        relation=JanNormalPowerRelation(p,target,move,relation,property,field);
        relation=JanStoneRelation(p,target,(int)move.Id,relation);
        if(active && a.Fallen && Has(p,3669) && Element(target,18))relation=1;
        if(Fx(p).NeutralAttack || Has(target,2343))relation=0;
        if(active && !Fx(p).Ladder.Visit.Follow && Has(p,3817))
            relation=VeilRules.PrisonRelation(relation,VeilRules.Marks(p)|newMark,true);
        if(ladder)
        {
            if(Has(target,1852) || Talent(target,78) && Fx(p).Ladder.Embedded>=2)return 0;
            relation=PrismRelation(p,target,relation,property);
            if(Fx(p).Ladder.Visit.Full && relation<0)relation=1;
        }
        return SalemRelation(p,target,WuRelation(p,move,a.Lured?Math.Min(-1,relation):relation),actorCharmed);
    }

    private int SlyDamage(SpiritState t,int amount,int relation)
    {
        ref var b=ref Fx(t).Lucifer;
        if(relation<0)GainSly(t);
        if(relation==0 && b.Sly && b.ActedFirst)amount=Math.Max(1,amount/2);
        if(relation>0)
        {
            if(b.Star && Has(t,3669))amount=Math.Max(1,amount*3/4);
            if(b.Sly && b.Marks>0 && amount-t.Shield>100)
            {
                b.Marks--;
                amount=BattleDamageCalculator.CapAfterShield(amount,t.Shield,100);
            }
        }
        return amount;
    }

    private void AfterSlyPower(SpiritState p,int relation)
    {
        if(relation<0)GainSly(p);
        if(relation<=0 || !Fx(p).Lucifer.Star || !Has(p,3669) || p.Died)return;
        for(int i=0;i<4;i++)
            if(p.SkillIds[i]!=0 && p.KnownPpAt(i)==0)Change(p,i,1);
    }
}
