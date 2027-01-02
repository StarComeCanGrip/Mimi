using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Combat;

internal partial class ZeroSearch
{
    // One decision, one pool of legal actions. All choices face the same sampled
    // replies before we spend more of the budget on promising continuations.
    protected sealed class ReviewPlan(int[] moves,int[] legal,int horizon)
    {
        public const int Samples=12, Screen=4, Budget=24, Factor=2, ForecastBudget=128;
        public readonly int Horizon=horizon;
        public readonly int[] Moves=moves;
        public readonly int[] Legal=legal;
        public readonly int?[] Replies=new int?[Samples];
        public readonly double?[] Values=new double?[moves.Length*Samples];
        public readonly bool[] Finished=new bool[moves.Length*Samples];
        private int[] finalists=[];
        public bool Complete=>finalists.Length>=2 && finalists.All(i=>Valid(i,Samples));
        private bool Valid(int i,int count)
        {
            for(int j=0;j<count;j++)
                if(Values[i*Samples+j] is not double value || !double.IsFinite(value))return false;
            return true;
        }
        public int[] FirstBatch()=>Enumerable.Range(0,Moves.Length)
            .SelectMany(i=>Enumerable.Range(i*Samples,Screen)).ToArray();
        public int[] FinalBatch()
        {
            if(!Enumerable.Range(0,Moves.Length).All(i=>Valid(i,Screen)))return [];
            // Always keep the original recommendation as the paired control.
            finalists=Enumerable.Range(1,Moves.Length-1)
                .OrderByDescending(i=>Enumerable.Range(0,Screen).Sum(k=>Values[i*Samples+k]!.Value))
                .Take(2).Prepend(0).ToArray();
            return finalists.SelectMany(i=>Enumerable.Range(i*Samples+Screen,Samples-Screen)).ToArray();
        }
        public int Seed(int j)=>unchecked(7919*(j%Samples+1)+104729);
        public Random ForecastRandom(int j)=>new(~Seed(j));
        public int Action(int j)=>Moves[j/Samples];
        public int Reply(int j)=>Replies[j%Samples]??throw new InvalidDataException("missing reply");

        public int Decide()
        {
            // Never use a shorter or a selectively completed set for one move.
            if(!Complete)return Moves[0];
            int best=0;
            double margin=0;
            foreach(int i in finalists.Skip(1))
            {
                double sum=0,squares=0,confirmation=0;
                int terminalPairs=0,better=0;
                for(int k=0;k<Samples;k++)
                {
                    if(Finished[i*Samples+k] && Finished[k])terminalPairs++;
                    double diff=Values[i*Samples+k]!.Value-Values[k]!.Value;
                    if(diff>0)better++;
                    sum+=diff;
                    if(k>=Screen)confirmation+=diff;
                    squares+=diff*diff;
                }
                double mean=sum/Samples;
                double se=Math.Sqrt(Math.Max(0,squares/Samples-mean*mean)/(Samples-1));
                // A small or noisy swing should not override the full root search.
                // Values are on the network's [-1,1] scale, not literal win rates.
                // Estimates at the horizon share the same network bias. Even
                // consistent predictions need a larger lead than actual wins.
                bool estimated=terminalPairs<Samples/2;
                // Screening many alternatives can select an optimistic outlier.
                // Require consistent support when relying mostly on leaf estimates.
                // At the terminal score, equal results are common and informative.
                if(estimated && better<Samples-1)continue;
                double minimum=estimated ? .3 : .1;
                if(confirmation>0 && mean>Math.Max(minimum,2*se) && mean>margin){best=i;margin=mean;}
            }
            return Moves[best];
        }
    }

