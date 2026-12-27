using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text.Json;
using System.Windows.Forms;

if (args.Length != 1 || !File.Exists(args[0]))
{
    Console.Error.WriteLine("Usage: TheaterPolicyChecks <path-to-Mimi.dll>");
    return 2;
}

CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.CurrentUICulture = CultureInfo.InvariantCulture;
string path = Path.GetFullPath(args[0]);
Assembly app = AssemblyLoadContext.Default.LoadFromAssemblyPath(path);
const string behavior = "MxClient.Core.Behavior.";
const string layout = "MxClient.UI.Layout.";
int checks = 0;
int failures = 0;

object? Call(string type, string method, params object?[] inputs)
{
    Type target = app.GetType(type, throwOnError: true)!;
    return target.GetMethod(method, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static)!
        .Invoke(null, inputs);
}

void Check(string name, object? expected, Func<object?> run, bool writeStdout = true)
{
    checks++;
    try
    {
        object? actual = run();
        if (writeStdout)
            Console.WriteLine(JsonSerializer.Serialize(new { name, actual }));
        if (Equals(expected, actual))
            return;
        failures++;
        Console.Error.WriteLine($"{name}: expected {JsonSerializer.Serialize(expected)}");
    }
    catch (Exception ex)
    {
        failures++;
        Exception error = ex is TargetInvocationException { InnerException: { } inner } ? inner : ex;
        if (writeStdout)
            Console.WriteLine(JsonSerializer.Serialize(new { name, error = error.GetType().FullName }));
        Console.Error.WriteLine($"{name}: {error.Message}");
    }
}

void Theater(string method, object? expected, params object?[] inputs) =>
    Check($"TheaterPolicy.{method}({string.Join(",", inputs.Select(value => value ?? "<null>"))})",
        expected, () => Call(behavior + "TheaterPolicy", method, inputs));

Check("TheaterPolicy.OfficialScene", 10682369L, () => app.GetType(behavior + "TheaterPolicy", true)!
    .GetField("OfficialScene")!.GetRawConstantValue());
foreach (var (mode, scene, official, expected) in new (int, double, long, long)[]
{
    (0, 999, 42, 42), (-1, 999, 42, 42), (99, 999, -1, 10682369),
    (0, 999, 0, 10682369), (1, 999, 42, 0), (2, -1.5, 42, 0),
    (2, 0.5, 42, 0), (2, 0.51, 42, 1), (2, 1.5, 42, 2), (2, 2.5, 42, 2),
    (2, int.MaxValue + 0.25, 42, int.MaxValue), (2, int.MaxValue + 0.5, 42, 0),
    (2, double.NaN, 42, 0), (2, double.PositiveInfinity, 42, 0),
    (2, double.NegativeInfinity, 42, 0)
})
    Theater("Resolve", expected, mode, scene, official);

foreach (var (mode, name) in new[] { (-1, "默认"), (0, "默认"), (1, "就地"), (2, "自选") })
    Theater("Name", name, mode);
foreach (var (input, index, value, flash, legacy, name) in new[]
{
    (int.MinValue, 1, 2, "high", 0, "Medium"), (-1, 1, 2, "high", 0, "Medium"),
    (0, 0, 0, "low", 0, "Low"), (1, 1, 2, "medium", 1, "Medium"),
    (2, 1, 3, "high", 1, "High"), (3, 2, 2, "high", 1, "Best"),
    (4, 2, 2, "high", 1, "Medium"), (int.MaxValue, 1, 2, "high", 1, "Medium")
})
{
    Theater("QualityIndex", index, input);
    Theater("QualityValue", value, input);
    Theater("FlashQuality", index, input);
    Theater("FlashQuality2", flash, input);
    Theater("FlashQualityLegacy", legacy, input);
    Theater("QualityName", name, input);
    Theater("FlashScaleMode", input == 0 ? 0 : 1, input);
}

foreach (string? quality in new[] { null, "", "low", "medium", "high", "High" })
foreach (bool inBattle in new[] { false, true })
foreach (bool lower in new[] { false, true })
    Theater("BattleQuality2", inBattle && lower && quality == "high" ? "medium" : quality,
        quality, inBattle, lower);

