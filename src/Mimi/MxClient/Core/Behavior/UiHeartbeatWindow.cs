using System;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public sealed class UiHeartbeatWindow
{
	private readonly int[] HnRHZuixNlk;

	private long Wa0HZKeHx9e;

	private long jFLHZPAcNxg;

	private bool f2aHZGnc1Uy;

	private int fxEHZ6ktk0X;

	public long WindowMs { get; private set; }

	public int PeakDelayMs { get; private set; }

	public uint Stalls200Ms { get; private set; }

	public int P95DelayMs
	{
		get
		{
			int num = (int)Math.Ceiling((double)fxEHZ6ktk0X * 0.95);
			if (num != 0)
			{
				int num2 = 0;
				while (true)
				{
					if (num2 >= HnRHZuixNlk.Length)
					{
						return 255;
					}
					if ((num -= HnRHZuixNlk[num2]) <= 0)
					{
						break;
					}
					num2++;
				}
				return num2;
			}
			return 0;
		}
	}

	public void Reset(long now)
	{
		Array.Clear(HnRHZuixNlk);
		Wa0HZKeHx9e = (jFLHZPAcNxg = now);
		f2aHZGnc1Uy = true;
		fxEHZ6ktk0X = 0;
		int num = (PeakDelayMs = 0);
		int num3 = num;
		WindowMs = num3;
		Stalls200Ms = 0u;
	}

	public void Observe(long now)
	{
		if (f2aHZGnc1Uy && now >= Wa0HZKeHx9e)
		{
			long num = now - Wa0HZKeHx9e;
			Wa0HZKeHx9e = now;
			WindowMs = now - jFLHZPAcNxg;
			int num2 = (int)Math.Min(2147483647L, Math.Max(0L, num - 100));
			HnRHZuixNlk[Math.Min(255, num2)]++;
			fxEHZ6ktk0X++;
			PeakDelayMs = Math.Max(PeakDelayMs, num2);
			if (num2 >= 200)
			{
				Stalls200Ms++;
			}
		}
		else
		{
			Reset(now);
		}
	}

	public void NextWindow(long now)
	{
		if (!f2aHZGnc1Uy || now < Wa0HZKeHx9e)
		{
			Reset(now);
			return;
		}
		Array.Clear(HnRHZuixNlk);
		jFLHZPAcNxg = now;
		fxEHZ6ktk0X = 0;
		int num = (PeakDelayMs = 0);
		int num3 = num;
		WindowMs = num3;
		Stalls200Ms = 0u;
	}

	public UiHeartbeatWindow()
	{
		HnRHZuixNlk = new int[256];
	}

	static UiHeartbeatWindow()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
