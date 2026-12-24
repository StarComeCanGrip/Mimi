using System.IO;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

/// <summary>为当前资料库创建战斗运行时；资料加载失败时返回 null。</summary>
public static class CombatKernel
{
    public static string? FindDataDirectory(string? startDirectory = null)
    {
        string directory = startDirectory == null ? GameData.DefaultDataDirectory : Path.Combine(startDirectory, "data");
        return Directory.Exists(directory) ? directory : null;
    }

    public static CombatRuntime? TryCreate(string? startDirectory = null)
    {
        if (!GameData.Ready)
            GameData.Initialize(startDirectory == null ? null : Path.Combine(startDirectory, "data"));

        CombatCatalog? catalog = GameData.Current;
        return catalog == null ? null : new CombatRuntime(catalog);
    }

    static CombatKernel()
    {
        MainObfuscationRuntime.y9vKDXS2hFZ();
    }
}
