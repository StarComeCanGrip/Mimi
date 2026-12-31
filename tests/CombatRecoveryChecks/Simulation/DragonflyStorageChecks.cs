using MxClient.Core.Combat;

internal static class DragonflyStorageChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool, string> check)
    {
        SimPet bird = new(3305, 600, [1097, 258, 551, 3655], 300, 1000, 106,
            Panel: new(360, 350, 420, 350), Pp: [5, 3, 0, 4]);
        SimPet idle = new(3229, 2200, [551, 1355, 1132], 260, Panel: new(300, 350, 300, 350));

        BattleSimulation Game(SimPet pet, bool first = true, int[]? misses = null, Action<BattleState>? setup = null,
            Action<bool, uint, int>? hit = null)
        {
            var state = BattleLab.Load(new([], [pet, idle], [idle]), catalog);
            setup?.Invoke(state);
            return new(catalog, state, new("存储血脉", [], MissMine: misses)
            {
                ReplayFirst = first,
                ObservePower = hit
            }) { SkillRoll = 6 };
        }

        int powerDamage = 0;
        var store = Game(bird, hit: (mine, move, amount) => { if (mine && move == 258) powerDamage += amount; });
        var actor = store.State.MyActive!;
        for (int stars = 1; stars <= 3; stars++)
        {
            var turn = store.Play(1097, 551);
            check(store.DragonflyStorageOf(actor) == (stars, true) && turn.Mine.Stages[6] == stars &&
                turn.Mine.Pp[0] == Math.Max(0, 5 - 2 * stars), $"存储第 {stars} 次变化招扣额外 PP 并增加星星和强化");
        }
        actor.Stages[5] = 1;
        actor.Stages[3] = 2;
        var full = store.Play(258, 551);
        check(store.DragonflyStorageOf(actor) == (0, false) && full.Mine.Pp.SequenceEqual([2, 3, 2, 5]) &&
            full.Mine.Stages[6] == 0 && full.Mine.Stages[5] == 1 && full.Mine.Stages[3] == 2,
            "三颗星恢复所有技能，正强按闪避优先级重置，变化槽额外回 1");
        check(powerDamage > 0 && actor.Hp == 600 + Math.Min(150, powerDamage * 3 / 10), "存储按本次主动威力伤害回复精力");
        int healed = actor.Hp;
        store.Play(258, 551);
        check(actor.Hp == healed, "存储回血只用一次");

        void PreviouslyUsedPower(BattleState state) =>
            state.SimHistory = new(null, true, 1, 1, 258, false);

        var priorDrain = Game(bird, first: false, setup: PreviouslyUsedPower);
        var last = Game(bird with {Pp=[5,1,2,4]}, first:false, setup:PreviouslyUsedPower).Play(258,1355);
        check(last.Mine.Pp[1]==0 && last.Mine.Stages.All(x=>x==0) && last.Mine.Hp[0]==600,
            "后手选中末PP已清空，随后删除空格不触发存储强化与吸血");
        var countered = priorDrain.Play(258, 1355);
        check(countered.Mine.Pp[1] == 0 && countered.Mine.Stages[6] == 1 && countered.Mine.Hp[0] > 600,
            "本回合先被删所选威力槽，即使扣空也增加随机强化并按本次威力伤害回血");
        var otherSlot = Game(bird, first: false, setup: PreviouslyUsedPower);
        var untouched = otherSlot.Play(3655, 1355);
        check(untouched.Mine.Pp[1] == 0 && untouched.Mine.Stages.All(x => x == 0) && untouched.Mine.Hp[0] == 600,
            "出手前删到别的槽不触发存储强化和回血");

        var switched = Game(bird);
        var original = switched.State.MyActive!;
        switched.Play(1097, 551);
        switched.Play(-2, 551);
        switched.Play(-1, 551);
        check(switched.DragonflyStorageOf(original) == (0, false) && switched.Play(258, 551).Mine.Hp[0] == 600,
            "星星和回血待机随换下同时清除");

        var missed = Game(bird, misses: [2]);
        missed.Play(1097, 551);
        var miss = missed.Play(3655, 551);
        check(miss.Mine.Hp[0] == 600 && missed.DragonflyStorageOf(missed.State.MyActive!) == (1, false),
            "主动威力未命中时消耗回血待机，未造成威力伤害就没有回血");

        var converted = Game(bird, first: false);
        converted.Play(1097, 551);
        check(converted.Play(258, 1132).Mine.Hp[0] == 600 &&
            converted.DragonflyStorageOf(converted.State.MyActive!) == (1, false), "转为敌方治疗的威力段不提供存储回血");

        var unawakened = Game(bird, setup: state => state.MyActive!.TalentLevel = 0);
        var inactive = unawakened.Play(1097, 551);
        check(inactive.Mine.Pp[0] == 4 && inactive.Mine.Stages.All(x => x == 0) &&
            unawakened.DragonflyStorageOf(unawakened.State.MyActive!) == (0, false), "未觉醒存储只支付普通变化招 PP");

        var fromHistory = Game(bird with { Pp = [0, 3, 0, 4] }, setup: state =>
        {
            state.Round = 6;
            SimEvent change = new(null, true, 1, 1, 1097, true) { Round = 1 };
            SimEvent exit = new(change, true, 1, 1, -2, false) { Round = 2 };
            SimEvent entry = new(exit, true, 2, 1, -1, false) { Round = 3 };
            SimEvent next = new(entry, true, 1, 1, 1097, false) { Round = 4 };
            SimEvent follow = new(next, true, 1, 1, 3655, false, true) { Round = 4 };
            state.SimHistory = new(follow, true, 1, 1, 1097, false) { Round = 5 };
        });
        var restored = fromHistory.State.MyActive!;
        var fork = fromHistory.Fork();
        check(fromHistory.DragonflyStorageOf(restored) == (2, true) && restored.KnownPpAt(0) == 0 &&
            restored.Stages.All(x => x == 0), "历史从主动出手还原星星和回血待机，保留快照的实际 PP 与强化");
        check(fork.Play(258, 551).Mine.Pp.SequenceEqual([0, 2, 0, 4]) &&
            fork.DragonflyStorageOf(fork.State.MyActive!) == (2, false) && fromHistory.DragonflyStorageOf(restored) == (2, true),
            "回场后只有两星，不触发满星恢复，分支星星状态彼此独立");
        var locked=Game(bird);
        for(int n=0;n<3;n++)locked.Play(1097,551);
        Array.Clear(locked.State.MyActive!.Stages);
        check(locked.Play(258,551).Mine.Pp.SequenceEqual([1,3,1,5]),"满星无正强只回复全体1 PP");
        var extra=Game(bird,setup:s=>s.MyActive!.ExtraPp=true);
        var extraCost=extra.Play(258,551);
        check(extraCost.Mine.Pp[1]==1 && extraCost.Mine.Stages.All(x=>x==0) && extraCost.Mine.Hp[0]==600,
            "额外耗PP不视为出手前被删PP");
    }
}
