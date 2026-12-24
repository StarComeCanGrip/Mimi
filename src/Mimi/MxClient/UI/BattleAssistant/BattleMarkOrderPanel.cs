using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Resources;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;

namespace MxClient.UI.Recovered;

internal sealed class BattleMarkOrderPanel : UserControl
{
	private sealed class ReorderableMarkListBox : ListBox
	{
		internal Func<MouseEventArgs, bool>? HandleMouse;

		internal Func<bool>? HandleSpace;

		protected override void OnMouseDown(MouseEventArgs e)
		{
			Func<MouseEventArgs, bool> hQfHRKQFOGp = HandleMouse;
			if (hQfHRKQFOGp == null || !hQfHRKQFOGp(e))
			{
				base.OnMouseDown(e);
			}
		}

		protected override bool ProcessCmdKey(ref Message message, Keys keyData)
		{
			if (keyData == Keys.Space)
			{
				Func<bool> func = HandleSpace;
				if (func != null && func())
				{
					return true;
				}
			}
			return base.ProcessCmdKey(ref message, keyData);
		}

	}

	private readonly ReorderableMarkListBox _markList;

	private readonly NumericUpDown _targetPosition;

	private readonly Label _hint;

	private readonly List<Button> _moveButtons;

	private readonly List<string> _originalOrder;

	private readonly List<string> _originalCounters;

	private List<string> _groupOrder;

	private Dictionary<string, bool> _groupVisibility;

	private readonly bool _groupMode;

	private readonly List<BattleMarkDefinition> _counters;

	private readonly List<BattleMarkDefinition> _visibleMarks;

	private readonly Dictionary<string, Image?> _icons;

	private readonly Func<TeamPet[]?>? _readTeam;

	private HashSet<string> _teamMarks;

	private int? _teamSize;

	private bool _filterTeam;

