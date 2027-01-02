using System.Collections.Concurrent;
using System.Diagnostics;
using System.Text.Json;
using Mimi.Huiying;
using MxClient.Core.Combat;

namespace HealthPressureRestoration;

internal sealed record Scenario(string Flow, string Mode, string Delay = "all", string At = "", string Effect = "", string SecondAt = "");
internal sealed class UiContext : SynchronizationContext
{
    private readonly ConcurrentQueue<(SendOrPostCallback Callback, object State)> queue = new();
    public override void Post(SendOrPostCallback callback, object state) => queue.Enqueue((callback, state));
    internal bool Pump() { if (!queue.TryDequeue(out var item)) return false; item.Callback(item.State); return true; }
}
internal static partial class Probe
{
    internal static Scenario Test;
    internal static GameForm Form;
    internal static CancellationTokenSource Cancellation;
    internal static readonly List<string> Trace = new(), Steps = new();
    internal static readonly Dictionary<string, int> Counts = new();
    internal static readonly ConcurrentQueue<Action> Pending = new();
    internal static readonly Dictionary<OneHpPetKey, TeamPet> Pets = new();
    internal static readonly Dictionary<uint, PressurePotion> Potions = new();
    internal static OneHpPetKey[] Team = [], OriginalTeam = [];
    internal static OneHpPetKey Target;
    internal static ArchivePet[] Archive = [];
    internal static int Injections, RosterRestores, ScopeDisposals;
    internal static bool InBattle;
    internal static uint Encounter;
    internal static BattleState Battle = new();
    internal static string Mode => Test.Mode;
    private static readonly System.Reflection.PropertyInfo HpProperty = typeof(TeamPet).GetProperty(nameof(TeamPet.BagHp))!;
    private static readonly System.Reflection.PropertyInfo MaxHpProperty = typeof(TeamPet).GetProperty(nameof(TeamPet.BagMaxHp))!;
    internal static void Hp(TeamPet pet, ushort? hp) => HpProperty.SetValue(pet, hp);
    internal static void MaxHp(TeamPet pet, ushort? hp) => MaxHpProperty.SetValue(pet, hp);
    internal static void Note(string value) => Trace.Add(value);
    internal static string Key(OneHpPetKey key) => key.Species + ":" + key.CatchTime;
    internal static string Mark(string name)
    {
        Counts.TryGetValue(name, out int count); Counts[name] = ++count;
        string key = name + "#" + count; Steps.Add(key); Note(key);
        if (key == Test.SecondAt || key == Test.At && Test.Effect == "throw")
        { Injections++; throw new InvalidOperationException("injected:" + key); }
        return key;
    }
    internal static string Token(CancellationToken token) => !token.CanBeCanceled ? "none" : token == Cancellation.Token ? "main" : "verify";
    internal static Task<T> Call<T>(string name, Func<T> result, CancellationToken token = default)
    {
        Note("token:" + Token(token));
        string key = Mark("async:" + name);
        var completion = new TaskCompletionSource<T>(TaskCreationOptions.RunContinuationsAsynchronously);
        void Complete()
        {
            Note("complete:" + key);
            try
            {
                if (token.IsCancellationRequested) { completion.SetCanceled(token); return; }
                if (Test.At == key && Test.Effect is "fault" or "io" or "cancel-task")
                {
                    Injections++;
                    if (Test.Effect == "cancel-task") completion.SetCanceled();
                    else if (Test.Effect == "io") completion.SetException(new IOException("injected:" + key));
                    else completion.SetException(new InvalidOperationException("injected:" + key));
                    return;
                }
                T value = result();
                if (Test.At == key && Test.Effect != "")
                {
                    Injections++;
                    switch (Test.Effect)
                    {
                        case "cancel-main": Cancellation.Cancel(); break;
                        case "hp-null": Hp(Pets[Target], null); break;
                        case "max-null": MaxHp(Pets[Target], null); break;
                        case "hp-zero": Hp(Pets[Target], 0); break;
                        case "hp-over-max": Hp(Pets[Target], 65535); break;
                        case "slot-change": Pets[Target].Slot = 6; break;
                        case "remove-target": Team = Team.Where(k => k != Target).ToArray(); break;
                        default: throw new Exception("Unknown effect " + Test.Effect);
                    }
                }
                completion.SetResult(value);
            }
            catch (Exception ex) { completion.SetException(ex); }
        }
        if (Test.Delay == "all" || Test.Delay == key) Pending.Enqueue(Complete); else Complete();
        return completion.Task;
    }
    internal static TeamPet[] Snapshot() => Team.Select(k => Pets[k].Clone()).ToArray();
    internal static TeamPet Add(int slot, int species, uint catchTime, ushort? hp, ushort? max, params TeamSkill[] skills)
    {
        var pet = new TeamPet(slot, species, 100, skills, catchTime) { BagHp = hp, BagMaxHp = max };
        Pets.Add(OneHpPetKey.Of(pet), pet); return pet;
    }
    internal static void Arrange(OneHpPetKey[] keys)
    {
        Team = keys.ToArray();
        for (int i = 0; i < Team.Length; i++) Pets[Team[i]].Slot = i + 1;
    }
    internal static void Reset(Scenario test)
    {
        Test = test; Trace.Clear(); Steps.Clear(); Counts.Clear(); Pending.Clear(); Pets.Clear(); Potions.Clear();
        Injections = RosterRestores = ScopeDisposals = 0; InBattle = false; Encounter = 0; Battle = new();
        Cancellation = new();
#if ONEHP
        if (test.Flow == "onehp") ArrangeOneHp();
        else
#endif
        if (test.Flow == "custom")
        {
            var lead = Add(1, 10, 100, 200, 300);
            var target = Add(2, 1111, 101, 150, 300);
            var other = Add(3, 2222, 102, 120, 300);
            Target = OneHpPetKey.Of(target);
            Team = [OneHpPetKey.Of(lead), Target, OneHpPetKey.Of(other)];
            if (Mode == "lead-target") Arrange([Target, OneHpPetKey.Of(lead), OneHpPetKey.Of(other)]);
            if (Mode == "direct-potion") Hp(target, 30);
            if (Mode == "ready") Hp(target, 60);
            if (Mode == "zero") Hp(target, 0);
            if (Mode == "missing-hp") Hp(target, null);
            if (Mode == "missing-max") MaxHp(target, null);
            if (Mode == "bad-max") MaxHp(target, 100);
            if (Mode == "too-small") MaxHp(target, 20);
        }
        else if (test.Flow == "aodenuo")
        {
            var target = Add(1, 3220, 101, 150, 300, new TeamSkill(3383, 5));
            var other = Add(2, 10, 100, 123, 300);
            Target = OneHpPetKey.Of(target);
            Team = [Target, OneHpPetKey.Of(other)];
            if (Mode == "single") Team = [Target];
            if (Mode is "zero" or "small-max") Hp(target, 0);
            if (Mode == "small-max") MaxHp(target, 20);
            if (Mode is "ready" or "ready-pp-changed") target.Skills = [new(3383, 0)];
#if CURRENT_AODENUO
            if (Mode is "ready-zero" or "ready-hp-changed" or "ready-dead-helper") target.Skills = [new(3383, 0)];
            if (Mode == "ready-zero") Hp(target, 0);
            if (Mode == "mixed")
            {
                other.Skills = [new(2682, 4)];
                var elena = Add(3, 2810, 104, 145, 300, new TeamSkill(2433, 6));
                Arrange([OneHpPetKey.Of(other), OneHpPetKey.Of(elena), Target]);
                if (AodenuoSuppression.SelectedAodenuoTarget(Snapshot())?.CatchTime != target.CatchTime ||
                    AodenuoSuppression.SelectedAodenuoTarget([other, elena]) != null)
                    throw new Exception("Wrong dedicated toolbar target");
            }
#endif
            if (Mode == "one-pp") target.Skills = [new(3383, 1)];
            if (Mode == "missing-skill") target.Skills = [];
            if (Mode == "conflicting-skill") target.Skills = [new(3383, 5), new(2682, 5)];
            if (Mode == "missing-hp") Hp(target, null);
            if (Mode == "missing-max") MaxHp(target, null);
            if (Mode == "invalid-hp") Hp(target, 301);
            if (Mode == "invalid-slot") target.Slot = 3;
            if (Mode == "duplicate-team") Team = [Target, Target];
            var helper = Add(0, 1906, 103, 200, 300);
            if (Mode is "helper-zero" or "helper-zero-no-stock" or "helper-revive-bad") Hp(helper, 0);
            if (Mode == "ready-dead-helper") Hp(helper, 0);
            if (Mode is "helper-invalid-hp" or "fallback-helper") Hp(helper, null);
            if (Mode == "helper-invalid-max") MaxHp(helper, 0);
            if (Mode == "helper-over-max") Hp(helper, 301);
            Archive = [new(1906, "helper", Mode == "helper-low-level" ? 19 : Mode == "helper-high-level" ? 101 : 100,
                Instance: 103, Hp: Mode == "unknown-archive-hp" ? null : helper.BagHp)];
            if (Mode == "no-helper") Archive = [];
            if (Mode == "only-original") Archive = [new(10, "original teammate", 100, Instance: 100, Hp: 123)];
            if (Mode == "invalid-archive") Archive = [new(1906, "zero instance", 100, Instance: 0, Hp: 200), new(1906, "no instance", 100, Hp: 200), new(0, "zero species", 100, Instance: 103, Hp: 200)];
            if (Mode == "fallback-helper")
            {
                Add(0, 1907, 104, 100, 300);
                Archive = [Archive[0] with { Hp = 200 }, new(1907, "fallback", 100, Instance: 104, Hp: 100)];
            }
            if (Mode is "helper-limit" or "helper-twelfth")
            {
                var candidates = new List<ArchivePet>();
                for (uint i = 0; i < 13; i++)
                {
                    Add(0, 2000 + (int)i, 200 + i, i == (Mode == "helper-limit" ? 12 : 11) ? (ushort)200 : null, 300);
                    candidates.Add(new(2000 + i, "candidate", 100, Instance: 200 + i, Hp: (int)(300 - i)));
                }
                Archive = candidates.ToArray();
            }
            if (Mode == "helper-order")
            {
                Add(0, 1907, 104, null, 300);
                Add(0, 1908, 105, null, 300);
                Add(0, 1909, 106, null, 300);
                Add(0, 1910, 107, null, 300);
                Archive = [new(1906, "unknown", 100, Instance: 103), new(1907, "dead", 100, Instance: 104, Hp: 0),
                    new(1908, "higher hp", 20, Instance: 105, Hp: 200), new(1909, "higher level", 100, Instance: 106, Hp: 100), new(1910, "lower level", 20, Instance: 107, Hp: 100)];
            }
        }
        else
        {
            var target = Add(1, 2368, 101, 150, 350, new TeamSkill(1750, 10));
            var second = Add(2, 2368, 102, 160, 350, new TeamSkill(1750, 10));
            var other = Add(3, 10, 100, 100, 300);
            Target = OneHpPetKey.Of(target);
            Team = [Target, OneHpPetKey.Of(second), OneHpPetKey.Of(other)];
            if (Mode == "ready") Hp(target, 40);
            if (Mode == "all-ready") { Hp(target, 40); Hp(second, 40); }
            if (Mode == "zero") Hp(target, 0);
            if (Mode == "missing-hp") Hp(target, null);
            if (Mode == "missing-max") MaxHp(target, null);
            if (Mode == "small-max") { Hp(target, 60); MaxHp(target, 100); }
            if (Mode == "missing-blessing") target.Skills = [];
            int helperSpecies = Mode == "emperor" ? 1906 : Mode == "siphon" ? 3001 : 2330;
            ushort skill = SnowPressurePlan.ExpectedSkill(helperSpecies);
            var helper = Add(0, helperSpecies, 103, Mode == "helper-zero" ? (ushort)0 : (ushort)200, 300, new TeamSkill(skill, 10));
            if (Mode is "missing-helper-skill" or "fallback-helper") helper.Skills = [];
            if (Mode == "helper-invalid-hp") Hp(helper, null);
            Archive = [new((uint)helperSpecies, "helper", 100, 0, 103)];
            if (Mode == "no-helper") Archive = [];
            if (Mode == "fallback-helper")
            {
                Add(0, 1906, 104, 200, 300, new TeamSkill(1270, 10));
                Archive = [.. Archive, new(1906, "second helper", 100, 0, 104)];
            }
            if (Mode == "bag-helper") Team = [Target, OneHpPetKey.Of(helper), OneHpPetKey.Of(other)];
        }
        if (Mode == "no-roster") Team = [];
        OriginalTeam = Team.ToArray();
        Form = new();
        if (Mode == "canceled") Cancellation.Cancel();
    }
    internal static object State() => new
    {
        InBattle, RosterRestores, ScopeDisposals, canceled = Cancellation.IsCancellationRequested,
#if AODENUO
        pp = Pets.OrderBy(p => p.Key.CatchTime).Select(p => new { key = Key(p.Key), pp = AodenuoSuppression.Pp(p.Value) }).ToArray(),
#endif
#if ONEHP
        skills = Pets.OrderBy(p => p.Key.CatchTime).Select(p => new { key = Key(p.Key), skills = p.Value.Skills.Select(s => $"{s.Id}:{s.Pp}").ToArray() }).ToArray(),
#endif
        team = Team.Select(Key).ToArray(),
        pets = Pets.OrderBy(p => p.Key.CatchTime).Select(p => new { key = Key(p.Key), p.Value.Slot, p.Value.BagHp, p.Value.BagMaxHp }).ToArray()
    };
}
internal sealed class HealthPressurePlanForm
{
    internal sealed class Selection(TeamPet pet, int target)
    {
        internal TeamPet Pet = pet;
        internal int Ert0JXN0SRY() => target;
    }
}
internal static class MainObfuscationRuntime { internal static void y9vKDXS2hFZ() { } }
internal static class PetTalentCache
{
    internal static IReadOnlyList<int> zb7yYG2I6WR(uint species)
    { Probe.Mark("talent-query"); return Probe.Mode is "talent" or "scope-warning" ? [1] : []; }
}
internal partial class GameForm
{
    internal Task<(string, bool)> Invoke()
    {
#if AODENUO
        return cy27u15QAk(new BattleRoutineSession(), Probe.Mode == "missing-target" ? new OneHpPetKey(3220, 999) : Probe.Target, Probe.Cancellation.Token);
#elif ONEHP
        return InvokeOneHp();
#else
        var selected = new List<HealthPressurePlanForm.Selection>();
        if (Probe.Mode != "empty")
        {
            int target = Probe.Mode == "target-zero" ? 0 : Probe.Mode == "invalid-target" ? 1 : 60;
            selected.Add(new(Probe.Pets[Probe.Target].Clone(), target));
            if (Probe.Mode is "multi" or "all-ready") selected.Add(new(Probe.Pets.Values.Single(p => p.CatchTime == 102).Clone(), 90));
            if (Probe.Mode == "duplicate") selected.Add(selected[0]);
        }
        var fight = new BattleRoutineSession();
        return Probe.Test.Flow == "custom" ? njSVOvwpc4(fight, default, selected.ToArray(), 0, Probe.Cancellation.Token)
            : kW3WLolcnZ(fight, selected.ToArray(), Probe.Cancellation.Token);
#endif
    }
    private TeamPet[] JJbV0t7Qwi() { Probe.Mark("snapshot"); return Probe.Snapshot(); }
    private static bool CyOVDXXsej(TeamPet a, TeamPet b) => OneHpPetKey.Of(a) == OneHpPetKey.Of(b);
    private static void cl5atN1WIo(string text) { Probe.Note("log:" + text); Probe.Mark("log"); }
    private void SetStatus(string text) { Probe.Note("status:" + text); Probe.Mark("status"); }
    private string t6FVuD9k15(TeamPet pet) { Probe.Mark("pet-label"); return $"{pet.Slot}号位{pet.Species}"; }
    private string gVLVK0sgtU(int species) { Probe.Mark("species-name"); return "pet" + species; }
    private static string L8MjLUyjvX(ushort skill) { Probe.Mark("skill-name"); return "skill" + skill; }
    private static string Dnwj84Mio6(string text) { Probe.Mark("missing-message"); return text; }
    private static OneHpPetKey YftjOVMAxa(ArchivePet pet) => new((int)pet.Species, pet.Instance ?? 0);
    private Task pnwW5Nhdd9(BattleRoutineSession fight, PressurePotion[] potions, CancellationToken ct) => Ensure("custom-potions", potions, ct);
    private Task Ps8W8AavS2(BattleRoutineSession fight, PressurePotion[] potions, CancellationToken ct) => Ensure("snow-potions", potions, ct);
    private static Task Ensure(string label, PressurePotion[] potions, CancellationToken ct)
    {
        Probe.Note("potions:" + string.Join(",", potions.Select(p => p.ItemId)));
        return Probe.Call(label, () => { foreach (var p in potions) Probe.Potions[p.ItemId] = p; return true; }, ct);
    }
    private sealed class PetRoutineScope : IDisposable
    {
        internal PetRoutineScope(GameForm form, BattleRoutineSession fight, TeamPet pet)
        { Probe.Note($"scope-pet:{pet.Slot}:{pet.Species}:{pet.CatchTime}"); Probe.Mark("scope-ctor"); }
        internal Task yOZHTrqsoQG(CancellationToken ct) => Probe.Call("scope-prepare", () => true, ct);
        internal Task<string?> D61HT5Z2yj5() => Probe.Call<string?>("scope-restore", () => Probe.Mode == "scope-warning" ? "恢复警告" : null);
        public void Dispose() { Probe.Mark("scope-dispose"); Probe.ScopeDisposals++; }
    }
    private sealed partial class BattleRoutineSession
    {
        internal Task<TeamPet> NRQHkmRwURF(TeamPet pet)
        {
            Probe.Note($"read-pet:{pet.Slot}:{pet.Species}:{pet.CatchTime}");
            return Probe.Call("read-pet", () => Probe.Pets[OneHpPetKey.Of(pet)].Clone());
        }
        internal Task<Dictionary<uint, int>> NHGHkUWE5mU(CancellationToken ct) => Probe.Call("stock", () => new Dictionary<uint, int> { [16842754] = Probe.Mode == "no-stock" ? 0 : Probe.Mode == "helper-zero-no-stock" ? 1 : 30, [16842755] = 30, [16842756] = 30 }, ct);
        internal Task mIlHkWD22Qt(PlanOp op, CancellationToken ct, uint firstIdentity = 0, int? beforeHp = null)
        {
            Probe.Note($"op:{op.Action}:{op.Slot}:{op.Species}:{op.Value}:{op.Extra}:{op.CatchTime}:{op.Count}:first={firstIdentity}:hp={beforeHp}");
            return Probe.Call("op-" + op.Action, () =>
            {
                var key = new OneHpPetKey(op.Species, op.CatchTime);
                if (op.Action == PlanAction.BagSwap)
                {
                    int index = Array.IndexOf(Probe.Team, key);
                    (Probe.Team[0], Probe.Team[index]) = (Probe.Team[index], Probe.Team[0]); Probe.Arrange(Probe.Team);
                }
                else
                {
                    var pet = Probe.Pets[key];
                    Probe.Hp(pet, (ushort)PressurePotions.AfterPotion(pet.BagHp!.Value, pet.BagMaxHp!.Value, Probe.Potions[op.Value]));
                    if (Probe.Mode == "wrong-potion") Probe.Hp(pet, (ushort?)(pet.BagHp + 1));
                }
                return true;
            }, ct);
        }
        internal Task c3RHkn3XZA8(uint encounter, CancellationToken ct, TeamPet? pressureLead = null)
        {
            Probe.Note($"start:{encounter}:lead={pressureLead?.Species}:{pressureLead?.CatchTime}");
            return Probe.Call("start", () =>
            {
                Probe.Encounter = encounter; Probe.InBattle = true; Probe.Battle = new();
                Probe.Battle.MyGuardian = Probe.Test.Flow == "snow" || Probe.Mode == "wrong-guardian" ? 50 : 0;
                foreach (var key in Probe.Team)
                {
                    var p = Probe.Pets[key];
                    var spirit = new SpiritState { Index = p.Slot, Id = (uint)p.Species, Hp = (ushort)((p.BagHp ?? 0) + Probe.Battle.MyGuardian), MaxHp = (ushort)((p.BagMaxHp ?? 0) + Probe.Battle.MyGuardian) };
                    if (Probe.Mode == "zero-battle-max") spirit.MaxHp = 0;
                    if (Probe.Mode == "wrong-battle-hp") spirit.Hp++;
                    Probe.Battle.MySpirits.Add(spirit);
                }
#if ONEHP
                Probe.PrepareOneHpBattle();
#endif
                return true;
            }, ct);
        }
        internal SpiritState Pet(int slot, int species) { Probe.Mark("battle-pet"); return Probe.Battle.MySpirits.Single(p => p.Index == slot && p.Id == species); }
        internal BattleState tkOHpunZRiO() { Probe.Mark("battle-state"); return Probe.Battle; }
        internal Task xa9HkCGBeL7(int species, CancellationToken ct) => Probe.Call("lower-hp", () =>
        {
            if (Probe.Test.Flow == "aodenuo")
            {
                var target = Probe.Battle.MySpirits.Single(p => p.Id == species);
                int damage = Probe.Mode switch
                {
                    "three-battles" => 60, "sixth-zero" => 25, "six-limit" => 10,
                    "no-damage" => 0, "stalled-reset" => Probe.Counts["async:lower-hp"] % 2 == 1 ? 0 : 50,
                    _ => 65535
                };
                target.Hp = (ushort)Math.Max(0, target.Hp - damage);
            }
            else if (Probe.Mode != "no-damage") Probe.Battle.MySpirits.Single(p => p.Id == species).Hp = 0;
            return true;
        }, ct);
        private static bool Settle()
        {
            if (!Probe.InBattle) return true;
            foreach (var spirit in Probe.Battle.MySpirits)
            {
                var pet = Probe.Pets[Probe.Team.Single(k => Probe.Pets[k].Slot == spirit.Index && k.Species == spirit.Id)];
                Probe.Hp(pet, (ushort)Math.Max(0, spirit.Hp - Probe.Battle.MyGuardian));
                if (Probe.Mode == "bad-final-hp" && Probe.Encounter == 117000 && pet.Species == 2368) Probe.Hp(pet, (ushort?)(pet.BagHp + 1));
                if (Probe.Mode == "missing-settlement-hp" && pet.Species == 3220) Probe.Hp(pet, null);
#if ONEHP
                if (Probe.Mode == "wrong-settlement" && spirit.Index == 2) Probe.Hp(pet, 2);
#endif
            }
            Probe.InBattle = false; return true;
        }
        internal Task W30HkhsAQZW(bool final = false)
        {
            if (Probe.Test.Flow == "aodenuo") Probe.Note("final-exit:" + final);
            return Probe.Call("custom-exit", Settle);
        }
        internal Task rGxHkpK1G5R() => Probe.Call("snow-exit", Settle);
        internal Task rnlHkw5KrL0(TeamPet target, TeamPet lead, TeamPet[] original)
        {
            Probe.Note($"restore-order:{target.CatchTime}:{lead.CatchTime}");
            return Probe.Call("custom-restore-order", () => { Probe.Arrange(original.OrderBy(p => p.Slot).Select(OneHpPetKey.Of).ToArray()); return true; });
        }
        internal bool R3fHkAZyTcF() { Probe.Mark("session-current"); return Probe.Mode != "stale-session"; }
        internal bool D10Hpb49ITy() { Probe.Mark("session-connected"); return Probe.Mode != "disconnected"; }
        internal void RuAHkBmkKNk(TeamPet[] team) { Probe.Note("session-roster:" + string.Join(",", team.Select(p => Probe.Key(OneHpPetKey.Of(p))))); Probe.Mark("accept-roster"); }
        internal Task<FightResult?> iplHk332CvV(int slot, int species, ushort skill, CancellationToken ct)
        {
            Probe.Note($"cast:{slot}:{species}:{skill}");
            return Probe.Call<FightResult?>("cast", () =>
            {
#if ONEHP
                Probe.UseOneHpSkill(slot, species, skill);
                return null;
#else
                if (skill == 3383)
                {
                    var pet = Probe.Pets[Probe.Target];
                    int pp = AodenuoSuppression.Pp(pet);
                    pet.Skills = [new(3383, (byte)(pp - (Probe.Mode == "no-pp-use" ? 0 : Probe.Mode == "two-pp-use" ? 2 : 1)))];
                }
                else if (skill == 1750)
                {
                    if (Probe.Mode != "zero-fails") Probe.Battle.MySpirits.Single(p => p.Index == slot && p.Id == species).Hp = 0;
                }
                else
                {
                    var target = Probe.Battle.MySpirits.Single(p => p.Index == 2);
                    target.Hp = (ushort)(target.Hp - SnowPressurePlan.Routes.Single(r => r.Skill == skill).DrainPerCast);
                    if (Probe.Mode == "wrong-drain") target.Hp++;
                }
                return null;
#endif
            }, ct);
        }
    }
    private sealed partial class OneHpRecoverySession
    {
        private readonly OneHpPetKey[] original;
        internal OneHpRecoverySession(GameForm form, BattleRoutineSession fight, TeamPet[] team)
        { Probe.Mark("roster-ctor"); original = team.OrderBy(p => p.Slot).Select(OneHpPetKey.Of).ToArray(); }
        internal Task<bool> H8kHTBTAtHF(CancellationToken ct) => Probe.Call("recover-interrupted", () => Probe.Mode == "interrupted", ct);
        internal Task<TeamPet[]> Ci3HTIpKldw(CancellationToken ct) => Probe.Call("refresh-roster", () =>
        {
#if ONEHP
            Probe.BeforeOneHpRead();
#endif
            return Probe.Snapshot();
        }, ct);
        internal Task<ArchivePet[]> EPNHTW02q2Z(CancellationToken ct, bool reserveOnly = false) => Probe.Call("archive", () => Probe.Archive, ct);
        internal void BQGHTavp2bp(OneHpPetKey key) { Probe.Note("borrow:" + Probe.Key(key)); Probe.Mark("register-helper"); }
        internal Task<TeamPet[]> EiEHTqsThBd(OneHpPetKey[] keys, CancellationToken ct)
        {
            Probe.Note("arrange:" + string.Join(",", keys.Select(Probe.Key)));
            return Probe.Call("arrange", () =>
            {
                Probe.Arrange(keys);
#if ONEHP
                if (Probe.Mode == "becomes-ready" && Probe.Counts["async:arrange"] == 1) Probe.Hp(Probe.Pets[Probe.Target], 1);
#endif
                return Probe.Snapshot();
            }, ct);
        }
        internal Task<TeamPet?> cDtHTUnIsZ6(OneHpPetKey key, ushort skill, int casts, CancellationToken ct, string name = "压1血")
        {
            Probe.Note($"prepare-pp:{Probe.Key(key)}:{skill}:{casts}:{name}");
#if ONEHP
            return Probe.Call<TeamPet?>("prepare-pp", () => Probe.PrepareOneHpPp(key, skill, casts), ct);
#else
            return Probe.Call<TeamPet?>("prepare-pp", () =>
                Probe.Mode == "target-no-pp" && key.Species == 2368 || Probe.Mode == "helper-no-pp" && key.Species != 2368 ? null : Probe.Pets[key].Clone(), ct);
#endif
        }
        internal Task U8OHTjg3DQt(OneHpPetKey key, CancellationToken ct)
        {
            Probe.Note("revive:" + Probe.Key(key));
            return Probe.Call("revive-helper", () =>
            {
                var pet = Probe.Pets[key];
                int hp = Probe.Test.Flow == "aodenuo" ? Math.Min(30, (int)pet.BagMaxHp.Value) : 30;
                if (Probe.Mode == "wrong-revive" && key == Probe.Target) hp++;
                if (Probe.Mode == "helper-revive-bad" && key != Probe.Target) hp = 0;
                Probe.Hp(pet, (ushort)hp); return true;
            }, ct);
        }
        internal Task F3dHTvsucng() => Probe.Call("restore-roster", () =>
        {
            Probe.RosterRestores++; Probe.Arrange(original);
            if (Probe.Mode == "wrong-final-roster") Probe.Arrange(Probe.Team.Reverse().ToArray());
            if (Probe.Mode == "teammate-hp-changed") Probe.Hp(Probe.Pets[original.Single(k => k != Probe.Target)], 122);
            if (Probe.Mode == "teammate-max-changed") Probe.MaxHp(Probe.Pets[original.Single(k => k != Probe.Target)], 301);
            if (Probe.Mode == "ready-pp-changed") Probe.Pets[Probe.Target].Skills = [new(3383, 1)];
            if (Probe.Mode is "ready-hp-changed" or "cast-hp-changed") Probe.Hp(Probe.Pets[Probe.Target], 1);
            if (Probe.Mode == "final-pp-changed") Probe.Pets[Probe.Target].Skills = [new(3383, 2)];
#if ONEHP
            if (Probe.Mode == "wrong-final-hp") Probe.Hp(Probe.Pets[Probe.Target], 2);
#endif
            return true;
        });
    }
}
internal static class Program
{
    private static readonly List<object> Results = new();
    private static string[] Run(Scenario test)
    {
        Probe.Reset(test);
        var context = new UiContext(); SynchronizationContext.SetSynchronizationContext(context);
        int suspensions = 0; string? error = null, message = null; bool? ok = null;
        var task = Probe.Form.Invoke(); var deadline = Stopwatch.StartNew();
        while (!task.IsCompleted)
        {
            if (deadline.Elapsed.TotalSeconds > 5) throw new TimeoutException(JsonSerializer.Serialize(test));
            if (Probe.Pending.TryDequeue(out var complete)) { suspensions++; complete(); }
            else if (!context.Pump()) Thread.Yield();
        }
        try { (message, bool success) = task.GetAwaiter().GetResult(); ok = success; }
        catch (Exception ex) { error = ex.GetType().FullName + ":" + ex.Message; }
        if (test.At != "" && Probe.Injections == 0) throw new Exception("Unreached injection: " + JsonSerializer.Serialize(test));
        if (test.SecondAt != "" && Probe.Injections != 2) throw new Exception("Second failure not reached: " + JsonSerializer.Serialize(test));
        if (!Probe.Pending.IsEmpty) throw new Exception("Pending operation leaked");
        if (test.At == "")
        {
            bool successExpected =
#if ONEHP
                Probe.OneHpSuccessExpected;
#else
                test.Flow == "aodenuo"
                ? test.Mode is "normal" or "zero" or "ready" or "one-pp" or "single" or "small-max" or "helper-zero" or "helper-revive-bad" or "unknown-archive-hp" or "fallback-helper" or "helper-twelfth" or "helper-order" or "three-battles" or "sixth-zero" or "stalled-reset"
                : test.Flow == "custom"
                ? test.Mode is "normal" or "talent" or "multi" or "lead-target" or "direct-potion" or "ready" or "zero" or "target-zero"
                : test.Mode is "normal" or "multi" or "ready" or "all-ready" or "zero" or "emperor" or "siphon" or "helper-zero" or "bag-helper" or "fallback-helper";
#endif
#if CURRENT_AODENUO
            if (test.Mode == "helper-revive-bad") successExpected = false;
            if (test.Mode is "ready-zero" or "mixed") successExpected = true;
#endif
            if (successExpected != (ok == true)) throw new Exception("Wrong baseline outcome: " + JsonSerializer.Serialize(test) + ":" + error + ":" + message);
            if (successExpected && test.Delay != "none" && suspensions == 0) throw new Exception("Success case did not suspend");
#if AODENUO
            void Count(string step, int expected)
            {
                if (Probe.Counts.GetValueOrDefault(step) != expected)
                    throw new Exception($"Wrong branch coverage: {test.Mode}, {step}, expected {expected}");
            }
            if (test.Mode is "helper-limit" or "helper-twelfth") Count("register-helper", 12);
            if (test.Mode == "fallback-helper") Count("register-helper", 2);
            if (test.Mode is "six-limit" or "sixth-zero" or "stalled-reset") Count("async:lower-hp", 6);
            if (test.Mode == "no-damage") Count("async:lower-hp", 2);
            if (test.Mode == "three-battles") Count("async:lower-hp", 3);
#if CURRENT_AODENUO
            if (test.Mode is "ready" or "ready-zero" or "ready-dead-helper")
            {
                Count("async:start", test.Mode == "ready" ? 1 : 0);
                Count("async:stock", 0); Count("async:revive-helper", 0); Count("async:cast", 0);
                if (successExpected && (Probe.Pets[Probe.Target].BagHp != 0 || AodenuoSuppression.Pp(Probe.Pets[Probe.Target]) != 0))
                    throw new Exception("Expected zero PP and HP");
            }
            if (successExpected && !Probe.Team.SequenceEqual(Probe.OriginalTeam)) throw new Exception("Roster changed");
            if (test.Mode is "normal" or "one-pp" or "mixed")
            {
                Count("async:cast", 1); Count("async:revive-helper", 1);
                if (AodenuoSuppression.Pp(Probe.Pets[Probe.Target]) != (test.Mode == "one-pp" ? 0 : 4))
                    throw new Exception("Unexpected PP after cast");
            }
#else
            if (test.Mode == "ready")
            {
                Count("async:start", 0); Count("async:stock", 0); Count("async:revive-helper", 0);
                if (!Probe.Trace.Contains("token:verify")) throw new Exception("Skipped flow missed final verification");
            }
#endif
            if (test.Mode == "interrupted") Count("async:refresh-roster", 0);
            if (test.Mode == "only-original") Count("register-helper", 0);
            if (test.Mode == "helper-order" && !Probe.Trace.Where(s => s.StartsWith("borrow:"))
                .SequenceEqual(new[] { "borrow:1908:105", "borrow:1909:106", "borrow:1910:107", "borrow:1906:103" }))
                throw new Exception("Candidate priority was not exercised");
            if (successExpected && !Probe.Trace.Contains("final-exit:True")) throw new Exception("Missing final battle cleanup flag");
#endif
#if ONEHP
            Probe.AssertOneHpCoverage();
#endif
        }
        Results.Add(new { test, message, ok, error, canceled = task.IsCanceled, suspensions, Probe.Injections,
            state = Probe.State(), trace = Probe.Trace.ToArray() });
        string[] steps = Probe.Steps.ToArray(); Probe.Cancellation.Dispose(); SynchronizationContext.SetSynchronizationContext(null);
        return steps;
    }
    [STAThread]
    private static void Main(string[] args)
    {
        var modes = new Dictionary<string, string[]>
        {
#if AODENUO
            ["aodenuo"] = ["normal", "zero", "ready", "one-pp", "single", "small-max", "helper-zero", "helper-revive-bad", "unknown-archive-hp", "fallback-helper", "helper-twelfth", "helper-order", "three-battles", "sixth-zero", "stalled-reset",
#if CURRENT_AODENUO
                "ready-zero", "ready-hp-changed", "ready-dead-helper", "mixed", "cast-hp-changed",
#endif
                "missing-skill", "conflicting-skill", "missing-hp", "missing-max", "invalid-hp", "invalid-slot", "duplicate-team", "no-roster", "missing-target",
                "helper-invalid-hp", "helper-invalid-max", "helper-over-max", "helper-zero-no-stock", "helper-low-level", "helper-high-level", "no-stock", "no-helper", "only-original", "invalid-archive", "helper-limit",
                "no-damage", "six-limit", "missing-settlement-hp", "wrong-revive", "no-pp-use", "two-pp-use", "wrong-final-roster", "teammate-hp-changed", "teammate-max-changed", "ready-pp-changed", "final-pp-changed", "interrupted", "canceled"]
#elif ONEHP
            ["onehp"] = Probe.OneHpModes
#else
            ["custom"] = ["normal", "talent", "scope-warning", "multi", "lead-target", "direct-potion", "ready", "zero", "target-zero", "empty", "duplicate", "no-roster", "missing-hp", "missing-max", "bad-max", "too-small", "invalid-target", "canceled", "wrong-guardian", "zero-battle-max", "no-damage", "wrong-potion", "stale-session", "disconnected"],
            ["snow"] = ["normal", "multi", "ready", "all-ready", "zero", "emperor", "siphon", "helper-zero", "bag-helper", "fallback-helper", "empty", "duplicate", "no-roster", "missing-hp", "missing-max", "small-max", "missing-blessing", "target-no-pp", "helper-no-pp", "no-helper", "missing-helper-skill", "helper-invalid-hp", "interrupted", "canceled", "wrong-potion", "zero-fails", "wrong-battle-hp", "wrong-drain", "bad-final-hp", "wrong-final-roster"]
#endif
        };
        foreach (var flow in modes)
            foreach (string mode in flow.Value)
            {
                string[] steps = Run(new(flow.Key, mode));
                Run(new(flow.Key, mode, "none"));
                foreach (string step in steps.Where(s => s.StartsWith("async:"))) Run(new(flow.Key, mode, step));
                if (mode is not ("normal" or "talent" or "multi" or "emperor" or "helper-zero" or "interrupted") &&
                    !(flow.Key == "aodenuo" && mode is "ready" or "three-battles" or "fallback-helper") &&
                    !(flow.Key == "onehp" && mode is "ready" or "chord" or "prepare-pp")) continue;
                foreach (string step in steps)
                {
                    foreach (string delay in new[] { "all", "none" })
                    {
                        Run(new(flow.Key, mode, delay, step, "throw"));
                        if (step.StartsWith("async:"))
                            foreach (string fault in new[] { "fault", "io", "cancel-task" }) Run(new(flow.Key, mode, delay, step, fault));
                    }
                    if (step.StartsWith("async:"))
                        foreach (string change in new[] { "cancel-main", "hp-null", "max-null", "hp-zero", "hp-over-max", "slot-change", "remove-target" })
                            Run(new(flow.Key, mode, "all", step, change));
                }
            }
        foreach (string delay in new[] { "all", "none" })
        {
#if AODENUO
            Run(new("aodenuo", "normal", delay, "async:start#1", "io", "async:custom-exit#1"));
            Run(new("aodenuo", "normal", delay, "async:custom-exit#1", "fault", "async:custom-exit#2"));
            Run(new("aodenuo", "normal", delay, "async:cast#1", "cancel-task", "async:restore-roster#1"));
            Run(new("aodenuo", "interrupted", delay, "async:custom-exit#1", "fault", "async:restore-roster#1"));
            Run(new("aodenuo", "normal", delay, "async:restore-roster#1", "io", "async:refresh-roster#9"));
#elif ONEHP
            Run(new("onehp", "normal", delay, "async:start#1", "io", "async:snow-exit#1"));
            Run(new("onehp", "normal", delay, "async:cast#1", "fault", "async:restore-roster#1"));
            Run(new("onehp", "ready", delay, "async:snow-exit#1", "fault"));
            Run(new("onehp", "interrupted", delay, "async:restore-roster#1", "fault"));
#else
            Run(new("custom", "normal", delay, "async:start#1", "fault", "async:custom-exit#1"));
            Run(new("custom", "talent", delay, "async:start#1", "io", "async:scope-restore#1"));
            Run(new("custom", "talent", delay, "async:scope-prepare#1", "fault", "async:custom-restore-order#1"));
            Run(new("custom", "scope-warning", delay, "async:start#1", "io", "async:custom-restore-order#1"));
            Run(new("custom", "talent", delay, "async:scope-restore#1", "fault", "scope-dispose#1"));
            Run(new("snow", "normal", delay, "async:cast#1", "io", "async:snow-exit#1"));
            Run(new("snow", "normal", delay, "async:snow-exit#3", "fault", "async:restore-roster#1"));
            Run(new("snow", "interrupted", delay, "async:snow-exit#1", "fault", "async:restore-roster#1"));
#endif
        }
        File.WriteAllText(args[0], JsonSerializer.Serialize(Results, new JsonSerializerOptions { WriteIndented = true }));
        Console.WriteLine($"{Results.Count} pressure workflow observations");
    }
}
