using System;

namespace MxClient.Core.Combat.Recovered;

internal sealed record BattleMarkDefinition(string Key, string Name, BattleDisplayCategory Category, string Search)
{
	public string SourcePet => BattleMarkCatalog.GetSourcePetName(Key);

	internal string? TargetLabel => Category != BattleDisplayCategory.Counters ? null : Key switch
	{
		"fire_dance" or "earth_hatred" or "garbled_code" or "reincarnation_circle" or "guardian_target" or
		"xuanwu_reversal" or "purple_dust" or "qingfu" or "crystal_electron" or "firelight_target" or "milk_confusion" => "敌",
		"pandora_shadow" => "友",
		"dance" => "敌／友",
		"phoenix_link" => "敌／友／自",
		"war_illusion" => "敌／自",
		_ => BattleSummaryCatalog.V5aHI6dS89g(Key) switch { "enemy" => "敌", "ally" => "友", _ => null }
	};

	public override string ToString()
	{
		if (Category == BattleDisplayCategory.OriginalIcons)
			return Name + "  ·  " + BattleMarkGroupCatalog.GetMarkGroupName(Key);
		string suffix = "·" + SourcePet;
		string name = Name.EndsWith(suffix, StringComparison.Ordinal) ? Name[..^suffix.Length].TrimEnd() : Name;
		return TargetLabel is { } target ? $"[{target}]{name}·{SourcePet}" : $"{name}  ·  {SourcePet}";
	}
}
