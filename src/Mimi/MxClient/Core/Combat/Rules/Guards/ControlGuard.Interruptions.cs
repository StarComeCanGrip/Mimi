using System.Collections.Generic;

namespace MxClient.Core.Combat;

public static partial class ControlGuard
{
	public static HashSet<uint> InterruptedOwners(BattleState state, FightResult result)
	{
		var interrupted = new HashSet<uint>();
		var active = new Dictionary<uint, int>
		{
			[state.MyUin] = state.MyActiveIndex,
			[state.RivalUin] = state.RivalActiveIndex
		};
		var health = new Dictionary<(uint Owner, int Index), int>();
		foreach (var spirit in state.MySpirits)
			if (spirit.Id != 0) health[(state.MyUin, spirit.Index)] = spirit.Hp;
		foreach (var spirit in state.RivalSpirits)
			if (spirit.Id != 0) health[(state.RivalUin, spirit.Index)] = spirit.Hp;

		foreach (var block in result.Blocks)
		{
			if (block.Value is not AttackResInfo action) continue;
			UpdateActive(state.MyUin, action);
			UpdateActive(state.RivalUin, action);
			foreach (var effect in action.AttackAffects)
			{
				if (effect.HpVar.HitTimes > 0 || (!effect.IsPp && effect.HpVar.HpV != 0))
					ObserveHealth(effect.Id, effect.Index, effect.HpVar.HpLeft);
				if (!effect.HasAllHp || effect.AllSpiritsHp.Count < 6) continue;
				for (int slot = 0; slot < effect.AllSpiritsHp.Count; slot++)
					ObserveHealth(effect.Id, slot + 1, effect.AllSpiritsHp[slot]);
			}
		}
		return interrupted;

		void UpdateActive(uint owner, AttackResInfo action)
		{
			int next;
			if (action.OffenseId == owner && action.SkillType == 2 && action.SkillId is >= 1 and <= 6) next = (int)action.SkillId;
			else if (action.OffenseId == owner && action.OffenseIndex > 0) next = action.OffenseIndex;
			else if (action.DefenseId == owner && action.DefenseIndex > 0) next = action.DefenseIndex;
			else return;
			if (health.ContainsKey((owner, next))) active[owner] = next;
		}

		void ObserveHealth(uint owner, int index, int remaining)
		{
			if (!active.TryGetValue(owner, out int current)) return;
			if (index == current && remaining == 0 && health.GetValueOrDefault((owner, index)) > 0)
			{
				interrupted.Add(state.MyUin);
				interrupted.Add(state.RivalUin);
			}
			health[(owner, index)] = remaining;
		}
	}
}
