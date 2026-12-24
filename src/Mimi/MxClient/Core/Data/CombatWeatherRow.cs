using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Data;

public sealed class CombatWeatherRow
{

	public int Id { get; init; }

	public string Tooltip { get; init; }

	public CombatWeatherRow()
	{
		this.Tooltip = "";
	}

	static CombatWeatherRow()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
