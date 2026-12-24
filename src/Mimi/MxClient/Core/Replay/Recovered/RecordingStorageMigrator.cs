using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Microsoft.Win32.SafeHandles;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;

namespace MxClient.Core.Replay.Recovered;

internal static class RecordingStorageMigrator
{
	internal sealed class MigrationResult
	{
		internal int Moved;
		internal int Deduplicated;
		internal int Skipped;
		internal long BytesFreed;
		internal bool Canceled;
		private readonly List<string> _failures = new();

		internal void AddSkipped(string path, string reason)
		{
			Skipped++;
			if (_failures.Count < 5)
				_failures.Add(Path.GetFileName(path) + "：" + reason);
		}

		internal string Summary()
			=> $"{(Canceled ? "已停止迁移" : "迁移结束")}。搬好 {Moved} 份，核对并去重 {Deduplicated} 份，旧位置共腾出 {(double)BytesFreed / 1048576.0:0.##} MB。"
				+ (Skipped == 0 ? "" : $"\n有 {Skipped} 项留在原处，可再次迁移。\n" + string.Join("\n", _failures));

		static MigrationResult() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	private sealed record Entry
	{
		public FileInfo Source { get; init; }
		public string? Folder { get; init; }
		public bool LegacyDate { get; set; }

		public Entry(FileInfo source, string? folder, bool legacyDate = false)
			=> (Source, Folder, LegacyDate) = (source, folder, legacyDate);

		public void Deconstruct(out FileInfo source, out string? folder, out bool legacyDate)
			=> (source, folder, legacyDate) = (Source, Folder, LegacyDate);

		static Entry() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	private static readonly EnumerationOptions _enumeration;

	internal static (string Video, string Replay) GetSourceFolders(RecordingStorage current, RecordingStorage target)
		=> (RecordingStorage.SameFolder(current.VideoDirectory, target.VideoDirectory)
				? current.PreviousVideoDirectory ?? RecordingStorage.Default.VideoDirectory : current.VideoDirectory,
			RecordingStorage.SameFolder(current.ReplayDirectory, target.ReplayDirectory)
				? current.PreviousReplayDirectory ?? RecordingStorage.Default.ReplayDirectory : current.ReplayDirectory);

	internal static MigrationResult SaveAndMove(RecordingStorage current, RecordingStorage chosen, IProgress<string>? progress, CancellationToken token)
	{
		using Mutex mutex = AcquireMutex(RecordingStorage.SettingsMutex, "其他窗口正在更改设置或迁移文件。");
		try
		{
			var source = GetSourceFolders(current, chosen);
			ValidateFolders(source.Video, source.Replay, chosen);
			RecordingStorage target = RecordingStorage.Save(current, chosen, requireUnchanged: true);
			return Move(source.Video, source.Replay, target, progress, token);
		}
		finally
		{
			mutex.ReleaseMutex();
		}
	}

	private static Mutex AcquireMutex(string name, string message)
	{
		Mutex mutex = new(initiallyOwned: false, name);
		try
		{
			if (mutex.WaitOne(2000))
				return mutex;
		}
		catch (AbandonedMutexException)
		{
			return mutex;
		}
		mutex.Dispose();
		throw new IOException(message);
	}

	private static void ValidateFolders(string oldVideo, string oldReplay, RecordingStorage target)
	{
		target.Checked();
		string[] folders = { oldVideo, oldReplay, target.VideoDirectory, target.ReplayDirectory };
		for (int i = 0; i < folders.Length; i++)
		{
			string path = folders[i];
			string defaultPath = i % 2 == 0 ? RecordingStorage.Default.VideoDirectory : RecordingStorage.Default.ReplayDirectory;
			if (!Path.IsPathFullyQualified(path) || (!RecordingStorage.SameFolder(path, defaultPath) && !RecordingStorage.HasRecordingFolderName(path, video: i % 2 == 0)))
				throw new IOException("无法确认奶龙的存储目录：" + path);
			RejectReparsePoints(path);
			for (int j = 0; j < i; j++)
				if ((i != j + 2 || !RecordingStorage.SameFolder(path, folders[j])) &&
					(RecordingStorage.ContainsFolder(path, folders[j]) || RecordingStorage.ContainsFolder(folders[j], path)))
					throw new IOException("旧目录与新目录不能互相包含，请重新选择位置。");
		}
		if (RecordingStorage.SameFolder(oldVideo, target.VideoDirectory) && RecordingStorage.SameFolder(oldReplay, target.ReplayDirectory))
			throw new IOException("请先为录屏或游戏回放选择一个新位置。");
	}

	private static void RejectReparsePoints(string path)
	{
		for (string? current = Path.GetFullPath(path); current != null; current = Path.GetDirectoryName(current))
		{
			try
			{
				if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
					throw new IOException("目录或文件是链接，已跳过：" + current);
			}
			catch (FileNotFoundException) { }
			catch (DirectoryNotFoundException) { }
		}
	}

	private static IEnumerable<Entry> EnumerateReplays(string root, MigrationResult result)
	{
		foreach (DirectoryInfo folder in new DirectoryInfo(root).EnumerateDirectories("*", _enumeration))
		{
			if (IsDateFolder(folder.Name))
				foreach (FileInfo file in folder.EnumerateFiles("*.jsonl", _enumeration))
					yield return new Entry(file, folder.Name, true);

			if (folder.Name.Equals("imported", StringComparison.OrdinalIgnoreCase))
				foreach (FileInfo file in folder.EnumerateFiles("*.jsonl", _enumeration))
					result.AddSkipped(file.FullName, "旧公共导入缺少所属账号");

			if (!folder.Name.Equals("accounts", StringComparison.OrdinalIgnoreCase))
				continue;
			foreach (DirectoryInfo account in folder.EnumerateDirectories("*", _enumeration))
			{
				if (!uint.TryParse(account.Name, NumberStyles.None, CultureInfo.InvariantCulture, out uint id) || id == 0 || account.Name != id.ToString(CultureInfo.InvariantCulture))
					continue;
				foreach (DirectoryInfo day in account.EnumerateDirectories("*", _enumeration))
				{
					if (!IsDateFolder(day.Name) && !day.Name.Equals("imported", StringComparison.OrdinalIgnoreCase))
						continue;
					foreach (FileInfo file in day.EnumerateFiles("*.jsonl", _enumeration))
						yield return new Entry(file, Path.Combine("accounts", account.Name, day.Name));
				}
			}
		}
	}

	private static bool IsDateFolder(string name)
		=> DateOnly.TryParseExact(name, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _);

	internal static MigrationResult Move(string oldVideo, string oldReplay, RecordingStorage target, IProgress<string>? progress, CancellationToken token)
	{
		ValidateFolders(oldVideo, oldReplay, target);
		MigrationResult result = new();
		byte[] buffer = new byte[262144];
		try
		{
			MoveFolder(oldReplay, target.ReplayDirectory, false);
			MoveFolder(oldVideo, target.VideoDirectory, true);
		}
		catch (OperationCanceledException)
		{
			result.Canceled = true;
		}
		return result;

		void MoveFolder(string source, string destination, bool video)
		{
			token.ThrowIfCancellationRequested();
			if (RecordingStorage.SameFolder(source, destination))
				return;
			try
			{
				if (!Directory.Exists(source))
				{
					if (!Directory.Exists(Path.GetPathRoot(source)))
						result.AddSkipped(source, "旧盘暂不可用");
					return;
				}
				using Mutex? mutex = video ? AcquireMutex(RecordingStorage.TrimMutex, "录屏正在清理，请稍后再迁移。") : null;
				try
				{
					IEnumerable<Entry> entries = video
						? new DirectoryInfo(source).EnumerateFiles("*.mp4", _enumeration)
							.Where(file => RecordingStorage.IsAutomaticVideo(file, RecordingStorage.SameFolder(source, RecordingStorage.Default.VideoDirectory)))
							.Select(file => new Entry(file, null))
						: EnumerateReplays(source, result);
					long nextProgress = 0;
					foreach (Entry entry in entries)
					{
						token.ThrowIfCancellationRequested();
						if (Environment.TickCount64 >= nextProgress)
						{
							progress?.Report($"正在迁移 {entry.Source.Name}（已处理 {result.Moved + result.Deduplicated} 份）");
							nextProgress = Environment.TickCount64 + 150;
						}
						try
						{
							MoveFile(entry, destination, target.LimitBytes, result, buffer, token);
						}
						catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Win32Exception)
						{
							result.AddSkipped(entry.Source.FullName, ex.Message);
						}
					}
				}
				finally
				{
					mutex?.ReleaseMutex();
				}
			}
			catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
			{
				result.AddSkipped(source, ex.Message);
			}
		}
	}

