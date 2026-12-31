using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;

namespace MxClient.Core.Combat;

internal static class DeepSeekApiKeyStore
{
	private static readonly byte[] Entropy = Encoding.UTF8.GetBytes("Mimi.DeepSeek.ApiKey.v1");
	internal static string FilePath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
		"Mimi", "deepseek-key.bin");

	internal static string? Load(string? filePath = null)
	{
		string path = filePath ?? FilePath;
		if (!File.Exists(path)) return null;
		byte[] encrypted = File.ReadAllBytes(path);
		byte[] clear = Transform(encrypted, protect: false);
		try
		{
			string key = Encoding.UTF8.GetString(clear).Trim();
			return key.Length == 0 ? null : key;
		}
		finally { CryptographicOperations.ZeroMemory(clear); }
	}

	internal static void Save(string key, string? filePath = null)
	{
		if (string.IsNullOrWhiteSpace(key)) throw new ArgumentException("DeepSeek API key cannot be empty", nameof(key));
		byte[] clear = Encoding.UTF8.GetBytes(key.Trim());
		byte[] encrypted;
		try { encrypted = Transform(clear, protect: true); }
		finally { CryptographicOperations.ZeroMemory(clear); }
		string path = filePath ?? FilePath;
		string directory = Path.GetDirectoryName(path)!;
		Directory.CreateDirectory(directory);
		string temporary = path + ".tmp-" + Guid.NewGuid().ToString("N");
		try
		{
			File.WriteAllBytes(temporary, encrypted);
			File.Move(temporary, path, overwrite: true);
		}
		finally
		{
			CryptographicOperations.ZeroMemory(encrypted);
			try { File.Delete(temporary); } catch { }
		}
	}

	private static byte[] Transform(byte[] input, bool protect)
	{
		DataBlob inputBlob = default, entropyBlob = default, outputBlob = default;
		try
		{
			inputBlob = Allocate(input);
			entropyBlob = Allocate(Entropy);
			bool success = protect
				? CryptProtectData(ref inputBlob, null, ref entropyBlob, IntPtr.Zero, IntPtr.Zero, 1, out outputBlob)
				: CryptUnprotectData(ref inputBlob, IntPtr.Zero, ref entropyBlob, IntPtr.Zero, IntPtr.Zero, 1, out outputBlob);
			if (!success) throw new CryptographicException(Marshal.GetLastWin32Error());
			var result = new byte[outputBlob.Length];
			Marshal.Copy(outputBlob.Data, result, 0, result.Length);
			return result;
		}
		finally
		{
			Free(ref inputBlob);
			Free(ref entropyBlob);
			Free(ref outputBlob, windowsOwned: true);
		}
	}

	private static DataBlob Allocate(byte[] value)
	{
		IntPtr pointer = Marshal.AllocHGlobal(value.Length);
		Marshal.Copy(value, 0, pointer, value.Length);
		return new DataBlob { Length = value.Length, Data = pointer };
	}

	private static void Free(ref DataBlob blob)
	{
		if (blob.Data == IntPtr.Zero) return;
		if (blob.Length > 0)
		{
			var zeros = new byte[blob.Length];
			Marshal.Copy(zeros, 0, blob.Data, zeros.Length);
		}
		Marshal.FreeHGlobal(blob.Data);
		blob = default;
	}

	private static void Free(ref DataBlob blob, bool windowsOwned)
	{
		if (blob.Data == IntPtr.Zero) return;
		if (windowsOwned) LocalFree(blob.Data);
		else Free(ref blob);
	}

	[StructLayout(LayoutKind.Sequential)]
	private struct DataBlob
	{
		internal int Length;
		internal IntPtr Data;
	}

	[DllImport("crypt32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
	private static extern bool CryptProtectData(ref DataBlob input, string? description, ref DataBlob entropy,
		IntPtr reserved, IntPtr prompt, int flags, out DataBlob output);

	[DllImport("crypt32.dll", SetLastError = true)]
	private static extern bool CryptUnprotectData(ref DataBlob input, IntPtr description, ref DataBlob entropy,
		IntPtr reserved, IntPtr prompt, int flags, out DataBlob output);

	[DllImport("kernel32.dll")]
	private static extern IntPtr LocalFree(IntPtr memory);
}
