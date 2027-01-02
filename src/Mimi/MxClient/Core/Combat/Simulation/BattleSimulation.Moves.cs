using System;
using System.Linq;
namespace MxClient.Core.Combat;


internal sealed partial class BattleSimulation
{
    private static bool Supported(int id) => id is 1952 or 1953 or 1954 or 1955 or 1429 or 1401 or 2592 or 2397 or 2398 or 3650 or 3651 or 3652 or 1768
        or 1761 or 1762 or 1763 or 1438 or 1795
        or 3309 or 3310 or 1948 or 3194 or >=3694 and <=3698
        or 3993 or 3994 or 3995 or 3996 or >=2710 and <=2713 or DispelBelch;

    private void Summon(int field,int turns)
    {
        if (!AdviceField.CanSummon(Field,field,catalog)) { log?.Add("召场失败"); return; }
        SetField(field,turns);
    }

    private void Guard(SpiritState p, uint id, int turns, bool negative)
    {
        p.GetOrCreateGuard(id).SetDuration(turns);
        p.FieldStatusKnown = true;
        p.ImmuneStatus = id==3069 ? SuoRules.Controls : (ushort)32768;
        if(id==3069) return;
        p.ImmuneDebuff = negative || Fx(p).Ladder.Visit.NoDrop>0 || Carries(p,3910) && Fx(p).Ladder.Energy>0;
        Fx(p).BoundTurns = 0;
        Fx(p).Confused = 0;
        Fx(p).Paralyzed = false;
        p.Buffs.Clear();
    }

    private bool HealingBlocked(SpiritState pet) => State.Claws.BlocksHealing || Fx(pet).BlockHealing || Fx(pet).Ladder.Visit.ChainBlock>0;

    // Return the heal shown by the battle, including overflow at full HP.
    private int Heal(SpiritState p, int amount,bool convertedDamage=false,bool beforeFaint=false,bool applyField=true)
    {
        if(BenchHpLocked(p))return 0;
        if ((p.Died && !beforeFaint) || amount<=0 || HealingBlocked(p)) return 0;
        if(!YakGuarded(p))amount=Math.Max(1,amount-JanNormalHealingReduction(p));
        double rate=HealingMultiplier(p,ref amount,applyField);
        amount=(int)(amount*rate+1e-8);
        if(Fx(p).RevealReverse>0)
        {
            Damage(p,amount,self:true);
            log?.Add("揭幕倒疗");
            return 0;
        }
        if(ladder && Talent(p,27) && !Fx(p).Reverse && Fx(p).Duel.Reverse<=0)
            MirrorGain(p,p.Hp+amount-p.MaxHp);
        if(ladder && Talent(p,92) && p.Hp*2<=p.MaxHp && p.Hp+amount>p.MaxHp/2)
        {Shield(p,p.Hp+amount-p.MaxHp/2,ShieldMode.Stack,200);amount=p.MaxHp/2-p.Hp;}
        if(ladder && QiUser(p) && p.Hp+amount>p.MaxHp)
            Shield(p,p.Hp+amount-p.MaxHp,ShieldMode.Stack,p.MaxHp*7*Fx(p).Ladder.Qi/100);
        return ApplyHealing(p,amount,convertedDamage);
    }

    private double HealingMultiplier(SpiritState p,ref int amount,bool applyField)
    {
        bool resistCut=YakGuarded(p);
        double turnRate=resistCut?Math.Max(1,Fx(p).TurnRate):Fx(p).TurnRate;
        double rate=turnRate*(Fx(p).HalfHeal && !resistCut?.5:1)*(Has(p,3070)?1.1:1);
        if(!resistCut)
        {
            if(Fx(p).WhiteFlame>0)rate*=.8;
            if(Fx(p).DarkHealTurns>0)rate*=.65;
            if(Fx(p).Lucifer.HealCut>0)rate*=.6;
            if(Fx(p).NightKing.HealCut>0)rate*=(100-Fx(p).NightKing.HealCutPercent)/100.0;
            if(EagleHealingCut(p))rate*=.75;
        }
        if(p.SkillIds.Contains((ushort)3817))
            rate*=1+.05*System.Numerics.BitOperations.PopCount((uint)VeilRules.Marks(p));
        if(ladder)LadderHeal(p,ref amount,ref rate,resistCut);
        rate*=WuHealing(p);
        if(p.CrystalExcited==true && Talent(p,105) && (p==Mine || p==Rival))rate*=1.1;
        if(!resistCut)rate*=JanMachineHealing(p)*JanStoneHealingRate(p);
        if(!resistCut && applyField && Field==8 && !Element(p,8))rate*=.5;
        if(applyField && Field==24 && (p==Mine || p==Rival))
        {
            // 18:18 R23 潘多拉 (330-50)×1.15×1.25=402；R28 鸣鹤 180×1.2=216。
            // R38、41、45 三次幻彩均回复435/671。乐园不清空已有的增疗。
            if(Element(p,11))rate*=1.25;
        }
        if(Carries(p,3907)) rate *= 1 + .02 * Fx(p).Duel.Sat;
        return rate * SalemHealingRate(p,resistCut || applyField && Field==24 && Element(p,11));
    }

