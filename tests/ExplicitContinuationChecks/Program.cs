using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Json;

if (args.Length != 1 || !Path.GetFileName(args[0]).Equals("Mimi.dll", StringComparison.OrdinalIgnoreCase))
{
    Console.Error.WriteLine("Usage: ExplicitContinuationChecks <path to Mimi.dll>");
    return 2;
}

try
{
    CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
    Console.OutputEncoding = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
    var observations = Run(Path.GetFullPath(args[0]));
    const int expectedCount = 41;
    if (observations.Count != expectedCount)
        throw new InvalidOperationException($"Expected {expectedCount} observations, got {observations.Count}.");

    int failures = 0;
    foreach (var observation in observations)
    {
        Console.Out.Write(JsonSerializer.Serialize(new { name = observation.Name, value = observation.Value }));
        Console.Out.Write('\n');
        if (observation.Value != observation.Expected)
        {
            Console.Error.WriteLine($"{observation.Name}: expected={observation.Expected}, actual={observation.Value}");
            failures++;
        }
    }

    return failures == 0 ? 0 : 1;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

static List<Observation> Run(string path)
{
    var fixture = new ExplicitFixture(path);
    foreach ((uint skill, int window) in new[] { (1097u, 5), (1693u, 3), (1750u, 6), (2817u, 3) })
    {
        fixture.Begin();
        for (int phase = 1; phase <= window; phase++)
        {
            uint round = (uint)phase;
            byte kind = phase == 1 ? (byte)1 : (byte)5;
            int displayed = skill == 1750 && phase > 1 ? phase - 1 : phase;
            fixture.Round(round, (skill, kind, 1));
            fixture.Cast($"{skill} phase {phase}", round, 1, skill, kind, 1,
                displayed, phase > 1, active: skill == 1097);
        }
        fixture.Round((uint)window + 1, (skill, 5, 1));
        fixture.Cast($"{skill} expired", (uint)window + 1, 1, skill, 5, 1,
            0, continuation: true, expired: true, active: skill == 1097);
    }

    fixture.Begin();
    fixture.Round(1, (1097, 1, 1), (1097, 1, 1));
    fixture.Cast("first click", 1, 1, 1097, 1, 1, 1, active: true);
    fixture.Cast("same-round second click", 1, 2, 1097, 1, 1, 1, active: true);
    fixture.Round(2, (1097, 1, 1), (1097, 5, 1));
    fixture.Cast("next-round click restarts", 2, 1, 1097, 1, 1, 1, active: true);
    fixture.Cast("same-round follow-up", 2, 2, 1097, 5, 1, 1, continuation: true, active: true);
    fixture.Round(2, (1097, 1, 1), (1097, 5, 1));
    fixture.Cast("replayed settlement", 2, 2, 1097, 5, 1, 1, continuation: true, active: true);
    fixture.Round(3, (1097, 5, 1));
    fixture.Cast("advance once after replay", 3, 1, 1097, 5, 1, 2, continuation: true, active: true);

    fixture.Begin();
    fixture.Round(2, (1097, 5, 1));
    fixture.Cast("missing opener", 2, 1, 1097, 5, 1, null);
    fixture.Round(3, (1097, 1, 1));
    fixture.Round(5, (1097, 5, 1));
    fixture.Cast("missing middle round", 5, 1, 1097, 5, 1, 3, continuation: true, active: true);
    fixture.Round(4, (1097, 1, 1));
    fixture.Cast("late packet preserves current readout", 5, 1, 1097, 5, 1, 3, continuation: true, active: true);
    fixture.Cast("late packet has no readout", 4, 1, 1097, 1, 1, null);

    fixture.Begin();
    fixture.Round(1, (1750, 1, 1));
    fixture.Switch(1, 2);
    fixture.Round(2, (1750, 5, 1), (1750, 5, 2));
    fixture.Cast("switched-out cast suppressed", 2, 1, 1750, 5, 1, null, suppressed: true);
    fixture.Cast("replacement has no inherited phase", 2, 2, 1750, 5, 2, null);
    fixture.Notices("switch grants permanent effect", 2, "2/0/10001/1/1750/0/True");
    fixture.Switch(2, 1);
    fixture.Round(3, (1750, 5, 1));
    fixture.Cast("switching back does not resume cycle", 3, 1, 1750, 5, 1, null);
    fixture.Notices("permanent notice emitted once", 3, "");

    fixture.Begin();
    fixture.Round(1, (1750, 1, 1));
    fixture.Round(2);
    fixture.Notices("holy effect without a follow-up cast", 2, "2/0/10001/1/1750/1/False");
    fixture.Begin();
    fixture.Notices("restart clears previous notices", 2, "");
    fixture.Round(2, (1750, 5, 1));
    fixture.Cast("restart clears cycle with same pet", 2, 1, 1750, 5, 1, null);
    fixture.Notices("restart clears holy effect", 2, "");
    fixture.Round(3, (1750, 1, 1));
    fixture.Cast("fresh opener after restart", 3, 1, 1750, 1, 1, 1);
    return fixture.Observations;
}

record Observation(string Name, string Value, string Expected);

sealed class ExplicitFixture
{
    private const uint Mine = 10001;
    private const uint Rival = 10002;
    private readonly Assembly assembly;
    private readonly dynamic model;
    private readonly dynamic mechanics;

    public List<Observation> Observations { get; } = [];

    public ExplicitFixture(string path)
    {
        var context = new AssemblyLoadContext(path);
        context.Resolving += (loader, name) =>
        {
            string dependency = Path.Combine(Path.GetDirectoryName(path)!, name.Name + ".dll");
            return File.Exists(dependency) ? loader.LoadFromAssemblyPath(dependency) : null;
        };
        assembly = context.LoadFromAssemblyPath(path);
        model = New("CombatModel");
        mechanics = New("ExplicitContinuationMechanics", (object)model);
    }

    public void Begin()
    {
        dynamic start = New("StartResponse");
        start.CombatType = (byte)3;
        start.CanCombat = (byte)1;
        start.MyInfo.Id = Mine;
        start.RivalInfo.Id = Rival;
        start.MyInfo.CIndex = (byte)1;
        start.RivalInfo.CIndex = (byte)1;
        foreach (dynamic side in new object[] { start.MyInfo, start.RivalInfo })
        for (int i = 1; i <= 2; i++)
        {
            dynamic pet = New("SpiritInfo");
            pet.Index = i;
            pet.Id = (uint)i;
            pet.CurHp = (ushort)500;
            pet.MaxHp = (ushort)500;
            side.Spirits.Add(pet);
        }
        model.ApplyStart(start);
        mechanics.Reset();
        mechanics.Begin();
    }

    public void Switch(byte from, byte to)
    {
        dynamic change = New("ReplaceSpirit");
        change.Id = Mine;
        change.OldIndex = from;
        change.NewIndex = to;
        mechanics.OnReplace(change);
        model.State.MyActiveIndex = (int)to;
    }

    public void Round(uint round, params (uint Skill, byte Kind, byte Slot)[] attacks)
    {
        dynamic result = New("FightResult");
        result.Round = round;
        var attackKind = Enum.Parse(TypeOf("FightBlockKind"), "Attack");
        foreach (var (skill, kind, slot) in attacks)
        {
            dynamic attack = New("AttackResInfo");
            attack.OffenseId = Mine;
            attack.OffenseIndex = slot;
            attack.DefenseId = Rival;
            attack.DefenseIndex = (byte)1;
            attack.SkillId = skill;
            attack.SkillType = kind;
            // Non-PP effect data makes the settlement visible for all four skills.
            dynamic affect = New("AttackAffect");
            affect.Id = Rival;
            affect.Index = (byte)1;
            attack.AttackAffects.Add(affect);
            ((IList)result.Blocks).Add(New("FightBlock", (byte)0, attackKind, (object)attack));
        }
        mechanics.ObserveRound(result);
        model.State.Round = Math.Max((uint)model.State.Round, round);
    }

    public void Cast(string name, uint round, int order, uint skill, byte kind, byte slot,
        int? phase, bool continuation = false, bool expired = false, bool active = false, bool suppressed = false)
    {
        dynamic cast = New("SkillCastEvent", round, order, Mine, (byte)0, slot, skill, kind,
            Rival, (byte)1, false, false, false, (byte)0, (byte)0, (byte)0);
        dynamic readout = mechanics.WithReadout(cast);
        Observations.Add(new(name,
            Format((int?)readout.ImplicitPhase, (bool)readout.ImplicitContinuation,
                (bool)readout.IsImplicitExpiry, (bool)readout.ShowActivePhase, (bool)readout.SuppressContinuationCast),
            Format(phase, continuation, expired, active, suppressed)));
    }

    public void Notices(string name, uint round, string expected)
    {
        var notices = new List<string>();
        foreach (dynamic notice in (IEnumerable)mechanics.EffectNotices(round))
            notices.Add($"{notice.Round}/{notice.AfterOrder}/{notice.OwnerUin}/{notice.SourceIndex}/{notice.SkillId}/{notice.Phase}/{notice.Permanent}");
        Observations.Add(new(name, string.Join(",", notices), expected));
    }

    private static string Format(int? phase, bool continuation, bool expired, bool active, bool suppressed) =>
        $"{phase?.ToString() ?? "-"}/{continuation}/{expired}/{active}/{suppressed}";

    private Type TypeOf(string name) => assembly.GetType($"MxClient.Core.Combat.{name}", throwOnError: true)!;

    private object New(string name, params object[] arguments) => Activator.CreateInstance(TypeOf(name), arguments)!;
}