	internal BattleMarkOrderPanel(AppConfig config, bool groupMode, Func<TeamPet[]?>? readTeam = null, IReadOnlyDictionary<string, bool>? groupVisibility = null)
	{
		_markList = new ReorderableMarkListBox
		{
			IntegralHeight = false,
			DrawMode = DrawMode.OwnerDrawFixed
		};
		_targetPosition = new NumericUpDown
		{
			Minimum = 1m,
			Maximum = 1m,
			Value = 1m,
			Bounds = new Rectangle(388, 264, 94, 26)
		};
		_hint = new Label
		{
			Bounds = new Rectangle(12, 358, 365, 40)
		};
		_moveButtons = new List<Button>();
		_visibleMarks = new List<BattleMarkDefinition>();
		_icons = new Dictionary<string, Image>(StringComparer.Ordinal);
		_teamMarks = new HashSet<string>(StringComparer.Ordinal);

		base.AutoScaleMode = AutoScaleMode.None;
		_readTeam = readTeam;
		_groupMode = groupMode;
		_originalOrder = config.MarkDisplayOrder?.ToList() ?? new List<string>();
		_originalCounters = (config.MimiCounterDisplayOrder ?? config.MarkDisplayOrder)?.ToList() ?? new List<string>();
		_groupOrder = BattleMarkGroupCatalog.ResolveGroupOrder(config.MarkGroupDisplayOrder, config.MarkDisplayOrder);
		_groupVisibility = BattleMarkGroupCatalog.CopyGroupVisibility(groupVisibility);
		_counters = BattleMarkGroupCatalog.GetOrderedCounters(_originalCounters).ToList();
		if (_groupMode)
		{
			_targetPosition.Minimum = 3m;
			base.Controls.Add(new Label
			{
				Text = "勾选显示整组。头像异常固定在最前。",
				Bounds = new Rectangle(12, 8, 365, 24)
			});
		}
		else
		{
			var teamFilter = new CheckBox
			{
				Text = "按本队快速排序",
				Bounds = new Rectangle(12, 8, 160, 24)
			};
			teamFilter.CheckedChanged += delegate
			{
				_filterTeam = teamFilter.Checked;
				if (_filterTeam)
				{
					RefreshTeamFilter();
				}
				RefreshMarkList();
			};
			base.Controls.Add(teamFilter);
		}
		var searchBox = new TextBox
		{
			PlaceholderText = "定位：类型、宠物或标记名称",
			Bounds = new Rectangle(12, 36, 365, 25)
		};
		searchBox.TextChanged += delegate
		{
			var query = searchBox.Text.Trim();
			if (query != null && query.Length > 0)
			{
				int num = _visibleMarks.FindIndex((BattleMarkDefinition i) => (i.Name + " " + i.SourcePet + " " + i.TargetLabel + " " + i.Search).Contains(query, StringComparison.OrdinalIgnoreCase));
				if (num >= 0)
				{
					_markList.ClearSelected();
					_markList.SelectedIndex = num;
				}
			}
		};
		_markList.Bounds = new Rectangle(12, 68, 365, 282);
		_markList.ItemHeight = Font.Height + 8;
		_markList.HorizontalScrollbar = !groupMode;
		_markList.FontChanged += delegate
		{
			_markList.ItemHeight = _markList.Font.Height + Math.Max(6, (int)Math.Round(8f * UiScaleManager.j2hyFnuv4WA));
			ResizeMarkList();
		};
		_markList.DrawItem += DrawMarkItem;
		_markList.HandleMouse = HandleGroupClick;
		_markList.HandleSpace = ToggleSelectedGroups;
		_markList.SelectedIndexChanged += delegate
		{
			RefreshSelection();
		};
		base.Controls.AddRange(new Control[4] { searchBox, _markList, _hint, _targetPosition });
		if (!_groupMode)
		{
			AddActionButton("刷新队伍", 34, delegate
			{
				RefreshTeamFilter();
				RefreshMarkList();
			});
		}
		AddActionButton("移到最前", 68, delegate
		{
			MoveSelection((int)_targetPosition.Minimum);
		}, moveButton: true);
		AddActionButton("上移", 104, delegate
		{
			MoveSelection(GetMovableIndices().DefaultIfEmpty(1).Min());
		}, moveButton: true);
		AddActionButton("下移", 140, delegate
		{
			MoveSelection(GetMovableIndices().DefaultIfEmpty(-2).Min() + 2);
		}, moveButton: true);
		AddActionButton("移到最后", 176, delegate
		{
			MoveSelection(_visibleMarks.Count);
		}, moveButton: true);
		var multiSelect = new CheckBox
		{
			Text = "批量选择",
			Bounds = new Rectangle(388, 212, 94, 24)
		};
		multiSelect.CheckedChanged += delegate
		{
			_markList.SelectionMode = ((!multiSelect.Checked) ? SelectionMode.One : SelectionMode.MultiExtended);
		};
		base.Controls.Add(multiSelect);
		base.Controls.Add(new Label
		{
			Text = "当前列表第几位",
			Bounds = new Rectangle(388, 242, 100, 20)
		});
		AddActionButton("移至此位", 298, delegate
		{
			MoveSelection((int)_targetPosition.Value);
		}, moveButton: true);
		AddActionButton("恢复默认", 334, ResetOrder);
		RefreshMarkList();
	}

	internal List<string> GetGroupOrder()
	{
		return _groupOrder.ToList();
	}

	internal List<string> GetCounterOrder()
	{
		return BattleMarkCatalog.MergeSavedKeys(_counters.Select((BattleMarkDefinition i) => i.Key), _originalCounters.Where((string k) => !BattleMarkCatalog.IsBloodlineKey(k) && BattleMarkGroupCatalog.GetGroupKey(k) == "counters"), reset: false);
	}

	internal List<string> BuildCombinedOrder(IReadOnlyList<string>? counters = null)
	{
		return BattleMarkGroupCatalog.BuildMarkOrder(_groupOrder, counters ?? GetCounterOrder(), _originalOrder);
	}

