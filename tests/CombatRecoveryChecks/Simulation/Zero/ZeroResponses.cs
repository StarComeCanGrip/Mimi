using System.Diagnostics;
using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private void Responses(Network net,int count)
    {
        var start=Restore(6,Load(Matches[6]),4);
        using var file=new StreamWriter($"{Dir}/responses.jsonl");
        int[] ours=start.Legal.Where(m=>m is 3276 or 3277 or 3278 or 3279 or -4).ToArray();
        foreach(int enemy in new[]{1762,1763})
        foreach(bool neural in new[]{false,true})
        foreach(int move in ours)
        {
            var results=new Result[count];
            var clock=Stopwatch.StartNew();
            Parallel.For(0,count,new ParallelOptions{MaxDegreeOfParallelism=8},i=>
                results[i]=Game(start,92000+i,96,neural?net:null,0,null,move,forcedRival:enemy));
            var row=new{enemy,neural,move,name=TwoPlyBattleSearch.Name(move,start.State,true,catalog),
                wins=results.Count(r=>r.Outcome==1),losses=results.Count(r=>r.Outcome==-1),
                undecided=results.Count(r=>r.Outcome==null),seconds=clock.Elapsed.TotalSeconds};
            Console.WriteLine($"{TwoPlyBattleSearch.Name(enemy,start.State,false,catalog)} {(neural?"net":"base")} {row.name} {row.wins}-{row.losses} U{row.undecided} {row.seconds:F1}s");
            file.WriteLine(JsonSerializer.Serialize(row,Options));
        }
    }
}
