using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

// Facts only. No speculative outcomes or references to a mutable battle board.
internal readonly record struct DuelReading(uint Mine,uint Rival,int Field,int MySpeed,int RivalSpeed,bool Plain)
{
    internal int FieldLeft {get;init;}
    internal static DuelReading? Capture(BattleState state)
    {
        if(state.ForcedMineFirst!=null || state.MyActive is not {Died:false} a ||
            state.RivalActive is not {Died:false} b || BindRules.Active(a) || BindRules.Active(b) ||
            a.Id==3300 || b.Id==3300) return null;
        static bool PlainPet(SpiritState p) => p.Shield==0 && p.PowerBonus==0 && p.Buffs.Count==0 &&
            !p.Guards.Any(g=>g.Active) && p.Stages.All(n=>n==0) && p.TalentDisplayMarks.Count==0;
        return new(a.Id,b.Id,state.Weather.ActiveId,a.Stages[4],b.Stages[4],PlainPet(a) && PlainPet(b)){FieldLeft=state.WeatherLeft};
    }

    internal static DuelReading? Capture(ExperienceStep s)
    {
        var a=s.Before.Mine.FirstOrDefault(p=>p.Active);
        var b=s.Before.Rival.FirstOrDefault(p=>p.Active);
        if(a==null || b==null || a.Hp==0 || b.Hp==0 || a.Species==3300 || b.Species==3300 ||
            a.BuffIds.Split(',').Contains("13") || b.BuffIds.Split(',').Contains("13") ||
            s.Before.Mine.Concat(s.Before.Rival).Any(p=>p.ControlledFaintRound==s.Round-1) ||
            !int.TryParse(a.Stages.Split(',').ElementAtOrDefault(4),out int sa) ||
            !int.TryParse(b.Stages.Split(',').ElementAtOrDefault(4),out int sb)) return null;
        static bool PlainPet(AdvicePet p) => p.Shield==0 && p.PowerBonus==0 && string.IsNullOrEmpty(p.BuffIds) &&
            string.IsNullOrEmpty(p.Guards) && p.Stages=="0,0,0,0,0,0,0,0" && string.IsNullOrEmpty(p.Growth);
        return new(a.Species,b.Species,s.Before.WeatherLeft>0?s.Before.Weather:0,sa,sb,PlainPet(a) && PlainPet(b));
    }

    // Never infer damage from round-end HP, which can include healing,
    // recoil, multiple hits, weather or a change of target.
    internal static bool TookDamage(IEnumerable<AttackResInfo> prior,AttackResInfo cast,uint enemy) =>
        prior.Any(a=>a.OffenseId==enemy && a.SkillType==1 && !a.IsMiss &&
            a.AttackAffects.Any(hit=>hit.Id==cast.OffenseId && hit.Index==cast.OffenseIndex &&
                !hit.IsPp && hit.HpVar is {HitTimes:>0,HpV:<0}));

    internal static int CleanHit(AttackResInfo attack)
    {
        if(attack.IsMiss || attack.IsShaut || attack.SkillType!=1 || attack.DefenseId==attack.OffenseId) return 0;
        int damage=0;
        foreach(var hit in attack.AttackAffects)
        {
            if(hit.IsPp || hit.Id!=attack.DefenseId || hit.Index!=attack.DefenseIndex ||
                hit.HpVar is not {HpV:<0} hp) continue;
            if(damage!=0 || hp.HitTimes!=1 || hp.HpLeft==0) return 0;
            damage=-hp.HpV;
        }
        return damage;
    }
}

internal sealed partial class BattleSimulation
{
    private readonly record struct PairEvidence(int Orders,int Damage);
    private Dictionary<(int Own,int Opposing),PairEvidence>? observations;
    private int measuredHit,observedMine,observedRival;
    private int plainRaceWins,plainRaceLosses;
    private bool observedGuardRace;
    private bool PlainRace(int a,int b) =>
        a>0 && b>0 && catalog.Skill((uint)a) is {} left && catalog.Skill((uint)b) is {} right &&
        left.Speed==right.Speed && Mine.TalentId is not (19 or 120) && Rival.TalentId is not (19 or 120) &&
        Mine.Id is not (3159 or 3266 or 3294) && Rival.Id is not (3159 or 3266 or 3294) &&
        a is not (2939 or 3677 or 3940) && b is not (2939 or 3677 or 3940);
    internal int ObservedPairs=>observations?.Count??0;

