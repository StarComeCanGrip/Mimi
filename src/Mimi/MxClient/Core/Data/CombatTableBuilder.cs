using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;

namespace MxClient.Core.Data;

public static class CombatTableBuilder
{
	private static readonly Regex SkillPattern;

	private static readonly Regex SpiritPattern;

	private static readonly Regex TalentPattern;

	private static readonly Regex WeatherPattern;

	private static readonly Regex ItemPattern;

	private static readonly Regex ItemFieldPattern;

	private static readonly Regex RootElementPattern;

	public static CombatTables Build(IReadOnlyList<string> documents, string? combatConfigXml = null)
	{
		ArgumentNullException.ThrowIfNull(documents, "documents");
		string text = null;
		string text2 = null;
		string text3 = null;
		foreach (string document in documents)
		{
			switch (GetRootElement(document))
			{
			case "SpiritSkillConfig":
				text = document;
				break;
			case "SpiritConfig":
				text2 = document;
				break;
			case "ItemConfig":
				text3 = document;
				break;
			}
		}
		if (text == null)
		{
			throw new InvalidDataException("Angel.config 缺少 spiritSkill_conf");
		}
		if (text2 == null)
		{
			throw new InvalidDataException("Angel.config 缺少 spirit_conf");
		}
		if (text3 == null)
		{
			throw new InvalidDataException("Angel.config 缺少 ItemConfig");
		}
		CodexSkillRow[] P_;
		CombatSkillRow[] skills = ReadSkills(text, out P_);
		CodexTalentRow[] talents = ReadTalents(text);
		CombatSpiritRow[] spirits = ReadSpirits(text2);
		CombatItemRow[] items = ReadItems(text3);
		CombatWeatherRow[] weathers = ReadWeathers(combatConfigXml);
		return new CombatTables(skills, spirits, items, weathers, P_, talents);
	}

	private static CombatSkillRow[] ReadSkills(string xml, out CodexSkillRow[] descriptions)
	{
		List<CombatSkillRow> list = new List<CombatSkillRow>(4096);
		Dictionary<uint, CodexSkillRow> dictionary = new Dictionary<uint, CodexSkillRow>(4096);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(24, StringComparer.Ordinal);
		foreach (Match item in SkillPattern.Matches(xml))
		{
			ReadAttributes(item.Groups[1].Value, dictionary2);
			uint num = GetUInt(dictionary2, "id");
			if (num != 0)
			{
				string name = GetAttribute(dictionary2, "name");
				string text = GetAttribute(dictionary2, "description");
				string description = GetAttribute(dictionary2, "description2");
				list.Add(new CombatSkillRow
				{
					Id = num,
					Name = name,
					Property = GetInt(dictionary2, "property"),
					AttackType = GetInt(dictionary2, "attackType"),
					DamageType = GetInt(dictionary2, "damageType"),
					Power = GetAttribute(dictionary2, "power"),
					PpMax = GetInt(dictionary2, "ppMax"),
					Speed = GetInt(dictionary2, "speed"),
					CatchRate = GetInt(dictionary2, "catchRate"),
					SuperFormId = GetInt(dictionary2, "superFormID"),
					SuperFormSrc = GetAttribute(dictionary2, "superFormSrc"),
					Src = GetAttribute(dictionary2, "src"),
					Description = text,
					Description2 = description
				});
				dictionary[num] = new CodexSkillRow
				{
					Id = num,
					Name = name,
					Description = DecodeDescription(text),
					Description2 = description
				};
			}
		}
		descriptions = dictionary.Values.OrderBy((CodexSkillRow r) => r.Id).ToArray();
		return list.OrderBy((CombatSkillRow r) => r.Id).ToArray();
	}

	private static CodexTalentRow[] ReadTalents(string xml)
	{
		Dictionary<int, CodexTalentRow> dictionary = new Dictionary<int, CodexTalentRow>(140);
		Dictionary<string, string> dictionary2 = new Dictionary<string, string>(8, StringComparer.Ordinal);
		foreach (Match item in TalentPattern.Matches(xml))
		{
			ReadAttributes(item.Groups[1].Value, dictionary2);
			if (dictionary2.TryGetValue("id", out var value) && value.Length != 0)
			{
				int num = ParseInt(value);
				dictionary[num] = new CodexTalentRow
				{
					Id = num,
					Name = GetAttribute(dictionary2, "name"),
					Des = GetAttribute(dictionary2, "des")
				};
			}
		}
		return dictionary.Values.OrderBy((CodexTalentRow r) => r.Id).ToArray();
	}

