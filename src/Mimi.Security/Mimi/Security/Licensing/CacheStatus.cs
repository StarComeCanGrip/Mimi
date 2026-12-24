namespace Mimi.Security.Licensing;

public enum CacheStatus
{
	Ok,
	Missing,
	Tampered,
	DeviceMismatch,
	NotProtected,
	Unavailable,
	Corrupt
}
