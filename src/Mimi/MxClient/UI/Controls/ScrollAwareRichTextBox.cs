using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Rendering;

namespace MxClient.UI.Controls;

internal sealed class ScrollAwareRichTextBox : RichTextBox
{
	private struct NativeRectangle
	{
		public int sdm0dz5YlSf;

		public int cXl0Yb9gseH;

		public int ahI0Yy7o0nr;

		public int goL0Yg3Jc3o;
	}

	private struct ScrollInfo
	{
		public uint pfd0Y0Mt5sr;

		public uint nZ10YELhWp1;

		public int lVi0YulIaSH;

		public int aRm0YKiyRYr;

		public uint pdv0YPvxRDa;

		public int iaE0YGIY8GR;

		public int hm60Y6lp5pF;
	}

	private struct CharacterRange
	{
		public int hiq0YMNv5PK;

		public int xgO0YSZwUnF;
	}

	private struct RichTextFormatRange
	{
		public nint K6y0YcnWxpx;

		public nint xUr0YrEpT1W;

		public NativeRectangle Kjg0Y5R7jbS;

		public NativeRectangle N5V0YLp2rSB;

		public CharacterRange Cm60Y8VTAKX;
	}

	[CompilerGenerated]
	private bool ki5yxbf7FIV;

	[SpecialName]
	[CompilerGenerated]
	internal bool PYWyS1W0AcZ()
	{
		return ki5yxbf7FIV;
	}

	[SpecialName]
	[CompilerGenerated]
	private void Kw4ySfdqKAg(bool P_0)
	{
		ki5yxbf7FIV = P_0;
	}

	internal void cVGySUixIcy()
	{
		Kw4ySfdqKAg(P_0: true);
		if (base.IsHandleCreated && base.ClientSize.Height > 0)
		{
			uxuyS2jr9Sm(base.Handle, 277, new IntPtr(7), IntPtr.Zero);
			if (TextLength != 0)
			{
				base.SelectionStart = TextLength;
				SelectionLength = 0;
				ScrollToCaret();
			}
		}
	}

	protected override void OnClientSizeChanged(EventArgs P_0)
	{
		base.OnClientSizeChanged(P_0);
		if (PYWyS1W0AcZ() && base.IsHandleCreated && base.ClientSize.Height > 0)
		{
			cVGySUixIcy();
			if (!base.IsDisposed && base.IsHandleCreated)
			{
				Size clientSize = base.ClientSize;
				uxuyS2jr9Sm(base.Handle, 5, IntPtr.Zero, new IntPtr((clientSize.Height << 16) | (clientSize.Width & 0xFFFF)));
				cVGySUixIcy();
			}
		}
	}

	private bool hrJySmGRL0w()
	{
		ScrollInfo scrollInfo = new ScrollInfo
		{
			pfd0Y0Mt5sr = (uint)Marshal.SizeOf<ScrollInfo>()
		};
		scrollInfo.nZ10YELhWp1 = 7u;
		ScrollInfo P_ = scrollInfo;
		if (!sxbySNvEMLB(base.Handle, 1, ref P_) || P_.pdv0YPvxRDa == 0 || P_.iaE0YGIY8GR + P_.pdv0YPvxRDa < P_.aRm0YKiyRYr)
		{
			Point pt = new Point(base.ClientSize.Width - 1, base.ClientSize.Height - 1);
			if (TextLength == 0)
			{
				return true;
			}
			if (pt.X >= 0 && pt.Y >= 0)
			{
				return GetCharIndexFromPosition(pt) >= TextLength - 1;
			}
			return false;
		}
		return true;
	}

