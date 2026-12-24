using System;
using System.Runtime.CompilerServices;
using System.Threading;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public sealed class UiDispatchProbe : IDisposable
{
	[CompilerGenerated]
	private sealed class CallbackScope7_0
	{
		public UiDispatchProbe kwFKotWSe4I;

		public int SGmKowxiFnG;

		public long WpMKoC7M5Ia;

		static CallbackScope7_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly Action<Action> TxUHj18ikol;

	private readonly Action<long> FtYHjfIhPJV;

	private readonly Func<long> jCrHjzZdgKV;

	private int r80HZbo08mg;

	private int E6tHZyPvdAb;

	private int Pu0HZgKmS1o;

	public UiDispatchProbe(Action<Action> post, Action<long> observed, Func<long>? clock = null)
	{
		TxUHj18ikol = post;
		FtYHjfIhPJV = observed;
		jCrHjzZdgKV = clock ?? ((Func<long>)(() => Environment.TickCount64));
	}

	public bool Pulse()
	{
		CallbackScope7_0 CS_0024_003C_003E8__locals10 = new CallbackScope7_0();
		CS_0024_003C_003E8__locals10.kwFKotWSe4I = this;
		if (Volatile.Read(in E6tHZyPvdAb) == 0 && Interlocked.CompareExchange(ref r80HZbo08mg, 1, 0) == 0)
		{
			CS_0024_003C_003E8__locals10.SGmKowxiFnG = Volatile.Read(in Pu0HZgKmS1o);
			CS_0024_003C_003E8__locals10.WpMKoC7M5Ia = jCrHjzZdgKV();
			try
			{
				TxUHj18ikol(delegate
				{
					try
					{
						if (Volatile.Read(in CS_0024_003C_003E8__locals10.kwFKotWSe4I.E6tHZyPvdAb) == 0 && CS_0024_003C_003E8__locals10.SGmKowxiFnG == Volatile.Read(in CS_0024_003C_003E8__locals10.kwFKotWSe4I.Pu0HZgKmS1o))
						{
							CS_0024_003C_003E8__locals10.kwFKotWSe4I.FtYHjfIhPJV(Math.Max(0L, CS_0024_003C_003E8__locals10.kwFKotWSe4I.jCrHjzZdgKV() - CS_0024_003C_003E8__locals10.WpMKoC7M5Ia));
						}
					}
					catch
					{
					}
					finally
					{
						Volatile.Write(ref CS_0024_003C_003E8__locals10.kwFKotWSe4I.r80HZbo08mg, 0);
					}
				});
				return true;
			}
			catch
			{
				Volatile.Write(ref r80HZbo08mg, 0);
				return false;
			}
		}
		return false;
	}

	public void ResetWindow()
	{
		Interlocked.Increment(ref Pu0HZgKmS1o);
	}

	public void Dispose()
	{
		Interlocked.Exchange(ref E6tHZyPvdAb, 1);
	}

	static UiDispatchProbe()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
