namespace Mimi.Security.Integrity;

public enum ReleaseVerdict
{
	Ok,
	DowngradeBlocked,
	ClientTooOld,
	SchemaUnsupported,
	Invalid
}
