using Mimi.Deobfuscation;


namespace MxClient.Core.Motorcade;

public readonly struct RankSnapshot
{
	public readonly int Level;

	public readonly int Star;

	public bool IsValid => Level >= 0;

	public RankSnapshot(int level, int star)
	{
		Level = level;
		Star = star;
	}

	static RankSnapshot()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
