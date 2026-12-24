using System.Runtime.CompilerServices;
using Mimi.Security.Deobfuscation;


namespace Mimi.Security.Licensing;

public sealed class ClockState
{

	public int V { get; set; }

	public long LastTrustedUnix { get; set; }

	public long HighWaterUnix { get; set; }

	public long Mono { get; set; }

	public long LastSeenUnix { get; set; }

	public bool RollbackFlag { get; set; }

	public ClockState()
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.V = 1;
	}

	static ClockState()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
