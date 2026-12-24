using System;

namespace MxClient.Core.Behavior.Recovered;

[Flags]
internal enum BattlePlaybackMilestones : byte
{
	ResourceSent = 1,
	ResourceAck = 2,
	MovieEndSent = 4,
	FirstReady = 8
}
