namespace Mimi.Security.Licensing;

public enum TokenStatus
{
	Ok,
	Expired,
	NotYetValid,
	BadFormat,
	BadSignature,
	AlgNotAllowed,
	KidMismatch,
	IssuerMismatch,
	MalformedClaims
}
