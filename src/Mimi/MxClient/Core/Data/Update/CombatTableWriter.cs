using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using Mimi.Deobfuscation;


namespace MxClient.Core.Data.Update;

public static class CombatTableWriter
{
	public const string CombatItemsFile = "combat_items.json";

	public const string SkillsFile = "spirit_skills.json";

	public const string SpiritsFile = "spirits.json";

	public const string ItemsFile = "items.json";

	public const string WeathersFile = "weathers.json";

	public const string SkillDescFile = "skill_desc.json";

	public const string TalentsFile = "talents.json";

	public static readonly IReadOnlyList<string> FileNames;

	private static readonly JsonWriterOptions WriterOptions;

	public static void Write(CombatTables tables, string directory)
	{
		ArgumentNullException.ThrowIfNull(tables, "tables");
		ArgumentException.ThrowIfNullOrWhiteSpace(directory, "directory");
		Directory.CreateDirectory(directory);
		WriteRows(Path.Combine(directory, "spirit_skills.json"), tables.Skills, WriteSkill);
		WriteRows(Path.Combine(directory, "spirits.json"), tables.Spirits, WriteSpirit);
		WriteRows(Path.Combine(directory, "items.json"), tables.Items, WriteItem);
		WriteRows(Path.Combine(directory, "weathers.json"), tables.Weathers, WriteWeather);
		WriteSkillDescriptions(Path.Combine(directory, "skill_desc.json"), tables.SkillDescriptions);
		WriteTalents(Path.Combine(directory, "talents.json"), tables.Talents);
        WriteRows(Path.Combine(directory, CombatItemsFile), tables.Items.Where(item => item.Type == 1).ToArray(),
            (writer, item) =>
            {
                WriteItem(writer, item);
                writer.WriteString("subTypeName", item.SubType switch
                {
                    1 => "HP", 2 => "PP", 3 => "RESTORE", 4 => "CATCH", 6 => "EXP",
                    7 => "PERCENTAGE_EXP", 8 => "ABSOLUTELY_CATCH", 9 => "REFRESH_TALENT",
                    10 => "LEARN_SKILL", 11 => "ABSOLUTE_PERCENTAGE_EXP", 12 => "STRIVE",
                    13 => "STRIVE_REFRESH", _ => ""
                });
            });
	}

