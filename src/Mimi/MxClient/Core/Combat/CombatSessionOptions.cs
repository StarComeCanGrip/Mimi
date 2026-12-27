namespace MxClient.Core.Combat;

public sealed class CombatSessionOptions
{
	public bool NoAnimation { get; init; } = true;
	public bool AutoResLoad { get; init; } = true;
	public bool AutoMovieEnd { get; init; } = true;
	public bool AutoSkipAnimation { get; init; } = true;
}
