using System;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading.Tasks;
using Mimi.Deobfuscation;
using MxClient.Core.Diag;

namespace MxClient.Core.Motorcade;

internal sealed class MotorcadeWindowStatusPublisher : IDisposable
{
	[CompilerGenerated]
	private sealed class CallbackScope9_0
	{
		public MotorcadeWindowStatusPublisher WmL0TnOREq6;

		public MotorcadeWindow k4F0Ta698OA;

		static CallbackScope9_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly string e5dgcow3JkK;

	private MotorcadeWindow? TwOgcMsXnm3;

	private Task<bool> wB4gcSuEOTg;

	private long sCvgcxOXD13;

	private bool SDBgccUwoqd;

	[SpecialName]
	private static string esHgcGFNkqh()
	{
		return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Tianji", "motorcade-status");
	}

	public MotorcadeWindowStatusPublisher(int P_0)
	{
		wB4gcSuEOTg = Task.FromResult(result: true);
		e5dgcow3JkK = pqggcHiYaIT(P_0);
	}

	private static string pqggcHiYaIT(int P_0)
	{
		return Path.Combine(esHgcGFNkqh(), $"window-{P_0}.json");
	}

	public void CE0gc0SDk6i(MotorcadeWindow P_0)
	{
		CallbackScope9_0 CS_0024_003C_003E8__locals6 = new CallbackScope9_0();
		CS_0024_003C_003E8__locals6.WmL0TnOREq6 = this;
		CS_0024_003C_003E8__locals6.k4F0Ta698OA = P_0;
		if (SDBgccUwoqd || !wB4gcSuEOTg.IsCompleted)
		{
			return;
		}
		long tickCount = Environment.TickCount64;
		if (!wB4gcSuEOTg.IsCompletedSuccessfully || !wB4gcSuEOTg.Result || !(CS_0024_003C_003E8__locals6.k4F0Ta698OA == TwOgcMsXnm3) || tickCount - sCvgcxOXD13 >= 10000)
		{
			TwOgcMsXnm3 = CS_0024_003C_003E8__locals6.k4F0Ta698OA;
			sCvgcxOXD13 = tickCount;
			wB4gcSuEOTg = Task.Run(() => CS_0024_003C_003E8__locals6.WmL0TnOREq6.TxTgcEV56E1(CS_0024_003C_003E8__locals6.k4F0Ta698OA));
		}
	}

	private bool TxTgcEV56E1(MotorcadeWindow P_0)
	{
		try
		{
			Directory.CreateDirectory(esHgcGFNkqh());
			MotorcadeAttendanceStore.nM2gcOWBKaR(e5dgcow3JkK, JsonSerializer.SerializeToUtf8Bytes(P_0));
			return true;
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception ex2 = ex;
			return ((Func<bool>)(() => (ex2 is IOException || ex2 is UnauthorizedAccessException) ? true : false))();
		}).Invoke())
		{
			return false;
		}
	}

	public static Task<MotorcadeWindow[]> QZVgcuQJcCH()
	{
		return Task.Run(() => Enumerable.Range(1, 10).Select(opRgcK1W3Bw).OfType<MotorcadeWindow>()
			.ToArray());
	}

	private static MotorcadeWindow? opRgcK1W3Bw(int P_0)
	{
		try
		{
			string path = pqggcHiYaIT(P_0);
			if (DateTime.UtcNow - File.GetLastWriteTimeUtc(path) > TimeSpan.FromSeconds(25.0))
			{
				return null;
			}
			using FileStream fileStream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			if (fileStream.Length <= 4096)
			{
				MotorcadeWindow motorcadeWindow = JsonSerializer.Deserialize<MotorcadeWindow>(fileStream);
				return ((object)motorcadeWindow != null && motorcadeWindow.Slot == P_0) ? motorcadeWindow : null;
			}
			return null;
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception ex2 = ex;
			return ((Func<bool>)(() => (ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is JsonException) ? true : false))();
		}).Invoke())
		{
			return null;
		}
	}

	public void Dispose()
	{
		if (SDBgccUwoqd)
		{
			return;
		}
		SDBgccUwoqd = true;
		wB4gcSuEOTg.ContinueWith(delegate
		{
			try
			{
				File.Delete(e5dgcow3JkK);
			}
			catch (Exception ex) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				Exception obj = ex;
				return ((Func<bool>)delegate
				{
					Exception ex2 = obj;
					int value = default(int);
					Unsafe.SkipInit<int>(out value);
					if (ex2 != null)
					{
						Exception ex3 = ex2;
						bool flag = ((ex3 is IOException || ex3 is UnauthorizedAccessException) ? true : false);
						value = (flag ? 1 : 0);
					}
					else
					{
						value = 0;
					}
					return (byte)value != 0;
				})();
			}).Invoke())
			{
			}
		}, TaskScheduler.Default);
	}

	[CompilerGenerated]
	private void rdxgcPo9Yku(Task<bool> P_0)
	{
		try
		{
			File.Delete(e5dgcow3JkK);
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception obj = ex;
			return ((Func<bool>)delegate
			{
				Exception ex2 = obj;
				int value = default(int);
				Unsafe.SkipInit<int>(out value);
				if (ex2 != null)
				{
					Exception ex3 = ex2;
					bool flag = ((ex3 is IOException || ex3 is UnauthorizedAccessException) ? true : false);
					value = (flag ? 1 : 0);
				}
				else
				{
					value = 0;
				}
				return (byte)value != 0;
			})();
		}).Invoke())
		{
		}
	}

	static MotorcadeWindowStatusPublisher()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
