using System.Collections;
using System.Globalization;
using System.Reflection;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
if (args.Length != 1 || string.IsNullOrWhiteSpace(args[0]))
{
    Console.Error.WriteLine("Usage: ImplicitLifecycleChecks <path-to-Mimi.dll>");
    return 2;
}
var path = Path.GetFullPath(args[0]);
var assembly = Assembly.LoadFrom(path);
Type CombatType(string name) => assembly.GetType("MxClient.Core.Combat." + name, throwOnError: true)!;
var trackerType = CombatType("Recovered.ImplicitContinuationTracker");
var noticeType = CombatType("ContinuationEffectNotice");

// Put candidate names first. Match the parameter count and reject ambiguous members.
MethodInfo Bind(Type type, int arity, params string[] aliases)
{
    foreach (var name in aliases)
    {
        var method = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance)
            .SingleOrDefault(method => !method.IsPrivate && method.Name == name && method.GetParameters().Length == arity);
        if (method != null) return method;
    }
    throw new MissingMethodException(type.FullName, string.Join(" / ", aliases));
}

var observe = Bind(trackerType, 9, "ObserveRound", "ubvHJZfpFTM");
var replace = Bind(trackerType, 2, "ObserveReplacement", "u93HJEkiZJD");
var notices = Bind(trackerType, 1, "GetRoundNotices", "JINHJq2HQ9G");
var merge = Bind(trackerType, 2, "MergeNotices", "v6HHJBPk5EY");
var drain = Bind(trackerType, 0, "DrainDeferredNotices", "oDxHJvhq3nk");
var reset = Bind(trackerType, 0, "Reset", "LjrHJ0ThVh1");
var display = Bind(trackerType, 2, "ApplyReadout", "Q91HJ2qbRoq");
var attribution = Bind(trackerType, 1, "GetActionAttribution", "pGFHJjaxNrS");
var markDeferred = Bind(noticeType, 1, "SetDeferred", "s6Gg2MYUQ9c");

object New(string type, params (string Name, object Value)[] fields)
{
    var value = Activator.CreateInstance(CombatType(type))!;
    foreach (var (name, propertyValue) in fields) Set(value, name, propertyValue);
    return value;
}

static void Set(object target, string name, object value) => target.GetType().GetProperty(name)!.SetValue(target, value);
static object Get(object target, string name) => target.GetType().GetProperty(name)!.GetValue(target)!;
static void Expect(string name, object actual, object expected)
{
    if (!Equals(actual, expected)) throw new InvalidOperationException($"{name}: expected [{expected}], got [{actual}]");
    Console.WriteLine($"{name}={actual}");
}

const uint mine = 101, rival = 202;
const ushort skill = 2436;
var model = New("CombatModel");
var state = Get(model, "State");
Set(state, "MyUin", mine);
Set(state, "RivalUin", rival);
Set(state, "MyActiveIndex", 1);
Set(state, "RivalActiveIndex", 1);
object Pet(int slot) => New("SpiritState", ("Index", slot), ("Id", 2379u), ("Hp", (ushort)450), ("MaxHp", (ushort)500));
var first = Pet(1);
var second = Pet(2);
((IList)Get(state, "MySpirits")).Add(first);
((IList)Get(state, "MySpirits")).Add(second);
((IList)Get(state, "RivalSpirits")).Add(Pet(1));
var tracker = Activator.CreateInstance(trackerType)!;

object Frame(uint round) => New("FightResult", ("Round", round), ("Spirit0Uid", mine), ("Spirit1Uid", rival));
void Observe(object frame)
{
    Set(state, "Round", Get(frame, "Round"));
    observe.Invoke(tracker, [frame, model, null, null, null, null, null, null, null]);
}

object AppendAction(object frame, uint owner, byte slot, uint actionSkill, byte kind)
{
    var value = New("AttackResInfo", ("OffenseId", owner), ("OffenseIndex", slot),
        ("DefenseId", owner == mine ? rival : mine),
        ("DefenseIndex", (byte)(int)Get(state, owner == mine ? "RivalActiveIndex" : "MyActiveIndex")),
        ("SkillId", actionSkill), ("SkillType", kind), ("MyUsePp", (byte)(kind == 1 ? 1 : 0)));
    var block = Activator.CreateInstance(CombatType("FightBlock"), (byte)0, Enum.Parse(CombatType("FightBlockKind"), "Attack"), value);
    ((IList)Get(frame, "Blocks")).Add(block);
    return value;
}

string NoticeTrace(object result) => string.Join(",", ((IEnumerable)result).Cast<object>().Select(notice =>
    string.Join("/", new[] { "Round", "AfterOrder", "OwnerUin", "SourceIndex", "SkillId", "Phase", "IsGuard" }
        .Select(property => Get(notice, property)))));
string RoundNotices(uint round) => NoticeTrace(notices.Invoke(tracker, [round])!);
void SeedGuard(object pet, uint started)
{
    var guard = Get(pet, "Guard");
    Set(guard, "SkillId", (uint)skill);
    Set(guard, "Turns", 1);
    Set(guard, "StartedAtRound", started);
    ((IDictionary)Get(pet, "GuardEffects"))[(uint)skill] = guard;
}

