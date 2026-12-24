using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Threading;
using Mimi.Deobfuscation;

namespace MxClient.Core.Replay;

internal sealed record RecordingStorage
{
	private static class Shared
	{
		internal static readonly string FileName;

		internal static readonly object Gate;

		internal static RecordingStorage Value;

		private static DateTime _lastRead;

		internal static readonly Timer Poll;

		static Shared()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
			FileName = Path.Combine(AppConfig.OwnDir, "recording-storage.json");
			Gate = new object();
			Value = Default;
			Refresh();
			Poll = new Timer(delegate
			{
				Refresh();
			}, null, 5000, 5000);
		}

		private static void Refresh()
		{
			lock (Gate)
			{
				try
				{
					DateTime lastWriteTimeUtc = File.GetLastWriteTimeUtc(FileName);
					if (!(lastWriteTimeUtc == _lastRead))
					{
						Volatile.Write(ref Value, ReadFile(FileName));
						_lastRead = lastWriteTimeUtc;
					}
				}
				catch (Exception ex) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					Exception ex2 = ex;
					return ((Func<bool>)(() => (ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is JsonException || ex2 is ArgumentException) ? true : false))();
				}).Invoke())
				{
				}
			}
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope43_0
	{
		public bool legacy;

		static CallbackScope43_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(RecordingStorage);
		}
	}

	public string VideoDirectory { get; init; }

	public string ReplayDirectory { get; init; }

	public decimal VideoLimitGb { get; init; }

	internal static RecordingStorage Default => new RecordingStorage(Path.Combine(AppConfig.OwnDir, "videos"), Path.Combine(AppConfig.OwnDir, "replays"), 1m);

	internal long LimitBytes => (long)(VideoLimitGb * 1024m * 1024m * 1024m);

	public string? PreviousVideoDirectory { get; init; }

	public string? PreviousReplayDirectory { get; init; }

	internal static RecordingStorage Current => Volatile.Read(in Shared.Value);

	internal const decimal MinGb = 0.1m;

	internal const decimal MaxGb = 1000000m;

	internal const string VideoFolderName = "米米录屏";

	internal const string ReplayFolderName = "米米回放";

	internal const string SettingsMutex = "Local\\Tianji.RecordingStorage.Settings";

	internal const string TrimMutex = "Local\\Tianji.RecordingStorage.Trim";

	public RecordingStorage(string VideoDirectory, string ReplayDirectory, decimal VideoLimitGb)
	{
		this.VideoDirectory = VideoDirectory;
		this.ReplayDirectory = ReplayDirectory;
		this.VideoLimitGb = VideoLimitGb;
	}

	private static RecordingStorage ReadFile(string path)
	{
		try
		{
			using FileStream utf8Json = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
			return (JsonSerializer.Deserialize<RecordingStorage>(utf8Json) ?? throw new JsonException()).Checked();
		}
		catch (FileNotFoundException)
		{
			return Default;
		}
		catch (DirectoryNotFoundException)
		{
			return Default;
		}
	}

	internal RecordingStorage Checked()
	{
		if (!(VideoLimitGb < 0.1m) && !(VideoLimitGb > 1000000m))
		{
			if (!Path.IsPathFullyQualified(VideoDirectory) || !Path.IsPathFullyQualified(ReplayDirectory))
			{
				throw new ArgumentException("请选择完整的文件夹路径。");
			}
			string text = Path.TrimEndingDirectorySeparator(Path.GetFullPath(VideoDirectory));
			string text2 = Path.TrimEndingDirectorySeparator(Path.GetFullPath(ReplayDirectory));
			if (!ContainsFolder(text, text2) && !ContainsFolder(text2, text))
			{
				return this with
				{
					VideoDirectory = text,
					ReplayDirectory = text2
				};
			}
			throw new ArgumentException("录屏和游戏回放要分别存放，两个文件夹不能相同或互相包含。");
		}
		throw new ArgumentException("请填写有效的录屏上限。");
	}

	internal static bool ContainsFolder(string parent, string path)
	{
		string relativePath = Path.GetRelativePath(parent, path);
		if (!Path.IsPathRooted(relativePath) && relativePath != "..")
		{
			return !relativePath.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal);
		}
		return false;
	}

	internal static string PickFolder(string selected, bool video)
	{
		string folder = Path.TrimEndingDirectorySeparator(Path.GetFullPath(selected));
		string defaultFolder = video ? Default.VideoDirectory : Default.ReplayDirectory;
		if (SameFolder(folder, defaultFolder) || HasRecordingFolderName(folder, video))
		{
			return folder;
		}
		return Path.Combine(folder, video ? VideoFolderName : ReplayFolderName);
	}

	internal static bool HasRecordingFolderName(string folder, bool video)
	{
		string name = Path.GetFileName(Path.TrimEndingDirectorySeparator(folder));
		// 旧目录仍可选择和迁移，新建目录使用米米名称。
		return name == (video ? VideoFolderName : ReplayFolderName)
			|| name == (video ? "天机录屏" : "天机回放");
	}

	internal static bool SameFolder(string a, string b)
	{
		return StringComparer.OrdinalIgnoreCase.Equals(a, b);
	}

	internal static RecordingStorage Save(RecordingStorage before, RecordingStorage chosen, bool requireUnchanged = false)
	{
		using Mutex mutex = new Mutex(initiallyOwned: false, "Local\\Tianji.RecordingStorage.Settings");
		try
		{
			if (!mutex.WaitOne(3000))
			{
				throw new IOException("其他窗口正在保存，请再点一次保存。");
			}
		}
		catch (AbandonedMutexException)
		{
		}
		try
		{
			lock (Shared.Gate)
			{
				RecordingStorage recordingStorage = ReadFile(Shared.FileName);
				if (!requireUnchanged || !(before != recordingStorage))
				{
					RecordingStorage recordingStorage2 = new RecordingStorage(SameFolder(before.VideoDirectory, chosen.VideoDirectory) ? recordingStorage.VideoDirectory : chosen.VideoDirectory, SameFolder(before.ReplayDirectory, chosen.ReplayDirectory) ? recordingStorage.ReplayDirectory : chosen.ReplayDirectory, (before.VideoLimitGb == chosen.VideoLimitGb) ? recordingStorage.VideoLimitGb : chosen.VideoLimitGb).Checked();
					recordingStorage2 = recordingStorage2 with
					{
						PreviousVideoDirectory = (SameFolder(recordingStorage.VideoDirectory, recordingStorage2.VideoDirectory) ? recordingStorage.PreviousVideoDirectory : recordingStorage.VideoDirectory),
						PreviousReplayDirectory = (SameFolder(recordingStorage.ReplayDirectory, recordingStorage2.ReplayDirectory) ? recordingStorage.PreviousReplayDirectory : recordingStorage.ReplayDirectory)
					};
					if (!SameFolder(recordingStorage.VideoDirectory, recordingStorage2.VideoDirectory))
					{
						CheckWritable(recordingStorage2.VideoDirectory);
					}
					if (!SameFolder(recordingStorage.ReplayDirectory, recordingStorage2.ReplayDirectory))
					{
						CheckWritable(recordingStorage2.ReplayDirectory);
					}
					Directory.CreateDirectory(AppConfig.OwnDir);
					string text = Shared.FileName + "." + Guid.NewGuid().ToString("N") + ".tmp";
					try
					{
						File.WriteAllText(text, JsonSerializer.Serialize(recordingStorage2));
						File.Move(text, Shared.FileName, overwrite: true);
					}
					finally
					{
						File.Delete(text);
					}
					Volatile.Write(ref Shared.Value, recordingStorage2);
					return recordingStorage2;
				}
				throw new IOException("存储设置已在其他窗口修改，请重新打开确认迁移位置。");
			}
		}
		finally
		{
			mutex.ReleaseMutex();
		}
	}

	private static void CheckWritable(string directory)
	{
		Directory.CreateDirectory(directory);
		using FileStream fileStream = new FileStream(Path.Combine(directory, Guid.NewGuid().ToString("N") + ".tmp"), FileMode.CreateNew, FileAccess.Write, FileShare.None, 1, FileOptions.DeleteOnClose);
		fileStream.WriteByte(0);
	}

	internal static string VideoName(string kind, DateTime now)
	{
		return $"米米{kind}_{now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture)}_{Guid.NewGuid():N}.mp4";
	}

	internal static bool IsAutomaticVideo(FileInfo file, bool allowLegacy)
	{
		if ((file.Attributes & FileAttributes.ReparsePoint) == 0)
		{
			string[] array = Path.GetFileNameWithoutExtension(file.Name).Split('_');
			bool flag = (uint)(array.Length - 3) <= 1u;
			if (flag)
			{
				bool flag2;
				switch (array[0])
				{
				default:
					flag2 = false;
					break;
				case "天机天梯":
				case "天机对战":
				case "天机回放":
				case "米米天梯":
				case "米米对战":
				case "米米回放":
					flag2 = true;
					break;
				}
				flag = flag2;
			}
			if (!flag || !DateTime.TryParseExact(array[1] + "_" + array[2], "yyyyMMdd_HHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out var _))
			{
				return false;
			}
			Guid result2;
			if (array.Length != 3)
			{
				return Guid.TryParseExact(array[3], "N", out result2);
			}
			return allowLegacy;
		}
		return false;
	}

	internal static void TrimVideos(string directory, long limit)
	{
		if (!Directory.Exists(directory))
		{
			return;
		}
		using Mutex mutex = new Mutex(initiallyOwned: false, "Local\\Tianji.RecordingStorage.Trim");
		try
		{
			if (!mutex.WaitOne(5000))
			{
				return;
			}
		}
		catch (AbandonedMutexException)
		{
		}
		try
		{
			CallbackScope43_0 CS_0024_003C_003E8__locals2 = new CallbackScope43_0();
			CS_0024_003C_003E8__locals2.legacy = SameFolder(directory, Default.VideoDirectory);
			EnumerationOptions enumerationOptions = new EnumerationOptions
			{
				AttributesToSkip = FileAttributes.ReparsePoint
			};
			List<FileInfo> list = (from f in new DirectoryInfo(directory).EnumerateFiles("*.mp4", enumerationOptions)
				where IsAutomaticVideo(f, CS_0024_003C_003E8__locals2.legacy)
				orderby f.LastWriteTimeUtc
				select f).ThenBy<FileInfo, string>((FileInfo f) => f.Name, StringComparer.Ordinal).ToList();
			long num = list.Sum((FileInfo f) => f.Length);
			Exception obj2 = default(Exception);
			Unsafe.SkipInit<Exception>(out obj2);
			int result = default(int);
			Unsafe.SkipInit<int>(out result);
			Exception ex3 = null;
			bool flag = false;
			Exception obj3 = default(Exception);
			foreach (FileInfo item in list)
			{
				if (num <= limit)
				{
					break;
				}
				try
				{
					using (new FileStream(item.FullName, FileMode.Open, FileAccess.ReadWrite, FileShare.None, 1, FileOptions.DeleteOnClose))
					{
					}
					num -= item.Length;
				}
				catch (FileNotFoundException)
				{
					num -= item.Length;
				}
				catch (Exception ex5) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					obj3 = ex5;
					return ((Func<bool>)delegate
					{
						obj2 = obj3;
						if (obj2 == null)
						{
							result = 0;
						}
						else
						{
							ex3 = obj2;
							if (ex3 is IOException || ex3 is UnauthorizedAccessException)
							{
								flag = true;
							}
							else
							{
								flag = false;
							}
							result = (flag ? 1 : 0);
						}
						return (byte)result != 0;
					})();
				}).Invoke())
				{
				}
			}
		}
		catch (Exception ex6) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception ex7 = ex6;
			return ((Func<bool>)(() => (ex7 is IOException || ex7 is UnauthorizedAccessException) ? true : false))();
		}).Invoke())
		{
		}
		finally
		{
			mutex.ReleaseMutex();
		}
	}

	[CompilerGenerated]
	private RecordingStorage(RecordingStorage original)
	{
		VideoDirectory = original.VideoDirectory;
		ReplayDirectory = original.ReplayDirectory;
		VideoLimitGb = original.VideoLimitGb;
		PreviousVideoDirectory = original.PreviousVideoDirectory;
		PreviousReplayDirectory = original.PreviousReplayDirectory;
	}

	[CompilerGenerated]
	public void Deconstruct(out string VideoDirectory, out string ReplayDirectory, out decimal VideoLimitGb)
	{
		VideoDirectory = this.VideoDirectory;
		ReplayDirectory = this.ReplayDirectory;
		VideoLimitGb = this.VideoLimitGb;
	}

	static RecordingStorage()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
