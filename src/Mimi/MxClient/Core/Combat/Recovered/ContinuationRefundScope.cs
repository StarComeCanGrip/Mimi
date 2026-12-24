namespace MxClient.Core.Combat.Recovered;

internal enum ContinuationRefundScope
{
	None,
	Self,
	OtherSkill,
	OwnSkill,
	SelfMiss,
	OwnSkillMiss,
	CurrentAction,
	CurrentOrPrevious,
	CurrentPower,
	Specific,
	FirstSlot,
	PreviousExceptFlight,
	HighestPriority,
	SameBloodlineBench,
	LightPeacockBench,
	ElectricBench,
	EitherActive,
	ExceptSkill
}
