using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Combat;

internal sealed record SearchChoice(int Move,int Reply,int Depth,double Floor,double? GuardValue,
    double Value,int Nodes,bool Limited=false,double? OtherValue=null);

// The opponent can play any legal reply. On an unprotected opening, also measure
// what each of our actions earns specifically against protective moves.
internal sealed class BattleSearch(BattleSimulation initial,CombatCatalog catalog,CancellationToken token)
{
    internal const double GuardWeight=.75;
    internal const int LiveDepth=8;
    internal const int DefaultNodes=TimeBudgetMs*1000;
    // Independent full copies and serial traversal for offline parity checks.
    internal bool Reference { get; init; }
    // Leave 1.5 seconds of the linked advice window for dispatch and revalidation.
    internal const int TimeBudgetMs=15_000;
    private int nodes,limit;
    private BattleSearch? coordinator;
    private readonly int workers=Math.Clamp(Environment.ProcessorCount/2,1,8);
    private BattleSearch Worker()
    {
        var worker=new BattleSearch(initial,catalog,token){coordinator=this};
        Array.Copy(firstMoves,worker.firstMoves,firstMoves.Length);
        return worker;
    }

    private void Split(int count,Action<int,BattleSearch> job)
    {
        var options=new ParallelOptions { CancellationToken=token,MaxDegreeOfParallelism=workers };
        try { Parallel.For(0,count,options,i=>job(i,Worker())); }
        catch(AggregateException ex) when(ex.Flatten().InnerExceptions.All(e=>e is BudgetReached or OperationCanceledException))
        {
            token.ThrowIfCancellationRequested();
            throw new BudgetReached();
        }
    }
    private readonly BattleSimulation?[] frames=new BattleSimulation?[2*LiveDepth+2];
    private BattleSimulation Frame(BattleSimulation state,int depth)
    {
        // Replacements do not consume a turn and need their own frame.
        int index=depth*2+(state.State.MyActive!.Died || state.State.RivalActive!.Died?1:0);
        if(Reference || index>=frames.Length) return state.Fork();
        if(frames[index] is not {} frame) return frames[index]=state.Fork();
        frame.ResetSearchFrame(state);
        return frame;
    }
    // Order replies by the last useful move in this exact active matchup
    // at this depth. Never reuse scores from a different board.
    private readonly int[,,,] firstMoves=new int[2,2*LiveDepth,7,7];
    private static void First(int[] moves,int preferred)
    {
        int index=Array.IndexOf(moves,preferred);
        if(index>0) (moves[0],moves[index])=(moves[index],moves[0]);
    }
    private readonly Stopwatch clock=Stopwatch.StartNew();
    private sealed class BudgetReached : Exception { }

    internal static bool OpeningGuard(BattleState state,CombatCatalog catalog,int move)
    {
        if(state.Round!=0 || state.MyActive!.Died || state.RivalActive is not {Died:false} p ||
            move<=0 || p.Guards.Any(g=>g.Active && g.Scope=="AllAbnormal") ||
            (p.ImmuneStatus&0x8000)!=0 || catalog.Skill((uint)move) is not {} skill) return false;
        return AdviceGuard.For(p,skill,state.Weather.ActiveId) is {Conditional:false,Scope:"AllAbnormal",Turns:>=3};
    }

    // Opening guard and all other commands form disjoint groups.
    internal static double Combine(double? other,double? guard,double weight=GuardWeight)
    {
        if(guard==null) return other!.Value;
        if(other==null) return guard.Value;
        return other.Value*(1-weight)+weight*guard.Value;
    }

    // Only the optional live iterations use this forecast. A hard budget
    // still protects against a sudden increase in ties or replacements.
    internal static bool CanDeepen(int previousNodes,int layerNodes,double layerMs,
        int nodesLeft,double msLeft,int growthCap=12,bool firstParallelLayer=false)
    {
        // Pruning varies between odd and even depths. Avoid extrapolating
        // one expensive layer indefinitely when the next one may prune well.
        double growth=Math.Clamp((double)layerNodes/Math.Max(1,previousNodes),2,growthCap);
        double projected=layerNodes*growth;
        // Starting workers can dominate a short first parallel layer.
        // With ample node headroom, discount that one timing sample only.
        double timeGrowth=firstParallelLayer && projected<=nodesLeft*.75 ? Math.Min(growth,4) : growth;
        return projected<=nodesLeft && layerMs*timeGrowth<=msLeft;
    }

