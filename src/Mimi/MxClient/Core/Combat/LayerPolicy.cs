using System;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class LayerPolicy
{
	public const int Max = 3;

	public const int SkillId = 2483;

	public static int Add(int current)
	{
		return Math.Min(3, current + 1);
	}

	public static string Label(int layers)
	{
		if (layers > 0)
		{
			return "层岚" + layers + "/" + 3;
		}
		return "";
	}

	static LayerPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
