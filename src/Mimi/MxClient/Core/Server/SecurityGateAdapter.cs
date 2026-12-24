using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

using Mimi.Security;
using Mimi.Security.Editions;
using Mimi.Security.Licensing;

namespace MxClient.Core.Server;

public static class SecurityGateAdapter
{
	public const string EnableEnv = "TIANJI_SECURITY_GATE";

	private static readonly object aDdyNcDbi56;

	private static LicenseGate? AYRyNrQVmUe;

	[CompilerGenerated]
	private static LicenseDecision? JSMyN5qu3bP;

	public static bool Enabled
	{
		get
		{
			string? environmentVariable = Environment.GetEnvironmentVariable("TIANJI_SECURITY_GATE");
			object obj;
			if (environmentVariable == null)
			{
				obj = null;
			}
			else
			{
				obj = environmentVariable.Trim();
			}
			string text = (string)obj;
			if (text != null)
			{
				if (!text.Equals("1", StringComparison.OrdinalIgnoreCase) && !text.Equals("true", StringComparison.OrdinalIgnoreCase) && !text.Equals("on", StringComparison.OrdinalIgnoreCase))
				{
					return text.Equals("enforce", StringComparison.OrdinalIgnoreCase);
				}
				return true;
			}
			return false;
		}
	}

	public static LicenseGate Gate
	{
		get
		{
			if (AYRyNrQVmUe != null)
			{
				return AYRyNrQVmUe;
			}
			lock (aDdyNcDbi56)
			{
				return AYRyNrQVmUe ?? (AYRyNrQVmUe = yrtyNS89r7K());
			}
		}
	}

	public static LicenseDecision? LastDecision
	{
		[CompilerGenerated]
		get
		{
			return JSMyN5qu3bP;
		}
		[CompilerGenerated]
		private set
		{
			JSMyN5qu3bP = value;
		}
	}

	public static Edition BinaryEdition => Edition.Standard;

	private static LicenseGate yrtyNS89r7K()
	{
		SecurityOptions securityOptions = SecurityOptions.FromEnvironment();
		return new LicenseGate(new SecurityOptions
		{
			StateRoot = securityOptions.StateRoot,
			LicensePublicKeyB64 = (securityOptions.LicensePublicKeyB64 ?? MimiServerConfig.LicensePublicKey),
			ManifestPublicKeyB64 = (securityOptions.ManifestPublicKeyB64 ?? MimiServerConfig.ManifestPublicKey),
			Issuer = securityOptions.Issuer,
			LicenseLevel = securityOptions.LicenseLevel,
			IntegrityLevel = securityOptions.IntegrityLevel,
			AntiDebugLevel = securityOptions.AntiDebugLevel,
			AntiDumpLevel = securityOptions.AntiDumpLevel
		});
	}

	public static LicenseDecision Evaluate(DateTimeOffset? now = null)
	{
		return LastDecision = Gate.Evaluate(now);
	}

	public static bool TryApply(MimiLicense license, out LicenseDecision decision)
	{
		ArgumentNullException.ThrowIfNull(license, "license");
		decision = Evaluate();
		if (decision.AllowLaunch)
		{
			LicenseCacheLoad licenseCacheLoad = Gate.Cache.Load();
			if (!licenseCacheLoad.IsOk)
			{
				return false;
			}
			LicenseCacheRecord record = licenseCacheLoad.Record;
			license.Device = Gate.DeviceTag;
			if (record.LicenseExpiresAt > 0)
			{
				license.Expires = DateTimeOffset.FromUnixTimeSeconds(record.LicenseExpiresAt).LocalDateTime;
			}
			if (license.Activated == default(DateTime) && record.LastVerifiedAt > 0)
			{
				license.Activated = DateTimeOffset.FromUnixTimeSeconds(record.LastVerifiedAt).LocalDateTime;
			}
			return true;
		}
		return false;
	}

	public static bool AcceptServerGrant(string? token, string? keyHint, string? plan, string? licenseId, DateTimeOffset licenseExpiresAt, DateTimeOffset tokenExpiresAt, DateTimeOffset graceUntil, int epoch, DateTimeOffset serverTime, out string error)
	{
		if (!Enabled)
		{
			error = "TIANJI_SECURITY_GATE 未启用";
			return false;
		}
		if (string.IsNullOrWhiteSpace(token))
		{
			error = "token 为空";
			return false;
		}
		return Gate.AcceptServerGrant(token, keyHint ?? "", plan ?? "", licenseId ?? "", licenseExpiresAt.ToUnixTimeSeconds(), tokenExpiresAt.ToUnixTimeSeconds(), graceUntil.ToUnixTimeSeconds(), epoch, serverTime.ToUnixTimeSeconds(), out error);
	}

	public static void MarkRevoked(string reason)
	{
		if (Enabled)
		{
			Gate.MarkRevoked(reason);
		}
	}

	public static TokenClaims? CurrentClaims()
	{
		if (!Enabled)
		{
			return null;
		}
		LicenseCacheLoad licenseCacheLoad = Gate.Cache.Load();
		if (!licenseCacheLoad.IsOk)
		{
			return null;
		}
		string licensePublicKey = MimiServerConfig.LicensePublicKey;
		if (licensePublicKey == null)
		{
			return null;
		}
		return TokenVerifier.Verify(licenseCacheLoad.Record.Token, licensePublicKey, new TokenVerifyOptions("tianji", null, licenseCacheLoad.Record.Device)).Claims;
	}

	public static bool CanInitializeModules()
	{
		if (BinaryEdition != Edition.Pro)
		{
			return false;
		}
		TokenClaims tokenClaims = CurrentClaims();
		if ((object)tokenClaims != null && tokenClaims.HasFeature("pro"))
		{
			return EditionPolicy.MatchesToken(BinaryEdition, tokenClaims);
		}
		return false;
	}

	public static string Describe()
	{
		if (!Enabled)
		{
			return "security-gate: off";
		}
		LicenseDecision licenseDecision = LastDecision ?? Evaluate();
		return "security-gate: " + licenseDecision.Describe() + " | " + Gate.Describe();
	}

	static SecurityGateAdapter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		aDdyNcDbi56 = new object();
	}
}
