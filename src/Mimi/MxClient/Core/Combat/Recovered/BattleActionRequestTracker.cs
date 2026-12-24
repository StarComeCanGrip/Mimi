namespace MxClient.Core.Combat.Recovered;

internal sealed class BattleActionRequestTracker
{
	private readonly record struct Request(uint Round, byte Index, int Slot, uint Skill);
	private Request? _pending;
	private Request? _acknowledged;
	private Request? _lastSent;

	internal void Reset()
	{
		_pending = _acknowledged = _lastSent = null;
	}

	internal void RecordSkillRequest(uint round, byte index, int slot, uint skill)
	{
		_lastSent = _pending = new Request(round, index, slot, skill);
		_acknowledged = null;
	}

	internal void RecordActionAck(uint currentRound, uint nextRound, byte requestType, byte index, int slot, uint skill)
	{
		if (_pending is not { } request) return;
		_pending = null;
		if (requestType == 1 && (request.Round == nextRound || request.Round == currentRound) &&
			request.Index == index && request.Slot == slot && request.Skill == skill)
			_acknowledged = request;
	}

	internal bool HasMatchingAck(uint round, byte index, uint skill) =>
		_acknowledged is { } ack && ack.Round == round && ack.Index == index && ack.Skill == skill;

	internal bool HasDifferentAck(uint round, byte index, uint skill) =>
		_acknowledged is { } ack && ack.Round == round && ack.Index == index && ack.Skill != skill;

	internal bool HasDifferentRequest(uint round, byte index, uint skill) =>
		_lastSent is { } sent && sent.Round == round && sent.Index == index && sent.Skill != skill;

	internal bool HasMatchingRequestOrAck(uint round, byte index, uint skill) =>
		HasMatchingAck(round, index, skill) ||
		(_lastSent is { } sent && sent.Round == round && sent.Index == index && sent.Skill == skill);

	internal void ClearForPet(byte index)
	{
		if (_pending?.Index == index) _pending = null;
		if (_acknowledged?.Index == index) _acknowledged = null;
		if (_lastSent?.Index == index) _lastSent = null;
	}
}
