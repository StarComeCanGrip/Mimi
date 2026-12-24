using System;
using System.Diagnostics;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public sealed class UiWorkMeter
{
	public readonly struct Scope : IDisposable
	{
		private readonly UiWorkMeter? eNbKohdPMQt;

		private readonly UiWorkKind O92KoXTDE5o;

		private readonly long IZuKoREZxYL;

		internal Scope(UiWorkMeter owner, UiWorkKind kind, long began)
		{
			eNbKohdPMQt = owner;
			O92KoXTDE5o = kind;
			IZuKoREZxYL = began;
		}

		public void Dispose()
		{
			eNbKohdPMQt?.qRWHZxm8Pqs(O92KoXTDE5o, IZuKoREZxYL);
		}

		static Scope()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly Func<long> gjVHZcTMpPa;

	private readonly double xFQHZrO4tTg;

	private readonly long[] J1KHZ5JQ86A;

	private readonly long[] hDcHZL16jqr;

	private readonly long[] u5yHZ8woG3c;

	private readonly long[] bT8HZOFRnnT;

	public UiWorkMeter(Func<long>? clock = null)
	{
		J1KHZ5JQ86A = new long[4];
		hDcHZL16jqr = new long[4];
		u5yHZ8woG3c = new long[4];
		bT8HZOFRnnT = new long[4];
		gjVHZcTMpPa = clock ?? ((Func<long>)(() => Stopwatch.GetTimestamp()));
		xFQHZrO4tTg = ((clock == null) ? ((double)Stopwatch.Frequency / 1000.0) : 1.0);
	}

	public Scope Measure(UiWorkKind kind)
	{
		if ((uint)kind >= 4u)
		{
			return default(Scope);
		}
		return new Scope(this, kind, gjVHZcTMpPa());
	}

	private void qRWHZxm8Pqs(UiWorkKind P_0, long P_1)
	{
		long num = Math.Max(0L, gjVHZcTMpPa() - P_1);
		J1KHZ5JQ86A[(int)P_0]++;
		hDcHZL16jqr[(int)P_0] += num;
		u5yHZ8woG3c[(int)P_0] = Math.Max(u5yHZ8woG3c[(int)P_0], num);
		if ((double)num / xFQHZrO4tTg >= 50.0)
		{
			bT8HZOFRnnT[(int)P_0]++;
		}
	}

	public UiWorkSample[] CaptureAndReset()
	{
		UiWorkSample[] array = new UiWorkSample[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new UiWorkSample((UiWorkKind)i, J1KHZ5JQ86A[i], (double)hDcHZL16jqr[i] / xFQHZrO4tTg, (double)u5yHZ8woG3c[i] / xFQHZrO4tTg, bT8HZOFRnnT[i]);
		}
		Array.Clear(J1KHZ5JQ86A);
		Array.Clear(hDcHZL16jqr);
		Array.Clear(u5yHZ8woG3c);
		Array.Clear(bT8HZOFRnnT);
		return array;
	}

	static UiWorkMeter()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
