namespace Mimi.Security.Integrity;

public enum IntegrityStatus
{
	Ok,
	Degraded,
	Tampered,
	ManifestInvalid,
	Unavailable
}
