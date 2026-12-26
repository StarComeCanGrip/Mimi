using System;
using System.Collections.Generic;

namespace MxClient.Core.Combat.Settlement;

internal sealed class PpSettlementLedger
{
	private readonly Dictionary<(byte Index, int Slot), uint> _ackRounds = new();
	private readonly uint[,,] _reportRounds = new uint[2, 7, 4];
	private readonly HashSet<(uint Round, bool Mine, byte Index, int Slot)> _frostThornEstimates = new();
	private readonly HashSet<uint> _actors = new();

	public void Reset()
	{
		_ackRounds.Clear();
		Array.Clear(_reportRounds);
		_frostThornEstimates.Clear();
		BeginRound();
	}

	public void BeginRound() => _actors.Clear();

	public bool TryClaimAction(uint actor) => _actors.Add(actor);

	public bool HasActed(uint actor) => _actors.Contains(actor);

	public void RecordAck(byte index, int slot, uint round) => _ackRounds[(index, slot)] = round;

	public bool HasAck(byte index, int slot, uint round) => _ackRounds.GetValueOrDefault((index, slot)) >= round;

	public void RecordReport(bool mine, int index, int slot, uint round)
	{
		if (index is >= 1 and <= 6)
			_reportRounds[mine ? 0 : 1, index, slot] = round;
	}

	public bool HasReport(bool mine, int index, int slot, uint round) =>
		index is >= 1 and <= 6 && _reportRounds[mine ? 0 : 1, index, slot] == round;

	public bool TryClaimFrostThorn(uint round, bool mine, byte index, int slot) =>
		_frostThornEstimates.Add((round, mine, index, slot));
}
