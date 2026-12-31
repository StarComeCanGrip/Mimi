using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void InvertBad(SpiritState p)
    {
        if(p.StageLockTurns==0)for(int i=0;i<7;i++)p.Stages[i]=Math.Abs(p.Stages[i]);
    }
    private int LowestMove(SpiritState p,bool power=false)
    {
        int low=0;
        foreach(int x in p.SkillIds)
            if(x!=0 && (!power || Attack(x)) && (low==0 || PpOf(p,x)<PpOf(p,low)))low=x;
        return low;
    }
    private int StageTotal(SpiritState p)=>Positive(p)+Negative(p);
    private static void Ice(SpiritState p,int count)=>p.FrostPact=Math.Min(15,p.FrostPact+count);
    private void Blackout(SpiritState t,int enemy)
    {
        if(enemy<=0)return;
        Fx(t).Ladder.Visit.Blocked=enemy;
        Fx(t).Ladder.Visit.Uses=3;
    }
    private bool StoneMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss,bool follow)
    {
        int id=(int)m.Id;
        var c=new MoveEffects(this,p,t,m,miss);
        ref var a=ref Fx(p).Ladder.Visit;
        ref var b=ref Fx(t).Ladder.Visit;
        int n,hit,bonus=0;
        bool mine=p==Mine;
        bool env=BloodRules.IsEnvironment(Field,catalog);
        var team=Team(mine);
        switch(id)
        {
            case 3241:if(Has(p,3240))p.GetOrCreateGuard(3240).Turns=0;c.Protect(7,true,18);Heal(p,p.MaxHp/2);break;
            case 2542:
                if(miss)break;
                foreach(var x in t.SkillIds)if(x>0)Slot(t,x,-((catalog.Skill(x)!.PpMax*(first?1:2)+9)/10));
                Slot(p,LowestMove(p),2);
                if(first){bonus=20+(Element(t,7)||Element(t,9)||Element(t,17)?50:0);Heal(p,50+(p.MaxHp-p.Hp)/5);}
                hit=c.Hit(bonus);if(!first)Bench(!mine,hit/5);break;
            case 3242:
                if(!follow)
                {
                    a.Extend|=enemy>0 && !Attack(enemy);
                    if(a.Extend)c.Repeat(1);
                    if(miss)break;
                    if(Has(p,3241))
                    {
                        if(t.StageLockTurns==0){t.Stages[0]=Math.Min(0,t.Stages[0]);t.Stages[2]=Math.Min(0,t.Stages[2]);}
                        foreach(var q in Team(!mine))q.StageLockTurns=3;
                    }
                }
                else if(!miss && !first && enemy>0)
                {
                    if(Attack(enemy)){Slot(p,3240,1);QueueExpel(p);}
                    else if(!a.Kicked)a.Kicked=QueueExpel(t);
                }
                c.Hit(follow?30:0);break;
            case 3244:
                if(miss)break;
                c.Control();if(!Fx(p).Hurt)CallField(p,18,3);
                Up(p,2);a.DeathSlow=true;
                hit=c.Hit();if(Attack(enemy))c.Fixed(Math.Min(150,hit*3/10));break;
            case 1838:case 1839:
                bool defense=id==1838;
                ushort other=(ushort)(defense?1839:1838);
                if(Has(p,other))p.GetOrCreateGuard(other).Turns=0;
                if(defense)
                {
                    a.Counter=0;c.Protect(5,false,18,6);
                    if(p.StageLockTurns==0)p.Stages[4]=Math.Min(-3,p.Stages[4]);
                    Heal(p,p.MaxHp*3/10);
                }
                else
                {
                    if(a.Wall>0){a.Wall=0;p.Shield=0;}
                    InvertBad(p);c.Protect(5,true);
                    if(p.StageLockTurns==0)p.Stages[4]=Math.Max(3,p.Stages[4]);
                    Heal(p,p.MaxHp/3);
                }
                if(!Ready(p,other))
                {
                    int slot=Array.IndexOf(p.SkillIds,other);
                    if(slot>=0 && Empty(p)<4)Change(p,slot,1);
                }
                else if(defense && !a.WallUsed){a.WallUsed=true;a.Wall=2;Shield(p,p.MaxHp,ShieldMode.Replace);}
                else if(!defense)a.Counter=2;
                break;
            case 1841:
                if(!Has(p,1839) && !p.ImmuneDebuff)Up(p,4,-1);
                if(first)Up(p,0);else {c.Fixed((p.MaxHp-p.Hp)/2);if(Empty(p)<4)OtherPp(p,0,1);}
                hit=c.Hit();if(Field==18)SplashHighest(t,hit);else Slot(t,Fx(t).LastActive,-2);
                break;
            case 1840:
                if(!follow){c.Repeat(2);if(!miss)c.Control();}
                bool forced=a.Rock;a.Rock=false;
                if(miss){a.Rock=true;break;}
                if(Has(p,1839))bonus=25*Positive(p);
                else {c.Delete();n=Math.Max(60,30*Negative(p));Heal(p,n);c.HealTeam(n);}
                if(t.ImmuneDebuff || t.StageLockTurns>0 || t.Stages[1]<=-6)a.Rock=!forced;
                else Up(t,1,-1);
                c.Hit(bonus+(forced?20:0));break;
            case 2195:
                if(first)Fx(t).Reverse=true;
                if(!miss){if(!CallField(p,15,6))Slot(t,Fx(t).LastActive,PpOf(p,id)<=3?-2:-1);c.Hit();}
                break;
            case 2639:case 2640:
                if(!follow)
                {
                    if(!miss){c.Repeat(1);a.PriorBench=Health(!mine)-t.Hp;a.PriorSpecies=t.Id;}
                    if(id==2639 || !miss){InvertBad(p);if(p.Stages[0]<4)Up(p,0);}
                    if(id==2639)
                    {
                        c.Refund();if(miss)break;
                        Up(p,4);bonus=10*a.Reduction;c.Control();Blackout(t,enemy);
                    }
                    else if(!miss){bonus=20*a.Limit;Clear(t);}
                }
                else
                {
                    bonus=Math.Min(id==2639?70:60,10*StageTotal(p));
                    if(!miss && id==2639 && Health(!mine)-t.Hp!=a.PriorBench)Up(p,0,2);
                    if(!miss && id==2640 && t.Id!=a.PriorSpecies)Up(p,0);
                }
                if(id==2640 && !miss)
                {
                    Slot(t,enemy,-1);if(Fx(t).Previous!=enemy)Slot(t,Fx(t).Previous,-1);
                    if(PpOf(p,id)>0)Slot(p,id,1);
                    if(Fx(p).Previous!=id && PpOf(p,Fx(p).Previous)>0)Slot(p,Fx(p).Previous,1);
                }
                if(id==2640 && !follow && !miss && !LadderImmune(t,11) && !AdviceControl.Immune(t,11,Field))c.Fixed(999);
                else c.Hit(bonus);
                if(follow)Clear(p,true,true);
                break;
            case 2638:
                bool bad=p.Buffs.Count>0;
                if(bad){ClearAbnormal(p);c.Fixed(t.MaxHp/2);Heal(p,t.MaxHp/2);}
                if(!follow)
                {
                    c.Repeat(1);Heal(p,Math.Max(0,200-100*p.SkillIds.Count(x=>!Attack(x))+20*a.Reduction+40*a.Limit));
                    c.Delete(bad?2:1);bonus=Math.Min(20,5*Positive(p));
                    if(p.Stages[0]<2)
                    {
                        if(t.ImmuneDebuff || t.StageLockTurns>0 || t.Stages[1]<=-6)Bench(!mine,100);else Up(t,1,-1);
                    }
                }
                else
                {
                    bonus=Math.Min(120,15*a.Reduction+25*a.Limit);
                    if(enemy==Fx(t).Previous || Items(p)==0)Up(p,0);
                    if(Field!=4)SetField(0,0);
                }
                c.Hit(bonus);break;
            case 405:if(!miss)c.Control(1);break;
            case 1914:
                Heal(p,p.MaxHp*3/10);Cleanse(p);a.Rest=4;
                if(!first && enemy>0)Slot(t,enemy,-((catalog.Skill((uint)enemy)!.PpMax+1)/2));
                break;
            case 1915:
                if(!follow)c.Repeat(1);
                if(Field is 0 or 21 or 100)Fx(p).Critical=true;
                else if(!follow){Up(p,Sample(mine,4,id));Up(p,Sample(mine,4,id+1));}
                c.Hit();break;
            case 1916:
                bool clear=Field is not (0 or 21 or 100);
                if(clear){SetField(0,0);Up(p,0);if(!env)c.Delete(2);}
                c.Hit();
                if(clear && env)c.Fixed(State.CombatType==2?Math.Min(200,t.Hp/5):t.Hp/5);
                break;
            case 3999:
                if(a.Tide){Ice(p,1);a.Tide=false;}
                c.Delete(follow && first?2:1);
                if(!first && env)SetField(Field,FieldTime-3);
                if(!follow){c.Repeat(2);c.Hit(Field==3?0:Math.Min(100,(int)Boosted(p,2)/20));}
                else
                {
                    c.Fixed(Math.Min(200,t.MaxHp/10+(int)Boosted(p,2)/20));
                    if(Fx(p).RepeatLeft==0)
                    {
                        a.Fast=true;n=0;
                        foreach(var q in team)if(q!=p && !q.Died && Element(q,6))
                        {int k=Items(q);if(Clear(q,true,true))n+=k;}
                        Up(p,2,1+Math.Min(3,(n+1)/2));
                    }
                }
                break;
            case 4000:
                bonus=Math.Min(120,10*p.FrostPact);
                if(!LadderImmune(t,4) && !AdviceControl.Immune(t,4,Field))Ice(p,2);
                if(Fx(p).RepeatId!=3999 || Fx(p).RepeatLeft==0){Slot(t,enemy,-3);Blackout(t,enemy);}
                if(PowerRelation(p,t,m,m.Property,Field)<0)Ice(p,2);
                c.Hit(bonus);
                if(t.StageLockTurns==0)for(int i=0;i<7;i++)if(t.Stages[i]>1){Ice(p,t.Stages[i]-1);t.Stages[i]=1;}
                if(p.FrostPact>=6)c.Fixed(Math.Min(150,30+10*p.FrostPact));
                if(p.FrostPact>12){p.FrostPact=12;Slot(t,enemy,-1);Slot(p,p.SkillIds[0],1);}
                break;
            case 4001:
                if(miss)break;
                if(t.ImmuneDebuff || t.StageLockTurns>0 || t.Stages[3]<=(Has(p,3997)?-2:-6))Up(p,2);else Up(t,3,-1);
                if(first)c.Refund();
                a.Tide=true;if(Fx(p).RepeatId!=3999 || Fx(p).RepeatLeft==0)c.Delete();
                var ice=team.Where(q=>q!=p && Element(q,6)).ToArray();
                var living=ice.Where(q=>!q.Died).ToArray();
                if(living.Length>0)
                {
                    var ally=living[Sample(mine,living.Length,id)];
                    c.Fixed(DerivedFixed(ally,t,50+10*ice.Length,0,Stat(ally,0)>Stat(ally,2)?0:2));
                }
                else if(ice.Length>0)Ice(p,ice.Length>=3?2:1);
                c.Hit();break;
            default:return false;
        }
        return true;
    }
}
