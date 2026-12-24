using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal static class ThemedMessageBox
{
	private sealed class MessageDialogForm : ClientSurfaceForm
	{
		[CompilerGenerated]
		private sealed class CallbackScope4_0
		{
			public Bitmap ASCKM4T04Ti;

			static CallbackScope4_0()
			{
				MainObfuscationRuntime.y9vKDXS2hFZ();
			}
		}

		private readonly MessageBoxButtons T3tHNaTppxB;

		private readonly Button tOeHN3sUcQI;

		private readonly string Um9HNV8E1tU;

		private readonly string PGFHNldpFkD;

		public MessageDialogForm(string P_0, string P_1, MessageBoxButtons P_2, MessageBoxIcon P_3, int P_4)
		{
			T3tHNaTppxB = P_2;
			Um9HNV8E1tU = P_0;
			Text = P_1;
			Font = ClientThemeManager.xkcyEbAWtZs;
			base.AutoScaleMode = AutoScaleMode.None;
			base.FormBorderStyle = FormBorderStyle.FixedDialog;
			base.StartPosition = FormStartPosition.CenterParent;
			base.ShowInTaskbar = false;
			base.MinimizeBox = (base.MaximizeBox = false);
			base.ControlBox = P_2 != MessageBoxButtons.YesNo;
			BackColor = ClientSkinPalette.Background;
			ForeColor = ClientSkinPalette.Text;
			Size size = DpiTextMetrics.Q4HyMEc4rjB(P_0, Font, new Size(512, int.MaxValue), TextFormatFlags.NoPrefix | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
			int num = Math.Clamp(size.Width + 88, 350, 600);
			int num2 = Math.Clamp(size.Height + 40, 90, 380);
			BufferedPanel bufferedPanel = new BufferedPanel
			{
				Bounds = new Rectangle(14, 14, num - 28, num2),
				AutoScroll = true,
				BackColor = ClientSkinPalette.Card
			};
			Label value = new Label
			{
				Text = P_0,
				AutoSize = true,
				MaximumSize = new Size(num - 108, 0),
				Location = new Point(54, 14),
				UseMnemonic = false
			};
			bufferedPanel.Controls.Add(value);
			Icon icon;
			if (P_3 <= MessageBoxIcon.Question)
			{
				if (P_3 != MessageBoxIcon.Hand)
				{
					if (P_3 != MessageBoxIcon.Question)
					{
						goto IL_045e;
					}
					icon = SystemIcons.Question;
				}
				else
				{
					icon = SystemIcons.Error;
				}
			}
			else if (P_3 != MessageBoxIcon.Exclamation)
			{
				if (P_3 != MessageBoxIcon.Asterisk)
				{
					goto IL_045e;
				}
				icon = SystemIcons.Information;
			}
			else
			{
				icon = SystemIcons.Warning;
			}
			goto IL_01c0;
			IL_01c0:
			Icon icon2 = icon;
			if (icon2 != null)
			{
				CallbackScope4_0 CS_0024_003C_003E8__locals3 = new CallbackScope4_0();
				CS_0024_003C_003E8__locals3.ASCKM4T04Ti = icon2.ToBitmap();
				PictureBox pictureBox = new PictureBox
				{
					Image = CS_0024_003C_003E8__locals3.ASCKM4T04Ti,
					Bounds = new Rectangle(14, 16, 28, 28),
					SizeMode = PictureBoxSizeMode.Zoom
				};
				pictureBox.Disposed += delegate
				{
					CS_0024_003C_003E8__locals3.ASCKM4T04Ti.Dispose();
				};
				bufferedPanel.Controls.Add(pictureBox);
			}
			base.Controls.Add(bufferedPanel);
			(string, DialogResult)[] array = P_2 switch
			{
				MessageBoxButtons.YesNo => new(string, DialogResult)[2]
				{
					("是(&Y)", DialogResult.Yes),
					("否(&N)", DialogResult.No)
				}, 
				MessageBoxButtons.OKCancel => new(string, DialogResult)[2]
				{
					("确定", DialogResult.OK),
					("取消", DialogResult.Cancel)
				}, 
				_ => new(string, DialogResult)[1] { ("确定", DialogResult.OK) }, 
			};
			PGFHNldpFkD = "---------------------------\r\n" + P_1 + "\r\n---------------------------\r\n" + Um9HNV8E1tU + "\r\n---------------------------\r\n" + string.Join("   ", array.Select(((string Text, DialogResult Result) x) => x.Text.Replace("&", ""))) + "\r\n---------------------------";
			List<Button> list = new List<Button>();
			for (int num3 = 0; num3 < array.Length; num3++)
			{
				(string, DialogResult) tuple = array[num3];
				Button button = new Button
				{
					Text = tuple.Item1,
					DialogResult = tuple.Item2,
					FlatStyle = FlatStyle.Flat,
					Bounds = new Rectangle(num - 14 - (array.Length - num3) * 92, num2 + 26, 84, 30),
					TabIndex = num3,
					BackColor = ClientSkinPalette.Card,
					ForeColor = ClientSkinPalette.Text
				};
				list.Add(button);
				base.Controls.Add(button);
				if (tuple.Item2 == DialogResult.Cancel || P_2 == MessageBoxButtons.OK)
				{
					base.CancelButton = button;
				}
			}
			tOeHN3sUcQI = list[P_4];
			base.AcceptButton = tOeHN3sUcQI;
			base.ActiveControl = tOeHN3sUcQI;
			base.ClientSize = new Size(num, num2 + 70);
			return;
			IL_045e:
			icon = null;
			goto IL_01c0;
		}

		protected override bool ProcessCmdKey(ref Message P_0, Keys P_1)
		{
			if (P_1 == (Keys.C | Keys.Control))
			{
				try
				{
					Clipboard.SetText(PGFHNldpFkD);
				}
				catch
				{
				}
				return true;
			}
			return base.ProcessCmdKey(ref P_0, P_1);
		}

		protected override bool ProcessDialogKey(Keys P_0)
		{
			Keys keys = P_0 & Keys.KeyCode;
			Keys keys2 = P_0 & Keys.Modifiers;
			bool flag = T3tHNaTppxB == MessageBoxButtons.YesNo && (keys2 & ~(Keys.Shift | Keys.Alt)) == 0;
			if (flag)
			{
				bool flag2 = ((keys == Keys.N || keys == Keys.Y) ? true : false);
				flag = flag2;
			}
			if (flag)
			{
				base.DialogResult = ((keys == Keys.Y) ? DialogResult.Yes : DialogResult.No);
				return true;
			}
			if ((P_0 & Keys.KeyCode) == Keys.Escape && T3tHNaTppxB == MessageBoxButtons.YesNo)
			{
				return true;
			}
			return base.ProcessDialogKey(P_0);
		}

		protected override void OnFormClosing(FormClosingEventArgs P_0)
		{
			if (P_0.CloseReason == CloseReason.UserClosing)
			{
				bool flag = T3tHNaTppxB == MessageBoxButtons.YesNo;
				if (flag)
				{
					DialogResult dialogResult = base.DialogResult;
					bool flag2 = (uint)(dialogResult - 6) <= 1u;
					flag = !flag2;
				}
				if (flag)
				{
					P_0.Cancel = true;
					base.DialogResult = DialogResult.None;
				}
				else if (T3tHNaTppxB == MessageBoxButtons.OK)
				{
					base.DialogResult = DialogResult.OK;
				}
				else if (T3tHNaTppxB == MessageBoxButtons.OKCancel && base.DialogResult != DialogResult.OK)
				{
					base.DialogResult = DialogResult.Cancel;
				}
			}
			base.OnFormClosing(P_0);
		}

		static MessageDialogForm()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope2_0
	{
		public IWin32Window PKKHNIZVEjc;

		public string fiTHNWJ0sgZ;

		public string BPAHNqNHJgY;

		public MessageBoxButtons MfIHNvW1mts;

		public MessageBoxIcon MtOHNBP3k29;

		public MessageBoxDefaultButton GgMHNjnwaAE;
	}

	[ThreadStatic]
	private static bool FONDVda0MC;

	public static DialogResult eYTDnWsiwi(string P_0, string P_1 = "", MessageBoxButtons P_2 = MessageBoxButtons.OK, MessageBoxIcon P_3 = MessageBoxIcon.None, MessageBoxDefaultButton P_4 = MessageBoxDefaultButton.Button1)
	{
		return KxVDa71I1h(null, P_0, P_1, P_2, P_3, P_4);
	}

	public static DialogResult KxVDa71I1h(IWin32Window? owner, string P_1, string P_2 = "", MessageBoxButtons P_3 = MessageBoxButtons.OK, MessageBoxIcon P_4 = MessageBoxIcon.None, MessageBoxDefaultButton P_5 = MessageBoxDefaultButton.Button1)
	{
		CallbackScope2_0 P_6 = new CallbackScope2_0
		{
			PKKHNIZVEjc = owner,
			fiTHNWJ0sgZ = P_1,
			BPAHNqNHJgY = P_2,
			MfIHNvW1mts = P_3,
			MtOHNBP3k29 = P_4,
			GgMHNjnwaAE = P_5
		};
		int num = ((!ClientSkinPalette.HasSkin || FONDVda0MC || Thread.CurrentThread.GetApartmentState() != ApartmentState.STA) ? 1 : ((P_6.PKKHNIZVEjc is Control control) ? (control.IsHandleCreated ? (control.InvokeRequired ? 1 : 0) : 0) : 0));
		bool flag = (byte)num != 0;
		if (!flag)
		{
			MessageBoxButtons messageBoxButtons = P_6.MfIHNvW1mts;
			bool flag2 = (((uint)messageBoxButtons <= 1u || messageBoxButtons == MessageBoxButtons.YesNo) ? true : false);
			flag = !flag2;
		}
		if (!flag)
		{
			int num2 = (int)P_6.GgMHNjnwaAE / 256;
			int num3 = ((P_6.MfIHNvW1mts == MessageBoxButtons.OK) ? 1 : 2);
			if ((int)P_6.GgMHNjnwaAE % 256 == 0 && num2 >= 0 && num2 < num3)
			{
				FONDVda0MC = true;
				try
				{
					using MessageDialogForm messageDialogForm = new MessageDialogForm(P_6.fiTHNWJ0sgZ, P_6.BPAHNqNHJgY, P_6.MfIHNvW1mts, P_6.MtOHNBP3k29, num2);
					UiScaleManager.GSPyFdn57jA(messageDialogForm, UiScaleManager.j2hyFnuv4WA);
					return (P_6.PKKHNIZVEjc == null) ? messageDialogForm.ShowDialog() : messageDialogForm.ShowDialog(P_6.PKKHNIZVEjc);
				}
				catch
				{
					return ulMD3IDESM(ref P_6);
				}
				finally
				{
					FONDVda0MC = false;
				}
			}
			return ulMD3IDESM(ref P_6);
		}
		return ulMD3IDESM(ref P_6);
	}

	[CompilerGenerated]
	internal static DialogResult ulMD3IDESM(ref CallbackScope2_0 P_0)
	{
		return MessageBox.Show(P_0.PKKHNIZVEjc, P_0.fiTHNWJ0sgZ, P_0.BPAHNqNHJgY, P_0.MfIHNvW1mts, P_0.MtOHNBP3k29, P_0.GgMHNjnwaAE);
	}

	static ThemedMessageBox()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
