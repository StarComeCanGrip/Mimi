using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Combat;

// Only attached to the in-process provider. AdviceSession dispatches this method on a worker.
// All operations on a pushed CUDA context (including disposal) stay on that worker thread.
internal sealed record LocalBattleInput(BattleState State,CombatCatalog Catalog)
{
    internal long? DecisionOpenedAtMs { get; init; }
    internal static Task<BattleAdvice?> DecideAsync(AdviceBoard board,CancellationToken token,bool zero=false)
    {
        token.ThrowIfCancellationRequested();
        var input=board.Simulation ?? throw new AdviceFailure("本地推理缺少战斗快照");
        return Task.FromResult<BattleAdvice?>(input.Decide(board,token,zero:zero));
    }

    internal BattleAdvice Decide(AdviceBoard board,CancellationToken token,int? maxDepth=null,int nodeBudget=BattleSearch.DefaultNodes,bool zero=false)
    {
        token.ThrowIfCancellationRequested();
        if(State.Round!=board.Round || State.StartedAt!=board.BattleStart ||
            State.MyActive?.Index!=board.Mine[0].Index || State.RivalActive?.Index!=board.Rival[0].Index)
            throw new AdviceFailure("本地推理快照已变化");
        var sim=new BattleSimulation(Catalog,State,new("live",[]));
        BattleAdvice Fallback(string cause)
        {
            token.ThrowIfCancellationRequested();
            if(zero) throw new AdviceFailure(cause+"，灿灿号未出招");
            var local=board.Local ?? BattleAdvisor.Recommend(State,Catalog,board.Forecast);
            if(local!=null && board.StillLegal(board,local.Slot) &&
                AdviceActionGate.Resolve(State,local.Slot)!=null)
                return local with { Reason=$"本地推荐（{cause}） · {local.Reason}", LocalFallback=true };
            throw new AdviceFailure(cause+"，无通过复核的本地建议");
        }
        bool ppEstimated=false,enemyMaximum=false,ownMaximum=false;
        foreach(var p in sim.State.MySpirits.Concat(sim.State.RivalSpirits).Where(p=>!p.Died))
        {
            if(Catalog.Spirit(p.Id)==null || p.MaxHp==0 || p.Level==0 || !p.SkillIds.Any(id=>id!=0))
                return Fallback($"宠物资料不完整（{p.Id}）");
            for(int i=0;i<4;i++)
            {
                if(p.SkillIds[i]==0 || p.KnownPpAt(i)!=null) continue;
                byte? estimate=p.DisplayPpAt(i);
                if(estimate==null)
                {
                    var skill=Catalog.Skill(p.SkillIds[i]);
                    // Only the simulation clone can assume remaining charges. Actual
                    // root clicks must also be present on the live action bar.
                    estimate=(byte)Math.Clamp(skill?.PpMax??1,1,255);
                    if(sim.State.RivalSpirits.Contains(p)) enemyMaximum=true;
                    else ownMaximum=true;
                }
                else ppEstimated=true;
                p.SetKnownPp(i,estimate.Value);
            }
        }
        int Slot(int command)=>command<0?command:command==0?0:Array.IndexOf(State.MyActive!.SkillIds,(ushort)command)+1;
        var allowed=sim.LegalActions(true).Where(x=>Slot(x)!=0 && board.SearchLegal(board,Slot(x))).ToArray();
        if(allowed.Length==0) throw new AdviceFailure("无通过复核的模拟动作");
        string estimates=(ppEstimated?"，含估算 PP":"")+(enemyMaximum?"，敌方未知 PP 按上限估算":"")+
            (ownMaximum?"，己方未知 PP 仅推演按上限估算":"");
        if(zero)
        {
            var incomplete=sim.PartialMoves;
            try
            {
                var choice=new ZeroSearch(Catalog).Recommend(sim,allowed,token,DecisionOpenedAtMs);
                token.ThrowIfCancellationRequested();
                int selected=Slot(choice.Move);
                if(!board.SearchLegal(board,selected))throw new AdviceFailure("灿灿号行动未通过复核");
                string warning=incomplete.Length==0?"":" · 含未定效果 "+string.Join("、",incomplete);
                return new(selected,choice.Reason+estimates+warning)
                    {Searched=true,SearchNodes=choice.Visits,PartialMoves=incomplete};
            }
            catch(System.IO.InvalidDataException e)
            {
                return Fallback($"灿灿号推演未完成（{e.Message}）");
            }
        }
        SearchChoice result;
        string mode="本地cuda推理";
        try
        {
            using var gpu=new CudaSearch("PoisonTreeSearch.cu");
            result=new BattleSearch(sim,Catalog,token).Run(gpu,allowed,maxDepth,nodeBudget);
        }
        catch(Exception ex) when(ex is DllNotFoundException or EntryPointNotFoundException or BadImageFormatException ||
            ex is InvalidOperationException && ex.Message.Contains("CUDA"))
        {
            mode="本地cuda推理（CPU 回退）";
            result=new BattleSearch(sim,Catalog,token).Run(null,allowed,maxDepth,nodeBudget);
        }
        token.ThrowIfCancellationRequested();
        int slot=Slot(result.Move);
        if(!board.SearchLegal(board,slot)) throw new AdviceFailure("本地行动未通过复核");
        string reply=TwoPlyBattleSearch.Name(result.Reply,State,false,Catalog);
        string score=result.GuardValue is double g && result.OtherValue!=null?$"，开防 {g:0.#}，其他 {result.OtherValue:0.#}，综合 {result.Value:0.#}":"";
        var partial=sim.PartialMoves;
        string probe="";
        if(sim.NeedsProbe)
        {
            // Compare the same two-ply horizon under both limits. No probability
            // or damage distribution can be inferred from a missing coefficient.
            var low=new BattleSearch(sim,Catalog,token).Run(null,allowed,2);
            var extreme=sim.Fork();
            extreme.ProbeMaximum=true;
            var high=new BattleSearch(extreme,Catalog,token).Run(null,allowed,2);
            probe="，缺数值按最小变化推演，两回合改按满幅变化时"+
                (low.Move==high.Move?"首选相同":"首选变化为"+TwoPlyBattleSearch.Name(high.Move,State,true,Catalog));
        }
        string note=partial.Length==0?"":" · 含未定效果 "+string.Join("、",partial);
        string metric=partial.Length==0?"保底":"已知效果估分";
        note+=sim.VeilNote();
        if(sim.ObservedPairs>0) note+=$" · 本次对位已观察{sim.ObservedPairs}组出招";
        string reason=$"{mode} · {(partial.Length>0?"最多":"")}{result.Depth} 回合{(result.Limited?"（已限制深度）":"")} · 估计最坏回应 {reply}，{metric} {result.Floor:0.#}{score}"+
            estimates+probe+note;
        return new(slot,reason){Searched=true,SearchDepth=result.Depth,SearchNodes=result.Nodes,PartialMoves=partial};
    }
}
