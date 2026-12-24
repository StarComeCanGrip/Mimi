using System.Collections.Generic;
using System.Linq;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class SuppressTrace
{

	public static int Accepted(IEnumerable<SuppressStep> steps)
	{
		return steps.Count((SuppressStep s) => s.ExpectAck && s.Accepted);
	}

	public static int Expected(IEnumerable<SuppressStep> steps)
	{
		return steps.Count((SuppressStep s) => s.ExpectAck);
	}

	public static string Describe(IEnumerable<SuppressStep> steps)
	{
		return string.Join(" ", from s in steps
			where s.ExpectAck
			select s.Text);
	}

	public static SuppressStep? FirstReject(IEnumerable<SuppressStep> steps)
	{
		foreach (SuppressStep step in steps)
		{
			if (!step.Sent)
			{
			}
			else if (step.Code != 0)
			{
				return step;
			}
		}
		return null;
	}

	static SuppressTrace()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
