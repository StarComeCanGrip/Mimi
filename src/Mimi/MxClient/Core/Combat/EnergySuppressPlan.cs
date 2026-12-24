using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class EnergySuppressPlan
{
	public const uint StartCmd = 720897u;

	public const uint KeySerial = 1297630810u;

	public const uint Rival = 800501u;

	public const int TargetSlot = 2;

	public const int CycleGapMs = 1200;

	public const int MaxCycles = 20;

	public static byte[] StartBody(uint rival = 800501u)
	{
		return new byte[9]
		{
			2,
			(byte)(rival >> 24),
			(byte)(rival >> 16),
			(byte)(rival >> 8),
			(byte)rival,
			0,
			0,
			0,
			0
		};
	}

	public static bool KeepPressing(int cycle, int targetHp)
	{
		if (targetHp > 0)
		{
			return cycle < 20;
		}
		return false;
	}

	public static SuppressFrame[] BattleFrames(int from = 1, int to = 2)
	{
		return new SuppressFrame[4]
		{
			new SuppressFrame("swap1", 720899u, 1297630810u, new byte[6]
			{
				2,
				(byte)from,
				0,
				0,
				0,
				(byte)to
			}, ExpectAck: false, 0),
			new SuppressFrame("mvend", 720902u, 1297630810u, new byte[4], ExpectAck: false, 0),
			new SuppressFrame("swap2", 720899u, 1297630810u, new byte[6]
			{
				2,
				(byte)from,
				0,
				0,
				0,
				(byte)to
			}, ExpectAck: false, 0),
			new SuppressFrame("flee", 720899u, 1297630810u, new byte[6]
			{
				4,
				(byte)to,
				0,
				0,
				0,
				0
			}, ExpectAck: false, 0)
		};
	}

	static EnergySuppressPlan()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
