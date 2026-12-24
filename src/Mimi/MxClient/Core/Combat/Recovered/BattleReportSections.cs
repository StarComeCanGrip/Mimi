using System;

namespace MxClient.Core.Combat.Recovered;

[Flags]
internal enum BattleReportSections
{
	None = 0,
	Guard = 1,
	Count = 2,
	Implicit = 4,
	SkillBlind = 8,
	Status = 0x10,
	Delay = 0x20,
	Defeat = 0x40,
	All = 0x7F
}
