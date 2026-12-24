using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;
using MxClient.Core.Diag;

namespace MxClient.Core.Diagnostics;

internal sealed class PerformanceHistoryStore : IDisposable
{
	private sealed class Pending : IEquatable<Pending>
	{
		[CompilerGenerated]
		private long C3w0AHoZNiQ;

		[CompilerGenerated]
		private PerformanceSample? iL70A0D3ujt;

		[CompilerGenerated]
		private PerformanceBattleContext? DGe0AETrQpd;

		[CompilerGenerated]
		private Type CHi0TpdibZt
		{
			[CompilerGenerated]
			get
			{
				return typeof(Pending);
			}
		}

		public Pending(long P_0, PerformanceSample? P_1 = null, PerformanceBattleContext? P_2 = null)
		{
			C3w0AHoZNiQ = P_0;
			iL70A0D3ujt = P_1;
			DGe0AETrQpd = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public long u4v0Tsq5V37()
		{
			return C3w0AHoZNiQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void idJ0TTMZHCm(long P_0)
		{
			C3w0AHoZNiQ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public PerformanceSample? WAm0T1g2FZv()
		{
			return iL70A0D3ujt;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Lxv0TfBcHwR(PerformanceSample? P_0)
		{
			iL70A0D3ujt = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public PerformanceBattleContext? IwN0Ab404Ue()
		{
			return DGe0AETrQpd;
		}

		[SpecialName]
		[CompilerGenerated]
		public void erU0AyxT544(PerformanceBattleContext? P_0)
		{
			DGe0AETrQpd = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pending");
			stringBuilder.Append(" { ");
			if (PhN0TNMmGJ3(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PhN0TNMmGJ3(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("At = ");
			P_0.Append(u4v0Tsq5V37().ToString());
			P_0.Append(", Sample = ");
			P_0.Append(WAm0T1g2FZv());
			P_0.Append(", Battle = ");
			P_0.Append(IwN0Ab404Ue());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Pending? P_0, Pending? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Pending? P_0, Pending? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(CHi0TpdibZt) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(C3w0AHoZNiQ)) * -1521134295 + EqualityComparer<PerformanceSample>.Default.GetHashCode(iL70A0D3ujt)) * -1521134295 + EqualityComparer<PerformanceBattleContext>.Default.GetHashCode(DGe0AETrQpd);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Pending);
		}

		[CompilerGenerated]
		public bool Equals(Pending? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && CHi0TpdibZt == P_0.CHi0TpdibZt && EqualityComparer<long>.Default.Equals(C3w0AHoZNiQ, P_0.C3w0AHoZNiQ) && EqualityComparer<PerformanceSample>.Default.Equals(iL70A0D3ujt, P_0.iL70A0D3ujt))
				{
					return EqualityComparer<PerformanceBattleContext>.Default.Equals(DGe0AETrQpd, P_0.DGe0AETrQpd);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Pending i7l0T2JLD2O()
		{
			return new Pending(this);
		}

		[CompilerGenerated]
		private Pending(Pending original)
		{
			C3w0AHoZNiQ = original.C3w0AHoZNiQ;
			iL70A0D3ujt = original.iL70A0D3ujt;
			DGe0AETrQpd = original.DGe0AETrQpd;
		}

		[CompilerGenerated]
		public void WNl0T9dX2ns(out long P_0, out PerformanceSample? P_1, out PerformanceBattleContext? P_2)
		{
			P_0 = u4v0Tsq5V37();
			P_1 = WAm0T1g2FZv();
			P_2 = IwN0Ab404Ue();
		}

		static Pending()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope36_0
	{
		public PerformanceBattleContext FrV01koAVTl;

		static CallbackScope36_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope46_0
	{
		public UiWorkKind HJO01smRtNf;

		static CallbackScope46_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal static readonly string[] PoLgcRAKjWF;

	private static readonly Encoding foMgcQKTkph;

	private readonly object huKgcNcyZpD;

	private readonly object QDsgc2wYueF;

	private readonly object qssgc9eJO2M;

	private readonly Queue<Pending> ajLgckfBrKM;

	private readonly object tASgcpIjcGp;

	private int NNugcsNleTq;

	private readonly Queue<PerformanceEntry> OsigcTH98VD;

	private readonly Func<long> eDegcAY3GIP;

	private readonly Func<ProcessPerformanceSample?> L8Jgc1HQ7Jd;

	private readonly long cv9gcfcFRmV;

	private readonly DateTimeOffset hPvgcz7TJNS;

	private readonly string uMLgrbBVfkn;

	private readonly Timer? KdFgrydFXL5;

	private bool VXygrg7YY6b;

	private bool wE8grHkGuFx;

	private long ct5gr09XjQK;

	private long w6NgrEVTP9r;

	private long GK5grucvBRm;

	public int Slot { get; }

	public PerformanceHistoryStore(string folder, int P_1, Func<ProcessPerformanceSample?>? P_2 = null, Func<long>? P_3 = null, bool P_4 = true)
	{
		huKgcNcyZpD = new object();
		QDsgc2wYueF = new object();
		qssgc9eJO2M = new object();
		ajLgckfBrKM = new Queue<Pending>();
		tASgcpIjcGp = new object();
		OsigcTH98VD = new Queue<PerformanceEntry>();
		hPvgcz7TJNS = DateTimeOffset.UtcNow;
		this.Slot = P_1;
		eDegcAY3GIP = P_3 ?? ((Func<long>)(() => Environment.TickCount64));
		cv9gcfcFRmV = eDegcAY3GIP();
		L8Jgc1HQ7Jd = P_2 ?? new Func<ProcessPerformanceSample>(new ProcessPerformanceSampler().rDwgr6tWsq1);
		Directory.CreateDirectory(folder);
		uMLgrbBVfkn = Path.Combine(folder, PoLgcRAKjWF[0]);
		if (File.Exists(uMLgrbBVfkn))
		{
			File.Move(uMLgrbBVfkn, Path.Combine(folder, PoLgcRAKjWF[1]), overwrite: true);
		}
		kB4gcWIJQiM();
		if (P_4)
		{
			KdFgrydFXL5 = new Timer(delegate
			{
				kB4gcWIJQiM();
			}, null, 30000, 30000);
		}
	}

	public void GMkgcnxahen(PerformanceSample P_0)
	{
		bool flag;
		lock (huKgcNcyZpD)
		{
			if (wE8grHkGuFx || !hQBgcaui4oA())
			{
				return;
			}
			ajLgckfBrKM.Enqueue(new Pending(Math.Max(0L, eDegcAY3GIP() - cv9gcfcFRmV), P_0.Normalize()));
			flag = !VXygrg7YY6b;
			VXygrg7YY6b = true;
		}
		if (flag)
		{
			ThreadPool.QueueUserWorkItem(delegate
			{
				gU6gc3qyd71();
			});
		}
	}

	public void ArchiveBattle(int match, int combatType, long startedAt, uint round, bool interrupted)
	{
		if (match <= 0 || combatType != 17)
		{
			return;
		}
		bool flag;
		lock (huKgcNcyZpD)
		{
			if (wE8grHkGuFx || match <= NNugcsNleTq || !hQBgcaui4oA())
			{
				return;
			}
			long num = Math.Max(0L, eDegcAY3GIP() - cv9gcfcFRmV);
			PerformanceBattleContext p_ = new PerformanceBattleContext(match, combatType, Math.Clamp(startedAt - cv9gcfcFRmV, 0L, num), num, round, interrupted);
			ajLgckfBrKM.Enqueue(new Pending(num, null, p_));
			NNugcsNleTq = match;
			flag = !VXygrg7YY6b;
			VXygrg7YY6b = true;
		}
		if (flag)
		{
			ThreadPool.QueueUserWorkItem(delegate
			{
				gU6gc3qyd71();
			});
		}
	}

	private bool hQBgcaui4oA()
	{
		if (ajLgckfBrKM.Count < 32)
		{
			return true;
		}
		bool flag = false;
		int count = ajLgckfBrKM.Count;
		for (int i = 0; i < count; i++)
		{
			Pending pending = ajLgckfBrKM.Dequeue();
			if (!flag && (object)pending.WAm0T1g2FZv() != null)
			{
				flag = true;
				ct5gr09XjQK++;
			}
			else
			{
				ajLgckfBrKM.Enqueue(pending);
			}
		}
		if (!flag)
		{
			ct5gr09XjQK++;
		}
		return flag;
	}

	private void gU6gc3qyd71()
	{
		lock (QDsgc2wYueF)
		{
			Pending pending = null;
			while (true)
			{
				lock (huKgcNcyZpD)
				{
					if (ajLgckfBrKM.Count == 0)
					{
						VXygrg7YY6b = false;
						break;
					}
					pending = ajLgckfBrKM.Dequeue();
				}
				PerformanceBattleContext performanceBattleContext = pending.IwN0Ab404Ue();
				if ((object)performanceBattleContext != null)
				{
					PerformanceSnapshot p_;
					lock (huKgcNcyZpD)
					{
						p_ = Snapshot(performanceBattleContext);
					}
					TtCgcIlOAeE(p_);
					continue;
				}
				PerformanceSample performanceSample = pending.WAm0T1g2FZv();
				if ((object)performanceSample == null)
				{
					continue;
				}
				ProcessPerformanceSample process = null;
				try
				{
					process = L8Jgc1HQ7Jd()?.Normalize();
				}
				catch
				{
					Interlocked.Increment(ref w6NgrEVTP9r);
				}
				long processSampleDelayMs = Math.Max(0L, eDegcAY3GIP() - cv9gcfcFRmV - pending.u4v0Tsq5V37());
				lock (huKgcNcyZpD)
				{
					OsigcTH98VD.Enqueue(new PerformanceEntry(pending.u4v0Tsq5V37(), processSampleDelayMs, performanceSample, process));
					while (OsigcTH98VD.Count > 721 || (OsigcTH98VD.Count != 0 && pending.u4v0Tsq5V37() - OsigcTH98VD.Peek().ElapsedMs > 3600000))
					{
						OsigcTH98VD.Dequeue();
					}
				}
			}
		}
	}

	public PerformanceSnapshot OhNgcVQVuNj()
	{
		gU6gc3qyd71();
		lock (huKgcNcyZpD)
		{
			return Snapshot();
		}
	}

	private PerformanceSnapshot Snapshot(PerformanceBattleContext? battle = null)
	{
		CallbackScope36_0 CS_0024_003C_003E8__locals5 = new CallbackScope36_0();
		CS_0024_003C_003E8__locals5.FrV01koAVTl = battle;
		return new PerformanceSnapshot(new PerformanceHeader(1, hPvgcz7TJNS, typeof(PerformanceHistoryStore).Assembly.GetName().Version?.ToString(), 60, ct5gr09XjQK, Interlocked.Read(in w6NgrEVTP9r), Interlocked.Read(in GK5grucvBRm), CS_0024_003C_003E8__locals5.FrV01koAVTl), OsigcTH98VD.Where((PerformanceEntry x) => (object)CS_0024_003C_003E8__locals5.FrV01koAVTl == null || (x.ElapsedMs <= CS_0024_003C_003E8__locals5.FrV01koAVTl.EndedElapsedMs && x.ElapsedMs >= Math.Max(0L, CS_0024_003C_003E8__locals5.FrV01koAVTl.EndedElapsedMs - 3600000))).ToArray());
	}

	internal static string[] UcDgclDgbX4(string P_0)
	{
		try
		{
			return (from p in Directory.EnumerateFiles(P_0, "performance-battle-*.jsonl", SearchOption.TopDirectoryOnly)
				where Regex.IsMatch(Path.GetFileName(p), "^performance-battle-[0-9]{19}-[0-9]{10}-[0-9]{14}\\.jsonl$")
				select p).OrderByDescending<string, string>((string p) => Path.GetFileName(p), StringComparer.Ordinal).Take(10).ToArray();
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
					bool flag = ((ex3 is IOException || ex3 is UnauthorizedAccessException || ex3 is ArgumentException) ? true : false);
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
			return Array.Empty<string>();
		}
	}

	private void TtCgcIlOAeE(PerformanceSnapshot P_0)
	{
		PerformanceBattleContext battle = P_0.Header.Battle;
		if ((object)battle == null)
		{
			return;
		}
		lock (tASgcpIjcGp)
		{
			string directoryName = Path.GetDirectoryName(uMLgrbBVfkn);
			string text = Path.Combine(directoryName, $"performance-battle-{hPvgcz7TJNS.UtcDateTime.Ticks:D19}-{battle.Match:D10}-{battle.EndedElapsedMs:D14}.jsonl");
			string text2 = text + ".tmp";
			try
			{
				string text3 = d63gcvr7ovS(P_0);
				if (foMgcQKTkph.GetByteCount(text3) <= 2097152)
				{
					File.WriteAllText(text2, text3, foMgcQKTkph);
					File.Move(text2, text, overwrite: true);
					{
						foreach (string item in (from p in Directory.EnumerateFiles(directoryName, "performance-battle-*.jsonl", SearchOption.TopDirectoryOnly)
							where Regex.IsMatch(Path.GetFileName(p), "^performance-battle-[0-9]{19}-[0-9]{10}-[0-9]{14}\\.jsonl$")
							select p).OrderByDescending<string, string>((string p) => Path.GetFileName(p), StringComparer.Ordinal).ToArray().Skip(10))
						{
							File.Delete(item);
						}
						return;
					}
				}
				throw new IOException("Performance battle archive limit exceeded");
			}
			catch (Exception ex) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				Exception obj = ex;
				return ((Func<bool>)delegate
				{
					Exception ex3 = obj;
					int value = default(int);
					Unsafe.SkipInit<int>(out value);
					if (ex3 == null)
					{
						value = 0;
					}
					else
					{
						Exception ex4 = ex3;
						bool flag = ((ex4 is IOException || ex4 is UnauthorizedAccessException || ex4 is ArgumentException) ? true : false);
						value = (flag ? 1 : 0);
					}
					return (byte)value != 0;
				})();
			}).Invoke())
			{
				Interlocked.Increment(ref GK5grucvBRm);
			}
			finally
			{
				try
				{
					File.Delete(text2);
				}
				catch (Exception ex2) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					Exception obj3 = ex2;
					return ((Func<bool>)delegate
					{
						Exception ex3 = obj3;
						int value = default(int);
						Unsafe.SkipInit<int>(out value);
						if (ex3 == null)
						{
							value = 0;
						}
						else
						{
							Exception ex4 = ex3;
							value = ((((ex4 is IOException || ex4 is UnauthorizedAccessException) ? 1 : 0) != 0) ? 1 : 0);
						}
						return (byte)value != 0;
					})();
				}).Invoke())
				{
				}
			}
		}
	}

	public void kB4gcWIJQiM()
	{
		Hmigcq38jvi(P_0: false);
	}

	private void Hmigcq38jvi(bool P_0)
	{
		lock (qssgc9eJO2M)
		{
			lock (huKgcNcyZpD)
			{
				if (wE8grHkGuFx && !P_0)
				{
					return;
				}
			}
			try
			{
				string text = d63gcvr7ovS(OhNgcVQVuNj());
				if (foMgcQKTkph.GetByteCount(text) > 2097152)
				{
					throw new IOException("Performance history limit exceeded");
				}
				string text2 = uMLgrbBVfkn + ".tmp";
				File.WriteAllText(text2, text, foMgcQKTkph);
				File.Move(text2, uMLgrbBVfkn, overwrite: true);
			}
			catch
			{
				Interlocked.Increment(ref GK5grucvBRm);
			}
		}
	}

	public void Dispose()
	{
		lock (huKgcNcyZpD)
		{
			wE8grHkGuFx = true;
		}
		KdFgrydFXL5?.Dispose();
		Hmigcq38jvi(P_0: true);
	}

	public static string d63gcvr7ovS(PerformanceSnapshot P_0)
	{
		StringBuilder stringBuilder = new StringBuilder(JsonSerializer.Serialize(P_0.Header)).Append('\n');
		PerformanceEntry[] samples = P_0.Samples;
		foreach (PerformanceEntry value in samples)
		{
			stringBuilder.Append(JsonSerializer.Serialize(value)).Append('\n');
		}
		return stringBuilder.ToString();
	}

	public static PerformanceSnapshot? quGgcBcT5Uo(string P_0)
	{
		bool flag = false;
		try
		{
			FileInfo fileInfo = new FileInfo(P_0);
			flag = !fileInfo.Exists;
			if (!flag)
			{
				long length = fileInfo.Length;
				bool flag2 = ((length <= 0 || length > 2097152) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				return null;
			}
			using FileStream stream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			using StreamReader streamReader = new StreamReader(stream, foMgcQKTkph);
			string text = streamReader.ReadLine();
			if (text == null)
			{
				return null;
			}
			PerformanceHeader performanceHeader = JsonSerializer.Deserialize<PerformanceHeader>(text);
			if ((object)performanceHeader == null || performanceHeader.Format != 1)
			{
				return null;
			}
			Version result;
			PerformanceHeader obj = performanceHeader with
			{
				Version = (Version.TryParse(performanceHeader.Version, out result) ? result.ToString() : null)
			};
			int retentionMinutes = performanceHeader.RetentionMinutes;
			if (retentionMinutes != 30 && retentionMinutes != 60)
			{
				flag = false;
			}
			else
			{
				flag = true;
			}
			obj.RetentionMinutes = (flag ? performanceHeader.RetentionMinutes : 30);
			obj.DroppedPending = Math.Max(0L, performanceHeader.DroppedPending);
			obj.SamplingFailures = Math.Max(0L, performanceHeader.SamplingFailures);
			obj.CheckpointFailures = Math.Max(0L, performanceHeader.CheckpointFailures);
			performanceHeader = obj;
			long num = (long)performanceHeader.RetentionMinutes * 60L * 1000;
			int num2 = performanceHeader.RetentionMinutes * 12 + 1;
			Queue<PerformanceEntry> queue = new Queue<PerformanceEntry>();
			while ((text = streamReader.ReadLine()) != null)
			{
				try
				{
					PerformanceEntry performanceEntry = JsonSerializer.Deserialize<PerformanceEntry>(text);
					if ((object)performanceEntry == null || (object)performanceEntry.Sample == null || performanceEntry.ElapsedMs < 0)
					{
						continue;
					}
					performanceEntry = performanceEntry with
					{
						ProcessSampleDelayMs = Math.Max(0L, performanceEntry.ProcessSampleDelayMs),
						Sample = performanceEntry.Sample.Normalize(),
						Process = performanceEntry.Process?.Normalize()
					};
					if (queue.Count <= 0 || performanceEntry.ElapsedMs >= queue.Last().ElapsedMs)
					{
						queue.Enqueue(performanceEntry);
						while (queue.Count > num2 || performanceEntry.ElapsedMs - queue.Peek().ElapsedMs > num)
						{
							queue.Dequeue();
						}
					}
				}
				catch (JsonException)
				{
				}
			}
			return new PerformanceSnapshot(performanceHeader, queue.ToArray());
		}
		catch (Exception ex2) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception ex3 = ex2;
			return ((Func<bool>)delegate
			{
				if (!(ex3 is IOException) && !(ex3 is UnauthorizedAccessException) && !(ex3 is JsonException) && !(ex3 is ArgumentException))
				{
					flag = false;
				}
				else
				{
					flag = true;
				}
				return flag;
			})();
		}).Invoke())
		{
			return null;
		}
	}