	internal Dictionary<string, bool> GetGroupVisibility()
	{
		return BattleMarkGroupCatalog.CopyGroupVisibility(_groupVisibility);
	}

	private static int GetIconSize(int rowHeight)
	{
		return Math.Min(rowHeight - 4, Math.Max(18, (int)Math.Round(20f * UiScaleManager.j2hyFnuv4WA)));
	}

	private static Rectangle GetCheckBounds(Rectangle bounds)
	{
		int num = GetIconSize(bounds.Height);
		return new Rectangle(bounds.Left + 6, bounds.Top + (bounds.Height - num) / 2, num, num);
	}

	private bool HandleGroupClick(MouseEventArgs e)
	{
		if (_groupMode && e.Button == MouseButtons.Left)
		{
			int num = _markList.IndexFromPoint(e.Location);
			if (num < 0 || num >= _visibleMarks.Count || !GetCheckBounds(_markList.GetItemRectangle(num)).Contains(e.Location))
			{
				return false;
			}
			_markList.Focus();
			if (e.Clicks > 1)
			{
				return true;
			}
			if (_markList.SelectionMode != SelectionMode.One)
			{
				_markList.SetSelected(num, value: true);
			}
			else
			{
				_markList.SelectedIndex = num;
			}
			_groupVisibility = BattleMarkGroupCatalog.ToggleGroups(_groupVisibility, new SingleItemListAdapter<string>(_visibleMarks[num].Key));
			_markList.Invalidate(_markList.GetItemRectangle(num));
			UpdateHint();
			return true;
		}
		return false;
	}

	private bool ToggleSelectedGroups()
	{
		if (_groupMode)
		{
			string[] array = (from int P_0 in _markList.SelectedIndices
				where P_0 >= 0 && P_0 < _visibleMarks.Count
				select _visibleMarks[P_0].Key).ToArray();
			if (array.Length != 0)
			{
				_groupVisibility = BattleMarkGroupCatalog.ToggleGroups(_groupVisibility, array);
				_markList.Invalidate();
				UpdateHint();
				return true;
			}
			return false;
		}
		return false;
	}

	private void RefreshTeamFilter()
	{
		TeamPet[] array = _readTeam?.Invoke();
		_teamSize = array?.Count(delegate(TeamPet p)
		{
			int slot = p.Slot;
			return slot >= 1 && slot <= 6 && p.Species > 0;
		});
		_teamMarks = BattleMarkGroupCatalog.GetTeamMarkFilter(array);
	}

	private IEnumerable<int> GetMovableIndices()
	{
		return from int P_0 in _markList.SelectedIndices
			where P_0 >= 0 && P_0 < _visibleMarks.Count && (!_groupMode || !BattleMarkGroupCatalog.IsPortraitGroup(_visibleMarks[P_0].Key))
			select P_0;
	}

	private void RefreshSelection()
	{
		int num = GetMovableIndices().DefaultIfEmpty(-1).Min();
		_targetPosition.Enabled = num >= 0;
		foreach (Button item in _moveButtons)
		{
			item.Enabled = _targetPosition.Enabled;
		}
		if (num >= 0)
		{
			_targetPosition.Value = Math.Clamp(num + 1, _targetPosition.Minimum, _targetPosition.Maximum);
		}
		UpdateHint();
	}

	private void MoveSelection(int oneBased)
	{
		int[] array = GetMovableIndices().Order().ToArray();
		if (array.Length == 0)
		{
			return;
		}
		string[] selected = array.Select((int P_0) => _visibleMarks[P_0].Key).ToArray();
		if (_groupMode)
		{
			_groupOrder = BattleMarkGroupCatalog.MoveGroups(_groupOrder, array, oneBased);
		}
		else
		{
			var marksByKey = _counters.ToDictionary<BattleMarkDefinition, string>((BattleMarkDefinition i) => i.Key, StringComparer.Ordinal);
			List<string> source = BattleMarkGroupCatalog.MoveVisibleMarks(_counters.Select((BattleMarkDefinition i) => i.Key).ToArray(), _visibleMarks.Select((BattleMarkDefinition i) => i.Key).ToArray(), array, oneBased);
			_counters.Clear();
			_counters.AddRange(source.Select((string k) => marksByKey[k]));
		}
		RefreshMarkList(selected);
	}

