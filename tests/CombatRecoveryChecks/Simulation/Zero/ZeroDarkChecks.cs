using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    // Compare a single turn from each pre-action snapshot. Skill choices are
    // supplied by the log only in this regression check, never to the search.
    private void DarkChecks()
    {
        const int match=15;
        var log=Load(Matches[match]);
        var count=0;
        void Require(bool ok,string message)
        {
            if(!ok)throw new InvalidDataException(message);
            count++;
        }
        BattleSimulation.Turn Roll(int i,int a,int b,double roll=.5)
        {
            var sim=Create(Restore(match,log,i).State,new("核对",[],Roll:roll));
            Require(sim.PartialMoves.Length==0,"伊冥或暗黑孔雀技能不完整");
            var turn=sim.Play(a,b);
            Require(!sim.Unresolved,"分支没有结算");
            return turn;
        }
        for(int i=0;i<=10;i++)
        {
            var step=log.Steps[i];
            int Move(string side)
            {
                var x=step.Actions.First(a=>a.Side==side && a.Kind is "Switch" or "Skill");
                return x.SwitchTo is int slot?-slot:(int)x.Skill!.Value;
            }
            var result=Roll(i,Move("Mine"),Move("Rival"));
            var bench=step.After.Mine.Skip(1).Select(p=>(int)p.Hp).ToArray();
            Require(result.Mine.Hp.Skip(1).SequenceEqual(bench),$"R{step.Round} 场下不符 {result}");
            if(i<10)Require(result.Mine.Pp[3]==step.After.Mine[0].Slot4!.Pp,"轮尾PP不符");
            Console.WriteLine($"R{step.Round} 我方原后五只 {string.Join("/",bench)}");
        }
        var eye=Roll(15,3072,2482);
        Require(eye.Mine.Hp[5]==371 && eye.Rival.Stages[0]==-1,"暗黑之眼首段和血脉");
        var follow=Roll(16,3072,2481);
        Require(follow.Mine.Hp[5]==339 && follow.Mine.Pp[1]==1,"R17 续段叠删同一槽");
        var exhaust=Roll(17,3070,2483);
        Require(exhaust.Mine.Pp.SequenceEqual([12,0,6,0]),"R18 分删本回合和上回合技能");
        Require(Roll(18,3071,2483).Mine.Hp[5]==0,"R19 层岚第二层增威");
        Require(Roll(18,3069,2483,1).Mine.Hp[5]>0,"R19 先开瘴满雾抵挡最高威力与续段");
        var denied=Roll(20,3817,2481);
        Require(denied.Mine.Hp[4]==0 && denied.Mine.Pp[3]==4,"R20 补位后暗眼最后一段击杀，恶灵不能回血");
        Console.WriteLine($"伊冥和暗黑孔雀女王战报检查 {count} 项通过，R20 {denied}");
    }
}
