using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class SourcePolicy
{

	public static bool Show(SourceMark mark, bool showInferred)
	{
		switch (mark)
		{
		default:
			return false;
		case SourceMark.Inferred:
			return showInferred;
		case SourceMark.Verified:
		case SourceMark.Server:
			return true;
		}
	}

	static SourcePolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
