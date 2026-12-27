using System.Reflection;
using System.Text.Json;

if (args.Length != 1 && (args.Length != 2 || args[1] != "--merge"))
{
    Console.Error.WriteLine("Usage: RecordingStorageChecks <Mimi.dll> [--merge]");
    return 2;
}

var storage = Assembly.LoadFrom(Path.GetFullPath(args[0])).GetType("MxClient.Core.Replay.RecordingStorage", true)!;
const BindingFlags helpers = BindingFlags.NonPublic | BindingFlags.Static;
var validate = storage.GetMethod("Checked", BindingFlags.NonPublic | BindingFlags.Instance)!;
var contains = storage.GetMethod("ContainsFolder", helpers)!.CreateDelegate<Func<string, string, bool>>();
var pick = storage.GetMethod("PickFolder", helpers)!.CreateDelegate<Func<string, bool, string>>();
var named = storage.GetMethod("HasRecordingFolderName", helpers)!.CreateDelegate<Func<string, bool, bool>>();
var equal = storage.GetMethod("op_Equality")!;
var unequal = storage.GetMethod("op_Inequality")!;
var scratch = Directory.CreateTempSubdirectory("Mimi-RecordingStorageChecks-");
string root = scratch.FullName;
string encodedRoot = JsonEncodedText.Encode(root).ToString();
int checks = 0;

void Expect(string label, object expected, object actual)
{
    string expectedJson = JsonSerializer.Serialize(expected);
    string actualJson = JsonSerializer.Serialize(actual);
    if (actualJson != expectedJson)
        throw new InvalidOperationException($"{label}: expected {expectedJson}, got {actualJson}".Replace(encodedRoot, "<temp>"));
    Console.WriteLine($"{label} {actualJson.Replace(encodedRoot, "<temp>")}");
    checks++;
}

object Create(string video, string replay, decimal limit = 1m, string? previousVideo = null, string? previousReplay = null)
{
    var instance = Activator.CreateInstance(storage, video, replay, limit)!;
    storage.GetProperty("PreviousVideoDirectory")!.SetValue(instance, previousVideo);
    storage.GetProperty("PreviousReplayDirectory")!.SetValue(instance, previousReplay);
    return instance;
}

void Reject(string label, object instance, string reason)
{
    try
    {
        validate.Invoke(instance, null);
    }
    catch (TargetInvocationException error) when (error.InnerException is ArgumentException invalid)
    {
        Expect(label, $"ArgumentException: {reason}", $"{invalid.GetType().Name}: {invalid.Message}");
        return;
    }
    throw new InvalidOperationException($"{label}: expected ArgumentException");
}

void Compare(string label, object left, object? right, bool expected)
{
    Expect(label, new[] { expected, expected, expected, !expected }, new[]
    {
        left.Equals(right), Equals(right, left),
        (bool)equal.Invoke(null, [left, right])!, (bool)unequal.Invoke(null, [left, right])!
    });
    if (expected) Expect(label + "-hash-match", true, left.GetHashCode() == right!.GetHashCode());
}

