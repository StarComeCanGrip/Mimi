using System;
using System.Linq;
namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private void RestoreLeagueEvent(SimEvent e)
    {
        if(e.Move==0)return;
        if((e.Move<0 || e.Move is >=3112 and <=3116) &&
            BattleState.Find(Team(e.Mine),e.Actor) is {} actor &&
            BattleState.Find(Team(!e.Mine),e.Target) is {} foe)RestoreArsenal(e,actor,foe);
        if(e.Move<0)
        {
            if(BattleState.Find(Team(e.Mine),-e.Move) is {} next)
            {
                Fx(next).TigerEntry=BloodRules.HasAwakenedTalent(next,41);
                if(Talent(next,21))Fx(next).JanStone.EntranceGuard=true;
                Fx(next).JanMachine.CurseNext=false;
            }
            if(BattleState.Find(Team(e.Mine),e.Actor) is {} old)
            {
                ref var exited=ref Fx(old);
                exited.JanStone.EntranceGuard=false;
                exited.JanStone.FurnaceFirst=exited.JanStone.FurnaceBonus=false;
                exited.JanStone.RitualHeal=0;
                exited.JanMachine.CurseNext=false;
                exited.Flight=exited.BurnCombo=exited.Nature=exited.MagicMark=exited.TeaseTurns=0;
                exited.RepeatLeft=exited.Battlefield=exited.War=exited.TigerClaw=exited.HeavyPunch=0;
                exited.DarkHealTurns=exited.SoulBlade=exited.EyeTurns=0;
            }
            return;
        }
        var p=BattleState.Find(Team(e.Mine),e.Actor);
        var target=BattleState.Find(Team(!e.Mine),e.Target);
        if(p==null||target==null)return;
        ref var a=ref Fx(p);ref var b=ref Fx(target);
        if(!e.Follow)
        {
            if(p.Id==2579 && e.OpponentCast(State.SimHistory) is {} other)
            {
                if(catalog.Skill((uint)e.Move)?.Speed==catalog.Skill((uint)other.Move)?.Speed)
                    a.JanStone.FurnaceFirst=false;
                if(e.Move==2344)
                {
                    a.JanStone.FurnaceBonus=e.EarlierOpponentCast()!=null;
                    if(a.JanStone.FurnaceBonus)a.JanStone.FurnaceFirst=true;
                }
            }
            if(p.Id==3300 && p.CrystalExcited==true && Talent(p,105) && catalog.Skill((uint)e.Move) is {Property:4 or 17,DamageType:1 or 2})
                a.CrystalHits=(a.CrystalHits+1)%2;
            CancelRecast(ref a,e.Move);
            if(e.Move is >=2343 and <=2346)a.JanStone.EntranceGuard=false;
            if(e.Move==1645 && !e.Missed)b.JanMachine.CurseNext=true;
            a.TigerEntry=false;
            a.IceSlow&=~SlotBit(p,e.Move);
            a.IceType&=~SlotBit(p,e.Move);
            if(BloodRules.HasAwakenedTalent(p,41) && catalog.Skill((uint)e.Move)?.DamageType is 1 or 2)
                TigerUse(p,Array.IndexOf(p.SkillIds,(ushort)e.Move));
        }
        int age=(int)Math.Max(0L,(long)State.Round-e.Round);
        // 亡灵续曲首回合后还有三回合。被控未出手也要保留阵亡锁场、群删判定。
        if (!e.Follow && e.Move==2797 && age<3)
        {
            a.RepeatId=2797;
            a.RepeatLeft=3-age;
        }
        if(!e.Follow && e.Move==2452 && age==0 && e.FieldBefore is not (0 or 100) &&
            !AdviceField.CanSummon(e.FieldBefore,16,catalog))a.JanStone.RitualHeal=State.Round+1;
        if(!e.Follow && e.Move==2343 && age<=1 && p.Shield>0)a.CloudShield=2-age;
        if(!e.Follow && e.Move==1321 && age==0 &&
            e.EarlierOpponentCast() is {} prior && PpOf(target,prior.Move)>0 &&
            (!e.Missed || a.LastActive==1321))b.RepeatMove=prior.Move;
        if(e.Move==2026 && !e.Follow)a.HeavyPunch=Math.Max(0,1-age);
        if(!e.Follow)
        {
            if(e.Move==2321)b.DarkHealTurns=Math.Max(0,5-age);
            if(e.Move==2322)a.SoulBlade=Math.Max(0,2-age);
            if(e.Move==2483)b.Layers=LayerPolicy.Add(b.Layers);
            if(e.Move==2482 && !e.Missed)
            {
                a.EyeTurns=Math.Max(0,4-age);
                a.EyeBlocked=e.EyeBlocked;
                a.EyeFailed=e.EyeFailed;
                a.EyeItems=Items(p);
            }
        }
        if(e.Missed)return;
        if(e.DirectHit>0 && catalog.Skill((uint)e.Move) is {DamageType:1 or 2} power)
        {
            if(e.Critical && b.Flight>0 && Has(target,2829))b.Flight++;
            if(BloodRules.HasAwakenedTalent(target,12))
            {
                if(power.Property is 3 or 21)a.IceType|=SlotBit(p,e.Move);
                else a.IceSlow|=SlotBit(p,e.Move);
            }
        }
        switch(e.Move)
        {
            case 1305:
                a.RepeatId=1305;
                a.RepeatLeft=e.Follow?Math.Max(0,a.RepeatLeft-1):2;
                break;
            // Never replay a rolled heal, stage increase or shield onto a live snapshot.
            // Only restore the pending shield refresh, cancelled by exit or a recorded follow-up.
            case 1330:
                a.RepeatId=1330;
                a.RepeatLeft=!e.Follow && age==0 ? 1:0;
                break;
            case 500: a.DemonShield=Math.Max(0,4-age);break;
            case 614 when State.CombatType!=2 && !Element(target,6):
                a.SnowHitsLeft=e.Follow?Math.Max(0,a.SnowHitsLeft-1):5;
                break;
            case 1547: a.BurnCombo=e.Follow?Math.Max(0,a.BurnCombo-1):2;break;
            case 2314: a.Nature=e.Follow?Math.Max(0,a.Nature-1):2;break;
            case 2317 when !e.Follow: b.MagicMark=(b.MagicMark+1)%3;break;
            case 2357 when !e.Follow: a.TeaseTurns=Math.Max(0,2-age);break;
            case 1674 when !e.Follow && e.BloodMoon: Weaken(target,4,70);break;
            case 2829: a.Flight++;break;
            case 2830:
                a.RepeatId=2830;a.RepeatLeft=e.Follow?Math.Max(0,a.RepeatLeft-1):2;break;
            case 2831 when a.Flight>=10: a.Flight-=3;break;
            case 2911 when !e.Follow:a.TigerClaw=Math.Max(0,2-age);break;
            case 2123 when !e.Follow:
                a.Battlefield=e.Round%3==0?3:(int)(e.Round%3);
                if(a.Battlefield==2)a.War=Math.Max(1,a.War);
                break;
            case 2122 when a.Battlefield==2:a.War=Math.Min(3,a.War+1);break;
        }
    }

    internal int LeagueChance {get;private set;}
    internal int? SkillRoll {get;set;}

    // Independent 20-way draws for both sides and both effects. A guard can
    // be cast while an earlier 连续捉弄 is still ticking.
    private int DrawTwenty(bool mine,bool continuation=false)
    {
        if(SkillRoll is not int draw)return Sample(mine,20,continuation?2357:2355);
        if(continuation)draw/=400;
        return (mine?draw:draw/20)%20;
    }

    private bool RollActive(SpiritState p,int successes)
    {
        bool mine=p==Mine;
        bool hit=DrawTwenty(mine)<successes;
        if(hit)LeagueChance|=1<<(mine?10:12);
        return hit;
    }

    private void TeasePulse(SpiritState p,SpiritState t)
    {
        int n=Empty(p);
        Damage(t,30+40*n);
        bool mine=p==Mine;
        if(DrawTwenty(mine,continuation:true)<8+3*n)
        {
            LeagueChance|=1<<(mine?14:15);
            if(!p.Died && p.StageLockTurns==0)Up(p,2);
        }
    }

    private void FourWingEffect(SpiritState p,SpiritState t)
    {
        // Two independent 20-way rolls, one per side. The provisional weights are 9:7:4.
        bool mine=p==Mine;
        int roll=DrawTwenty(mine);
        int branch=roll<9?1:roll<16?2:3;
        // Keep these outcomes distinct from the two five-bit LeagueRoll fields.
        LeagueChance|=branch<<(mine?10:12);
        Heal(p,p.MaxHp*(branch+2)/10);
        if(p.Died)return;
        switch(branch)
        {
            case 1:
                OtherPp(p,2355,1);
                int last=Fx(t).LastSkill;
                if(last<=0 || catalog.Skill((uint)last) is not {} prior)break;
                bool power=prior.DamageType is 1 or 2;
                foreach(ushort id in t.SkillIds)
                    if(id!=0 && catalog.Skill(id) is {} skill && (skill.DamageType is 1 or 2)==power)
                        Slot(t,id,-2);
                break;
            case 2:
                if(p.StageLockTurns==0)Up(p,2);
                Slot(p,p.SkillIds[0],2);
                break;
            case 3:
                Fx(p).PowerBlock=true;
                break;
        }
    }
    private int LeagueRoll(bool mine,int count)
    {
        // Use a separate part of the existing chance draw on each side.
        int part=mine?RefundCase&15:(RefundCase>>4)&15;
        int roll=line.MineDraws==null?Sample(mine,count,11):part%count;
        LeagueChance|=(roll+1)<<(mine?0:5);
        return roll;
    }
    private static int SlotBit(SpiritState p,int move)
    {
        int slot=Array.IndexOf(p.SkillIds,(ushort)move);
        return slot<0?0:1<<slot;
    }

    // Two bits per equipped slot. Switching out does not spend a use or reset the counter.
    private bool TigerUse(SpiritState p,int slot)
    {
        if(slot<0) return false;
        ref var fx=ref Fx(p);
        int shift=2*slot;
        int next=((fx.TigerCounts>>shift)&3)+1;
        fx.TigerCounts=(fx.TigerCounts&~(3<<shift))|((next%3)<<shift);
        return next==3;
    }

    private void BeginLeagueCast(SpiritState p,CombatSkill m,int slot)
    {
        ref var f=ref Fx(p);
        f.Critical=false;
        f.FrozenCast=(f.IceType&(1<<slot))!=0;
        f.IceType&=~(1<<slot);
        f.IceSlow&=~(1<<slot);
        if(f.TigerEntry)
        {
            f.TigerEntry=false;
            if(Field is not (0 or 21 or 100)) Summon(BloodRules.IsEnvironment(Field,catalog)?8:1,5);
        }
        if(m.DamageType is 1 or 2 && BloodRules.HasAwakenedTalent(p,41))
            f.Critical=TigerUse(p,slot);
        if(f.HiddenStages!=0)
        {
            for(int i=0;i<7;i++) Up(p,i,(f.HiddenStages>>(3*i))&7);
            f.HiddenStages=0;
        }
    }

    private void LeaveLeaguePet(SpiritState p)
    {
        ref var f=ref Fx(p);
        f.Nature=f.BurnCombo=f.TigerClaw=f.Flight=f.MagicMark=f.BorrowLeft=f.BorrowedSlot=0;
        f.Battlefield=f.War=f.RepeatMove=f.TeaseTurns=f.HeavyPunch=0;
        f.DarkHealTurns=f.SoulBlade=f.EyeTurns=0;
        f.TigerEntry=false;
        if(f.Enraged)
        {
            p.GetOrCreateGuard(2373).Permanent=true;
            p.ImmuneStatus=32768;
            p.ImmuneDebuff=true;
        }
    }

    private void EndLeagueRound(SpiritState p)
    {
        ref var f=ref Fx(p);
        f.FlyingFirst=f.PhysicalCover=f.Thorns=f.Transfer=f.ArmorTriggered=false;
        f.DryField=false;f.LastPower=0;
        if(f.WhiteFlame>0) f.WhiteFlame--;
        if(f.TeaseTurns>0) f.TeaseTurns--;
        if(f.HeavyPunch>0) f.HeavyPunch--;
        if(f.DarkHealTurns>0) f.DarkHealTurns--;
        if(f.DemonShield>0 && --f.DemonShield==0 && !p.ImmuneDebuff && p.StageLockTurns==0)
        {Up(p,1,-3);Up(p,3,-3);}
        if(f.BorrowLeft>0 && --f.BorrowLeft==0)
        {f.BorrowedSlot=0;Damage(p,9999,self:true);}
        if(f.SoulShield>0 && --f.SoulShield==0)p.Shield=0;
        if(f.SoulReduction>0)f.SoulReduction--;
    }

    private void EndLeagueCast(SpiritState p,SpiritState t,CombatSkill m,bool first)
    {
        ref var f=ref Fx(p);
        f.Critical=f.FrozenCast=false;
        if(p.Died || t.Died)return;
        if(f.TeaseTurns>0 && m.Id!=2357) TeasePulse(p,t);
        if(p.Died || t.Died)return;
        if(f.Nature>0 && m.Id!=2314) NaturePulse(p,t,false);
        if(f.BurnCombo>0 && m.Id!=1547 && !t.Died)
        {
            f.BurnCombo--;
            if(FollowLands(p,t)) {Burn(t);Power(p,t,catalog.Skill(1547)!);}
        }
        if(f.TigerClaw>0 && m.Id!=2911 && !t.Died)
        {
            f.TigerClaw--;
            Damage(t,Math.Min(150,30+(t.MaxHp-t.Hp)/5));
        }
        if(p.Died || t.Died)return;
        if(Has(p,2829))
        {
            // The replay heals 221 and later 93: truncate each reserve's combined share.
            int amount=0;
            foreach(var q in Team(t==Mine))
                if(q!=t && !q.Died)amount+=q.MaxHp/(WingOrLight(q)?10:20);
            Heal(p,amount);
            f.Flight++;
            if(first) f.WindDodge=f.FlyingFirst=true;
            else Slot(t,Fx(t).LastSkill,-1);
        }
        if(Has(p,2250)) Heal(p,p.MaxHp*3/10);
        if(Has(p,2144)) SoulWing(p,t);
        if(f.Battlefield>0) BattlefieldPulse(p,t);
    }

    private bool WingOrLight(SpiritState p)=>Element(p,10)||Element(p,18);

    private void LeaguePowerReaction(SpiritState source,SpiritState target,int element,int amount)
    {
        ref var f=ref Fx(target);
        if(Fx(source).Critical)
        {
            if(Has(target,2829))f.Flight++;
            if(Has(source,2910) && Team(source==Mine).Where(q=>q!=source&&!q.Died)
                .OrderBy(q=>q.Hp).ThenBy(q=>q.Index).FirstOrDefault() is {} ally)
                Heal(ally,amount/2);
        }
        if(f.Thorns)Damage(source,Math.Min(300,amount/2),self:true);
        if(Has(target,2144) && Negative(target)>0 && !source.ImmuneDebuff && source.StageLockTurns==0)
            Up(source,LeagueRoll(target==Mine,7),-2);
        if(!BloodRules.HasAwakenedTalent(target,12) || f.ArmorTriggered)return;
        f.ArmorTriggered=true;
        int slot=SlotBit(source,Fx(source).LastSkill);
        if(element is 3 or 21)Fx(source).IceType|=slot;
        else Fx(source).IceSlow|=slot;
        if(LeagueRoll(target==Mine,2)==1 && !Element(source,6) && !RejectStatus(source,4))Stop(source,4);
    }

    private bool FollowLands(SpiritState p,SpiritState t)=>
        !Fx(t).Dodge && !Fx(t).WindDodge && !Fx(t).HuntDodge &&
        (p==Mine?line.MissMine:line.MissRival)?.Contains(turn)!=true;

    private void NaturePulse(SpiritState p,SpiritState t,bool start)
    {
        if(!start && !FollowLands(p,t))return;
        if(start)Fx(p).Nature=3;
        Fx(p).Nature--;
        Power(p,t,catalog.Skill(2314)!,40*(State.CombatType==2?4:Empty(t)));
    }

    private bool Burn(SpiritState t)
    {
        if(RejectStatus(t,3)||Element(t,2)||t.Buffs.Exists(x=>x.Id==3))return false;
        t.Buffs.Add(new BuffInfo(3,1,0));
        if(t.StageLockTurns==0)Up(t,0,-2);
        return true;
    }
    private bool Curse(SpiritState t)
    {
        if(t.Died || t.Buffs.Exists(x=>x.Id==10) || RejectStatus(t,10))return false;
        t.Buffs.Add(new BuffInfo(10,1,0));
        var source=t==Mine?Rival:Mine;
        int cost=source.Hp/8;
        source.Hp-=(ushort)cost;
        log?.Add($"施咒消耗{cost}");
        return true;
    }
    private void TigerImmunity(SpiritState p,SpiritState t,int enemy)
    {
        if(!Has(p,2910))return;
        Slot(t,enemy,-1);
        if(p.Stages[0]<3)Up(p,0);
    }

    private void LeagueMove(SpiritState p,SpiritState t,CombatSkill m,int enemy,bool first,bool miss)
    {
        int id=(int)m.Id,max=p.MaxHp,lost=max-p.Hp;
        bool mine=p==Mine;
        ref var a=ref Fx(p);ref var b=ref Fx(t);
        var team=Team(mine);var foes=Team(!mine);
        bool env=BloodRules.IsEnvironment(Field,catalog);
        bool weather=Field is not (0 or 21 or 100) && !env;
        var cast=new MoveEffects(this,p,t,m,miss);
        int n;
        switch(id)
        {
            case 500:
                Up(p,1,3);Up(p,3,3);a.DemonShield=5;break;
            case 1177:
                Up(p,2,2);OtherPp(p,id,1);break;
            case 1674:
                if(miss)break;
                if(!RejectStatus(t,8))Stop(t,8);
                Clear(t);
                if(Field==13)Weaken(t,4,70);
                cast.Hit();
                break;
            case 2355:
                cast.Protect(4,true);
                FourWingEffect(p,t);
                break;
            case 2356:
                if(miss)break;
                if((t.Hp&1)!=0)a.Critical=true;
                else if(!t.ImmuneDebuff && t.StageLockTurns==0)Up(t,3,-1);
                n=cast.Hit();
                if(Field==5)Heal(p,n/4);
                break;
            case 2357:
                Summon(AdviceField.CanSummon(Field,13,catalog)?13:5,6);
                a.TeaseTurns=3;
                TeasePulse(p,t);
                break;
            case 1447:
                cast.Hit(40*team.Count(q=>q!=p && 2*q.Hp<q.MaxHp));break;
            case 1648:
                cast.Protect(6,true);Up(p,0,2);Summon(8,6);break;
            case 2910:
                cast.Protect(5,true);Heal(p,max*6/10);
                if(Element(t,9) && t.StageLockTurns==0)Up(t,Stat(t,0)>=Stat(t,2)?0:2,-1);
                break;
            case 2909:
                n=10*t.Stages.Count(x=>x>0)+foes.Where(q=>q!=t).Select(q=>(int)q.Hp).DefaultIfEmpty().Max()/20;
                if(!Burn(t)) {b.WhiteFlame=2;TigerImmunity(p,t,enemy);}
                cast.Hit(n);
                if(!first){Heal(p,max*3/10);a.Dodge=true;}
                break;
            case 2911:
                Cleanse(p);a.TigerClaw=3;
                if(RejectStatus(t,6)||Element(t,8))TigerImmunity(p,t,enemy);
                else if(!t.Buffs.Exists(x=>x.Id==6))
                {t.Buffs.Add(new BuffInfo(6,1,0));Heal(p,75*t.Buffs.Select(x=>x.Id).Distinct().Count());}
                if(first)
                {
                    for(int i=0;i<4;i++)if(p.SkillIds[i]!=id)Slot(p,p.SkillIds[i],p.KnownPpAt(i)==0?2:1);
                }
                else
                {
                    n=Math.Min(250,(max-p.Hp)/5+25*team.Count(q=>q.Died&&(Element(q,2)||Element(q,8))));
                    foreach(var q in team)Heal(q,n);
                }
                Damage(t,Math.Min(150,30+(t.MaxHp-t.Hp)/5));a.TigerClaw--;break;
            case 1679:
                cast.Protect(4,false);Heal(p,max/2);
                if(p.Id==2348){Summon(7,6);OtherPp(p,id,2);}
                else if(p.Id==2349){Summon(1,6);Up(p,2);}
                break;
            case 1681:
                Clear(t);a.Critical=t.ImmuneDebuff;cast.Hit();
                if(!p.Died && 2*p.Hp<max)OtherPp(p,id,1);
                if(p.Id==2348 && first && State.CombatType!=2)a.ReverseIncoming=1;
                if(p.Id==2349)QueueExpel(t);
                break;
            case 1547:
                if(!miss){Burn(t);cast.Hit();a.BurnCombo=2;}break;
            case 1575:
                if(!RejectStatus(t,7))b.Confused=1;
                cast.Hit(72*Empty(p)+96*lost/max);break;
            case 2311:
                if(!miss){cast.Hit();Up(p,2,2);}break;
            case 2314:
                if(!miss)NaturePulse(p,t,true);break;
            case 2317:
                bool boosted=Has(p,2315);
                switch(++b.MagicMark)
                {
                    case 1:
                        if(!Burn(t)){Up(p,2);if(boosted)Up(p,3);}
                        cast.Hit();break;
                    case 2:
                        if(Positive(t)==0)cast.Hit(boosted?30:15);
                        else
                        {
                            if(t.ImmuneDebuff || t.StageLockTurns>0)OtherPp(t,0,boosted?-2:-1);
                            else Invert(t);
                            cast.Hit();
                        }
                        break;
                    case 3:
                        Damage(t,State.CombatType==2?200:t.Hp/2);
                        if(boosted)Heal(p,max*15/100);
                        b.MagicMark=0;cast.Hit();break;
                }
                break;
            case 1588:
                if(!t.ImmuneDebuff && t.StageLockTurns==0)Up(t,1,-1);
                if(t.Hp<175+50*Math.Max(0,p.Stages[0])) {Damage(t,999);Bench(!mine,111);}
                else cast.Hit();
                break;
            case 2155:
                Damage(t,lost/2);
                if(!Curse(t))Damage(t,lost/2*3/10);
                Clear(t);
                if(t.ImmuneDebuff)QueueExpel(t);
                break;
            case 2373:
                cast.Protect(5,true);Heal(p,max*7/10);Up(p,4);Up(p,2*(Draw(mine)&1));
                if(AdviceField.CanSummon(Field,13,catalog))Summon(13,6);
                else
                {
                    Change(p,Array.IndexOf(p.SkillIds,(ushort)id),-255);
                    Up(p,0);Up(p,2);a.Enraged=true;p.GetOrCreateGuard(m.Id).Permanent=true;
                }
                break;
            case 2374:
                if(!RejectStatus(t,8))Stop(t,8);
                if(a.Enraged)
                {
                    OtherPp(t,0,-2);
                    if(team.Where(q=>q!=p && !q.Died && Empty(q)==4).MinBy(q=>q.Index) is {} donor)
                    {
                        n=donor.Hp/2;donor.Hp-=(ushort)n;Heal(p,n);
                        a.BorrowedSlot=donor.SimulationSlot+1;a.BorrowLeft=3;
                    }
                    Damage(t,cast.Hit(60-m.PowerValue));
                }
                else cast.Hit();
                if(p.StageLockTurns==0)
                    for(int i=0;i<7;i++){a.HiddenStages|=Math.Abs(p.Stages[i])<<(3*i);p.Stages[i]=0;}
                break;
            case 2828: case 1812:
                int kinds=foes.Where(q=>q!=t && !q.Died).SelectMany(q=>catalog.Spirit(q.Id)!.Features).Distinct().Count();
                if(weather)Up(p,0);
                if(env)a.Critical=true;
                cast.Hit(30*Math.Max(0,7-kinds));break;
            case 2829:
                cast.Protect(6,true);break;
            case 2831:
                if(miss)break;
                if(AdviceField.CanSummon(Field,6,catalog))Summon(6,5);
                else for(int i=0;i<4;i++)
                    if(p.SkillIds[i]!=2830 && p.KnownPpAt(i)==0)Slot(p,p.SkillIds[i],Math.Min(3,(a.Flight+1)/2));
                bool fast=a.Flight>=10;
                if(fast){a.Flight-=3;a.Critical=true;}
                cast.Hit();
                if(!fast)Damage(t,10*a.Flight);
                if(a.EnemyHit){OtherPp(t,0,-1);Heal(p,150);}
                else p.Shield=150;
                break;
        }
    }
}
