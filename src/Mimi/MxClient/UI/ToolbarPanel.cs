using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;

using MxClient.Startup;
using MxClient.UI.Controls;
using MxClient.UI.Layout;

namespace MxClient.UI;

public sealed class ToolbarPanel : Panel
{
	[CompilerGenerated]
	private sealed class CallbackScope3_0
	{
		public Action B0G07ha8F2o;

		public CallbackScope3_0()
		{
		}

		static CallbackScope3_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly GameForm M4vyi9TvN8d;

	private readonly FlowLayoutPanel NvsyiktpaH9;

	public ToolbarPanel(GameForm game)
	{
		NvsyiktpaH9 = new BufferedFlowLayoutPanel
		{
			Dock = DockStyle.Fill,
			WrapContents = false,
			AutoScroll = true
		};
		M4vyi9TvN8d = game;
		Dock = DockStyle.Bottom;
		base.Height = 40;
		BackColor = Color.FromArgb(24, 32, 28);
		base.Controls.Add(NvsyiktpaH9);
		trJyihxOjdC("战斗加速", delegate
		{
			AppConfig appConfig = ApplicationStartup.GetConfig();
			appConfig.SpeedFactor = ((appConfig.SpeedFactor >= 4m) ? 1m : (appConfig.SpeedFactor + 0.10m));
			appConfig.Save();
			M4vyi9TvN8d.U6r7QXxMZX(appConfig.SpeedFactor);
		});
		trJyihxOjdC("图鉴缓存", delegate
		{
			M4vyi9TvN8d.ExecScript("try{swf('angel_swf_box').Play();}catch(e){}");
		});
		trJyihxOjdC("重载游戏", delegate
		{
			M4vyi9TvN8d.LoadGame();
		});
		trJyihxOjdC("数据面板", delegate
		{
			FeaturesPanel featuresPanel = new FeaturesPanel(M4vyi9TvN8d);
			UiScaleManager.GSPyFdn57jA(featuresPanel, UiScaleManager.j2hyFnuv4WA);
			featuresPanel.Show(M4vyi9TvN8d);
		});
		trJyihxOjdC("设置", delegate
		{
			using ConfigDialog configDialog = new ConfigDialog();
			UiScaleManager.GSPyFdn57jA(configDialog, UiScaleManager.j2hyFnuv4WA);
			configDialog.ShowDialog(M4vyi9TvN8d);
		});
	}

	private void trJyihxOjdC(string P_0, Action P_1)
	{
		CallbackScope3_0 CS_0024_003C_003E8__locals2 = new CallbackScope3_0();
		CS_0024_003C_003E8__locals2.B0G07ha8F2o = P_1;
		Button button = new Button
		{
			Text = P_0,
			AutoSize = false,
			Width = 92,
			Height = 30,
			Margin = new Padding(4, 5, 0, 0),
			FlatStyle = FlatStyle.Flat,
			BackColor = Color.FromArgb(44, 58, 50),
			ForeColor = Color.FromArgb(226, 240, 232)
		};
		button.FlatAppearance.BorderSize = 0;
		button.Click += delegate
		{
			CS_0024_003C_003E8__locals2.B0G07ha8F2o();
		};
		NvsyiktpaH9.Controls.Add(button);
	}

	[CompilerGenerated]
	private void Kf3yiX371eN()
	{
		AppConfig appConfig = ApplicationStartup.GetConfig();
		appConfig.SpeedFactor = ((appConfig.SpeedFactor >= 4m) ? 1m : (appConfig.SpeedFactor + 0.10m));
		appConfig.Save();
		M4vyi9TvN8d.U6r7QXxMZX(appConfig.SpeedFactor);
	}

	[CompilerGenerated]
	private void So0yiRWXxNR()
	{
		M4vyi9TvN8d.ExecScript("try{swf('angel_swf_box').Play();}catch(e){}");
	}

	[CompilerGenerated]
	private void KguyiQpRuZF()
	{
		M4vyi9TvN8d.LoadGame();
	}

	[CompilerGenerated]
	private void cv8yiNbrf7y()
	{
		FeaturesPanel featuresPanel = new FeaturesPanel(M4vyi9TvN8d);
		UiScaleManager.GSPyFdn57jA(featuresPanel, UiScaleManager.j2hyFnuv4WA);
		featuresPanel.Show(M4vyi9TvN8d);
	}

	[CompilerGenerated]
	private void k8xyi2jEWbG()
	{
		using ConfigDialog configDialog = new ConfigDialog();
		UiScaleManager.GSPyFdn57jA(configDialog, UiScaleManager.j2hyFnuv4WA);
		configDialog.ShowDialog(M4vyi9TvN8d);
	}

	static ToolbarPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
