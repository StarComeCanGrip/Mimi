using System;
using System.IO;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Diagnostics;

internal static class ClientTraceLogs
{
	[CompilerGenerated]
	private sealed class CallbackScope5_0
	{
		public string GAY0TYy8mMj;

		static CallbackScope5_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Lazy<BufferedTraceWriter> y5igx1D8XpL;

	private static readonly Lazy<BufferedTraceWriter> sxMgxfKPC3o;

	private static readonly Lazy<BufferedTraceWriter> anPgxzBM1n0;

	private static readonly Lazy<BufferedTraceWriter> rb3gcbQBL2h;

	static ClientTraceLogs()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		y5igx1D8XpL = oOYgxp53BON("mx_tick.log");
		sxMgxfKPC3o = oOYgxp53BON("mx_marks.log");
		anPgxzBM1n0 = oOYgxp53BON("tianji_pp.log");
		rb3gcbQBL2h = oOYgxp53BON("mx_flash_trace.log");
		AppDomain.CurrentDomain.ProcessExit += delegate
		{
			Lazy<BufferedTraceWriter>[] array = new Lazy<BufferedTraceWriter>[4] { y5igx1D8XpL, sxMgxfKPC3o, anPgxzBM1n0, rb3gcbQBL2h };
			foreach (Lazy<BufferedTraceWriter> lazy in array)
			{
				if (lazy.IsValueCreated)
				{
					try
					{
						lazy.Value.L6CgSfMMYFg(TimeSpan.FromMilliseconds(200.0));
					}
					catch
					{
					}
				}
			}
		};
	}

	private static Lazy<BufferedTraceWriter> oOYgxp53BON(string P_0)
	{
		CallbackScope5_0 obj = new CallbackScope5_0();
		obj.GAY0TYy8mMj = P_0;
		return new Lazy<BufferedTraceWriter>(() => new BufferedTraceWriter(Path.Combine(Path.GetTempPath(), obj.GAY0TYy8mMj), 1024, 524288, 8388608L));
	}

	public static void bCogxsfAeOh(string P_0)
	{
		y5igx1D8XpL.Value.C35gSAJHeSQ(P_0);
	}

	public static void gRygxTKR8Da(string P_0)
	{
		sxMgxfKPC3o.Value.C35gSAJHeSQ(P_0);
	}

	public static void x4GgxA4HCIs(string P_0)
	{
		anPgxzBM1n0.Value.C35gSAJHeSQ(P_0);
	}

	public static void Flash(string text)
	{
		try
		{
			rb3gcbQBL2h.Value.C35gSAJHeSQ(text + Environment.NewLine);
		}
		catch
		{
		}
	}
}
