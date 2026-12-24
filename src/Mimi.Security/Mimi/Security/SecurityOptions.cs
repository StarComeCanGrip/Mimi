using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mimi.Security.Deobfuscation;

using Mimi.Security.Diagnostics;

namespace Mimi.Security;

public sealed class SecurityOptions
{

	public string AppRoot { get; init; }

	public string StateRoot { get; init; }

	public ProtectionLevel LicenseLevel { get; init; }

	public ProtectionLevel IntegrityLevel { get; init; }

	public ProtectionLevel AntiDebugLevel { get; init; }

	public ProtectionLevel AntiDumpLevel { get; init; }

	public string? LicensePublicKeyB64 { get; init; }

	public string? ManifestPublicKeyB64 { get; init; }

	public string? ScriptKeyB64 { get; init; }

	public string? Issuer { get; init; }

	public TimeSpan ClockTolerance { get; init; }

	public TimeSpan ForwardJumpThreshold { get; init; }

	public bool VmDegradeOnly { get; init; }

	public string LogPath => Path.Combine(StateRoot, "security.log");

	public string LicenseCachePath => Path.Combine(StateRoot, "license.cache");

	public string ClockStatePath => Path.Combine(StateRoot, "clock.state");

	public string RevocationsPath => Path.Combine(StateRoot, "revocations.json");

	public static string DefaultStateRoot()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Tianji", "security");
	}

	public SecurityLog CreateLog(long maxBytes = 2097152L, int keep = 3)
	{
		return new SecurityLog(LogPath, maxBytes, keep);
	}

	public static SecurityOptions FromEnvironment()
	{
		ProtectionLevel? protectionLevel = ParseLevel(Environment.GetEnvironmentVariable("TIANJI_SECURITY_MODE"));
		return new SecurityOptions
		{
			StateRoot = (iB3m7sroT("TIANJI_STATE_DIR") ?? DefaultStateRoot()),
			LicenseLevel = (ParseLevel(iB3m7sroT("TIANJI_LICENSE_MODE")) ?? protectionLevel ?? ProtectionLevel.Report),
			IntegrityLevel = (ParseLevel(iB3m7sroT("TIANJI_INTEGRITY_MODE")) ?? protectionLevel ?? ProtectionLevel.Report),
			AntiDebugLevel = (ParseLevel(iB3m7sroT("TIANJI_ANTIDEBUG_MODE")) ?? protectionLevel ?? ProtectionLevel.Report),
			AntiDumpLevel = (ParseLevel(iB3m7sroT("TIANJI_ANTIDUMP_MODE")) ?? protectionLevel ?? ProtectionLevel.Report),
			LicensePublicKeyB64 = iB3m7sroT("TIANJI_LICENSE_PUBKEY"),
			ManifestPublicKeyB64 = iB3m7sroT("TIANJI_MANIFEST_PUBKEY"),
			ScriptKeyB64 = iB3m7sroT("TIANJI_SCRIPT_HMAC_KEY"),
			Issuer = (iB3m7sroT("TIANJI_ISSUER") ?? "tianji")
		};
	}

	private static string? iB3m7sroT(string P_0)
	{
		string environmentVariable = Environment.GetEnvironmentVariable(P_0);
		if (!string.IsNullOrWhiteSpace(environmentVariable))
		{
			return environmentVariable.Trim();
		}
		return null;
	}

	public static ProtectionLevel? ParseLevel(string? raw)
	{
		string text = raw?.Trim().ToLowerInvariant();
		if (text != null)
		{
			switch (text.Length)
			{
			case 2:
			case 5:
				break;
			case 3:
				if (!(text == "off"))
				{
					break;
				}
				goto IL_0002;
			case 6:
			{
				char c = text[0];
				if (c != 'r')
				{
					if (c != 's' || !(text == "strict"))
					{
						break;
					}
					goto IL_0024;
				}
				if (!(text == "report"))
				{
					break;
				}
				goto IL_0061;
			}
			case 1:
				switch (text[0])
				{
				case '0':
					break;
				default:
					goto end_IL_0101;
				case '2':
					goto IL_0024;
				case '1':
					goto IL_0061;
				}
				goto IL_0002;
			case 7:
				if (!(text == "enforce"))
				{
					break;
				}
				goto IL_0024;
			case 4:
			{
				char c = text[0];
				if (c != 'n')
				{
					if (c != 'w' || !(text == "warn"))
					{
						break;
					}
					goto IL_0061;
				}
				if (!(text == "none"))
				{
					break;
				}
				goto IL_0002;
			}
			default:
				{
					break;
				}
				IL_0061:
				return ProtectionLevel.Report;
				IL_0024:
				return ProtectionLevel.Enforce;
				IL_0002:
				return ProtectionLevel.Off;
				end_IL_0101:
				break;
			}
		}
		return null;
	}

	public SecurityOptions()
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.AppRoot = AppContext.BaseDirectory;
		this.StateRoot = DefaultStateRoot();
		this.LicenseLevel = ProtectionLevel.Report;
		this.IntegrityLevel = ProtectionLevel.Report;
		this.AntiDebugLevel = ProtectionLevel.Report;
		this.AntiDumpLevel = ProtectionLevel.Report;
		this.Issuer = "tianji";
		this.ClockTolerance = TimeSpan.FromHours(6.0);
		this.ForwardJumpThreshold = TimeSpan.FromDays(30.0);
		this.VmDegradeOnly = true;
	}

	static SecurityOptions()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
