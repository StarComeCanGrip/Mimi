using Mimi.Deobfuscation;

namespace MxClient.Core.Replay.Recovered;

internal record struct ReplayAccount
{
	public uint Id { get; init; }
	public string? Nickname { get; set; }

	public ReplayAccount(uint id, string? nickname = null)
	{
		Id = id;
		Nickname = nickname;
	}

	public void Deconstruct(out uint id, out string? nickname)
	{
		id = Id;
		nickname = Nickname;
	}

	static ReplayAccount() => MainObfuscationRuntime.y9vKDXS2hFZ();
}
