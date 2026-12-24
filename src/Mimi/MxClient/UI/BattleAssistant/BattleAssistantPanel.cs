using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Pet.Recovered;
using MxClient.Startup;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed partial class BattleAssistantPanel : UserControl
{
	private sealed class FavoriteNavigationButton : Control
	{
		public bool Selected { get; set; }

		public FavoriteNavigationButton()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
			BackColor = Color.White;
			Cursor = Cursors.Hand;
			base.Height = 30;
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			graphics.Clear(ClientThemeManager.HW2yH1waNlv(Color.White));
			if (ClientSkinPalette.HasSkin)
			{
				ClientSkinPalette.DrawSurface(graphics, base.ClientRectangle, Selected ? ClientSkinPalette.Selected : ClientSkinPalette.Panel, ClientThemeManager.BXGy0nmx8wB());
			}
			graphics.SmoothingMode = SmoothingMode.None;
			ClientThemeManager.oyPy0LG1BpL(graphics, Selected ? Color.FromArgb(10, 132, 255) : Color.FromArgb(200, 200, 200), new Rectangle(0, 0, base.Width, base.Height), ClientThemeManager.BXGy0nmx8wB());
			object obj = (Selected ? "★ " : "☆ ");
			string p_ = (string)obj + Text;
			DpiTextMetrics.erUyMgry6Mk(graphics, p_, Font, new Rectangle(0, 0, base.Width, base.Height), ClientThemeManager.vE9yHfQ4kRh(Selected ? Color.FromArgb(10, 96, 192) : Color.FromArgb(51, 51, 51)), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
		}

	}

	private sealed class NavigationItemControl : Control
	{
		private bool _hovered;

		public NavigationItemControl()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
			Cursor = Cursors.Hand;
			BackColor = Color.White;
		}

		protected override void OnMouseEnter(EventArgs e)
		{
			_hovered = true;
			Invalidate();
			base.OnMouseEnter(e);
		}

		protected override void OnMouseLeave(EventArgs e)
		{
			_hovered = false;
			Invalidate();
			base.OnMouseLeave(e);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			Graphics graphics = e.Graphics;
			Color p_ = (_hovered ? Color.FromArgb(228, 228, 228) : Color.White);
			graphics.Clear(ClientThemeManager.HW2yH1waNlv(p_));
			if (ClientSkinPalette.HasSkin)
			{
				ClientSkinPalette.DrawSurface(graphics, base.ClientRectangle, _hovered ? ClientSkinPalette.Selected : ClientSkinPalette.Card, 5);
			}
			using Pen pen = new Pen(ClientThemeManager.NOMy0bfvH6q(Color.FromArgb(85, 85, 85)), 1f);
			graphics.DrawRectangle(pen, 8, 2, 9, 7);
			graphics.DrawLine(pen, 8, 4, 16, 4);
			using (SolidBrush brush = new SolidBrush(ClientThemeManager.HW2yH1waNlv(p_)))
			{
				graphics.FillRectangle(brush, 3, 6, 11, 10);
			}
			graphics.DrawRectangle(pen, 3, 6, 10, 9);
			graphics.DrawLine(pen, 3, 8, 12, 8);
		}

	}

	private float _uiScale;

	private bool _reportVisible;

	private Control? _reportShortcut;

	private BloodlineDisplaySettingsPanel? _bloodlineSettings;

	private readonly Font _bodyFont;

	private readonly Font _headingFont;

	private readonly Font _smallFont;

	private readonly Action<string>? _setStatus;

	private readonly ToolTip _toolTip;

	private readonly Action? _healTeam;

	private readonly Action<bool?>? _toggleReport;

	private readonly Action? _refreshDisplay;

	public Action? MarkBarHeightChanged;

	private readonly Action? _toggleOverview;

	private readonly Func<string?>? _getMatchEvidence;

	private readonly Action? _enterBattle;

	private readonly Func<IReadOnlyList<EmergencyPetOption>>? _getEmergencyPets;

	private readonly Action<int, ushort>? _useEmergencySkill;

	private readonly Action? _showSkillStatistics;

	private OutlinedActionButton? _manualOnlyButton;

	private readonly Action<string>? _onCommand;

	private ComboBox? _emergencyPets;

	private ComboBox? _emergencySkills;

	private ThemedCheckBox? _overviewToggle;

	private ThemedCheckBox? _stuckMonitor;

	private ThemedCheckBox? _matchGuard;

	private ThemedCheckBox? _cardProbe;

	public Action<bool>? ResistSwapRefreshChanged;

	public Action<bool>? StuckMonitorChanged;

	public Action<bool>? CardProbeChanged;

	public Action<bool>? SwapFixChanged;

	public Action<bool>? AntiBanChanged;

	public Action<bool, bool, bool>? ElementManagementChanged;

	private ThemedCheckBox? _ladderLockToggle;

	private bool _syncingLadderLock;

	public Action? OpenAntiBan;

	public Action<bool>? DeathDedupChanged;

	public Action<bool>? BlockListAvoidanceChanged;

	public Action? OpenFeedback;

	public Action? OpenBlockList;

	internal Func<(string, string)>? GetPreparationStatus { get; set; }

	internal Func<TeamPet[]?>? GetCurrentTeam { get; set; }

	private Label? _preparationResult;

	private readonly List<Control> _advancedControls;

	private readonly List<Control> _basicControls;

	private readonly List<FavoriteNavigationButton> _tabButtons;

	private int _selectedTab;

	private BattleInsight _insight;

	private ThemedCheckBox? _reportToggle;

	private bool _usingWindowSelection;

	private bool _syncingWindowToggles;

	internal event Action<bool, bool>? WindowSelectionChanged;

	private readonly UiTransitionAnimator _transition;

	public BattleInsight CurrentInsight => _insight;

	private Rectangle[] GetSectionBounds()
	{
		if (_selectedTab == 0)
		{
			if (!_reportVisible)
			{
				return new Rectangle[3]
				{
					new Rectangle(86, 0, 190, 132),
					new Rectangle(282, 0, 466, 132),
					new Rectangle(754, 0, 199, 132)
				};
			}
			return new Rectangle[2]
			{
				new Rectangle(86, 0, 662, 132),
				new Rectangle(754, 0, 199, 132)
			};
		}
		return new Rectangle[1]
		{
			new Rectangle(86, 0, 867, 132)
		};
	}

	private string[] GetSectionTitles()
	{
		return _selectedTab switch
		{
			1 => new string[1] { "智能保护" }, 
			2 => new string[1] { "高级拓展" }, 
			_ => _reportVisible ? new string[2] { "战斗显示", "快捷" } : new string[3] { "战况", "战斗显示", "快捷" }, 
		};
	}

	public BattleAssistantPanel(Action<string>? status = null, Action? healTeam = null, Action<bool?>? toggleReport = null, Action? refreshDisplay = null, Action? toggleOverview = null, Func<string?>? getMatchEvidence = null, Action? enterBattle = null, Func<IReadOnlyList<EmergencyPetOption>>? onEmergencyPets = null, Action<int, ushort>? useEmergencySkill = null, Action? showSkillStatistics = null, Action<string>? onCommand = null)
	{
		_uiScale = 1f;
		_bodyFont = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		_headingFont = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f, FontStyle.Bold);
		_smallFont = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f);
		_toolTip = ThemedToolTips.pIXDsYlKFw(new ToolTip());
		_advancedControls = new List<Control>();
		_basicControls = new List<Control>();
		_tabButtons = new List<FavoriteNavigationButton>();
		_insight = BattleInsight.Empty;
		_transition = new UiTransitionAnimator();
		base.AutoScaleMode = AutoScaleMode.None;
		_setStatus = status;

		_healTeam = healTeam;
		_toggleReport = toggleReport;
		_refreshDisplay = refreshDisplay;
		_toggleOverview = toggleOverview;
		_getMatchEvidence = getMatchEvidence;

		_enterBattle = enterBattle;
		_getEmergencyPets = onEmergencyPets;
		_useEmergencySkill = useEmergencySkill;
		_showSkillStatistics = showSkillStatistics;
		_onCommand = onCommand;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		ForeColor = Color.FromArgb(51, 51, 51);
		Font = _bodyFont;
		CreateBasicControls();
		CreateBloodlineSettings();
		CreateWindowToggles();
		CreateAdvancedControls();
		ShowAdvancedControls(visible: false);
		CreateTabButtons();
	}

	public void SetOverviewChecked(bool isChecked)
	{
		if (_overviewToggle != null && _overviewToggle.Checked != isChecked)
		{
			_overviewToggle.Checked = isChecked;
		}
	}

	private void CreateTabButtons()
	{
		string[] array = new string[2] { "基础功能", "进阶设置" };
		for (int i = 0; i < array.Length; i++)
		{
			FavoriteNavigationButton favoriteNavigationButton = new FavoriteNavigationButton();
			favoriteNavigationButton.Text = array[i];
			favoriteNavigationButton.Left = 10;
			favoriteNavigationButton.Top = 8 + i * 36;
			favoriteNavigationButton.Width = 66;
			favoriteNavigationButton.Height = 30;
			favoriteNavigationButton.Font = _smallFont;
			favoriteNavigationButton.Selected = i == 0;
			favoriteNavigationButton.Tag = i;
			FavoriteNavigationButton tabButton = favoriteNavigationButton;
			tabButton.Click += delegate
			{
				SelectTab((int)tabButton.Tag);
			};
			_tabButtons.Add(tabButton);
			base.Controls.Add(tabButton);
		}
	}

	public void OpenAdvancedSettings()
	{
		SelectTab(1);
		RefreshEmergencyPets();
	}

	public void ShowEmergencySample()
	{
		SelectTab(1);
		_emergencyPets.Items.Clear();
		_emergencyPets.Items.Add(new EmergencyPetOption(1, "美狄亚", new EmergencySkillOption[4]
		{
			new EmergencySkillOption(2646, "黯月凝风"),
			new EmergencySkillOption(2647, "怅语别吟"),
			new EmergencySkillOption(2648, "远信遗音"),
			new EmergencySkillOption(2649, "鸩羽长锋")
		}));
		_emergencyPets.SelectedIndex = 0;
		RefreshEmergencySkills();
	}

	private void SelectTab(int tabIndex)
	{
		bool flag = _selectedTab != tabIndex;
		_transition.La0JE8eue3(P_0: true);
		_selectedTab = tabIndex;
		for (int i = 0; i < _tabButtons.Count; i++)
		{
			_tabButtons[i].Selected = i == tabIndex;
			_tabButtons[i].Invalidate();
		}
		ShowBasicControls(tabIndex == 0);
		ShowAdvancedControls(tabIndex == 1);
		if (tabIndex == 1)
		{
			RefreshEmergencyPets();
		}
		bool flag2 = flag;
		if (flag2)
		{
			flag2 = (uint)tabIndex <= 1u;
		}
		if (flag2)
		{
			_transition.MrLJyrfN6L(this, (tabIndex == 0) ? _basicControls : _advancedControls);
		}
		Invalidate();
	}

	private void ShowBasicControls(bool visible)
	{
		ShowBloodlineSettings(visible);
		if (_overviewToggle != null)
		{
			_overviewToggle.Visible = visible;
		}
		if (_reportToggle != null)
		{
			_reportToggle.Visible = visible;
		}
		foreach (Control item in _basicControls)
		{
			item.Visible = visible;
		}
		if (_reportShortcut != null)
		{
			_reportShortcut.Visible = visible && !_reportVisible;
		}
	}

	private void ShowAdvancedControls(bool visible)
	{
		foreach (Control item in _advancedControls)
		{
			item.Visible = visible;
		}
		if (_preparationResult != null)
		{
			_preparationResult.Visible = visible && ApplicationStartup.GetConfig().MicroPreparationCheck;
		}
	}

	public void SetReportVisible(bool visible)
	{
		if (_reportVisible != visible)
		{
			_reportVisible = visible;
			if (visible)
			{
				SelectTab(0);
			}
			ShowBasicControls(_selectedTab == 0);
			ShowAdvancedControls(_selectedTab == 1);
			LayoutBloodlineSettings();
			Invalidate();
		}
	}

	public void SetBattleInsight(BattleInsight? insight)
	{
		_insight = insight ?? BattleInsight.Empty;
		if (base.Visible)
		{
			Invalidate();
		}
	}

	public string FormatBattleInsight()
	{
		BattleInsight insight = _insight;
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("奶龙对战助手 · ").Append(insight.RoundText).Append(' ')
			.Append(insight.Verdict)
			.AppendLine();
		stringBuilder.Append("我方 ").Append(insight.Mine.AliveText).Append("  精力 ")
			.Append(insight.Mine.HpPercent)
			.Append("%  PP ")
			.Append(insight.Mine.PpLeft)
			.Append("（空槽 ")
			.Append(insight.Mine.PpEmpty)
			.Append("）")
			.AppendLine();
		stringBuilder.Append("对方 ").Append(insight.Rival.AliveText).Append("  精力 ")
			.Append(insight.Rival.HpPercent)
			.Append("%  PP ")
			.Append(insight.Rival.PpLeft)
			.Append("（空槽 ")
			.Append(insight.Rival.PpEmpty)
			.Append("）")
			.AppendLine();
		stringBuilder.Append("暴击 ").Append(insight.MyCrits).Append(':')
			.Append(insight.RivalCrits)
			.Append("  指令条 ")
			.Append(insight.Bar.ToString())
			.Append(" canCombat=0x")
			.Append(insight.CanCombat.ToString("X2"));
		return stringBuilder.ToString();
	}

	public void ApplyScale(float scale)
	{
		_uiScale = UiScaleManager.UMdyFOqwu84(scale);
		UiScaleManager.mX9yFJiLYjF(this, _uiScale);
		LayoutBloodlineSettings();
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		GraphicsState gstate = e.Graphics.Save();
		if (Math.Abs(_uiScale - 1f) >= 0.001f)
		{
			e.Graphics.ScaleTransform(_uiScale, _uiScale);
		}
		try
		{
			Graphics graphics = e.Graphics;
			graphics.Clear(ClientThemeManager.HW2yH1waNlv(BackColor));
			if (ClientSkinPalette.HasSkin)
			{
				ClientSkinPalette.DrawBackground(graphics, new Rectangle(0, 0, (int)Math.Ceiling((float)base.ClientSize.Width / _uiScale), (int)Math.Ceiling((float)base.ClientSize.Height / _uiScale)));
			}
			graphics.SmoothingMode = SmoothingMode.None;
			Rectangle[] array = GetSectionBounds();
			string[] array2 = GetSectionTitles();
			using Pen pen = new Pen(ClientThemeManager.NOMy0bfvH6q(GeneralSettingsPanel.d2lMtNa4FV), 1f);
			for (int i = 0; i < array.Length; i++)
			{
				Rectangle rectangle = array[i];
				if (ClientSkinPalette.HasSkin)
				{
					ClientSkinPalette.DrawSurface(graphics, rectangle, ClientSkinPalette.Panel, ClientThemeManager.jxQy0F2LrfL());
				}
				ClientThemeManager.oyPy0LG1BpL(graphics, pen.Color, rectangle, ClientThemeManager.jxQy0F2LrfL());
				DrawScaledText(graphics, array2[i], _headingFont, new Rectangle(rectangle.X + 4, rectangle.Y + 2, rectangle.Width - 8, 18), Color.FromArgb(51, 51, 51));
			}
			if (_selectedTab == 0)
			{
				ClientThemeManager.oyPy0LG1BpL(graphics, pen.Color, new Rectangle(6, 0, 74, 132), ClientThemeManager.jxQy0F2LrfL());
				if (!_reportVisible)
				{
					DrawBattleInsight(graphics);
				}
				Rectangle rectangle2 = array[^2];
				graphics.DrawLine(pen, rectangle2.X + 9, 44, rectangle2.Right - 9, 44);
			}
			else if (_selectedTab == 1)
			{
				graphics.DrawLine(pen, 408, 4, 408, 128);
			}
		}
		finally
		{
			e.Graphics.Restore(gstate);
		}
	}

	private void DrawBattleInsight(Graphics graphics)
	{
		BattleInsight insight = _insight;
		if (insight.InBattle)
		{
			DrawInsightLine(graphics, insight.RoundText, 92, 24, Color.FromArgb(51, 51, 51));
			string verdict = insight.Verdict;
			Color p_ = ((verdict == "优势") ? Color.FromArgb(46, 125, 50) : ((!(verdict == "劣势")) ? Color.FromArgb(107, 107, 107) : Color.FromArgb(198, 40, 40)));
			DrawInsightLine(graphics, "局面 " + verdict, 190, 24, p_);
			DrawInsightLine(graphics, "我方 " + insight.Mine.AliveText + "   对方 " + insight.Rival.AliveText, 92, 47, Color.FromArgb(51, 51, 51));
			DrawInsightLine(graphics, "强化 " + insight.Mine.Up + " 弱化 " + insight.Mine.Down + " 异常 " + insight.Mine.Buffs, 92, 70, Color.FromArgb(85, 85, 85), _smallFont);
			string text = ((insight.Finished != 0) ? "已结算" : "进行中");
			DrawInsightLine(graphics, text + " · 上场 #" + insight.MyActiveIndex + " / #" + insight.RivalActiveIndex, 92, 92, Color.FromArgb(85, 85, 85), _smallFont);
			if (ApplicationStartup.GetConfig().MarkGuardReadouts ?? ApplicationStartup.GetConfig().MarkGuard)
			{
				string p_2 = "防控 对方" + insight.RivalControlLabel + " · 我方" + insight.MyControlLabel;
				DrawInsightLine(graphics, p_2, 92, 112, (insight.RivalControlLabel != "无") ? Color.FromArgb(198, 40, 40) : Color.FromArgb(46, 125, 50), _smallFont);
			}
		}
		else
		{
			DrawInsightLine(graphics, "等待战斗…", 92, 36, Color.FromArgb(136, 136, 136));
			DrawInsightLine(graphics, "进战斗后自动读取", 92, 58, Color.FromArgb(160, 160, 160), _smallFont);
			DrawInsightLine(graphics, "0x0B0001 / 0x0B0004", 92, 78, Color.FromArgb(160, 160, 160), _smallFont);
		}
	}

	private void DrawScaledText(Graphics graphics, string text, Font font, Rectangle bounds, Color color)
	{
		if (Math.Abs(_uiScale - 1f) < 0.001f)
		{
			DpiTextMetrics.erUyMgry6Mk(graphics, text, font, bounds, ClientThemeManager.vE9yHfQ4kRh(color), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
			return;
		}
		using Font p_ = new Font(font.FontFamily, font.Size * _uiScale, font.Style, font.Unit);
		Rectangle p_2 = new Rectangle((int)Math.Round((float)bounds.X * _uiScale), (int)Math.Round((float)bounds.Y * _uiScale), (int)Math.Round((float)bounds.Width * _uiScale), (int)Math.Round((float)bounds.Height * _uiScale));
		DpiTextMetrics.erUyMgry6Mk(graphics, text, p_, p_2, ClientThemeManager.vE9yHfQ4kRh(color), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
	}

	private void DrawInsightLine(Graphics graphics, string text, int x, int y, Color color, Font? font = null)
	{
		DrawScaledText(graphics, text, font ?? _bodyFont, new Rectangle(x, y, 400, 18), color);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_transition.Dispose();
		}
		base.Dispose(disposing);
		if (disposing)
		{
			_bodyFont.Dispose();
			_headingFont.Dispose();
			_smallFont.Dispose();
			_toolTip.Dispose();
		}
	}

	private int ScalePixels(int pixels)
	{
		return (int)Math.Round((float)pixels * _uiScale);
	}

}
