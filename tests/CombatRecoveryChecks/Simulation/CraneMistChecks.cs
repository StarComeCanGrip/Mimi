using MxClient.Core.Combat;

internal static class CraneMistChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool, string> check)
    {
        SimPet crane = new(3266, 679, [3495, 3496, 3494, 3497], 423, Talent: 98,
            Panel: new(376, 285, 192, 297));
        SimPet mist = new(3294, 722, [3633, 1743, 3631, 3634], 350, Talent: 71,
            Panel: new(160, 460, 365, 420));

        BattleState Board(SimPet actor, SimPet target, int left) =>
            BattleLab.Load(new([], [actor], [target], Weather: 14, WeatherLeft: left), catalog);

        bool HasThirdWave(bool damaged)
        {
            var board=Board(crane,mist with {Hp=3000,MaxHp=3000,Skills=[]},0);
            board.Round=11;
            var read=new DuelReading(3266,3294,0,1,0,false);
            SimEvent.Append(board,false,1,3634,round:10,reading:read);
            if(damaged)SimEvent.Append(board,false,1,3633,round:10,follow:true,targetLoss:10);
            SimEvent.Append(board,true,1,3496,round:10,reading:read);
            SimEvent.Append(board,true,1,3494,round:11);
            SimEvent.Append(board,true,1,3496,round:11,follow:true);
            bool fired=false;
            var game=new BattleSimulation(catalog,board,new("平波第三段",[])
            {
                ReplayFirst=true,ObservePower=(mine,id,_)=>fired|=mine && id==3496
            });
            game.Play(3497,0);
            return fired;
        }
        check(HasThirdWave(false),"204024 R12 后手未受伤，平波加速后仍有第三段");
        check(!HasThirdWave(true),"平波出招前被带出招打伤，不延长第三段");
        int Wave(bool first)
        {
            var bird=crane with {Hp=100,MaxHp=1000,Talent=0,Pp=[1,1,1,2]};
            var board=Board(bird,bird with {Hp=2000,MaxHp=6000},0);
            board.Round=1;
            SimEvent.Append(board,true,1,3496,round:1);
            int power=0;
            var game=new BattleSimulation(catalog,board,new("平波续段",[])
            {
                ReplayFirst=first,ObservePower=(mine,id,n)=>{if(mine && id==3496)power=n;}
            });
            var turn=game.Play(3497,3497);
            // 首段已有一层共鸣，浮影与续段各按 105% 回复，合计 525 + 84。
            check(power>0 && turn.Mine.Hp[0]==709 && turn.Mine.Pp.SequenceEqual([2,1,2,2]) &&
                turn.Rival.Hp[0]+power==(first?4950:5000),
                $"平波续段回复80、返其他技能1PP，只有先手时降疗50 {turn}");
            return power;
        }
        check(Wave(false)>Wave(true),"平波后手续段额外提升20威力");
        void LethalWave(bool follow)
        {
            var board=BattleLab.Load(new([], [crane with {Skills=[3495,3496,551,3497]}],
                [mist with {Hp=1,Skills=[]}]),catalog);
            board.Round=1;
            board.MyActive!.GetOrCreateGuard(3497).SetDuration(4);
            board.MyActive.GetOrCreateGuard(3495).SetDuration(3);
            if(follow)SimEvent.Append(board,true,1,3496,target:1,round:1);
            var sim=new BattleSimulation(catalog,board,new("平波击倒时的两个倒计时",[]));
            var turn=sim.Play(follow?551:3496,0);
            var guards=sim.State.MyActive!.Guards;
            check(turn.Rival.Hp[0]==0 && guards.Single(g=>g.SkillId==3497).Turns==4 &&
                guards.Single(g=>g.SkillId==3495).Turns==(follow?2:3),
                $"平波击倒时浮影不扣，飞龙仅在续段击倒时扣一次 {follow} {turn}");
        }
        LethalWave(false);
        LethalWave(true);
        int AfterWave(bool acted)
        {
            var medea=new SimPet(2928,132,[2649,2647],320,735);
            var board=BattleLab.Load(new([], [crane with {Skills=[]}],[mist,medea]),catalog);
            board.Round=12;
            board.RivalActiveIndex=2;
            SimEvent.Append(board,false,1,-2,round:12);
            SimEvent.Append(board,true,1,3497,target:2,round:12);
            SimEvent.Append(board,true,1,3496,target:2,round:12,follow:true);
            if(acted)SimEvent.Append(board,false,2,2649,target:1,round:12);
            var sim=new BattleSimulation(catalog,board,new("平波补位",[]){ReplayFirst=false});
            return sim.Play(0,2647).Rival.Hp[1];
        }
        check(AfterWave(true)==382 && AfterWave(false)==432,
            "平波先手降疗判定跳过同回合补位，单侧记录无法确认顺序时不推断降疗");

        var spent=BattleLab.Load(new([], [crane], [mist with {Hp=3000,MaxHp=3000,Skills=[]}]),catalog);
        spent.MyActive!.Chorus=4;
        spent.MyActive.Stages[0]=2;
        int dealt=0;
        var spentGame=new BattleSimulation(catalog,spent,new("满共鸣先手",[])
            {ReplayFirst=true,ObservePower=(mine,id,n)=>{if(mine && id==3494)dealt=n;}});
        var once=spentGame.Play(3494,0);
        check(dealt>0 && once.RivalLoss==dealt && once.Field!=14 && spentGame.State.MyActive!.Chorus==1,
            "先手满层鹤鸣九皋先耗共鸣，扬灵不再按四层追伤");

        var rising = Board(crane with { Hp = 350, MaxHp = 679 }, mist with { Hp = 142, MaxHp = 722 }, 5);
        rising.Round = 29;
        rising.WeatherEndRound = 34;
        rising.MyActive!.Chorus = 3;
        SimEvent.Append(rising, true, 1, 3496, target: 1, round: 29);
        int tail = 0;
        var opening = new BattleSimulation(catalog, rising, new("R30 验证腾雾游空与飞龙激濑", [])
        {
            ReplayFirst = false,
            ObservePower = (mine, id, damage) => { if (mine && id == 3496) tail = damage; }
        });
        var defended = opening.Play(3495, 3634);
        check(defended.Field == 14 && defended.FieldLeft == 4 && defended.Rival.Shield == 0 &&
            defended.Rival.Hp[0] == 503 - 20 - tail && defended.Mine.Hp[0] == 350 + 184 + 6 + 80 &&
            opening.LadderMarks(opening.State.MyActive!, opening.State.RivalActive!) == (.25f, .75f),
            $"R30 迷宫先扣20盾，飞龙穿剩余80盾打20，六个狩猎印记 {defended}");

        var refresh = Board(crane with { Panel = new(100, 285, 192, 297) }, mist with { Hp = 443, MaxHp = 722 }, 4);
        refresh.MyActive!.Chorus = 4;
        refresh.RivalActive!.Stages[4] = -2;
        var full = new BattleSimulation(catalog, refresh, new("R31 迷宫减伤", []) { ReplayFirst = false })
            .Play(3494, 3634);
        check(full.Field == 14 && full.Rival.Hp[0] == 722 && full.Rival.Shield == 97,
            $"R31 迷宫及扬灵翩仙双段各扣一盾 {full}");

        var shattered = Board(crane, mist with { Shield = 97 }, 3);
        shattered.MyActive!.Chorus = 4;
        shattered.MyActive.Stages[4] = 1;
        shattered.MyActive.ImmuneDebuff = true;
        shattered.RivalActive!.Stages[4] = -2;
        shattered.RivalActive.GetOrCreateGuard(3634).SetDuration(6);
        int openingPower = 0;
        var afterPower = new BattleSimulation(catalog, shattered, new("R32 威力打破旧盾", [])
        {
            ReplayFirst = true,
            ObservePower = (mine, id, damage) => { if (mine && id == 3496) openingPower = damage; }
        }).Play(3496, 3633);
        check(openingPower > 97 && afterPower.Field == 14 && afterPower.FieldLeft == 2 &&
            afterPower.Rival.Hp[0] == 722 + 97 - openingPower - 80 && afterPower.Rival.Shield == 100 &&
            afterPower.Mine.Stages[4] == 0 && afterPower.Mine.Stages[3] == -1,
            $"R32 平波鹤唳破盾后浪涌虹流保留迷宫，扣80再补100盾 {afterPower}");

        var drained = Board(crane with { Hp = 625, MaxHp = 679, Pp = [3,3,3,0] },
            mist with { Hp = 550, MaxHp = 722, Shield = 100, Pp = [5,1,7,0] }, 2);
        drained.MyActive!.Chorus = 3;
        drained.MyActive.ImmuneDebuff = true;
        drained.RivalActive!.Stages[4] = -2;
        drained.RivalActive.GetOrCreateGuard(3634).SetDuration(5);
        var broken = new BattleSimulation(catalog, drained, new("R33 旧盾被先手打破", []) { ReplayFirst = true })
            .Play(3495, 3633);
        check(broken.Rival.Pp.SequenceEqual([2,0,5,0]),"R33 飞龙激濑一个空槽群删2，浪涌虹流另扣自然消耗");
        check(broken.Field == 14 && broken.FieldLeft == 1 && broken.Rival.Hp[0] == 410 &&
            broken.Rival.Shield == 100 && broken.Mine.Stages[4] == 0 && broken.Mine.Stages[3] == -1,
            $"R33 浪涌虹流读取破盾后的状态，保留迷宫，扣80再补100盾 {broken}");

        var shielded = Board(crane, mist with { Shield = 200 }, 3);
        shielded.RivalActive!.GetOrCreateGuard(3634).SetDuration(5);
        var cleared = new BattleSimulation(catalog, shielded, new("浪涌有盾分支", []) { ReplayFirst = true })
            .Play(3495, 3633);
        check(cleared.Field == 0 && cleared.Rival.Shield > 0,
            "浪涌虹流有剩余旧盾时仍清除迷宫并保留腾雾护盾");
    }
}
