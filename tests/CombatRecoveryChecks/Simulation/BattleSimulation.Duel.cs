using MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    private static bool Shared(int id) => id is 3817 or 3818 or 3819 or 3008 or 3907 or 3908 or 1112 or 2399;
    private int Draw(bool mine) => (mine ? line.MineDraws : line.RivalDraws)?.ElementAtOrDefault(turn-1) ?? 0;
    private int Mark(bool mine,int id) => id>0 && VeilRules.RandomPriority(Lead(mine),catalog.Skill((uint)id)!)
        ? (Draw(mine)%2==0 ? VeilRules.Fog : VeilRules.Blade) : 0;
    private int Initiative(bool mine,int id)
    {
        if (id<=0) return id==0?-1:8;
        var move=catalog.Skill((uint)id)!;
        return Mark(mine,id) switch {1=>move.Speed+1,2=>move.Speed-1,
            _=>VeilRules.Priority(Lead(mine),move,true,Field)};
    }
    private MirrorStock Stock(SpiritState p,bool maximum)
    {
        int Slot(int i) => p.SkillIds[i]==0?0:maximum?catalog.Skill(p.SkillIds[i])!.PpMax:
            p.KnownPpAt(i) ?? throw new InvalidOperationException("缺少技能 PP");
        return new(Slot(0),Slot(1),Slot(2),Slot(3));
    }
    private DuelPet ReadPet(SpiritState p)
    {
        var fx=Fx(p);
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
        var fx=Fx(p);
        fx.Duel=d; fx.Locked=d.Lock;
        fx.Hurt|=d.Hp<p.Hp;
        p.Hp=(ushort)d.Hp; p.Shield=d.Shield;
        p.Stages[0]=d.Attack; p.Stages[1]=d.Defense; p.Stages[2]=d.Magic; p.Stages[3]=d.Resist;
        p.Stages[4]=d.Speed; p.Stages[5]=d.Aim; p.Stages[6]=d.DodgeStage;
        for (int i=0;i<4;i++) if (p.SkillIds[i]!=0) p.SetKnownPp(i,(byte)d.Pp[i]);
        void Mark(int bit,string key,string label)
        {
            if ((d.Marks&bit)==0) p.TalentDisplayMarks.Remove(key);
            else p.TalentDisplayMarks[key]=new TalentDisplayMark(key,label,null,true,label);
        }
        Mark(1,"veil_fog","雾灵"); Mark(2,"veil_blade","仗剑");
        if (p.SkillIds.Contains((ushort)3907))
            p.TalentDisplayMarks["satiety/self"]=new TalentDisplayMark("satiety","饱食度",null,true,$"饱食度{d.Sat}/10");
    }
    private void SharedMove(bool mine,SpiritState p,SpiritState target,CombatSkill move,int enemy,bool first,bool miss)
    {
        int id=(int)move.Id;
        var a=ReadPet(p); var b=ReadPet(target);
        int mark=Mark(mine,id),other=Mark(!mine,enemy);
        int slot=Array.IndexOf(p.SkillIds,(ushort)id);
        bool glutton=p.SkillIds.Contains((ushort)3907);
        bool triple=VioletRules.TripleImmune(target,Field);
        if (target.Id==3300 && !Fx(target).HadShield && target.Shield>0 && !line.NewShieldImmediate &&
            !target.FieldStatusKnown && !target.Guards.Any(g=>g.Active) && Field!=12)
        { triple=false; if (id==2399) log.Add("按新盾尚未免控推演"); }
        var locked=Team(!mine).FirstOrDefault(q=>!q.Died && q!=target && Fx(q).Duel.Marked);
        int stat=move.DamageType==1?0:2;
        bool clear=id==1112 && glutton && !a.Repeat && Field is not (0 or 21 or 100) && !BloodRules.IsEnvironment(Field,catalog);
        int weather=Field==13 || clear?Math.Max(1,State.WeatherLeft):0;
        int after=clear?0:!miss && id is 3817 or 3907 or 3908 && AdviceField.CanSummon(Field,13,catalog)?13:Field;
        int draw=Draw(mine);
        if (draw is <0 or >3) throw new ArgumentException("Draws 每轮填 0 到 3");
        int mask=(mine?line.MineDrops:line.RivalDrops)?.ElementAtOrDefault(turn-1) ?? 0;
        if (mask!=0 && (mask is <1 or >127 || System.Numerics.BitOperations.PopCount((uint)mask) is <2 or >4))
            throw new ArgumentException("Drops 需指定 2 到 4 项");
        var action=new DuelAction {
            Id=id,Level=p.Level,Slot=slot,Reply=enemy<=0?-1:Array.IndexOf(target.SkillIds,(ushort)enemy),
            Max=Stock(p,true),EnemyPp=Stock(target,true),MaxHp=p.MaxHp,EnemyMax=target.MaxHp,
            TeamGap=Team(!mine).Count(q=>!q.Died)-Team(mine).Count(q=>!q.Died),
            Offense=Stat(p,stat),Defense=Stat(target,stat+1),Power=move.PowerValue+p.PowerBonus,
            Relation=Math.Pow(2,BattleMatchup.Relation(move.Property,catalog.Spirit(target.Id),after,false))*
                AdviceField.PowerReduction(after,catalog.Spirit(target.Id),move.DamageType),
            Rate=(mark==2?1.15:1)*(other==1?.85:1),Roll=line.Roll,Crit=2,
            Demon=catalog.Spirit(p.Id)!.Features.Contains(16),Glutton=glutton,Cunning=BloodRules.HasAwakenedTalent(p,75),
            TargetGlutton=FixedDamageForecast.Protected(target,3907),Prison=p.SkillIds.Contains((ushort)3817),
            TargetPrison=FixedDamageForecast.Protected(target,3817),Veil=BloodRules.HasAwakenedTalent(p,120),
            Mark=mark,Refund=draw,PierceSlot=Array.IndexOf(p.SkillIds,(ushort)3819),
            DropMask=mask!=0?mask:draw==Array.IndexOf(p.SkillIds,(ushort)3819)?12:112,
            First=first,Hurt=Fx(p).Hurt,Miss=miss,EnemyPower=enemy>0 && catalog.Skill((uint)enemy)?.DamageType is 1 or 2,
            ImmuneFear=AdviceControl.Immune(target,8,Field),TripleImmune=triple,
            BlockReset=target.StageLockTurns>0 || id==2399 && target.ImmuneDebuff,StageLock=p.StageLockTurns>0,
            BlockWeather=!AdviceField.CanSummon(Field,13,catalog),FixedReverse=Fx(p).Reverse,
            LockedOut=locked!=null,Drain=locked==null?0:Math.Min(200,locked.Hp/4)
        };
        if (Fx(p).PierceTurns>0 && Fx(p).Pierced==move.Id) action.Relation=Math.Min(1,action.Relation);
        if (FixedDamageForecast.Protected(target,1952) && LunaRules.ProtectedFrom(catalog.Spirit(p.Id)))
            action.Relation*=.3;
        action.Resolve(ref a,ref b,ref weather);
        if (id==3819 && first && !miss && enemy>0 && !action.Stopped)
        {
            Fx(target).Pierced=enemy;
            Fx(target).PierceTurns=2;
        }
        if (id==3908 && locked!=null && !b.Marked) locked.Hp-=(ushort)action.Drain;
        if (clear) { State.WeatherId=0; State.WeatherEndRound=0; }
        if (action.Summoned) Summon(13,weather-1);
        if (action.Cleansed) { p.Buffs.Clear(); Fx(p).Confused=0; Fx(p).Paralyzed=false; }
        if (id is 3907 or 3817 && !miss) Guard(p,move.Id,a.Guard,id==3817);
        if (action.Stopped && first && enemy>0) Fx(target).Fear=true;
        if (id==2399 && !miss && !triple) log.Add("下轮起禁锢2");
        a.Reverse=0;
        StorePet(p,a); StorePet(target,b);
        if (action.Damage>0 && !target.Died && FixedDamageForecast.Protected(target,2397))
        {
            int armor=Array.IndexOf(target.SkillIds,(ushort)2397);
            if (armor<0 || target.KnownPpAt(armor) is not byte remaining) throw new InvalidOperationException("铠甲 PP 未知");
            int cost=catalog.Skill(2397)!.PpMax-remaining;
            log.Add("铠甲反伤");
            Damage(p,VioletRules.Counter(target.MaxHp-target.Hp,cost));
        }
        if (action.Wave>0)
        {
            if (id==3008) Bench(!mine,action.Wave);
            else if (Team(!mine).Where(q=>q!=target && !q.Died).OrderByDescending(q=>q.Hp).ThenBy(q=>q.Index).FirstOrDefault() is {} q)
                q.Hp=(ushort)Math.Max(1,q.Hp-action.Wave);
        }
        if (action.Damage>0) log.Add($"威力{action.Damage} 固伤{action.Fixed}");
        if (glutton) log.Add($"饱食{a.Sat} 目标锁定{b.Marked}");
        if (action.Veil) log.Add($"雾剑标记{a.Marks}");
    }

    private void FinishDuel()
    {
        foreach (bool mine in new[]{true,false})
        {
            var p=Lead(mine);
            var fx=Fx(p);
            fx.Duel.Cover=false; fx.Fear=false;
            if (p.Died && FixedDamageForecast.Protected(p,3907))
                foreach (var q in Team(mine).Where(q=>!q.Died)) Heal(q,p.MaxHp*(20+2*fx.Duel.Sat)/100);
            foreach (var g in p.Guards.Where(g=>g.Turns>0 && g.SkillId is 1952 or 1955 or 3817 or 3907).ToArray())
            {
                g.Turns--;
                if (g.Turns==0 && !p.Guards.Any(other=>other.Active))
                { p.FieldStatusKnown=false; p.ImmuneStatus=0; p.ImmuneDebuff=false; }
            }
        }
        bool mineExpels=Fx(Mine).Duel.Expel, rivalExpels=Fx(Rival).Duel.Expel;
        Fx(Mine).Duel.Expel=Fx(Rival).Duel.Expel=false;
        if (!(mineExpels || rivalExpels)) return;
        foreach (bool mine in new[]{true,false})
        {
            var choices=Team(mine).Where(p=>p!=Lead(mine) && !p.Died).OrderBy(p=>p.Index).ToArray();
            if (choices.Length==0 || Lead(mine).Died || Lead(mine).ImmuneExpel) continue;
            bool random=mine?mineExpels:rivalExpels;
            var next=random?choices[line.ExpelChoice%choices.Length]:choices.MinBy(p=>p.Hp)!;
            Switch(mine,next.Index);
            log.Add((mine?"我":"敌")+$"驱逐换{next.Index}"+(random?"（指定随机分支）":""));
        }
    }
}
