using MxClient.UI.Theming;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Replay;
using MxClient.Core.Diag;
using MxClient.Core.Replay.Recovered;
using MxClient.UI.Recovered;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private string? _retentionRoot;
	private DateTime _retentionDay;
	private DateTime _retryRetentionAfterUtc;
	private bool _checkingRetention;

	private void CheckReplayRetention()
	{
		string root = _replayRoot;
		DateTime today = DateTime.Today;
		bool changed = _retentionDay != today || !StringComparer.OrdinalIgnoreCase.Equals(root, _retentionRoot);
		if (_checkingRetention || string.IsNullOrEmpty(root) || (!changed && DateTime.UtcNow < _retryRetentionAfterUtc))
			return;

		_checkingRetention = true;
		_retentionRoot = root;
		_retentionDay = today;
		ObserveUiTask(CleanExpiredReplaysAsync(root, today, changed));
	}

	private async Task CleanExpiredReplaysAsync(string root, DateTime today, bool refreshList)
	{
		try
		{
			bool complete = await Task.Run(() => ReplayAccountStorage.DeleteExpiredRecordings(root, today, BattleRecorder.CurrentPath));
			_retryRetentionAfterUtc = complete ? DateTime.MaxValue : DateTime.UtcNow.AddMinutes(1);
			if (refreshList && !IsDisposed && !Disposing && _recordingPanel is { IsDisposed: false, Visible: true })
				RequestReplayListRefresh();
		}
		finally
		{
			_checkingRetention = false;
		}
	}

	private async Task RefreshReplayListAsync(BattleRecordingPanel panel)
	{
		_replayListRefreshing = true;
		try
		{
			do
			{
				uint currentAccount = GetCurrentReplayAccount();
				SynchronizeReplayAccount(currentAccount);
				_replayListRefreshPending = false;
				uint selectedAccount = _selectedReplayAccount;
				string? selectedFile = _preferredReplayFile ?? panel.SelectedFile;
				string root = _replayRoot;
				(ReplayAccount[] Accounts, List<(string Label, string Path)> Files, string[] AllPaths) result;
				try
				{
					result = await Task.Run(() => ReadReplayLibrary(root, currentAccount, selectedAccount, selectedFile));
				}
				catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
				{
					if (!panel.IsDisposed && currentAccount == GetCurrentReplayAccount() && selectedAccount == _selectedReplayAccount)
						panel.SetStatus("暂时读不到本机录像，请点刷新重试。");
					continue;
				}

				if (IsDisposed || Disposing || panel.IsDisposed || _recordingPanel != panel)
					break;
				SynchronizeReplayFolder();
				// The account or folder can change while the disk scan is running.
				if (!RecordingStorage.SameFolder(root, _replayRoot)
					|| currentAccount != GetCurrentReplayAccount() || selectedAccount != _selectedReplayAccount)
				{
					_replayListRefreshPending = true;
					continue;
				}
				if (_replayListRefreshPending)
					continue;
				if (selectedAccount != currentAccount && !result.Accounts.Any(account => account.Id == selectedAccount))
				{
					SelectReplayAccount(currentAccount);
					continue;
				}

				string? preferredFile = _preferredReplayFile;
				_preferredReplayFile = null;
				_replayFilePaths = result.AllPaths;
				UpdateReplayAccountOptions(panel, result.Accounts, currentAccount, selectedAccount);
				panel.SetFiles(result.Files, preferredFile);
				if (!MwcUZEOeLN && !SnapshotMode && selectedAccount == currentAccount)
					jWcWWYZS8Q(currentAccount);
			}
			while (_replayListRefreshPending);
		}
		finally
		{
			_replayListRefreshing = false;
		}
	}

	private async Task RemoveReplaysAsync(string? selectedFile)
	{
		var panel = _recordingPanel;
		if (panel == null)
			return;
		string? accountLabel = panel.SelectedAccountText;
		if (accountLabel == null)
			return;
		var removal = new ReplayRemovalSession
		{
			Owner = this,
			Panel = panel,
			CurrentAccount = _replayLibraryAccount,
			SelectedAccount = _selectedReplayAccount,
			Root = _replayRoot
		};
		if (!removal.IsCurrent() || (selectedFile != null && !IsSelectedReplayCurrent(selectedFile)))
			return;
		removal.Paths = selectedFile == null ? _replayFilePaths : new[] { selectedFile };
		if (removal.Paths.Length == 0)
			return;
		string selection = selectedFile == null ? $"全部 {removal.Paths.Length} 份" : "选中的 1 份";
		if (ChoiceDialogForm.aPBFsgHXZV(this, rN8ZeMInl1(),
			$"确定删除「{accountLabel}」的{selection}本机游戏回放？删除后无法恢复。",
			ClientBrand.Name + " · 回放助手", MessageBoxButtons.YesNo) != DialogResult.Yes)
			return;
		if (!removal.IsCurrent() || (selectedFile != null && !IsSelectedReplayCurrent(selectedFile)))
			return;

		panel.SetDeleting(true);
		try
		{
			int removed = await Task.Run(removal.DeleteFiles);
			if (removal.IsCurrent())
			{
				RequestReplayListRefresh();
				string skipped = removed == removal.Paths.Length ? "" : $"，跳过 {removal.Paths.Length - removed} 份";
				SetStatus($"回放助手：已删除「{accountLabel}」的 {removed} 份游戏回放{skipped}");
			}
		}
		finally
		{
			if (!panel.IsDisposed)
				panel.SetDeleting(false);
		}
	}

	private sealed class ReplayRemovalSession
	{
		public GameForm Owner = null!;
		public BattleRecordingPanel Panel = null!;
		public uint CurrentAccount;
		public uint SelectedAccount;
		public string Root = null!;
		public string[] Paths = null!;

		internal bool IsCurrent() => !Owner.IsDisposed && !Panel.IsDisposed && !Owner.C6SUb93R86()
			&& CurrentAccount != 0 && SelectedAccount != 0
			&& Owner._replayLibraryAccount == CurrentAccount && Owner.GetCurrentReplayAccount() == CurrentAccount
			&& Owner._selectedReplayAccount == SelectedAccount
			&& RecordingStorage.SameFolder(Root, BattleRecorder.RootDir)
			&& RecordingStorage.SameFolder(Root, Owner._replayRoot);

		internal int DeleteFiles()
		{
			int removed = 0;
			foreach (string path in Paths)
			{
				try
				{
					if (ReplayAccountStorage.TryDelete(Root, SelectedAccount, path, BattleRecorder.CurrentPath, DateTime.Now))
						removed++;
				}
				catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or Win32Exception)
				{
					// A locked or inaccessible file does not prevent deleting the remaining selection.
				}
			}
			return removed;
		}

		static ReplayRemovalSession() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
