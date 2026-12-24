namespace Mimi.Security.Hardening;

public enum IpcStatus
{
	Ok,
	BadFormat,
	BadMac,
	ChannelMismatch,
	Replay,
	Stale,
	FutureSkew
}
