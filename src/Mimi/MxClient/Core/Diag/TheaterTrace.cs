using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using Mimi.Deobfuscation;

namespace MxClient.Core.Diag;

public static class TheaterTrace
{
	private static readonly object EJsg5gDjqem;

	private static long CSEg5HjqiQg;

	private static long I4Tg50xFFG9;

	private static long pV2g5Eclg97;

	public static void Click(string why = "click")
	{
		lock (EJsg5gDjqem)
		{
			CSEg5HjqiQg = Stopwatch.GetTimestamp();
			I4Tg50xFFG9 = 0L;
			pV2g5Eclg97 = 0L;
		}
		Line("theater " + why);
	}

	private static double Rf0g5yDmxnE(long P_0)
	{
		if (P_0 == 0)
		{
			return -1.0;
		}
		return Stopwatch.GetElapsedTime(P_0).TotalMilliseconds;
	}

	private static string F(double v)
	{
		if (!(v < 0.0))
		{
			return v.ToString("0.0");
		}
		return "-";
	}

	public static void Request(ushort from, ushort to, uint serial, bool forged, string via)
	{
		long timestamp = Stopwatch.GetTimestamp();
		double v;
		lock (EJsg5gDjqem)
		{
			I4Tg50xFFG9 = timestamp;
			v = Rf0g5yDmxnE(CSEg5HjqiQg);
		}
		Line($"theater request from={from} to={to} ser=0x{serial:X} forge={(forged ? 1 : 0)} via={via} dt_click={F(v)}");
	}

	public static void Reply(ushort scene, bool forged)
	{
		long timestamp = Stopwatch.GetTimestamp();
		object eJsg5gDjqem = EJsg5gDjqem;
		double v = 0.0;
		double v2 = 0.0;
		bool lockTaken = false;
		try
		{
			Monitor.Enter(eJsg5gDjqem, ref lockTaken);
			pV2g5Eclg97 = timestamp;
			v = Rf0g5yDmxnE(CSEg5HjqiQg);
			v2 = Rf0g5yDmxnE(I4Tg50xFFG9);
		}
		finally
		{
			if (lockTaken)
			{
				Monitor.Exit(eJsg5gDjqem);
			}
		}
		Line($"theater reply scene={scene} forge={(forged ? 1 : 0)} dt_click={F(v)} dt_req={F(v2)}");
	}

	public static void RoleList(ushort scene)
	{
		double v;
		double v2;
		double v3;
		lock (EJsg5gDjqem)
		{
			v = Rf0g5yDmxnE(CSEg5HjqiQg);
			v2 = Rf0g5yDmxnE(I4Tg50xFFG9);
			v3 = Rf0g5yDmxnE(pV2g5Eclg97);
		}
		Line($"theater rolelist scene={scene} dt_click={F(v)} dt_req={F(v2)} dt_reply={F(v3)}");
	}

	public static void Swallow(ushort scene, uint code, string kind)
	{
		double v;
		lock (EJsg5gDjqem)
		{
			v = Rf0g5yDmxnE(I4Tg50xFFG9);
		}
		Line($"theater swallow scene={scene} code={code} kind={kind} dt_req={F(v)}");
	}

	public static void Note(string line)
	{
		Line("theater " + line);
	}

	public static void Line(string line)
	{
		try
		{
			lock (EJsg5gDjqem)
			{
				string text = Path.Combine(Path.GetTempPath(), "mx_battle.log");
				FileInfo fileInfo = new FileInfo(text);
				if (fileInfo.Exists && fileInfo.Length > 4194304)
				{
					string text2 = text + ".1";
					try
					{
						File.Delete(text2);
					}
					catch
					{
					}
					try
					{
						File.Move(text, text2);
					}
					catch
					{
					}
				}
				File.AppendAllText(text, $"{DateTime.Now:HH:mm:ss.fff} {line}{Environment.NewLine}");
			}
		}
		catch
		{
		}
	}

	static TheaterTrace()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		EJsg5gDjqem = new object();
	}
}