foreach (var (mode, configQuality, expected) in new[]
{
    (-1, 4, "标准|2|0|33|False"), (0, 0, "标准|0|0|33|False"),
    (1, 2, "丝滑|1|1|16|True"), (2, 3, "极限|2|1|0|True")
})
    Check($"PlaybackPolicy.Resolve({mode},{configQuality})", expected, () =>
    {
        object preset = Call(behavior + "PlaybackPolicy", "Resolve", mode, configQuality)!;
        return string.Join("|", new[] { "Name", "Quality", "TimerMs", "RepaintMs", "BoostPriority" }
            .Select(property => preset.GetType().GetProperty(property)!.GetValue(preset)));
    });

foreach (var (width, height, scale, filter) in new[]
{
    (100, 80, 1f, "Nearest"), (200, 160, 1f, "Nearest"),
    (99, 160, 1f, "Bicubic"), (200, 79, 1f, "Bicubic"),
    (200, 160, 1.0005f, "Nearest"), (200, 160, 1.001f, "Bicubic"),
    (200, 160, 0.998f, "Bicubic"), (200, 160, 1.25f, "Bicubic")
})
    Check($"ImageScalePolicy.Choose(100,80,{width},{height},{scale:R})", filter,
        () => Call(behavior + "ImageScalePolicy", "Choose", 100, 80, width, height, scale)?.ToString());

foreach (var (input, expected) in new[]
{
    (-1f, 0.45f), (0.45f, 0.45f), (1.25f, 1.25f), (4f, 4f), (5f, 4f)
})
    Check($"UiScaleManager.Clamp({input:R})", expected,
        () => Call(layout + "UiScaleManager", "UMdyFOqwu84", input));

const string cards = layout + "WorkspaceCardLayout";
Type cardLayoutType = app.GetType(cards, throwOnError: true)!;
bool hasNewCardLayout = cardLayoutType.GetProperty("Placement") is not null;
object? CardLayout(string method, string legacyMethod, params object?[] inputs) =>
    Call(cards, hasNewCardLayout ? method : legacyMethod, inputs);

foreach (var (open, pinned, live, workWidth, below, expected) in new[]
{
    (false, true, false, 1500, 150, "Closed|352|0"),
    (true, true, false, 1321, 150, "Bottom|320|150"),
    (true, true, false, 1320, 200, "Bottom|0|163"),
    (true, true, true, 1500, 200, "Bottom|0|163"),
    (true, true, false, 1500, 0, "Floating|352|0"),
    (true, false, false, 1500, 200, "Floating|352|0")
})
    Check($"WorkspaceCardLayout.Plan({open},{pinned},{live},{workWidth},{below})", expected, () =>
    {
        object plan = Call(cards, "Plan", open, pinned, live, workWidth, 1000, 1, 320, 352, 163, below)!;
        return hasNewCardLayout
            ? string.Join("|", new[] { "Placement", "RailWidth", "BottomHeight" }
                .Select(property => cardLayoutType.GetProperty(property)!.GetValue(plan)))
            : string.Join("|", new[] { "kXwHZnLtg2g", "w8QHZVFKdT9", "lT2HZW98oyd" }
                .Select(method => cardLayoutType.GetMethod(method)!.Invoke(plan, null)));
    });

Rectangle workArea = new(-1920, 20, 1920, 1040);
foreach (var (origin, size, expected) in new[]
{
    (new Point(-2000, 1100), new Size(320, 200), new Point(-1920, 860)),
    (new Point(-500, 100), new Size(320, 200), new Point(-500, 100)),
    (new Point(-500, 100), new Size(2000, 1200), new Point(-1920, 20))
})
    Check($"WorkspaceCardLayout.ClampOrigin({origin.X},{origin.Y},{size.Width},{size.Height})",
        $"{expected.X},{expected.Y}", () =>
        {
            Point position = (Point)CardLayout("ClampOrigin", "QkFHZ43G0CQ", origin, size, workArea)!;
            return $"{position.X},{position.Y}";
        });

Rectangle dock = new(-800, 40, 320, 200);
foreach (var (dx, dy, tolerance, expected) in new[]
{
    (0, 0, 0, true), (-20, 20, 20, true), (21, 0, 20, false), (0, -21, 20, false)
})
    Check($"WorkspaceCardLayout.IsNearDock({dx},{dy},{tolerance})", expected,
        () => CardLayout("IsNearDock", "v5LHZeLah6q",
            new Rectangle(dock.X + dx, dock.Y + dy, 120, 60), dock, tolerance));

foreach (var (available, preferredTeam, expected) in new[]
{
    (150, 80, 150), (300, 250, 200), (500, 220, 280), (500, 100, 320)
})
    Check($"WorkspaceCardLayout.ReportHeight({available},{preferredTeam},200,180)", expected,
        () => CardLayout("ReportHeight", "ei2HZi5l1Y4", available, preferredTeam, 200, 180));

