using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

// A snapshot shares completed observations. Search branches never append to this list.
internal sealed record RivalPanelEvidence(RivalPanelEvidence? Previous,uint Round,int Slot,uint Species,
    int Stat,int Low,int High,int Center)
{
    internal readonly record struct Fit(int Value,int Low,int High,int Count,int Total)
    {
        internal bool Ready => Count>=2 && Count*2>Total;
    }

    internal Fit Estimate(SpiritState pet,int stat)
    {
        var samples=new List<RivalPanelEvidence>();
        for(var x=this;x!=null;x=x.Previous)
            if(x.Slot==pet.Index && x.Species==pet.Id && x.Stat==stat)samples.Add(x);
        if(samples.Count==0)return default;
        // Prefer the largest consistent group, so one spurious hit cannot poison the entire match.
        samples.Sort((a,b)=>a.Center.CompareTo(b.Center));
        int median=samples[samples.Count/2].Center;
        int best=median,support=0;
        foreach(var x in samples)
        {
            int point=Math.Clamp(median,x.Low,x.High);
            int votes=samples.Count(y=>y.Low<=point && point<=y.High);
            if(votes>support || votes==support && Math.Abs(point-median)<Math.Abs(best-median))
                (best,support)=(point,votes);
        }
        int total=samples.Count;
        samples.RemoveAll(x=>x.Low>best || x.High<best);
        int low=samples.Max(x=>x.Low),high=samples.Min(x=>x.High),n=samples.Count;
        // Under bounded random rolls, the intersection is the identifiable interval.
        return new(low+(high-low)/2,low,high,n,total);
    }

    internal static bool Unknown(SpiritState pet,int stat)=>(stat switch {
        0=>pet.OwnStats?.Attack??pet.OwnPanelEvidence?.Attack,1=>pet.OwnStats?.Defense,
        2=>pet.OwnStats?.MagicAttack,_=>pet.OwnStats?.MagicDefense}) is not >0;

    internal BattlePanelEstimate Apply(SpiritState pet,BattlePanelEstimate panel)
    {
        int Use(int stat)=>Unknown(pet,stat) && Estimate(pet,stat) is {Ready:true} fit?fit.Value:panel[stat];
        int speed=panel.Speed;
        if(pet.OwnPanelSpeed is not >0 && SpeedBounds(pet) is {} bounds)
            speed=Math.Clamp(speed,bounds.Low,bounds.High);
        return panel with {Attack=Use(0),Defense=Use(1),Magic=Use(2),Resist=Use(3),Speed=speed};
    }

    // 同先手实战只给出上下界，保留同速可能。冲突时沿用原面板。
    internal (int Low,int High)? SpeedBounds(SpiritState pet)
    {
        int low=1,high=int.MaxValue;
        for(var e=this;e!=null;e=e.Previous)
            if(e.Stat==4 && e.Slot==pet.Index && e.Species==pet.Id)
            {
                low=Math.Max(low,e.Low);
                high=Math.Min(high,e.High);
            }
        return low>high || low==1 && high==int.MaxValue?null:(low,high);
    }

    internal static string Describe(SpiritState pet,RivalPanelEvidence? evidence,bool missingOwn=false)
    {
        string[] names=["物攻","物防","魔攻","魔防"];
        var parts=new List<string>();
        if(pet.OwnPanelSpeed is not >0 && evidence?.SpeedBounds(pet) is {} s)
            parts.Add(s.Low==1?$"速度≤{s.High}":s.High==int.MaxValue?$"速度≥{s.Low}":$"速度{s.Low}–{s.High}");
        for(int i=0;i<4;i++)
        {
            if(!Unknown(pet,i) || evidence?.Estimate(pet,i) is not {Count:>0} fit)continue;
            string support=fit.Count==fit.Total?$"{fit.Count}次":$"{fit.Count}/{fit.Total}次";
            parts.Add(fit.Ready?$"{names[i]}约{fit.Value}（{fit.Low}–{fit.High}，{support}）":
                fit.Total==1?$"{names[i]}待确认（{fit.Low}–{fit.High}，1次）":
                $"{names[i]}待确认（{support}一致）");
        }
        if(parts.Count>0)return "伤害反推 · "+string.Join(" · ",parts);
        return missingOwn?"伤害反推 · 缺少我方面板":"伤害反推 · 暂无有效伤害样本";
    }
}

