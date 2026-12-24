using System;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public static class CombatText
{
	public static readonly Encoding Gb;

	static CombatText()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Encoding gb;
		try
		{
			Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
			gb = Encoding.GetEncoding("GB18030");
		}
		catch
		{
			gb = Encoding.Latin1;
		}
		Gb = gb;
	}

	public static string Decode(ReadOnlySpan<byte> bytes)
	{
		return Gb.GetString(bytes);
	}

	public static byte[] Encode(string value)
	{
		return Gb.GetBytes(value);
	}
}
