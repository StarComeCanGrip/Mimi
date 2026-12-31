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
    }
}