Observe(Frame(1));
Expect("opening.empty", RoundNotices(1), "");
SeedGuard(first, 1);
var secondRound = Frame(2);
AppendAction(secondRound, mine, 1, 19, 1);
Observe(secondRound);
Expect("round2.guard-phase", RoundNotices(2), "2/1/101/1/2436/1/True");
var rivalAction = AppendAction(secondRound, rival, 1, 19, 1);
Observe(secondRound);
Expect("round2.append", RoundNotices(2), "2/1/101/1/2436/1/True");
Observe(secondRound);
Expect("round2.repeat", RoundNotices(2), "2/1/101/1/2436/1/True");
Expect("round2.ordinary-action-attribution", attribution.Invoke(tracker, [rivalAction])?.ToString() ?? "", "");

Set(state, "MyActiveIndex", 2);
replace.Invoke(tracker, [New("ReplaceSpirit", ("Id", mine), ("OldIndex", (byte)1), ("NewIndex", (byte)2)), state]);
SeedGuard(second, 2);
var thirdRound = Frame(3);
AppendAction(thirdRound, mine, 2, 19, 1);
Observe(thirdRound);
Expect("round3.new-active-phase", RoundNotices(3), "3/1/101/2/2436/1/True");
Expect("round3.previous-notices-cleared", RoundNotices(2), "");

var phaseEvent = Activator.CreateInstance(CombatType("SkillCastEvent"), 3u, 1, mine, (byte)0, (byte)2,
    (uint)skill, (byte)5, rival, (byte)1, false, false, false, (byte)0, (byte)0, (byte)0)!;
Set(phaseEvent, "ImplicitContinuation", true);
Set(phaseEvent, "ImplicitPhase", 3);
var displayEvent = display.Invoke(tracker, [phaseEvent, state])!;
Expect("display.phase", Get(displayEvent, "ImplicitPhase"), 2);
Expect("display.original-phase", Get(phaseEvent, "ImplicitPhase"), 3);

Array Deferred()
{
    var notice = Activator.CreateInstance(noticeType, 3u, 7, rival, (byte)1, (uint)skill, 1,
        false, true, false, false, Enum.Parse(CombatType("BroadcastContinuationKind"), "ImplicitSettlement"))!;
    markDeferred.Invoke(notice, [true]);
    var array = Array.CreateInstance(noticeType, 1);
    array.SetValue(notice, 0);
    return array;
}

var deferred = Deferred();
Expect("notice.queued", NoticeTrace(merge.Invoke(tracker, [thirdRound, deferred])!), "");
Expect("notice.input-order-unchanged", Get(deferred.GetValue(0)!, "AfterOrder"), 7);
Expect("notice.drained", NoticeTrace(drain.Invoke(tracker, null)!), "3/0/202/1/2436/1/True");
Expect("notice.drained-again", NoticeTrace(drain.Invoke(tracker, null)!), "");
merge.Invoke(tracker, [thirdRound, Deferred()]);
reset.Invoke(tracker, null);
Expect("reset.pending", NoticeTrace(drain.Invoke(tracker, null)!), "");
Expect("reset.round-notices", RoundNotices(3), "");
((IDictionary)Get(second, "GuardEffects")).Clear();
Observe(Frame(1));
Expect("reset.round-reuse", RoundNotices(1), "");

CheckNonGuard("consecutive", 2, switchTarget: false, expectedPhase: 1);
CheckNonGuard("skipped-round", 3, switchTarget: false, expectedPhase: null);
CheckNonGuard("expired-gap", 5, switchTarget: false, expectedPhase: null);
CheckNonGuard("changed-target", 2, switchTarget: true, expectedPhase: null);
return 0;

void CheckNonGuard(string name, uint followupRound, bool switchTarget, int? expectedPhase)
{
    const uint delayedSkill = 1771;
    tracker = Activator.CreateInstance(trackerType)!;
    Set(state, "MyActiveIndex", 1);
    Set(state, "RivalActiveIndex", 1);
    ((IDictionary)Get(first, "GuardEffects")).Clear();
    ((IList)Get(state, "RivalSpirits")).Add(Pet(2));

    var opening = Frame(1);
    var cast = AppendAction(opening, mine, 1, delayedSkill, 1);
    var effects = (IList)Get(cast, "AttackAffects");
    effects.Add(New("AttackAffect", ("Id", mine), ("Index", (byte)1),
        ("ProVars", Activator.CreateInstance(CombatType("SpiritProps"),
            (short)0, (short)0, (short)-1, (short)0, (short)0, (short)0, (short)0, (short)0)!)));
    effects.Add(New("AttackAffect", ("Id", rival), ("Index", (byte)1),
        ("HpVar", Activator.CreateInstance(CombatType("HpVar"), (byte)1, (short)-20, (ushort)430)!)));
    Observe(opening);

    if (switchTarget)
    {
        Set(state, "RivalActiveIndex", 2);
        replace.Invoke(tracker, [New("ReplaceSpirit", ("Id", rival), ("OldIndex", (byte)1), ("NewIndex", (byte)2)), state]);
    }
    var followup = Frame(followupRound);
    AppendAction(followup, mine, 1, delayedSkill, 5);
    Observe(followup);
    var castEvent = Activator.CreateInstance(CombatType("SkillCastEvent"), followupRound, 1, mine, (byte)0, (byte)1,
        delayedSkill, (byte)5, rival, (byte)(switchTarget ? 2 : 1), false, false, false, (byte)0, (byte)0, (byte)0)!;
    var readout = display.Invoke(tracker, [castEvent, state])!;
    var phase = (int?)Get(readout, "ImplicitPhase");
    bool continuation = (bool)Get(readout, "ImplicitContinuation");
    Expect("non-guard." + name, phase is > 0 && continuation ? phase.Value.ToString() : "none", expectedPhase?.ToString() ?? "none");
    ((IList)Get(state, "RivalSpirits")).RemoveAt(1);
}
