using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Mimi.Deobfuscation;


namespace MxClient.Core.Data.Update;

public sealed class ManifestCounts
{

	[JsonPropertyName("skills")]
	public int Skills { get; set; }

	[JsonPropertyName("skillIds")]
	public int SkillIds { get; set; }

	[JsonPropertyName("spirits")]
	public int Spirits { get; set; }

	[JsonPropertyName("spiritIds")]
	public int SpiritIds { get; set; }

	[JsonPropertyName("items")]
	public int Items { get; set; }

	[JsonPropertyName("combatItems")]
	public int CombatItems { get; set; }

	[JsonPropertyName("weathers")]
	public int Weathers { get; set; }

	[JsonPropertyName("skillDesc")]
	public int SkillDesc { get; set; }

	[JsonPropertyName("talents")]
	public int Talents { get; set; }

	[JsonIgnore]
	public bool IsEmpty
	{
		get
		{
			if (Skills == 0 && SkillIds == 0 && Spirits == 0 && SpiritIds == 0 && Items == 0)
			{
				if (Weathers == 0 && SkillDesc == 0)
				{
					return Talents == 0;
				}
			}
			return false;
		}
	}

	public static ManifestCounts FromTables(CombatTables tables)
	{
		ArgumentNullException.ThrowIfNull(tables, "tables");
		HashSet<uint> hashSet = new HashSet<uint>();
		foreach (CombatSkillRow skill in tables.Skills)
		{
			hashSet.Add(skill.Id);
		}
		HashSet<uint> hashSet2 = new HashSet<uint>();
		foreach (CombatSpiritRow spirit in tables.Spirits)
		{
			hashSet2.Add(spirit.Id);
		}
		HashSet<uint> hashSet3 = new HashSet<uint>();
		foreach (CodexSkillRow skillDescription in tables.SkillDescriptions)
		{
			hashSet3.Add(skillDescription.Id);
		}
		HashSet<int> hashSet4 = new HashSet<int>();
		foreach (CodexTalentRow talent in tables.Talents)
		{
			hashSet4.Add(talent.Id);
		}
		return new ManifestCounts
		{
			Skills = tables.SkillRows,
			SkillIds = hashSet.Count,
			Spirits = tables.SpiritRows,
			SpiritIds = hashSet2.Count,
			Items = tables.ItemRows,
            CombatItems = tables.Items.Count(item => item.Type == 1),
			Weathers = tables.WeatherRows,
			SkillDesc = hashSet3.Count,
			Talents = hashSet4.Count
		};
	}

	public bool SameAs(ManifestCounts other)
	{
		ArgumentNullException.ThrowIfNull(other, "other");
		if (Skills == other.Skills && SkillIds == other.SkillIds && Spirits == other.Spirits && SpiritIds == other.SpiritIds && Items == other.Items && Weathers == other.Weathers && SkillDesc == other.SkillDesc)
		{
			return Talents == other.Talents;
		}
		return false;
	}

	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(60, 8);
		defaultInterpolatedStringHandler.AppendLiteral("skills=");
		defaultInterpolatedStringHandler.AppendFormatted(Skills);
		defaultInterpolatedStringHandler.AppendLiteral("/");
		defaultInterpolatedStringHandler.AppendFormatted(SkillIds);
		defaultInterpolatedStringHandler.AppendLiteral(", spirits=");
		defaultInterpolatedStringHandler.AppendFormatted(Spirits);
		defaultInterpolatedStringHandler.AppendLiteral("/");
		defaultInterpolatedStringHandler.AppendFormatted(SpiritIds);
		defaultInterpolatedStringHandler.AppendLiteral(", items=");
		defaultInterpolatedStringHandler.AppendFormatted(Items);
		defaultInterpolatedStringHandler.AppendLiteral(", ");
		defaultInterpolatedStringHandler.AppendLiteral("weathers=");
		defaultInterpolatedStringHandler.AppendFormatted(Weathers);
		defaultInterpolatedStringHandler.AppendLiteral(", skillDesc=");
		defaultInterpolatedStringHandler.AppendFormatted(SkillDesc);
		defaultInterpolatedStringHandler.AppendLiteral(", talents=");
		defaultInterpolatedStringHandler.AppendFormatted(Talents);
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	public ManifestCounts()
	{
	}

	static ManifestCounts()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
