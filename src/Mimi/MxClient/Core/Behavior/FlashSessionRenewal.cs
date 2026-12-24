using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior;

public readonly record struct FlashSessionRenewal(
    string Epoch,
    uint Account,
    string Key,
    uint Revision,
    int AgeMs)
{

	public bool FreshFor(uint account)
	{
		if (Account == account && account != 0 && Revision != 0)
		{
			int ageMs = AgeMs;
			if (ageMs >= 0)
			{
				return ageMs < 1200000;
			}
			return false;
		}
		return false;
	}

	public static bool TryParse(string? text, out FlashSessionRenewal state)
	{
		state = default(FlashSessionRenewal);
		if (text == null || text.Length > 160)
		{
			return false;
		}
		string[] array = text.Split('|');
		if (array.Length != 5 || array[0].Length > 24)
		{
			return false;
		}
		string[] array2 = array[0].Split('-');
		uint result;
		uint result2 = default(uint);
		bool flag = array2.Length != 2 || !uint.TryParse(array2[0], NumberStyles.None, CultureInfo.InvariantCulture, out result) || !uint.TryParse(array2[1], NumberStyles.None, CultureInfo.InvariantCulture, out result) || !uint.TryParse(array[1], NumberStyles.None, CultureInfo.InvariantCulture, out result2) || result2 == 0;
		if (!flag)
		{
			int length = array[2].Length;
			bool flag2 = ((length == 40 || length == 64) ? true : false);
			flag = !flag2;
		}
		if (flag || !array[2].All(char.IsAsciiHexDigit) || !uint.TryParse(array[3], NumberStyles.None, CultureInfo.InvariantCulture, out var result3) || result3 == 0 || !int.TryParse(array[4], NumberStyles.None, CultureInfo.InvariantCulture, out var result4))
		{
			return false;
		}
		state = new FlashSessionRenewal(array[0], result2, array[2], result3, result4);
		return true;
	}

	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(38, 2);
		defaultInterpolatedStringHandler.AppendLiteral("FlashSessionRenewal(Revision=");
		defaultInterpolatedStringHandler.AppendFormatted(Revision);
		defaultInterpolatedStringHandler.AppendLiteral(", AgeMs=");
		defaultInterpolatedStringHandler.AppendFormatted(AgeMs);
		defaultInterpolatedStringHandler.AppendLiteral(")");
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	static FlashSessionRenewal()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

