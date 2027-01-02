using MxClient.Core.Combat;

internal static class BattleResultChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        static SpiritState Pet(ushort hp,ushort max,byte? pp)
        {
            var pet=new SpiritState{Id=3362,Hp=hp,MaxHp=max};
            pet.SkillIds[0]=3810;
            if(pp.HasValue)pet.SetKnownPp(0,pp.Value);
            return pet;
        }
        void Case(uint round,SpiritState[] own,SpiritState[] enemy,int expected,BattleEndReason why,string label)
        {
            var state=new CombatModel().State;
            state.Round=round;
            state.MySpirits.AddRange(own);
            state.RivalSpirits.AddRange(enemy);
            bool ended=BattleResultRules.Resolve(state,out int score,out var reason);
            check(ended==(why!=BattleEndReason.Playing) && score==expected && reason==why,label);
            state.MySpirits.Clear();
            state.RivalSpirits.Clear();
            state.MySpirits.AddRange(enemy);
            state.RivalSpirits.AddRange(own);
            check(BattleResultRules.Resolve(state,out score,out reason)==ended && score==-expected && reason==why,label+"换边");
        }
        var empty=Pet(600,600,0);
        var last=Pet(1,100,1);
        var dead=Pet(0,100,16);
        var other=Pet(400,400,1);
        Case(179,[empty,last],[other],0,BattleEndReason.Playing,"场下最后1PP保留全队资格");
        Case(179,[empty,dead],[other],-1,BattleEndReason.EmptyPp,"阵亡宠物PP不参与结算");
        Case(179,[empty,Pet(22,300,null)],[other],0,BattleEndReason.Playing,"未知PP不判耗尽");
        Case(180,[empty,last],[other],1,BattleEndReason.Survivors,"180回合先比存活数");
        Case(180,[empty,empty.Copy()],[last],-1,BattleEndReason.EmptyPp,"180回合PP耗尽优先于人数");
        Case(180,[empty],[empty.Copy()],0,BattleEndReason.EmptyPp,"同时耗尽暂记平局");
        Case(180,[dead],[empty],-1,BattleEndReason.Knockout,"末招击杀优先于自身耗尽");
        Case(180,[Pet(1,3,1),Pet(2,3,1)],[Pet(5,10,1),Pet(10,20,1)],0,BattleEndReason.AverageHp,"比例精确相同");
        var shield=Pet(900,1000,1);
        shield.Shield=500;
        Case(180,[shield,Pet(1,100,1),dead],[Pet(50,100,1),Pet(50,100,1)],-1,
            BattleEndReason.AverageHp,"逐只比例取平均，不算护盾和阵亡宠物");
        Case(180,[Pet(501,1000,1)],[Pet(500,1000,1)],1,BattleEndReason.AverageHp,"百分比不截整");
        var salem=new SimPet(3362,600,[3812,3814,3813,3810],320,Talent:119,
            Panel:new(320,320,360,320),Pp:[1,0,0,0]);
        var idle=new SimPet(3238,3000,[1097,3439,3440,3438],250,Panel:new(240,410,240,410));
        var board=BattleLab.Load(new([],[salem],[idle]),catalog);
        var sim=new BattleSimulation(catalog,board,new("末PP回补",[]){ReplayFirst=true,RecordedAccuracy=true});
        var result=sim.Play(3812,1097);
        check(!result.Finished && result.Mine.Pp[0]>0,"主动消耗末PP后本回合回复成功仍继续");
        board.Round=179;
        sim=new BattleSimulation(catalog,board,new("末回合裁决",[]){ReplayFirst=true,RecordedAccuracy=true});
        check(sim.Play(3812,1097).Finished && sim.State.Round==180,"第180自然回合完成后裁决");
    }
}
