using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class CombatResourceLoadedEvent : CombatEventArgs
{

	public override string NativeName => "combatResourceLoaded";

	public required ResLoadedAck Ack { get; init; }

	public override JsonObject ToNativeJson()
	{
		return new JsonObject
		{
			["code"] = Ack.Code.Code,
			["message"] = Ack.Code.Message
		};
	}

	public CombatResourceLoadedEvent()
	{
	}

	static CombatResourceLoadedEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
