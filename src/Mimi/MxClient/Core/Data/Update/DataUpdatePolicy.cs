using System;

namespace MxClient.Core.Data.Update;

public static class DataUpdatePolicy
{
    public const double MaxDropRatio = 0.2;

    public static string? Check(ManifestCounts fresh, ManifestCounts? baseline, int weatherRows, int requiredWeatherRows = 26)
    {
        ArgumentNullException.ThrowIfNull(fresh);
        if (fresh.Skills == 0) return "技能表为空";
        if (fresh.Spirits == 0) return "精灵表为空";
        if (fresh.Items == 0) return "道具表为空";
        if (fresh.SkillDesc == 0) return "技能描述表为空";
        if (fresh.Talents == 0) return "天赋表为空";
        if (weatherRows != requiredWeatherRows) return $"天气表 {weatherRows} 条，应为 {requiredWeatherRows}";
        if (fresh.Weathers != requiredWeatherRows) return $"天气表计数 {fresh.Weathers}，应为 {requiredWeatherRows}";
        if (baseline == null) return null;
        foreach (var (name, current, previous) in new[]
        {
            ("技能", fresh.Skills, baseline.Skills), ("技能 id", fresh.SkillIds, baseline.SkillIds),
            ("精灵", fresh.Spirits, baseline.Spirits), ("精灵 id", fresh.SpiritIds, baseline.SpiritIds),
            ("道具", fresh.Items, baseline.Items), ("技能描述", fresh.SkillDesc, baseline.SkillDesc),
            ("天赋", fresh.Talents, baseline.Talents)
        })
            if (previous > 0 && current < previous * (1 - MaxDropRatio))
                return $"{name} {current:N0} 条，较当前 {previous:N0} 条下降超过 20%";
        return null;
    }
}
