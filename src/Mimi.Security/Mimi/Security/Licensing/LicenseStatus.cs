namespace Mimi.Security.Licensing;

public enum LicenseStatus
{
	Active,
	GraceDegraded,
	NeedsOnline,
	NoCache,
	Expired,
	Revoked,
	DeviceMismatch,
	CacheTampered,
	ClockRollback,
	StateReset,
	Unavailable
}
