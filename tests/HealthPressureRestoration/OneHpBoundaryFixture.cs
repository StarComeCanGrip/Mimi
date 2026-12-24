using System.Reflection;
using System.Text.Json;
using Mimi.Huiying;
using MxClient.Core.Combat;

namespace HealthPressureRestoration;

internal sealed class Random
{
    internal static Random Shared { get; } = new();
    private System.Random generator = new(173);
    internal void Reset() => generator = new(173);
    public int Next() { Probe.Mark("random"); return generator.Next(); }
}

internal static partial class Probe
{
    internal delegate Task<ushort?> SettlementReader(OneHpPetKey goal, OneHpPetKey[] roster, Func<CancellationToken, Task<TeamPet[]>> read, CancellationToken ct);
    internal static readonly SettlementReader ReadSettledHpAsync = typeof(PressureOneHp)
        .GetMethod("wEbHPLkYK6I", BindingFlags.NonPublic | BindingFlags.Static)!.CreateDelegate<SettlementReader>();
    internal static readonly CombatCatalog Catalog = CreateCatalog();
    internal static int DrainCasts, TransitionCasts;
    internal static bool OneHpSuccessExpected => Mode is "normal" or "drain" or "chord" or "grass-chord" or "multi" or "bag-helpers"
        or "prepare-pp" or "ready" or "all-ready" or "becomes-ready" or "zero" or "dead-on-switch" or "two-attacks"
        or "random-tie" or "fallback-drain" or "fallback-healer" or "fallback-transition" or "revive-helpers";
    internal static readonly string[] OneHpModes =
    [
        "normal", "drain", "chord", "grass-chord", "multi", "bag-helpers", "prepare-pp", "ready", "all-ready", "becomes-ready", "zero",
        "dead-on-switch", "two-attacks", "random-tie", "fallback-drain", "fallback-healer", "fallback-transition", "revive-helpers",
        "empty", "duplicate", "missing-target", "no-roster", "fresh-roster-mismatch", "interrupted", "canceled",
        "no-drain", "missing-drain-skill", "missing-many-drain-skills", "drain-no-pp", "drain-not-alive",
        "no-transition", "transition-grass", "transition-high-level", "transition-original", "transition-not-alive", "transition-invalid-instance",
        "no-healer", "missing-healer-skill", "healer-no-pp", "healer-not-alive", "grass-target", "wrong-chord-max", "no-catalog-drain",
        "wrong-guardian", "dead-battle-pet", "transition-talent", "grass-at-battle", "wrong-chord-battle-max", "wrong-drain", "drain-kills-bench", "drain-rebounds",
        "no-safe-attack", "transition-survives", "target-changed-before-heal", "wrong-heal", "wrong-settlement", "settled-roster-mismatch", "wrong-final-roster", "wrong-final-hp"
    ];

    private static CombatCatalog CreateCatalog()
    {
        string folder = Path.Combine(AppContext.BaseDirectory, "controlled-catalog");
        Directory.CreateDirectory(folder);
        int[] species = [1111, 2222, 10, 17, 18, 2330, 2604, 2831, 2830, 2166, 2213, 2344, 2445, 3244];
        File.WriteAllText(Path.Combine(folder, "spirits.json"), JsonSerializer.Serialize(species.Select(id => new { id, name = "pet" + id, features = new[] { 1 } })));
        File.WriteAllText(Path.Combine(folder, "spirit_skills.json"), JsonSerializer.Serialize(new[]
        {
            new { id = 10, name = "普通攻击", power = "40", speed = 0, description = "造成伤害" },
            new { id = 11, name = "回复攻击", power = "40", speed = 0, description = "回复精力" },
            new { id = 1449, name = "压榨", power = "--", speed = 0, description = "" },
            new { id = 1734, name = "金铠破阵", power = "--", speed = 0, description = "" },
            new { id = 1710, name = "春暖花开", power = "--", speed = 0, description = "" },
            new { id = 3453, name = "引商和弦", power = "--", speed = 0, description = "" }
        }));
        File.WriteAllText(Path.Combine(folder, "items.json"), "[]");
        File.WriteAllText(Path.Combine(folder, "weathers.json"), "[]");
        return CombatCatalog.Load(folder);
    }

