using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class PlayerProfile
{

	public uint Uin { get; init; }

	public string Nickname { get; init; }

	public ushort Level { get; init; }

	public byte TrainerLevel { get; init; }

	public uint TrainerExp { get; init; }

	public byte LadderLevel { get; init; }

	public uint GuardianPetId { get; init; }

	public uint GuardianPetLevel { get; init; }

	public PlayerRoleDetails? Details { get; init; }

	public string Source { get; init; }

	public int Bytes { get; init; }

	public PlayerProfile()
	{
		this.Nickname = "";
		this.Source = "";
	}

	static PlayerProfile()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
