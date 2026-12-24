using System.Threading;
using Mimi.Deobfuscation;



namespace MxClient.Core.Behavior.Recovered;

internal sealed class BattleResponseTimeoutClassifier
{
	private long v6yHqorwyOq;

	internal void b66HqPWTVwE(long P_0)
	{
		Interlocked.Exchange(ref v6yHqorwyOq, P_0);
	}

	internal void A1yHqGprbJr()
	{
		Interlocked.Exchange(ref v6yHqorwyOq, 0L);
	}

	internal SharedNumericEnum ABkHq6T7FRj(bool P_0, bool P_1, bool P_2, long P_3)
	{
		if (P_0)
		{
			return (SharedNumericEnum)1;
		}
		if (P_1)
		{
			return (SharedNumericEnum)2;
		}
		long num2 = Interlocked.Read(in v6yHqorwyOq);
		if (!P_2 || num2 <= 0 || P_3 - num2 < 10000)
		{
			return (SharedNumericEnum)0;
		}
		return (SharedNumericEnum)3;
	}

	public BattleResponseTimeoutClassifier()
	{
	}

	static BattleResponseTimeoutClassifier()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
