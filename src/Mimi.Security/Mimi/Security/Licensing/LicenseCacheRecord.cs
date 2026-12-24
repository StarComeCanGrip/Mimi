using System.Runtime.CompilerServices;
using Mimi.Security.Deobfuscation;


namespace Mimi.Security.Licensing;

public sealed class LicenseCacheRecord
{

	public int V { get; set; }

	public string Token { get; set; }

	public string KeyHint { get; set; }

	public string Device { get; set; }

	public string Plan { get; set; }

	public string LicenseId { get; set; }

	public long LicenseExpiresAt { get; set; }

	public long TokenExpiresAt { get; set; }

	public long GraceUntil { get; set; }

	public long LastVerifiedAt { get; set; }

	public long TrustedTime { get; set; }

	public long Mono { get; set; }

	public int Epoch { get; set; }

	public bool Revoked { get; set; }

	public string LastReason { get; set; }

	public LicenseCacheRecord()
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.V = 1;
		this.Token = "";
		this.KeyHint = "";
		this.Device = "";
		this.Plan = "";
		this.LicenseId = "";
		this.LastReason = "";
	}

	static LicenseCacheRecord()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
