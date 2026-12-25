using System.Runtime.CompilerServices;


namespace MxClient.Core.Combat;

public sealed class ResLoadedAck
{

	public ReturnCode Code { get; set; }

	public int Trailing { get; set; }

	public ResLoadedAck()
	{
		this.Code = new ReturnCode(0, "");
	}
}
