using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    // Offline diagnostic only. Two survivors vs one, keeper can switch to
    // an exhausted ally. Enumerate both outcomes before inspecting the policy.
    private void LastPpCheck(string folder,string name)
    {
        var (keys,model,panels)=ReadExternal(folder,name);
        Vocabulary(keys,panels);
        var output=new List<object>();
        foreach(int remaining in new[]{1,2,4})
        {
            SimPet keeper=new(3238,650,[3438,3439,3440,3441],355,
                Panel:new(430,350,300,350),Pp:[0,0,1,0]);
            SimPet reserve=new(3407,600,[3910,3912,3913,3911],315,
                Panel:new(350,350,350,350),Pp:[0,0,0,0]);
            SimPet foe=new(3362,850,[3810,3812,3813,3814],340,
                Panel:new(350,400,350,400),Pp:[6,0,0,0]);
            var board=BattleLab.Load(new([],[keeper,reserve],[foe]),catalog);
            board.CombatType=17;
            board.Round=(uint)(BattleResultRules.RoundLimit-remaining);
            var actual=Create(board,new("last pp",[]));
            int Outcome(bool save)
            {
                var fork=actual.Fork();
                for(int step=0;step<remaining;step++)
                {
                    fork.Advance(save?(step%2==0?-2:-1):3440,3810);
                    if(Done(fork.State,out int score))return score;
                }
                throw new InvalidDataException("missing adjudication");
            }
            int spend=Outcome(false),preserve=Outcome(true);
            if(spend!=-1 || preserve!=1)throw new InvalidDataException($"invalid last PP fixture {spend}/{preserve}");
            var tree=Search(new Frame(this,board),actual,0,null,model,64,new Random(421));
            output.Add(new{remaining,spend,preserve,policy=tree.A.MaxBy(a=>a.Prior)!.Move,
                search=Choose(tree.A),actions=tree.A.Select(a=>new{a.Move,a.Prior,a.Visits,a.Sum})});
        }
        Console.WriteLine(JsonSerializer.Serialize(output,Options));
    }
}

