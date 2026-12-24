using System.Diagnostics;
using System.Runtime.InteropServices;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Controls;
using MxClient.Core.Net;
using MxClient.UI;


using MxClient.UI.Recovered;


using MxClient.UI.Theming;



namespace MxClient.UI.Recovered;

internal sealed class DirectoryReplacementForm : ClientSurfaceForm
{
	[CompilerGenerated]
	private sealed class CallbackScope11_0
	{
		public string J3e0LlpcaWL;

		public CallbackScope11_0()
		{
		}

		static CallbackScope11_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope11_1
	{
		public string q4k0LWbdWhd;

		public CallbackScope11_0 vwy0LqB3WWZ;

		public CallbackScope11_1()
		{
		}

		static CallbackScope11_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly TextBox SXHz7MkgcM;

	private readonly ComboBox FdMznUldqq;

	private readonly ListView JKozaC8yPu;

	private readonly Label jsfz3rRgjI;

	private readonly List<(string, string)> nTDzVrmu8Q;

	[CompilerGenerated]
	private readonly List<MorphRule> M42zlC9ITC;

	private static readonly (string, string)[] UYJzI8ukJ9;

	[SpecialName]
	[CompilerGenerated]
	public List<MorphRule> llvziZ3H1g()
	{
		return M42zlC9ITC;
	}

	public DirectoryReplacementForm()
	{
		nTDzVrmu8Q = new List<(string, string)>();
		M42zlC9ITC = new List<MorphRule>();
		Text = "奶龙微端 · 批量目录替换";
		base.StartPosition = FormStartPosition.CenterParent;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.AutoScaleMode = AutoScaleMode.None;
		base.ShowInTaskbar = false;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ClientSize = new Size(820, 520);
		Font = ClientThemeManager.xkcyEbAWtZs;
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		ForeColor = CardColorPalette.WmrybVUOOT4();
		Control.ControlCollection controls = base.Controls;
		SectionHeaderPanel eXK2dDyb2xPhTPtRpudH = new SectionHeaderPanel();
		eXK2dDyb2xPhTPtRpudH.Bounds = new Rectangle(0, 0, 820, 74);
		eXK2dDyb2xPhTPtRpudH.Title = "批量目录替换";
		eXK2dDyb2xPhTPtRpudH.gG0ybTloPek("选文件夹 → 按文件名匹配游戏资源 → 一次生成多条规则");
		controls.Add(eXK2dDyb2xPhTPtRpudH);
		SeparatorPanel qMyGmdybz0Thu8GXodsS = new SeparatorPanel
		{
			Bounds = new Rectangle(16, 84, 788, 330),
			BackColor = ClientThemeManager.XH1y0BxwOkV
		};
		qMyGmdybz0Thu8GXodsS.Controls.Add(new Label
		{
			Text = "文件夹",
			Bounds = new Rectangle(18, 20, 60, 20),
			Font = ClientThemeManager.xkcyEbAWtZs,
			ForeColor = CardColorPalette.FJBybIxeD3I()
		});
		SXHz7MkgcM = new TextBox
		{
			Bounds = new Rectangle(84, 17, 560, 26),
			Font = ClientThemeManager.xkcyEbAWtZs,
			BorderStyle = BorderStyle.FixedSingle,
			ReadOnly = true
		};
		qMyGmdybz0Thu8GXodsS.Controls.Add(SXHz7MkgcM);
		ThemedActionButton pwRk4syyHgMm4AkCnGvx = new ThemedActionButton
		{
			Text = "选择…",
			Kind = ActionButtonKind.Secondary,
			Bounds = new Rectangle(652, 16, 118, 28),
			Font = ClientThemeManager.xkcyEbAWtZs
		};
		pwRk4syyHgMm4AkCnGvx.Click += delegate
		{
			PGKzJ8thAI();
		};
		qMyGmdybz0Thu8GXodsS.Controls.Add(pwRk4syyHgMm4AkCnGvx);
		qMyGmdybz0Thu8GXodsS.Controls.Add(new Label
		{
			Text = "范围",
			Bounds = new Rectangle(18, 58, 60, 20),
			Font = ClientThemeManager.xkcyEbAWtZs,
			ForeColor = CardColorPalette.FJBybIxeD3I()
		});
		FdMznUldqq = new ComboBox
		{
			Bounds = new Rectangle(84, 55, 686, 24),
			DropDownStyle = ComboBoxStyle.DropDownList,
			Font = ClientThemeManager.xkcyEbAWtZs
		};
		(string, string)[] uYJzI8ukJ = UYJzI8ukJ9;
		for (int num2 = 0; num2 < uYJzI8ukJ.Length; num2++)
		{
			(string, string) tuple = uYJzI8ukJ[num2];
			FdMznUldqq.Items.Add(tuple.Item1);
		}
		FdMznUldqq.SelectedIndex = 0;
		FdMznUldqq.SelectedIndexChanged += delegate
		{
			UnazdOu7fn();
		};
		qMyGmdybz0Thu8GXodsS.Controls.Add(FdMznUldqq);
		JKozaC8yPu = new ListView
		{
			Bounds = new Rectangle(18, 92, 752, 224),
			View = View.Details,
			FullRowSelect = true,
			Font = ClientThemeManager.xkcyEbAWtZs,
			BorderStyle = BorderStyle.None,
			HeaderStyle = ColumnHeaderStyle.Nonclickable,
			BackColor = CardColorPalette.Card
		};
		JKozaC8yPu.Columns.Add("本地文件", 260);
		JKozaC8yPu.Columns.Add("匹配到的资源路径", 470);
		qMyGmdybz0Thu8GXodsS.Controls.Add(JKozaC8yPu);
		jsfz3rRgjI = new Label
		{
			Bounds = new Rectangle(18, 424, 786, 20),
			Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8f),
			ForeColor = CardColorPalette.FJBybIxeD3I(),
			Text = "文件名要和游戏里的资源名一致（例如 3432-.swf、5004_swf）。"
		};
		ThemedActionButton pwRk4syyHgMm4AkCnGvx2 = new ThemedActionButton
		{
			Text = "生成规则",
			Kind = ActionButtonKind.Primary,
			Bounds = new Rectangle(580, 452, 108, 30),
			Font = ClientThemeManager.xkcyEbAWtZs,
			DialogResult = DialogResult.OK
		};
		ThemedActionButton pwRk4syyHgMm4AkCnGvx3 = new ThemedActionButton
		{
			Text = "取消",
			Kind = ActionButtonKind.Quiet,
			Bounds = new Rectangle(696, 452, 88, 30),
			Font = ClientThemeManager.xkcyEbAWtZs,
			DialogResult = DialogResult.Cancel
		};
		pwRk4syyHgMm4AkCnGvx2.Click += delegate
		{
			Build();
		};
		base.Controls.AddRange(new Control[4] { qMyGmdybz0Thu8GXodsS, jsfz3rRgjI, pwRk4syyHgMm4AkCnGvx2, pwRk4syyHgMm4AkCnGvx3 });
		base.AcceptButton = pwRk4syyHgMm4AkCnGvx2;
		base.CancelButton = pwRk4syyHgMm4AkCnGvx3;
	}