    internal static void ArrangeOneHp()
    {
        Random.Shared.Reset(); DrainCasts = TransitionCasts = 0;
        foreach (CombatSpirit pet in Catalog.AllSpirits) pet.Features[0] = 1;
        var target = Add(1, 1111, 101, 150, 300);
        var second = Add(2, 2222, 102, 160, 350);
        var other = Add(3, 10, 100, 100, 300);
        Target = OneHpPetKey.Of(target); Team = [Target, OneHpPetKey.Of(second), OneHpPetKey.Of(other)];
        if (Mode is "ready" or "all-ready") Hp(target, 1);
        if (Mode == "all-ready") Hp(second, 1);
        if (Mode == "zero") Hp(target, 0);
        if (Mode is "grass-target" or "grass-chord") Catalog.Spirit(1111)!.Features[0] = 5;
        int drainSpecies = Mode == "drain" ? 2831 : 2330;
        ushort drainSkill = (ushort)(drainSpecies == 2831 ? 1449 : 1734);
        var drain = Add(0, drainSpecies, 103, 200, 300, new TeamSkill(drainSkill, Mode is "prepare-pp" or "drain-no-pp" ? (byte)0 : (byte)9));
        var transition = Add(0, 17, 104, 40, 100, new TeamSkill(10, 10));
        int healerSpecies = Mode is "chord" or "grass-chord" or "wrong-chord-max" or "wrong-chord-battle-max" ? 3244 : 2344;
        var healer = Add(0, healerSpecies, 105, 180, healerSpecies == 3244 ? (ushort)284 : (ushort)300,
            new TeamSkill((ushort)(healerSpecies == 3244 ? 3453 : 1710), Mode is "prepare-pp" or "healer-no-pp" ? (byte)0 : (byte)9));
        Archive = [new((uint)drainSpecies, "drain", 100, Instance: 103), new(17, "transition", Mode == "transition-high-level" ? 21 : 10, Instance: 104), new((uint)healerSpecies, "healer", 100, Instance: 105)];
        if (Mode == "bag-helpers") Arrange([Target, OneHpPetKey.Of(second), OneHpPetKey.Of(drain), OneHpPetKey.Of(healer), OneHpPetKey.Of(other)]);
        if (Mode is "missing-drain-skill" or "fallback-drain" or "no-catalog-drain") drain.Skills = [];
        if (Mode is "missing-healer-skill" or "fallback-healer") healer.Skills = [];
        if (Mode == "wrong-chord-max") MaxHp(healer, 300);
        if (Mode == "no-safe-attack") transition.Skills = [new(0, 10), new(11, 10)];
        if (Mode == "transition-grass") Catalog.Spirit(17)!.Features[0] = 20;
        if (Mode == "transition-original") Arrange([.. Team, OneHpPetKey.Of(transition)]);
        if (Mode == "transition-invalid-instance") Archive[1] = Archive[1] with { Instance = null };
        if (Mode == "no-drain") Archive = Archive.Where(p => p.Instance != 103).ToArray();
        if (Mode == "no-transition") Archive = Archive.Where(p => p.Instance != 104).ToArray();
        if (Mode == "no-healer") Archive = Archive.Where(p => p.Instance != 105).ToArray();
        if (Mode is "drain-not-alive" or "revive-helpers") Hp(drain, 0);
        if (Mode is "transition-not-alive" or "fallback-transition" or "revive-helpers") Hp(transition, 0);
        if (Mode is "healer-not-alive" or "revive-helpers") Hp(healer, 0);
        if (Mode == "fallback-drain")
        {
            Add(0, 2604, 106, 200, 300, new TeamSkill(1734, 9));
            Archive = [.. Archive, new(2604, "fallback drain", 90, Instance: 106)];
        }
        if (Mode == "fallback-healer")
        {
            Add(0, 2445, 106, 200, 300, new TeamSkill(1710, 9));
            Archive = [.. Archive, new(2445, "fallback healer", 90, Instance: 106)];
        }
        if (Mode is "fallback-transition" or "random-tie")
        {
            Add(0, 18, 106, 40, 100, new TeamSkill(10, 10));
            Archive = [.. Archive, new(18, "other transition", Mode == "random-tie" ? 10 : 11, Instance: 106)];
        }
        if (Mode == "missing-many-drain-skills")
        {
            drain.Skills = [];
            foreach (int species in PressureOneHp.DrainSpecies.Where(s => s != drainSpecies))
            {
                uint identity = (uint)(1000 + species);
                Add(0, species, identity, 100, 300);
                Archive = [.. Archive, new((uint)species, "missing skill", 100, Instance: identity)];
            }
        }
    }

