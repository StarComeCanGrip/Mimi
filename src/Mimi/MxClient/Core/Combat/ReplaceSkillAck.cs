using System.Runtime.CompilerServices;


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
}
