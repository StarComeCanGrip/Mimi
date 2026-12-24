using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class FightAck
{

	public ReturnCode Code { get; set; }

	public byte ReqType { get; set; }

	public byte SpiritIndex { get; set; }

	public byte SkillIndex { get; set; }

	public byte PpLeft { get; set; }

	public int Trailing { get; set; }

	public FightAck()
	{
		this.Code = new ReturnCode(0, "");
	}

	static FightAck()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
