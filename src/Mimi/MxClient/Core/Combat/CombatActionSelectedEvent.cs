using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;


namespace MxClient.Core.Combat;

public sealed class CombatActionSelectedEvent : CombatEventArgs
{

	public override string NativeName => "combatActionSelected";

	public required FightAck Ack { get; init; }

	public override JsonObject ToNativeJson()
	{
		return new JsonObject
		{
			["reqType"] = Ack.ReqType,
			["spiritIndex"] = Ack.SpiritIndex,
			["skillIndex"] = Ack.SkillIndex,
			["ppLeft"] = Ack.PpLeft
		};
	}

	public CombatActionSelectedEvent()
	{
	}
}