try
{
    string video = Path.Combine(root, "videos");
    string replay = Path.Combine(root, "replays");
    string nested = Path.Combine(video, "child", "deep");
    string sibling = Path.Combine(root, "videos-old");
    string upper = Path.Combine(root, "VIDEOS");
    string oldVideo = Path.Combine(root, "old", "天机录屏") + Path.DirectorySeparatorChar;
    string oldReplay = Path.Combine(root, "old", "天机回放");
    if (args.Length == 2)
    {
        var merge = storage.GetMethod("Merge", helpers)!;
        var before = Create(video, replay, 1m);
        var current = Create(sibling, replay, 2m, oldVideo, oldReplay);
        object Merge(object chosen) => merge.Invoke(null, [before, chosen, current])!;
        Expect("preserve-concurrent-settings", current, Merge(before));
        Expect("capacity-only", Create(sibling, replay, 3m, oldVideo, oldReplay), Merge(Create(upper, replay, 3m)));
        string newReplay = Path.Combine(root, "new-replay");
        Expect("new-replay", Create(sibling, newReplay, 2m, oldVideo, replay), Merge(Create(video, newReplay)));
        string newVideo = Path.Combine(root, "new-video");
        Expect("both-changed", Create(newVideo, newReplay, 3m, sibling, replay), Merge(Create(newVideo, newReplay, 3m)));
        try
        {
            Merge(Create(video, Path.Combine(sibling, "child")));
            throw new InvalidOperationException("Concurrent folder overlap accepted");
        }
        catch (TargetInvocationException error) when (error.InnerException is ArgumentException) { checks++; }
        Console.WriteLine($"{checks} merge checks passed.");
        return 0;
    }
    const string rangeError = "请填写有效的录屏上限。";
    const string pathError = "请选择完整的文件夹路径。";
    const string overlapError = "录屏和游戏回放要分别存放，两个文件夹不能相同或互相包含。";

    Reject("below-min", Create(video, replay, 0.099999m), rangeError);
    Reject("above-max", Create(video, replay, 1000000.000001m), rangeError);
    Reject("limit-before-path", Create("relative", replay, 0m), rangeError);
    Reject("relative-video", Create("relative", replay), pathError);
    Reject("relative-replay", Create(video, "relative"), pathError);
    Reject("same-folder", Create(video, video), overlapError);
    Reject("case-alias", Create(video, upper), overlapError);
    Reject("normalized-alias", Create(video, Path.Combine(replay, "..", "videos")), overlapError);
    Reject("nested-replay", Create(video, nested), overlapError);
    Reject("nested-video", Create(nested, video), overlapError);
    Expect("min", Create(video, replay, 0.1m), validate.Invoke(Create(video, replay, 0.1m), null)!);
    Expect("max", Create(video, replay, 1000000m), validate.Invoke(Create(video, replay, 1000000m), null)!);
    Expect("prefix-siblings", Create(video, sibling), validate.Invoke(Create(video, sibling), null)!);

    string rawVideo = Path.Combine(root, "unused", "..", "videos") + Path.DirectorySeparatorChar;
    string rawReplay = Path.Combine(replay, ".") + Path.DirectorySeparatorChar;
    var original = Create(rawVideo, rawReplay, 1.25m, oldVideo, oldReplay);
    var normalized = validate.Invoke(original, null)!;
    Expect("normalize-current-only", Create(video, replay, 1.25m, oldVideo, oldReplay), normalized);
    Expect("unchanged-source", Create(rawVideo, rawReplay, 1.25m, oldVideo, oldReplay), original);
    Compare("checked-again", normalized, validate.Invoke(normalized, null), true);

    Expect("contains-self", true, contains(video, video + Path.DirectorySeparatorChar));
    Expect("contains-descendant", true, contains(upper, nested));
    Expect("contains-parent", false, contains(video, root));
    Expect("contains-ancestor", false, contains(nested, video));
    Expect("contains-prefix", false, contains(video, sibling));
    Expect("contains-dotdot-name", true, contains(video, Path.Combine(video, "..archive")));
    Expect("contains-escape", false, contains(video, Path.Combine(video, "..", "replays")));

    foreach (bool isVideo in new[] { true, false })
    {
        string kind = isVideo ? "video" : "replay";
        string current = isVideo ? "米米录屏" : "米米回放";
        string legacy = isVideo ? "天机录屏" : "天机回放";
        string other = isVideo ? "米米回放" : "米米录屏";
        foreach (var (label, name, recognized) in new[]
        {
            ("current", current, true), ("legacy", legacy, true), ("other", other, false),
            ("suffix", current + "-copy", false), ("parent", kind + "s", false)
        })
        {
            string folder = Path.Combine(root, name);
            Expect($"{kind}-name-{label}", recognized, named(folder + Path.DirectorySeparatorChar, isVideo));
            Expect($"{kind}-pick-{label}", recognized ? folder : Path.Combine(folder, current),
                pick(Path.Combine(root, "unused", "..", name) + Path.DirectorySeparatorChar, isVideo));
        }
    }

    var fields = new { VideoDirectory = video, ReplayDirectory = replay, VideoLimitGb = 1.25m };
    var legacyJson = JsonSerializer.Deserialize(JsonSerializer.Serialize(fields), storage)!;
    Expect("json-missing-previous", new
    {
        fields.VideoDirectory, fields.ReplayDirectory, fields.VideoLimitGb,
        PreviousVideoDirectory = (string?)null, PreviousReplayDirectory = (string?)null
    }, legacyJson);
    Expect("json-five-fields", new
    {
        fields.VideoDirectory, fields.ReplayDirectory, fields.VideoLimitGb,
        PreviousVideoDirectory = oldVideo, PreviousReplayDirectory = oldReplay
    }, normalized);
    var restored = JsonSerializer.Deserialize(JsonSerializer.Serialize(normalized, storage), storage)!;
    Compare("json-roundtrip", normalized, restored, true);
    Compare("previous-video", normalized, Create(video, replay, 1.25m, null, oldReplay), false);
    Compare("previous-replay", normalized, Create(video, replay, 1.25m, oldVideo, null), false);
    Compare("video-case-sensitive", legacyJson, Create(upper, replay, 1.25m), false);
    Compare("replay-different", legacyJson, Create(video, sibling, 1.25m), false);
    Compare("limit-different", legacyJson, Create(video, replay, 1.26m), false);
    Compare("limit-equivalent-scale", legacyJson, Create(video, replay, 1.250m), true);
    Compare("null", legacyJson, null, false);
    Console.WriteLine($"{checks} checks passed.");
    return 0;
}
catch (Exception error)
{
    Console.Error.WriteLine($"FAIL {error.GetBaseException().Message}");
    return 1;
}
finally
{
    scratch.Delete();
}
