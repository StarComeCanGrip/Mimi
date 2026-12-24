using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class CombatStartedEvent : CombatEventArgs
{

	public override string NativeName => "combatStarted";

	public required StartResponse Start { get; init; }

	public override JsonObject ToNativeJson()
	{
		return new JsonObject
		{
			["combatType"] = Start.CombatType,
			["canCombat"] = Start.CanCombat,
			["selfInfo"] = CombatJson.ObjInfo(Start.MyInfo),
			["rivalInfo"] = CombatJson.ObjInfo(Start.RivalInfo)
		};
	}

	public CombatStartedEvent()
	{
	}

	static CombatStartedEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