    internal static TeamPet? PrepareOneHpPp(OneHpPetKey key, ushort skill, int casts)
    {
        if (Mode == "drain-no-pp" && PressureOneHp.DrainSpecies.Contains(key.Species) || Mode == "healer-no-pp" && PressureOneHp.HealerSpecies.Contains(key.Species)) return null;
        TeamPet pet = Pets[key];
        pet.Skills = pet.Skills.Select(s => s.Id == skill ? new TeamSkill(s.Id, (byte)casts) : s).ToArray();
        return pet.Clone();
    }

    internal static void PrepareOneHpBattle()
    {
        Battle.MyGuardian = Mode == "wrong-guardian" ? 49 : 50;
        DrainCasts = TransitionCasts = 0;
        foreach (SpiritState spirit in Battle.MySpirits)
        {
            TeamPet pet = Pets[Team.Single(k => Pets[k].Slot == spirit.Index)];
            spirit.Hp = (ushort)((pet.BagHp ?? 0) + Battle.MyGuardian);
            spirit.MaxHp = (ushort)((pet.BagMaxHp ?? 0) + Battle.MyGuardian);
            for (int i = 0; i < pet.Skills.Count; i++) spirit.SkillIds[i] = pet.Skills[i].Id;
            if (Mode == "transition-talent" && spirit.Index == 4) spirit.TalentId = 1;
            if (Mode == "dead-battle-pet" && spirit.Index == 4) spirit.Hp = 0;
            if (Mode == "wrong-chord-battle-max" && spirit.Index == 3) spirit.MaxHp = 350;
        }
        if (Mode == "grass-at-battle") Catalog.Spirit(1111)!.Features[0] = 5;
    }

    internal static void UseOneHpSkill(int slot, int species, ushort skill)
    {
        if (slot == 1)
        {
            DrainCasts++;
            int target = PressureOneHp.NextDrainSlot(skill, Battle.MySpirits.Where(p => p.Index != 1).Select(p => ((int)p.Index, (int)p.Hp)).ToArray());
            Battle.MySpirits.Single(p => p.Index == target).Hp = Mode == "wrong-drain" ? (ushort)2 : (ushort)1;
            if (Mode == "drain-kills-bench") Battle.MySpirits.Single(p => p.Index != 1 && p.Index != target).Hp = 0;
            if (Mode == "drain-rebounds" && DrainCasts == 3) Battle.MySpirits.Single(p => p.Index != 1 && p.Index != target).Hp = 2;
        }
        else if (slot == 4)
        {
            TransitionCasts++;
            if (Mode != "transition-survives" && (Mode != "two-attacks" || TransitionCasts == 2)) Battle.MySpirits.Single(p => p.Index == 4).Hp = 0;
        }
        else if (slot == 3)
        {
            Battle.MySpirits.Single(p => p.Index == 2).Hp += Mode == "wrong-heal" ? (ushort)49 : (ushort)50;
        }
    }

