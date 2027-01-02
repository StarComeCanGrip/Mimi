using MxClient.Core.Combat;

internal static class YakChecks
{
    private sealed class Probe(CombatCatalog catalog):ZeroSearch(catalog)
    {
        internal (float Blood,float Rage,float Shadows,float Type,float Empty) Read(BattleSimulation sim,bool mine)
        {
            Vocabulary([int.MinValue,0,-3238,3438,3439,3440,3441,1097,..ContextKeys([0,94])],true);
            var x=new float[Width];
            Encode(sim.State,mine,x,simulation:sim);
            int Slot(int key)=>24+Array.IndexOf(ids,key);
            return (x[Slot(SlotTalentBase+188)],x[Slot(SlotBase)+Actions],x[Slot(SlotBase)+2*Actions],
                x[Slot(SlotKindBase+2*(int)BattleSimulation.MarkKind.Rage)],x[Slot(SlotBase+1)]);
        }
    }

    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet yak=new(3238,664,[3438,3439,3440,3441],350,Talent:94,Panel:new(550,370,260,400));
        SimPet idle=new(3238,4000,[1097,3439,3440,3438],310,Panel:new(240,410,240,410));
        BattleSimulation Game(SimPet pet,SimPet enemy,int field=0,string? mark=null,SimLine? line=null,
            bool reserves=false)
        {
            var board=BattleLab.Load(new([],reserves?[pet,idle]:[pet],reserves?[enemy,idle]:[enemy],
                Weather:field,WeatherLeft:5),catalog);
            if(mark!=null)board.MyActive!.TalentDisplayMarks["yak/self"]=new("yak_rage","怒火",null,true,mark);
            return new(catalog,board,line??new("赤翼牦牛",[]){RecordedAccuracy=true,ReplayFirst=true});
        }
        (float,float) Marks(BattleSimulation g)=>g.LadderMarks(g.State.MySpirits[0],g.State.RivalActive!);

        var gather=Game(yak with {Hp=300,MaxHp=664},idle,6);
        check(gather.ReadMarks(gather.State.MyActive!,gather.State.RivalActive!) is {Kind:BattleSimulation.MarkKind.Rage,First:0,Second:0}
            && gather.ReadMarks(gather.State.RivalActive!,gather.State.MyActive!).Kind==BattleSimulation.MarkKind.None,
            "反刍零怒与未带血脉分别编码");
        var guarded=gather.Play(3438,1097);
        check(gather.PartialMoves.Length==0 && guarded.Field==1 && guarded.FieldLeft==6 && guarded.Mine.Hp[0]==500 &&
            guarded.Mine.Pp[0]==5 && gather.State.MyActive!.Guards.Any(g=>g.SkillId==3438 && g.Turns==6),
            "20:15:06 R8 纳火斩勘回复200、耗1PP、开启六回合防控及暴晒");

        var attacker=idle with {Panel=new(9000,410,240,410)};
        var capped=Game(yak with {Shield=100},attacker);
        var limit=capped.Play(3438,3439);
        check(limit.Mine.Hp[0]==514 && limit.Mine.Shield==0 && Marks(capped)==(1f,0f),
            "反刍按原始伤害获得怒火，盾后精力损失上限150");

        var blocked=Game(yak with {Pp=[3,12,8,8]},idle,21,"怒火值 0/664 · 焰影 2/4");
        blocked.State.MyActive!.Stages[0]=-2;
        var chase=blocked.Play(3439,1097);
        check(chase.Field==21 && chase.Mine.Pp.SequenceEqual(new[]{4,11,9,9}) &&
            chase.Rival.Pp[1]==10 && chase.Mine.Stages[0]==3 && chase.Mine.Stages[1]==1 && chase.Mine.Stages[4]==1,
            "焰影逐日倒置负面，回复其他招，锁场失败时叠加群删并加防速");
        var late=Game(yak,idle,line:new("后手逐日",[]){RecordedAccuracy=true,ReplayFirst=false});
        late.Play(3439,1097);
        check(Marks(late)==(132/664f,0f),"焰影逐日后手获得两成最大精力的怒火");

        var wing=Game(yak,idle,mark:"怒火值 664/664 · 焰影 1/4");
        var target=wing.State.RivalActive!;
        target.Stages[1]=3;
        target.Stages[3]=2;
        target.ImmuneDebuff=true;
        var swept=wing.Play(3440,1097);
        check(swept.Rival.Stages[1]==0 && swept.Rival.Stages[3]==0 &&
            swept.Mine.Stages[1]==-3 && swept.Mine.Stages[3]==-3 && swept.Mine.Shield==50 && Marks(wing)==(1f,.5f),
            "焚云炽翼满怒强制清强，按清除等级和的一半向上取整降低双防并增加焰影");
        int wingHit=0;
        var light=Game(yak with {Hp=200,MaxHp=664},idle,line:new("焚云先手",[])
            {RecordedAccuracy=true,ReplayFirst=true,ObservePower=(mine,_,value)=>{if(mine)wingHit=value;}});
        var lightTurn=light.Play(3440,1097);
        int extra=Math.Min(120,(200+2*wingHit)/10);
        check(wingHit>0 && lightTurn.RivalLoss==wingHit+extra && Marks(light)==(extra/664f,0f),
            "焚云先手按当前精力和威力伤害追加等额固伤与怒火");

