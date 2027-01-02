using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private readonly record struct AdaptiveArenaUsage(int Searches,long Visits,int Extensions,int Changes);
    private sealed record AdaptiveArenaResult(int Pair,bool AdaptiveLeft,int? Outcome,int Turns,int Steps,
        string? UndecidedReason,AdaptiveArenaUsage Adaptive,AdaptiveArenaUsage Baseline);

    private void AdaptiveArena(string model,string starts,string output,int count,int visits,int seed,int baselineVisits)
    {
        const int turnLimit=LadderRounds,stepLimit=LadderSteps;
        if(count<1)throw new ArgumentOutOfRangeException(nameof(count));
        if(visits is <1 or >DefaultVisits)throw new ArgumentOutOfRangeException(nameof(visits));
        if(baselineVisits is <1 or >DefaultVisits*AdaptiveTree.MaxFactor)throw new ArgumentOutOfRangeException(nameof(baselineVisits));
        if(File.Exists(output))throw new IOException("result already exists: "+output);
        model=Path.GetFullPath(model);
        starts=Path.GetFullPath(starts);
        var (keys,_,panels)=ReadExternal(Path.GetDirectoryName(model)!,Path.GetFileNameWithoutExtension(model));
        Vocabulary(keys,panels);
        using var data=JsonDocument.Parse(File.ReadAllBytes(starts));
        var sources=data.RootElement.GetProperty("starts").EnumerateArray().ToArray();
        if(sources.Length==0)throw new InvalidDataException("empty arena starts");

        var results=new AdaptiveArenaResult[checked(2*count)];
        var rng=new Random(seed);
        var sourceOrder=Enumerable.Range(0,sources.Length).ToArray();
        var pairs=Enumerable.Range(0,count).Select(pair=>{
            int slot=pair%sources.Length;
            if(slot==0)rng.Shuffle(sourceOrder);
            int sourceIndex=sourceOrder[slot];
            var source=sources[sourceIndex];
            var a=ReadTeam(source,"a");
            var b=ReadTeam(source,"b");
            int buildSeed=source.TryGetProperty("seed",out var value)?value.GetInt32():rng.Next();
            return new {pair,sourceIndex,a,b,buildSeed,environmentSeed=rng.Next(),leftSearchSeed=rng.Next(),rightSearchSeed=rng.Next()};
        }).ToArray();
        var positions=pairs.Select(p=>MixedStart(p.a,p.b,p.buildSeed)).ToArray();

        static LeaguePet[] ReadTeam(JsonElement source,string side)
        {
            var team=source.GetProperty(side).Deserialize<LeaguePet[]>();
            if(team is not {Length:>0} || team.Any(p=>p==null || p.Moves is not {Length:4}))
                throw new InvalidDataException("invalid arena team "+side);
            return team;
        }

        IEnumerable<Leaf> Play(int index)
        {
            var pair=pairs[index/2];
            bool adaptiveLeft=index%2==0;
            var state=positions[pair.pair];
            var live=new Frame(this,state,pair.environmentSeed);
            if(live.Sim.PartialMoves.Length!=0)
                throw new InvalidDataException($"pair {pair.pair} has partial moves {string.Join(',',live.Sim.PartialMoves)}");
            Frame[] probes=[new(this,state),new(this,state)];
            var environment=new Random(pair.environmentSeed);
            var usage=new AdaptiveArenaUsage[2];
            var moves=new int[2];
            var leaf=new Leaf();
            int steps=0;
            int? outcome=null;
            string? undecided=null;
            while(true)
            {
                if(Done(live.Sim.State,out int score))
                {
                    outcome=adaptiveLeft?score:-score;
                    break;
                }
                if(steps>=stepLimit || live.Sim.SimulatedTurns>=turnLimit)
                {
                    undecided="limit";
                    break;
                }

                for(int side=0;side<2;side++)
                {
                    bool left=side==0;
                    bool adaptive=left==adaptiveLeft;
                    int decisionSeed=unchecked((left?pair.leftSearchSeed:pair.rightSearchSeed)+live.DecisionKey*7919);
                    var legal=live.Sim.LegalActions(left);
                    if(legal.Length==0)throw new InvalidDataException($"pair {pair.pair}, step {steps}, side {side} has no legal action");
                    int choice=legal[0];
                    if(legal.Length>1)
                    {
                        // Both searches see the position before either action is applied.
                        foreach(var request in SearchCuda(leaf,probes[side],live.Sim,left,adaptive?visits:baselineVisits,
                            new Random(decisionSeed),adaptive:adaptive))
                            yield return request;
                        if(adaptive?leaf.Visits<visits:leaf.Visits!=baselineVisits)
                            throw new InvalidDataException($"pair {pair.pair}, step {steps}, side {side} reported {leaf.Visits} visits");
                        choice=leaf.Move;
                        var previous=usage[side];
                        usage[side]=new(previous.Searches+1,previous.Visits+leaf.Visits,
                            previous.Extensions+(adaptive && leaf.Visits>visits?1:0),
                            previous.Changes+(adaptive && choice!=leaf.BaseMove?1:0));
                    }
                    if(!legal.Contains(choice))
                        throw new InvalidDataException($"pair {pair.pair}, step {steps}, side {side} chose illegal action {choice}");
                    moves[side]=choice;
                }

                int turn=live.Sim.SimulatedTurns;
                live.Play(moves[0],moves[1],ref turn,environment,catalog,allowUnknown:true);
                steps++;
                if(live.Sim.Unresolved || live.Sim.AppliedPartial)
                {
                    undecided="incomplete transition";
                    break;
                }
            }
            int adaptiveSide=adaptiveLeft?0:1;
            results[index]=new(pair.pair,adaptiveLeft,outcome,live.Sim.SimulatedTurns,steps,
                undecided,usage[adaptiveSide],usage[1-adaptiveSide]);
        }

        var cuda=BatchArena(model,model,this,results.Length,Play);
        static object Summarize(string group,AdaptiveArenaResult[] games)
        {
            int wins=games.Count(g=>g.Outcome==1),losses=games.Count(g=>g.Outcome==-1);
            int draws=games.Count(g=>g.Outcome==0),undecided=games.Count(g=>g.Outcome==null);
            long decisions=games.Sum(g=>2L*g.Steps);
            long adaptiveSearches=games.Sum(g=>(long)g.Adaptive.Searches);
            long baselineSearches=games.Sum(g=>(long)g.Baseline.Searches);
            long adaptiveVisits=games.Sum(g=>g.Adaptive.Visits),baselineVisits=games.Sum(g=>g.Baseline.Visits);
            long extensions=games.Sum(g=>(long)g.Adaptive.Extensions),changes=games.Sum(g=>(long)g.Adaptive.Changes);
            Console.WriteLine($"{group}: {wins} adaptive wins, {losses} baseline wins, {draws} draws, {undecided} undecided");
            return new {games=games.Length,wins,losses,draws,undecided,decisions,visits=adaptiveVisits+baselineVisits,
                adaptive=new {searches=adaptiveSearches,visits=adaptiveVisits,extensions,changes,
                    extensionRate=adaptiveSearches==0?0:(double)extensions/adaptiveSearches},
                baseline=new {searches=baselineSearches,visits=baselineVisits}};
        }

        var summary=new {
            overall=Summarize("All games",results),
            adaptiveLeft=Summarize("Adaptive on left",results.Where(g=>g.AdaptiveLeft).ToArray()),
            adaptiveRight=Summarize("Adaptive on right",results.Where(g=>!g.AdaptiveLeft).ToArray())
        };
        Console.WriteLine($"{results.Sum(g=>2L*g.Steps):N0} decisions, visits adaptive {results.Sum(g=>g.Adaptive.Visits):N0}, " +
            $"baseline {results.Sum(g=>g.Baseline.Visits):N0}, adaptive extensions {results.Sum(g=>(long)g.Adaptive.Extensions):N0}, " +
            $"changed choices {results.Sum(g=>(long)g.Adaptive.Changes):N0}");
        using var file=new FileStream(output,FileMode.CreateNew);
        JsonSerializer.Serialize(file,new {backend="cuda",model,starts,count,visits,baselineVisits,seed,turnLimit,stepLimit,
            cuda,summary,pairs,results},Options);
    }
}