    internal static void BeforeOneHpRead()
    {
        if (Mode == "fresh-roster-mismatch" && Counts["async:refresh-roster"] == 1) Arrange(Team.Reverse().ToArray());
        if (Mode == "settled-roster-mismatch" && Counts.ContainsKey("async:onehp-settle")) Arrange(Team.Reverse().ToArray());
    }

    internal static void AssertOneHpCoverage()
    {
        void Count(string step, int expected)
        {
            if (Counts.GetValueOrDefault(step) != expected) throw new Exception($"Unexercised one-HP branch {Mode}: {step}, expected {expected}");
        }
        if (Mode is "normal" or "drain" or "chord" or "grass-chord") { Count("async:cast", 5); Count("async:start", 1); }
        if (Mode == "multi") { Count("async:start", 2); Count("register-helper", 6); }
        if (Mode is "fallback-drain" or "fallback-healer" or "fallback-transition") Count("register-helper", 4);
        if (Mode == "prepare-pp") Count("async:prepare-pp", 2);
        if (Mode is "ready" or "all-ready") { Count("async:start", 0); Count("async:archive", 0); Count("async:refresh-roster", 1); }
        if (Mode == "becomes-ready") Count("async:start", 0);
        if (Mode == "interrupted") Count("async:refresh-roster", 0);
        if (Mode == "dead-on-switch") Count("async:cast", 4);
        if (Mode == "two-attacks") Count("async:cast", 6);
        if (Mode == "transition-survives" && TransitionCasts != 2) throw new Exception("Transition limit not exercised");
    }
}

internal partial class GameForm
{
    private Task<(string, bool)> InvokeOneHp()
    {
        var selected = new List<HealthPressurePlanForm.Selection>();
        if (Probe.Mode != "empty")
        {
            selected.Add(new(Probe.Mode == "missing-target" ? new TeamPet(1, 1111, 100, [], 999) : Probe.Pets[Probe.Target].Clone(), 1));
            if (Probe.Mode is "multi" or "all-ready") selected.Add(new(Probe.Pets.Values.Single(p => p.CatchTime == 102).Clone(), 1));
            if (Probe.Mode == "duplicate") selected.Add(selected[0]);
        }
        return caaWc4q87u(new BattleRoutineSession(), selected.ToArray(), Probe.Cancellation.Token);
    }

    private static OneHpPetKey liLjrBGkGU(ArchivePet pet) => new((int)pet.Species, pet.Instance.Value);
    private sealed class Watcher { internal CombatCatalog? Catalog => Probe.Mode == "no-catalog-drain" ? null : Probe.Catalog; }
    private sealed partial class BattleRoutineSession
    {
        internal Watcher oXHHkfVDjtf() { Probe.Mark("watcher"); return new(); }
        internal Task Pp3HkaxvqNA(int slot, int species, CancellationToken ct)
        {
            Probe.Note($"switch:{slot}:{species}");
            return Probe.Call("switch", () =>
            {
                if (slot == 4 && Probe.Mode == "dead-on-switch") Probe.Battle.MySpirits.Single(p => p.Index == 4).Hp = 0;
                if (slot == 3 && Probe.Mode == "target-changed-before-heal") Probe.Battle.MySpirits.Single(p => p.Index == 2).Hp = 2;
                return true;
            }, ct);
        }
        internal Task lp5Hkk8Ghk1() => Probe.Call("onehp-settle", Settle);
    }
    private sealed partial class OneHpRecoverySession
    {
        internal Task<TeamPet?> AQfHTZYdgZh(TeamPet pet, CancellationToken ct)
        {
            Probe.Note($"prepare-living:{pet.Species}:{pet.CatchTime}");
            return Probe.Call<TeamPet?>("prepare-living", () =>
            {
                if (pet.BagHp == 0)
                {
                    if (Probe.Mode is "drain-not-alive" or "transition-not-alive" or "healer-not-alive" or "fallback-transition") return null;
                    Probe.Hp(Probe.Pets[OneHpPetKey.Of(pet)], 30);
                }
                return Probe.Pets[OneHpPetKey.Of(pet)].Clone();
            }, ct);
        }
    }
}
