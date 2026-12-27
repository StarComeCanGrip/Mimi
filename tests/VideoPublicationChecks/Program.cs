using System.Reflection;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: VideoPublicationChecks <Mimi.dll>");
    return 2;
}

MethodInfo publish;
try
{
    var assembly = Assembly.LoadFrom(Path.GetFullPath(args[0]));
    var type = assembly.GetType("MxClient.Core.Media.ReplayVideoPublication", throwOnError: true)!;
    publish = type.GetMethod("Publish", BindingFlags.NonPublic | BindingFlags.Static, null,
        [typeof(string), typeof(string), typeof(CancellationToken)], null)
        ?? throw new MissingMethodException(type.FullName, "Publish(string, string, CancellationToken)");
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

Scenario[] cases =
[
    new("replace all three existing files"),
    new("locked video restores both previous metadata files", LockVideo: true),
    new("locked video removes newly added metadata files", LockVideo: true, NewMetadata: true),
    new("missing source video", Missing: ".mp4"),
    new("missing source metadata", Missing: ".json"),
    new("missing source timing", Missing: ".timing.json"),
    new("cancel before publication", Cancelled: true),
    new("destination metadata is a directory", DirectoryAt: ".json"),
    new("destination timing is a directory", DirectoryAt: ".timing.json")
];

int failures = 0;
foreach (var scenario in cases)
{
    try
    {
        Check(publish, scenario);
        Console.WriteLine($"PASS {scenario.Name}");
    }
    catch (Exception error)
    {
        failures++;
        Console.Error.WriteLine($"FAIL {scenario.Name}: {error}");
    }
}

Console.WriteLine($"{cases.Length - failures}/{cases.Length} checks passed.");
return failures == 0 ? 0 : 1;

static void Check(MethodInfo publish, Scenario scenario)
{
    var root = Directory.CreateTempSubdirectory("Mimi-VideoPublicationChecks-");
    try
    {
        string temporary = Path.Combine(root.FullName, "export.pending.mp4");
        string destination = Path.Combine(root.FullName, "export.mp4");
        (string Extension, byte[] Original, byte[] Incoming)[] files =
        [
            (".mp4", [0, 1, 255], [0, 2, 254, 3]),
            (".json", """{"round":1}"""u8.ToArray(), """{"round":2}"""u8.ToArray()),
            (".timing.json", """{"ms":100}"""u8.ToArray(), """{"ms":250}"""u8.ToArray())
        ];
        bool expectFailure = scenario.Missing != null || scenario.DirectoryAt != null || scenario.Cancelled || scenario.LockVideo;
        var expected = new Dictionary<string, byte[]>();
        foreach (var file in files)
        {
            if (file.Extension != scenario.Missing)
                File.WriteAllBytes(Path.ChangeExtension(temporary, file.Extension), file.Incoming);

            string target = Path.ChangeExtension(destination, file.Extension);
            if (scenario.NewMetadata && file.Extension != ".mp4") continue;
            if (file.Extension == scenario.DirectoryAt)
            {
                Directory.CreateDirectory(target);
                target = Path.Combine(target, "keep.bin");
            }
            File.WriteAllBytes(target, file.Original);
            expected.Add(target, expectFailure ? file.Original : file.Incoming);
        }

        Exception? failure = null;
        try
        {
            using var locked = scenario.LockVideo ? File.Open(destination, FileMode.Open, FileAccess.Read, FileShare.None) : null;
            publish.Invoke(null, [temporary, destination, new CancellationToken(scenario.Cancelled)]);
        }
        catch (TargetInvocationException error)
        {
            failure = error.InnerException;
        }

        if (scenario.NewMetadata && (File.Exists(Path.ChangeExtension(destination, ".json")) ||
            File.Exists(Path.ChangeExtension(destination, ".timing.json"))))
            throw new InvalidOperationException("Unexpected new metadata after rollback.");
        if (root.EnumerateFiles("*.backup").Any()) throw new InvalidOperationException("Backup left after publication.");
        foreach (var (path, contents) in expected)
        {
            if (!File.Exists(path) || !File.ReadAllBytes(path).SequenceEqual(contents))
                throw new InvalidOperationException($"Missing or incorrect contents: {Path.GetRelativePath(root.FullName, path)}", failure);
        }

        if (scenario.Cancelled)
        {
            if (failure is not OperationCanceledException)
                throw new InvalidOperationException("Expected OperationCanceledException.", failure);
            return;
        }
        if (expectFailure && failure is not (IOException or UnauthorizedAccessException or InvalidOperationException))
            throw new InvalidOperationException("Expected a publication failure.", failure);
        if (!expectFailure && failure != null)
            throw new InvalidOperationException("Publication failed unexpectedly.", failure);
    }
    finally
    {
        root.Delete(recursive: true);
    }
}

sealed record Scenario(string Name, string? Missing = null, string? DirectoryAt = null, bool Cancelled = false,
    bool LockVideo = false, bool NewMetadata = false);