	private static CombatSpiritRow[] ReadSpirits(string xml)
	{
		List<CombatSpiritRow> list = new List<CombatSpiritRow>(6500);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(40, StringComparer.Ordinal);
		foreach (Match item in SpiritPattern.Matches(xml))
		{
			ReadAttributes(item.Groups[1].Value, dictionary);
			uint num = GetUInt(dictionary, "id");
			if (num != 0)
			{
				int num2 = GetInt(dictionary, "mSpeed");
				if (num2 == 0)
				{
					num2 = 2;
				}
				list.Add(new CombatSpiritRow
				{
					Id = num,
					Name = GetAttribute(dictionary, "name"),
					MType = ((GetAttribute(dictionary, "mType") == "2") ? 2 : 0),
					MtypeXml = GetInt(dictionary, "Mtype"),
					MSpeed = num2,
					MspeedXml = GetInt(dictionary, "mspeed"),
					Catchrate = GetInt(dictionary, "catchrate"),
					Stats = new CombatStats(GetDouble(dictionary, "sm"), GetDouble(dictionary, "wg"), GetDouble(dictionary, "fy"), GetDouble(dictionary, "mg"), GetDouble(dictionary, "mk"), GetDouble(dictionary, "sd")),
					Features = ParseIntList(GetAttribute(dictionary, "features")),
					Group = ParseIntList(GetAttribute(dictionary, "group")),
					Evolution = GetAttribute(dictionary, "evolution"),
					EvolutionFormId = GetInt(dictionary, "EvolutionFormID"),
					Src = GetAttribute(dictionary, "src"),
					IconSrc = GetAttribute(dictionary, "iconSrc"),
					PreviewSrc = GetAttribute(dictionary, "previewSrc"),
					Description = GetAttribute(dictionary, "description"),
					GetForm = GetAttribute(dictionary, "getForm")
				});
			}
		}
		return list.OrderBy((CombatSpiritRow r) => r.Id).ToArray();
	}

	private static CombatItemRow[] ReadItems(string xml)
	{
		List<CombatItemRow> list = new List<CombatItemRow>(7600);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(8, StringComparer.Ordinal);
		foreach (Match item in ItemPattern.Matches(xml))
		{
			ReadItemFields(item.Groups[1].Value, dictionary);
			uint num = ParseUInt(GetItemField(dictionary, "ID"));
			if (num != 0)
			{
				list.Add(new CombatItemRow
				{
					Id = num,
					Name = GetItemField(dictionary, "Name"),
					Price = ParseInt(GetItemField(dictionary, "Price")),
					Desc = GetItemField(dictionary, "Desc"),
					Unique = ParseInt(GetItemField(dictionary, "Unique")),
					Type = (int)(num >> 24),
					SubType = (int)((num >> 16) & 0xF)
				});
			}
		}
		return list.ToArray();
	}

	private static CombatWeatherRow[] ReadWeathers(string? xml)
	{
		if (string.IsNullOrEmpty(xml))
		{
			return Array.Empty<CombatWeatherRow>();
		}
		List<CombatWeatherRow> list = new List<CombatWeatherRow>(32);
		Dictionary<string, string> dictionary = new Dictionary<string, string>(4, StringComparer.Ordinal);
		foreach (Match item in WeatherPattern.Matches(xml))
		{
			ReadAttributes(item.Groups[1].Value, dictionary);
			list.Add(new CombatWeatherRow
			{
				Id = GetInt(dictionary, "id"),
				Tooltip = GetAttribute(dictionary, "tooltip")
			});
		}
		return list.OrderBy((CombatWeatherRow r) => r.Id).ToArray();
	}

	private static string GetRootElement(string xml)
	{
		Match match = RootElementPattern.Match(xml);
		if (!match.Success)
		{
			return "";
		}
		return match.Groups[1].Value;
	}