internal sealed partial class BattleSimulation
{
    // Called once after settlement. No comparison uses the observed damage as a simulated hit.
    internal static RivalPanelEvidence? LearnRivalPanel(CombatCatalog catalog,BattleState opening,
        SimEvent? tail,uint round)
    {
        var evidence=opening.RivalEvidence;
        if(round==0 || evidence?.Round>=round || opening.MyActive is not {Died:false,OwnStats:{} known} mine ||
            opening.RivalActive is not {Died:false} rival)return evidence;
        var casts=new List<SimEvent>();
        for(var e=tail;e!=null && e.Round==round;e=e.Previous)
        {
            if(e.Move<0)return evidence;
            if(e.Move>0 && !e.PassiveEffect)casts.Add(e);
        }
        casts.Reverse();
        var act=casts.Where(e=>!e.Follow).ToArray();
        if(act.Length!=2 || act[0].Mine==act[1].Mine || act.Any(e=>e.Missed ||
            e.Actor!=(e.Mine?mine:rival).Index || e.Target!=(e.Mine?rival:mine).Index ||
            !Carries(e.Mine?mine:rival,(ushort)e.Move)))return evidence;
        var a=act[0].Mine?act[0]:act[1];
        var b=act[0].Mine?act[1]:act[0];
        var line=new SimLine("已结算伤害反推",[],CriticalMine:a.Critical?[1]:null,CriticalRival:b.Critical?[1]:null){
            RecordedAccuracy=true,ReplayFirst=act[0].Mine,
            FollowRolls=casts.Where(x=>x.Follow).Select(x=>new SimLine.FollowRoll(1,x.Mine,(uint)x.Move,x.Critical,x.Missed)).ToArray()};
        BattleSimulation? root=null;
        // 只用已结算的主动招。用出招前的状态计算实际先手（包括萦空咏叹和魔能），
        // 不把强制先手、场地变速、不同速度等级或未测得的我方速度当作面板证据。
        if(mine.OwnPanelSpeed is >0 && rival.OwnPanelSpeed is not >0 && !act.Any(e=>e.Critical) &&
            opening.ForcedMineFirst==null && opening.Weather.ActiveId is not (6 or 7 or 9 or 15 or 17) &&
            mine.Stages[4]==0 && rival.Stages[4]==0 && !BindRules.Active(mine) && !BindRules.Active(rival) &&
            mine.Id is not (3300 or 3266) && rival.Id is not (3300 or 3266) &&
            !PoisonQueenRules.AppliesTo(rival.Id) &&
            catalog.Skill((uint)a.Move) is {} mineMove && catalog.Skill((uint)b.Move) is {} rivalMove &&
            Math.Abs(mineMove.Speed-rivalMove.Speed)<=1)
        {
            try
            {
                root=new BattleSimulation(catalog,opening,line);
                root.FillUnknownPp();
                // 只有翠芽续段且基础先手恰好低1时才改变出招顺序。携带翠芽不妨碍同速取证。
                int delta=mineMove.Speed-rivalMove.Speed;
                bool forcedSprout=delta==-1 && a.Move!=3491 && root.Fx(root.Mine) is {RepeatId:3491,RepeatLeft:>0}
                    || delta==1 && b.Move!=3491 && root.Fx(root.Rival) is {RepeatId:3491,RepeatLeft:>0};
                int speed=root.Speed(root.Mine);
                if(!forcedSprout && speed>0 && root.Speed(root.Rival)==root.Fx(root.Rival).Panel.Speed &&
                    root.Initiative(true,a.Move)==root.Initiative(false,b.Move) &&
                    root.JanStoneTieFirst(root.Mine)==root.JanStoneTieFirst(root.Rival))
                    evidence=new(evidence,round,rival.Index,rival.Id,4,act[0].Mine?1:speed,
                        act[0].Mine?speed:int.MaxValue,speed);
            }
            catch(Exception error) when(error is ArgumentException or InvalidOperationException or OverflowException)
            {
                System.Diagnostics.Debug.WriteLine(error.Message);
                root=null;
            }
        }
        var sampled=0;
        foreach(var hit in casts)
        {
            bool soul=hit.Move==3641 && !hit.Follow;
            int observed=hit.PanelHit>0?hit.PanelHit:hit.DirectHit;
            if(hit.Critical || hit.Missed || observed<25 || hit.PanelHit==0 && hit.TargetDamageHits is >1 ||
                (hit.Facts & (SimEvent.HitFacts.Knockout|SimEvent.HitFacts.Rebirth))!=0 || (hit.Mine?rival:mine).Shield>0 ||
                hit.Actor!=(hit.Mine?mine:rival).Index || hit.Target!=(hit.Mine?rival:mine).Index ||
                casts.Count(x=>x.Mine==hit.Mine && x.Move==hit.Move)!=1 ||
                catalog.Skill((uint)hit.Move) is not {} skill ||
                !soul && skill.DamageType is not (1 or 2))continue;
            int stat=(skill.DamageType==1?0:2)+(hit.Mine?1:0);
            if((sampled&(1<<stat))!=0 || !RivalPanelEvidence.Unknown(rival,stat) || (stat switch {
                0=>known.Defense,1=>known.Attack,2=>known.MagicDefense,_=>known.MagicAttack}) is not >0)continue;
            try
            {
                if(root==null)
                {
                    root=new BattleSimulation(catalog,opening,line);
                    root.FillUnknownPp();
                }
                int baseline=BattlePanelEstimate.From(rival,catalog.Spirit(rival.Id),opening.RivalGuardianStats)[stat];
                if(baseline<=0)continue;
                int damage=0,count=0;
                var probes=new BattleSimulation?[3];
                int Predict(int value,double roll)
                {
                    damage=count=0;
                    var probe=probes[(int)(roll*2)]??=new BattleSimulation(root,line with {Roll=roll,
                        ObserveSoulHit=soul?(own,n)=>{if(own==hit.Mine){damage=n;count++;}}:null,
                        ObservePower=(own,id,n)=>{
                        if(own==hit.Mine && id==hit.Move){damage=n;count++;}
                    }});
                    probe.ResetSearchFrame(root);
                    ref var p=ref probe.Fx(probe.Rival).Panel;
                    p=stat switch {0=>p with {Attack=value},1=>p with {Defense=value},
                        2=>p with {Magic=value},_=>p with {Resist=value}};
                    probe.Advance(a.Move,b.Move);
                    return count==1 && !probe.Unresolved && !probe.AppliedPartial?damage:-1;
                }
                // Allow a complete roll interval even when the default build guesses the wrong nature or effort.
                int min=Math.Max(1,baseline/2),max=baseline+Math.Max(180,baseline/2);
                // Attack is increasing, defense decreasing. Search in order of increasing damage.
                int Panel(int i)=>hit.Mine?max-i:min+i;
                int end=max-min;
                int lower=Predict(Panel(0),1);
                if(lower<=0 || lower>=observed ||
                    Predict(Panel(end),0)<=observed)continue;
                int Boundary(double roll,int threshold)
                {
                    int low=0,high=end;
                    while(low<high)
                    {
                        int mid=(low+high)/2;
                        int n=Predict(Panel(mid),roll);
                        if(n<1)return -1;
                        if(n<threshold)low=mid+1;else high=mid;
                    }
                    return low;
                }
                int left=Boundary(1,observed),right=Boundary(0,observed+1)-1,center=Boundary(.5,observed);
                if(left<1 || right<left || right>=end || center<0)continue;
                int x=Panel(left),y=Panel(right);
                evidence=new(evidence,round,rival.Index,rival.Id,stat,Math.Min(x,y),Math.Max(x,y),Panel(Math.Clamp(center,left,right)));
                sampled|=1<<stat;
            }
            catch(Exception error) when(error is ArgumentException or InvalidOperationException or OverflowException)
            {
                // Incomplete PP or an unsupported replay must not interrupt live settlement.
                System.Diagnostics.Debug.WriteLine(error.Message);
            }
        }
        return evidence;
    }
}
