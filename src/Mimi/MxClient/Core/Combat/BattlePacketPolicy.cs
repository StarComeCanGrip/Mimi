using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class BattlePacketPolicy
{
	public enum Kind
	{
		Start,
		Action,
		Other
	}

	public const uint CmdStart = 720897u;

	public const uint CmdReady = 720898u;

	public const uint CmdFight = 720899u;

	public const uint CmdMvEnd = 720902u;

	public static Kind Classify(uint cmd)
	{
		if (cmd <= 722201)
		{
			switch (cmd)
			{
			case 720897u:
			case 722201u:
				break;
			case 720898u:
			case 720899u:
			case 720902u:
				return Kind.Action;
			default:
				goto IL_0079;
			}
		}
		else if (cmd != 722514 && cmd != 722542)
		{
			goto IL_0079;
		}
		return Kind.Start;
		IL_0079:
		return Kind.Other;
	}

	public static bool RoutineMaySend(uint cmd, bool inBattle, bool ownsBattle, bool nativeOpeningPending = false)
	{
		return Classify(cmd) switch
		{
			Kind.Action => !nativeOpeningPending && (!inBattle || ownsBattle), 
			Kind.Start => !inBattle, 
			_ => true, 
		};
	}

	public static string Why(uint cmd, bool inBattle, bool ownsBattle, bool nativeOpeningPending = false)
	{
		if (RoutineMaySend(cmd, inBattle, ownsBattle, nativeOpeningPending))
		{
			return "";
		}
		if (!(Classify(cmd) == Kind.Action && nativeOpeningPending))
		{
			if (Classify(cmd) == Kind.Start)
			{
				return $"战斗中不发开战帧（0x{cmd:X6}）";
			}
			return $"战斗中不发动作帧（0x{cmd:X6}，这场不是本局例程开的）";
		}
		return $"原生开局尚未确认，不发旧例程动作（0x{cmd:X6}）";
	}

	static BattlePacketPolicy()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
