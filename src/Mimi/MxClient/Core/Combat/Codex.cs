using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.Json.Serialization;
using MxClient.Core.Data;

namespace MxClient.Core.Combat;

public static class Codex
{
    public sealed record SkillInfo(string Name, string Desc, string Desc2 = "");
    public sealed record TalentInfo(string Name, string Des);

    private sealed record SkillText(
        [property: JsonPropertyName("name")] string? Name,
        [property: JsonPropertyName("desc")] string? Description,
        [property: JsonPropertyName("desc2")] string? Extra);

    private sealed record TalentText(
        [property: JsonPropertyName("name")] string? Name,
        [property: JsonPropertyName("des")] string? Description);

    internal sealed record Descriptions(
        IReadOnlyDictionary<string, SkillInfo> Skills,
        IReadOnlyDictionary<string, TalentInfo> Talents);

    public static int SkillCount => GameData.Descriptions.Skills.Count;
    public static int TalentCount => GameData.Descriptions.Talents.Count;

    public static void Load(string dataDir) => GameData.ReplaceDescriptions(Read(dataDir));

    internal static Descriptions Read(string dataDir)
    {
        var skills = GameDataFiles.Read<Dictionary<string, SkillText>>(dataDir, "skill_desc.json");
        var talents = GameDataFiles.Read<Dictionary<string, TalentText>>(dataDir, "talents.json");
        return new Descriptions(
            skills.ToDictionary(pair => pair.Key, pair => new SkillInfo(pair.Value.Name ?? "",
                pair.Value.Description ?? "", pair.Value.Extra ?? "")),
            talents.ToDictionary(pair => pair.Key, pair => new TalentInfo(pair.Value.Name ?? "", pair.Value.Description ?? "")));
    }

    public static SkillInfo? SkillDesc(uint id) =>
        GameData.Descriptions.Skills.GetValueOrDefault(id.ToString(CultureInfo.InvariantCulture));

    public static TalentInfo? TalentDesc(ushort id) =>
        GameData.Descriptions.Talents.GetValueOrDefault(id.ToString(CultureInfo.InvariantCulture));
}
