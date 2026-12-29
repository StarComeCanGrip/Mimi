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
	private readonly ComboBox _advicePicker = new();
	internal Action? AdviceModeChanged { get; init; }

	private static int AdviceMode(AppConfig config) => !config.ShowBattleAdvice ? 0 : config.UseCodexAdvice ? 2 : 1;

	internal void ToggleAiAdvice(IWin32Window owner) =>
		SetAdviceMode(owner, AdviceMode(ApplicationStartup.GetConfig()) == 2 ? 1 : 2);

	private void SetAdviceMode(IWin32Window owner, int mode)
	{
		var config = ApplicationStartup.GetConfig();
		if (mode == AdviceMode(config)) return;
		AdviceProviders? providers = null;
		if (mode == 2)
		{
			_advicePicker.SelectedIndex = AdviceMode(config);
			if (!AdviceProviders.HasCustomTerminals(AdviceProviders.ConfigPath) && !DeepSeekKeyDialog.Configure(owner)) return;
			try { providers = AdviceProviders.Load(AdviceProviders.ConfigPath); }
			catch (AdviceFailure failure)
			{
				MessageBox.Show(owner, failure.Message, "实时选招推荐");
				return;
			}
			if (MessageBox.Show(owner, providers.Description + "\n\nDeepSeek key 只在本机当前 Windows 用户下加密保存。微端发送双方宠物、技能、PP、血量和战斗状态，不附带账号、昵称或历史战报。全局分析会额外请求模型，可能消耗额度。\n\n默认仅建议，调用失败保留本地判断。确认启用？",
				"启用 AI 推荐", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
		}
		config.ShowBattleAdvice = mode != 0;
		config.AdviceProviders = providers;
		_advicePicker.SelectedIndex = mode;
		config.Save();
		_setStatus?.Invoke(mode switch { 2 => "AI推荐已开启（仅本次启动）", 1 => "已切换到本地推荐", _ => "已关闭选招推荐" });
		AdviceModeChanged?.Invoke();
	}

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
		var advicePicker = _advicePicker;
		advicePicker.SetBounds(854, 105, 84, 22);
		advicePicker.Font = _smallFont;
		advicePicker.DropDownStyle = ComboBoxStyle.DropDownList;
		advicePicker.AccessibleName = "实时选招推荐";
		advicePicker.Items.AddRange(["推荐关闭", "本地推荐", "AI推荐"]);
		advicePicker.SelectedIndex = AdviceMode(ApplicationStartup.GetConfig());
		advicePicker.SelectionChangeCommitted += delegate { SetAdviceMode(this, advicePicker.SelectedIndex); };
		_toolTip.SetToolTip(advicePicker, "在技能上方显示建议，不自动出招。AI推荐需单独授权，回放不发送。重启后恢复本地推荐。");
		Control[] array = [heightLabel, heightPicker, outlinedActionButton3, outlinedActionButton, outlinedActionButton2, advicePicker];
		base.Controls.AddRange(array);
		_basicControls.AddRange(array);
	}
}
