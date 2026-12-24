using System.Runtime.CompilerServices;
using Mimi.Security.Deobfuscation;


namespace Mimi.Security.Licensing;

public sealed class RevocationEntry
{

	public string Sub { get; set; }

	public int Epoch { get; set; }

	public string Reason { get; set; }

	public long At { get; set; }

	public RevocationEntry()
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Sub = "";
		this.Reason = "";
	}

	static RevocationEntry()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
