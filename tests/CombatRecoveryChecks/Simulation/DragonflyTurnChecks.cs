using MxClient.Core.Combat;

internal static class DragonflyTurnChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet fly=new(3305,900,[3653,3655,551,1097],380,Panel:new(360,350,420,350));
        SimPet dummy=new(3229,6000,[551],260,Panel:new(310,350,300,350));
        SimPet trickster=fly with {Skills=[551,3654,3655,1457]};
        var revealTarget=dummy with {Hp=950,MaxHp=1000,Skills=[551,1097,1763]};
        BattleSimulation RevealGame(int draw,bool miss=false,bool empty=false)
        {
            var state=BattleLab.Load(new([], [trickster,dummy],[revealTarget,dummy]),catalog);
            state.RivalActive!.Stages[3]=-2;
            state.MyActive!.Stages[0]=1;
            if(empty)state.MyActive.SetKnownPp(3,0);
            return new(catalog,state,new("揭幕",[],MissMine:miss?[1]:null){ReplayFirst=true}){SkillRoll=draw};
        }
        int[] outcomes=new int[4];
        for(int i=0;i<20;i++)
        {
            var sim=RevealGame(i);
            var result=sim.Play(3654,551);
            outcomes[sim.RevealRolls]++;
            check(result.Rival.Hp[1]==5920 && (i<9?result.Rival.Hp[0]==750 && result.Mine.Stages[0]==1:
                i<18?result.Rival.Hp[0]==1000 && result.Mine.Stages.Take(7).All(x=>x>0):
                result.Rival.Hp[0]==950 && result.Mine.Stages[0]==1),
                $"揭幕分支{i}先回血和溢出波及，然后独立结算一项");
        }
        check(outcomes.SequenceEqual([0,9,9,2]),"揭幕固伤、全强、倒疗概率45/45/10");
        var reverse=RevealGame(19);
        reverse.Play(3654,551);
        check(reverse.Play(551,1763).Rival.Hp[0]==650 && reverse.Play(551,1763).Rival.Hp[0]==950,
            "揭幕倒疗持续发动当轮及下一轮");
        var leave=RevealGame(19);
        leave.Play(3654,551);
        check(leave.Play(-2,1763).Rival.Hp[0]==1000,"揭幕使用方离场即解除倒疗");
        var selfBoard=BattleLab.Load(new([], [trickster with {Skills=[3654,1763]}],[revealTarget]),catalog);
        var reverseMine=new BattleSimulation(catalog,selfBoard,new("双向倒疗",[]){ReplayFirst=true}){SkillRoll=19};
        reverseMine.Play(3654,551);
        check(reverseMine.Play(1763,551).Mine.Hp[0]==630,"揭幕使用者的回血也转为伤害");
        check(RevealGame(1,true).Play(3654,551).Rival.Hp.SequenceEqual([950,6000]) &&
            RevealGame(1,true,true).Play(3654,551).Rival.Hp.SequenceEqual([750,5920]),
            "揭幕未中不生效，存在空变化槽则必中");
        foreach(int remaining in new[]{1,2})
        {
            var reveal=RevealGame(1,true);
            var actor=reveal.State.MyActive!;
            actor.SetKnownPp(1,(byte)remaining);
            var prediction=BattleAccuracy.Rule(catalog.Skill(3654)!,actor,reveal.State.RivalActive!,0,reveal.State,catalog);
            var turn=reveal.Play(3654,551);
            check((prediction==HitRule.Guaranteed)==(remaining==1) && turn.Mine.Pp[1]==remaining-1 &&
                turn.Rival.Hp[0]==(remaining==1?750:950),"揭幕最后1PP本次就必中，剩2PP时不能重复预扣");
        }
        var trip=RevealGame(0);
        trip.State.RivalActive!.FieldStatusKnown=true;
        trip.State.RivalActive.ImmuneStatus=32768;
        var journey=trip.Play(1457,551);
        check(journey.Rival.Stages[3]==-4 && journey.Rival.Hp[0]==825 && journey.Rival.Active==1,
            "旅途免冰毒时先降两级魔抗再扣125，成功两项就停");
        List<int> hits=[];
        BattleSimulation Game(Action<BattleState>? setup=null, bool missFollow=false)
        {
            hits.Clear();
            var board=BattleLab.Load(new([], [fly,dummy],[dummy,dummy]),catalog);
            setup?.Invoke(board);
            return new(catalog,board,new("星瀚浮漩",[]){
                ReplayFirst=true,FollowRolls=missFollow?[new(1,true,3655,false,true)]:null,
                ObservePower=(mine,id,n)=>{if(mine)hits.Add(n);}
            });
        }
        foreach(int shield in new[]{0,100,200,571})
        {
            var star=Game(s=>s.MyActive!.Shield=shield);
            var result=star.Play(3655,551);
            check(6000-result.Rival.Hp[0]-hits.Single()==Math.Min(120,shield*6/10),
                $"星瀚前置固伤按自身{shield}盾计算，与对手已损精力无关");
        }
        foreach(bool empty in new[]{false,true})
        {
            var sim=Game(s=>{
                s.MyActive!.Shield=571;
                s.MyActive.GetOrCreateGuard(3653).SetDuration(4);
                if(empty)s.MyActive.SetKnownPp(3,0);
            });
            var star=sim.Play(3655,551);
            int dealt=120+hits.Single();
            check(6000-star.Rival.Hp[0]==dealt+(empty?0:Math.Min(120,dealt*3/10)),
                "戏法空槽按出手时判断，星瀚回PP后不再重复触发追固");
        }
        var game=Game();
        game.Play(3655,551);
        check(hits.Count==1,"星瀚首次攻击无续段");
        var second=game.Play(3655,551);
        check(hits.Count==2 && second.Mine.Stages[2]==1,"同目标强化，续段在下一次行动触发");
        var third=game.Play(3655,551);
        check(hits.Count==3 && third.Mine.Stages[2]==2,"重放星瀚刷新续段，不重复带出旧段");
        var fourth=game.Play(1097,551);
        check(hits.Count==4 && fourth.Mine.Pp[1]==third.Mine.Pp[1],"变化技可带出续段且不扣星瀚PP");
        game.Play(551,551);
        check(hits.Count==4,"续段自身不产生续段");
        void Restore(BattleState state)
        {
            state.Round=2;
            var first=new SimEvent(null,true,1,1,3655,false){Round=1};
            state.SimHistory=new(first,true,1,1,3655,false){Round=2};
            state.RivalActive!.Stages[1]=-1;
        }
        (int Power,int Extra) LastStar(int changePp,int resist)
        {
            var sim=Game(s=>{
                Restore(s);
                s.MyActive!.GetOrCreateGuard(3653).SetDuration(1);
                s.MyActive.SetKnownPp(1,1);
                s.MyActive.SetKnownPp(3,(byte)changePp);
                s.RivalActive!.Stages[3]=resist;
            });
            var turn=sim.Play(3655,551);
            int power=hits.Single();
            check(turn.Rival.Stages[3]==resist,"戏法只视为魔抗负一级，不写入目标强化");
            return (power,6000-turn.Rival.Hp[0]-power);
        }
        var normal=LastStar(1,0);
        var dawnBoard=BattleLab.Load(new([], [fly],[dummy],Weather:22,WeatherLeft:6),catalog);
        dawnBoard.MyActive!.Stages[1]=-2;
        dawnBoard.MyActive.ImmuneDebuff=true;
        List<int> dawnHits=[];
        var dawn=new BattleSimulation(catalog,dawnBoard,new("曙光星瀚",[],Roll:.5){
            ReplayFirst=true,ObservePower=(mine,id,n)=>{if(mine)dawnHits.Add(n);}
        });
        var opening=dawn.Play(3655,551);
        var repeated=dawn.Play(3655,551);
        var last=dawn.Play(3655,551);
        check(opening.Mine.Stages[1]==0 && repeated.Mine.Stages[2]==0 && last.Mine.Stages[2]==0 &&
            dawnHits.Count==3 && dawnHits[1]>dawnHits[0] && dawnHits[2]==dawnHits[1],
            "曙光下星瀚同目标先强化再伤害，行动后强制清除正负面，连续使用不跨回合累积");
        dawn.State.MyActive!.Stages[2]=2;
        check(dawn.Play(3653,551).Mine.Stages[2]==2,
            "梦魇戏法替换曙光后不再重置本次行动的强化");
        foreach(bool protectedFly in new[]{false,true})
        {
            var rose=new SimPet(2378,117,[1763],383,686,Panel:new(250,350,300,305));
            var board=BattleLab.Load(new([], [fly with {Shield=600,Panel=new(360,350,500,350)}],[rose]),catalog);
            Restore(board);
            if(protectedFly)board.MyActive!.GetOrCreateGuard(3653).SetDuration(3);
            var echo=new BattleSimulation(catalog,board,new("娑罗返伤",[],Roll:.5){ReplayFirst=false});
            var turn=echo.Play(1097,1763);
            check(turn.Rival.Hp[0]==472 && turn.Mine.Shield==(protectedFly?595:555),
                $"娑罗转疗150后返45固伤，戏法保护{protectedFly}，毒后{turn.Rival.Hp[0]}，余盾{turn.Mine.Shield}");
        }
        var emptySlot=LastStar(0,0);
        var realNegative=LastStar(1,-1);
        check(normal.Extra==DragonflyRules.TrickHit(normal.Power) && normal.Extra>0 &&
            emptySlot.Extra==0 && emptySlot.Power>normal.Power && emptySlot.Power==realNegative.Power,
            "最后一发星瀚耗尽威力槽仍追固，只有空变化槽才把非负魔抗视为负一级");
        var changed=Game(s=>{Restore(s);s.RivalActiveIndex=2;});
        changed.Play(3655,551);
        changed.Play(1097,551);
        check(hits.Count==1 && changed.State.MyActive!.Stages[2]==0,
            "星瀚重放改打新阵位，不触发旧段也不续段");
        var missed=Game(Restore).Fork();
        var missState=missed.State.Copy();
        var missGame=new BattleSimulation(catalog,missState,new("星瀚重放未中",[],MissMine:[1]){
            ReplayFirst=true,ObservePower=(mine,id,n)=>{if(mine)hits.Add(n);}
        });
        missGame.Play(3655,551);
        missGame.Play(1097,551);
        check(hits.Count==0,"重放星瀚未中，不带出旧段也不续段");
        var knockout=Game(s=>{Restore(s);s.RivalActive!.Hp=1;});
        knockout.Play(3653,551);
        knockout.Play(0,-2);
        knockout.Play(1097,551);
        check(hits.Count==2,"其他技能击倒前台，未打出的星瀚续段保留至补位后");
        var replay=Game(Restore);
        replay.Play(1097,551);
        check(hits.Count==1 && replay.State.RivalSpirits.All(p=>p.StageLockTurns==3),
            "历史还原续段，目标负强化触发三回合全队锁强");
        replay.Play(-2,551);
        replay.Play(551,551);
        check(replay.State.RivalActive!.StageLockTurns>0,"星瀚施招者离场后保留锁强");
        replay.Play(551,-2);
        check(replay.State.RivalSpirits.All(p=>p.StageLockTurns==0),"目标换下解除延长的锁强");
        Game(Restore,true).Play(1097,551);
        check(hits.Count==0,"续段单独判定命中");
        int GuardHit(bool empty,int stage)
        {
            var sim=Game(state=>{
                state.MyActive!.GetOrCreateGuard(3653).SetDuration(4);
                if(empty)state.MyActive.SetKnownPp(3,0);
                state.MyActive.SetKnownPp(1,6);
                state.RivalActive!.Stages[3]=stage;
            });
            var turn=sim.Play(3653,551);
            if(stage<0 && empty)check(turn.Mine.Pp[1]==7,"枯竭变化槽遇负魔防改回威力技能PP");
            return hits.Single();
        }
        check(GuardHit(true,2)>GuardHit(false,2) && GuardHit(true,-2)>GuardHit(true,2),
            "梦魇戏法有枯竭变化槽才视非负魔防为负一级，保留更低魔防");
        var sacrifice=BattleLab.Load(new([], [new(2542,634,[1952,1429],350,Panel:new(390,310,250,300))],[dummy]),catalog);
        var luna=new BattleSimulation(catalog,sacrifice,new("血月自耗",[]){ReplayFirst=true});
        luna.Play(1952,551);
        luna.State.MyActive!.Shield=0;
        luna.Play(1429,551);
        check(luna.State.MyActive is {Hp:80,Shield:150},"无盾天魔自伤，血月回80后圆月佑刷新150盾");
        foreach(int shield in new[]{0,40,100,150})
        {
            var s=BattleLab.Load(new([], [new(2542,100,[1429],350,Panel:new(390,310,250,300))],[dummy]),catalog);
            s.MyActive!.Shield=shield;
            var test=new BattleSimulation(catalog,s,new("天魔扣盾",[]){ReplayFirst=true});
            test.Play(1429,551);
            check(test.State.MyActive!.Hp==Math.Min(100,shield) && test.State.MyActive.Shield==Math.Max(0,shield-100),
                $"天魔100血、{shield}盾，已有盾先抵消自伤");
        }
        new BattleGear(90,0,0,0,0,0).Restore(sacrifice.MyActive!);
        check(LunaRules.BaseAttack(sacrifice.MyActive!,541,new(50,50,50,50,50))==401,
            "天魔对敌伤害取裸物攻，不计装备和守护兽");
        SimPet queen=new(2378,680,[1761,1762,1438,551],350);
        var race=BattleLab.Load(new([], [queen,dummy],[queen with {Speed=0},dummy]),catalog);
        race.Round=2;
        var start=DuelReading.Capture(race)!.Value;
        BattleSimulation Race(bool ownFirst,DuelReading reading,int reply=1762)
        {
            var e=new SimEvent(null,ownFirst,1,1,1762,false){Round=1,Reading=reading};
            race.SimHistory=new(e,!ownFirst,1,1,reply,false){Round=1,Reading=reading};
            return new(catalog,race,new("毒后测速",[]));
        }
        int Speed(BattleSimulation sim)=>sim.PanelOf(sim.State.RivalActive!).Speed;
        var bounded=Race(true,start);
        check(Speed(bounded)==350 && Speed(bounded.Fork())==350 && race.RivalActive!.OwnPanelSpeed==null,
            "满速383与实测顺序冲突，本局上界修正到350，保留同速且不写入宠物面板");
        bounded.Play(551,551);
        check(bounded.Tied,"不同同先手招也应用本局速度上界");
        check(Speed(Race(false,start))==383 && Speed(Race(true,start,1438))==383 &&
            Speed(Race(true,start with {Field=7}))==383 && Speed(Race(true,start with {MySpeed=1}))==383,
            "对方先动、先手不同、梦境和速度强化均不误降速度");
        Race(true,start);
        race.SimHistory=new(race.SimHistory,false,1,1,-2,false){Round=2};
        race.SimHistory=new(race.SimHistory,false,2,1,-1,false){Round=2};
        check(Speed(new(catalog,race,new("回场",[])))==350,"同一阵位回场保留测速");
        race.RivalActive!.OwnPanelSpeed=333;
        check(Speed(Race(true,start))==333,"已知速度优先于推断");

        var weak=BattleLab.Load(new([], [queen,dummy],[dummy,queen]),catalog);
        var charm=new SimEvent(null,true,1,1,1762,false){Round=1};
        weak.SimHistory=new(charm,true,1,1,-2,false){Round=2};
        weak.SimHistory=new(weak.SimHistory,true,2,1,551,false){Round=3};
        check(SimEvent.PowerPercent(weak,false,weak.RivalActive!)==34,"幻魅施放者换下仍保留34%威力伤害");
        weak.SimHistory=new(weak.SimHistory,false,1,2,-2,false){Round=4};
        check(SimEvent.PowerPercent(weak,false,weak.RivalActive!)==100,"被幻魅者换下解除虚弱");
        weak.SimHistory=new(charm,true,1,1,1438,false){Round=2};
        check(SimEvent.PowerPercent(weak,false,weak.RivalActive!)==60,"虚弱无力覆盖幻魅，不叠乘");
        // 幻魅到期清虚弱：连续推演、换完后接管、虚弱结算后还原和预报须一致。
        var switched=new SimEvent(charm,false,1,1,-2,false){Round=1};
        var struck=new SimEvent(switched,true,1,2,1438,false){Round=2};
        var newcomer=dummy with {Skills=[3413,551]};
        BattleState CharmBoard(SimEvent? events)
        {
            var state=BattleLab.Load(new([], [queen with {Hp=4000,MaxHp=4000,Panel=new(240,350,300,345)}],
                [dummy,newcomer]),catalog);
            state.Round=events?.Round??0;
            state.SimHistory=events;
            if(events!=null)state.RivalActiveIndex=2;
            return state;
        }
        (int hit,int pp) StormAfter(SimEvent? events,int reply)
        {
            int hit=0;
            var test=new BattleSimulation(catalog,CharmBoard(events),new("幻魅后换宠",[]){
                ReplayFirst=true,ObservePower=(own,id,n)=>{if(!own && id==3413)hit=n;}
            });
            if(events==null) test.Play(1762,-2);
            test.Play(reply,3413);
            return (hit,test.State.RivalActive!.KnownPpAt(1)!.Value);
        }
        var baseline=StormAfter(switched,551);
        var fresh=StormAfter(null,1438);
        check(baseline.hit>0 && fresh.hit==baseline.hit && fresh.pp==baseline.pp-catalog.Skill(551)!.PpMax/4 &&
            fresh.pp<baseline.pp && StormAfter(switched,1438)==fresh,"幻魅后换宠再虚弱，命中照删 PP，换入宠后手不减伤");
        var after=CharmBoard(struck);
        check(SimEvent.PowerPercent(after,false,after.RivalActive!)==100 && StormAfter(struck,551)==baseline,
            "还原虚弱结算后的换入宠，预报与下回合均不残留减伤");
        var delayed=new SimEvent(switched,true,1,2,1438,false){Round=3};
        var delayedBoard=CharmBoard(delayed);
        check(SimEvent.PowerPercent(delayedBoard,false,delayedBoard.RivalActive!)==60 &&
            StormAfter(delayed,551).hit==baseline.hit*60/100,"隔一回合再用虚弱仍减伤40%");
        var drain=new SimEvent(null,true,1,1,1438,false){Round=19};
        var heal=new SimEvent(drain,true,1,1,1763,false){Round=20};
        var again=new SimEvent(heal,true,1,1,1763,false){Round=21};
        weak.SimHistory=again;
        check(SimEvent.PowerPercent(weak,false,weak.RivalActive!)==60,"第21回合娑罗后仍保留虚弱无力");
        weak.SimHistory=new(again,true,1,1,1762,false){Round=22};
        check(SimEvent.PowerPercent(weak,false,weak.RivalActive!)==34,"第22回合幻魅覆盖虚弱无力");
        weak.SimHistory=new(drain,true,1,1,1762,false){Round=20};
        weak.SimHistory=new(weak.SimHistory,true,1,1,551,false){Round=21};
        check(SimEvent.PowerPercent(weak,false,weak.RivalActive!)==100,"幻魅提前覆盖再到期，不恢复旧虚弱");

        int CriticalStar(SimEvent? history,int firstMove)
        {
            var board=BattleLab.Load(new([], [queen with {Hp=3000,MaxHp=3000,Panel=new(240,350,300,345)}],[fly]),catalog);
            board.Round=21;
            board.SimHistory=history;
            board.RivalActive!.GetOrCreateGuard(3653).SetDuration(1);
            board.RivalActive.Shield=571;
            board.RivalActive.SetKnownPp(1,1);
            int power=0;
            var sim=new BattleSimulation(catalog,board,new("先手覆盖虚弱",[],CriticalRival:[1]){
                ReplayFirst=true,ObservePower=(mine,id,amount)=>{if(!mine && id==3655)power+=amount;}
            });
            sim.Play(firstMove,3655);
            return power;
        }
        int unweakened=CriticalStar(null,551);
        check(unweakened>0 && CriticalStar(again,1762)==unweakened*34/100 &&
            CriticalStar(null,1762)==unweakened*34/100 && CriticalStar(charm,1438)==unweakened*60/100,
            "回放还原后主动星瀚暴击仅按最后生效的虚弱结算，两个方向均不叠加");
    }
}
