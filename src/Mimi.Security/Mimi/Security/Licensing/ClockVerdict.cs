namespace Mimi.Security.Licensing;

public enum ClockVerdict
{
	Ok,
	Fresh,
	Rollback,
	ForwardJump,
	StateReset,
	Unavailable
}
