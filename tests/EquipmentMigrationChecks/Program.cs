using System.Buffers.Binary;
using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
if (args.Length != 1 || !File.Exists(args[0]))
{
    Console.Error.WriteLine("Usage: EquipmentMigrationChecks <path-to-Mimi.dll>");
    return 2;
}

string path = Path.GetFullPath(args[0]);
AssemblyLoadContext.Default.Resolving += (context, name) =>
{
    string sibling = Path.Combine(Path.GetDirectoryName(path)!, name.Name + ".dll");
    return File.Exists(sibling) ? context.LoadFromAssemblyPath(sibling) : null;
};
Assembly assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
Type Pet(string name) => assembly.GetType("MxClient.Core.Pet." + name, true)!;
Type runnerType = Pet("EquipRunner");
var bag = new (int, uint)[] { (10, 101), (10, 102), (10, 103) };
var token = CancellationToken.None;
(int Failures, int Total) counts = default;

async Task Check(string name, string method, object[] arguments, string expected,
    Action<MemoryLink>? setup = null, params string[] calls)
{
    counts.Total++;
    try
    {
        var proxy = DispatchProxy.Create(Pet("ITeamLink"), typeof(MemoryLink));
        var link = (MemoryLink)proxy;
        setup?.Invoke(link);
        object runner = Activator.CreateInstance(runnerType, proxy, null)!;
        runnerType.GetProperty("GapMs")!.SetValue(runner, 0);
        var task = (Task)runnerType.GetMethod(method)!.Invoke(runner, arguments)!;
        await task.WaitAsync(TimeSpan.FromSeconds(5));
        object? result = task.GetType().GetProperty("Result")!.GetValue(task);
        string observed = result switch
        {
            null => "null",
            string message => message,
            IDictionary owners => string.Join(";", owners.Keys.Cast<(int, uint)>()
                .OrderBy(key => key.Item1).ThenBy(key => key.Item2)
                .Select(key => $"{key.Item1}/{key.Item2}=" + string.Join(",",
                    ((IEnumerable)owners[key]!).Cast<object>()
                    .Select(item => $"{item.GetType().GetProperty("ServerId")!.GetValue(item)}/{item.GetType().GetProperty("Uid")!.GetValue(item)}")))),
            IList items => $"count={items.Count}",
            _ => throw new InvalidOperationException("Unexpected result type")
        };
        bool pass = (expected == "<message>" ? result is string { Length: > 0 } : observed == expected)
            && link.Calls.SequenceEqual(calls);
        if (!pass) counts.Failures++;
        Console.WriteLine(JsonSerializer.Serialize(new { name, pass, result = observed, calls = link.Calls }));
    }
    catch (Exception error)
    {
        counts.Failures++;
        Console.WriteLine(JsonSerializer.Serialize(new { name, pass = false, error = error.GetBaseException().GetType().Name,
            message = error.GetBaseException().Message }));
    }
}

object[] Wear(bool storage = false, bool back = false, bool all = false) =>
    [1, 10, 102u, Activator.CreateInstance(Pet("EquipWish"), 1, 0, 2, storage, back, all)!, bag, token];

const string list = "list";
const string removeCurrent = "off:1/1/10/102";
const string wearArmor = "wear:1048577/7/1/10/102";
string[] Transfer(string? donor, string weapon) => donor is null
    ? [list, removeCurrent, weapon, wearArmor, list]
    : [list, removeCurrent, donor, weapon, wearArmor, list];

Array Plan(params (int Species, uint Catch, int BagIndex, (uint Server, uint Uid)[] Items)[] pets)
{
    var equip = Pet("PlanEquip");
    var equipment = typeof(IReadOnlyList<>).MakeGenericType(equip);
    var entry = typeof(ValueTuple<,,,>).MakeGenericType(typeof(int), typeof(uint), typeof(int), equipment);
    var plan = Array.CreateInstance(entry, pets.Length);
    for (int index = 0; index < pets.Length; index++)
    {
        var pet = pets[index];
        var items = Array.CreateInstance(equip, pet.Items.Length);
        for (int slot = 0; slot < pet.Items.Length; slot++)
            items.SetValue(Activator.CreateInstance(equip, pet.Items[slot].Server, pet.Items[slot].Uid), slot);
        plan.SetValue(Activator.CreateInstance(entry, pet.Species, pet.Catch, pet.BagIndex, items), index);
    }
    return plan;
}

