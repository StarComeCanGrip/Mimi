using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using Mimi.Deobfuscation;
using MxClient.Core.Diag;

using MxClient.Core.Diagnostics;


namespace MxClient.Core.Diagnostics;

internal static class ExceptionDiagnostics
{
	private sealed class Entry : IEquatable<Entry>
	{

		[CompilerGenerated]
		private Type xOr0shkkyrE
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Diagnostics.ExceptionDiagnostics.Entry).TypeHandle);
			}
		}

		[JsonPropertyName("TimeUtc")]
		public DateTimeOffset Ugh0sQsFwy6 { get; init; }

		[JsonPropertyName("Kind")]
		public string Kind { get; init; }

		[JsonPropertyName("Data")]
		public object jmV0spD3oCq { get; init; }

		public Entry(DateTimeOffset P_0, string P_1, object P_2)
		{
			this.Ugh0sQsFwy6 = P_0;
			this.Kind = P_1;
			this.jmV0spD3oCq = P_2;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Entry");
			stringBuilder.Append(" { ");
			if (fJ70smxeIZ6(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool fJ70smxeIZ6(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("TimeUtc = ");
			P_0.Append(Ugh0sQsFwy6.ToString());
			P_0.Append(", Kind = ");
			P_0.Append((object?)Kind);
			P_0.Append(", Data = ");
			P_0.Append(jmV0spD3oCq);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Entry? P_0, Entry? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Entry? P_0, Entry? P_1)
		{


			if ((object)P_0 == P_1)
			{
				return true;
			}
			return P_0?.Equals(P_1) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(xOr0shkkyrE) * -1521134295 + EqualityComparer<DateTimeOffset>.Default.GetHashCode(this.Ugh0sQsFwy6)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<object>.Default.GetHashCode(this.jmV0spD3oCq);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Entry);
		}

		[CompilerGenerated]
		public bool Equals(Entry? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null)
				{
					if (xOr0shkkyrE == P_0.xOr0shkkyrE && EqualityComparer<DateTimeOffset>.Default.Equals(this.Ugh0sQsFwy6, P_0.Ugh0sQsFwy6))
					{
						if (EqualityComparer<string>.Default.Equals(this.Kind, P_0.Kind))
						{
							return EqualityComparer<object>.Default.Equals(this.jmV0spD3oCq, P_0.jmV0spD3oCq);
						}
					}
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Entry srN0stXdTeG()
		{
			return new Entry(this);
		}

		[CompilerGenerated]
		private Entry(Entry P_0)
		{
			this.Ugh0sQsFwy6 = P_0.Ugh0sQsFwy6;
			this.Kind = P_0.Kind;
			this.jmV0spD3oCq = P_0.jmV0spD3oCq;
		}

		[CompilerGenerated]
		public void iOL0swXTEMg(out DateTimeOffset P_0, out string P_1, out object P_2)
		{
			P_0 = Ugh0sQsFwy6;
			P_1 = Kind;
			P_2 = jmV0spD3oCq;
		}

		static Entry()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class SessionDiagnosticWriter
	{
		private readonly object uVe0THNxsn6;

		private readonly object orb0T0CFJ5o;

		private readonly Queue<Entry> rIw0TEmlZbo;

		private readonly string uAB0TudtBM1;

		private readonly string YN60TK2jVfw;

		private readonly string eG00TP7AHKx;

		private readonly Timer Fq60TGZa6OC;

		private bool m8s0T64RnXC;

		private int hUE0ToSSNh3;

		public SessionDiagnosticWriter(string P_0, int P_1)
		{
			uVe0THNxsn6 = new object();
			orb0T0CFJ5o = new object();
			rIw0TEmlZbo = new Queue<Entry>();
			Directory.CreateDirectory(P_0);
			uAB0TudtBM1 = Path.Combine(P_0, "current.jsonl");
			YN60TK2jVfw = Path.Combine(P_0, "current.1.jsonl");
			string text = (File.Exists(uAB0TudtBM1) ? uAB0TudtBM1 : YN60TK2jVfw);
			string text2 = DSVgxUrLyg9(text);
			bool flag = File.Exists(text) && (text2 == null || !text2.TrimEnd().Split('\n')[^1].Contains("\"Kind\":\"session-end\"", StringComparison.Ordinal));
			if (File.Exists(text))
			{
				File.Move(text, Path.Combine(P_0, "previous.jsonl"), overwrite: true);
				string text3 = Path.Combine(P_0, "previous.1.jsonl");
				if (!File.Exists(YN60TK2jVfw))
				{
					File.Delete(text3);
				}
				else
				{
					File.Move(YN60TK2jVfw, text3, overwrite: true);
				}
			}
			Assembly assembly = Type.GetTypeFromHandle(typeof(global::MxClient.Core.Diagnostics.ExceptionDiagnostics).TypeHandle).Assembly;
			eG00TP7AHKx = SbH0TykmO33(new Entry(DateTimeOffset.UtcNow, "session-start", SFPgxqJyY4E(("MetadataVersion", 2), ("CombatObservationSchema", 1), ("Slot", P_1), ("Session", Guid.NewGuid()), ("PreviousUnclean", flag), ("Version", assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()?.InformationalVersion), ("Build", assembly.ManifestModule.ModuleVersionId), ("Windows", Environment.OSVersion.Version.ToString()), ("Runtime", Environment.Version.ToString()), ("Architecture", RuntimeInformation.ProcessArchitecture.ToString()))));
			File.WriteAllText(uAB0TudtBM1, eG00TP7AHKx, RpjgxXv9Vp0);
			Fq60TGZa6OC = new Timer(delegate
			{
				s3b0TbdbmMF();
			}, null, 500, 500);
		}

		public void zVX0sfakien(string P_0, object P_1, bool P_2)
		{
			lock (uVe0THNxsn6)
			{
				if (m8s0T64RnXC)
				{
					return;
				}
				if (rIw0TEmlZbo.Count == 256)
				{
					rIw0TEmlZbo.Dequeue();
					hUE0ToSSNh3++;
				}
				rIw0TEmlZbo.Enqueue(new Entry(DateTimeOffset.UtcNow, P_0, P_1));
			}
			if (P_2)
			{
				s3b0TbdbmMF();
			}
		}

		public void yq50szQgjNo()
		{
			lock (uVe0THNxsn6)
			{
				m8s0T64RnXC = true;
				rIw0TEmlZbo.Enqueue(new Entry(DateTimeOffset.UtcNow, "session-end", SFPgxqJyY4E()));
			}
			Fq60TGZa6OC.Dispose();
			s3b0TbdbmMF();
		}

		public void s3b0TbdbmMF()
		{
			lock (orb0T0CFJ5o)
			{
				Entry[] array;
				int num3;
				lock (uVe0THNxsn6)
				{
					if (rIw0TEmlZbo.Count == 0)
					{
						return;
					}
					array = rIw0TEmlZbo.ToArray();
					rIw0TEmlZbo.Clear();
					num3 = hUE0ToSSNh3;
					hUE0ToSSNh3 = 0;
				}
				try
				{
					StringBuilder stringBuilder = new StringBuilder();
					if (num3 != 0)
					{
						stringBuilder.Append(SbH0TykmO33(new Entry(DateTimeOffset.UtcNow, "journal-gap", SFPgxqJyY4E(("Dropped", num3)))));
					}
					long num4 = (new FileInfo(uAB0TudtBM1).Exists ? new FileInfo(uAB0TudtBM1).Length : 0);
					int num5 = RpjgxXv9Vp0.GetByteCount(stringBuilder.ToString());
					Entry[] array2 = array;
					for (int i = 0; i < array2.Length; i++)
					{
						string text = SbH0TykmO33(array2[i]);
						int byteCount = RpjgxXv9Vp0.GetByteCount(text);
						if (byteCount <= 24576)
						{
							if (num4 + num5 + byteCount > 786432)
							{
								File.AppendAllText(uAB0TudtBM1, stringBuilder.ToString(), RpjgxXv9Vp0);
								File.Move(uAB0TudtBM1, YN60TK2jVfw, overwrite: true);
								File.WriteAllText(uAB0TudtBM1, eG00TP7AHKx, RpjgxXv9Vp0);
								num4 = RpjgxXv9Vp0.GetByteCount(eG00TP7AHKx);
								stringBuilder.Clear();
								num5 = 0;
							}
							stringBuilder.Append(text);
							num5 += byteCount;
						}
					}
					if (stringBuilder.Length != 0)
					{
						File.AppendAllText(uAB0TudtBM1, stringBuilder.ToString(), RpjgxXv9Vp0);
					}
				}
				catch
				{
				}
			}
		}

		private static string SbH0TykmO33(Entry P_0)
		{
			return JsonSerializer.Serialize(P_0) + "\n";
		}

		[CompilerGenerated]
		private void Ms40TgZvp2j(object? P_0)
		{
			s3b0TbdbmMF();
		}

		static SessionDiagnosticWriter()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly string[] tZlgxhcanjm;

	private static readonly Encoding RpjgxXv9Vp0;

	private static readonly object o6OgxR21IEp;

	private static string? eBEgxQRbu0P;

	private static SessionDiagnosticWriter? BgtgxN05HNP;

	private static PerformanceHistoryStore? NZ4gx2uZMSW;

	[SpecialName]
	public static bool XdngxwFs8pH()
	{
		return Volatile.Read(in BgtgxN05HNP) != null;
	}

	public static void NTCgx3IsmQo(string P_0, int P_1)
	{
		lock (o6OgxR21IEp)
		{
			Interlocked.Exchange(ref NZ4gx2uZMSW, null)?.Dispose();
			SessionDiagnosticWriter? obj = Interlocked.Exchange(ref BgtgxN05HNP, null);
			if (obj != null)
			{
				obj.yq50szQgjNo();
			}
			eBEgxQRbu0P = P_0;
			try
			{
				Volatile.Write(ref BgtgxN05HNP, new SessionDiagnosticWriter(t4UgxZ4UjSL(P_0, P_1), P_1));
			}
			catch (Exception ex) when (dsrgxtJJG9x(ex))
			{
			}
			try
			{
				Volatile.Write(ref NZ4gx2uZMSW, new PerformanceHistoryStore(t4UgxZ4UjSL(P_0, P_1), P_1));
			}
			catch (Exception ex2) when (dsrgxtJJG9x(ex2))
			{
			}
		}
	}

	public static void TAKgxVAnHNN()
	{
		lock (o6OgxR21IEp)
		{
			PerformanceHistoryStore? obj = Interlocked.Exchange(ref NZ4gx2uZMSW, null);
			if (obj == null)
			{
			}
			else
			{
				obj.Dispose();
			}
			Interlocked.Exchange(ref BgtgxN05HNP, null)?.yq50szQgjNo();
		}
	}

	public static void weXgxlJrGLB(PerformanceSample P_0)
	{
		Volatile.Read(in NZ4gx2uZMSW)?.GMkgcnxahen(P_0);
	}

	public static void g4kgxIsEKBM(int P_0, int P_1, long P_2, uint P_3, bool P_4)
	{
		Volatile.Read(in NZ4gx2uZMSW)?.ArchiveBattle(P_0, P_1, P_2, P_3, P_4);
	}

	public static void neggxWHy6IB(string P_0, object P_1, bool P_2 = false)
	{
		Volatile.Read(in BgtgxN05HNP)?.zVX0sfakien(P_0, P_1, P_2);
	}

	public static Dictionary<string, object?> SFPgxqJyY4E(params (string, object?)[] fields)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>(fields.Length, StringComparer.Ordinal);
		int num = 0;
		while (num < fields.Length)
		{
			var (key, value) = fields[num];
			dictionary.Add(key, value);
			num++;
		}
		return dictionary;
	}

	public static void mnOgxveYiC5(Exception? exception, string P_1, bool P_2)
	{
		if (!XdngxwFs8pH())
		{
			return;
		}
		try
		{
			Exception ex = exception?.GetBaseException();
			Dictionary<string, object>[] item = (Dictionary<string, object>[])((ex == null) ? ((Array)Array.Empty<Dictionary<string, object>>()) : ((Array)(from frame in new StackTrace(ex, fNeedFileInfo: false).GetFrames().Take(16)
				select frame.GetMethod() into method
				where (object)method != null
				select SFPgxqJyY4E(("Type", method.DeclaringType?.FullName), ("Name", method.Name))).ToArray()));
			neggxWHy6IB("exception", SFPgxqJyY4E(("Source", P_1), ("Fatal", P_2), ("Type", exception?.GetType().FullName), ("RootType", ex?.GetType().FullName), ("HResult", ex?.HResult), ("Stack", item)), P_2);
		}
		catch
		{
		}
	}

	public static int q4TgxB6kIeB(string P_0)
	{
		lock (o6OgxR21IEp)
		{
			return PiigxjJCF5m(P_0);
		}
	}

	private static int PiigxjJCF5m(string P_0)
	{
		Volatile.Read(in BgtgxN05HNP)?.s3b0TbdbmMF();
		PerformanceHistoryStore yXs6CugcFTuPUcWEMTxK2 = Volatile.Read(in NZ4gx2uZMSW);
		yXs6CugcFTuPUcWEMTxK2?.kB4gcWIJQiM();
		string text = eBEgxQRbu0P;
		if (text == null)
		{
			return 0;
		}
		string text2 = P_0 + "." + Guid.NewGuid().ToString("N") + ".tmp";
		int num2 = 0;
		int i;
		try
		{
			using (FileStream stream = new FileStream(text2, FileMode.CreateNew, FileAccess.Write, FileShare.None))
			{
				using ZipArchive zipArchive = new ZipArchive(stream, ZipArchiveMode.Create);
				int num3 = 1;
				do
				{
					string text3 = t4UgxZ4UjSL(text, num3);
					string[] array = tZlgxhcanjm;
					for (i = 0; i < array.Length; i++)
					{
						string text4 = array[i];
						string text5 = DSVgxUrLyg9(Path.Combine(text3, text4));
						if (!string.IsNullOrEmpty(text5))
						{
							YLPgxm8Fwxe(zipArchive, $"slot-{num3}/{text4}", text5);
							num2++;
						}
					}
					foreach (string item in PerformanceHistoryStore.PoLgcRAKjWF.Concat<string>(from p in PerformanceHistoryStore.UcDgclDgbX4(text3)
						select Path.GetFileName(p)))
					{
						PerformanceSnapshot performanceSnapshot = ((yXs6CugcFTuPUcWEMTxK2 != null && yXs6CugcFTuPUcWEMTxK2.Slot == num3 && item == PerformanceHistoryStore.PoLgcRAKjWF[0]) ? yXs6CugcFTuPUcWEMTxK2.OhNgcVQVuNj() : PerformanceHistoryStore.quGgcBcT5Uo(Path.Combine(text3, item)));
						if ((object)performanceSnapshot != null && performanceSnapshot.Samples.Length != 0)
						{
							string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item);
							YLPgxm8Fwxe(zipArchive, $"slot-{num3}/{item}", PerformanceHistoryStore.d63gcvr7ovS(performanceSnapshot));
							YLPgxm8Fwxe(zipArchive, $"slot-{num3}/{fileNameWithoutExtension}-summary.json", JsonSerializer.Serialize(PerformanceHistoryStore.uJUgcZxvvoC(performanceSnapshot)));
							YLPgxm8Fwxe(zipArchive, $"slot-{num3}/{fileNameWithoutExtension}-summary.txt", PerformanceHistoryStore.wIZgcmOWB7q(performanceSnapshot));
							num2++;
						}
					}
					num3++;
				}
				while (num3 <= 10);
				if (num2 != 0)
				{
					YLPgxm8Fwxe(zipArchive, "说明.txt", "奶龙诊断包 · 格式 1\ncurrent 是最近一次运行，previous 是前一次运行，.1 是同次运行较早的分段。\n时间为 UTC。上次未正常结束仅表示未写入退出记录，强退、系统关机或进程崩溃均可能出现。\n记录包括客户端版本、异常类型和方法名、画面组件状态，以及最近对局的技能、PP 与标记编号。\n");
					YLPgxm8Fwxe(zipArchive, "卡顿诊断说明.txt", "感觉卡顿时请尽快导出，保留卡顿前后的观测。导出过程不会重建播放器或断开游戏。\nperformance-current 是本次运行最近约60分钟的性能记录（旧版本约30分钟，实际以Header.RetentionMinutes为准），performance-previous 是上一次运行的最后一份后台检查点。\nperformance-battle 是每场天梯结束时冻结的最近60分钟窗口，每槽最多10份；窗口可重叠，按StartedUtc/ElapsedMs去重，不代表10份独立采样。\n性能记录含前后台/战斗状态、原画帧间隔、画面呈现计数、进程内存/CPU/句柄及队列观测；不包含原始登录日志、登录凭证或封包内容。\nbattle_opening 记录首回合前的资源完成上报与回执、开场动画结束上报和首次就绪。\nbattle_playback_visual 记录战斗结算后等待至少 15 秒时的回合、等待时长及实际观测到的 Flash 动画事件。\nflashEvents 为空列表表示该时段未观测到列出的动画事件，null 表示 Flash 事件采样不可用。事件记录不包含画面。\nElapsedMs 是运行内相对时间；摘要是观测汇总，不能单独证明内存泄漏或某模块故障。后台检查点每30秒更新，导出会补入当前可用尾部。\n");
					goto end_IL_0039;
				}
				i = 0;
				goto end_IL_000e;
				end_IL_0039:;
			}
			File.Move(text2, P_0, overwrite: true);
			i = num2;
			end_IL_000e:;
		}
		finally
		{
			try
			{
				File.Delete(text2);
			}
			catch (Exception ex) when (dsrgxtJJG9x(ex))
			{
			}
		}
		return i;
	}

	private static string t4UgxZ4UjSL(string P_0, int P_1)
	{
		return Path.Combine(P_0, $"slot-{P_1}");
	}

	private static string? DSVgxUrLyg9(string P_0)
	{
		string result;
		try
		{
			using FileStream fileStream = new FileStream(P_0, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			long length = fileStream.Length;
			if ((length > 0 && length <= 786432) || 1 == 0)
			{
				byte[] array = new byte[(int)length];
				fileStream.ReadExactly(array);
				int num2 = Array.LastIndexOf(array, (byte)10);
				result = ((num2 < 0) ? null : RpjgxXv9Vp0.GetString(array, 0, num2 + 1));
			}
			else
			{
				result = null;
			}
		}
		catch (Exception ex) when (dsrgxtJJG9x(ex))
		{
			result = null;
		}
		return result;
	}

	private static void YLPgxm8Fwxe(ZipArchive P_0, string P_1, string P_2)
	{
		using StreamWriter streamWriter = new StreamWriter(P_0.CreateEntry(P_1, CompressionLevel.Fastest).Open(), RpjgxXv9Vp0);
		streamWriter.Write(P_2);
	}

	private static bool dsrgxtJJG9x(Exception P_0)
	{
		if (!(P_0 is IOException) && !(P_0 is UnauthorizedAccessException))
		{
			return false;
		}
		return true;
	}

	static ExceptionDiagnostics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		tZlgxhcanjm = new string[4] { "current.1.jsonl", "current.jsonl", "previous.1.jsonl", "previous.jsonl" };
		RpjgxXv9Vp0 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false);
		o6OgxR21IEp = new object();
	}
}