    private int ApplyHealing(SpiritState p,int amount,bool convertedDamage)
    {
        int hp=p.Hp;
        if (!convertedDamage && (Fx(p).Reverse || Fx(p).Duel.Reverse>0)) { Damage(p,amount,self:true); log?.Add("倒疗"); return 0; }
        else p.Hp=(ushort)Math.Min(SalemHealLimit(p),p.Hp+amount);
        if(ladder && p.Hp>hp && (p==Mine || p==Rival))WheelEchoHeal(p,p.Hp-hp);
        if(ladder && p.Hp>hp && (p==Mine || p==Rival) && Fx(p).Ladder.Visit.FollowHeal==0)
        {
            var other=p==Mine?Rival:Mine;
            if(Fx(other).Ladder.Visit.ShareHeal>0)
                foreach(var q in Team(other==Mine))if(q!=other)Heal(q,Math.Min(100,p.Hp-hp));
            if(Fx(other).Ladder.Visit.FollowHeal>0)Heal(other,Math.Min(100,p.Hp-hp));
        }
        return amount;
    }

    private int Damage(SpiritState target, int amount, bool power = false, int element = 0,bool self=false,bool rated=false,bool nonlethal=false,int relation=0,bool fieldTick=false,bool shieldParry=false,int powerSkill=0)
    {
        if(BenchHpLocked(target))return 0;
        if (target.Died || amount <= 0 || WuDamageBlocked(target) || Fx(target).Ladder.Visit.YoulingSaved) return 0;
        var source=target==Mine?Rival:Mine;
        if(!self) amount=SalemMelodyDamage(source,target,amount,power);
        if(ladder && !self && Fx(target).Ladder.Dance==false && Team(target==Mine).Find(q=>q!=target && !q.Died && Fx(q).Ladder.Dance) is {} dancer)
        {
            int redirect=Math.Min(amount,dancer.Hp+dancer.Shield),shield=Math.Min(redirect,dancer.Shield);
            dancer.Shield-=shield;dancer.Hp-=(ushort)(redirect-shield);amount-=redirect;
            if(amount==0)return 0;
        }
        if(power && !self && Fx(target).Ladder.Visit.Screen)
        {
            ref var v=ref Fx(target).Ladder.Visit;
            if(v.ScreenNow)
            {
                Fx(target).Ladder.Visit.ScreenPower=catalog.Skill((uint)Fx(source).LastSkill)?.PowerValue??0;
                Fx(target).Ladder.Visit.ScreenRelation=BattleMatchup.Relation(21,catalog.Spirit(source.Id),Field,false);
            }
            v.Screen=false;return 0;
        }
        if(power && Fx(target).PowerBlock) return 0;
        if(!self && !power && Fx(source).Ladder is {Revived:true,Visit:{MoonCast:true,Follow:false}})amount+=30;
        if(!self && !rated) amount=Math.Max(1,(int)(amount*Fx(source).TurnRate+1e-8));
        if(!self && !power && Fx(source).LastSkill!=1768 && Fx(target).Electron>0 && catalog.Spirit(source.Id)?.Features.Any(e=>e is 4 or 17)==true)
            amount=amount*5/4;
        // The permanent 1406 status resistance is distinct from its six-turn active guard.
        if(!self && power && Carries(target,1406) && target.Guards.Any(g=>g.SkillId==1406 && g.Turns>0))
            amount=Math.Max(1,amount/3);
        // 瑶阶先扣每段80，再结算游灵的输出削减。R39 幽影沉吟 (150-80)×60%=42。
        bool afterSalem=!self && ladder && SalemGuarded(target);
        if(!self && !power && ladder)
        {
            ref var caster=ref Fx(source).Ladder.Visit;
            if(caster.Mode==1 && !afterSalem)amount=Math.Max(1,amount*(80-10*source.SkillIds.Count(x=>Attack(x)))/100);
            if(caster.Mode==2 && caster.ChangeCast && !caster.Follow)
                amount=amount*(115+5*source.SkillIds.Count(x=>x!=0 && !Attack(x)))/100;
        }
        if(!self && !power && Fx(source).Ladder.Pierced)
            amount=Math.Max(1,amount-(QiUser(target)?40:20));
        if(!self) amount=Mitigate(target,source,amount,power);
        else if(Has(target,DianaMoonEclipseMechanics.Jade))amount=Math.Max(1,amount*7/10);
        if(!self && !fieldTick) amount=WuMitigate(target,source,amount,power);
        if(amount>0 && Has(target,2710))amount=Math.Max(1,amount*(75-2*BloodInheritance(target))/100);
        if(amount>0 && (!self || fieldTick)) amount=SalemDamage(target,amount,power);
        if(amount>0 && afterSalem && Fx(source).Ladder.Visit.Mode==(power?2:1))
        {
            int count=source.SkillIds.Count(x=>x!=0 && Attack(x)!=power);
            amount=Math.Max(1,amount*(80-10*count)/100);
        }
        if(amount>0 && (!self || fieldTick)) amount=HickoryDamage(target,amount,power,relation);
        if(amount<=0)return 0;
        if(!self)
        {
            amount=JanNormalMitigate(target,source,amount,power,relation,element);
            amount=JanStoneMitigate(target,source,amount,power,element);
            if(amount<=0)return 0;
            amount=JanMachineDamage(target,source,amount,power);
            amount=ArsenalDamage(source,amount,power);
            if(amount<=0)return 0;
        }
        if(!power && Talent(target,52))amount=Math.Max(1,amount/2);
        if(target.Id==3400 && Has(target,3890) && amount>0)
        {
            int reduction=60+(Fx(target).Oath.Berserk?20:0)+Math.Max(0,Stat(target,4)-Stat(source,4));
            amount=Math.Max(1,amount-Math.Min(100,reduction));
        }
        if(power && !self && (Fx(target).Lucifer.Sly || Fx(target).Lucifer.Star))
            amount=SlyDamage(target,amount,relation);
        if(!power && !self && Fx(target).Lucifer.Fallen && Has(target,3669))
            amount=Math.Max(1,amount-Math.Max(40,20+20*Fx(target).Lucifer.Marks));
        if (!self && (Fx(target).ReverseIncoming > 0 || Fx(target).Reflect))
        {
            // 堕落治疗先手将后手伤害转为回复。独妙的倒疗不再把这段转回伤害。
            bool fallen=Fx(target).FallenTreatment && State.CombatType!=2;
            if (fallen || !Fx(target).Reflect) Heal(target,amount,convertedDamage:fallen);
            int reflected=fallen?0:Fx(target).Reflect?amount:Fx(target).ReverseIncoming==2?amount*3/10:0;
            // 娑罗 returns a separate fixed hit per converted segment. The
            // non-recursive damage path below skips ordinary fixed mitigation.
            if(reflected>0 && !Fx(target).Reflect && Fx(target).ReverseIncoming==2 && Has(source,3653))
                reflected=Math.Max(1,reflected-DragonflyRules.FixedReduction);
            if(reflected>0) Damage(source,reflected,self:true);
            log?.Add($"转疗或反弹 {amount}");
            return amount;
        }
        if (!power && FixedDamageForecast.Protected(target,2397)) amount = amount * 4 / 10;
        if (!power && Has(target,2647)) amount-=40;
        if (FixedDamageForecast.Protected(target,3993))
            amount = (element is 14 or 16) == (amount*2 >= target.MaxHp) ? amount*4/10 : amount-40;
        amount = Math.Max(1,amount);
        if (FixedDamageForecast.Protected(target,3817))
            amount=amount*(100-VeilRules.Reduction(Math.Max(1,Fx(target).Duel.Uses)))/100;
        bool eagle=Has(target,3463);
        if(eagle && HarpyEagleRules.Positive(target)>0) amount=Math.Max(1,amount*7/10);
        if(ladder)
        {
            amount=LadderDamage(source,target,amount,power,element,relation,self,fieldTick,shieldParry);
            if(amount==0 || target.Died)return 0;
            if(Has(target,3240) && !Fx(target).Ladder.Visit.Rescued && amount>=target.Hp+target.Shield)
            {nonlethal=true;Fx(target).Ladder.Visit.Rescued=true;}
            if(self && Carries(target,3665) && target.Buffs.Any(x=>!BuffNames.IsControl(x.Id)))nonlethal=true;
        }
        if(power && element==9 && target.CrystalExcited==true && Talent(target,105))
            amount=BattleDamageCalculator.CapAfterShield(amount,target.Shield,120);
        if(power && !self)amount=YakPowerCap(target,amount);
        if(Has(target,1849) || Has(target,1524))amount=BattleDamageCalculator.CapAfterShield(amount,target.Shield,100);
        if(powerSkill==1978 && power && !self)Fx(source).Ladder.Visit.VerdictPower=amount;
        if(BattleMatchup.PerHitCap(target) is int limit)
        {
            int capped=BattleDamageCalculator.CapAfterShield(amount,target.Shield,limit);
            if(capped<amount && Has(target,3907))Fx(target).Duel.Sat=Math.Min(10,Fx(target).Duel.Sat+1);
            amount=capped;
        }
        int recovery=0;
        if(power && !self && Fx(target).JanMachine is {InvasionTurns:>0} invasion && invasion.InvasionMove==powerSkill)
        {
            recovery=amount*4/10;
            amount-=recovery;
        }
        int incoming=amount;
        // 丹青按减伤后的克制伤害、扣血前回复。12:27 的两段分别为 256→38、444→66。
        if(!self && power && Has(target,3744) && BattleMatchup.Relation(element,catalog.Spirit(target.Id),Field,false)>0)
        {
            foreach(var ally in Team(target==Mine)) Heal(ally,Math.Min(100,incoming*15/100));
            if(target.Died) return 0;
        }
        int absorbed = Math.Min(amount,target.Shield);
        if(ladder && Talent(target,44))
        {
            int soul=Fx(target).Ladder.Visit.DragonSoul;
            amount=Math.Max(absorbed,amount-40-15*soul);
            if(amount==0)return 0;
        }
        if(power && !self && amount>0 && Fx(target).TigerArmor>0) Fx(target).ArmorHit=true;
        target.Shield -= absorbed;
        if(!self && power && target.Id==3443 && amount>0 && Fx(source).Critical) Fx(target).ChaiKe.TookCritical=true;
        if(!self && absorbed>0 && target.Shield==0 && Has(target,2447)) Slot(source,Fx(source).LastSkill,-2);
        if(!self && power && Fx(target).HuntDodge) OtherPp(source,0,-1);
        if(ladder && Talent(target,92) && target.Hp*2<=target.MaxHp)
            amount=Math.Min(amount,absorbed+Math.Max(60,target.MaxHp/10));
        if(!nonlethal && amount-absorbed>=target.Hp && WuSave(target,source))nonlethal=true;
        bool rescue=ladder && !nonlethal && Talent(target,104) && !Fx(target).Ladder.Revived &&
            amount-absorbed>=target.Hp;
        int lost = Math.Min(nonlethal || rescue?target.Hp-1:target.Hp,amount-absorbed);
        if(line.RecordedAccuracy && log!=null && !self && amount-absorbed>lost)
            log.Add($"{(power?"威力":"固伤")}截断前{amount-absorbed}");
        target.Hp -= (ushort)lost;
        if(recovery>0 && !target.Died)Heal(target,recovery);
        if(measuring!=null && !self && !fieldTick)
        {
            var received=ReadingFor(target);
            if(power)received.PowerHit+=lost+absorbed;
            else received.OtherHit+=lost+absorbed;
        }
        if(power && !self && lost+absorbed>0)WakeOnPower(target,source);
        if(target.Died){target.MedeaMarks=0;Fx(target).Mark=false;}
        if(target.Died)HickoryFaint(target);
        WuReceived(target,source,powerSkill,relation,lost+absorbed,self);
        if(target.Id==3299 && lost+absorbed>0)HunterReceived(target,lost,absorbed);
        if(ladder && lost>0)WheelRecordDamage(target,lost);
        if(rescue)
        {
            Fx(target).Ladder.Revived=true;
            // 215006 R27: the remaining segments of 叠嶂扶影 cannot spend the rescue heal.
            // A separate follow-up or another action is a new damage source.
            Fx(target).Ladder.Visit.YoulingSaved=true;
            // 224629 R33 萌少带三层滋养，保留1后仍只回复339/678。
            // 13:06 R30 乐园回复421/674，R41 宣叙降疗回复244/652。滋养不参与。
            double rescueRate=Field==24 && Element(target,11)?1.25:SalemHealingRate(target);
            int rescueHeal=target.MaxHp/2;
            if(Fx(target).Ladder.Visit.Weaken)rescueHeal=Math.Max(1,rescueHeal-50);
            if(!HealingBlocked(target))ApplyHealing(target,(int)(rescueHeal*rescueRate),convertedDamage:false);
        }
        if(ladder)LadderReceived(source,target,lost,absorbed,power,self,powerSkill,incoming,element);
        if(eagle && lost>0 && target.Hp is >0 and <=200 && target.StageLockTurns==0 &&
            HarpyEagleRules.ShieldStage(target.Stages) is >=0 and var reset)
        {
            target.Stages[reset]=0;
            target.Shield+=Math.Clamp((target.MaxHp-target.Hp)*3/10,0,Math.Max(0,300-target.Shield));
        }
        Fx(target).Hurt |= lost > 0;
        // 18:18 R38 游灵挡下致命一击后，掠魂未回自身 PP，按对方损血加威。
        Fx(target).EnemyHit |= !self && lost>0 && !rescue;
        if(lost+absorbed>0 && target.Id==NightKing)Fx(target).NightKing.Hurt=true;
        if(!self && lost+absorbed>0 && Fx(target).NightKing.ReplyHeal)
        {
            Fx(target).NightKing.ReplyHeal=false;
            Heal(target,(target.MaxHp-target.Hp)/4);
        }
        ref var fx=ref Fx(target);
        if(!self && lost>0 && Has(target,2590)) fx.SongHits++;
        fx.Total+=lost;
        fx.LastHit=lost;
        fx.Peak=Math.Max(fx.Peak,lost);
        if(!self && power && amount>0)
        {
            fx.LastPower=amount;
            if(Has(target,2250) && catalog.Skill((uint)Fx(source).LastSkill)?.DamageType==1 &&
                target.Guards.Any(g=>g.SkillId==2250 && g.Turns<=3))OtherPp(source,0,-1);
            LeaguePowerReaction(source,target,element,amount);
        }
        if(target.Died && Has(target,2829))
        {
            int refund=Math.Min(350,70*fx.Flight);
            foreach(var ally in Team(target==Mine))
                if(ally!=target && !ally.Died && WingOrLight(ally))Heal(ally,refund);
        }
        if(target.Died && Has(target,3744))
        {
            int colors=Colors(target!=Mine);
            if(colors>0)
                foreach(var q in Team(target==Mine))
                    if(!q.Died && Fx(q).Sketch) Supply(q,0,colors);
        }
        if(!self && target.Died && Fx(source).Sketch)
            foreach(var q in Team(source==Mine))
                if(!q.Died && BloodRules.HasAwakenedTalent(q,114)) AddEnergy(q);
        if(target.Died && fx.RepeatId==2797 && fx.RepeatLeft>0)
        {
            SetField(21,2);
            var corpse=Team(source==Mine).Where(q=>q!=source && q.Died && q.Pps.Any(x=>x!=0))
                .OrderByDescending(q=>q.Pps.Sum(x=>(int)x)).ThenBy(q=>q.Index).FirstOrDefault();
            OtherPp(source,0,corpse==null?-3:-2);
            if(corpse!=null) OtherPp(corpse,0,-255);
        }
        if(!self && target.Died && Has(target,3411) && !source.Died)
        {
            Damage(source,Math.Min(300,fx.Peak));
            // The current cast's blood moon tick resolves before this KO is final.
            if(source.Died && Field==13)Fx(source).FellToIceCounter=true;
        }
        if(!self && Has(target,2635) && lost>0 && fx.Total==lost) fx.Marks++;
        DianaReceived(source,target,lost+absorbed,power,self);
        JadeReceived(source,target,lost,power,self);
        log?.Add($"扣{lost}"+(absorbed>0?$"盾-{absorbed}":""));
        return amount;
    }

