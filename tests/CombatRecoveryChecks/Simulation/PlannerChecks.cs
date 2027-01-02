using MxClient.Core.Combat;

internal static class PlannerChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool,string> check)
    {
        SimPet dog=new(2108,604,[437,1405,1140,1406],300,604,11);
        SimPet idle=new(3229,2500,[551,1097,1207,437],180);
        BattleSimulation Game(int roll,SimPet? actor=null,SimPet? rival=null,Action<BattleState>? setup=null)
        {
            var board=BattleLab.Load(new([], [actor??dog], [rival??idle]),catalog);
            setup?.Invoke(board);
            return new(catalog,board,new("狗头策划小北",[]){ReplayFirst=true}){SkillRoll=roll};
        }
        check(dog.Skills.All(id=>BattleSimulation.HasDedicatedRule(id)), "小北实战四招均已建模");
        var recoil=Game(4).Play(1405,1097);
        check(recoil.Mine.Hp[0]==60 && recoil.Rival.Hp[0]<2500,"篡改数据先攻击，自损至零后野性回60");
        check(Game(4,dog with {Talent=0}).Play(1405,1097).Mine.Hp[0]==0,"无野性血脉不会自损后复起");
        check(Game(4,dog with {Shield=100}).Play(1405,1097).Mine.Hp[0]==160,"篡改数据自损先扣盾");
        check(Game(0,dog with {Hp=300}).Play(437,1097).Mine.Hp[0]==360,"野性也在变化技能后回复60");
        var purge=Game(3).Play(1405,1097);
        check(purge.Rival.Pp[0]==Math.Max(0,catalog.Skill(551)!.PpMax-5) &&
              purge.Rival.Pp[2]==Math.Max(0,catalog.Skill(1207)!.PpMax-5),"篡改数据群删五PP");
        var victim=dog with {Hp=2000,MaxHp=2000,Talent=0};
        int Loss(int roll) => 2000-Game(roll,rival:victim).Play(1405,437).Rival.Hp[0];
        int ordinary=Loss(3);
        check(Loss(1)==ordinary+175 && Loss(2)==ordinary+175,"被动免异常，诅咒或冰冻失败各追加175固伤");
        var safe=Game(0,dog with {Hp=150},setup:s=>s.MyActive!.Stages[1]=-2);
        var full=safe.Play(1406,1097);
        check(full.Mine.Hp[0]==604 && full.Mine.Stages[1]==0 && safe.State.MyActive!.ImmuneDebuff &&
              safe.State.MyActive.Guards.Any(g=>g.SkillId==1406 && g.Turns==6),"策划特权净化回满并免负面6回合");
        int Hit(bool protect)
        {
            var sim=Game(3,rival:victim,setup:s=>{
                var guard=s.RivalActive!.GetOrCreateGuard(1406);
                if(protect)guard.SetDuration(6);else guard.Permanent=true;
            });
            return 2000-sim.Play(1405,437).Rival.Hp[0];
        }
        check(Hit(false)==ordinary && Hit(true)==Math.Max(1,ordinary/3),"策划特权只有主动期间减免三分之二威力伤害");
        var restored=Game(3,rival:victim,setup:s=>{
            s.RivalActive!.GetOrCreateGuard(1406).Permanent=true;
            s.Round=2;
            var guard=new SimEvent(null,false,1,1,1406,false){Round=1};
            s.SimHistory=new(guard,false,1,1,437,false){Round=2};
        });
        check(restored.State.RivalActive!.Guards.Any(g=>g.SkillId==1406 && g.Turns==5) &&
              restored.State.RivalActive.ImmuneDebuff,"永久标记与主动减伤同编号时，从前序行动还原剩余回合");
        check(Game(0).Play(1405,1207).Mine.Hp[0]>Game(3).Play(1405,1207).Mine.Hp[0],"虚弱分支降低后手威力伤害");
    }
}
