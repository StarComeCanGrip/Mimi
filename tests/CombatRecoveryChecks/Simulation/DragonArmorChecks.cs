using MxClient.Core.Combat;

internal static class DragonArmorChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool,string> check)
    {
        SimPet dragon=new(3039,800,[1586,2942,2965,1540],300,1000,44,
            Pp:[2,5,5,5],Panel:new(300,300,300,300));
        SimPet target=new(3229,2000,[551,1540,1097],250,2000,Panel:new(300,300,300,300));
        var hits=new List<uint>();
        int power=0;
        BattleSimulation Game(SimPet? user=null,bool miss=false,SimEvent? history=null,
            SimLine.FollowRoll[]? followRolls=null,int field=0,SimPet[]? party=null,
            SimPet? enemy=null,bool first=true,Action<BattleState>? setup=null,double roll=.5)
        {
            hits.Clear();
            power=0;
            var board=BattleLab.Load(new([],party??[user??dragon],[enemy??target],Weather:field,WeatherLeft:6),catalog);
            setup?.Invoke(board);
            if(history!=null)
            {
                board.Round=history.Round;
                board.SimHistory=history;
            }
            return new(catalog,board,new("圣裁战龙王",[],Roll:roll,MissMine:miss?[1]:null)
            {
                ReplayFirst=first,
                FollowRolls=followRolls,
                ObservePower=(mine,id,n)=>{if(mine && n>0){hits.Add(id);power+=n;}}
            });
        }

        var armor=Game(dragon with{Talent=0,Skills=[1586,551,2965,1540]},setup:s=>s.MyActive!.Stages[4]=-1);
        var cast=armor.Play(1586,1540);
        int reflected=2000-cast.Rival.Hp[0];
        check(reflected>0 && reflected==1000-cast.Mine.Hp[0] &&
            cast.Mine.Stages[4]==0 && armor.State.MyActive!.ImmuneDebuff,
            "龙鳞战甲首回合净化负面、回血、防负面，并反弹所受威力伤害");
        var secondArmor=armor.Play(551,1540);
        check(secondArmor.Rival.Hp[0]<cast.Rival.Hp[0] &&
            armor.Play(551,1540).Rival.Hp[0]==secondArmor.Rival.Hp[0],"龙鳞战甲仅反弹两回合");
        var blocked=Game(enemy:target with{Skills=[258]}).Play(1586,258);
        check(blocked.Mine.Hp[0]==1000 && blocked.Rival.Hp[0]==2000,"龙魂减伤可减至0，龙鳞战甲反弹量为0");

        var layered=Game(dragon with{Shield=20}).Play(1586,1540);
        check(layered.Mine.Shield==0 && 2000-layered.Rival.Hp[0]==1000-layered.Mine.Hp[0]+20+85,
            $"龙鳞战甲反伤取龙魂减免前威力，龙魂在护盾之后扣减 {layered}");

        SimPet ice=new(3447,430,[4001,3998,3997,3999],351,687,137,
            Panel:new(187,351,520,441),Pp:[11,9,4,8]);
        SimPet replayDragon=new(3039,532,[2965,1540,1586,2942],293,723,44,
            Panel:new(464,347,270,510),Pp:[10,11,2,8]);
        var priorArmor=new SimEvent(null,true,1,1,1586,false){Round=1};
        var priorMirror=new SimEvent(priorArmor,false,1,1,3999,false){Round=2};
        var replayArmor=Game(user:replayDragon,enemy:ice,field:3,history:priorMirror,roll:1,setup:s=>
        {
            s.RivalActive!.FrostDragonEntryTier=6;
            s.RivalActive.GetOrCreateGuard(3997).SetDuration(5);
        }).Play(1586,4001);
        check(replayArmor.Rival.Hp[0]==0 && replayArmor.Mine.Hp[0]>0 && replayArmor.Mine.Pp.SequenceEqual([10,11,1,8]),
            $"碎镜处于裂镜窗口时，衔溟被战甲反弹击倒，没有群删或裂镜续段 {replayArmor}");

        var boost=Game().Play(1540,551);
        check(boost.Mine.Stages[0]==1 && boost.Mine.Stages[4]==1 && hits.SequenceEqual(new uint[]{1540}),
            "苍龙追月在命中时强化物攻和速度");
        var miss=Game(miss:true).Play(1540,551);
        check(miss.Mine.Stages[0]==0 && miss.Mine.Stages[4]==0 && hits.Count==0,
            "苍龙追月未命中时无强化和伤害");

        var martial=Game();
        martial.Play(1586,551);
        var martialCast=martial.Play(2965,551);
        check(martialCast.Mine.Pp[0]==2 && martialCast.Mine.Pp[1]==6 &&
            martialCast.Mine.Pp[2]==4 && martialCast.Mine.Pp[3]==6,"双武技能回复武震寰宇以外的PP");
        martial.Play(1540,551);
        martial.Play(1540,551);
        check(hits.Count(id=>id==2965)==3,"武震寰宇以龙鳞战甲基础先手15触发两次续段");

        var initial=new SimEvent(null,true,1,1,1586,false){Round=1};
        var martialEvent=new SimEvent(initial,true,1,1,2965,false){Round=2};
        var restored=Game(history:martialEvent);
        restored.Play(1540,551);
        restored.Play(1540,551);
        check(hits.Count(id=>id==2965)==2,"重建录像状态后保留武震寰宇的两个待结算续段");
        var missedTail=Game(history:martialEvent,followRolls:[new(1,true,2965,false,true)]);
        missedTail.Play(1540,551);
        missedTail.Play(1540,551);
        check(hits.Count(id=>id==2965)==1,"武震寰宇续段未命中时消耗一次续段且不造成威力伤害");

        var lower=Game();
        lower.Play(1540,551);
        var martialDrain=lower.Play(2965,551);
        lower.Play(1540,551);
        check(hits.Count(id=>id==2965)==1 && martialDrain.Rival.Pp[0]==catalog.Skill(551)!.PpMax-3,
            "武震寰宇按苍龙追月基础先手9删除1PP");
        var slowed=Game(enemy:target with{Skills=[2882,551]});
        slowed.Play(1540,2882);
        var tiedPriority=slowed.Play(2965,551);
        check(tiedPriority.Rival.Pp[1]==catalog.Skill(551)!.PpMax-1,
            "武震寰宇受减先手后与上回合实际先手相同，删PP量为0");

        var low=Game(dragon with{Hp=450}).Play(2942,551);
        check(low.Mine.Shield==Math.Min(150,power*3/10) && power>0 &&
            2000-low.Rival.Hp[0]==power+low.Mine.Shield,"低血圣裁龙魂只追加一次固伤和等额盾");

        var reset=Game(setup:s=>s.MyActive!.Stages[4]=1).Play(2942,551);
        check(reset.Mine.Hp[0]==500 && reset.Mine.Shield==150 && reset.Mine.Stages[4]==0,
            "踏绛龙行成功重置强化后扣至半血并加盾");
        var locked=Game(setup:s=>
        {
            s.MyActive!.Stages[4]=1;
            s.MyActive.StageLockTurns=2;
        }).Play(2942,551);
        check(locked.Mine.Hp[0]==800 && locked.Mine.Shield==0 && locked.Mine.Stages[4]==1,
            "踏绛龙行重置强化失败时不扣血也不加盾");

        var allies=new[]{dragon with{Hp=450},dragon,dragon,dragon};
        var fieldBoost=Game(field:10,party:allies).Play(1540,551);
        check(fieldBoost.FieldLeft==7,"四龙且半血时，两项血脉分别延长龙阵");
        check(Game(party:allies).Play(1540,551).Field==10,"场地空白时四龙或半血威力召唤龙阵");
        var twoAttacks=target with{Skills=[1540,258,551]};
        var drain=Game(field:10,enemy:twoAttacks).Play(1586,1540);
        check(drain.Rival.Pp[0]==catalog.Skill(1540)!.PpMax-2 &&
            drain.Rival.Pp[1]==catalog.Skill(258)!.PpMax-1 &&
            drain.Rival.Pp[2]==catalog.Skill(551)!.PpMax,"龙阵删除非龙系对手全部威力技能PP");
        var dragonEnemy=dragon with{Talent=0};
        var singleDrain=Game(field:10,enemy:dragonEnemy).Play(1586,1540);
        check(singleDrain.Rival.Pp.SequenceEqual(new[]{2,5,5,3}),"龙阵只删除龙系对手对应威力技能PP");

        SimPet jade=ice with {Hp=190,Skills=[3998,3999,4001,3997],Pp=[3,3,3,3],Talent=0};
        SimPet ally=new(2383,650,[1665,1094],300,Pp:[0,2]);
        var frostBoard=BattleLab.Load(new([], [jade,ally,ally], [target with {Panel=new(120,300,300,300)}]),catalog);
        frostBoard.MyActive!.FrostPact=9;
        frostBoard.MyActive.Stages[4]=-2;
        frostBoard.MyActive.Buffs.Add(new(3,1,0));
        var frost=new BattleSimulation(catalog,frostBoard,new("碎琼解控与冰系回补",[]){ReplayFirst=true});
        var firstJade=frost.Play(3998,1540);
        check(firstJade.Rival.Hp[0]==1700 && frost.State.MyActive!.FrostPact==4 && frost.State.MyActive.FrostDragonIceFrost &&
            frost.State.MyActive.FrostDragonRecordedPower==catalog.Skill(1540)!.PowerValue &&
            firstJade.Mine.Stages[2]==1 && firstJade.Mine.Stages[4]==0 &&
            firstJade.Mine.Pp.SequenceEqual([3,6,6,6]) && frost.State.MySpirits.Skip(1).All(p=>p.KnownPpAt(0)==1),
            $"碎琼净化固伤、记录对手后手威力并按队伍顺序回补空槽 {firstJade}");

        var entryBoard=BattleLab.Load(new([], [ice with {Hp=687},ally with {Pp=[3,3]},ally], [target]),catalog);
        var visit=new BattleSimulation(catalog,entryBoard,new("碎镜入场与场下叠契",[]){ReplayFirst=true});
        check(visit.State.MyActive is {FrostPact:0,FrostDragonEntryTier:6,Shield:90,ImmuneExpel:true} &&
            visit.State.MySpirits.Skip(1).All(p=>!p.ImmuneExpel),"碎镜首发六层并且只有自身免驱逐");
        visit.Play(-2,551);
        check(!visit.State.MySpirits[0].ImmuneExpel,"碎镜下场时失去自身免驱逐");
        visit.Play(1094,551);
        check(visit.State.MySpirits[0].FrostPact==2,"场上冰系队友主动出冰系威力技能，碎镜叠两层霜契");
        var reserve=visit.ReadReserveMarks(visit.State.MySpirits[0],visit.State.RivalActive!);
        check(reserve.Kind==BattleSimulation.MarkKind.Frost && reserve.First==2/15f && reserve.Second==0,
            "后排冰龙王输入叠契两层，登场档位随换下清零");
        visit.State.MySpirits[0].FrostPact=15;
        visit.State.MySpirits[0].FrostDragonIceFrost=true;
        var entry=visit.Play(-1,551);
        check(entry.Mine.Shield==180 && visit.State.MyActive is {FrostPact:9,FrostDragonEntryTier:12,FrostDragonIceFrost:false,ImmuneExpel:true},
            "十二层入场消耗最多十二层、冰霜返还六层并给180点盾");
    }
}
