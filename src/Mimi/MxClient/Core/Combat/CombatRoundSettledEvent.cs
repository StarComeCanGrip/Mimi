using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class CombatRoundSettledEvent : CombatEventArgs
{

	public override string NativeName => "combatRoundSettled";

	public required FightResult Result { get; init; }

	public required CombatModel Model { get; init; }

	public override JsonObject ToNativeJson()
	{
		return CombatJson.Round(Result, Model);
	}

	public CombatRoundSettledEvent()
	{
	}

	static CombatRoundSettledEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
