using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Combat.Recovered;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class BloodlineDisplaySettingsPanel : UserControl
{
	private sealed class ScaledCategoryRadioButton : RadioButton
	{
		internal float UiScale;

		internal ScaledCategoryRadioButton()
		{
			UiScale = 1f;
			AutoSize = false;
			base.AutoCheck = true;
			Cursor = Cursors.Hand;
			SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		}

		protected override void OnPaint(PaintEventArgs e)
		{
			e.Graphics.Clear(ClientThemeManager.HW2yH1waNlv(base.Parent?.BackColor ?? Color.White));
			Rectangle rectangle = new Rectangle(0, 0, base.Width, Math.Max(1, base.Height - (int)Math.Round(3f * UiScale)));
			if (ClientSkinPalette.HasSkin)
			{
				ClientSkinPalette.DrawSurface(e.Graphics, rectangle, base.Checked ? ClientSkinPalette.Selected : ClientSkinPalette.Panel, ClientThemeManager.BXGy0nmx8wB());
			}
			DpiTextMetrics.erUyMgry6Mk(e.Graphics, Text, Font, rectangle, ClientThemeManager.vE9yHfQ4kRh(base.Checked ? Color.FromArgb(10, 132, 255) : Color.FromArgb(68, 68, 68)), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
			if (base.Checked)
			{
				using Pen pen = new Pen(Color.FromArgb(10, 132, 255), Math.Max(1f, 2f * UiScale));
				e.Graphics.DrawLine(pen, 4, base.Height - 2, base.Width - 4, base.Height - 2);
			}
			if (Focused && ShowFocusCues)
			{
				ControlPaint.DrawFocusRectangle(e.Graphics, rectangle);
			}
		}

	}

	private readonly AppConfig _config;

	private readonly Action _onChanged;

	private readonly Panel _optionHost;

	private readonly List<ScaledCategoryRadioButton> _categoryButtons;

	private readonly List<ThemedCheckBox> _optionChecks;

	private readonly ToolTip _tips;

	private readonly Font _baseFont;

	private Font? _scaledFont;

	private BattleDisplayCategory _category;

	private float _scale;

	private bool _syncing;

	private bool _layingOut;

	internal BloodlineDisplaySettingsPanel(AppConfig config, Action onChanged, Font font)
	{
		_optionHost = new BufferedPanel
		{
			AutoScroll = true,
			TabIndex = 4
		};
		_categoryButtons = new List<ScaledCategoryRadioButton>();
		_optionChecks = new List<ThemedCheckBox>();
		_tips = ThemedToolTips.pIXDsYlKFw(new ToolTip());
		_category = BattleDisplayCategory.Counters;
		_scale = 1f;
		_config = config;
		_onChanged = onChanged;
		_baseFont = (Font)font.Clone();
		Font = _baseFont;
		base.AutoScaleMode = AutoScaleMode.None;
		AutoScroll = true;
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		_optionHost.BackColor = BackColor;
		base.Controls.Add(_optionHost);
		BattleDisplayCategory[] categories = BattleDisplayOptionCatalog.Categories;
		for (int i = 0; i < categories.Length; i++)
		{
			var category = categories[i];
			var radio = new ScaledCategoryRadioButton
			{
				Text = BattleDisplayOptionCatalog.GetCategoryName(category),
				Font = Font,
				Checked = (category == _category),
				Tag = category,
				TabIndex = _categoryButtons.Count
			};
			radio.CheckedChanged += delegate
			{
				if (radio.Checked && _category != category)
				{
					_category = category;
					RebuildOptions();
				}
			};
			_tips.SetToolTip(radio, (category == BattleDisplayCategory.Bloodline) ? "本宠自身资源与血脉记录；施加给目标的印记在奶龙计数。" : radio.Text);
			_categoryButtons.Add(radio);
			base.Controls.Add(radio);
		}
		base.SizeChanged += delegate
		{
			LayoutOptions();
		};
		base.VisibleChanged += delegate
		{
			if (base.Visible)
			{
				LayoutOptions();
			}
		};
		_optionHost.SizeChanged += delegate
		{
			LayoutOptions();
		};
		base.Size = new Size(446, 108);
		RebuildOptions();
	}

	internal void ApplyDisplayScale(float scale)
	{
		scale = UiScaleManager.UMdyFOqwu84(scale);
		Font font = null;
		if (_scaledFont == null || Math.Abs(scale - _scale) > 0.001f)
		{
			font = _scaledFont;
			_scaledFont = new Font(_baseFont.FontFamily, _baseFont.Size * scale, _baseFont.Style, _baseFont.Unit);
		}
		_scale = scale;
		Font = _scaledFont;
		_optionHost.Font = Font;
		foreach (ScaledCategoryRadioButton item in _categoryButtons)
		{
			item.Font = Font;
			item.UiScale = scale;
		}
		foreach (ThemedCheckBox item2 in _optionChecks)
		{
			item2.Font = Font;
			item2.UiScale = scale;
		}
		font?.Dispose();
		LayoutOptions();
	}

	private void RebuildOptions()
	{
		_syncing = true;
		_optionHost.SuspendLayout();
		try
		{
			foreach (ThemedCheckBox item in _optionChecks)
			{
				_tips.SetToolTip(item, null);
				item.Dispose();
			}
			_optionChecks.Clear();
			_optionHost.AutoScrollPosition = Point.Empty;
			BattleDisplayOption[] array = BattleDisplayOptionCatalog.FindOptions(_category, null);
			for (int i = 0; i < array.Length; i++)
			{
				var option = array[i];
				var toggle = new ThemedCheckBox
				{
					Text = option.Name,
					Tag = option,
					Font = Font,
					UiScale = _scale,
					Checked = BattleDisplayOptionSelection.QH7HVZKuTst(_config, option),
					TabIndex = _optionChecks.Count
				};
				toggle.CheckedChanged += delegate
				{
					if (!_syncing)
					{
						bool flag = toggle.Checked;
						Dictionary<string, bool> dictionary = (flag ? BattleDisplayOptionSelection.IKlHVUjpjte(option, _config.MarkGroupVisibility) : null);
						option.Write(_config, flag);
						if (dictionary != null)
						{
							_config.MarkGroupVisibility = dictionary;
						}
						RefreshOptionChecks();
						_config.Save();
						_onChanged();
					}
				};
				toggle.Enter += delegate
				{
					_optionHost.ScrollControlIntoView(toggle);
				};
				_tips.SetToolTip(toggle, option.Name + "\n" + option.Tip);
				_optionChecks.Add(toggle);
				_optionHost.Controls.Add(toggle);
			}
		}
		finally
		{
			_optionHost.ResumeLayout(performLayout: false);
			_syncing = false;
		}
		LayoutOptions();
	}

	internal void RefreshOptionChecks()
	{
		_syncing = true;
		try
		{
			foreach (ThemedCheckBox item in _optionChecks)
			{
				if (item.Tag is BattleDisplayOption p_)
				{
					item.Checked = BattleDisplayOptionSelection.QH7HVZKuTst(_config, p_);
				}
			}
		}
		finally
		{
			_syncing = false;
		}
	}

	private int ScalePixels(int pixels)
	{
		return Math.Max(1, (int)Math.Round((float)pixels * _scale));
	}

	private Size MeasureLabel(string label)
	{
		return DpiTextMetrics.Q4HyMEc4rjB(label, Font, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
	}

	private void LayoutOptions()
	{
		if (_layingOut || _categoryButtons.Count == 0 || base.ClientSize.Width <= 0)
		{
			return;
		}
		_layingOut = true;
		Point autoScrollPosition = new Point(-_optionHost.AutoScrollPosition.X, -_optionHost.AutoScrollPosition.Y);
		SuspendLayout();
		_optionHost.SuspendLayout();
		try
		{
			int width = base.ClientSize.Width;
			int height = MeasureLabel(BattleDisplayOptionCatalog.GetCategoryName(BattleDisplayCategory.OriginalIcons) + "Ag").Height;
			int num = Math.Max(ScalePixels(24), height + ScalePixels(6));
			int num2 = ((_categoryButtons.Max((ScaledCategoryRadioButton P_0) => MeasureLabel(P_0.Text).Width) + ScalePixels(6) <= width / 4) ? 4 : 2);
			int num3 = (_categoryButtons.Count + num2 - 1) / num2;
			int y = base.AutoScrollPosition.Y;
			for (int num4 = 0; num4 < _categoryButtons.Count; num4++)
			{
				int num5 = num4 % num2 * width / num2;
				int num6 = (num4 % num2 + 1) * width / num2;
				_categoryButtons[num4].SetBounds(num5, y + num4 / num2 * num, num6 - num5, num);
			}
			int num7 = Math.Max(ScalePixels(22), height + ScalePixels(6));
			int num8 = num3 * num + ScalePixels(4);
			int num9 = Math.Max(num7 + ScalePixels(2), base.ClientSize.Height - num8);
			base.AutoScrollMinSize = new Size(0, num8 + num9);
			_optionHost.SetBounds(0, y + num8, width, num9);
			int num10 = Math.Max(1, _optionHost.Width - SystemInformation.VerticalScrollBarWidth - ScalePixels(2));
			int num11 = ((_optionChecks.Count != 0) ? _optionChecks.Max((ThemedCheckBox P_0) => MeasureLabel(P_0.Text).Width) : 0);
			int val = Math.Max(ScalePixels(92), num11 + ScalePixels(28));
			int num12 = Math.Clamp(num10 / Math.Max(1, val), 1, 6);
			List<ThemedCheckBox> list = _optionChecks;
			if (_category == BattleDisplayCategory.Broadcast)
			{
				if (num12 < 4)
				{
					num12 = ((num12 < 2) ? 1 : 2);
					ThemedCheckBox themedCheckBox = _optionChecks.Find((ThemedCheckBox c) => c.Tag is BattleDisplayOption battleDisplayOption && battleDisplayOption.Id == "my_report_summary");
					if (themedCheckBox != null)
					{
						list = new List<ThemedCheckBox>(_optionChecks);
						list.Remove(themedCheckBox);
						list.Insert(list.Count - num12, themedCheckBox);
					}
				}
				else
				{
					num12 = 4;
				}
			}
			int num13 = num7 + ScalePixels(2);
			_optionHost.AutoScrollPosition = Point.Empty;
			for (int num14 = 0; num14 < list.Count; num14++)
			{
				int num15 = num14 % num12 * num10 / num12;
				int num16 = (num14 % num12 + 1) * num10 / num12;
				list[num14].TabIndex = num14;
				list[num14].SetBounds(num15, num14 / num12 * num13, num16 - num15, num7);
			}
			_optionHost.AutoScrollMinSize = new Size(0, (_optionChecks.Count + num12 - 1) / num12 * num13);
		}
		finally
		{
			_optionHost.ResumeLayout(performLayout: true);
			_optionHost.AutoScrollPosition = autoScrollPosition;
			ResumeLayout(performLayout: true);
			_layingOut = false;
		}
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_tips.Dispose();
			_scaledFont?.Dispose();
			_baseFont.Dispose();
		}
		base.Dispose(disposing);
	}

}
