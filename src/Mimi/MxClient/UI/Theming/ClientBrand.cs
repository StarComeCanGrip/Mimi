using System;
using System.Drawing;
using System.IO;
using MxClient.Core;

namespace MxClient.UI.Theming;

internal static class ClientBrand
{
    // These immutable images are shared by all windows for the process lifetime.
    private static readonly Lazy<Icon> FrogIcon = new(() => ReadIcon("MilkDragon", 32));
    private static readonly Lazy<Icon> MikuIcon = new(() => ReadIcon("HatsuneMiku", 32));
    private static readonly Lazy<Bitmap> FrogTitle = new(() => ReadBitmap("MilkDragon", 16));
    private static readonly Lazy<Bitmap> MikuTitle = new(() => ReadBitmap("HatsuneMiku", 16));
    private static readonly Lazy<Icon> KobeIcon = new(() => ReadIcon("Kobe", 32));
    private static readonly Lazy<Bitmap> KobeTitle = new(() => ReadBitmap("Kobe", 16));
    private static readonly Lazy<Icon> DreamGalaxyIcon = new(() => ReadIcon("DreamGalaxy", 32));
    private static readonly Lazy<Bitmap> DreamGalaxyTitle = new(() => ReadBitmap("DreamGalaxy", 16));

    internal static string Name => ShortName + "微端";
    internal static string ShortName => ClientSkinPalette.ActiveBuiltInTheme switch
    {
        BuiltInTheme.HatsuneMiku => "初音未来",
        BuiltInTheme.Kobe => "科比",
        BuiltInTheme.DreamGalaxy => "挽梦坠星河",
        _ => "奶龙"
    };
    internal static Icon WindowIcon => ClientSkinPalette.ActiveBuiltInTheme switch
    {
        BuiltInTheme.HatsuneMiku => MikuIcon.Value,
        BuiltInTheme.Kobe => KobeIcon.Value,
        BuiltInTheme.DreamGalaxy => DreamGalaxyIcon.Value,
        _ => FrogIcon.Value
    };
    internal static Bitmap TitleIcon => ClientSkinPalette.ActiveBuiltInTheme switch
    {
        BuiltInTheme.HatsuneMiku => MikuTitle.Value,
        BuiltInTheme.Kobe => KobeTitle.Value,
        BuiltInTheme.DreamGalaxy => DreamGalaxyTitle.Value,
        _ => FrogTitle.Value
    };

    internal static Bitmap CreateSettingsAvatar()
    {
        if (ClientSkinPalette.IsMiku) return ReadBitmap("HatsuneMiku", 96);
        if (ClientSkinPalette.ActiveBuiltInTheme == BuiltInTheme.Kobe) return ReadBitmap("Kobe", 96);
        if (ClientSkinPalette.ActiveBuiltInTheme == BuiltInTheme.DreamGalaxy) return ReadBitmap("DreamGalaxy", 96);
        using var stream = OpenResource("SettingsAvatar.png");
        using var bitmap = new Bitmap(stream);
        return new Bitmap(bitmap);
    }

    private static Bitmap ReadBitmap(string brand, int size)
    {
        using var icon = ReadIcon(brand, size);
        return icon.ToBitmap();
    }

    private static Icon ReadIcon(string brand, int size)
    {
        using var stream = OpenResource(brand + ".ico");
        return new Icon(stream, size, size);
    }

    private static Stream OpenResource(string name) =>
        typeof(ClientBrand).Assembly.GetManifestResourceStream("Mimi.Branding." + name)
        ?? throw new InvalidOperationException("缺少主题图标资源：" + name);
}