	internal static uint mwZgcjXBN5J(uint P_0, uint P_1)
	{
		return P_0 - P_1;
	}

	public static Dictionary<string, object?> uJUgcZxvvoC(PerformanceSnapshot P_0)
	{
		PerformanceEntry[] samples = P_0.Samples;
		PerformanceEntry[] array = samples.Where((PerformanceEntry x) => x.Sample.Active).ToArray();
		PerformanceEntry[] array2 = array.Where((PerformanceEntry x) => x.Sample.FlashHealthAvailable).ToArray();
		PerformanceEntry[] array3 = array2.Where((PerformanceEntry x) => x.Sample.FlashWindowMs >= 1000).ToArray();
		long num = ((IEnumerable<PerformanceEntry>)array).Sum((Func<PerformanceEntry, long>)((PerformanceEntry x) => x.Sample.UiPostedSamples));
		(long?, long?, long?) tuple = NRqgchsZJ0q(samples.Select((PerformanceEntry x) => x.Process?.WorkingSetBytes));
		(long?, long?, long?) tuple2 = NRqgchsZJ0q(samples.Select((PerformanceEntry x) => x.Process?.PrivateBytes));
		(long?, long?, long?) tuple3 = NRqgchsZJ0q(samples.Select((PerformanceEntry x) => x.Process?.ManagedHeapBytes));
		(long?, long?, long?) tuple4 = NRqgchsZJ0q(samples.Select((PerformanceEntry x) => x.Process?.ManagedAllocatedBytes));
		(long?, long?, long?) tuple5 = NRqgchsZJ0q(((IEnumerable<PerformanceEntry>)samples).Select((Func<PerformanceEntry, long?>)((PerformanceEntry x) => x.Process?.ManagedGc0)));
		(long?, long?, long?) tuple6 = NRqgchsZJ0q(((IEnumerable<PerformanceEntry>)samples).Select((Func<PerformanceEntry, long?>)((PerformanceEntry x) => x.Process?.ManagedGc1)));
		(long?, long?, long?) tuple7 = NRqgchsZJ0q(((IEnumerable<PerformanceEntry>)samples).Select((Func<PerformanceEntry, long?>)((PerformanceEntry x) => x.Process?.ManagedGc2)));
		(long?, long?, long?) tuple8 = NRqgchsZJ0q(((IEnumerable<PerformanceEntry>)samples).Select((Func<PerformanceEntry, long?>)((PerformanceEntry x) => x.Sample.MemoryTrimCount)));
		(long?, long?, long?) tuple9 = NRqgchsZJ0q(samples.Select((PerformanceEntry x) => x.Sample.MemoryTrimmedBytes));
		(long?, long?, long?) tuple10 = NRqgchsZJ0q(((IEnumerable<PerformanceEntry>)samples).Select((Func<PerformanceEntry, long?>)((PerformanceEntry x) => x.Process?.Handles)));
		(long?, long?, long?) tuple11 = NRqgchsZJ0q(((IEnumerable<PerformanceEntry>)samples).Select((Func<PerformanceEntry, long?>)((PerformanceEntry x) => x.Process?.GdiObjects)));
		(long?, long?, long?) tuple12 = NRqgchsZJ0q(((IEnumerable<PerformanceEntry>)samples).Select((Func<PerformanceEntry, long?>)((PerformanceEntry x) => x.Process?.UserObjects)));
		(long?, long?, long?) tuple13 = NRqgchsZJ0q(array2.Select((PerformanceEntry x) => x.Sample.FlashTotalMemoryBytes));
		(long?, long?, long?) tuple14 = NRqgchsZJ0q(array2.Select((PerformanceEntry x) => x.Sample.FlashFreeMemoryBytes));
		ulong num2 = 0uL;
		ulong num3 = 0uL;
		ulong num4 = 0uL;
		ulong num5 = 0uL;
		ulong num6 = 0uL;
		bool flag = false;
		for (int num7 = 1; num7 < samples.Length; num7++)
		{
			PerformanceEntry performanceEntry = samples[num7 - 1];
			PerformanceEntry performanceEntry2 = samples[num7];
			uint? num8 = performanceEntry.Process?.PageFaults;
			uint? num9 = num8;
			if (num9.HasValue)
			{
				uint valueOrDefault = num9.GetValueOrDefault();
				uint? num10 = performanceEntry2.Process?.PageFaults;
				num9 = num10;
				if (num9.HasValue)
				{
					uint valueOrDefault2 = num9.GetValueOrDefault();
					num2 += mwZgcjXBN5J(valueOrDefault2, valueOrDefault);
				}
			}
			if (!performanceEntry.Sample.Active || !performanceEntry2.Sample.Active || !performanceEntry.Sample.PresentationActive || !performanceEntry2.Sample.PresentationActive || performanceEntry.Sample.PresentationSession != performanceEntry2.Sample.PresentationSession)
			{
				continue;
			}
			num3 += mwZgcjXBN5J(performanceEntry2.Sample.Shown, performanceEntry.Sample.Shown);
			num4 += mwZgcjXBN5J(performanceEntry2.Sample.Late, performanceEntry.Sample.Late);
			num5 += mwZgcjXBN5J(performanceEntry2.Sample.Dropped, performanceEntry.Sample.Dropped);
			num9 = performanceEntry.Sample.SourceSkipped;
			if (num9.HasValue)
			{
				uint valueOrDefault3 = num9.GetValueOrDefault();
				num9 = performanceEntry2.Sample.SourceSkipped;
				if (num9.HasValue)
				{
					uint valueOrDefault4 = num9.GetValueOrDefault();
					num6 += mwZgcjXBN5J(valueOrDefault4, valueOrDefault3);
					flag = true;
				}
			}
		}
		return new Dictionary<string, object>(StringComparer.Ordinal)
		{
			["Format"] = 1,
			["RetentionMinutes"] = P_0.Header.RetentionMinutes,
			["Samples"] = samples.Length,
			["ActiveSamples"] = array.Length,
			["FirstElapsedMs"] = samples.FirstOrDefault()?.ElapsedMs,
			["LastElapsedMs"] = samples.LastOrDefault()?.ElapsedMs,
			["RetainedMs"] = ((samples.Length > 1) ? (samples[^1].ElapsedMs - samples[0].ElapsedMs) : 0),
			["DroppedPending"] = P_0.Header.DroppedPending,
			["SamplingFailures"] = P_0.Header.SamplingFailures,
			["CheckpointFailures"] = P_0.Header.CheckpointFailures,
			["FirstWorkingSetBytes"] = tuple.Item1,
			["LastWorkingSetBytes"] = tuple.Item2,
			["WorkingSetBytesChange"] = tuple.Item3,
			["FirstPrivateBytes"] = tuple2.Item1,
			["LastPrivateBytes"] = tuple2.Item2,
			["PrivateBytesChange"] = tuple2.Item3,
			["FirstManagedHeapBytes"] = tuple3.Item1,
			["LastManagedHeapBytes"] = tuple3.Item2,
			["ManagedHeapBytesChange"] = tuple3.Item3,
			["ManagedAllocatedBytesIncrease"] = tuple4.Item3,
			["ManagedGc0Increase"] = tuple5.Item3,
			["ManagedGc1Increase"] = tuple6.Item3,
			["ManagedGc2Increase"] = tuple7.Item3,
			["WorkingSetTrimsIncrease"] = tuple8.Item3,
			["TrimmedWorkingSetBytesIncrease"] = tuple9.Item3,
			["FirstHandles"] = tuple10.Item1,
			["LastHandles"] = tuple10.Item2,
			["HandlesChange"] = tuple10.Item3,
			["FirstGdiObjects"] = tuple11.Item1,
			["LastGdiObjects"] = tuple11.Item2,
			["GdiObjectsChange"] = tuple11.Item3,
			["FirstUserObjects"] = tuple12.Item1,
			["LastUserObjects"] = tuple12.Item2,
			["UserObjectsChange"] = tuple12.Item3,
			["FirstActiveFlashTotalMemoryBytes"] = tuple13.Item1,
			["LastActiveFlashTotalMemoryBytes"] = tuple13.Item2,
			["ActiveFlashTotalMemoryBytesChange"] = tuple13.Item3,
			["FirstActiveFlashFreeMemoryBytes"] = tuple14.Item1,
			["LastActiveFlashFreeMemoryBytes"] = tuple14.Item2,
			["ActiveFlashFreeMemoryBytesChange"] = tuple14.Item3,
			["LogicalProcessors"] = samples.Select((PerformanceEntry x) => x.Process?.LogicalProcessors).LastOrDefault((int? x) => x.HasValue),
			["PeakCpuPercent"] = (from x in samples
				where (x.Process?.CpuPercent).HasValue
				select x.Process.CpuPercent).DefaultIfEmpty().Max(),
			["PageFaultsIncrease"] = num2,
			["MinimumActiveFlashFps"] = ((array3.Length != 0) ? new double?(array3.Min((PerformanceEntry x) => (double)x.Sample.FlashFrames * 1000.0 / (double)x.Sample.FlashWindowMs)) : ((double?)null)),
			["PeakActiveFlashGapMs"] = ((IEnumerable<PerformanceEntry>)array2).Select((Func<PerformanceEntry, int?>)((PerformanceEntry x) => x.Sample.FlashPeakGapMs)).DefaultIfEmpty().Max(),
			["PeakActiveFlashP95GapMs"] = ((IEnumerable<PerformanceEntry>)array2).Select((Func<PerformanceEntry, int?>)((PerformanceEntry x) => x.Sample.FlashP95GapMs)).DefaultIfEmpty().Max(),
			["ActiveFlashSlowFrames"] = ((array2.Length == 0) ? ((long?)null) : new long?(array2.Sum((PerformanceEntry x) => x.Sample.FlashSlowFrames))),
			["PeakActiveUiDelayMs"] = array.Select((PerformanceEntry x) => x.Sample.UiPeakDelayMs).DefaultIfEmpty().Max(),
			["PeakActiveUiP95DelayMs"] = array.Select((PerformanceEntry x) => x.Sample.UiP95DelayMs).DefaultIfEmpty().Max(),
			["ActiveUiStalls200Ms"] = array.Sum((PerformanceEntry x) => x.Sample.UiStalls200Ms),
			["PeakActiveUiPostedDelayMs"] = array.Select((PerformanceEntry x) => x.Sample.UiPostedPeakDelayMs).DefaultIfEmpty().Max(),
			["ActiveUiPostedSamples"] = num,
			["ActiveUiPostedStalls200Ms"] = ((num > 0) ? new long?(array.Sum((PerformanceEntry x) => x.Sample.UiPostedStalls200Ms)) : ((long?)null)),
			["PeakActiveUiTimerAgeMs"] = array.Select((PerformanceEntry x) => x.Sample.UiTimerAgeMs).DefaultIfEmpty().Max(),
			["PeakActiveHostFlashCallMs"] = aTtgcUWWL5u(array, UiWorkKind.FlashCall),
			["PeakActiveHostSnapshotApplyMs"] = aTtgcUWWL5u(array, UiWorkKind.SnapshotApply),
			["PeakActiveHostBattlePaintMs"] = aTtgcUWWL5u(array, UiWorkKind.BattlePaint),
			["PeakActiveHostMaintenanceTickMs"] = aTtgcUWWL5u(array, UiWorkKind.MaintenanceTick),
			["ActiveCoachWindowOpenSamples"] = (array.Any((PerformanceEntry x) => x.Sample.CoachWindowOpen.HasValue) ? new int?(array.Count((PerformanceEntry x) => x.Sample.CoachWindowOpen == true)) : ((int?)null)),
			["PeakActiveCoachQueueDepth"] = array.Select((PerformanceEntry x) => x.Sample.CoachQueueDepth).DefaultIfEmpty().Max(),
			["PeakActiveCoachAnalysisMs"] = array.Select((PerformanceEntry x) => x.Sample.CoachAnalysisPeakMs).DefaultIfEmpty().Max(),
			["ActivePresentationShownIncrease"] = num3,
			["ActivePresentationLateIncrease"] = num4,
			["ActivePresentationDropsIncrease"] = num5,
			["ActiveSourceSkippedIncrease"] = (flag ? new ulong?(num6) : ((ulong?)null)),
			["PeakActiveQueueDelayUs"] = array.Where((PerformanceEntry x) => x.Sample.NativeDetailsAvailable).Select((Func<PerformanceEntry, uint?>)((PerformanceEntry x) => x.Sample.PeakQueueDelayUs)).DefaultIfEmpty()
				.Max(),
			["PeakActiveSourceQueueDepth"] = (from x in array
				where x.Sample.SourceQueueDepth.HasValue
				select x.Sample.SourceQueueDepth).DefaultIfEmpty().Max(),
			["PeakActivePresentationQueueDepth"] = (from x in array
				where x.Sample.PresentationQueueDepth.HasValue
				select x.Sample.PresentationQueueDepth).DefaultIfEmpty().Max(),
			["PeakTraceDropped"] = samples.Select((PerformanceEntry x) => x.Sample.TraceDropped).DefaultIfEmpty().Max(),
			["PeakTraceFailedBatches"] = samples.Select((PerformanceEntry x) => x.Sample.TraceFailedBatches).DefaultIfEmpty().Max(),
			["PeakProcessSampleDelayMs"] = samples.Select((PerformanceEntry x) => x.ProcessSampleDelayMs).DefaultIfEmpty().Max()
		};
	}

