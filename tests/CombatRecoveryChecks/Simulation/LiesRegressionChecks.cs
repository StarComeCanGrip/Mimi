using MxClient.Core.Combat;

internal static class LiesRegressionChecks
{
    private sealed class ContextProbe(CombatCatalog catalog):ZeroSearch(catalog)
    {
        internal float[] Read(BattleSimulation sim,bool enabled)
        {
            int[] keys=[int.MinValue,0,-3306,-3229,1097,3665,3666,3667,3668];
            Vocabulary(enabled?[..keys,BattleContextKey]:keys,true);
            var result=new float[Width];
            Encode(sim.State,true,result,simulation:sim);
            return result;
        }
    }
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet liar=new(3306,300,[3665,3666,3667,3668],300,1000,Panel:new(300,300,360,300));
        SimPet idle=new(3229,2000,[1097],250,2000,Panel:new(300,300,300,300));
        BattleSimulation Game(int field=0,bool spent=false)
        {
            var board=BattleLab.Load(new([],[liar],[idle],Weather:field,WeatherLeft:4),catalog);
            board.Round=2;
            board.SimHistory=new(null,true,1,1,3667,false){Round=1};
            if(spent)board.SimHistory=new(board.SimHistory,true,1,1,3667,false,true){Round=2};
            return new(catalog,board,new("织魇帅帅",[]){ReplayFirst=true});
        }

        var pending=Game();
        var probe=new ContextProbe(catalog);
        var normal=probe.Read(pending,false);
        var upgraded=probe.Read(pending,true);
        pending.State.MyActive!.ImmuneExpel=true;
        check(normal.SequenceEqual(probe.Read(pending,false)) &&
            upgraded.Zip(probe.Read(pending,true)).Count(pair=>pair.First!=pair.Second)==1,
            "新词表可区分全队免驱逐，旧词表保持原输入");
        pending.State.MyActive.ImmuneExpel=false;
        var recorded=pending.State.MyActive!.Copy();
        recorded.Buffs.Clear();
        foreach(byte id in new byte[]{13,13,11,13,11})recorded.Buffs.Add(new BuffInfo(id,1,0));
        check(ZeroSearch.StatusTypes(recorded)==2 && recorded.Buffs.Count==5,
            "织魇帅帅的重复束缚、迷惑只向模型提供两项异常，保留回放原始条目");
        var end=pending.Play(3666,1097);
        var spent=Game(spent:true);
        var plain=spent.Play(3666,1097);
        check(end.Mine.Hp[0]>plain.Mine.Hp[0] && end.Rival.Hp[0]<plain.Rival.Hp[0],
            "剧幕读盘恢复未消费的末段并回精，观察到续段后不再触发");
        check(pending.State.MyActive!.Hp==end.Mine.Hp[0],"剧幕末段回精写入后续回合状态");
    }
}
