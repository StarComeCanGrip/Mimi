using System;
using System.Linq;
using static MxClient.Core.Combat.BattleDamageCalculator;
namespace MxClient.Core.Combat;

// Explicit active effects for the 2026-12-29 loadouts. See README for the
// deterministic scenarios used for marks, rolls and follow-up effects.
internal sealed partial class BattleSimulation
{
    // The live snapshot can show only the permanent passive under the same skill ID.
    private void RestorePlannerGuard(SpiritState pet)
    {
        bool mine=State.MySpirits.Contains(pet);
        if(Lead(mine)!=pet)return;
        int remaining=6;
        for(var e=State.SimHistory;e!=null && remaining>0;e=e.Previous)
        {
            if(e.Mine!=mine || e.Follow || e.Control!=0 || e.Move==0)continue;
            if(e.Move<0 || e.Actor!=pet.Index)return;
            if(e.Move==1406 && !e.Missed)
            {
                pet.GetOrCreateGuard(1406).SetDuration(remaining);
                pet.ImmuneDebuff=true;
                return;
            }
            remaining--;
        }
    }

    private void RosterMove(bool mine,SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss)
    {
        if(LadderMove((int)m.Id))
        {
            ApplyLadderMove(p,t,m,enemy,first,miss);
            return;
        }
        if(Sequences.TryGetValue(m.Id,out var ops))
        {
            ApplyEffects(p,t,m,enemy,first,miss,ops);
            return;
        }
        ref var a=ref Fx(p); ref var b=ref Fx(t);
        var team=Team(mine);
        int max=p.MaxHp,lost=max-p.Hp,gap=t.MaxHp-t.Hp,id=(int)m.Id;
        int slot=Array.IndexOf(p.SkillIds,(ushort)id);
        bool environment=BloodRules.IsEnvironment(Field,catalog);
        bool weather=Field is not (0 or 21 or 100) && !environment;
        var cast=new MoveEffects(this,p,t,m,miss);
        int count,n,hit;
        switch(id)
        {
            case 3463 or 3464 or 3465 or 3466:
                EagleCast(mine,p,t,m,miss);
                break;
            case 101: GrantImmunity(p,m.Id,4);break;
            case 241: cast.Hit(rate:Element(t,10)?2:1);break;
            case 437:
                if(!miss)cast.Control(1);
                break;
            case 1207:
                if(!miss){if(p.StageLockTurns==0)Up(p,0);cast.Hit();}
                break;
            case 1405:
                cast.Hit();
                // Forum 152843 #2108: five mutually exclusive outcomes, probabilities unknown.
                int branch = SkillRoll is int plannerSeed ? (mine ? plannerSeed : plannerSeed / 400) % 5 : Sample(mine,5,id);
                if (line.RecordedAccuracy && (mine ? line.MinePlannerRecoil : line.RivalPlannerRecoil))
                    branch = 4;
                switch (branch)
                {
                    case 0: Weaken(t,3,33); break;
                    case 1: if (!Curse(t)) cast.Fixed(175); break;
                    case 2: if (!t.Died && !cast.Control(4)) cast.Fixed(175); break;
                    case 3: cast.Delete(5); break;
                    case 4:
                        if (!p.Died)
                        {
                            Damage(p,max,self:true);
                            a.PlannerRecoil = true;
                        }
                        break;
                }
                break;
            case 1406:
                cast.Protect(6,true);
                Heal(p,max);
                break;
            case 1459:
                int empty=Empty(t);
                int random=SkillRoll is int roll?(mine?roll:roll/31)%31:(int)Math.Round(30*line.Roll);
                int flame=100*empty+75*Positive(t)+20+random;
                cast.Delete(2);
                cast.Fixed(flame);
                if(!Clear(t) && Talent(p,1))cast.Delete();
                break;
            case 1460:
                cast.Protect(4);
                Heal(p,max/2);
                if(Talent(p,1))Summon(5,9);
                break;
            case 363:
                cast.Hit();
                if(!miss && p.StageLockTurns==0 && RollActive(p,14))Up(p,2);
                break;
            case 432: cast.Hit(!first && a.EnemyHit?m.PowerValue:0);break;
            case 499: cast.Hit(40+30*t.Stages[1]);break;
            case 550:
                cast.Hit();
                if(!miss && !t.Died && !Element(t,8) && !t.Buffs.Exists(x=>x.Id is 5 or 6) &&
                    !RejectStatus(t,5) && RollActive(p,6)) t.Buffs.Add(new BuffInfo(5,1,0));
                break;
            case 591:
                if(miss)break;
                cast.Hit();
                if(Math.Abs(p.Level-t.Level)>10)cast.Fixed(30);
                break;
            case 1140:
                if(miss)break;
                n=a.Total;
                if(!first)Slot(t,enemy,-5);
                cast.Hit();
                if(!first && n>=2)cast.Fixed(n/2);
                break;
            case 1290:
                if(miss)break;
                cast.Hit(135*3*lost/(4*max)+20*p.Buffs.Select(x=>x.Id).Distinct().Count());
                Damage(p,max,self:true);
                break;
            case 1343:
                if(!t.ImmuneDebuff && t.StageLockTurns==0)Up(t,3,-2);
                foreach(var foe in Team(!mine))
                    if(!foe.Died && foe.StageLockTurns==0)Up(foe,3,-1);
                break;
            case 1330: case 1813: case 1814: case 1843: case 2120: case 2121: case 2122: case 2123:
            case 2144: case 2145: case 2146: case 2249: case 2250: case 2251:
                ReserveMove(p,t,m,enemy,first,miss);break;
            case 1812:
            case 500: case 1177: case 1447: case 1547: case 1575: case 1588: case 1648: case 1679: case 1681:
            case 1674: case 2155: case 2311: case 2314: case 2317: case 2355: case 2356: case 2357: case 2373: case 2374:
            case 2828: case 2829: case 2831: case 2909: case 2910: case 2911:
                LeagueMove(p,t,m,enemy,first,miss);break;
            case 1680 when p.Id==2348:
            case 2315: case 2830:
                FormulaMove(p,t,m,enemy,first,miss);break;
            case 1284:
                var backup=team.Where(q=>q!=p && !q.Died && q.Hp<q.MaxHp).MinBy(q=>q.Index);
                Damage(p,9999,self:true);
                if(backup!=null) {Heal(backup,backup.MaxHp/2); Up(backup,2,p.Stages[2]);}
                break;
            case 1369:
                var fallenAlly=team.Where(q=>q!=p && q.Died).MinBy(q=>q.Index);
                if(fallenAlly!=null) fallenAlly.Hp=(ushort)Math.Min(fallenAlly.MaxHp,2*p.Hp);
                Damage(p,9999,self:true);
                break;
            case 1400:
                cast.Fixed(Math.Min(500,50*Positive(t)));
                Weaken(t,3,Clear(t)?67:33);
                break;
            case 1313:
                if(!AdviceControl.Immune(t,3,Field) && !Element(t,2)) t.Buffs.Add(new BuffInfo(3,1,0));
                else if(!t.ImmuneDebuff && t.StageLockTurns==0 && t.Stages[1]>-6) {cast.Fixed(100);Up(t,1,-2);}
                else {cast.Fixed(200);cast.Delete(2);}
                break;
            case 444:
                if(!miss)
                {
                    if(!t.ImmuneDebuff && t.StageLockTurns==0) {Up(t,0,-2);Up(t,2,-2);}
                    Damage(p,p.Hp,self:true);
                }
                break;
            case 478: cast.Fixed(t.Hp/2);break;
            case 1562:
                if(miss) break;
                Heal(p,t.Hp-p.Hp);
                if(p.Pps.Sum(x=>(int)x)<t.Pps.Sum(x=>(int)x)) {cast.Delete(1); OtherPp(p,0,1);}
                break;
            case 1448:
                a.Frenzy=3;
                Pulse(p,t,id);
                break;
            case 1732:
                Summon(8,6);
                Cleanse(p);
                if(p.StageLockTurns==0) Up(p,0,2);
                Guard(p,m.Id,6,true);
                if(a.TigerArmor>0 && !t.ImmuneDebuff && t.StageLockTurns==0) Up(t,1,-1);
                break;
            case 1733:
                if(RejectStatus(t,6) || Element(t,8))
                {
                    cast.Delete(2);
                    Bench(!mine,Stat(p,0)*15/100+25*Math.Max(0,p.Stages[0]));
                }
                else if(!t.Buffs.Exists(x=>x.Id==6))
                {
                    t.Buffs.Add(new BuffInfo(6,1,0));
                    b.Toxic=0;
                }
                if(a.TigerArmor>0) Clear(t);
                cast.Hit();
                break;
            case 1734:
                var donor=team.Where(q=>q!=p && q.Hp>1).OrderByDescending(q=>q.Hp).ThenBy(q=>q.Index).FirstOrDefault();
                n=donor==null?0:donor.Hp-1;
                if(donor!=null)
                {
                    donor.Hp=1;
                }
                Heal(p,n);
                p.Shield=n*3/2;
                a.TigerArmor=2;
                break;
            case 1735:
                int offset=p.KnownPpAt(slot)%2==1?0:1;
                foreach(var q in team.Where(q=>!q.Died)) {Up(q,offset);Up(q,offset+2);}
                if(team.Where(q=>q!=p && !q.Died).MinBy(q=>q.Hp) is {} weakAlly)
                {Heal(weakAlly,weakAlly.MaxHp*3/10); OtherPp(weakAlly,0,1);}
                count=team.Count(q=>q.Died);
                if(count>0) Up(p,2,1+count*2/5);
                break;
            case 2591:
                if(miss) break;
                Summon(16,Math.Max(2,team.Count(q=>q!=p && Element(q,5))));
                bool slept=cast.Control(1),bound=Bind(t);
                if(slept && bound) cast.Fixed(999);
                else if(t.Stages[0]==0 && t.Stages[2]==0) {cast.Delete(1);cast.Refund();}
                else if(t.StageLockTurns==0) t.Stages[0]=t.Stages[2]=0;
                count=0;
                if(p.StageLockTurns==0)
                    for(int i=0;i<7;i++) if(p.Stages[i]!=0 && !(i==2 && p.Stages[i]>0))
                    {count++;p.Stages[i]=0;}
                n=p.Buffs.Select(x=>x.Id).Distinct().Count();
                p.Buffs.Clear(); a.BoundTurns=a.Confused=0; a.Paralyzed=false;
                if(count>0) {Up(p,6,-1);cast.Delete(1);}
                if(n>0) {Up(p,4,-1);cast.Refund();}
                if(count+n>0) p.StageLockTurns=3;
                hit=80+60*(count+n);
                cast.Fixed(hit);Heal(p,hit);
                break;
            case 2796:
                cast.Protect(6,true);Heal(p,max);
                if(Field!=21)SetField(0,0);
                break;
            case 2797:
                if(Array.IndexOf(p.SkillIds,(ushort)2796) is >=0 and var finale && p.KnownPpAt(finale)==0)
                    Guard(p,m.Id,1,false);
                Requiem(mine,p,t);cast.Repeat(3);break;
            case 2798:
                if(miss) break;
                if(!cast.Control()) {cast.Delete(1);a.WindDodge=first;}
                if(!p.Stages.Skip(1).Any(x=>x>0) && Positive(t)>0)
                    Up(p,Stat(t,0)>=Stat(t,2)?1:3);
                else if(Positive(p)>0)
                {
                    int own=Positive(p),foe=Positive(t);
                    count=(Clear(p,true)?own:0)+(Clear(t)?foe:0);
                    if(count>0)SetField(21,Math.Min(3,count));
                }
                else if(Positive(t)==0) cast.Delete(1);
                cast.Hit(10*team.Concat(Team(!mine)).Count(q=>Element(q,16)||Element(q,17)||Element(q,7)));
                break;
            case 2799:
                count=Math.Min(2,Bad(p)); Cleanse(p);
                if(count>0) cast.Refund(count); else Slot(t,enemy,-2);
                if(p.Stages[0]<2) Up(p,0);
                if(miss) break;
                hit=cast.Hit((Stat(p,1)+Stat(p,3))*(first?10:8)/100);
                if(first) Heal(p,hit*3/10);
                else
                {
                    cast.Refund();
                    if(BattleMatchup.Relation(m.Property,catalog.Spirit(t.Id),Field,false)<0) Slot(p,id,1);
                }
                break;
            case 3744:
                Cleanse(p);
                Heal(p,max/2);
                Guard(p,m.Id,6,false);
                break;
            case 3746:
                if(miss) break;
                n=Energy(p);
                if((a.SeaTargets&(1<<t.Index))==0)
                {
                    a.SeaTargets|=1<<t.Index;
                    Guard(p,m.Id,3,false);
                    foreach(var q in team) Heal(q,max/4);
                }
                if(Team(!mine).Find(q=>q!=t && q.Died && Fx(q).Painted) is {} dead)
                {
                    Fx(dead).Painted=false;
                    AddEnergy(p);
                    a.SeaDrain=true;
                }
                if(a.SeaDrain) cast.Delete(2);
                a.SeaDefense=true;
                cast.Hit(10*n);
                // 15:08 R21 首次着色也波及30，实际写入和储能仍交给 FinishPainting。
                int painted=Colors(!mine,true);
                if(!t.Died && !b.Painted && Talent(p,114) && Colors(!mine)<3)painted++;
                Bench(!mine,30*painted);
                break;
            case 3747:
                if(miss) break;
                n=(3*Energy(p)+9)/10;
                Slot(t,b.LastSkill,-2-n);
                if(p.Stages[2]<=1) p.Stages[2]=n;
                if(Positive(t)>0 && !Clear(t)) AddEnergy(p);
                cast.Hit();
                break;
            case 3748:
                count=a.Charge;
                Heal(p,150+30*Colors(!mine));
                p.SetKnownPp(slot,0); cast.Refund(); cast.HealTeam(max/5);
                void Support(SpiritState q,int percent,int stat)
                {
                    Supply(q,percent);
                    Up(q,stat); if(!q.ImmuneDebuff) Up(q,stat,-1);
                }
                var bench=team.Where(q=>q!=p && !q.Died);
                var small=count>=3 ? bench.MinBy(q=>(q.MaxHp,q.Index)) : null;
                var sketch=count>=5 ? bench.FirstOrDefault(q=>Fx(q).Sketch) : null;
                if(small!=null) Support(small,25,0);
                if(sketch!=null) Support(sketch,15,6);
                break;
            case 86: cast.Repeat(3); break;
            case 456: cast.Hit(); if(!p.ImmuneDebuff) Up(p,2,-2); break;
            case 614:
                a.SnowHitsLeft=0;
                if(!miss && SnowHit(p,t))a.SnowHitsLeft=5;
                break;
            case 1132: UseFallenTreatment(p,t,first);break;
            case 1310: cast.Fixed(Math.Min(500,3*lost/2+50*Bad(p)+10)); Cleanse(p); break;
            case 1442:
                int ailments=Bad(p);
                Cleanse(p);
                cast.Fixed(Math.Min(500,10+3*lost/2+50*ailments));
                break;
            case 1455: Weaken(t,3,75); cast.Hit(); break;
            case 1457:
                count=cast.Control(4)?1:0;
                if(!Element(t,8) && !t.Buffs.Any(x=>x.Id==5) && !RejectStatus(t,5))
                {
                    if(!TryTransferFallenAilment(t,5))t.Buffs.Add(new BuffInfo(5,1,0));
                    count++;
                }
                if(count<2 && !t.ImmuneDebuff && t.StageLockTurns==0 && t.Stages[3]>-6)
                {
                    int before=t.Stages[3];
                    Up(t,3,-2);
                    if(t.Stages[3]<before || b.FallenTreatment)count++;
                }
                if(count<2) {cast.Fixed(125);count++;}
                if(count<2 && !t.Died && !QueueExpel(t)) a.WindDodge=first;
                break;
            case 1486: Up(p,0); if(Draw(mine)%2!=0) Up(p,4); cast.Hit(); break;
            case 1565:
                if(Bad(p)>0 && enemy>0) {Up(p,4,-2);Slot(t,enemy,-255);}
                else if(Negative(p)==0 && Positive(p)>=3)
                {
                    for(int i=0;i<7;i++) if(p.Stages[i]>0) p.Stages[i]/=2;
                    Change(p,slot,1);
                }
                a.Reflect=first; Guard(p,m.Id,1,false); break;
            case 1566: cast.Fixed(50+100*Empty(p)+60*Negative(p)); break;
            case 1605:
                cast.HealTeam(max*3/10); Up(p,2); GrantImmunity(p,m.Id,2);
                if(team.Where(q=>q!=p && !q.Died).MinBy(q=>q.Hp) is {} low)
                {
                    for(int i=0;i<4;i++) if(catalog.Skill(low.SkillIds[i]) is {} sk && Refundable((int)sk.Id)) Slot(low,(int)sk.Id,1+sk.PpMax*3/10);
                    Up(low,0);Up(low,0,-1);
                }
                if(Has(p,1604)) Heal(p,max*4/10);
                break;
            case 1606: cast.Refund(); if(p.Hp*10<max*3) cast.Fixed(9999); break;
            case 1608: if(!miss) {Invert(t); if(first) a.ReverseIncoming=1; cast.Hit();} break;
            case 1764:
                if(!Element(t,8) && !RejectStatus(t,6) && !t.Buffs.Exists(x=>x.Id==6))t.Buffs.Add(new BuffInfo(6,1,0));
                cast.Fixed(gap*35/100);
                // 蔷薇形态删最近主动技能，自动带出不覆盖。只有威力段需要命中。
                Slot(t,b.LastActive,-5);
                cast.Hit(); break;
            case 1844:
                SetField(21,2);
                count=t.Stages.Count(x=>x>0); n=t.Stages.Count(x=>x<0);
                if(count>n) {if(!miss) {cast.Fixed(40*count);Heal(p,40*count);} Clear(t);}
                if(n>count && !t.ImmuneDebuff) for(int i=0;i<7;i++) t.Stages[i]=Math.Max(0,t.Stages[i]);
                cast.Hit(n>count?30*n:0); break;
            case 1991:
                if(Items(t)==0 || Clear(t,both:true)) Shield(p,200);
                else a.PowerBlock=true;
                break;
            case 1992:
                count=++b.Hunt;
                n=t.MaxHp*count/10;
                cast.Fixed(n); Heal(p,n);
                foreach(ushort skill in t.SkillIds)
                    if(skill!=0 && catalog.Skill(skill) is {} hunted)
                        Slot(t,skill,-((hunted.PpMax*count+9)/10));
                if(count>=3) {OtherPp(p,0,1); b.Hunt=0;}
                cast.Hit(); break;
            case 1993:
                cast.Protect(5,true);
                Heal(p,max*(environment || weather?50:80)/100);
                if(environment || weather) Summon(environment?5:13,6);
                break;
            case 1994:
                if(miss) break;
                if(!cast.Control()) Up(p,2);
                Bench(!mine,(int)(Boosted(p,2)*.15));
                break;
            case 2022: cast.Protect(4,false,6,6); Heal(p,Math.Max(max/5,max*6/10-p.Shield)); break;
            case 2023:
                // Freeze the power bonus before stealing. Reset the target before the damage roll.
                count=p.Stages.Count(x=>x>0);
                bool resistant=BattleMatchup.Relation(m.Property,catalog.Spirit(t.Id),Field,false)<0;
                bool blocked=false;
                for(int i=0;i<7;i++)
                {
                    if(t.Stages[i]==0)continue;
                    if(t.Stages[i]>0 && !resistant && t.ImmuneDebuff){blocked=true;continue;}
                    if(t.StageLockTurns>0 && !resistant)continue;
                    t.Stages[i]=0;
                    Up(p,i);
                }
                if(blocked)Up(p,0);
                if(!miss){cast.Control();if(first)b.Reverse=true;cast.Hit(30*count);}
                break;
            case 2024:
                n=Negative(p)>0 || Empty(p)>0?2:1;
                Cleanse(p);cast.Delete(n);Clear(t,both:true);
                if(weather || environment)Guard(p,m.Id,2,false);
                if(!a.EnemyHit)cast.Refund();break;
            case 2026:
                // 毁灭重拳按出手时的目标和精力差结算，只有威力段能落空。
                a.HeavyPunch=2;
                if(p.Hp<t.Hp)a.Critical=true;
                else
                {
                    n=FixedDamageForecast.HeavyPunchFixed(p,t,Stat(p,0));
                    cast.Fixed(n);
                    Bench(!mine,n*3/10);
                }
                cast.Hit();
                break;
            case 2132:
                if(first)
                {
                    if(miss) break;
                    int resist=t.Stages[3];
                    t.Stages[3]=0;
                    hit=cast.Hit();
                    t.Stages[3]=resist;
                    if(hit>0 && p.Stages[2]<3 && p.StageLockTurns==0) Up(p,2);
                }
                else
                {
                    hit=cast.Hit();
                    if(hit>0) Bench(!mine,hit*4/10);
                    if(p.StageLockTurns==0)
                    {
                        if(Field==7)
                        {
                            p.Stages[4]=-Math.Abs(p.Stages[4]);
                            if(!p.ImmuneDebuff) Up(p,4,-2);
                        }
                        else if(weather)
                        {
                            p.Stages[4]=Math.Abs(p.Stages[4]);
                            Up(p,4,2);
                        }
                    }
                }
                if(Field==7) Heal(p,hit*3/10);
                break;
            case 2324:
                if(team.Sum(q=>q.MaxHp-q.Hp)*10>team.Sum(q=>q.MaxHp)*3) Shield(p,300);
                cast.Protect(5,true); bool fallen=team.Count(q=>q.Died)>=2;
                Heal(p,fallen?max:max/5); cast.HealTeam(max*(fallen?2:1)/5); break;
            case 2325:
                if(!miss && !cast.Control()) {cast.Delete(1); Change(p,0,2);}
                cast.Hit(first?30:0);
                if(first) cast.Fixed(100+10*Items(p)); else if(a.Hurt) cast.Fixed(a.LastHit*6/10); else Slot(t,enemy,-3);
                break;
            case 2326:
                if(!miss) Slot(p,2324,2);
                if(Positive(t)>0) {if(!t.ImmuneDebuff) Invert(t);} else Up(p,0);
                cast.Hit(); cast.Repeat(1); break;
            case 2380: DianaClear(p,t,cast); break;
            case 1038: IceShatter(t,cast,miss); break;
            case 2447:
                cast.Protect(6,true,AdviceField.CanSummon(Field,13,catalog)?13:5,6);
                Shield(p,150);
                Heal(p,max*(t.TalentId>0 && t.TalentLevel>0?70:35)/100);
                break;
            case 2448:
                n=Boosted(p,2)<Boosted(t,2)?(int)((Boosted(p,1)+Boosted(p,3))/10):0;
                cast.Hit(n);
                cast.Fixed(Math.Max(60,15*(team.Count(x=>!x.Died)+Team(!mine).Count(x=>!x.Died))));
                if(b.Hunt==1) Up(p,3);
                if(b.Hunt==2 && p.Hp*10<max*3) a.HuntDodge=true;
                break;
            case 2321:
                cast.Protect(6,true);
                b.DarkHealTurns=6;
                Heal(p,DarkBench(!mine,10,15));
                break;
            case 2322:
                if(AdviceField.CanSummon(Field,5,catalog)) {Summon(5,6);a.WindDodge=true;}
                a.SoulBlade=3;
                SoulBlade(mine,p,t);
                break;
            case 2323:
                if(miss)break;
                bool suffered=a.EnemyHit;
                bool batLow=p.Hp*2<max;
                bool improved=batLow || weather || environment;
                bool strongest=weather && batLow;
                cast.Hit();
                if(!t.Died && !cast.Control())cast.Refund();
                Slot(t,b.Previous,-3);
                if(!suffered){Heal(p,max/2);cast.Refund();}
                else
                {
                    Heal(p,lost*(strongest?55:improved?45:35)/100);
                    int ratio=strongest?15:improved?12:10;
                    DarkBench(!mine,ratio,ratio);
                }
                break;
            case 2481:
                Change(p,Enumerable.Range(0,4).Where(i=>p.SkillIds[i]!=0).MinBy(i=>p.KnownPpAt(i)),Negative(p));
                if(!AdviceField.CanSummon(Field,5,catalog)) Up(p,3);
                cast.Protect(7,true,5,8); Heal(p,max/2);p.Stages[1]=Math.Max(1,p.Stages[1]); break;
            case 2482:
                if(miss) break;
                a.EyeBlocked=!cast.Control();
                a.EyeFailed=!AdviceField.CanSummon(Field,13,catalog);
                Summon(13,5);Guard(p,m.Id,2,Has(p,2481));
                a.EyeTurns=5;
                DarkEye(mine,p,t,enemy,false);
                break;
            case 2483:
                if(p.StageLockTurns==0)p.Stages[2]=Math.Clamp(p.Stages[2]+1,1,4);
                b.Layers=LayerPolicy.Add(b.Layers);
                LayerRefund(mine,p,b.Layers==3);
                if(b.Layers==3) {cast.Delete(1); cast.Refund();}
                cast.Hit(b.Layers>=2?15:0);break;
            case 2484:
                bool failed=Field!=13 && !AdviceField.CanSummon(Field,13,catalog);
                if(Field!=13) Summon(13,3);
                int removed=0;
                if(failed && b.LastSkill>0 && Array.IndexOf(t.SkillIds,(ushort)b.LastSkill) is >=0 and var lastSlot)
                {
                    int prior=t.KnownPpAt(lastSlot)??0;
                    Slot(t,b.LastSkill,-3);
                    removed=prior-(t.KnownPpAt(lastSlot)??0);
                }
                hit=cast.Hit(removed*30);
                if(Field==13) {cast.Delete(State.WeatherLeft>4?2:1);if(State.WeatherLeft<=4) Heal(p,hit/2);}
                break;
            case 2635:
                if(!AdviceField.CanSummon(Field,13,catalog)) cast.Delete(1);
                cast.Protect(6,true,13);
                if(p.Hp*4<max && a.Marks>0)
                {
                    a.Marks=0; p.SetKnownPp(slot,0); Heal(p,max);
                    foreach(ushort x in p.SkillIds) if(x is not (0 or 2635 or 2637)) Slot(p,x,4);
                }
                else Heal(p,Math.Min(500,max/4+lost));
                break;
            case 2636:
                if(miss) break;
                a.WindDodge=first;
                if(!cast.Control()) Slot(t,b.LastSkill,-2-(a.Marks>=3?a.Marks/2:0));
                int cmp=Stat(t,0).CompareTo(Stat(t,2));
                hit=cast.Hit(rate:cmp==0?2:1);
                if(cmp>0) cast.Fixed(Math.Min(150,Stat(t,0)/2));else if(cmp<0) Up(p,3);else Heal(p,hit/2);
                break;
            case 2637:
                if(miss) a.Marks+=2;
                else if(t.Hp<300) {cast.Fixed(999); Slot(p,2635,1);}
                else
                {
                    int scale=Element(t,7)||Element(t,16)||Element(t,17)?8:5;
                    a.TailBonus=a.Previous==id?a.TailBonus+Math.Min(70,30+scale*a.Marks):0;
                    cast.Hit(a.TailBonus); Heal(p,max*3/10); a.Marks++;
                }
                break;
            case 2807:
                if(miss) break;
                hit=cast.Hit((first?50:0)+(Element(t,4)||Element(t,13)||Element(t,17)?20:0));
                if(p.Hp*2>max) cast.Fixed(40+25*Math.Abs(p.Stages[4]));else Shield(p,150);
                if(!first) Bench(!mine,hit/5); break;
            case 2855:
                cast.Protect(6,true,22); Heal(p,max/2);
                if(p.Hp*4>=3*max) Damage(p,10+(max-p.Hp)/5,self:true);else Heal(p,100);
                break;
            case 2856:
                cast.Protect(2,field:6,duration:5); Array.Clear(p.Stages); Heal(p,lost*3/10); a.WindDodge=first;
                foreach(var x in t.SkillIds)if(Attack(x)==Attack(a.Previous))Slot(t,x,-2);
                if(a.Previous is not (2856 or 2858)) Slot(p,a.Previous,1);
                n=Math.Min(120,80+gap/10); cast.Fixed(n); if(first) Damage(p,n,self:true); cast.Repeat(1);break;
            case 2858:
            {
                // 睡眠和沉睡共用状态 1。任意一项不免疫时走同类群删。
                if(WuAbnormalImmune(t) || VioletRules.TripleImmune(t,Field))
                {
                    Slot(t,b.Previous,-3);
                    cast.Refund();
                }
                else
                {
                    if(!Has(p,2858))Guard(p,m.Id,3,Has(p,2855));
                    OtherPp(p,0,1);
                    if(enemy>0 && catalog.Skill((uint)enemy) is {} chosen)
                        foreach(ushort x in t.SkillIds)
                            if(x!=0 && catalog.Skill(x) is {} other && (other.DamageType==3)==(chosen.DamageType==3))
                                Slot(t,x,-4);
                    // 203905 R18～20、25：同类群删时先出现 10 点回复，再结算自伤。
                    Heal(p,10);
                }
                // 判定一次。自伤与固伤独立于锁强，强制置级也不能穿过锁强。
                int hp=p.Hp;
                double rate=1;
                if(hp*4>=3*max)
                {
                    int amount=Math.Min(120,50+(hp*4-3*max)*45/400);
                    Damage(p,amount,self:true);
                    cast.Fixed(amount);
                    if(p.StageLockTurns==0)p.Stages[2]=1;
                }
                else
                {
                    if(p.StageLockTurns==0)p.Stages[2]=0;
                    rate+=.7*(max-hp)/max;
                }
                cast.Hit(rate:rate);
                break;
            }
            case 2857:
                if(t.StageLockTurns==0 && !t.ImmuneDebuff) {t.Stages[0]=Math.Min(0,t.Stages[0]); t.Stages[2]=Math.Min(0,t.Stages[2]);}
                cast.Delete(enemy>0 && b.Previous>0 && Attack(enemy)==Attack(b.Previous)?2:1);
                if(a.Ladder.Spirit && a.Ladder.Clears<3 && environment)
                {SetField(0,0);a.Ladder.Clears++;}
                double deerRate=1;
                if(p.Hp*4>=3*max)
                {
                    if(p.StageLockTurns==0)p.Stages[2]=Math.Min(1,p.Stages[2]);
                    n=Math.Min(120,50+(p.Hp-3*max/4)*45/100);
                    cast.Fixed(n); Damage(p,n,self:true);
                }
                else
                {
                    if(p.StageLockTurns==0)p.Stages[2]=0;
                    deerRate=1.4;
                    cast.HealTeam(50+(3*max/4-p.Hp)*15/100);
                }
                if(!miss)
                {
                    int power=PowerRoll(p,t,m,rate:deerRate);
                    hit=ApplyPower(p,t,m,power);
                    // 场下波及按限伤前的威力结算。R16 前台限伤200，场下仍各扣69。
                    if(hit>0)Bench(!mine,Math.Min(100,power/5));
                }
                break;
            case 3022:
                if(p.Hp<=t.Hp) cast.Fixed(80);
                Slot(t,enemy,-1); Bench(!mine,30);cast.Hit(Math.Min(100,2*Math.Abs(Speed(p)-Speed(t))));break;
            case 3069: case 3070:
                p.RemoveGuard(id==3069?3070u:3069u);
                if(id==3070) ClearAbnormal(p);
                Heal(p,max*6/10);
                Guard(p,m.Id,5,false);
                Summon(id==3069?8:16,5);
                break;
            case 3071:
                Summon(16,3); cast.Delete(Math.Min(3,1+(Negative(p)+4)/5));
                cast.Hit(p.Hp/5,Math.Max(0,-p.Stages.Min()));
                n=Stat(p,2)/10; cast.HealTeam(n); Heal(p,n); Cleanse(p);cast.Refund();break;
            case 3072:
                if(miss) break;
                // 先取敌方最高正强供本次伤害借用。仅净化异常能触发强清，净化负强不算。
                int borrowed=SuoRules.VineStage(t);
                bool purged=p.Buffs.Any(x=>BuffNames.Status(x.Id).Length>0) || a.Paralyzed || a.Confused>0 || a.BoundTurns>0;
                int vinePower=SuoRules.VineBonus(p);
                int vineSplash=Stat(p,2)/10;
                Cleanse(p);
                if(purged) Clear(t,true);
                cast.Hit(vinePower,borrowed);
                Bind(t); Slot(t,b.Previous,-2);
                foreach(ushort x in p.SkillIds) if(x!=id && catalog.Skill(x)?.Property==8) Slot(p,x,1);
                Bench(!mine,vineSplash);
                if(p.Hp*2<=max && !p.Died) Shield(p,(max-p.Hp)*3/10,ShieldMode.Replace,120);
                break;
            case 3276:
                cast.Protect(6,true);
                if(first) b.HalfHeal=true;
                hit=PowerRoll(p,t,m);
                ApplyPower(p,t,m,hit);
                Heal(p,(first?200:300)+Math.Min(300,hit)); break;
            case 3277:
                if(!Element(t,8) && !RejectStatus(t,5)) t.Buffs.Add(new BuffInfo(5,1,0));
                Clear(t,Positive(t)>Negative(t),true);
                // 1月2日天梯，连续蓄力在物攻+2后不再提升。
                if(p.Stages[0]<2)Up(p,0);
                Summon(AdviceField.CanSummon(Field,13,catalog)?13:8,4); cast.PowerWithFixedHits(1); break;
            case 3278:
                if(miss) break;
                cast.Control();
                cast.PowerWithFixedHits(2);
                Heal(p,150); cast.Delete(1);
                if(weather) Slot(t,b.LastSkill,-1);
                if(environment) {Bench(!mine,100);Heal(p,100);cast.HealTeam(100);}
                break;
            case 3279:
                cast.PowerWithFixedHits(3);
                if(p.Died)break;
                if((State.Round+1)%2==1) Slot(p,first?id:a.Previous,1);
                else cast.Refund();
                if(p.Hp*2<=max)
                {
                    var spent=team.Where(q=>q!=p && ClawEffects.Exhausted(q)).ToArray();
                    if(spent.Length>0)
                    {
                        foreach(var q in spent) q.Hp=0;
                        // Compare only after the last hit and any resulting revival.
                        var outcome=ClawEffects.Compare(p.Hp,t.Hp);
                        State.Claws=State.Claws.Trigger(mine,outcome,State.CombatType==2);
                        if(outcome==ClawTrigger.Shield)
                        {
                            int difference=p.Hp-t.Hp;
                            Damage(p,difference,self:true);
                            p.Shield=difference;
                        }
                    }
                }
                break;
            case 3390:
                cast.Delete(1); if(!Clear(t)) a.PriorityPenalty=-1;
                if(!first) cast.Repeat(1);
                cast.Hit(10*(m.PpMax-(p.KnownPpAt(slot)??0))); if(p.KnownPpAt(slot)<=1) Change(p,slot,2);break;
            case 3407:
                if(!cast.Control()) cast.Delete(1);
                if(!t.ImmuneDebuff) Up(t,4,-1);
                if(first) {Slot(t,enemy,-2);cast.Hit(50*(1+a.Marks));a.Marks=0;}
                else {for(int i=0;i<4;i++) if(p.KnownPpAt(i)==0) Change(p,i,2);Up(p,4);a.Marks=Math.Min(2,a.Marks+1);cast.Hit();}
                break;
            case 3408:
                if(miss) break;
                if(p.Stages[4]<3) Up(p,4);
                hit=cast.Hit();cast.Fixed(FixedFromPower(hit,10*Math.Abs(p.Stages[4]-t.Stages[4]),200));
                if(Speed(p)>Speed(t)) {cast.Refund();cast.Fixed(FixedFromPower(hit,20,100));}
                n=p.Hp%4;Damage(p,n,self:true);cast.HealTeam(n*60);break;
            case 3412:
                if(miss) break;
                if(cast.Control(4))
                {
                    int highest=Enumerable.Range(0,4).MaxBy(i=>catalog.Skill(t.SkillIds[i])?.Speed??-1);
                    Slot(t,t.SkillIds[highest],-3);OtherPp(p,0,1);
                }
                else
                {
                    Slot(t,b.LastSkill,-1);
                    if(Empty(p)>0) foreach(ushort x in t.SkillIds) if(catalog.Skill(x) is {} sk) Slot(t,x,-((sk.PpMax+9)/10));
                }
                cast.Refund();Summon(3,3);
                if(a.Marks>=3) {a.Marks-=3; cast.Fixed(FixedFromPower(cast.Hit(68),60,180));} else cast.Hit();
                break;
            case 3413:
                Summon(6,3); if(p.Stages[2]<3) Up(p,2);
                Shield(p,150);
                if(first) cast.HealTeam(Math.Min(150,50*a.Marks));else Bench(!mine,Math.Clamp(a.Total/2,50,150));
                cast.Hit(); a.Storm=2; break;
            case 3653:
                cast.Protect(6,false,6);
                Shield(p,p.Hp/2+150,ShieldMode.Stack,600);
                cast.Hit();
                break;
            case 3654:
                if(miss) break;
                Reveal(mine,p,t,cast);
                break;
            case 3655:
                // 光之守护期间的星瀚伤害差异见 BattleSimulation.Dragonfly.cs 的待复核记录。
                if(miss) break;
                if(!a.Hurt && environment)SetField(0,0);
                if(p.AbsorbingShield>0) cast.Fixed(DragonflyRules.ShieldHit(p.AbsorbingShield));else cast.Control();
                if(a.Target==t.Index)
                {
                    if(p.Stages[2]<2 && p.StageLockTurns==0) Up(p,2);
                    a.StarFollowRound=State.Round+1;
                    cast.Delete(1);
                }
                else
                {
                    cast.Delete(2);
                    for(int i=0;i<4;i++) if(p.KnownPpAt(i)==0 && catalog.Skill(p.SkillIds[i])?.DamageType==3) Change(p,i,1);
                }
                a.Target=t.Index;
                SpendDragonflyStorage(p);
                cast.Hit(Math.Min(80,lost/5));break;
            case 3669:
                Cleanse(p); Heal(p,max/2);
                Guard(p,3669,6,true);
                Summon(a.Lucifer.Fallen?5:22,6);
                break;
            case 3670:
                if(miss) break;
                a.Lucifer.LureTarget=t.Index;
                a.Lucifer.LureMove=enemy>0?enemy:0;
                a.Lucifer.LureLeft=3;
                n=Math.Min(200,lost/4+20*a.Lucifer.Marks);
                Heal(p,n);cast.Fixed(n);
                break;
            case 3671:
                if(miss) break;
                n=20*a.Lucifer.Marks;
                bool dawn=Field==22,immune=!cast.Control();
                Slot(t,enemy,immune && dawn?-4:-3);
                if(dawn) GainSly(p);
                if(a.Lucifer.Fallen)
                {
                    Summon(13,3);
                    b.Lucifer.Delay=true;
                    b.Lucifer.DelayRound=State.Round;
                }
                int layers=a.Lucifer.Marks;
                if(layers>0 && p.Stages[2]<2 && p.StageLockTurns==0) Up(p,2);
                hit=cast.Hit(n);
                if(layers>0 && Element(t,18) && !t.Died)
                {
                    int drain=Math.Min(120,t.MaxHp*15/100);
                    cast.Fixed(drain);Heal(p,drain);
                }
                if(layers>=2) cast.Fixed(FixedFromPower(hit,50,150));
                break;
            case 3672:
                if(miss) break;
                bool morning=a.Lucifer.Star && !a.Lucifer.Fallen;
                bool demon=morning && Element(t,16);
                n=a.Lucifer.NoDecay?0:-20*a.Lucifer.Marks;
                if(weather && Field!=13) Summon(22,3);
                Curse(t);
                cast.Delete(demon?2:1);
                if(demon && p.StageLockTurns==0) Up(p,2);
                if(Field==5 && morning)
                {
                    SalemFieldChanged(Field,0);
                    State.WeatherId=0;State.WeatherEndRound=0;
                    if(p.StageLockTurns==0) Up(p,2);
                }
                else if(Field==5 && a.Lucifer.Fallen)b.Lucifer.HealCut=3;
                cast.Hit(n,rate:b.Lucifer.Lured?1.2:1);
                if(!morning && a.Lucifer.Fallen && t.Died)a.Lucifer.NoDecay=true;
                break;
            case 3916:
                cast.Control(); n=Math.Min(lost,max*12/100); Heal(p,n);cast.Fixed(n);
                if(Has(p,3915)) p.GetOrCreateGuard(3915).Turns--;
                if(Field!=4) Summon(4,4);a.Empowered=true;cast.Hit();break;
            case 3917:
                Slot(t,enemy,-3);if(first) Summon(4,3);
                int stat=Stat(t,1)<Stat(t,3)?0:2;p.Stages[stat]=Math.Max(1,p.Stages[stat]);
                if(a.Empowered)
                {
                    a.Empowered=false;n=Math.Min(150,30+t.Hp*15/100);cast.Fixed(n);Heal(p,n);
                    t.Stages[0]=Math.Min(0,t.Stages[0]);t.Stages[2]=Math.Min(0,t.Stages[2]);a.WindDodge=first;
                }
                cast.Hit();break;
            case 3919:
                cast.Delete(first?2:1);
                n=enemy>0?catalog.Skill((uint)enemy)?.PowerValue??0:0;
                hit=cast.Hit(Math.Min(70,enemy==b.Previous?n:n*4/10));if(n>0 && enemy==b.Previous) cast.Fixed(FixedFromPower(hit,25,150));break;
            case 3991:
                cast.Protect(6,true,6);Heal(p,max/2);cast.Hit(Math.Min(40,4*(enemy>0?catalog.Skill((uint)enemy)?.PpMax??0:0)));break;
            case 3992:
                ResolveChaiKeAttack(p,t,cast,miss);break;
            default: ApplyCatalogMove(p,t,m,enemy,first,miss); break;
        }

    }

    private void TigerRetaliation(SpiritState tiger,SpiritState attacker)
    {
        if(RejectStatus(attacker,3) || Element(attacker,2))
        {
            OtherPp(attacker,0,-1);
            OtherPp(tiger,1734,1);
        }
        else if(!attacker.Buffs.Exists(x=>x.Id==3))
        {
            attacker.Buffs.Add(new BuffInfo(3,1,0));
            if(attacker.StageLockTurns==0) Up(attacker,0,-2);
        }
    }
}