    // A clean win gives an inclusive speed bound, not an exact panel. The opponent
    // can tie. Retain the fastest compatible build for this slot in this battle.
    private void CalibrateRivalSpeed(SimEvent tail)
    {
        foreach(var queen in State.RivalSpirits)
        {
            if(queen.OwnPanelSpeed is >0 || !(PoisonQueenRules.AppliesTo(queen.Id) || FlowerUser(queen)))continue;
            ref var panel=ref Fx(queen).Panel;
            int ceiling=BattlePanelEstimate.From(queen,catalog.Spirit(queen.Id),State.RivalGuardianStats).Speed;
            // 先沿用结算器已确认的速度界限。旧记录逐招扫描可能被中间的续段隔开。
            var bounds=State.RivalEvidence?.SpeedBounds(queen);
            int low=bounds?.Low??1,high=Math.Min(ceiling,bounds?.High??ceiling);
            for(SimEvent? last=tail;last!=null;last=last.Previous)
            {
                if(last.Round==0 || last.Round>State.Round || last.Follow || last.Move<=0 ||
                    last.Previous is not {Follow:false,Move:>0,Reading:{} read} first ||
                    first.Round!=last.Round || first.Mine==last.Mine ||
                    read.Rival!=queen.Id || read.MySpeed!=0 || read.RivalSpeed!=0 ||
                    read.Field is 6 or 7 or 9 or VioletRules.Mist)continue;
                var own=first.Mine?first:last;
                var foe=first.Mine?last:first;
                if(foe.Actor!=queen.Index || own.Target!=queen.Index || foe.Target!=own.Actor ||
                    State.MySpirits.Find(x=>x.Index==own.Actor) is not {OwnPanelSpeed:>0} pet ||
                    pet.Id!=read.Mine || !Ordinary(pet,own.Move) || !Ordinary(queen,foe.Move) ||
                    catalog.Skill((uint)own.Move) is not {} left || catalog.Skill((uint)foe.Move) is not {} right ||
                    left.Speed!=right.Speed)continue;
                // A previous priority penalty can make equal printed priorities unequal.
                bool delayed=false;
                for(var e=first.Previous;e!=null && e.Round+1>=first.Round;e=e.Previous)
                    if(e.Move==3671 && !e.Missed){delayed=true;break;}
                if(delayed)continue;
                int speed=Fx(pet).Panel.Speed;
                if(first.Mine)high=Math.Min(high,speed);
                else low=Math.Max(low,speed);
            }
            panel=panel with {Speed=low<=high?high:ceiling};
        }
        // 同面板先手时翠芽不改顺序。排除携带星临苏物的含英，避免用提速招反推速度。
        static bool Ordinary(SpiritState p,int move) =>
            p.TalentId is not (19 or 120 or 127) && p.Id is not (3159 or 3266 or 3294 or 3300) &&
            move is not (2939 or 3677 or 3940 or 3818 or 1841 or 2106 or 3225) &&
            (move!=3492 || !Carries(p,3490)) &&
            !p.SkillIds.Any(id=>id is 2315 or 2947 or 3240 or 3241 or 3269 or 3382 or 3390 or
                3634 or 3653 or 3999);
    }

