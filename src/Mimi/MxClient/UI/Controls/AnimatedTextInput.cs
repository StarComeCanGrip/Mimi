using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal sealed class AnimatedTextInput : Control
{
	private readonly System.Windows.Forms.Timer sGVyiJs5smH;

	private string zyhyidHOETp;

	private bool Sd8yiYE0Z5Z;

	private float p1Vyi48Byey;

	[CompilerGenerated]
	private int DWeyieFO5IE;

	[CompilerGenerated]
	private bool pT9yiiAdgEj;

	[CompilerGenerated]
	private string QPcyiFI7YdG;

	[CompilerGenerated]
	private bool fTSyi7Nm8sH;

	[CompilerGenerated]
	private EventHandler? w2byinrNui2;

	public event EventHandler? ulvyiDd6717
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = w2byinrNui2;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref w2byinrNui2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = w2byinrNui2;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref w2byinrNui2, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	public AnimatedTextInput()
	{
		sGVyiJs5smH = new System.Windows.Forms.Timer
		{
			Interval = 530
		};
		zyhyidHOETp = "";
		p1Vyi48Byey = 1f;
		DWeyieFO5IE = 32;
		pT9yiiAdgEj = true;
		QPcyiFI7YdG = "";
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		base.TabStop = true;
		BackColor = Color.FromArgb(14, 13, 11);
		Cursor = Cursors.IBeam;
		base.Height = 34;
		sGVyiJs5smH.Tick += delegate
		{
			if (Focused)
			{
				Sd8yiYE0Z5Z = !Sd8yiYE0Z5Z;
				Invalidate();
			}
		};
	}

	[SpecialName]
	[CompilerGenerated]
	public int vrqyiyaRh6n()
	{
		return DWeyieFO5IE;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Ir8yigiWwSR(int P_0)
	{
		DWeyieFO5IE = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool RmVyi0svQXy()
	{
		return pT9yiiAdgEj;
	}

	[SpecialName]
	[CompilerGenerated]
	public void JtlyiEdPKJT(bool P_0)
	{
		pT9yiiAdgEj = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string sE3yiK9rv46()
	{
		return QPcyiFI7YdG;
	}

	[SpecialName]
	[CompilerGenerated]
	public void WlFyiPc1p8V(string P_0)
	{
		QPcyiFI7YdG = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool tuQyi6v6Uxm()
	{
		return fTSyi7Nm8sH;
	}

	[SpecialName]
	[CompilerGenerated]
	public void NbPyio5X6cm(bool P_0)
	{
		fTSyi7Nm8sH = P_0;
	}

	[SpecialName]
	public string Ni5yiSLcCva()
	{
		return zyhyidHOETp;
	}

	[SpecialName]
	public void Q4byix3jB2U(string P_0)
	{
		zyhyidHOETp = cibyezcIc8c(P_0);
		w2byinrNui2?.Invoke(this, EventArgs.Empty);
		Invalidate();
	}

	[SpecialName]
	public float npfyirCK1kx()
	{
		return p1Vyi48Byey;
	}

	[SpecialName]
	public void H9syi5MQJvl(float P_0)
	{
		if (P_0 > 0f)
		{
			p1Vyi48Byey = P_0;
			Invalidate();
		}
	}

	private string cibyezcIc8c(string? raw)
	{
		if (string.IsNullOrEmpty(raw))
		{
			return "";
		}
		StringBuilder stringBuilder = new StringBuilder(raw.Length);
		int num = 0;
		char c = '\0';
		while (true)
		{
			int num2 = 11;
			while (true)
			{
				int num3 = num2;
				while (true)
				{
					switch (num3)
					{
					case 11:
						num = 0;
						goto case 8;
					case 1:
						c = raw[num];
						if (c < '0' || c > '9')
						{
							goto case 5;
						}
						goto case 6;
					default:
						return stringBuilder.ToString();
					case 2:
					case 9:
						if (c < 'a')
						{
							goto case 12;
						}
						goto case 7;
					case 12:
					case 14:
						num++;
						goto case 8;
					case 5:
						if (!RmVyi0svQXy())
						{
							goto case 12;
						}
						goto case 3;
					case 8:
					case 13:
						if (num < raw.Length)
						{
							goto case 1;
						}
						goto default;
					case 4:
						if (c <= 'Z')
						{
							goto end_IL_019f;
						}
						goto case 2;
					case 7:
						if (c > 'z')
						{
							goto case 12;
						}
						goto case 6;
					case 3:
						if (c < 'A')
						{
							goto case 2;
						}
						goto case 4;
					case 6:
					case 15:
					case 23:
						stringBuilder.Append(char.ToUpperInvariant(c));
						if (stringBuilder.Length >= vrqyiyaRh6n())
						{
							goto default;
						}
						goto case 12;
					case 1003:
						continue;
					case 10:
						break;
					}
					goto end_IL_01b0;
					end_IL_019f:
					break;
				}
				num2 = 23;
				continue;
				end_IL_01b0:
				break;
			}
		}
	}

	protected override void OnResize(EventArgs P_0)
	{
		base.OnResize(P_0);
		using GraphicsPath path = LauncherDrawingTheme.AGjsJcoASl(new RectangleF(0f, 0f, base.Width, base.Height), 8f * p1Vyi48Byey);
		base.Region = new Region(path);
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		graphics.Clear(ClientSkinPalette.HasSkin ? ClientSkinPalette.Panel : BackColor);
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		graphics.ScaleTransform(p1Vyi48Byey, p1Vyi48Byey);
		float num = (float)base.Width / p1Vyi48Byey;
		float num2 = (float)base.Height / p1Vyi48Byey;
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
		Color color = (tuQyi6v6Uxm() ? LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.XcLTotdgjL, 225) : ((!ClientSkinPalette.HasSkin) ? (Focused ? LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OZ3sQW3yRZ(), 215) : LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 70)) : ((!Focused) ? ClientSkinPalette.Edge : ClientSkinPalette.Accent)));
		using (Pen pen = new Pen(color, 1f))
		{
			using GraphicsPath path2 = LauncherDrawingTheme.AGjsJcoASl(rectangleF, 8f);
			graphics.DrawPath(pen, path2);
		}
		Font font = LauncherDrawingTheme.d6Ls5EiKVm(11.5f);
		float num3 = 12f;
		float p_ = (num2 - font.GetHeight(graphics)) / 2f;
		string text = ((zyhyidHOETp.Length <= 0) ? sE3yiK9rv46() : zyhyidHOETp);
		string p_2 = text;
		Color color2 = (ClientSkinPalette.HasSkin ? ((zyhyidHOETp.Length == 0) ? ClientSkinPalette.Muted : ClientSkinPalette.Text) : ((zyhyidHOETp.Length != 0) ? LauncherDrawingTheme.zwYsklbTWh() : LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OgassWGul9(), 110)));
		Color p_3 = color2;
		LauncherDrawingTheme.cAoseO7Jgf(graphics, p_2, font, p_3, num3, p_, 1.6f);
		if (!Focused || !Sd8yiYE0Z5Z)
		{
			return;
		}
		float num4 = num3 + LauncherDrawingTheme.NdAs44SqO3(graphics, zyhyidHOETp, font, 1.6f) + 1f;
		using Pen pen2 = new Pen(LauncherDrawingTheme.OZ3sQW3yRZ(), 1.2f);
		graphics.DrawLine(pen2, num4, 9f, num4, num2 - 9f);
	}

	protected override void OnMouseDown(MouseEventArgs P_0)
	{
		Focus();
		Sd8yiYE0Z5Z = true;
		Invalidate();
		base.OnMouseDown(P_0);
	}

	protected override void OnGotFocus(EventArgs P_0)
	{
		base.OnGotFocus(P_0);
		Sd8yiYE0Z5Z = true;
		sGVyiJs5smH.Start();
		Invalidate();
	}

	protected override void OnLostFocus(EventArgs P_0)
	{
		base.OnLostFocus(P_0);
		Sd8yiYE0Z5Z = false;
		sGVyiJs5smH.Stop();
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
			if (zyhyidHOETp.Length > 0)
			{
				string text = zyhyidHOETp;
				zyhyidHOETp = text.Substring(0, text.Length - 1);
				w2byinrNui2?.Invoke(this, EventArgs.Empty);
				Invalidate();
			}
			P_0.Handled = true;
			P_0.SuppressKeyPress = true;
		}
		else if (P_0.Control && P_0.KeyCode == Keys.V)
		{
			try
			{
				if (Clipboard.ContainsText())
				{
					Q4byix3jB2U(Clipboard.GetText());
				}
			}
			catch
			{
			}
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
		if (((keyChar >= '0' && keyChar <= '9') || (RmVyi0svQXy() && ((keyChar >= 'A' && keyChar <= 'Z') || (keyChar >= 'a' && keyChar <= 'z')))) && zyhyidHOETp.Length < vrqyiyaRh6n())
		{
			zyhyidHOETp += char.ToUpperInvariant(keyChar);
			w2byinrNui2?.Invoke(this, EventArgs.Empty);
			Invalidate();
		}
		P_0.Handled = true;
		base.OnKeyPress(P_0);
	}

	[CompilerGenerated]
	private void mkiyibrhc2d(object? _, EventArgs P_1)
	{
		if (Focused)
		{
			Sd8yiYE0Z5Z = !Sd8yiYE0Z5Z;
			Invalidate();
		}
	}

	static AnimatedTextInput()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
