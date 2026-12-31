using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class ExplicitContinuationMechanics
{
	private readonly record struct Pet(uint Uin, byte Index);
	private sealed record Cycle(uint Start, uint Last, int Phase);
	private sealed record HolyEffect(uint Start, bool Permanent = false, bool Notified = false, int LeaveOrder = 0, bool SwitchedOut = false);

	private readonly CombatModel _model;
	private readonly Dictionary<(Pet Pet, uint Skill), Cycle> _cycles = new();
	private FightSettlementContext? _settlement;
	private readonly Dictionary<uint, byte> _activeSlots = new();
	private readonly Dictionary<Pet, int> _hp = new();
	private readonly HashSet<uint> _actedOwners = new();
	private readonly Dictionary<(int Order, Pet Pet, uint Skill), (int Phase, bool Continuation, bool Expired)> _readouts = new();
	private readonly Dictionary<Pet, HolyEffect> _holyEffects = new();
	private readonly List<ContinuationEffectNotice> _notices = new();
	private readonly HashSet<(Pet Pet, int Phase)> _reportedPhases = new();
	private readonly HashSet<(int Order, Pet Pet)> _suppressedCasts = new();
	private int _order;
	private bool _observing;
	private uint _round;

	public ExplicitContinuationMechanics(CombatModel model) => _model = model;

	private static int Duration(uint skill) => skill switch
	{
		1097 => 5,
		1693 or 2817 => 3,
		1750 => 6,
		_ => 0
	};

	private bool IsOwner(uint owner) => owner != 0 && (owner == _model.MyUin || owner == _model.RivalUin);

	private bool IsActive(Pet pet) => _activeSlots.GetValueOrDefault(pet.Uin) == pet.Index && _hp.GetValueOrDefault(pet) > 0;

	public void Reset()
	{
		_cycles.Clear();
		_activeSlots.Clear();
		_hp.Clear();
		_actedOwners.Clear();
		_holyEffects.Clear();
		_reportedPhases.Clear();
		_round = 0;
		_observing = false;
		ResetReport(null);
	}

	private void ResetReport(FightSettlementContext? settlement)
	{
		_settlement = settlement;
		_readouts.Clear();
		_notices.Clear();
		_suppressedCasts.Clear();
		_order = 0;
	}

	public void Begin()
	{
		_activeSlots[_model.MyUin] = (byte)_model.MyActiveIndex;
		_activeSlots[_model.RivalUin] = (byte)_model.RivalActiveIndex;
		foreach (SpiritState spirit in _model.MySpirits)
			_hp[new Pet(_model.MyUin, (byte)spirit.Index)] = spirit.Hp;
		foreach (SpiritState spirit in _model.RivalSpirits)
			_hp[new Pet(_model.RivalUin, (byte)spirit.Index)] = spirit.Hp;
	}

	public void OnReplace(ReplaceSpirit c) => SwitchTo(c.Id, c.NewIndex);

	private void SwitchTo(uint owner, byte slot)
	{
		if (!IsOwner(owner) || slot is < 1 or > 6) return;
		byte previous = _activeSlots.GetValueOrDefault(owner);
		if (previous == slot) return;
		Leave(new Pet(owner, previous), switchedOut: true);
		_activeSlots[owner] = slot;
	}

	private void Leave(Pet pet, bool switchedOut)
	{
		foreach (var key in _cycles.Keys.Where(key => key.Pet == pet).ToArray())
			_cycles.Remove(key);
		if (!_holyEffects.TryGetValue(pet, out var effect) || effect.Permanent) return;
		uint round = _observing ? _round : Math.Max(_round, _model.Round + 1);
		if (round >= effect.Start && round - effect.Start < 5)
			_holyEffects[pet] = effect with { Permanent = true, LeaveOrder = _order, SwitchedOut = switchedOut };
		else
			_holyEffects.Remove(pet);
	}

	private void UpdateHp(Pet pet, int hp, object receipt, bool teamReport = false)
	{
		if (!IsOwner(pet.Uin)) return;
		if (hp == 0 && _settlement?.zd7gUWanvpd(receipt, pet.Index, teamReport) == true) return;
		_hp[pet] = hp;
		if (hp == 0) Leave(pet, switchedOut: false);
	}

	private void ObserveHealth(AttackAffect affect)
	{
		if (affect.HpVar.HitTimes > 0 || (!affect.IsPp && affect.HpVar.HpV != 0))
			UpdateHp(new Pet(affect.Id, affect.Index), affect.HpVar.HpLeft, affect);
		if (!affect.HasAllHp) return;
		for (int index = 0; index < affect.AllSpiritsHp.Count; index++)
			UpdateHp(new Pet(affect.Id, (byte)(index + 1)), affect.AllSpiritsHp[index], affect, teamReport: true);
	}

	private void AdvanceRound(uint round)
	{
		if (round == _round) return;
		if (round == _round + 1 && _settlement?.ghFgUQqgkFF() == true)
		{
			foreach (var (key, cycle) in _cycles.ToArray())
			{
				if (cycle.Last >= _round || _round - cycle.Start >= Duration(key.Skill)) continue;
				_cycles[key] = cycle with { Start = cycle.Start + 1, Last = cycle.Last + 1 };
				if (key.Skill == 1750 && _holyEffects.TryGetValue(key.Pet, out var effect) && !effect.Permanent)
					_holyEffects[key.Pet] = effect with { Start = effect.Start + 1 };
			}
		}
		_round = round;
		_actedOwners.Clear();
		_reportedPhases.Clear();
	}

	public void ObserveRound(FightResult result)
	{
		if (result.Round < _round || result.Round < _model.Round) return;
		if (_activeSlots.Count == 0) Begin();
		AdvanceRound(result.Round);
		ResetReport(result.wi2gqyHa9Yj);
		var previousEffects = new Dictionary<Pet, HolyEffect>(_holyEffects);
		var lastActions = new Dictionary<Pet, int>();
		var holyCasts = new HashSet<Pet>();
		_observing = true;
		try
		{
			foreach (FightBlock block in result.Blocks)
			{
				if (block.Value is BuffAffect buff)
				{
					for (BuffAffect? current = buff; current != null; current = current.Other)
						if (current.HpVar.HitTimes > 0 || current.HpVar.HpLeft > 0)
							UpdateHp(new Pet(current.Id, current.Index), current.HpVar.HpLeft, current);
				}
				else if (block.Value is AttackResInfo action)
				{
					_order++;
					if (IsOwner(action.OffenseId) && _settlement?.B8VgUVEvgv7(_order) != true)
						ObserveAction(action, lastActions, holyCasts);
				}
			}
			PublishHolyEffects(previousEffects, lastActions, holyCasts);
		}
		finally
		{
			_order = 0;
			_observing = false;
		}
	}

	private void ObserveAction(AttackResInfo action, Dictionary<Pet, int> lastActions, HashSet<Pet> holyCasts)
	{
		var pet = new Pet(action.OffenseId, action.OffenseIndex);
		bool active = IsActive(pet);
		bool ppOnly = CombatModel.t4ggvr3bS3v(action);
		if (action.SkillId == 1750 && action.SkillType == 5)
		{
			byte slot = _activeSlots.GetValueOrDefault(pet.Uin);
			bool benched = slot is >= 1 and <= 6 && slot != pet.Index;
			bool emptyAfterDefeat = _hp.TryGetValue(pet, out int hp) && hp == 0 && !action.IsMiss && action.AttackAffects.Count == 0;
			if (benched || emptyAfterDefeat) _suppressedCasts.Add((_order, pet));
		}
		if (active && action.SkillType is 1 or 3 or 5) lastActions[pet] = _order;
		bool takesTurn = action.SkillType is 2 or 3 or 4 || (action.SkillType == 1 && active);
		bool firstAction = !ppOnly && takesTurn && _actedOwners.Add(pet.Uin);
		if (action.SkillType == 2 && action.SkillId is >= 1 and <= 6)
			SwitchTo(pet.Uin, (byte)action.SkillId);
		if (active && !ppOnly && action.SkillType is 1 or 5 && Duration(action.SkillId) > 0)
		{
			ObserveCycle(pet, action, firstAction);
			if (action.SkillId == 1750 && _readouts.ContainsKey((_order, pet, action.SkillId))) holyCasts.Add(pet);
		}
		foreach (AttackAffect affect in action.AttackAffects) ObserveHealth(affect);
	}

	private void ObserveCycle(Pet pet, AttackResInfo action, bool firstAction)
	{
		uint skill = action.SkillId;
		var key = (pet, skill);
		var cast = (_order, pet, skill);
		_cycles.TryGetValue(key, out var cycle);
		bool confirmed = action.IsMiss || skill is 1097 or 1750 || action.AttackAffects.Any(affect => !affect.IsPp || affect.HpVar.HitTimes > 0);
		if (firstAction && confirmed && cycle?.Last != _round)
		{
			_cycles[key] = cycle = new Cycle(_round, _round, 1);
			if (skill == 1750 && !action.IsMiss) _holyEffects[pet] = new HolyEffect(_round);
		}
		else if (cycle != null && _round > cycle.Last)
		{
			int phase = (int)(_round - cycle.Start + 1);
			if (phase > Duration(skill))
			{
				_readouts[cast] = (0, true, true);
				return;
			}
			if (confirmed) _cycles[key] = cycle = cycle with { Last = _round, Phase = phase };
		}
		if (cycle?.Last == _round)
			_readouts[cast] = (cycle.Phase, cycle.Phase > 1 || action.SkillType == 5, false);
	}

	private void PublishHolyEffects(Dictionary<Pet, HolyEffect> previous, Dictionary<Pet, int> lastActions, HashSet<Pet> holyCasts)
	{
		foreach (var (pet, effect) in _holyEffects.ToArray())
		{
			int phase = _round >= effect.Start ? (int)(_round - effect.Start) : 0;
			if (previous.GetValueOrDefault(pet)?.Permanent != true && !effect.SwitchedOut && phase is >= 1 and <= 5 &&
				!holyCasts.Contains(pet) && (IsActive(pet) || effect.Permanent))
			{
				int order = lastActions.GetValueOrDefault(pet, Math.Max(0, effect.LeaveOrder - 1));
				var notice = new ContinuationEffectNotice(_round, order, pet.Uin, pet.Index, 1750, phase);
				if (_settlement?.KI5gUvN5i5W(notice) != false && _reportedPhases.Add((pet, phase))) _notices.Add(notice);
			}
			if (effect.Permanent && !effect.Notified)
			{
				_notices.Add(new ContinuationEffectNotice(_round, effect.LeaveOrder, pet.Uin, pet.Index, 1750, 0, Permanent: true));
				_holyEffects[pet] = effect with { Notified = true };
			}
			else if (!effect.Permanent && phase > 5) _holyEffects.Remove(pet);
		}
	}

	public IEnumerable<ContinuationEffectNotice> EffectNotices(uint round) => _notices.Where(notice => notice.Round == round);

	public SkillCastEvent WithReadout(SkillCastEvent cast)
	{
		if (cast.Round != _round) return cast;
		var pet = new Pet(cast.CasterUin, cast.CasterIndex);
		if (_suppressedCasts.Contains((cast.Order, pet))) return cast with { SuppressContinuationCast = true };
		if (!_readouts.TryGetValue((cast.Order, pet, cast.SkillId), out var readout)) return cast;
		bool offset = cast.SkillId == 1750 && readout.Continuation && !readout.Expired;
		return cast with
		{
			ImplicitPhase = offset ? readout.Phase - 1 : readout.Phase,
			ImplicitContinuation = readout.Continuation,
			IsImplicitExpiry = readout.Expired,
			ShowActivePhase = cast.SkillId == 1097
		};
	}
}