if (hasNewCardLayout)
{
    foreach (var (origin, size, expected) in new[]
    {
        (new Point(-1898, 100), new Size(320, 200), new Point(-1920, 82)),
        (new Point(-1899, 25), new Size(320, 200), new Point(-1877, 20)),
        (new Point(-200, 1000), new Size(320, 200), new Point(-320, 860)),
        (new Point(-500, 100), new Size(2000, 1200), workArea.Location)
    })
        Check($"WorkspaceCardLayout.FloatOrigin({origin},{size})", expected,
            () => Call(cards, "FloatOrigin", origin, size, workArea), writeStdout: false);

    foreach (var (delta, threshold, expected) in new[]
    {
        (Point.Empty, 5, false),
        (new Point(-2, 2), 5, false),
        (new Point(-3, 2), 5, true),
        (new Point(0, -6), 5, true)
    })
        Check($"WorkspaceCardLayout.ShouldStartDrag({delta},{threshold})", expected,
            () => Call(cards, "ShouldStartDrag", delta, threshold), writeStdout: false);

    foreach (var (gameWidth, workspace, railWidth, showReport, showTeam, teamHeight, scale,
        report, team, needsScroll) in new[]
    {
        (1000, new Rectangle(0, 40, 1400, 500), 352, true, true, 200, 1f,
            new Rectangle(1001, 40, 352, 266), new Rectangle(1001, 310, 352, 230), false),
        (1000, new Rectangle(0, 40, 1400, 300), 352, true, true, 250, 1f,
            new Rectangle(1001, 40, 352, 200), new Rectangle(1001, 244, 352, 96), true),
        (1000, new Rectangle(0, 40, 1400, 500), 352, false, true, 200, 1f,
            new Rectangle(1001, 40, 352, 420), new Rectangle(1001, 310, 352, 230), false),
        (1000, new Rectangle(0, 40, 1400, 500), 0, true, true, 400, 1.25f,
            new Rectangle(555, 40, 440, 400), new Rectangle(555, 102, 440, 438), false),
        (200, new Rectangle(0, 40, 200, 100), 0, true, false, 120, 1f,
            new Rectangle(0, 40, 200, 100), new Rectangle(0, 40, 200, 100), true),
        (1000, new Rectangle(0, 40, 1400, 500), 352, true, false, 100, 1.5f,
            new Rectangle(1002, 40, 352, 500), new Rectangle(1002, 395, 352, 145), false)
    })
        Check($"WorkspaceCardLayout.Arrange({gameWidth},{workspace},{railWidth},{showReport},{showTeam},{teamHeight},{scale:R})",
            (report, team, needsScroll), () =>
            {
                object arrangement = Call(cards, "Arrange", gameWidth, workspace, railWidth,
                    showReport, showTeam, teamHeight, scale)!;
                Type resultType = arrangement.GetType();
                return ((Rectangle)resultType.GetProperty("Report")!.GetValue(arrangement)!,
                    (Rectangle)resultType.GetProperty("Team")!.GetValue(arrangement)!,
                    (bool)resultType.GetProperty("NeedsTeamScroll")!.GetValue(arrangement)!);
            }, writeStdout: false);
}

