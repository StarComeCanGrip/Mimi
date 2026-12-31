using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace MxClient.Core.Combat;

[JsonConverter(typeof(JsonStringEnumConverter<DecisionSource>))]
internal enum DecisionSource { Native, ManualAdvice, ManualReservation, ManualEmergency, Linked }

internal sealed record UnresolvedChoice(DecisionKey Choice, ExperienceDecision Decision);
internal sealed record DisplayedChoice(int Slot, ushort? Skill, bool FromAI);
internal sealed record ExperienceDecision(DecisionSource Source, DisplayedChoice? Recommendation, bool? Matches);

internal readonly record struct DecisionKey(uint Round, int Actor, uint Skill, int Target)
{
	internal bool Matches(ExperienceAction action) => action.Side == "Mine" && (Target == 0
		? action.Kind == "Skill" && action.Index == Actor && action.Skill == Skill
		: action.Kind == "Switch" && action.SwitchTo == Target &&
			(action.Index == Actor || action.Index == Target));
}

// One instance per live match. Rounds here use the same one-based numbering as ExperienceStep.
internal sealed class ExperienceDecisions
{
	private readonly Dictionary<(uint Round, int Actor), DisplayedChoice> _shown = [];
	private readonly Dictionary<DecisionKey, ExperienceDecision> _pending = [];

	internal void Show(uint round, int actor, DisplayedChoice? choice)
	{
		if (choice == null) _shown.Remove((round, actor));
		else _shown[(round, actor)] = choice;
	}

	internal DisplayedChoice? Current(uint round, int actor) => _shown.GetValueOrDefault((round, actor));

	internal void Submit(DecisionKey key, DecisionSource source, DisplayedChoice? recommendation,
		List<ExperienceStep> steps)
	{
		if (key.Actor is < 1 or > 6 || (key.Target == 0 ? key.Skill is 0 or > ushort.MaxValue :
			key.Target is < 1 or > 6 || key.Target == key.Actor || key.Skill != 0)) return;

		bool? matches = recommendation == null ? null : key.Target == 0
			? recommendation.Skill == key.Skill : recommendation.Slot == -key.Target;
		var decision = new ExperienceDecision(source, recommendation, matches);
		// The native event can arrive on either side of ClickCombatBar returning Clicked.
		// Only explicit successful clicks can refine an already settled native event.
		for (int i = steps.Count - 1; i >= 0 && steps[i].Round >= key.Round; i--)
		{
			if (steps[i].Round != key.Round) continue;
			var actions = steps[i].Actions;
			for (int index = 0; index < actions.Length; index++)
			{
				var action = actions[index];
				if (!key.Matches(action)) continue;
				if (source != DecisionSource.Native && action.Decision is null or { Source: DecisionSource.Native })
					actions[index] = action with { Decision = decision };
				return;
			}
		}
		if (source != DecisionSource.Native || !_pending.ContainsKey(key)) _pending[key] = decision;
	}

	// Includes choices interrupted before execution. Never use these as evidence of a cast.
	internal UnresolvedChoice[]? Unresolved() => _pending.Count == 0 ? null :
		_pending.Select(item => new UnresolvedChoice(item.Key, item.Value)).ToArray();

	internal ExperienceAction Confirm(uint round, ExperienceAction action)
	{
		if (action.Side != "Mine" || action.Kind is not ("Skill" or "Switch")) return action;
		foreach (var (key, decision) in _pending)
		{
			if (key.Round != round || !key.Matches(action)) continue;
			_pending.Remove(key);
			return action with { Decision = decision };
		}
		return action;
	}
}
