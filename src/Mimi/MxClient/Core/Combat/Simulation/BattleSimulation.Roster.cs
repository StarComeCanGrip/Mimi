using System;
using System.Linq;
namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private static bool Has(SpiritState pet,uint id) => FixedDamageForecast.Protected(pet,id);
    private bool Element(SpiritState p,int id) => catalog.Spirit(p.Id)!.Features.Contains(id);
    private static int Positive(SpiritState p) => p.Stages.Sum(x=>Math.Max(0,x));
    private static int Negative(SpiritState p) => p.Stages.Sum(x=>Math.Max(0,-x));
    private static int Items(SpiritState p) => p.Stages.Count(x=>x!=0);
    private static int Bad(SpiritState p) => p.Buffs.Select(x=>x.Id).Distinct().Count()+p.Stages.Count(x=>x<0);
    private static int Empty(SpiritState p)
    {
        int count=0;
        for(int i=0;i<4;i++) if(p.SkillIds[i]!=0 && p.KnownPpAt(i)==0) count++;
        return count;
    }
    private int Speed(SpiritState p) => BattlePetSpeeds.FieldPanel(p,Fx(p).Panel.Speed+(HickoryGuarded(p)?100:0),Field,catalog)+JanStoneSpeedBonus(p,p==Mine?Rival:Mine);
    private int SpeedGap(SpiritState p,SpiritState t) =>
        Math.Max(0,BattlePetSpeeds.Effective(t,Speed(t)).Low-BattlePetSpeeds.Effective(p,Speed(p)).Low);
    private void Up(SpiritState p,int i,int count=1)
    {
        if(Fx(p).Wu.LockRound>=WuRound && p.StageLockTurns>0)return;
        if(Fx(p).JanStone.LockStarted>0)return;
        if(Fx(p).StarLock!=0 && p.StageLockTurns>0)return;
        if(count<0 && Fx(p).Hickory.ReverseDrops) count=-count;
        if(ladder)count=LadderStage(p,i,count);
        int stage=Math.Clamp(p.Stages[i]+count,-6,6);
        if (count<0 && stage<0 && Fx(p).FallenTreatment) TransferFallenStage(p,p==Mine?Rival:Mine,i,stage);
        else p.Stages[i]=stage;
    }
    private void GiveStage(SpiritState source,SpiritState target,int index,int count=1) =>
        Up(target,index,count>0 && Has(source,3069) ? 2*count : count);
    private static void Invert(SpiritState p)
    {
        for(int i=0;i<7;i++) if(p.Stages[i]>0) p.Stages[i]=-p.Stages[i];
    }
    private bool Clear(SpiritState p,bool force=false,bool both=false)
    {
        if(p.StageLockTurns>0 || !force && p.ImmuneDebuff) return false;
        bool any=false,dropped=false;
        for(int i=0;i<7;i++) if(p.Stages[i]>0 || both && p.Stages[i]<0)
        {
            dropped|=p.Stages[i]>0;
            p.Stages[i]=0;
            any=true;
        }
        // 224629 R34 掠魂清掉魔攻、魔防各两级，游灵只降低对手一次魔防。
        if(dropped && ladder && (p==Mine || p==Rival))SoulStageDrop(p);
        return any;
    }
    private void Cleanse(SpiritState p,SpiritState? transfer=null)
    {
        for(int i=0;i<7;i++) if(p.Stages[i]<0)
        {
            if(transfer!=null && !transfer.ImmuneDebuff) Up(transfer,i,p.Stages[i]);
            p.Stages[i]=0;
        }
        if(transfer!=null)
        {
            if(Fx(p).BoundTurns>0) Bind(transfer);
            foreach(var b in p.Buffs) if(b.Id!=13 && !RejectStatus(transfer,b.Id,Fx(p).DeepSleep))
            {
                if(HardControl.IsHard(b.Id)) Stop(transfer,b.Id,Fx(p).DeepSleep);
                else transfer.Buffs.Add(b);
            }
        }
        ClearAbnormal(p);
    }
    private void ClearAbnormal(SpiritState p)
    {
        p.Buffs.Clear();
        Fx(p).DeepSleep=false;
        Fx(p).ControlLeft=Fx(p).BoundTurns=Fx(p).Confused=0;
        Fx(p).Paralyzed=false;
    }
    private void ReactToControl(SpiritState t,byte status)
    {
        if(t.Died || !BuffNames.IsControl(status)) return;
        if(Has(t,3069))
        {
            byte added=t.Buffs.Any(x=>x.Id==3)?(byte)10:(byte)3;
            if(t.Buffs.Any(x=>x.Id==added)) return;
            t.Buffs.Add(new BuffInfo(added,1,0));
            if(added==3 && t.StageLockTurns==0) Up(t,0,-2);
        }
        else if(Has(t,3070) && t.StageLockTurns==0) Up(t,2,-1);
    }
    private void MistDamage(SpiritState pet,int raw)
    {
        // Abnormal damage cannot finish the mist user. Leave direct
        // move damage and all later hits free to knock it out.
        if(pet.Hp<=1 || raw<=0) return;
        int loss=Math.Min(pet.Hp-1,raw);
        pet.Hp-=(ushort)loss;
        log?.Add($"瘴雾异常扣{loss}");
    }
    private void AfterEnemyCast(SpiritState pet)
    {
        if(pet.Died || pet.Buffs.Count==0)return;
        bool mist=Has(pet,3069);
        if(mist && pet.Buffs.Exists(b=>b.Id==3))
        {
            MistDamage(pet,pet.MaxHp/8);
            Fx(pet).BurnTicked=true;
        }
        if(!pet.Buffs.Exists(b=>b.Id==10))return;
        if(MoonTalent(pet)){MoonDisplayHeal(pet,pet.MaxHp/4);return;}
        // 异常直接扣精力，不经威力/固伤减免。瘴满雾只防异常致死。
        int loss=Math.Min(pet.Hp-(mist?1:0),pet.MaxHp/4);
        pet.Hp-=(ushort)loss;
        log?.Add($"诅咒扣{loss}");
    }
    private void TickAilments(SpiritState pet)
    {
        if(pet.Died) return;
        if(!pet.Buffs.Exists(b=>b.Id==6)) Fx(pet).Toxic=0;
        if(pet.Buffs.Count==0) return;
        if(!Has(pet,3069))
        {
            if(ladder && pet.Buffs.Exists(b=>b.Id==9))
            {
                int hp=pet.Hp;Damage(pet,pet.MaxHp/8,self:true);
                Heal(pet==Mine?Rival:Mine,hp-pet.Hp);
            }
            if(MoonTalent(pet))
            {
                if(pet.Buffs.Exists(b=>b.Id==3))MoonDisplayHeal(pet,pet.MaxHp/8);
                if(pet.Buffs.Exists(b=>b.Id==5))MoonDisplayHeal(pet,pet.MaxHp/8);
                if(pet.Buffs.Exists(b=>b.Id==6))MoonDisplayHeal(pet,pet.MaxHp*++Fx(pet).Toxic/16);
                return;
            }
            if(pet.Buffs.Exists(b=>b.Id==3)) Damage(pet,pet.MaxHp/8,self:true);
            if(pet.Buffs.Exists(b=>b.Id==5)) Damage(pet,pet.MaxHp/8,self:true);
            if(pet.Buffs.Exists(b=>b.Id==6)) Damage(pet,pet.MaxHp*++Fx(pet).Toxic/16,self:true);
            return;
        }
        foreach(byte id in pet.Buffs.Select(b=>b.Id).Distinct())
        {
            switch(id)
            {
                case 3 when !Fx(pet).BurnTicked: case 5: MistDamage(pet,pet.MaxHp/8);break;
                case 9:
                    int before=pet.Hp;
                    MistDamage(pet,pet.MaxHp/8);
                    Heal(pet==Mine?Rival:Mine,before-pet.Hp);break;
                case 6: MistDamage(pet,pet.MaxHp*++Fx(pet).Toxic/16);break;
            }
        }
    }
    private bool RejectStatus(SpiritState target,byte status,bool deepSleep=false)
    {
        if(status==4 && Element(target,6))return true;
        if(Has(target,2711))return true;
        if(SalemImmune(target,status) || JadeImmune(target,status) || WuStatusImmune(target,status) || JanImmune(target,status))return true;
        if(ladder && Fx(target).Ladder.Visit.CatchStatus)
        {
            if(Fx(target).Ladder.StoredStatus==0)
            {
                Fx(target).Ladder.StoredStatus=status;
                Fx(target).Ladder.StoredDeepSleep=status==1 && deepSleep;
            }
            return true;
        }
        if(ladder && (MoonConvert(target,status) || LadderImmune(target,status)))return true;
        if(target.Id==2399 && status is 1 or 8)return true;
        if(status==1 && target.SkillIds.Contains((ushort)3744)) return true;
        ReactToControl(target,status);
        if(AdviceControl.Immune(target,status,Field))return true;
        if(ladder && Carries(target,3642))return SoulImmunity(target,status);
        return InterceptStatus(target,status);
    }
    private bool Bind(SpiritState t)
    {
        if(RejectStatus(t,13)) return false;
        if(Fx(t).BoundTurns>0)return false;
        if(TryTransferFallenAilment(t,13))return true;
        Fx(t).BoundTurns=BindRules.Duration;
        if(!BindRules.Active(t)) t.Buffs.Add(new BuffInfo(13,1,0));
        return true;
    }
    // 暂按 2026-12-31 两场回放反推，检索“幻魅到期清虚弱”复查。
    // 19:05:36 R20 幻魅后换恶灵总长，R21 虚弱删 PP，R22/23 骸灵贯穿 101/102；
    // 10:46:06 同序换德罗拉，R38 钻石风暴 295。两场均有旧幻魅结算，且虚弱用掉最后 1 PP。
    // 假设旧幻魅到期清除了对换入宠新挂的虚弱。待非末 PP 样本复核，不推广到同目标或雾灵。
    private void RememberCharmSwitch(SpiritState caster,SpiritState outgoing,int incoming,uint round)
    {
        ref var f=ref Fx(caster);
        if(round!=0 && f.LastActiveRound==round && f.LastActive==1762 &&
            PoisonQueenRules.AppliesTo(caster.Id) && Fx(outgoing).WeakDamagePercent==34)
            f.CharmReplacement=incoming;
    }

    private void ApplyWeakness(SpiritState target,bool charmExpired)
    {
        if(charmExpired) Weaken(target,0,100);
        else Weaken(target,3,60);
    }

    private void Weaken(SpiritState t,int turns,int rate,bool self=false)
    {
        Fx(t).SelfWeak=self;
        Fx(t).WeakTurns=turns;
        Fx(t).WeakDamagePercent=rate;
    }
    private void Slot(SpiritState t,int id,int amount)
    {
        int slot=Array.IndexOf(t.SkillIds,(ushort)id);
        if(slot>=0 && id>0 && (amount<0?!PpImmunity.Contains((uint)id):Refundable(id)))
            Change(t,slot,amount);
    }
    private void Requiem(bool mine,SpiritState p,SpiritState t)
    {
        int healing=Math.Clamp((t.Hp-p.Hp)*3/10,30,100);
        foreach(var q in Team(mine)) Heal(q,healing);
        int amount=FixedDamageForecast.Requiem(t,Field);
        Damage(t,amount);Bench(!mine,amount);
    }

    private int Mitigate(SpiritState t,SpiritState p,int amount,bool power)
    {
        if(BloodRules.HasAwakenedTalent(t,26))amount=amount*DarkSourcePercent(t)/100;
        if(Fx(t).FlyingFirst) amount=amount*(100-Math.Min(30,5*Fx(t).Flight))/100;
        if(Fx(t).DryField) amount=amount*6/10;
        if(power && Fx(t).SoulReduction>0) amount=amount*8/10;
        if(power && Has(t,2250) && catalog.Skill((uint)Fx(p).LastSkill)?.DamageType==1)
        {
            int left=t.Guards.First(g=>g.SkillId==2250).Turns;
            if(left>=3)amount=amount*3/4;
        }
        if(Has(t,3744)) amount-=60+10*Colors(t!=Mine);
        if(Has(t,2590)) amount-=Math.Max(Fx(t).FailedWeather?30:0,80-20*Fx(t).SongHits);
        if(Has(t,2796)) amount-=power?(Field is 0 or 21 or 100?60:80):40;
        if(Has(t,2635)) amount=amount*(100-10*Math.Clamp(Fx(t).Marks,1,7))/100;
        if(Has(t,2379)) amount=amount*7/10;
        if(Has(t,3388)) amount/=2;
        if(Has(t,3406)) amount=amount*(t.Hp%4==0?50:75)/100;
        if(Has(t,3915)) amount=amount*65/100;
        if(Has(t,3069)) amount=amount*SuoRules.MistPercent(p,t)/100;
        if(Has(t,3070)) amount-=SuoRules.BranchReduction(t,catalog);
        if(power && State.Claws.Protects(t==Mine)) amount-=50;
        if(power && Has(t,3276)) amount-=FixedDamageForecast.ClawReduction(p,t,catalog);
        if(power)amount=AfterTeamCover(t,amount);
        if(!power && Has(t,3653)) amount-=DragonflyRules.FixedReduction;
        if(!power && Has(t,3997)) amount-=70;
        if(!power && Has(t,3910)) amount-=PandoraFixedReduction(t);
        return Math.Max(1,amount);
    }

    private int PandoraFixedReduction(SpiritState t) =>
        Math.Min(120,60+Team(t==Mine).Where(x=>Math.Abs(x.Index-t.Index)==1).Sum(x=>x.Hp)/10);

    internal double StockValue(bool mine,SpiritState pet,int slot)
    {
        if(pet.SkillIds[slot]==0 || pet.KnownPpAt(slot) is not byte pp || pp==0) return 0;
        return Price(mine,pet,slot,pp);
    }

    private double Price(bool mine,SpiritState pet,int slot,byte pp)
    {
        double marginal=outlook?.Charge[mine?0:1,pet.Index,slot]??0;
        return (2.5+marginal)*pp+8*Math.Min(3,(int)pp)+24;
    }

    internal double Score()
    {
        double Side(bool mine)
        {
            double sum=ExpelProtection(mine);
            var lead=Lead(mine);
            foreach(var p in Team(mine))
            {
                ref var fx=ref Fx(p);
                if(p.Died)
                {
                    // A turn of earlier removal is worth about one last usable PP
                    // (2.5 + 8 + 24). Ignore pre-existing losses and free replacements.
                    if(fx.FaintedAt>0) sum-=35*Math.Min(3,turn-fx.FaintedAt);
                    continue;
                }
                // Value current HP once, regardless of who supplied it.
                int hp=p.Hp;
                int stages=0;
                foreach(int level in p.Stages) stages+=level;
                sum+=200+hp+.45*p.Shield+18*stages;
                int charges=0;
                int sustain=outlook?.Sustain[mine?0:1,p.Index]??0;
                bool canHeal=false;
                double restart=0;
                for(int i=0;i<4;i++)
                {
                    if(p.SkillIds[i]==0 || p.KnownPpAt(i) is not byte pp) continue;
                    charges+=pp;
                    if(pp>0 && (sustain&(1<<i))!=0) canHeal=true;
                    if(pp>0) sum+=Price(mine,p,i,pp);
                    if(outlook!=null && pp>0 && (fx.Supplied&(1<<i))!=0)
                        restart+=outlook.Restart[mine?0:1,p.Index,i]*(pp==1?.65:1);
                }
                bool recoverable=canHeal && charges>=4 && !HealingBlocked(p) && fx.Duel.Reverse==0;
                double Chip(int hp)=>recoverable && hp*2>p.MaxHp ? .35*Math.Min(p.MaxHp-hp,hp-p.MaxHp/2):0;
                sum+=Chip(hp);
                // No payout for overfill, a deleted slot or a fallen recipient.
                // A single ally can only spend one restored command per turn.
                // An earlier recovery leaves more turns in which the ally can
                // re-enter. Only value slots still available at the leaf.
                double window=1+.18*Math.Clamp(turn-fx.SuppliedAt,0,3);
                sum+=Math.Min(350,restart)*window*Math.Min(1,2d*hp/Math.Max(1,(int)p.MaxHp));
                if(p!=lead) continue;
                // Overlapping protection has one duration. Do not credit an
                // already covered turn again just because a second skill was used.
                int protectedTurns=0;
                foreach(var guard in p.Guards)
                    if(guard.Active && guard.Scope!="NonControl")
                        protectedTurns=Math.Max(protectedTurns,guard.Permanent?4:guard.Turns);
                sum+=20*Math.Min(4,protectedTurns);
                // Weakness pays only through resolved power hits, surviving
                // entry and subsequent setup. Its timer has no cash value.
                if(fx.BoundTurns>0) sum-=Ready(Lead(!mine),1761)?240:40;
                if(fx.Confused>0 || fx.Paralyzed) sum-=35;
                // Only value unspent turns. Overlapping stops deny the same action.
                int stopped=Math.Max(fx.ControlLeft,fx.Locked);
                sum-=100*stopped;
                // Pending power is a discounted estimate, never a second hit.
                // No future credit beyond remaining HP+shield or during a stop.
                var target=Lead(!mine);
                if(fx.Storm>0 && stopped==0 && !target.Died && Fx(target).ReverseIncoming==0)
                {
                    int raw=PowerRoll(p,target,catalog.Skill(3413)!,Math.Min(60,fx.Total/4));
                    int hit=Mitigate(target,p,raw,true);
                    if(Has(target,3907)) hit=Math.Min(hit,200);
                    if(Has(target,3817)) hit=hit*(100-VeilRules.Reduction(Math.Max(1,Fx(target).Duel.Uses)))/100;
                    sum+=Math.Min(target.Hp+target.Shield,hit*(fx.Storm==1?.5:.75));
                }
                if(Empty(p)==4) sum-=160;
            }
            return sum;
        }
        // Among forced wins prefer closing the game now over spending another
        // turn for the same result. Free replacements do not increment turn.
        if(BattleResultRules.Resolve(State,out int outcome,out _))
            return outcome==0?0:outcome>0?100000-Math.Max(0,turn-1):-100000;
        return Side(true)-Side(false)-Exposure(true)+Exposure(false)+openingDenial;
    }
    private static bool Ready(SpiritState p,ushort id) => Array.IndexOf(p.SkillIds,id) is >=0 and var i && p.KnownPpAt(i)>0;

    // 冰天雪地按命中次数结算。续段不花 PP，被控仍触发，换入冰系或前段击倒时保留次数。
    private bool SnowHit(SpiritState p,SpiritState t)
    {
        if(t.Died || p.Died || State.CombatType==2 || Element(t,6))return false;
        int amount=(int)(t.MaxHp*(16+9*DamageRoll(p))/100);
        Damage(t,amount,element:6);
        return true;
    }
    private void SnowFollow(SpiritState p,SpiritState t)
    {
        ref var f=ref Fx(p);
        if(f.SnowHitsLeft>0 && !p.Died && !t.Died)
        {
            ConsumeBlade(p,614);
            if(SnowHit(p,t))f.SnowHitsLeft--;
        }
    }
    private void EndAction(bool mine,SpiritState p,SpiritState t,CombatSkill m,bool first,bool miss)
    {
        ref var f=ref Fx(p);
        if(p.Died) return;
        if(miss && Has(p,2796) && m.DamageType is 1 or 2 && Fx(t).LastSkill is >0 and var last && catalog.Skill((uint)last) is {} recent)
        {
            int drain=(int)Math.Round(2+.14*recent.PpMax,MidpointRounding.AwayFromZero);
            Slot(t,last,-drain);Heal(p,50*drain);
        }
        if(Has(p,1567)) { Heal(p,150); Shield(p,150); }
        if(Has(p,3411))
        {
            f.Marks=Math.Min(20,f.Marks+1);
            Heal(p,Math.Min(150,f.Marks*30));
            if(f.Marks>=4) OtherPp(t,0,-1);
        }
        if(f.Storm>0 && m.Id!=3413 && !t.Died)
        {
            f.Storm--;
            ConsumeBlade(p,3413);
            if(f.Marks>=2) f.Marks=Math.Min(20,f.Marks+1);
            bool activeCrit=f.Critical;
            f.Critical=false;
            if(line.FollowRolls!=null)
                foreach(var roll in line.FollowRolls)
                    if(roll.Turn==turn && roll.Mine==mine && roll.Skill==3413)
                    {f.Critical=roll.Critical && !WuSuppressChanceCritical() && !Carries(p,3910) && Fx(t).Ladder.Visit.NoCrit==0;break;}
            Power(p,t,catalog.Skill(3413)!,Math.Min(60,f.PreviousLoss/4));
            f.Critical=activeCrit;
            if(first) foreach(var q in Team(mine).Where(q=>q!=p)) Heal(q,Math.Min(150,50*f.Marks));
            else Bench(!mine,Math.Clamp(f.Total/2,50,150));
        }
        if(f.Frenzy>0 && m.Id!=1448 && !t.Died)
        {
            ConsumeBlade(p,1448);
            Pulse(p,t,1448);
        }
        if(m.Id!=614)SnowFollow(p,t);
        if(f.RepeatLeft>0 && !LadderMove(f.RepeatId) && !JanStoneRepeat(f.RepeatId) && m.Id!=f.RepeatId && !t.Died)
        {
            f.RepeatLeft--;
            ConsumeBlade(p,f.RepeatId);
            switch(f.RepeatId)
            {
                case 1305 or 1330 or 1440 or 2830 or 2947 or 3984:
                    Pulse(p,t,f.RepeatId); break;
                case 2797: Requiem(mine,p,t);break;
                case 2326: Power(p,t,catalog.Skill(2326)!,rate:Field>0?2:1); if(Field==0) Damage(t,Stat(p,0)*3/10); break;
                case 2856: Damage(t,Math.Min(120,(t.MaxHp-t.Hp)/5)); break;
                case 3390: Power(p,t,catalog.Skill((uint)f.RepeatId)!); break;

                case 86: if(f.RepeatLeft==0) { Damage(t,t.Hp); Damage(p,p.Hp,self:true); } break;
            }
        }
    }

    internal static bool HasDedicatedRule(int id) => JanRule(id) || LadderMove(id) || Supported(id) || Shared(id) || Sequences.ContainsKey((uint)id) || id is
        101 or 241 or 363 or 432 or 437 or 499 or 550 or 591 or 1140 or 1207 or 1290 or 1343 or 1405 or 1406 or 1459 or 1460 or
        1330 or 1812 or 1813 or 1814 or 1843 or 2120 or 2121 or 2122 or 2123 or 2144 or 2145 or 2146 or 2249 or 2250 or 2251 or
        500 or 1177 or 1447 or 1547 or 1575 or 1588 or 1648 or 1679 or 1681 or 2155 or
        1674 or 2311 or 2314 or 2315 or 2317 or 2355 or 2356 or 2357 or 2373 or 2374 or 2828 or 2829 or 2830 or 2831 or 2909 or 2910 or 2911 or
        1448 or 1732 or 1733 or 1734 or
        444 or 478 or 1284 or 1313 or 1369 or 1400 or 1562 or 1735 or 2591 or 2796 or 2797 or 2798 or 2799 or 3744 or 3746 or 3747 or 3748
        or 86 or 456 or 614 or 1038 or 1132 or 1310 or 1442 or 1455 or 1457 or 1486
        or 1565 or 1566 or 1605 or 1606 or 1608 or 1764 or 1844 or 1991 or 1992 or 1993 or 1994 or 2022 or 2023 or 2024
        or 2026 or 2132 or 2321 or 2322 or 2323 or 2324 or 2325 or 2326 or 2380 or 2447 or 2448 or 2481 or 2482 or 2483 or 2484 or 2635 or 2636 or 2637
        or 2807 or 2855 or 2856 or 2857 or 2858 or 3022 or 3069 or 3070 or 3071 or 3072
        or 3276 or 3277 or 3278 or 3279 or 3390 or 3407 or 3408 or 3412 or 3413
        or 3463 or 3464 or 3465 or 3466
        or 3653 or 3654 or 3655 or 3669 or 3670 or 3671 or 3672
        or 3916 or 3917 or 3919 or 3991 or 3992 or 3998 or 3999 or 4000;
}
