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
	public BattleRecordingPanel(bool recordingEnabled, bool recordLadder = true, bool recordElement = true, bool recordFree = true, bool recordVideo = false, bool recordWild = false, int displayMode = 1)
	{
		_scale = 1f;
		_accountList = new ComboBox();
		_replayList = new ComboBox();
		_toolTip = ThemedToolTips.pIXDsYlKFw(new ToolTip());
		_recordingCheck = new CheckBox();
		_mirrorCheck = new CheckBox();
		_playButton = new Button();
		_pauseButton = new Button();
		_stopButton = new Button();
		_importButton = new Button();
		_exportButton = new Button();
		_skipRoundButton = new Button();
		_deleteButton = new Button();
		_clearButton = new Button();
		_refreshButton = new Button();
		_statusLabel = new Label();
		_progressLabel = new Label();
		_targetRound = new NumericUpDown();
		_seekButton = new Button();
		_files = new List<string>();
		_screenRecordingMenu = new AnimatedContextMenu();
		_screenRecordingFps = 24;
		_screenRecordingCheck = new CheckBox();
		_screenRecordingOptionsButton = new Button();
		_recordLadderCheck = new CheckBox();
		_recordElementCheck = new CheckBox();
		_recordFreeCheck = new CheckBox();
		_recordWildCheck = new CheckBox();
		_keepOriginalCheck = new CheckBox();
		_standardPetsRadio = new RadioButton();
		_simplePetsRadio = new RadioButton();
		_standardEffectsRadio = new RadioButton();
		_simpleEffectsRadio = new RadioButton();
		_noEffectsRadio = new RadioButton();
		_displayMode = 1;
		base.AutoScaleMode = AutoScaleMode.None;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		base.Bounds = ClientControlLayoutDefaults.hCbyHesKAi1;
		GroupBox groupBox = Group("战斗数据", 4, 198);
		groupBox.Controls.Add(new Label
		{
			Text = "账号",
			Left = 8,
			Top = 19,
			Width = 32,
			Height = 19,
			Font = SmallFont
		});
		_accountList.SetBounds(42, 15, 148, 23);
		_accountList.AccessibleName = "查看本机录像的账号";
		_accountList.DropDownStyle = ComboBoxStyle.DropDownList;
		_accountList.Font = ListFont;
		_accountList.DropDown += delegate
		{
			int num = (from ReplayAccountOption option in _accountList.Items
				select DpiTextMetrics.Q4HyMEc4rjB(option.ToString(), _accountList.Font, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width).DefaultIfEmpty(0).Max();
			_accountList.DropDownWidth = Math.Clamp(num + SystemInformation.VerticalScrollBarWidth + 8, _accountList.Width, Math.Max(_accountList.Width, Screen.FromControl(_accountList).WorkingArea.Width));
		};
		_accountList.SelectedIndexChanged += delegate
		{
			_toolTip.SetToolTip(_accountList, _accountList.SelectedItem?.ToString());
		};
		_accountList.SelectionChangeCommitted += delegate
		{
			if (_accountList.SelectedItem is ReplayAccountOption replayAccountOption)
			{
				AccountSelected?.Invoke(replayAccountOption.Account.Id);
			}
		};
		groupBox.Controls.Add(_accountList);
		groupBox.Controls.Add(new Label { Text = "录像", Left = 8, Top = 45, Width = 32, Height = 19, Font = SmallFont });
		_replayList.SetBounds(42, 42, 148, 23);
		_replayList.AccessibleName = "选择要回放或导出的录像";
		_replayList.DropDownStyle = ComboBoxStyle.DropDownList;
		_replayList.Font = ListFont;
		_replayList.DropDown += delegate
		{
			int width = _replayList.Items.Cast<string>().Select(label =>
				DpiTextMetrics.Q4HyMEc4rjB(label, _replayList.Font, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine).Width)
				.DefaultIfEmpty(0).Max();
			_replayList.DropDownWidth = Math.Clamp(width + SystemInformation.VerticalScrollBarWidth + 8, _replayList.Width,
				Math.Max(_replayList.Width, Screen.FromControl(_replayList).WorkingArea.Width));
		};
		_replayList.SelectedIndexChanged += delegate
		{
			if (!_updatingFiles)
			{
				UpdateControls();
			}
		};
		groupBox.Controls.Add(_replayList);
		_recordingCheck.Text = "录制";
		_recordingCheck.Left = 8;
		_recordingCheck.Top = 68;
		_recordingCheck.Width = 56;
		_recordingCheck.Font = SmallFont;
		_recordingCheck.Checked = true;
		_recordingCheck.Enabled = false;
		_recordingCheck.AccessibleDescription = "录制已锁定，不能关闭；录屏仍可自行开关";
		_toolTip.SetToolTip(_recordingCheck, "录制已锁定，不能关闭（录屏可以自行开关）");
		_recordingCheck.CheckedChanged += delegate
		{
			if (_recordingCheck.Checked)
			{
				RecordingChanged?.Invoke(obj: true);
			}
		};
		groupBox.Controls.Add(_recordingCheck);
		_mirrorCheck.Text = "镜像";
		_mirrorCheck.SetBounds(64, 68, 52, 22);
		_mirrorCheck.Font = SmallFont;
		groupBox.Controls.Add(_mirrorCheck);
		_screenRecordingCheck.Text = "录屏";
		_screenRecordingCheck.Left = 8;
		_screenRecordingCheck.Top = 96;
		_screenRecordingCheck.Width = 52;
		_screenRecordingCheck.Font = SmallFont;
		_screenRecordingCheck.Checked = recordVideo;
		_screenRecordingCheck.CheckedChanged += delegate
		{
			if (!_updatingScreenRecording)
			{
				ScreenRecordingChanged?.Invoke(_screenRecordingCheck.Checked);
			}
		};
		groupBox.Controls.Add(_screenRecordingCheck);
		ConfigureButton(groupBox, _deleteButton, "删除录像", 120, 66, 70, delegate
		{
			string text = SelectedFile;
			if (text != null)
			{
				DeleteRequested?.Invoke(text);
			}
		});
		_toolTip.SetToolTip(_deleteButton, "删除选中的录像文件及其中的所有对局");
		ConfigureButton(groupBox, _refreshButton, "刷新", 64, 94, 50, delegate
		{
			RefreshRequested?.Invoke();
		});
		ConfigureButton(groupBox, _clearButton, "清空录制", 120, 94, 70, delegate
		{
			ClearRequested?.Invoke();
		});
		GroupBox recordingScope = Group("录制范围", 208, 90);
		ConfigureScopeCheckBox(_recordLadderCheck, "天梯对战", 20, recordLadder, recordingScope);
		ConfigureScopeCheckBox(_recordElementCheck, "系别对战", 44, recordElement, recordingScope);
		ConfigureScopeCheckBox(_recordFreeCheck, "自由对战", 68, recordFree, recordingScope);
		ConfigureScopeCheckBox(_recordWildCheck, "野怪/NPC", 92, recordWild, recordingScope);
		GroupBox p_ = Group("常用功能", 304, 170);
		ConfigureButton(p_, _playButton, "开始回放", 8, 18, 74, delegate
		{
			string text = SelectedFile;
			if (text != null)
			{
				PlayRequested?.Invoke(text, _mirrorCheck.Checked);
			}
		});
		ConfigureButton(p_, _importButton, "导入回放", 88, 18, 74, delegate
		{
			ImportRequested?.Invoke();
		});
		ConfigureButton(p_, _pauseButton, "暂停回放", 8, 44, 74, delegate
		{
			PauseRequested?.Invoke();
		});
		ConfigureButton(p_, _exportButton, "导出回放", 88, 44, 74, delegate
		{
			string text = SelectedFile;
			if (text != null)
			{
				ExportRequested?.Invoke(text);
			}
		});
		ConfigureButton(p_, _stopButton, "停止回放", 8, 70, 74, delegate
		{
			StopRequested?.Invoke();
		});
		ConfigureButton(p_, _skipRoundButton, "回合快进", 88, 70, 74, delegate
		{
			SkipRoundRequested?.Invoke();
		});
		ConfigureButton(p_, _exportVideoButton, "导出视频", 8, 96, 154, delegate
		{
			if (SelectedFile is string file)
				ExportVideoRequested?.Invoke(file, _mirrorCheck.Checked);
		});
		_toolTip.SetToolTip(_exportVideoButton, "导出所选对局的无声 MP4，支持镜像。多局录像会弹出对局列表");
		foreach (Button button in p_.Controls.OfType<Button>())
			button.Height = 24;
		_displayModeGroup = Group("回放模式", 480, 170);
		BufferedPanel bufferedPanel = new BufferedPanel
		{
			Bounds = new Rectangle(8, 18, 78, 96)
		};
		BufferedPanel bufferedPanel2 = new BufferedPanel
		{
			Bounds = new Rectangle(90, 18, 74, 96)
		};
		_displayModeGroup.Controls.AddRange(new Control[2] { bufferedPanel, bufferedPanel2 });
		_keepOriginalCheck.Text = "维持原样";
		_keepOriginalCheck.SetBounds(0, 0, 78, 22);
		_keepOriginalCheck.Font = SmallFont;
		bufferedPanel.Controls.Add(_keepOriginalCheck);
		ConfigureDisplayRadio(bufferedPanel, _standardPetsRadio, "标准宠物", 32);
		ConfigureDisplayRadio(bufferedPanel, _simplePetsRadio, "简洁宠物", 64);
		ConfigureDisplayRadio(bufferedPanel2, _standardEffectsRadio, "标准特效", 0);
		ConfigureDisplayRadio(bufferedPanel2, _simpleEffectsRadio, "简洁特效", 32);
		ConfigureDisplayRadio(bufferedPanel2, _noEffectsRadio, "屏蔽特效", 64);
		_keepOriginalCheck.CheckedChanged += delegate
		{
			OnDisplayModeChanged();
		};
		SetDisplayMode(displayMode);
		GroupBox groupBox2 = Group("回放状态", 656, 212);
		_statusLabel.Left = 8;
		_statusLabel.Top = 18;
		_statusLabel.Width = 196;
		_statusLabel.Height = 44;
		_statusLabel.Font = SmallFont;
		_statusLabel.AutoEllipsis = true;
		_statusLabel.ForeColor = Color.FromArgb(68, 68, 68);
		_statusLabel.Text = "选择录像后可回放或导出。多局录像会列出对局供选择。";
		groupBox2.Controls.Add(_statusLabel);
		_progressLabel.Left = 8;
		_progressLabel.Top = 64;
		_progressLabel.Width = 196;
		_progressLabel.Height = 24;
		_progressLabel.Font = SmallFont;
		_progressLabel.Paint += delegate(object? _, PaintEventArgs e)
		{
			DrawProgress(e.Graphics, _progressLabel.ClientRectangle);
		};
		_progressLabel.Cursor = Cursors.Hand;
		_progressLabel.MouseClick += delegate(object? _, MouseEventArgs e)
		{
			if (_playing && !_exportingVideo && _totalRounds > 0)
			{
				int num = (int)Math.Ceiling((double)e.X * (double)_totalRounds / (double)Math.Max(1, _progressLabel.Width));
				if (num > _currentRound)
				{
					SeekRoundRequested?.Invoke(Math.Min(num, _totalRounds));
				}
			}
		};
		groupBox2.Controls.Add(_progressLabel);
		Label value = new Label
		{
			Text = "快进到第",
			Left = 8,
			Top = 96,
			Width = 56,
			Height = 20,
			Font = SmallFont,
			ForeColor = Color.FromArgb(68, 68, 68)
		};
		groupBox2.Controls.Add(value);
		_targetRound.Left = 64;
		_targetRound.Top = 93;
		_targetRound.Width = 52;
		_targetRound.Font = SmallFont;
		_targetRound.Minimum = 1m;
		_targetRound.Maximum = 999m;
		groupBox2.Controls.Add(_targetRound);
		Label value2 = new Label
		{
			Text = "回合",
			Left = 120,
			Top = 96,
			Width = 32,
			Height = 20,
			Font = SmallFont,
			ForeColor = Color.FromArgb(68, 68, 68)
		};
		groupBox2.Controls.Add(value2);
		ConfigureButton(groupBox2, _seekButton, "快进", 154, 92, 50, delegate
		{
			SeekRoundRequested?.Invoke((int)_targetRound.Value);
		});
		GroupBox p_2 = Group("本机记录", 874, 76);
		ConfigureButton(p_2, new Button(), "本机战绩", 8, 16, 60, delegate
		{
			BattleHistoryRequested?.Invoke();
		});
		ConfigureButton(p_2, new Button(), "奶龙回影", 8, 42, 60, delegate
		{
			HuiyingRequested?.Invoke();
		});
		ConfigureButton(p_2, _screenRecordingOptionsButton, "录屏设置", 8, 68, 60, delegate
		{
			BuildScreenRecordingMenu();
			_screenRecordingMenu.Show(_screenRecordingOptionsButton, new Point(0, _screenRecordingOptionsButton.Height));
		});
		ConfigureButton(p_2, new Button(), "存储设置", 8, 94, 60, delegate
		{
			StorageSettingsRequested?.Invoke();
		});
		SetPlaybackState(false, false);
		ThemedControlPainter.Tmcy8QTP58K(this);
	}

	private GroupBox Group(string text, int left, int width)
	{
		GroupBox groupBox = new GroupBox
		{
			Text = text,
			Left = left,
			Top = 2,
			Width = width,
			Height = 126,
			Font = SmallFont,
			ForeColor = Color.FromArgb(68, 68, 68),
			BackColor = Color.Transparent
		};
		base.Controls.Add(groupBox);
		return groupBox;
	}

	private static void ConfigureButton(Control parent, Button button, string text, int left, int top, int width, Action action)
	{
		button.Text = text;
		button.Left = left;
		button.Top = top;
		button.Width = width;
		button.Height = 26;
		button.FlatStyle = FlatStyle.System;
		button.Font = ListFont;
		button.Click += delegate { action(); };
		parent.Controls.Add(button);
	}

	private void ConfigureScopeCheckBox(CheckBox check, string text, int top, bool enabled, GroupBox parent)
	{
		check.Text = text;
		check.Left = 8;
		check.Top = top;
		check.Width = 76;
		check.Height = 22;
		check.Font = SmallFont;
		check.Checked = enabled;
		check.CheckedChanged += delegate
		{
			RecordingScopeChanged?.Invoke(_recordLadderCheck.Checked, _recordElementCheck.Checked, _recordFreeCheck.Checked, _recordWildCheck.Checked);
		};
		parent.Controls.Add(check);
	}

	private void ConfigureDisplayRadio(Panel parent, RadioButton radio, string text, int top)
	{
		radio.Text = text;
		radio.SetBounds(0, top, parent.Width, 22);
		radio.Font = SmallFont;
		parent.Controls.Add(radio);
		radio.CheckedChanged += delegate
		{
			if (radio.Checked)
				OnDisplayModeChanged();
		};
	}
}
