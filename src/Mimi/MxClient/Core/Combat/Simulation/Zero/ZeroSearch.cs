using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;

namespace MxClient.Core.Combat;

// The training labels are +1 / 0 / -1. A draw therefore contributes half a win.
internal readonly record struct BattleWinEstimate(double Probability, bool Uncertain)
{
    internal BattleWinEstimate Opposite => new(1-Probability,Uncertain);
    internal string Percent => Probability switch
    {
        < .0005 => "<0.1%",
        > .9995 => ">99.9%",
        _ => $"{Probability*100:F1}%"
    };
}

// Live recommendations, the duel window and offline training use the same tree.
internal partial class ZeroSearch(CombatCatalog source)
{
    protected readonly CombatCatalog catalog=source;
    internal static string LiveModelName=>SelectedModel.DisplayName;
    internal const int DefaultVisits=4096;
    internal const int FastVisits=128;
    internal static bool FastEnabled=>Environment.GetEnvironmentVariable("MIMI_ZERO_SEARCH")!="classic";

    protected static (int[], Network, bool) LoadLiveModel()
    {
        Stream Resource(string ext)=>typeof(ZeroSearch).Assembly.GetManifestResourceStream("Mimi.Zero.Live."+ext)
            ??throw new InvalidDataException("缺少灿灿号系别版模型");
        using var json=Resource("json");
        using var schema=JsonDocument.Parse(json);
        var keys=schema.RootElement.GetProperty("ids").Deserialize<int[]>()!;
        int width=schema.RootElement.GetProperty("Width").GetInt32();
        bool panels=schema.RootElement.TryGetProperty("panels",out var flag) && flag.GetBoolean();
        if(width!=4+2*(20+3*keys.Length+(panels?70:0)))throw new InvalidDataException("系别版特征维度不符");
        return (keys,new Network(Resource("net"),keys,width),panels);
    }

    internal const int DecisionBudgetMs=8000;
    internal (int Move,string Reason,int Visits) Recommend(BattleSimulation actual,int[] legal,CancellationToken token,
        long? openedAtMs=null,bool reviewEnabled=true)
    {
        var clock=Stopwatch.StartNew();
        long elapsed=openedAtMs.HasValue?Math.Max(0,Environment.TickCount64-openedAtMs.Value):0;
        int budget=(int)Math.Max(0,DecisionBudgetMs-elapsed);
        var model=SelectedModel;
        var (keys,net,panels)=model.Data;
        Vocabulary(keys,panels);
        var state=actual.State;
        bool unseen=OutsideVocabulary(state);
        bool fast=reviewEnabled && FastEnabled;
        // With no reserves the game can end within a short rollout. Reserve
        // part of the same budget to check actual outcomes beyond the tree.
        bool endgame=state.MySpirits.Count(p=>!p.Died)==1 && state.RivalSpirits.Count(p=>!p.Died)==1;
        var tree=!fast && reviewEnabled && legal.Length>1 && !unseen && !actual.Unresolved && !actual.AppliedPartial &&
            actual.PartialMoves.Length==0 ? new AdaptiveTree(DefaultVisits,factor:endgame?2:AdaptiveTree.MaxFactor) : null;
        // The simulation restores previous events. Its future draws start at zero in each fresh frame.
        var root=Search(new Frame(this,state),actual,0,legal,net,fast?FastVisits:DefaultVisits,
            new Random(unchecked((int)state.Round*7919)),clock,budget,cancellation:token,allowUnknown:true,adaptive:tree);
        int move=tree is {CompletedVisits:>0} ? tree.Committed : Choose(root.A);
        string review=tree!=null && root.Visits>DefaultVisits ?
            $" · 自适应搜索最深 {tree.Deepest} 步 · 采用 {tree.CompletedVisits} 次时的 {TwoPlyBattleSearch.Name(move,state,true,catalog)}" : "";
        if(fast && root.Visits==FastVisits && root.A.Length>1 && clock.ElapsedMilliseconds<budget &&
           !actual.Unresolved && !actual.AppliedPartial)
        {
            try
            {
                var plan=FastReview(actual,root,net,token,clock,budget,out var steps,out _);
                if(plan.Complete && clock.ElapsedMilliseconds<budget)
                {
                    move=plan.Decide();
                    review=$" · 并行续推最深 {steps.Max()} 步，选 {TwoPlyBattleSearch.Name(move,state,true,catalog)} · 原搜索";
                }
                else review=" · 续推未完成，沿用原搜索";
            }
            catch(AggregateException ex) when(ex.Flatten().InnerExceptions.All(e=>e is InvalidDataException))
            {
                review=" · 续推结算不完整，沿用原搜索";
            }
        }
        if(endgame && tree!=null && tree.CompletedVisits==root.Visits && clock.ElapsedMilliseconds<budget)
        {
            move=ReviewDecision(actual,root,net,token,clock,budget,out string verification);
            review+=verification;
        }
        token.ThrowIfCancellationRequested();
        string top=string.Join(" / ",root.A.OrderByDescending(a=>a.Visits).Take(3)
            .Select(a=>$"{TwoPlyBattleSearch.Name(a.Move,state,true,catalog)} {a.Visits}"));
        return (move,$"{model.DisplayName} · {root.Visits} 次搜索{review} · {top}"+(unseen?" · 含训练外宠物或技能":"")+
            (root.LimitedVisits>0?$" · {root.LimitedVisits} 次在未定技能处停止展开":""),root.Visits);
    }

