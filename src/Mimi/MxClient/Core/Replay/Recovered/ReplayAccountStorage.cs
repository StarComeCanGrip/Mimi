using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.Win32.SafeHandles;

namespace MxClient.Core.Replay.Recovered;

internal static class ReplayAccountStorage
{
	private static readonly EnumerationOptions _enumeration = new() { AttributesToSkip = FileAttributes.ReparsePoint };
	private static readonly ConcurrentDictionary<(uint Account, string Folder), DateTime> _migratedFolders = new();
	private static readonly ConcurrentDictionary<string, (DateTime ModifiedUtc, long Length, ReplayAccount Account)> _accountCache = new(StringComparer.OrdinalIgnoreCase);

	internal static string AccountFolder(string root, uint account)
	{
		if (account == 0)
			throw new ArgumentOutOfRangeException(nameof(account));
		return Path.Combine(root, "accounts", account.ToString(CultureInfo.InvariantCulture));
	}

	internal static string ImportDialogFolder(string root) => Directory.Exists(Path.Combine(root, "accounts")) ? Path.Combine(root, "accounts") : root;

	internal static bool IsExportOutsideRoot(string file, string extension, string root)
	{
		if (!string.Equals(Path.GetExtension(file), extension, StringComparison.OrdinalIgnoreCase))
			return false;
		string relative = Path.GetRelativePath(root, file);
		return Path.IsPathRooted(relative) || relative == ".." || relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal);
	}

	internal static IEnumerable<string> DateFolders(string root)
	{
		if (!Directory.Exists(root))
			return Array.Empty<string>();
		return Directory.EnumerateDirectories(root, "*", _enumeration)
			.Where(path => DateOnly.TryParseExact(Path.GetFileName(path), "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _));
	}

	internal static IEnumerable<string> FilesForDate(string root, DateTime date)
	{
		string day = date.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
		string accounts = Path.Combine(root, "accounts");
		var parents = Directory.Exists(accounts) ? Directory.EnumerateDirectories(accounts, "*", _enumeration) : Enumerable.Empty<string>();
		return parents.Prepend(root).Select(parent => Path.Combine(parent, day)).Where(Directory.Exists)
			.SelectMany(folder => Directory.EnumerateFiles(folder, "*.jsonl", _enumeration));
	}

	internal static IEnumerable<FileInfo> EnumerateAccountFiles(string root, uint account)
		=> AccountFilesForDay(root, account, DateTime.Today, includeImports: true);

	internal static IEnumerable<FileInfo> AccountFilesForDay(string root, uint account, DateTime day, bool includeImports)
	{
		if (account == 0)
			yield break;
		string folder = AccountFolder(root, account);
		if (!Directory.Exists(folder))
			yield break;
		foreach (string child in Directory.EnumerateDirectories(folder, "*", _enumeration)
			.Where(path => IsDayFolder(path, day) || (includeImports && Path.GetFileName(path).Equals("imported", StringComparison.OrdinalIgnoreCase))))
			foreach (FileInfo file in new DirectoryInfo(child).EnumerateFiles("*.jsonl", _enumeration))
				yield return file;
	}

	internal static bool IsDayFolder(string path, DateTime day) =>
		Path.GetFileName(path) == day.ToString("yyyyMMdd", CultureInfo.InvariantCulture);

	internal static bool DeleteExpiredRecordings(string root, DateTime today, string? activeFile)
	{
		bool complete = true;
		try
		{
			if (!Directory.Exists(root))
				return true;
			var parents = new List<string> { root };
			foreach (string accounts in Directory.EnumerateDirectories(root, "accounts", _enumeration))
			{
				foreach (string folder in Directory.EnumerateDirectories(accounts, "*", _enumeration))
				{
					string name = Path.GetFileName(folder);
					if (uint.TryParse(name, NumberStyles.None, CultureInfo.InvariantCulture, out uint id)
						&& id != 0 && name == id.ToString(CultureInfo.InvariantCulture))
						parents.Add(folder);
				}
			}
			string cutoff = today.ToString("yyyyMMdd", CultureInfo.InvariantCulture);
			foreach (string folder in parents.SelectMany(DateFolders))
			{
				if (string.CompareOrdinal(Path.GetFileName(folder), cutoff) >= 0)
					continue;
				foreach (string file in Directory.EnumerateFiles(folder, "*.jsonl", _enumeration))
				{
					if (!IsAutomaticRecordingName(Path.GetFileNameWithoutExtension(file)))
						continue;
					if (IsActiveFile(file, activeFile))
					{
						complete = false;
						continue;
					}
					try
					{
						using var handle = RecordingStorageMigrator.OpenForMigration(file);
						RecordingStorageMigrator.MarkForDeletion(handle);
						_accountCache.TryRemove(file, out _);
					}
					catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Win32Exception)
					{
						complete = false;
					}
				}
			}
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			complete = false;
		}
		return complete;
	}

	private static bool IsAutomaticRecordingName(string name)
	{
		// BattleRecorder.Start writes HHmmss-tag-xxxxxx. Migration may append a GUID on collision.
		int separator = name.LastIndexOf('-');
		if (separator > 0 && Guid.TryParseExact(name.AsSpan(separator + 1), "N", out _))
			name = name[..separator];
		return name.Length >= 14 && name[6] == '-' && name[^7] == '-'
			&& TimeOnly.TryParseExact(name[..6], "HHmmss", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)
			&& name.AsSpan(name.Length - 6).IndexOfAnyExcept("0123456789abcdefABCDEF") < 0;
	}

	internal static bool IsAccountFile(string root, uint account, string file) => account != 0
		&& string.Equals(Path.GetDirectoryName(Path.GetDirectoryName(Path.GetFullPath(file))), Path.GetFullPath(AccountFolder(root, account)), StringComparison.OrdinalIgnoreCase);

	internal static (ReplayAccount[], List<FileInfo>) ReadLibrary(string root, uint currentAccount, uint selectedAccount, string? activeFile, DateTime now)
	{
		if (currentAccount == 0 || selectedAccount == 0)
			return (Array.Empty<ReplayAccount>(), new List<FileInfo>());
		var filesByAccount = new Dictionary<uint, List<FileInfo>> { [currentAccount] = new() };
		string accounts = Path.Combine(root, "accounts");
		if (Directory.Exists(accounts))
		{
			foreach (string folder in Directory.EnumerateDirectories(accounts, "*", _enumeration))
			{
				string name = Path.GetFileName(folder);
				if (!uint.TryParse(name, NumberStyles.None, CultureInfo.InvariantCulture, out uint account)
					|| account == 0 || name != account.ToString(CultureInfo.InvariantCulture))
					continue;
				var files = AccountFilesForDay(root, account, now, includeImports: true).ToList();
				if (files.Count > 0)
					filesByAccount[account] = files;
			}
		}
		foreach (string folder in DateFolders(root).Where(path => IsDayFolder(path, now)))
		{
			foreach (FileInfo file in new DirectoryInfo(folder).EnumerateFiles("*.jsonl", _enumeration))
			{
				try
				{
					if (!IsInactiveLegacyFile(file, activeFile, now))
						continue;
					uint account = ReadAccount(file).Id;
					if (account == 0)
						continue;
					if (!filesByAccount.TryGetValue(account, out var files))
						filesByAccount[account] = files = new List<FileInfo>();
					files.Add(file);
				}
				catch (Exception error) when (error is IOException or UnauthorizedAccessException)
				{
				}
			}
		}
		return (filesByAccount.Keys.OrderBy(account => account != currentAccount).ThenBy(account => account)
			.Select(account => new ReplayAccount(account, FindNickname(account, filesByAccount[account]))).ToArray(),
			filesByAccount.GetValueOrDefault(selectedAccount) ?? new List<FileInfo>());
	}

	private static string? FindNickname(uint account, List<FileInfo> files)
	{
		foreach (FileInfo file in files.OrderBy(file => string.Equals(file.Directory?.Name, "imported", StringComparison.OrdinalIgnoreCase))
			.ThenByDescending(file => file.LastWriteTimeUtc).ThenByDescending(file => file.Name, StringComparer.Ordinal))
		{
			try
			{
				ReplayAccount recorded = ReadAccount(file);
				if (recorded.Id == account && recorded.Nickname != null)
					return recorded.Nickname;
			}
			catch (Exception error) when (error is IOException or UnauthorizedAccessException)
			{
			}
		}
		return null;
	}

	private static bool IsActiveFile(string file, string? activeFile) => !string.IsNullOrEmpty(activeFile)
		&& StringComparer.OrdinalIgnoreCase.Equals(Path.GetFullPath(file), Path.GetFullPath(activeFile));

	private static bool IsInactiveLegacyFile(FileInfo file, string? activeFile, DateTime now) => !IsActiveFile(file.FullName, activeFile)
		&& now - file.LastWriteTime >= TimeSpan.FromMinutes(3);

	internal static int DeleteMany(string root, uint account, IEnumerable<string> paths, Func<string?> activeFile)
	{
		int removed = 0;
		foreach (string path in paths)
		{
			try
			{
				if (TryDelete(root, account, path, activeFile(), DateTime.Now)) removed++;
			}
			catch (Exception error) when (error is IOException or UnauthorizedAccessException or Win32Exception)
			{
				continue;
			}
		}
		return removed;
	}

	internal static bool TryDelete(string root, uint account, string file, string? activeFile, DateTime now)
	{
		var info = new FileInfo(file);
		if (account == 0 || !info.Extension.Equals(".jsonl", StringComparison.OrdinalIgnoreCase) || IsActiveFile(info.FullName, activeFile))
			return false;
		bool owned = IsAccountFile(root, account, info.FullName);
		if (!owned)
		{
			DirectoryInfo parent = info.Directory?.Parent;
			if (parent == null || !RecordingStorage.SameFolder(parent.FullName, root)
				|| !DateOnly.TryParseExact(info.Directory.Name, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out _)
				|| !IsInactiveLegacyFile(info, activeFile, now))
				return false;
		}
		using SafeFileHandle handle = RecordingStorageMigrator.OpenForMigration(info.FullName);
		using FileStream stream = new(handle, FileAccess.Read);
		if (!owned)
		{
			using var reader = new StreamReader(stream, null, detectEncodingFromByteOrderMarks: true, -1, leaveOpen: true);
			if (BattleRecordingReader.ReadAccount(reader).Id != account)
				return false;
		}
		RecordingStorageMigrator.MarkForDeletion(handle);
		_accountCache.TryRemove(info.FullName, out _);
		return true;
	}

	private static ReplayAccount ReadAccount(FileInfo file)
	{
		DateTime modifiedUtc = file.LastWriteTimeUtc;
		long length = file.Length;
		if (_accountCache.TryGetValue(file.FullName, out var cached) && cached.ModifiedUtc == modifiedUtc && cached.Length == length)
			return cached.Account;
		ReplayAccount account = BattleRecordingReader.ReadAccountFile(file.FullName);
		_accountCache[file.FullName] = (modifiedUtc, length, account);
		return account;
	}

	internal static string Import(string root, uint account, string file)
	{
		string imported = Path.Combine(AccountFolder(root, account), "imported");
		if (IsAccountFile(root, account, file))
			return file;
		Directory.CreateDirectory(imported);
		string pending = Path.Combine(imported, Guid.NewGuid().ToString("N") + ".part");
		try
		{
			File.Copy(file, pending);
			if (ReplayPlan.Load(pending).FirstStart() < 0)
				throw new InvalidDataException("没有有效的开战帧");
			return MoveWithUniqueName(pending, imported, Path.GetFileName(file));
		}
		finally
		{
			File.Delete(pending);
		}
	}

	private static string MoveWithUniqueName(string file, string destination, string name)
	{
		string target = Path.Combine(destination, name);
		try
		{
			File.Move(file, target);
		}
		catch (IOException) when (File.Exists(target))
		{
			target = Path.Combine(destination, Path.GetFileNameWithoutExtension(name) + "-" + Guid.NewGuid().ToString("N") + ".jsonl");
			File.Move(file, target);
		}
		return target;
	}

	internal static void MigrateLegacyFiles(string root, uint account, string? activeFile, DateTime now) =>
		MigrateForQuery(root, account, activeFile, now, CancellationToken.None);

	internal static void MigrateForQuery(string root, uint account, string? activeFile, DateTime now, CancellationToken cancellation)
	{
		cancellation.ThrowIfCancellationRequested();
		if (account == 0)
			return;
		foreach (string folder in DateFolders(root).Where(path => IsDayFolder(path, now)))
		{
			cancellation.ThrowIfCancellationRequested();
			var key = (account, folder);
			DateTime modifiedUtc = Directory.GetLastWriteTimeUtc(folder);
			if (_migratedFolders.TryGetValue(key, out var lastScan) && lastScan == modifiedUtc)
				continue;
			bool complete = true;
			foreach (FileInfo file in new DirectoryInfo(folder).EnumerateFiles("*.jsonl", _enumeration))
			{
				cancellation.ThrowIfCancellationRequested();
				try
				{
					if (!IsInactiveLegacyFile(file, activeFile, now))
					{
						complete = false;
					}
					else if (ReadAccount(file).Id == account)
					{
						cancellation.ThrowIfCancellationRequested();
						string destination = Path.Combine(AccountFolder(root, account), Path.GetFileName(folder));
						Directory.CreateDirectory(destination);
						MoveWithUniqueName(file.FullName, destination, file.Name);
						_accountCache.TryRemove(file.FullName, out _);
					}
				}
				catch (Exception error) when (error is IOException or UnauthorizedAccessException)
				{
					complete = false;
				}
			}
			if (complete)
				_migratedFolders[key] = modifiedUtc;
		}
	}
}
