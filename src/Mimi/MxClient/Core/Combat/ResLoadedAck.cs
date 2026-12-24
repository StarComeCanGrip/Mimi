using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class ResLoadedAck
{

	public ReturnCode Code { get; set; }

	public int Trailing { get; set; }

	public ResLoadedAck()
	{
		this.Code = new ReturnCode(0, "");
	}

	static ResLoadedAck()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
