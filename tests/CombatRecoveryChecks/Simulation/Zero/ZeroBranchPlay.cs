using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    // Evaluation only. Restore a single decision, never the recorded continuation.
    // Use common random numbers for every legal first action, including switches.
    private void BranchPlay(string id,int index,string networkFile,int repeats,int visits,string output)
    {
        if(repeats is <1 or >4096 || visits is <0 or >4096)throw new ArgumentOutOfRangeException();
        if(File.Exists(output))throw new IOException("Result already exists");
        var game=Load(id);
        var start=BattleLab.RestoreTurn(game,index);
        start.CombatType=game.Mode;
        start.Bar=CombatBar.From(start.MyActive!.Died?1:17);
        networkFile=Path.GetFullPath(networkFile);
        var model=ReadExternal(Path.GetDirectoryName(networkFile)!,Path.GetFileNameWithoutExtension(networkFile));
        Vocabulary(model.Keys,model.Panels);
        var position=Create(start,new("live",[]));
        var board=AdviceBoard.Capture(start,catalog,null) with {Simulation=new(start,catalog)};
        var moves=position.LegalActions(true).Where(m=>m==0 || board.SearchLegal(board,
            m<0?m:Array.IndexOf(start.MyActive.SkillIds,(ushort)m)+1)).ToArray();
        if(moves.Length<2)throw new InvalidDataException("Need a decision with several legal actions");
        var scores=new int[moves.Length*repeats];
        var responses=new int[scores.Length];
        var turns=new int[scores.Length];
        static int Sample(Arm[] arms,double draw)
        {
            foreach(var arm in arms)if((draw-=arm.Prior)<0)return arm.Move;
            return arms[^1].Move;
        }
        IEnumerable<Leaf> Play(int lane)
        {
            int seed=unchecked(91009+7919*(lane/moves.Length));
            var env=new Random(seed);
            var choices=new Random(~seed);
            var live=new Frame(this,start);
            var probe=new Frame(this,start);
            var leaf=new Leaf{Engine=this};
            scores[lane]=3;
            for(int k=0;k<LadderSteps && turns[lane]<LadderRounds;k++)
            {
                Node root;
                if(visits==0)
                {
                    leaf.Position=live.Sim;
                    yield return leaf;
                    root=leaf.Result;
                }
                else
                {
                    using var it=SearchCuda(leaf,probe,live.Sim,true,visits,new Random(unchecked(seed*397+k*7919)),allowPartial:true).GetEnumerator();
                    if(!it.MoveNext())throw new InvalidDataException("Missing root");
                    yield return it.Current;
                    root=leaf.Result;
                    while(it.MoveNext())yield return it.Current;
                }
                int a=visits==0?Sample(root.A,choices.NextDouble()):Choose(root.A);
                int b=visits==0?Sample(root.B,choices.NextDouble()):Choose(root.B);
                if(k==0){a=moves[lane%moves.Length];responses[lane]=b;}
                live.Play(a,b,ref turns[lane],env,catalog,allowUnknown:true);
                if(live.Sim.Unresolved || live.Sim.AppliedPartial){scores[lane]=4;break;}
                if(Done(live.Sim.State,out int score)){scores[lane]=score>0?0:score<0?1:2;break;}
            }
        }
        var stats=BatchArena(networkFile,networkFile,this,scores.Length,Play);
        for(int i=0;i<responses.Length;i++)
            if(responses[i]!=responses[i-i%moves.Length])throw new InvalidDataException("Unpaired opponent move");
        var results=moves.Select((move,j)=>{
            var row=Enumerable.Range(0,repeats).Select(i=>scores[i*moves.Length+j]).ToArray();
            var totals=Enumerable.Range(0,5).Select(code=>row.Count(x=>x==code)).ToArray();
            string name=TwoPlyBattleSearch.Name(move,start,true,catalog);
            Console.WriteLine($"{move} {name} {string.Join('/',totals)}");
            return new {move,name,totals,row};
        }).ToArray();
        using var stream=new FileStream(output,FileMode.CreateNew);
        JsonSerializer.Serialize(stream,new {index,round=start.Round+1,repeats,visits,stats,results,
            network=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(networkFile))),
            firstReplies=responses.Where((_,i)=>i%moves.Length==0),turns},Options);
    }
}
