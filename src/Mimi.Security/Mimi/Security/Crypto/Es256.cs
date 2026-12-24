using System;
using System.Security.Cryptography;
using System.Text;
using Mimi.Security.Deobfuscation;

namespace Mimi.Security.Crypto;

public static class Es256
{
	public const string Alg = "ES256";

	public static bool Verify(string publicKeyB64, ReadOnlySpan<byte> data, string signatureBase64Url)
	{
		if (string.IsNullOrWhiteSpace(publicKeyB64))
		{
			return false;
		}
		if (!Base64Url.TryDecode(signatureBase64Url, out byte[] bytes))
		{
			return false;
		}
		if (bytes.Length == 64)
		{
			try
			{
				using ECDsa eCDsa = ECDsa.Create();
				eCDsa.ImportSubjectPublicKeyInfo(Convert.FromBase64String(publicKeyB64), out var _);
				return eCDsa.VerifyData(data, bytes, HashAlgorithmName.SHA256, DSASignatureFormat.IeeeP1363FixedFieldConcatenation);
			}
			catch (CryptographicException)
			{
				return false;
			}
		}
		return false;
	}

	public static string Sign(ECDsa key, ReadOnlySpan<byte> data)
	{
		return Base64Url.Encode(key.SignData(data, HashAlgorithmName.SHA256, DSASignatureFormat.IeeeP1363FixedFieldConcatenation));
	}

	public static string ExportPublicKey(ECDsa key)
	{
		return Convert.ToBase64String(key.ExportSubjectPublicKeyInfo());
	}

	public static string KeyId(string publicKeyB64, string prefix)
	{
		byte[] inArray = SHA256.HashData(Convert.FromBase64String(publicKeyB64));
		return prefix + Convert.ToHexString(inArray).Substring(0, 10).ToLowerInvariant();
	}

	public static bool FixedTimeEquals(ReadOnlySpan<byte> a, ReadOnlySpan<byte> b)
	{
		return CryptographicOperations.FixedTimeEquals(a, b);
	}

	public static bool FixedTimeEqualsHex(string a, string b)
	{
		if (a.Length != b.Length)
		{
			return false;
		}
		return CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(a.ToLowerInvariant()), Encoding.ASCII.GetBytes(b.ToLowerInvariant()));
	}

	static Es256()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
