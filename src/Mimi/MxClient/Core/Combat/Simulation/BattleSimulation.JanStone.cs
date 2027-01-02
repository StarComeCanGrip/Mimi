using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private struct JanStoneState
    {
        internal int Conducts, ArrowPp, SlowTurn, FastTurn;
        internal uint RitualHeal, StoneCover;
        internal int ReflectTurn, ArmorHitTurn, HuntTarget, DefendTurn, EntryTurn, HunterDamage, DamageTurn;
        internal int JadeThrough, JadeTargets, ShotShield, InkBonus, InkFixed;
        internal int HealCutTurn, HealCut;
        internal int ArmorWear, SpeedHitTurn, Executions;
        internal int LockStarted, LockPrevious, FurnaceUseTurn;
        internal bool MistDodge, HuntUnlocked, JadeMagic, FurnaceFirst;
        internal bool FurnaceBonus, EntranceGuard, NextBind, ArmorDeath, Execute, TeamLock, HunterSlow;
    }

    private static bool JanStoneRule(int id) => id is 195 or >=2343 and <=2346 or >=2452 and <=2454
        or 3143 or >=3216 and <=3218 or >=3259 and <=3261 or 3297 or >=3363 and <=3365
        or >=3647 and <=3649 or 3745 or 1568 or 1684 or 1725 or >=2602 and <=2604;

    private static bool JanStoneRepeat(int id) => id is 195 or 2453 or 3143 or 3218 or 3648;

    private int MissingMistPp(SpiritState p) => Carries(p,2345)
        ? Math.Max(0,(catalog.Skill(2345)?.PpMax??0)-PpOf(p,2345)) : 0;

    private static bool JanStoneParity(SpiritState p, SpiritState t) => (p.Index & 1) == (t.Index & 1);
    private int JanStoneJadeAllies(SpiritState p) => Team(p==Mine).Count(q=>q!=p &&
        (q.Id is 3137 or 3143 or 3149 or 3151 or JadeQueen or JadeKing) && JanStoneParity(p,q));

    private int JanStonePriority(SpiritState p,int id)
    {
        ref var s=ref Fx(p).JanStone;
        return (s.SlowTurn>0 && s.SlowTurn==turn?-2:0)+(s.FastTurn>0 && s.FastTurn==turn?1:0)
            +(id==3364 && p.Shield==0?2:0)
            +(id==3217 && s.JadeThrough>0?1:0);
    }

    private bool JanStoneGuaranteed(SpiritState p,SpiritState t,int id) =>
        id is 1525 or 2343 or 2345 or 2346 or 2604 or 3261 or 3364 or 3647 or 3648 or 3745 ||
        id==2344 && Fx(p).JanStone.FurnaceBonus ||
        id==3649 && Field==18 ||
        id==3217 && ((Fx(p).JanStone.JadeTargets & (1<<t.Index))==0 || Fx(p).JanStone.JadeThrough>0);

    private bool JanStoneTieFirst(SpiritState p) => Fx(p).JanStone.FurnaceFirst;

    private void JanStoneConsumeTie(SpiritState p) => Fx(p).JanStone.FurnaceFirst=false;

    private bool JanStoneDodge(SpiritState p) => Fx(p).JanStone.MistDodge;

    private double JanStoneHealingRate(SpiritState p)
    {
        ref var s=ref Fx(p).JanStone;
        return s.HealCutTurn==turn?1-s.HealCut/100.0:1;
    }

    private int JanStoneRelation(SpiritState p,SpiritState t,int id,int relation)
    {
        if(Has(t,2343))return 0;
        if(id==3217 && Fx(p).Lucifer.ActedFirst &&
            !catalog.Spirit(t.Id)!.Features.Any(AttrChart.IsGod))return Math.Max(1,relation);
        return relation;
    }

    private static bool JanStoneCriticalBlocked(SpiritState p) => Has(p,2343);

    private int JanStoneSpeedBonus(SpiritState p,SpiritState t) =>
        Talent(p,65) && JanStoneParity(p,t)?200:0;

    private double JanStonePowerRate(SpiritState p,SpiritState t)
    {
        double rate=1;
        if(Talent(p,65))rate*=JanStoneParity(p,t)?(t.Id==3149?2:1.7):t.Id==3149?0:.3;
        if(Has(p,3216))rate*=1+.1*JanStoneJadeAllies(p);
        if(Talent(p,69) && catalog.Skill((uint)Fx(p).LastSkill)?.Property==13)rate*=1.25;
        if(Fx(p).JanStone.InkBonus>0)rate*=1.5;
        return rate;
    }

    private int JanStoneDefense(SpiritState p,int stat,int defense) =>
        stat==0 && Fx(p).RepeatId==3648 && Fx(p).RepeatLeft>0?defense*4/5:defense;

    private int JanStoneMitigate(SpiritState p,SpiritState t,int amount,bool power,int element)
    {
        ref var s=ref Fx(p).JanStone;
        if(s.FurnaceUseTurn==turn && p.Id==2579)amount=Math.Max(1,amount-30);
        if(!power)
        {
            if(Has(p,2602))
            {
                int count=Team(p==Mine).Count(q=>!q.Died && (Element(q,9) || Element(q,13)));
                amount=Math.Max(1,amount*(100-15*(1+count))/100);
            }
            if(s.ReflectTurn==turn && Fx(p).RepeatId==3648 && t!=p)
            {
                // 09:55 R9 双坚硬皮肤，反弹前先减半，回到出招方后再减半，实扣40、22。
                if(!Fx(t).Ladder.Visit.Follow)
                {
                    if(Talent(p,52))
                    {
                        amount=Math.Max(1,amount/2);
                        HunterReceived(p,0,0);
                    }
                    Damage(t,amount,self:true);
                }
                return 0;
            }
            return Math.Max(1,amount);
        }
        if(Talent(p,65))amount=amount*(JanStoneParity(p,t)?120:80)/100;
        if(s.StoneCover==State.Round+1)amount=amount*7/10;
        if(Has(p,3216))amount=amount*(100-10*JanStoneJadeAllies(p))/100;
        if(Has(p,3647))amount=amount*75/100;
        if(s.DefendTurn==turn)amount=amount*10/11;
        if(Has(p,3259) && BattleMatchup.Relation(element,catalog.Spirit(p.Id),Field,false)>0)
            amount-=80;
        if(Has(p,3363))
        {
            int type=catalog.Skill((uint)Fx(t).LastSkill)?.DamageType??0;
            int normal=p.Stages[type==1?1:3];
            int extra=Math.Max(0,p.Stages[type==1?0:4]);
            double ratio=BattleDamageCalculator.StageMultiplier(normal)/
                BattleDamageCalculator.StageMultiplier(Math.Min(6,normal+extra));
            amount=(int)(amount*ratio);
            if(type==1)
            {
                amount=amount*100/(100-10*s.ArmorWear);
                if(s.ArmorHitTurn!=turn)
                {
                    s.ArmorHitTurn=turn;
                    s.ArmorWear=Math.Min(6,s.ArmorWear+1);
                    Damage(t,Math.Min(200,amount),self:true);
                }
            }
        }
        return Math.Max(1,amount);
    }

    private bool JanStoneImmune(SpiritState p,byte status) =>
        Carries(p,2602) && !BuffNames.IsControl(status) ||
        status==13 && p.SkillIds.Contains((ushort)3363) ||
        Fx(p).JanStone.EntranceGuard || p.Id==2579 && status==3 ||
        p.Id is 2331 or 2390 && status is 5 or 6 || p.Id==2745 && status==9 ||
        Has(p,2345) && status is 1 or 4 or 8 ||
        Has(p,3216) && (BuffNames.IsControl(status) || status==10);

    private void JanStoneEnter(SpiritState p,bool initial)
    {
        ref var s=ref Fx(p).JanStone;
        if(!initial && Talent(p,21))s.EntranceGuard=true;
        if(Talent(p,65))Heal(p,p.Index);
        var other=p==Mine?Rival:Mine;
        if(!initial)
        {
            if(Talent(other,65))Damage(other,p.Index,element:13);
            if(Team(other==Mine).Find(q=>Fx(q).JanStone.NextBind) is {} owner)
            {
                Fx(owner).JanStone.NextBind=false;
                Bind(p);
            }
        }
    }

    private void JanStoneExit(SpiritState p)
    {
        ref var s=ref Fx(p).JanStone;
        if(s.TeamLock)
        {
            foreach(var q in Team(p.SimulationSlot<State.MySpirits.Count))
            {
                ref var locked=ref Fx(q).JanStone;
                if(locked.LockStarted==0)continue;
                if(q.StageLockTurns>=500)
                    q.StageLockTurns=Math.Max(0,locked.LockPrevious-(turn-locked.LockStarted));
                locked.LockStarted=0;
            }
            s.TeamLock=false;
        }
        s.EntryTurn=0;
        s.EntranceGuard=s.MistDodge=s.FurnaceFirst=false;
        s.Conducts=s.InkBonus=s.InkFixed=0;
        s.RitualHeal=s.StoneCover=0;
        s.JadeThrough=s.JadeTargets=s.HuntTarget=s.ReflectTurn=s.FastTurn=s.SlowTurn=0;
    }

    // Restore observations once. Reading a mid-battle snapshot must not reapply damage or healing.
    private void RestoreHunt(SimEvent cast,SimEvent? last)
    {
        var hunter=BattleState.Find(Team(cast.Mine),cast.Actor);
        if(hunter==null)return;
        ref var s=ref Fx(hunter).JanStone;
        s.HuntUnlocked=true;
        if(!Talent(hunter,52))
        {
            if(Has(hunter,3647))hunter.ImmuneDebuff=true;
            s.ShotShield=Math.Min(144,Math.Max(cast.DirectHit,cast.TargetLoss)+cast.HuntShieldLoss);
            return;
        }
        int amount=cast.HuntShieldLoss;
        for(var e=last;e!=null && e.Round>=cast.Round;e=e.Previous)
            if(e.Round==cast.Round && e.Mine!=cast.Mine && e.Target==cast.Actor)
                amount+=Math.Max(e.DirectHit,e.TargetLoss);
        s.ShotShield=Math.Min(120,amount);
    }

    private void HunterReceived(SpiritState p,int lost,int absorbed)
    {
        if(!Talent(p,52))return;
        ref var s=ref Fx(p).JanStone;
        if(s.DamageTurn!=turn){s.DamageTurn=turn;s.HunterDamage=0;}
        s.HunterDamage=Math.Min(120,s.HunterDamage+lost+absorbed);
        if(!Has(p,3647))return;
        if(s.EntryTurn==turn)s.ShotShield=s.HunterDamage;
        if(s.SpeedHitTurn==turn)return;
        s.SpeedHitTurn=turn;
        s.HunterSlow=true;
    }

    private void ApplyHunterSlow(SpiritState p)
    {
        ref var s=ref Fx(p).JanStone;
        if(!s.HunterSlow)return;
        s.HunterSlow=false;
        if(p.StageLockTurns==0)Up(p,4,-1);
    }

    private void EndHunterGuard(SpiritState p,SpiritState t)
    {
        ref var s=ref Fx(p).JanStone;
        var guard=p.Guards.FirstOrDefault(g=>g.SkillId==3647 && g.Active);
        if(guard==null || guard.Turns<=0 || s.EntryTurn==turn || t.Died || --guard.Turns>0)return;
        if(!p.Guards.Any(g=>g.Active))
        {
            p.FieldStatusKnown=p.ImmuneDebuff=false;
            p.ImmuneStatus=0;
        }
    }

    private void JanStoneFinishMove(SpiritState p,SpiritState t,CombatSkill m,bool miss)
    {
        ref var s=ref Fx(p).JanStone;
        if(t.Id==3299)ApplyHunterSlow(t);
        if(p.Id==3299)
        {
            ApplyHunterSlow(p);
            EndHunterGuard(p,t);
        }
        if(m.DamageType is not (1 or 2))return;
        if(!miss)
        {
            Damage(t,s.InkFixed);
            s.InkBonus=s.InkFixed=0;
        }
        if(!miss && Has(p,3259) && PowerRelation(p,t,m,m.Property,Field)<0)
            Slot(t,Fx(t).LastActive,-2);
    }

    private void JanStoneRoundEnd(SpiritState p,SpiritState t)
    {
        if(p.Died)
        {
            ref var dead=ref Fx(p).JanStone;
            if(!dead.ArmorDeath && Has(p,3363))
            {
                dead.ArmorDeath=true;
                JanStoneMark(t,4);
            }
            return;
        }
        ref var s=ref Fx(p).JanStone;
        s.MistDodge=false;
        if(p.Id==3299)ApplyHunterSlow(p);
    }

    private void JanStoneMark(SpiritState t,int marks) =>
        Fx(t).Ladder.Visit.Hunt=Math.Min(8,Fx(t).Ladder.Visit.Hunt+marks);

    private bool JanStoneRemove(SpiritState t,bool force,params int[] stages)
    {
        if(t.StageLockTurns>0 || !force && t.ImmuneDebuff)return false;
        bool changed=false;
        foreach(int stat in stages)
            if(t.Stages[stat]>0){t.Stages[stat]=0;changed=true;}
        return changed;
    }

    private void JanStoneMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss)
    {
        int id=(int)m.Id;
        var c=new MoveEffects(this,p,t,m,miss);
        ref var f=ref Fx(p);
        ref var s=ref f.JanStone;
        bool mine=p==Mine;
        int rounds=f.RepeatId==id?f.RepeatLeft:0;
        bool follow=f.Ladder.Visit.Follow;
        int n,hit,bonus;
        switch(id)
        {
            case 1568:
                c.Protect(5,true);
                Heal(p,p.MaxHp*3/5);
                Up(p,4,-2);
                Up(p,0,2);
                break;
            case 1684:
                SetField(0,0);
                c.Protect(4,true);
                Heal(p,p.MaxHp/2);
                foreach(var ally in Team(mine))
                    if(ally!=p && !ally.Died){Cleanse(ally);Heal(ally,p.MaxHp*15/100);}
                int clover=Sample(mine,10,11);
                if(clover<4)c.Refund();
                else if(clover<7){if(first)Slot(t,enemy,-4);}
                else if(clover<9)OtherPp(p,0,1);
                else {Heal(p,p.MaxHp);OtherPp(p,0,255);}
                break;
            case 1725:
                if(miss)break;
                if(!t.ImmuneDebuff && t.StageLockTurns==0)Up(t,1,-1);
                if(!RejectStatus(t,7))Fx(t).Confused=1;
                Weaken(t,3,50);
                hit=c.Hit();
                if(Field==18)Bench(!mine,hit*3/10);
                break;
            case 2602:
                c.Protect(6,true);
                if(p.Stages[2]>0 && p.Stages[0]<=0)
                {
                    int transfer=Math.Min(3,p.Stages[2]);
                    p.Stages[2]-=transfer;
                    p.Stages[0]+=transfer;
                }
                if(Element(t,9) || Element(t,13))Heal(p,p.MaxHp*3/5);
                else Shield(p,Math.Min(p.MaxHp,f.Panel.Resist*7/10),ShieldMode.Replace);
                break;
            case 2603:
                if(miss)break;
                if(!c.Control() && !CallField(p,18,5))c.Delete();
                bool ahead=p.Pps.Sum(x=>(int)x)>t.Pps.Sum(x=>(int)x);
                if((ahead || !t.ImmuneDebuff) && t.StageLockTurns==0){Up(t,1,-1);Up(t,3,-1);}
                if(!ahead)c.Refund();
                int most=Enumerable.Range(0,4).MaxBy(x=>p.KnownPpAt(x)??0);
                if(ahead)Change(p,most,-2);
                else if(2*p.Pps.Sum(x=>(int)x)<p.SkillIds.Sum(x=>catalog.Skill(x)?.PpMax??0))Change(p,most,1);
                break;
            case 2604:
                bonus=0;
                if(f.Hurt)
                {
                    bonus=Math.Min(100,(p.MaxHp-p.Hp)/4);
                    c.Delete();
                }
                else
                {
                    if(p.Stages[0]<3)Up(p,0);
                    if(p.Stages[2]<3)Up(p,2);
                    Guard(p,m.Id,3,false);
                }
                hit=c.Hit(bonus);
                Bench(!mine,hit*3/10);
                if(p.Shield>0)f.BlockHealing=Fx(t).BlockHealing=true;
                else c.Fixed(Math.Max(0,40+(f.Panel.Resist-Fx(t).Panel.Magic)*2/5));
                break;
            case 195:
                if(!follow)
                {
                    f.Ladder.Visit.SandLeft=miss?0:4;
                    CallField(p,18,6);
                }
                if(miss)break;
                if(!Element(t,9) && !Element(t,13) && !Element(t,17))
                {
                    double roll=SkillRoll is int draw195 ? (mine?draw195%400:draw195/400)/399d : line.Roll;
                    c.Fixed((int)(p.MaxHp*(.15+.10*roll)));
                }
                break;
            case 2452:
                c.Protect(7,true);
                Heal(p,p.MaxHp/2);
                s.RitualHeal=0;
                if(!CallField(p,16,7))
                {
                    s.MistDodge=first;
                    s.RitualHeal=State.Round+2;
                }
                break;
            case 2453:
                if(!follow)
                {
                    c.Repeat(2);
                    if(!c.Control(2))
                        Slot(t,Fx(t).LastActive,-Math.Min(6,2+p.Stages.Count(x=>x<0)+Positive(t)));
                    else if(Fx(t).Paralyzed && !t.Buffs.Any(x=>x.Id==2))
                        t.Buffs.Add(new BuffInfo(2,1,0));
                }
                bool paralyzed=follow && (Fx(t).Paralyzed || t.Buffs.Any(x=>x.Id==2));
                c.Hit();
                if(paralyzed)
                {
                    var guardian=mine?State.MyGuardianStats:State.RivalGuardianStats;
                    int resist=f.Panel.Resist-(BattleGear.From(p)?.Resist??0)-(guardian?.MagicDefend??0);
                    c.Fixed(Math.Max(0,resist/5));
                }
                break;
            case 2454:
                if(miss)break;
                // 本地技能库与图鉴均为魔法 120、先手 9、强化魔攻，旧论坛面板不同。
                Up(p,2);
                if(first)s.StoneCover=State.Round+1;
                hit=c.Hit();
                c.HealTeam(hit*3/10);
                if(p.SkillIds.Any(x=>x!=id && PpOf(p,x)>0))
                    foreach(var skill in p.SkillIds)
                        if(skill!=0 && skill!=id)Slot(p,skill,PpOf(p,skill)==0?2:1);
                break;
            case 2343:
                ClearAbnormal(p);
                Guard(p,m.Id,5,false);
                Heal(p,p.MaxHp*35/100);
                Shield(p,150+15*MissingMistPp(p),ShieldMode.Replace);
                f.CloudShield=2;
                s.MistDodge=f.Previous!=2345;
                break;
            case 2344:
                if(s.FurnaceBonus)s.FurnaceUseTurn=turn;
                if(!CallField(p,18,5))Up(p,2);
                n=0;
                if(!miss)
                {
                    if(c.Control())n++;
                    if(c.Control(13))n++;
                }
                if(n<2 && !t.ImmuneDebuff && t.StageLockTurns==0 && t.Stages[3]>-6)
                {Up(t,3,-1);n++;}
                if(n<2)
                {
                    int ppBefore=TotalPp(t);
                    c.Delete();
                    if(TotalPp(t)<ppBefore)n++;
                }
                if(n<2)c.Fixed(State.CombatType==2?100:(t.MaxHp-t.Hp)/5);
                c.Hit(5*MissingMistPp(p));
                if(first)s.DefendTurn=turn;
                else s.FurnaceFirst=true;
                s.FurnaceBonus=!first;
                break;
            case 2345:
                bool cleaned=p.Buffs.Count>0;
                ClearAbnormal(p);
                p.GetOrCreateGuard(m.Id).SetDuration(2);
                s.MistDodge=cleaned;
                f.MistHeal=true;
                int last=Fx(t).LastActive;
                int gap=(catalog.Skill((uint)Math.Max(0,last))?.Speed??8)-8;
                if(gap>0)
                {
                    c.Refund();
                    if(Attack(last))Slot(t,last,-Math.Min(gap,4));
                    else c.Delete((gap+3)/3);
                }
                else
                {
                    if(!t.ImmuneDebuff && t.StageLockTurns==0)Up(t,5);
                    Slot(p,id,1);
                }
                break;
            case 2346:
                n=Items(t);
                bonus=Math.Min(240,18*StageTotal(t)+30*Empty(t));
                c.Fixed(Math.Min(240,40+n*50));
                // 2020-11-13 公告说暴晒和清强均成功才删最近技能，实测只要求暴晒成功。
                // 强化项数和等级取自重置前。召唤失败改为强制清强，不删 PP。
                bool sun=AdviceField.CanSummon(Field,1,catalog) && Fx(p).Ladder.Shorter<6;
                bool reset=Clear(t,force:!sun,both:true);
                if(sun && !reset && n>0)c.Delete(n);
                bool summoned=sun && CallField(p,1,6);
                c.Hit(bonus);
                // 12月28日和1月2日的免负水晶均为群删3，最近槽没有再少2。
                // 无可重置项仍能触发最近槽删2，不能改成必须清强成功。
                if(summoned && (reset || n==0))Slot(t,Fx(t).LastActive,-2);
                break;
            case 3143:
                if(miss)break;
                if(!follow)
                {
                    s.HuntTarget=t.Index+1;
                    if(!c.Control())
                        foreach(ushort skill in p.SkillIds)
                            if(skill!=0 && PpOf(p,skill)==0)Slot(p,skill,1);
                    c.Repeat(2);
                }
                Heal(p,c.Fixed(Math.Max(Stat(p,0),Stat(p,2))*(15+Fx(t).Ladder.Visit.Hunt)/100));
                if(s.HuntTarget!=t.Index+1)
                {
                    f.RepeatLeft=0;
                    JanStoneMark(t,1);
                    c.Delete();
                    c.Refund();
                }
                break;
            case 3216:
                ClearAbnormal(p);
                p.GetOrCreateGuard(m.Id).SetDuration(6);
                n=JanStoneJadeAllies(p);
                if(n>0)p.ImmuneDebuff=true;
                CallField(p,18,6);
                Heal(p,p.MaxHp*(50+10*n)/100);
                break;
            case 3217:
                s.JadeThrough=0;
                if(miss)break;
                if(first)Slot(p,id,-1);
                if((s.JadeTargets & (1<<t.Index))==0)
                {
                    s.JadeTargets|=1<<t.Index;
                    Up(p,2);
                }
                c.Delete();
                foreach(var skill in p.SkillIds)
                    if(skill!=0 && !Attack(skill))Slot(p,skill,1);
                c.Hit();
                break;
            case 3218:
                if(miss)break;
                if(!follow)
                {
                    n=Bad(p);
                    s.JadeMagic=p.Stages[2]<0;
                    Cleanse(p);
                    Heal(p,p.MaxHp*15*n/100);
                    if(n>0)c.Repeat(Math.Min(3,n));
                    else
                    {
                        s.JadeThrough=1;
                        c.Fixed(f.Total/2);
                    }
                }
                if(s.JadeMagic)p.Stages[2]=1;
                c.Hit();
                break;
            case 3259:
                // 2027-01-01 14:09 R2: Ruby took -1 defence after the guard. No bench splash.
                c.Protect(6,false,18);
                Heal(p,p.MaxHp*6/10);
                break;
            case 3260:
                if(miss)break;
                if(Field==1)CallField(p,18,Math.Min(6,FieldTime+2));
                if(f.Previous==id){Slot(p,id,-1);f.Critical=true;}
                c.Control();
                hit=c.Hit(Field==18?Math.Min(70,10*FieldTime):0);
                Bench(!mine,Math.Min(150,50*Math.Max(0,p.Stages[0])));
                Heal(p,hit*6/10);
                break;
            case 3261:
                n=FieldTime;
                bool environment=BloodRules.IsEnvironment(Field,catalog);
                CallField(p,1,Math.Min(6,n+2));
                Heal(p,60+(environment?60*n:0));
                c.Refund();
                if(first){Up(p,0);Fx(t).JanStone.HealCutTurn=turn;Fx(t).JanStone.HealCut=30;}
                s.Conducts++;
                c.Hit(Math.Min(100,20*s.Conducts+(Field==1?10*FieldTime:0)));
                if(p.Stages[0]>3)
                {
                    int refund=p.Stages[0]/2;
                    p.Stages[0]=0;
                    foreach(var skill in p.SkillIds)
                        if(catalog.Skill(skill)?.Property==13)Slot(p,skill,refund);
                }
                if(!first)
                {
                    n=15*(p.SkillIds.Count(skill=>skill!=0 && catalog.Skill(skill)?.Property!=2)+
                        t.SkillIds.Count(skill=>skill!=0 && catalog.Skill(skill)?.Property!=2)+s.Conducts);
                    c.Fixed(n);
                    Bench(!mine,n);
                    s.FastTurn=turn+1;
                }
                break;
            case 3363:
                c.Protect(5,false,18);
                s.ArmorWear=0;
                n=p.Hp<=200?p.MaxHp/5:0;
                Shield(p,Stat(p,1)*4/10,ShieldMode.Stack,500);
                if(f.Previous==id)
                {
                    n+=p.Shield;
                    p.Shield=0;
                }
                Heal(p,n+10*Fx(t).Ladder.Visit.Hunt);
                break;
            case 3364:
                if(miss)break;
                bool bare=p.Shield==0;
                int buffs=Positive(t);
                bool removed=bare?Clear(t,true):JanStoneRemove(t,true,1,3);
                bool empty=Empty(p)>0;
                JanStoneMark(t,1);
                bonus=0;
                if(bare && removed)
                {
                    Shield(p,Math.Min(200,60+40*buffs));
                    bonus=Math.Min(115,40*buffs);
                }
                if(p.Shield>0)
                {
                    c.Refund();
                    if(empty)JanStoneMark(t,1);
                    if(Fx(t).Ladder.Visit.Hunt>=3)
                        c.Fixed(Math.Min(200,Math.Abs(Stat(p,1)-Stat(t,1))));
                    if(p.Shield>=200)
                    {
                        n=p.Shield/2;
                        p.Shield-=n;
                        foreach(var q in Team(mine))
                            if(q!=p && Talent(q,57))Heal(q,Math.Min(150,n));
                    }
                }
                c.Hit(bonus);
                break;
            case 3365:
                if(miss)break;
                c.Delete();
                if(p.Hp<=200){c.Refund();JanStoneMark(t,2);QueueExpel(p);}
                if(!f.Hurt)
                {
                    if(!t.ImmuneDebuff && t.StageLockTurns==0){Up(t,1,-1);Up(t,3,-1);}
                    Fx(t).JanStone.TeamLock=true;
                    foreach(var q in Team(!mine))
                    {
                        ref var locked=ref Fx(q).JanStone;
                        if(locked.LockStarted==0)
                        {
                            locked.LockStarted=turn;
                            locked.LockPrevious=q.StageLockTurns;
                        }
                        q.StageLockTurns=999;
                    }
                }
                if(p.Shield==0)
                {
                    Fx(t).JanStone.SlowTurn=turn+1;
                    n=Bad(p);
                    Cleanse(p);
                    if(n>0){Shield(p,Math.Min(200,50*(1+n)));s.NextBind=true;}
                }
                if(p.Shield>0)
                {
                    Slot(t,Fx(t).LastActive,-((Math.Max(0,t.Stages.Max())+1)/2));
                    if(p.Shield>=200)
                    {
                        n=p.Shield/2;
                        p.Shield-=n;
                        Bench(!mine,Math.Min(150,n));
                    }
                }
                c.Hit();
                break;
            case 3297:
                if(miss)break;
                if(s.Execute)
                {
                    Slot(t,Fx(t).LastActive,-(1+s.Executions));
                    Clear(t,true);
                }
                n=Team(mine).Count(q=>q.Died);
                c.Control();
                if(t.Hp<=Math.Min(300,150+50*n))
                {
                    c.Fixed(999);
                    OtherPp(p,0,1);
                    if(Team(mine).Where(q=>q!=p && q.Died).MinBy(q=>q.Index) is {} spent && TotalPp(spent)>0)
                    {
                        for(int slot=0;slot<spent.SkillIds.Length;slot++)
                            if(spent.KnownPpAt(slot)!=null)spent.SetKnownPp(slot,0);
                        s.Executions++;
                    }
                    s.Execute=true;
                }
                else Heal(p,c.Fixed(Math.Min(200,120+p.Shield)));
                c.Hit((int)(2u*(State.Round+1)));
                break;
            case 3647:
                Cleanse(p);
                n=p.StageLockTurns>0?0:Math.Max(0,p.Stages[0])/2;
                p.Stages[0]-=n;
                hit=c.Hit(Math.Min(40,80*(t.MaxHp-t.Hp)/Math.Max(1,(int)t.MaxHp)));
                Heal(p,Math.Clamp(420-hit,250,350));
                if(n>0)c.HealTeam(80*n);
                Guard(p,m.Id,6,!Talent(p,52));
                s.EntryTurn=turn;
                s.HuntUnlocked=true;
                s.ShotShield=Talent(p,52)?(s.DamageTurn==turn?s.HunterDamage:0):Math.Min(hit,144);
                if(Talent(p,52) && s.ShotShield>0 && s.SpeedHitTurn!=turn)
                {
                    s.SpeedHitTurn=turn;
                    s.HunterSlow=true;
                }
                break;
            case 3648:
                if(!follow)
                {
                    c.Repeat(2);
                    CallField(p,18,3);
                    if(!RejectStatus(t,5) && !t.Buffs.Exists(b=>b.Id==5))
                        t.Buffs.Add(new BuffInfo(5,1,0));
                    Slot(t,enemy,-Math.Min(5,2+Negative(p)));
                    s.ReflectTurn=first?turn:0;
                }
                if(!miss)
                {
                    n=Math.Min(150,t.MaxHp*15/100+10*Items(p));
                    if(!follow && !Talent(p,52) && Has(p,3647) && Field==18)n=n*6/5;
                    Heal(p,c.Fixed(n));
                    if(follow && s.ArrowPp-TotalPp(p)>=4)
                    {
                        Slot(p,f.LastActive,1);
                        Bench(!mine,90);
                    }
                }
                s.ArrowPp=TotalPp(p);
                if(follow && rounds==0)
                {
                    bool negative=Negative(p)>0;
                    CleanNegative(p);
                    if(!negative){Up(p,1);Up(p,3);}
                }
                break;
            case 3649:
                if(miss)break;
                c.Refund();
                Up(p,0);
                bool reflected=Fx(t).JanStone.ReflectTurn==turn && Fx(t).RepeatId==3648;
                // Each side has a separate uniform 0..399 draw in the arena.
                int shot=SkillRoll is int draw ? (mine?draw:draw/400)%16 : Sample(mine,16,id);
                n=(int)(Boosted(p,0)*.18)+10+shot;
                if(!Talent(p,52) && Has(p,3647) && Field==18)n=n*6/5;
                int targetShield=t.Shield;
                hit=c.Fixed(n);
                hit=Math.Max(0,hit-Math.Max(0,targetShield-t.Shield));
                Heal(p,hit*Math.Min(60,30+10*Negative(p))/100);
                if(!follow && Carries(p,3647))
                {
                    n=Math.Max(80,s.ShotShield);
                    // A lethal opening hit can leave no target for the additional hit.
                    int converted=t.Died?(Talent(t,52)?n/2:n):c.Fixed(n);
                    if(!reflected)Shield(p,converted,ShieldMode.Replace);
                }
                // 只读抗性，不能触发游灵、导弹等受到异常时才结算的被动。
                bool fear=AdviceControl.Immune(t,8,Field) || JadeImmune(t,8) || WuStatusImmune(t,8) ||
                    JanImmune(t,8) || t.Id==2399 || ladder && LadderImmuneWithoutCost(t,8);
                if(fear)c.Delete();
                if(t.ImmuneDebuff)
                {
                    int negatives=Math.Max(1,Negative(p));
                    if(t.StageLockTurns==0)
                    {
                        Up(t,0,-negatives);
                        Up(t,2,-negatives);
                    }
                    CleanNegative(p);
                    if(fear)f.Dodge=true;
                }
                if(enemy<=0)break;
                int speed=catalog.Skill((uint)enemy)?.Speed??8;
                if(speed>=9)Slot(t,enemy,speed>=11?-2:-1);
                else{Up(p,0);Fx(t).JanStone.HealCutTurn=turn;Fx(t).JanStone.HealCut=80;}
                break;
            case 3745:
                if(miss)break;
                if(c.Control(13))s.InkBonus=1;
                var sketch=Team(mine).FirstOrDefault(q=>q!=p && !q.Died && Fx(q).Sketch);
                if(sketch!=null)
                {
                    var model=catalog.Spirit(sketch.Id)!;
                    int stat=model.Stats.Atk>model.Stats.Ma?0:2;
                    c.Fixed(Math.Min(200,DerivedFixed(p,t,80+15*Energy(p),model.Element,stat,true)));
                }
                var painted=Team(!mine).Where(q=>Fx(q).Painted)
                    .SelectMany(q=>catalog.Spirit(q.Id)!.Features).ToHashSet();
                var attributes=catalog.Spirit(t.Id)!.Features;
                if(attributes.All(painted.Contains))
                {
                    Slot(p,3744,2);
                    s.InkFixed=Math.Min(150,20*attributes.Sum(attr=>AttrChart.Restrains(attr).Count()));
                }
                else AddEnergy(p);
                break;
        }
    }
}