    private bool BenchHpLocked(SpiritState pet) => pet!=Mine && pet!=Rival &&
        Has(Lead(pet.SimulationSlot<State.MySpirits.Count),2602);

    private void Bench(bool mine,int amount,bool retaliate=true)
    {
        if(Has(Lead(mine),2602))return;
        int loss = 0;
        // 反转波及先于场下不致死下限。只剩1精力的存活队友也能收到回复。
        foreach (var member in Team(mine).Where(p => p != Lead(mine) && !p.Died))
        {
            if(ladder){loss+=SplashOne(member,amount,Lead(mine));continue;}
            int delta = Math.Min(member.Hp-1,amount);
            member.Hp -= (ushort)delta;
            loss += delta;
        }
        if (loss > 0) log?.Add($"后排合计-{loss}");
        if(loss>0 && OathBearer(Lead(mine)))Fx(Lead(mine)).Oath.Berserk=true;
        if(loss>0 && Lead(mine).Id==3443) Fx(Lead(mine)).ChaiKe.TookSplash=true;
        if(loss>0 && retaliate && Fx(Lead(mine)).TigerClaw>0)
        {
            var enemy=Lead(!mine);
            int low=0,high=0;
            foreach(var q in Team(!mine))if(q!=enemy)
            {
                if(q.Hp*2<q.MaxHp)low++;
                if(q.Hp*2>q.MaxHp)high++;
            }
            Slot(enemy,Fx(enemy).LastActive,-Math.Min(3,1+low));
            Bench(!mine,50+10*high,false);
        }
    }

