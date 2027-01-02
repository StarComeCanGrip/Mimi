using System.Diagnostics;
using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    // Offline only. Give each possible opening identical replies and draws.
    // Continuations use model priors, not recursive searches inside searches.
    private void MeasureDepth(string folder,string model,string file,string output)
    {
        var (keys,net,panels)=ReadExternal(folder,model);
        Vocabulary(keys,panels);
        var log=ReadReplay(file);
        var records=new List<object>();
        static int Deepest(Node node)=>node.Next is { Count:>0 } children
            ? 1+children.Values.Max(Deepest):0;
        for(int i=0;i<log.Steps.Length;i++)
        {
            var start=Restore(0,log,i);
            if(start.Legal.Length<2 || Done(start.State,out _))continue;
            var sim=Create(start.State,new("live",[]));
            if(!sim.LegalActions(true).SequenceEqual(start.Legal))continue;
            int seed=unchecked((int)start.State.Round*7919);
            var clock=Stopwatch.StartNew();
            Node SearchAt(int n)=>Search(new Frame(this,start.State),sim,0,start.Legal,
                net,n,new Random(seed),allowUnknown:true);
            var root=SearchAt(128);
            double baseMs=clock.Elapsed.TotalMilliseconds;
            var plan=FastReview(sim,root,net,default,clock,int.MaxValue,out var steps,out var turns);
            int selected=plan.Decide();
            double fastMs=clock.Elapsed.TotalMilliseconds;
            clock.Restart();
            var full=SearchAt(4096);
            double fullMs=clock.Elapsed.TotalMilliseconds;
            int depth=Deepest(full);
            records.Add(new{step=i,round=start.State.Round+1,swap=start.State.MyActive!.Died,
                baseMs,fastMs,fullMs,depth,baseMove=Choose(root.A),selected,fullMove=Choose(full.A),
                tried=steps.Count(x=>x>0),reached=steps.Count(x=>x==32),maxTurns=turns.Max(),
                finished=plan.Finished.Count(x=>x),valid=plan.Values.Count(x=>x.HasValue),plan.Complete});
            Console.WriteLine($"step {i}: fast {fastMs:F1} ms vs {fullMs:F1} ms, deepest nonterminal {depth}, 32 steps {steps.Count(x=>x==32)} lines");
        }
        if(records.Count==0)throw new InvalidDataException("No comparable states");
        using var dest=File.Open(output,FileMode.CreateNew);
        JsonSerializer.Serialize(dest,new{model,records});
    }
}
