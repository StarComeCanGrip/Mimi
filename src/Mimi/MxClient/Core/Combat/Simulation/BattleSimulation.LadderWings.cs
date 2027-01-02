using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // Only hit-gated branches return early on a miss. Follow-up casts use
    // the same field and target, but do not spend the active move's PP again.
    private bool WingMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss,bool follow)
    {
        int id=(int)m.Id,n,hit,bonus=0,max=p.MaxHp,prior=Fx(p).Previous;
        bool mine=p==Mine;
        var c=new MoveEffects(this,p,t,m,miss);
        var team=Team(mine);
        ref var v=ref Fx(p).Ladder.Visit;
        ref var b=ref Fx(t).Ladder.Visit;
        int changes=p.SkillIds.Count(x=>x!=0 && !Attack(x));
        switch(id)
        {
            case 958:
                if(!miss){c.Hit();if(!p.Died && p.StageLockTurns==0)Up(p,2,2);}
                break;
            case 1379:
                ClearAbnormal(p);
                Heal(p,max/2);
                Guard(p,m.Id,4,true);
                if(p.StageLockTurns==0)
                {
                    // 五项中不放回抽两项，20 种有序组合等概率。
                    int pair=SkillRoll is int roll?(mine?roll:roll/400)%20:Sample(mine,20,id);
                    int one=pair/4,two=pair%4;
                    Up(p,one,2);
                    Up(p,two>=one?two+1:two,2);
                }
                break;
            case 1464:
                if(!miss && !t.ImmuneDebuff && t.StageLockTurns==0)Up(t,1,-1);
                c.Hit();
                c.Fixed(Math.Min(State.CombatType==2?200:int.MaxValue,(t.MaxHp-t.Hp)*3/10));
                break;
            case 1516:
                if(!follow)
                {
                    if(p.StageLockTurns==0)Up(p,0);
                    c.Repeat(1);
                    c.Hit();
                }
                else if(!miss)
                {
                    // 09:55 R3、R5 械龙减伤后为390、549，按同一次减伤前暴击的30%回195、205。
                    int raw=PowerRoll(p,t,m);
                    ApplyPower(p,t,m,raw);
                    Heal(p,raw*3/10);
                }
                break;
            case 1524:
                // 当前本地面板回复30%，旧论坛为50%。限伤在护盾结算后逐段生效。
                c.Protect(4,true);
                Heal(p,max*3/10);
                break;
            case 1834:
                if(p.StageLockTurns==0)InvertBad(p);
                n=Math.Min(6,Positive(p));
                if(n>0){c.Fixed(40*n);SetField(21,n);}
                c.Hit();
                break;
            case 2811:
                if(miss)break;
                if(!c.Control(2))c.Delete();
                bool hurt=Fx(p).Hurt;
                if(hurt){Slot(t,enemy,-3);c.Refund();}
                else if(!t.ImmuneDebuff && t.StageLockTurns==0){Up(t,1,-1);Up(t,3,-1);}
                c.Hit();
                if(!hurt)c.Fixed(Math.Min(100,(t.MaxHp-t.Hp)/5));
                break;
            case 1208:ClearAbnormal(p);Heal(p,max);break;
            case 1181:
                if(miss || !c.Control())Up(p,0,2);
                if(!miss && !t.ImmuneDebuff && t.StageLockTurns==0)Up(t,1,-1);
                break;
            case 1714:
                c.Protect(4,true);Heal(p,max*2/5);c.Refund();
                v.DoomRound=State.Round+3;break;
            case 1715:
                if(t.Buffs.Exists(x=>x.Id==8)){c.Fixed(999);break;}
                if(!c.Control()){Up(p,2);c.Fixed(State.CombatType==2?200:t.Hp*3/10);}
                c.Hit();break;
            case 1410:
                Slot(t,Fx(t).LastActive,-5);Heal(p,50+(max-p.Hp)*35/100);break;
            case 1342:
                if(!miss){Clear(t);c.Delete(2);c.Hit();}break;
            case 399:
                if(!miss)
                {
                    c.Hit(v.SecondStrike?m.PowerValue:0);
                    v.SecondStrike=!v.SecondStrike;
                }
                break;
            case 1755:
                c.Control(2);
                if(Bad(p)>0 || Fx(p).BoundTurns>0 || Fx(p).Paralyzed || Fx(p).Confused>0)
                {c.Fixed(999);Cleanse(p);Slot(p,1756,1);}
                c.Hit();if(!follow)c.Repeat(2);break;
            case 1756:
                c.Protect(5,false,16);Heal(p,max/2);c.Refund();break;
            case 1757:
                if(miss)break;
                if(enemy>0){b.Compelled=enemy;b.CompelLeft=3;}
                if(Fx(p).Hurt)c.Fixed(Fx(p).LastHit*2);
                else {Up(p,2,2);Slot(p,1756,1);}
                break;
            case 1758:
                Fx(p).WindDodge=true;n=t.Buffs.Count;Seed(t);c.Delete(t.Buffs.Count>n?3:2);
                c.Fixed(Math.Min(500,Stat(p,2)/5+75*Math.Max(0,p.Stages[2])+100*Empty(t)));break;
            case 2570:
                n=p.SkillIds.Sum(x=>(int)(catalog.Skill(x)?.Speed??0))+max/2;
                int over=Math.Max(0,p.Hp+n-max);
                v.WingCap=Negative(p)>0 || over==0?200:220;
                v.WingBoost=over==0?0:Math.Max(20,35*over/n);
                ClearAbnormal(p);p.Stages[2]=Math.Max(0,p.Stages[2]);Heal(p,n-max/2);Heal(p,max/2);
                Guard(p,m.Id,6,false);CallField(p,6,6);break;
            case 2571:
                if(Math.Abs(p.Stages[2])<4)Up(p,2,p.Stages[2]<0?-1:1);
                bool clear=Field is not (0 or 100 or 21 or 6) && !BloodRules.IsEnvironment(Field,catalog);
                if(clear){SetField(0,0);Fx(p).PowerBlock=first;}
                else if(Field!=6)bonus=20;
                c.Delete(clear?2:1);
                if(Fx(p).Hurt)
                {
                    Heal(p,Stat(p,2)*16/100);
                    if(team.Where(x=>x!=p && !x.Died).MinBy(x=>x.Hp) is {} q)Heal(q,Stat(p,2)*2/5);
                }
                else {Up(p,Carries(p,1565)?4:6,-1);SplashHighest(t,Stat(p,2)*3/10);}
                c.Hit(bonus,Math.Abs(p.Stages[2]));break;
            case 2572:
                if(first && miss && !follow)break;
                bool crit=Fx(p).Critical;Fx(p).Critical|=first;hit=c.Hit(first?0:10);Fx(p).Critical=crit;
                if(first && !follow)
                {
                    p.ImmuneDebuff=true;v.NoDrop=1;c.Delete();OtherPp(p,0,1);
                    if(p.Stages[2]<=0){Fx(p).WindDodge=true;c.Fixed(hit/2);Bench(!mine,hit/2);}
                }
                else
                {
                    if(!follow)c.Repeat(2);
                    Slot(t,Fx(t).LastActive,-Math.Min(3,1+p.Stages.Count(x=>x!=0)+(first?1:0)));
                    if(Fx(p).LastActive!=1565)Slot(p,Fx(p).LastActive,1);
                    if(first)Slot(p,2570,1);
                }
                break;
            case 2965:
                int Martial(SpiritState q)=>q.SkillIds.Count(x=>catalog.Skill(x)?.Property==7);
                bonus=Math.Min(50,10*team.Sum(Martial));
                if(follow){c.Hit(bonus);break;}
                if(Martial(p)>=2)c.Refund();
                int delta=Fx(p).PreviousMartialPriority-Fx(p).LastMartialPriority;
                if(delta>0)c.Repeat(MartialFollowTurns(delta));else c.Delete(Math.Min(2,-delta));
                c.Hit(bonus);
                if(delta<=0){n=Math.Min(120,(t.MaxHp-t.Hp)/5);c.Fixed(n);Heal(p,n);}
                break;
            case 2969:
                c.Protect(6,true,p.SkillIds.Count(x=>catalog.Skill(x)?.Property==15)>Martial(p)?10:11);
                Heal(p,max*3/5);Heal(p,changes*20);break;
            case 2970:
                ClearAbnormal(p);GrantImmunity(p,m.Id,3);
                c.Control(13);v.HuntTrap=first;Fx(p).WindDodge=first;b.DragonCost=4;
                // The target's mark persists. The user's encounter list is per visit.
                bool fresh=(v.DragonTargets & 1<<t.Index)==0;
                v.DragonTargets|=1<<t.Index;
                if(fresh)Fx(t).Ladder.Torn=true;
                Heal(p,max*(fresh?3:2)/10);
                if(t.Hp>=p.Hp)c.Fixed(Math.Min(150,75+(t.MaxHp-t.Hp)*3/10));
                else {n=Math.Min(150,45+(t.MaxHp-t.Hp)/4);c.Fixed(n);Bench(!mine,n);}
                break;
            case 2971:
                if(!c.Control())foreach(var x in p.SkillIds)if(x!=id && catalog.Skill(x)?.Speed>=m.Speed)Slot(p,x,1);
                CallField(p,11,3);c.Delete(2);
                if(Attack(prior)){Clear(t);Fx(t).BlockHealing=first;}
                c.Hit();
                if(prior>0 && !Attack(prior)){c.Fixed(50*changes);b.BlindChanges=2;}
                break;
            default:return false;
        }
        return true;
    }
}
