using System;
using MxClient.Core.Behavior.Recovered;
using MxClient.Core.Combat;

namespace MxClient.Core.Sniff;

public sealed partial class BattleWatcher
{
	internal void ShowDecision(BattleSnapshot snapshot, BattleAdvice? advice)
	{
		lock (_stateLock)
		{
			if (snapshot.PreviewOnly || dKpywoERfBn.Experience is not { } session ||
				snapshot.BroadcastGeneration != Broadcast.Generation || snapshot.State.Round != Model.Round ||
				snapshot.State.MyActive is not { } actor || actor.Index != Model.MyActiveIndex) return;
			DisplayedChoice? choice = advice?.Slot switch
			{
				>= 1 and <= 4 => new(advice.Slot, actor.SkillIds[advice.Slot - 1], advice.FromCodex),
				>= -6 and < 0 => new(advice.Slot, null, advice.FromCodex),
				_ => null
			};
			session.Decisions.Show(Model.Round + 1, actor.Index, choice);
		}
	}

	// The host can re-enter the UI. Snapshot the recommendation before calling it outside the lock.
	internal CombatBarClickResult? TrackClick(EmergencyActionWindow bar, int actor, ushort skill, int target,
		DecisionSource source, Func<CombatBarClickResult?> click)
	{
		var key = new DecisionKey(bar.Round + 1, actor, skill, target);
		BattleExperienceSession? session;
		DisplayedChoice? choice;
		lock (_stateLock)
		{
			session = bar.Generation == Broadcast.Generation && bar.Round == Model.Round
				? dKpywoERfBn.Experience : null;
			choice = session?.Decisions.Current(key.Round, actor);
		}
		var result = click();
		if (result == CombatBarClickResult.Clicked && session != null)
		{
			lock (_stateLock)
			{
				if (session == dKpywoERfBn.Experience && bar.Generation == Broadcast.Generation)
					session.Submit(key, source, choice);
			}
		}
		return result;
	}

	private void NoteSubmission(int actor, uint skill, int target, DecisionSource source = DecisionSource.Native)
	{
		lock (_stateLock)
		{
			if (dKpywoERfBn.Experience is not { } session) return;
			uint round = Model.Round + 1;
			session.Submit(new(round, actor, skill, target), source, session.Decisions.Current(round, actor));
		}
	}
}
