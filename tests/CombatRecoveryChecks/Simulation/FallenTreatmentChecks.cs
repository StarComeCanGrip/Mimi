using MxClient.Core.Combat;

internal static class FallenTreatmentChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool, string> check)
    {
        ushort[] palMoves = [1992, 437, 1993, 1132];
        ushort[] earlMoves = [1132, 2636, 1343, 2635];
        SimPet pal = new(2528, 600, [1132, 551], 300, 1000, Panel: new(340, 340, 340, 340));
        SimPet foe = new(2941, 1200, [258, 2637, 1343, 437], 270, Panel: new(390, 340, 340, 340));
        BattleSimulation Game(SimPet user, bool first = true, Action<BattleState>? setup = null)
        {
            var state = BattleLab.Load(new([], [user], [foe]), catalog);
            setup?.Invoke(state);
            return new(catalog, state, new("堕落治疗", []) { ReplayFirst = first });
        }

        var normal = Game(pal).Play(551, 258);
        var reversed = Game(pal).Play(1132, 258);
        check(normal.Mine.Hp[0] < 600 && reversed.Mine.Hp[0] == 1200 - normal.Mine.Hp[0] &&
            reversed.Rival.Hp[0] == 1200 && reversed.Mine.Pp[0] == 3,
            "先手堕落治疗把后手威力伤害转成等量治疗且不反伤");

        var fixedHeal = Game(pal with { Hp = 280 }).Play(1132, 2637);
        check(fixedHeal.Mine.Hp[0] == 1000 && fixedHeal.Rival.Hp[0] == 1200, "先手堕落治疗也能转化 999 固伤");
        var late = Game(pal, first: false).Play(1132, 258);
        check(late.Mine.Hp[0] == normal.Mine.Hp[0], "后手堕落治疗不能补回先出的伤害");
        var boss = Game(pal, setup: state => state.CombatType = 2).Play(1132, 258);
        check(boss.Mine.Hp[0] < 600, "堕落治疗对 Boss 不转换伤害");

        var before = Game(pal, first: false, setup: state =>
        {
            state.MyActive!.Buffs.Add(new(5, 1, 0));
            state.MyActive.Stages[0] = -2;
            state.MyActive.Stages[4] = 2;
        });
        var cleansed = before.Play(1132, 258);
        check(cleansed.Mine.Stages[0] == 0 && cleansed.Mine.Stages[4] == 2 && cleansed.Rival.Stages[0] == -2 &&
            !before.State.MyActive!.Buffs.Exists(b => b.Id == 5) && before.State.RivalActive!.Buffs.Exists(b => b.Id == 5),
            "后手堕落治疗转移已有中毒与负强化，保留正强化");

        var debuffs = Game(pal);
        var stages = debuffs.Play(1132, 1343);
        check(stages.Mine.Stages[3] == 0 && stages.Rival.Stages[3] == -3, "后手夜幕降临的两段降魔防转移给施招者");
        var sleep = debuffs.Play(1132, 437);
        check(sleep.Mine.ControlLeft == 0 && sleep.Rival.ControlLeft == HardControl.Duration, "后手催眠转移给施招者");

        var later = Game(pal);
        later.Play(1132, 258);
        int heal = later.State.MyActive!.Hp;
        check(later.Play(551, 258).Mine.Hp[0] < heal, "堕落治疗的受击转疗在下一回合前结束");

        var presets = BagLeague.Defaults();
        check(presets.Any(p => p.Id == 2528 && p.Moves.SequenceEqual(palMoves)) &&
            presets.Any(p => p.Id == 2941 && p.Moves.SequenceEqual(earlMoves)) &&
            presets.Any(p => p.Id == 2941 && p.Moves.SequenceEqual(new ushort[] { 2635, 1132, 2636, 2637 })),
            "训练池含双方实战堕落治疗配招并保留伯爵轮尾变体");
        var missingPal = new LeaguePet(2528, 0, [1992, 437, 1993, 0]);
        var missingEarl = new LeaguePet(2941, 0, [0, 2636, 1343, 2635]);
        var otherPal = new LeaguePet(2528, 0, [1993, 1994, 1177, 1992]);
        check(BagLeague.CompleteObserved(missingPal, presets).Single().Moves.SequenceEqual(palMoves) &&
            BagLeague.CompleteObserved(missingEarl, presets).Single().Moves.SequenceEqual(earlMoves) &&
            BagLeague.CompleteObserved(otherPal, presets).Single() == otherPal,
            "发掘的配招只用堕落治疗变体补历史未知槽，已确认的整套配招保持原样");
    }
}
