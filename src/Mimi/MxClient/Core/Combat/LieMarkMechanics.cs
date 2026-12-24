using System;
using System.Collections.Generic;
using System.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class LieMarkMechanics
{
	private readonly record struct Pet(uint Uin, byte Index);

	private sealed class MarkCandidateState
	{
		public HashSet<int> Layers = [0];
		public bool MaskObserved;
		public int[] LastDramaPpLoss = [];
	}

	private sealed class MarkRoundObservation
	{
		public required int[] OpeningLayers;
		public bool UsedFirstSkill;
		public uint FirstSkill;
		public bool PuppetHit;
		public bool DramaHit;
	}

	private readonly CombatModel _model;

	public const uint Species = 3306u;

	public const uint Mask = 3665u;

	public const uint Words = 3666u;

	public const uint Drama = 3667u;

	public const uint Puppet = 3668u;

	private readonly Dictionary<Pet, MarkCandidateState> _marks;

	private readonly Dictionary<Pet, MarkRoundObservation> _observations;

	private readonly Dictionary<uint, (byte Index, uint Skill, byte Type)> _firstActions;

	private readonly Dictionary<uint, byte> _activeSlots;

	private readonly Dictionary<Pet, uint> _lastExitRound;

	private readonly HashSet<(uint, byte, uint, byte)> _seenActions;

	private uint _round;

	private bool _started;

	private CombatCatalog? _catalog;

	public LieMarkMechanics(CombatModel model)
	{
		_model = model;
		_marks = new Dictionary<Pet, MarkCandidateState>();
		_observations = new Dictionary<Pet, MarkRoundObservation>();
		_firstActions = new Dictionary<uint, (byte, uint, byte)>();
		_activeSlots = new Dictionary<uint, byte>();
		_lastExitRound = new Dictionary<Pet, uint>();
		_seenActions = new HashSet<(uint, byte, uint, byte)>();
	}

	private bool IsCombatant(uint owner) => owner != 0 && (owner == _model.MyUin || owner == _model.RivalUin);

	private SpiritState? FindPet(Pet pet) => IsCombatant(pet.Uin)
		? BattleState.Find(pet.Uin == _model.MyUin ? _model.MySpirits : _model.RivalSpirits, pet.Index) : null;

	private MarkCandidateState? GetMarkState(Pet pet)
	{
		var spirit = FindPet(pet);
		if (spirit == null || (spirit.Id != Species && !spirit.SkillIds.Contains((ushort)Mask) && !spirit.SkillIds.Contains((ushort)Drama)))
			return null;
		if (!_marks.TryGetValue(pet, out var marks))
			_marks[pet] = marks = new MarkCandidateState();
		return marks;
	}

	public void Reset()
	{
		_marks.Clear();
		_observations.Clear();
		_firstActions.Clear();
		_activeSlots.Clear();
		_lastExitRound.Clear();
		_seenActions.Clear();
		_round = 0u;
		_started = false;
		foreach (SpiritState item in _model.MySpirits.Concat(_model.RivalSpirits))
		{
			item.TalentDisplayMarks.Remove("lies/self");
		}
	}

	public void Begin()
	{
		_started = true;
		_activeSlots[_model.MyUin] = (byte)_model.MyActiveIndex;
		_activeSlots[_model.RivalUin] = (byte)_model.RivalActiveIndex;
		foreach (var member in _model.MySpirits) GetMarkState(new Pet(_model.MyUin, (byte)member.Index));
		foreach (var member in _model.RivalSpirits) GetMarkState(new Pet(_model.RivalUin, (byte)member.Index));
		RefreshMarks();
	}

	private void ObserveActiveSlot(uint owner, byte index, uint round, bool explicitSwitch = false)
	{
		if (!IsCombatant(owner) || index is < 1 or > 6) return;
		var pet = new Pet(owner, index);
		if (FindPet(pet) is not { Id: > 0 }) return;
		byte previous = _activeSlots.GetValueOrDefault(owner);
		if (previous == index || (!explicitSwitch && round != 0 && _lastExitRound.GetValueOrDefault(pet) >= round)) return;
		_lastExitRound.Remove(pet);
		if (previous > 0)
		{
			var outgoing = new Pet(owner, previous);
			_lastExitRound[outgoing] = round;
			_observations.Remove(outgoing);
		}
		_activeSlots[owner] = index;
		GetMarkState(pet);
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		if (!_started)
		{
			Begin();
		}
		ObserveActiveSlot(cs.Id, cs.NewIndex, Math.Max(_round, _model.Round) + 1, explicitSwitch: true);
		RefreshMarks();
	}

	public void ObserveRound(FightResult result, CombatCatalog? catalog, Action<string>? trace = null)
	{
		if (!_started)
		{
			Begin();
		}
		if (_marks.Count == 0 || result.Round < _round || result.Round < _model.Round)
		{
			return;
		}
		_catalog = catalog ?? _catalog;
		if (result.Round != _round)
		{
			_round = result.Round;
			_observations.Clear();
			_firstActions.Clear();
			_seenActions.Clear();
		}
		foreach (var action in result.Blocks.Select(block => block.Value).OfType<AttackResInfo>())
			ObserveAction(action, result.Round);
		foreach (var (pet, observation) in _observations)
		{
			if (_activeSlots.GetValueOrDefault(pet.Uin) != pet.Index || !_marks.TryGetValue(pet, out var marks)) continue;
			var spirit = FindPet(pet);
			if (spirit == null) continue;
			bool hasMask = marks.MaskObserved || spirit.SkillIds.Contains((ushort)Mask);
			bool maskUnknown = !hasMask && pet.Uin != _model.MyUin && spirit.SkillIds.Contains((ushort)0);
			bool demonSkill = observation.UsedFirstSkill && IsDemonSkill(observation.FirstSkill);
			bool? sameType = observation.DramaHit ? DramaMatchesOpponentSkill(pet) : null;

			// 同一回合可以分批到包。每次从回合初的候选层数重算，避免重复叠层。
			var layers = new HashSet<int>();
			foreach (int opening in observation.OpeningLayers)
			{
				int afterPuppet = observation.PuppetHit && opening >= 8 ? 0 : opening;
				if (!hasMask || !demonSkill) AddDramaLayers(afterPuppet);
				if ((hasMask || maskUnknown) && demonSkill) AddDramaLayers(Math.Min(10, afterPuppet + 2));
			}
			void AddDramaLayers(int beforeDrama)
			{
				if (!observation.DramaHit) { layers.Add(beforeDrama); return; }
				if (sameType != false) layers.Add(Math.Min(10, beforeDrama + 2));
				if (sameType != true) layers.Add(Math.Max(0, beforeDrama - 1));
			}

			marks.Layers = layers;
			if (observation.DramaHit)
				marks.LastDramaPpLoss = layers.Select(DramaPpLoss).Distinct().Order().ToArray();
			trace?.Invoke($"lies round={result.Round} index={pet.Index} layers={string.Join('/', layers.Order())}");
		}
		RefreshMarks();
	}

	private void ObserveAction(AttackResInfo action, uint round)
	{
		if (!IsCombatant(action.OffenseId)) return;
		var pet = new Pet(action.OffenseId, action.OffenseIndex);
		var move = (pet.Index, action.SkillId, action.SkillType);
		if (action.SkillType is >= 1 and <= 4)
		{
			_firstActions.TryAdd(pet.Uin, move);
			if (_seenActions.Add((pet.Uin, pet.Index, action.SkillId, action.SkillType)))
			{
				if (action.SkillType == 2 && action.SkillId is >= 1 and <= 6)
					ObserveActiveSlot(pet.Uin, (byte)action.SkillId, round, explicitSwitch: true);
				else
					ObserveActiveSlot(pet.Uin, pet.Index, round);
				ObserveActiveSlot(action.DefenseId, action.DefenseIndex, round);
			}
		}
		if (_activeSlots.GetValueOrDefault(pet.Uin) != pet.Index || GetMarkState(pet) is not { } marks) return;
		bool hasOutcome = action.IsMiss || action.IsHurt || action.AttackAffects.Any(effect => !effect.IsPp || effect.HpVar.HitTimes > 0);
		if (action.SkillId == Mask && ((hasOutcome && action.SkillType == 1) || action.SkillType == 5))
			marks.MaskObserved = true;
		if (!_observations.TryGetValue(pet, out var observation))
			_observations[pet] = observation = new MarkRoundObservation { OpeningLayers = marks.Layers.ToArray() };
		if (action.SkillType == 1 && hasOutcome && _firstActions.GetValueOrDefault(pet.Uin) == move)
		{
			observation.UsedFirstSkill = true;
			observation.FirstSkill = action.SkillId;
			if (action.SkillId == Puppet && !action.IsMiss) observation.PuppetHit = true;
		}
		if (action.SkillId == Drama && hasOutcome && !action.IsMiss &&
			(action.SkillType == 1 || (action.SkillType == 5 && action.AttackAffects.Count > 0)))
			observation.DramaHit = true;
	}

	// 按本次全部增减层结算后的谎言层数除以四，向上取整，至少删 1 PP。
	private static int DramaPpLoss(int layers) => Math.Max(1, (layers + 3) / 4);

	private bool IsDemonSkill(uint skill) => skill is Words or Puppet || _catalog?.Skill(skill)?.Property == 16;

	private bool? DramaMatchesOpponentSkill(Pet pet)
	{
		uint opponent = pet.Uin == _model.MyUin ? _model.RivalUin : _model.MyUin;
		if (!_firstActions.TryGetValue(opponent, out var move)) return null;
		if (move.Type != 1) return false;
		return IsPowerSkill(move.Skill); // 剧幕本身是威力技能。
	}

	private bool? IsPowerSkill(uint skill) => skill switch
	{
		Words or Drama => true,
		Mask or Puppet => false,
		_ => _catalog?.Skill(skill)?.DamageType switch { 1 or 2 => true, 3 => false, _ => null }
	};

	private void RefreshMarks()
	{
		foreach (var (pet, marks) in _marks)
		{
			var spiritState = FindPet(pet);
			if (spiritState == null) continue;
			string layers = marks.Layers.Count == 1 ? marks.Layers.Single().ToString() : $"{marks.Layers.Min()}～{marks.Layers.Max()}";
			string tip = $"谎言：{layers}/10\n全局保留；携带假面之邀，主动使用恶魔系技能后+2。"
				+ "\n剧幕每轮比较双方威力/变化类型：相同+2，否则-1；全部增层后计算删PP，向上取整且至少1。";
			if (marks.LastDramaPpLoss.Length > 0)
				tip += "\n最近剧幕删PP：" + string.Join('/', marks.LastDramaPpLoss);
			tip += "\n诡步出手时≥8层可消费全部、净化束缚等异常，再烧伤自身；该恶魔技能结束后被动重新获得2层。";
			spiritState.TalentDisplayMarks["lies/self"] = new TalentDisplayMark("lies", tip, null, HoverOnly: true, $"谎言{layers}/10");
		}
	}

	static LieMarkMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
