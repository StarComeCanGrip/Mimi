using System.Text.Json;
using System.Text.Json.Nodes;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    // Reproduce the recorded prefix, then change only the human action in one natural turn.
    private void ComparePlayerMoves(string path,int round)
    {
        using var doc=JsonDocument.Parse(File.ReadAllText(path));
        var root=doc.RootElement;
        int match=Array.IndexOf(Matches,root.GetProperty("source").GetString());
        if(match<0)throw new InvalidDataException("找不到原阵容");
        var opening=Restore(match,Load(Matches[match]),0).State;
        var steps=root.GetProperty("turns").EnumerateArray().ToArray();
        int target=Array.FindIndex(steps,t=>!t.GetProperty("replacement").GetBoolean()&&
            t.GetProperty("round").GetInt32()==round);
        if(target<0)throw new ArgumentException("回合不存在");
        var draws=steps.Take(target+1).Where(t=>!t.GetProperty("replacement").GetBoolean())
            .Select(t=>t.GetProperty("randomTurn").Deserialize<Frame.RandomTurn>()!).ToArray();
        var scenario=new SimLine("live",[],MineDraws:draws.Select(d=>d.MineDraw).ToArray(),
            RivalDraws:draws.Select(d=>d.RivalDraw).ToArray());
        var sim=Create(opening,scenario);
        for(int i=0;i<=target;i++)
        {
            var step=steps[i];
            if(!step.GetProperty("replacement").GetBoolean())
            {
                var draw=draws[(int)sim.State.Round];
                sim.WinTie=draw.MineWinsTie;
                sim.RefundCase=draw.RefundCase;
                sim.ExpelRoll=draw.ExpelRoll;
                sim.SkillRoll=draw.SkillRoll;
                sim.PowerDraw=draw.PowerDraw;
            }
            int ai=step.GetProperty("aiAction").GetInt32(),human=step.GetProperty("humanAction").GetInt32();
            if(i<target){Verify(sim.Play(ai,human));continue;}
            var results=new List<string>();
            var legal=sim.LegalActions(false);
            if(!legal.Contains(human))throw new InvalidDataException("原出招不可用");
            foreach(int move in legal)
            {
                var branch=sim.Fork();
                branch.WinTie=sim.WinTie;
                branch.RefundCase=sim.RefundCase;
                var result=branch.Play(ai,move);
                if(branch.Unresolved)throw new InvalidDataException("分支未结算");
                if(move==human)Verify(result);
                string name=TwoPlyBattleSearch.Name(move,sim.State,false,catalog);
                results.Add($"{(move==human?"实选":"备选")} {name}  玩家{result.Rival}  AI{result.Mine}  {string.Join(" ",result.Actions)}");
            }
            Console.WriteLine($"R{round} AI {step.GetProperty("ai").GetString()}");
            foreach(var line in results)Console.WriteLine(line);

            void Verify(BattleSimulation.Turn result)
            {
                if(!JsonNode.DeepEquals(JsonSerializer.SerializeToNode(result),
                    JsonNode.Parse(step.GetProperty("result").GetRawText())))
                    throw new InvalidDataException($"第 {i+1} 步与存档不符");
            }
        }
    }
}
