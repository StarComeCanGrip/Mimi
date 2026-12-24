using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class ReplaceSkillAck
{

	public ReturnCode Code { get; set; }

	public byte SpiritIndex { get; set; }

	public ushort NewSkill { get; set; }

	public int Trailing { get; set; }

	public ReplaceSkillAck()
	{
		this.Code = new ReturnCode(0, "");
	}

	static ReplaceSkillAck()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
