using System.Globalization;
using System.Reflection;
using System.Text;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: RecruitBoardChecks <Mimi.dll>");
    return 2;
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = new UTF8Encoding(false);
var assembly = Assembly.LoadFrom(Path.GetFullPath(args[0]));
var boardType = assembly.GetType("MxClient.Core.Combat.RecruitBoard", true)!;
var messageType = assembly.GetType("MxClient.Core.Combat.RecruitMsg", true)!;
var ban = Enum.Parse(messageType, "Ban");
var pick = Enum.Parse(messageType, "Pick");
var apply = boardType.GetMethod("Apply")!;
var check = boardType.GetMethod("Check")!;
var used = boardType.GetMethod("Used")!;
var teamMagic = boardType.GetMethod("TeamMagic")!;
var stepText = boardType.GetMethod("StepText")!;
var inPool = boardType.GetMethod("InPool")!.CreateDelegate<Func<int, bool>>();
var magic = boardType.GetMethod("Magic")!.CreateDelegate<Func<int, int>>();
const string order = "ABBAABBAABBA" + "BAABBAABBAAB";
const string duplicate = "已经被禁 / 选过了";
int assertions = 0;

void Expect(string label, object? expected, object? actual)
{
    if (!Equals(expected, actual))
        throw new InvalidOperationException($"{label}: expected [{expected}], got [{actual}]");
    assertions++;
}

int Step(object board) => (int)boardType.GetProperty("Step")!.GetValue(board)!;
bool Flag(object board, string name) => (bool)boardType.GetProperty(name)!.GetValue(board)!;
string Roster(object board, string name) => string.Join(",", (IEnumerable<int>)boardType.GetField(name)!.GetValue(board)!);
int Cost(object board, bool sideA) => (int)teamMagic.Invoke(board, [sideA])!;
string Run(object board)
{
    var (index, count) = ((int, int))boardType.GetProperty("TurnRun")!.GetValue(board)!;
    return $"{index}/{count}";
}

string Snapshot(object board) =>
    $"step={Step(board)} ban={Flag(board, "IsBanPhase")} red={Flag(board, "TurnIsA")} run={Run(board)} done={Flag(board, "Done")} " +
    $"bans={Roster(board, "BanA")}|{Roster(board, "BanB")} picks={Roster(board, "PickA")}|{Roster(board, "PickB")} " +
    $"magic={Flag(board, "MagicMode")}:{Cost(board, true)}/{Cost(board, false)}";

void Move(object board, int id)
{
    int step = Step(board);
    bool sideA = order[step] == 'A';
    string before = Snapshot(board);
    Expect($"unused {id}", false, used.Invoke(board, [id]));
    Expect($"check {id}", null, check.Invoke(board, [sideA, id]));
    Expect("check is read-only", before, Snapshot(board));
    Expect($"apply {id}", null, apply.Invoke(board, [sideA, step < 12 ? ban : pick, id]));
    Expect("advance once", step + 1, Step(board));
    Expect($"used {id}", true, used.Invoke(board, [id]));
}

void Reject(object board, bool sideA, object kind, int id, string reason, bool checkCandidate = true)
{
    string before = Snapshot(board);
    object? wasUsed = used.Invoke(board, [id]);
    if (checkCandidate)
    {
        Expect($"check rejection {id}", reason, check.Invoke(board, [sideA, id]));
        Expect("rejected check is read-only", before, Snapshot(board));
    }
    var error = apply.Invoke(board, [sideA, kind, id]);
    Expect($"apply rejection {id}", reason, error);
    Expect("rejection preserves board", before, Snapshot(board));
    Expect("rejection preserves usage", wasUsed, used.Invoke(board, [id]));
    Console.WriteLine($"reject step={Step(board)} red={sideA} {kind} {id}: {error}");
}

object StartPicks(bool magicMode)
{
    var board = Activator.CreateInstance(boardType)!;
    boardType.GetProperty("MagicMode")!.SetValue(board, magicMode);
    for (int offset = 0; offset < 12; offset++) Move(board, 2000 + offset);
    Expect("bans cost nothing", 0, Cost(board, true) + Cost(board, false));
    return board;
}

