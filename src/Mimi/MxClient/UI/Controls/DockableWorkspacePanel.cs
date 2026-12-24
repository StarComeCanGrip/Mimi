using System;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal sealed class DockableWorkspacePanel : BufferedPanel
{
	[CompilerGenerated]
	private sealed class CallbackScope33_0
	{
		public Control ASJ0OMKg9nq;

		public DockableWorkspacePanel DqZ0OSryWaD;

		static CallbackScope33_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope36_0
	{
		public Action aED0OcZrpR6;

		static CallbackScope36_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope40_0
	{
		public DockableWorkspacePanel RYa0OLJNxNj;

		public Action jCt0O8CIpd7;

		public Point EUx0OOJOXuw;

		public Point bJ40OD1PfDP;

		static CallbackScope40_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope47_0
	{
		public DockableWorkspacePanel CjL0OdWgykn;

		public Point tDx0OYmE8cW;

		public Point aKr0O4Zi3mZ;

		static CallbackScope47_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly UiTransitionAnimator cR4yE2CDCqS;

	private readonly Panel yTIyE93RM4D;

	private readonly Label LuQyEkiOXae;

	private readonly Button HDVyEp5sDP6;

	private readonly Button? oKvyEsUisRd;

	private int aFHyETxnAOs;

	private int N21yEAxaEaS;

	private int NlkyE1l5u9s;

	private Rectangle DockedBounds { get; set; }

	private Rectangle FRdyEzY1NeJ;

	private Point jgsyubDKNVX;

	private Point hQEyuyqkXpv;

	private bool OCeyugWogoV;

	private bool wRTyuHcJvMe;

	private bool WWiyu04i5KU;

	[CompilerGenerated]
	private readonly Panel eqcyuEiFwQH;

	[CompilerGenerated]
	private bool WRLyuuTY3YS;

	internal string Title
	{
		set
		{
			LuQyEkiOXae.Text = value;
		}
	}

	internal Button? BujyEXf1qu4 { get; private set; }

	[CompilerGenerated]
	private Action? hkuyuP1YA4H;

	internal event Action? ckNyENVIdhU
	{
		[CompilerGenerated]
		add
		{
			Action action = hkuyuP1YA4H;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref hkuyuP1YA4H, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = hkuyuP1YA4H;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref hkuyuP1YA4H, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	internal Panel MyRyEvB62Px()
	{
		return eqcyuEiFwQH;
	}

	[SpecialName]
	[CompilerGenerated]
	internal bool O1lyEj4tJEJ()
	{
		return WRLyuuTY3YS;
	}

	[SpecialName]
	[CompilerGenerated]
	private void QyByEZIUEwB(bool P_0)
	{
		WRLyuuTY3YS = P_0;
	}

	[SpecialName]
	internal bool VJtyEmGEbML()
	{
		return WWiyu04i5KU;
	}

	internal DockableWorkspacePanel(string title, int P_1, float P_2, Action? P_3 = null, Action? P_4 = null, string? P_5 = null, Action? P_6 = null, int P_7 = 0)
	{
		cR4yE2CDCqS = new UiTransitionAnimator();
		eqcyuEiFwQH = new BufferedPanel
		{
			Dock = DockStyle.Fill
		};
		base.Visible = false;
		SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		yTIyE93RM4D = new BufferedPanel
		{
			Dock = DockStyle.Top
		};
		LuQyEkiOXae = new Label
		{
			Text = title,
			TextAlign = ContentAlignment.MiddleLeft,
			AutoEllipsis = true
		};
		yTIyE93RM4D.Controls.Add(LuQyEkiOXae);
		oKvyEsUisRd = ((P_4 != null) ? LYlyEY9t2qF("关闭", P_4) : null);
		HDVyEp5sDP6 = LYlyEY9t2qF((P_3 == null) ? "浮出" : "固定", P_3 ?? new Action(MpUyEniy97i));
		BujyEXf1qu4 = ((P_6 != null && P_5 != null) ? LYlyEY9t2qF(P_5, P_6) : null);
		yTIyE93RM4D.Resize += delegate
		{
			NXAyEdZIWuq();
		};
		base.Controls.Add(MyRyEvB62Px());
		base.Controls.Add(yTIyE93RM4D);
		WnRyEJlg7vV(P_1, P_2, P_7);
		if (P_3 != null)
		{
			return;
		}
		Control[] array = new Control[2] { yTIyE93RM4D, LuQyEkiOXae };
		for (int num = 0; num < array.Length; num++)
		{
			CallbackScope33_0 CS_0024_003C_003E8__locals9 = new CallbackScope33_0();
			CS_0024_003C_003E8__locals9.DqZ0OSryWaD = this;
			CS_0024_003C_003E8__locals9.ASJ0OMKg9nq = array[num];
			CS_0024_003C_003E8__locals9.ASJ0OMKg9nq.Cursor = Cursors.SizeAll;
			CS_0024_003C_003E8__locals9.ASJ0OMKg9nq.MouseDown += TFLyE3Jqunx;
			CS_0024_003C_003E8__locals9.ASJ0OMKg9nq.MouseMove += e7wyEVomERM;
			CS_0024_003C_003E8__locals9.ASJ0OMKg9nq.MouseUp += OyqyEltr3cI;
			CS_0024_003C_003E8__locals9.ASJ0OMKg9nq.MouseCaptureChanged += delegate
			{
				if (!CS_0024_003C_003E8__locals9.ASJ0OMKg9nq.Capture)
				{
					CS_0024_003C_003E8__locals9.DqZ0OSryWaD.OCeyugWogoV = false;
				}
			};
		}
	}

	internal void WnRyEJlg7vV(int P_0, float P_1, int P_2)
	{
		aFHyETxnAOs = Math.Max(36, (int)Math.Round(68f * P_1));
		NlkyE1l5u9s = Math.Max(4, (int)Math.Round(5f * P_1));
		N21yEAxaEaS = P_2;
		yTIyE93RM4D.Height = P_0;
		LuQyEkiOXae.Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 10f * P_1, FontStyle.Bold);
		NXAyEdZIWuq();
	}

	private void NXAyEdZIWuq()
	{
		int num = ((!O1lyEj4tJEJ() && N21yEAxaEaS > 0) ? Math.Min(yTIyE93RM4D.Width, N21yEAxaEaS) : yTIyE93RM4D.Width) - 3;
		Button[] array = new Button[3] { oKvyEsUisRd, HDVyEp5sDP6, BujyEXf1qu4 };
		foreach (Button button in array)
		{
			if (button != null)
			{
				num -= aFHyETxnAOs + 2;
				button.Bounds = new Rectangle(num, 3, aFHyETxnAOs, Math.Max(1, yTIyE93RM4D.Height - 6));
			}
		}
		LuQyEkiOXae.Bounds = new Rectangle(8, 0, Math.Max(0, num - 12), yTIyE93RM4D.Height);
	}

	private Button LYlyEY9t2qF(string P_0, Action P_1)
	{
		CallbackScope36_0 CS_0024_003C_003E8__locals2 = new CallbackScope36_0();
		CS_0024_003C_003E8__locals2.aED0OcZrpR6 = P_1;
		OutlinedActionButton outlinedActionButton = new OutlinedActionButton
		{
			Text = P_0,
			AccessibleName = P_0,
			Margin = Padding.Empty
		};
		outlinedActionButton.Click += delegate
		{
			CS_0024_003C_003E8__locals2.aED0OcZrpR6();
		};
		yTIyE93RM4D.Controls.Add(outlinedActionButton);
		return outlinedActionButton;
	}

	internal void Xb2yE4SgJQr(string P_0)
	{
		HDVyEp5sDP6.Text = P_0;
		HDVyEp5sDP6.AccessibleName = P_0;
	}

	internal void M0myEeJ77aX()
	{
		Panel panel = MyRyEvB62Px();
		Color color = (yTIyE93RM4D.BackColor = ClientSkinPalette.Panel);
		Color color3 = color;
		color = (panel.BackColor = color3);
		Color backColor = color;
		BackColor = backColor;
		LuQyEkiOXae.ForeColor = ClientSkinPalette.Text;
		foreach (Button item in yTIyE93RM4D.Controls.OfType<Button>())
		{
			item.BackColor = ClientSkinPalette.Card;
			item.ForeColor = ClientSkinPalette.Text;
			HoverAnimationPainter.Attach(item);
		}
	}

	internal void cOTyEiWWfgS(Rectangle P_0, Rectangle P_1)
	{
		if (!(DockedBounds == P_0) || !(FRdyEzY1NeJ == P_1))
		{
			cR4yE2CDCqS.La0JE8eue3(!WWiyu04i5KU);
			DockedBounds = P_0;
			FRdyEzY1NeJ = P_1;
			base.Bounds = (O1lyEj4tJEJ() ? new Rectangle(WorkspaceCardLayout.QkFHZ43G0CQ(base.Location, P_0.Size, P_1), P_0.Size) : P_0);
			if (!WWiyu04i5KU)
			{
				Hide();
			}
		}
	}

	internal void DxiyEFFIfT9(bool P_0, bool P_1 = false, Action? P_2 = null)
	{
		CallbackScope40_0 CS_0024_003C_003E8__locals16 = new CallbackScope40_0();
		CS_0024_003C_003E8__locals16.RYa0OLJNxNj = this;
		CS_0024_003C_003E8__locals16.jCt0O8CIpd7 = P_2;
		if (WWiyu04i5KU == P_0 && (base.Visible == P_0 || cR4yE2CDCqS.tY5JPxSdUU()))
		{
			return;
		}
		WWiyu04i5KU = P_0;
		cR4yE2CDCqS.La0JE8eue3();
		if (P_0)
		{
			bool flag = !base.Visible;
			if (flag)
			{
				Show();
				BringToFront();
			}
			if (!(P_1 && flag))
			{
				if (!O1lyEj4tJEJ())
				{
					base.Bounds = DockedBounds;
				}
			}
			else
			{
				Point p_ = (O1lyEj4tJEJ() ? base.Location : DockedBounds.Location);
				pxcyEIw4Cyi(new Point(p_.X, p_.Y + NlkyE1l5u9s * 2), p_);
			}
		}
		else if (P_1 && base.Visible)
		{
			CS_0024_003C_003E8__locals16.EUx0OOJOXuw = base.Location;
			CS_0024_003C_003E8__locals16.bJ40OD1PfDP = new Point(CS_0024_003C_003E8__locals16.EUx0OOJOXuw.X, CS_0024_003C_003E8__locals16.EUx0OOJOXuw.Y + NlkyE1l5u9s * 2);
			cR4yE2CDCqS.Bc6JHEIIEK(this, delegate(double t)
			{
				CS_0024_003C_003E8__locals16.RYa0OLJNxNj.Location = CqPyEWUjUmc(CS_0024_003C_003E8__locals16.EUx0OOJOXuw, CS_0024_003C_003E8__locals16.bJ40OD1PfDP, t);
			}, delegate
			{
				CS_0024_003C_003E8__locals16.RYa0OLJNxNj.Hide();
				CS_0024_003C_003E8__locals16.RYa0OLJNxNj.Location = (CS_0024_003C_003E8__locals16.RYa0OLJNxNj.O1lyEj4tJEJ() ? CS_0024_003C_003E8__locals16.EUx0OOJOXuw : CS_0024_003C_003E8__locals16.RYa0OLJNxNj.DockedBounds.Location);
				CS_0024_003C_003E8__locals16.jCt0O8CIpd7?.Invoke();
			}, P_3: true);
		}
		else
		{
			Hide();
			CS_0024_003C_003E8__locals16.jCt0O8CIpd7?.Invoke();
		}
	}

	internal void rXZyE7jT8GQ()
	{
		cR4yE2CDCqS.La0JE8eue3();
		OCeyugWogoV = (wRTyuHcJvMe = (WWiyu04i5KU = false));
		Hide();
		if (!O1lyEj4tJEJ())
		{
			base.Bounds = DockedBounds;
		}
	}

	private void MpUyEniy97i()
	{
		if (!O1lyEj4tJEJ())
		{
			Point location = base.Location;
			QyByEZIUEwB(P_0: true);
			NXAyEdZIWuq();
			Xb2yE4SgJQr("归位");
			BringToFront();
			Point p_ = new Point((location.X >= FRdyEzY1NeJ.Left + 22) ? (location.X - 22) : (location.X + 22), location.Y - 18);
			pxcyEIw4Cyi(location, WorkspaceCardLayout.QkFHZ43G0CQ(p_, base.Size, FRdyEzY1NeJ));
		}
		else
		{
			BDNyEaU8P1k();
		}
	}

	internal void BDNyEaU8P1k()
	{
		if (O1lyEj4tJEJ())
		{
			QyByEZIUEwB(P_0: false);
			NXAyEdZIWuq();
			Xb2yE4SgJQr("浮出");
			cR4yE2CDCqS.La0JE8eue3();
			if (base.Visible)
			{
				pxcyEIw4Cyi(base.Location, DockedBounds.Location);
			}
			else
			{
				base.Bounds = DockedBounds;
			}
			hkuyuP1YA4H?.Invoke();
		}
	}

	private void TFLyE3Jqunx(object? sender, MouseEventArgs P_1)
	{
		if (P_1.Button == MouseButtons.Left && sender is Control control)
		{
			cR4yE2CDCqS.La0JE8eue3();
			jgsyubDKNVX = control.PointToScreen(P_1.Location);
			hQEyuyqkXpv = base.Location;
			OCeyugWogoV = true;
			wRTyuHcJvMe = false;
			control.Capture = true;
		}
	}

	private void e7wyEVomERM(object? sender, MouseEventArgs P_1)
	{
		if (!OCeyugWogoV || !(sender is Control { Capture: not false } control))
		{
			return;
		}
		Point point = control.PointToScreen(P_1.Location);
		int num = point.X - jgsyubDKNVX.X;
		int num2 = point.Y - jgsyubDKNVX.Y;
		if (wRTyuHcJvMe || Math.Abs(num) + Math.Abs(num2) >= NlkyE1l5u9s)
		{
			if (!wRTyuHcJvMe)
			{
				QyByEZIUEwB(wRTyuHcJvMe = true);
				NXAyEdZIWuq();
				Xb2yE4SgJQr("归位");
				BringToFront();
			}
			base.Location = WorkspaceCardLayout.QkFHZ43G0CQ(new Point(hQEyuyqkXpv.X + num, hQEyuyqkXpv.Y + num2), base.Size, FRdyEzY1NeJ);
		}
	}

	private void OyqyEltr3cI(object? sender, MouseEventArgs P_1)
	{
		if (P_1.Button == MouseButtons.Left && sender is Control control)
		{
			int num = ((OCeyugWogoV && wRTyuHcJvMe) ? 1 : 0);
			OCeyugWogoV = (wRTyuHcJvMe = false);
			control.Capture = false;
			if (num != 0 && WorkspaceCardLayout.v5LHZeLah6q(base.Bounds, DockedBounds, NlkyE1l5u9s * 4))
			{
				BDNyEaU8P1k();
			}
		}
	}

	private void pxcyEIw4Cyi(Point P_0, Point P_1)
	{
		CallbackScope47_0 CS_0024_003C_003E8__locals6 = new CallbackScope47_0();
		CS_0024_003C_003E8__locals6.CjL0OdWgykn = this;
		CS_0024_003C_003E8__locals6.tDx0OYmE8cW = P_0;
		CS_0024_003C_003E8__locals6.aKr0O4Zi3mZ = P_1;
		cR4yE2CDCqS.Bc6JHEIIEK(this, delegate(double t)
		{
			CS_0024_003C_003E8__locals6.CjL0OdWgykn.Location = CqPyEWUjUmc(CS_0024_003C_003E8__locals6.tDx0OYmE8cW, CS_0024_003C_003E8__locals6.aKr0O4Zi3mZ, t);
		});
	}

	private static Point CqPyEWUjUmc(Point P_0, Point P_1, double P_2)
	{
		return new Point((int)Math.Round((double)P_0.X + (double)(P_1.X - P_0.X) * P_2), (int)Math.Round((double)P_0.Y + (double)(P_1.Y - P_0.Y) * P_2));
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			cR4yE2CDCqS.Dispose();
		}
		base.Dispose(P_0);
	}

	[CompilerGenerated]
	private void SmayEq4yFjR(object? _, EventArgs P_1)
	{
		NXAyEdZIWuq();
	}

	static DockableWorkspacePanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
