using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Json;

if (args.Length != 1 || !Path.IsPathFullyQualified(args[0]) || args[0].StartsWith(@"\") ||
    args[0].StartsWith("//") || !string.Equals(Path.GetFileName(args[0]), "Mimi.dll", StringComparison.OrdinalIgnoreCase))
{
    Console.Error.WriteLine("Usage: RecorderSettingsChecks <absolute path to Mimi.dll>");
    return 2;
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
Console.OutputEncoding = new UTF8Encoding(false);
try
{
    var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(args[0]);
    var recorder = assembly.GetType("MxClient.Core.Media.GameRecorder", throwOnError: true)!;
    var preset = recorder.GetMethod("Preset", [typeof(int), typeof(int)])!;
    var constructor = recorder.GetConstructor([typeof(string), typeof(Rectangle), preset.ReturnType, typeof(long)])!;
    var update = recorder.GetMethod("UpdateRegion", [typeof(Rectangle)]) ?? recorder.GetMethod("SetRegion", [typeof(Rectangle)])!;
    var stop = recorder.GetMethod("Stop", Type.EmptyTypes)!;
    var wait = recorder.GetMethod("StopAndWait", Type.EmptyTypes) ?? recorder.GetMethod("StopAndWait", [typeof(int)]);
    var fields = recorder.GetFields(BindingFlags.Instance | BindingFlags.NonPublic);
    var regionField = fields.Single(field => field.FieldType == typeof(Rectangle));
    var limitField = fields.Single(field => field.FieldType == typeof(long));
    var signalField = fields.Single(field => field.FieldType == typeof(ManualResetEventSlim));
    int failures = 0;

    void Observe(string name, object result, bool matches)
    {
        Console.Write(JsonSerializer.Serialize(new { name, result }) + "\n");
        if (!matches)
        {
            failures++;
            Console.Error.WriteLine($"Unexpected recorder settings: {name}");
        }
    }

    T Read<T>(object instance, string property) => (T)instance.GetType().GetProperty(property)!.GetValue(instance)!;
    object Preset(int quality, int fps) => preset.Invoke(null, [quality, fps])!;

    (int Quality, int Width, int Height, uint QualityValue, uint[] Rates)[] tiers =
    [
        (0, 1280, 720, 60, [1000000, 1200000, 1800000]),
        (1, 1920, 1080, 70, [2500000, 3000000, 4500000]),
        (2, 2560, 1440, 80, [5000000, 6000000, 9000000])
    ];
    foreach (var tier in tiers)
    {
        foreach (var (fps, rate) in new[] { 24, 30, 60 }.Zip(tier.Rates))
        {
            var settings = Preset(tier.Quality, fps);
            var actual = new
            {
                fps = Read<int>(settings, "Fps"), width = Read<int>(settings, "MaxW"),
                height = Read<int>(settings, "MaxH"), bitRate = Read<uint>(settings, "BitRate"),
                quality = Read<uint>(settings, "Quality")
            };
            Observe($"preset-{tier.Quality}-{fps}", actual, actual.fps == fps && actual.width == tier.Width &&
                actual.height == tier.Height && actual.bitRate == rate && actual.quality == tier.QualityValue);
        }
    }
    foreach (var (quality, fps, expected) in new[] { (-1, 60, Preset(0, 60)), (3, 30, Preset(2, 30)),
                                                    (1, 0, Preset(1, 24)), (2, 59, Preset(2, 24)) })
    {
        var actual = Preset(quality, fps);
        Observe($"fallback-{quality}-{fps}", actual, actual.Equals(expected));
    }

    string directory = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
    (string Name, Rectangle Region, int Tier, long Limit, int Width, int Height)[] sizes =
    [
        ("odd", new(-20, 5, 801, 603), 0, 0, 800, 602),
        ("minimum", new(3, 4, 1, 63), 1, 1, 64, 64),
        ("empty", Rectangle.Empty, 0, 0, 64, 64),
        ("negative", new(0, 0, -4, 101), 0, 42, 64, 100),
        ("wide", new(5, -7, 3840, 1080), 1, 1L << 33, 1920, 540),
        ("portrait", new(10, 20, 1080, 1920), 0, 4096, 404, 720),
        ("高清 01", new(0, 0, 3840, 2160), 2, long.MaxValue, 2560, 1440)
    ];
    foreach (var sample in sizes)
    {
        string path = Path.Combine(directory, sample.Name + ".mp4");
        var settings = Preset(sample.Tier, 30);
        var instance = constructor.Invoke([path, sample.Region, settings, sample.Limit]);
        var signal = (ManualResetEventSlim)signalField.GetValue(instance)!;

        void CheckState(string stage, Rectangle expectedRegion, bool stopped)
        {
            var region = (Rectangle)regionField.GetValue(instance)!;
            var actual = new
            {
                file = Path.GetFileName(Read<string>(instance, "FilePath")),
                pathMatches = Read<string>(instance, "FilePath") == path,
                settingsMatch = settings.Equals(Read<object>(instance, "Settings")),
                limit = (long)limitField.GetValue(instance)!,
                width = Read<int>(instance, "Width"), height = Read<int>(instance, "Height"),
                region = new[] { region.X, region.Y, region.Width, region.Height },
                stopped = signal.IsSet, running = Read<bool>(instance, "Running"),
                frames = Read<int>(instance, "Frames"), ticks = Read<TimeSpan>(instance, "Duration").Ticks,
                atLimit = Read<bool>(instance, "StoppedAtLimit"), downgraded = Read<bool>(instance, "Downgraded"),
                hasError = Read<string?>(instance, "Error") != null
            };
            Observe($"{stage}-{sample.Name}", actual, actual.pathMatches && actual.settingsMatch && actual.limit == sample.Limit &&
                actual.width == sample.Width && actual.height == sample.Height && region == expectedRegion &&
                actual.stopped == stopped && !actual.running && actual.frames == 0 && actual.ticks == 0 &&
                !actual.atLimit && !actual.downgraded && !actual.hasError);
        }

        CheckState("constructor", sample.Region, false);
        if (sample.Name != "odd") continue;

        var moved = new Rectangle(-300, -40, 321, 199);
        update.Invoke(instance, [moved]);
        CheckState("move", moved, false);
        update.Invoke(instance, [new Rectangle(1, 2, 0, 50)]);
        CheckState("zero-width", moved, false);
        update.Invoke(instance, [new Rectangle(1, 2, 50, -1)]);
        CheckState("negative-height", moved, false);
        stop.Invoke(instance, null);
        CheckState("stop", moved, true);
        stop.Invoke(instance, null);
        CheckState("repeat-stop", moved, true);
        if (wait != null)
        {
            var result = wait.Invoke(instance, wait.GetParameters().Length == 0 ? null : [0]);
            Observe("stop-and-wait", new { result }, result is not false);
            CheckState("after-wait", moved, true);
        }
    }
    return failures == 0 ? 0 : 1;
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}
