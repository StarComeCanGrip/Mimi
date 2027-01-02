using System;
using System.Drawing;
using System.Windows.Forms;
using MxClient.Core;
using MxClient.Core.Combat;
using MxClient.Startup;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class AiAssistantPanel : UserControl
{
	private readonly Action<string> _setStatus;
	private readonly ComboBox _advicePicker = new();
	private readonly ComboBox _modelPicker = new();
	internal Action? AdviceModeChanged { get; init; }
	internal Action? TrainBag { get; init; }
	private readonly Font _body = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9.5f);
	private readonly OutlinedActionButton _link;
	private readonly OutlinedActionButton _match;
	private readonly Font _heading = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 10f, FontStyle.Bold);
	private readonly Font _caption = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f);
	private float _scale = 1f;

	internal AiAssistantPanel(Action<string> status, Action execute, Action link, Action match, Action duel)
	{
		_setStatus = status;
		AutoScaleMode = AutoScaleMode.None;
		AccessibleName = "AI助手";
		Size = new Size(959, 133);
		DoubleBuffered = true;
		ResizeRedraw = true;
		Font = _body;
		_advicePicker.SetBounds(22, 42, 228, 28);
		_advicePicker.DropDownStyle = ComboBoxStyle.DropDownList;
		_advicePicker.AccessibleName = "推荐来源";
		_advicePicker.Items.AddRange(["推荐关闭", "本地推荐", "AI推荐（在线）", "本地 CUDA 推理", "灿灿号 · 本地模型"]);
		_advicePicker.SelectedIndex = AdviceMode(ApplicationStartup.GetConfig());
		_advicePicker.SelectedIndexChanged += (_, _) =>
		{
			_modelPicker.Visible = _advicePicker.SelectedIndex == 4;
			Invalidate();
		};
		_advicePicker.SelectionChangeCommitted += (_, _) => SetAdviceMode(this, _advicePicker.SelectedIndex);
		Controls.Add(_advicePicker);
		_modelPicker.SetBounds(22, 83, 228, 28);
		_modelPicker.AccessibleName = "灿灿号模型";
		_modelPicker.DropDownStyle = ComboBoxStyle.DropDownList;
		_modelPicker.DropDownWidth = 345;
		_modelPicker.Visible = _advicePicker.SelectedIndex == 4;
		RefreshModels();
		_modelPicker.DropDown += (_, _) => RefreshModels();
		_modelPicker.SelectionChangeCommitted += (_, _) =>
		{
			if (_modelPicker.SelectedItem is not string name) return;
			bool changed = ZeroSearch.SelectLiveModel(name, out string message);
			if (changed) AdviceModeChanged?.Invoke();
			else _modelPicker.SelectedItem = ZeroSearch.SelectedName;
			_setStatus(message);
		};
		Controls.Add(_modelPicker);
		if (ZeroSearch.ModelWarning is string warning)
			HandleCreated += (_, _) => _setStatus(warning);

		AddButton("执行推荐", 291, 126, "仅执行当前建议一次", execute);
		_link = AddButton("AI联动", 429, 126, "跨局自动操作，手动匹配", link);
		_match = AddButton("AI挂机", 567, 126, "自动连续匹配", match);
		AddButton("灿灿号对弈", 734, 202, "打开本地人机对战窗口", duel).Top=39;
		AddButton("训练当前背包", 734, 202, "按本期系别规则训练六只宠物", () => TrainBag?.Invoke()).Top=81;
	}

	private void RefreshModels()
	{
		_modelPicker.BeginUpdate();
		try
		{
			_modelPicker.Items.Clear();
			_modelPicker.Items.Add(ZeroSearch.BuiltIn);
			_modelPicker.Items.AddRange(ZeroSearch.ModelNames(ZeroSearch.ModelDirectory));
			if (!_modelPicker.Items.Contains(ZeroSearch.SelectedName)) _modelPicker.Items.Add(ZeroSearch.SelectedName);
			_modelPicker.SelectedItem = ZeroSearch.SelectedName;
		}
		finally { _modelPicker.EndUpdate(); }
	}

	private OutlinedActionButton AddButton(string title, int x, int width, string description, Action click)
	{
		var button = new OutlinedActionButton
		{
			Text = title, AccessibleDescription = description, Bounds = new Rectangle(x, 46, width, 34),
			Cursor = Cursors.Hand, TabIndex = Controls.Count
		};
		button.Click += (_, _) => click();
		Controls.Add(button);
		return button;
	}

	internal void SetAutomation(bool linked, bool matching)
	{
		_link.Text = linked && !matching ? "停止联动" : "AI联动";
		_link.Enabled = !matching;
		_match.Text = matching ? "停止挂机" : "AI挂机";
		Invalidate();
	}

	internal void ApplyScale(float scale)
	{
		_scale = UiScaleManager.UMdyFOqwu84(scale);
		UiScaleManager.mX9yFJiLYjF(this, _scale);
		Invalidate();
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		var g = e.Graphics;
		bool skin = ClientSkinPalette.HasSkin;
		g.Clear(skin ? ClientSkinPalette.Panel : ClientThemeManager.HW2yH1waNlv(Color.White));
		var ink = skin ? ClientSkinPalette.Text : ClientThemeManager.vE9yHfQ4kRh(Color.FromArgb(51, 51, 51));
		var muted = skin ? ClientSkinPalette.Muted : ClientThemeManager.vE9yHfQ4kRh(Color.DimGray);
		int Px(int n) => (int)Math.Round(n * _scale);
		using var edge = new Pen(skin ? ClientSkinPalette.Edge : Color.LightGray);
		foreach (var x in new[] { 270, 714 })
			g.DrawLine(edge, Px(x), Px(15), Px(x), Px(117));
		using var heading = new Font(_heading.FontFamily, _heading.Size * _scale, _heading.Style, _heading.Unit);
		using var caption = new Font(_caption.FontFamily, _caption.Size * _scale, _caption.Style, _caption.Unit);
		void Draw(string text, int x, int width, bool title = false, bool center = false)
		{
			var bounds = new Rectangle(Px(x), Px(title ? 10 : 87), Px(width), Px(26));
			TextRenderer.DrawText(g, text, title ? heading : caption, bounds, title ? ink : muted,
				TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis |
				TextFormatFlags.VerticalCenter | (center ? TextFormatFlags.HorizontalCenter : TextFormatFlags.Left));
		}
		Draw(_advicePicker.SelectedIndex == 4 ? "推荐来源与模型" : "推荐来源", 20, 232, title: true);
		Draw("实战操作", 289, 405, title: true);
		Draw("对弈与训练", 732, 206, title: true);
		if (_advicePicker.SelectedIndex != 4) Draw(_advicePicker.SelectedIndex switch
		{
			0 => "不显示选招建议",
			1 => "本地规则 · 手动出招",
			2 => "在线模型 · 可能消耗额度",
			3 => "本机搜索 · 无显卡时使用 CPU",
			_ => "本机 CPU · 每步搜索 4096 次"
		}, 20, 233);
		Draw("仅执行一次", 291, 126, center: true);
		Draw("自动打一局", 429, 126, center: true);
		Draw("连续匹配", 567, 126, center: true);
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_body.Dispose();
			_heading.Dispose();
			_caption.Dispose();
		}
		base.Dispose(disposing);
	}

	private static int AdviceMode(AppConfig config) => config switch
	{
		{ ShowBattleAdvice: false } => 0,
		{ AdviceProviders.LocalZero: true } => 4,
		{ AdviceProviders.LocalCuda: true } => 3,
		{ UseCodexAdvice: true } => 2,
		_ => 1
	};

	internal void EnableOnlineAdvice(IWin32Window owner) => SetAdviceMode(owner, 2);

	private void SetAdviceMode(IWin32Window owner, int mode)
	{
		var config = ApplicationStartup.GetConfig();
		if (mode == AdviceMode(config)) return;
		AdviceProviders? providers = mode == 4 ? AdviceProviders.ZeroOnly : mode == 3 ? AdviceProviders.CudaOnly : null;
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
		_setStatus.Invoke(mode switch { 4 => $"{ZeroSearch.LiveModelName} 已开启（默认本地模型）", 3 => "本地 CUDA 推理已开启（仅本次启动）", 2 => "AI推荐已开启（仅本次启动）", 1 => "已切换到本地推荐（仅本次启动）", _ => "已关闭选招推荐" });
		AdviceModeChanged?.Invoke();
	}
}