	protected override void WndProc(ref Message P_0)
	{
		if (!GdiTextRenderer.lxkylDCMu9f(in P_0) || P_0.WParam == IntPtr.Zero)
		{
			int num = (int)((P_0.Msg == 277) ? (((IntPtr)P_0.WParam).ToInt64() & 0xFFFF) : (-1));
			bool flag = P_0.Msg == 514 || (P_0.Msg == 512 && (((IntPtr)P_0.WParam).ToInt64() & 1) != 0);
			int num2;
			switch ((Keys)((P_0.Msg == 256) ? ((IntPtr)P_0.WParam).ToInt32() : 0))
			{
			case Keys.A:
				num2 = (((Control.ModifierKeys & Keys.Control) != 0) ? 1 : 0);
				break;
			default:
				num2 = 0;
				break;
			case Keys.Prior:
			case Keys.Next:
			case Keys.End:
			case Keys.Home:
			case Keys.Left:
			case Keys.Up:
			case Keys.Right:
			case Keys.Down:
				num2 = 1;
				break;
			}
			bool flag2 = (byte)num2 != 0;
			base.WndProc(ref P_0);
			if (num != 7)
			{
				if (base.IsHandleCreated && (P_0.Msg == 522 || (num >= 0 && num != 8) || flag || flag2))
				{
					Kw4ySfdqKAg((!(flag || flag2) || SelectionLength == 0) && hrJySmGRL0w());
				}
			}
			else
			{
				Kw4ySfdqKAg(P_0: true);
			}
			return;
		}
		if ((((IntPtr)P_0.LParam).ToInt64() & 1) == 0L || base.Visible)
		{
			using (GdiTextRenderer.SavedDeviceContext savedDeviceContext = GdiTextRenderer.XroylYKjRFs(this, in P_0))
			{
				if (!savedDeviceContext.WasSaved)
				{
					P_0.Result = IntPtr.Zero;
				}
				else
				{
					if (P_0.Msg == 791 && (((IntPtr)P_0.LParam).ToInt64() & 2) != 0)
					{
						nint lParam = P_0.LParam;
						try
						{
							P_0.LParam = new IntPtr(2);
							base.WndProc(ref P_0);
						}
						finally
						{
							P_0.LParam = lParam;
						}
					}
					if (!GdiTextRenderer.PDDylJtPgsR(P_0.WParam, base.ClientRectangle, dTHyStUQT90))
					{
						DqrySCFg6yI(P_0.WParam);
					}
					P_0.Result = IntPtr.Zero;
				}
				return;
			}
		}
		P_0.Result = IntPtr.Zero;
	}

	private bool dTHyStUQT90(Graphics P_0)
	{
		nint hdc = P_0.GetHdc();
		try
		{
			return DqrySCFg6yI(hdc);
		}
		finally
		{
			P_0.ReleaseHdc(hdc);
		}
	}

	internal bool eU9ySwyjju9(Graphics P_0)
	{
		using (SolidBrush brush = new SolidBrush(BackColor))
		{
			P_0.FillRectangle(brush, new Rectangle(Point.Empty, base.Size));
		}
		if (base.IsHandleCreated && !base.IsDisposed)
		{
			nint hdc = P_0.GetHdc();
			try
			{
				uxuyS2jr9Sm(base.Handle, 791, hdc, new IntPtr(2));
				return DqrySCFg6yI(hdc);
			}
			finally
			{
				P_0.ReleaseHdc(hdc);
			}
		}
		return true;
	}

