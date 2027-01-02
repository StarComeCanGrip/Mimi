using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    // 从补位前的完整快照分支。对手只沿用下一回合已记录的主动指令，不套用原伤害或先后手。
    private void AuditEntry(string path,int slot,int move)
    {
        var game=JsonSerializer.Deserialize<BattleExperience>(File.ReadAllText(path))!;
        for(int i=0;i+1<game.Steps.Length;i++)
        {
            var entry=game.Steps[i];
            if(!entry.Before.Mine.Any(p=>p.Active && p.Hp==0))continue;
            var next=game.Steps[i+1];
            var rival=next.Actions.FirstOrDefault(a=>a.Side=="Rival" && a.Kind=="Skill");
            if(rival?.Skill is not uint skill){Console.WriteLine($"R{next.Round} 对手主动指令缺失");continue;}
            var board=BattleLab.RestoreTurn(game,i);
            board.CombatType=game.Mode;
            foreach(double roll in new[]{0,.5,1})
            {
                var sim=Create(board,new("补位推演",[],Roll:roll));
                if(!sim.LegalActions(true).Contains(-slot))break;
                sim.Play(-slot,sim.State.RivalActive!.Died?-(int)next.Before.Rival.Single(p=>p.Active).Index:0);
                if(!sim.LegalActions(true).Contains(move) || !sim.LegalActions(false).Contains((int)skill))
                {Console.WriteLine($"R{next.Round} 组合不可用");break;}
                int before=sim.State.MyActive!.Hp;
                var turn=sim.Play(move,(int)skill);
                var effect=sim.TeamBlessing(sim.State.MyActive!);
                Console.WriteLine($"R{next.Round} roll={roll} HP {before}->{sim.State.MyActive!.Hp} {string.Join(" ",turn.Actions)} 祝福={effect}");
            }
        }
    }
}
