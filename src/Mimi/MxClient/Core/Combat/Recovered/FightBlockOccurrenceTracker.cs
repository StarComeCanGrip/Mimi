using System.Collections.Generic;
using System.Text.Json;

namespace MxClient.Core.Combat.Recovered;

internal sealed class FightBlockOccurrenceTracker
{
	private readonly Dictionary<(byte Tag, string Payload), int> _seen = new();
	private uint _round;

	public void Reset()
	{
		_seen.Clear();
		_round = 0;
	}

	public IEnumerable<(FightBlock Block, int Order)> Read(FightResult result)
	{
		if (result.Round < _round) yield break;
		if (result.Round != _round)
		{
			_seen.Clear();
			_round = result.Round;
		}

		var occurrences = new Dictionary<(byte Tag, string Payload), int>();
		int attackOrder = 0;
		foreach (var block in result.Blocks)
		{
			if (block.Value is AttackResInfo) attackOrder++;
			else if (block.Value is not BuffAffect) continue;

			var key = (block.Tag, JsonSerializer.Serialize(block.Value));
			int count = occurrences.GetValueOrDefault(key) + 1;
			occurrences[key] = count;
			if (count <= _seen.GetValueOrDefault(key)) continue;
			_seen[key] = count;
			yield return (block, attackOrder);
		}
	}
}