	private static void MoveFile(Entry entry, string destination, long videoLimit, MigrationResult result, byte[] buffer, CancellationToken token)
	{
		FileInfo source = entry.Source;
		using SafeFileHandle handle = OpenForMigration(source.FullName);
		using FileStream input = new(handle, FileAccess.Read, 262144);
		bool video = entry.Folder == null;
		string folder = video ? destination : Path.Combine(destination, entry.Folder!);
		if (!video)
		{
			using StreamReader reader = new(input, Encoding.UTF8, detectEncodingFromByteOrderMarks: true, 4096, leaveOpen: true);
			if (!RecordPolicy.aJxHBq3A0QX(reader))
				throw new IOException("未找到回放库可保留的开战记录");
			if (entry.LegacyDate)
			{
				reader.DiscardBufferedData();
				input.Position = 0;
				uint account = BattleRecordingReader.ReadAccount(reader, token).Id;
				if (account == 0)
					throw new IOException("旧回放缺少唯一的本方账号");
				folder = Path.Combine(ReplayAccountStorage.AccountFolder(destination, account), entry.Folder!);
			}
			input.Position = 0;
		}
		RejectReparsePoints(folder);
		Directory.CreateDirectory(folder);
		byte[] hash = HashStream(input, buffer, token);
		string hashText = Convert.ToHexString(hash).ToLowerInvariant();
		string collisionName = video
			? string.Join("_", Path.GetFileNameWithoutExtension(source.Name).Split('_').Take(3)) + "_" + hashText.Substring(0, 32) + ".mp4"
			: Path.GetFileNameWithoutExtension(source.Name) + "-" + hashText + ".jsonl";
		string target = Path.Combine(folder, video && !RecordingStorage.IsAutomaticVideo(source, allowLegacy: false) ? collisionName : source.Name);
		RejectReparsePoints(target);
		if (File.Exists(target) && !MatchesFile(target, hash, input.Length, buffer, token))
			target = Path.Combine(folder, collisionName);
		RejectReparsePoints(target);
		bool existed = File.Exists(target);
		if (!existed)
		{
			if (video)
				CheckVideoCapacity(folder, videoLimit, input.Length);
			string part = Path.Combine(folder, ".tianji-migrate-" + hashText + ".part");
			RejectReparsePoints(part);
			File.Delete(part);
			try
			{
				using (FileStream output = new(part, FileMode.CreateNew, FileAccess.Write, FileShare.None))
				{
					input.Position = 0;
					int count;
					while ((count = input.Read(buffer)) > 0)
					{
						token.ThrowIfCancellationRequested();
						output.Write(buffer, 0, count);
					}
					output.Flush(flushToDisk: true);
				}
				if (!MatchesFile(part, hash, input.Length, buffer, token))
					throw new IOException("新盘副本校验失败，已保留原件");
				File.SetLastWriteTimeUtc(part, source.LastWriteTimeUtc);
				File.Move(part, target, overwrite: false);
			}
			finally
			{
				File.Delete(part);
			}
		}
		using FileStream verified = new(target, FileMode.Open, FileAccess.Read, FileShare.Read);
		if (verified.Length != input.Length || !hash.AsSpan().SequenceEqual(HashStream(verified, buffer, token)))
			throw new IOException("目标文件内容不同，已保留原件");
		if (video)
			CheckVideoCapacity(folder, videoLimit, 0);
		token.ThrowIfCancellationRequested();
		long length = input.Length;
		MarkForDeletion(handle);
		input.Dispose();
		handle.Dispose();
		result.BytesFreed += length;
		if (existed)
			result.Deduplicated++;
		else
			result.Moved++;
	}

