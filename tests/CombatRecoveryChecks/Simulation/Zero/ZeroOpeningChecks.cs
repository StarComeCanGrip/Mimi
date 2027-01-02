using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    internal static void CheckReview(Action<bool,string> check)
    {
        var root=new Node([new(20,1){Visits=6},new(-2,2){Visits=4}],[new(0,0){Visits=10}],0){Visits=10};
        var focused=new AdaptiveTree(10);
        check(focused.Continue(root) && focused.BaseMove==20 && focused.CompletedVisits==10,
            "常规搜索选择分散时继续沿原树展开");
        check(!new AdaptiveTree(10,left:false).Continue(root) && new AdaptiveTree(10,left:false,both:true).Continue(root),
            "等待方不加算，自对弈允许另一方延长搜索");
        root.A[1].Visits+=4;
        root.Visits+=4;
        check(focused.Continue(root) && focused.Committed==20,"未完成的扩展批次不替换推荐");
        root.Visits++;
        root.A[1].Visits++;
        check(focused.Continue(root) && focused.Committed==-2 && focused.CompletedVisits==15,
            "完整批次能从技能改选为换宠");
        root.LimitedVisits=1;
        check(!focused.Continue(root) && focused.Committed==-2,"出现未建模效果时沿用上一个完整批次");
        root.LimitedVisits=0;
        root.A[0].Visits=13;
        root.A[1].Visits=2;
        check(!new AdaptiveTree(15).Continue(root),"首选集中时提前停止");
        var split=new Node([new(1,1),new(2,2)],[new(3,3),new(-4,4)],0);
        var bounded=new AdaptiveTree(7);
        while(bounded.Continue(split))
        {
            int k=split.Visits++%2;
            split.A[k].Visits++;
            split.B[k].Visits++;
            if(split.Visits>28)throw new InvalidOperationException("自适应搜索未停止");
        }
        check(split.Visits==28 && bounded.CompletedVisits==28,"奇数起搜次数也遵守四倍总预算");
        foreach(var (original,alternative) in new[]{(100,-2),(-2,100),(100,200),(-2,-3)})
        {
            var plan=new ReviewPlan([original,alternative],[original,alternative],20);
            const int n=ReviewPlan.Samples;
            foreach(int i in plan.FirstBatch())plan.Values[i]=i<n?0:.6;
            foreach(int i in plan.FinalBatch())plan.Values[i]=i<n?0:.6;
            check(plan.Decide()==alternative,"技能与换宠使用同一复核规则");
            plan.Values[^1]=null;
            check(plan.Decide()==original,"不完整配对不能改选");
            plan.Values[^1]=plan.Values[^2]=-.1;
            check(plan.Decide()==original,"中途估值分歧时保留原搜索");
            Array.Fill(plan.Finished,true);
            for(int j=0;j<n;j++)
            {
                plan.Values[j]=-1;
                plan.Values[n+j]=j%2==0?1:-1;
            }
            check(plan.Decide()==alternative,"同胜同负的终局配对保留在均值内");
        }
    }

    private void OpeningArena(string path,string starts,string checks,string output,int offset,int count)
    {
        if(offset<0 || count<1 || File.Exists(output))throw new ArgumentException("expected a new output and valid seed range");
        path=Path.GetFullPath(path);
        var (keys,_,panels)=ReadExternal(Path.GetDirectoryName(path)!,Path.GetFileNameWithoutExtension(path));
        Vocabulary(keys,panels);
        using var data=JsonDocument.Parse(File.ReadAllBytes(starts));
        var sources=data.RootElement.GetProperty("starts").EnumerateArray().ToArray();
        var teams=sources.Select(game=>game.GetProperty("a").Deserialize<LeaguePet[]>()!).ToArray();
        using var report=JsonDocument.Parse(File.ReadAllBytes(checks));
        bool mixed=report.RootElement.TryGetProperty("mixed",out var flag) && flag.GetBoolean();
        var games=report.RootElement.GetProperty("changes").EnumerateArray()
            .Where(x=>x.GetProperty("move").GetInt32()!=x.GetProperty("before").GetInt32())
            .SelectMany(x=>Enumerable.Range(offset,count).SelectMany(n=>new[]{"before","move"}.Select(k=>(
                team:x.GetProperty("game").GetInt32(),seed:375019+n*7919,
                action:x.GetProperty(k).GetInt32(),review:k=="move")))).ToArray();
        var results=new object[games.Length];
        IEnumerable<Leaf> Run(int j)
        {
            var (team,seed,action,review)=games[j];
            var state=MixedStart(teams[team],mixed?sources[team].GetProperty("b").Deserialize<LeaguePet[]>()!:teams[team],220033+7919*team);
            var live=new Frame(this,state);
            var probe=new Frame(this,state);
            var draws=new Random(seed);
            var leaf=new Leaf();
            int? outcome=null;
            int reply=0;
            for(int k=0;k<LadderSteps && live.Sim.SimulatedTurns<LadderRounds;k++)
            {
                int a=0,b=0,turn=live.Sim.SimulatedTurns;
                int token=unchecked(seed*397+k*7919);
                foreach(bool mine in new[]{true,false})
                {
                    var legal=live.Sim.LegalActions(mine);
                    int choice;
                    if(k==0 && mine)choice=action;
                    else if(legal.Length==1)choice=legal[0];
                    else
                    {
                        foreach(var request in SearchCuda(leaf,probe,live.Sim,mine,64,new Random(mine?token:~token)))
                            yield return request;
                        choice=leaf.Move;
                    }
                    if(!legal.Contains(choice))throw new InvalidDataException("illegal action");
                    if(mine)a=choice;else b=choice;
                }
                if(k==0)reply=b;
                live.Play(a,b,ref turn,draws,catalog);
                if(live.Sim.AppliedPartial || live.Sim.Unresolved)throw new InvalidDataException("partial transition");
                if(Done(live.Sim.State,out int score)){outcome=score;break;}
            }
            results[j]=new {id=teams[team][0].Id,seed,review,action,reply,outcome};
        }
        var gpu=BatchArena(path,path,this,games.Length,Run);
        using var file=new FileStream(output,FileMode.CreateNew);
        JsonSerializer.Serialize(file,new {gpu,results},Options);
    }

    private void ReviewCuda(string path,List<(ReviewPlan Plan,BattleSimulation Source,int Game)> reviews)
    {
        reviews.Sort((a,b)=>a.Game.CompareTo(b.Game));
        IEnumerable<Leaf> Forecast(int j)
        {
            var (plan,source,_)=reviews[j/ReviewPlan.Samples];
            int k=j%ReviewPlan.Samples;
            var leaf=new Leaf();
            foreach(var request in SearchCuda(leaf,new Frame(this,source.State),source,false,ReviewPlan.ForecastBudget,plan.ForecastRandom(k)))
                yield return request;
            plan.Replies[k]=leaf.Move;
        }
        if(reviews.Count>0)BatchArena(path,path,this,reviews.Count*ReviewPlan.Samples,Forecast);
        var checks=reviews.SelectMany(r=>r.Plan.FirstBatch().Select(i=>(r.Plan,r.Source,i))).ToArray();
        IEnumerable<Leaf> Review(int j)
        {
            var (plan,source,i)=checks[j];
            var line=new ReviewLine(this,source,plan,i);
            var probe=new Frame(this,source.State);
            var leaf=new Leaf();
            Node? tree=null;
            while(line.Advance(tree))
            {
                if(line.AtHorizon)
                {
                    leaf.Engine=this;
                    leaf.Position=line.Sim;
                    yield return leaf;
                    tree=leaf.Result;
                    continue;
                }
                using var search=SearchCuda(leaf,probe,line.Sim,true,ReviewPlan.Budget,line.SearchRandom(),
                    adaptive:true,both:true,factor:ReviewPlan.Factor).GetEnumerator();
                if(!search.MoveNext())throw new InvalidDataException("no root");
                yield return search.Current;
                tree=leaf.Result;
                while(search.MoveNext())yield return search.Current;
            }
        }
        if(checks.Length>0)BatchArena(path,path,this,checks.Length,Review);
        checks=reviews.SelectMany(r=>r.Plan.FinalBatch().Select(i=>(r.Plan,r.Source,i))).ToArray();
        if(checks.Length>0)BatchArena(path,path,this,checks.Length,Review);
    }

    private void OpeningChecks(string path,string starts,string output,bool mixed)
    {
        if(File.Exists(output))throw new IOException(output);
        path=Path.GetFullPath(path);
        var (keys,_,panels)=ReadExternal(Path.GetDirectoryName(path)!,Path.GetFileNameWithoutExtension(path));
        Vocabulary(keys,panels);
        using var data=JsonDocument.Parse(File.ReadAllBytes(starts));
        var sources=data.RootElement.GetProperty("starts").EnumerateArray().ToArray();
        var teams=sources.Select(game=>game.GetProperty("a").Deserialize<LeaguePet[]>()!).ToArray();
        var reviews=new List<(ReviewPlan Plan,BattleSimulation Source,int Game)>();
        var original=new int[teams.Length];
        IEnumerable<Leaf> Run(int j)
        {
            var state=MixedStart(teams[j],mixed?sources[j].GetProperty("b").Deserialize<LeaguePet[]>()!:teams[j],220033+7919*j);
            var actual=new Frame(this,state);
            var leaf=new Leaf();
            using var search=SearchCuda(leaf,new Frame(this,state),actual.Sim,true,DefaultVisits,new Random(0)).GetEnumerator();
            if(!search.MoveNext())throw new InvalidDataException("no root");
            yield return search.Current;
            var root=leaf.Result;
            while(search.MoveNext())yield return search.Current;
            original[j]=leaf.Move;
            var plan=PlanReview(actual.Sim,root);
            if(plan!=null)lock(reviews)reviews.Add((plan,actual.Sim,j));
            if(plan!=null && !plan.Moves.Order().SequenceEqual(actual.Sim.LegalActions(true).Order()))
                throw new InvalidDataException("missing legal action");
        }
        var gpu=BatchArena(path,path,this,teams.Length,Run);
        ReviewCuda(path,reviews);
        var changes=reviews.Select(r=>{
            int move=r.Plan.Decide();
            if(!r.Source.LegalActions(true).Contains(move))throw new InvalidDataException("illegal opening");
            int before=original[r.Game];
            if(r.Plan.Moves[0]!=before)throw new InvalidDataException("fallback mismatch");
            var samples=r.Plan.Values.ToArray();
            r.Plan.Values[0]=null;
            if(r.Plan.Decide()!=before)throw new InvalidDataException("partial review used");
            return new {game=r.Game,id=teams[r.Game][0].Id,before,move,r.Plan.Horizon,r.Plan.Moves,r.Plan.Replies,samples,r.Plan.Finished};
        }).ToArray();
        using var file=new FileStream(output,FileMode.CreateNew);
        JsonSerializer.Serialize(file,new {gpu,count=teams.Length,mixed,changes},Options);
    }
}
