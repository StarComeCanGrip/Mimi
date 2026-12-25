using System.Runtime.CompilerServices;


namespace MxClient.Core.Data;

public sealed class CombatWeatherRow
{

	public int Id { get; init; }

	public string Tooltip { get; init; }

	public CombatWeatherRow()
	{
		this.Tooltip = "";
	}
}
