using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Controls;
using MxClient.Core.Net;
using MxClient.UI;


using MxClient.UI.Recovered;


using MxClient.UI.Theming;



namespace MxClient.UI.Recovered;

internal sealed class PetResourceReplacementForm : ClientSurfaceForm
{
	[CompilerGenerated]
	private sealed class CallbackScope7_0
	{
		public int KJn0LBT0syn;

		public PetResourceReplacementForm sWJ0LjldOT3;

		public CallbackScope7_0()
		{
		}

		static CallbackScope7_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly (string, string, string)[] aiXzU1w4jk;

	private readonly TextBox xVgzmjcThM;

	private readonly TextBox[] Gk8zt0Hs4T;

	private readonly Label RhDzwA9r5B;

	[CompilerGenerated]
	private readonly List<MorphRule> MJMzCnjc68;

	[SpecialName]
	[CompilerGenerated]
	public List<MorphRule> K2czjxsGV8()
	{
		return MJMzCnjc68;
	}

	public PetResourceReplacementForm()
	{
		Gk8zt0Hs4T = new TextBox[aiXzU1w4jk.Length];
		MJMzCnjc68 = new List<MorphRule>();
		Text = "奶龙微端 · 整只宠物替换";
		base.StartPosition = FormStartPosition.CenterParent;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.AutoScaleMode = AutoScaleMode.None;
		base.ShowInTaskbar = false;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ClientSize = new Size(660, 372);
		Font = ClientThemeManager.xkcyEbAWtZs;
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		ForeColor = CardColorPalette.WmrybVUOOT4();
		Control.ControlCollection controls = base.Controls;
		SectionHeaderPanel eXK2dDyb2xPhTPtRpudH = new SectionHeaderPanel();
		eXK2dDyb2xPhTPtRpudH.Bounds = new Rectangle(0, 0, 660, 74);
		eXK2dDyb2xPhTPtRpudH.Title = "整只宠物替换";
		eXK2dDyb2xPhTPtRpudH.gG0ybTloPek("填宠物编号，挑要换的文件；留空的那项保持原样");
		controls.Add(eXK2dDyb2xPhTPtRpudH);
		SeparatorPanel qMyGmdybz0Thu8GXodsS = new SeparatorPanel
		{
			Bounds = new Rectangle(16, 84, 628, 216),
			BackColor = ClientThemeManager.XH1y0BxwOkV
		};
		qMyGmdybz0Thu8GXodsS.Controls.Add(new Label
		{
			Text = "宠物编号",
			Bounds = new Rectangle(18, 20, 78, 20),
			Font = ClientThemeManager.xkcyEbAWtZs,
			ForeColor = CardColorPalette.FJBybIxeD3I()
		});
		xVgzmjcThM = new TextBox
		{
			Bounds = new Rectangle(104, 17, 140, 26),
			Font = ClientThemeManager.xkcyEbAWtZs,
			BorderStyle = BorderStyle.FixedSingle
		};
		xVgzmjcThM.PlaceholderText = "例如 3432";
		qMyGmdybz0Thu8GXodsS.Controls.Add(xVgzmjcThM);
		for (int i = 0; i < aiXzU1w4jk.Length; i++)
		{
			CallbackScope7_0 CS_0024_003C_003E8__locals4 = new CallbackScope7_0();
			CS_0024_003C_003E8__locals4.sWJ0LjldOT3 = this;
			int num2 = 56 + i * 38;
			qMyGmdybz0Thu8GXodsS.Controls.Add(new Label
			{
				Text = aiXzU1w4jk[i].Item1,
				Bounds = new Rectangle(18, num2 + 4, 78, 20),
				Font = ClientThemeManager.xkcyEbAWtZs,
				ForeColor = CardColorPalette.FJBybIxeD3I()
			});
			TextBox textBox = new TextBox
			{
				Bounds = new Rectangle(104, num2, 420, 26),
				Font = ClientThemeManager.xkcyEbAWtZs,
				BorderStyle = BorderStyle.FixedSingle
			};
			Gk8zt0Hs4T[i] = textBox;
			qMyGmdybz0Thu8GXodsS.Controls.Add(textBox);
			ThemedActionButton pwRk4syyHgMm4AkCnGvx = new ThemedActionButton
			{
				Text = "选择…",
				Kind = ActionButtonKind.Secondary,
				Bounds = new Rectangle(534, num2 - 1, 78, 26),
				Font = ClientThemeManager.xkcyEbAWtZs
			};
			CS_0024_003C_003E8__locals4.KJn0LBT0syn = i;
			pwRk4syyHgMm4AkCnGvx.Click += delegate
			{
				CS_0024_003C_003E8__locals4.sWJ0LjldOT3.cOWzvWfEZV(CS_0024_003C_003E8__locals4.KJn0LBT0syn);
			};
			qMyGmdybz0Thu8GXodsS.Controls.Add(pwRk4syyHgMm4AkCnGvx);
		}
		RhDzwA9r5B = new Label
		{
			Bounds = new Rectangle(18, 312, 624, 20),
			Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8f),
			ForeColor = CardColorPalette.FJBybIxeD3I(),
			Text = "保存后会追加到规则列表，再点主窗口的「保存并应用」写入缓存。"
		};
		ThemedActionButton pwRk4syyHgMm4AkCnGvx2 = new ThemedActionButton
		{
			Text = "生成规则",
			Kind = ActionButtonKind.Primary,
			Bounds = new Rectangle(452, 330, 96, 30),
			Font = ClientThemeManager.xkcyEbAWtZs,
			DialogResult = DialogResult.OK
		};
		ThemedActionButton pwRk4syyHgMm4AkCnGvx3 = new ThemedActionButton
		{
			Text = "取消",
			Kind = ActionButtonKind.Quiet,
			Bounds = new Rectangle(556, 330, 88, 30),
			Font = ClientThemeManager.xkcyEbAWtZs,
			DialogResult = DialogResult.Cancel
		};
		pwRk4syyHgMm4AkCnGvx2.Click += delegate
		{
			Build();
		};
		base.Controls.AddRange(new Control[4] { qMyGmdybz0Thu8GXodsS, RhDzwA9r5B, pwRk4syyHgMm4AkCnGvx2, pwRk4syyHgMm4AkCnGvx3 });
		base.AcceptButton = pwRk4syyHgMm4AkCnGvx2;
		base.CancelButton = pwRk4syyHgMm4AkCnGvx3;
	}

