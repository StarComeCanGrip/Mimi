using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

/// <summary>道具资料：从 items.json 读取。</summary>
public sealed class CombatItem
{
    public uint Id { get; init; }
    public string Name { get; init; }
    public int Type { get; init; }
    public int SubType { get; init; }
    public string? SubTypeName { get; init; }
    public string Desc { get; init; }

    public CombatItem()
    {
        Name = "";
        Desc = "";
    }

    static CombatItem()
    {
        MainObfuscationRuntime.y9vKDXS2hFZ();
    }
}