	private static void WriteRows<TRow>(string path, IReadOnlyList<TRow> rows, Action<Utf8JsonWriter, TRow> writeRow)
	{
		using FileStream utf8Json = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 65536);
		using Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(utf8Json, WriterOptions);
		utf8JsonWriter.WriteStartArray();
		foreach (TRow item in rows)
		{
			utf8JsonWriter.WriteStartObject();
			writeRow(utf8JsonWriter, item);
			utf8JsonWriter.WriteEndObject();
		}
		utf8JsonWriter.WriteEndArray();
		utf8JsonWriter.Flush();
	}

	private static void WriteSkill(Utf8JsonWriter writer, CombatSkillRow skill)
	{
		writer.WriteNumber("id", skill.Id);
		writer.WriteString("name", skill.Name);
		writer.WriteNumber("property", skill.Property);
		writer.WriteNumber("attackType", skill.AttackType);
		writer.WriteNumber("damageType", skill.DamageType);
		writer.WriteString("power", skill.Power);
		writer.WriteNumber("ppMax", skill.PpMax);
		writer.WriteNumber("speed", skill.Speed);
		writer.WriteNumber("catchRate", skill.CatchRate);
		writer.WriteNumber("superFormID", skill.SuperFormId);
		writer.WriteString("superFormSrc", skill.SuperFormSrc);
		writer.WriteString("src", skill.Src);
		writer.WriteString("description", skill.Description);
		writer.WriteString("description2", skill.Description2);
	}

	private static void WriteSpirit(Utf8JsonWriter writer, CombatSpiritRow spirit)
	{
		writer.WriteNumber("id", spirit.Id);
		writer.WriteString("name", spirit.Name);
		writer.WriteNumber("mType", spirit.MType);
		writer.WriteNumber("mtypeXml", spirit.MtypeXml);
		writer.WriteNumber("mSpeed", spirit.MSpeed);
		writer.WriteNumber("mspeedXml", spirit.MspeedXml);
		writer.WriteNumber("catchrate", spirit.Catchrate);
		writer.WriteStartObject("stats");
		WriteStat(writer, "hp", spirit.Stats.Hp);
		WriteStat(writer, "atk", spirit.Stats.Atk);
		WriteStat(writer, "def", spirit.Stats.Def);
		WriteStat(writer, "ma", spirit.Stats.Ma);
		WriteStat(writer, "md", spirit.Stats.Md);
		WriteStat(writer, "spd", spirit.Stats.Spd);
		writer.WriteEndObject();
		WriteIntArray(writer, "features", spirit.Features);
		WriteIntArray(writer, "group", spirit.Group);
		writer.WriteString("evolution", spirit.Evolution);
		writer.WriteNumber("evolutionFormID", spirit.EvolutionFormId);
		writer.WriteString("src", spirit.Src);
		writer.WriteString("iconSrc", spirit.IconSrc);
		writer.WriteString("previewSrc", spirit.PreviewSrc);
		writer.WriteString("description", spirit.Description);
		writer.WriteString("getForm", spirit.GetForm);
	}

	private static void WriteItem(Utf8JsonWriter writer, CombatItemRow item)
	{
		writer.WriteNumber("id", item.Id);
		writer.WriteString("name", item.Name);
		writer.WriteNumber("price", item.Price);
		writer.WriteString("desc", item.Desc);
		writer.WriteNumber("unique", item.Unique);
		writer.WriteNumber("type", item.Type);
		writer.WriteNumber("subType", item.SubType);
	}

	private static void WriteWeather(Utf8JsonWriter writer, CombatWeatherRow weather)
	{
		writer.WriteNumber("id", weather.Id);
		writer.WriteString("tooltip", weather.Tooltip);
	}

	private static void WriteSkillDescriptions(string path, IReadOnlyList<CodexSkillRow> descriptions)
	{
		Dictionary<uint, CodexSkillRow> dictionary = new Dictionary<uint, CodexSkillRow>();
		foreach (CodexSkillRow item in descriptions)
		{
			dictionary[item.Id] = item;
		}
		using FileStream utf8Json = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 65536);
		using Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(utf8Json, WriterOptions);
		utf8JsonWriter.WriteStartObject();
		foreach (var (num3, codexSkillRow2) in dictionary)
		{
			utf8JsonWriter.WriteStartObject(num3.ToString(CultureInfo.InvariantCulture));
			utf8JsonWriter.WriteString("name", codexSkillRow2.Name);
			utf8JsonWriter.WriteString("desc", codexSkillRow2.Description);
			utf8JsonWriter.WriteString("desc2", codexSkillRow2.Description2);
			utf8JsonWriter.WriteEndObject();
		}
		utf8JsonWriter.WriteEndObject();
		utf8JsonWriter.Flush();
	}

	private static void WriteTalents(string path, IReadOnlyList<CodexTalentRow> talents)
	{
		Dictionary<int, CodexTalentRow> dictionary = new Dictionary<int, CodexTalentRow>();
		foreach (CodexTalentRow item in talents)
		{
			dictionary[item.Id] = item;
		}
		using FileStream utf8Json = new FileStream(path, FileMode.Create, FileAccess.Write, FileShare.None, 65536);
		using Utf8JsonWriter utf8JsonWriter = new Utf8JsonWriter(utf8Json, WriterOptions);
		utf8JsonWriter.WriteStartObject();
		foreach (KeyValuePair<int, CodexTalentRow> item2 in dictionary)
		{
			var (num3, codexTalentRow2) = (KeyValuePair<int, CodexTalentRow>)(item2);
			utf8JsonWriter.WriteStartObject(num3.ToString(CultureInfo.InvariantCulture));
			utf8JsonWriter.WriteString("name", codexTalentRow2.Name);
			utf8JsonWriter.WriteString("des", codexTalentRow2.Des);
			utf8JsonWriter.WriteEndObject();
		}
		utf8JsonWriter.WriteEndObject();
		utf8JsonWriter.Flush();
	}

	private static void WriteIntArray(Utf8JsonWriter writer, string name, IReadOnlyList<int> values)
	{
		writer.WriteStartArray(name);
		foreach (int item in values)
		{
			writer.WriteNumberValue(item);
		}
		writer.WriteEndArray();
	}

	private static void WriteStat(Utf8JsonWriter writer, string name, double value)
	{
		if (double.IsFinite(value))
		{
			double num2 = Math.Round(value);
			if (Math.Abs(value - num2) < 1E-09 && num2 >= -9.223372036854776E+18)
			{
				if (num2 <= 9.223372036854776E+18)
				{
					writer.WriteNumber(name, (long)num2);
					return;
				}
			}
			writer.WriteNumber(name, value);
		}
		else
		{
			writer.WriteNumber(name, 0);
		}
	}

	static CombatTableWriter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		FileNames = new string[6] { "spirit_skills.json", "spirits.json", "items.json", "weathers.json", "skill_desc.json", "talents.json" };
		JsonWriterOptions jsonWriterOptions = default(JsonWriterOptions);
		jsonWriterOptions.Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping;
		jsonWriterOptions.Indented = false;
		WriterOptions = jsonWriterOptions;
	}
}
