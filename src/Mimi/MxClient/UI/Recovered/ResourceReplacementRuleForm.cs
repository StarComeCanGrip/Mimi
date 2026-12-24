using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Controls;
using MxClient.Core.Resources;
using MxClient.Core.Net;
using MxClient.UI;


using MxClient.UI.Recovered;


using MxClient.UI.Theming;


namespace MxClient.UI.Recovered;

internal sealed class ResourceReplacementRuleForm : ClientSurfaceForm
{
	[CompilerGenerated]
	private sealed class CallbackScope8_0
	{
		public ComboBox Yb708Ks9VYu;

		public TextBox QUS08PiQIZu;

		public ResourceReplacementRuleForm DJu08GBKRsC;

		public CallbackScope8_0()
		{
		}

		static CallbackScope8_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly TextBox dmoyyJLk1ev;

	private readonly TextBox aN9yydsrpgb;

	private readonly ComboBox LCRyyY97R4y;

	private readonly TextBox K9Oyy4AlBmD;

	private readonly Button DUUyyeFsjRO;

	private readonly TextBox S0ayyiAP2Tv;

	private readonly Label ojPyyFJ8yDN;

	private readonly Label A6Lyy7ehd48;

	public ResourceReplacementRuleForm(MorphRule P_0)
	{
		CallbackScope8_0 CS_0024_003C_003E8__locals15 = new CallbackScope8_0();
		CS_0024_003C_003E8__locals15.DJu08GBKRsC = this;
		Text = "奶龙微端 · 编辑规则";
		base.StartPosition = FormStartPosition.CenterParent;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.AutoScaleMode = AutoScaleMode.None;
		base.ShowInTaskbar = false;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ClientSize = new Size(600, 396);
		Font = ClientThemeManager.xkcyEbAWtZs;
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		ForeColor = CardColorPalette.WmrybVUOOT4();
		Control.ControlCollection controls = base.Controls;
		SectionHeaderPanel eXK2dDyb2xPhTPtRpudH = new SectionHeaderPanel();
		eXK2dDyb2xPhTPtRpudH.Bounds = new Rectangle(0, 0, 600, 74);
		eXK2dDyb2xPhTPtRpudH.Title = "编辑规则";
		eXK2dDyb2xPhTPtRpudH.gG0ybTloPek("匹配串支持 /正则/ 或普通字符串（按包含匹配）");
		controls.Add(eXK2dDyb2xPhTPtRpudH);
		SeparatorPanel qMyGmdybz0Thu8GXodsS = new SeparatorPanel
		{
			Bounds = new Rectangle(16, 84, 568, 254),
			BackColor = ClientThemeManager.XH1y0BxwOkV
		};
		qMyGmdybz0Thu8GXodsS.Controls.Add(l4ayyxHlr4B("分类", 18, 16));
		CS_0024_003C_003E8__locals15.Yb708Ks9VYu = new ComboBox
		{
			Bounds = new Rectangle(96, 13, 210, 24),
			DropDownStyle = ComboBoxStyle.DropDownList,
			Font = ClientThemeManager.xkcyEbAWtZs
		};
		ResourceReplacementTemplates.Entry[] qoWguicrmmk = ResourceReplacementTemplates.qoWguicrmmk;
		foreach (ResourceReplacementTemplates.Entry Entry in qoWguicrmmk)
		{
			CS_0024_003C_003E8__locals15.Yb708Ks9VYu.Items.Add(Entry.Name);
		}
		CS_0024_003C_003E8__locals15.Yb708Ks9VYu.SelectedIndex = 0;
		qMyGmdybz0Thu8GXodsS.Controls.Add(CS_0024_003C_003E8__locals15.Yb708Ks9VYu);
		qMyGmdybz0Thu8GXodsS.Controls.Add(l4ayyxHlr4B("编号", 18, 52));
		CS_0024_003C_003E8__locals15.QUS08PiQIZu = jZSyycQuoWf(96, 49, 120, "");
		CS_0024_003C_003E8__locals15.QUS08PiQIZu.PlaceholderText = "例如 3432";
		qMyGmdybz0Thu8GXodsS.Controls.Add(CS_0024_003C_003E8__locals15.QUS08PiQIZu);
		ThemedActionButton pwRk4syyHgMm4AkCnGvx = new ThemedActionButton
		{
			Text = "生成匹配",
			Kind = ActionButtonKind.Secondary,
			Bounds = new Rectangle(224, 48, 96, 26),
			Font = ClientThemeManager.xkcyEbAWtZs
		};
		qMyGmdybz0Thu8GXodsS.Controls.Add(pwRk4syyHgMm4AkCnGvx);
		qMyGmdybz0Thu8GXodsS.Controls.Add(l4ayyxHlr4B("名称", 18, 90));
		dmoyyJLk1ev = jZSyycQuoWf(96, 87, 448, P_0.Name);
		qMyGmdybz0Thu8GXodsS.Controls.Add(dmoyyJLk1ev);
		qMyGmdybz0Thu8GXodsS.Controls.Add(l4ayyxHlr4B("匹配", 18, 128));
		aN9yydsrpgb = jZSyycQuoWf(96, 125, 448, P_0.Match);
		qMyGmdybz0Thu8GXodsS.Controls.Add(aN9yydsrpgb);
		qMyGmdybz0Thu8GXodsS.Controls.Add(l4ayyxHlr4B("方式", 18, 166));
		ComboBox comboBox = new ComboBox
		{
			Bounds = new Rectangle(96, 163, 150, 24),
			DropDownStyle = ComboBoxStyle.DropDownList,
			Font = ClientThemeManager.xkcyEbAWtZs
		};
		comboBox.Items.Add("本地替换");
		comboBox.Items.Add("远程替换");
		comboBox.Items.Add("屏蔽");
		ComboBox comboBox2 = comboBox;
		string mode = P_0.Mode;
		comboBox2.SelectedIndex = ((mode == "remote") ? 1 : ((mode == "block") ? 2 : 0));
		LCRyyY97R4y = comboBox;
		LCRyyY97R4y.SelectedIndexChanged += delegate
		{
			yPUyyrKFHp4();
		};
		qMyGmdybz0Thu8GXodsS.Controls.Add(LCRyyY97R4y);
		ojPyyFJ8yDN = l4ayyxHlr4B("文件", 18, 204);
		qMyGmdybz0Thu8GXodsS.Controls.Add(ojPyyFJ8yDN);
		K9Oyy4AlBmD = jZSyycQuoWf(96, 201, 356, P_0.LocalPath);
		DUUyyeFsjRO = new ThemedActionButton
		{
			Text = "选择…",
			Kind = ActionButtonKind.Secondary,
			Bounds = new Rectangle(460, 200, 84, 26),
			Font = ClientThemeManager.xkcyEbAWtZs
		};
		DUUyyeFsjRO.Click += delegate
		{
			XXGyy5vqwjv();
		};
		qMyGmdybz0Thu8GXodsS.Controls.AddRange(new Control[2] { K9Oyy4AlBmD, DUUyyeFsjRO });
		A6Lyy7ehd48 = l4ayyxHlr4B("地址", 18, 204);
		qMyGmdybz0Thu8GXodsS.Controls.Add(A6Lyy7ehd48);
		S0ayyiAP2Tv = jZSyycQuoWf(96, 201, 448, P_0.RemoteUrl);
		qMyGmdybz0Thu8GXodsS.Controls.Add(S0ayyiAP2Tv);
		ThemedActionButton pwRk4syyHgMm4AkCnGvx2 = new ThemedActionButton
		{
			Text = "保存",
			Kind = ActionButtonKind.Primary,
			Bounds = new Rectangle(400, 352, 88, 30),
			Font = ClientThemeManager.xkcyEbAWtZs,
			DialogResult = DialogResult.OK
		};
		ThemedActionButton pwRk4syyHgMm4AkCnGvx3 = new ThemedActionButton
		{
			Text = "取消",
			Kind = ActionButtonKind.Quiet,
			Bounds = new Rectangle(496, 352, 88, 30),
			Font = ClientThemeManager.xkcyEbAWtZs,
			DialogResult = DialogResult.Cancel
		};
		pwRk4syyHgMm4AkCnGvx2.Click += delegate
		{
			if (string.IsNullOrWhiteSpace(aN9yydsrpgb.Text))
			{
				ThemedMessageBox.KxVDa71I1h(this, "匹配串不能为空。", "奶龙微端 · 资源替换", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				base.DialogResult = DialogResult.None;
			}
		};
		pwRk4syyHgMm4AkCnGvx.Click += delegate
		{
			ResourceReplacementTemplates.Entry tt5nwE0NzDAXqPdgp0Cg2 = ResourceReplacementTemplates.qoWguicrmmk[Math.Clamp(CS_0024_003C_003E8__locals15.Yb708Ks9VYu.SelectedIndex, 0, ResourceReplacementTemplates.qoWguicrmmk.Length - 1)];
			string text = CS_0024_003C_003E8__locals15.QUS08PiQIZu.Text.Trim();
			if (!(tt5nwE0NzDAXqPdgp0Cg2.Name == "自定义"))
			{
				if (text.Length != 0)
				{
					CS_0024_003C_003E8__locals15.DJu08GBKRsC.aN9yydsrpgb.Text = tt5nwE0NzDAXqPdgp0Cg2.Build(text);
					if (string.IsNullOrWhiteSpace(CS_0024_003C_003E8__locals15.DJu08GBKRsC.dmoyyJLk1ev.Text) || CS_0024_003C_003E8__locals15.DJu08GBKRsC.dmoyyJLk1ev.Text == "新规则")
					{
						CS_0024_003C_003E8__locals15.DJu08GBKRsC.dmoyyJLk1ev.Text = tt5nwE0NzDAXqPdgp0Cg2.Name.Split('·')[0].Trim() + " " + text;
					}
				}
				else
				{
					ThemedMessageBox.KxVDa71I1h(CS_0024_003C_003E8__locals15.DJu08GBKRsC, tt5nwE0NzDAXqPdgp0Cg2.cir02GweXox(), "奶龙微端 · 资源替换", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
				}
			}
		};
		base.Controls.AddRange(new Control[3] { qMyGmdybz0Thu8GXodsS, pwRk4syyHgMm4AkCnGvx2, pwRk4syyHgMm4AkCnGvx3 });
		base.AcceptButton = pwRk4syyHgMm4AkCnGvx2;
		base.CancelButton = pwRk4syyHgMm4AkCnGvx3;
		yPUyyrKFHp4();
	}

	private static Label l4ayyxHlr4B(string P_0, int P_1, int P_2)
	{
		return new Label
		{
			Text = P_0,
			Bounds = new Rectangle(P_1, P_2, 70, 20),
			Font = ClientThemeManager.xkcyEbAWtZs,
			ForeColor = CardColorPalette.FJBybIxeD3I()
		};
	}

	private static TextBox jZSyycQuoWf(int P_0, int P_1, int P_2, string P_3)
	{
		return new TextBox
		{
			Bounds = new Rectangle(P_0, P_1, P_2, 26),
			Text = (P_3 ?? ""),
			Font = ClientThemeManager.xkcyEbAWtZs,
			BorderStyle = BorderStyle.FixedSingle
		};
	}

	private void yPUyyrKFHp4()
	{
		bool flag = LCRyyY97R4y.SelectedIndex == 1;
		bool flag2 = LCRyyY97R4y.SelectedIndex == 2;
		TextBox k9Oyy4AlBmD = K9Oyy4AlBmD;
		Button dUUyyeFsjRO = DUUyyeFsjRO;
		bool flag3 = (ojPyyFJ8yDN.Visible = !flag && !flag2);
		bool visible = (dUUyyeFsjRO.Visible = flag3);
		k9Oyy4AlBmD.Visible = visible;
		TextBox s0ayyiAP2Tv = S0ayyiAP2Tv;
		visible = (A6Lyy7ehd48.Visible = flag);
		s0ayyiAP2Tv.Visible = visible;
	}

	private void XXGyy5vqwjv()
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "选择替换用的文件",
			Filter = "游戏资源 (*.swf;*.png;*.jpg;*.gif;*.webp;*.xml;*.json)|*.swf;*.png;*.jpg;*.jpeg;*.gif;*.webp;*.xml;*.json|所有文件 (*.*)|*.*"
		};
		if (openFileDialog.ShowDialog(this) == DialogResult.OK)
		{
			K9Oyy4AlBmD.Text = openFileDialog.FileName;
		}
	}

