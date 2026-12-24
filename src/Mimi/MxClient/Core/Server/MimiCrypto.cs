using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Server;

public static class MimiCrypto
{
	public static string BuildManifestPayload(string version, string channel, int schemaVersion, string minClient, string createdAt, IEnumerable<(string Path, string Sha256, long Size)> files)
	{
		StringBuilder stringBuilder = new StringBuilder(256);
		stringBuilder.Append('{');
		stringBuilder.Append("\"version\":").Append(RdIy2GirEVK(version)).Append(',');
		stringBuilder.Append("\"channel\":").Append(RdIy2GirEVK(channel)).Append(',');
		stringBuilder.Append("\"schemaVersion\":").Append(schemaVersion.ToString(CultureInfo.InvariantCulture)).Append(',');
		stringBuilder.Append("\"minClient\":").Append(RdIy2GirEVK(minClient)).Append(',');
		stringBuilder.Append("\"createdAt\":").Append(RdIy2GirEVK(createdAt)).Append(',');
		stringBuilder.Append("\"files\":[");
		bool flag = true;
		foreach (var item in files.OrderBy<(string, string, long), string>(((string Path, string Sha256, long Size) f) => f.Path, StringComparer.Ordinal))
		{
			if (!flag)
			{
				stringBuilder.Append(',');
			}
			flag = false;
			stringBuilder.Append('{');
			stringBuilder.Append("\"path\":").Append(RdIy2GirEVK(item.Item1)).Append(',');
			stringBuilder.Append("\"sha256\":").Append(RdIy2GirEVK(item.Item2.ToLowerInvariant())).Append(',');
			stringBuilder.Append("\"size\":").Append(item.Item3.ToString(CultureInfo.InvariantCulture));
			stringBuilder.Append('}');
		}
		stringBuilder.Append("]}");
		return stringBuilder.ToString();
	}

	public static bool Verify(string publicKeyBase64, byte[] data, string signatureBase64Url)
	{
		if (!string.IsNullOrWhiteSpace(publicKeyBase64))
		{
			try
			{
				using ECDsa eCDsa = ECDsa.Create();
				eCDsa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKeyBase64), out var _);
				return eCDsa.VerifyData(data, DecodeBase64Url(signatureBase64Url), HashAlgorithmName.SHA256, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
			}
			catch (Exception)
			{
				return false;
			}
		}
		return false;
	}

	public static byte[] DecodeBase64Url(string value)
	{
		string text = value.Replace('-', '+').Replace('_', '/');
		return Convert.FromBase64String(text.PadRight(text.Length + (4 - text.Length % 4) % 4, '='));
	}

	public static string EncodeBase64Url(ReadOnlySpan<byte> bytes)
	{
		return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-')
			.Replace('/', '_');
	}

	private static string RdIy2GirEVK(string P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(P_0.Length + 2);
		stringBuilder.Append('"');
		foreach (char c in P_0)
		{
			switch (c)
			{
			case '\v':
			case '\f':
				if (c < ' ')
				{
					stringBuilder.Append('\\');
					stringBuilder.Append('u');
					int num = c;
					stringBuilder.Append(num.ToString("x4", CultureInfo.InvariantCulture));
				}
				else
				{
					stringBuilder.Append(c);
				}
				break;
			case '\r':
				stringBuilder.Append('\\');
				stringBuilder.Append('r');
				break;
			default:
				if (c != '\\')
				{
					goto case '\v';
				}
				stringBuilder.Append('\\');
				stringBuilder.Append('\\');
				break;
			case '\n':
				stringBuilder.Append('\\');
				stringBuilder.Append('n');
				break;
			case '\t':
				stringBuilder.Append('\\');
				stringBuilder.Append('t');
				break;
			case '"':
				stringBuilder.Append('"');
				break;
			}
		}
		stringBuilder.Append('"');
		return stringBuilder.ToString();
	}

	static MimiCrypto()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
