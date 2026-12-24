using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Data;

public sealed class CombatTables
{

	public IReadOnlyList<CombatSkillRow> Skills { get; }

	public IReadOnlyList<CombatSpiritRow> Spirits { get; }

	public IReadOnlyList<CombatItemRow> Items { get; }

	public IReadOnlyList<CombatWeatherRow> Weathers { get; }

	public IReadOnlyList<CodexSkillRow> SkillDescriptions { get; }

	public IReadOnlyList<CodexTalentRow> Talents { get; }

	public int SkillRows => Skills.Count;

	public int SpiritRows => Spirits.Count;

	public int ItemRows => Items.Count;

	public int WeatherRows => Weathers.Count;

	public int SkillDescriptionRows => SkillDescriptions.Count;

	public int TalentRows => Talents.Count;

	internal CombatTables(IReadOnlyList<CombatSkillRow> skills, IReadOnlyList<CombatSpiritRow> spirits, IReadOnlyList<CombatItemRow> items, IReadOnlyList<CombatWeatherRow> weathers, IReadOnlyList<CodexSkillRow> skillDescriptions, IReadOnlyList<CodexTalentRow> talents)
	{
		this.Skills = skills;
		this.Spirits = spirits;
		this.Items = items;
		this.Weathers = weathers;
		this.SkillDescriptions = skillDescriptions;
		this.Talents = talents;
	}

	static CombatTables()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
