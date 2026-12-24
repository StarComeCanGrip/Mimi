using System;
using System.Security.Cryptography;
using Mimi.Security.Deobfuscation;


namespace Mimi.Security.Modules;

public static class ModuleCrypto
{
	private static readonly byte[] ahRXjJGcUg;

	public const int NonceSize = 12;

	public const int TagSize = 16;

	public static bool IsWrapped(ReadOnlySpan<byte> payload)
	{
		if (payload.Length > ahRXjJGcUg.Length + 12 + 16)
		{
			return payload.Slice(0, ahRXjJGcUg.Length).SequenceEqual(ahRXjJGcUg);
		}
		return false;
	}

	public static bool TryWrap(ReadOnlySpan<byte> plain, ReadOnlySpan<byte> key, out byte[] wrapped, out string error)
	{
		wrapped = Array.Empty<byte>();
		error = "";
		if (key.Length != 32)
		{
			error = "AES-256 需要 32 字节密钥";
			return false;
		}
		bool result;
		try
		{
			byte[] bytes = RandomNumberGenerator.GetBytes(12);
			byte[] array = new byte[plain.Length];
			byte[] array2 = new byte[16];
			using AesGcm aesGcm = new AesGcm(key, 16);
			aesGcm.Encrypt(bytes, plain, array, array2);
			wrapped = new byte[ahRXjJGcUg.Length + 12 + 16 + array.Length];
			ahRXjJGcUg.CopyTo(wrapped, 0);
			bytes.CopyTo(wrapped, ahRXjJGcUg.Length);
			array2.CopyTo(wrapped, ahRXjJGcUg.Length + 12);
			array.CopyTo(wrapped, ahRXjJGcUg.Length + 12 + 16);
			result = true;
		}
		catch (Exception ex)
		{
			error = ex.GetType().Name + ": " + ex.Message;
			result = false;
		}
		return result;
	}

	public static bool TryUnwrap(ReadOnlySpan<byte> payload, ReadOnlySpan<byte> key, out byte[] plain, out string error)
	{
		plain = Array.Empty<byte>();
		error = "";
		if (!IsWrapped(payload))
		{
			plain = payload.ToArray();
			return true;
		}
		if (key.Length == 32)
		{
			try
			{
				ReadOnlySpan<byte> nonce = payload.Slice(ahRXjJGcUg.Length, 12);
				ReadOnlySpan<byte> tag = payload.Slice(ahRXjJGcUg.Length + 12, 16);
				int num2 = ahRXjJGcUg.Length + 12 + 16;
				ReadOnlySpan<byte> ciphertext = payload.Slice(num2, payload.Length - num2);
				plain = new byte[ciphertext.Length];
				using AesGcm aesGcm = new AesGcm(key, 16);
				aesGcm.Decrypt(nonce, ciphertext, tag, plain);
				return true;
			}
			catch (CryptographicException)
			{
				error = "模块解密失败（密钥不符或包被改）";
				plain = Array.Empty<byte>();
				return false;
			}
		}
		error = "模块已加密，但没有 32 字节内容密钥";
		return false;
	}

	static ModuleCrypto()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		ahRXjJGcUg = "TJM1"u8.ToArray();
	}
}
