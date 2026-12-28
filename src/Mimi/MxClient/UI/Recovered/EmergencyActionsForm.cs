using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MxClient.Core.Pet.Recovered;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class EmergencyActionsForm : ClientSurfaceForm
{
	private static readonly Color Accent;

	private static readonly Color WarningColor;

	private readonly Func<(IReadOnlyList<EmergencyPetOption> Pets, int Active, IReadOnlySet<int> Dead, bool CanSwitch)> _getState;

	private readonly Action<int, ushort> _submitSkill;

	private readonly Action<int, ushort> _reserveSkill;

	private readonly Action<int, int> _reserveSwitch;

	private readonly CheckBox _reserveBox;

	private readonly Button _switchButton;

	private readonly Button _entryButton;

	private readonly Label _heading;

	private readonly TableLayoutPanel _petGrid;

	private readonly TableLayoutPanel _skillGrid;

	private readonly Label _status;

	private float _scale;

	private readonly TableLayoutPanel _layout;

	private int _selected;

	private bool _followActive;

	private bool _inBattle;

	private (int Active, int Selected, bool CanSwitch, bool Reserving)? _renderedState;
	private EmergencyPetOption[] _renderedPets = [];
	private readonly HashSet<int> _renderedDead = [];
	private readonly ToolTip _tips;

	private Font? _normalFont;

	private Font? _boldFont;

	private int Pixels(int value) => (int)Math.Round(value * _scale);

	public EmergencyActionsForm(
		Func<(IReadOnlyList<EmergencyPetOption> Pets, int Active, IReadOnlySet<int> Dead, bool CanSwitch)> data,
		Action<int, ushort> submitSkill, Action<int> submitSwitch, Action enterBattle,
		Action<int, ushort> reserveSkill, Action<int, int> reserveSwitch, Action cancelReservation)
	{
		_reserveBox = new CheckBox
		{
			Text = "预约执行",
			AutoSize = true
		};
		_heading = new Label
		{
			AutoSize = false,
			TextAlign = ContentAlignment.MiddleLeft
		};
		_petGrid = new BufferedTableLayoutPanel
		{
			ColumnCount = 2,
			RowCount = 3
		};
		_skillGrid = new BufferedTableLayoutPanel
		{
			ColumnCount = 2,
			RowCount = 2
		};
		_status = new Label
		{
			AutoSize = false,
			AutoEllipsis = true,
			TextAlign = ContentAlignment.MiddleLeft
		};
		_followActive = true;
		_tips = ThemedToolTips.pIXDsYlKFw(new ToolTip());
		_getState = data;
		_submitSkill = submitSkill;
		_reserveSkill = reserveSkill;
		_reserveSwitch = reserveSwitch;
		Text = "奶龙微端 · 应急操作";
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.Manual;
		base.TopMost = true;
		base.AutoScaleMode = AutoScaleMode.None;
		_layout = new BufferedTableLayoutPanel
		{
			ColumnCount = 1,
			Margin = Padding.Empty
		};
		_layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		for (int column = 0; column < 2; column++)
		{
			_petGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			_skillGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			_skillGrid.RowStyles.Add(new RowStyle(SizeType.Absolute));
		}
		for (int i = 0; i < 3; i++)
		{
			_petGrid.RowStyles.Add(new RowStyle(SizeType.Absolute));
		}
		_switchButton = CreateButton("换宠", Accent, () => HandleSwitch(submitSwitch));
		_switchButton.AutoEllipsis = true;
		_tips.SetToolTip(_reserveBox, "勾选后点一个技能，或选后排宠物再点“下回合换上”。每次只预约一个行动，取消勾选可撤销。");
		_reserveBox.CheckedChanged += delegate
		{
			RefreshOptions();
		};
		_reserveBox.Click += delegate
		{
			if (_reserveBox.Checked)
			{
				ShowStatus("请选择技能，或选后排宠物再点“下回合换上”。");
			}
			else
			{
				cancelReservation();
			}
		};
		_entryButton = CreateButton("强进对局", SystemColors.Control, delegate
		{
			if (!_inBattle)
			{
				ShowStatus("正在提交进入对局请求……");
				enterBattle();
			}
			else
			{
				Hide();
			}
		});
		_entryButton.ForeColor = SystemColors.ControlText;
		_entryButton.FlatAppearance.BorderSize = 1;
		_entryButton.FlatAppearance.BorderColor = SystemColors.ControlDark;
		Control[] rows = new Control[] { _heading, _petGrid, _switchButton, _skillGrid, _reserveBox, _status, _entryButton };
		foreach (Control control in rows)
		{
			control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
			int row = _layout.RowCount++;
			_layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			_layout.Controls.Add(control, 0, row);
		}
		_reserveBox.Anchor = AnchorStyles.Left;
		BufferedPanel scrollPanel = new BufferedPanel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true
		};
		scrollPanel.Controls.Add(_layout);
		base.Controls.Add(scrollPanel);
		ApplyUiScale(UiScaleManager.j2hyFnuv4WA);
		SetBattleState(inBattle: false, canEnter: false);
		ClientThemeManager.j9Ey0EZQ9HN(this);
		base.KeyPreview = true;
		base.KeyDown += delegate(object? _, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				Hide();
			}
		};
	}

	public void ShowAt(Point anchor, IWin32Window owner, string? reason)
	{
		_heading.Text = (string.IsNullOrEmpty(reason) ? "出战阵容" : ("出战阵容 · 检测到" + reason));
		_heading.ForeColor = (string.IsNullOrEmpty(reason) ? ForeColor : WarningColor);
		ShowStatus("");
		RefreshOptions();
		Rectangle workingArea = Screen.FromPoint(anchor).WorkingArea;
		FitToScreen(workingArea);
		MoveWithin(new Point(anchor.X, anchor.Y - base.Height), workingArea);
		if (!base.Visible)
		{
			Show(owner);
		}
		Activate();
	}

	public void RefreshOptions(bool resetSelection = false)
	{
		if (!base.IsDisposed)
		{
			var (pets, active, dead, canSwitch) = _getState();
			UpdateSelection(pets, active, dead, canSwitch, resetSelection);
		}
	}

	public void ResetReservation()
	{
		_reserveBox.Checked = false;
	}

	internal void ApplyUiScale(float scale)
	{
		scale = UiScaleManager.UMdyFOqwu84(scale);
		if (Math.Abs(scale - _scale) < 0.001f)
		{
			return;
		}
		_scale = scale;
		var oldNormal = _normalFont;
		var oldBold = _boldFont;
		Font = _normalFont = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", Math.Max(6f, 9f * _scale));
		_boldFont = new Font(Font, FontStyle.Bold);
		_heading.Font = _skillGrid.Font = _switchButton.Font = _entryButton.Font = _boldFont;
		_layout.Padding = new Padding(Pixels(6));
		int gap = Math.Max(1, Pixels(1));
		foreach (Control control in _layout.Controls)
		{
			control.Margin = new Padding(0, gap, 0, gap);
		}
		foreach (Control control2 in _petGrid.Controls)
		{
			control2.Margin = new Padding(Pixels(2));
		}
		foreach (Control control3 in _skillGrid.Controls)
		{
			control3.Margin = new Padding(Pixels(2));
		}
		oldBold?.Dispose();
		oldNormal?.Dispose();
		if (base.Visible)
		{
			FitToScreen(Screen.FromControl(this).WorkingArea);
		}
	}

	private void MoveWithin(Point point, Rectangle area)
	{
		base.Location = new Point(Math.Clamp(point.X, area.Left, Math.Max(area.Left, area.Right - base.Width)), Math.Clamp(point.Y, area.Top, Math.Max(area.Top, area.Bottom - base.Height)));
	}

	protected override void OnDpiChanged(DpiChangedEventArgs e)
	{
		e.Cancel = true;
		base.OnDpiChanged(e);
		if (base.Visible)
		{
			FitToScreen(Screen.FromRectangle(e.SuggestedRectangle).WorkingArea);
		}
	}

	private void FitToScreen(Rectangle area)
	{
		int requiredWidth = Math.Max(MeasureGrid(_petGrid), MeasureGrid(_skillGrid));
		Control[] controls = new Control[4] { _heading, _switchButton, _reserveBox, _entryButton };
		foreach (Control control in controls)
		{
			requiredWidth = Math.Max(requiredWidth, control.GetPreferredSize(Size.Empty).Width);
		}
		_heading.Height = _heading.GetPreferredSize(Size.Empty).Height + Pixels(4);
		bool hasStatus = _status.Text.Length > 0;
		_status.Margin = (hasStatus ? _heading.Margin : Padding.Empty);
		_status.Height = (hasStatus ? (Font.Height + Pixels(4)) : 0);
		_switchButton.Height = Math.Max(Pixels(26), _switchButton.GetPreferredSize(Size.Empty).Height);
		_entryButton.Height = Math.Max(Pixels(26), _entryButton.GetPreferredSize(Size.Empty).Height);
		int width = Math.Max(Pixels(310), requiredWidth + _layout.Padding.Horizontal);
		var contentSize = new Size(width, _layout.GetPreferredSize(new Size(width, 0)).Height);
		_layout.Size = contentSize;
		Size available = area.Size - (base.Size - base.ClientSize);
		base.ClientSize = new Size(Math.Clamp(width + ((contentSize.Height > available.Height) ? SystemInformation.VerticalScrollBarWidth : 0), 1, Math.Max(1, available.Width)), Math.Clamp(contentSize.Height + ((width > available.Width) ? SystemInformation.HorizontalScrollBarHeight : 0), 1, Math.Max(1, available.Height)));
		if (base.Visible)
		{
			MoveWithin(base.Location, area);
		}
	}

	public void ShowStatus(string message)
	{
		if (!base.IsDisposed)
		{
			bool hadStatus = _status.Text.Length > 0;
			_status.Text = message ?? "";
			bool hasStatus = _status.Text.Length > 0;
			_tips.SetToolTip(_status, _status.Text);
			if (base.Visible && hadStatus != hasStatus)
			{
				FitToScreen(Screen.FromControl(this).WorkingArea);
			}
		}
	}

	public void SetBattleState(bool inBattle, bool canEnter)
	{
		if (!base.IsDisposed)
		{
			_inBattle = inBattle;
			_entryButton.Enabled = inBattle || canEnter;
			_entryButton.Text = (inBattle ? "返回对局" : "强进对局");
			_tips.SetToolTip(_entryButton, inBattle ? "收起应急窗口，回到游戏画面。" : "卡在匹配时，点击尝试进入对局。");
		}
	}

	private void UpdateSelection(IReadOnlyList<EmergencyPetOption> pets, int active, IReadOnlySet<int> dead,
		bool canSwitch, bool resetSelection = false)
	{
		bool Living(int index) => index > 0 && !dead.Contains(index) && pets.Any(pet => pet.Index == index);
		_reserveBox.Enabled = active > 0 && !dead.Contains(active);
		if (resetSelection) ShowStatus("");

		// 查看后排时保留选择。选中的宠物上场或阵亡后，恢复跟随出战位。
		if (resetSelection || _followActive || _selected == active || !Living(_selected))
		{
			_followActive = true;
			_selected = Living(active) ? active : pets.FirstOrDefault(pet => !dead.Contains(pet.Index))?.Index ?? 0;
		}

		var state = (active, _selected, canSwitch, _reserveBox.Checked);
		if (_renderedState == state && _renderedDead.SetEquals(dead) && SameTeam(pets)) return;
		RebuildGrid(_petGrid, slot => PetControl(slot + 1, pets, active, dead));
		var selected = pets.FirstOrDefault(pet => pet.Index == _selected);
		bool living = selected != null && !dead.Contains(_selected);
		UpdateSwitchButton(selected, active, living, canSwitch);
		RebuildGrid(_skillGrid, slot => SkillButton(selected, slot, living));
		_renderedPets = pets.Select(pet => pet with { Skills = pet.Skills.ToArray() }).ToArray();
		_renderedDead.Clear();
		_renderedDead.UnionWith(dead);
		_renderedState = state;
		if (Visible) FitToScreen(Screen.FromControl(this).WorkingArea);
	}

	private bool SameTeam(IReadOnlyList<EmergencyPetOption> pets)
	{
		if (pets.Count != _renderedPets.Length) return false;
		for (int i = 0; i < pets.Count; i++)
		{
			var previous = _renderedPets[i];
			var current = pets[i];
			if (previous.Index != current.Index || previous.Name != current.Name ||
				!previous.Skills.SequenceEqual(current.Skills)) return false;
		}
		return true;
	}

	private void SelectPet(int index)
	{
		var (pets, active, dead, canSwitch) = _getState();
		if (!dead.Contains(index) && pets.Any(pet => pet.Index == index))
		{
			_selected = index;
			_followActive = index == active;
		}
		UpdateSelection(pets, active, dead, canSwitch);
	}

	private void HandleSkill(int actor, int slot, ushort skill)
	{
		// 按钮创建和实际点击之间可能收到换宠或技能变更通知。
		var (pets, active, dead, canSwitch) = _getState();
		UpdateSelection(pets, active, dead, canSwitch);
		var pet = pets.FirstOrDefault(candidate => candidate.Index == actor);
		if (_selected != actor || dead.Contains(actor) || skill == 0 || pet?.Skills.ElementAtOrDefault(slot)?.Id != skill)
		{
			ShowStatus("宠物或技能已变化，请确认当前列表后重新点击。");
			return;
		}
		if (_reserveBox.Checked) _reserveSkill(actor, skill);
		else
		{
			ShowStatus("正在提交技能请求……");
			_submitSkill(actor, skill);
		}
	}

	private void HandleSwitch(Action<int> submitSwitch)
	{
		int target = _selected;
		var (pets, active, dead, canSwitch) = _getState();
		UpdateSelection(pets, active, dead, canSwitch);
		bool allowed = _reserveBox.Checked ? _reserveBox.Enabled : canSwitch;
		if (!allowed || _selected != target || target == active || dead.Contains(target) || !pets.Any(pet => pet.Index == target))
		{
			ShowStatus("当前无法换上所选宠物，请确认出战位和存活状态。");
			return;
		}
		if (_reserveBox.Checked) _reserveSwitch(active, target);
		else
		{
			ShowStatus("正在提交换宠请求……");
			submitSwitch(target);
		}
	}

	private void UpdateSwitchButton(EmergencyPetOption? pet, int active, bool living, bool canSwitch)
	{
		string label = _reserveBox.Checked ? "下回合换上" : "换上";
		_switchButton.Text = pet != null && pet.Index != active ? $"{label} {pet.Index} 号 · {pet.Name}" : "换宠";
		_switchButton.Enabled = living && _selected != active && (_reserveBox.Checked ? _reserveBox.Enabled : canSwitch);
		_switchButton.BackColor = _switchButton.Enabled ? Accent : ClientThemeManager.HW2yH1waNlv(SystemColors.Control);
		_switchButton.ForeColor = _switchButton.Enabled ? Color.White : ClientThemeManager.vE9yHfQ4kRh(SystemColors.GrayText);
	}

	private void RebuildGrid(TableLayoutPanel grid, Func<int, Control> createCell)
	{
		grid.SuspendLayout();
		try
		{
			foreach (var control in grid.Controls.Cast<Control>().ToArray()) control.Dispose();
			grid.Controls.Clear();
			for (int slot = 0; slot < grid.RowCount * grid.ColumnCount; slot++)
			{
				var cell = createCell(slot);
				cell.Dock = DockStyle.Fill;
				cell.Margin = new Padding(Pixels(2));
				grid.Controls.Add(cell, slot % grid.ColumnCount, slot / grid.ColumnCount);
			}
		}
		finally { grid.ResumeLayout(); }
		ClientThemeManager.RmGy0ym2V0k(grid);
	}

	private Control PetControl(int index, IReadOnlyList<EmergencyPetOption> pets, int active, IReadOnlySet<int> dead)
	{
		var pet = pets.FirstOrDefault(candidate => candidate.Index == index);
		if (pet == null) return new Label
		{
			Text = $"{index} · —", ForeColor = SystemColors.GrayText, TextAlign = ContentAlignment.MiddleCenter
		};
		bool selected = index == _selected;
		bool fallen = dead.Contains(index);
		string marker = index == active ? "★ " : "";
		var button = new Button
		{
			Text = $"{marker}{index} · {pet.Name}", UseMnemonic = false, AutoEllipsis = true,
			AutoSizeMode = AutoSizeMode.GrowAndShrink, FlatStyle = FlatStyle.Flat, Enabled = !fallen,
			BackColor = selected ? Accent : SystemColors.Control,
			ForeColor = selected ? Color.White : fallen ? SystemColors.GrayText : SystemColors.ControlText
		};
		button.FlatAppearance.BorderColor = selected ? Accent : SystemColors.ControlDark;
		button.Click += (_, _) => SelectPet(index);
		string detail = fallen ? "（已阵亡）" : index == active ? "（当前出战）" : "";
		_tips.SetToolTip(button, $"{index} 号 {pet.Name}{detail}");
		return button;
	}

	private Button SkillButton(EmergencyPetOption? pet, int slot, bool living)
	{
		var skill = pet?.Skills.ElementAtOrDefault(slot);
		var button = new Button
		{
			Text = skill is not { Id: > 0 } ? "—" : skill.Name.Length > 0 ? skill.Name : $"#{skill.Id}",
			Enabled = living && skill is { Id: > 0 }, FlatStyle = FlatStyle.Flat,
			UseMnemonic = false, AutoSizeMode = AutoSizeMode.GrowAndShrink
		};
		button.FlatAppearance.BorderColor = SystemColors.ControlDark;
		if (pet != null && skill is { Id: > 0 }) button.Click += (_, _) => HandleSkill(pet.Index, slot, skill.Id);
		return button;
	}

	private static Button CreateButton(string text, Color color, Action action)
	{
		var button = new Button
		{
			Text = text, FlatStyle = FlatStyle.Flat, BackColor = color, ForeColor = Color.White,
			AutoSizeMode = AutoSizeMode.GrowAndShrink
		};
		button.FlatAppearance.BorderSize = 0;
		button.Click += (_, _) => action();
		return button;
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_tips.Dispose();
		}
		base.Dispose(disposing);
		if (disposing)
		{
			_boldFont?.Dispose();
			_normalFont?.Dispose();
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs e)
	{
		if (e.CloseReason != CloseReason.UserClosing)
		{
			base.OnFormClosing(e);
			return;
		}
		e.Cancel = true;
		Hide();
	}

	static EmergencyActionsForm()
	{
		Accent = Color.FromArgb(36, 91, 154);
		WarningColor = Color.FromArgb(192, 57, 43);
	}

	private int MeasureGrid(TableLayoutPanel grid)
	{
		int columnWidth = 0;
		int rowHeight = Pixels(26);
		foreach (Control control in grid.Controls)
		{
			Size size = control.GetPreferredSize(Size.Empty) + control.Margin.Size;
			columnWidth = Math.Max(columnWidth, size.Width);
			rowHeight = Math.Max(rowHeight, size.Height);
		}
		foreach (RowStyle item in grid.RowStyles)
		{
			item.Height = rowHeight;
		}
		grid.Height = grid.RowCount * rowHeight;
		return grid.ColumnCount * columnWidth;
	}
}
