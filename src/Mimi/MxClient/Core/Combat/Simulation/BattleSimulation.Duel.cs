using System;
using System.Linq;
namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private static bool Shared(int id) => id is 3817 or 3818 or 3819 or 3008 or 3907 or 3908 or 1112 or 2399;
    // Keep explicit lab outcomes reproducible. At the live decision branch
    // on both priority rolls or all four refund slots before choosing order.
    internal int RefundCase { get; set; }
    internal int RefundMask { get; private set; }
    private int Draw(bool mine)
    {
        var specified=mine?line.MineDraws:line.RivalDraws;
        if(specified!=null && turn<=specified.Count)
        {
            int index=specified[turn-1];
            if(index is <0 or >3) throw new ArgumentException("Draws 每轮填 0 到 3");
            return index;
        }
        return turn==1 ? (mine ? RefundCase&3 : (RefundCase>>2)&3) : Sample(mine,4,0);
    }
    private int Sample(bool mine,int count,int salt)
    {
        uint seed=unchecked((State.Round+1)*2654435761u ^ (uint)(Lead(mine).Index*257+salt*67+(mine?113:239)));
        seed=unchecked((seed^(seed>>16))*0x7feb352du);
        seed=unchecked((seed^(seed>>15))*0x846ca68bu);
        return (int)((seed^(seed>>16))%(uint)count);
    }
    private static readonly int[] Drops=Enumerable.Range(1,127)
        .Where(m=>System.Numerics.BitOperations.PopCount((uint)m) is >=2 and <=4).ToArray();

    private void CalibrateVeil()
    {
        foreach(bool mine in new[]{true,false})
        {
            var pet=Lead(mine);
            if(!BloodRules.HasAwakenedTalent(pet,120)) continue;
            var evidence=VeilEvidence.Read(State,catalog,mine);
            Fx(pet).AlternateMark=evidence.Alternate;
            VeilRules.SetMarks(pet,evidence.Primary);
        }
    }

    internal string VeilNote()
    {
        static string Name(int n) => n switch {1=>"雾灵",2=>"仗剑",3=>"双标",_=>"无标"};
        string note="";
        foreach(bool mine in new[]{true,false})
        {
            var pet=Lead(mine);
            if(Fx(pet).UncertainReverse) note+=(mine?" · 我方":" · 对方")+"倒疗待核，兼算倒疗和正常回复";
            if(!BloodRules.HasAwakenedTalent(pet,120)) continue;
            note+=(mine?" · 我方估计":" · 对方估计")+Name(VeilRules.Marks(pet));
            if(Fx(pet).AlternateMark is >0 and var alt) note+="，兼算"+Name(alt);
            note+=$"，避匿已用{Fx(pet).Duel.Exits}/{VeilRules.MaxExits}";
        }
        return note;
    }
    private void PrepareVeil(int a,int b)
    {
        int Roll(bool mine,int id)
        {
            var p=Lead(mine);
            if(turn==1 && Fx(p).UncertainReverse && id>0)
            {
                int flag=mine?64:128;
                RefundMask|=flag;
                if((RefundCase&flag)!=0) Fx(p).Duel.Reverse^=1;
            }
            if(id<=0 || Fx(p).Duel.Repeat || Fx(p).Ladder.Visit.SecondStrike || Fx(p).ControlLeft>0 ||
                !BloodRules.HasAwakenedTalent(p,120)) return 0;
            int element=catalog.Skill((uint)id)!.Property;
            if(turn==1 && Fx(p).AlternateMark is >0 and var alt)
            {
                int flag=mine?16:32;
                RefundMask|=flag;
                if((RefundCase&flag)!=0) VeilRules.SetMarks(p,alt);
            }
            if(turn==1 && (mine?line.MineDraws:line.RivalDraws)==null)
                RefundMask|=(element==16?1:element==17?3:0)<<(mine?0:2);
            return Mark(mine,id);
        }
        int mine=Roll(true,a),rival=Roll(false,b);
        Fx(Mine).TurnRate=VeilRules.TurnRate(mine,rival);
        Fx(Rival).TurnRate=VeilRules.TurnRate(rival,mine);
        if(line.RecordedAccuracy && (mine!=0 || rival!=0 || a==3818 || b==3818))
            log?.Add($"避匿本回合 我{Fx(Mine).TurnRate:0.####} 敌{Fx(Rival).TurnRate:0.####}");
    }

    private void FinishVeil(bool mine,SpiritState pet,CombatSkill move,int slot)
    {
        var d=ReadPet(pet);
        int draw=Draw(mine);
        int mask=(mine?line.MineDrops:line.RivalDrops)?.ElementAtOrDefault(turn-1) ?? 0;
        if (mask!=0 && (mask is <1 or >127 || System.Numerics.BitOperations.PopCount((uint)mask) is <2 or >4))
            throw new ArgumentException("Drops 需指定 2 到 4 项");
        if(move.Property==16) d.Marks|=Mark(mine,(int)move.Id);
        var action=new DuelAction {
            Max=Stock(pet,true),Slot=slot,StageLock=pet.StageLockTurns>0,
            Refund=draw,PierceSlot=Array.IndexOf(pet.SkillIds,(ushort)3819),
            DropMask=mask!=0?mask:Drops[Sample(mine,Drops.Length,draw+1)]
        };
        action.FinishVeil(ref d,move.Property==17);
        StorePet(pet,d);
    }
    private int Mark(bool mine,int id) => id>0 && VeilRules.RandomPriority(Lead(mine),catalog.Skill((uint)id)!)
        ? (Draw(mine)%2==0 ? VeilRules.Fog : VeilRules.Blade) : 0;
    internal int Initiative(bool mine,int id)
    {
        if (id<=0) return id==0?-1:BindRules.Priority(8,Fx(Lead(mine)).BoundTurns>0);
        var move=catalog.Skill((uint)id)!;
        var pet=Lead(mine);
        ref var fx=ref Fx(pet);
        // 18:30 R20/R22：知己知彼的次段没有主动指令，排在构图及其续段之后。
        if(id==399 && fx.Ladder.Visit.SecondStrike)return 0;
        int priority=Has(pet,3653) && move.DamageType==3 ? move.Speed-1+AdviceField.MistPriority(move,Field) :
            Mark(mine,id) switch {1=>move.Speed+1,2=>move.Speed-1,
                _=>VeilRules.UnboundPriority(pet,move,true,Field)};
        priority+=(fx.BoostPriority>0?1:0)-fx.PriorityPenalty;
        if(fx.Lucifer.Delay && !fx.Duel.Repeat && pet.Eagle?.Continuing(State.Round)!=true)priority--;
        if(fx.IceSlow!=0 && (fx.IceSlow & SlotBit(pet,id))!=0) priority-=2;
        if(ladder)priority+=LadderPriority(pet,id);
        priority+=JadePriority(pet,id);
        priority=WuInitiative(pet,Lead(!mine),id,priority);
        priority+=JanStonePriority(pet,id);
        if(move.PowerValue>0 && fx.Salem.Priority) priority++;
        if(fx.Oath.Quick && Attack(id))priority+=2;
        priority=JanNormalInitiative(pet,Lead(!mine),id,priority);
        priority=SalemPriority(Lead(!mine),id,priority);
        return BindRules.Priority(priority,fx.BoundTurns>0 && id!=3666);
    }
    private MirrorStock Stock(SpiritState p,bool maximum)
    {
        int Slot(int i) => p.SkillIds[i]==0?0:maximum?(catalog.Skill(p.SkillIds[i])?.PpMax??p.KnownPpAt(i)??0):
            p.KnownPpAt(i) ?? throw new InvalidOperationException("缺少技能 PP");
        return new(Slot(0),Slot(1),Slot(2),Slot(3));
    }
    private DuelPet ReadPet(SpiritState p)
    {
        ref var fx=ref Fx(p);
        var d=fx.Duel;
        d.Hp=p.Hp; d.Shield=p.Shield; d.Pp=Stock(p,false); d.Lock=fx.Locked;
        d.Attack=p.Stages[0]; d.Defense=p.Stages[1]; d.Magic=p.Stages[2]; d.Resist=p.Stages[3];
        d.Speed=p.Stages[4]; d.Aim=p.Stages[5]; d.DodgeStage=p.Stages[6];
        d.Marks=VeilRules.Marks(p);
        d.Guard=p.Guards.FirstOrDefault(g=>g.Active && g.SkillId is 3817 or 3907)?.Turns ?? 0;
        d.StatusCount=p.Buffs.Count(b=>BuffNames.Status(b.Id).Length>0)+(fx.Paralyzed?1:0)+(fx.Confused>0?1:0);
        return d;
    }
    private void StorePet(SpiritState p,DuelPet d)
    {
        ref var fx=ref Fx(p);
        fx.Duel=d; fx.Locked=d.Lock;
        fx.Hurt|=d.Hp<p.Hp;
        p.Hp=(ushort)d.Hp; p.Shield=d.Shield;
        p.Stages[0]=d.Attack; p.Stages[1]=d.Defense; p.Stages[2]=d.Magic; p.Stages[3]=d.Resist;
        p.Stages[4]=d.Speed; p.Stages[5]=d.Aim; p.Stages[6]=d.DodgeStage;
        bool storage=HasDragonflyStorage(p);
        for (int i=0;i<4;i++) if (p.SkillIds[i]!=0)
        {
            if (storage && p.KnownPpAt(i)>d.Pp[i]) TrackDragonflyPpDeletion(p,i);
            p.SetKnownPp(i,(byte)d.Pp[i]);
        }
        VeilRules.SetMarks(p,d.Marks);
        if (p.SkillIds.Contains((ushort)3907))
            WriteDispelSatiety(p,d.Sat);
    }
    private void SharedMove(bool mine,SpiritState p,SpiritState target,CombatSkill move,int enemy,bool first,bool miss)
    {
        int id=(int)move.Id;
        var a=ReadPet(p); var b=ReadPet(target);
        int mark=Mark(mine,id);
        int slot=Array.IndexOf(p.SkillIds,(ushort)id);
        bool glutton=p.SkillIds.Contains((ushort)3907);
        bool triple=WuAbnormalImmune(target) || VioletRules.TripleImmune(target,Field);
        if (target.Id==3300 && !Fx(target).HadShield && target.Shield>0 && !line.NewShieldImmediate &&
            !target.FieldStatusKnown && !target.Guards.Any(g=>g.Active) && Field!=12)
        { triple=false; if (id==2399) log?.Add("按新盾尚未免控推演"); }
        var locked=Team(!mine).FirstOrDefault(q=>!q.Died && q!=target && Fx(q).Duel.Marked);
        bool medeaConversion=Has(target,2646);
        int stat=(medeaConversion?MedeaPhysicalDefense(target):move.DamageType==1)?0:2;
        bool clear=id==1112 && glutton && !a.Repeat && Field is not (0 or 21 or 100) && !BloodRules.IsEnvironment(Field,catalog);
        int weather=Field==13 || clear?Math.Max(1,State.WeatherLeft):0;
        int after=clear?0:!miss && id is 3817 or 3907 or 3908 && AdviceField.CanSummon(Field,13,catalog)?13:Field;
        int relation=PowerRelation(p,target,move,move.Property,after,mark);
        var action=new DuelAction {
            Id=id,Level=p.Level,Slot=slot,Reply=enemy<=0?-1:Array.IndexOf(target.SkillIds,(ushort)enemy),
            Max=Stock(p,true),EnemyPp=Stock(target,true),MaxHp=p.MaxHp,EnemyMax=target.MaxHp,HealLimit=SalemHealLimit(p),
            TeamGap=Team(!mine).Count(q=>!q.Died)-Team(mine).Count(q=>!q.Died),
            Offense=Stat(p,stat),Defense=Stat(target,stat+1)+(Fx(target).SeaDefense?50:0),Power=move.PowerValue+p.PowerBonus,
            ConvertedPhysical=medeaConversion ? stat==0 : null,
            Relation=BattleMatchup.DamageMultiplier(relation)*
                AdviceField.PowerReduction(after,catalog.Spirit(target.Id),move.DamageType,relation),
            Rate=Fx(p).TurnRate,Roll=line.Roll,Crit=2,RecordedCritical=Fx(p).Critical,
            PowerRoll=!miss && move.DamageType is 1 or 2 ? DamageRoll(p):null,
            Demon=catalog.Spirit(p.Id)!.Features.Contains(16),Glutton=glutton,Cunning=BloodRules.HasAwakenedTalent(p,75),
            TargetGlutton=FixedDamageForecast.Protected(target,3907),Prison=p.SkillIds.Contains((ushort)3817),
            TargetPrison=FixedDamageForecast.Protected(target,3817),Veil=BloodRules.HasAwakenedTalent(p,120),
            Mark=mark,ExternalVeil=true,Boss=State.CombatType==2,
            First=first,Hurt=id==3008 ? Fx(p).EnemyHit : Fx(p).Hurt,Miss=miss,EnemyPower=enemy>0 && catalog.Skill((uint)enemy)?.DamageType is 1 or 2,
            ImmuneFear=AdviceControl.Immune(target,8,Field) || JadeImmune(target,8) || WuStatusImmune(target,8) || JanImmune(target,8),TripleImmune=triple,
            BlockReset=target.StageLockTurns>0 || target.ImmuneDebuff,StageLock=p.StageLockTurns>0,
            BlockWeather=!AdviceField.CanSummon(Field,13,catalog),FixedReverse=Fx(p).Reverse || Fx(p).RevealReverse>0,
            LockedOut=locked!=null,Drain=locked==null?0:Math.Min(200,locked.Hp/4)
        };
        action.Relation*=FarewellMultiplier(p,target);
        YakPower(p,target,move.Property,ref action.Defense,ref action.Relation);
        if(Fx(p).Sketch && Fx(target).Painted) action.Relation*=1.2;
        if(Has(target,2022) && !AttrChart.IsGod(move.Property) &&
            BattleMatchup.Relation(move.Property,catalog.Spirit(target.Id),after,false)>0)action.Relation*=.7;
        if (Fx(p).PierceTurns>0 && Fx(p).Pierced==move.Id) action.Relation=Math.Min(1,action.Relation);
        if (FixedDamageForecast.Protected(target,1952) && LunaRules.ProtectedFrom(catalog.Spirit(p.Id)))
            action.Relation*=.3;
        bool rosterTarget=Fx(target).FallenTreatment || !target.SkillIds.Any(x=>x is 3817 or 3907 or 2397 or 1952);
        if(rosterTarget) action.TargetDamage=(amount,power)=>
        {
            if(Has(target,3463))
            {
                target.Stages[0]=b.Attack;target.Stages[1]=b.Defense;target.Stages[2]=b.Magic;
                target.Stages[3]=b.Resist;target.Stages[4]=b.Speed;target.Stages[5]=b.Aim;target.Stages[6]=b.DodgeStage;
            }
            int dealt=Damage(target,amount,power,move.Property,rated:true,relation:relation);
            if(Has(target,3463))
            {
                b.Attack=target.Stages[0];b.Defense=target.Stages[1];b.Magic=target.Stages[2];
                b.Resist=target.Stages[3];b.Speed=target.Stages[4];b.Aim=target.Stages[5];b.DodgeStage=target.Stages[6];
            }
            return (dealt,target.Hp,target.Shield);
        };
        var priorStock=a.Pp;
        int oldHp=p.Hp;
        action.PowerPercent=Fx(p).WeakDamagePercent;
        action.NoHeal=HealingBlocked(p);
        action.HalfHeal=Fx(p).HalfHeal;
        action.DarkHeal=Fx(p).DarkHealTurns>0;
        action.LightHealCut=Fx(p).Lucifer.HealCut>0;
        action.Lured=Fx(p).Lucifer.Lured;
        action.PunchBoost=Fx(p).HeavyPunch>0;
        action.PunchDefense=Fx(target).HeavyPunch>0;
        action.EagleHealCut=EagleHealingCut(p);
        if(line.RecordedAccuracy && id==3818)
            log?.Add($"{(mine?"我":"敌")}烙轨链 囚界余{a.Guard} 标记{a.Marks} 威力{action.Power+(action.Prison && a.Guard>0?VeilRules.MechanicalBonus:0)} 物攻{action.Offense}({a.Attack:+0;-0;0}) 物防{action.Defense}({(action.BlockReset?b.Defense:Math.Min(0,b.Defense)):+0;-0;0}) 属性等级{relation} 威力倍率{action.Relation:0.###} 回放校准×{VeilRules.ChainPowerRate(id,!a.Repeat && action.Prison && a.Guard>0):0.##} 暴击{(action.RecordedCritical || (a.Marks&VeilRules.Blade)!=0 && !first)} 威力保留{action.PowerPercent}%");
        if(line.AuditPowerScale is {} scale)action.Relation*=mine?scale.Mine:scale.Rival;
        if(p==target)
        {
            action.Resolve(ref a,ref a,ref weather);
            b=a;
        }
        else action.Resolve(ref a,ref b,ref weather);
        if(measuring!=null && ReadingFor(p).Move==move.Id)
        {
            ReadingFor(p).Power=action.Power+(action.Prison && a.Guard>0?VeilRules.MechanicalBonus:0);
            ReadingFor(target).PowerHit+=action.Damage;
        }
        TrackDragonflyPowerDamage(p,target,action.Damage);
        if(action.Damage>0)line.ObservePower?.Invoke(mine,move.Id,action.Damage);
        if(rosterTarget)
        {
            a.Hp=Math.Max(0,a.Hp-(oldHp-p.Hp));
            // Reactive drains on the attacker's actual slots must survive StorePet.
            for(int k=0;k<4;k++)
                if(p.KnownPpAt(k) is byte remaining && remaining<priorStock[k])
                    a.Pp.Change(k,remaining-priorStock[k],action.Max);
            b.Hp=target.Hp; b.Shield=target.Shield;
            for(int k=0;k<4;k++) if(PpImmunity.Contains(target.SkillIds[k]))
                b.Pp.Change(k,(target.KnownPpAt(k)??0)-b.Pp[k],action.EnemyPp);
        }
        if (id==3819 && first && !miss && enemy>0 && !action.Stopped)
        {
            Fx(target).Pierced=enemy;
            Fx(target).PierceTurns=2;
        }
        if (id==3908 && locked!=null && !b.Marked) locked.Hp-=(ushort)action.Drain;
        if(clear)SetField(0,0);
        if (action.Summoned) Summon(13,id is 3907 or 3908 ? weather : weather-1);
        if (action.Cleansed) { p.Buffs.Clear(); Fx(p).BoundTurns=Fx(p).Confused=0; Fx(p).Paralyzed=false; }
        if (id is 3907 or 3817 && !miss) Guard(p,move.Id,a.Guard,id==3817);
        if (id==3907 && !miss) Fx(p).Dispel.GreedyRound=State.Round+1;
        if (action.Stopped) Stop(target,8);
        if (id==2399 && !miss && !triple) log?.Add("下轮起禁锢2");
        if(action.AppliedCounter)
        {
            Fx(target).NextReverse=true;
            b.Reverse=Fx(target).Duel.Reverse;
        }
        if(b.Hp<target.Hp && action.Damage+action.Fixed>0) Fx(target).EnemyHit=true;
        StorePet(p,a); StorePet(target,b);
        if (!miss && id is (3819 or 3908) && action.ImmuneFear) ReactToControl(target,8);
        if (action.Damage>0 && !target.Died && FixedDamageForecast.Protected(target,2397))
        {
            int armor=Array.IndexOf(target.SkillIds,(ushort)2397);
            if (armor<0 || target.KnownPpAt(armor) is not byte remaining) throw new InvalidOperationException("铠甲 PP 未知");
            int cost=catalog.Skill(2397)!.PpMax-remaining;
            log?.Add("铠甲反伤");
            Damage(p,VioletRules.Counter(target.MaxHp-target.Hp,cost));
        }
        if (action.Wave>0)
        {
            if (id==3008) Bench(!mine,(int)(action.Wave*action.Rate));
            else if (Team(!mine).Where(q=>q!=target && !q.Died).OrderByDescending(q=>q.Hp).ThenBy(q=>q.Index).FirstOrDefault() is {} q)
                q.Hp=(ushort)Math.Max(1,q.Hp-action.Wave);
        }
        if (action.Damage>0) log?.Add($"威力{action.Damage} 固伤{action.Fixed}");
        if (glutton) log?.Add($"饱食{a.Sat} 目标锁定{b.Marked}");
        if (action.Veil) log?.Add($"雾剑标记{a.Marks}");
    }

    private void FinishDuel()
    {
        for(int side=0;side<2;side++)
        {
            bool mine=side==0;
            var p=Lead(mine);
            ref var fx=ref Fx(p);
            fx.Duel.Cover=false;
            if (p.Died && FixedDamageForecast.Protected(p,3907))
                foreach (var q in Team(mine).Where(q=>!q.Died)) Heal(q,p.MaxHp*(20+2*fx.Duel.Sat)/100);
            bool Tick(GuardState g)
            {
                if(g.Turns<=0 || g.SkillId is not (1952 or 1955 or 3463 or 3817 or 3907 or DispelBelch or 3309)) return false;
                if(g.SkillId==3907 && Fx(p).Dispel.GreedyRound==State.Round+1) return false;
                g.Turns--;
                return g.Turns==0;
            }
            bool expired=false;
            if(p.GuardEffects.Count==0) expired=Tick(p.Guard);
            else foreach(var g in p.GuardEffects.Values) expired|=Tick(g);
            if(expired && !p.Guards.Any(other=>other.Active))
            { p.FieldStatusKnown=false; p.ImmuneStatus=0; p.ImmuneDebuff=false; }
        }
        // 避匿同时驱逐双方。普通技能只在受击宠身上排队，不能触发对侧换宠。
        bool mineVeil=Fx(Mine).Duel.Expel, rivalVeil=Fx(Rival).Duel.Expel;
        if(!mineVeil && !rivalVeil && !Fx(Mine).TargetExpelled && !Fx(Rival).TargetExpelled) return;
        ResolveExpel(true,mineVeil,rivalVeil);
        ResolveExpel(false,rivalVeil,mineVeil);
    }

    private bool CanExpel(SpiritState pet) => Fx(pet).Ladder.Visit.IceTier<6 && !pet.Died && !pet.ImmuneExpel && !Has(pet,2635) && !WuExpulsionImmune(pet);

    private bool QueueExpel(SpiritState target)
    {
        if(!CanExpel(target) || !Team(target==Mine).Any(p=>p!=target && !p.Died)) return false;
        Fx(target).TargetExpelled=true;
        return true;
    }

    // Each side may have one to five living replacements. 60 is divisible by
    // every possible count. Explicit scenario choices and legacy replays still work.
    internal const int ExpelRange=60;
    internal int? ExpelRoll {get;set;}

    private void ResolveExpel(bool mine,bool ownVeil,bool opposingVeil)
    {
        var pet=Lead(mine);
        ref var fx=ref Fx(pet);
        bool random=ownVeil || fx.TargetExpelled;
        fx.TargetExpelled=fx.Duel.Expel=false;
        if(!(random || opposingVeil) || !CanExpel(pet)) return;
        var choices=Team(mine).Where(p=>p!=pet && !p.Died).OrderBy(p=>p.Index).ToArray();
        if(choices.Length==0) return;
        int pick=line.ExpelChoice ?? (ExpelRoll is int draw
            ? mine ? draw%ExpelRange : draw/ExpelRange
            : Sample(mine,choices.Length,7));
        var next=random?choices[pick%choices.Length]:choices.MinBy(p=>p.Hp)!;
        Switch(mine,next.Index,forced:true);
        log?.Add((mine?"我":"敌")+$"驱逐换{next.Index}"+(random?"（指定随机分支）":""));
    }
}
