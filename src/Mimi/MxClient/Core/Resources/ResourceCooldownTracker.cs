using System;
using System.Collections.Generic;
using Mimi.Deobfuscation;

namespace MxClient.Core.Resources;

internal sealed class ResourceCooldownTracker
{
	private readonly ISet<string> FcAHjpQ8tHc;

	private string? nD6HjsHu6Yx;

	private long tlXHjTJDq3p;

	private int HSrHjAnUTdG;

	internal ResourceCooldownTracker(ISet<string>? shown = null)
	{
		FcAHjpQ8tHc = shown ?? new HashSet<string>(StringComparer.Ordinal);
	}

	internal bool oCoHjNa3pjj(string P_0)
	{
		if (string.IsNullOrWhiteSpace(P_0))
		{
			return false;
		}
		lock (FcAHjpQ8tHc)
		{
			return FcAHjpQ8tHc.Add(P_0);
		}
	}

	internal void J0jHj21TIUj(string P_0, long P_1, int P_2 = 3500)
	{
		nD6HjsHu6Yx = (string.IsNullOrEmpty(P_0) ? null : P_0);
		tlXHjTJDq3p = P_1;
		HSrHjAnUTdG = Math.Max(0, P_2);
	}

	internal void qbLHj9Er1JJ()
	{
		nD6HjsHu6Yx = null;
	}

	internal bool U7dHjkqcN0A(string P_0, long P_1)
	{
		if (nD6HjsHu6Yx == null)
		{
			return false;
		}
		if (string.Equals(P_0, nD6HjsHu6Yx, StringComparison.Ordinal))
		{
			if (P_1 >= tlXHjTJDq3p && P_1 - tlXHjTJDq3p >= HSrHjAnUTdG)
			{
				qbLHj9Er1JJ();
				return true;
			}
			return false;
		}
		qbLHj9Er1JJ();
		return false;
	}

	static ResourceCooldownTracker()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