    private int Stat(SpiritState p,int index)
    {
        ref var f=ref Fx(p);
        return f.Panel[index]+(f.BorrowedSlot>0 && index<4?effects[f.BorrowedSlot-1].Panel[index]*35/100:0);
    }

    private int PowerElement(SpiritState p,SpiritState target,CombatSkill move)
    {
        if(ladder && Talent(p,34) && (Fx(p).Ladder.Revived || Mind(p)==0))return 19;
        if(Fx(p).FrozenCast || ladder && Fx(p).Ladder.Visit.Follow && Fx(target).Ladder.Visit.IceTier>=12)return 6;
        return move.Property;
    }

    private int PowerRoll(SpiritState p, SpiritState target, CombatSkill move, int bonus = 0, int? stage=null,double rate=1)
    {
        if(p.Died || target.Died || move.PowerValue<=0 && move.Id!=499) return 0;
        if(ladder)DragonPowerCast(p);
        int stat = move.DamageType == 1 || Fx(target).PhysicalCover ? 0 : 2;
        if(Has(target,2646)) stat=MedeaPhysicalDefense(target)?0:2;
        if(move.Id==2683 && Stat(p,2)>Stat(p,0))stat=2;
        stat=JanNormalPowerStat(p,stat);
        JanMachinePower(p,move,ref bonus,ref rate);
        if(p.Id==NightKing)bonus+=NightPowerBonus(p,target);
        rate*=JanStonePowerRate(p,target);
        if(rate==0)return 0;
        var defender = catalog.Spirit(target.Id);
        int property=PowerElement(p,target,move);
        int relation=PowerRelation(p,target,move,property,Field);
        rate*=SalemPowerRate(p,target,relation);
        if(VeilRules.MechanicalPower(move) && Has(p,3817) && Fx(p).LastSkill==move.Id &&
            !Fx(p).Duel.Repeat && !Fx(p).Ladder.Visit.Follow)bonus+=VeilRules.MechanicalBonus;
        double factor = BattleMatchup.DamageMultiplier(relation) *
            AdviceField.PowerReduction(Field,defender,move.DamageType,relation);
        factor*=FarewellMultiplier(p,target);
        if (Fx(p).PierceTurns>0 && Fx(p).Pierced==move.Id) factor=Math.Min(1,factor);
        factor*=BattleMatchup.WeatherMultiplier(Field,property);
        if (Fx(target).Electron > 0 && catalog.Spirit(p.Id)!.Features.Any(f => f is 4 or 17)) factor *= 1.25;
        if(Fx(p).Sketch && Fx(target).Painted) factor*=1.2;
        if (p.CrystalExcited == true && Talent(p,105) && move.Property is 4 or 17) bonus += 50;
        // 01-02 09:35 R15、10:06 R8 的融毁光和 R19 电浆雨均在电荷前起招。
        // 暂按本轮新开的电荷不追溯削减已有械龙连段，主动首段照常减威。
        bool priorChain=MachineMove((int)move.Id) && Fx(p).Ladder.Visit.Follow && Fx(target).LastActive==3650 &&
            Fx(target).LastActiveRound==State.Round+1;
        if(target.Id==3300 && Has(target,3650) && !priorChain)
            bonus-=BattleMatchup.ChargeReduction(CrystalReserve(target));
        if ((p.TalentId,property) is (74,8) or (75,16) or (90,10) or (5,2) && p.TalentLevel>0) factor*=1.25;
        if(Has(p,1814))factor*=1.25;
        if (relation>0 && Has(target,3653)) bonus-=40;
        if (relation>0 && !AttrChart.IsGod(property) && Has(target,2022)) factor*=.7;
        if(Fx(p).HeavyPunch>0)factor*=1.3;
        if(Fx(target).HeavyPunch>0)factor*=.7;
        int atk=Stat(p,stat),def=Stat(target,stat+1)+(Fx(target).SeaDefense?50:0);
        int offense=stage??p.Stages[stat],guard=target.Stages[stat+1];
        WuPower(p,target,move,ref bonus,ref offense,ref rate);
        def=JanStoneDefense(p,stat,def);
        JanNormalPower(p,target,move,ref atk,ref def,ref guard,ref bonus,ref rate);
        rate*=JadePowerRate(p);
        if(stat==2 && Fx(p).TrickPierce && guard>=0)guard=-1;
        if(ladder)LadderPower(p,target,move,relation,stat,ref atk,ref def,ref offense,ref guard,ref bonus,ref rate);
        YakPower(p,target,property,ref def,ref rate);
        if(target.Id==3400)
        {
            ref var oath=ref Fx(target).Oath;
            if(oath.DefenseThrough>=JanNormalRound)def+=Stat(target,4)*15/100;
            if(oath.Berserk && oath.Fallen>=2)offense=Math.Min(0,offense);
        }
        if(p.Id==3400 && Fx(p).Oath.Berserk && Fx(p).LastActive==move.Id &&
            Fx(p).LastActiveRound==JanNormalRound)rate*=1.2;
        if(HickoryGuarded(p) && HickoryPp(p)==2)rate*=1.2;
        int power = Math.Max(1,move.PowerValue + bonus + p.PowerBonus + (p.DanceGift==2?20:0));
        if (p.Id == Salem && SalemBlood(p) && !SalemFollowPower(p,move))
            power += (int)(move.PowerValue * (BloodRules.SalemSongMultiplier(p.Chorus) - 1));
        if(SalemGuarded(target) && SalemFollowPower(p,move)) power=Math.Max(10,power-50);
        if(measuring!=null && ReadingFor(p).Move==move.Id)ReadingFor(p).Power=power;
        if(ladder && (HarvestFixed(p) || HarvestFixed(target)))
        {
            // Keep actual power but bypass virtual stats, element overrides and critical rolls.
            int real=move.DamageType==1?0:2;
            int rel=BattleMatchup.Relation(move.Property,defender,0,false);
            var converted=BattleDamageCalculator.Power(p.Level,power,Stat(p,real),Stat(target,real+1),
                p.Stages[real],target.Stages[real+1],BattleMatchup.DamageMultiplier(rel)) ?? throw new InvalidOperationException("缺少采撷面板");
            return BattleDamageCalculator.ResolvePower(converted,DamageRoll(p),false,100);
        }
        if(line.AuditPowerScale is {} scale)rate*=p==Mine?scale.Mine:scale.Rival;
        var range = BattleDamageCalculator.Power(p.Level,power,atk,def,
            offense,guard,factor*rate) ?? throw new InvalidOperationException("缺少威力面板");
        int hit=BattleDamageCalculator.ResolvePower(range,DamageRoll(p),Fx(p).Critical,Fx(p).WeakDamagePercent,
            Fx(p).JanNormal.CriticalBoost?2.5:2);
        if(line.RecordedAccuracy && log!=null)
            log.Add($"{move.Name} 威力{power} 攻{atk}({offense}) 防{def}({guard}) 倍率{factor*rate:F3} 暴击{Fx(p).Critical} 减免前{hit}");
        if(move.Id==3655 && log!=null)
            log.Add($"星瀚威力{power} 魔攻{atk}({offense}) 魔防{def}({guard}) 暴击{Fx(p).Critical} 威力保留{Fx(p).WeakDamagePercent}% 减免前{hit}");
        if (FixedDamageForecast.Protected(target,1952) && LunaRules.ProtectedFrom(catalog.Spirit(p.Id))) hit=hit*3/10;
        if (Fx(target).Duel.Cover) hit=hit*65/100;
        return hit;
    }

