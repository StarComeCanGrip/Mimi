using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.UI;

using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class TheaterBackgroundForm : ClientSurfaceForm
{
	[CompilerGenerated]
	private sealed class CallbackScope8_0
	{
		public TheaterBackgroundForm cbjHhq2hLqE;

		public NumericUpDown uaKHhv1n5Dj;

		public ComboBox BnkHhBPnssf;

		public Label XZRHhji9j0T;

		public CallbackScope8_0()
		{
		}

		internal void D30HhVTyFgI()
		{
			int num2 = (int)uaKHhv1n5Dj.Value;
			int selectedIndex = BnkHhBPnssf.SelectedIndex;
			int num3 = ((selectedIndex > 0) ? selectedIndex : SceneCatalog.VerOf(num2));
			object obj;
			if (num3 > 1)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(13, 2);
				defaultInterpolatedStringHandler.AppendLiteral("/res/scene/");
				defaultInterpolatedStringHandler.AppendFormatted(num2);
				defaultInterpolatedStringHandler.AppendLiteral(".");
				defaultInterpolatedStringHandler.AppendFormatted(num3);
				defaultInterpolatedStringHandler.AppendLiteral("/");
				obj = defaultInterpolatedStringHandler.ToStringAndClear();
			}
			else
			{
				obj = $"/res/scene/{num2}/";
			}
			string value = (string)obj;
			string value2 = SceneCatalog.NameOf(num2, num3);
			IReadOnlyList<(int, string)> readOnlyList = SceneCatalog.VersionsOf(num2);
			string text = ((readOnlyList.Count <= 1) ? "" : ("可选版本：" + string.Join("，", readOnlyList.Select<(int, string), string>(((int Ver, string Name) x) => "v" + x.Ver + " " + x.Name))));
			XZRHhji9j0T.Text = $"{num2} {value2}\r\n资源目录：{value}" + ((text.Length > 0) ? ("\r\n" + text) : "");
		}

		static CallbackScope8_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private int ghJxYTpiou;

	[CompilerGenerated]
	private int xHex4iaDUi;

	[SpecialName]
	[CompilerGenerated]
	public int v3GxLdW9QS()
	{
		return ghJxYTpiou;
	}

	[SpecialName]
	[CompilerGenerated]
	private void UMsx86PIyH(int P_0)
	{
		ghJxYTpiou = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int lCbxDk40rL()
	{
		return xHex4iaDUi;
	}

	[SpecialName]
	[CompilerGenerated]
	private void LNJxJHJYFB(int P_0)
	{
		xHex4iaDUi = P_0;
	}

	public TheaterBackgroundForm(int P_0, int P_1)
	{
		CallbackScope8_0 CS_0024_003C_003E8__locals19 = new CallbackScope8_0();
		CS_0024_003C_003E8__locals19.cbjHhq2hLqE = this;
		Text = "剧院背景";
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.CenterParent;
		base.ClientSize = new Size(380, 176);
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		Label label = new Label
		{
			Text = "场景号",
			Left = 16,
			Top = 20,
			Width = 54
		};
		CS_0024_003C_003E8__locals19.uaKHhv1n5Dj = new NumericUpDown
		{
			Left = 74,
			Top = 16,
			Width = 90,
			Minimum = 0m,
			Maximum = 9999m,
			Value = Math.Clamp(P_0, 0, 9999)
		};
		Label label2 = new Label
		{
			Text = "版本",
			Left = 180,
			Top = 20,
			Width = 38
		};
		CS_0024_003C_003E8__locals19.BnkHhBPnssf = new ComboBox
		{
			Left = 220,
			Top = 16,
			Width = 140,
			DropDownStyle = ComboBoxStyle.DropDownList
		};
		CS_0024_003C_003E8__locals19.BnkHhBPnssf.Items.Add("自动（最新版）");
		int num2 = 1;
		do
		{
			CS_0024_003C_003E8__locals19.BnkHhBPnssf.Items.Add("v" + num2);
			num2++;
		}
		while (num2 <= 9);
		CS_0024_003C_003E8__locals19.BnkHhBPnssf.SelectedIndex = Math.Clamp(P_1, 0, 9);
		CS_0024_003C_003E8__locals19.XZRHhji9j0T = new Label
		{
			Left = 16,
			Top = 56,
			Width = 348,
			Height = 64,
			ForeColor = Color.DimGray
		};
		CS_0024_003C_003E8__locals19.uaKHhv1n5Dj.ValueChanged += delegate
		{
			CS_0024_003C_003E8__locals19.D30HhVTyFgI();
		};
		CS_0024_003C_003E8__locals19.BnkHhBPnssf.SelectedIndexChanged += delegate
		{
			CS_0024_003C_003E8__locals19.D30HhVTyFgI();
		};
		CS_0024_003C_003E8__locals19.D30HhVTyFgI();
		Button button = new Button
		{
			Text = "确定",
			Left = 216,
			Top = 132,
			Width = 72,
			DialogResult = DialogResult.OK
		};
		Button button2 = new Button
		{
			Text = "取消",
			Left = 296,
			Top = 132,
			Width = 68,
			DialogResult = DialogResult.Cancel
		};
		button.Click += delegate
		{
			CS_0024_003C_003E8__locals19.cbjHhq2hLqE.UMsx86PIyH((int)CS_0024_003C_003E8__locals19.uaKHhv1n5Dj.Value);
			CS_0024_003C_003E8__locals19.cbjHhq2hLqE.LNJxJHJYFB(CS_0024_003C_003E8__locals19.BnkHhBPnssf.SelectedIndex);
		};
		base.Controls.AddRange(new Control[7] { label, CS_0024_003C_003E8__locals19.uaKHhv1n5Dj, label2, CS_0024_003C_003E8__locals19.BnkHhBPnssf, CS_0024_003C_003E8__locals19.XZRHhji9j0T, button, button2 });
		base.AcceptButton = button;
		base.CancelButton = button2;
	}

	static TheaterBackgroundForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
