using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class OpponentRankQueryGate
{
	public const uint Command = 722481u;

	private OpponentRankKey? _lastRequestedBattle;

	public static bool MayQuery(uint command, OpponentRankKey requested, OpponentRankKey current, bool inBattle, bool liveOpponent, bool replay, bool routine)
	{
		return command == Command && requested == current && requested.Account != 0 &&
			requested.Opponent != 0 && requested.Opponent != requested.Account &&
			requested.Mode is 17 or 21 && requested.StartedAt != default(DateTime) &&
			inBattle && liveOpponent && !replay && !routine;
	}

	public bool TryBegin(uint command, OpponentRankKey requested, OpponentRankKey current, bool inBattle, bool liveOpponent, bool replay, bool routine)
	{
		if (_lastRequestedBattle == current || !MayQuery(command, requested, current, inBattle, liveOpponent, replay, routine))
			return false;

		_lastRequestedBattle = current;
		return true;
	}

	static OpponentRankQueryGate()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
