using MxClient.Core.Combat;

internal static class JanNormalChecks
{
    internal static void Run(CombatCatalog catalog)
    {
        BattleSimulation Game(SimPet player, SimPet foe, int field = 0)
        {
            var state = BattleLab.Load(new([], [player], [foe], Weather: field, WeatherLeft: field == 0 ? 0 : 4), catalog);
            return new BattleSimulation(catalog, state, new("January normal mechanics", []));
        }

        static void Check(bool value, string name)
        {
            if (!value) throw new InvalidOperationException(name);
        }

        SimPet waiting = new(2941, 2000, [23], 120);
        var monarch = Game(new(2374, 1000, [1638, 1639, 1640, 1442], 350), waiting);
        var angel = monarch.Fork().Play(1639, 23);
        Check(angel.Mine.Stages[2] == 2, "1639 in angel form raises magic attack");
        monarch.Play(1638, 23);
        var demon = monarch.Play(1639, 23);
        Check(demon.Mine.Stages[2] == 0, "1638 flips the form on odd remaining PP without aliasing the fork");

        var change = Game(new(2474, 300, [1861, 1862, 1863, 1864], 350, MaxHp: 1000), waiting);
        change.State.MyActive!.Stages[0] = 2;
        change.State.MyActive.Stages[1] = -2;
        var wings = change.Play(1861, 23);
        Check(wings.Mine.Hp[0] == 1000 && wings.Mine.Stages.All(stage => stage == 0),
            "1861 heals from both signs of enhancement before clearing them");

        var sword = Game(new(3114, 1000, [3132, 3133, 3134, 3135], 350, Talent: 54), waiting);
        var nebula = sword.Play(3132, 23);
        Check(nebula.Field == 20 && nebula.Mine.Stages[6] == 2, "3132 summons nebula and raises evasion");

        var sprites = new SimPet(3044, 1500, [2919, 2920, 2921, 1736], 350);
        var regeneration = Game(sprites with { Talent = 43 }, waiting).Play(2920, 23);
        Check(regeneration.Mine.Pp[1] == catalog.Skill(2920)!.PpMax, "43 replenishes used sprites");
        var noRegeneration = Game(sprites with { Talent = 42 }, waiting).Play(2920, 23);
        Check(noRegeneration.Mine.Pp[1] == catalog.Skill(2920)!.PpMax - 1, "42 spends the used sprite");

        var crystal = Game(new(3233, 1000, [3423, 3424, 3425, 1850], 350), waiting with { Skills = [247] }, 2);
        var silence = crystal.Play(3423, 247);
        Check(silence.Field == 0 && silence.MineLoss == 0, "3423 clears weather and blinds the selected rival skill");
        var muteBoard=BattleLab.Load(new([], [new(3233,1000,[3423,3424,3425],350),waiting],
            [new(3114,2000,[3134],120)]),catalog);
        var mute=new BattleSimulation(catalog,muteBoard,new("砚断显示落空",[],MissMine:[1]){ReplayFirst=true});
        var hidden=mute.Play(3423,3134);
        Check(hidden.MineLoss==0 && hidden.Mine.Guards.Contains(3),"砚断未中提示不影响附效及防控");
        Check(mute.Play(-2,3134).MineLoss>0,"堇晶离场后对手原技能恢复命中");

        var focus = new SimPet(3233, 3000, [3423, 3424, 3425, 1266], 350, Panel: new(160, 350, 500, 350));
        var dummy = new SimPet(2368, 4000, [551, 1097, 3425], 250, Panel: new(300, 350, 300, 350));
        var guaranteed = Game(focus, new(3338, 2000, [3746], 250));
        Check(guaranteed.Play(3423,3746).MineLoss > 0, "砚断曲终不能使必中砚海渡云笺落空");

        var weather = Game(focus, new(3300, 2000, [3650], 250, Excited: true));
        var extended = weather.Play(3424,3650);
        Check(extended.Field == 4 && extended.Rival.Pp[0] == catalog.Skill(3650)!.PpMax - 4,
            "音域共鸣延长刚召唤的天气，并删除对手刚使用的技能 PP");

        var songBoard = BattleLab.Load(new([], [focus], [dummy]), catalog);
        songBoard.Round=1;
        songBoard.MyActive!.Hp=1200;
        SimEvent heard = new(null,false,1,1,3746,false){Round=1};
        songBoard.SimHistory=new(heard,true,1,1,3424,false){Round=1};
        var song = new BattleSimulation(catalog,songBoard,new("共鸣曲均血",[]){ReplayFirst=true});
        var averaged = song.Play(3425,1097);
        Check(averaged.Mine.Hp[0] == 2610 && averaged.Rival.Hp[0] < 2600 && averaged.Mine.Shield==100,
            "回放中同先手值的后手同时获得低音和共鸣曲，溢彩获得护盾、均血并结算威力");
        var equalEnemy=new SimPet(3338,3000,[3746],250);
        var samePriority=Game(focus,equalEnemy);
        var chorus=samePriority.Play(3424,3746);
        Check(chorus.Mine.Stages[2]==0 && chorus.Mine.Guards.Contains(1) && chorus.Mine.Pp[1]==catalog.Skill(3424)!.PpMax &&
            chorus.Rival.Pp[0]==catalog.Skill(3746)!.PpMax-2,
            "基础先手值相同且先动时高音和共鸣曲同时生效");
        var slowChorus=Game(focus with {Speed=150},equalEnemy).Play(3424,3746);
        Check(slowChorus.Mine.Stages[2]==1 && slowChorus.Mine.Pp[1]==catalog.Skill(3424)!.PpMax &&
            slowChorus.Rival.Pp[0]==catalog.Skill(3746)!.PpMax-2,
            "基础先手值相同且后动时低音和共鸣曲同时生效");
        var wounded=focus with { Hp=1000, MaxHp=3000 };
        var faster=Game(wounded,equalEnemy).Play(3424,3746);
        var slower=Game(wounded with {Speed=150},equalEnemy).Play(3424,3746);
        Check(faster.MineLoss+850+10+20==chorus.MineLoss &&
              slower.MineLoss+850+30+20==chorus.MineLoss+45,
            "同值下先动回高音10、减伤45，后动回低音30，双方均另回共鸣曲20");

        // Load only the prefix. The low tone from the first turn allows the
        // next 3425 to follow a later 3423 without spending PP twice.
        BattleSimulation RestoreTone(bool replace, bool miss, SimLine? line = null)
        {
            var board = BattleLab.Load(new([], [focus], [dummy]),catalog);
            board.Round=2;
            SimEvent tail=new(null,false,1,1,551,false){Round=1};
            tail=new(tail,true,1,1,3424,false){Round=1};
            tail=new(tail,false,1,1,551,false){Round=2};
            tail=new(tail,true,1,1,3425,miss){Round=2};
            // A live switch may be appended without a round number.
            if(replace) tail=new(tail,true,1,1,-2,false);
            board.SimHistory=tail;
            return new BattleSimulation(catalog,board,line ?? new("回放低音续段",[]));
        }
        var pending=RestoreTone(false,false);
        int openingPp=pending.State.MyActive!.KnownPpAt(2)!.Value;
        var released=pending.Play(3423,551);
        Check(released.RivalLoss>0 && released.Mine.Pp[2]==openingPp,
            "堇晶重建低音，换招后仍有溢彩晶鸣尾段且不重复扣费");
        Check(RestoreTone(true,false).Play(3423,551).RivalLoss==0 &&
              RestoreTone(false,true).Play(3423,551).RivalLoss>0,
            "离场清低音，威力未中仍带出上一轮的溢彩晶鸣");
        BattleSimulation MissWithTone(bool high)
        {
            var board=BattleLab.Load(new([], [focus], [dummy]),catalog);
            board.Round=1;
            var firstCast=new SimEvent(null,high,1,1,high?3424:551,false){Round=1};
            board.SimHistory=new(firstCast,!high,1,1,high?551:3424,false){Round=1};
            return new(catalog,board,new("后手溢彩威力落空",[],MissMine:[1]){ReplayFirst=false});
        }
        var highTone=MissWithTone(true);
        var highMiss=highTone.Play(3425,551);
        Check(highMiss.RivalLoss==3000/5*6/5 && BindRules.Active(highTone.State.RivalActive!),
            "高音后手落空仍束缚，并按当前精力的20%追加受易伤影响的固伤");
        var lowTone=MissWithTone(false);
        var lowMiss=lowTone.Play(3425,551);
        Check(lowMiss.RivalLoss==0 && lowMiss.Mine.Shield==100 && BindRules.Active(lowTone.State.RivalActive!),
            "低音后手落空仍束缚和获得100护盾");
        int FollowDamage(bool critical)
        {
            int damage = 0;
            var line = new SimLine("溢彩晶鸣独立暴击",[],CriticalMine:[1])
            {
                FollowRolls=[new(1,true,3425,critical,false)],
                ObservePower=(mine,id,amount)=>{ if (mine && id==3425) damage=amount; }
            };
            RestoreTone(false,false,line).Play(3424,551);
            return damage;
        }
        int ordinaryFollow=FollowDamage(false);
        Check(ordinaryFollow>0 && Math.Abs(FollowDamage(true)-2*ordinaryFollow)<=1,
            "主动音域共鸣暴击不影响溢彩晶鸣续段自己的暴击判定");
        BattleSimulation FocusGame(SimLine line) =>
            new(catalog, BattleLab.Load(new([], [focus], [dummy]), catalog), line);
        Check(BagLeague.Defaults().Any(p => p.Id == 3233 && p.Moves.SequenceEqual(focus.Skills)) &&
              BagLeague.Defaults().Any(p => p.Id == 3233 && p.Moves[3] == 1850), "堇晶保留两套第四格");
        var untouched = FocusGame(new("后手未受伤", [], MissMine: [1]) { ReplayFirst = false }).Play(1266, 1097);
        var damaged = FocusGame(new("先受击", [])).Play(1266, 3425);
        var missed = FocusGame(new("受击后未命中", [], MissMine: [1])).Play(1266, 3425);
        var rolled = FocusGame(new("受击后概率暴击", [], CriticalMine: [1])).Play(1266, 3425);
        Check(damaged.MineLoss > 0 && damaged.RivalLoss > 0 && damaged.Mine.Stages[7] == 0 &&
              missed.RivalLoss == 0 && missed.Mine.Stages[7] == 0, "底力受伤后不保命中或暴击");
        Check(untouched.Mine.Stages[7] == 2 && rolled.Mine.Stages[7] == 2 &&
              untouched.RivalLoss == rolled.RivalLoss && Math.Abs(rolled.RivalLoss - 2 * damaged.RivalLoss) <= 1,
              "底力未受伤必中必暴，受伤后实际暴击同样强化");

        int power = 0;
        var combo = FocusGame(new("共鸣与砚断覆盖底力", []) {
            ObservePower = (mine, move, amount) => { if (mine && move == 1266) power = amount; }
        });
        combo.Play(3424, 551);
        Check(combo.State.MyActive!.Guards.Any(g=>g.SkillId==3424 && g.Turns==1),
            "先手音域共鸣取得高音，显示一回合的异常免疫");
        var setup = combo.Play(3423, 551);
        Check(!combo.State.MyActive!.Guards.Any(g=>g.SkillId==3424 && g.Active),
            "高音当轮免疫不占用后续回合的防控");
        combo.State.RivalActive!.Stages[3] = 4;
        var resonance = combo.Fork();
        var strike = resonance.Play(1266, 3425);
        int normalPower = power;
        Check(strike.Mine.Hp[0] < setup.Mine.Hp[0] && strike.Rival.ControlLeft == 4 && strike.Mine.Stages[2] == 1 &&
              strike.Mine.Stages[7] == 0 && setup.Rival.Hp[0] - strike.Rival.Hp[0] == normalPower + normalPower / 2,
              "敌方抢攻破必暴，音域共鸣后手催眠并加魔攻");
        var guard = combo.Fork().Play(1266, 1097);
        Check(guard.Mine.Stages[7] == 2 && guard.Rival.ControlLeft == 0 && power > 2 * untouched.RivalLoss &&
              power == 2 * normalPower && setup.Rival.Hp[0] - guard.Rival.Hp[0] == power + Math.Min(150, power / 2),
              "敌方开防控，底力按魔攻暴击无视正魔防并追加固伤");
        int guardedPower = power;
        var marked = combo.Play(3425, 551);
        var finale = combo.Play(1266, 1097);
        Check(power == guardedPower * 6 / 5 && finale.Mine.Stages[7] == 2 && finale.Rival.ControlLeft == 0 &&
              marked.Rival.Hp[0] - finale.Rival.Hp[0] == power + Math.Min(150, power / 2) * 6 / 5,
              "高音溢彩晶鸣挂易伤，底力暴击与砚断追伤分别结算易伤");

        void CheckDeepSleep(BattleSimulation sim, string source)
        {
            sim.SkillRoll=159999; // 连续未自然解除，验证上限和受击不醒。
            for (int left = 4; left > 0; --left)
            {
                Check(sim.State.RivalActive!.Buffs.Any(b => b.Id == 1) &&
                      sim.LegalActions(false).SequenceEqual([0]), $"{source} 沉睡剩 {left} 回合不能行动");
                var next = sim.Play(1266, 0);
                Check(next.Rival.ControlLeft == left - 1, $"{source} 沉睡倒计时 {left} → {next.Rival.ControlLeft}");
            }
            Check(!HardControl.Active(sim.State.RivalActive!) && sim.LegalActions(false).Contains(1097) &&
                  sim.Play(1266, 1097).Rival.Guards.Length > 0, $"{source} 第五回合能正常开防控");
        }
        var mirage = resonance.Fork();
        CheckDeepSleep(resonance, "音域共鸣后手，砚断末回合不刷新");
        var ending = FocusGame(new("单独触发砚断末回合", []));
        ending.Play(3423, 551);
        ending.Play(1266, 551);
        Check(ending.Play(1266, 551).Rival.ControlLeft == 4, "砚断曲终末回合结算后沉睡四回合");
        CheckDeepSleep(ending, "砚断曲终");
        mirage.State.WeatherId = 19;
        mirage.State.WeatherEndRound = mirage.State.Round + 2;
        CheckDeepSleep(mirage, "海市蜃楼不缩短堇晶已经施加的沉睡");
    }
}
