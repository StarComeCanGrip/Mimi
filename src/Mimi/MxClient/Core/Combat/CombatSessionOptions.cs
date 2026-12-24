using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class CombatSessionOptions
{

	public bool NoAnimation { get; init; }

	public bool AutoResLoad { get; init; }

	public bool AutoMovieEnd { get; init; }

	public bool AutoSkipAnimation { get; init; }

	public CombatSessionOptions()
	{
		this.NoAnimation = true;
		this.AutoResLoad = true;
		this.AutoMovieEnd = true;
		this.AutoSkipAnimation = true;
	}

	static CombatSessionOptions()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