    private bool OutsideVocabulary(BattleState state)=>state.MySpirits.Concat(state.RivalSpirits).Any(p=>!p.Died &&
        (!index.ContainsKey(-(int)p.Id)||p.SkillIds.Any(id=>id!=0&&!index.ContainsKey(id))));

    // The displayed estimate uses the value head before either player acts.
    protected BattleWinEstimate? EstimatePosition(BattleState state,Network net,BattleSimulation? sim=null)
    {
        if(state.Finished!=0 || state.MyActive is not {Id:>0} || state.RivalActive is not {Id:>0} ||
            Done(state,out _))return null;
        bool estimated=false;
        foreach(var pet in state.MySpirits.Concat(state.RivalSpirits))
        {
            if(pet.Died)continue;
            if(pet.Id==0 || pet.MaxHp==0 || !pet.SkillIds.Any(id=>id!=0))return null;
            if(pet.Level==0)estimated=true;
            for(int i=0;i<4;i++)
                if(pet.SkillIds[i]!=0 && pet.KnownPpAt(i)==null)estimated=true;
        }
        Span<float> logits=stackalloc float[Actions+1];
        // 本地对弈已有真实模拟状态，实战快照才需要从历史还原形态和印记。
        if(sim==null && (battleContext>=0 || state.MyActive.Id==3307 || state.RivalActive.Id==3307 || index.ContainsKey(-3262)))
            sim=Create(state,new("estimate",[]));
        double own=PredictValue(sim?.State??state,true,net,logits,estimated,sim);
        double rival=PredictValue(sim?.State??state,false,net,logits,estimated,sim);
        double p=.5+.25*(own-rival);
        return double.IsFinite(p)?new(p,estimated||OutsideVocabulary(state)):null;
    }

    internal BattleWinEstimate? EstimateLive(BattleSnapshot snapshot)
    {
        if(!snapshot.InBattle || snapshot.Phase==DecisionPhase.Resolving)return null;
        var (keys,net,panels)=SelectedModel.Data;
        if(!ReferenceEquals(ids,keys))Vocabulary(keys,panels);
        return EstimatePosition(snapshot.State,net);
    }

    protected BattleSimulation Create(BattleState state,SimLine scenario)
    {
        var sim=new BattleSimulation(catalog,state,scenario);
        sim.FillUnknownPp();
        return sim;
    }
    protected const int LadderRounds=BattleResultRules.RoundLimit, LadderSteps=LadderRounds+40;
    protected static bool Done(BattleState s,out int score)=>BattleResultRules.Resolve(s,out score,out _);
}
