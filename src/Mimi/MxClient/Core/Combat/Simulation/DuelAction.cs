using System;
using System.Linq;
namespace MxClient.Core.Combat;

// Shared by BattleSimulation and the tree search. A branch contains no mutable
// references. PP indices always follow the actual loadout, including ties.
internal struct DuelPet
{
    public int Hp, Shield, Attack, Defense, Speed, Magic, Resist, Aim, DodgeStage, StatusCount;
    public int Sat, Guard, Lock, Marks, Uses, Reverse, Exits, Splash;
    public bool Marked, Repeat, Bonus, Expel, Cover;
    public MirrorStock Pp;
    public readonly int Actions => Lock>0 ? 1 : Repeat ? 8 : Pp.Ready;
    public readonly int Positives => Math.Max(0,Attack)+Math.Max(0,Defense)+Math.Max(0,Speed)+Math.Max(0,Magic)
        +Math.Max(0,Resist)+Math.Max(0,Aim)+Math.Max(0,DodgeStage);
    public readonly int Negatives => Positives-Attack-Defense-Speed-Magic-Resist-Aim-DodgeStage;
    public readonly int NegativeStats => (Attack<0?1:0)+(Defense<0?1:0)+(Magic<0?1:0)+(Resist<0?1:0)
        +(Speed<0?1:0)+(Aim<0?1:0)+(DodgeStage<0?1:0);
    public void Clean()
    {
        Attack=Math.Max(0,Attack); Defense=Math.Max(0,Defense); Speed=Math.Max(0,Speed);
        Magic=Math.Max(0,Magic); Resist=Math.Max(0,Resist); Aim=Math.Max(0,Aim); DodgeStage=Math.Max(0,DodgeStage);
        StatusCount=0;
    }
    public void ResetBoosts()
    {
        Attack=Math.Min(0,Attack); Defense=Math.Min(0,Defense); Speed=Math.Min(0,Speed);
        Magic=Math.Min(0,Magic); Resist=Math.Min(0,Resist); Aim=Math.Min(0,Aim); DodgeStage=Math.Min(0,DodgeStage);
    }
    public void Drop(int mask)
    {
        static int Lower(int n,int bit,int mask) => Math.Max(-6,n-((mask>>bit)&1));
        Attack=Lower(Attack,0,mask); Defense=Lower(Defense,1,mask); Magic=Lower(Magic,2,mask);
        Resist=Lower(Resist,3,mask); Speed=Lower(Speed,4,mask); Aim=Lower(Aim,5,mask); DodgeStage=Lower(DodgeStage,6,mask);
    }
    public override readonly string ToString() => $"{Hp}血 饱{Sat} 攻{Attack} 防{Guard} PP{Pp}" +
        (Repeat?" 续吞":"")+(Lock>0?$" 禁{Lock}":"");
}

internal struct DuelAction
{
    public int Id, Slot, Reply, MaxHp, EnemyMax, Offense, Defense, Level, Power, PierceSlot, Drain, TeamGap, HealLimit;
    public MirrorStock Max, EnemyPp;
    public double Relation, Roll, Crit, Rate;
    internal double? PowerRoll;
    public bool RecordedCritical;
    public int PowerPercent;
    public bool NoHeal, HalfHeal, DarkHeal, EagleHealCut, LightHealCut, PunchBoost, PunchDefense, Lured;
    public bool First, Hurt, Miss, EnemyPower, LockedOut, ImmuneFear, TripleImmune, BlockReset, BlockWeather;
    public bool Demon, Glutton, Cunning, Veil, Prison, TargetPrison, TargetGlutton;
    public bool LateCover {get;set;}
    public bool KeepBonus {get;set;}
    public bool AppliedCounter, Stopped, Cleansed, FixedReverse, Summoned, FreshLock;
    public int Mark, Refund, DropMask, Damage, Fixed, Wave;
    internal Func<int,bool,(int Damage,int Hp,int Shield)>? TargetDamage;
    internal bool? ConvertedPhysical;
    public bool StageLock, Boss, ExternalVeil;
    public bool NoBench {get;set;}

