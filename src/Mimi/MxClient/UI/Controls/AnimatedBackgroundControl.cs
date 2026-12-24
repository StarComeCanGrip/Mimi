using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MxClient.UI.Rendering;
using Mimi.Deobfuscation;

using MxClient.UI.Layout;
using MxClient.UI.Theming;


namespace MxClient.UI.Controls;

internal sealed class AnimatedBackgroundControl : Control
{
	[CompilerGenerated]
	private float FDyDPcthxl;

	private Timer? hGAD6hdlF0;

	private RectangleF pyrDoxEVFK;

	private RectangleF RlIDMdZ35C;

	private long IGHDStINtf;

	private bool oeWDxOnv0O;

	private int evEDcJaKr9;

	public Action<Graphics>? lxJDrtUdqe;

	public Action<Point>? xfSD5oTJLD;

	public Action<Point, MouseButtons>? CkWDL9SjUI;

	public Action<Point, MouseButtons>? ncJD8yelZy;

	public Action? EHyDOft9CD;

	[SpecialName]
	[CompilerGenerated]
	public float lMTDEvMhq4()
	{
		return FDyDPcthxl;
	}

	[SpecialName]
	[CompilerGenerated]
	public void rXeDu32xvc(float P_0)
	{
		FDyDPcthxl = P_0;
	}

	public void CckDyTrlav()
	{
		Rectangle j3NyH470GU = ClientControlLayoutDefaults.j3NyH470GU9;
		Invalidate(Rectangle.FromLTRB(0, (int)Math.Floor((float)j3NyH470GU.Top * lMTDEvMhq4()), base.ClientSize.Width, (int)Math.Ceiling((float)j3NyH470GU.Bottom * lMTDEvMhq4())));
	}

	public void ywbDgZfS4T(Graphics P_0, Rectangle P_1)
	{
		if (!ClientSkinPalette.HasSkin)
		{
			hGAD6hdlF0?.Stop();
			oeWDxOnv0O = false;
			return;
		}
		if (evEDcJaKr9 != ClientSkinPalette.Revision)
		{
			evEDcJaKr9 = ClientSkinPalette.Revision;
			oeWDxOnv0O = false;
			hGAD6hdlF0?.Stop();
		}
		RectangleF rectangleF = new RectangleF(P_1.X + 8, P_1.Bottom - 3, Math.Max(4, P_1.Width - 16), 2f);
		if (oeWDxOnv0O)
		{
			if (RlIDMdZ35C != rectangleF)
			{
				pyrDoxEVFK = fXEDHnO0QP();
				RlIDMdZ35C = rectangleF;
				IGHDStINtf = Environment.TickCount64;
				if (ClientSkinPalette.MotionDuration > 0)
				{
					if (hGAD6hdlF0 == null)
					{
						hGAD6hdlF0 = new Timer
						{
							Interval = 16
						};
						hGAD6hdlF0.Tick += delegate
						{
							if (ClientSkinPalette.HasSkin && base.Visible)
							{
								Form? form = FindForm();
								if (form == null || form.WindowState != FormWindowState.Minimized)
								{
									if (Environment.TickCount64 - IGHDStINtf < ClientSkinPalette.MotionDuration)
									{
										goto IL_0099;
									}
								}
							}
							hGAD6hdlF0.Stop();
							goto IL_0099;
							IL_0099:
							Rectangle rectangle = Rectangle.Ceiling(RectangleF.Union(pyrDoxEVFK, RlIDMdZ35C));
							Invalidate(new Rectangle((int)((float)rectangle.X * lMTDEvMhq4()), (int)((float)rectangle.Y * lMTDEvMhq4()), (int)Math.Ceiling((float)rectangle.Width * lMTDEvMhq4()) + 2, (int)Math.Ceiling((float)rectangle.Height * lMTDEvMhq4()) + 2));
						};
					}
					hGAD6hdlF0.Start();
				}
			}
		}
		else
		{
			pyrDoxEVFK = (RlIDMdZ35C = rectangleF);
			oeWDxOnv0O = true;
		}
		using SolidBrush brush = new SolidBrush(ClientSkinPalette.Accent);
		P_0.FillRectangle(brush, fXEDHnO0QP());
	}

