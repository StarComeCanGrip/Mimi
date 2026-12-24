using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Server;

public static class MimiServerConfig
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope23_0
	{
		public List<string> pf40jv5N4IU;
	}

	[CompilerGenerated]
	private sealed class CallbackScope23_1
	{
		public string YaT0jj1w1Gu;

		public CallbackScope23_1()
		{
		}

		static CallbackScope23_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope26_0
	{
		public List<string> yYC0jZ9ZgpC;
	}

	[CompilerGenerated]
	private sealed class CallbackScope26_1
	{
		public string pd30jmuQbvr;

		public CallbackScope26_1()
		{
		}

		static CallbackScope26_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const string LicenseUrlEnv = "TIANJI_LICENSE_URL";

	public const string UpdateUrlEnv = "TIANJI_UPDATE_URL";

	public const string LicenseKeyEnv = "TIANJI_LICENSE_PUBKEY";

	public const string ManifestKeyEnv = "TIANJI_UPDATE_PUBKEY";

	public const string LicenseCacheEnv = "TIANJI_LICENSE_CACHE";

	public const string EmbeddedLicensePublicKey = "__TIANJI_LICENSE_PUBKEY_B64__";

	public const string EmbeddedManifestPublicKey = "__TIANJI_MANIFEST_PUBKEY_B64__";

	public const string AltServerBaseUrl = "https://license.tianjiclient.top";

	[CompilerGenerated]
	private static string? eV2y2THdxqs;

	[CompilerGenerated]
	private static string? bshy2AXORkJ;

	[CompilerGenerated]
	private static Func<AppConfig?>? Ylhy217Tlcq;

	public static string? RuntimePreferredBaseUrl
	{
		[CompilerGenerated]
		get
		{
			return eV2y2THdxqs;
		}
		[CompilerGenerated]
		set
		{
			eV2y2THdxqs = value;
		}
	}

	public static string? RuntimePreferredUpdateBaseUrl
	{
		[CompilerGenerated]
		get
		{
			return bshy2AXORkJ;
		}
		[CompilerGenerated]
		set
		{
			bshy2AXORkJ = value;
		}
	}

	public static string? LicenseBaseUrl => MxClient.Core.Privacy.LocalTestPrivacy.OperatorServicesDisabled ? null : BmBy29X6Z7P(Environment.GetEnvironmentVariable("TIANJI_LICENSE_URL")) ?? BmBy29X6Z7P(RuntimePreferredBaseUrl) ?? BmBy29X6Z7P(vwgy22q9GbD()) ?? BmBy29X6Z7P("https://api.sqcutter.com");

	public static Func<AppConfig?>? ConfigAccessor
	{
		[CompilerGenerated]
		get
		{
			return Ylhy217Tlcq;
		}
		[CompilerGenerated]
		set
		{
			Ylhy217Tlcq = value;
		}
	}

	public static string? UpdateBaseUrl
	{
		get
		{
			if (MxClient.Core.Privacy.LocalTestPrivacy.OperatorServicesDisabled) return null;
			return BmBy29X6Z7P(Environment.GetEnvironmentVariable("TIANJI_UPDATE_URL")) ?? BmBy29X6Z7P(RuntimePreferredUpdateBaseUrl) ?? BmBy29X6Z7P("https://api.sqcutter.com");
		}
	}

	public static string? LicensePublicKey => ENyy2kMEPeu(Environment.GetEnvironmentVariable("TIANJI_LICENSE_PUBKEY")) ?? ENyy2kMEPeu("__TIANJI_LICENSE_PUBKEY_B64__") ?? ENyy2kMEPeu("MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAEeW/uPrFpl8JPEwYbra2uGePFDE8LnKad+mZGnJqXXPHm3ZUjoXqkjmIGg1h3PdhyYQq94y2aIxqBoPlCPkaXjA==");

	public static string? ManifestPublicKey
	{
		get
		{
			return ENyy2kMEPeu(Environment.GetEnvironmentVariable("TIANJI_UPDATE_PUBKEY")) ?? ENyy2kMEPeu("__TIANJI_MANIFEST_PUBKEY_B64__") ?? ENyy2kMEPeu("MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAERK7U3DPerFk5PEfxrkYxkABHdscrYF5YVg17xfcIB9NtYdcaZDDHr0cokkDpubbJv4Zglk2ugnQyDIoEUbYvxw==");
		}
	}

	public static bool LicenseEnabled => LicenseBaseUrl != null;

	public static bool UpdateEnabled => UpdateBaseUrl != null;

	public static TimeSpan HttpTimeout
	{
		get
		{
			if (!int.TryParse(Environment.GetEnvironmentVariable("TIANJI_SERVER_TIMEOUT_SEC"), out var result) || result < 1 || result > 120)
			{
				return TimeSpan.FromSeconds(8.0);
			}
			return TimeSpan.FromSeconds(result);
		}
	}

	public static string LicenseCachePath
	{
		get
		{
			string environmentVariable = Environment.GetEnvironmentVariable("TIANJI_LICENSE_CACHE");
			if (!string.IsNullOrWhiteSpace(environmentVariable))
			{
				if (AppConfig.gWZyIBEQE4c() <= 1)
				{
					return environmentVariable.Trim();
				}
				string fullPath = Path.GetFullPath(environmentVariable.Trim());
				return Path.Combine(AppConfig.WRryIWlI1Si(Path.GetDirectoryName(fullPath), AppConfig.gWZyIBEQE4c()), Path.GetFileName(fullPath));
			}
			return Path.Combine(AppConfig.gJ1yIUQ1wcR(), "license-server.json");
		}
	}

	private static string? vwgy22q9GbD()
	{
		try
		{
			AppConfig appConfig = ConfigAccessor?.Invoke();
			string text = appConfig?.PreferredLicenseBaseUrl;
			if (text != null && text.Length > 0)
			{
				DateTimeOffset? preferredLicenseBaseUrlAt = appConfig.PreferredLicenseBaseUrlAt;
				if (preferredLicenseBaseUrlAt.HasValue)
				{
					DateTimeOffset valueOrDefault = preferredLicenseBaseUrlAt.GetValueOrDefault();
					if (valueOrDefault > DateTimeOffset.UtcNow.AddDays(-30.0))
					{
						return text;
					}
				}
			}
		}
		catch
		{
		}
		return null;
	}

	public static IReadOnlyList<string> LicenseBaseUrlCandidates(AppConfig? config)
	{
		if (MxClient.Core.Privacy.LocalTestPrivacy.OperatorServicesDisabled)
		{
			return Array.Empty<string>();
		}
		string text = BmBy29X6Z7P(Environment.GetEnvironmentVariable("TIANJI_LICENSE_URL"));
		if (text != null)
		{
			return new string[1] { text };
		}
		CallbackScope23_0 _003C_003Ec__DisplayClass23_2 = default(CallbackScope23_0);
		_003C_003Ec__DisplayClass23_2.pf40jv5N4IU = new List<string>(3);
		string text2 = config?.PreferredLicenseBaseUrl;
		if (!string.IsNullOrWhiteSpace(text2))
		{
			DateTimeOffset? dateTimeOffset = config?.PreferredLicenseBaseUrlAt;
			if (dateTimeOffset.HasValue)
			{
				DateTimeOffset valueOrDefault = dateTimeOffset.GetValueOrDefault();
				if (valueOrDefault > DateTimeOffset.UtcNow.AddDays(-30.0))
				{
					x0vy2phCyNC(BmBy29X6Z7P(text2), ref _003C_003Ec__DisplayClass23_2);
				}
			}
		}
		x0vy2phCyNC(BmBy29X6Z7P("https://api.sqcutter.com"), ref _003C_003Ec__DisplayClass23_2);
		x0vy2phCyNC("https://license.tianjiclient.top", ref _003C_003Ec__DisplayClass23_2);
		return _003C_003Ec__DisplayClass23_2.pf40jv5N4IU;
	}

	public static IReadOnlyList<string> UpdateBaseUrls()
	{
		if (MxClient.Core.Privacy.LocalTestPrivacy.OperatorServicesDisabled)
		{
			return Array.Empty<string>();
		}
		string text = BmBy29X6Z7P(Environment.GetEnvironmentVariable("TIANJI_UPDATE_URL"));
		if (text != null)
		{
			return new string[1] { text };
		}
		CallbackScope26_0 _003C_003Ec__DisplayClass26_2 = default(CallbackScope26_0);
		_003C_003Ec__DisplayClass26_2.yYC0jZ9ZgpC = new List<string>(3);
		kPsy2sFECAl(BmBy29X6Z7P(RuntimePreferredUpdateBaseUrl), ref _003C_003Ec__DisplayClass26_2);
		kPsy2sFECAl(BmBy29X6Z7P("https://api.sqcutter.com"), ref _003C_003Ec__DisplayClass26_2);
		kPsy2sFECAl("https://license.tianjiclient.top", ref _003C_003Ec__DisplayClass26_2);
		return _003C_003Ec__DisplayClass26_2.yYC0jZ9ZgpC;
	}

	private static string? BmBy29X6Z7P(string? P_0)
	{
		string text = P_0?.Trim().TrimEnd('/');
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		if (Uri.TryCreate(text, UriKind.Absolute, out Uri result))
		{
			if (result.Scheme == Uri.UriSchemeHttp || result.Scheme == Uri.UriSchemeHttps)
			{
				return text;
			}
		}
		return null;
	}

	private static string? ENyy2kMEPeu(string? P_0)
	{
		string text = P_0?.Trim();
		if (string.IsNullOrEmpty(text) || text.StartsWith("__", StringComparison.Ordinal))
		{
			return null;
		}
		return text;
	}

	[CompilerGenerated]
	internal static void x0vy2phCyNC(string? P_0, ref CallbackScope23_0 P_1)
	{
		CallbackScope23_1 CS_0024_003C_003E8__locals4 = new CallbackScope23_1();
		CS_0024_003C_003E8__locals4.YaT0jj1w1Gu = P_0;
		if (CS_0024_003C_003E8__locals4.YaT0jj1w1Gu != null)
		{
			if (P_1.pf40jv5N4IU.Any((string x) => string.Equals(x, CS_0024_003C_003E8__locals4.YaT0jj1w1Gu, StringComparison.OrdinalIgnoreCase)))
			{
			}
			else
			{
				P_1.pf40jv5N4IU.Add(CS_0024_003C_003E8__locals4.YaT0jj1w1Gu);
			}
		}
	}

	[CompilerGenerated]
	internal static void kPsy2sFECAl(string? P_0, ref CallbackScope26_0 P_1)
	{
		CallbackScope26_1 CS_0024_003C_003E8__locals4 = new CallbackScope26_1();
		CS_0024_003C_003E8__locals4.pd30jmuQbvr = P_0;
		if (CS_0024_003C_003E8__locals4.pd30jmuQbvr == null)
		{
		}
		else if (!P_1.yYC0jZ9ZgpC.Any((string x) => string.Equals(x, CS_0024_003C_003E8__locals4.pd30jmuQbvr, StringComparison.OrdinalIgnoreCase)))
		{
			P_1.yYC0jZ9ZgpC.Add(CS_0024_003C_003E8__locals4.pd30jmuQbvr);
		}
	}

	static MimiServerConfig()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
