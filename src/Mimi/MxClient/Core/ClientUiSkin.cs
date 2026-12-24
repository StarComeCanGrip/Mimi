using System;
using System.Globalization;
using System.Linq;
using System.Text.Json.Serialization;

namespace MxClient.Core;

public enum BuiltInTheme { MilkDragon, HatsuneMiku, Kobe, DreamGalaxy }

[JsonUnmappedMemberHandling(JsonUnmappedMemberHandling.Disallow)]
public sealed record ClientUiSkin
{
    public const string WorkspaceLayout = "card-workspace";

    // These defaults also apply to older imported skins with omitted properties.
    public string Name { get; init; } = "奶龙微端 · 凝光";
    public string Style { get; init; } = "liquid-glass";
    public string Accent { get; init; } = "#2563EB";
    public string Background { get; init; } = "#EAF0F8";
    public string Panel { get; init; } = "#F4F7FC";
    public string Card { get; init; } = "#FAFCFF";
    public string Selected { get; init; } = "#E4EEFF";
    public string Text { get; init; } = "#17243B";
    public string Muted { get; init; } = "#53647E";
    public string Edge { get; init; } = "#C4D1E4";
    public int Radius { get; init; } = 8;
    public int MotionMs { get; init; } = 140;
    public bool ReducedMotion { get; init; }

    internal static readonly ClientUiSkin MilkDragonLight = new()
    {
        Name = "奶龙微端", ReducedMotion = true, Background = "#FFF2CB", Panel = "#FFF8E8", Card = "#FFFDF6",
        Selected = "#FFDC87", Accent = "#895414", Text = "#382715", Muted = "#695235", Edge = "#DABA75"
    };

    internal static readonly ClientUiSkin MilkDragonDark = new()
    {
        Name = "奶龙微端", ReducedMotion = true, Background = "#291E15", Panel = "#38291B", Card = "#443222",
        Selected = "#604422", Accent = "#FFD06C", Text = "#FFF3D8", Muted = "#E2CCA5", Edge = "#967648"
    };

    internal static readonly ClientUiSkin MikuLight = new()
    {
        Name = "初音未来", Background = "#DCF4F0", Panel = "#EFFAF8", Card = "#FAFFFE",
        Selected = "#AAE6DC", Accent = "#006F68", Text = "#143332", Muted = "#365551", Edge = "#62AFA6",
        ReducedMotion = true
    };

    internal static readonly ClientUiSkin MikuDark = new()
    {
        Name = "初音未来", Background = "#132428", Panel = "#1B3237", Card = "#223C41",
        Selected = "#24514F", Accent = "#65E5CF", Text = "#E8FFFA", Muted = "#ADD2CB", Edge = "#568E89",
        ReducedMotion = true
    };

    internal static readonly ClientUiSkin KobeLight = new()
    {
        Name = "科比", Background = "#FDB927", Panel = "#FFD15C", Card = "#FFE49A",
        Selected = "#F8B323", Accent = "#552583", Text = "#2D1743", Muted = "#513360", Edge = "#784B96",
        ReducedMotion = true
    };

    internal static readonly ClientUiSkin KobeDark = new()
    {
        Name = "科比", Background = "#C89325", Panel = "#D8A332", Card = "#E2B446",
        Selected = "#F0BE4B", Accent = "#452065", Text = "#24152F", Muted = "#35213F", Edge = "#67417D",
        ReducedMotion = true
    };

    internal static readonly ClientUiSkin DreamGalaxyLight = new()
    {
        Name = "挽梦坠星河", Background = "#E8EAF9", Panel = "#F1F1FD", Card = "#FCFAFF",
        Selected = "#D8D5F5", Accent = "#6450A5", Text = "#252542", Muted = "#4E4C73", Edge = "#9B9DCD",
        ReducedMotion = true
    };

    internal static readonly ClientUiSkin DreamGalaxyDark = new()
    {
        Name = "挽梦坠星河", Background = "#14182F", Panel = "#1E2442", Card = "#292E50",
        Selected = "#3C3D68", Accent = "#BDB0FF", Text = "#F2F1FF", Muted = "#C5C6E5", Edge = "#797FB6",
        ReducedMotion = true
    };

    public bool IsValid()
    {
        if (Style != "liquid-glass" || Name is not { Length: >= 1 and <= 48 } || Name.Any(char.IsControl)
            || Radius is < 4 or > 12 || MotionMs is < 0 or > 240)
            return false;

        string[] surfaces = [Background, Panel, Card, Selected];
        if (!surfaces.All(IsRgbColor) || !IsRgbColor(Accent) || !IsRgbColor(Edge)
            || !IsRgbColor(Text) || !IsRgbColor(Muted))
            return false;

        double text = RelativeLuminance(Text);
        double muted = RelativeLuminance(Muted);
        return surfaces.Select(RelativeLuminance).All(surface =>
            ContrastRatio(text, surface) >= 4.5 && ContrastRatio(muted, surface) >= 4.5);
    }

    private static bool IsRgbColor(string? value) =>
        value is { Length: 7 } && value[0] == '#' && value.AsSpan(1).IndexOfAnyExcept("0123456789abcdefABCDEF") < 0;

    private static double ContrastRatio(double first, double second) =>
        (Math.Max(first, second) + 0.05) / (Math.Min(first, second) + 0.05);

    private static double RelativeLuminance(string hex)
    {
        double LinearChannel(int offset)
        {
            double channel = byte.Parse(hex.AsSpan(offset, 2), NumberStyles.HexNumber, CultureInfo.InvariantCulture) / 255.0;
            return channel <= 0.04045 ? channel / 12.92 : Math.Pow((channel + 0.055) / 1.055, 2.4);
        }

        return 0.2126 * LinearChannel(1) + 0.7152 * LinearChannel(3) + 0.0722 * LinearChannel(5);
    }
}
