using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Threading;
using System.Diagnostics;

namespace MxClient.Core.Combat;

internal partial class ZeroSearch
{
    protected sealed class Arm(int move,int key)
    {
        public readonly int Move=move,Key=key;
        public double Prior,Sum;
        public int Visits;
    }
    protected sealed class Node(Arm[] a,Arm[] b,double estimate)
    {
        public readonly Arm[] A=a,B=b;
        public readonly double Estimate=estimate;
        public int Visits,LimitedVisits;
        public Dictionary<(int,int,long,int,int,int),Node>? Next;
    }
    private Node Expand(BattleSimulation sim,Network? net,int[]? legal)
    {
        var s=sim.State;
        double neural=0;
        Arm[] Policy(bool mine,int[] moves)
        {
            Span<float> logits=stackalloc float[Actions+1];
            logits.Clear();
            if(net!=null) neural+=(mine?.5:-.5)*PredictValue(s,mine,net,logits,simulation:sim);
            return PolicyArms(s,mine,moves,logits);
        }
        var a=Policy(true,legal??sim.LegalActions(true));
        var b=Policy(false,sim.LegalActions(false));
        // Before the first self-play generation the policy is uniform and value is zero.
        return new(a,b,neural);
    }
    protected Arm[] PolicyArms(BattleState s,bool mine,int[] moves,ReadOnlySpan<float> logits)
    {
        var arms=new Arm[moves.Length];
        double peak=double.NegativeInfinity;
        for(int i=0;i<moves.Length;i++)
        {
            var arm=arms[i]=new Arm(moves[i],Key(s,mine,moves[i]));
            peak=Math.Max(peak,logits[arm.Key]);
        }
        double total=0;
        foreach(var arm in arms) total+=arm.Prior=Math.Exp(logits[arm.Key]-peak);
        foreach(var arm in arms) arm.Prior/=total;
        return arms;
    }
    private static void ExploreRoot(Arm[] arms,Random rng)
    {
        if(arms.Length<2) return;
        // Independent exponentials normalized together give Dirichlet(1,...,1).
        Span<double> noise=stackalloc double[arms.Length];
        double total=0;
        for(int i=0;i<arms.Length;i++) total+=noise[i]=-Math.Log(1-rng.NextDouble());
        if(total>0)
            for(int i=0;i<arms.Length;i++) arms[i].Prior=.75*arms[i].Prior+.25*noise[i]/total;
    }
    protected static Arm Pick(Arm[] arms,int visits,Random rng)
    {
        double best=double.NegativeInfinity,scale=1.65*Math.Sqrt(1+visits);
        Arm? pick=null;
        int ties=0;
        foreach(var arm in arms)
        {
            double q=arm.Visits==0?0:arm.Sum/arm.Visits;
            double score=q+scale*arm.Prior/(1+arm.Visits);
            if(score>best) {best=score;pick=arm;ties=1;}
            else if(score==best && rng.Next(++ties)==0) pick=arm;
        }
        return pick!;
    }
    // Keep chance outcomes separate. The search frame has its own draw arrays and never
    // receives the episode's future draws. A free replacement does not consume a draw.
    protected sealed class Frame
    {
        private readonly List<int> A=[],B=[];
        public readonly BattleSimulation Sim;
        public RandomTurn? LastRandom {get;private set;}
        private readonly bool needsSkillRoll;
        public sealed record RandomTurn(int NaturalTurn,int MineDraw,int RivalDraw,bool MineWinsTie,int RefundCase,
            int? ExpelRoll=null,int? SkillRoll=null,BattleSimulation.PowerRolls? PowerDraw=null);
        public Frame(ZeroSearch app,BattleState s)
        {
            Sim=app.Create(s,new("live",[],MineDraws:A,RivalDraws:B));
            needsSkillRoll=s.Weather.ActiveId==VioletRules.Mist || s.MySpirits.Concat(s.RivalSpirits).Any(p=>p.TalentId==53 ||
                BattleSimulation.HasDragonflyStorage(p) || p.Id==3443 || p.SkillIds.Contains((ushort)3654) ||
                p.SkillIds.Any(id=>id is 1459 or 3196 or 3197 or 3204 or 3268 or 363 or 550 or 591 or 2355 or 2357 or 2397 or 3642 ||
                    id>0 && app.catalog.Skill(id)?.Property==4));
        }
        public void Roll(int round,Random rng,bool searching=false)
        {
            while(A.Count<=round){A.Add(0);B.Add(0);}
            A[round]=rng.Next(4);
            B[round]=rng.Next(4);
            Sim.WinTie=rng.Next(2)==1;
            // Split one uniform draw so unrelated moves keep the same RNG stream.
            const int outcomes=BattleSimulation.ExpelRange*BattleSimulation.ExpelRange;
            int draw=rng.Next(256*outcomes);
            Sim.RefundCase=draw/outcomes;
            Sim.ExpelRoll=draw%outcomes;
            if(needsSkillRoll || Sim.State.Weather.ActiveId==VioletRules.Mist)Sim.SkillRoll=rng.Next(400*400);
            // Self-play and the human arena sample the full interval. In the tree
            // use Simpson weights 1:4:1 to retain its mean and variance without
            // creating a different child for every floating-point sample.
            double PowerSample()=>searching ? rng.Next(6) switch {0=>0,5=>1,_=>.5} : rng.NextDouble();
            Sim.PowerDraw=new(PowerSample(),PowerSample());
            LastRandom=new(round,A[round],B[round],Sim.WinTie.Value,Sim.RefundCase,Sim.ExpelRoll,Sim.SkillRoll,Sim.PowerDraw);
        }
        public long Play(int a,int b,ref int round,Random rng,CombatCatalog catalog,bool allowUnknown=false,bool searching=false)
        {
            // A fork can already have played several turns. Draw() indexes by the
            // simulation's own turn counter, so use that same slot for the chance key.
            round=Sim.SimulatedTurns;
            if(Sim.State.MyActive!.Died || Sim.State.RivalActive!.Died)
            {
                LastRandom=null;
                Sim.Advance(a,b);
                return 0;
            }
            Roll(round,rng,searching);
            int Outcome(SpiritState p,int move,int draw)
            {
                if(move is 1486 or 2373) return draw&1;
                if(move<=0 || !BloodRules.HasAwakenedTalent(p,120)) return 0;
                return catalog.Skill((uint)move)?.Property switch {16=>draw&1,17=>draw,_=>0};
            }
            int key=Outcome(Sim.State.MyActive!,a,A[round])+4*Outcome(Sim.State.RivalActive!,b,B[round]);
            if(!Sim.Advance(a,b)) return 0;
            round++;
            if(Sim.Unresolved && !allowUnknown) throw new InvalidDataException($"技能组合 {a}/{b} 结算未确定");
            // A different forced lead has different legal skills. Never reuse
            // a search child built for the other replacement.
            long chance=key | (Sim.RefundCase & Sim.RefundMask & 240) | (Sim.Tied && Sim.WinTie==true?256:0)
                | (Sim.State.MyActiveIndex<<9) | (Sim.State.RivalActiveIndex<<12) | (Sim.LeagueChance<<15);
            chance|=(long)Sim.ArenaChance<<36;
            if(searching && Sim.PowerDraw is {} draw)
            {
                if((Sim.PowerSides&1)!=0)chance|=(long)(2*draw.Mine)<<32;
                if((Sim.PowerSides&2)!=0)chance|=(long)(2*draw.Rival)<<34;
            }
            return chance;
        }
    }
    protected static (int,int,long,int,int,int) ChildKey(Frame frame,int a,int b,long chance)
    {
        // A 1 HP difference can change the next action into a mandatory replacement.
        var state=frame.Sim.State;
        int outcome=(state.MyActive!.Died?1:0)|(state.RivalActive!.Died?2:0);
        outcome|=frame.Sim.DragonflyStageRolls<<12;
        outcome|=frame.Sim.ChaiKeRolls<<18;
        outcome|=frame.Sim.RevealRolls<<22;
        if(frame.LastRandom?.SkillRoll is int seed)
        {
            if(a==1459)outcome|=(seed%31)<<2;
            if(b==1459)outcome|=(seed/31%31)<<7;
        }
        return (a,b,chance,outcome,frame.Sim.SearchAvailability(true),frame.Sim.SearchAvailability(false));
    }
    protected const int SearchDepth=12;
    protected Node Search(Frame frame,BattleSimulation actual,int round,int[]? legal,Network? net,
        int visits,Random rng,Stopwatch? clock=null,int milliseconds=14900,CancellationToken cancellation=default,
        bool allowUnknown=false,bool selfPlay=false)
    {
        var sim=frame.Sim;
        var root=Expand(actual,net,legal);
        if(selfPlay)
        {
            ExploreRoot(root.A,rng);
            ExploreRoot(root.B,rng);
        }
        for(int i=0;i<visits;i++)
        {
            cancellation.ThrowIfCancellationRequested();
            if(i>=Math.Max(root.A.Length,root.B.Length) && clock?.ElapsedMilliseconds>=milliseconds) break;
            sim.ResetSearchFrame(actual);
            Visit(root,round,0);
        }
        return root;

        double Visit(Node node,int step,int depth)
        {
            // Both players select independently, before either action is revealed.
            var a=Pick(node.A,node.Visits,rng);
            var b=Pick(node.B,node.Visits,rng);
            long chance=frame.Play(a.Move,b.Move,ref step,rng,catalog,allowUnknown,searching:true);
            double result;
            // Never expand a speculative future or treat a missing move as a pass.
            // Stop at incomplete transitions. Only the network evaluates a nonterminal leaf.
            if(allowUnknown && (sim.Unresolved || sim.AppliedPartial))
            {
                root.LimitedVisits++;
                result=sim.Unresolved || net==null ? node.Estimate : Expand(sim,net,null).Estimate;
            }
            else if(Done(sim.State,out int score)) result=score;
            else
            {
                node.Next??=new();
                var key=ChildKey(frame,a.Move,b.Move,chance);
                if(!node.Next.TryGetValue(key,out var child))
                {
                    child=Expand(sim,net,null);
                    node.Next.Add(key,child);
                    result=child.Estimate;
                }
                else result=depth>=SearchDepth-1?child.Estimate:Visit(child,step,depth+1);
            }
            a.Sum+=result; b.Sum-=result;
            a.Visits++; b.Visits++; node.Visits++;
            return result;
        }
    }
    protected static int Choose(Arm[] arms,Random? explore=null)
    {
        if(explore==null) return arms.OrderByDescending(a=>a.Visits)
            .ThenByDescending(a=>a.Sum/Math.Max(1,a.Visits)).First().Move;
        double r=explore.NextDouble()*arms.Sum(a=>a.Visits*a.Visits);
        foreach(var a in arms) if((r-=a.Visits*a.Visits)<0) return a.Move;
        return arms[^1].Move;
    }
}
