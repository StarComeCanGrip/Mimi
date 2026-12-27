using System;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Threading;

namespace MxClient.Core.Replay;

internal sealed partial record RecordingStorage(string VideoDirectory, string ReplayDirectory, decimal VideoLimitGb)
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
				catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
				{
				}
			}
		}
	}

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
		if (VideoLimitGb is < MinGb or > MaxGb)
			throw new ArgumentException("请填写有效的录屏上限。");
		if (!Path.IsPathFullyQualified(VideoDirectory) || !Path.IsPathFullyQualified(ReplayDirectory))
			throw new ArgumentException("请选择完整的文件夹路径。");
		string video = Path.TrimEndingDirectorySeparator(Path.GetFullPath(VideoDirectory));
		string replay = Path.TrimEndingDirectorySeparator(Path.GetFullPath(ReplayDirectory));
		if (ContainsFolder(video, replay) || ContainsFolder(replay, video))
			throw new ArgumentException("录屏和游戏回放要分别存放，两个文件夹不能相同或互相包含。");
		return this with { VideoDirectory = video, ReplayDirectory = replay };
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
		using var mutex = new Mutex(false, SettingsMutex);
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
				var current = ReadFile(Shared.FileName);
				if (requireUnchanged && before != current)
					throw new IOException("存储设置已在其他窗口修改，请重新打开确认迁移位置。");
				var updated = Merge(before, chosen, current);
				if (!SameFolder(current.VideoDirectory, updated.VideoDirectory)) CheckWritable(updated.VideoDirectory);
				if (!SameFolder(current.ReplayDirectory, updated.ReplayDirectory)) CheckWritable(updated.ReplayDirectory);
				Directory.CreateDirectory(AppConfig.OwnDir);
				string temporary = Shared.FileName + "." + Guid.NewGuid().ToString("N") + ".tmp";
				try
				{
					File.WriteAllText(temporary, JsonSerializer.Serialize(updated));
					File.Move(temporary, Shared.FileName, overwrite: true);
				}
				finally { File.Delete(temporary); }
				Volatile.Write(ref Shared.Value, updated);
				return updated;
			}
		}
		finally
		{
			mutex.ReleaseMutex();
		}
	}

	internal static RecordingStorage Merge(RecordingStorage before, RecordingStorage chosen, RecordingStorage current)
	{
		var merged = new RecordingStorage(
			SameFolder(before.VideoDirectory, chosen.VideoDirectory) ? current.VideoDirectory : chosen.VideoDirectory,
			SameFolder(before.ReplayDirectory, chosen.ReplayDirectory) ? current.ReplayDirectory : chosen.ReplayDirectory,
			before.VideoLimitGb == chosen.VideoLimitGb ? current.VideoLimitGb : chosen.VideoLimitGb).Checked();
		return merged with
		{
			PreviousVideoDirectory = SameFolder(current.VideoDirectory, merged.VideoDirectory) ? current.PreviousVideoDirectory : current.VideoDirectory,
			PreviousReplayDirectory = SameFolder(current.ReplayDirectory, merged.ReplayDirectory) ? current.PreviousReplayDirectory : current.ReplayDirectory
		};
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
}
