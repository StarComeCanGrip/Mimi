using System;
using System.Collections.Generic;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // An active recast replaces its own old chain even when the new opening
    // misses or fails its trigger. A carried hit must never cancel its siblings.
    private static void CancelRecast(ref Status f,int move)
    {
        if(f.RepeatId==move)f.RepeatId=f.RepeatLeft=0;
        if(f.JanNormal.Chain==move)f.JanNormal.ChainThrough=0;
        if(move==2353)f.JanMachine.FollowLeft=0;
        switch(move)
        {
            case 614:f.SnowHitsLeft=0;break;
            case 1448:f.Frenzy=0;break;
            case 1547:f.BurnCombo=0;break;
            case 2314:f.Nature=0;break;
            case 2357:f.TeaseTurns=0;break;
            case 3413:f.Storm=0;break;
            case 3655:f.StarFollowRound=null;break;
            case 3911:f.Ladder.Visit.TorrentLeft=0;break;
        }
    }

    // Normalized draws address the 80%..100% interval. Independent from move
    // bonuses, PP rolls and speed ties. An old recording has no draw and keeps its original Roll.
    internal readonly record struct PowerRolls(double Mine,double Rival);
    internal PowerRolls? PowerDraw {get;set;}
    internal int PowerSides {get;private set;}
    private double DamageRoll(SpiritState source)
    {
        if(PowerDraw is not {} draw)return line.Roll;
        bool own=source==Mine;
        PowerSides|=own?1:2;
        return own?draw.Mine:draw.Rival;
    }

    // A move owns its order and conditions. Both catalog and hand-authored moves
    // use the same operations. This value is local to a cast and never stored on a branch.
    private readonly struct MoveEffects(BattleSimulation sim,SpiritState user,SpiritState target,
        CombatSkill skill,bool missed)
    {
        internal int Hit(int bonus=0,int? stage=null,double rate=1) =>
            missed?0:sim.Power(user,target,skill,bonus,stage,rate);

        internal int Fixed(int amount) =>
            user.Died?0:sim.Damage(target,amount,element:skill.Property);

        // Some extra hits use the rolled power before per-hit reduction. Apply
        // the defender's actual mitigation separately to each damage type.
        internal void PowerWithFixedHits(int count,int percent=100,int cap=int.MaxValue)
        {
            if(missed)return;
            int raw=sim.PowerRoll(user,target,skill);
            sim.ApplyPower(user,target,skill,raw);
            // 恶豹的等额追加沿用全队减威后的数值，再独立结算固伤减免。
            if(skill.Id is 3277 or 3278 or 3279)raw=sim.AfterTeamCover(target,raw);
            int follow=BattleDamageCalculator.FixedFromPower(raw,percent,cap);
            for(int i=0;i<count && !target.Died && !user.Died;i++) Fixed(follow);
        }

        internal void HealTeam(int amount)
        {
            foreach(var q in sim.Team(user==sim.Mine)) if(q!=user) sim.Heal(q,amount);
        }
        internal void Delete(int n=1)=>sim.OtherPp(target,0,-n);
        internal void Refund(int n=1)=>sim.OtherPp(user,(int)skill.Id,n);
        internal void Protect(int turns,bool negative=false,int field=0,int? duration=null)
        {
            sim.Cleanse(user);
            sim.Guard(user,skill.Id,turns,negative);
            if(field!=0)sim.Summon(field,duration??turns);
        }
        internal void Repeat(int additionalTurns)
        {
            ref var state=ref sim.Fx(user);
            state.RepeatId=(int)skill.Id;
            state.RepeatLeft=additionalTurns;
        }
        internal bool Control(byte status=8,bool deepSleep=false)
        {
            if(status==13)return sim.Bind(target);
            deepSleep=status==1 && (deepSleep || HardControl.DeepSleepMove(skill));
            if(sim.RejectStatus(target,status,deepSleep))return false;
            if(sim.TryTransferFallenAilment(target,status,deepSleep))return true;
            if(status==2)sim.Fx(target).Paralyzed=true;
            else if(status is 7 or 11)sim.Fx(target).Confused=1;
            else sim.Stop(target,status,deepSleep);
            return true;
        }
    }

    private double Boosted(SpiritState p,int stat) =>
        (stat==4?Speed(p):Stat(p,stat))*BattleDamageCalculator.StageMultiplier(p.Stages[stat]);

    private enum ShieldMode { KeepLarger, Replace, Stack }
    private static void Shield(SpiritState p,int amount,ShieldMode mode=ShieldMode.KeepLarger,int cap=int.MaxValue)
    {
        p.Shield=Math.Min(cap,mode switch
        {
            ShieldMode.Replace=>amount,
            ShieldMode.Stack=>p.Shield+amount,
            _=>Math.Max(p.Shield,amount)
        });
    }

    private enum Effect { Cleanse, Guard, Heal, HealLost, Restore, Stage, Status, Clear, Invert,
        UnspecifiedHit, UnspecifiedDrop, Power, Fixed, Drain, Shield, Delete, Refund, Field, Dodge, Expel }
    private readonly record struct Op(Effect Kind,int Amount=0,int Index=0,bool Target=false,bool OnHit=false);

    // Register an ordered sequence here once. Dynamic effects can call MoveEffects
    // directly, for example when a status result changes the next step.
    private static readonly Dictionary<uint,Op[]> Sequences=new()
    {
        [232]=[new(Effect.Power)],
        [258]=[new(Effect.Power)],
        [261]=[new(Effect.Power)],
        [468]=[new(Effect.Power)],
        [512]=[new(Effect.Power),new(Effect.Stage,2,2,OnHit:true)],
        [545]=[new(Effect.Power),new(Effect.Stage,1,1,OnHit:true),new(Effect.Stage,1,3,OnHit:true)],
        [551]=[new(Effect.Stage,1,0)],
        [1033]=[new(Effect.Stage,1,2,OnHit:true),new(Effect.Stage,1,4,OnHit:true),new(Effect.Power)],
        [1097]=[new(Effect.Guard,5)],
        [1355]=[new(Effect.Delete,10,1)],
        [1567]=[new(Effect.Guard,6),new(Effect.Field,6,6)],
        [1604]=[new(Effect.Cleanse),new(Effect.Guard,6,Target:true),new(Effect.Heal,100)],
        [2379]=[new(Effect.Cleanse),new(Effect.Guard,5),new(Effect.Heal,40)],
        [3388]=[new(Effect.Cleanse),new(Effect.Guard,6),new(Effect.Field,6,8),new(Effect.Heal,40)],
        [3406]=[new(Effect.Cleanse),new(Effect.Guard,6),new(Effect.Field,6,6),new(Effect.Heal,50)],
        [3411]=[new(Effect.Cleanse),new(Effect.Guard,5,Target:true),new(Effect.HealLost,50)],
        [3910]=[new(Effect.Cleanse),new(Effect.Guard,6),new(Effect.Field,6,24),new(Effect.Heal,50)],
        [3915]=[new(Effect.Cleanse),new(Effect.Guard,2),new(Effect.Field,2,4),new(Effect.Restore,180)],
        [3997]=[new(Effect.Cleanse),new(Effect.Guard,6),new(Effect.Field,6,3),new(Effect.Heal,50)]
    };

    private void ApplyEffects(SpiritState p,SpiritState t,CombatSkill move,int enemy,bool first,bool miss,Op[] ops)
    {
        var cast=new MoveEffects(this,p,t,move,miss);
        foreach(var op in ops)
        {
            if(miss && op.OnHit)continue;
            int n=op.Amount;
            switch(op.Kind)
            {
                // Sensitivity cases, not a recovered formula. Test the smallest
                // positive change and a second run at the applicable state limit.
                case Effect.UnspecifiedHit:
                    Damage(t,ProbeMaximum?t.Hp+t.Shield:1,element:move.Property);
                    break;
                case Effect.UnspecifiedDrop:
                    if(!t.ImmuneDebuff && t.StageLockTurns==0) Up(t,4,ProbeMaximum?-12:-1);
                    break;
                case Effect.Cleanse: Cleanse(p); break;
                case Effect.Guard: Guard(p,move.Id,n,op.Target); break;
                case Effect.Heal: Heal(p,p.MaxHp*n/100); break;
                case Effect.HealLost: Heal(p,(p.MaxHp-p.Hp)*n/100);break;
                case Effect.Restore: Heal(p,n); break;
                case Effect.Stage:
                    var pet=op.Target?t:p;
                    if(pet.StageLockTurns==0 && (n>0 || !pet.ImmuneDebuff))
                    {
                        if(op.Target) GiveStage(p,t,op.Index,n);
                        else Up(p,op.Index,n);
                    }
                    break;
                case Effect.Status: cast.Control((byte)n);break;
                case Effect.Clear: Clear(t,n==1); break;
                case Effect.Invert: if(!t.ImmuneDebuff && t.StageLockTurns==0) Invert(t); break;
                case Effect.Power: cast.Hit(n);break;
                case Effect.Fixed: cast.Fixed(n);break;
                case Effect.Drain: Heal(p,cast.Fixed(n));break;
                case Effect.Shield: Shield(p,n);break;
                case Effect.Delete:
                    if(op.Index==0) cast.Delete(n);
                    else Slot(t,op.Index==1?Fx(t).LastSkill:enemy,-n);
                    break;
                case Effect.Refund:
                    if(op.Index==1)cast.Refund(n);else OtherPp(p,0,n);
                    break;
                case Effect.Field: Summon(op.Index,n);break;
                case Effect.Dodge: if(first) Fx(p).WindDodge=true;break;
                case Effect.Expel: QueueExpel(t);break;
                default: throw new InvalidOperationException($"未知效果 {op.Kind}");
            }
        }
    }
}
