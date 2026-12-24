using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Data;

public sealed class CombatSkillRow
{

	public uint Id { get; init; }

	public string Name { get; init; }

	public int Property { get; init; }

	public int AttackType { get; init; }

	public int DamageType { get; init; }

	public string Power { get; init; }

	public int PpMax { get; init; }

	public int Speed { get; init; }

	public int CatchRate { get; init; }

	public int SuperFormId { get; init; }

	public string SuperFormSrc { get; init; }

	public string Src { get; init; }

	public string Description { get; init; }

	public string Description2 { get; init; }

	public CombatSkillRow()
	{
		this.Name = "";
		this.Power = "";
		this.SuperFormSrc = "";
		this.Src = "";
		this.Description = "";
		this.Description2 = "";
	}

	static CombatSkillRow()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
