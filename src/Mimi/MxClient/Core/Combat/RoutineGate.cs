namespace MxClient.Core.Combat;

public readonly record struct RoutineGate(bool Ok, string Reason)
{
	public static readonly RoutineGate Pass = new(true, "");
	public bool Blocked => !Ok;
	public static RoutineGate Block(string reason) => new(false, reason);
	public override string ToString() => Ok ? "pass" : "block:" + Reason;
}