foreach (var (pixelWidth, scale, expected) in new[]
{
    (100, 1.5f, "240,1227"),
    (483, 1.5f, "483,633"),
    (484, 1.5f, "483,633"),
    (485, 1.5f, "484,633"),
    (487, 1.5f, "486,633"),
    (488, 1.5f, "488,633"),
    (479, 1f, "479,422"),
    (480, 1f, "480,290")
})
    Check($"LineupGridLayout.ScaledSize({pixelWidth},{scale:R})", expected, () =>
    {
        object grid = Call(layout + "LineupGridLayout", "UvuHvSKus6O", pixelWidth, scale, 0)!;
        Size size = (Size)grid.GetType().GetMethod("YrXHvx9JdJo",
            BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(grid, new object[] { scale })!;
        return $"{size.Width},{size.Height}";
    });

const string windowScale = layout + "WindowScalePolicy";
bool hasWindowScalePolicy = app.GetType(windowScale) is not null;
object? WindowScale(string method, string legacyForm, string legacyMethod, params object?[] inputs) =>
    hasWindowScalePolicy
        ? Call(windowScale, method, inputs)
        : Call("MxClient.UI." + legacyForm, legacyMethod, inputs);

foreach (var (mode, systemDpi, monitorDpi, expected) in new[]
{
    (HighDpiMode.SystemAware, 144, 120.5f, 144f),
    (HighDpiMode.SystemAware, 1, 120.5f, 1f),
    (HighDpiMode.SystemAware, 0, 120.5f, 120.5f),
    (HighDpiMode.SystemAware, -1, 120.5f, 120.5f),
    (HighDpiMode.PerMonitor, 144, 120.5f, 120.5f),
    (HighDpiMode.PerMonitorV2, 144, 120.5f, 120.5f),
    (HighDpiMode.DpiUnaware, 144, 96f, 96f),
    (HighDpiMode.DpiUnawareGdiScaled, 144, 96f, 96f)
})
    Check($"WindowScalePolicy.LayoutDpi({mode},{systemDpi},{monitorDpi:R})", expected,
        () => WindowScale("LayoutDpi", "GameForm", "eb07iyqbCi", mode, systemDpi, monitorDpi));

Size largeWorkArea = new(4096, 3072);
foreach (var (dpiScale, area, percent, expected) in new[]
{
    (0.59f, largeWorkArea, 100, 0.6f),
    (0.6f, largeWorkArea, 100, 0.6f),
    (0.97f, largeWorkArea, 100, 0.97f),
    (MathF.BitIncrement(0.97f), largeWorkArea, 100, 1f),
    (MathF.BitDecrement(1.03f), largeWorkArea, 100, 1f),
    (1.03f, largeWorkArea, 100, 1.03f),
    (0.98f, largeWorkArea, 125, 1.25f),
    (2f, largeWorkArea, 100, 2f),
    (2.5f, largeWorkArea, 125, 2.5f),
    (2f, new Size(975, 1600), 100, 1f),
    (2f, new Size(1920, 812), 100, 1f),
    (2f, new Size(900, 1600), 100, 884f / 959f),
    (2f, new Size(1920, 700), 100, 684f / 795f),
    (2f, Size.Empty, 50, 0.3f)
})
    Check($"WindowScalePolicy.GameScale({dpiScale:R},{area.Width},{area.Height},{percent})", expected,
        () => WindowScale("GameScale", "GameForm", "atD7Fciw5U", dpiScale, area, percent));

foreach (var (dpiScale, area, percent, expected) in new[]
{
    (0.71f, largeWorkArea, 100, 0.72f),
    (0.72f, largeWorkArea, 100, 0.72f),
    (0.98f, largeWorkArea, 100, 0.98f),
    (1.02f, largeWorkArea, 100, 1.02f),
    (2.5f, largeWorkArea, 100, 2.5f),
    (1.5f, new Size(1128, 1500), 125, 1.25f),
    (1.5f, new Size(1920, 600), 100, 552f / 680f),
    (1.5f, new Size(1000, 1500), 100, 952f / 1080f),
    (1.5f, new Size(48, 1500), 100, 1f),
    (1.5f, new Size(49, 1500), 100, 0.72f),
    (1.5f, Size.Empty, 100, 1f),
    (1.5f, new Size(100, 100), 50, 0.36f)
})
    Check($"WindowScalePolicy.LauncherScale({dpiScale:R},{area.Width},{area.Height},{percent})", expected,
        () => WindowScale("LauncherScale", "LauncherForm", "naT9tf7jCN", dpiScale, area, percent));

if (hasWindowScalePolicy)
{
    foreach (var (autoScale, percent, environment, windowOverride, expected) in
        new (bool, int, string?, float, float?)[]
        {
            (false, 125, "1.75", 1.5f, 1.25f),
            (true, 125, "1.75", 1.5f, 1.75f),
            (true, 125, "0.41", 1.5f, 0.5f),
            (true, 125, "2.5", 1.5f, 2f),
            (true, 125, "0.4", 1.5f, 1.5f),
            (true, 125, "invalid", 2.5f, 2f),
            (true, 125, null, MathF.BitIncrement(0.4f), 0.5f),
            (true, 125, null, 0.4f, null)
        })
        Check($"WindowScalePolicy.FixedScale({autoScale},{percent},{environment ?? "<null>"},{windowOverride:R})",
            expected, () => Call(windowScale, "FixedScale", autoScale, percent, environment, windowOverride),
            writeStdout: false);
}

Console.Error.WriteLine($"{checks - failures}/{checks} passed");
return failures == 0 ? 0 : 1;
