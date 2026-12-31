using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal static class AdviceEligibility
{
	internal static bool Allows(AdviceBoard latest, AdviceBoard original, int action)
	{
		if (!latest.Allows(action) || !original.Allows(action) || !latest.SameBattleState(original)) return false;
		if (!SameForecast(latest.Forecast, original.Forecast)) return false;
		return action < 0 ? CanSwitch(latest, original, -action) : CanCast(latest, original, action);
	}

	private static bool SameForecast(BattleForecast? latest, BattleForecast? original) =>
		latest?.Intent == original?.Intent && latest?.Orpheus == original?.Orpheus &&
		latest?.Strategy == original?.Strategy && latest?.ControlRisk == original?.ControlRisk &&
		latest?.SafeRecovery == original?.SafeRecovery && latest?.Finisher?.Slot == original?.Finisher?.Slot &&
		latest?.LethalBeforeMove == original?.LethalBeforeMove &&
		latest?.UnsafeControlActions == original?.UnsafeControlActions && latest?.NextTurn == original?.NextTurn;

	private static bool CanSwitch(AdviceBoard latest, AdviceBoard original, int slot)
	{
		int mask = 1 << slot;
		if (latest.Forecast is { } forecast && latest.Mine[0].Hp > 0 && (forecast.UnsafeSwitches & mask) != 0 &&
			(forecast.Switch != null && forecast.Switch.Slot != -slot || ((original.Forecast?.UnsafeSwitches ?? 0) & mask) == 0))
			return false;
		if (latest.Forecast is { UnsafeControlActions: > 0, Control.RiskBeforeSwitch: true }) return false;
		return latest.Mine.FirstOrDefault(pet => pet.Index == slot) is { } target &&
			target == original.Mine.FirstOrDefault(pet => pet.Index == slot);
	}

	private static bool CanCast(AdviceBoard latest, AdviceBoard original, int slot)
	{
		var active = latest.Mine[0];
		ushort? skill = SkillAt(active, slot);
		if (skill == 3748 && !latest.Mine.Skip(1).SequenceEqual(original.Mine.Skip(1))) return false;
		if (latest.Forecast is { } forecast && active.Hp > 0)
		{
			if ((forecast.UnsafeControlActions & (1 << slot)) != 0) return false;
			bool lethal = (forecast.LethalBeforeMove & (1 << slot)) != 0;
			if (lethal && (forecast.SafeRecovery != 0 || forecast.Switch != null || forecast.Finisher != null)) return false;
			if (skill == 1429 && forecast.Strategy?.CanUseSacrifice != true) return false;
		}
		if (latest.Forecast?.Control?.AtRisk.Contains(slot) == true && original.Forecast?.Control?.AtRisk.Contains(slot) != true) return false;
		return skill == SkillAt(original.Mine[0], slot);
	}

	internal static ushort? SkillAt(AdvicePet pet, int slot) => slot switch
	{
		1 => pet.Slot1?.Id, 2 => pet.Slot2?.Id, 3 => pet.Slot3?.Id, _ => pet.Slot4?.Id
	};
}
