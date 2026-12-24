using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public readonly record struct DancePartners(
    int Ally,
    int Enemy,
    bool LatestIsAlly)
{

	public int Latest
	{
		get
		{
			if (!LatestIsAlly)
			{
				return Enemy;
			}
			return Ally;
		}
	}

	public DancePartners Bind(int index, bool ally)
	{
		if (!ally)
		{
			return new DancePartners(Ally, index, LatestIsAlly: false);
		}
		return new DancePartners(index, Enemy, LatestIsAlly: true);
	}

	public DancePartners OnDeath(int index, bool ally)
	{
		if (!ally || Ally != index)
		{
			if (!ally && Enemy == index)
			{
				return new DancePartners(Ally, 0, Ally != 0);
			}
			return this;
		}
		return new DancePartners(0, Enemy, LatestIsAlly: false);
	}

	static DancePartners()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

