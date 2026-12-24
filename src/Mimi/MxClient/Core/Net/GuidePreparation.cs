using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net;

public sealed class GuidePreparation : IDisposable
{
	private readonly bool Naxg06EA0qK;

	private int d11g0oCL55Z;

	public bool Enabled
	{
		get
		{
			if (Naxg06EA0qK)
			{
				return Volatile.Read(in d11g0oCL55Z) == 0;
			}
			return false;
		}
	}

	public bool Isolated
	{
		get
		{
			if (Enabled)
			{
				return Nonce.Length != 0;
			}
			return false;
		}
	}

	public string Nonce { get; }

	public string VersionStamp { get; }

	public string Error { get; }

	public string LegacyWarning { get; }

	private Action? xYjg0rQZmCg;

	internal string FlashVars
	{
		get
		{
			if (!Enabled)
			{
				return "";
			}
			if (!Isolated)
			{
				return "&tianjiGuideOfficial=1";
			}
			return "&tianjiGuideNonce=" + Nonce + "&tianjiGuideStamp=" + VersionStamp;
		}
	}

	private GuidePreparation(bool enabled, string nonce, string stamp, string error, string warning, Action? cleanup)
	{
		Naxg06EA0qK = enabled;
		this.Nonce = nonce;
		this.VersionStamp = stamp;
		this.Error = error;
		this.LegacyWarning = warning;
		xYjg0rQZmCg = cleanup;
	}

	internal static GuidePreparation emBg0uVhjm6(string P_0, string P_1, string P_2, Action P_3)
	{
		if (!Regex.IsMatch(P_0, "^[0-9a-f]{32}$") || !Regex.IsMatch(P_1, "^[0-9]{1,20}$"))
		{
			throw new ArgumentException("指南本次准备参数无效");
		}
		return new GuidePreparation(enabled: true, P_0, P_1, "", P_2, P_3);
	}

	internal static GuidePreparation KOKg0K0A5aD(string P_0)
	{
		return new GuidePreparation(enabled: false, "", "", P_0, "", null);
	}

	internal static GuidePreparation f3kg0Pdg3LN()
	{
		return new GuidePreparation(enabled: true, "", "", "", "", null);
	}

	public void Dispose()
	{
		if (Interlocked.Exchange(ref d11g0oCL55Z, 1) == 0)
		{
			Interlocked.Exchange(ref xYjg0rQZmCg, null)?.Invoke();
		}
	}

	static GuidePreparation()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
