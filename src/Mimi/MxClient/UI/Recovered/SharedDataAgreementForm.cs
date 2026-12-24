using System;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI;

using MxClient.UI.Controls;

using MxClient.UI.Theming;


namespace MxClient.UI.Recovered;

internal sealed class SharedDataAgreementForm : ClientSurfaceForm
{
	[CompilerGenerated]
	private sealed class CallbackScope0_0
	{
		public TextBox bYH0iJ3idAJ;

		public CallbackScope0_0()
		{
		}

		static CallbackScope0_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public SharedDataAgreementForm(bool P_0, bool P_1)
	{
		CallbackScope0_0 CS_0024_003C_003E8__locals4 = new CallbackScope0_0();
		Text = "奶龙共享查询与奶龙回影数据协议";
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 10f);
		base.AutoScaleMode = AutoScaleMode.Dpi;
		base.StartPosition = FormStartPosition.CenterParent;
		base.ClientSize = new Size(570, 390);
		MinimumSize = new Size(470, 320);
		base.ShowInTaskbar = false;
		base.MinimizeBox = false;
		base.MaximizeBox = false;
		using Stream stream = Type.GetTypeFromHandle(typeof(global::MxClient.UI.Recovered.SharedDataAgreementForm).TypeHandle).Assembly.GetManifestResourceStream("Tianji.SharedDataAgreement");
		using StreamReader streamReader = ((stream == null) ? null : new StreamReader(stream));
		string text = streamReader?.ReadToEnd();
		BufferedTableLayoutPanel wlE0B4D2FevlCenQ6SO = new BufferedTableLayoutPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(14),
			ColumnCount = 1,
			RowCount = 3
		};
		wlE0B4D2FevlCenQ6SO.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		wlE0B4D2FevlCenQ6SO.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		wlE0B4D2FevlCenQ6SO.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		base.Controls.Add(wlE0B4D2FevlCenQ6SO);
		wlE0B4D2FevlCenQ6SO.Controls.Add(new Label
		{
			AutoSize = true,
			Margin = new Padding(3, 0, 3, 8),
			Text = ((!P_0) ? "协议默认启用，登录游戏后为当前账号保存。" : (P_1 ? "协议默认启用。共享数据和同步回放分别设置。" : "协议设置尚未保存，可关闭窗口后重试。"))
		}, 0, 0);
		CS_0024_003C_003E8__locals4.bYH0iJ3idAJ = new TextBox
		{
			Dock = DockStyle.Fill,
			Multiline = true,
			ReadOnly = true,
			ScrollBars = ScrollBars.Vertical,
			BackColor = SystemColors.Window,
			Text = (text ?? "协议暂时无法读取。").ReplaceLineEndings(Environment.NewLine)
		};
		wlE0B4D2FevlCenQ6SO.Controls.Add(CS_0024_003C_003E8__locals4.bYH0iJ3idAJ, 0, 1);
		BufferedFlowLayoutPanel j3cqtMDQZxfY3CEuPaT = new BufferedFlowLayoutPanel
		{
			Dock = DockStyle.Fill,
			AutoSize = true,
			FlowDirection = FlowDirection.RightToLeft
		};
		wlE0B4D2FevlCenQ6SO.Controls.Add(j3cqtMDQZxfY3CEuPaT, 0, 2);
		Button button = new Button
		{
			AutoSize = true,
			Text = "关闭",
			DialogResult = DialogResult.Cancel
		};
		j3cqtMDQZxfY3CEuPaT.Controls.Add(button);
		base.CancelButton = button;
		base.Shown += delegate
		{
			CS_0024_003C_003E8__locals4.bYH0iJ3idAJ.Focus();
			CS_0024_003C_003E8__locals4.bYH0iJ3idAJ.Select(0, 0);
		};
	}

	static SharedDataAgreementForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