    internal SearchChoice Run(CudaSearch? gpu,int[] allowed,int? maxDepth=null,int nodeBudget=DefaultNodes)
    {
        var start=TwoPlyBattleSearch.Search(initial,catalog,gpu,token,allowed);
        if(gpu!=null && (maxDepth??LiveDepth)>2) initial.PrepareExposure(gpu);
        var replies=initial.LegalActions(false);
        var guards=replies.Select(x=>OpeningGuard(initial.State,catalog,x)).ToArray();
        var cols=Enumerable.Range(0,replies.Length).ToArray();
        var rows=Enumerable.Range(0,start.Commands.Length).Select(i=>
        {
            int worst=cols.MinBy(j=>start.Opening[i,j]);
            double floor=start.Opening[i,worst];
            double? guard=cols.Where(j=>guards[j]).Select(j=>(double?)start.Opening[i,j]).Min();
            double? other=cols.Where(j=>!guards[j]).Select(j=>(double?)start.Opening[i,j]).Min();
            return new SearchChoice(start.Commands[i],replies[worst],2,floor,guard,Combine(other,guard),start.EvaluatedLeaves,OtherValue:other);
        }).OrderByDescending(r=>r.Value).ThenByDescending(r=>r.Floor).ToArray();
        var best=rows[0];
        var preferred=rows.ToDictionary(r=>r.Move,r=>r.Reply);
        double basis=initial.Score();
        nodes=start.EvaluatedLeaves;
        limit=nodes+nodeBudget;
        int previousNodes=0;
        bool usedParallel=false;
        int target=maxDepth??LiveDepth;
        for(int depth=3;depth<=target;depth++)
        {
            int startNodes=nodes;
            double startMs=clock.Elapsed.TotalMilliseconds;
            var ordered=rows.OrderByDescending(x=>x.Move==best.Move).ToArray();
            var results=new SearchChoice[ordered.Length];
            bool parallel=!Reference && workers>1 && (depth>=5 || depth==4 && previousNodes>=20000);
            SearchChoice Row(BattleSearch worker,SearchChoice row,SearchChoice? incumbent)
            {
                double? guard=null,other=null;
                int reply=0;
                double worst=double.PositiveInfinity;
                var order=cols.OrderByDescending(j=>guards[j]).ThenByDescending(j=>replies[j]==preferred[row.Move]).ToArray();
                void Record(int j,double value)
                {
                    if(guards[j]) guard=Math.Min(guard??double.PositiveInfinity,value);
                    else other=Math.Min(other??double.PositiveInfinity,value);
                    if(value<worst){worst=value;reply=replies[j];}
                }
                for(int k=0;k<order.Length;k++)
                {
                    int j=order[k];
                    // Resolve one reply exactly, then use its bound to split
                    // the remaining replies of the principal move.
                    if(parallel && incumbent==null && k==1 && order.Length>=3 && !guards[order[0]])
                    {
                        var scores=new double[order.Length-1];
                        double upper=worst+basis;
                        Split(scores.Length,(i,w)=>scores[i]=w.Pair(initial,row.Move,replies[order[i+1]],
                            depth,double.NegativeInfinity,upper)-basis);
                        for(int i=0;i<scores.Length;i++) Record(order[i+1],scores[i]);
                        break;
                    }
                    double alpha=incumbent==null || guards[j] ? double.NegativeInfinity :
                        guard.HasValue ? (incumbent.Value-GuardWeight*guard.Value)/(1-GuardWeight) : incumbent.Value;
                    double beta=(guards[j]?guard:other)??double.PositiveInfinity;
                    if(beta<=alpha) break;
                    Record(j,worker.Pair(initial,row.Move,replies[j],depth,alpha+basis,beta+basis)-basis);
                }
                return new(row.Move,reply,depth,worst,guard,Combine(other,guard),0,OtherValue:other);
            }
            try
            {
                // Every worker owns its frames and ordering hints. Only the
                // immutable root, cutoff and decision-wide budget are shared.
                results[0]=Row(this,ordered[0],null);
                if(parallel && ordered.Length>=3)
                    Split(ordered.Length-1,(i,worker)=>results[i+1]=Row(worker,ordered[i+1],results[0]));
                else
                {
                    var incumbent=results[0];
                    for(int i=1;i<ordered.Length;i++)
                    {
                        results[i]=Row(this,ordered[i],incumbent);
                        if(results[i].Value>incumbent.Value+1e-7) incumbent=results[i];
                    }
                }
            }
            catch(BudgetReached) { return best with {Limited=true,Nodes=nodes}; }
            // Merge in the original order so scheduling never breaks ties.
            best=results[0];
            foreach(var result in results)
            {
                preferred[result.Move]=result.Reply;
                if(result.Value>best.Value+1e-7) best=result;
            }
            best=best with {Nodes=nodes};
            int layerNodes=nodes-startNodes;
            double elapsed=clock.Elapsed.TotalMilliseconds;
            if(maxDepth==null && depth>=4 && depth<target &&
                !CanDeepen(previousNodes,layerNodes,(elapsed-startMs)/(depth==4 && !parallel && !Reference ? Math.Clamp(workers/2,1,4):1),
                    limit-nodes,TimeBudgetMs-elapsed,depth==4?6:12,depth>=5 && parallel && !usedParallel))
                return best with {Limited=true};
            usedParallel|=parallel;
            previousNodes=layerNodes;
        }
        return best;
    }

