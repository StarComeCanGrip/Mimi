using MxClient.Core.Combat;
using System.Security.Cryptography;
using System.Text.Json;

internal sealed partial class ZeroTrial
{
    // Offline evaluation only. The two seats use the same network and the same four moves.
    private sealed record DragonBuild(string Name,int Boost,int Hp,int Attack,int Speed,int Defense=0);
    private void DragonMirror(string path,string output,string mode,int pairs,int visits,string? opponent)
    {
        bool firstOnly=mode is "lead" or "team-lead" or "client" or "team-client";
        if(mode is not ("duel" or "team" or "openings" or "answers" or "team-answers" or "team-paired" or "duel-paired" or "second" or "third") && !firstOnly ||
           pairs<1 || visits is <1 or >DefaultVisits)
            throw new ArgumentException("dragon-mirror <network.net> <output.json> duel|team|openings|answers|team-answers|duel-paired|team-paired|second|third|lead|team-lead|client|team-client <pairs> <visits> [opponent build]");
        if(File.Exists(output))throw new IOException(output);
        path=Path.GetFullPath(path);
        var hash=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
        var (keys,_,panels)=ReadExternal(Path.GetDirectoryName(path)!,Path.GetFileNameWithoutExtension(path));
        Vocabulary(keys,panels);
        DragonBuild[] builds=[
            new("开朗攻速",4,6,252,252), new("固执攻速",0,6,252,252),
            new("开朗血速",4,252,6,252), new("固执血攻",0,252,252,6),
            new("固执攻防",0,6,252,0,252)];
        int? selected=opponent==null ? null : Array.FindIndex(builds,b=>b.Name==opponent);
        if(selected<0)throw new ArgumentException($"Unknown opponent build: {opponent}");
        var moves=new ushort[]{2195,2639,2638,2640};
        var defaults=BagLeague.Defaults();
        var dragon=defaults.Single(p=>p.Id==2862 && p.Moves.SequenceEqual(moves));
        LeaguePet[] team=mode.StartsWith("team",StringComparison.Ordinal) ? [dragon,..new uint[]{3300,3299,3233,3338,3116}.Select(id=>
            defaults.First(p=>p.Id==id && (id!=3299 || p.Talent==52 && p.Moves.Contains((ushort)1916)) &&
                (id!=3233 || p.Moves.Contains((ushort)1266))))] : [dragon];
        if(team.Any(p=>!keys.Contains(-(int)p.Id) || p.Moves.Any(m=>!keys.Contains(m))))
            throw new InvalidDataException("mirror team outside model vocabulary");
        var gear=new BattleGear(90,90,0,0,0,120);
        var stats=catalog.Spirit(dragon.Id)!.Stats;
        void Apply(SpiritState pet,DragonBuild b)
        {
            ushort Stat(int index,double basis,int ev=0) => checked((ushort)(
                FixedDamageForecast.Stat(basis,100,ev)*(index==b.Boost?11:index==2?9:10)/10+(index==0?10:0)));
            pet.Affiliation=3;
            pet.OwnStats=new(Stat(0,stats.Atk,b.Attack),Stat(1,stats.Def,b.Defense),Stat(2,stats.Ma),Stat(3,stats.Md));
            pet.OwnPanelSpeed=Stat(4,stats.Spd,b.Speed);
            pet.Equips.Clear();
            gear.Restore(pet);
            pet.Hp=pet.MaxHp=checked((ushort)(2*stats.Hp+141+b.Hp/4+10+gear.Hp+50));
        }
        var profiles=builds.Select(b=>{
            var s=MixedStart(team,team,1);
            Apply(s.MyActive!,b);
            return new {build=b,hp=s.MyActive!.MaxHp,panel=BattlePanelEstimate.From(s.MyActive,catalog.Spirit(2862),s.MyGuardianStats)};
        }).ToArray();
        var games=new List<(int build,int seed,bool left,int forceA,int forceB)>();
        for(int n=0;n<pairs;n++)
        {
            int seed=130017+7919*n;
            if(mode is "team-paired" or "duel-paired")
            {
                // Disjoint from the discovery set. Only fix our action. The rival
                // searches normally without seeing which opening was assigned.
                foreach(int move in new[]{2638,2640})
                {
                    games.Add((selected??4,seed+1000000,true,move,0));
                    games.Add((selected??4,seed+1000000,false,0,move));
                }
            }
            else if(mode=="second")
            {
                // Cross our two openings with the rival's two main turn-two responses.
                foreach(int opening in new[]{2638,2640})
                foreach(int reply in new[]{2639,2640})
                foreach(bool left in new[]{true,false})
                    games.Add((selected??4,seed,left,opening,reply));
            }
            else if(mode is "answers" or "team-answers" or "third")
            {
                // Compare all four actions against the same reply, swapping the EV builds too.
                int reply=mode=="third"?2638:2640;
                foreach(int move in moves)
                {
                    games.Add((selected??1,seed,true,move,reply));
                    games.Add((selected??1,seed,false,reply,move));
                }
            }
            else if(mode=="openings")
            {
                foreach(int a in moves)foreach(int b in moves)
                {
                    games.Add((selected??0,seed,true,a,b));
                    if(selected is >0)games.Add((selected.Value,seed,false,b,a));
                }
            }
            else for(int i=0;i<builds.Length;i++)
            {
                if(selected.HasValue && i!=selected.Value)continue;
                if(firstOnly)
                {
                    games.Add((i,seed,true,0,0));
                    continue;
                }
                games.Add((i,seed,n%2==0,0,0));
                // Swapping identical builds would duplicate the same game.
                if(i!=0)games.Add((i,seed,n%2!=0,0,0));
            }
        }
        var results=new object[games.Count];
        var reviews=new List<(ReviewPlan Plan,BattleSimulation Source,int Game)>();
        IEnumerable<Leaf> Game(int j)
        {
            var (build,seed,left,forceA,forceB)=games[j];
            var initial=MixedStart(team,team,seed);
            for(int i=0;i<team.Length;i++)initial.RivalSpirits[i]=initial.MySpirits[i].Copy();
            Apply(initial.MyActive!,builds[left?0:build]);
            Apply(initial.RivalActive!,builds[left?build:0]);
            var actual=new Frame(this,initial,seed);
            var probe=new Frame(this,initial);
            var rng=new Random(seed);
            var leaf=new Leaf();
            if(firstOnly)
            {
                if(mode is "client" or "team-client")
                {
                    if(Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(Path.Combine(ModelDirectory,SelectedName+".net"))))!=hash)
                        throw new InvalidDataException("unexpected client network");
                    var legal=actual.Sim.LegalActions(true);
                    object Measure(bool review)
                    {
                        var timer=System.Diagnostics.Stopwatch.StartNew();
                        var choice=Recommend(actual.Sim,legal,default,reviewEnabled:review);
                        if(!legal.Contains(choice.Move))throw new InvalidDataException("illegal client move");
                        return new {choice.Move,choice.Reason,choice.Visits,ms=timer.ElapsedMilliseconds};
                    }
                    var first=Measure(j%2==0);
                    var second=Measure(j%2!=0);
                    var late=Recommend(actual.Sim,legal,default,Environment.TickCount64-DecisionBudgetMs);
                    if(!legal.Contains(late.Move) || late.Visits>=DefaultVisits)
                        throw new InvalidDataException("late decision exceeded search budget");
                    results[j]=new {build,seed,review=j%2==0?first:second,baseline=j%2==0?second:first,late.Visits};
                    yield break;
                }
                // Use the live recommendation's deterministic per-round seed.
                bool endgame=initial.MySpirits.Count(p=>!p.Died)==1 && initial.RivalSpirits.Count(p=>!p.Died)==1;
                using var search=SearchCuda(leaf,probe,actual.Sim,true,visits,
                    new Random(unchecked((int)initial.Round*7919)),adaptive:true,
                    factor:endgame?2:AdaptiveTree.MaxFactor).GetEnumerator();
                if(!search.MoveNext())throw new InvalidDataException("no root");
                yield return search.Current;
                var root=leaf.Result;
                while(search.MoveNext())yield return search.Current;
                object[] Rank(Arm[] arms)=>arms.OrderByDescending(a=>a.Visits)
                    .Select(a=>new {a.Move,a.Visits,a.Prior,q=a.Sum/Math.Max(1,a.Visits)}).ToArray();
                var depths=new int[AdaptiveTree.MaxDepth+1];
                void Collect(Node node,int depth)
                {
                    depths[depth]++;
                    if(node.Next!=null)foreach(var child in node.Next.Values)Collect(child,depth+1);
                }
                Collect(root,0);
                results[j]=new {build,seed,leaf.Move,leaf.BaseMove,leaf.Visits,ranking=Rank(root.A),rival=Rank(root.B),depths};
                var plan=endgame?PlanReview(actual.Sim,root):null;
                if(plan!=null)lock(reviews)reviews.Add((plan,actual.Sim,j));
                yield break;
            }
            var turns=new List<int[]>();
            int? outcome=null;
            for(int k=0;k<LadderSteps && actual.Sim.SimulatedTurns<LadderRounds;k++)
            {
                int a=0,b=0,turn=actual.Sim.SimulatedTurns;
                int token=unchecked(seed*397+actual.DecisionKey*7919);
                foreach(bool mine in new[]{true,false})
                {
                    var legal=actual.Sim.LegalActions(mine);
                    int decision=mode=="third"?2:0;
                    int move=k<decision?2640:k==decision?(mine?forceA:forceB):0;
                    if(mode=="second")
                        move=k switch {0=>mine==left?forceA:2640,1=>mine==left?2640:forceB,_=>0};
                    if(move==0 && legal.Length==1)move=legal[0];
                    else if(move==0)
                    {
                        foreach(var request in SearchCuda(leaf,probe,actual.Sim,mine,visits,new Random(mine?token:~token)))
                            yield return request;
                        move=leaf.Move;
                    }
                    if(!legal.Contains(move))throw new InvalidDataException("invalid mirror move");
                    if(mine)a=move;else b=move;
                }
                actual.Play(a,b,ref turn,rng,catalog);
                var sim=actual.Sim;
                if(sim.PartialMoves.Length!=0 || sim.Unresolved || sim.AppliedPartial)
                    throw new InvalidDataException("incomplete mirror simulation");
                var own=(left?sim.State.MyActive:sim.State.RivalActive)!;
                var foe=(left?sim.State.RivalActive:sim.State.MyActive)!;
                // Keep the first seven fields stable. Append both active pets' PP in slot order
                // so a high opening damage roll can be distinguished from later PP exhaustion.
                turns.Add([left?a:b,left?b:a,own.Hp,foe.Hp,sim.FirstSide==null?0:(sim.FirstSide=="Mine")==left?1:-1,
                    own.Index,foe.Index, ..Enumerable.Range(0,4).Select(i=>(int?)own.KnownPpAt(i)??-1),
                    ..Enumerable.Range(0,4).Select(i=>(int?)foe.KnownPpAt(i)??-1)]);
                if(!Done(sim.State,out int score))continue;
                outcome=left?score:-score;
                break;
            }
            results[j]=new {build,seed,left,outcome,turns};
        }
        GpuRun? cuda=null;
        if(mode is "client" or "team-client")
        {
            for(int j=0;j<games.Count;j++)if(Game(j).Any())throw new InvalidDataException("unexpected GPU request");
        }
        else cuda=BatchArena(path,path,this,games.Count,Game);
        ReviewCuda(path,reviews);
        var review=reviews.Select(r=>new {r.Game,r.Plan.Moves,r.Plan.Replies,r.Plan.Values,choice=r.Plan.Decide()}).ToArray();
        if(hash!=Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path))))throw new IOException("network changed");
        using var file=new FileStream(output,FileMode.CreateNew);
        JsonSerializer.Serialize(file,new {hash,mode,pairs,visits,gear,profiles,team,cuda,results,review},Options);
    }
}