	private bool DqrySCFg6yI(nint P_0)
	{
		Rectangle clientRectangle = base.ClientRectangle;
		if (clientRectangle.Width > 0 && clientRectangle.Height > 0)
		{
			int num = J2BySsVesPq(P_0);
			if (num == 0)
			{
				return false;
			}
			bool result;
			try
			{
				if (o99ySTqscqq(P_0, clientRectangle.Left, clientRectangle.Top, clientRectangle.Right, clientRectangle.Bottom) != 0)
				{
					using (Graphics graphics = Graphics.FromHdc(P_0))
					{
						using SolidBrush brush = new SolidBrush(BackColor);
						graphics.FillRectangle(brush, clientRectangle);
					}
					int textLength = TextLength;
					if (textLength != 0)
					{
						int num2 = et9ySXekJ0S();
						int value = ((IntPtr)uxuyS2jr9Sm(base.Handle, 187, new IntPtr(num2), IntPtr.Zero)).ToInt32();
						value = Math.Clamp(value, 0, textLength);
						if (value != textLength)
						{
							Point positionFromCharIndex = GetPositionFromCharIndex(value);
							int charIndexFromPosition = GetCharIndexFromPosition(new Point(clientRectangle.Right - 1, clientRectangle.Bottom - 1));
							int lineNumber = GetLineFromCharIndex(charIndexFromPosition) + 1;
							int firstCharIndexFromLine = GetFirstCharIndexFromLine(lineNumber);
							int num3 = ((firstCharIndexFromLine > value) ? Math.Min(firstCharIndexFromLine, textLength) : textLength);
							NativeRectangle P_1 = default(NativeRectangle);
							RqCyS9hLkxv(base.Handle, 178, IntPtr.Zero, ref P_1);
							Rectangle p_ = Rectangle.FromLTRB(P_1.sdm0dz5YlSf, P_1.cXl0Yb9gseH, P_1.ahI0Yy7o0nr, P_1.goL0Yg3Jc3o);
							if (p_.Width <= 0 || p_.Height <= 0)
							{
								p_ = clientRectangle;
							}
							p_.X = positionFromCharIndex.X;
							p_.Y = positionFromCharIndex.Y;
							p_.Height = Math.Max(1, clientRectangle.Bottom - p_.Top + Math.Max(1, Font.Height * 2));
							int num4 = DGCySpBqeVC(P_0, 88);
							int num5 = DGCySpBqeVC(P_0, 90);
							if (num4 <= 0)
							{
								num4 = base.DeviceDpi;
							}
							if (num5 <= 0)
							{
								num5 = base.DeviceDpi;
							}
							RichTextFormatRange P_2 = new RichTextFormatRange
							{
								K6y0YcnWxpx = P_0,
								xUr0YrEpT1W = P_0,
								Kjg0Y5R7jbS = y7aySQtGHm4(p_, num4, num5),
								N5V0YLp2rSB = y7aySQtGHm4(clientRectangle, num4, num5),
								Cm60Y8VTAKX = new CharacterRange
								{
									hiq0YMNv5PK = value,
									xgO0YSZwUnF = num3
								}
							};
							if (((IntPtr)DjCySkxGscU(base.Handle, 1081, new IntPtr(1), ref P_2)).ToInt64() <= value)
							{
								using Graphics graphics2 = Graphics.FromHdc(P_0);
								using SolidBrush brush2 = new SolidBrush(BackColor);
								graphics2.FillRectangle(brush2, clientRectangle);
								qIFySReXven(graphics2, clientRectangle, num2, num3);
							}
							result = true;
						}
						else
						{
							result = true;
						}
					}
					else
					{
						result = true;
					}
				}
				else
				{
					result = false;
				}
			}
			finally
			{
				try
				{
					uxuyS2jr9Sm(base.Handle, 1081, IntPtr.Zero, IntPtr.Zero);
				}
				finally
				{
					if (num != 0)
					{
						uwuySA8HBcc(P_0, num);
					}
				}
			}
			return result;
		}
		return true;
	}

	internal void by7yShNKDG6(Graphics P_0, Point P_1)
	{
		Rectangle rectangle = new Rectangle(P_1, base.ClientSize);
		GraphicsState gstate = P_0.Save();
		try
		{
			using SolidBrush brush = new SolidBrush(BackColor);
			P_0.FillRectangle(brush, rectangle);
			if (base.IsHandleCreated && !base.IsDisposed && TextLength != 0)
			{
				P_0.SetClip(rectangle, CombineMode.Intersect);
				qIFySReXven(P_0, rectangle, et9ySXekJ0S(), TextLength);
			}
		}
		finally
		{
			P_0.Restore(gstate);
		}
	}

	private int et9ySXekJ0S()
	{
		return Math.Max(0, ((IntPtr)uxuyS2jr9Sm(base.Handle, 206, IntPtr.Zero, IntPtr.Zero)).ToInt32());
	}