	private static double? aTtgcUWWL5u(IEnumerable<PerformanceEntry> P_0, UiWorkKind P_1)
	{
		CallbackScope46_0 CS_0024_003C_003E8__locals2 = new CallbackScope46_0();
		CS_0024_003C_003E8__locals2.HJO01smRtNf = P_1;
		return (from x in P_0.SelectMany((PerformanceEntry x) => x.Sample.HostWork ?? Array.Empty<UiWorkSample>())
			where x.Kind == CS_0024_003C_003E8__locals2.HJO01smRtNf && x.Calls > 0
			select x).Select((Func<UiWorkSample, double?>)((UiWorkSample x) => x.PeakMs)).DefaultIfEmpty().Max();
	}

	public static string wIZgcmOWB7q(PerformanceSnapshot P_0)
	{
		return "奶龙画面性能观测摘要\n" + JsonSerializer.Serialize(uJUgcZxvvoC(P_0), new JsonSerializerOptions
		{
			WriteIndented = true
		}) + "\n\nActive=前台可见游戏；帧率、卡顿汇总仅统计 Active 样本。Process 内存是整个奶龙进程，Flash 内存来自播放器只读回调。\nP95 为 1ms 分桶、最高 255ms 的近似值，Peak 是未截断峰值。缺失字段/null 表示未提供或不可读取，不代表零。\nUiPeak 是普通WM_TIMER心跳迟到，不等于连续冻结；UiPostedPeak 是独立投递UI消息的排队耗时。UiTimerAge 大但 UiPostedPeak 小时，应检查计时器调度饥饿。\nHostWork 仅统计客户端主动COM调用、卡片构建、同步绘制和每秒维护；各段包含嵌套工作，耗时不可直接相加。它不包含Flash自行执行的所有脚本/绘制。\nCoach 字段仅观测对战小助手窗口、待分析队列和本采样窗口分析调用；未提供时为null，不等于未开启或零耗时。\nManagedHeap/ManagedAllocated/ManagedGc 是.NET宿主观测，不是Flash堆；采样不强制垃圾回收，GC次数也不表示停顿时长。\nCpuPercent 按全部逻辑处理器总容量归一化；单个繁忙 Flash 线程可能只占总容量的几个百分点，请结合 LogicalProcessors 判断。\nFlash/UI Peak 是采样窗口峰值；原生 Peak* 是呈现管线累计峰值，观测到峰值的采样时刻不等于它实际发生的时刻。\nFlashSlowFrames 是每个采样窗口的慢帧数；页面缺页计数含软缺页，不能仅据此认定磁盘换页。\n原生呈现计数按同一 PresentationSession 求差，已处理32位回绕；会话重建不算作巨量丢帧。\n这是观测数据，不会单独判定内存泄漏或具体模块故障；应对比相同场景/负载及前后台状态。\n";
	}

	static PerformanceHistoryStore()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		PoLgcRAKjWF = new string[2] { "performance-current.jsonl", "performance-previous.jsonl" };
		foMgcQKTkph = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
	}

	[CompilerGenerated]
	private void kgPgctAfDEc(object? P_0)
	{
		kB4gcWIJQiM();
	}

	[CompilerGenerated]
	private void Rovgcw3XP4g(object? P_0)
	{
		gU6gc3qyd71();
	}

	[CompilerGenerated]
	private void T6PgcCfA9q9(object? P_0)
	{
		gU6gc3qyd71();
	}

	[CompilerGenerated]
	internal static (long?, long?, long?) NRqgchsZJ0q(IEnumerable<long?> values)
	{
		long[] array = values.Where(delegate(long? x)
		{
			long? num = x;
			return num.HasValue;
		}).Select(delegate(long? x)
		{
			long? num = x;
			return num.Value;
		}).ToArray();
		if (array.Length != 0)
		{
			return (array[0], array[^1], array[^1] - array[0]);
		}
		return (null, null, null);
	}
}