    // Rebuilt from completed turns on each live snapshot. A switch, even
    // one that later returns to this same pairing, ends the observation run.
    private void ReadEvidence(SimEvent? tail)
    {
        observations=null;
        plainRaceWins=plainRaceLosses=0;
        observedGuardRace=false;
        if(tail==null) return;
        CalibrateRivalSpeed(tail);
        var now=DuelReading.Capture(State);
        var seen=new HashSet<uint>();
        observedMine=Mine.Index;
        observedRival=Rival.Index;
        for(var e=tail;e!=null;e=e.Previous)
        {
            if(e.Move<0) break;
            if(e.Move==0 || e.Follow || e.Round>State.Round || e.Round==0) continue;
            var prior=e.Previous;
            while(prior is {Follow:true} && prior.Round==e.Round)prior=prior.Previous;
            if(prior==null || prior.Round!=e.Round || prior.Move<=0 || prior.Follow || prior.Mine==e.Mine ||
                !seen.Add(e.Round)) continue;
            var mine=e.Mine?e:prior;
            var foe=e.Mine?prior:e;
            if(mine.Target!=foe.Actor || foe.Target!=mine.Actor) continue;
            if(mine.Actor!=Mine.Index || foe.Actor!=Rival.Index) continue;
            if(now is not {} cur || prior.Reading is not {} old || old.Mine!=cur.Mine || old.Rival!=cur.Rival ||
                old.MySpeed!=cur.MySpeed || old.RivalSpeed!=cur.RivalSpeed ||
                mine.Move is 3817 or 3818 or 3819 || foe.Move is 3817 or 3818 or 3819) continue;
            bool delayed=prior.Previous is { } last && last.Round+1==e.Round &&
                (last.Move==3671 || last.Previous is {Move:3671} other && other.Round==last.Round);
            if(!delayed && old.Field==cur.Field && old.Field is not (6 or 7) && PlainRace(mine.Move,foe.Move))
            {
                if(prior.Mine)plainRaceWins++;else plainRaceLosses++;
                // 两个 15 速变化招都不吃威力招的临时先手加成。
                // 只观测过一次时保留同速分支，不反推精确面板。
                if(catalog.Skill((uint)mine.Move) is {Speed:15,DamageType:3} &&
                   catalog.Skill((uint)foe.Move) is {Speed:15,DamageType:3} &&
                   !Carries(Mine,3653) && !Carries(Rival,3653)) observedGuardRace=true;
            }
            if(old.Field!=cur.Field)continue;
            observations??=new();
            var key=(mine.Move,foe.Move);
            observations.TryGetValue(key,out var known);
            int hit=known.Damage;
            if(old.Plain && cur.Plain && prior.DirectHit>0 && !prior.Missed && !prior.Critical)
            {
                int value=prior.Mine?prior.DirectHit:-prior.DirectHit;
                if(hit==0) hit=value;
                else if(Math.Sign(hit)==Math.Sign(value) && Math.Abs(value-hit)<Math.Abs(hit)*.20) hit=(hit+value)/2;
            }
            observations[key]=new(known.Orders | (prior.Mine?1:2),hit);
        }
    }

    private void CheckOrder(int a,int b,ref int diff,bool speedRace)
    {
        measuredHit=0;
        if(turn==1 && speedRace && !PoisonQueenRules.AppliesTo(Rival.Id) &&
            (ladder || Rival.Id==3307 || Mine.Id==3307) && Rival.OwnPanelSpeed is not >0 &&
            !Fx(Mine).Lucifer.Delay && !Fx(Rival).Lucifer.Delay &&
            Field is not (6 or 7) && PlainRace(a,b) &&
            (plainRaceWins==0 || plainRaceLosses==0))
        {
            if(plainRaceWins+plainRaceLosses>=2)diff=plainRaceWins>0?1:-1;
            else if(observedGuardRace && (plainRaceWins>0 && diff<0 || plainRaceLosses>0 && diff>0))diff=0;
        }
        if(turn!=1 || observations==null || Mine.Index!=observedMine || Rival.Index!=observedRival ||
            !observations.TryGetValue((a,b),out var sample)) return;
        // One unexpected order can be a speed tie. Evaluate both orders
        // instead of replacing an estimated speed with an invented number.
        bool first=Field==7?diff<0:diff>0;
        if(speedRace && diff!=0 && Rival.OwnPanelSpeed is not >0 &&
            (sample.Orders & (first?2:1))!=0) diff=0;
        if(Fx(Mine).WeakTurns==0 && Fx(Rival).WeakTurns==0) measuredHit=sample.Damage;
    }
}
