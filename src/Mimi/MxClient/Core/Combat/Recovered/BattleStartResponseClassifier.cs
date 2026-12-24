using System;
using System.Buffers.Binary;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class BattleStartResponseClassifier
{

	internal static bool Po2Hj0KTDTd(uint P_0, ReadOnlySpan<byte> P_1, bool P_2)
	{
		if (!P_2 && P_0 == 720897 && P_1.Length >= 6)
		{
			return BinaryPrimitives.ReadInt32BigEndian(P_1) == 0;
		}
		return false;
	}

	static BattleStartResponseClassifier()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
