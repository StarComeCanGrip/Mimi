using MxClient.Core.Combat;

internal static class UnicornChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        var foe=new SimPet(1,4000,[1097,232],220,Panel:new(300,350,300,350));
        BattleSimulation Fight(uint id,ushort hp,bool immune=false)
        {
            var unicorn=new SimPet(id,hp,[1681,1679,1547,1575],420,800,Panel:new(400,400,400,400));
            var state=BattleLab.Load(new([], [unicorn],[foe,foe]),catalog);
            for(int j=1;j<4;j++)state.MyActive!.SetKnownPp(j,1);
            state.RivalActive!.Stages[1]=2;
            state.RivalActive.Stages[4]=-1;
            state.RivalActive.ImmuneDebuff=immune;
            return new(catalog,state,new("疾风角剑",[],ExpelChoice:0){ReplayFirst=true});
        }
        var king=Fight(2349,399);
        var kick=king.Play(1681,1097);
        check(kick.Rival.Active==2 && kick.Mine.Pp.Skip(1).All(v=>v==2) &&
            kick.Mine.Pp[0]==catalog.Skill(1681)!.PpMax-1,"王者独角兽驱逐且半血以下只回复其他技能");
        var guarded=Fight(2349,400);
        guarded.State.RivalActive!.ImmuneExpel=true;
        var blocked=guarded.Play(1681,1097);
        check(blocked.Rival.Active==1 && blocked.Mine.Pp.Skip(1).All(v=>v==1),
            "王者独角兽不能踢出受保护目标，恰好半血不回 PP");
        var star=Fight(2348,399);
        var heal=star.Play(1681,232);
        check(heal.Rival.Active==1 && heal.Mine.Hp[0]>399 && heal.Mine.Pp.Skip(1).All(v=>v==2),
            "星耀独角兽转换后手伤害并回复其他技能 PP");
        check(heal.Rival.Stages[1]==0 && heal.Rival.Stages[4]==-1,"疾风角剑只清除正面强化");
        var immune=Fight(2348,400,true);
        var keep=immune.Play(1681,1097);
        check(keep.Rival.Stages[1]==2,"疾风角剑不能强制清除免负目标的强化");
    }
}
