using MxClient.Core.Combat;

internal static class JanMachineChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool, string> check, SimPet plain)
    {
        int[] moves = [1645, 2352, 2353, 2354, 3286, 3287, 3288, 2195, 2638, 2639, 2640];
        check(moves.All(BattleSimulation.HasDedicatedRule), "January mechanical moves have dedicated rules");

        BattleSimulation Make(SimPet own) =>
            new(catalog, BattleLab.Load(new([], [own], [plain with { Hp = 1800, MaxHp = 1800, Skills = [247, 19, 1442, 1763] }]), catalog),
                new("January mechanical checks", []));

        var duke = Make(new(2743, 300, [2352, 2353, 2354, 1645], 320, 750, Panel:new(350, 330, 300, 320)));
        var repaired = duke.Play(2352, 247);
        check(repaired.Mine.Hp[0] == 600 && duke.State.MyActive!.ImmuneStatus != 0,
            "Duke repairs 40 percent maximum HP and gains status immunity");
        var blade = duke.Play(2354, 247);
        check(blade.Field == 15 && blade.Rival.Hp[0] <= repaired.Rival.Hp[0] - 192,
            "Duke's blade calls Ironwall and uses up to three fixed segments from remaining repair PP");

        var frank = new SimPet(3175, 700, [3286, 3287, 3288, 1305], 320, 750, Panel:new(350, 330, 300, 320));
        var storm = Make(frank).Play(1305, 247);
        check(storm.Field == 4 && storm.Rival.Hp[0] < 1800, "Frank's existing electromagnetic storm calls thunder and deals fixed damage");
        var noTalent = Make(frank).Play(3288, 247);
        var overclock = Make(frank with { Talent = 72 }).Play(3288, 247);
        check(overclock.Rival.Hp[0] < noTalent.Rival.Hp[0], "Overclock strengthens mechanical power attacks");
        var trained = Make(frank with { Talent = 73 }).Play(3286, 247);
        check(trained.Rival.Hp[0] == 1800 - 24, "Stored Edge adds three fixed damage per maximum PP");

    }
}