    internal static int Hit(ref DuelPet t,int raw,bool cap,bool prison)
    {
        if (prison) raw=raw*(100-VeilRules.Reduction(Math.Max(1,t.Uses)))/100;
        if (cap && raw>200) { raw=200; t.Sat=Math.Min(10,t.Sat+1); }
        int shield=Math.Min(t.Shield,raw);
        t.Shield-=shield;
        t.Hp=Math.Max(0,t.Hp-raw+shield);
        return raw;
    }

    private void Heal(ref DuelPet p,int amount)
    {
        if (p.Hp<=0 || amount<=0 || NoHeal) return;
        int percent=100+(Glutton?2*p.Sat:0)+(Prison?5*((p.Marks&1)+(p.Marks>>1)):0);
        int heal=(int)(amount*percent*Rate*(DarkHeal?.65:1)*(EagleHealCut?.75:1)*(LightHealCut?.6:1)/100+1e-8);
        if (HalfHeal) heal/=2;
        if (p.Reverse>0 || FixedReverse) Hit(ref p,heal,Glutton && p.Guard>0,Prison && p.Guard>0);
        else p.Hp=Math.Min(HealLimit>0?HealLimit:MaxHp,p.Hp+heal);
    }

    private int Deal(ref DuelPet t,int amount,bool power=false)
    {
        int raw=(int)(amount*Rate+1e-8);
        if(TargetDamage!=null)
        {
            var resolved=TargetDamage(raw,power);
            t.Hp=resolved.Hp;
            t.Shield=resolved.Shield;
            return resolved.Damage;
        }
        return Hit(ref t,raw,TargetGlutton && t.Guard>0,TargetPrison && t.Guard>0);
    }

