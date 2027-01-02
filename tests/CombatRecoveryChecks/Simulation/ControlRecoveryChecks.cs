using MxClient.Core.Combat;

internal static class ControlRecoveryChecks
{
    private sealed class Probe(CombatCatalog catalog):ZeroSearch(catalog)
    {
        internal (bool switched,long branch) Resolve(BattleState board,int seed,int? paired=null)
        {
            var game=new Frame(this,board,paired);
            int round=0;
            long branch=game.Play(3412,-2,ref round,new Random(seed),catalog,searching:paired==null);
            return (game.Sim.State.RivalActiveIndex==2,branch);
        }
    }

    internal static void Run(CombatCatalog catalog, Action<bool,string> check)
    {
        SimPet attacker=new(2941,3000,[2636,3412,437,1948],550);
        SimPet target=new(2941,5000,[551,1097],180);
        BattleSimulation Game(int draw,SimPet? actor=null,SimPet? other=null) =>
            new(catalog,BattleLab.Load(new([], [actor??attacker],[other??target,target]),catalog),
                new("控制解除",[]){ReplayFirst=true}){SkillRoll=draw};
        int thaws=0;
        // 枚举每个 5% 档，第二个抽样固定为不解除，避免把下轮解冻算成秒解。
        for(int i=0;i<20;i++)
        {
            int draw=159980+i;
            var ice=Game(draw);
            if(ice.Play(3412,-2).Rival.Active==2)thaws++;
            else check(ice.LegalActions(false) is [0],"未秒解不能执行已提交的换宠");
        }
        check(thaws==2,$"冰冻首回合恰好 2/20 可以秒解，实际 {thaws} {Game(159980).Play(3412,-2)} {Game(159999).Play(3412,-2)}");
        var frameBoard=BattleLab.Load(new([], [attacker],[target,target]),catalog);
        var probe=new Probe(catalog);
        var outcomes=Enumerable.Range(0,80).Select(i=>probe.Resolve(frameBoard,i)).ToArray();
        check(outcomes.Any(x=>x.switched) && outcomes.Any(x=>!x.switched),
            "训练搜索帧覆盖秒解和停动两种结果");
        check(Enumerable.Range(0,16).All(i=>probe.Resolve(frameBoard,1,i).switched==probe.Resolve(frameBoard,2,i).switched),
            "固定对测种子时控制解除不受模型取样影响");
        foreach(int id in new[]{2636,437,1948})
        {
            int recoveries=0;
            for(int i=0;i<20;i++)
            {
                var sim=Game(159980+i);
                var turn=sim.Play(id,-2);
                check(turn.Rival.Active==1,$"{id} 首次停动必定拦截已选换宠");
                if(sim.LegalActions(false).Contains(-2))recoveries++;
            }
            check(recoveries==10,$"{id} 第二次行动前自然解除恰好 10/20，实际 {recoveries}");
        }
        var sleeper=attacker with {Skills=[1948,437,1266,551]};
        foreach(int id in new[]{437,1948})
        {
            var sim=Game(159999,sleeper);
            sim.Play(id,-2);
            var before=sim.State.RivalActive!.Hp;
            var hit=sim.Fork().Play(1266,0);
            check(hit.Rival.Hp[0]<before && (hit.Rival.ControlLeft==0)==(id==437),
                $"受威力伤害只解除催眠，不解除沉睡 {id} {hit}");
        }
        var fear=Game(159999,attacker with {Skills=[2636,551]});
        fear.Play(2636,-2);
        for(int k=2;k>=0;k--)
            check(fear.Play(551,0).Rival.ControlLeft==k,"恐惧自然解除连续失败，第四次停动后必解");
        foreach(int id in new[]{437,1948})
        {
            var state=BattleLab.Load(new([], [sleeper], [target]),catalog);
            state.Round=2;
            state.RivalActive!.Buffs.Add(new BuffInfo(1,1,0));
            SimEvent.Append(state,true,1,id,target:1,round:1);
            state.SimHistory=SimEvent.ObserveControl(state.SimHistory,false,1,1,1,false);
            SimEvent.Append(state,true,1,551,target:1,round:2);
            state.SimHistory=SimEvent.ObserveControl(state.SimHistory,false,1,1,2,false);
            var sim=new BattleSimulation(catalog,state,new("还原睡眠类别",[])){SkillRoll=159999};
            check((sim.Play(1266,0).Rival.ControlLeft==0)==(id==437),$"连续两轮的同一睡眠状态由首次施加招式判断 {id}");
        }
        foreach(ushort species in new ushort[]{4,1494,2941})
        {
            var actor=attacker with {Species=species,Skills=[1266,1394]};
            foreach(int skill in new[]{1266,1394})
            {
                var board=BattleLab.Load(new([], [actor],[target]),catalog);
                board.RivalActive!.Buffs.Add(new BuffInfo(4,1,0));
                var sim=new BattleSimulation(catalog,board,new("受击解冻",[])){SkillRoll=159999};
                var turn=sim.Play(skill,0);
                check(turn.RivalLoss>0 && (turn.Rival.ControlLeft==0)==(species!=2941 && skill==1266),
                    $"按攻击宠物本系判断解冻，固伤不解 {species}/{skill} {turn}");
            }
        }
        var icePet=target with {Species=3229};
        check(Game(159999,other:icePet).Play(3412,-2).Rival.Active==2 &&
            Game(159999,other:icePet).Play(437,-2).Rival.Active==1,"冰系免疫冰冻，仍可被催眠");
    }
}