	private void qIFySReXven(Graphics P_0, Rectangle P_1, int P_2, int P_3)
	{
		string text = Text;
		int num = Math.Min(P_3, text.Length);
		using SolidBrush p_ = new SolidBrush(ForeColor);
		using StringFormat p_2 = new StringFormat(StringFormat.GenericTypographic)
		{
			FormatFlags = StringFormatFlags.NoWrap
		};
		int num2 = P_2;
		while (true)
		{
			int firstCharIndexFromLine = GetFirstCharIndexFromLine(num2);
			if (firstCharIndexFromLine < 0 || firstCharIndexFromLine >= num)
			{
				break;
			}
			Point positionFromCharIndex = GetPositionFromCharIndex(firstCharIndexFromLine);
			if (positionFromCharIndex.Y >= P_1.Height)
			{
				break;
			}
			int firstCharIndexFromLine2 = GetFirstCharIndexFromLine(num2 + 1);
			int num3 = ((firstCharIndexFromLine2 > firstCharIndexFromLine) ? Math.Min(firstCharIndexFromLine2, num) : num);
			int height = ((firstCharIndexFromLine2 > firstCharIndexFromLine && firstCharIndexFromLine2 <= TextLength) ? Math.Max(1, GetPositionFromCharIndex(firstCharIndexFromLine2).Y - positionFromCharIndex.Y) : Font.Height);
			int num4 = firstCharIndexFromLine;
			GdiTextRenderer.nqFylLUu7o7(P_0, text.Substring(num4, num3 - num4).TrimEnd('\r', '\n'), Font, p_, new Rectangle(P_1.X + positionFromCharIndex.X, P_1.Y + positionFromCharIndex.Y, P_1.Width - positionFromCharIndex.X, height), p_2);
			num2++;
		}
	}

	private static NativeRectangle y7aySQtGHm4(Rectangle P_0, int P_1, int P_2)
	{
		return new NativeRectangle
		{
			sdm0dz5YlSf = (int)Math.Round((double)P_0.Left * 1440.0 / (double)P_1),
			cXl0Yb9gseH = (int)Math.Round((double)P_0.Top * 1440.0 / (double)P_2),
			ahI0Yy7o0nr = (int)Math.Round((double)P_0.Right * 1440.0 / (double)P_1),
			goL0Yg3Jc3o = (int)Math.Round((double)P_0.Bottom * 1440.0 / (double)P_2)
		};
	}

	[DllImport("user32.dll", EntryPoint = "GetScrollInfo", ExactSpelling = true)]
	private static extern bool sxbySNvEMLB(nint P_0, int P_1, ref ScrollInfo P_2);

	[DllImport("user32.dll", EntryPoint = "SendMessageW", ExactSpelling = true)]
	private static extern nint uxuyS2jr9Sm(nint P_0, int P_1, nint P_2, nint P_3);

	[DllImport("user32.dll", EntryPoint = "SendMessageW", ExactSpelling = true)]
	private static extern nint RqCyS9hLkxv(nint P_0, int P_1, nint P_2, ref NativeRectangle P_3);

	[DllImport("user32.dll", EntryPoint = "SendMessageW", ExactSpelling = true)]
	private static extern nint DjCySkxGscU(nint P_0, int P_1, nint P_2, ref RichTextFormatRange P_3);

	[DllImport("gdi32.dll", EntryPoint = "GetDeviceCaps", ExactSpelling = true)]
	private static extern int DGCySpBqeVC(nint P_0, int P_1);

	[DllImport("gdi32.dll", EntryPoint = "SaveDC", ExactSpelling = true)]
	private static extern int J2BySsVesPq(nint P_0);

	[DllImport("gdi32.dll", EntryPoint = "IntersectClipRect", ExactSpelling = true)]
	private static extern int o99ySTqscqq(nint P_0, int P_1, int P_2, int P_3, int P_4);

	[DllImport("gdi32.dll", EntryPoint = "RestoreDC", ExactSpelling = true)]
	[return: MarshalAs(UnmanagedType.Bool)]
	private static extern bool uwuySA8HBcc(nint P_0, int P_1);

	public ScrollAwareRichTextBox()
	{
		ki5yxbf7FIV = true;
	}

	static ScrollAwareRichTextBox()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