	private void ResetOrder()
	{
		if (!_groupMode)
		{
			BattleMarkDefinition[] source = BattleMarkGroupCatalog.GetOrderedCounters(null);
			List<string> source2 = ((_filterTeam && _teamSize.HasValue) ? BattleMarkCatalog.ReorderSubset(_counters.Select((BattleMarkDefinition i) => i.Key), from i in source
				where _teamMarks.Contains(i.Key)
				select i.Key) : source.Select((BattleMarkDefinition i) => i.Key).ToList());
			var marksByKey = _counters.ToDictionary<BattleMarkDefinition, string>((BattleMarkDefinition i) => i.Key, StringComparer.Ordinal);
			_counters.Clear();
			_counters.AddRange(source2.Select((string k) => marksByKey[k]));
		}
		else
		{
			_groupOrder = BattleMarkGroupCatalog.Groups.Select((BattleMarkGroup g) => g.Key).ToList();
			_groupVisibility = BattleMarkGroupCatalog.ShowAllGroups(_groupVisibility);
		}
		RefreshMarkList();
	}

	private void RefreshMarkList(IReadOnlyList<string>? selected = null)
	{
		_markList.BeginUpdate();
		try
		{
			_visibleMarks.Clear();
			if (!_groupMode)
			{
				_visibleMarks.AddRange(_counters.Where((BattleMarkDefinition P_0) => !_filterTeam || !_teamSize.HasValue || _teamMarks.Contains(P_0.Key)));
			}
			else
			{
				_visibleMarks.AddRange(_groupOrder.Select(delegate(string key)
				{
					return new BattleMarkDefinition(key, BattleMarkGroupCatalog.Groups.Single((BattleMarkGroup g) => g.Key == key).Name, BattleDisplayCategory.OriginalIcons, "图标类型");
				}));
			}
			_markList.Items.Clear();
			foreach (BattleMarkDefinition item in _visibleMarks)
			{
				_markList.Items.Add(item);
			}
			ResizeMarkList();
			_targetPosition.Maximum = Math.Max(_targetPosition.Minimum, _visibleMarks.Count);
			if (selected != null)
			{
				for (int num = 0; num < _visibleMarks.Count; num++)
				{
					if (selected.Contains(_visibleMarks[num].Key))
					{
						if (_markList.SelectionMode == SelectionMode.One)
						{
							_markList.SelectedIndex = num;
							break;
						}
						_markList.SetSelected(num, value: true);
					}
				}
			}
			if (_markList.SelectedIndex < 0 && _visibleMarks.Count > 0)
			{
				_markList.SelectedIndex = 0;
			}
			RefreshSelection();
		}
		finally
		{
			_markList.EndUpdate();
		}
	}

	private void ResizeMarkList()
	{
		if (!_groupMode)
		{
			int num = 0;
			for (int i = 0; i < _visibleMarks.Count; i++)
			{
				num = Math.Max(num, DpiTextMetrics.u36yM00rOhn($"{i + 1}. {_visibleMarks[i]}", _markList.Font).Width);
			}
			_markList.HorizontalExtent = 6 + GetIconSize(_markList.ItemHeight) + 6 + num;
		}
	}

