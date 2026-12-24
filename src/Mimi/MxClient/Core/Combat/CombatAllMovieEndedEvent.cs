using System.Runtime.CompilerServices;
using System.Text.Json.Nodes;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class CombatAllMovieEndedEvent : CombatEventArgs
{

	public override string NativeName => "combatAllMovieEnded";

	public uint Flag { get; init; }

	public override JsonObject ToNativeJson()
	{
		return new JsonObject { ["flag"] = Flag };
	}

	public CombatAllMovieEndedEvent()
	{
	}

	static CombatAllMovieEndedEvent()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
