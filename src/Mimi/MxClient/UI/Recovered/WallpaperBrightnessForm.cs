using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI;

using MxClient.UI.Controls;
using MxClient.UI.Theming;

using MxClient.UI.Wallpaper;

namespace MxClient.UI.Recovered;

internal sealed class WallpaperBrightnessForm : ClientSurfaceForm
{
	[CompilerGenerated]
	private sealed class CallbackScope0_0
	{
		public Action<int> Wsd0rGVPS4i;

		public NumericUpDown tG20r6x0lZy;

		public TrackBar Tkx0roSyBYx;

		public CallbackScope0_0()
		{
		}

		static CallbackScope0_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public WallpaperBrightnessForm(int P_0, Action<int> P_1)
	{
		CallbackScope0_0 CS_0024_003C_003E8__locals15 = new CallbackScope0_0();
		CS_0024_003C_003E8__locals15.Wsd0rGVPS4i = P_1;
		Text = "背景亮度";
		base.StartPosition = FormStartPosition.CenterParent;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ShowInTaskbar = false;
		base.AutoScaleMode = AutoScaleMode.None;
		base.ClientSize = new Size(390, 185);
		BackColor = LauncherDrawingTheme.jdQstMESLq();
		ForeColor = LauncherDrawingTheme.zwYsklbTWh();
		CS_0024_003C_003E8__locals15.tG20r6x0lZy = new NumericUpDown
		{
			Minimum = 0m,
			Maximum = 100m,
			Value = WallpaperBrightnessStore.u8D9oB8rXo(P_0),
			Width = 68,
			BackColor = LauncherDrawingTheme.Ll4sC3bVXR(),
			ForeColor = LauncherDrawingTheme.zwYsklbTWh()
		};
		CS_0024_003C_003E8__locals15.Tkx0roSyBYx = new TrackBar
		{
			Dock = DockStyle.Fill,
			Minimum = 0,
			Maximum = 100,
			Value = (int)CS_0024_003C_003E8__locals15.tG20r6x0lZy.Value,
			TickFrequency = 25,
			LargeChange = 10,
			SmallChange = 1,
			AutoSize = false,
			Height = 42,
			BackColor = LauncherDrawingTheme.jdQstMESLq(),
			AccessibleName = "背景亮度"
		};
		BufferedFlowLayoutPanel j3cqtMDQZxfY3CEuPaT = new BufferedFlowLayoutPanel
		{
			Dock = DockStyle.Fill,
			AutoSize = true
		};
		j3cqtMDQZxfY3CEuPaT.Controls.AddRange(new Control[3]
		{
			new Label
			{
				Text = "背景亮度",
				AutoSize = true,
				Padding = new Padding(0, 4, 8, 0)
			},
			CS_0024_003C_003E8__locals15.tG20r6x0lZy,
			new Label
			{
				Text = "%",
				AutoSize = true,
				Padding = new Padding(0, 4, 0, 0)
			}
		});
		Button button = UmP95KWI29("恢复原图亮度");
		Button button2 = UmP95KWI29("保存");
		button2.DialogResult = DialogResult.OK;
		Button button3 = UmP95KWI29("取消");
		button3.DialogResult = DialogResult.Cancel;
		BufferedFlowLayoutPanel j3cqtMDQZxfY3CEuPaT2 = new BufferedFlowLayoutPanel
		{
			Dock = DockStyle.Fill,
			AutoSize = true,
			FlowDirection = FlowDirection.RightToLeft
		};
		j3cqtMDQZxfY3CEuPaT2.Controls.AddRange(new Control[3] { button3, button2, button });
		BufferedTableLayoutPanel wlE0B4D2FevlCenQ6SO = new BufferedTableLayoutPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(12),
			ColumnCount = 1,
			RowCount = 4
		};
		wlE0B4D2FevlCenQ6SO.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		wlE0B4D2FevlCenQ6SO.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		wlE0B4D2FevlCenQ6SO.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		wlE0B4D2FevlCenQ6SO.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		wlE0B4D2FevlCenQ6SO.Controls.Add(j3cqtMDQZxfY3CEuPaT, 0, 0);
		wlE0B4D2FevlCenQ6SO.Controls.Add(CS_0024_003C_003E8__locals15.Tkx0roSyBYx, 0, 1);
		wlE0B4D2FevlCenQ6SO.Controls.Add(new Label
		{
			Text = "100% = 原图亮度，向左调暗。\n拖动即时预览，关闭或取消会撤销。",
			AutoSize = true,
			ForeColor = LauncherDrawingTheme.OgassWGul9(),
			Margin = new Padding(0, 0, 0, 8)
		}, 0, 2);
		wlE0B4D2FevlCenQ6SO.Controls.Add(j3cqtMDQZxfY3CEuPaT2, 0, 3);
		base.Controls.Add(wlE0B4D2FevlCenQ6SO);
		base.AcceptButton = button2;
		base.CancelButton = button3;
		CS_0024_003C_003E8__locals15.Tkx0roSyBYx.ValueChanged += delegate
		{
			CS_0024_003C_003E8__locals15.tG20r6x0lZy.Value = CS_0024_003C_003E8__locals15.Tkx0roSyBYx.Value;
		};
		CS_0024_003C_003E8__locals15.tG20r6x0lZy.ValueChanged += delegate
		{
			CS_0024_003C_003E8__locals15.Tkx0roSyBYx.Value = (int)CS_0024_003C_003E8__locals15.tG20r6x0lZy.Value;
			CS_0024_003C_003E8__locals15.Wsd0rGVPS4i(CS_0024_003C_003E8__locals15.Tkx0roSyBYx.Value);
		};
		button.Click += delegate
		{
			CS_0024_003C_003E8__locals15.tG20r6x0lZy.Value = 100m;
		};
	}

	private static Button UmP95KWI29(string P_0)
	{
		Button button = new Button();
		button.Text = P_0;
		button.AutoSize = true;
		button.FlatStyle = FlatStyle.Flat;
		button.BackColor = LauncherDrawingTheme.Ll4sC3bVXR();
		button.ForeColor = LauncherDrawingTheme.zwYsklbTWh();
		button.UseVisualStyleBackColor = false;
		button.FlatAppearance.BorderColor = LauncherDrawingTheme.ebns2DCbOe();
		return button;
	}

	static WallpaperBrightnessForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
