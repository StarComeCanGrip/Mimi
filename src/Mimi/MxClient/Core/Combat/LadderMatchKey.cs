using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class LadderMatchKey
{

	public static uint Compute(uint uin, uint score, uint battleCount, uint dailyChallengeCount)
	{
		uint num = dailyChallengeCount & 0xF;
		uint num2 = (uin ^ (battleCount << 13)) + ((score & 0x3FF) << 10) + (num << 6);
		uint num3 = num2 ^ (num2 >> 16);
		return num3 ^ (num3 >> 13);
	}

	static LadderMatchKey()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
