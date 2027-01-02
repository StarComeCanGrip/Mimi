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
    private void MarkShatteredRock(SpiritState source,SpiritState target,uint round)
    {
        ref var mark=ref Fx(target).Ladder.Visit;
        if(mark.RockThrough==uint.MaxValue)return;
        mark.RockSource=source.Index;
        mark.RockThrough=round+2;
    }

    private void ExtendShatteredRockOnExit(SpiritState source,SpiritState target,uint round)
    {
        ref var mark=ref Fx(target).Ladder.Visit;
        if(mark.RockSource==source.Index && mark.RockThrough>=round)
            mark.RockThrough=uint.MaxValue;
    }
    private static void Ice(SpiritState p,int count)=>p.FrostPact=Math.Min(15,p.FrostPact+count);
    private int FrostMagicBonus(SpiritState p) => Fx(p).Ladder.Visit.IceTier is >=6 and var tier ? 80+20*tier : 0;
    private double FrostBoostedMagic(SpiritState p) =>
        (Stat(p,2)+FrostMagicBonus(p))*BattleDamageCalculator.StageMultiplier(p.Stages[2]);
    private void ReleaseLadderExpulsionGuard(bool mine)
    {
        var active=Lead(mine);
        foreach(var pet in Team(mine))pet.ImmuneExpel=pet==active && (Fx(pet).Ladder.Visit.IceTier>=6 || Has(pet,3694) || Has(pet,1743));
    }
    private void ReleasePersonalExpulsionGuard(SpiritState p)
    {
        var team=Team(p.SimulationSlot<State.MySpirits.Count);
        p.ImmuneExpel=team.Count>1 && team.All(q=>q.ImmuneExpel);
    }
    private static bool MachineMove(int id)=>id is >=2638 and <=2640;
    private static void SealBlade(ref LadderState state,SpiritState victim,int move)
    {
        if(move<=0)return;
        int slot=Array.IndexOf(victim.SkillIds,(ushort)move);
        if(slot is <0 or >=4)return;
        state.BladeSeals|=3<<(slot*2);
    }

    private static bool ConsumeBlade(ref LadderState state,int slot)
    {
        if(slot is <0 or >=4 || (state.BladeSeals & (3<<(slot*2)))==0)return false;
        state.BladeSeals-=1<<(slot*2);
        return true;
    }
    private bool ConsumeBlade(SpiritState p,int move)
    {
        ref var state=ref Fx(p).Ladder;
        return state.BladeSeals!=0 && ConsumeBlade(ref state,Array.IndexOf(p.SkillIds,(ushort)move));
    }
    private int MachineChanges(SpiritState p)=>p.SkillIds.Count(id=>catalog.Skill(id)?.DamageType==3);
    // 机甲受击数仍可达8。2027-01-01 的10份回放中，电浆雨首段回血封顶300，
    // 试按同一个5次上限计算两招增威，8段里6段中值更近，18:30 R12 不再误判击倒。
    // 反例：15:08 R9 铦钢刃实扣78，74→65；15:30 R4 电浆雨实扣96，103→86。
    // 这是暂定的技能取值上限，不改变血脉的减伤计数或偶数登场的限伤计数。
    private static int MachineCharge(in VisitState visit)=>visit.NoChargeObserved?0:Math.Min(5,visit.Reduction);
    private static int MachineShellLimit(SpiritState p,int triggers)=>(Carries(p,1571)?120:90)*(1+triggers);
    private int MachineIronShield(SpiritState p)
    {
        var panel=Fx(p).Panel;
        var gear=BattleGear.From(p);
        var guardian=p.SimulationSlot<State.MySpirits.Count?State.MyGuardianStats:State.RivalGuardianStats;
        int defense=panel.Defense-(gear?.Defense??0)-(guardian?.Defend??0);
        int resistance=panel.Resist-(gear?.Resist??0)-(guardian?.MagicDefend??0);
        return Math.Max(0,(defense+resistance)/2);
    }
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
                else if(defense && !a.WallUsed){a.WallUsed=true;a.Wall=3;Shield(p,p.MaxHp,ShieldMode.Replace);}
                else if(!defense)a.Counter=2;
                break;
            case 1841:
                int lost=p.MaxHp-p.Hp;
                if(first)Up(p,0);
                // 20:39 R47、48 前台受限为 200，场下实际各掉 240。
                int cloudPower=miss?0:PowerRoll(p,t,m);
                ApplyPower(p,t,m,cloudPower);
                if(!first)c.Fixed(lost/2);
                if(!first && PpOf(p,id)>0)
                    for(int slot=0;slot<4;slot++)
                        if(p.SkillIds[slot] is not (0 or 1838 or 1839))Change(p,slot,1);
                if(Field==18)SplashHighest(t,Math.Min(240,cloudPower));
                else Slot(t,Fx(t).LastActive,-2);
                if(!Has(p,1839))Up(p,4,-1);
                break;
            case 1842:
                double gap=Boosted(p,4)-Boosted(t,4);
                bool boss=State.CombatType==2;
                c.Fixed(boss?200:40+(int)(Math.Abs(gap)/2));
                if(!boss && gap<0)c.Fixed(60);
                MarkShatteredRock(p,t,State.Round+1);
                if(Has(p,1839))c.Fixed(Math.Min(180,30*StageTotal(p)));
                else
                {
                    n=Positive(t);
                    for(int i=0;i<7;i++)t.Stages[i]=Math.Min(0,t.Stages[i]);
                    c.Delete(Math.Min(3,n));
                }
                break;
            case 1840:
                // 混乱误指时，首段恐惧、删PP、物防和伤害使用同一个目标。
                // 只认录像中的目标，不从自身损血反推，避免反弹被当成混乱。
                if(!follow && line.RecordedAccuracy && turn==1 && (mine?line.MineSelfTarget:line.RivalSelfTarget))
                {
                    t=p;
                    c=new MoveEffects(this,p,t,m,miss);
                    log?.Add("金石鸣音目标为自身");
                }
                if(!follow){c.Repeat(2);if(!miss)c.Control();}
                bool forced=a.Rock;a.Rock=false;
                bool shattered=Fx(t).Ladder.Visit.RockThrough>State.Round;
                if(shattered)c.Delete();
                if(miss){a.Rock=true;break;}
                if(Has(p,1839))bonus=25*Positive(p);
                else {c.Delete();n=Math.Max(60,30*Negative(p));Heal(p,n);c.HealTeam(n);}
                if(!shattered)
                {
                    if(t.ImmuneDebuff || t.StageLockTurns>0 || t.Stages[1]<=-6)a.Rock=!forced;
                    else Up(t,1,-1);
                }
                bonus+=forced?20:0;
                if(t==p)Damage(p,PowerRoll(p,p,m,bonus),power:true,element:m.Property,self:true,powerSkill:id);
                else c.Hit(bonus);
                break;
            case 2195:
                if(first)Fx(t).Reverse=true;
                // 铁壁共 6 回合，含施放当回合。14:52 R2 结束剩 5。
                if(!miss){if(!CallField(p,15,5))Slot(t,Fx(t).LastActive,PpOf(p,id)<=3?-2:-1);c.Hit();}
                break;
            case 1571:
                Heal(p,p.MaxHp*3/10);
                Shield(p,MachineIronShield(p),ShieldMode.Replace);
                a.MachineIronThrough=State.Round+2;
                if(Talent(p,31))
                {
                    InvertBad(p);
                    c.Protect(2);
                }
                break;
            case 2639:case 2640:
                if(!follow)
                {
                    // 两招均独立判定两段。铦钢刃首段未中时不记录后排血量。
                    a.Machines[id-2638]=MachineChain.Start(id,State.Round+1,t.Id,miss,id==2639 && !miss?Health(!mine)-t.Hp:null);
                    if(id==2640 && !miss)Clear(t);
                    if(id==2639 || !miss){InvertBad(p);if(p.Stages[0]<4)Up(p,0);}
                    if(id==2639)
                    {
                        Up(p,4);
                        c.Refund();
                        if(miss)break;
                        bonus=10*MachineCharge(a);
                        c.Control();
                        // 先手命中立即生效，后手本回合的使用也算一次。
                        SealBlade(ref Fx(t).Ladder,t,enemy);
                    }
                    else if(!miss)bonus=20*a.Limit;
                }
                else
                {
                    // 2027-01-01 14:09 R2 换目标，融毁光尾段暴击392。暂按先加物攻再读等级和：
                    // 120 威力与前后六段可共用同一物防，110 威力没有交集。待更多换目标样本复核。
                    var chain=a.Machines[id-2638];
                    if(!miss && id==2640 && t.Id!=chain.Species)Up(p,0);
                    bonus=Math.Min(id==2639?70:60,10*StageTotal(p));
                    // 2023-06-20 疑似实际强化两级。2027-01-01 14:28 R3 实战309，按两级中值300。
                    if(!miss && id==2639 && chain.Bench is int bench && Health(!mine)-t.Hp!=bench)Up(p,0,2);
                }
                if(id==2640 && !miss)
                {
                    Slot(t,enemy,-1);if(Fx(t).Previous!=enemy)Slot(t,Fx(t).Previous,-1);
                    // 融毁光延后时仍读取实际的上回合及本回合主动招。R8 回复铦钢刃和电浆雨。
                    int current=Fx(p).LastActive,previous=Fx(p).Previous;
                    if(follow && a.Machines[2].DeferredUntil!=0 && Fx(p).LastCommittedBeforeSkip>0)
                        previous=Fx(p).LastCommittedBeforeSkip;
                    if(PpOf(p,current)>0)Slot(p,current,1);
                    if(previous!=current && PpOf(p,previous)>0)Slot(p,previous,1);
                }
                if(id==2640 && !follow && !miss && !JanImmune(t,11) && !LadderImmune(t,11) && !AdviceControl.Immune(t,11,Field))c.Fixed(999);
                else c.Hit(bonus);
                if(follow)Clear(p,true,true);
                break;
            case 2638:
                ref var status=ref Fx(p);
                bool bad=p.Buffs.Count>0 || status.BoundTurns>0 || status.Confused>0 || status.Paralyzed || status.ControlLeft>0;
                if(bad)
                {
                    ClearAbnormal(p);
                    int targetHp=t.Hp;
                    c.Fixed(targetHp/2);
                    Heal(p,targetHp-t.Hp);
                }
                if(!follow)
                {
                    a.Machines[id-2638]=new(id,State.Round+1,t.Id,null);
                    c.Delete(bad?2:1);
                    Heal(p,Math.Max(0,200-100*MachineChanges(p)+20*MachineCharge(a)+40*a.Limit));
                    int positive=Positive(p);
                    bonus=Math.Min(20,5*positive);
                    if(positive<2)
                    {
                        int openingDefense=t.Stages[1];
                        if(!t.ImmuneDebuff && t.StageLockTurns==0)Up(t,1,-1);
                        if(t.Stages[1]>=openingDefense)Bench(!mine,100);
                    }
                }
                else
                {
                    bonus=Math.Min(120,15*MachineCharge(a)+25*a.Limit);
                    if(enemy>0 && enemy==Fx(t).Previous || Items(p)==0)
                    {
                        Up(p,0);
                        if(Field!=4)SetField(0,0);
                    }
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
            case 3998:
                c.Control(4);
                int negative=Negative(p)+p.Buffs.Select(x=>x.Id).Distinct().Count();
                Cleanse(p);
                c.Fixed(Math.Min(300,(p.MaxHp-p.Hp)/2+80*negative));
                if(p.FrostDragonIceFrost)Ice(p,1);
                p.FrostDragonIceFrost=true;
                if(p.FrostDragonRecordedPower>0)
                    c.Fixed(Math.Min(200,DerivedFixed(p,t,p.FrostDragonRecordedPower,6,attackBonus:FrostMagicBonus(p))));
                p.FrostDragonRecordedPower=Attack(Fx(t).LastActive) && Fx(t).LastActiveRound==State.Round+1
                    ?catalog.Skill((uint)Fx(t).LastActive)!.PowerValue:0;
                a.FrostRecordRound=State.Round+1;
                if(p.FrostPact>=6)
                {
                    var emptyIce=team.Where(q=>q!=p && !q.Died && Element(q,6) && Empty(q)>0).OrderBy(q=>q.Index).ToArray();
                    if(emptyIce.Length>0)
                    {
                        OtherPp(p,0,1);
                        Up(p,2);
                        foreach(var ally in emptyIce)
                        {
                            if(p.FrostPact<4)break;
                            OtherPp(ally,0,1);
                            p.FrostPact-=4;
                        }
                    }
                }
                if(p.Hp<=200){Ice(p,2);c.Refund();}
                break;
            case 3999:
                if(a.Tide){Ice(p,1);a.Tide=false;}
                c.Delete(follow && first?2:1);
                if(!first && env)SetField(Field,FieldTime-3);
                if(!follow)
                {
                    if(Carries(p,3997))Heal(p,10*p.FrostPact);
                    c.Repeat(2);c.Hit(Math.Min(100,(int)FrostBoostedMagic(p)/20));
                }
                else
                {
                    c.Fixed(Math.Min(200,t.MaxHp/10+(int)FrostBoostedMagic(p)/20));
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
                if(Carries(p,3997))Heal(p,10*p.FrostPact);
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
                if(Carries(p,3997))Heal(p,10*p.FrostPact);
                if(living.Length==0)Ice(p,2);
                c.Hit();break;
            default:return false;
        }
        return true;
    }
}
