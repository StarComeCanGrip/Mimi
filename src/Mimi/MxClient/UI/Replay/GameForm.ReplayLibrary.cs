using MxClient.UI.Theming;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core.Replay;
using MxClient.Core.Diag;
using MxClient.Core.Replay.Recovered;
using MxClient.UI.Recovered;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private bool _choosingReplayBattle;

	private async Task<ReplayRecording.Battle?> ChooseReplayBattleAsync(string file)
	{
		if (_choosingReplayBattle || !IsSelectedReplayCurrent(file))
			return null;

		_choosingReplayBattle = true;
		try
		{
			var battles = await Task.Run(() => ReplayRecording.ReadBattles(file));
			if (IsDisposed || Disposing || !IsSelectedReplayCurrent(file))
				return null;
			if (battles.Count == 0)
			{
				_recordingPanel?.SetStatus("这份录像没有可选的对局。");
				return null;
			}
			if (battles.Count == 1)
				return battles[0];

			using var picker = new ReplayBattleSelectionForm(battles);
			return picker.ShowDialog(this) == DialogResult.OK && !IsDisposed && !Disposing && IsSelectedReplayCurrent(file)
				? picker.SelectedBattle : null;
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			if (!IsDisposed && !Disposing && IsSelectedReplayCurrent(file))
				_recordingPanel?.SetStatus("读取录像失败：" + ex.Message);
			return null;
		}
		finally
		{
			_choosingReplayBattle = false;
		}
	}

	private async Task ExportReplayDataAsync(string file)
	{
		var battle = await ChooseReplayBattleAsync(file);
		if (battle == null)
			return;
		using var dialog = new SaveFileDialog
		{
			Title = "导出对局回放",
			Filter = "奶龙对局录制 (*.jsonl)|*.jsonl",
			FileName = ReplayExportName(battle) + ".jsonl",
			DefaultExt = "jsonl",
			RestoreDirectory = true,
			ClientGuid = new Guid("ce5e4004-f13d-4c44-a264-42fc39ee975e")
		};
		if (dialog.ShowDialog(this) != DialogResult.OK || !IsSelectedReplayCurrent(file))
			return;
		if (!ReplayAccountStorage.IsExportOutsideRoot(dialog.FileName, ".jsonl", z61Ur9m9Gh()))
		{
			SetStatus("回放助手：请在录屏文件夹以外的位置保存 JSONL 回放。");
			return;
		}
		try
		{
			ReplayRecording.ExportBattle(battle, dialog.FileName);
			SetStatus("回放助手：已导出到 " + dialog.FileName);
		}
		catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
		{
			SetStatus("回放助手：导出失败（" + ex.Message + "）");
		}
	}

	private static string ReplayExportName(ReplayRecording.Battle battle) =>
		Path.GetFileNameWithoutExtension(battle.Path) + (battle.Number > 1 ? $"-第{battle.Number}场" : "");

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
		string selection = selectedFile == null ? $"全部 {removal.Paths.Length} 份录像文件" : "选中的录像文件（含文件内所有对局）";
		if (ChoiceDialogForm.aPBFsgHXZV(this, rN8ZeMInl1(),
			$"确定删除「{accountLabel}」的{selection}？删除后无法恢复。",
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

		internal int DeleteFiles() =>
			ReplayAccountStorage.DeleteMany(Root, SelectedAccount, Paths, static () => BattleRecorder.CurrentPath);
	}
}