	private void cOWzvWfEZV(int P_0)
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "选择替换用的文件（" + aiXzU1w4jk[P_0].Item1 + "）",
			Filter = ((P_0 == 3) ? "图片 (*.png;*.jpg)|*.png;*.jpg|所有文件 (*.*)|*.*" : "动画 (*.swf)|*.swf|所有文件 (*.*)|*.*")
		};
		if (openFileDialog.ShowDialog(this) == DialogResult.OK)
		{
			Gk8zt0Hs4T[P_0].Text = openFileDialog.FileName;
		}
	}

	private void Build()
	{
		K2czjxsGV8().Clear();
		string text = xVgzmjcThM.Text.Trim();
		if (text.Length != 0)
		{
			int i = 0;
			for (; i < aiXzU1w4jk.Length; i++)
			{
				string text2 = Gk8zt0Hs4T[i].Text.Trim();
				if (text2.Length != 0 && File.Exists(text2))
				{
					K2czjxsGV8().Add(new MorphRule
					{
						Id = "rule-" + Guid.NewGuid().ToString("N").Substring(0, 10),
						Name = aiXzU1w4jk[i].Item1 + " " + text,
						Enabled = true,
						Match = string.Format(aiXzU1w4jk[i].Item3, text),
						Mode = "local",
						LocalPath = text2
					});
				}
			}
			if (K2czjxsGV8().Count == 0)
			{
				ThemedMessageBox.KxVDa71I1h(this, "至少选一个文件。", "奶龙微端 · 整只宠物替换", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
				base.DialogResult = DialogResult.None;
			}
		}
		else
		{
			ThemedMessageBox.KxVDa71I1h(this, "先填宠物编号。", "奶龙微端 · 整只宠物替换", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			base.DialogResult = DialogResult.None;
		}
	}

	static PetResourceReplacementForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		aiXzU1w4jk = new(string, string, string)[4]
		{
			("战斗模型", "swf", "/res/combat/spirits/{0}-.swf"),
			("背包形象", "swf", "/res/spirit/{0}-.swf"),
			("出场预览", "swf", "/res/combat/previews/{0}-idle.swf"),
			("界面图标", "png", "/res/combat/icons/{0}-.png")
		};
	}

	[CompilerGenerated]
	private void cHSzBVmOgV(object? _, EventArgs P_1)
	{
		Build();
	}
}
