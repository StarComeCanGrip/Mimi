using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Mimi.Deobfuscation;


namespace MxClient.Core.Server;

public sealed class ServerLicenseState
{

	public string Token { get; set; }

	public string Key { get; set; }

	public string Device { get; set; }

	public string Plan { get; set; }

	public string LicenseId { get; set; }

	public string KeyHint { get; set; }

	public DateTimeOffset LicenseExpiresAt { get; set; }

	public DateTimeOffset TokenExpiresAt { get; set; }

	public DateTimeOffset GraceUntil { get; set; }

	public DateTimeOffset LastVerifiedAt { get; set; }

	public int Epoch { get; set; }

	public string LastReason { get; set; }

	public List<string> SeenNoticeIds { get; set; }

	public string? MinClientVersion { get; set; }

	public string? DownloadHint { get; set; }

	public string? PolicyMessage { get; set; }

	public bool PolicyEnforced { get; set; }

	public List<string> Features { get; set; }

	public int KickEpoch { get; set; }

	public bool Revoked { get; set; }

	[JsonIgnore]
	public int DaysLeft
	{
		get
		{
			if (!(LicenseExpiresAt <= DateTimeOffset.UtcNow))
			{
				return (int)Math.Ceiling((LicenseExpiresAt - DateTimeOffset.UtcNow).TotalDays);
			}
			return 0;
		}
	}

	public ServerLicenseState()
	{
		this.Token = "";
		this.Key = "";
		this.Device = "";
		this.Plan = "";
		this.LicenseId = "";
		this.KeyHint = "";
		this.LastReason = "";
		this.SeenNoticeIds = new List<string>();
		this.Features = new List<string>();
	}

	static ServerLicenseState()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
