using System.Diagnostics;
using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private void OneTurn(Start start,int[] moves)
    {
        using var file=new StreamWriter($"{Dir}/turn5.jsonl");
        var state=start.State;
        foreach(int a in moves)
        foreach(int b in Create(state,new("live",[])).LegalActions(false))
        foreach(double roll in new[]{0,.5,1})
        {
            var sim=Create(state,new("live",[],Roll:roll));
            var target=sim.State.RivalActive!;
            var actor=sim.State.MyActive!;
            sim.Advance(a,b);
            if(sim.Unresolved) throw new InvalidDataException();
            var row=new{a,b,roll,mine=TwoPlyBattleSearch.Name(a,state,true,catalog),
                rival=TwoPlyBattleSearch.Name(b,state,false,catalog),ko=target.Died,
                targetHp=target.Hp,actorHp=actor.Hp,activeHp=sim.State.RivalActive!.Hp,sim.Tied};
            file.WriteLine(JsonSerializer.Serialize(row,Options));
        }
    }

    // Counterfactual first command only. Both sides use the same continuation solver.
    // Neither the opposing root policy nor the environment seed depends on that command.
    private void Continue(Network net,int count,int visits)
    {
        var watch=Stopwatch.StartNew();
        using var file=new StreamWriter($"{Dir}/continuations.jsonl"){AutoFlush=true};
        var log=Load(Matches[6]);
        foreach(string line in File.ReadLines($"{Dir}/review.jsonl"))
        {
            using var doc=JsonDocument.Parse(line);
            var data=doc.RootElement;
            if(data.GetProperty("source").GetInt32()!=6) continue;
            int step=data.GetProperty("i").GetInt32();
            int old=data.GetProperty("selected").GetInt32();
            int guided=data.GetProperty("guided").GetProperty("move").GetInt32();
            if(old==guided) continue;
            var start=Restore(6,log,step);
            int[] moves=step==47?start.Legal.Where(x=>x>0).ToArray():[old,guided];
            if(step==4)
            {
                moves=moves.Concat(start.Legal.Where(m=>m>0)).Distinct().ToArray();
                OneTurn(start,moves);
            }
            if(!moves.Contains(old)||!moves.Contains(guided)||moves.Any(m=>!start.Legal.Contains(m)))
                throw new InvalidDataException();
            foreach(bool neural in new[]{false,true})
            foreach(int move in moves)
            {
                var results=new Result[count];
                Parallel.For(0,count,new ParallelOptions{MaxDegreeOfParallelism=12},k=>
                    results[k]=Game(start,80000+step*1000+k,visits,neural?net:null,0,null,move));
                string name=TwoPlyBattleSearch.Name(move,start.State,true,catalog);
                int wins=results.Count(x=>x.Outcome==1),losses=results.Count(x=>x.Outcome==-1);
                Console.WriteLine($"step {step} {neural} {name} W{wins} L{losses} {watch.Elapsed.TotalSeconds:F1}s");
                file.WriteLine(JsonSerializer.Serialize(new{step,neural,name,move,old,guided,visits,wins,losses,
                    outcomes=results.Select(r=>r.Outcome)},Options));
            }
        }
    }
}