	private static void ReadAttributes(string text, Dictionary<string, string> attributes)
	{
		attributes.Clear();
		int i = 0;
		while (i < text.Length)
		{
			for (; i < text.Length && (char.IsWhiteSpace(text[i]) || text[i] == '/'); i++)
			{
			}
			if (i >= text.Length)
			{
				break;
			}
			int num = i;
			for (; i < text.Length && text[i] != '=' && !char.IsWhiteSpace(text[i]); i++)
			{
			}
			int num2 = i;
			for (; i < text.Length && char.IsWhiteSpace(text[i]); i++)
			{
			}
			if (i < text.Length && text[i] == '=')
			{
				for (i++; i < text.Length && char.IsWhiteSpace(text[i]); i++)
				{
				}
				if (i < text.Length && text[i] == '"')
				{
					i++;
					int num3 = i;
					for (; i < text.Length && text[i] != '"'; i++)
					{
					}
					int num4 = i;
					if (i < text.Length)
					{
						i++;
					}
					if (num2 > num)
					{
						attributes[text.Substring(num, num2 - num)] = text.Substring(num3, num4 - num3);
					}
					continue;
				}
				break;
			}
			break;
		}
	}

	private static void ReadItemFields(string xml, Dictionary<string, string> fields)
	{
		fields.Clear();
		foreach (Match item in ItemFieldPattern.Matches(xml))
		{
			fields[item.Groups[1].Value] = item.Groups[2].Value;
		}
	}

	private static string GetAttribute(Dictionary<string, string> attributes, string name)
	{
		if (!attributes.TryGetValue(name, out var value))
		{
			return "";
		}
		return value;
	}

	private static string GetItemField(Dictionary<string, string> fields, string name)
	{
		if (!fields.TryGetValue(name, out var value))
		{
			return "";
		}
		if (value.StartsWith("<![CDATA[", StringComparison.Ordinal))
		{
			value = value.Substring(9);
		}
		if (value.EndsWith("]]>", StringComparison.Ordinal))
		{
			value = value.Substring(0, value.Length - 3);
		}
		return value.Trim();
	}

	private static uint GetUInt(Dictionary<string, string> attributes, string name)
	{
		return ParseUInt(GetAttribute(attributes, name));
	}

	private static int GetInt(Dictionary<string, string> attributes, string name)
	{
		return ParseInt(GetAttribute(attributes, name));
	}

	private static double GetDouble(Dictionary<string, string> attributes, string name)
	{
		return ParseDouble(GetAttribute(attributes, name));
	}

	private static uint ParseUInt(string text)
	{
		if (text.Length != 0)
		{
			if (!uint.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
			{
				return 0u;
			}
			return result;
		}
		return 0u;
	}

	private static int ParseInt(string text)
	{
		if (text.Length == 0)
		{
			return 0;
		}
		if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result))
		{
			return 0;
		}
		return result;
	}

	private static double ParseDouble(string text)
	{
		if (text.Length == 0)
		{
			return 0.0;
		}
		if (!double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			return 0.0;
		}
		return result;
	}

	private static int[] ParseIntList(string text)
	{
		if (text.Length == 0)
		{
			return Array.Empty<int>();
		}
		string[] array = text.Split(',');
		int[] array2 = new int[array.Length];
		int num = 0;
		string[] array3 = array;
		foreach (string part in array3)
		{
			if (part.Length != 0)
			{
				array2[num++] = ParseInt(part);
			}
		}
		if (num != array2.Length)
		{
			Array.Resize(ref array2, num);
		}
		return array2;
	}

	private static string DecodeDescription(string text)
	{
		if (text.IndexOf('&') < 0)
		{
			return text;
		}
		return text.Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&");
	}

	static CombatTableBuilder()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		SkillPattern = new Regex("<SpiritSkillDes\\b([^>]*)>", RegexOptions.Compiled | RegexOptions.CultureInvariant);
		SpiritPattern = new Regex("<SpiritDes\\b([^>]*)>", RegexOptions.Compiled | RegexOptions.CultureInvariant);
		TalentPattern = new Regex("<talentDes\\b([^>]*)>", RegexOptions.Compiled | RegexOptions.CultureInvariant);
		WeatherPattern = new Regex("<Weather\\b([^>]*)>", RegexOptions.Compiled | RegexOptions.CultureInvariant);
		ItemPattern = new Regex("<Item>([\\s\\S]*?)</Item>", RegexOptions.Compiled | RegexOptions.CultureInvariant);
		ItemFieldPattern = new Regex("<([A-Za-z_][\\w.-]*)>([\\s\\S]*?)</\\1>", RegexOptions.Compiled | RegexOptions.CultureInvariant);
		RootElementPattern = new Regex("<([A-Za-z_][\\w.:-]*)\\b", RegexOptions.Compiled | RegexOptions.CultureInvariant);
	}
}
