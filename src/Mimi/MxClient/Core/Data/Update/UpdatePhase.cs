namespace MxClient.Core.Data.Update;

public enum UpdatePhase
{
	Idle,
	Disabled,
	Skipped,
	Checking,
	Downloading,
	Ready,
	UpToDate,
	Offline,
	Failed,
	Blocked
}
