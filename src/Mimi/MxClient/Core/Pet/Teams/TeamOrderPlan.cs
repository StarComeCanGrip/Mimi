using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Combat;

namespace MxClient.Core.Pet;

internal sealed class TeamOrderPlan
{
	private readonly (int Species, uint CatchTime)[] _expected;
	private readonly (int Species, uint CatchTime)[] _target;
	private int _nextSlot;

	private TeamOrderPlan((int Species, uint CatchTime)[] displayed, IReadOnlyList<int> order)
	{
		_expected = displayed;
		_target = order.Select(index => displayed[index]).ToArray();
	}

	internal static string? Create(IReadOnlyList<TeamPet> displayed, IReadOnlyList<int> order, out TeamOrderPlan? plan)
	{
		plan = null;
		int count = displayed.Count;
		if (count is < 2 or > 6 || order.Count != count || order.Distinct().Count() != count ||
			order.Any(index => index < 0 || index >= count))
			return "背包已变化，请刷新后重试。";

		var identities = displayed.Select(pet => (pet.Species, pet.CatchTime)).ToArray();
		if (identities.Any(identity => identity.CatchTime == 0) || identities.Distinct().Count() != count)
			return "暂时无法确认每只宠物，请刷新背包后重试。";

		plan = new TeamOrderPlan(identities, order);
		return null;
	}

	internal bool HasChanges => !_expected.SequenceEqual(_target);

	internal bool Matches(IReadOnlyList<TeamPet> actual) =>
		actual.Select(pet => (pet.Species, pet.CatchTime)).SequenceEqual(_expected);

	internal bool TryAdvance(out int from, out int to)
	{
		while (_nextSlot < _target.Length && _expected[_nextSlot] == _target[_nextSlot]) _nextSlot++;
		if (_nextSlot == _target.Length)
		{
			from = to = -1;
			return false;
		}
		to = _nextSlot++;
		from = Array.IndexOf(_expected, _target[to], to + 1);
		(_expected[to], _expected[from]) = (_expected[from], _expected[to]);
		return true;
	}
}
