using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Media;
using MxClient.Core.Replay.Recovered;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed partial class BattleRecordingPanel : UserControl
{
	private sealed record ReplayAccountOption
	{
		public ReplayAccount Account { get; set; }
		public bool IsCurrent { get; set; }

		public ReplayAccountOption(ReplayAccount account, bool isCurrent)
		{
			Account = account;
			IsCurrent = isCurrent;
		}

		public override string ToString()
		{
			string label = string.IsNullOrEmpty(Account.Nickname) ? $"QQ {Account.Id}" : $"{Account.Nickname}（QQ {Account.Id}）";
			return IsCurrent ? label + " · 当前登录" : label;
		}

		public void Deconstruct(out ReplayAccount account, out bool isCurrent)
		{
			account = Account;
			isCurrent = IsCurrent;
		}

		static ReplayAccountOption() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}


	private float _scale;

	private readonly ComboBox _accountList;

	private readonly ComboBox _replayList;

	private readonly ToolTip _toolTip;

	private readonly CheckBox _recordingCheck;

	private readonly CheckBox _mirrorCheck;

	private readonly Button _playButton;

	private readonly Button _pauseButton;

	private readonly Button _stopButton;

	private readonly Button _importButton;

	private readonly Button _exportButton;
	private readonly Button _exportVideoButton = new();
	private bool _exportingVideo;

	private readonly Button _skipRoundButton;

	private readonly Button _deleteButton;

	private readonly Button _clearButton;

	private readonly Button _refreshButton;

	private readonly Label _statusLabel;

	private readonly Label _progressLabel;

	private readonly NumericUpDown _targetRound;

	private readonly Button _seekButton;

	private int _currentRound;

	private int _totalRounds;

	private readonly List<string> _files;

	private bool _updatingFiles;

	private readonly ContextMenuStrip _screenRecordingMenu;

	private int _screenRecordingFps;

	private int _screenRecordingQuality;

	private readonly CheckBox _screenRecordingCheck;

	private readonly Button _screenRecordingOptionsButton;

	private bool _updatingScreenRecording;

	private readonly CheckBox _recordLadderCheck;

	private readonly CheckBox _recordElementCheck;

	private readonly CheckBox _recordFreeCheck;

	private readonly CheckBox _recordWildCheck;

	private readonly CheckBox _keepOriginalCheck;

	private readonly RadioButton _standardPetsRadio;

	private readonly RadioButton _simplePetsRadio;

	private readonly RadioButton _standardEffectsRadio;

	private readonly RadioButton _simpleEffectsRadio;

	private readonly RadioButton _noEffectsRadio;

	private readonly GroupBox _displayModeGroup;

	private byte _displayMode;

	private bool _updatingDisplayMode;

	private bool _playing;

	private bool _paused;

	private bool _deleting;

	private static Font ListFont => ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f);

	private static Font SmallFont => ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8f);


	public event Action? RefreshRequested;
	public event Action<uint>? AccountSelected;
	public event Action<string, bool>? PlayRequested;
	public event Action? PauseRequested;
	public event Action? StopRequested;
	public event Action? SkipRoundRequested;
	public event Action<int>? SeekRoundRequested;
	public event Action? ImportRequested;
	public event Action<string>? ExportRequested;
	public event Action<string, bool>? ExportVideoRequested;
	public event Action<string>? DeleteRequested;
	public event Action? ClearRequested;
	public event Action<bool>? RecordingChanged;
	public event Action<bool>? ScreenRecordingChanged;
	public event Action? OpenScreenRecordingFolderRequested;
	public event Action? StorageSettingsRequested;
	public event Action? BattleHistoryRequested;
	public event Action? HuiyingRequested;
	public event Action<int, int>? ScreenRecordingOptionsChanged;
	public event Action<bool, bool, bool, bool>? RecordingScopeChanged;
	public event Action<int>? DisplayModeChanged;


	public string? SelectedFile => _replayList.SelectedIndex < 0 || _replayList.SelectedIndex >= _files.Count ? null : _files[_replayList.SelectedIndex];

	internal string? SelectedAccountText => _accountList.SelectedItem?.ToString();


	internal void SetDeleting(bool deleting)
	{
		_deleting = deleting;
		UpdateControls();
	}


	public void SetPlaybackState(bool playing, bool paused)
	{
		_playing = playing;
		_paused = paused;
		_pauseButton.Text = (paused ? "继续回放" : "暂停回放");
		UpdateControls();
	}

	public void SetVideoExporting(bool exporting)
	{
		_exportingVideo = exporting;
		UpdateControls();
	}


	private void UpdateControls()
	{
		bool busy = _playing || _exportingVideo;
		bool hasSelection = SelectedFile != null;
		bool currentAccount = _accountList.SelectedItem is ReplayAccountOption replayAccountOption && replayAccountOption.IsCurrent;
		_accountList.Enabled = !busy && _accountList.Items.Count > 0;
		_playButton.Enabled = hasSelection && !busy && !_deleting;
		_exportVideoButton.Enabled = hasSelection && !busy && !_deleting;
		_exportButton.Enabled = hasSelection;
		_deleteButton.Enabled = hasSelection && !busy && !_deleting;
		_clearButton.Enabled = _files.Count > 0 && !busy && !_deleting;
		_pauseButton.Enabled = _playing && !_exportingVideo;
		_stopButton.Enabled = busy;
		_stopButton.Text = _exportingVideo ? "取消导出" : "停止回放";
		_skipRoundButton.Enabled = _playing && !_exportingVideo;
		_seekButton.Enabled = _playing && !_exportingVideo;
		_targetRound.Enabled = _playing && !_exportingVideo;
		_replayList.Enabled = !busy;
		_mirrorCheck.Enabled = !busy;
		_importButton.Enabled = currentAccount && !busy;
		_displayModeGroup.Enabled = !busy;
	}


	public void SetDisplayMode(int mode)
	{
		_updatingDisplayMode = true;
		try
		{
			_displayMode = ReplayDisplayModeTransformer.NormalizeMode(mode);
			_keepOriginalCheck.Checked = (_displayMode & 1) != 0;
			_simplePetsRadio.Checked = (_displayMode & 0x18) == 8;
			_standardPetsRadio.Checked = !_simplePetsRadio.Checked;
			_simpleEffectsRadio.Checked = (_displayMode & 0x60) == 32;
			_noEffectsRadio.Checked = (_displayMode & 0x60) == 64;
			_standardEffectsRadio.Checked = !_simpleEffectsRadio.Checked && !_noEffectsRadio.Checked;
		}
		finally
		{
			_updatingDisplayMode = false;
			UpdateDisplayModeControls();
		}
	}


	private void OnDisplayModeChanged()
	{
		UpdateDisplayModeControls();
		if (!_updatingDisplayMode)
		{
			_displayMode = (byte)((uint)(_displayMode & 0x80) | (_keepOriginalCheck.Checked ? 1u : 0u) | (uint)(_simplePetsRadio.Checked ? 8 : 0) | (uint)(_noEffectsRadio.Checked ? 64 : (_simpleEffectsRadio.Checked ? 32 : 0)));
			DisplayModeChanged?.Invoke(_displayMode);
		}
	}


	private void UpdateDisplayModeControls()
	{
		bool enabled = !_keepOriginalCheck.Checked;
		RadioButton[] array = new RadioButton[5] { _standardPetsRadio, _simplePetsRadio, _standardEffectsRadio, _simpleEffectsRadio, _noEffectsRadio };
		for (int i = 0; i < array.Length; i++)
		{
			array[i].Enabled = enabled;
		}
	}


	public void SetFiles(IReadOnlyList<(string, string)> files, string? preferredFile = null)
	{
		string selectedFile = preferredFile ?? SelectedFile;
		bool unchanged = files.Count == _files.Count;
		int index = 0;
		while (unchanged && index < files.Count)
		{
			unchanged = _files[index] == files[index].Item2 && object.Equals(_replayList.Items[index], files[index].Item1);
			index++;
		}
		if (!unchanged)
		{
			_updatingFiles = true;
			_replayList.BeginUpdate();
			try
			{
				_replayList.Items.Clear();
				_files.Clear();
				object[] labels = new object[files.Count];
				for (int i = 0; i < files.Count; i++)
				{
					labels[i] = files[i].Item1;
					_files.Add(files[i].Item2);
				}
				_replayList.Items.AddRange(labels);
				_replayList.SelectedIndex = ((selectedFile == null) ? (-1) : _files.IndexOf(selectedFile));
			}
			finally
			{
				_replayList.EndUpdate();
				_updatingFiles = false;
			}
			UpdateControls();
		}
		else if (preferredFile != null)
		{
			_replayList.SelectedIndex = _files.IndexOf(preferredFile);
		}
	}


	public void SetStatus(string text)
	{
		_statusLabel.Text = text;
	}


	public void SetScreenRecordingOptions(int fps, int quality)
	{
		_screenRecordingFps = fps;
		_screenRecordingQuality = quality;
	}


	public void SetScreenRecording(bool enabled)
	{
		_updatingScreenRecording = true;
		try
		{
			_screenRecordingCheck.Checked = enabled;
		}
		finally
		{
			_updatingScreenRecording = false;
		}
	}


	public void SetProgress(int currentRound, int totalRounds)
	{
		_currentRound = Math.Max(0, currentRound);
		_totalRounds = Math.Max(0, totalRounds);
		if (_totalRounds > 0)
		{
			_targetRound.Maximum = _totalRounds;
			if (_targetRound.Value <= (decimal)_currentRound && _currentRound < _totalRounds)
			{
				_targetRound.Value = Math.Min(_totalRounds, _currentRound + 1);
			}
		}
		_progressLabel.Invalidate();
	}


	private void DrawProgress(Graphics graphics, Rectangle bounds)
	{
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		Rectangle track = new Rectangle(bounds.X, bounds.Y + 8, bounds.Width - 64, 8);
		ClientThemeManager.QaAy05P3mxZ(graphics, Color.FromArgb(227, 227, 227), track, 4);
		if (_totalRounds > 0 && _currentRound > 0)
		{
			Rectangle rectangle = new Rectangle(track.X, track.Y, Math.Max(8, (int)((double)track.Width * Math.Min(1.0, (double)_currentRound / (double)_totalRounds))), track.Height);
			if (!ClientSkinPalette.HasSkin)
			{
				ClientThemeManager.QaAy05P3mxZ(graphics, Color.FromArgb(46, 125, 210), rectangle, 4);
			}
			else
			{
				ClientSkinPalette.DrawAccent(graphics, rectangle, ClientSkinPalette.Accent, 4);
			}
		}
		DpiTextMetrics.erUyMgry6Mk(graphics, (_totalRounds > 0) ? $"{_currentRound} / {_totalRounds} 回合" : "— / —", SmallFont, new Rectangle(track.Right + 4, bounds.Y, 60, bounds.Height), ClientThemeManager.vE9yHfQ4kRh(Color.FromArgb(68, 68, 68)), TextFormatFlags.VerticalCenter);
	}


	public void ApplyScale(float scale)
	{
		_scale = UiScaleManager.UMdyFOqwu84(scale);
		UiScaleManager.mX9yFJiLYjF(this, _scale);
		Invalidate();
	}


	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_toolTip.Dispose();
		}
		base.Dispose(disposing);
	}


	public void SetAccounts(IReadOnlyList<ReplayAccount> accounts, uint currentAccount, uint selectedAccount)
	{
		var options = accounts.Select(account => new ReplayAccountOption(account, account.Id == currentAccount)).ToArray();
		if (!options.SequenceEqual(_accountList.Items.Cast<ReplayAccountOption>()))
		{
			_accountList.BeginUpdate();
			try
			{
				_accountList.Items.Clear();
				_accountList.Items.AddRange(options);
			}
			finally { _accountList.EndUpdate(); }
		}
		_accountList.SelectedIndex = Array.FindIndex(options, option => option.Account.Id == selectedAccount);
		UpdateControls();
	}

	private void BuildScreenRecordingMenu()
	{
		_screenRecordingMenu.Items.Clear();
		var fpsMenu = new ToolStripMenuItem("帧率");
		foreach (int fps in GameRecorder.FpsChoices)
		{
			fpsMenu.DropDownItems.Add(new ToolStripMenuItem($"{fps} 帧" + (fps == 24 ? "（推荐，和游戏一致）" : fps == 60 ? "（更占显卡和硬盘）" : ""), null, delegate
			{
				_screenRecordingFps = fps;
				ScreenRecordingOptionsChanged?.Invoke(_screenRecordingFps, _screenRecordingQuality);
			}) { Checked = fps == _screenRecordingFps });
		}
		var qualityMenu = new ToolStripMenuItem("画质");
		string[] descriptions = { "720p，最省空间", "1080p", "不缩放，最大 1440p，最占空间" };
		for (int index = 0; index < GameRecorder.QualityNames.Length; index++)
		{
			int quality = index;
			qualityMenu.DropDownItems.Add(new ToolStripMenuItem(GameRecorder.QualityNames[quality] + "（" + descriptions[quality] + "）", null, delegate
			{
				_screenRecordingQuality = quality;
				ScreenRecordingOptionsChanged?.Invoke(_screenRecordingFps, _screenRecordingQuality);
			}) { Checked = quality == _screenRecordingQuality });
		}
		_screenRecordingMenu.Items.Add(fpsMenu);
		_screenRecordingMenu.Items.Add(qualityMenu);
		_screenRecordingMenu.Items.Add(new ToolStripSeparator());
		_screenRecordingMenu.Items.Add(new ToolStripMenuItem("打开录屏文件夹", null, delegate { OpenScreenRecordingFolderRequested?.Invoke(); }));
	}

	static BattleRecordingPanel() => MainObfuscationRuntime.y9vKDXS2hFZ();
}
