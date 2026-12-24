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

internal sealed partial class BattleAssistantPanel
{
	private void CreateBasicControls()
	{
		var heightLabel = new Label
		{
			Text = "状态栏高度：",
			Left = 762,
			Top = 50,
			Width = 84,
			Height = 22,
			Font = _smallFont,
			TextAlign = ContentAlignment.MiddleLeft
		};
		var heightPicker = new ComboBox
		{
			Left = 854,
			Top = 50,
			Width = 84,
			Height = 22,
			Font = _smallFont,
			DropDownStyle = ComboBoxStyle.DropDownList,
			AccessibleName = "状态栏高度"
		};
		void AlignHeightLabel()
		{
			int height = Math.Max(1, heightPicker.Font.Height);
			if (heightPicker.DrawMode == DrawMode.OwnerDrawFixed && heightPicker.ItemHeight != height)
				heightPicker.ItemHeight = height;
			heightLabel.Font = heightPicker.Font;
			heightLabel.SetBounds(heightLabel.Left, heightPicker.Top, heightLabel.Width, heightPicker.Height);
		}

		heightPicker.FontChanged += delegate
		{
			AlignHeightLabel();
		};
		heightPicker.SizeChanged += delegate
		{
			AlignHeightLabel();
		};
		heightPicker.LocationChanged += delegate
		{
			AlignHeightLabel();
		};
		heightPicker.HandleCreated += delegate
		{
			AlignHeightLabel();
		};
		AlignHeightLabel();
		heightPicker.Items.AddRange(new object[2] { "自动展开", "固定展开" });
		heightPicker.SelectedIndex = (ApplicationStartup.GetConfig().FixedMarkBarHeight ? 1 : 0);
		heightPicker.SelectedIndexChanged += delegate
		{
			bool flag = heightPicker.SelectedIndex == 1;
			if (ApplicationStartup.GetConfig().FixedMarkBarHeight != flag)
			{
				ApplicationStartup.GetConfig().FixedMarkBarHeight = flag;
				ApplicationStartup.GetConfig().Save();
				MarkBarHeightChanged?.Invoke();
			}
		};
		_toolTip.SetToolTip(heightLabel, "自动展开：标记多时增加高度。固定展开：始终预留完整标记区，避免对局中突然增高。");
		_toolTip.SetToolTip(heightPicker, "自动展开：标记多时增加高度。固定展开：始终预留完整标记区，避免对局中突然增高。");
		OutlinedActionButton outlinedActionButton = new OutlinedActionButton
		{
			Text = "医院回血",
			Left = 854,
			Top = 78,
			Width = 84,
			Height = 22,
			Font = _smallFont,
			Cursor = Cursors.Hand,
			Enabled = (_healTeam != null)
		};
		outlinedActionButton.Click += delegate
		{
			_healTeam?.Invoke();
		};
		if (_toggleReport != null)
		{
			NavigationItemControl navigationItemControl = new NavigationItemControl
			{
				Left = 244,
				Top = 1,
				Width = 20,
				Height = 20
			};
			navigationItemControl.Click += delegate
			{
				_toggleReport(null);
			};
			_toolTip.SetToolTip(navigationItemControl, "战斗播报（贴在主窗右侧）");
			_reportShortcut = navigationItemControl;
			base.Controls.Add(navigationItemControl);
		}
		OutlinedActionButton outlinedActionButton2 = new OutlinedActionButton
		{
			Text = "标记排序",
			Left = 762,
			Top = 105,
			Width = 84,
			Height = 22,
			Font = _smallFont,
			Cursor = Cursors.Hand
		};
		outlinedActionButton2.Click += delegate
		{
			EditMarkOrder();
		};
		_toolTip.SetToolTip(outlinedActionButton2, "图标类型、奶龙计数和摘要分别排序；计数页可按本队筛选目标标记。");
		OutlinedActionButton outlinedActionButton3 = new OutlinedActionButton
		{
			Text = "自定义方案",
			Left = 762,
			Top = 78,
			Width = 84,
			Height = 22,
			Font = _smallFont,
			Cursor = Cursors.Hand,
			Enabled = (_onCommand != null)
		};
		outlinedActionButton3.Click += delegate
		{
			_onCommand?.Invoke("执行方案");
		};
		Control[] array = new Control[5] { heightLabel, heightPicker, outlinedActionButton3, outlinedActionButton, outlinedActionButton2 };
		base.Controls.AddRange(array);
		_basicControls.AddRange(array);
	}
}