    private int Power(SpiritState p, SpiritState target, CombatSkill move, int bonus = 0, int? stage=null,double rate=1)
    {
        return ApplyPower(p,target,move,PowerRoll(p,target,move,bonus,stage,rate));
    }

    private int ApplyPower(SpiritState p,SpiritState target,CombatSkill move,int raw)
    {
        if(raw==0) return 0;
        if(p.DanceGift==2) p.DanceGift=0;
        if(ladder && (HarvestFixed(p) || HarvestFixed(target)))
            return Damage(target,raw,element:move.Property);
        if(ladder && Fx(p).Ladder.TurnMark>=8){Damage(p,raw,true,move.Property,self:true);return 0;}
        // Restrict correction to a comparable opening power hit. Never
        // rescale fixed damage or reinterpret a very different mechanic.
        if(measuredHit!=0 && (measuredHit>0)==(p==Mine))
        {
            int observed=Math.Abs(measuredHit);
            measuredHit=0;
            if(Math.Abs(observed-raw)<=raw*.30) raw=(raw+observed)/2;
        }
        int property=PowerElement(p,target,move);
        int relation=PowerRelation(p,target,move,property,Field);
        if(ladder)DragonPowerExtra(p,target,move,raw);
        int hpBefore=target.Hp;
        int hit=Damage(target,raw,true,property,nonlethal:move.Id==468,relation:relation,powerSkill:(int)move.Id);
        NightAfterPower(p,target,hit);
        TrackDragonflyPowerDamage(p,target,hit);
        if(Fx(p).ChaiKe.Expression==ChaiKeExpression.Smile) Fx(p).ChaiKe.PowerDamage+=hit;
        if(ladder)LadderPowerEnd(p,target,relation,hit,target.Hp<hpBefore,move,raw);
        if(ladder && !Fx(p).Ladder.Visit.Follow)WheelPowerHit(p,target,move,relation,hit);
        line.ObservePower?.Invoke(p==Mine,move.Id,hit);
        SalemAfterPower(p,target,move,relation,hit);
        if(hit>0 && (Fx(p).Lucifer.Star || Fx(p).Lucifer.Sly))AfterSlyPower(p,relation);
        if(hit>0 && p.Id==2349 && Has(p,1679))Damage(target,100);
        if (!target.Died && FixedDamageForecast.Protected(target,2397))
        {
            int slot = Array.IndexOf(target.SkillIds,(ushort)2397);
            if (slot < 0 || target.KnownPpAt(slot) is not byte pp) throw new InvalidOperationException("铠甲 PP 未知");
            int reflected = VioletRules.Counter(target.MaxHp-target.Hp,catalog.Skill(2397)!.PpMax-pp);
            log?.Add("铠甲反伤");
            Damage(p,reflected);
        }
        return hit;
    }

