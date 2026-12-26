using System;

namespace MxClient.Core.Combat;

/// <summary>天气资料：从 weathers.json 读取。</summary>
public sealed class CombatWeather
{
    public int Id { get; init; }
    public string Tooltip { get; init; }

    internal static string DescribeField(BattleSnapshot snapshot, CombatCatalog? catalog)
    {
        if (!snapshot.InBattle) return "";
        var weather = snapshot.State.Weather;
        if (weather.DisplayId == 0) return "";
        string? name = catalog?.Weather(weather.DisplayId)?.Tooltip.Split('：', ':')[0].Trim();
        if (string.IsNullOrEmpty(name))
            name = $"场地#{weather.DisplayId}";
        return $"{name} · 剩{weather.Remaining}回合";
    }

    public CombatWeather()
    {
        Tooltip = "";
    }
}
