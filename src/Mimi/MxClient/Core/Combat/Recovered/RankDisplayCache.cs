using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal sealed class RankDisplayCache
{
	private readonly Dictionary<(uint, byte), (RankDisplayValue, long)> cjsHGxMZv9M;

	private string xsvHGccqqFq;

	private uint uHFHGrDnKss;

	private CancellationToken aOhHG5MOUa0;

	internal void XISHGGhJVyj()
	{
		cjsHGxMZv9M.Clear();
		xsvHGccqqFq = "";
		uHFHGrDnKss = 0u;
		aOhHG5MOUa0 = default(CancellationToken);
	}

	internal void qVSHG6ZWis2(string P_0, uint P_1, uint P_2, byte P_3, CancellationToken P_4)
	{
		if (xsvHGccqqFq == P_0 && uHFHGrDnKss == P_1 && aOhHG5MOUa0 == P_4)
		{
			cjsHGxMZv9M.Remove((P_2, P_3));
		}
	}

	private bool EZaHGoP6nx1(string P_0, uint P_1, CancellationToken P_2)
	{
		if (P_2.IsCancellationRequested || P_1 == 0 || string.IsNullOrEmpty(P_0))
		{
			XISHGGhJVyj();
			return false;
		}
		if (xsvHGccqqFq != P_0 || uHFHGrDnKss != P_1 || aOhHG5MOUa0 != P_2)
		{
			cjsHGxMZv9M.Clear();
			xsvHGccqqFq = P_0;
			uHFHGrDnKss = P_1;
			aOhHG5MOUa0 = P_2;
		}
		return true;
	}

	internal bool eAOHGMYlBQI(string P_0, uint P_1, uint P_2, byte P_3, CancellationToken P_4, DateTimeOffset P_5, long P_6, out RankDisplayValue P_7)
	{
		P_7 = default(RankDisplayValue);
		if (EZaHGoP6nx1(P_0, P_1, P_4) && cjsHGxMZv9M.TryGetValue((P_2, P_3), out var value))
		{
			if (P_6 < value.Item2 || P_6 - value.Item2 > 120000 || value.Item1.m5LHGyQfatL() < P_5.AddHours(-1.0) || value.Item1.m5LHGyQfatL() > P_5.AddMinutes(2.0))
			{
				cjsHGxMZv9M.Remove((P_2, P_3));
				return false;
			}
			(P_7, _) = value;
			return true;
		}
		return false;
	}

	internal void hC6HGSfyBR3(string P_0, uint P_1, uint P_2, byte P_3, CancellationToken P_4, RankDisplayValue P_5, DateTimeOffset P_6, long P_7)
	{
		bool flag = !EZaHGoP6nx1(P_0, P_1, P_4) || P_2 == 0;
		if (!flag)
		{
			bool flag2 = ((P_3 == 17 || P_3 == 21) ? true : false);
			flag = !flag2;
		}
		if (flag || P_5.m5LHGyQfatL() < P_6.AddHours(-1.0) || P_5.m5LHGyQfatL() > P_6.AddMinutes(2.0))
		{
			return;
		}
		int num2;
		if (P_3 == 17)
		{
			int? num = P_5.PffHPTHUwN0();
			if (num.HasValue)
			{
				int valueOrDefault = num.GetValueOrDefault();
				if (valueOrDefault >= 0)
				{
					num2 = ((valueOrDefault <= 25) ? 1 : 0);
					goto IL_0112;
				}
			}
			num2 = 0;
			goto IL_0112;
		}
		QueryStar? queryStar = P_5.EfBHPfEkBw7();
		bool flag3;
		if (queryStar.HasValue)
		{
			flag3 = !queryStar.GetValueOrDefault().IsValid();
			goto IL_011b;
		}
		return;
		IL_011b:
		if (flag3)
		{
			return;
		}
		if (cjsHGxMZv9M.Count >= 128 && !cjsHGxMZv9M.ContainsKey((P_2, P_3)))
		{
			cjsHGxMZv9M.Remove(cjsHGxMZv9M.MinBy<KeyValuePair<(uint, byte), (RankDisplayValue, long)>, long>((KeyValuePair<(uint Target, byte Mode), (RankDisplayValue Value, long At)> row) => row.Value.At).Key);
		}
		cjsHGxMZv9M[(P_2, P_3)] = (P_5, P_7);
		return;
		IL_0112:
		flag3 = num2 == 0;
		goto IL_011b;
	}

	public RankDisplayCache()
	{
		cjsHGxMZv9M = new Dictionary<(uint, byte), (RankDisplayValue, long)>();
		xsvHGccqqFq = "";
	}

	static RankDisplayCache()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
