using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public readonly record struct FlashPerformanceSample(
    long ElapsedMs,
    uint Frames,
    uint SlowFrames,
    int PeakGapMs,
    int P95GapMs,
    long? TotalMemoryBytes,
    long? FreeMemoryBytes)
{

	public static bool TryParse(string? text, out FlashPerformanceSample sample)
	{
		sample = default(FlashPerformanceSample);
		if (text != null && text.Length <= 256)
		{
			string[] array = text.Split('|');
			if (array.Length == 8 && !(array[0] != "1"))
			{
				long[] array2 = new long[7];
				for (int i = 0; i < array2.Length; i++)
				{
					if (!long.TryParse(array[i + 1], NumberStyles.Integer, CultureInfo.InvariantCulture, out array2[i]))
					{
						return false;
					}
				}
				long num = array2[0];
				bool flag = ((num < 1 || num > int.MaxValue) ? true : false);
				bool flag2 = flag;
				if (!flag2)
				{
					long num2 = array2[1];
					bool flag3 = ((num2 < 0 || num2 > uint.MaxValue) ? true : false);
					flag2 = flag3;
				}
				int num3 = ((flag2 || array2[2] < 0 || array2[2] > array2[1]) ? 1 : 0);
				bool flag4 = (byte)num3 != 0;
				if (!flag4)
				{
					long num2 = array2[3];
					bool flag3 = ((num2 < 0 || num2 > int.MaxValue) ? true : false);
					flag4 = flag3;
				}
				bool flag5 = flag4;
				if (!flag5)
				{
					long num2 = array2[4];
					bool flag3 = ((num2 < 0 || num2 > 255) ? true : false);
					flag5 = flag3;
				}
				if (!flag5 && array2[5] >= -1 && array2[6] >= -1)
				{
					sample = new FlashPerformanceSample(array2[0], (uint)array2[1], (uint)array2[2], (int)array2[3], (int)array2[4], (array2[5] == -1) ? ((long?)null) : new long?(array2[5]), (array2[6] == -1) ? ((long?)null) : new long?(array2[6]));
					return true;
				}
				return false;
			}
			return false;
		}
		return false;
	}

	static FlashPerformanceSample()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

