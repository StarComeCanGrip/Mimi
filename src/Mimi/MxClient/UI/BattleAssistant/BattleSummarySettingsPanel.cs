using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;

using MxClient.Core.Combat.Recovered;

using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class BattleSummarySettingsPanel : UserControl
{
	private readonly CheckedListBox _categoryList;
	private readonly Label _preview;
	private readonly List<BattleSummaryCategory> _categories;

	private readonly Dictionary<string, bool> _visibility;

	private bool _refreshing;

	internal List<string> GetSummaryOrder()
	{
		return _categories.Select((BattleSummaryCategory i) => i.CNyHl1fuFbJ()).ToList();
	}

	internal Dictionary<string, bool> GetSummaryVisibility()
	{
		return new Dictionary<string, bool>(_visibility, StringComparer.Ordinal);
	}

	internal BattleSummarySettingsPanel(IEnumerable<string>? previous, IReadOnlyDictionary<string, bool>? visibility = null)
	{
		base.AutoScaleMode = AutoScaleMode.None;
		Dock = DockStyle.Fill;
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		_visibility = visibility?.ToDictionary<KeyValuePair<string, bool>, string, bool>((KeyValuePair<string, bool> p) => p.Key, (KeyValuePair<string, bool> p) => p.Value, StringComparer.Ordinal) ?? new Dictionary<string, bool>(StringComparer.Ordinal);
		Label label = new Label
		{
			Text = "战斗播报上方摘要：勾选要显示的类别，越靠前越先显示。",
			Bounds = new Rectangle(12, 10, 474, 30)
		};
		_categoryList = new CheckedListBox
		{
			IntegralHeight = false,
			CheckOnClick = true,
			Bounds = new Rectangle(12, 48, 365, 210)
		};
		Label label2 = new Label
		{
			Text = "摘要示例",
			Bounds = new Rectangle(12, 270, 474, 22)
		};
		_preview = new Label
		{
			Bounds = new Rectangle(12, 296, 474, 42)
		};
		_categories = BattleSummaryCatalog.AaqHIPtDNUx(previous).Select(delegate(string key)
		{
			return BattleSummaryCatalog.FfEHISLVs2x.Single((BattleSummaryCategory c) => c.CNyHl1fuFbJ() == key);
		}).ToList();
		_categoryList.ItemCheck += delegate(object? _, ItemCheckEventArgs e)
		{
			if (!_refreshing && e.Index >= 0 && e.Index < _categories.Count)
			{
				_visibility[_categories[e.Index].CNyHl1fuFbJ()] = e.NewValue == CheckState.Checked;
				UpdatePreview();
			}
		};
		AddActionButton("移到最前", 48, delegate
		{
			MoveSelection(0);
		});
		AddActionButton("上移", 84, delegate
		{
			MoveSelection(_categoryList.SelectedIndex - 1);
		});
		AddActionButton("下移", 120, delegate
		{
			MoveSelection(_categoryList.SelectedIndex + 1);
		});
		AddActionButton("移到最后", 156, delegate
		{
			MoveSelection(_categories.Count - 1);
		});
		AddActionButton("恢复默认", 210, delegate
		{
			_categories.Clear();
			_categories.AddRange(BattleSummaryCatalog.FfEHISLVs2x);
			foreach (BattleSummaryCategory item in _categories)
			{
				_visibility[item.CNyHl1fuFbJ()] = true;
			}
			RefreshCategories(0);
		});
		Label label3 = new Label
		{
			Text = "双方摘要应用此显示选择与顺序，组内先后不变。\n关闭类别不影响图标和血脉悬停。",
			Bounds = new Rectangle(12, 344, 474, 50)
		};
		base.Controls.AddRange(new Control[5] { label, _categoryList, label2, _preview, label3 });
		RefreshCategories(0);
	}

	private void AddActionButton(string label, int top, Action onClick)
	{
		Button button = new Button
		{
			Text = label,
			Bounds = new Rectangle(388, top, 94, 28)
		};
		button.Click += delegate
		{
			onClick();
		};
		base.Controls.Add(button);
	}

	private void UpdatePreview()
	{
		string text = BattleSummaryCatalog.FormatSummary(new(string, string)[5]
		{
			("guard", "防控4回合"),
			("self", "怒火120"),
			("ally", "厄影"),
			("enemy", "魔障"),
			("healing", "回复85%")
		}, _categories.Select((BattleSummaryCategory i) => i.CNyHl1fuFbJ()), _visibility);
		_preview.Text = ((text.Length > 0) ? text : "（未选择摘要类别）");
	}

	private void RefreshCategories(int selected)
	{
		_refreshing = true;
		_categoryList.BeginUpdate();
		try
		{
			_categoryList.Items.Clear();
			foreach (BattleSummaryCategory item in _categories)
			{
				_categoryList.Items.Add(item, BattleSummaryCatalog.B06HIoA24cH(item.CNyHl1fuFbJ(), _visibility));
			}
			_categoryList.SelectedIndex = Math.Clamp(selected, 0, _categories.Count - 1);
		}
		finally
		{
			_categoryList.EndUpdate();
			_refreshing = false;
		}
		UpdatePreview();
	}

	private void MoveSelection(int to)
	{
		int selectedIndex = _categoryList.SelectedIndex;
		if (selectedIndex >= 0 && to >= 0 && to < _categories.Count && selectedIndex != to)
		{
			BattleSummaryCategory item = _categories[selectedIndex];
			_categories.RemoveAt(selectedIndex);
			_categories.Insert(to, item);
			RefreshCategories(to);
		}
	}

}
