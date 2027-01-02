using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void SoulWing(SpiritState p,SpiritState t)
    {
        Heal(p,p.MaxHp*3/10);
        if(State.CombatType==2 || p.Died)return;
        int delta=p.Hp-t.Hp;
        if(delta>=0)
        {
            Damage(p,delta,self:true);
            if(!p.Died){p.Shield=Math.Min(400,delta*12/10);Fx(p).SoulShield=2;}
        }
        else {Heal(p,-delta);Fx(p).SoulReduction=2;}
    }

    private static int LeastCharge(SpiritState p,int except=0)
    {
        int choice=-1;
        for(int i=0;i<4;i++)
            if(p.SkillIds[i]!=0 && p.SkillIds[i]!=except &&
                (choice<0 || p.KnownPpAt(i)<p.KnownPpAt(choice)))choice=i;
        return choice<0?0:p.SkillIds[choice];
    }

    private void BattlefieldPulse(SpiritState p,SpiritState t)
    {
        ref var a=ref Fx(p);
        if(a.Battlefield==1)
        {
            Heal(p,p.MaxHp*3/10);
            Slot(p,LeastCharge(p,2123),2);
        }
        if(a.Battlefield==2)Damage(t,50*a.War);
    }

    private void ReserveMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss)
    {
        ref var a=ref Fx(p);ref var b=ref Fx(t);
        int id=(int)m.Id,max=p.MaxHp,lost=max-p.Hp;
        bool mine=p==Mine;
        bool env=BloodRules.IsEnvironment(Field,catalog);
        bool weather=Field is not (0 or 21 or 100) && !env;
        var cast=new MoveEffects(this,p,t,m,miss);
        int n;
        switch(id)
        {
            case 1330:
                Guard(p,m.Id,2,false);p.Shield=max*35/100;
                cast.Repeat(1);
                // Prior only: 8/16 single, 6/16 double and 2/16 triple boosts.
                // Rotate the two surplus single rolls across slots by natural round.
                int draw=LeagueRoll(mine,16);
                int mask=draw<8?1<<((draw+(int)State.Round)%3):draw<14?7^(1<<(draw%3)):7;
                if((mask&1)!=0)Up(p,2);
                if((mask&2)!=0)Up(p,3);
                if((mask&4)!=0)Heal(p,max/5);
                break;
            case 1814:
                cast.Protect(4);Heal(p,lost*8/10);Summon(6,6);
                if(env)Up(p,4);else if(Field==6||weather)OtherPp(p,id,1);
                break;
            case 1813:
                if(miss)break;
                OtherPp(t,0,-2);
                if(weather){n=Stat(p,0)/5;Bench(!mine,n);Heal(p,n);}
                if(env)Damage(t,Math.Min(999,(int)(.15*t.MaxHp+.4*lost+.65*Math.Max(0,Boosted(p,4)-Boosted(t,4))+25+25*line.Roll)));
                cast.Hit();break;
            case 2250:
                ClearAbnormal(p);Guard(p,m.Id,5,false);Summon(6,5);break;
            case 2249:
                if(miss)break;
                if(RejectStatus(t,8)){Heal(p,max*(10*p.Hp<3*max?3:2)/10);OtherPp(p,id,1);}
                else Stop(t,8);
                if(t.Buffs.Count>0 && Positive(t)>0)Damage(t,999);
                cast.Hit();break;
            case 2251:
                n=0;
                if(first)a.PhysicalCover=true;
                else
                {
                    n=Math.Min(80,10*(p.Stages.Count(x=>x<0)+Negative(p)));
                    for(int i=0;i<7;i++)p.Stages[i]=Math.Max(0,p.Stages[i]);
                }
                var others=Team(!mine).Where(q=>q!=t && !q.Died);
                if(t.Hp*2>=t.MaxHp)Damage(t,20*others.Count());
                else if(others.MaxBy(q=>q.Hp) is {} high)high.Hp=(ushort)Math.Max(1,high.Hp-high.MaxHp*3/10);
                cast.Hit(n);break;
            case 1843:
                if(first)
                {
                    a.Transfer=true;
                    TransferAilments(p,t);
                    for(int i=0;i<7;i++)a.SavedNegatives|=Math.Max(0,-p.Stages[i])<<(3*i);
                }
                else Damage(t,a.LastHit);
                break;
            case 2123:
                a.WindDodge=first;
                a.Battlefield=(int)(State.Round%3)+1;
                if(a.Battlefield==2)a.War=Math.Max(1,a.War);
                if(a.Battlefield==3)a.DryField=true;
                break;
            case 2121:
                cast.Protect(5,true);Heal(p,max/2);
                if(a.Battlefield==1)
                {
                    Up(p,4);
                    if(first)a.Thorns=true;else Damage(t,Math.Min(300,a.LastPower/2));
                }
                if(a.Battlefield==2)
                {
                    Up(p,0);
                    if(AdviceField.CanSummon(Field,8,catalog))Summon(8,5);else Up(p,0);
                }
                if(a.Battlefield==3)Damage(t,Math.Min(300,lost/2));
                break;
            case 2120:
                if(!RejectStatus(t,8))Stop(t,8);
                if(!t.ImmuneDebuff && t.StageLockTurns==0)Up(t,Boosted(t,2)>Boosted(t,0)?2:0,-1);
                a.Critical=Bad(t)==0;
                cast.Hit();break;
            case 2122:
                if(RejectStatus(t,6)||Element(t,8)||t.Buffs.Any(x=>x.Id==6))p.Shield=Stat(p,1);
                else t.Buffs.Add(new BuffInfo(6,1,0));
                if(a.Battlefield==1)
                    foreach(var q in Team(mine))if(q!=p && 2*q.Hp<q.MaxHp)Heal(q,q.MaxHp/5);
                if(a.Battlefield==2){a.War=Math.Min(3,a.War+1);if(t.Hp<200)Damage(t,9999);}
                if(a.Battlefield==3)Slot(t,LeastCharge(t),-3);
                cast.Hit();break;
            case 2144:
                cast.Protect(5);break;
            case 2145:
                bool failed=!AdviceField.CanSummon(Field,13,catalog);
                Summon(13,6);
                bool advantage=Positive(p)-Negative(p)>=Positive(t)-Negative(t);
                if(!advantage)
                {
                    if(RejectStatus(t,8))Damage(t,Math.Min(300,(t.MaxHp-t.Hp)/2));else Stop(t,8);
                }
                n=cast.Hit();
                if(failed)Heal(p,n/2);
                if(advantage){Heal(p,n/2);if(first)b.Reverse=true;}
                break;
            case 2146:
                if(!Curse(t)){Damage(t,Math.Min(State.CombatType==2?200:int.MaxValue,t.Hp/5));OtherPp(p,id,1);}
                if(miss)break;
                if(p.Hp>=t.Hp)
                {
                    n=Positive(p)+Negative(p);
                    if(!Clear(p,true,true))n=0;
                    Damage(t,Math.Min(200,50*n+p.Shield/2));
                }
                else {OtherPp(t,0,-2);if(enemy>0)b.RepeatMove=enemy;}
                cast.Hit();break;
        }
    }

    private void TransferAilments(SpiritState p,SpiritState t)
    {
        foreach(var status in p.Buffs)
        {
            if(RejectStatus(t,status.Id,Fx(p).DeepSleep))continue;
            if(HardControl.IsHard(status.Id))Stop(t,status.Id,Fx(p).DeepSleep);
            else if(status.Id==13)Bind(t);
            else t.Buffs.Add(status);
        }
        ClearAbnormal(p);
    }

    private void FinishTransfer(SpiritState p,SpiritState t)
    {
        TransferAilments(p,t);
        for(int i=0;i<7;i++)
        {
            int before=-((Fx(p).SavedNegatives>>(3*i))&7);
            if(p.Stages[i]>=before)continue;
            if(!t.ImmuneDebuff && t.StageLockTurns==0)Up(t,i,p.Stages[i]-before);
            p.Stages[i]=before;
        }
        Fx(p).SavedNegatives=0;
    }
}
