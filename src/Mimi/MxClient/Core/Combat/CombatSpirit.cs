using System;
using Mimi.Deobfuscation;
using MxClient.Core.Data;

namespace MxClient.Core.Combat;

/// <summary>宠物资料：保留数据文件字段名，避免破坏既有 JSON 格式。</summary>
public sealed class CombatSpirit
{
    public uint Id { get; init; }
    public string Name { get; init; }
    public int MType { get; init; }
    public int MtypeXml { get; init; }
    public int MSpeed { get; init; }
    public int MspeedXml { get; init; }
    public int Catchrate { get; init; }
    public string Description { get; init; }
    public string IconSrc { get; init; }
    public CombatStats Stats { get; init; }
    public int[] Features { get; init; }

    public int Element => Features.Length == 0 ? 0 : Features[0];

    public CombatSpirit()
    {
        Name = "";
        Description = "";
        IconSrc = "";
        Stats = CombatStats.Zero;
        Features = Array.Empty<int>();
    }

    static CombatSpirit()
    {
        MainObfuscationRuntime.y9vKDXS2hFZ();
    }
}
