using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Data;

public sealed class CombatItemRow
{

	public uint Id { get; init; }

	public string Name { get; init; }

	public int Price { get; init; }

	public string Desc { get; init; }

	public int Unique { get; init; }

	public int Type { get; init; }

	public int SubType { get; init; }

	public CombatItemRow()
	{
		this.Name = "";
		this.Desc = "";
	}

	static CombatItemRow()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