	public void C9FyyLXNMVa(MorphRule P_0)
	{
		P_0.Name = dmoyyJLk1ev.Text.Trim();
		P_0.Match = aN9yydsrpgb.Text.Trim();
		P_0.Mode = LCRyyY97R4y.SelectedIndex switch
		{
			1 => "remote", 
			2 => "block", 
			_ => "local", 
		};
		P_0.LocalPath = K9Oyy4AlBmD.Text.Trim();
		P_0.RemoteUrl = S0ayyiAP2Tv.Text.Trim();
		P_0.Enabled = true;
		P_0.Recompile();
	}

	[CompilerGenerated]
	private void SxXyy8dkBVK(object? _, EventArgs P_1)
	{
		yPUyyrKFHp4();
	}

	[CompilerGenerated]
	private void kQqyyOeWlR0(object? _, EventArgs P_1)
	{
		XXGyy5vqwjv();
	}

	[CompilerGenerated]
	private void cakyyDT7L46(object? _, EventArgs P_1)
	{
		if (string.IsNullOrWhiteSpace(aN9yydsrpgb.Text))
		{
			ThemedMessageBox.KxVDa71I1h(this, "匹配串不能为空。", "奶龙微端 · 资源替换", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			base.DialogResult = DialogResult.None;
		}
	}

	static ResourceReplacementRuleForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
