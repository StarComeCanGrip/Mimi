using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using Mimi.Deobfuscation;
using MxClient.Core.Data;

namespace MxClient.Core.Combat;

/// <summary>按游戏 ID 索引宠物、技能、道具和天气；不包含战斗状态或联网操作。</summary>
public sealed class CombatCatalog
{
    private static readonly JsonSerializerOptions JsonOptions;
    private readonly Dictionary<uint, CombatSkill> _skills = new();
    private readonly Dictionary<uint, CombatSpirit> _spirits = new();
    private readonly Dictionary<uint, CombatItem> _items = new();
    private readonly Dictionary<int, CombatWeather> _weathers = new();

    public IEnumerable<CombatSkill> AllSkills => _skills.Values;
    public IEnumerable<CombatSpirit> AllSpirits => _spirits.Values;
    public int SkillCount => _skills.Count;
    public int SpiritCount => _spirits.Count;
    public int ItemCount => _items.Count;
    public int WeatherCount => _weathers.Count;
    public int SkillRows { get; private set; }
    public int SpiritRows { get; private set; }

    private CombatCatalog() { }

    internal static CombatCatalog FromTables(CombatTables tables)
    {
        ArgumentNullException.ThrowIfNull(tables, "tables");
        return FromRows(tables.Skills, tables.Spirits, tables.Items, tables.Weathers);
    }

    internal static CombatCatalog FromRows(IReadOnlyList<CombatSkillRow> skills, IReadOnlyList<CombatSpiritRow> spirits, IReadOnlyList<CombatItemRow> items, IReadOnlyList<CombatWeatherRow> weathers)
    {
        ArgumentNullException.ThrowIfNull(skills, "skills");
        ArgumentNullException.ThrowIfNull(spirits, "spirits");
        ArgumentNullException.ThrowIfNull(items, "items");
        ArgumentNullException.ThrowIfNull(weathers, "weathers");
        CombatCatalog catalog = new CombatCatalog
        {
            SkillRows = skills.Count,
            SpiritRows = spirits.Count
        };
        foreach (CombatSkillRow skill in skills)
        {
            catalog._skills[skill.Id] = new CombatSkill
            {
                Id = skill.Id,
                Name = skill.Name,
                Property = skill.Property,
                AttackType = skill.AttackType,
                DamageType = skill.DamageType,
                Power = skill.Power,
                PpMax = skill.PpMax,
                Speed = skill.Speed,
                CatchRate = skill.CatchRate,
                SuperFormId = skill.SuperFormId,
                Src = skill.Src,
                Description = skill.Description
            };
        }
        foreach (CombatSpiritRow spirit in spirits)
        {
            catalog._spirits[spirit.Id] = new CombatSpirit
            {
                Id = spirit.Id,
                Name = spirit.Name,
                MType = spirit.MType,
                MtypeXml = spirit.MtypeXml,
                MSpeed = spirit.MSpeed,
                MspeedXml = spirit.MspeedXml,
                Catchrate = spirit.Catchrate,
                Description = spirit.Description,
                IconSrc = spirit.IconSrc,
                Stats = spirit.Stats,
                Features = (int[])spirit.Features.Clone()
            };
        }
        foreach (CombatItemRow item in items)
        {
            catalog._items[item.Id] = new CombatItem
            {
                Id = item.Id,
                Name = item.Name,
                Type = item.Type,
                SubType = item.SubType,
                Desc = item.Desc
            };
        }
        foreach (CombatWeatherRow weather in weathers)
        {
            catalog._weathers[weather.Id] = new CombatWeather
            {
                Id = weather.Id,
                Tooltip = weather.Tooltip
            };
        }
        return catalog;
    }

    public static CombatCatalog Load(string dataDirectory)
    {
        var catalog = new CombatCatalog();
        // 原始表可能包含重复 ID：保留原先“后一条覆盖前一条”的规则和原始行数。
        catalog.SkillRows = ReadRows<CombatSkill>(dataDirectory, "spirit_skills.json", skill => catalog._skills[skill.Id] = skill);
        catalog.SpiritRows = ReadRows<CombatSpirit>(dataDirectory, "spirits.json", spirit => catalog._spirits[spirit.Id] = spirit);
        ReadRows<CombatItem>(dataDirectory, "items.json", item => catalog._items[item.Id] = item);
        ReadRows<CombatWeather>(dataDirectory, "weathers.json", weather => catalog._weathers[weather.Id] = weather);
        return catalog;
    }

    private static int ReadRows<T>(string directory, string fileName, Action<T> addRow)
    {
        var rows = GameDataFiles.Read<List<T>>(directory, fileName, JsonOptions);
        foreach (T row in rows)
            addRow(row);
        return rows.Count;
    }

    public CombatSkill? Skill(uint id) => _skills.GetValueOrDefault(id);
    public CombatSpirit? Spirit(uint id) => _spirits.GetValueOrDefault(id);
    public CombatItem? Item(uint id) => _items.GetValueOrDefault(id);
    public CombatWeather? Weather(int id) => _weathers.GetValueOrDefault(id);

    static CombatCatalog()
    {
        MainObfuscationRuntime.y9vKDXS2hFZ();
        JsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            NumberHandling = JsonNumberHandling.AllowReadingFromString
        };
    }
}