await Check("plan-swap", "ApplyPlanAsync", [Plan((10, 102, 1, [(5, 5)]), (10, 103, 2, [(1, 1)])), token],
    "装备已按方案穿好（换了 2 件，原本就穿着 0 件）", null,
    list, removeCurrent, "off:5/5/10/103", "wear:5/5/1/10/102", "wear:1/1/2/10/103", list);
await Check("plan-missing", "ApplyPlanAsync", [Plan((10, 102, 1, [(1, 1), (2, 99)]), (10, 104, -1, [(4, 4)])), token],
    "装备已按方案穿好（换了 0 件，原本就穿着 1 件）；有 1 件记录的装备已经不在了；有宠物没带上，它的 1 件装备没穿", null, list, list);
await Check("plan-conflict", "ApplyPlanAsync", [Plan((10, 102, 1, [(1, 1)]), (10, 103, 2, [(1, 1)])), token],
    "装备已按方案穿好（换了 1 件，原本就穿着 1 件）；还有 1 件没穿上（可以再点一次「确认带宠」或用装备管理）", null,
    list, "off:5/5/10/103", removeCurrent, "wear:1/1/2/10/103", list);
await Check("plan-no-recheck", "ApplyPlanAsync", [Plan((10, 102, 1, [(1, 1)])), token],
    "装备已按方案穿好（换了 0 件，原本就穿着 1 件）（复查列表没回包）", link => link.DropRecheck = true, list, list);

await Check("ownership", "WornByAsync", [token], "10/101=4/4;10/102=1/1;10/103=5/5;10/104=6/6",
    null, list);
await Check("free-only", "WearBestAsync", Wear(), "<message>", null,
    Transfer(null, "wear:2/2/1/10/102"));
await Check("back-excludes-lead", "WearBestAsync", Wear(back: true), "<message>", null,
    Transfer("off:5/5/10/103", "wear:5/5/1/10/102"));
await Check("storage", "WearBestAsync", Wear(storage: true), "<message>", null,
    Transfer("off:6/6/10/104", "wear:6/6/1/10/102"));
await Check("all-includes-lead", "WearBestAsync", Wear(all: true), "<message>", null,
    Transfer("off:4/4/10/101", "wear:4/4/1/10/102"));
await Check("take-off-bag", "TakeOffAllAsync", [bag, true, token], "<message>", null,
    list, removeCurrent, "off:4/4/10/101", "off:5/5/10/103", list);
await Check("take-off-storage", "TakeOffAllAsync", [bag, false, token], "<message>", null,
    list, "off:6/6/10/104", list);
await Check("empty-list", "ListAsync", [token], "count=0", link => link.Items.Clear(), list);
await Check("empty-ownership", "WornByAsync", [token], "", link => link.Items.Clear(), list);
await Check("empty-selection", "WearBestAsync", Wear(), "<message>", link => link.Items.Clear(), list, list);
await Check("bad-list", "ListAsync", [token], "null", link => link.BadList = true, list);
await Check("list-send-refused", "ListAsync", [token], "null", link => link.RefuseSend = true, list);
await Check("in-battle", "WearBestAsync", Wear(), "<message>", link => link.InBattle = true);
await Check("disconnected", "WearBestAsync", Wear(), "<message>", link => link.CanSend = false);
await Check("ownership-refused", "WornByAsync", [token], "null", link => link.CanSend = false);
Console.WriteLine($"cases={counts.Total} failures={counts.Failures}");
return counts.Failures == 0 ? 0 : 1;

public class MemoryLink : DispatchProxy
{
    public bool InBattle { get; set; }
    public bool CanSend { get; set; } = true;
    public bool BadList { get; set; }
    public bool RefuseSend { get; set; }
    public bool DropRecheck { get; set; }
    public List<string> Calls { get; } = [];
    public List<Item> Items { get; } =
    [
        new(1, 1, 1, 10, 2, 1, 10, 102),
        new(2, 2, 1, 20, 2, 5),
        new(3, 3, 1, 99, 1, 99),
        new(4, 4, 1, 20, 2, 40, 10, 101),
        new(5, 5, 1, 20, 2, 30, 10, 103),
        new(6, 6, 1, 20, 2, 20, 10, 104),
        new(1048577, 7, 1, 1, 0, 0),
        new(8, 8, 2, 99, 2, 99)
    ];
    private TaskCompletionSource<byte[]?>? reply;
    private uint pending;

