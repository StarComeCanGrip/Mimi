using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private static bool Angel(SpiritState p)=>Array.IndexOf(p.SkillIds,(ushort)3383) is >=0 and var slot && p.KnownPpAt(slot)==0;
    private bool DarkTeam(SpiritState p)=>Team(p==Mine).Exists(q=>q!=p && catalog.Spirit(q.Id)!.Features.Any(x=>x is 8 or 14 or 16));
    private static int PpOf(SpiritState p,int id)=>id>0 && Array.IndexOf(p.SkillIds,(ushort)id) is >=0 and var i?p.KnownPpAt(i)??0:0;
    private static int TotalPp(SpiritState p)=>Enumerable.Range(0,4).Sum(i=>(int)(p.KnownPpAt(i)??0));
    private int Attributes(SpiritState p)=>Team(p==Mine).Where(q=>q!=p).Sum(q=>catalog.Spirit(q.Id)!.Features.Count(x=>x>0));
    private int Kinds(SpiritState p)=>p.SkillIds.Where(x=>x!=0).Select(x=>catalog.Skill(x)?.Property).Distinct().Count();
    private bool ArenaMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss,bool follow)
    {
        int id=(int)m.Id;
        bool mine=p==Mine;
        var c=new MoveEffects(this,p,t,m,miss);
        ref var a=ref Fx(p).Ladder;
        ref var b=ref Fx(t).Ladder;
        ref var v=ref a.Visit;
        int max=p.MaxHp,n,hit,bonus=0;
        bool weather=Field is not (0 or 100 or 21) && !BloodRules.IsEnvironment(Field,catalog);
        var team=Team(mine);
        switch(id)
        {
            case 1748:
                c.Protect(5,true);
                Heal(p,max*(60+p.Closeness)/200);
                foreach(var q in team)if(p!=q)Heal(q,q.MaxHp*(100+p.Closeness)/1000);
                break;
            case 1749:
                if(Field is not (0 or 21 or 100)){SetField(0,0);c.Delete(2);}else c.Refund();
                v.Protect=4;break;
            case 1750:
                bool lockAll=p.Hp*4<max;
                if(lockAll)
                {
                    foreach(var q in State.MySpirits.Concat(State.RivalSpirits))
                        if(q.StageLockTurns==0)Array.Clear(q.Stages);
                }
                StartBlessing(p,mine,State.Round+1,lockAll);
                break;
            case 1751:
                if(miss)break;
                hit=c.Hit();
                // 实战校正：旧攻略的“未满”条件写反。按暴击结算后的威力伤害取半。
                if(p.Closeness==100 && hit>0)c.Fixed(hit/2);
                break;
            case 3383:
                if(follow)break;
                n=Angel(p)?9:5;
                // Team healing uses pre-heal HP. Only the active cast triggers either PP branch.
                bonus=Math.Clamp((2*p.Hp-max)/2,0,300);
                c.Protect(n);CallField(p,4,n);Heal(p,max/2);
                if(n==9){c.Refund(4);p.Stages[0]=1;}else c.HealTeam(bonus);
                break;
            case 3387:
                // 星河只免控制，和震引明光的全异常免疫分别计时。
                var star=p.GetOrCreateGuard(3387);
                star.Scope="ControlOnly";
                star.SetDuration(4);
                CallField(p,4,6);
                b.Visit.Light=Math.Min(3,b.Visit.Light+1);v.Jade=b.Visit.Light;
                Heal(p,50+80*v.Jade);
                if(v.Jade>=2)v.HalfDrop=4;
                if(v.Jade==3){c.Refund(2);n=Math.Min(150,50+p.Hp/5);Heal(p,n);c.Fixed(n);}
                break;
            case 3384:
                c.Control();
                // 删 PP 和回血看出手时的明光。18:18 R6、17 满层被神霄苍雷消耗后，
                // 回执只剩血脉固伤，不再按消耗前的三层追加两段。
                n=Math.Clamp(b.Visit.Light,0,3);
                c.Delete(1+n/2);
                ClearAbnormal(p);InvertBad(p);Heal(p,40+20*n);
                // 波及与追加固伤取同一次威力掷值，各段独立结算目标减免和限伤。
                hit=miss?0:PowerRoll(p,t,m);
                if(ApplyPower(p,t,m,hit)==0)hit=0;
                SplashHighest(t,hit*(Field==4?5:3)/10);
                int segments=(b.Visit.Light+1)/2;
                for(int i=0;i<segments && !t.Died;i++)c.Fixed(hit*3/10);
                if(n==3)foreach(var x in p.SkillIds)if(x>0 && Refundable(x) && PpOf(p,x)<catalog.Skill(x)?.PpMax)
                {Slot(p,x,2);break;}
                break;
            case 3385:
                if(miss)break;
                // Drain three from the selected slot, separate from its casting cost.
                if(Fx(t).Reflect)
                {
                    Slot(p,id,-3);
                    if(!p.ImmuneDebuff && p.StageLockTurns==0 && p.Stages[1]>-6)Up(p,1,-1);
                    c.Hit();
                    if(Angel(p) && v.StageChange)Damage(p,Math.Min(120,(p.MaxHp-p.Hp)/4),self:true);
                    break;
                }
                Slot(t,enemy,-3);Slot(p,3384,1);
                if(!t.ImmuneDebuff && t.StageLockTurns==0 && t.Stages[1]>-6)Up(t,1,-1);
                else if(Field==4)p.Stages[0]=1;
                // Resolve the existing marks before the new mark from this hit.
                c.Hit();
                if(Angel(p))b.Visit.Light=Math.Min(3,b.Visit.Light+1);
                if(Angel(p) && (v.StageChange || b.Visit.StageChange))c.Fixed(Math.Min(120,(t.MaxHp-t.Hp)/4));
                break;
            case 1978:
                if(miss && first)break;
                bool dark=DarkTeam(p);
                if(first)Up(p,2,dark?2:1);
                else if(p.StageLockTurns==0)for(int i=0;i<7;i++)p.Stages[i]=Math.Abs(p.Stages[i]);
                v.VerdictPower=0;
                hit=c.Hit(first && dark?20:0,rate:!first && dark?2:1);
                // 20:15 R19/20：贪吃本性把威力段封顶到200，追加仍为66、75。
                // 暂按限伤前、鏖斗主动增幅前的威力段计算，和潘多拉转伤使用同一口径。
                if(hit>0)
                {
                    int basis=v.VerdictPower>0?v.VerdictPower:hit;
                    if(Talent(p,76) && v.VerdictPower>0)basis=(int)Math.Round(basis/LionPowerRate(p));
                    c.Fixed(basis*3/10);
                    c.Refund();
                }
                break;
            case 3225:
                n=a.White/2;a.White-=n;Slot(t,Fx(t).LastActive,-1-n);
                c.Protect(6);Heal(p,200+2*a.Fighting);
                int preferred=Talent(p,76)?13:9;
                if(!CallField(p,preferred,6))CallField(p,22-preferred,6);
                c.Hit();v.LastPp=TotalPp(p);break;
            case 3229:
                CallField(p,13,4);c.Delete(Math.Min(3,1+(Items(t)+t.Buffs.Select(x=>x.Id).Distinct().Count())/2));
                c.Fixed(30*a.White);LionLoss(p);
                n=team.Count(q=>Math.Abs(p.Index-q.Index)==1 && q.Died);
                if(n>0)c.Control();
                if(n>=2){if(t.StageLockTurns==0)Invert(t);t.StageLockTurns=3;}
                c.Hit();break;
            case 3228:
                if(!miss)LionCoercion(p,t,m,enemy,first);
                break;
            case 3230:
                if(!miss)LionAssault(p,t,c);
                break;
            case 3913:
                if(miss)break;
                if(follow){c.Hit();Slot(p,Fx(p).LastActive,1);break;}
                Curse(t);
                var partners=team.Where(q=>!q.Died && Math.Abs(q.Index-p.Index)==1).ToArray();
                n=partners.Sum(q=>q.MaxHp-q.Hp);
                bool canPay=partners.Any(q=>q.Hp>1);
                // 13:06 R15 本段224、回复135对应减免前360。先计入厄影的魔攻，
                // 魔能与40威力留给下一次主动威力技能。
                bool fallenShadow=team.Exists(q=>q!=p && q.Died && Fx(q).Ladder.Shadow);
                if(fallenShadow)Up(p,2);
                // 飞龙激濑等单段限伤不降低欢愉藏锋的回复基数。
                int bladeRoll=PowerRoll(p,t,m,Math.Min(110,n/10));
                ApplyPower(p,t,m,bladeRoll);
                int bladeBase=AfterTeamCover(t,bladeRoll);
                hit=Math.Min(150,bladeBase*3/10);
                if(canPay)
                {
                    c.Fixed(hit);
                    // 1月1日 R3 两名相邻队友各消耗40，敌方五只后排各掉80。
                    // 按实际参与消耗的队友逐次波及，不能合并成一段。
                    foreach(var q in partners)
                        if(SpendTeammate(p,q,40)>0)
                            Bench(!mine,40);
                    c.Repeat(1);
                }
                else {Heal(p,hit);c.Repeat(2);}
                if(fallenShadow){Mana(p);v.Pending=40;}
                break;
            case 2412:
                DragonGuard(p,t,first);break;
            case 2413:
                Clear(p,true);if(first)Fx(t).BlockHealing=true;
                if(weather){SetField(0,0);GrantImmunity(p,m.Id,1);c.Delete(2);}
                c.Hit(Fx(t).Dodge || Fx(t).WindDodge?30:0);break;
            case 2414:
                if(!follow){c.Repeat(2);c.Control();v.Harden=3;}
                c.Delete();c.Fixed(Math.Min(140,((int)Boosted(p,0)+t.MaxHp-t.Hp)/10));
                Heal(p,(Stat(t,1)+Stat(t,3))/10);break;
            case 2415:
                c.Fixed((t.MaxHp-t.Hp)/4);Fx(t).Extra=3;
                if(Clear(p,true,true)){foreach(var q in team)q.StageLockTurns=5;}
                else if(!a.Locked)p.StageLockTurns=0;
                if(!Clear(t))c.Delete(Math.Min(2,Positive(t)));
                c.Hit();
                if(team.Where(q=>q!=p && !q.Died).MinBy(q=>q.Hp) is {} low)
                    Heal(low,max*(1+team.Count(q=>q!=p && !q.Died && q.Hp*5<q.MaxHp))/5);
                foreach(var x in p.SkillIds)if(x>0 && PpOf(p,x)*2<=catalog.Skill(x)?.PpMax)Slot(p,x,1);
                v.Storm=true;break;
            case 3938:
                c.Protect(6);Heal(p,max/2);CallField(p,22,6);c.Hit();break;
            case 3939:
                c.Delete();c.Refund();
                if(enemy>0 && !Attack(enemy)){n=Math.Min(120,(int)(Boosted(p,2)*.15));c.Fixed(n);c.Fixed(n);}
                if(!first)CallField(p,6,4);
                hit=Math.Min(120,c.Hit()*3/10);
                if(!first)
                {
                    if(v.PowerHurt)Heal(p,hit);
                    if(v.FixedHurt)c.Fixed(hit);
                    if(v.PowerHurt && v.FixedHurt)c.Delete();
                }
                break;
            case 3940:
                c.Control();Slot(t,enemy,-3);
                bool strong=PowerRelation(p,t,m,18,Field)>0;
                if(!strong && !t.ImmuneDebuff)Up(t,3,-1);
                // 18:18 R39 萌少限伤361，光风仍按减免前威力取满150、增疗至195。
                hit=PowerRoll(p,t,m);
                ApplyPower(p,t,m,hit);
                if(strong)Heal(p,Math.Min(150,hit*3/10));
                v.Pending=Kinds(p)<=2?1:2;break;
            case 3941:
                if(miss)break;
                if(!follow)
                {
                    if(enemy>0 && !Attack(enemy)){c.Delete();Slot(p,3939,1);}
                    if(enemy<=0 || Fx(t).Previous>0 && catalog.Skill((uint)enemy)?.Property==catalog.Skill((uint)Fx(t).Previous)?.Property)
                    {Heal(p,100);c.Repeat(2);}
                }
                else if(catalog.Skill((uint)Fx(p).LastActive)?.Property==18)bonus=5*Attributes(p);
                else p.Stages[2]=Math.Max(1,p.Stages[2]);
                c.Hit(bonus);break;
            default:return false;
        }
        return true;
    }
}
