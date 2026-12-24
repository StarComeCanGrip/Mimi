using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class RepaintPolicy
{
	public static int IntervalMs(int frameRateMode)
	{
		return frameRateMode switch
		{
			0 => 33, 
			1 => 16, 
			2 => 0, 
			_ => 16, 
		};
	}

	public static string Name(int frameRateMode)
	{
		return frameRateMode switch
		{
			0 => "标准", 
			2 => "极限", 
			1 => "丝滑", 
			_ => "丝滑", 
		};
	}

	public static bool ShouldRepaint(int frameRateMode, long msSinceLast, bool dirty = true)
	{
		if (!dirty)
		{
			return false;
		}
		int num = IntervalMs(frameRateMode);
		if (num > 0)
		{
			return msSinceLast >= num;
		}
		return true;
	}

	static RepaintPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
