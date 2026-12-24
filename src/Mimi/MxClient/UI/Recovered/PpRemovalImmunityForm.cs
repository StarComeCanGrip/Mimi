using System;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Combat;
using MxClient.UI;

using MxClient.Startup;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class PpRemovalImmunityForm : ClientSurfaceForm
{
	private readonly Func<uint, string>? BuVyu48FkZq;

	private readonly NumericUpDown wILyueLJ3Xi;

	private readonly TextBox B1IyuiTBQ2Z;

	private readonly ListBox zGCyuFsF999;

	private readonly Label SJFyu7FPVLm;

	private readonly CheckBox pv3yun7ynT7;

	public PpRemovalImmunityForm(Func<uint, string>? nameOf)
	{
		wILyueLJ3Xi = new NumericUpDown();
		B1IyuiTBQ2Z = new TextBox();
		zGCyuFsF999 = new ListBox();
		SJFyu7FPVLm = new Label();
		pv3yun7ynT7 = new CheckBox();
		BuVyu48FkZq = nameOf;
		Text = "免删统计 - 奶龙微端";
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.StartPosition = FormStartPosition.CenterParent;
		base.ClientSize = new Size(520, 410);
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		BackColor = Color.FromArgb(247, 247, 247);
		Label label = new Label
		{
			Left = 12,
			Top = 10,
			Width = 496,
			Height = 62,
			Text = "免删名单已对照洛克宝典核定，用于化奶时排除不能汲取的技能 PP。\n可以手动添加或移除条目，恢复名单会还原核定结果。",
			ForeColor = Color.FromArgb(85, 85, 85)
		};
		pv3yun7ynT7.Left = 12;
		pv3yun7ynT7.Top = 78;
		pv3yun7ynT7.Width = 120;
		pv3yun7ynT7.Text = "机器学习";
		pv3yun7ynT7.Checked = ApplicationStartup.GetConfig().IsNonDeletableMl;
		pv3yun7ynT7.CheckedChanged += delegate
		{
			ApplicationStartup.GetConfig().IsNonDeletableMl = pv3yun7ynT7.Checked;
			ApplicationStartup.GetConfig().Save();
			SJFyu7FPVLm.Text = (pv3yun7ynT7.Checked ? "机器学习：已开启" : "机器学习：已关闭");
		};
		Label label2 = new Label
		{
			Left = 12,
			Top = 112,
			Width = 70,
			Text = "技能编号"
		};
		wILyueLJ3Xi.Left = 86;
		wILyueLJ3Xi.Top = 108;
		wILyueLJ3Xi.Width = 90;
		wILyueLJ3Xi.Minimum = 0m;
		wILyueLJ3Xi.Maximum = 65535m;
		B1IyuiTBQ2Z.Left = 190;
		B1IyuiTBQ2Z.Top = 108;
		B1IyuiTBQ2Z.Width = 318;
		B1IyuiTBQ2Z.ReadOnly = true;
		wILyueLJ3Xi.ValueChanged += delegate
		{
			B1IyuiTBQ2Z.Text = BuVyu48FkZq?.Invoke((uint)wILyueLJ3Xi.Value) ?? "";
		};
		zGCyuFsF999.SelectedIndexChanged += delegate
		{
			if (zGCyuFsF999.SelectedItem is string text)
			{
				int num3 = text.IndexOf(']');
				if (num3 > 1 && int.TryParse(text.AsSpan(1, num3 - 1), out var result) && result > 0)
				{
					wILyueLJ3Xi.Value = result;
				}
			}
		};
		Button button = new Button
		{
			Left = 12,
			Top = 142,
			Width = 90,
			Height = 26,
			Text = "添加"
		};
		Button button2 = new Button
		{
			Left = 110,
			Top = 142,
			Width = 90,
			Height = 26,
			Text = "移除"
		};
		button.Click += delegate
		{
			int num3 = (int)wILyueLJ3Xi.Value;
			if (num3 > 0)
			{
				if (!NonDeletableStore.Contains(num3))
				{
					if (NonDeletableStore.Add(num3))
					{
						ajwyuop7ZLc("已添加 " + num3);
					}
					else
					{
						SJFyu7FPVLm.Text = $"添加失败：[{num3}] 无效（需 1~65535）";
					}
				}
				else
				{
					SJFyu7FPVLm.Text = $"[{num3}] 已在库中，不用重复添加";
				}
			}
			else
			{
				SJFyu7FPVLm.Text = "请先输入技能编号（0 不是有效编号）";
			}
		};
		button2.Click += delegate
		{
			if (!NonDeletableStore.Remove((int)wILyueLJ3Xi.Value))
			{
				SJFyu7FPVLm.Text = "移除失败：编号不在库中";
			}
			else
			{
				ajwyuop7ZLc("已移除 " + wILyueLJ3Xi.Value);
			}
		};
		zGCyuFsF999.Left = 12;
		zGCyuFsF999.Top = 176;
		zGCyuFsF999.Width = 496;
		zGCyuFsF999.Height = 160;
		zGCyuFsF999.IntegralHeight = false;
		Button button3 = new Button
		{
			Left = 12,
			Top = 346,
			Width = 110,
			Height = 26,
			Text = "载入 .key"
		};
		button3.Click += delegate
		{
			using OpenFileDialog openFileDialog = new OpenFileDialog
			{
				Filter = "明曦密钥 (*.key)|*.key|JSON (*.json)|*.json|所有文件 (*.*)|*.*"
			};
			if (openFileDialog.ShowDialog(this) == DialogResult.OK)
			{
				string message;
				bool flag = NonDeletableStore.LoadKey(openFileDialog.FileName, out message);
				ajwyuop7ZLc((flag ? "载入成功：" : "载入失败：") + message);
				if (flag && wILyueLJ3Xi.Value <= 0m)
				{
					wILyueLJ3Xi.Value = NonDeletableStore.All.FirstOrDefault();
				}
			}
		};
		Button button4 = new Button
		{
			Left = 232,
			Top = 346,
			Width = 110,
			Height = 26,
			Text = "恢复核定名单"
		};
		button4.Click += delegate
		{
			int value = NonDeletableStore.LoadFromCatalog(GameData.Current);
			ajwyuop7ZLc($"已恢复 {value} 条核定记录");
		};
		Button button5 = new Button
		{
			Left = 130,
			Top = 346,
			Width = 90,
			Height = 26,
			Text = "保存"
		};
		button5.Click += delegate
		{
			QLJyuMRWraR();
			SJFyu7FPVLm.Text = "已保存到 " + PJWyudr2JSK();
		};
		Button button6 = new Button
		{
			Left = 418,
			Top = 346,
			Width = 90,
			Height = 26,
			Text = "关闭"
		};
		button6.Click += delegate
		{
			Close();
		};
		SJFyu7FPVLm.Left = 12;
		SJFyu7FPVLm.Top = 380;
		SJFyu7FPVLm.Width = 496;
		SJFyu7FPVLm.Height = 20;
		SJFyu7FPVLm.ForeColor = Color.FromArgb(85, 85, 85);
		base.Controls.AddRange(new Control[13]
		{
			label, pv3yun7ynT7, label2, wILyueLJ3Xi, B1IyuiTBQ2Z, button, button2, zGCyuFsF999, button3, button4,
			button5, button6, SJFyu7FPVLm
		});
		pp6yuSKEKc2();
		wILyueLJ3Xi.Value = NonDeletableStore.All.FirstOrDefault();
		B1IyuiTBQ2Z.Text = BuVyu48FkZq?.Invoke((uint)wILyueLJ3Xi.Value) ?? "";
	}

	[SpecialName]
	private static string PJWyudr2JSK()
	{
		return AppConfig.OwnPath("non_deletable.json", seedFromMingxi: true);
	}

	private void ajwyuop7ZLc(string P_0)
	{
		QLJyuMRWraR();
		pp6yuSKEKc2();
		SJFyu7FPVLm.Text = P_0 + " · 当前 " + NonDeletableStore.All.Count + " 条";
	}

	private static void QLJyuMRWraR()
	{
		try
		{
			NonDeletableStore.SaveJson(PJWyudr2JSK());
		}
		catch
		{
		}
	}

	private void pp6yuSKEKc2()
	{
		zGCyuFsF999.BeginUpdate();
		zGCyuFsF999.Items.Clear();
		foreach (ushort item in NonDeletableStore.All.OrderBy((ushort x) => x))
		{
			string value = BuVyu48FkZq?.Invoke(item) ?? "";
			zGCyuFsF999.Items.Add($"[{item}] {value}");
		}
		zGCyuFsF999.EndUpdate();
		SJFyu7FPVLm.Text = "当前免删库：" + NonDeletableStore.All.Count + " 条";
	}

	[CompilerGenerated]
	private void TWTyuxdkeVf(object? _, EventArgs P_1)
	{
		ApplicationStartup.GetConfig().IsNonDeletableMl = pv3yun7ynT7.Checked;
		ApplicationStartup.GetConfig().Save();
		SJFyu7FPVLm.Text = (pv3yun7ynT7.Checked ? "机器学习：已开启" : "机器学习：已关闭");
	}

	[CompilerGenerated]
	private void Ck6yucUiQk8(object? _, EventArgs P_1)
	{
		B1IyuiTBQ2Z.Text = BuVyu48FkZq?.Invoke((uint)wILyueLJ3Xi.Value) ?? "";
	}

	[CompilerGenerated]
	private void EIRyurgt4tt(object? _, EventArgs P_1)
	{
		if (zGCyuFsF999.SelectedItem is string text)
		{
			int num2 = text.IndexOf(']');
			if (num2 > 1 && int.TryParse(text.AsSpan(1, num2 - 1), out var result) && result > 0)
			{
				wILyueLJ3Xi.Value = result;
			}
		}
	}

	[CompilerGenerated]
	private void QU3yu5civo6(object? _, EventArgs P_1)
	{
		int num2 = (int)wILyueLJ3Xi.Value;
		if (num2 > 0)
		{
			if (!NonDeletableStore.Contains(num2))
			{
				if (NonDeletableStore.Add(num2))
				{
					ajwyuop7ZLc("已添加 " + num2);
					return;
				}
				SJFyu7FPVLm.Text = $"添加失败：[{num2}] 无效（需 1~65535）";
			}
			else
			{
				SJFyu7FPVLm.Text = $"[{num2}] 已在库中，不用重复添加";
			}
		}
		else
		{
			SJFyu7FPVLm.Text = "请先输入技能编号（0 不是有效编号）";
		}
	}

	[CompilerGenerated]
	private void UnNyuLtDMp0(object? _, EventArgs P_1)
	{
		if (!NonDeletableStore.Remove((int)wILyueLJ3Xi.Value))
		{
			SJFyu7FPVLm.Text = "移除失败：编号不在库中";
		}
		else
		{
			ajwyuop7ZLc("已移除 " + wILyueLJ3Xi.Value);
		}
	}

	[CompilerGenerated]
	private void To8yu8UQqKd(object? _, EventArgs P_1)
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "明曦密钥 (*.key)|*.key|JSON (*.json)|*.json|所有文件 (*.*)|*.*"
		};
		if (openFileDialog.ShowDialog(this) == DialogResult.OK)
		{
			string message;
			bool flag = NonDeletableStore.LoadKey(openFileDialog.FileName, out message);
			ajwyuop7ZLc((flag ? "载入成功：" : "载入失败：") + message);
			if (flag && wILyueLJ3Xi.Value <= 0m)
			{
				wILyueLJ3Xi.Value = NonDeletableStore.All.FirstOrDefault();
			}
		}
	}

	[CompilerGenerated]
	private void UU8yuOcb0OZ(object? _, EventArgs P_1)
	{
		int value = NonDeletableStore.LoadFromCatalog(GameData.Current);
		ajwyuop7ZLc($"已恢复 {value} 条核定记录");
	}

	[CompilerGenerated]
	private void pdUyuDtuGIX(object? _, EventArgs P_1)
	{
		QLJyuMRWraR();
		SJFyu7FPVLm.Text = "已保存到 " + PJWyudr2JSK();
	}

	[CompilerGenerated]
	private void zyByuJbS3j5(object? _, EventArgs P_1)
	{
		Close();
	}

	static PpRemovalImmunityForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