    protected override object? Invoke(MethodInfo? method, object?[]? args) => method!.Name switch
    {
        "get_InBattle" => InBattle,
        "get_CanSend" => CanSend,
        "WaitAsync" => Wait(((uint[])args![0]!).Single()),
        "Send" => Send((uint)args![0]!, (byte[])args[1]!, (uint)args[2]!),
        _ => throw new NotSupportedException(method.Name)
    };

    private Task<byte[]?> Wait(uint command)
    {
        if (reply is not null) throw new InvalidOperationException("Overlapping wait");
        pending = command;
        reply = new(TaskCreationOptions.RunContinuationsAsynchronously);
        return reply.Task;
    }

    private bool Send(uint command, byte[] body, uint serial)
    {
        if (reply is null || pending != command || serial != 1297633346u)
            throw new InvalidOperationException("Unexpected command, serial or wait order");
        var completion = reply;
        reply = null;
        if (command == 721028)
        {
            if (body.Length != 0) throw new InvalidOperationException("Unexpected list body");
            Calls.Add("list");
            completion.SetResult(DropRecheck && Calls.Count > 1 ? null : BadList ? [0x1a, 1] : EncodeList());
            return !RefuseSend;
        }

        bool wear = command switch
        {
            721029 => true,
            721030 => false,
            _ => throw new InvalidOperationException("Unexpected equipment command")
        };
        using var stream = new MemoryStream(body);
        var fields = new uint[wear ? 5 : 4];
        for (int index = 0; index < fields.Length; index++)
        {
            if (ReadVarint(stream) != (uint)((index + 1) << 3))
                throw new InvalidOperationException("Unexpected field tag");
            fields[index] = ReadVarint(stream);
        }
        if (stream.Position != stream.Length) throw new InvalidOperationException("Unexpected trailing bytes");
        Calls.Add((wear ? "wear:" : "off:") + string.Join("/", fields));
        int itemIndex = Items.FindIndex(item => item.ServerId == fields[0] && item.Uid == fields[1]);
        Item item = Items[itemIndex];
        if (wear ? item.Species != 0 : item.Species != fields[^2] || item.Catch != fields[^1])
            throw new InvalidOperationException("Unexpected equipment owner");
        Items[itemIndex] = item with { Species = wear ? fields[^2] : 0, Catch = wear ? fields[^1] : 0 };
        completion.SetResult([10, 4, 8, 0, 18, 0]);
        return true;
    }

    private byte[] EncodeList()
    {
        using var stream = new MemoryStream();
        stream.WriteByte(0x1a);
        uint length = (uint)(Items.Count * 20);
        while (length >= 128)
        {
            stream.WriteByte((byte)((length & 127) | 128));
            length >>= 7;
        }
        stream.WriteByte((byte)length);
        Span<byte> record = stackalloc byte[20];
        foreach (Item item in Items)
        {
            BinaryPrimitives.WriteUInt32BigEndian(record, item.ServerId);
            BinaryPrimitives.WriteUInt32BigEndian(record[4..], item.Uid);
            record[8] = item.BaseAttr;
            record[9] = item.BaseValue;
            record[10] = item.SpecialAttr;
            record[11] = item.SpecialValue;
            BinaryPrimitives.WriteUInt32BigEndian(record[12..], item.Species);
            BinaryPrimitives.WriteUInt32BigEndian(record[16..], item.Catch);
            stream.Write(record);
        }
        return stream.ToArray();
    }

    private static uint ReadVarint(Stream stream)
    {
        uint value = 0;
        for (int shift = 0; shift < 32; shift += 7)
        {
            int next = stream.ReadByte();
            if (next < 0 || (shift == 28 && next > 15)) break;
            value |= (uint)(next & 127) << shift;
            if (next < 128) return value;
        }
        throw new InvalidOperationException("Invalid varint");
    }

    public record Item(uint ServerId, uint Uid, byte BaseAttr, byte BaseValue,
        byte SpecialAttr, byte SpecialValue, uint Species = 0, uint Catch = 0);
}
