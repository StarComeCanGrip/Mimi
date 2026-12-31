using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // 旧微端首发直接换下时，快照会把已结算的 6 层一直留到下一次登场。
    // 仅修复能从完整开局证明没有中途叠层的第一次换回，不篡改保存的录像。
    private void RestoreOpeningPact(SpiritState dragon,bool mine,System.Collections.Generic.Stack<SimEvent> history)
    {
        if(!Talent(dragon,137) || dragon.FrostDragonEntryTier!=6 || dragon.FrostDragonIceFrost)return;
        bool left=false,returned=false;
        foreach(var e in history)
        {
            if(e.Mine!=mine || e.Follow || e.Move==0)continue;
            if(returned)
            {
                if(e.Actor==dragon.Index && e.Move<0)return;
                continue;
            }
            if(!left)
            {
                if(e.Actor!=dragon.Index || e.Round!=1 || e.Move>=0)return;
                left=true;
            }
            else if(e.Move==-dragon.Index)
            {
                returned=true;
            }
            else if(e.Move>0 && catalog.Skill((uint)e.Move) is {Property:6,DamageType:1 or 2})return;
        }
        if(returned && dragon.FrostPact==0 && Lead(mine)==dragon && dragon.Shield==0 && !dragon.ImmuneExpel)
            dragon.FrostDragonEntryTier=0;
        if(left && !returned && dragon.FrostPact==6 && Lead(mine)!=dragon)dragon.FrostPact=0;
    }

    private void InitializeLadder()
    {
        ladder=State.MySpirits.Concat(State.RivalSpirits).Any(p=>p.Id is MoonSpecies or 3403 or 3262 or 3266 or 3361 or 3171 or 3297 or 2315
            or 3308 or 3018 or 3306 or 2949 or 2962 or 3220 or 3159 or 2368 or 3407 or 2768 or 3422 ||
            p.SkillIds.Any(x=>LadderMove(x) || JanStoneRepeat(x)));
        if(!ladder)return;
        foreach(ref var effect in effects.AsSpan())effect.Ladder=default;
        var history=new System.Collections.Generic.Stack<SimEvent>();
        var left=Mine;var right=Rival;
        for(var e=State.SimHistory;e!=null;e=e.Previous)
        {
            if(e.Move==0 || e.Follow && e.Move is not (3496 or 3667) && !e.DeerRestored && e.Facts<=SimEvent.HitFacts.Observed &&
                (e.TargetLoss==0 || BattleState.Find(Team(!e.Mine),e.Target) is not {Id:3317}))continue;
            history.Push(e);
            if(BattleState.Find(Team(e.Mine),e.Actor) is not {} p)continue;
            if(e.Mine)left=p;else right=p;
        }
        bool observed=State.Round>0 || history.Count>0;
        if(observed && (Talent(left,137) || Talent(right,137)))
        {
            RestoreOpeningPact(left,true,history);
            RestoreOpeningPact(right,false,history);
        }
        EnterLadder(left,right,true,observed);EnterLadder(right,left,true,observed);
        uint round=0;
        bool firstSide=false;
        while(history.TryPop(out var e))
        {
            var p=BattleState.Find(Team(e.Mine),e.Actor);
            var t=BattleState.Find(Team(!e.Mine),e.Target);
            if(e.Move<0 && p!=null)Fx(p).Mark=false;
            if(p==null || t==null)continue;
            ref var a=ref Fx(p).Ladder;
            ref var b=ref Fx(t).Ladder;
            if(e.DeerRestored)b.Spirit=true;
            if(e.RefreshedField!=0)
            {
                a.Royal=Talent(p,34)?e.RefreshedField:0;
                b.Royal=Talent(t,34)?e.RefreshedField:0;
            }
            if((e.Facts&SimEvent.HitFacts.Rebirth)!=0)
            {
                if(Talent(t,27)){b.Rebirth=Math.Min(3,b.Rebirth+1);b.MirrorPool=0;}
                else b.Revived=true;
            }
            if(Talent(t,92) && (e.Facts==0?e.TargetBelowHalf:(e.Facts&SimEvent.HitFacts.BelowHalf)!=0))
                b.Visit.Burst=true;
            bool killed=e.Facts==0?e.DefeatedTarget:(e.Facts&SimEvent.HitFacts.Knockout)!=0;
            MoonHistory(p,t,e,!e.Follow && e.Round!=round);
            if(Carries(t,3699) && e.Move>0 && e.TargetLoss>0)
            {
                b.Visit.Wheel.Recorded+=e.TargetLoss;
                if(e.Round==State.Round)b.Visit.Wheel.DamageSegments++;
            }
            if(e.Follow)
            {
                if(e.Move==3667)
                {
                    ref var chain=ref Fx(p);
                    if(chain.RepeatId==3667)chain.RepeatLeft=0;
                    if(!e.Missed)
                    {
                        var selected=DramaSelected(e,history,e.Mine);
                        var opposing=DramaSelected(e,history,!e.Mine);
                        a.Lies=DramaLayers(a.Lies,selected<=0?3667:selected,opposing);
                    }
                }
                if(e.Move==3496 && !e.Missed && e.Round==round && firstSide==e.Mine)
                    b.Visit.Cut=Math.Clamp(2-(int)(State.Round-e.Round),0,2);
                if(killed && Talent(p,92) && IsGodPet(t))a.GodKill=true;
                continue;
            }
            if(e.Move<0)
            {
                bool milk=a.Visit.MilkGuard>0;
                WheelLeave(p,null,true);
                LeaveLadder(p,t,true);
                if(LadderMove(Fx(p).RepeatId) || JanStoneRepeat(Fx(p).RepeatId))Fx(p).RepeatLeft=0;
                if(BattleState.Find(Team(e.Mine),-e.Move) is {} next)
                {
                    EnterLadder(next,t,false,true);
                    if(milk)MilkTransfer(p,next,e.Round!=State.Round || next.AbsorbingShield>0 || history.Count>0);
                }
                continue;
            }
            bool first=round!=e.Round;
            if(first)firstSide=e.Mine;
            round=e.Round;
            int id=e.Move;
            bool power=Attack(id);
            RestoreRockAndRuin(p,e,first,power);
            if(id==2104 && !e.Missed)a.DawnAwakened=true;
            if(id==2103)
            {
                a.DawnAwakened=false;
                a.Visit.DawnMistTurns=Math.Clamp(4-(int)(State.Round-e.Round),0,4);
                a.Visit.DawnWeatherFailed=!AdviceField.CanSummon(e.FieldBefore,22,catalog);
            }
            if(id==2106)a.Visit.DawnCurseSucceeded=!a.DawnAwakened && t.Buffs.Any(x=>x.Id==10);
            if(id==3699 && !e.Missed)a.Visit.Wheel.GuardRound=e.Round;
            if(a.Visit.MilkGuard>0)a.Visit.MilkGuard--;
            if(id==3901 && !e.Missed)a.Visit.MilkGuard=6;
            if(power)a.Visit.MilkBonus=false;
            if(id==3902 && !e.Missed)
            {
                if(e.Receipt?.MilkMark==true)Fx(t).Mark=true;
                if(e.Receipt?.MilkBonus==true)a.Visit.MilkBonus=true;
            }
            if(id==3903 && !e.Missed && e.Receipt?.MilkLock==true)b.Visit.MilkLock=p.Index;
            if(a.Visit.MilkLock>0)ReleaseMilkLock(p);
            if(power)a.Orchid=0;
            if(id==1737 && !first)a.Visit.Forest=Math.Clamp(4-(int)(State.Round-e.Round),0,4);
            if(power && Carries(p,3913))
                a.Visit.Pending=id==3913 && (e.Facts&SimEvent.HitFacts.FallenShadow)!=0?40:0;
            if(first && a.Coins>0)a.Coins=Math.Min(4,a.Coins+1);
            if(Talent(p,121))
            {
                if(id==3807 && !a.Distributed)
                {
                    a.Distributed=true;
                    foreach(var q in Team(!e.Mine))Fx(q).Ladder.Coins=2;
                }
                if(power && b.Coins==4){b.Coins=1;a.Collections=Math.Min(6,a.Collections+1);}
            }
            if(id==3490)StarBloom(p,t,true);
            if(FlowerUser(p))FlowerCast(p,t,id,true);
            RememberThunder(p,t,id,killed);
            if(id==3383 && Angel(p) && !history.Any(x=>x.Mine==e.Mine && x.Actor==e.Actor && x.Move==3383))
                a.AngelSeen=true;
            if(Talent(t,76) && power && !e.Missed)
                b.Fighting=Math.Min(100,b.Fighting+10*Team(!e.Mine).Count(q=>Math.Abs(q.Index-t.Index)==1));
            if(Talent(p,27))a.MirrorPool=Math.Min(p.MaxHp,a.MirrorPool+30);
            if(id==2565)
            {
                a.Visit.Penetrate=Math.Clamp(4-(int)(State.Round-e.Round),0,4);
                a.Visit.Refund=e.Round==State.Round && AdviceControl.Immune(t,8,e.FieldBefore);
                for(var prev=e.Previous;a.Visit.Refund && prev!=null && prev.Round+1>=e.Round;prev=prev.Previous)
                    if(prev.Mine==e.Mine && prev.Actor==e.Actor && !prev.Follow && prev.Move==2565 && prev.Round+1==e.Round)
                        a.Visit.Refund=false;
                a.Visit.PriorSpecies=t.Id;
            }
            if(Talent(t,36) && e.AfterDeerMarker is >=0 and <=6 and int marker)
                b.Aura=Math.Min(t.MaxHp,marker*100);
            if(Talent(p,36))
            {
                int slot=Array.IndexOf(p.SkillIds,(ushort)id);
                if(slot>=0)a.Distinct|=1<<slot;
                if(System.Numerics.BitOperations.PopCount((uint)a.Distinct)>=(a.Spirit?4:3))a.Distinct=0;
            }
            if(id==3225)a.White-=a.White/2;
            if(id==3228 && a.White>=5)a.White-=2;
            if(Talent(p,76) && e.DefeatedTarget)White(p);
            if(Talent(p,76) && (a.Visited & 1<<t.Index)==0){White(p);a.Visited|=1<<t.Index;}
            if(Talent(p,76) && e.ObservedWhite is >=1 and <=5)a.White=e.ObservedWhite;
            if(id==2412)a.Opened=true;
            if(id==1730 && !e.Missed)a.Dance=true;
            if(id==2939){a.Visit.DragonSoul=Math.Min(5,a.Visit.DragonSoul+3);a.Visit.DragonBuff=6;}
            if(id==2277 || id==2864){a.Visit.ExpelGuard=a.Visit.Controls=5;if(id==2864)a.Visit.Turtle=5;}
            if(id==1743)a.Visit.Wall=4;
            if(id==3195)a.Visit.Lucky=5;
            if(a.Visit.Lucky>0 && id!=3195)a.Visit.Lucky--;
            if(a.Visit.Turtle>0)a.Visit.Turtle--;
            if(a.Visit.ExpelGuard>0)a.Visit.ExpelGuard--;
            if(a.Visit.DragonBuff>0)a.Visit.DragonBuff--;
            if(a.Visit.Wall>0)a.Visit.Wall--;
            if(id==2856){Fx(p).RepeatId=2856;Fx(p).RepeatLeft=1;}
            else if(Fx(p).RepeatId==2856)Fx(p).RepeatLeft=0;
            if(id==1252 && !e.Missed)Weaken(t,2,50);
            if(id==3204 && !e.Missed)a.Visit.DoubleNext=true;
            else a.Visit.DoubleNext=false;
            if(id==1714)b.Visit.Doom=3;
            if(id==1757 && !e.Missed && history.FirstOrDefault(x=>x.Round==e.Round && x.Mine!=e.Mine && x.Move>0) is {} later)
            {b.Visit.Compelled=later.Move;b.Visit.CompelLeft=3;}
            else if(id==1757 && !e.Missed && e.Previous is {Move:>0} prior && prior.Round==e.Round && e.Mine!=prior.Mine)
            {b.Visit.Compelled=prior.Move;b.Visit.CompelLeft=2;}
            if(a.Visit.CompelLeft>0)a.Visit.CompelLeft--;
            if(id==2970)
            {
                a.Visit.DragonTargets|=1<<t.Index;
                b.Torn=true;
                b.Visit.DragonCost=Math.Clamp(4-(int)(State.Round-e.Round+1),0,3);
            }
            if(id==1842)b.Visit.RockCost=3;
            a.Visit.ScreenCasts=id==3016?a.Visit.ScreenCasts+1:0;
            if(id==3016){a.Visit.Screen=true;a.Visit.ScreenPower=0;}
            if(power && !e.Missed && b.Visit.Screen)
            {
                b.Visit.Screen=false;
                if(!first && e.Previous is {Move:3016} prevScreen && prevScreen.Round==e.Round && Carries(t,3016))
                {
                    b.Visit.ScreenPower=catalog.Skill((uint)id)?.PowerValue??0;
                    b.Visit.ScreenRelation=BattleMatchup.Relation(21,catalog.Spirit(p.Id),e.FieldBefore,false);
                }
            }
            if(Sea(p) && a.Momentum>0)
                a.Momentum=power?Math.Min(5,a.Momentum+1):Math.Max(1,a.Momentum-(Talent(p,48)?1:2));
            if(Talent(p,46) && e.TargetBelowHalf)SeaMomentum(p);
            if(id==3634 && p.Stages[4]<=0)a.Visit.Fast=false;
            if(id==399 && !e.Missed)a.Visit.SecondStrike=!a.Visit.SecondStrike;
            if(a.Visit.RockCost>0)a.Visit.RockCost--;
            if(a.Visit.Doom>0)a.Visit.Doom--;
            if(id==1604)a.Awakening=6;
            else if(a.Awakening>0)a.Awakening--;
            if(id==1434)a.Scorpion=5;
            else if(a.Scorpion>0)a.Scorpion--;
            if(id==3383)a.Thunder=a.AngelSeen?9:5;
            else if(a.Thunder>0)a.Thunder--;
            if(Talent(p,23)){if(power)a.Visit.Edge=Math.Min(3,a.Visit.Edge+1);else a.Visit.Armor=Math.Min(3,a.Visit.Armor+1);}
            if(Talent(p,104) && a.Visit.Mode==0)a.Visit.Mode=power?1:2;
            if(Talent(p,127))a.Awake=true;
            if(Talent(p,92) && power && !e.Missed && b.Visit.Light>=3)b.Visit.Light=0;
            if(id==3387 || id==3385 && a.AngelSeen && !e.Missed)b.Visit.Light=Math.Min(3,b.Visit.Light+1);
            TransferJade(ref a.Visit,ref b.Visit,id);
            if(id==3387)
            {
                a.Visit.Jade=b.Visit.Light;a.Visit.Controls=4;
                if(a.Visit.Jade>=2)a.Visit.HalfDrop=4;
            }
            if(a.Visit.Controls>0)a.Visit.Controls--;
            if(a.Visit.HalfDrop>0)a.Visit.HalfDrop--;
            if(power && Carries(p,3497)){a.Chorus=Math.Min(4,a.Chorus+b.Visit.Hunt);b.Visit.Hunt=0;}
            if(power && first && Talent(p,98) && a.Chorus==4)
                a.Chorus=Math.Max(1,3-Math.Max(0,p.Stages[0]));
            if(id==3495)
            {
                b.Visit.Hunt=Math.Min(8,b.Visit.Hunt+a.Chorus);
                if(a.Chorus>0){a.Visit.Dragon=4;a.Visit.DragonBonus=20+15*a.Chorus;}
                a.Chorus=0;
            }
            if(id==3496)a.Chorus=Math.Min(4,a.Chorus+1);
            if(id==3668 && a.Lies>=8 && !e.Missed)a.Lies=0;
            if(Carries(p,3665) && catalog.Skill((uint)id)?.Property==16)a.Lies=Math.Min(10,a.Lies+2);
            if(id==3666 && !e.Missed)a.Visited|=1<<t.Index;
            if(id==3668 && !e.Missed && Team(e.Mine).Find(q=>q.Index==p.Index+1 &&
                catalog.Spirit(q.Id)?.Features.FirstOrDefault() is >0 and <19) is {Died:false} puppet)
                Fx(puppet).Ladder.Puppet=p.Index;
            if(id==3667 && !e.Missed)
            {
                a.Lies=DramaLayers(a.Lies,id,DramaSelected(e,history,!e.Mine));
                a.Visit.OldField=e.Round==State.Round?State.WeatherLeft:
                    DramaWeather(e.FieldBefore)?0:Math.Max(0,e.OpeningFieldLeft-1);
            }
            if(id==3665)a.Visit.Mask=4;
            if(id==1749)a.Visit.Protect=4;
            if(id==1750 && p.StageLockTurns>0 && State.MySpirits.Concat(State.RivalSpirits).All(q=>q.StageLockTurns>0))
                foreach(var q in State.MySpirits.Concat(State.RivalSpirits))Fx(q).Ladder.Locked=true;
            if(id==1750)
                foreach(var q in Team(e.Mine)){Fx(q).Ladder.Bless=p.Closeness;Fx(q).Ladder.BlessLeft=5;}
            if(Carries(p,1750) && id!=1750 && a.BlessLeft>0)
                foreach(var q in Team(e.Mine))if(--Fx(q).Ladder.BlessLeft==0)Fx(q).Ladder.Bless=0;
            if(id==1604)foreach(var q in Team(e.Mine))Fx(q).Ladder.IceCover=6;
            if(power)foreach(var q in Team(e.Mine))if(q!=p && Talent(q,132))
            {
                ref var r=ref Fx(q).Ladder;
                if(++r.Glow==7){r.Glow=0;r.Refractions=Math.Min(3,r.Refractions+1);}
            }
            if(a.Visit.Protect>0)a.Visit.Protect--;
            if(a.Visit.Mask>0)a.Visit.Mask--;
            if(a.Visit.Hunter>0)a.Visit.Hunter--;
            if(a.Visit.Dragon>0)a.Visit.Dragon--;
            a.Visit.Count++;
            ref var f=ref Fx(p);
            if(id==f.RepeatId || id==3911)CancelRecast(ref f,id);
            // A knockout by the selected skill leaves no target for a follow-up.
            if(!killed && f.RepeatLeft>0 && (LadderMove(f.RepeatId) || JanStoneRepeat(f.RepeatId)) && id!=f.RepeatId)
            {
                f.RepeatLeft--;
                if(f.RepeatId==3496)a.Chorus=Math.Min(4,a.Chorus+1);
                if(f.RepeatId==2683)a.Visit.Wave++;
            }
            if(id==3641 && !e.Missed)
            {
                if((e.Facts&SimEvent.HitFacts.SoulRepeat)!=0 || e.DirectHit>=200)
                {f.RepeatId=id;f.RepeatLeft=3;}
                else if(e.DirectHit is >0 and <200)
                {
                    var opposed=first?history.FirstOrDefault(x=>x.Round==e.Round && x.Mine!=e.Mine && !x.Follow):e.Previous;
                    if(opposed is {Move:>0} && opposed.Mine!=e.Mine && opposed.Round==e.Round)
                    {
                        a.Visit.Evade=opposed.Move;
                        a.Visit.EvadeLeft=Math.Clamp(2-(int)(State.Round-e.Round),0,2);
                    }
                }
            }
            if(id==3648 && !e.Missed)
            {
                f.RepeatId=id;
                f.RepeatLeft=2;
                f.JanStone.ArrowPp=TotalPp(p);
            }
            if(id==3001)
            {
                MarkOrchid(t,!e.Mine);
                f.RepeatId=id;f.RepeatLeft=4;
            }
            if(id==3911 && !e.Missed)
            {
                int heal=e.Receipt?.TorrentHeal??20*Team(e.Mine).Count(q=>q.Hp>1 && Math.Abs(q.Index-p.Index)==1);
                a.Visit.TorrentDamage=TorrentAmount(heal);
                a.Visit.TorrentLeft=2;
                b.Visit.ShadowCut=e.Round==State.Round?1:0;
                b.Visit.TorrentSource=p.Index;
            }
            else if(!killed && a.Visit.TorrentLeft>0)
            {
                a.Visit.TorrentLeft--;
                if(b.Visit.TorrentSource==p.Index && e.Round==State.Round)b.Visit.ShadowCut=1;
            }
            if(id is 1755 or 2279 or 2865 or 2940 or 2106 or 3700 || id==2572 && !first || id==1435 && !e.Missed)
            {
                f.RepeatId=id;f.RepeatLeft=2;
            }
            if(id==2683)
            {
                a.Visited|=1<<t.Index;
                a.Visit.Wave=1;
                f.RepeatId=id;
                f.RepeatLeft=BloodRules.IsEnvironment(e.FieldBefore,catalog)?1:2;
            }
            if(!e.Missed && id is 3491 or 3496 or 3805 or 3667 or 2414 or 3676 or 3913 or 3941 or 1840 or 1915 or 2332 or 2638 or 2639 or 2640 or 3999)
            {
                f.RepeatId=id;
                f.RepeatLeft=id switch
                {
                    3491 or 2414 or 3941 or 1840 or 2332 or 3999=>2,
                    3913 when (e.Facts&SimEvent.HitFacts.PandoraOpening)!=0=>
                        (e.Facts&SimEvent.HitFacts.PandoraThird)!=0?2:1,
                    3913 when !Team(e.Mine).Exists(q=>q.Hp>1 && Math.Abs(p.Index-q.Index)==1)=>2,
                    3496 when e.Reading is {} start && first && (e.Mine?start.MySpeed:start.RivalSpeed)!=0=>2,
                    3496 when e.Reading==null && p.Stages[4]==0 && Talent(p,57)=>2,
                    3676=>Rewinds(p),
                    3805 when e.Reading is {} speed=>Math.Abs((e.Mine?speed.MySpeed-speed.RivalSpeed:speed.RivalSpeed-speed.MySpeed)-1)>=2?3:1,
                    3805 when Math.Abs(p.Stages[4]-t.Stages[4])>=2=>3,
                    _=>1
                };
            }
        }
        // Replay the lock's lifetime before applying it to the current snapshot.
        ApplyMilkLock(Mine,true);
        ApplyMilkLock(Rival,true);
        foreach(var q in State.MySpirits.Concat(State.RivalSpirits))
        {
            ref var a=ref Fx(q).Ladder;
            if(q==Mine || q==Rival)
            {
                if(a.Thunder>0 && !Has(q,3383))GrantImmunity(q,3383,a.Thunder);
                if(a.Awakening>0 && !Has(q,1604)){GrantImmunity(q,1604,a.Awakening);q.ImmuneDebuff=true;}
                if(a.Scorpion>0 && !Has(q,1434)){GrantImmunity(q,1434,a.Scorpion);q.ImmuneDebuff=true;}
                a.Thunder=a.Awakening=a.Scorpion=0;
            }
            if(a.Visit.Lucky>0 && !Has(q,3195))GrantImmunity(q,3195,a.Visit.Lucky);
            if(Talent(q,121) && q.BloodKey=="qingfu" && q.BloodCount>=0)
            {
                a.Collections=Math.Min(6,q.BloodCount);
                if(a.Collections>0)a.Distributed=true;
            }
            if(Talent(q,33) && !a.Seen)a.Ash=Math.Min(10,(int)State.Round);
            if(q.QingFu>0)a.Coins=Math.Min(4,q.QingFu);
            if(q.Youling is {} soul)
            {
                if(Carries(q,3642))
                {
                    if(soul.Souls is >=0 and <=3)a.Souls=soul.Souls.Value;
                    a.Immune|=soul.Immunities;
                }
                if(Talent(q,104))
                {
                    if(soul.Mode is 1 or 2)a.Visit.Mode=soul.Mode;
                    a.Visit.Empower=soul.Empower;
                    a.Revived|=soul.Revived;
                }
            }
            if(Talent(q,36))
            {
                if(q.AuraHundreds is >=0 and <=6 and int hundreds)
                    a.Aura=Math.Min(q.MaxHp,hundreds*100);
                q.Shield=q.AbsorbingShield;
                q.DeerMarker=a.Aura/100;
            }
            if(q.RuinQi>0)a.Ash=Math.Min(10,q.RuinQi);
            RestoreMoon(q);
            if(Carries(q,3699) && q.TalentDisplayMarks.TryGetValue("field-resource/rabbit",out var wheel) &&
               wheel.TimeWheel is {} progress)
                a.Visit.Wheel.Recorded=Math.Max(a.Visit.Wheel.Recorded,(int)Math.Clamp(progress.Min,0,int.MaxValue));
            if(q==Mine || q==Rival)
            {
                if(Has(q,2104))a.DawnAwakened=true;
                else if(a.DawnAwakened)DawnGuard(q);
                if(Has(q,2103) && a.Visit.DawnMistTurns==0)
                    a.Visit.DawnMistTurns=Math.Clamp(q.Guards.First(g=>g.SkillId==2103).Turns-1,0,4);
                if(Carries(q,3699))WheelRoundEnd(q);
            }
            if(q.DouQi>0 && Talent(q,76))a.Fighting=Math.Min(100,q.DouQi);
            if(Has(q,3225))a.Visit.LastPp=TotalPp(q);
            a.Shadow=q.PandoraShadow;
            if(Talent(q,127))
            {
                a.Awake|=q.PandoraShadowUnlocked;
                a.Energy=Math.Clamp(q.Demon,0,4);
                if(a.Energy>0 && Carries(q,3910))q.ImmuneDebuff=true;
            }
            if((Talent(q,98) || Carries(q,3497)) && q.Chorus>0)a.Chorus=Math.Min(4,q.Chorus);
            foreach(var mark in q.TalentDisplayMarks.Values)
            {
                if(mark.Key=="lies" && mark.Summary is {} lies && lies.StartsWith("谎言") &&
                    lies.IndexOf('/') is >2 and int slash && int.TryParse(lies.AsSpan(2,slash-2),out int count))
                    a.Lies=Math.Clamp(count,0,10);
                if(mark.Summary is {} label)
                {
                    // Retain historical estimates when the live client has several candidates.
                    if(mark.Key=="mirror_phoenix" && label.StartsWith("镜影"))
                    {
                        var tokens=label.Split('·');
                        var range=tokens[0].Split('/')[0].Substring(2).Split('–');
                        if(int.TryParse(range[0],out int pool))
                        {
                            int upper=range.Length==2 && int.TryParse(range[1],out int high)?high:pool;
                            if(upper>=pool)a.MirrorPool=Math.Clamp(Math.Clamp(a.MirrorPool,pool,upper),0,q.MaxHp);
                        }
                        if(tokens.Length>1 && tokens[1].StartsWith("复活") && int.TryParse(tokens[1].Split('/')[0].AsSpan(2),out int lives))
                            a.Rebirth=Math.Clamp(lives,0,3);
                    }
                    if(mark.Key=="jade_deer" && label.StartsWith("灵气") &&
                        int.TryParse(label.Split('·')[0].TrimEnd('+').AsSpan(2),out int aura))
                    {
                        a.Aura=Math.Clamp(aura,0,Math.Min(650,(int)q.MaxHp));
                        q.DeerMarker=a.Aura/100;
                    }
                    if(mark.Key=="thunder_angel" && label.StartsWith("瑜华") &&
                        int.TryParse(label.Split('/')[0].AsSpan(2),out int jade))a.Visit.Jade=Math.Clamp(jade,0,3);
                    if(mark.Key=="sea_fury" && label.StartsWith("怒气 "))
                    {
                        var parts=label.Split('·');
                        if(int.TryParse(parts[0].AsSpan(3),out int rage))a.Rage=Math.Clamp(rage,0,300);
                        else if(parts[0].Substring(3).Split('–') is [var low,var high] && int.TryParse(low,out int min) && int.TryParse(high,out int max))
                            a.Rage=Math.Clamp(a.Rage,min,max);
                        if(parts.Length>1 && parts[1].Trim().StartsWith("战意 ") &&
                            int.TryParse(parts[1].Trim().AsSpan(3),out int momentum))a.Momentum=Math.Clamp(momentum,0,5);
                    }
                }
                if(!int.TryParse(mark.Count,out int value))
                {
                    if(mark.Key!="crane_resonance" || mark.Summary is not {} summary || !summary.StartsWith("共鸣") ||
                        !int.TryParse(summary[2..].TrimStart().Split('/')[0],out value))continue;
                }
                switch(mark.Key)
                {
                    case "coins":a.Coins=Math.Clamp(value,0,4);break;
                    case "bright_light":a.Visit.Light=Math.Clamp(value,0,3);break;
                    case "crane_hunt":a.Visit.Hunt=Math.Clamp(value,0,8);break;
                    case "crane_resonance":a.Chorus=Math.Clamp(value,0,4);break;
                    case "rewound":a.Rewound=value>0;break;
                    case "lies":a.Lies=Math.Clamp(value,0,10);break;
                }
            }
        }
    }

    private static int DramaSelected(SimEvent e,System.Collections.Generic.Stack<SimEvent> later,bool mine)
    {
        for(var prior=e.Previous;prior!=null && prior.Round==e.Round;prior=prior.Previous)
            if(prior.Mine==mine && !prior.Follow && prior.Move!=0)return prior.Move;
        foreach(var next in later)
        {
            if(next.Round!=e.Round)break;
            if(next.Mine==mine && !next.Follow && next.Move!=0)return next.Move;
        }
        return 0;
    }
}
