using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Layout;
using MxClient.UI.Recovered;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal sealed class ThemedNumericInput : Control, IUiScalable
{
	private decimal xZcSRWu1Or;

	private float iXuSQaur5S;

	[CompilerGenerated]
	private decimal lX1SNkJfW7;

	[CompilerGenerated]
	private decimal mWKS2hOEYl;

	[CompilerGenerated]
	private decimal GZES92Cmhw;

	[CompilerGenerated]
	private int SdtSkgJQJ2;

	[CompilerGenerated]
	private string SZkSpwgl1J;

	[CompilerGenerated]
	private string cbHSsqO7D2;

	[CompilerGenerated]
	private bool iIWSTU7TWD;

	[CompilerGenerated]
	private EventHandler? RXdSA1fuGv;

	[CompilerGenerated]
	private EventHandler? UJYS1UIl69;

	public float UiScale
	{
		set
		{
			iXuSQaur5S = UiScaleManager.UMdyFOqwu84(value);
			Invalidate();
		}
	}

	public event EventHandler? rcRSwSAfut
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = RXdSA1fuGv;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref RXdSA1fuGv, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = RXdSA1fuGv;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref RXdSA1fuGv, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public event EventHandler? cIbSXhjaCr
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = UJYS1UIl69;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref UJYS1UIl69, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = UJYS1UIl69;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref UJYS1UIl69, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	private int zq0S5TWlTy(float P_0)
	{
		return Math.Max(1, (int)Math.Round(P_0 * iXuSQaur5S));
	}

	[SpecialName]
	[CompilerGenerated]
	public decimal vkDS8te5EP()
	{
		return lX1SNkJfW7;
	}

	[SpecialName]
	[CompilerGenerated]
	public void VCkSOcY7aV(decimal P_0)
	{
		lX1SNkJfW7 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public decimal q0PSJ1Xx67()
	{
		return mWKS2hOEYl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void ROJSdpQQ44(decimal P_0)
	{
		mWKS2hOEYl = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public decimal uFMS4NQKn7()
	{
		return GZES92Cmhw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void zKBSe7hT3S(decimal P_0)
	{
		GZES92Cmhw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public int XZ7SFYjMjN()
	{
		return SdtSkgJQJ2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void PYhS7L8pZl(int P_0)
	{
		SdtSkgJQJ2 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string folSa3SYi0()
	{
		return SZkSpwgl1J;
	}

	[SpecialName]
	[CompilerGenerated]
	public void ygCS3OA3jK(string P_0)
	{
		SZkSpwgl1J = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string VcBSl7Iqip()
	{
		return cbHSsqO7D2;
	}

	[SpecialName]
	[CompilerGenerated]
	public void mWoSIOJAef(string P_0)
	{
		cbHSsqO7D2 = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool uGnSqgFIlW()
	{
		return iIWSTU7TWD;
	}

	[SpecialName]
	[CompilerGenerated]
	public void BsKSvAjW9H(bool P_0)
	{
		iIWSTU7TWD = P_0;
	}

	[SpecialName]
	public decimal QHySjGwhs1()
	{
		return xZcSRWu1Or;
	}

	[SpecialName]
	public void onWSZcta77(decimal P_0)
	{
		decimal num = Math.Clamp(P_0, vkDS8te5EP(), q0PSJ1Xx67());
		if (!(num == xZcSRWu1Or))
		{
			xZcSRWu1Or = num;
			Invalidate();
			RXdSA1fuGv?.Invoke(this, EventArgs.Empty);
		}
	}

	public ThemedNumericInput()
	{
		iXuSQaur5S = 1f;
		mWKS2hOEYl = 100m;
		GZES92Cmhw = 1m;
		SZkSpwgl1J = "";
		cbHSsqO7D2 = "";
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		base.Height = 22;
		BackColor = Color.White;
		Cursor = Cursors.Hand;
	}

	private string ayXSLBxhD0()
	{
		if (uGnSqgFIlW())
		{
			_ = (int)xZcSRWu1Or;
			return $"每{(int)xZcSRWu1Or / 60:00}:{(int)xZcSRWu1Or % 60:00}";
		}
		return folSa3SYi0() + xZcSRWu1Or.ToString("F" + XZ7SFYjMjN()) + VcBSl7Iqip();
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		graphics.Clear(ClientThemeManager.HW2yH1waNlv(base.Parent?.BackColor ?? Color.White));
		GeneralSettingsPanel.X7PMoiSkSv(graphics, new Rectangle(0, 0, base.Width, base.Height), GeneralSettingsPanel.NbwMVxZGAl(), GeneralSettingsPanel.d2lMtNa4FV, Color.White);
		graphics.SmoothingMode = SmoothingMode.None;
		using (Pen pen = new Pen(ClientThemeManager.NOMy0bfvH6q(Color.FromArgb(226, 226, 226))))
		{
			graphics.DrawLine(pen, base.Width - zq0S5TWlTy(16f), 3, base.Width - zq0S5TWlTy(16f), base.Height - 4);
		}
		DpiTextMetrics.erUyMgry6Mk(graphics, ayXSLBxhD0(), Font, new Rectangle(zq0S5TWlTy(4f), 0, Math.Max(1, base.Width - zq0S5TWlTy(18f)), base.Height), ClientThemeManager.vE9yHfQ4kRh(Color.FromArgb(51, 51, 51)), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
		using SolidBrush brush = new SolidBrush(ClientThemeManager.NOMy0bfvH6q(Color.FromArgb(102, 102, 102)));
		int num = base.Width - zq0S5TWlTy(8f);
		int num2 = zq0S5TWlTy(3f);
		graphics.FillPolygon(brush, new Point[3]
		{
			new Point(num - num2, zq0S5TWlTy(7f)),
			new Point(num + num2, zq0S5TWlTy(7f)),
			new Point(num, zq0S5TWlTy(3f))
		});
		graphics.FillPolygon(brush, new Point[3]
		{
			new Point(num - num2, base.Height - zq0S5TWlTy(7f)),
			new Point(num + num2, base.Height - zq0S5TWlTy(7f)),
			new Point(num, base.Height - zq0S5TWlTy(3f))
		});
	}

	protected override void OnMouseDown(MouseEventArgs P_0)
	{
		if (P_0.X < base.Width - zq0S5TWlTy(16f))
		{
			UJYS1UIl69?.Invoke(this, EventArgs.Empty);
		}
		else
		{
			onWSZcta77(QHySjGwhs1() + ((P_0.Y < base.Height / 2) ? uFMS4NQKn7() : (-uFMS4NQKn7())));
		}
		base.OnMouseDown(P_0);
	}

	static ThemedNumericInput()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