	private void UpdateHint()
	{
		if (_groupMode && _markList.SelectedItem is BattleMarkDefinition battleMarkDefinition && battleMarkDefinition.Key != "counters")
		{
			string text = (BattleMarkGroupCatalog.IsPortraitGroup(battleMarkDefinition.Key) ? "（固定在头像左上角，可切换显示）" : "（内部固定，可整组移动）");
			_hint.Text = battleMarkDefinition.Name + text + "\n" + string.Join("、", BattleMarkGroupCatalog.GetGroupMarkNames(battleMarkDefinition.Key));
			return;
		}
		_hint.Text = (_groupMode ? "勾选或空格切换所选组；隐藏不会删除排序项。\n奶龙计数内部顺序在独立页签调整，应用后才保存。" : ((_filterTeam && !_teamSize.HasValue) ? "尚未读取背包，暂显示全部计数；打开背包后刷新队伍。" : $"奶龙计数 {_visibleMarks.Count} 项。批量模式用 Ctrl／Shift 多选。\n输入位置指当前列表中整组选中项的起始位置。"));
	}

	private void DrawMarkItem(object? sender, DrawItemEventArgs e)
	{
		if (e.Index < 0 || e.Index >= _visibleMarks.Count)
		{
			return;
		}
		e.DrawBackground();
		var mark = _visibleMarks[e.Index];
		int x = e.Bounds.Left + 6;
		if (_groupMode)
		{
			Rectangle rectangle = GetCheckBounds(e.Bounds);
			CheckBoxState state = ((!BattleMarkGroupCatalog.IsGroupVisible(mark.Key, _groupVisibility)) ? CheckBoxState.UncheckedNormal : CheckBoxState.CheckedNormal);
			Size glyphSize = CheckBoxRenderer.GetGlyphSize(e.Graphics, state);
			CheckBoxRenderer.DrawCheckBox(e.Graphics, new Point(rectangle.Left + (rectangle.Width - glyphSize.Width) / 2, rectangle.Top + (rectangle.Height - glyphSize.Height) / 2), state);
			x = rectangle.Right + 6;
		}
		int num = GetIconSize(e.Bounds.Height);
		Rectangle rect = new Rectangle(x, e.Bounds.Top + (e.Bounds.Height - num) / 2, num, num);
		string text = (_groupMode ? BattleMarkGroupCatalog.Groups.Single((BattleMarkGroup g) => g.Key == mark.Key).RepresentativeIconKey : mark.Key);
		if (!_icons.TryGetValue(text, out Image value))
		{
			value = null;
			string text2 = BattleMarkCatalog.GetIconPath(text);
			if (text2 != null)
			{
				if (!NamedImageCache.iaAz6eqf2V(text2, out Image image))
				{
					try
					{
						using FileStream stream = File.OpenRead(Path.Combine(AppContext.BaseDirectory, text2));
						using Image original = Image.FromStream(stream);
						value = new Bitmap(original);
					}
					catch (IOException)
					{
					}
					catch (ArgumentException)
					{
					}
				}
				else
				{
					value = ((image == null) ? null : new Bitmap(image));
				}
			}
			_icons[text] = value;
		}
		if (value != null)
		{
			e.Graphics.DrawImage(value, rect);
		}
		x = rect.Right + 6;
		string text3 = $"{e.Index + 1}. " + (_groupMode ? (mark.Name + (BattleMarkGroupCatalog.IsPortraitGroup(mark.Key) ? " · 固定在头像" : ((mark.Key == "counters") ? " · 内部可排序" : " · 内部固定"))) : mark.ToString());
		if (_groupMode && !BattleMarkGroupCatalog.IsGroupVisible(mark.Key, _groupVisibility))
		{
			text3 += " · 已隐藏";
		}
		int num2 = ((!_groupMode) ? Math.Max(e.Bounds.Width, _markList.HorizontalExtent) : e.Bounds.Width);
		DpiTextMetrics.erUyMgry6Mk(e.Graphics, text3, e.Font, new Rectangle(x, e.Bounds.Top, e.Bounds.Left + num2 - x, e.Bounds.Height), e.ForeColor, TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
		e.DrawFocusRectangle();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			foreach (Image value in _icons.Values)
			{
				value?.Dispose();
			}
			_icons.Clear();
		}
		base.Dispose(disposing);
	}

	private void AddActionButton(string label, int top, Action onClick, bool moveButton = false)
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
		if (moveButton)
		{
			_moveButtons.Add(button);
		}
	}

}