	private void PGKzJ8thAI()
	{
		using FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog
		{
			Description = "选择替换文件所在文件夹"
		};
		if (folderBrowserDialog.ShowDialog(this) == DialogResult.OK)
		{
			SXHz7MkgcM.Text = folderBrowserDialog.SelectedPath;
			UnazdOu7fn();
		}
	}

	private void UnazdOu7fn()
	{
		nTDzVrmu8Q.Clear();
		JKozaC8yPu.BeginUpdate();
		JKozaC8yPu.Items.Clear();
		if (Directory.Exists(SXHz7MkgcM.Text))
		{
			CallbackScope11_0 _003C_003Ec__DisplayClass11_2 = new CallbackScope11_0();
			if (VerConfig.AllPaths.Count == 0)
			{
				try
				{
					Task.Run([AsyncStateMachine(typeof(EnsureVersionConfigAsyncStateMachine))] () =>
					{
						EnsureVersionConfigAsyncStateMachine stateMachine = default(EnsureVersionConfigAsyncStateMachine);
						stateMachine.RjqK5zSv0HK = AsyncTaskMethodBuilder<bool>.Create();
						stateMachine.kuMK5fA66Un = -1;
						stateMachine.RjqK5zSv0HK.Start(ref stateMachine);
						return stateMachine.RjqK5zSv0HK.Task;
					}).GetAwaiter().GetResult();
				}
				catch
				{
				}
			}
			_003C_003Ec__DisplayClass11_2.J3e0LlpcaWL = UYJzI8ukJ9[Math.Clamp(FdMznUldqq.SelectedIndex, 0, UYJzI8ukJ9.Length - 1)].Item2;
			IReadOnlyList<string> allPaths = VerConfig.AllPaths;
			foreach (string item in Directory.EnumerateFiles(SXHz7MkgcM.Text, "*", SearchOption.AllDirectories))
			{
				CallbackScope11_1 CS_0024_003C_003E8__locals6 = new CallbackScope11_1();
				CS_0024_003C_003E8__locals6.vwy0LqB3WWZ = _003C_003Ec__DisplayClass11_2;
				CS_0024_003C_003E8__locals6.q4k0LWbdWhd = Path.GetFileName(item);
				string text = allPaths.FirstOrDefault(delegate(string p)
				{
					return string.Equals(Path.GetFileName(p), CS_0024_003C_003E8__locals6.q4k0LWbdWhd, StringComparison.OrdinalIgnoreCase) && (CS_0024_003C_003E8__locals6.vwy0LqB3WWZ.J3e0LlpcaWL.Length == 0 || p.StartsWith(CS_0024_003C_003E8__locals6.vwy0LqB3WWZ.J3e0LlpcaWL.TrimStart('/'), StringComparison.OrdinalIgnoreCase));
				});
				ListViewItem listViewItem = new ListViewItem(new string[2]
				{
					CS_0024_003C_003E8__locals6.q4k0LWbdWhd,
					(text == null) ? "（资源表里没有同名文件）" : ("/" + text)
				})
				{
					Tag = item
				};
				if (text != null)
				{
				}
				else
				{
					listViewItem.ForeColor = CardColorPalette.LAnybQ9GVuU();
				}
				JKozaC8yPu.Items.Add(listViewItem);
				if (text != null)
				{
					nTDzVrmu8Q.Add((item, "/" + text));
				}
			}
		}
		JKozaC8yPu.EndUpdate();
		jsfz3rRgjI.Text = $"可生成 {nTDzVrmu8Q.Count} 条规则（未匹配到的行是红字，不会生成）。";
	}

