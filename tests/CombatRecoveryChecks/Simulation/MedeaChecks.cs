using MxClient.Core.Combat;

internal static class MedeaChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool, string> check)
    {
        SimPet medea = new(2928, 300, [2646, 2647, 2648, 2649], 320, 800,
            Panel: new(200, 400, 400, 200));
        SimPet idle = new(3229, 2000, [551, 1355, 1132], 260, Panel: new(300, 350, 300, 350));
        BattleSimulation Game(SimPet[] mine, SimPet[] rival, bool first = true, int[]? misses = null,
            Action<BattleState>? setup = null)
        {
            var state = BattleLab.Load(new([], mine, rival), catalog);
            setup?.Invoke(state);
            return new(catalog, state, new("美狄亚", [], MissMine: misses) { ReplayFirst = first });
        }

        var defense = Game([medea, idle with { Hp = 100, MaxHp = 1000 }],
            [idle, idle with { Hp = 500, MaxHp = 1000 }]);
        var guard = defense.Play(2646, 551);
        check(guard.Field == 8 && defense.State.MyActive!.Hp == 781 && guard.Rival.Hp[1] == 450 &&
            defense.State.MyActive.Guards.Any(g => g.SkillId == 2646 && g.Turns == 6),
            "黯月凝风召唤瘴气，按低血队友数波及，物防优势分支额外回复1点");
        check(AdviceControl.Immune(defense.State.MyActive!, 8, 8) &&
            !defense.State.MyActive!.ImmuneDebuff, "黯月凝风限时免疫异常，仍可被降低能力等级");
        var low=idle with {Hp=450,MaxHp=1000};
        var reserveSong=Game([medea,low,low with {Species=3362,Skills=[3810,3814]}],[idle],
            setup:s=>s.MySpirits[2].Melody=1);
        var sung=reserveSong.Play(2646,551);
        check(sung.Mine.Hp[1]==sung.Mine.Hp[2],"223359 R54 场下塞勒姆与其他低血队友获得等额回复");
        var band=Game([medea,low,low with {Hp=499},low with {Hp=500},low with {Hp=0}],
            [idle,low], setup:s=>s.MyActive!.Stages[2]=4);
        var heal=band.Play(2646,551);
        check(heal.Mine.Hp.SequenceEqual([781,690,739,640,0]) && heal.Rival.Hp[1]==350,
            $"新瘴气前两名半血以下各加回100并波及100，半血整只回基础量 {string.Join(',',heal.Mine.Hp)}");
        var geared=Game([medea with {Hp=100,MaxHp=1400,Panel=new(200,350,400,300)}],[idle],
            setup:s=>{
                new BattleGear(0,0,0,90,0,0).Restore(s.MyActive!);
                s.MyActive!.Stages[1]=3;
            });
        check(new byte[]{1,10,13}.All(id=>AdviceControl.Immune(geared.State.MyActive!,id,0)) &&
            !AdviceControl.Immune(geared.State.MyActive!,8,0),"携带黯月凝风时被动免睡眠、诅咒、束缚");
        check(geared.Play(2646,551).Mine.Hp[0]==699,
            "黯月自疗上限600，装备后魔抗较高自扣1点，物防正强化不参与比较");

        var farewell = Game([medea,
            idle with { Hp = 100, MaxHp = 700, Pp = [0, 0, 0] },
            idle with { Hp = 200, MaxHp = 1000, Pp = [0, 0, 0] }], [idle]);
        farewell.Play(2647, 551);
        check(farewell.State.MySpirits[1].Hp == 700 && farewell.State.MySpirits[2].Hp == 200 &&
            farewell.State.MySpirits[1].Pps[0] == (catalog.Skill(551)!.PpMax * 35 + 99) / 100,
            "怅语扣费后余二，选最大精力最低的存活队友并回复35%技能PP");
        foreach(int pp in new[]{2,1})
        {
            var party=Game([medea with {Pp=[3,(byte)pp,8,8]},
                idle with {Hp=0,MaxHp=600},idle with {Hp=300,MaxHp=700},
                idle with {Hp=100,MaxHp=1000,Pp=[0,0,0]}],[idle]);
            var turn=party.Play(2647,551);
            check(turn.Mine.Hp.SequenceEqual([562,0,300,pp==2?850:600]) &&
                party.State.MySpirits[3].Pps[0]==(catalog.Skill(551)!.PpMax*(pp==2?30:25)+99)/100,
                $"怅语余{pp-1}选当前精力最低的存活队友并触发首次物防增益 {turn}");
        }
        var actual=Game([medea,idle with {Hp=654,MaxHp=654,Pp=[0,0,0]},
            idle with {Hp=523,MaxHp=719}],[idle]);
        check(actual.Play(2647,551).Mine.Hp[2]==523 && actual.State.MySpirits[1].Pps[0]>0,
            "204024 R13：即使最大精力最低者已满血，也不会改选受伤队友");
        check(farewell.Play(-2, 551).Mine.Shield == 240, "怅语先手护盾给下一只登场队友");
        var late=Game([medea],[idle with {Skills=[551],Pp=[10]}],false).Play(2647,551);
        var extra=Game([medea,idle with {Hp=100,MaxHp=1000}],[idle],
            setup:s=>s.MyActive!.ExtraPp=true).Play(2647,551);
        check(extra.Mine.Pp[1]==1 && extra.Mine.Hp.SequenceEqual([562,850]),
            $"怅语首次有额耗，扣至1PP后回复75%并触发首次增益 {extra}");
        check(late.Mine.Hp[0]==550 && late.Rival.Pp[0]==5 && late.Rival.Hp[0]==1750,
            $"怅语后手删除对手本回合技能4PP并追加本次回血量的固伤 {late}");
        var magicGuard=Game([medea with {Panel=new(200,200,400,400),Pp=[3,2,8,8]}],[idle]);
        var bonus=magicGuard.Play(2647,551);
        var again=magicGuard.Play(2647,551);
        check(bonus.Rival.Hp[0]==1988 && again.Rival.Hp[0]==1988,
            $"怅语魔防高且首次余一时扣12，仅触发一次 {bonus} / {again}");
        int TeamHit(bool farewellActive,bool covered)
        {
            var team=Game([medea, idle with {Skills=[1584]},idle with {Skills=[551]}],
                [idle with {Skills=[232]}],false,setup:s=>{
                    s.Round=9;
                    s.MyActiveIndex=3;
                    if(farewellActive)SimEvent.Append(s,true,1,2647,round:1,medeaFarewellPp:1);
                    SimEvent.Append(s,true,1,-2,round:2);
                    if(covered)SimEvent.Append(s,true,2,1584,round:3);
                    SimEvent.Append(s,true,2,-3,round:4);
                });
            return team.Play(551,232).MineLoss;
        }
        int plain=TeamHit(false,false);
        check(plain>0 && TeamHit(true,false)<plain && TeamHit(true,true)==TeamHit(false,true) &&
            TeamHit(true,true)==plain*75/100,"真龙水晶提前换下后保留减伤，怅语12%不叠加");
        BattleSimulation Replacement(int shield,bool acted=false)
        {
            return Game([medea with {Hp=0},idle with {Shield=shield}],[idle],setup:state=>
            {
                state.Round=14;
                state.MyActiveIndex=2;
                SimEvent.Append(state,true,1,2647,round:13,medeaFarewellHeal:250,medeaFarewellPp:2);
                SimEvent.Append(state,false,1,551,round:14,target:1);
                SimEvent.Append(state,true,1,-2,round:15);
                if(acted)SimEvent.Append(state,true,2,551,round:15);
            });
        }
        check(Replacement(0).State.MyActive!.Shield==240,"怅语先手后阵亡，补位帧缺盾时恢复传盾");
        check(Replacement(85).State.MyActive!.Shield==85 && Replacement(0,true).State.MyActive!.Shield==0,
            "怅语不覆盖已有盾读数，行动过后不重发");
        SimPet requiem=new(3004,1,[2797],260,719,Panel:new(260,350,300,350));
        var singing=Game([requiem],[idle with {Skills=[232],Pp=[10]}],false,setup:state=>
        {
            state.Round=15;
            SimEvent.Append(state,true,1,2797,round:15);
        });
        var lockout=singing.Play(2797,232);
        check(lockout.Mine.Hp[0]==0 && lockout.Field==21 && lockout.Rival.Pp[0]==6,
            "204024 R16 亡灵续曲期间被击倒，锁场并额外删除三 PP");
        var pendingFarewell = Game([medea, idle], [idle]);
        pendingFarewell.Play(2647, 551);
        pendingFarewell.Play(2648, 551);
        check(pendingFarewell.Play(-2, 551).Mine.Shield == 240, "怅语待传护盾保留到下一名队友登场");

        var equipped = Game([medea, idle with { Hp = 100, MaxHp = 1000 }], [idle], setup: state =>
        {
            new BattleGear(0, 0, 100, 0, 0, 0).Restore(state.MyActive!);
            state.MyActive!.Stages[2] = 4;
        });
        equipped.Play(2646, 551);
        check(equipped.State.MySpirits[1].Hp == 325,
            "黯月群疗按含装备的未强化魔攻结算，基础175与低血额外50先于新瘴气");
        equipped.Play(2646,551);
        check(equipped.State.MySpirits[1].Hp == 437,"已有瘴气时两段群疗仍各减半");

        var drain = Game([medea with { Pp = [3, 1, 10, 2] },
            idle with { Hp = 0, MaxHp = 800, Skills = [551, 2647] }], [idle]);
        var sourced = drain.Play(2648, 551);
        check(drain.State.MySpirits[1].KnownPpAt(0) == 0 &&
            drain.State.MySpirits[1].KnownPpAt(1) == 3 &&
            sourced.Mine.Pp.SequenceEqual([5, 2, 9, 4]) && drain.State.MyActive!.MedeaMarks == 3 &&
            sourced.Rival.Hp[0] == 1825, "远信按出手前精力结算固伤，汲取排除免删PP并可专门回复怅语");
        check(drain.Play(2648, 551).Mine.Hp[0] == 0 && drain.State.MyActive!.MedeaMarks == 0,
            "下次远信触发反噬，阵亡清除标记");

        SimPet pandora = idle with { Species = 3407, Talent = 127, Skills = [551, 3910] };
        var converted = Game([medea, idle with { Hp = 0, MaxHp = 800 }],
            [pandora, idle with { Species = 3297, Hp = 300, MaxHp = 800 }], setup: state =>
            {
                state.RivalActive!.PandoraShadowUnlocked = true;
                state.WeatherId = 24;
                state.WeatherEndRound = 6;
            });
        converted.Play(2648, 551);
        check(converted.State.RivalSpirits[1].Hp == 380,
            "潘多拉将远信波及等额转疗，乐园不再对萌系的转疗乘以1.25");

        var blade = Game([medea with { Hp = 800 }], [idle with { Hp = 600, MaxHp = 1000 }], misses: [1]);
        blade.State.RivalActive!.Stages[3] = 3;
        blade.Play(2649, 551);
        check(blade.State.RivalActive.Hp == 600 && blade.State.RivalActive.Stages[3] == 0 &&
            blade.State.RivalActive.Buffs.All(b => b.Id != 6), "鸩羽未命中仍按目标血线强制清正强");

        var neutral = idle with { Species = 2368, Hp = 5000, MaxHp = 5000 };
        foreach (int gaps in new[] { 0, 1, 2, 3 })
        {
            var poison = Game([medea], [neutral], setup: state =>
            {
                state.MyActive!.Stages[2] = 3;
                var target = state.RivalActive!;
                target.FieldStatusKnown = true;
                target.ImmuneStatus = (ushort)(gaps switch { 0 => 137, 1 => 136, 2 => 128, _ => 0 });
            });
            var hit = poison.Play(2649, 551);
            check(hit.Mine.Stages[2] == 1 && poison.State.RivalActive!.Buffs.Any(b => b.Id == 6) &&
                hit.Rival.Pp[0] == 40 - 1 - 2 - 2 * gaps - 2 && hit.Rival.Pp[1] == 3,
                $"鸩羽剧毒成功先删2，每缺一抗再删2，高血线另群删2，缺{gaps}抗 {hit}");
        }

        var reserve = neutral with { Hp = 100 };
        var fallen = neutral with { Hp = 0 };
        var group = Game([medea, reserve, fallen], [pandora with { Hp = 3000, MaxHp = 5000 }, neutral],
            setup: state =>
            {
                state.RivalActive!.PandoraShadowUnlocked = true;
                state.RivalActive.StageLockTurns = 3;
                state.RivalActive.Stages[0] = 2;
            });
        var healed = group.Play(2649, 551);
        int recovered = healed.Mine.Hp[0] - medea.Hp;
        int lost = 3000 - healed.Rival.Hp[0];
        check(lost > 0 && Math.Abs(recovered - lost * 35 / 65) <= 1 &&
            healed.Mine.Hp[1] == reserve.Hp + recovered && healed.Mine.Hp[2] == 0 &&
            healed.Rival.Stages[0] == 2, $"鸩羽按潘多拉减伤前威力群疗，含自己，不穿锁强 {healed}");

        var backlash = Game([medea with { Hp = 2000, MaxHp = 2000 }, fallen], [neutral with { Hp = 1500 }],
            misses: [1], setup: state =>
            {
                state.MyActive!.MedeaMarks = 1;
                state.MyActive.Stages[2] = 2;
                state.RivalActive!.Stages[0] = 1;
            });
        var sacrifice = backlash.Play(2649, 551);
        // 对面狂暴毒毒自行再加一级物攻。
        check(sacrifice.Mine.Hp[0] == 686 && sacrifice.Mine.Stages[2] == 2 &&
            sacrifice.Rival.Hp[0] < 1500 && sacrifice.Rival.Stages[0] == 2 && sacrifice.Rival.Pp[0] == 39 &&
            backlash.State.RivalActive!.Buffs.All(b => b.Id != 6),
            "鸩羽标记等于阵亡数，必中且只打威力和自伤");

        var root = Game([medea, fallen], [neutral]);
        var branch = root.Fork();
        branch.Play(2648, 551);
        check(branch.State.MyActive!.MedeaMarks == 3, "搜索分支独立获取汲取标记");
        branch.ResetSearchFrame(root);
        check(branch.State.MyActive!.MedeaMarks == 0 && branch.Play(2649, 551).Mine.Hp[0] > 0,
            "重用搜索分支时不继承上一条分支的汲取标记或反噬");
    }
}
