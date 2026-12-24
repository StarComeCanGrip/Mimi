using System;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI;

using MxClient.UI.Layout;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class ChoiceDialogForm : ClientSurfaceForm
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope3_0
	{
		public float zvIH9jpgGf0;
	}

	private ChoiceDialogForm(string P_0, string P_1, MessageBoxButtons P_2)
	{
		Text = P_0;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.Manual;
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9.5f);
		BackColor = Color.White;
		Label label = new Label
		{
			Text = P_1,
			AutoSize = true,
			MaximumSize = new Size(420, 0),
			Left = 20,
			Top = 18
		};
		base.Controls.Add(label);
		int num = label.Bottom + 16;
		int num2 = Math.Max(label.Width, 240);
		if (P_2 == MessageBoxButtons.YesNo)
		{
			Button button = WGSFAfgwxD("是", DialogResult.Yes, true);
			Button button2 = WGSFAfgwxD("否", DialogResult.No, false);
			button.Left = num2 - 84 - 100;
			button2.Left = num2 - 84;
			button.Top = (button2.Top = num);
			base.Controls.Add(button);
			base.Controls.Add(button2);
			base.AcceptButton = button;
			base.CancelButton = button2;
			num += 40;
		}
		else
		{
			Button button3 = WGSFAfgwxD("确定", DialogResult.OK, true);
			button3.Left = num2 - 84;
			button3.Top = num;
			base.Controls.Add(button3);
			base.AcceptButton = button3;
			num += 40;
		}
		base.ClientSize = new Size(num2 + 40, num);
	}

	public static DialogResult YXxFkidD6R(IWin32Window? owner, Rectangle P_1, string P_2, string P_3, (string, DialogResult)[] choices)
	{
		if (choices.Length == 0)
		{
			return DialogResult.Cancel;
		}
		using ChoiceDialogForm sAfQ9iF2910HdJaovOF = new ChoiceDialogForm(P_3, P_2, choices);
		float num2 = UiScaleManager.UMdyFOqwu84(UiScaleManager.j2hyFnuv4WA);
		UiScaleManager.GSPyFdn57jA(sAfQ9iF2910HdJaovOF, num2);
		Rectangle workingArea = Screen.FromRectangle(P_1).WorkingArea;
		sAfQ9iF2910HdJaovOF.EdAFpBxAjh(workingArea.Width, num2);
		sAfQ9iF2910HdJaovOF.BWIFTb48uX(P_1, workingArea);
		DialogResult result;
		if (owner != null)
		{
			result = sAfQ9iF2910HdJaovOF.ShowDialog(owner);
		}
		else
		{
			result = sAfQ9iF2910HdJaovOF.ShowDialog();
		}
		return result;
	}

	private ChoiceDialogForm(string P_0, string P_1, (string, DialogResult)[] choices) : this(P_0, P_1, MessageBoxButtons.OK)
	{
		
		SuspendLayout();
		base.AutoScaleMode = AutoScaleMode.None;
		foreach (Control item in (from Control c in base.Controls
			where c is Button
			select c).ToList())
		{
			base.Controls.Remove(item);
			item.Dispose();
		}
		for (int num2 = 0; num2 < choices.Length; num2++)
		{
			Button button = new Button
			{
				Text = choices[num2].Item1,
				DialogResult = choices[num2].Item2,
				TabIndex = num2,
				FlatStyle = FlatStyle.System
			};
			base.Controls.Add(button);
			if (num2 != 0)
			{
			}
			else
			{
				base.AcceptButton = button;
			}
		}
		base.CancelButton = base.Controls.OfType<Button>().FirstOrDefault(delegate(Button b)
		{
			DialogResult dialogResult = b.DialogResult;
			bool result;
			if (dialogResult != DialogResult.Cancel && dialogResult != DialogResult.No)
			{
				result = false;
			}
			else
			{
				result = true;
			}
			return result;
		});
		ResumeLayout();
	}

	private void EdAFpBxAjh(int P_0, float P_1)
	{
		CallbackScope3_0 _003C_003Ec__DisplayClass3_1 = default(CallbackScope3_0);
		_003C_003Ec__DisplayClass3_1.zvIH9jpgGf0 = P_1;
		Label label = base.Controls.OfType<Label>().Single();
		Button[] array = base.Controls.OfType<Button>().ToArray();
		int num2 = X02F1LXtPV(20, ref _003C_003Ec__DisplayClass3_1);
		int num3 = X02F1LXtPV(8, ref _003C_003Ec__DisplayClass3_1);
		int num4 = Math.Max(1, P_0 - (base.Width - base.ClientSize.Width) - 2 * num2);
		label.MaximumSize = new Size(Math.Min(X02F1LXtPV(420, ref _003C_003Ec__DisplayClass3_1), num4), 0);
		label.Location = new Point(num2, X02F1LXtPV(18, ref _003C_003Ec__DisplayClass3_1));
		Size[] source = array.Select((Button b) => b.GetPreferredSize(Size.Empty)).ToArray();
		int num5 = Math.Min(num4, Math.Max(X02F1LXtPV(96, ref _003C_003Ec__DisplayClass3_1), source.Max((Size s) => s.Width) + X02F1LXtPV(12, ref _003C_003Ec__DisplayClass3_1)));
		int num6 = Math.Max(X02F1LXtPV(28, ref _003C_003Ec__DisplayClass3_1), source.Max((Size s) => s.Height) + X02F1LXtPV(4, ref _003C_003Ec__DisplayClass3_1));
		int num7 = Math.Min(array.Length, Math.Max(1, (num4 + num3) / (num5 + num3)));
		int num8 = Math.Min(num4, Math.Max(label.Width, num7 * (num5 + num3) - num3));
		SuspendLayout();
		int num9 = label.Bottom + X02F1LXtPV(16, ref _003C_003Ec__DisplayClass3_1);
		for (int num10 = 0; num10 * num7 < array.Length; num10++)
		{
			int num11 = num10 * num7;
			int num12 = Math.Min(num7, array.Length - num11);
			int num13 = num12 * (num5 + num3) - num3;
			int num14 = num2 + (num8 - num13) / 2;
			for (int num15 = 0; num15 < num12; num15++)
			{
				array[num11 + num15].SetBounds(num14 + num15 * (num5 + num3), num9, num5, num6);
			}
			num9 += num6 + num3;
		}
		base.ClientSize = new Size(num8 + 2 * num2, num9 + num2 - num3);
		ResumeLayout();
	}

	public static DialogResult aPBFsgHXZV(IWin32Window? owner, Rectangle P_1, string P_2, string P_3, MessageBoxButtons P_4 = MessageBoxButtons.OK)
	{
		using ChoiceDialogForm sAfQ9iF2910HdJaovOF = new ChoiceDialogForm(P_3, P_2, P_4);
		UiScaleManager.GSPyFdn57jA(sAfQ9iF2910HdJaovOF, UiScaleManager.j2hyFnuv4WA);
		Rectangle workingArea = Screen.FromRectangle(P_1).WorkingArea;
		if (sAfQ9iF2910HdJaovOF.Width > workingArea.Width)
		{
			sAfQ9iF2910HdJaovOF.EdAFpBxAjh(workingArea.Width, UiScaleManager.UMdyFOqwu84(UiScaleManager.j2hyFnuv4WA));
		}
		sAfQ9iF2910HdJaovOF.BWIFTb48uX(P_1, workingArea);
		return (owner == null) ? sAfQ9iF2910HdJaovOF.ShowDialog() : sAfQ9iF2910HdJaovOF.ShowDialog(owner);
	}

	private void BWIFTb48uX(Rectangle P_0, Rectangle P_1)
	{
		Size size = base.Size;
		int value = P_0.Left + (P_0.Width - size.Width) / 2;
		int value2 = P_0.Top + (P_0.Height - size.Height) / 2;
		base.Location = new Point(Math.Clamp(value, P_1.Left, Math.Max(P_1.Left, P_1.Right - size.Width)), Math.Clamp(value2, P_1.Top, Math.Max(P_1.Top, P_1.Bottom - size.Height)));
	}

	[CompilerGenerated]
	internal static Button WGSFAfgwxD(string P_0, DialogResult P_1, bool P_2)
	{
		return new Button
		{
			Text = P_0,
			Width = 84,
			Height = 26,
			DialogResult = P_1,
			FlatStyle = (P_2 ? FlatStyle.System : FlatStyle.System)
		};
	}

	[CompilerGenerated]
	internal static int X02F1LXtPV(int P_0, ref CallbackScope3_0 P_1)
	{
		return (int)Math.Round((float)P_0 * P_1.zvIH9jpgGf0);
	}

	static ChoiceDialogForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
