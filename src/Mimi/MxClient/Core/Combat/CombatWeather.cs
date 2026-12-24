using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

/// <summary>天气资料：从 weathers.json 读取。</summary>
public sealed class CombatWeather
{
    public int Id { get; init; }
    public string Tooltip { get; init; }

    internal static string DescribeField(BattleSnapshot snapshot, CombatCatalog? catalog)
    {
        var state = snapshot.State;
        if (!snapshot.InBattle || state.WeatherLeft <= 0 || state.WeatherId == 100)
            return "";
        string? name = catalog?.Weather(state.WeatherId)?.Tooltip.Split('：', ':')[0].Trim();
        if (string.IsNullOrEmpty(name))
            name = $"场地#{state.WeatherId}";
        return $"{name} · 剩{state.WeatherLeft}回合";
    }

    public CombatWeather()
    {
        Tooltip = "";
    }

    static CombatWeather()
    {
        MainObfuscationRuntime.y9vKDXS2hFZ();
    }
}
