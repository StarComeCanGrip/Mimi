using System.Runtime.CompilerServices;
using Mimi.Security.Deobfuscation;


namespace Mimi.Security.Hardening;

public sealed class IpcEnvelope
{

	public int V { get; set; }

	public string Channel { get; set; }

	public long Seq { get; set; }

	public string Nonce { get; set; }

	public long Ts { get; set; }

	public string Body { get; set; }

	public string Mac { get; set; }

	public IpcEnvelope()
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.V = 1;
		this.Channel = "";
		this.Nonce = "";
		this.Body = "";
		this.Mac = "";
	}

	static IpcEnvelope()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
