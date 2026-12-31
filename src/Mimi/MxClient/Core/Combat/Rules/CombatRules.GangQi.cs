using System.Collections.Generic;
using System.Linq;
using System.Text;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed partial class CombatRules
{
	private readonly Dictionary<(bool Mine, int Index), int> _gangReserve = new();
	private readonly Dictionary<(bool Mine, int Index), int> _gangMarks = new();
	private readonly Dictionary<(bool Mine, int Index), int> _gangCaps = new();
	private readonly HashSet<(bool Mine, int Owner, int Target)> _gangProgress = new();
	private readonly HashSet<uint> _gangActors = new();
	private readonly HashSet<(bool Mine, int Index)> _revivalsSeen = new();
	private readonly Dictionary<AttackResInfo, int> _qiYunDurations = new();
	private uint? _gangRound;
	private bool _gangHistoryComplete;

	private void ResetGangQi()
	{
		_gangReserve.Clear();
		_gangMarks.Clear();
		_gangCaps.Clear();
		_gangProgress.Clear();
		_gangActors.Clear();
		_revivalsSeen.Clear();
		_qiYunDurations.Clear();
		_gangRound = null;
		_gangHistoryComplete = false;
	}

	private void BeginGangQi()
	{
		SeedReserve(true);
		SeedReserve(false);
		_gangHistoryComplete = true;

		void SeedReserve(bool mine)
		{
			foreach (var spirit in Team(mine))
			{
				if (BloodRules.HasAwakenedTalent(spirit, 78) || BloodRules.HasAwakenedTalent(spirit, 79))
					_gangReserve[(mine, spirit.Index)] = 6;
			}
		}
	}

	public string GangQiLabel(bool mine, int index)
	{
		int count = _gangMarks.GetValueOrDefault((mine, index));
		return count > 0 ? GangQiPolicy.Label(count, _gangCaps.GetValueOrDefault((mine, index), 2)) : "";
	}

	public int FoeGangB(bool casterMine)
	{
		int total = 0;
		foreach (var (key, count) in _gangMarks)
		{
			if (key.Mine != casterMine) total += count;
		}
		return total;
	}

	internal int? QiYunDuration(AttackResInfo action) => _qiYunDurations.TryGetValue(action, out int turns) ? turns : null;

	private void ClearGangProgress(bool mine, int index) =>
		_gangProgress.RemoveWhere(key => key.Mine == mine && key.Owner == index);

	public void ObserveGangQiRound(FightResult res, CombatCatalog? cat)
	{
		_qiYunDurations.Clear();
		if (res.Round < _gangRound) return;
		if (_gangRound != res.Round)
		{
			if (res.Round > _gangRound.GetValueOrDefault() + 1) _gangHistoryComplete = false;
			_gangRound = res.Round;
			_gangActors.Clear();
		}
		if (_gangReserve.Count == 0 && !res.Blocks.Any(block => block.Value is AttackResInfo { SkillId: QiYunSkill })) return;

		int myActive = _model.MyActiveIndex;
		int rivalActive = _model.RivalActiveIndex;
		var health = new Dictionary<(bool Mine, int Index), ushort>();
		foreach (var spirit in _model.MySpirits) health[(true, spirit.Index)] = spirit.Hp;
		foreach (var spirit in _model.RivalSpirits) health[(false, spirit.Index)] = spirit.Hp;

		foreach (var block in res.Blocks)
		{
			if (block.Value is BuffAffect buff)
			{
				ObserveBuff(buff);
				if (buff.Other != null) ObserveBuff(buff.Other);
				continue;
			}
			if (block.Value is not AttackResInfo action) continue;
			bool known = TrySide(action.OffenseId, out bool mine);
			if (known && action.SkillType == 2 && action.SkillId is >= 1 and <= 6)
			{
				ChangeActive(mine, (int)action.SkillId);
			}
			else if (known && action.SkillType == 1)
			{
				ChangeActive(true, _model.pgCgvcQMYPb(action, _model.MyUin, myActive));
				ChangeActive(false, _model.pgCgvcQMYPb(action, _model.RivalUin, rivalActive));
			}

			bool qiYun = known && action.SkillType == 1 && action.SkillId == QiYunSkill;
			if (qiYun && _gangHistoryComplete && (res.Round == 1 || mine || !_model.RivalSpirits.Any(spirit => spirit.Id == 3172 && spirit.TalentId == 0)))
				_qiYunDurations.TryAdd(action, GangQiPolicy.QiYunLength(FoeGangB(mine)));

			bool firstAction = known && action.SkillType is >= 1 and <= 4 &&
				(!qiYun || !Continuations.nCWgw2FZXrQ(action, res.Round)) && _gangActors.Add(action.OffenseId);
			var caster = (mine, (int)action.OffenseIndex);
			var target = (!mine, (int)action.DefenseIndex);
			bool eligible = known && action.DefenseId == Owner(!mine) && health.GetValueOrDefault(target) > 0 && _gangReserve.ContainsKey(caster);
			if (firstAction && eligible && action.SkillType == 1) ApplyGangMark(mine, action, cat);

			bool lethal = eligible && action.SkillId != 0 && action.SkillType is 1 or 5 && action.AttackAffects.Any(effect =>
				effect.Id == action.DefenseId && effect.Index == action.DefenseIndex && IsLethal(effect));
			bool revived = ObserveGangHealth(action.AttackAffects, target, health);
			if (lethal && (health[target] == 0 || revived) && _gangMarks.Remove(target, out int returned))
			{
				_gangReserve[caster] += returned;
				_gangCaps.Remove(target);
			}
		}

		void ChangeActive(bool mine, int next)
		{
			ref int current = ref mine ? ref myActive : ref rivalActive;
			if (next == current || BattleState.Find(Team(mine), next) is not { Id: > 0 }) return;
			ClearGangProgress(mine, current);
			current = next;
		}

		void ObserveBuff(BuffAffect buff)
		{
			if (TrySide(buff.Id, out bool mine) && (buff.HpVar.HitTimes > 0 || buff.HpVar.HpLeft > 0))
				health[(mine, buff.Index)] = buff.HpVar.HpLeft;
		}
	}

	private static bool IsLethal(AttackAffect effect) => effect.HpVar is { HpV: < 0, HpLeft: 0 } &&
		(effect.HpVar.HitTimes > 0 || !effect.IsPp);

	private static bool HasHpChange(AttackAffect effect) => effect.HpVar.HitTimes > 0 || (!effect.IsPp && effect.HpVar.HpV != 0);

	private bool ObserveGangHealth(List<AttackAffect> effects, (bool Mine, int Index) target, Dictionary<(bool, int), ushort> health)
	{
		bool revived = false;
		for (int position = 0; position < effects.Count; position++)
		{
			var effect = effects[position];
			if (!TrySide(effect.Id, out bool mine)) continue;
			var key = (mine, (int)effect.Index);
			if (!health.TryGetValue(key, out ushort previous)) continue;
			if (previous > 0 && IsLethal(effect) && !_revivalsSeen.Contains(key) &&
				BattleState.Find(Team(mine), effect.Index) is { Id: 3219 } spirit &&
				BloodRules.HasAwakenedTalent(spirit, 91) && HasRevivalEvidence(effects, position))
			{
				_revivalsSeen.Add(key);
				revived |= key == target;
			}
			var change = effect.HpVar;
			if (HasHpChange(effect) && (!_model.DedupDeath || previous != 0 || change.HitTimes == 0 || change.HpV > 0))
				health[key] = change.HpLeft;
			if (effect.HasAllHp && effect.AllSpiritsHp.Count >= 6)
			{
				for (int slot = 0; slot < 6; slot++) health[(mine, slot + 1)] = effect.AllSpiritsHp[slot];
			}
		}
		return revived;
	}

	private static bool HasRevivalEvidence(List<AttackAffect> effects, int start)
	{
		var lethal = effects[start];
		bool healedFromZero = false;
		for (int position = start + 1; position < effects.Count; position++)
		{
			var effect = effects[position];
			if (effect.Id != lethal.Id || effect.Index != lethal.Index) continue;
			if (HasHpChange(effect))
			{
				var change = effect.HpVar;
				if (healedFromZero || change.HpV <= 0 || change.HpLeft != change.HpV) return false;
				healedFromZero = true;
			}
			if (healedFromZero && effect.BuffVars.Any(buff => buff is { Id: 10, BuffType: 1, Cause: 1 })) return true;
		}
		return false;
	}

	private void ApplyGangMark(bool mine, AttackResInfo action, CombatCatalog? catalog)
	{
		var skill = catalog?.Skill(action.SkillId);
		if (skill == null || (skill.DamageType == 3 && action.SkillId != QiYunSkill)) return;
		var attacker = BattleState.Find(Team(mine), action.OffenseIndex);
		var defender = BattleState.Find(Team(!mine), action.DefenseIndex);
		if (attacker == null || defender == null) return;
		var elements = catalog.Spirit(defender.Id)?.Features;
		var pair = (mine, (int)action.OffenseIndex, (int)action.DefenseIndex);
		if (!GangQiPolicy.SameElement(skill.Property, elements is { Length: > 0 } ? elements[0] : 0) &&
			!GangQiPolicy.SameElement(skill.Property, elements is { Length: > 1 } ? elements[1] : 0) && !_gangProgress.Remove(pair))
		{
			_gangProgress.Add(pair);
			return;
		}
		var caster = (mine, (int)action.OffenseIndex);
		var target = (!mine, (int)action.DefenseIndex);
		int cap = GangQiPolicy.CapForTalent(attacker.TalentId);
		int marks = _gangMarks.GetValueOrDefault(target);
		if (!GangQiPolicy.CanApply(_gangReserve[caster], marks, cap)) return;
		_gangReserve[caster]--;
		_gangMarks[target] = marks + 1;
		_gangCaps[target] = cap;
	}

	public void RefreshGang(CombatCatalog? cat)
	{
		RefreshGangSide(true, cat);
		RefreshGangSide(false, cat);
	}

	private void RefreshGangSide(bool mine, CombatCatalog? catalog)
	{
		var opponent = BattleState.Find(Team(!mine), ActiveIndex(!mine));
		int total = FoeGangB(mine);
		foreach (var spirit in Team(mine))
		{
			var key = (mine, spirit.Index);
			spirit.GangB = _gangMarks.GetValueOrDefault(key);
			spirit.GangCap = _gangCaps.GetValueOrDefault(key, 2);
			spirit.GangA = _gangReserve.GetValueOrDefault(key, -1);
			spirit.GangTip = "";
			if (spirit.GangA < 0) continue;
			int reserve = spirit.GangA;
			int cap = GangQiPolicy.CapForTalent(spirit.TalentId);
			var tip = new StringBuilder();
			tip.Append($"剩余罡气：{reserve} 层\n罡气·{(cap == 1 ? "寸劲" : "彻甲")}\n");
			tip.Append($"对手全体标记B {total}（单只上限 {cap}）\n精力回复 +{reserve * 5}%｜护盾上限 {reserve * 7}% 最大精力");
			if (opponent != null)
			{
				int marks = _gangMarks.GetValueOrDefault((!mine, opponent.Index));
				int progress = _gangProgress.Contains((mine, spirit.Index, opponent.Index)) ? 1 : 0;
				string name = catalog?.Spirit(opponent.Id)?.Name ?? $"#{opponent.Id}";
				tip.Append($"\n当前对手 {name}：B={marks}/{cap}，累计 {progress}/2 次");
				if (marks > 0) tip.Append($"\n威力技能 +{marks * 50}% 伤害、免疫异常 1 回合、无视双攻双防强化");
				if (cap == 2 && marks >= 2) tip.Append("\n彻甲：对手已满 2 层 → 威力技能后回复 40 精力，对手打不出克制 / 抵抗伤害");
			}
			spirit.GangTip = tip.ToString();
		}
	}
}