	private static void CheckVideoCapacity(string folder, long limit, long additional)
	{
		bool allowLegacy = RecordingStorage.SameFolder(folder, RecordingStorage.Default.VideoDirectory);
		long used = new DirectoryInfo(folder).EnumerateFiles("*.mp4", _enumeration)
			.Where(file => RecordingStorage.IsAutomaticVideo(file, allowLegacy)).Sum(file => file.Length);
		if (additional > limit - used)
			throw new IOException("目标录屏会超过容量上限，可调高上限再迁移");
	}

	private static bool MatchesFile(string path, byte[] hash, long length, byte[] buffer, CancellationToken token)
	{
		using FileStream file = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		return file.Length == length && hash.AsSpan().SequenceEqual(HashStream(file, buffer, token));
	}

	private static byte[] HashStream(Stream stream, byte[] buffer, CancellationToken token)
	{
		using IncrementalHash hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
		int count;
		while ((count = stream.Read(buffer)) > 0)
		{
			token.ThrowIfCancellationRequested();
			hash.AppendData(buffer, 0, count);
		}
		return hash.GetHashAndReset();
	}

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, EntryPoint = "CreateFileW", ExactSpelling = true, SetLastError = true)]
	private static extern SafeFileHandle CreateFile(string path, uint access, uint share, nint security, uint creation, uint flags, nint template);

	internal static SafeFileHandle OpenForMigration(string path)
	{
		RejectReparsePoints(path);
		const uint readAndDelete = 0x80010000;
		const uint openExisting = 3;
		const uint sequentialScanAndOpenReparsePoint = 0x08200000;
		SafeFileHandle handle = CreateFile(path, readAndDelete, 0, IntPtr.Zero, openExisting, sequentialScanAndOpenReparsePoint, IntPtr.Zero);
		if (!handle.IsInvalid)
			return handle;
		Win32Exception error = new(Marshal.GetLastWin32Error());
		handle.Dispose();
		throw error;
	}

	internal static void MarkForDeletion(SafeFileHandle handle)
	{
		byte delete = 1;
		if (!SetFileInformationByHandle(handle, 4, ref delete, 1))
			throw new Win32Exception(Marshal.GetLastWin32Error());
	}

	[DllImport("kernel32.dll", EntryPoint = "SetFileInformationByHandle", SetLastError = true)]
	private static extern bool SetFileInformationByHandle(SafeFileHandle handle, int informationClass, ref byte information, uint size);

	static RecordingStorageMigrator()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		_enumeration = new EnumerationOptions { AttributesToSkip = FileAttributes.ReparsePoint, IgnoreInaccessible = false };
	}
}