    private double Pair(BattleSimulation state,int a,int b,int depth,double alpha,double beta)
    {
        BattleSimulation Step(bool first,out bool played,int refund=0)
        {
            token.ThrowIfCancellationRequested();
            var budget=coordinator??this;
            int visited=Interlocked.Increment(ref budget.nodes);
            if(visited>budget.limit || visited%128==0 && budget.clock.ElapsedMilliseconds>=(budget.Reference?60000:TimeBudgetMs))
                throw new BudgetReached();
            var child=Frame(state,depth);
            child.WinTie=first;
            child.RefundCase=refund;
            played=child.Advance(a,b);
            return child;
        }
        var branch=Step(true,out bool played);
        int left=played?depth-1:depth;
        // Tie and refund siblings reuse this frame after each subtree.
        int refundMask=branch.RefundMask;
        // A demon roll may create or remove a tie. Average the two orders
        // within the same draw, then compare the adverse draws.
        double Outcome(BattleSimulation child,int draw,double upper)
        {
            if(!child.Tied) return Evaluate(child,left,alpha,upper);
            double first=Evaluate(child,left,double.NegativeInfinity,double.PositiveInfinity);
            // The tie is the mean of two scores. Once the first is exact,
            // the second can use the equivalent bounds on that mean.
            double second=Evaluate(Step(false,out _,draw),left,2*alpha-first,2*upper-first);
            return (first+second)/2;
        }
        double worst=Outcome(branch,0,beta);
        for(int draw=refundMask;draw>0 && worst>alpha;draw=(draw-1)&refundMask)
            worst=Math.Min(worst,Outcome(Step(true,out _,draw),draw,Math.Min(worst,beta)));
        return worst;
    }

    private double Evaluate(BattleSimulation state,int depth,double alpha,double beta)
    {
        if(depth==0 || state.Unresolved || !state.State.MySpirits.Exists(static p=>!p.Died) || !state.State.RivalSpirits.Exists(static p=>!p.Died))
            return state.Score();
        var mine=state.LegalActions(true);
        var rival=state.LegalActions(false);
        double best=double.NegativeInfinity;
        int level=Math.Min(firstMoves.GetLength(1)-1,depth*2+(state.State.MyActive!.Died || state.State.RivalActive!.Died?1:0));
        ref int own=ref firstMoves[0,level,state.State.MyActiveIndex,state.State.RivalActiveIndex];
        ref int enemy=ref firstMoves[1,level,state.State.MyActiveIndex,state.State.RivalActiveIndex];
        First(mine,own);
        foreach(int a in mine)
        {
            First(rival,enemy);
            double worst=double.PositiveInfinity;
            foreach(int b in rival)
            {
                worst=Math.Min(worst,Pair(state,a,b,depth,alpha,Math.Min(beta,worst)));
                if(worst<=alpha) {enemy=b;break;}
            }
            if(worst>best) { best=worst;own=a; }
            if(best>=beta) break;
            alpha=Math.Max(alpha,best);
        }
        return best;
    }
}