	private void Build()
	{
		llvziZ3H1g().Clear();
		foreach (var (text, match) in nTDzVrmu8Q)
		{
			llvziZ3H1g().Add(new MorphRule
			{
				Id = "rule-" + Guid.NewGuid().ToString("N").Substring(0, 10),
				Name = Path.GetFileName(text),
				Enabled = true,
				Match = match,
				Mode = "local",
				LocalPath = text
			});
		}
		if (llvziZ3H1g().Count == 0)
		{
			ThemedMessageBox.KxVDa71I1h(this, "没有可生成的规则：先把文件名改成和游戏资源一致。", "奶龙微端 · 批量目录替换", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			base.DialogResult = DialogResult.None;
		}
	}

	static DirectoryReplacementForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		UYJzI8ukJ9 = new(string, string)[6]
		{
			("全部资源（按文件名自动匹配）", ""),
			("宠物战斗模型 res/combat/spirits/", "/res/combat/spirits/"),
			("宠物形象 res/spirit/", "/res/spirit/"),
			("宠物图标 res/combat/icons/", "/res/combat/icons/"),
			("技能特效 res/combat/effects/", "/res/combat/effects/"),
			("场景 res/scene/", "/res/scene/")
		};
	}

	[CompilerGenerated]
	private void r9GzYsEUxi(object? _, EventArgs P_1)
	{
		PGKzJ8thAI();
	}

	[CompilerGenerated]
	private void aElz4IutB5(object? _, EventArgs P_1)
	{
		UnazdOu7fn();
	}

	[CompilerGenerated]
	private void ASczeFcnEb(object? _, EventArgs P_1)
	{
		Build();
	}


[StructLayout(LayoutKind.Auto)]
private struct EnsureVersionConfigAsyncStateMachine : IAsyncStateMachine
{
	public int kuMK5fA66Un;

	public AsyncTaskMethodBuilder<bool> RjqK5zSv0HK;

	private TaskAwaiter<bool> S92KLbDO5jK;

	private void MoveNext()
	{
		int num;
		num = kuMK5fA66Un;
		bool result;
		try
		{
			TaskAwaiter<bool> awaiter;
			if (num == 0)
			{
				awaiter = S92KLbDO5jK;
				S92KLbDO5jK = default(TaskAwaiter<bool>);
				kuMK5fA66Un = -1;
			}
			else
			{
				awaiter = VerConfig.EnsureAsync().GetAwaiter();
				if (!awaiter.IsCompleted)
				{
					kuMK5fA66Un = 0;
					S92KLbDO5jK = awaiter;
					RjqK5zSv0HK.AwaitUnsafeOnCompleted(ref awaiter, ref this);
					return;
				}
			}
			result = awaiter.GetResult();
		}
		catch (Exception exception)
		{
			kuMK5fA66Un = -2;
			RjqK5zSv0HK.SetException(exception);
			return;
		}
		kuMK5fA66Un = -2;
		RjqK5zSv0HK.SetResult(result);
	}

	void IAsyncStateMachine.MoveNext()
	{
		//ILSpy generated this explicit interface implementation from .override directive in MoveNext
		this.MoveNext();
	}

	[DebuggerHidden]
	private void SetStateMachine(IAsyncStateMachine P_0)
	{
		RjqK5zSv0HK.SetStateMachine(P_0);
	}

	void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine P_0)
	{
		//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
		this.SetStateMachine(P_0);
	}

	static EnsureVersionConfigAsyncStateMachine()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

}