    private void Resolve(bool mine, SpiritState p, SpiritState target, CombatSkill move, int enemy, bool first, bool miss)
    {
        ref var self=ref Fx(p);
        ref var other=ref Fx(target);
        if(Talent(p,21) && !self.Ladder.Visit.Follow)
        {
            int stages=Items(p);
            Array.Clear(p.Stages);
            if(stages>0)OtherPp(target,0,-stages);
        }
        if(JanRule((int)move.Id)){JanMove(p,target,move,enemy,first,miss);return;}
        bool soul = self.FullSoul && move.DamageType is 1 or 2;
        if (soul) self.FullSoul = false;
        switch (move.Id)
        {
            case DispelBelch:
                DispelMove(p,target,move,miss);
                break;
            case 2710 or 2711 or 2712 or 2713:
                NightMove(mine,p,target,move,enemy,first,miss);
                break;
            case 1401:
                int tier = p.Hp*4 <= p.MaxHp ? 2 : p.Hp*2 < p.MaxHp ? 1 : 0;
                if (!miss) Power(p,target,move,50*tier);
                OtherPp(target,0,-1-tier);
                if (tier > 0) foreach (var ally in Team(mine)) Heal(ally,p.MaxHp*tier/5);
                break;
            case 2592:
                if (!miss)
                {
                    int gap = Math.Abs(Stat(target,1)-Stat(target,3));
                    Power(p,target,move,Math.Min(200,105+gap/5)-move.PowerValue);
                    if (Field != 18) Damage(target,Math.Max(0,(target.Hp*35-gap*70)/100),element:move.Property);
                }
                if (other.LastSkill > 0 && Array.IndexOf(target.SkillIds,(ushort)other.LastSkill) is >= 0 and var last)
                    Change(target,last,-2);
                self.Ink = true;
                break;
            case 2397:
                Summon(VioletRules.Mist,5);
                Guard(p,2397,5,true);
                Heal(p,p.MaxHp/2);
                break;
            case 2398:
                if (!miss)
                {
                    int amount = VioletRules.ColdSong(p.MaxHp,Stat(p,2));
                    Damage(target,amount,element:move.Property);
                    Bench(!mine,amount);
                    self.Dodge = self.ColdSongDodge = true;
                }
                if (Field == VioletRules.Mist) { other.Extra = 3; target.ExtraPp = true; }
                else { other.Mark = true; other.Reverse = true; }
                break;
            case 1795:
                // 12:27 R27 对手先开钢铁守护，后手未受伤仍回 640×30%×1.1 = 211。
                bool counter=!first && self.EnemyHit;
                if(!self.EnemyHit)Heal(p,p.MaxHp*3/10);
                if(first && p.StageLockTurns==0)
                {
                    Up(p,0);
                    Up(p,5);
                }
                else if(counter)
                {
                    int percent=p.Hp*5<=p.MaxHp?50:p.Hp*2<=p.MaxHp?30:p.Hp*5<=4*p.MaxHp?15:0;
                    if(percent>0)Heal(p,p.MaxHp*percent/100);
                }
                if(!miss)
                {
                    Power(p,target,move);
                    if(counter && !target.Died && target.Hp*5<=4*target.MaxHp)
                        Damage(target,target.Hp*5<=target.MaxHp?40:target.Hp*2<=target.MaxHp?80:120,element:move.Property);
                }
                break;
            case 3650:
                bool charged = p.CrystalExcited == true;
                Cleanse(p);
                Heal(p,p.MaxHp/2);
                Summon(charged ? 4 : 18,6);
                Guard(p,3650,6,charged);
                break;
            case 3651:
                if (Field != 18)
                {
                    if (BloodRules.IsEnvironment(Field,catalog) && Field != 21)
                    {
                        if (State.WeatherLeft <= 3) SalemFieldChanged(Field,0);
                        State.WeatherEndRound = State.Round + (uint)Math.Max(0,State.WeatherLeft-3);
                    }
                    else if(Field is not (0 or 21 or 100))Summon(18,Math.Min(5,State.WeatherLeft+2));
                }
                p.Stages[0] = Math.Max(1,p.Stages[0]);
                if (Field == 18) Shield(p,30*Math.Min(State.WeatherLeft,5),ShieldMode.Stack,400);
                if (!miss)
                {
                    if (p.CrystalExcited == true && other.Electron == 0)
                    {
                        other.Electron = 3;
                        other.ElectronStart=State.Round+1;
                        target.ExtraPp = true;
                        // 每次成功赋予电子都强化。已有电子时不刷新期限，也不重复强化。
                        p.Stages[1] = Math.Min(6,p.Stages[1]+1);
                        p.Stages[3] = Math.Min(6,p.Stages[3]+1);
                    }
                    Power(p,target,move);
                }
                self.MatrixLeft=p.CrystalExcited!=true && !miss?2:0;
                break;
            case 1948:
                if (miss) break;
                new MoveEffects(this,p,target,move,false).Control(1);
                Up(p,1);
                Up(p,3);
                Clear(target);
                Power(p,target,move);
                break;
            case 1768:
                if (miss) break;
                // 通用技能说明及其余携带者均以自身强化为准，皇后单条论坛记录写作对手。
                int stages = p.Stages.Sum(x => Math.Max(x,0));
                // 15:08 R35、38：威力段分别被限制为120、110，但附加固伤为268、202。
                // 取限伤前同一次浮动计算固伤和波及，避免按限伤值二次折损。
                int mountain=PowerRoll(p,target,move,Math.Min(stages*50,300));
                // 星河的格挡先改变威力伤害，再按剩余部分算追加段。
                // 12:38 R12 原始399，反弹119，受伤280，追加84。限伤仍取限伤前。
                int parry=target.Id==3114?Fx(target).JanNormal.Parry:0;
                ApplyPower(p,target,move,mountain);
                if(parry is >=1 and <=3)mountain-=mountain*(parry==3?30:40)/100;
                int additional=BattleDamageCalculator.FixedFromPower(mountain,30);
                Damage(target,additional,element:move.Property);
                if (target.Stages.All(x => x<=0)) OtherPp(target,0,-2);
                if (Field == 9) Heal(p,p.MaxHp/5);
                else
                {
                    // 电子只影响携带者。场下队友不继承场上目标的25%易伤。
                    bool chargedTarget=other.Electron>0 && (Element(p,4) || Element(p,17));
                    Bench(!mine,chargedTarget?mountain*24/100:additional);
                }
                break;
            case 1761:
                // 寂灭封印的束缚和删 PP 即使威力段 miss 仍会结算。
                // 吸血取本次威力段的结算基数。孤爪与狡黠的受击减免不削减吸血。
                // Converted or reflected hits dealt no damage to the target.
                bool converted=other.ReverseIncoming>0 || other.Reflect;
                int sealDamage=0;
                if (PoisonQueenRules.AppliesTo(p.Id)) Invert(target);
                // 按出手时状态结算。若先动的幻魅已解掉束缚，本次重新施加，不触发 999。
                if (other.BoundTurns > 0 && State.CombatType!=2)
                {
                    Damage(target,999,element:move.Property);
                    sealDamage=999;
                }
                else
                {
                    if(!miss)
                    {
                        int rolled=PowerRoll(p,target,move);
                        if(ApplyPower(p,target,move,rolled)>0)sealDamage=rolled;
                    }
                    if (Bind(target)) log?.Add($"寂灭施加束缚{BindRules.Duration}回合");
                }
                OtherPp(target,0,-2);
                if (!converted && PoisonQueenRules.AppliesTo(p.Id)) Heal(p,sealDamage);
                break;
            case 1762:
                if (RejectStatus(target,11)) OtherPp(p,1762,1);
                else other.Confused = 1;
                if (PoisonQueenRules.AppliesTo(p.Id)) { Cleanse(p,target); Weaken(target,1,34); }
                break;
            case 1763:
                Heal(p,p.MaxHp*30/100);
                foreach (var ally in Team(mine).Where(member => member != p && !member.Died))
                    Heal(ally,p.MaxHp*20/100);
                if (first && PoisonQueenRules.AppliesTo(p.Id)) self.ReverseIncoming=2;
                break;
            case 1438:
                if (miss) break;
                for (int i=0;i<4;i++)
                    if (target.SkillIds[i] != 0 && !PpImmunity.Contains(target.SkillIds[i]))
                        Change(target,i,-((catalog.Skill(target.SkillIds[i])?.PpMax??0)/4));
                ApplyWeakness(target,self.Previous==1762 && self.CharmReplacement==target.Index);
                break;
            case 3652:
                bool powerReply = enemy>0 && catalog.Skill((uint)enemy)?.DamageType is 1 or 2;
                if (miss) break;
                if (powerReply) Summon(4,3);
                Power(p,target,move);
                if (!RejectStatus(target,2))
                {
                    other.Paralyzed = true;
                    if(!target.Buffs.Exists(b=>b.Id==2))target.Buffs.Add(new BuffInfo(2,1,0));
                }
                int delete = 1;
                if (!self.Hurt)
                {
                    if (p.Stages[1]!=target.Stages[1] || p.Stages[3]!=target.Stages[3]) delete++;
                    foreach (int i in new[]{1,3}) p.Stages[i] = target.Stages[i];
                    foreach (int i in new[]{0,2}) target.Stages[i] = Math.Min(0,target.Stages[i]);
                }
                OtherPp(target,0,-delete);
                if (Array.IndexOf(p.SkillIds,(ushort)3650) is >= 0 and var charge) Change(p,charge,1);
                if (powerReply) Damage(target,(p.MaxHp-p.Hp)*35/100,element:move.Property);
                else if (enemy>0 && other.Electron > 0)
                {
                    other.Electron=0;
                    other.PersistentElectron=false;
                    target.ExtraPp=other.Extra>0 || other.ExtraFloor>0 || other.JanNormal.ExtraCost;
                    other.PriorityPenalty=1;
                }
                break;
            case 3993:
                Guard(p,3993,5,false);
                Heal(p,p.MaxHp*4/10);
                self.FullSoul = p.Hp == p.MaxHp;
                if (!miss) Power(p,target,move);
                break;
            case 3994:
                if (miss) break;
                Power(p,target,move);
                if (!RejectStatus(target,7))
                {
                    other.Confused = 1;
                    Heal(p,p.MaxHp);
                    OtherPp(p,3994,2);
                }
                self.RecordedSkill = enemy;
                self.Record = 4;
                break;
            case 3995:
                if (!first) Summon(1,4);
                if (miss) break;
                Power(p,target,move,Math.Min(80,20*target.Stages.Sum(s=>Math.Max(0,s))));
                p.Stages[2] = Math.Min(6,p.Stages[2]+1);
                Damage(target,Math.Min(150,Stat(target,3)/5),element:move.Property);
                if (target.Stages.Any(s=>s>=2)) log?.Add("清强追伤未模拟");
                break;
            case 3996:
                if (miss) break;
                Damage(target,Math.Min(300,60+(p.MaxHp-p.Hp)*4/10),element:move.Property);
                OtherPp(p,3996,1);
                if (p.Hp*2<=p.MaxHp)
                    for (int i=0;i<4;i++)
                        if (catalog.Skill(target.SkillIds[i]) is { } m) Change(target,i,-Math.Min(5,(m.PpMax*15+99)/100));
                log?.Add("诅咒与精力记录未模拟");
                break;
            default: RosterMove(mine,p,target,move,enemy,first,miss); break;
        }
        if (soul && !miss && !p.Died)
        {
            Damage(target,80,element:move.Property);
            if (enemy > 0 && Array.IndexOf(target.SkillIds,(ushort)enemy) is >= 0 and var slot) Change(target,slot,-2);
        }
        if (move.Id != 3994 && self.Record > 0 && --self.Record >= 0 && self.RecordedSkill == enemy)
            log?.Add("触发吞光复读，追加段未模拟");
    }
}
