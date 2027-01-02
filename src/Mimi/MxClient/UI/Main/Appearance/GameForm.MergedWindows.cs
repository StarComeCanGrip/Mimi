using System;
using System.Drawing;
using System.Windows.Forms;
using MxClient.Startup;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Recovered;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private OutlinedActionButton? _mergeWindowButton;

	private Panel? _mergedSidebar;

	private Panel? _overviewScrollHost;

	private Control? _sidebarWidthGrip;

	private Control? _reportHeightGrip;

	private BattleReportForm? _embeddedReport;

	private TeamBattleOverviewForm? _embeddedOverview;

	private bool _restoreFloatingReport;

	private float _preferredSidebarWidth;

	private float _preferredReportHeight;

	private int _activeSplitter;

	private long _lastSplitterLayoutMs;

	private Point WorkspaceDragOrigin { get; set; }

	private Size WorkspaceDragSize { get; set; }

	private Rectangle _sidebarWorkingArea;

	private bool _handlingMonitorChange;

	private bool AreWindowsMerged()
	{
		return _mergedSidebar != null;
	}

	private float GetSidebarScale()
	{
		return UiScaleManager.UMdyFOqwu84(n8MUvkLxHJ);
	}

	private int GetSidebarGap()
	{
		return Math.Max(1, (int)Math.Round(2f * n8MUvkLxHJ));
	}

	private int GetSplitterThickness()
	{
		return Math.Max(4, (int)Math.Round(6f * GetSidebarScale()));
	}

	private Rectangle GetMergeButtonBounds()
	{
		return new Rectangle(GetMinimizeButtonBounds().Left - 2 * (84 + 6), 4, 84, 22);
	}

	private void CreateMergeWindowButton()
	{
		_mergeWindowButton = new OutlinedActionButton
		{
			Text = "合并窗体",
			Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f * n8MUvkLxHJ)
		};
		_mergeWindowButton.Click += delegate
		{
			SetWindowsMerged(!AreWindowsMerged());
		};
		base.Controls.Add(_mergeWindowButton);
		CreateQuickPrintButton();
		CreateTitleMusicControls();
		CreateThemeSelector();
		LayoutTitleBarActions();
		base.Move += delegate
		{
			if (AreWindowsMerged() && !_handlingMonitorChange)
			{
				Rectangle workingArea = Screen.FromControl(this).WorkingArea;
				if (!(workingArea == _sidebarWorkingArea))
				{
					_sidebarWorkingArea = workingArea;
					_handlingMonitorChange = true;
					try
					{
						LayoutGameWindow();
					}
					finally
					{
						_handlingMonitorChange = false;
					}
				}
			}
		};
	}

	private void LayoutTitleBarActions()
	{
		if (_mergeWindowButton != null)
		{
			_mergeWindowButton.Bounds = fwi77cqedO(GetMergeButtonBounds());
			LayoutQuickPrintButton();
			LayoutTitleMusicControls();
			if (_themeButton != null) _themeButton.Bounds = fwi77cqedO(GetThemeButtonBounds());
			if (_aodenuoButton != null) _aodenuoButton.Bounds = fwi77cqedO(GetAodenuoButtonBounds());
		}
	}

	private void SetWindowsMerged(bool merged)
	{
		if (merged == AreWindowsMerged())
		{
			return;
		}
		if (!merged)
		{
			_activeSplitter = 0;
			_mergedSidebar?.Dispose();
			_mergedSidebar = null;
			_overviewScrollHost = null;
			_sidebarWidthGrip = (_reportHeightGrip = null);
			_embeddedReport = null;
			_embeddedOverview = null;
			_battleAssistantPanel.SetWindowsMerged(false);
			Text = ClientBrand.Name;
		}
		else
		{
			if (Screen.FromControl(this).WorkingArea.Width - fwi77cqedO(new Rectangle(0, 0, 959, 0)).Width - GetSidebarGap() < (int)Math.Round(220f * GetSidebarScale()) + GetSplitterThickness())
			{
				SetStatus("当前屏幕宽度不足，无法合并窗体。");
				return;
			}
			_restoreFloatingReport = _battleReportWindow?.Visible ?? ApplicationStartup.GetConfig().IsBroadcastExpanded;
			_mergedSidebar = new BufferedPanel
			{
				BackColor = ClientThemeManager.XH1y0BxwOkV
			};
			_overviewScrollHost = new BufferedPanel
			{
				AutoScroll = true,
				BackColor = ClientThemeManager.XH1y0BxwOkV
			};
			_embeddedReport = HYY3V6hPqf(true);
			_embeddedOverview = new TeamBattleOverviewForm(true)
			{
				Margin = Padding.Empty
			};
			_sidebarWidthGrip = CreateMergedSplitter(true);
			_reportHeightGrip = CreateMergedSplitter(false);
			_mergedSidebar.Controls.Add(_embeddedReport);
			_mergedSidebar.Controls.Add(_overviewScrollHost);
			_overviewScrollHost.Controls.Add(_embeddedOverview);
			_mergedSidebar.Controls.Add(_sidebarWidthGrip);
			_mergedSidebar.Controls.Add(_reportHeightGrip);
			base.Controls.Add(_mergedSidebar);
			_battleReportWindow?.Hide();
			_teamOverviewWindow?.Hide();
			_embeddedReport.Show();
			_embeddedOverview.Show();
			QMTninYGuN(_embeddedOverview);
			_battleAssistantPanel.SetWindowsMerged(true);
			Text = ClientBrand.Name + " · 合并窗体";
			ClientThemeManager.RmGy0ym2V0k(_mergedSidebar);
			_embeddedReport.UA0LUSE4Ae();
			MnZ3L5qfx8();
		}
		if (_mergeWindowButton != null)
		{
			_mergeWindowButton.Text = merged ? "分离窗体" : "合并窗体";
		}
		LayoutGameWindow();
		if (merged)
		{
			Rectangle workingArea = Screen.FromControl(this).WorkingArea;
			base.Location = new Point(Math.Clamp(base.Left, workingArea.Left, Math.Max(workingArea.Left, workingArea.Right - base.Width)), Math.Clamp(base.Top, workingArea.Top, Math.Max(workingArea.Top, workingArea.Bottom - base.Height)));
			SetStatus("窗体已合并。");
		}
		else
		{
			uMvneftCi7();
			if (_restoreFloatingReport)
			{
				i8h33gAvWI();
			}
			SetStatus("窗体已分离。");
		}
		if (!MwcUZEOeLN && !SnapshotMode)
		{
			if (ApplicationStartup.GetConfig().LiveModeEnabled != merged)
			{
				ApplicationStartup.GetConfig().LiveModeEnabled = merged;
				ApplicationStartup.GetConfig().Save();
			}
		}
	}

	private Control CreateMergedSplitter(bool vertical)
	{
		var splitter = new BufferedPanel
		{
			BackColor = ClientThemeManager.XH1y0BxwOkV,
			Cursor = (vertical ? Cursors.SizeWE : Cursors.SizeNS)
		};
		int splitterId = (vertical ? 1 : 2);
		splitter.Paint += delegate(object? _, PaintEventArgs e)
		{
			using Pen pen = new Pen(ClientThemeManager.NOMy0bfvH6q(ClientThemeManager.pRNy0lcxtcS));
			if (vertical)
			{
				e.Graphics.DrawLine(pen, splitter.Width / 2, 0, splitter.Width / 2, splitter.Height);
			}
			else
			{
				e.Graphics.DrawLine(pen, 0, splitter.Height / 2, splitter.Width, splitter.Height / 2);
			}
		};
		splitter.MouseDown += delegate(object? _, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left && _embeddedReport != null)
			{
				_activeSplitter = splitterId;
				WorkspaceDragOrigin = System.Windows.Forms.Cursor.Position;
				WorkspaceDragSize = _embeddedReport.Size;
				splitter.Capture = true;
			}
		};
		splitter.MouseMove += delegate
		{
			if (splitter.Capture && _activeSplitter == splitterId && _embeddedReport != null)
			{
				Point position = System.Windows.Forms.Cursor.Position;
				float scale = GetSidebarScale();
				if (vertical)
				{
					int gameWidth = (int)Math.Round(959f * n8MUvkLxHJ);
					int max = Math.Max(_embeddedReport.MinimumSize.Width, Screen.FromControl(this).WorkingArea.Width - gameWidth - GetSidebarGap() - GetSplitterThickness());
					int sidebarWidth = Math.Clamp(WorkspaceDragSize.Width + position.X - WorkspaceDragOrigin.X, _embeddedReport.MinimumSize.Width, max);
					if (sidebarWidth == _embeddedReport.Width)
					{
						return;
					}
					_preferredSidebarWidth = (float)sidebarWidth / scale;
				}
				else
				{
					int reportHeight = BattleReportLineMetrics.ClampReportHeight(WorkspaceDragSize.Height + position.Y - WorkspaceDragOrigin.Y, _mergedSidebar?.Height ?? 0, _embeddedReport.MinimumSize.Height, (int)Math.Round(96f * scale), GetSplitterThickness());
					if (reportHeight == _embeddedReport.Height)
					{
						return;
					}
					_preferredReportHeight = (float)reportHeight / scale;
				}
				long tickCount = Environment.TickCount64;
				if (tickCount - _lastSplitterLayoutMs >= 30)
				{
					_lastSplitterLayoutMs = tickCount;
					LayoutGameWindow();
					if (vertical)
					{
						Rectangle workingArea = Screen.FromControl(this).WorkingArea;
						Left = Math.Clamp(Left, workingArea.Left, Math.Max(workingArea.Left, workingArea.Right - Width));
					}
				}
			}
		};
		splitter.MouseUp += delegate(object? _, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				splitter.Capture = false;
			}
		};
		splitter.MouseCaptureChanged += delegate
		{
			if (!splitter.Capture && _activeSplitter == splitterId)
			{
				_activeSplitter = 0;
			}
		};
		return splitter;
	}


	private int LayoutMergedSidebar(int gameWidth, int windowHeight, int titleHeight)
	{
		if (_mergedSidebar == null || _embeddedReport == null || _embeddedOverview == null ||
			_overviewScrollHost == null || _sidebarWidthGrip == null || _reportHeightGrip == null)
			return 0;

		Point scroll = _overviewScrollHost.AutoScrollPosition;
		int gap = GetSidebarGap();
		_sidebarWorkingArea = Screen.FromControl(this).WorkingArea;
		int availableWidth = _sidebarWorkingArea.Width - gameWidth - gap;
		int contentHeight = windowHeight - titleHeight;
		float scale = GetSidebarScale();
		_embeddedReport.MIHLWpJ5Ij(scale);
		_embeddedOverview.tVv4sRsndE(scale);
		int grip = GetSplitterThickness();
		int minWidth = _embeddedReport.MinimumSize.Width;
		if (availableWidth < minWidth + grip)
		{
			if (_mergedSidebar.Visible)
				SetStatus("当前屏幕宽度不足，请将窗口移到更宽的屏幕或点击「分离窗体」。");
			_mergedSidebar.Hide();
			return 0;
		}

		_mergedSidebar.Show();
		int width = Math.Clamp((int)Math.Round(_preferredSidebarWidth * scale), minWidth, availableWidth - grip);
		int naturalHeight = _embeddedOverview.MAV4Ae0uDx(width).Height;
		int autoReportHeight = contentHeight - naturalHeight - grip;
		int desiredHeight = _preferredReportHeight < 0 ? autoReportHeight : (int)Math.Round(_preferredReportHeight * scale);
		int minReportHeight = (int)Math.Round(160 * scale);
		int reportHeight = BattleReportLineMetrics.ClampReportHeight(desiredHeight, contentHeight, minReportHeight, (int)Math.Round(96 * scale), grip);
		if (contentHeight - reportHeight - grip < naturalHeight)
			reportHeight = Math.Max(minReportHeight, autoReportHeight);

		_mergedSidebar.SetBounds(gameWidth + gap, titleHeight, width + grip, contentHeight);
		_embeddedReport.SetBounds(0, 0, width, reportHeight);
		_reportHeightGrip.SetBounds(0, reportHeight, width, grip);
		_sidebarWidthGrip.SetBounds(width, 0, grip, contentHeight);
		int overviewHeight = Math.Max(0, contentHeight - reportHeight - grip);
		int overviewWidth = overviewHeight < naturalHeight ? Math.Max(1, width - SystemInformation.VerticalScrollBarWidth) : width;
		_embeddedOverview.af14TSMxV2(overviewWidth);
		Size size = _embeddedOverview.gNpeIQTkE8();
		_overviewScrollHost.SetBounds(0, reportHeight + grip, width, overviewHeight);
		_overviewScrollHost.AutoScrollMinSize = size;
		if (_embeddedOverview.ClientSize != size) _embeddedOverview.ClientSize = size;
		_overviewScrollHost.AutoScrollPosition = new Point(-scroll.X, -scroll.Y);
		return gap + width + grip;
	}
}
