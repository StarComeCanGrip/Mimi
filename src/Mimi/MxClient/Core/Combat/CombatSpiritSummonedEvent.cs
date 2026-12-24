using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class CombatSpiritSummonedEvent : CombatEventArgs
{

	public override string NativeName => "combatSpiritSummoned";

	public required ReplaceSpirit Spirit { get; init; }

	public override JsonObject ToNativeJson()
	{
		JsonArray jsonArray = new JsonArray();
		foreach (BuffInfo buffVar in Spirit.BuffVars)
		{
			jsonArray.Add(new JsonObject
			{
				["id"] = buffVar.Id,
				["buffType"] = buffVar.BuffType,
				["cause"] = buffVar.Cause
			});
		}
		return new JsonObject
		{
			["uin"] = Spirit.Id,
			["id"] = Spirit.Id,
			["type"] = Spirit.Type,
			["oldIndex"] = Spirit.OldIndex,
			["newIndex"] = Spirit.NewIndex,
			["canCombat"] = Spirit.CanCombat,
			["buffs"] = jsonArray
		};
	}

	static CombatSpiritSummonedEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
