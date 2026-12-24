using System;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal sealed class DelayedTooltipController : IDisposable
{
	private sealed class RichTooltipForm : ClientSurfaceForm
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		private struct CallbackScope10_0
		{
			public Graphics KdnKMbwCgO0;

			public RichTooltipForm lyMKMyHIgsf;

			public StringFormat viJKMgli4Rk;
		}

		private Font ypjHCnLkC5D;

		private string O4OHCaaHbO4;

		private CharacterRange[] VqgHC33ZFUA;

		private CharacterRange[] B3wHCVFlxab;

		protected override bool ShowWithoutActivation => true;

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.ExStyle |= 134217760;
				return createParams;
			}
		}

		public RichTooltipForm()
		{
			ypjHCnLkC5D = ClientThemeManager.gZXy04AfbNg(12f);
			O4OHCaaHbO4 = "";
			VqgHC33ZFUA = Array.Empty<CharacterRange>();
			B3wHCVFlxab = Array.Empty<CharacterRange>();
			base.AutoScaleMode = AutoScaleMode.None;
			base.FormBorderStyle = FormBorderStyle.None;
			base.ShowInTaskbar = false;
			base.StartPosition = FormStartPosition.Manual;
			BackColor = SystemColors.Info;
			ForeColor = SystemColors.InfoText;
			DoubleBuffered = true;
			base.Opacity = 0.998;
		}

		protected override void WndProc(ref Message P_0)
		{
			if (P_0.Msg == 132)
			{
				P_0.Result = new IntPtr(-1);
			}
			else
			{
				base.WndProc(ref P_0);
			}
		}

		public void JcRHCFeJMQc(string P_0, Size P_1, float P_2)
		{
			CallbackScope10_0 P_3 = new CallbackScope10_0
			{
				lyMKMyHIgsf = this
			};
			StrikethroughTextRenderer.PreparedText preparedText = StrikethroughTextRenderer.OE0zro8ujY(P_0);
			O4OHCaaHbO4 = preparedText.CleanText;
			VqgHC33ZFUA = (from span in SkillTraits.TipControlHighlights(O4OHCaaHbO4)
				select new CharacterRange(span.Start, span.Length)).ToArray();
			B3wHCVFlxab = preparedText.StrikeRanges;
			ypjHCnLkC5D = ClientThemeManager.gZXy04AfbNg(Math.Clamp(12f * P_2, 10f, 18f));
			P_3.KdnKMbwCgO0 = CreateGraphics();
			try
			{
				P_3.KdnKMbwCgO0.PageUnit = GraphicsUnit.Pixel;
				P_3.viJKMgli4Rk = StringFormat.GenericDefault;
				try
				{
					int num = Math.Max(1, P_1.Width - 16);
					int num2 = Math.Max(1, P_1.Height - 12);
					int num3 = Math.Min(num, (int)Math.Ceiling(ypjHCnLkC5D.Size * 25f));
					int num4 = Math.Clamp((int)Math.Ceiling(P_3.KdnKMbwCgO0.MeasureString(O4OHCaaHbO4, ypjHCnLkC5D, num3, P_3.viJKMgli4Rk).Width) + 1, 1, num3);
					int num5 = A8xHC7uy5nn(num4, ref P_3);
					if (num5 > num2)
					{
						num4 = num;
						num5 = A8xHC7uy5nn(num4, ref P_3);
						while (num5 > num2 && ypjHCnLkC5D.Size > 9f)
						{
							ypjHCnLkC5D = ClientThemeManager.gZXy04AfbNg(ypjHCnLkC5D.Size - 0.5f);
							num5 = A8xHC7uy5nn(num4, ref P_3);
						}
					}
					base.ClientSize = new Size(Math.Min(P_1.Width, num4 + 16), Math.Min(P_1.Height, num5 + 12));
					Invalidate();
				}
				finally
				{
					if (P_3.viJKMgli4Rk != null)
					{
						((IDisposable)P_3.viJKMgli4Rk).Dispose();
					}
				}
			}
			finally
			{
				if (P_3.KdnKMbwCgO0 != null)
				{
					((IDisposable)P_3.KdnKMbwCgO0).Dispose();
				}
			}
		}

		protected override void OnPaint(PaintEventArgs P_0)
		{
			Graphics graphics = P_0.Graphics;
			graphics.PageUnit = GraphicsUnit.Pixel;
			if (!ClientSkinPalette.HasSkin)
			{
				ControlPaint.DrawBorder(graphics, base.ClientRectangle, SystemColors.ControlDark, ButtonBorderStyle.Solid);
			}
			else
			{
				ClientSkinPalette.DrawSurface(graphics, base.ClientRectangle, ClientSkinPalette.Card, ClientSkinPalette.Radius);
			}
			Rectangle rectangle = Rectangle.Inflate(base.ClientRectangle, -8, -6);
			if (rectangle.Width <= 0 || rectangle.Height <= 0)
			{
				return;
			}
			if (B3wHCVFlxab.Length == 0 && VqgHC33ZFUA.Length == 0)
			{
				using (StringFormat format = StringFormat.GenericDefault)
				{
					using SolidBrush brush = new SolidBrush(ForeColor);
					graphics.DrawString(O4OHCaaHbO4, ypjHCnLkC5D, brush, rectangle, format);
					return;
				}
			}
			StrikethroughTextRenderer.tqMz5eIIOO(graphics, O4OHCaaHbO4, ypjHCnLkC5D, ForeColor, rectangle, B3wHCVFlxab, VqgHC33ZFUA);
		}

		[CompilerGenerated]
		private int A8xHC7uy5nn(int P_0, ref CallbackScope10_0 P_1)
		{
			return (int)Math.Ceiling(P_1.KdnKMbwCgO0.MeasureString(O4OHCaaHbO4, ypjHCnLkC5D, P_0, P_1.viJKMgli4Rk).Height) + 1;
		}

		static RichTooltipForm()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope10_0
	{
		public DelayedTooltipController VwgHCWHVbIp;

		public RichTooltipForm kN5HCqmZKRo;

		static CallbackScope10_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly Timer PiMMHB47tf;

	private Control? DmuM06h5wG;

	private string? QL8MEImEUC;

	private float laFMugQaU3;

	private Rectangle r2XMKRYULs;

	private RichTooltipForm? WcYMPRr1L0;

	[SpecialName]
	public Control? nSDMyUv1bS()
	{
		return DmuM06h5wG;
	}

	public DelayedTooltipController()
	{
		PiMMHB47tf = new Timer
		{
			Interval = 180
		};
		PiMMHB47tf.Tick += delegate
		{
			PiMMHB47tf.Stop();
			Ttso1dGG3B();
		};
	}

	public void JSWoAUWs1t(Control P_0, string? text, float P_2)
	{
		if (string.IsNullOrEmpty(text))
		{
			goYozcp2wv(P_0);
			return;
		}
		RichTooltipForm wcYMPRr1L;
		if (DmuM06h5wG == P_0 && QL8MEImEUC == text && laFMugQaU3 == P_2)
		{
			wcYMPRr1L = WcYMPRr1L0;
			if (wcYMPRr1L == null || !wcYMPRr1L.Visible || r2XMKRYULs.Contains(Cursor.Position))
			{
				return;
			}
		}
		if (DmuM06h5wG != P_0)
		{
			WcYMPRr1L0?.Hide();
		}
		DmuM06h5wG = P_0;
		QL8MEImEUC = text;
		laFMugQaU3 = P_2;
		wcYMPRr1L = WcYMPRr1L0;
		if (wcYMPRr1L != null && wcYMPRr1L.Visible)
		{
			Ttso1dGG3B();
			return;
		}
		PiMMHB47tf.Stop();
		PiMMHB47tf.Start();
	}

	private void Ttso1dGG3B()
	{
		CallbackScope10_0 CS_0024_003C_003E8__locals7 = new CallbackScope10_0();
		CS_0024_003C_003E8__locals7.VwgHCWHVbIp = this;
		Point position = Cursor.Position;
		Control dmuM06h5wG = DmuM06h5wG;
		if (dmuM06h5wG == null || dmuM06h5wG.IsDisposed || !dmuM06h5wG.Visible || QL8MEImEUC == null)
		{
			return;
		}
		if (dmuM06h5wG.RectangleToScreen(dmuM06h5wG.ClientRectangle).Contains(position))
		{
			Form form = dmuM06h5wG.FindForm();
			if (form != null && form.Visible)
			{
				if (WcYMPRr1L0 == null || WcYMPRr1L0.IsDisposed)
				{
					CS_0024_003C_003E8__locals7.kN5HCqmZKRo = (WcYMPRr1L0 = new RichTooltipForm());
					CS_0024_003C_003E8__locals7.kN5HCqmZKRo.DpiChanged += delegate
					{
						CS_0024_003C_003E8__locals7.kN5HCqmZKRo.BeginInvoke(delegate
						{
							if (!CS_0024_003C_003E8__locals7.kN5HCqmZKRo.IsDisposed && CS_0024_003C_003E8__locals7.kN5HCqmZKRo.Visible)
							{
								CS_0024_003C_003E8__locals7.VwgHCWHVbIp.Ttso1dGG3B();
							}
						});
					};
				}
				r2XMKRYULs = Screen.FromPoint(position).WorkingArea;
				WcYMPRr1L0.JcRHCFeJMQc(QL8MEImEUC, r2XMKRYULs.Size, laFMugQaU3);
				WcYMPRr1L0.Location = IIJof7votk(r2XMKRYULs, position, WcYMPRr1L0.Size);
				if (!WcYMPRr1L0.Visible)
				{
					WcYMPRr1L0.Show(form);
				}
				return;
			}
		}
		goYozcp2wv(dmuM06h5wG);
	}

	private static Point IIJof7votk(Rectangle P_0, Point P_1, Size P_2)
	{
		int x = Math.Clamp(P_1.X + 12, P_0.Left, P_0.Right - P_2.Width);
		int num = P_1.Y + 20;
		if (num + P_2.Height > P_0.Bottom)
		{
			num = P_1.Y - P_2.Height - 12;
		}
		if (num < P_0.Top)
		{
			num = Math.Clamp(P_1.Y, P_0.Top, P_0.Bottom - P_2.Height);
			if (P_1.X + 12 + P_2.Width <= P_0.Right)
			{
				x = P_1.X + 12;
			}
			else if (P_1.X - 12 - P_2.Width >= P_0.Left)
			{
				x = P_1.X - 12 - P_2.Width;
			}
		}
		return new Point(x, Math.Clamp(num, P_0.Top, P_0.Bottom - P_2.Height));
	}

	public void goYozcp2wv(Control P_0)
	{
		if (DmuM06h5wG == P_0)
		{
			PiMMHB47tf.Stop();
			WcYMPRr1L0?.Hide();
			DmuM06h5wG = null;
			QL8MEImEUC = null;
		}
	}

	public void Dispose()
	{
		PiMMHB47tf.Dispose();
		WcYMPRr1L0?.Dispose();
	}

	[CompilerGenerated]
	private void gfIMboq9yA(object? _, EventArgs P_1)
	{
		PiMMHB47tf.Stop();
		Ttso1dGG3B();
	}

	static DelayedTooltipController()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
