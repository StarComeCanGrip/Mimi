using System.Reflection;
using System.Runtime.Loader;
using MxClient.Core.Combat;
using MxClient.Core.Data;
using static MxClient.Core.Combat.RoutineGuard;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: RoutineGuardChecks <Mimi.dll>");
    return 2;
}

try
{
    AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
    return GuardChecks.Run();
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

static class GuardChecks
{
    public static int Run()
    {
        var lead = new TeamPet(2, 100, 20, [new TeamSkill(11, 5), new TeamSkill(12, 3)]);
        var reserve = new TeamPet(4, 200, 19, [new TeamSkill(13, 1)]);
        TeamPet[] unsorted = [reserve, lead];
        var preset = new RoutinePreset("test", "", false, 100, [13, 12]);
        var catalog = CreateCatalog();

        (string Name, Action Check)[] cases =
        [
            ("only routine-owned NPC fights allow escape", CheckEscapePolicy),
            ("Lead null", () => ExpectLead(null, null)),
            ("Lead empty", () => ExpectLead([], null)),
            ("Lead lowest available slot", () => ExpectLead(unsorted, lead)),
            ("Lead first in tied slot", () => ExpectLead([lead, Pet(20, 13)], lead)),

            ("CheckTeam null", () => Expect(CheckTeam(null), "队伍快照")),
            ("CheckTeam empty", () => Expect(CheckTeam([]), "队伍快照")),
            ("CheckTeam level 0", () => Expect(CheckTeam([Pet(0)]))),
            ("CheckTeam level 1", () => Expect(CheckTeam([Pet(1)]), "Lv1 < 20")),
            ("CheckTeam level 19", () => Expect(CheckTeam([reserve]), "Lv19 < 20")),
            ("CheckTeam level 20 with low reserve", () => Expect(CheckTeam(unsorted))),
            ("CheckTeam level 100", () => Expect(CheckTeam([Pet(100)]))),
            ("CheckTeam level 101", () => Expect(CheckTeam([Pet(101)]))),

            ("CheckPreset missing team", () => Expect(CheckPreset(null, preset, null), "队伍快照")),
            ("CheckPreset level before species", () => Expect(CheckPreset([reserve], preset, []), "Lv19 < 20")),
            ("CheckPreset species before skills, ignore reserve", () =>
                Expect(CheckPreset(unsorted, new RoutinePreset("test", "", false, 200, [13]), null), "宠物（0xC8）")),
            ("CheckPreset wildcard species", () =>
                Expect(CheckPreset([lead], new RoutinePreset("test", "", false, 0, [11]), []))),
            ("CheckPreset no required skills", () =>
                Expect(CheckPreset([lead], new RoutinePreset("test", "", false, 100, []), null))),
            ("CheckPreset no known skills", () => Expect(CheckPreset([Pet(20)], preset, []))),
            ("CheckPreset any skill, null frames", () => Expect(CheckPreset(unsorted, preset, null))),
            ("CheckPreset any skill, empty frames", () => Expect(CheckPreset(unsorted, preset, []))),
            ("CheckPreset no match on lead", () =>
                Expect(CheckPreset([Pet(20, 11), reserve], preset, []), "技能（0xD/0xC）")),
            ("CheckPreset zero PP without frame requirements", () =>
                Expect(CheckPreset([new TeamPet(2, 100, 20, [new TeamSkill(12, 0)])], preset, null))),

            ("CheckSuppress missing team", () => Expect(CheckSuppress([], catalog), "队伍快照")),
            ("CheckSuppress level before speed", () => Expect(CheckSuppress([reserve], catalog), "Lv19 < 20")),
            ("CheckSuppress no skills", () => Expect(CheckSuppress([Pet(20)], catalog))),
            ("CheckSuppress no catalog", () => Expect(CheckSuppress([Pet(20, 11)], null))),
            ("CheckSuppress unknown skills", () => Expect(CheckSuppress([Pet(20, 99)], catalog), "本地技能表")),
            ("CheckSuppress speed 13", () => Expect(CheckSuppress([Pet(20, 12)], catalog))),
            ("CheckSuppress speed 14", () => Expect(CheckSuppress([Pet(20, 11)], catalog), "<14 速")),
            ("CheckSuppress unknown and slow", () => Expect(CheckSuppress([Pet(20, 99, 13)], catalog), "<14 速")),
            ("CheckSuppress one fast skill on lead", () => Expect(CheckSuppress(unsorted, catalog))),
            ("CheckSuppress fast reserve ignored", () =>
                Expect(CheckSuppress([new TeamPet(4, 200, 20, [new TeamSkill(12, 2)]), Pet(20, 11)], catalog), "<14 速"))
        ];

        int failures = 0;
        foreach (var test in cases)
        {
            try
            {
                test.Check();
                Console.WriteLine($"PASS {test.Name}");
            }
            catch (Exception error)
            {
                failures++;
                Console.Error.WriteLine($"FAIL {test.Name}: {error}");
            }
        }

        Console.WriteLine($"{cases.Length - failures}/{cases.Length} checks passed.");
        return failures == 0 ? 0 : 1;
    }

    private static void CheckEscapePolicy()
    {
        foreach (bool owned in new[] { true, false })
        {
            for (int code = 0; code <= byte.MaxValue; code++)
            {
                byte type = (byte)code;
                bool permitted = owned && type is 1 or 2;
                bool player = type is 3 or 17 or 21;
                string reason = RoutineAutoEscape.Why(owned, type);
                if (RoutineAutoEscape.IsPlayerBattle(type) != player || RoutineAutoEscape.MayEscape(owned, type) != permitted ||
                    string.IsNullOrEmpty(reason) != permitted || (!permitted && !reason.Contains(!owned ? "不是例程" : player ? "玩家对战" : "类型未知")))
                    throw new InvalidOperationException($"Escape policy mismatch: type={type}, owned={owned}");
            }
        }
    }

    private static TeamPet Pet(int level, params ushort[] skills) =>
        new(2, 100, level, skills.Select(id => new TeamSkill(id, 5)).ToArray());

    private static CombatCatalog CreateCatalog()
    {
        CombatSkillRow[] skills =
        [
            new() { Id = 11, Speed = 14 },
            new() { Id = 12, Speed = 13 },
            new() { Id = 13, Speed = 15 }
        ];
        var factory = typeof(CombatCatalog).GetMethod("FromRows", BindingFlags.NonPublic | BindingFlags.Static)
            ?? throw new MissingMethodException(nameof(CombatCatalog), "FromRows");
        return (CombatCatalog)factory.Invoke(null,
            [skills, Array.Empty<CombatSpiritRow>(), Array.Empty<CombatItemRow>(), Array.Empty<CombatWeatherRow>()])!;
    }

    private static void ExpectLead(TeamPet[]? team, TeamPet? expected)
    {
        var actual = Lead(team);
        if (!ReferenceEquals(actual, expected))
            throw new InvalidOperationException($"Expected lead {expected}, got {actual}");
    }

    private static void Expect(RoutineGate gate, string? reason = null)
    {
        bool pass = reason is null;
        bool reasonMatches = reason is null ? gate.Reason == "" : gate.Reason.Contains(reason, StringComparison.Ordinal);
        if (gate.Ok != pass || gate.Blocked == pass || !reasonMatches)
            throw new InvalidOperationException($"Expected {reason ?? "pass"}, got Ok={gate.Ok}, Blocked={gate.Blocked}, Reason={gate.Reason}");
    }
}
