using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Chat;
using MxClient.Interop;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class ChatForm : ClientSurfaceForm
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct SendStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public ChatForm _003C_003E4__this;

		private string _003Ctext_003E5__2;

		private TaskAwaiter<string?> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			ChatForm chatForm = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0053;
				}
				if (chatForm.HuMye5ElWTs.Enabled)
				{
					_003Ctext_003E5__2 = chatForm.cadyecohplN.Text;
					chatForm.HuMye5ElWTs.Enabled = false;
					goto IL_0053;
				}
				goto end_IL_000f;
				IL_0053:
				try
				{
					TaskAwaiter<string> awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<string>);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						awaiter = chatForm.OdWye6BT2hv.SoHHntAt9D8(_003Ctext_003E5__2).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					string result = awaiter.GetResult();
					if (!chatForm.IsDisposed)
					{
						chatForm.m59yeDs4ITC = result;
						if (result == null && chatForm.cadyecohplN.Text == _003Ctext_003E5__2)
						{
							chatForm.cadyecohplN.Clear();
						}
					}
				}
				finally
				{
					if (num < 0 && !chatForm.IsDisposed)
					{
						chatForm.HuMye5ElWTs.Enabled = true;
						chatForm.pImy49WZ8PT();
					}
				}
				end_IL_000f:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003Ctext_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003Ctext_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static SendStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Color HOZyeyAXvyD;

	private static readonly Color SHAyegt5Xr3;

	private static readonly Color rNKyeHKhXwR;

	private static readonly Color gayye0Y6eqE;

	private static readonly Color aHYyeEB4872;

	private static readonly Color D0oyeu9HRL7;

	private static readonly Color bumyeKDPu5g;

	private static readonly Color f8XyeP76ryD;

	private static readonly Color y1wyeGy3Wba;

	private readonly ChatSession OdWye6BT2hv;

	private readonly Font uEdyeo60eJ7;

	private readonly Font JsiyeMnbTxG;

	private readonly Font aJFyeSfGpmm;

	private RichTextBox? Y5GyexnCDMh;

	private readonly TextBox cadyecohplN;

	private readonly Label IxFyersa9f1;

	private readonly Button HuMye5ElWTs;

	private readonly Rectangle ISIyeLqAoqu;

	private int IQJye8Fm4ZZ;

	private int EQjyeO4MkID;

	private string? m59yeDs4ITC;

	private string? tLsyeJDFgOy;

	private bool UFryedmoyvM;

	private bool TMZyeYWcqxA;

	private Point AoXye4w2e85;

	private Point YHEyeemH4Fh;

	[CompilerGenerated]
	private Action? FYsyeiUf1oN;

	protected override bool ShowWithoutActivation => true;

	public event Action? TnIyebQhkLY
	{
		[CompilerGenerated]
		add
		{
			Action action = FYsyeiUf1oN;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref FYsyeiUf1oN, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = FYsyeiUf1oN;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref FYsyeiUf1oN, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public ChatForm(ChatSession P_0)
	{
		uEdyeo60eJ7 = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f, FontStyle.Bold);
		JsiyeMnbTxG = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		aJFyeSfGpmm = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8f);
		cadyecohplN = new TextBox();
		IxFyersa9f1 = new Label();
		HuMye5ElWTs = new Button();
		OdWye6BT2hv = P_0;
		base.AutoScaleMode = AutoScaleMode.None;
		base.FormBorderStyle = FormBorderStyle.None;
		base.ShowInTaskbar = false;
		base.TopMost = false;
		base.StartPosition = FormStartPosition.Manual;
		BackColor = HOZyeyAXvyD;
		DoubleBuffered = true;
		Text = "奶龙聊天";
		base.ClientSize = new Size(312, 250);
		ISIyeLqAoqu = new Rectangle(282, 0, 30, 28);
		cadyecohplN.SetBounds(10, 182, 224, 26);
		cadyecohplN.BorderStyle = BorderStyle.FixedSingle;
		cadyecohplN.BackColor = y1wyeGy3Wba;
		cadyecohplN.ForeColor = aHYyeEB4872;
		cadyecohplN.Font = JsiyeMnbTxG;
		cadyecohplN.MaxLength = 100;
		cadyecohplN.PlaceholderText = "说点什么…（Enter 发送）";
		cadyecohplN.TextChanged += delegate
		{
			m59yeDs4ITC = null;
			UpdateStatus();
		};
		cadyecohplN.KeyDown += delegate(object? _, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Return)
			{
				e.SuppressKeyPress = true;
				e.Handled = true;
				isry4kmjWPr();
			}
		};
		HuMye5ElWTs.SetBounds(240, 182, 62, 26);
		HuMye5ElWTs.Text = "发送";
		HuMye5ElWTs.FlatStyle = FlatStyle.Flat;
		HuMye5ElWTs.FlatAppearance.BorderColor = SHAyegt5Xr3;
		HuMye5ElWTs.BackColor = gayye0Y6eqE;
		HuMye5ElWTs.ForeColor = Color.White;
		HuMye5ElWTs.Font = JsiyeMnbTxG;
		HuMye5ElWTs.Cursor = Cursors.Hand;
		HuMye5ElWTs.TabStop = false;
		HuMye5ElWTs.Click += delegate
		{
			isry4kmjWPr();
		};
		IxFyersa9f1.SetBounds(10, 214, 292, 18);
		IxFyersa9f1.Font = aJFyeSfGpmm;
		IxFyersa9f1.ForeColor = f8XyeP76ryD;
		IxFyersa9f1.Text = "正在连接…";
		IxFyersa9f1.AutoEllipsis = true;
		base.Controls.AddRange(new Control[3] { cadyecohplN, HuMye5ElWTs, IxFyersa9f1 });
		OdWye6BT2hv.OyYHagMw2qU += bIDy4NRXYvb;
		pImy49WZ8PT();
	}

	protected override void OnHandleCreated(EventArgs P_0)
	{
		base.OnHandleCreated(P_0);
		try
		{
			WindowCornerStyle.NUDylxubD2Y(base.Handle);
		}
		catch
		{
		}
	}

	private void bIDy4NRXYvb()
	{
		if (base.IsDisposed || !base.IsHandleCreated || Interlocked.Exchange(ref EQjyeO4MkID, 1) != 0)
		{
			return;
		}
		try
		{
			BeginInvoke(delegate
			{
				Interlocked.Exchange(ref EQjyeO4MkID, 0);
				pImy49WZ8PT();
			});
		}
		catch (InvalidOperationException)
		{
			Interlocked.Exchange(ref EQjyeO4MkID, 0);
		}
	}

	private RichTextBox IW3y42Z4jx2()
	{
		RichTextBox richTextBox = new RichTextBox
		{
			Bounds = new Rectangle(10, 36, 292, 138),
			BorderStyle = BorderStyle.None,
			BackColor = HOZyeyAXvyD,
			ForeColor = aHYyeEB4872,
			Font = JsiyeMnbTxG,
			ReadOnly = true,
			TabStop = false,
			DetectUrls = false,
			ScrollBars = RichTextBoxScrollBars.Vertical,
			ShortcutsEnabled = true
		};
		base.Controls.Add(richTextBox);
		return richTextBox;
	}

	private void pImy49WZ8PT()
	{
		if (base.IsDisposed)
		{
			return;
		}
		IReadOnlyList<ChatLine> readOnlyList = OdWye6BT2hv.tHGHnZNMYqg(IQJye8Fm4ZZ);
		if (readOnlyList.Count > 0)
		{
			RichTextBox richTextBox = Y5GyexnCDMh ?? (Y5GyexnCDMh = IW3y42Z4jx2());
			richTextBox.SuspendLayout();
			foreach (ChatLine item in readOnlyList)
			{
				richTextBox.SelectionStart = richTextBox.TextLength;
				richTextBox.SelectionLength = 0;
				richTextBox.SelectionColor = (item.yfsHneOf2i8() ? D0oyeu9HRL7 : bumyeKDPu5g);
				richTextBox.AppendText((item.yfsHneOf2i8() ? "我" : OdWye6BT2hv.GhBHnNYBsD1()) + "：");
				richTextBox.SelectionColor = aHYyeEB4872;
				richTextBox.AppendText(item.wL6Hn730IE8() + Environment.NewLine);
			}
			IQJye8Fm4ZZ += readOnlyList.Count;
			richTextBox.SelectionStart = richTextBox.TextLength;
			richTextBox.SelectionLength = 0;
			richTextBox.ScrollToCaret();
			richTextBox.ResumeLayout();
		}
		UpdateStatus();
		string text = OdWye6BT2hv.GhBHnNYBsD1() + OdWye6BT2hv.eibHnkx9w9j();
		if (!(tLsyeJDFgOy == text))
		{
			tLsyeJDFgOy = text;
			Invalidate(new Rectangle(0, 0, base.Width, 28));
		}
	}

	private void UpdateStatus()
	{
		string text = m59yeDs4ITC ?? OdWye6BT2hv.Status;
		if (cadyecohplN.Focused || !HuMye5ElWTs.Enabled)
		{
			text = text + "   · 字数 " + ChatPrivacyPolicy.l0RHnG7P1TF(cadyecohplN.Text) + "/" + 100;
		}
		if (IxFyersa9f1.Text != text)
		{
			IxFyersa9f1.Text = text;
		}
	}

	[AsyncStateMachine(typeof(SendStateMachine))]
	private void isry4kmjWPr()
	{
		SendStateMachine stateMachine = default(SendStateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	public void pJPy4pCdpFB()
	{
		UFryedmoyvM = true;
		Close();
	}

	protected override void OnFormClosing(FormClosingEventArgs P_0)
	{
		base.OnFormClosing(P_0);
		if (!UFryedmoyvM && P_0.CloseReason == CloseReason.UserClosing)
		{
			FYsyeiUf1oN?.Invoke();
		}
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		Rectangle rect = new Rectangle(0, 0, base.Width - 1, base.Height - 1);
		using (SolidBrush brush = new SolidBrush(HOZyeyAXvyD))
		{
			graphics.FillRectangle(brush, rect);
		}
		using (SolidBrush brush2 = new SolidBrush(rNKyeHKhXwR))
		{
			graphics.FillRectangle(brush2, 0, 0, base.Width, 28);
		}
		using (Pen pen = new Pen(SHAyegt5Xr3))
		{
			graphics.DrawRectangle(pen, rect);
		}
		using (SolidBrush brush3 = new SolidBrush(gayye0Y6eqE))
		{
			graphics.FillRectangle(brush3, 0, 0, 3, 28);
		}
		string text = "奶龙聊天 · " + OdWye6BT2hv.GhBHnNYBsD1();
		if (!string.IsNullOrWhiteSpace(OdWye6BT2hv.eibHnkx9w9j()))
		{
			text = text + "（" + OdWye6BT2hv.eibHnkx9w9j() + "）";
		}
		DpiTextMetrics.erUyMgry6Mk(graphics, text, uEdyeo60eJ7, new Rectangle(12, 0, base.Width - 46, 28), aHYyeEB4872, TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
		Rectangle iSIyeLqAoqu = ISIyeLqAoqu;
		DpiTextMetrics.erUyMgry6Mk(graphics, "×", uEdyeo60eJ7, iSIyeLqAoqu, f8XyeP76ryD, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
	}

	protected override void OnMouseDown(MouseEventArgs P_0)
	{
		base.OnMouseDown(P_0);
		if (P_0.Button != MouseButtons.Left)
		{
			return;
		}
		if (!ISIyeLqAoqu.Contains(P_0.Location))
		{
			if (P_0.Y < 28)
			{
				TMZyeYWcqxA = true;
				AoXye4w2e85 = System.Windows.Forms.Cursor.Position;
				YHEyeemH4Fh = base.Location;
			}
		}
		else
		{
			Close();
		}
	}

	protected override void OnMouseMove(MouseEventArgs P_0)
	{
		base.OnMouseMove(P_0);
		if (TMZyeYWcqxA)
		{
			Point position = System.Windows.Forms.Cursor.Position;
			base.Location = new Point(YHEyeemH4Fh.X + position.X - AoXye4w2e85.X, YHEyeemH4Fh.Y + position.Y - AoXye4w2e85.Y);
		}
	}

	protected override void OnMouseUp(MouseEventArgs P_0)
	{
		base.OnMouseUp(P_0);
		TMZyeYWcqxA = false;
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			OdWye6BT2hv.OyYHagMw2qU -= bIDy4NRXYvb;
			uEdyeo60eJ7.Dispose();
			JsiyeMnbTxG.Dispose();
			aJFyeSfGpmm.Dispose();
		}
		base.Dispose(P_0);
	}

	static ChatForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		HOZyeyAXvyD = Color.FromArgb(30, 34, 40);
		SHAyegt5Xr3 = Color.FromArgb(58, 68, 82);
		rNKyeHKhXwR = Color.FromArgb(37, 42, 50);
		gayye0Y6eqE = Color.FromArgb(10, 132, 255);
		aHYyeEB4872 = Color.FromArgb(236, 239, 243);
		D0oyeu9HRL7 = Color.FromArgb(140, 200, 255);
		bumyeKDPu5g = Color.FromArgb(255, 212, 121);
		f8XyeP76ryD = Color.FromArgb(154, 164, 178);
		y1wyeGy3Wba = Color.FromArgb(43, 49, 58);
	}

	[CompilerGenerated]
	private void Wohy4sBiYKZ(object? _, EventArgs P_1)
	{
		m59yeDs4ITC = null;
		UpdateStatus();
	}

	[CompilerGenerated]
	private void nL6y4T4uZE8(object? _, KeyEventArgs P_1)
	{
		if (P_1.KeyCode == Keys.Return)
		{
			P_1.SuppressKeyPress = true;
			P_1.Handled = true;
			isry4kmjWPr();
		}
	}

	[CompilerGenerated]
	private void ae0y4A40Kb5(object? _, EventArgs P_1)
	{
		isry4kmjWPr();
	}

	[CompilerGenerated]
	private void o3ky410Zj9D()
	{
		Interlocked.Exchange(ref EQjyeO4MkID, 0);
		pImy49WZ8PT();
	}
}
