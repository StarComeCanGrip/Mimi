using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private int Dragons(SpiritState p)=>Team(p==Mine).Count(x=>Element(x,15));
    private int RecordedMartialPriority(SpiritState pet,SimEvent? cast)
    {
        if(cast==null || catalog.Skill((uint)cast.Move) is not {} move)return 0;
        int priority=VeilRules.UnboundPriority(pet,move,true,cast.FieldBefore);
        if(move.Id==2939)priority+=Dragons(pet)>=3?20:Dragons(pet);
        return priority;
    }
    private static int MartialFollowTurns(int delta)=>Math.Clamp((delta+1)/2,0,2);

    private static SimEvent? PreviousMartialCast(SimEvent cast)
    {
        for(var e=cast.Previous;e!=null && e.Round+1>=cast.Round;e=e.Previous)
        {
            if(e.Mine!=cast.Mine || e.Actor!=cast.Actor || e.Follow)continue;
            if(e.Move<0)return null;
            if(e.Move>0 && e.Round+1==cast.Round)return e;
        }
        return null;
    }

    private static bool DragonTookDamageBefore(SimEvent cast)
    {
        for(var e=cast.Previous;e!=null && e.Round==cast.Round;e=e.Previous)
            if(e.Mine!=cast.Mine && e.Target==cast.Actor && (e.TargetLoss>0 || e.DirectHit>0))return true;
        return false;
    }

    private bool GuardianMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss,bool follow)
    {
        int id=(int)m.Id,n,hit,bonus=0,max=p.MaxHp,lost=max-p.Hp;
        var c=new MoveEffects(this,p,t,m,miss);
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        ref var v=ref a.Visit;
        var team=Team(p==Mine);
        switch(id)
        {
            case 1213:
                if(!miss){Slot(t,Fx(t).LastActive,-5);c.Hit();}break;
            case 1852:
                c.Protect(5);Heal(p,max*35/100);Fx(p).PowerBlock=first;
                if(!CallField(p,16,6))for(int i=0;i<7;i++)t.Stages[i]=Math.Min(0,t.Stages[i]);
                break;
            case 1853:
                GrantImmunity(p,m.Id,1);if(miss)break;
                if(enemy>0)Fx(t).RepeatMove=enemy;
                switch(catalog.Skill((uint)Fx(t).LastActive)?.DamageType)
                {
                    case 1:Up(p,0);c.Delete(2);break;
                    case 2:Up(p,0);v.Petal=2;break;
                    case 3:Clear(t);break;
                }
                c.Hit();break;
            case 1854:
                if(!Fx(p).Hurt)Up(p,0);
                if(!first && enemy>0 && Fx(t).Previous is >0 and var old)
                {
                    var recent=catalog.Skill((uint)enemy)!;
                    if(old==enemy)
                    {
                        n=PpOf(t,enemy);Slot(t,enemy,-((recent.PpMax+1)/2));bonus=30*(n-PpOf(t,enemy));
                    }
                    if(catalog.Skill((uint)old)?.DamageType==recent.DamageType)c.Refund();
                }
                c.Hit(bonus);break;
            case 1540:
                if(!miss)
                {
                    Up(p,0);
                    Up(p,4);
                    c.Hit();
                }
                break;
            case 1586:
                c.Protect(4,true);
                Heal(p,max/2);
                v.DragonArmorRound=State.Round+1;
                v.DragonReflectSpent=false;
                break;
            case 2939:
                Cleanse(p);Heal(p,max*(10+Dragons(p))/20);CallField(p,10,6);
                v.DragonSoul=Math.Min(5,v.DragonSoul+3);v.DragonBuff=6;v.ResetPair=first;
                Fx(p).WindDodge=first;break;
            case 2940:
                if(!follow)
                {
                    c.Control();c.Delete();n=Math.Min(150,Math.Max((int)t.Hp,t.MaxHp-t.Hp)/5);
                    c.Fixed(n);Heal(p,n);ClearAbnormal(p);v.LateImmune=v.Scale=first;c.Repeat(2);
                }
                else if(t.Buffs.Count>=2)c.Fixed(999);
                else{n=Math.Min(120,15*t.Hp/100+lost/5);c.Fixed(n);Bench(p!=Mine,n*3/5);}
                break;
            case 2941:
                Curse(t);
                bool low=p.Hp*2<=max;
                c.Delete(low || TotalPp(p)*2<=p.SkillIds.Sum(x=>(int)(catalog.Skill(x)?.PpMax??0))?2:1);
                hit=c.Hit(Math.Min(80,100-15*v.DragonSoul)+Math.Min(100,lost/5));
                int relation=PowerRelation(p,t,m,m.Property,Field);
                if(relation<=0)Clear(t,true);
                if(relation<0)b.Visit.HalfRecovery=3;
                if(low){Shield(p,hit*2/5,ShieldMode.Stack,150);Slot(p,2939,1);}
                break;
            case 2942:
                c.Delete();foreach(int x in new[]{2939,2940,2941,2965})Slot(p,x,1);
                if(v.DragonIncoming>0)bonus=Math.Min(100,v.DragonIncoming/5);
                else a.DragonPower=Math.Min(40,a.DragonPower+15);
                n=StageTotal(p);
                double rate=1;
                if(n>Math.Max(0,p.Stages[0]))
                {
                    if(Clear(p,true,true))
                    {
                        if(p.Hp*2<=max)rate=1.5;
                        else
                        {
                            int removed=p.Hp-max/2;
                            p.Hp=(ushort)(max/2);
                            DragonShield(p,removed);
                            c.Fixed(Math.Min(150,40+30*n));
                        }
                    }
                }
                else if(p.Stages[0]<2)
                {
                    Up(p,0);
                    p.Stages[0]=Math.Min(2,p.Stages[0]);
                }
                c.Hit(bonus+a.DragonPower,rate:rate);break;
            case 1326:
                if(miss)break;
                n=Positive(t);c.Hit(30*n+(n>0 && !Clear(t)?125:0));break;
            case 2277:case 2864:
                if(id==2277)
                {
                    bool high=p.Buffs.Count==0 && p.Hp*2>max;
                    if(!high)ClearAbnormal(p);
                    Heal(p,high?max*3/10:lost*4/5);v.Cap=5;v.Ceiling=max/(high?4:5);
                }
                else
                {
                    Cleanse(p);n=p.Hp+max/2-max;Heal(p,max/2);
                    Shield(p,Math.Min(100,n>0?n*2/5:(max-p.Hp)*3/10),ShieldMode.Replace);v.Turtle=5;
                }
                v.Controls=v.ExpelGuard=5;foreach(var q in team)q.ImmuneExpel=true;
                break;
            case 2278:
                if(Bad(p)>0)
                {
                    var range=BattleDamageCalculator.Power(p.Level,10+30*p.Buffs.Count+20*p.Stages.Count(x=>x<0),
                        Stat(p,2),Stat(t,3),p.Stages[2],0,1);
                    if(range is {} r)c.Fixed(BattleDamageCalculator.ResolvePower(r,.25,false,100));
                    Cleanse(p);
                }
                if(!c.Control()){p.Stages[2]=1;c.Delete();}
                c.Hit(Stat(t,3)/20);
                if(first){c.Delete();c.Fixed(Stat(p,4)*65/100);}else Bench(p!=Mine,Stat(p,2)*15/100);
                break;
            case 2279:case 2865:
                if(id==2279)b.TurnMark=Math.Min(8,b.TurnMark+1);else b.StarGrid=Math.Min(8,b.StarGrid+1);
                if(!follow)
                {
                    bool stages=StageTotal(p)+StageTotal(t)>0;
                    if(id==2279){if(stages)c.Refund();if(!Fx(p).Hurt)Slot(p,id,1);}
                    else if(!c.Control()){c.Delete(stages?2:1);c.Refund(stages?2:1);}else c.Refund();
                    if(p.Hp>=t.Hp)c.Fixed(80+(Stat(t,4)-Stat(p,4))/2);
                    else {n=(t.Hp-p.Hp)/2;c.Fixed(n);Heal(p,n);}
                    c.Repeat(2);
                }
                else if(id==2279){n=lost/5+15*b.TurnMark;c.Fixed(n);foreach(var q in team)Heal(q,n/2);}
                else if(!Fx(p).Hurt)c.HealTeam(lost/5+15*b.StarGrid);
                break;
            case 2873:
                n=Bad(p);c.Fixed(DerivedFixed(p,t,40+30*n,0,plain:true));Cleanse(p);
                if(n==0)p.Stages[0]=1;
                c.Hit(Math.Min(50,Stat(t,1)/10));
                if(first){c.Fixed(Math.Min(100,Stat(p,4)*3/10));c.Delete();}
                else Bench(p!=Mine,(int)(Boosted(p,0)*.15));
                break;
            case 2882:
                Slot(t,enemy,-(b.StarGrid>=7?4:b.StarGrid>=3?3:2));Fx(t).PriorityPenalty++;
                c.Hit();
                if(!Fx(p).Hurt)c.Fixed(Math.Min(120,15*(t.MaxHp-t.Hp)/100+15*(Empty(p)+Empty(t))));
                for(int i=0;i<7;i++)if(t.Stages[i]!=0)Up(p,i,t.Stages[i]>0?-1:t.Stages[i]);
                break;
            default:return false;
        }
        return true;
    }
}
