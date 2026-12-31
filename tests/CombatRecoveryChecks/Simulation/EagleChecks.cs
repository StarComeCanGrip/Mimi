using MxClient.Core.Combat;

internal static class EagleChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check,SimPet plain)
    {
        var eagle=new SimPet(3250,700,[3463,3464,3465,3466],320,700,Panel:new(350,330,300,320));
        var dummy=plain with {Hp=1800,MaxHp=1800,Skills=[247,19,1442,1763]};
        BattleSimulation Make(SimPet? own=null,int field=0,SimLine? line=null)
            =>new(catalog,BattleLab.Load(new([], [own??eagle,plain],[dummy,plain],Weather:field,WeatherLeft:6),catalog),
                line??new("食猴鹰",[]));
        var guard=Make(eagle with {Hp=300},line:new("蔽日",[],MissMine:[2]));
        var opening=guard.Play(3463,247);
        check(eagle.Skills.All(id=>BattleSimulation.HasDedicatedRule(id)) && opening.Mine.Hp[0]==610 && opening.Mine.Guards is [4] &&
            opening.Mine.Stages is [1,1,0,0,1,0,0,0] && guard.State.WeatherId==6 &&
            guard.State.MyActive!.ImmuneDebuff,$"蔽日三强、净化回血、疾风和五回合防控 {opening} {guard.State.MyActive!.ImmuneDebuff}");
        var fatal=guard.Fork();
        fatal.State.MyActive!.Hp=7;
        check(fatal.Play(3464,1442).Mine.Hp[0]==0,"蔽日不预支低血盾救致死段");
        guard.State.MyActive!.Hp=207;
        var shield=guard.Play(3464,1442);
        check(shield.Mine.Hp[0]==200 && shield.Mine.Stages[1]==0 &&
            shield.Mine.Shield==(700-shield.Mine.Hp[0])*3/10 && shield.Rival.Stages[1]==-1,
            "蔽日逐段减伤、消耗物防起盾、掉项强降");
        var cry=Make(eagle with {Hp=200});
        cry.State.MyActive!.Stages[2]=3;
        cry.State.MyActive.Stages[3]=1;
        int before=cry.State.RivalActive!.KnownPpAt(1)!.Value;
        var cleared=cry.Play(3465,247);
        check(cleared.Mine.Hp[0]==560 && cleared.Mine.Stages is [1,0,0,0,0,0,0,0] &&
            cleared.Rival.Pp[1]==before-2 && cleared.Rival.Hp[1]==600,"鹰啸按项波及、清空后群删2、吸血并加物攻");
        var tax=Make();
        tax.State.MyActive!.Stages[0]=1;
        var charged=tax.Play(3465,19);
        var untaxed=Make();
        untaxed.State.MyActive!.Stages[0]=1;
        var changed=untaxed.Play(3465,247);
        check(charged.Rival.Pp[1]==before-3 && charged.Rival.Hp[0]==changed.Rival.Hp[0]-60 &&
            changed.Rival.Pp[0]==catalog.Skill(247)!.PpMax-3,"鹰啸当轮额耗且仅威力技能触发60");
        tax.Play(-2,247);
        check(!tax.State.RivalActive!.ExtraPp && tax.State.MySpirits[0].Eagle==null,"任一方离场解除鹰啸");
        var theft=Make(eagle with {Pp=[0,9,9,10]},8);
        theft.State.RivalActive!.Stages[3]=3;
        var stolen=theft.Play(3466,247);
        check(stolen.Mine.Pp[0]==1 && stolen.Rival.Stages[3]==1 && stolen.Mine.Stages[3]>=2 &&
            theft.State.WeatherId==8,"偷云按回补前空格判双倍偷强，环境仍在");
        var moon=Make();
        moon.State.RivalActive!.Stages[3]=3;
        moon.Play(3466,247);
        check(moon.State.RivalActive.Stages[3]==3 && moon.State.WeatherId==13 &&
            moon.State.MyActive!.Eagle?.TheftThrough==4,"血月召唤成功保留敌方强化，减疗独立计时");
        moon.Play(3463,-2);
        check(moon.State.MyActive!.Eagle?.TheftThrough==0,"目标离场解除偷云减疗");
        var combo=Make(eagle with {Pp=[3,1,5,5]});
        var bird=combo.State.MyActive!;
        bird.Stages[0]=3;bird.Stages[1]=-2;bird.Stages[4]=1;
        var first=combo.Play(3464,247);
        check(first.Mine.Stages.All(i=>i==0) && first.Rival.ControlLeft==3 && bird.Eagle is {Count:3,Bonus:45} &&
            combo.LegalActions(true) is [3464] && first.Mine.Pp[1]==0,"困兽记录正负项数，耗尽仍强制续段");
        var execute=combo.Fork();
        execute.State.RivalActive!.Hp=109;
        var killed=execute.Play(3464,0);
        check(killed.Rival.Hp[0]==0 && killed.Mine.Pp[1]==2 && bird.KnownPpAt(1)==0,"困兽严格低于阈值斩杀并全回2，分支独立");
        execute.Play(0,-2);
        var last=execute.Play(3464,247);
        check(last.Rival.Hp[1]==590 && last.Mine.Stages is [3,2,0,0,1,0,0,0] &&
            execute.State.MyActive!.Eagle?.Bonus==45,"补位不消耗续段，末轮命中返还并倒置负面");
        combo.State.RivalActive!.Hp=110;
        check(combo.Play(3464,0).Mine.Pp[1]==0,"阈值相等时不触发999和回补");
        var missed=Make(line:new("困兽错失",[],MissMine:[1,3]));
        missed.State.MyActive!.Stages[0]=2;
        var miss=missed.Play(3464,247);
        var follow=missed.Play(3464,247);
        var missLast=missed.Play(3464,247);
        check(miss.Rival.Hp[0]==1800 && follow.Rival.Hp[0]==1750 && missLast.Rival.Hp[0]==1750 &&
            missLast.Mine.Stages[0]==2 && missed.State.MyActive.Eagle!.Boosts==0,"困兽三轮各判命中，首轮未中不清强");
    }
}