        var horn=Game(yak with {Hp=400,MaxHp=664,Pp=[3,7,8,5]},idle);
        horn.State.MyActive!.Stages[3]=-2;
        horn.State.MyActive!.Stages[4]=2;
        var pierce=horn.Play(3441,1097);
        check(pierce.Field==1 && pierce.Mine.Stages[0]==1 && pierce.Mine.Stages[3]==0 &&
            pierce.Mine.Stages[4]==0 && pierce.Rival.Stages[4]==-1 && Marks(horn)==(30/664f,0f) &&
            pierce.Mine.Pp.SequenceEqual(new[]{4,8,9,5}),"烜角穿魂低血加攻，净化返怒与PP，只将自身重置的类型降到对手");
        var missed=Game(yak,idle,line:new("烜角未中",[],MissMine:[1]){RecordedAccuracy=true,ReplayFirst=true});
        var whiff=missed.Play(3441,1097);
        check(whiff.Field==0 && whiff.Rival.Hp[0]==idle.Hp && whiff.Mine.Pp[3]==9, "烜角穿魂未中只耗自身PP");

        var repeat=Game(yak,idle,mark:"怒火值 664/664 · 焰影 2/4",reserves:true);
        var parked=repeat.Fork();
        parked.Play(-2,1097);
        var probe=new Probe(catalog);
        check(probe.Read(parked,true)==(1f,1f,.5f,1f,0f) && probe.Read(parked,false)==default,
            "换下火牛按阵容位置保留血脉、怒火和焰影，不串到接替者或对手");
        repeat.Play(3439,1097);
        var fork=repeat.Fork();
        var second=repeat.Play(3439,1097);
        repeat.Play(-2,3438);
        repeat.Play(-1,3438);
        check(Marks(fork)==(1f,.75f) && Marks(repeat)==(0f,0f) && second.Mine.Hp[0]==150,
            $"满怒叠到第四层即爆发，150盾抵消自伤，分支各自结算 {second}");

        var burst=Game(yak with {Shield=20},idle,mark:"怒火值 664/664 · 焰影 3/4",reserves:true);
        var exploded=burst.Play(3440,1097);
        check(Marks(burst)==(0f,0f) && exploded.Mine.Hp[0]==150 && exploded.Mine.Shield==0 &&
            exploded.Rival.Hp[1]==idle.Hp-200,"第三层满怒刷新150盾，再叠到四层当场爆发并波及后排");
        int hornHit=0;
        var consecutive=Game(yak with {Hp=320,MaxHp=654},idle,mark:"怒火值 654/654 · 焰影 0/4",
            line:new("连用烜角",[]){RecordedAccuracy=true,ReplayFirst=true,
                ObservePower=(mine,_,value)=>{if(mine)hornHit=value;}});
        var opening=consecutive.Play(3441,1097);
        var again=consecutive.Play(3441,1097);
        check(opening.Rival.Hp[0]-again.Rival.Hp[0]==hornHit+120 && Marks(consecutive)==(534/654f,.5f) &&
            again.Mine.Hp[0]==320+65+53 && again.Mine.Shield==50,
            $"连用先判满怒再消耗120并追加等额固伤，余534回53 {again}");

        var history=BattleLab.Load(new([],[yak],[idle]),catalog);
        var before=ExperienceBoard.Capture(history);
        var snapshot=before with {Mine=[before.Mine[0] with {Growth="怒火值 410～419/664 · 焰影 0/4"}]};
        var restoredBoard=BattleAdviceChecks.RestorePosition(new(59,snapshot,[],snapshot));
        var rageGame=new BattleSimulation(catalog,restoredBoard,new("纳火后怒火区间",[]));
        check(Marks(rageGame)==(410/664f,0f),"223359 R59 复算读取上回合记录的怒火区间");
        var uncertain=Game(yak,idle,mark:"怒火值 650～664/664");
        check(Marks(uncertain)==(650/664f,0f),"焰影不确定时仍从快照读取怒火区间");
        var prior=new ExperienceStep(1,before,[new("Rival",1,"Skill",1,1097),new("Mine",1,"Skill",1,3439)],before);
        var restored=new BattleSimulation(catalog,history,new("牦牛历史",[]){RecordedAccuracy=true,ReplayFirst=true});
        restored.History([prior],before with {Mine=[before.Mine[0] with {Growth="怒火值 100～200/664 · 焰影 1/4"}]});
        check(Marks(restored)==(132/664f,.25f),"历史按后手逐日重建怒火，快照区间约束怒火估值并恢复焰影");
        restored.Play(3439,1097);
        check(Marks(restored)==(99/664f,.25f),"恢复后继续按上次主动招判定连用");
    }
}
