using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Authentication;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using Mimi.Security.Deobfuscation;


namespace Mimi.Security.Hardening;

public static class TlsPinning
{
	[CompilerGenerated]
	private sealed class CallbackScope3_0
	{
		public TlsPinOptions zV5KhhE7vI;

		public CallbackScope3_0()
		{
			SecurityRuntimeInitializationStub.meGW3LfG2Y();
		}

		static CallbackScope3_0()
		{
			SecurityObfuscationRuntime.PYHwOQkJ5s();
		}
	}

	public static string ComputeSpkiPin(X509Certificate2 certificate)
	{
		byte[] source = certificate.PublicKey.ExportSubjectPublicKeyInfo();
		return "sha256/" + Convert.ToBase64String(SHA256.HashData(source));
	}

	public static bool Matches(X509Certificate2 certificate, IEnumerable<string> pins)
	{
		string b = ComputeSpkiPin(certificate);
		foreach (string pin in pins)
		{
			if (string.Equals(pin?.Trim(), b, StringComparison.Ordinal))
			{
				return true;
			}
		}
		return false;
	}

	public static bool Validate(X509Certificate? certificate, X509Chain? chain, SslPolicyErrors errors, TlsPinOptions options)
	{
		if (certificate == null)
		{
			return false;
		}
		if (!options.HasPins)
		{
			return false;
		}
		X509Certificate2 x509Certificate;
		bool result;
		try
		{
			x509Certificate = new X509Certificate2(certificate);
		}
		catch (CryptographicException)
		{
			result = false;
			goto IL_004f;
		}
		try
		{
			if (!Matches(x509Certificate, options.SpkiPins))
			{
				result = false;
			}
			else if (options.RequireValidChain && errors != SslPolicyErrors.None)
			{
				result = false;
			}
			else
			{
				result = true;
			}
		}
		finally
		{
			x509Certificate.Dispose();
		}
		goto IL_004f;
		IL_004f:
		return result;
	}

	public static SocketsHttpHandler CreateHandler(TlsPinOptions options)
	{
		CallbackScope3_0 CS_0024_003C_003E8__locals4 = new CallbackScope3_0();
		CS_0024_003C_003E8__locals4.zV5KhhE7vI = options;
		ArgumentNullException.ThrowIfNull(CS_0024_003C_003E8__locals4.zV5KhhE7vI, "options");
		return new SocketsHttpHandler
		{
			AllowAutoRedirect = false,
			ConnectTimeout = (CS_0024_003C_003E8__locals4.zV5KhhE7vI.Timeout ?? TimeSpan.FromSeconds(15.0)),
			SslOptions = new SslClientAuthenticationOptions
			{
				EnabledSslProtocols = (SslProtocols.Tls12 | SslProtocols.Tls13),
				RemoteCertificateValidationCallback = (object _, X509Certificate? certificate, X509Chain? chain, SslPolicyErrors errors) => Validate(certificate, chain, errors, CS_0024_003C_003E8__locals4.zV5KhhE7vI)
			}
		};
	}

	static TlsPinning()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
