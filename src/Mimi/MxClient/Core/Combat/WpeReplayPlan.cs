using System.Collections.Generic;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class WpeReplayPlan
{
	public const uint CmdFight = 720899u;

	public const uint CmdMvEnd = 720902u;

	public static int ActionType(WpeStep step)
	{
		if (step.Kind == WpeStepKind.Frame && step.Cmd == 720899)
		{
			byte[] body = step.Body;
			if (body != null)
			{
				if (body.Length > 0)
				{
					return body[0];
				}
			}
		}
		return -1;
	}

	public static List<WpeStep> Normalize(List<WpeStep> src, bool skipItemActions, bool oneBattle)
	{
		List<WpeStep> list = new List<WpeStep>(src.Count + 16);
		for (int i = 0; i < src.Count; i++)
		{
			WpeStep wpeStep = src[i];
			if (wpeStep.Kind != WpeStepKind.Frame)
			{
				continue;
			}
			bool flag = wpeStep.Cmd == 720899;
			if (flag && skipItemActions && ActionType(wpeStep) == 3)
			{
				continue;
			}
			if (wpeStep.Cmd == 720902)
			{
				if (list.Count != 0)
				{
					if (list[list.Count - 1].Cmd == 720899)
					{
						list.Add(wpeStep);
					}
				}
				continue;
			}
			list.Add(wpeStep);
			if (flag)
			{
				if (i + 1 >= src.Count || src[i + 1].Kind != WpeStepKind.Frame || src[i + 1].Cmd != 720902)
				{
					list.Add(new WpeStep(WpeStepKind.Frame, 720902u, new byte[4], 1, 0, 0));
				}
				else
				{
					list.Add(src[++i]);
				}
				if (oneBattle && ActionType(wpeStep) == 4)
				{
					break;
				}
			}
		}
		return list;
	}

	static WpeReplayPlan()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