try
{
    var board = Activator.CreateInstance(boardType)!;
    Expect("default standard", false, Flag(board, "MagicMode"));
    foreach (var (id, allowed) in new[] { (1999, false), (2000, true), (4000, true), (4001, false) })
        Expect($"pool {id}", allowed, inPool(id));
    Reject(board, true, ban, 1999, "编号 1999 不在候选范围（2000~4000）");
    Reject(board, true, ban, 4001, "编号 4001 不在候选范围（2000~4000）");
    Reject(board, false, pick, 1999, "还没轮到这一方", false);
    Reject(board, true, pick, 1999, "现在是禁用阶段", false);

    string[] runs = ["1/1", "1/2", "2/2", "1/2", "2/2", "1/2", "2/2", "1/2", "2/2", "1/2", "2/2", "1/1"];
    for (int step = 0; step <= 24; step++)
    {
        bool done = step == 24;
        bool sideA = !done && order[step] == 'A';
        string run = done ? "0/0" : runs[step % 12];
        Expect("step", step, Step(board));
        Expect("phase", step < 12, Flag(board, "IsBanPhase"));
        Expect("turn", sideA, Flag(board, "TurnIsA"));
        Expect("run", run, Run(board));
        Expect("done", done, Flag(board, "Done"));
        var prompts = new List<string>();
        foreach (bool solo in new[] { true, false })
        foreach (bool meIsA in new[] { true, false })
        {
            string role = solo ? "" : meIsA == sideA ? "（你）" : "（对方）";
            string expected = done ? "BP 完成" :
                $"Step {step % 12 + 1}/12 · {(sideA ? "红方" : "蓝方")}{role} · {(step < 12 ? "禁用" : "选择")}第 {run} 只";
            string prompt = (string)stepText.Invoke(board, [meIsA, solo])!;
            Expect($"prompt {step} solo={solo} red={meIsA}", expected, prompt);
            prompts.Add(prompt);
        }
        Console.WriteLine($"{step:D2} {string.Join(" | ", prompts)}");
        if (done) break;
        if (step == 1) Reject(board, false, ban, 2000, duplicate);
        if (step == 12)
        {
            Reject(board, false, ban, 2000, "现在是选择阶段", false);
            Reject(board, false, pick, 2000, duplicate);
            Reject(board, false, pick, 4000, duplicate);
        }
        if (step == 13) Reject(board, true, pick, 2012, duplicate);
        if (step == 14) Reject(board, true, pick, 2013, duplicate);
        Move(board, step == 1 ? 4000 : 2000 + step);
    }
    Expect("red bans", "2000,2003,2004,2007,2008,2011", Roster(board, "BanA"));
    Expect("blue bans", "4000,2002,2005,2006,2009,2010", Roster(board, "BanB"));
    Expect("red picks", "2013,2014,2017,2018,2021,2022", Roster(board, "PickA"));
    Expect("blue picks", "2012,2015,2016,2019,2020,2023", Roster(board, "PickB"));
    Reject(board, true, ban, 1999, "BP 已经结束");
    Reject(board, false, pick, 2024, "BP 已经结束");
    Console.WriteLine("complete " + Snapshot(board));

    int[][] groups = [[2060, 2297, 2717, 2344, 2991], [2376, 2377, 2378, 2379, 2606],
        [2315, 2431, 2190, 2371, 2928, 3338], [3422, 3423]];
    foreach (var group in groups)
    {
        var exclusive = StartPicks(false);
        Move(exclusive, group[0]);
        Move(exclusive, 2100);
        Move(exclusive, 2101);
        foreach (int conflict in group.Skip(1))
            Reject(exclusive, false, pick, conflict, $"不可同时参赛：本队已有同组宠物 #{group[0]}");
        Move(exclusive, 2102);
        Move(exclusive, 2103);
        Move(exclusive, group[1]);
        Console.WriteLine("opposite-teams " + Snapshot(exclusive));
    }

    foreach (var (id, cost) in new[] { (2100, 1), (3144, 2), (3124, 3), (2962, 4), (3092, 5) })
        Expect($"magic {id}", cost, magic(id));
    foreach (bool limited in new[] { false, true })
    {
        var budget = StartPicks(limited);
        foreach (int id in new[] { 3092, 2100, 2101, 3172 }) Move(budget, id);
        Expect("blue subtotal", 10, Cost(budget, false));
        Expect("red subtotal", 2, Cost(budget, true));
        if (limited)
            Reject(budget, false, pick, 2962, "超出魔力上限：本队 10 + 这只 4，还要留 3 只的位置（上限 16）");
        Move(budget, limited ? 3124 : 2962);
        Move(budget, 2102);
        Move(budget, 2103);
        if (limited)
            Reject(budget, false, pick, 3144, "超出魔力上限：本队 13 + 这只 2，还要留 2 只的位置（上限 16）");
        foreach (int id in new[] { 2104, 2105, 2106, 2107 }) Move(budget, id);
        if (limited)
            Reject(budget, false, pick, 3144, "超出魔力上限：本队 15 + 这只 2，还要留 0 只的位置（上限 16）");
        Move(budget, 2108);
        Expect("blue final", limited ? 16 : 17, Cost(budget, false));
        Expect("red final", 6, Cost(budget, true));
        Console.WriteLine("budget " + Snapshot(budget));
    }
    Console.WriteLine($"{assertions} assertions passed.");
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine($"FAIL {error.GetBaseException().Message}");
    return 1;
}
