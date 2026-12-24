using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal sealed class LicenseKeyInput : Control
{
	private readonly System.Windows.Forms.Timer FGuye2CS4sI;

	private string w17ye9LrX84;

	private bool p9ayekb9l5E;

	private float h6iyep0d7wF;

	[CompilerGenerated]
	private EventHandler? ChXyesMTIME;

	[CompilerGenerated]
	private bool yetyeToUlTU;

	[CompilerGenerated]
	private bool vomyeAfgrOO;

	public event EventHandler? SUGyeNl97IQ
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = ChXyesMTIME;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref ChXyesMTIME, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = ChXyesMTIME;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref ChXyesMTIME, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public LicenseKeyInput()
	{
		FGuye2CS4sI = new System.Windows.Forms.Timer
		{
			Interval = 530
		};
		w17ye9LrX84 = "";
		h6iyep0d7wF = 1f;
		vomyeAfgrOO = true;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		base.TabStop = true;
		BackColor = ParchmentDrawingTheme.Juby4mEV9Og;
		Cursor = Cursors.IBeam;
		FGuye2CS4sI.Tick += delegate
		{
			if (Focused)
			{
				p9ayekb9l5E = !p9ayekb9l5E;
				Invalidate();
			}
		};
	}

	[SpecialName]
	public string k3Hyev7au0S()
	{
		return w17ye9LrX84;
	}

	[SpecialName]
	public float udGyej60JdI()
	{
		return h6iyep0d7wF;
	}

	[SpecialName]
	public void awUyeZ6cP7y(float P_0)
	{
		if (!(P_0 <= 0f))
		{
			h6iyep0d7wF = P_0;
			Invalidate();
		}
	}

	public void xncyeV7ulmM(string? P_0)
	{
		w17ye9LrX84 = MimiLicense.Normalize(P_0);
		Invalidate();
	}

	[SpecialName]
	[CompilerGenerated]
	public bool VTeyemVXkd9()
	{
		return yetyeToUlTU;
	}

	[SpecialName]
	[CompilerGenerated]
	public void iNCyetYNnqW(bool P_0)
	{
		yetyeToUlTU = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool LAkyeCUNl4m()
	{
		return vomyeAfgrOO;
	}

	[SpecialName]
	[CompilerGenerated]
	public void a3myehuluMF(bool P_0)
	{
		vomyeAfgrOO = P_0;
	}

	public string BT6yelLHRhH()
	{
		if (w17ye9LrX84.Length == 0)
		{
			return "请输入卡密";
		}
		string text = MimiLicense.Format(w17ye9LrX84);
		if (!LAkyeCUNl4m() || text.Length < 13)
		{
			return text;
		}
		string text2 = text.Substring(0, 5);
		int length = text.Length;
		int num = length - 4;
		return text2 + "****-****-" + text.Substring(num, length - num);
	}

	protected override void OnResize(EventArgs P_0)
	{
		base.OnResize(P_0);
		using GraphicsPath path = LauncherDrawingTheme.AGjsJcoASl(new RectangleF(0f, 0f, base.Width, base.Height), 8f * h6iyep0d7wF);
		base.Region = new Region(path);
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		graphics.Clear(ClientSkinPalette.HasSkin ? ClientSkinPalette.Panel : BackColor);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		graphics.ScaleTransform(h6iyep0d7wF, h6iyep0d7wF);
		float num = (float)base.Width / h6iyep0d7wF;
		float num2 = (float)base.Height / h6iyep0d7wF;
		RectangleF rectangleF = new RectangleF(0.5f, 0.5f, num - 1f, num2 - 1f);
		if (!ClientSkinPalette.HasSkin)
		{
			using SolidBrush brush = new SolidBrush(Color.FromArgb(70, 0, 0, 0));
			using GraphicsPath path = LauncherDrawingTheme.AGjsJcoASl(rectangleF, 8f);
			graphics.FillPath(brush, path);
		}
		else
		{
			ClientSkinPalette.DrawSurface(graphics, Rectangle.Round(rectangleF), ClientSkinPalette.Card, 8);
		}
		Color color = (VTeyemVXkd9() ? LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.XcLTotdgjL, 225) : ((!ClientSkinPalette.HasSkin) ? (Focused ? LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OZ3sQW3yRZ(), 215) : LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 70)) : ((!Focused) ? ClientSkinPalette.Edge : ClientSkinPalette.Accent)));
		using (Pen pen = new Pen(color, 1f))
		{
			using GraphicsPath path2 = LauncherDrawingTheme.AGjsJcoASl(rectangleF, 8f);
			graphics.DrawPath(pen, path2);
		}
		Font font = LauncherDrawingTheme.d6Ls5EiKVm(15f);
		float num3 = 16f;
		float p_ = (num2 - font.GetHeight(graphics)) / 2f;
		string p_2 = BT6yelLHRhH();
		Color p_3 = (ClientSkinPalette.HasSkin ? ((w17ye9LrX84.Length == 0) ? ClientSkinPalette.Muted : ClientSkinPalette.Text) : ((w17ye9LrX84.Length == 0) ? LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OgassWGul9(), 120) : LauncherDrawingTheme.zwYsklbTWh()));
		LauncherDrawingTheme.cAoseO7Jgf(graphics, p_2, font, p_3, num3, p_, 3.2f);
		if (Focused && p9ayekb9l5E)
		{
			float num4 = num3 + LauncherDrawingTheme.NdAs44SqO3(graphics, p_2, font, 3.2f) + 1f;
			using Pen pen2 = new Pen(LauncherDrawingTheme.OZ3sQW3yRZ(), 1.2f);
			graphics.DrawLine(pen2, num4, 12f, num4, num2 - 12f);
		}
	}

	protected override void OnMouseDown(MouseEventArgs P_0)
	{
		Focus();
		p9ayekb9l5E = true;
		Invalidate();
		base.OnMouseDown(P_0);
	}

	protected override void OnGotFocus(EventArgs P_0)
	{
		base.OnGotFocus(P_0);
		p9ayekb9l5E = true;
		FGuye2CS4sI.Start();
		Invalidate();
	}

	protected override void OnLostFocus(EventArgs P_0)
	{
		base.OnLostFocus(P_0);
		p9ayekb9l5E = false;
		FGuye2CS4sI.Stop();
		Invalidate();
	}

	protected override bool IsInputKey(Keys P_0)
	{
		Keys keys = P_0 & Keys.KeyCode;
		if ((keys != Keys.Back && keys != Keys.Delete) || 1 == 0)
		{
			return base.IsInputKey(P_0);
		}
		return true;
	}

	protected override void OnKeyDown(KeyEventArgs P_0)
	{
		if (P_0.KeyCode == Keys.Back)
		{
			if (w17ye9LrX84.Length > 0)
			{
				string text = w17ye9LrX84;
				w17ye9LrX84 = text.Substring(0, text.Length - 1);
			}
			ziXyeW4TKdK();
			P_0.Handled = true;
			P_0.SuppressKeyPress = true;
		}
		else if (P_0.Control && P_0.KeyCode == Keys.V)
		{
			sTyyeIUcOOI();
			P_0.Handled = true;
			P_0.SuppressKeyPress = true;
		}
		else
		{
			base.OnKeyDown(P_0);
		}
	}

	protected override void OnKeyPress(KeyPressEventArgs P_0)
	{
		char keyChar = P_0.KeyChar;
		if ((keyChar >= '0' && keyChar <= '9') || (keyChar >= 'A' && keyChar <= 'Z') || (keyChar >= 'a' && keyChar <= 'z'))
		{
			if (w17ye9LrX84.Length < 16)
			{
				w17ye9LrX84 += char.ToUpperInvariant(keyChar);
			}
			ziXyeW4TKdK();
		}
		P_0.Handled = true;
		base.OnKeyPress(P_0);
	}

	private void sTyyeIUcOOI()
	{
		try
		{
			if (Clipboard.ContainsText())
			{
				string text = MimiLicense.Normalize(Clipboard.GetText());
				if (text.Length > 16)
				{
					text = text.Substring(0, 16);
				}
				if (text.Length != 0)
				{
					w17ye9LrX84 = text;
					ziXyeW4TKdK();
				}
			}
		}
		catch
		{
		}
	}

	private void ziXyeW4TKdK()
	{
		p9ayekb9l5E = true;
		ChXyesMTIME?.Invoke(this, EventArgs.Empty);
		Invalidate();
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			FGuye2CS4sI.Dispose();
		}
		base.Dispose(P_0);
	}

	[CompilerGenerated]
	private void tjwyeqq6hKx(object? _, EventArgs P_1)
	{
		if (Focused)
		{
			p9ayekb9l5E = !p9ayekb9l5E;
			Invalidate();
		}
	}

	static LicenseKeyInput()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
