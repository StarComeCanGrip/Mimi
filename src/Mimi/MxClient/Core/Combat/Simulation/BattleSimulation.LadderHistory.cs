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
        ladder=Field==10 || State.MySpirits.Concat(State.RivalSpirits).Any(p=>p.Id is YakSpecies or MoonSpecies or 3403 or 3262 or 3266 or 3361 or 3171 or 3297 or 2315 or 3447
            or 3308 or 3018 or 3306 or 2949 or 2962 or 3039 or 3220 or 3159 or 2368 or 3407 or 2768 or 3422 ||
            p.SkillIds.Any(x=>x==1584 || LadderMove(x) || JanStoneRepeat(x)));
        if(!ladder)return;
        foreach(ref var effect in effects.AsSpan())
        {
            effect.Ladder=default;
            effect.Yak=default;
        }
        var history=new System.Collections.Generic.Stack<SimEvent>();
        var left=Mine;var right=Rival;
        for(var e=State.SimHistory;e!=null;e=e.Previous)
        {
            if(e.Move==0)continue;
            if(e.Follow && e.PassiveEffect && e.Move is not (399 or 1665 or 3496 or 3648 or 3667) && !MachineMove(e.Move) && !e.DeerRestored && e.Facts<=SimEvent.HitFacts.Observed)
            {
                var target=BattleState.Find(Team(!e.Mine),e.Target);
                bool targetDamage=target is {Id:3159} && (e.TargetLoss>0 || e.TargetDamageHits>0 || e.LionFallenMask!=0) ||
                    target is {Id:3317} && e.TargetLoss>0 ||
                    target is {Id:2862} && (e.TargetDamageHits??e.TargetLoss)>0;
                bool reflected=e.ActorDamageHits>0 && BattleState.Find(Team(e.Mine),e.Actor) is {Id:2862};
                if(!targetDamage && !reflected && !e.TargetDragonSoul.HasValue && !e.ActorDragonSoul.HasValue)continue;
            }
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
            // 飞龙激濑只有一段固伤。春水在后续回合仍沿用该笔减免。
            if(e.Move==3495 && e.DirectHit>0 && Carries(t,3263))b.Visit.SpringFixed=e.DirectHit;
            MoonHistory(p,t,e,!e.Follow && e.Round!=round);
            if(Carries(t,3699) && e.Move>0 && e.TargetLoss>0)
            {
                b.Visit.Wheel.Recorded+=e.TargetLoss;
                if(e.Round==State.Round)b.Visit.Wheel.DamageSegments++;
            }
            if(e.Move>0)
            {
                if(Talent(t,44) && e.TargetDragonSoul is {} targetSoul &&
                    !(e.Move==3496 && Element(t,6)) && e.EarlierOpponentCast() is not {Move:2940,Missed:false})
                    RestoreDragonSoul(ref b.Visit,targetSoul);
                if(Talent(p,44) && e.ActorDragonSoul is {} actorSoul)
                    RestoreDragonSoul(ref a.Visit,actorSoul);
                // 与天机洞破全盾反弹一致。保留原始掉血记录，仅调整机甲受击计数。
                int actorHits=e.ActorDamageHits.GetValueOrDefault();
                if(actorHits>0 && !e.Follow && Talent(p,31) && e.FieldBefore==14 &&
                    MachineMove(e.Move) && !Element(p,12))actorHits--;
                if(actorHits>0 && e.Move is 2638 or 2639 or 2640 && !e.Missed &&
                    t.Id==3114 && Talent(t,54) && e.TargetLoss==0 && e.TargetDamageHits>0)
                    actorHits--;
                RestoreMachineDamage(p,actorHits);
                RestoreMachineDamage(t,e.TargetDamageHits ?? (e.TargetLoss>0 || e.DirectHit>0?1:0),e.TargetLoss,e.MachineTargetChanges);
            }
            if(e.Follow)
            {
                if(!e.PassiveEffect)ConsumeBlade(p,e.Move);
                if(e.Move==3648 && e.ArrowPp is int arrow)Fx(p).JanStone.ArrowPp=arrow;
                if(Talent(t,76) && !e.Missed && (e.TargetLoss>0 || e.TargetDamageHits>0 || e.LionFallenMask!=0) && Attack(e.Move))
                {
                    b.Fighting=Math.Min(100,b.Fighting+10*Team(!e.Mine).Count(q=>Math.Abs(q.Index-t.Index)==1));
                    RestoreLionNeighbours(e,p,t,true);
                }
                if(e.Move==1665 && !e.Missed)a.Visit.BlizzardHit=true;
                if(e.Move==399)a.Visit.SecondStrike=false;
                if(MachineMove(e.Move))
                    a.Visit.Machines[e.Move-2638]=default;
                if(killed && e.Round>0)DeferMachineTails(ref a.Visit.Machines,e.Round-1);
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
                // 204024 R17 只有鹤一侧的动作，R18 塞勒姆实回 392。单边记录不能
                // 证明先后手，只有双方出招顺序可核实时才从历史补记平波的三回合降疗。
                // R12 美狄亚同回合先补位再出招。补位不能遮住后面的主动技能。
                if(e.Move==3496 && !e.Missed && e.Round==round && firstSide==e.Mine &&
                    e.OpponentCast(State.SimHistory)!=null)
                    b.Visit.Cut=Math.Clamp(2-(int)(State.Round-e.Round),0,2);
                if(killed && Talent(p,92) && IsGodPet(t))a.GodKill=true;
                continue;
            }
            if(e.Move<0)
            {
                if(Carries(p,1604) && a.IceCover>0 && a.IceCover>=e.Round)
                    foreach(var q in Team(e.Mine))Fx(q).Ladder.IceCover=-1;
                if(Carries(p,1750))ExtendBlessing(p,e.EntryRound??e.Round);
                bool milk=a.Visit.MilkGuard>0;
                WheelLeave(p,null,true);
                bool justReplaced=e.EntryRound==State.Round;
                // 织梦来源阵亡时，补位快照可能仍带上轮额耗开关。不能把它当成新的独立额耗。
                if(justReplaced && b.Visit.DreamCost>0 && Fx(t).Extra==1)Fx(t).Extra=0;
                LeaveLadder(p,t,true,e.EntryRound??e.Round);
                if(LadderMove(Fx(p).RepeatId) || JanStoneRepeat(Fx(p).RepeatId))Fx(p).RepeatLeft=0;
                if(BattleState.Find(Team(e.Mine),-e.Move) is {} next)
                {
                    EnterLadder(next,t,false,true,e.EntryRound??e.Round,replacement:justReplaced);
                    if(e.EntryRound==null && Talent(next,31) && !Carries(next,1571) && e.Round==State.Round)
                        Fx(next).Ladder.Visit.MachineGuard=next.ImmuneDebuff;
                    if(milk)MilkTransfer(p,next,e.Round!=State.Round || next.AbsorbingShield>0 || history.Count>0);
                }
                continue;
            }
            bool first=round!=e.Round;
            if(first)firstSide=e.Mine;
            round=e.Round;
            int id=e.Move;
            // 先手自灭使另一方整次行动取消，未打出的连段留到补位后。
            if(first && id==1369 && !e.Missed && e.Round>0)
            {
                DeferMachineTails(ref b.Visit.Machines,e.Round-1);
                if(e.Round==State.Round)Fx(t).LastCommittedBeforeSkip=e.SkippedChoice;
            }
            bool power=Attack(id);
            // 孤爪只影响当回合的后手回复，上一回合回执的50%不能继续扣下一回合。
            RestoreYakCast(p,e,first,power);
            if(Talent(p,131) || Carries(p,3968))
                RestorePhoto(p,t,e,history);
            if(Talent(p,31) && !Carries(p,1571))a.Visit.MachineGuard=first;
            // 10:06 的首发在多次受击后仍连续七次只回 200，尾段也符合零增威。
            // 只根据本次在场已经出现的提示回血修正技能读数，不清除血脉的受击次数。
            if(id==2638 && a.Visit.Odd && a.Visit.Reduction>=5 && MachineChanges(p)==0 &&
               e.PlasmaHeal is 200 or 300)
                a.Visit.NoChargeObserved=e.PlasmaHeal==200;
            // Pair the two active casts, ignoring carried hits and switches. A stopped
            // opponent may have no visible choice, so do not guess a blocked slot.
            if((id==2639 || Carries(t,2639)) && e.EarlierOpponentCast() is {} earlier)
            {
                if(id==2639 && !e.Missed)SealBlade(ref b,t,earlier.Move);
                if(earlier.Move==2639 && !earlier.Missed)SealBlade(ref a,p,id);
            }
            ConsumeBlade(p,id);
            if(killed && e.Round>0)DeferMachineTails(ref a.Visit.Machines,e.Round-1);
            if(MachineMove(id))
                a.Visit.Machines[id-2638]=MachineChain.Start(id,e.Round,t.Id,e.Missed,e.OpponentBenchHp);
            if(id==1571)a.Visit.MachineIronThrough=e.Round+1;
            if(b.Visit.MachineIronThrough>=e.Round)b.Visit.MachineIronReaction=e.Round;
            RestoreRockAndRuin(p,e,first,power);
            if(id==2674 && (e.FieldBefore is 0 or 21 or 100 || e.OpeningFieldLeft-1<=(first?3:2)))
                a.FireCost=b.FireCost=Math.Clamp(3-(int)(State.Round-e.Round),0,3);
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
            // 224629 R37、R41：已经采过的队友后来阵亡，不能倒推为滋养时就已阵亡。
            if(id==3490)StarBloom(p,t,true,e.FlowerTargets);
            if(FlowerUser(p))FlowerCast(p,t,id,true,e.FlowerTargets);
            // 含英结算后立即判半血，之后的翠芽续段或对手回血都不改变这次判定。
            if(power)a.Visit.Pierce=id==3492 && (e.Receipt?.FlowerHpLeft is int leftHp
                ? leftHp*2>=t.MaxHp
                : !(e.DefeatedTarget || e.TargetBelowHalf ||
                    (e.Facts&(SimEvent.HitFacts.BelowHalf|SimEvent.HitFacts.Knockout))!=0));
            RememberThunder(p,t,id,killed);
            if(id==3383 && Angel(p) && !history.Any(x=>x.Mine==e.Mine && x.Actor==e.Actor && x.Move==3383))
                a.AngelSeen=true;
            if(Talent(t,76) && power && !e.Missed && !killed && !e.DefeatedTarget)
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
                if(id==2857 && a.Spirit && a.Clears<3 && BloodRules.IsEnvironment(e.FieldBefore,catalog))a.Clears++;
                int slot=Array.IndexOf(p.SkillIds,(ushort)id);
                if(slot>=0)a.Distinct|=1<<slot;
                if(System.Numerics.BitOperations.PopCount((uint)a.Distinct)>=(a.Spirit?4:3))a.Distinct=0;
            }
            a.Visit.LionSlow=false;
            if(Talent(p,76) || Talent(t,76) || id==3228)RestoreLion(e,p,t,power);
            if(id==2412)a.Opened=true;
            if(id==1730 && !e.Missed)a.Dance=true;
            if(id==2939){a.Visit.DragonSoul=Math.Min(5,a.Visit.DragonSoul+3);a.Visit.DragonBuff=6;}
            if(Talent(p,44) && catalog.Skill((uint)id) is {DamageType:3})
                a.Visit.DragonSoul=Math.Min(5,a.Visit.DragonSoul+DragonSoulGain(RecordedMartialPriority(p,e)));
            if(id is 3493 or 3496 && e.TargetDragonSoul==null && !e.Missed && Talent(t,44) &&
                !(id==3496 && Element(t,6)) && e.EarlierOpponentCast() is not {Move:2940,Missed:false})
                RestoreDragonSoul(ref b.Visit,new(id==3493?2:1,null));
            if(id==3998 && !e.Missed)
            {
                a.Visit.FrostRecordRound=e.Round;
                p.FrostDragonRecordedPower=e.EarlierOpponentCast() is {} opponent && Attack(opponent.Move)
                    ?catalog.Skill((uint)opponent.Move)!.PowerValue:0;
            }
            if(power && b.Visit.FrostRecordRound==e.Round)
                t.FrostDragonRecordedPower=catalog.Skill((uint)id)!.PowerValue;
            if(id==1586 && !e.Missed)a.Visit.DragonArmorRound=e.Round;
            if(id==2942 && !DragonTookDamageBefore(e))
                a.DragonPower=Math.Min(40,a.DragonPower+15);
            if(id==2277 || id==2864){a.Visit.ExpelGuard=a.Visit.Controls=5;if(id==2864)a.Visit.Turtle=5;}
            if(id==1743)a.Visit.Wall=4;
            if(id==1839)a.Visit.Wall=0;
            if(id==1838 && !a.Visit.WallUsed && Ready(p,1839))
            {
                a.Visit.WallUsed=true;
                a.Visit.Wall=3;
            }
            if(id==2365 && !e.Missed && !killed && !DragonTookDamageBefore(e))Fx(t).Mark=true;
            if(id==3195)a.Visit.Lucky=5;
            if(a.Visit.Lucky>0 && id!=3195)a.Visit.Lucky--;
            if(a.Visit.Turtle>0)a.Visit.Turtle--;
            if(a.Visit.ExpelGuard>0)a.Visit.ExpelGuard--;
            if(a.Visit.DragonBuff>0)a.Visit.DragonBuff--;
            if(a.Visit.Wall>0 && (!Carries(p,1838) || !killed))a.Visit.Wall--;
            if(Carries(p,2855))a.Visit.DeerCutThrough=first?e.Round+1:0;
            if(id==2856){Fx(p).RepeatId=2856;Fx(p).RepeatLeft=1;}
            else if(Fx(p).RepeatId==2856)Fx(p).RepeatLeft=0;
            if(id==1252 && !e.Missed)Weaken(t,2,50);
            if(id==3204 && !e.Missed)a.Visit.DoubleNext=true;
            else a.Visit.DoubleNext=false;
            if(id==1714)a.Visit.DoomRound=e.Round+2;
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
            if(id==1842)MarkShatteredRock(p,t,e.Round);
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
            if(!killed || id==3640)a.Visit.DreamGuard=id==3640 && !e.Missed && p.ImmuneDebuff;
            // R26 扬灵后免负保留至 R30，期间刷新浮影不能覆盖它。
            if(id==3494 && !e.Missed && p.ImmuneDebuff)
                a.Visit.NoDrop=4;
            else if(a.Visit.NoDrop>0 && !killed)
                a.Visit.NoDrop--;
            // R41 天气挡住乐园，R42 对焦先锁场，均触发织梦额耗。旧战报只有额耗开关。
            if(id==3640 && !e.Missed && t.ExtraPp && State.Round>=e.Round && State.Round-e.Round<4 &&
                (!AdviceField.CanSummon(e.FieldBefore,24,catalog) ||
                 e.EarlierOpponentCast() is {Move:3969,Missed:false} && e.FieldBefore is not (0 or 100)))
                b.Visit.DreamCost=4-(int)(State.Round-e.Round);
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
                a.Visit.Jade=b.Visit.Light;
                if(a.Visit.Jade>=2)a.Visit.HalfDrop=4;
            }
            if(a.Visit.Controls>0)a.Visit.Controls--;
            if(a.Visit.HalfDrop>0)a.Visit.HalfDrop--;
            if(power && Carries(p,3497)){a.Chorus=Math.Min(4,a.Chorus+b.Visit.Hunt);b.Visit.Hunt=0;}
            bool fullCrane=power && first && Talent(p,98) && a.Chorus==4;
            if(fullCrane)
                a.Chorus=CraneRemainingChorus(p);
            if(id==3495)
            {
                b.Visit.Hunt=Math.Min(8,b.Visit.Hunt+2*a.Chorus);
                if(a.Chorus>0){a.Visit.Dragon=4;a.Visit.DragonBonus=20+15*a.Chorus;}
                a.Chorus=0;
            }
            if(id==3496)a.Chorus=Math.Min(4,a.Chorus+1);
            // R5 首段被抵抗，即使只打到护盾也要恢复这层共鸣，R7 飞龙转化三层。
            if(power && !fullCrane && Talent(p,98) && !e.Missed &&
                BattleMatchup.Relation(catalog.Skill((uint)id)!.Property,catalog.Spirit(t.Id),e.FieldBefore,false)<0)
                a.Chorus=Math.Min(4,a.Chorus+1);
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
            if(id==1750)
                StartBlessing(p,e.Mine,e.Round,e.BlessLocked ??
                    (p.StageLockTurns>0 && State.MySpirits.Concat(State.RivalSpirits).All(q=>q.StageLockTurns>0)));
            if(id==1604)foreach(var q in Team(e.Mine))Fx(q).Ladder.IceCover=(int)e.Round+5;
            if(Talent(p,132))
            {
                if((a.Visit.Pending==1 && catalog.Skill((uint)id)?.Property==18) ||
                   (a.Visit.Pending==2 && catalog.Skill((uint)id)?.Property!=18))
                    a.Visit.Pending=0;
                if(id==3940 && !e.Missed)a.Visit.Pending=Kinds(p)<=2?1:2;
            }
            if(id is 1584 or 1877 && !e.Missed)StartTeamCover(p,e.Mine,id,e.Round,e.CoverAllies);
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
            // 普通技能的续段已由 RestoreLeagueEvent 按顺序恢复，不能在第二次遍历时抹掉。
            if(id==3911 || id==f.RepeatId && (LadderMove(id) || JanStoneRepeat(id)))CancelRecast(ref f,id);
            // A knockout by the selected skill leaves no target for a follow-up.
            if(!killed && f.RepeatLeft>0 && (LadderMove(f.RepeatId) || JanStoneRepeat(f.RepeatId)) && id!=f.RepeatId)
            {
                f.RepeatLeft--;
                if(f.RepeatId==3491 && f.RepeatLeft==0 && b.Bud is >0 and <4)b.Bud++;
                if(f.RepeatId==3496)a.Chorus=Math.Min(4,a.Chorus+1);
                if(f.RepeatId==2683)a.Visit.Wave++;
            }
            if(id==3971 && !e.Missed && NoPhotoField(e.FieldBefore))
            {f.RepeatId=id;f.RepeatLeft=2;}
            if(id==3268 && !e.Missed)
            {
                f.RepeatId=id;
                f.RepeatLeft=QiExtraTurns(e.Mine);
                a.Visit.QiHeal=e.QiRecovery?.HpV??40;
                a.Visit.QiBase=e.QiRecovery is {} startHeal && startHeal.HpLeft<p.MaxHp
                    ?Math.Max(40,(p.MaxHp-startHeal.HpLeft+startHeal.HpV)/4):40;
                a.Visit.QiLow=e.QiRecovery is {} hp && hp.HpLeft<p.MaxHp && (hp.HpLeft-hp.HpV)*2<=p.MaxHp;
            }
            if(QiUser(p) && (power || id==3268) && catalog.Skill((uint)id) is {} strike)
            {
                ApplyQiStrike(p,t,strike);
                if(killed && e.TargetLoss>0)RecoverQi(p,t);
            }
            if(id==1665 && State.CombatType!=2)
            {f.RepeatId=id;f.RepeatLeft=2;a.Visit.BlizzardHit=!e.Missed;}
            // 有盾分支才有第二段。只在实测首段可拆、结算时仍有盾时恢复一次续段。
            if(id==3633 && !e.Missed && e.PanelHit>0 && p.Shield>0 && e.Round==State.Round)
            {
                // 回执仅含扣血量。游灵未消耗时可还原此段固定减免。
                int waveBase=e.PanelHit;
                if(Carries(t,3642) && t.Youling?.Souls is int souls)
                    waveBase+=SoulFlatReduction(souls);
                a.Visit.Wave=Math.Min(150,waveBase*35/100);
                if(a.Visit.Wave>0){f.RepeatId=id;f.RepeatLeft=1;}
            }
            if(id==3641 && !e.Missed)
            {
                if((e.Facts&SimEvent.HitFacts.SoulRepeat)!=0 || e.DirectHit>=200)
                {f.RepeatId=id;f.RepeatLeft=3;}
                else if(e.DirectHit is >0 and <200 || e.TargetDamageHits==1 && e.TargetLoss<200)
                {
                    var opposed=e.OpponentCast(State.SimHistory);
                    if(opposed is {Move:>0} && opposed.Mine!=e.Mine && opposed.Round==e.Round)
                    {
                        a.Visit.Evade=opposed.Move;
                        a.Visit.EvadeLeft=Math.Clamp(2-(int)(State.Round-e.Round),0,2);
                    }
                }
            }
            if(id==195)a.Visit.SandLeft=e.Missed?0:4;
            else if(!killed && a.Visit.SandLeft>0)a.Visit.SandLeft--;
            if(id==1516){f.RepeatId=id;f.RepeatLeft=1;}
            if(id==2965)
            {
                int delta=RecordedMartialPriority(p,PreviousMartialCast(e))-RecordedMartialPriority(p,e);
                f.RepeatId=id;
                f.RepeatLeft=MartialFollowTurns(delta);
            }
            if(Carries(p,2965) && e.Round==State.Round)f.LastMartialPriority=RecordedMartialPriority(p,e);
            if(id==2453)
            {
                f.RepeatId=id;
                f.RepeatLeft=2;
            }
            if(id==3648 && !e.Missed)
            {
                f.RepeatId=id;
                f.RepeatLeft=2;
                f.JanStone.ArrowPp=e.ArrowPp??TotalPp(p);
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
            if(!e.Missed && id==HickoryLotus && e.Receipt is {LotusStages:>0} lotus)
            {
                f.Hickory.LotusStages=lotus.LotusStages;
                f.RepeatId=id;
                f.RepeatLeft=Math.Min(4,lotus.LotusStages);
            }
            if(id==1878 || !e.Missed && (id is 3491 or 3496 or 3805 or 3667 or 2414 or 3676 or 3913 or 1840 or 1915 or 2332 or 3999 ||
                id==3941 && PrismRepeated(e)))
            {
                f.RepeatId=id;
                f.RepeatLeft=id switch
                {
                    1878 or 3491 or 2414 or 3941 or 1840 or 2332 or 3999=>2,
                    3913 when (e.Facts&SimEvent.HitFacts.PandoraOpening)!=0=>
                        (e.Facts&SimEvent.HitFacts.PandoraThird)!=0?2:1,
                    3913 when !Team(e.Mine).Exists(q=>q.Hp>1 && Math.Abs(p.Index-q.Index)==1)=>2,
                    3496 when e.Receipt is {WaveExtended:true}=>2,
                    3496 when e.Reading is {} start && (e.Mine?start.MySpeed:start.RivalSpeed)!=0 &&
                        !e.DamagedBeforeCast()=>2,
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
            if(a.IceCover>0)a.IceCover=Math.Max(0,a.IceCover-(int)State.Round);
            if(q==Mine || q==Rival)
            {
                if(a.Visit.DragonArmorRound>0)
                {
                    int turns=4-(int)(State.Round-a.Visit.DragonArmorRound+1);
                    if(turns>0 && !Has(q,1586))GrantImmunity(q,1586,turns);
                    if(Has(q,1586))q.ImmuneDebuff=true;
                }
                if(a.Photos.Full)q.ImmuneDebuff=true;
                if((a.Visit.PhotoCost || a.Visit.DreamCost>0) && q.ExtraPp && Fx(q).Extra==1)Fx(q).Extra=0;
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
                    ReconcileSoulImmunities(q,soul);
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
                if(a.Spirit){q.FieldStatusKnown=true;q.ImmuneStatus=32768;}
            }
            if(Talent(q,33) && q.RecordedRuinQi is int ash)a.Ash=Math.Clamp(ash,0,10);
            RestoreMoon(q);
            if(q.TalentDisplayMarks.TryGetValue("yak/self",out var yak))RestoreYakMarks(q,yak.Summary);
            if(Carries(q,3699) && q.TalentDisplayMarks.TryGetValue("field-resource/rabbit",out var wheel) &&
               wheel.TimeWheel is {} progress)
                a.Visit.Wheel.Recorded=Math.Max(a.Visit.Wheel.Recorded,(int)Math.Clamp(progress.Min,0,int.MaxValue));
            if(q==Mine || q==Rival)
            {
                // 18:18 R11 对面孤爪先手后，明光一层应为105%，回执仍为52%，
                // 电戟应回31。仅在当前明光与面板确认减半时保留这一回合。
                var foe=q==Mine?Rival:Mine;
                if(Talent(q,92) && Has(foe,3276) && q.HealingRate is byte observedRate &&
                    observedRate==(100+5*Fx(foe).Ladder.Visit.Light)/2)
                    Fx(q).HalfHeal=true;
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
                if(a.Energy>0 && Carries(q,3910) && (q==Mine || q==Rival))q.ImmuneDebuff=true;
            }
            if((Talent(q,98) || Carries(q,3497)) && q.Chorus>0)a.Chorus=Math.Min(4,q.Chorus);
            foreach(var mark in q.TalentDisplayMarks.Values)
            {
                if(mark.Key=="lies" && mark.Summary is {} lies && lies.StartsWith("谎言") &&
                    lies.IndexOf('/') is >2 and int slash && int.TryParse(lies.AsSpan(2,slash-2),out int count))
                    a.Lies=Math.Clamp(count,0,10);
                if(mark.Summary is {} label)
                {
                    if(mark.Key=="dragon_soul" && label.StartsWith("龙魂 ") && label.EndsWith("/5") &&
                        int.TryParse(label.AsSpan(3,label.Length-5),out int dragonSoul))
                        a.Visit.DragonSoul=Math.Clamp(dragonSoul,0,5);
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
            // 飞龙的狩猎层数和全队回血可交叉确认实际共鸣。仅在无其他增减疗时校正估算标记。
            if(Carries(q,3497) && q==Lead(q.SimulationSlot<State.MySpirits.Count) &&
                q.HealingRate is byte rate && rate is >=105 and <=120 && rate%5==0 &&
                Field is not (8 or 24) && a.Bud<=1 && !a.Visit.Weaken && a.Visit.Cut==0 &&
                a.Embedded==0 && a.Visit.MoonCut==0 && a.Visit.FireCut==0 &&
                (q==Mine?Rival:Mine).Id!=3018 && Has(q,3497))
                a.Chorus=(rate-100)/5;
        }
    }

    private static void RestoreDragonSoul(ref VisitState visit,SimEvent.DragonSoulReceipt receipt)
    {
        if(receipt.Remaining is int remaining)visit.DragonSoul=Math.Clamp(remaining,0,5);
        else if(!visit.Scale)visit.DragonSoul=Math.Max(0,visit.DragonSoul-receipt.Attempts);
    }

    private void RestoreMachineDamage(SpiritState pet,int hits,int loss=0,HpVar[]? changes=null)
    {
        if(hits<=0 || !Talent(pet,31))return;
        ref var visit=ref Fx(pet).Ladder.Visit;
        if(visit.Odd)visit.Reduction=Math.Min(8,visit.Reduction+hits);
        // 冷库两条精力回执分别扣90、99，HitTimes各为8。逐条检查限伤，不用总伤或动画次数替代。
        else if(changes is {Length:>0})
        {
            foreach(var hp in changes)
                if(hp.HpV<0 && hp.HpLeft>0 && -hp.HpV==MachineShellLimit(pet,visit.Limit))
                    visit.Limit=Math.Min(3,visit.Limit+1);
        }
        // 旧记录缺分段时，只接受明确的单次受击。
        else if(hits==1 && loss==MachineShellLimit(pet,visit.Limit))visit.Limit=Math.Min(3,visit.Limit+1);
    }

    private bool PrismRepeated(SimEvent cast)
    {
        // 一啸长空只对连续同属性或对面未行动触发续段。补位后新目标无前招。
        if(cast.OpponentCast(State.SimHistory) is not {} other)return true;
        for(var previous=cast.Previous;previous!=null && previous.Round+1>=cast.Round;previous=previous.Previous)
        {
            if(previous.Mine==cast.Mine || previous.Follow || previous.Round==cast.Round || previous.Move==0)continue;
            return previous.Move>0 && previous.Actor==cast.Target &&
                catalog.Skill((uint)previous.Move)?.Property==catalog.Skill((uint)other.Move)?.Property;
        }
        return false;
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