	private RectangleF fXEDHnO0QP()
	{
		float num2 = ((ClientSkinPalette.MotionDuration <= 0) ? 1f : Math.Clamp((float)(Environment.TickCount64 - IGHDStINtf) / (float)ClientSkinPalette.MotionDuration, 0f, 1f));
		num2 = 1f - (1f - num2) * (1f - num2) * (1f - num2);
		return new RectangleF(pyrDoxEVFK.X + (RlIDMdZ35C.X - pyrDoxEVFK.X) * num2, RlIDMdZ35C.Y, pyrDoxEVFK.Width + (RlIDMdZ35C.Width - pyrDoxEVFK.Width) * num2, RlIDMdZ35C.Height);
	}

	public AnimatedBackgroundControl()
	{
		FDyDPcthxl = 1f;
		evEDcJaKr9 = -1;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = Color.White;
	}

	protected override void WndProc(ref Message P_0)
	{
		if (GdiTextRenderer.vbuylOnhvlG(P_0.Msg))
		{
			using (GdiTextRenderer.SavedDeviceContext xOfZTu0aoN7ic3NwqSrI = GdiTextRenderer.XroylYKjRFs(this, in P_0))
			{
				if (!xOfZTu0aoN7ic3NwqSrI.WasSaved)
				{
					P_0.Result = IntPtr.Zero;
				}
				else
				{
					base.WndProc(ref P_0);
				}
				return;
			}
		}
		base.WndProc(ref P_0);
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Action<Graphics> action = lxJDrtUdqe;
		if (action == null)
		{
			return;
		}
		if (!(Math.Abs(lMTDEvMhq4() - 1f) < 0.001f) && base.Width > 0)
		{
			if (base.Height > 0)
			{
				Graphics graphics = P_0.Graphics;
				GraphicsState gstate = graphics.Save();
				bool aTsyEGDDJNF = ClientThemeManager.aTsyEGDDJNF;
				float l13yEocK6jZ = ClientThemeManager.l13yEocK6jZ;
				try
				{
					graphics.SmoothingMode = SmoothingMode.AntiAlias;
					graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
					graphics.TextRenderingHint = (GdiTextRenderer.zZxylqxPknd() ? TextRenderingHint.AntiAliasGridFit : TextRenderingHint.ClearTypeGridFit);
					graphics.ScaleTransform(lMTDEvMhq4(), lMTDEvMhq4());
					ClientThemeManager.aTsyEGDDJNF = true;
					ClientThemeManager.l13yEocK6jZ = lMTDEvMhq4();
					action(graphics);
					return;
				}
				finally
				{
					ClientThemeManager.aTsyEGDDJNF = aTsyEGDDJNF;
					ClientThemeManager.l13yEocK6jZ = l13yEocK6jZ;
					graphics.Restore(gstate);
				}
			}
		}
		action(P_0.Graphics);
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			Timer? timer = hGAD6hdlF0;
			if (timer != null)
			{
				timer.Dispose();
			}
		}
		base.Dispose(P_0);
	}

	protected override void OnMouseMove(MouseEventArgs P_0)
	{
		xfSD5oTJLD?.Invoke(P_0.Location);
		base.OnMouseMove(P_0);
	}

	protected override void OnMouseDown(MouseEventArgs P_0)
	{
		CkWDL9SjUI?.Invoke(P_0.Location, P_0.Button);
		base.OnMouseDown(P_0);
	}

	protected override void OnMouseUp(MouseEventArgs P_0)
	{
		ncJD8yelZy?.Invoke(P_0.Location, P_0.Button);
		base.OnMouseUp(P_0);
	}

	protected override void OnMouseLeave(EventArgs P_0)
	{
		EHyDOft9CD?.Invoke();
		base.OnMouseLeave(P_0);
	}

	[CompilerGenerated]
	private void R45D0t1flR(object? _, EventArgs P_1)
	{
		if (ClientSkinPalette.HasSkin && base.Visible)
		{
			Form? form = FindForm();
			if (form == null || form.WindowState != FormWindowState.Minimized)
			{
				if (Environment.TickCount64 - IGHDStINtf < ClientSkinPalette.MotionDuration)
				{
					goto IL_0099;
				}
			}
		}
		hGAD6hdlF0.Stop();
		goto IL_0099;
		IL_0099:
		Rectangle rectangle = Rectangle.Ceiling(RectangleF.Union(pyrDoxEVFK, RlIDMdZ35C));
		Invalidate(new Rectangle((int)((float)rectangle.X * lMTDEvMhq4()), (int)((float)rectangle.Y * lMTDEvMhq4()), (int)Math.Ceiling((float)rectangle.Width * lMTDEvMhq4()) + 2, (int)Math.Ceiling((float)rectangle.Height * lMTDEvMhq4()) + 2));
	}

	static AnimatedBackgroundControl()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
