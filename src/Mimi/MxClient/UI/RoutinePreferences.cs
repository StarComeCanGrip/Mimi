namespace MxClient.UI;

internal sealed record RoutinePreferences(bool SpecialTab = false, CommonRoutineChoice? Common = null, SpecialRoutineChoice? Special = null);
