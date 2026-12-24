using System;
using System.Text;
using Mimi.Security.Deobfuscation;

namespace Mimi.Security.Crypto;

public static class Base64Url
{

	public static string Encode(ReadOnlySpan<byte> bytes)
	{
		return Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-')
			.Replace('/', '_');
	}

	public static string EncodeUtf8(string value)
	{
		return Encode(Encoding.UTF8.GetBytes(value));
	}

	public static byte[] Decode(string value)
	{
		ArgumentNullException.ThrowIfNull(value, "value");
		string text = value.Replace('-', '+').Replace('_', '/').Trim();
		text = text.PadRight(text.Length + (4 - text.Length % 4) % 4, '=');
		return Convert.FromBase64String(text);
	}

	public static bool TryDecode(string? value, out byte[] bytes)
	{
		bytes = Array.Empty<byte>();
		if (!string.IsNullOrWhiteSpace(value))
		{
			try
			{
				bytes = Decode(value);
				return true;
			}
			catch (FormatException)
			{
				return false;
			}
		}
		return false;
	}

	static Base64Url()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
