using System;

namespace MxClient.Core.Behavior;

public static class TheaterPolicy
{
    public const long OfficialScene = 10682369L;

    public static long Resolve(int mode, double theaterScene, long officialScene = OfficialScene)
    {
        if (mode == 1)
            return 0;
        if (mode != 2)
            return officialScene > 0 ? officialScene : OfficialScene;

        double scene = Math.Round(theaterScene);
        return scene is > 0 and <= int.MaxValue ? (long)scene : 0;
    }

    public static string Name(int mode) => mode switch
    {
        1 => "就地",
        2 => "自选",
        _ => "默认"
    };

    public static int QualityIndex(int defaultQuality) => defaultQuality switch
    {
        0 => 0,
        3 or 4 => 2,
        _ => 1
    };

    public static int QualityValue(int comboIndex) => comboIndex switch
    {
        0 => 0,
        2 => 3,
        _ => 2
    };

    public static int FlashQuality(int defaultQuality) => QualityIndex(defaultQuality);

    public static string FlashQuality2(int index) => index switch
    {
        0 => "low",
        1 => "medium",
        _ => "high"
    };

    public static string BattleQuality2(string normal, bool inBattle, bool lowerInBattle) =>
        inBattle && lowerInBattle && normal == "high" ? "medium" : normal;

    public static int FlashQualityLegacy(int index) => index > 0 ? 1 : 0;

    public static string QualityName(int flashQuality) => flashQuality switch
    {
        0 => "Low",
        2 => "High",
        3 => "Best",
        _ => "Medium"
    };

    public static int FlashScaleMode(int scale) => scale == 0 ? 0 : 1;
}