    // Use the same reply samples for every root move. Thereafter both sides
    // choose from the same pre-turn position without inspecting the other move.
    protected ReviewPlan FastReview(BattleSimulation actual,Node root,Network net,CancellationToken token,
        Stopwatch clock,int budget,out int[] depths,out int[] naturalTurns)
    {
        var moves=root.A.OrderByDescending(a=>a.Visits).ThenByDescending(a=>a.Sum/Math.Max(1,a.Visits))
            .Select(a=>a.Move).ToArray();
        var plan=new ReviewPlan(moves,moves,32);
        var replies=root.B.OrderByDescending(a=>a.Visits).ToArray();
        for(int k=0;k<ReviewPlan.Samples;k++)
        {
            double rank=(k+.5)*root.Visits/ReviewPlan.Samples;
            plan.Replies[k]=replies.First(a=>(rank-=a.Visits)<0).Move;
        }
        var steps=depths=new int[plan.Values.Length];
        var turns=naturalTurns=new int[plan.Values.Length];
        var options=new ParallelOptions {CancellationToken=token,MaxDegreeOfParallelism=Math.Clamp(Environment.ProcessorCount-2,1,6)};
        Run(plan.FirstBatch());
        Run(plan.FinalBatch());
        return plan;

        void Run(int[] jobs)=>Parallel.ForEach(jobs,options,j=>
        {
            if(clock.ElapsedMilliseconds>=budget)return;
            var frame=new Frame(this,actual.State);
            frame.Sim.ResetSearchFrame(actual);
            var rng=new Random(plan.Seed(j));
            int a=plan.Action(j),b=plan.Reply(j),turn=actual.SimulatedTurns;
            while(steps[j]<plan.Horizon && clock.ElapsedMilliseconds<budget)
            {
                token.ThrowIfCancellationRequested();
                frame.Play(a,b,ref turn,rng,catalog,allowUnknown:true);
                steps[j]++;
                turns[j]=frame.Sim.SimulatedTurns-actual.SimulatedTurns;
                if(frame.Sim.Unresolved || frame.Sim.AppliedPartial)return;
                if(Done(frame.Sim.State,out int score))
                {
                    plan.Values[j]=score;
                    plan.Finished[j]=true;
                    return;
                }
                var next=Expand(frame.Sim,net,null);
                if(steps[j]==plan.Horizon)
                {
                    plan.Values[j]=next.Estimate;
                    return;
                }
                a=next.A.MaxBy(x=>x.Prior)!.Move;
                b=next.B.MaxBy(x=>x.Prior)!.Move;
            }
        });
    }

    protected ReviewPlan? PlanReview(BattleSimulation sim,Node root)
    {
        var s=sim.State;
        if(root.A.Length<2 || root.Visits<DefaultVisits || root.LimitedVisits!=0 ||
           root.A.Max(a=>a.Visits)>.8*root.Visits || sim.Unresolved || sim.AppliedPartial ||
           sim.PartialMoves.Length!=0 || OutsideVocabulary(s))return null;
        // Root actions have already passed the live command bar's legality filter.
        // A negative move is a switch. Even zero-visit alternatives get screened.
        var moves=root.A.OrderByDescending(a=>a.Visits).ThenByDescending(a=>a.Sum/Math.Max(1,a.Visits))
            .Select(a=>a.Move).ToArray();
        double uncertainty=1-root.A.Max(a=>a.Visits)/(double)root.Visits;
        // The same ceiling applies to every candidate in a decision. Closer
        // races can spend more search effort, regardless of move or species.
        return new(moves,root.A.Select(a=>a.Move).ToArray(),(int)Math.Round(8+24*uncertainty));
    }

