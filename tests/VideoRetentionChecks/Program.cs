using System.Reflection;
using System.Text.Json;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: VideoRetentionChecks <Mimi.dll>");
    return 2;
}

var storage = Assembly.LoadFrom(Path.GetFullPath(args[0])).GetType("MxClient.Core.Replay.RecordingStorage", true)!;
var method = storage.GetMethod("TrimVideos", BindingFlags.NonPublic | BindingFlags.Static, null,
    [typeof(string), typeof(long)], null) ?? throw new MissingMethodException(storage.FullName, "TrimVideos");
var trim = method.CreateDelegate<Action<string, long>>();

const string suffix = "20260401_120000_0123456789abcdef0123456789abcdef";
const string stem = "videos/米米对战_" + suffix;
const string video = stem + ".mp4";
const string ladder = "videos/天机天梯_20260201_120000_11111111111111111111111111111111.mp4";
const string replay = "videos/米米回放_20260301_120000_22222222222222222222222222222222.mp4";
Scenario[] cases =
[
    new("missing-directory", 0, [new("sibling/米米对战_" + suffix + ".mp4")], Missing: true),
    new("empty-directory", 0, []),
    new("below-limit", 9, [new(video), new(ladder)]),
    new("exact-limit", 8, [new(video), new(ladder)]),
    new("one-byte-over", 7, [new(ladder, Time: 2), new(video, Time: 1, Delete: true)]),
    new("oldest-write-not-name-or-size", 7,
        [new(ladder, Size: 7, Time: 3), new(replay, Size: 3, Time: 2, Delete: true), new(video, Size: 2, Time: 1, Delete: true)]),
    new("ordinal-tie", 4,
        [new("videos/米米对战_20260401_120000_aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa.mp4"),
         new("videos/米米对战_20260401_120000_BBBBBBBBBBBBBBBBBBBBBBBBBBBBBBBB.mp4", Delete: true)]),
    new("zero-limit-both-brands", 0,
        [new(video, Delete: true), new(ladder, Delete: true), new(replay, Delete: true),
         new("videos/天机对战_" + suffix + ".mp4", Delete: true), new("videos/天机回放_" + suffix + ".mp4", Delete: true),
         new("videos/米米天梯_" + suffix + ".mp4", Delete: true)]),
    new("same-name-directory-isolation", 0,
        [new(video, Delete: true), new("sibling/米米对战_" + suffix + ".mp4"),
         new("videos/nested/米米对战_" + suffix + ".mp4"), new(ladder + "/keep.bin")]),
    new("unrelated-bytes-not-counted", 4,
        [new(video), new("videos/personal.mp4"), new(stem + ".json"), new("sibling/" + video), new("videos/" + replay)]),
    new("same-stem-non-videos", 0,
        [new(video, Delete: true), new(stem + ".json"), new(stem + ".timing.json"), new(video + ".bak"), new(stem + ".partial.mp4")]),
    new("non-automatic-mp4", 0,
        [new(ladder, Delete: true), new("videos/personal.mp4"), new("videos/个人对战_" + suffix + ".mp4"),
         new(video.Replace("20260401", "20260230")), new(video.Replace("120000", "250000")),
         new(video.Replace("abcdef", "abcdeg")), new(stem + "_copy.mp4"),
         new("videos/米米对战_20260401_120000.mp4"), new("videos/天机回放_20260401_120000.mp4")]),
    new("locked-oldest-still-counts", 8,
        [new(video, Time: 1, Locked: true), new(replay, Time: 2, Delete: true), new(ladder, Time: 3)]),
    new("all-locked", 0, [new(video, Locked: true), new(ladder, Locked: true)]),
    new("locked-file-alone-exceeds-limit", 1,
        [new(video, Locked: true), new(replay, Delete: true), new(ladder, Delete: true)])
];

int failures = 0;
foreach (var scenario in cases)
{
    var root = Directory.CreateTempSubdirectory("Mimi-VideoRetentionChecks-");
    try
    {
        Check(root.FullName, scenario, trim);
    }
    catch (Exception error)
    {
        failures++;
        Console.Error.WriteLine($"FAIL {scenario.Name}: {error.Message}");
    }
    finally
    {
        root.Delete(recursive: true);
    }
}
Console.WriteLine($"{cases.Length - failures}/{cases.Length} checks passed.");
return failures == 0 ? 0 : 1;

static void Check(string root, Scenario scenario, Action<string, long> trim)
{
    string directory = Path.Combine(root, "videos");
    if (!scenario.Missing) Directory.CreateDirectory(directory);
    var expected = new SortedDictionary<string, string>(StringComparer.Ordinal);
    var timestamp = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
    int seed = 0;
    foreach (var file in scenario.Files)
    {
        string path = Path.Combine(root, file.Relative);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        byte[] bytes = Enumerable.Range(++seed, file.Size).Select(value => (byte)value).ToArray();
        File.WriteAllBytes(path, bytes);
        File.SetLastWriteTimeUtc(path, timestamp.AddMinutes(file.Time));
        if (!file.Delete) expected.Add(file.Relative, Convert.ToHexString(bytes));
    }

    for (int pass = 1; pass <= 2; pass++)
    {
        var locks = new List<FileStream>();
        try
        {
            foreach (var file in scenario.Files.Where(file => file.Locked))
                locks.Add(File.Open(Path.Combine(root, file.Relative), FileMode.Open, FileAccess.Read, FileShare.None));
            trim(directory, scenario.Limit);
        }
        finally
        {
            foreach (var stream in locks) stream.Dispose();
        }

        var actual = new SortedDictionary<string, string>(StringComparer.Ordinal);
        foreach (string path in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
            actual.Add(Path.GetRelativePath(root, path).Replace('\\', '/'), Convert.ToHexString(File.ReadAllBytes(path)));
        if (Directory.Exists(directory) == scenario.Missing || !expected.SequenceEqual(actual))
            throw new InvalidOperationException($"pass {pass}: expected {JsonSerializer.Serialize(expected)}, got {JsonSerializer.Serialize(actual)}");
        if (pass == 1) Console.WriteLine($"{scenario.Name} {JsonSerializer.Serialize(actual)}");
    }
}

sealed record Scenario(string Name, long Limit, Sample[] Files, bool Missing = false);
sealed record Sample(string Relative, int Size = 4, int Time = 0, bool Locked = false, bool Delete = false);
