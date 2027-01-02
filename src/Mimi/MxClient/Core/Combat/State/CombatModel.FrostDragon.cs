using System.Linq;
using MxClient.Core.Combat.Rules;

namespace MxClient.Core.Combat;

public sealed partial class CombatModel
{
	private void ApplyFrostDragonResources(AttackResInfo attack, SpiritState attacker, bool mine, CombatCatalog? catalog)
	{
		if (attack.SkillType != 1 || attack.OffenseIndex != State.ActiveIndexOf(mine)) return;
		var skill = catalog?.Skill(attack.SkillId);
		bool power = attack.SkillId is FrostDragonRules.Mirror or FrostDragonRules.Mountain or FrostDragonRules.Tide ||
			(IsPowerSkill?.Invoke(attack.SkillId) ?? skill?.PowerValue > 0);
		if (power && skill?.Property == 6 && catalog?.Spirit(attacker.Id)?.Features.Contains(6) == true)
			FrostDragonRules.ChargeBench(State.SpiritsOf(mine), attacker);
		if (attacker.Id == FrostDragonRules.Species)
			FrostDragonRules.ApplySkill(State, attack, attacker, mine, power, catalog);
	}
}