    protected sealed class ReviewLine
    {
        private readonly ReviewPlan plan;
        private readonly int index;
        private readonly Frame live;
        private readonly Random draws;
        private readonly CombatCatalog catalog;
        private int turns;
        public BattleSimulation Sim=>live.Sim;
        public bool AtHorizon=>turns==plan.Horizon;
        public Random SearchRandom()=>new(unchecked(plan.Seed(index)*397+turns*7919));
        public ReviewLine(ZeroSearch engine,BattleSimulation source,ReviewPlan plan,int index)
        {
            this.plan=plan;
            this.index=index;
            catalog=engine.catalog;
            live=new Frame(engine,source.State);
            live.Sim.ResetSearchFrame(source);
            draws=new Random(plan.Seed(index));
        }
        public bool Advance(Node? policy)
        {
            if(policy is {LimitedVisits:>0})return false;
            if(turns==plan.Horizon)
            {
                plan.Values[index]=policy!.Estimate;
                return false;
            }
            int a=policy==null?plan.Action(index):Choose(policy.A);
            int b=policy==null?plan.Reply(index):Choose(policy.B);
            int step=Sim.SimulatedTurns;
            live.Play(a,b,ref step,draws,catalog,allowUnknown:true);
            turns++;
            if(Sim.Unresolved || Sim.AppliedPartial)return false;
            if(!Done(Sim.State,out int score))return true;
            plan.Values[index]=score;
            plan.Finished[index]=true;
            return false;
        }
    }

    private int ReviewDecision(BattleSimulation actual,Node root,Network net,CancellationToken token,Stopwatch clock,int budget,out string note)
    {
        note="";
        var plan=PlanReview(actual,root);
        if(plan==null)return Choose(root.A);
        try
        {
            RunTrials(actual,net,plan,token,clock,budget);
        }
        catch(AggregateException ex) when(ex.Flatten().InnerExceptions.All(e=>e is InvalidDataException))
        {
            return Choose(root.A);
        }
        token.ThrowIfCancellationRequested();
        if(clock.ElapsedMilliseconds>=budget)
        {
            note=" · 复核超时，沿用原搜索";
            return Choose(root.A);
        }
        int move=plan.Decide();
        if(plan.Complete)
            note=$" · 残局复核 {plan.Moves.Length} 个动作，至多 {plan.Horizon} 步，选 {TwoPlyBattleSearch.Name(move,actual.State,true,catalog)} · 原搜索";
        return move;
    }

    private void RunTrials(BattleSimulation actual,Network net,ReviewPlan plan,CancellationToken token,Stopwatch clock,int budget)
    {
        var options=new ParallelOptions {CancellationToken=token,MaxDegreeOfParallelism=Math.Clamp(Environment.ProcessorCount-2,1,6)};
        // Visits also count exploratory actions. Estimate the move the other
        // player would actually select, before revealing any candidate.
        var legal=actual.LegalActions(false);
        if(legal.Length==1)Array.Fill(plan.Replies,(int?)legal[0]);
        else Parallel.For(0,plan.Replies.Length,options,j=>{
            if(clock.ElapsedMilliseconds>=budget)return;
            var forecast=Search(new Frame(this,actual.State),actual,actual.SimulatedTurns,plan.Legal,net,ReviewPlan.ForecastBudget,
                plan.ForecastRandom(j),clock,budget,cancellation:token,allowUnknown:true);
            if(forecast.LimitedVisits==0)plan.Replies[j]=Choose(forecast.B);
        });
        if(plan.Replies.Any(x=>!x.HasValue))return;
        RunBatch(plan.FirstBatch());
        RunBatch(plan.FinalBatch());
        void RunBatch(int[] jobs)=>Parallel.ForEach(jobs,options,j=>{
            if(clock.ElapsedMilliseconds>=budget)return;
            var line=new ReviewLine(this,actual,plan,j);
            var probe=new Frame(this,actual.State);
            Node? tree=null;
            while(clock.ElapsedMilliseconds<budget && line.Advance(tree))
            {
                tree=line.AtHorizon ? Expand(line.Sim,net,null) :
                    Search(probe,line.Sim,line.Sim.SimulatedTurns,null,net,ReviewPlan.Budget,line.SearchRandom(),
                        clock,budget,cancellation:token,allowUnknown:true,
                        adaptive:new AdaptiveTree(ReviewPlan.Budget,both:true,factor:ReviewPlan.Factor));
            }
        });
    }
}