    internal void Resolve(ref DuelPet p,ref DuelPet t,ref int weather)
    {
        bool active=!p.Repeat;
        p.Repeat=false;
        bool mechanical=Id is 3818 or 3008;
        bool devil=Id is 3817 or 3819 or 3907 or 3908;
        if (Veil && devil) p.Marks|=Mark;
        bool blade=(p.Marks&VeilRules.Blade)!=0;
        bool empowered=Prison && p.Guard>0;
        double strength=Power;
        if (active && empowered && mechanical) { strength+=VeilRules.MechanicalBonus; p.Pp.Change(Slot,-1,Max); }
        int gap=0;
        if (!Miss)
        {
            if (!BlockWeather && Id is 3907 or 3908 or 3817)
            {
                weather=Id==3907?6:Id==3908?4:VeilRules.PrisonTurns(First);
                Summoned=true;
            }
            switch (Id)
            {
                case 3907:
                    p.Clean(); Cleansed=true;
                    if (!t.Marked && !LockedOut) { t.Marked=true; p.DodgeStage=Math.Min(6,p.DodgeStage+1); FreshLock=true; }
                    Heal(ref p,MaxHp*40/100);
                    p.Guard=6;
                    break;
                case 3908:
                    p.Attack=Math.Max(1,p.Attack);
                    strength+=5*p.Sat;
                    break;
                case 2399:
                    if (!TripleImmune) t.Lock=2; else if (!BlockReset) t.ResetBoosts();
                    if (Hurt) strength=130;
                    break;
                case 1112:
                    if (active)
                    {
                        p.Attack=Math.Min(6,p.Attack+1); p.Bonus=false; p.Cover=true;
                        if (Glutton && weather>0) { weather=0; strength+=30; p.Bonus=true; }
                    }
                    else if (KeepBonus && p.Bonus) strength+=30;
                    break;
                case 3817:
                    p.Clean(); Cleansed=true;
                    p.Guard=VeilRules.PrisonTurns(First);
                    Heal(ref p,VeilRules.GuardHeal(++p.Uses));
                    break;
                case 3819:
                    strength+=VeilRules.PierceBonus(p.Negatives,t.Positives);
                    break;
                case 3818:
                    if (!BlockReset) t.ResetBoosts();
                    else if (t.Positives>0 && Reply>=0) t.Pp.Change(Reply,-2,EnemyPp);
                    Heal(ref p,VeilRules.ChainHeal(p.NegativeStats));
                    break;
                case 3008:
                    p.Attack=VeilRules.BranchAttack(p.Attack);
                    if (!First && Hurt) { AppliedCounter=true; p.Defense=Math.Min(6,p.Defense+1); t.Reverse=1; }
                    gap=t.Hp-p.Hp;
                    if (gap<=0) strength+=20+(int)Math.Round(15*Roll);
                    else Heal(ref p,Boss?Math.Min(200,gap):gap);
                    break;
            }
            if (strength>0 && p.Hp>0)
            {
                bool physical=ConvertedPhysical ?? Id is not (3907 or 2399);
                if (devil && Cunning) strength*=1.25;
                // SharedMove already resolved resistance before applying field and guard reductions.
                double scale=!ExternalVeil && active && empowered && p.Marks==3 && Relation<1 && !Lured ? 1 : Relation;
                scale*=VeilRules.ChainPowerRate(Id,active && empowered);
                if(PunchBoost)scale*=1.3;
                if(PunchDefense)scale*=.7;
                if (weather>0 && devil) scale*=1.3;
                var range=BattleDamageCalculator.Power(Level,strength,Offense,Defense,physical?p.Attack:p.Magic,
                    physical?t.Defense:t.Resist,scale)!.Value;
                int raw=BattleDamageCalculator.ResolvePower(range,PowerRoll??Roll,RecordedCritical || Id==3818 && blade && !First,PowerPercent,Crit);
                Damage=Deal(ref t,t.Cover || LateCover?raw*65/100:raw,true);
            }
            if (p.Hp==0) return;
            switch (Id)
            {
                case 3908:
                    Stopped=!ImmuneFear;
                    if (Reply>=0) t.Pp.Change(Reply,t.Marked?-4:-3,EnemyPp);
                    p.Pp.All(1,Max,Slot);
                    if (EnemyPower && t.Hp>0) Fixed=Deal(ref t,BattleDamageCalculator.FixedFromPower(Damage,35,150));
                    break;
                case 2399:
                    for (int i=0;i<4;i++) t.Pp.Change(i,-VioletRules.Delete(EnemyPp[i],Hurt),EnemyPp);
                    if (!Hurt)
                    {
                        int best=-1;
                        for (int i=0;i<4;i++) if (i!=Slot && Max[i]>0 && (best<0 || p.Pp[i]<p.Pp[best])) best=i;
                        if (best>=0) p.Pp.Change(best,2,Max);
                    }
                    break;
                case 3819:
                    Heal(ref p,VeilRules.PierceHeal(p.StatusCount,p.Negatives));
                    p.Clean(); Cleansed=true;
                    Stopped=!ImmuneFear;
                    if (ImmuneFear) p.Pp.All(1,Max,Slot);
                    Wave=VeilRules.Splash(Damage,weather>0);
                    break;
                case 3818:
                    if (t.Hp>0) Fixed=Deal(ref t,VeilRules.ChainFixed(EnemyMax-t.Hp));
                    if ((p.Marks&VeilRules.Fog)!=0) { t.Pp.All(-1,EnemyPp); p.Marks=VeilRules.Fog; }
                    break;
                case 3008:
                    if (gap>0 && t.Hp>0) Fixed=Deal(ref t,VeilRules.BranchFixed(gap));
                    if (gap<=0) Wave=VeilRules.BranchSplash(0,TeamGap);
                    break;
            }
            if (!NoBench) p.Splash+=Wave;
        }
        if (Id==3908 && !t.Marked && Drain>0) Heal(ref p,Drain);
        if (Id==1112 && active) p.Repeat=true;
        if (weather>0 && Demon) Heal(ref p,80);
        if (active && Glutton && p.Hp==MaxHp) p.Sat=Math.Min(10,p.Sat+2);
        if (active && Veil && !ExternalVeil) FinishVeil(ref p,mechanical);
    }

    internal void FinishVeil(ref DuelPet p,bool mechanical)
    {
        if (mechanical)
        {
            p.Pp.Change(Refund,1,Max);
            if (!StageLock && (Refund==Slot || Refund==PierceSlot)) p.Drop(DropMask);
        }
        if (p.Exits<VeilRules.MaxExits && System.Numerics.BitOperations.PopCount((uint)(Max.Ready & ~p.Pp.Ready))>=2)
        {
            p.Pp.All(1,Max);
            p.Exits++;
            p.Expel=true;
        }
    }
}
