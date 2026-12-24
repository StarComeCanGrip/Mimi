using System;
using System.Buffers.Binary;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;

namespace MxClient.Core.Resources;

internal static class NavigationIconValidator
{

	internal static bool PHvgGOnuSrR(string? P_0)
	{
		if (P_0 != null)
		{
			return Regex.IsMatch(P_0, "^[a-f0-9]{64}\\.png$");
		}
		return false;
	}

	internal static bool w2fgGDAFMXi(ReadOnlySpan<byte> P_0)
	{
		int length = P_0.Length;
		if (length >= 33 && length <= 3145728 && P_0.Slice(0, 8).SequenceEqual(new byte[8] { 137, 80, 78, 71, 13, 10, 26, 10 }))
		{
			if (P_0.Slice(12, 4).SequenceEqual("IHDR"u8) && BinaryPrimitives.ReadInt32BigEndian(P_0.Slice(16, 4)) == 960)
			{
				return BinaryPrimitives.ReadInt32BigEndian(P_0.Slice(20, 4)) == 560;
			}
		}
		return false;
	}

	static NavigationIconValidator()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
