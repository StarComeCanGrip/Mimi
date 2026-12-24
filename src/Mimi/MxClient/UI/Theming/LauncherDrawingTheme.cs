using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Mimi.Deobfuscation;

namespace MxClient.UI.Theming;

internal static class LauncherDrawingTheme
{
	public static readonly Color ublT6DtwGd;

	public static readonly Color XcLTotdgjL;

	public static readonly Color xvmTMOYJNN;

	private static readonly Dictionary<(string, float, FontStyle), Font> t2uTSOuRdQ;

	private static Bitmap? oLTTxT8N7T;

	private static (int, int) m3kTceLbxM;

	private static Bitmap? FG8TrJdybE;

	private static Bitmap? jgwT54qttj;

	private static int flETLMZN5e;

	private static readonly ColorMatrix wRCT854qgx;

	private static readonly string[] CGGTOX0KRv;

	private static readonly string[] fotTDUyrco;

	private static readonly string[] StarLabels;

	private static readonly int[][] l9NTdSwwiW;

	[SpecialName]
	public static Color XVmsU52UeI()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return Color.FromArgb(7, 10, 16);
		}
		return ClientSkinPalette.Background;
	}

	[SpecialName]
	public static Color jdQstMESLq()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return Color.FromArgb(13, 18, 32);
		}
		return ClientSkinPalette.Panel;
	}

	[SpecialName]
	public static Color Ll4sC3bVXR()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return Color.FromArgb(21, 28, 44);
		}
		return ClientSkinPalette.Selected;
	}

	[SpecialName]
	public static Color JiIsXClNhl()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return Color.FromArgb(216, 179, 106);
		}
		return ClientSkinPalette.Accent;
	}

	[SpecialName]
	public static Color OZ3sQW3yRZ()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return Color.FromArgb(240, 220, 168);
		}
		return ClientSkinPalette.Text;
	}

	[SpecialName]
	public static Color ebns2DCbOe()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return Color.FromArgb(140, 115, 64);
		}
		return ClientSkinPalette.Muted;
	}

	[SpecialName]
	public static Color zwYsklbTWh()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return Color.FromArgb(242, 234, 218);
		}
		return ClientSkinPalette.Text;
	}

	[SpecialName]
	public static Color OgassWGul9()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return Color.FromArgb(200, 194, 180);
		}
		return ClientSkinPalette.Muted;
	}

	[SpecialName]
	public static Color u3jsAEsLPA()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return Color.FromArgb(124, 132, 148);
		}
		return ClientSkinPalette.Muted;
	}

	[SpecialName]
	public static Color X9qsf7G4U7()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return Color.FromArgb(20, 25, 34);
		}
		return ClientSkinPalette.Card;
	}

	[SpecialName]
	public static Color pSATbrHbhV()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return zwYsklbTWh();
		}
		return Color.FromArgb(235, 244, 255);
	}

	[SpecialName]
	public static Color tklTgkCdXr()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return OgassWGul9();
		}
		return Color.FromArgb(198, 215, 239);
	}

	[SpecialName]
	public static Color pEUT0NISv2()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return JiIsXClNhl();
		}
		return Color.FromArgb(166, 202, 255);
	}

	[SpecialName]
	public static Color VPQTulljrr()
	{
		if (!ClientThemeManager.DGayE0bpXES)
		{
			return Color.FromArgb(27, 116, 76);
		}
		return Color.FromArgb(131, 218, 177);
	}

	[SpecialName]
	public static Color cGJTPshNmw()
	{
		if (!ClientThemeManager.DGayE0bpXES)
		{
			return Color.FromArgb(184, 61, 42);
		}
		return Color.FromArgb(255, 171, 162);
	}

	public static void KQHsSjt528(Graphics P_0, string P_1, Font P_2, Color P_3, float P_4, float P_5, float P_6 = 0f)
	{
		if (ClientSkinPalette.HasSkin)
		{
			cAoseO7Jgf(P_0, P_1, P_2, Color.FromArgb(170, Color.Black), P_4, P_5 + 1f, P_6);
		}
		cAoseO7Jgf(P_0, P_1, P_2, P_3, P_4, P_5, P_6);
	}

	public static void QBIsxG7b5X(Graphics P_0, string P_1, Font P_2, Brush P_3, float P_4, float P_5, float P_6 = 0f)
	{
		if (ClientSkinPalette.HasSkin)
		{
			cAoseO7Jgf(P_0, P_1, P_2, Color.FromArgb(170, Color.Black), P_4, P_5 + 1f, P_6);
		}
		AUisiBsMkK(P_0, P_1, P_2, P_3, P_4, P_5, P_6);
	}

	public static Font piSscO7GGc(float P_0, FontStyle P_1 = FontStyle.Regular)
	{
		return st8sL1UESw("Noto Serif SC", P_0, P_1);
	}

	public static Font uIwsrX8s8c(float P_0, FontStyle P_1 = FontStyle.Regular)
	{
		return st8sL1UESw("Noto Sans SC", P_0, P_1);
	}

	public static Font d6Ls5EiKVm(float P_0)
	{
		return st8sL1UESw("Cascadia Mono", P_0);
	}

	public static Font st8sL1UESw(string P_0, float P_1, FontStyle P_2 = FontStyle.Regular)
	{
		(string, float, FontStyle) key = (P_0, P_1, P_2);
		if (!t2uTSOuRdQ.TryGetValue(key, out var value))
		{
			try
			{
				value = new Font(P_0, P_1, P_2, GraphicsUnit.Pixel);
			}
			catch
			{
				value = new Font("Microsoft YaHei UI", P_1, P_2, GraphicsUnit.Pixel);
			}
			t2uTSOuRdQ[key] = value;
			return value;
		}
		return value;
	}

	public static Color HwJs8YSXjn(Color P_0, int P_1)
	{
		return Color.FromArgb(Math.Clamp(P_1, 0, 255), P_0.R, P_0.G, P_0.B);
	}

	public static void KFusO4bsRt(Graphics P_0, PointF P_1, float P_2, float P_3, Color P_4, int P_5)
	{
		if (P_2 <= 0f || P_3 <= 0f)
		{
			return;
		}
		using GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddEllipse(P_1.X - P_2, P_1.Y - P_3, P_2 * 2f, P_3 * 2f);
		PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
		pathGradientBrush.CenterPoint = P_1;
		pathGradientBrush.CenterColor = Color.FromArgb(Math.Clamp(P_5, 0, 255), P_4);
		pathGradientBrush.SurroundColors = new Color[1] { Color.FromArgb(0, P_4) };
		using PathGradientBrush brush = pathGradientBrush;
		P_0.FillPath(brush, graphicsPath);
	}

	public static void D64sDPI9ye(Graphics P_0, PointF P_1, float P_2)
	{
		RectangleF rect = new RectangleF(P_1.X - P_2, P_1.Y - P_2, P_2 * 2f, P_2 * 2f);
		using (GraphicsPath graphicsPath = new GraphicsPath())
		{
			graphicsPath.AddEllipse(rect);
			PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
			pathGradientBrush.CenterPoint = new PointF(P_1.X - P_2 * 0.35f, P_1.Y - P_2 * 0.35f);
			pathGradientBrush.CenterColor = Color.FromArgb(205, 38, 52, 78);
			pathGradientBrush.SurroundColors = new Color[1] { Color.FromArgb(255, 6, 9, 15) };
			using PathGradientBrush brush = pathGradientBrush;
			P_0.FillPath(brush, graphicsPath);
		}
		using (Pen pen = new Pen(HwJs8YSXjn(Color.FromArgb(216, 179, 106), 70), 1f))
		{
			P_0.DrawArc(pen, rect, 150f, 120f);
		}
		using Pen pen2 = new Pen(HwJs8YSXjn(Color.FromArgb(216, 179, 106), 30), 1f);
		P_0.DrawEllipse(pen2, P_1.X - P_2 * 1.45f, P_1.Y - P_2 * 0.32f, P_2 * 2.9f, P_2 * 0.64f);
	}

	public static GraphicsPath AGjsJcoASl(RectangleF P_0, float P_1)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		float num = Math.Min(P_1 * 2f, Math.Min(P_0.Width, P_0.Height));
		if (num <= 0.5f)
		{
			graphicsPath.AddRectangle(P_0);
			return graphicsPath;
		}
		graphicsPath.AddArc(P_0.X, P_0.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(P_0.Right - num, P_0.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(P_0.Right - num, P_0.Bottom - num, num, num, 0f, 90f);
		graphicsPath.AddArc(P_0.X, P_0.Bottom - num, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	public static void NtysddYMBp(Graphics P_0, RectangleF P_1, float P_2, int P_3 = 18)
	{
		using (SolidBrush brush = new SolidBrush(Color.FromArgb(Math.Clamp(P_3, 0, 40), 0, 0, 0)))
		{
			using GraphicsPath path = AGjsJcoASl(RectangleF.Inflate(P_1, 1.5f, 1.5f), P_2 + 1.5f);
			P_0.FillPath(brush, path);
		}
		using SolidBrush brush2 = new SolidBrush(Color.FromArgb(Math.Clamp(P_3 / 3, 0, 16), 0, 0, 0));
		using GraphicsPath path2 = AGjsJcoASl(RectangleF.Inflate(P_1, 5f, 5f), P_2 + 5f);
		P_0.FillPath(brush2, path2);
	}

	public static void o3lsY17wC4(Graphics P_0, RectangleF P_1, float P_2, int P_3 = 0, Color? P_4 = null, Bitmap? frost = null)
	{
		if (ClientSkinPalette.HasSkin)
		{
			NtysddYMBp(P_0, P_1, P_2);
			ClientSkinPalette.DrawSurface(P_0, Rectangle.Round(P_1), ClientSkinPalette.Panel, Math.Max(1, (int)Math.Round(P_2)));
			return;
		}
		NtysddYMBp(P_0, P_1, P_2);
		if (frost != null)
		{
			using Region region = P_0.Clip;
			using (GraphicsPath path = AGjsJcoASl(P_1, P_2))
			{
				P_0.SetClip(path, CombineMode.Intersect);
			}
			using ImageAttributes imageAttributes = new ImageAttributes();
			imageAttributes.SetColorMatrix(wRCT854qgx);
			P_0.DrawImage(frost, new Rectangle(0, 0, frost.Width, frost.Height), 0, 0, frost.Width, frost.Height, GraphicsUnit.Pixel, imageAttributes);
			P_0.SetClip(region, CombineMode.Replace);
		}
		using (LinearGradientBrush brush = new LinearGradientBrush(new RectangleF(P_1.X, P_1.Y, Math.Max(1f, P_1.Width), Math.Max(1f, P_1.Height)), Color.FromArgb(17 + P_3 * 5, 246, 239, 226), Color.FromArgb(5 + P_3 * 2, 217, 226, 238), LinearGradientMode.Vertical))
		{
			using GraphicsPath path2 = AGjsJcoASl(P_1, P_2);
			P_0.FillPath(brush, path2);
		}
		float num = Math.Min(P_1.Height * 0.55f, 84f);
		using (LinearGradientBrush brush2 = new LinearGradientBrush(new RectangleF(P_1.X, P_1.Y, Math.Max(1f, P_1.Width), Math.Max(1f, num)), Color.FromArgb(18 + P_3 * 6, 255, 255, 255), Color.FromArgb(0, 255, 255, 255), LinearGradientMode.Vertical))
		{
			using GraphicsPath path3 = AGjsJcoASl(new RectangleF(P_1.X, P_1.Y, P_1.Width, num), P_2);
			P_0.FillPath(brush2, path3);
		}
		using Pen pen = new Pen(P_4 ?? Color.FromArgb(86 + P_3 * 26, 216, 179, 106), 1f);
		using GraphicsPath path4 = AGjsJcoASl(RectangleF.Inflate(P_1, -0.5f, -0.5f), P_2);
		P_0.DrawPath(pen, path4);
	}

	public static float NdAs44SqO3(Graphics P_0, string P_1, Font P_2, float P_3)
	{
		if (string.IsNullOrEmpty(P_1))
		{
			return 0f;
		}
		float num = 0f;
		for (int i = 0; i < P_1.Length; i++)
		{
			num += P_0.MeasureString(P_1[i].ToString(), P_2, PointF.Empty, StringFormat.GenericTypographic).Width + P_3;
		}
		return Math.Max(0f, num - P_3);
	}

	public static void cAoseO7Jgf(Graphics P_0, string P_1, Font P_2, Color P_3, float P_4, float P_5, float P_6 = 0f)
	{
		using SolidBrush p_ = new SolidBrush(P_3);
		AUisiBsMkK(P_0, P_1, P_2, p_, P_4, P_5, P_6);
	}

	public static void AUisiBsMkK(Graphics P_0, string P_1, Font P_2, Brush P_3, float P_4, float P_5, float P_6 = 0f)
	{
		if (!string.IsNullOrEmpty(P_1))
		{
			float num = P_4;
			for (int i = 0; i < P_1.Length; i++)
			{
				string text = P_1[i].ToString();
				P_0.DrawString(text, P_2, P_3, num, P_5, StringFormat.GenericTypographic);
				num += P_0.MeasureString(text, P_2, PointF.Empty, StringFormat.GenericTypographic).Width + P_6;
			}
		}
	}

	public static void TO0sFCaAyX(Graphics P_0, string P_1, Font P_2, Color P_3, RectangleF P_4, float P_5 = 0f)
	{
		float num = NdAs44SqO3(P_0, P_1, P_2, P_5);
		float p_ = P_4.Y + (P_4.Height - P_2.GetHeight(P_0)) / 2f;
		cAoseO7Jgf(P_0, P_1, P_2, P_3, P_4.X + (P_4.Width - num) / 2f, p_, P_5);
	}

	public static void GdXs7ta3Ag(Graphics P_0, string P_1, Font P_2, Color P_3, float P_4, float P_5, float P_6 = 1.2f)
	{
		cAoseO7Jgf(P_0, P_1, P_2, P_3, P_4, P_5, P_6);
	}

	public static void pxOsnoMpgQ(Graphics P_0, float P_1, float P_2, float P_3, Color P_4)
	{
		using Pen pen = new Pen(P_4, 1f);
		P_0.DrawLine(pen, P_1, P_2 + 0.5f, P_1 + P_3, P_2 + 0.5f);
	}

	public static void HG3sabVOhe(Graphics P_0, RectangleF P_1, Color P_2)
	{
		using Pen pen = new Pen(P_2, 1f);
		P_0.DrawRectangle(pen, P_1.X + 0.5f, P_1.Y + 0.5f, P_1.Width - 1f, P_1.Height - 1f);
	}

	public static void xkIs3epUj5(Graphics P_0, float P_1, float P_2, float P_3, Color P_4)
	{
		using Pen pen = new Pen(P_4, 1f);
		P_0.DrawLine(pen, P_1 + 0.5f, P_2, P_1 + 0.5f, P_2 + P_3);
	}

	public static void gZgsVbSJ4B(Graphics P_0, RectangleF P_1, Color P_2, float P_3 = 12f, float P_4 = 6f)
	{
		using Pen pen = new Pen(P_2, 1f);
		float num = P_1.X + P_4;
		float num2 = P_1.Y + P_4;
		float num3 = P_1.Right - P_4;
		float num4 = P_1.Bottom - P_4;
		P_0.DrawLine(pen, num, num2, num + P_3, num2);
		P_0.DrawLine(pen, num, num2, num, num2 + P_3);
		P_0.DrawLine(pen, num3 - P_3, num2, num3, num2);
		P_0.DrawLine(pen, num3, num2, num3, num2 + P_3);
		P_0.DrawLine(pen, num, num4 - P_3, num, num4);
		P_0.DrawLine(pen, num, num4, num + P_3, num4);
		P_0.DrawLine(pen, num3 - P_3, num4, num3, num4);
		P_0.DrawLine(pen, num3, num4 - P_3, num3, num4);
	}

	public static Bitmap zxAslcAu8B(int P_0, int P_1)
	{
		if (oLTTxT8N7T != null)
		{
			(int, int) tuple = m3kTceLbxM;
			if (tuple.Item1 == P_0 && tuple.Item2 == P_1)
			{
				return oLTTxT8N7T;
			}
		}
		Bitmap bitmap = new Bitmap(P_0, P_1);
		using (Graphics graphics = Graphics.FromImage(bitmap))
		{
			graphics.SmoothingMode = SmoothingMode.AntiAlias;
			using (LinearGradientBrush brush = new LinearGradientBrush(new Rectangle(0, 0, P_0, P_1), Color.FromArgb(21, 28, 44), Color.FromArgb(7, 10, 16), LinearGradientMode.Vertical))
			{
				graphics.FillRectangle(brush, 0, 0, P_0, P_1);
			}
			using (GraphicsPath graphicsPath = new GraphicsPath())
			{
				graphicsPath.AddEllipse(320, -50, 760, 760);
				PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
				pathGradientBrush.CenterColor = Color.FromArgb(24, 156, 126, 70);
				pathGradientBrush.SurroundColors = new Color[1] { Color.FromArgb(0, 156, 126, 70) };
				using PathGradientBrush brush2 = pathGradientBrush;
				graphics.FillPath(brush2, graphicsPath);
			}
			Random random = new Random(20261027);
			for (int i = 0; i < 260; i++)
			{
				float x = (float)(random.NextDouble() * (double)P_0);
				float y = (float)(random.NextDouble() * (double)P_1);
				int alpha = 14 + random.Next(52);
				float num = (float)(0.7 + random.NextDouble() * 1.5);
				using SolidBrush brush3 = new SolidBrush((random.Next(4) == 0) ? Color.FromArgb(alpha, 240, 216, 168) : Color.FromArgb(alpha, 220, 230, 242));
				graphics.FillEllipse(brush3, x, y, num, num);
			}
			(float, float, float)[] array = new(float, float, float)[5]
			{
				(188f, 92f, 9f),
				(826f, 148f, 11f),
				(980f, 470f, 7f),
				(302f, 604f, 8f),
				(612f, 74f, 6f)
			};
			for (int j = 0; j < array.Length; j++)
			{
				var (num2, num3, num4) = array[j];
				using SolidBrush brush4 = new SolidBrush(Color.FromArgb(120, 244, 228, 192));
				graphics.FillEllipse(brush4, num2 - 1.2f, num3 - 1.2f, 2.4f, 2.4f);
				using Pen pen = new Pen(Color.FromArgb(38, 244, 228, 192), 0.9f);
				graphics.DrawLine(pen, num2 - num4, num3, num2 + num4, num3);
				graphics.DrawLine(pen, num2, num3 - num4, num2, num3 + num4);
			}
			for (int k = 1; k < 9; k++)
			{
				using Pen pen2 = new Pen(Color.FromArgb(7, 216, 179, 106), 1f);
				graphics.DrawLine(pen2, 0f, (float)(k * P_1) / 9f, P_0, (float)(k * P_1) / 9f);
				graphics.DrawLine(pen2, (float)(k * P_0) / 12f, 0f, (float)(k * P_0) / 12f, P_1);
			}
			using GraphicsPath graphicsPath2 = new GraphicsPath();
			graphicsPath2.AddRectangle(new Rectangle(0, 0, P_0, P_1));
			PathGradientBrush pathGradientBrush2 = new PathGradientBrush(graphicsPath2);
			pathGradientBrush2.CenterColor = Color.FromArgb(0, 0, 0, 0);
			pathGradientBrush2.SurroundColors = new Color[1] { Color.FromArgb(150, 0, 0, 0) };
			using PathGradientBrush brush5 = pathGradientBrush2;
			graphics.FillPath(brush5, graphicsPath2);
		}
		oLTTxT8N7T?.Dispose();
		oLTTxT8N7T = bitmap;
		m3kTceLbxM = (P_0, P_1);
		return bitmap;
	}

	public static Bitmap KtfsILfBvX(int P_0, int P_1)
	{
		if (FG8TrJdybE != null && FG8TrJdybE.Width == P_0 && FG8TrJdybE.Height == P_1)
		{
			return FG8TrJdybE;
		}
		Bitmap bitmap = new Bitmap(P_0, P_1, PixelFormat.Format32bppArgb);
		Random random = new Random(90210);
		BitmapData bitmapData = bitmap.LockBits(new Rectangle(0, 0, P_0, P_1), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
		try
		{
			byte[] array = new byte[Math.Abs(bitmapData.Stride) * P_1];
			int num = bitmapData.Stride / 4;
			int num2 = P_0 * P_1;
			for (int i = 0; i < num2 / 6; i++)
			{
				int num3 = random.Next(num2);
				int num4 = num3 % P_0;
				int num5 = num3 / P_0;
				int num6 = 3 + random.Next(7);
				int num7 = num5 * num + num4 * 4;
				array[num7 + 2] = (byte)((array[num7 + 1] = (array[num7] = (byte)(180 + random.Next(60)))) - 10);
				array[num7 + 3] = (byte)num6;
			}
			Marshal.Copy(array, 0, bitmapData.Scan0, array.Length);
		}
		finally
		{
			bitmap.UnlockBits(bitmapData);
		}
		FG8TrJdybE?.Dispose();
		FG8TrJdybE = bitmap;
		return bitmap;
	}

	public static Bitmap bdDsW5GmCq(Bitmap P_0, int P_1)
	{
		if (jgwT54qttj == null || flETLMZN5e != P_1 || jgwT54qttj.Width != P_0.Width || jgwT54qttj.Height != P_0.Height)
		{
			int width = P_0.Width;
			int height = P_0.Height;
			using Bitmap bitmap = new Bitmap(Math.Max(1, width / 6), Math.Max(1, height / 6));
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.InterpolationMode = InterpolationMode.HighQualityBilinear;
				graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
				graphics.DrawImage(P_0, 0, 0, bitmap.Width, bitmap.Height);
			}
			Bitmap bitmap2 = new Bitmap(width, height);
			using (Graphics graphics2 = Graphics.FromImage(bitmap2))
			{
				graphics2.InterpolationMode = InterpolationMode.HighQualityBicubic;
				graphics2.PixelOffsetMode = PixelOffsetMode.HighQuality;
				graphics2.DrawImage(bitmap, 0, 0, width, height);
			}
			jgwT54qttj?.Dispose();
			jgwT54qttj = bitmap2;
			flETLMZN5e = P_1;
			return bitmap2;
		}
		return jgwT54qttj;
	}

	public static void msAsqj41HC(Graphics P_0, PointF P_1, float P_2, bool P_3)
	{
		int num = (P_3 ? 52 : 34);
		using (Pen pen = new Pen(Color.FromArgb(num, 216, 179, 106), 1f))
		{
			P_0.DrawArc(pen, P_1.X - P_2, P_1.Y - P_2, P_2 * 2f, P_2 * 2f, 96f, 168f);
			P_0.DrawArc(pen, P_1.X - P_2 + 14f, P_1.Y - P_2 + 14f, (P_2 - 14f) * 2f, (P_2 - 14f) * 2f, 100f, 160f);
		}
		Random random = new Random(7717);
		int num2 = 0;
		do
		{
			double num3 = (96.0 + (double)num2 * 6.4) * Math.PI / 180.0;
			float num4 = P_2 - 14f + (float)(random.NextDouble() * 26.0 - 13.0);
			float x = P_1.X + (float)Math.Cos(num3) * num4;
			float y = P_1.Y + (float)Math.Sin(num3) * num4;
			using (SolidBrush brush = new SolidBrush(Color.FromArgb(num + 26, 240, 218, 172)))
			{
				P_0.FillEllipse(brush, x, y, 1.6f, 1.6f);
			}
			num2++;
		}
		while (num2 < 26);
	}

	public static void OuPsvHIq14(Graphics P_0, PointF P_1, float P_2, float P_3)
	{
		using GraphicsPath graphicsPath = new GraphicsPath();
		graphicsPath.AddEllipse(P_1.X - P_2, P_1.Y - P_3, P_2 * 2f, P_3 * 2f);
		PathGradientBrush pathGradientBrush = new PathGradientBrush(graphicsPath);
		pathGradientBrush.CenterColor = Color.FromArgb(30, 179, 64, 47);
		pathGradientBrush.SurroundColors = new Color[1] { Color.FromArgb(0, 179, 64, 47) };
		using PathGradientBrush brush = pathGradientBrush;
		P_0.FillPath(brush, graphicsPath);
	}

	public static void XabsB8if5Z(Graphics P_0, PointF P_1, float P_2, bool P_3)
	{
		Color color = Color.FromArgb(P_3 ? 96 : 58, 216, 179, 106);
		Color color2 = Color.FromArgb(P_3 ? 44 : 26, 216, 179, 106);
		using (Pen pen = new Pen(color2, 1f))
		{
			P_0.DrawEllipse(pen, P_1.X - P_2, P_1.Y - P_2, P_2 * 2f, P_2 * 2f);
		}
		using (Pen pen2 = new Pen(color, 1f))
		{
			P_0.DrawEllipse(pen2, P_1.X - P_2 + 8f, P_1.Y - P_2 + 8f, (P_2 - 8f) * 2f, (P_2 - 8f) * 2f);
		}
		using (Pen pen3 = new Pen(color2, 1f))
		{
			P_0.DrawEllipse(pen3, P_1.X - P_2 * 0.62f, P_1.Y - P_2 * 0.62f, P_2 * 1.24f, P_2 * 1.24f);
		}
		Font p_ = piSscO7GGc(11.5f);
		piSscO7GGc(9.5f);
		piSscO7GGc(10f);
		for (int i = 0; i < 12; i++)
		{
			double num = (double)(i * 30 - 90) * Math.PI / 180.0;
			float num2 = (float)Math.Cos(num);
			float num3 = (float)Math.Sin(num);
			using (Pen pen4 = new Pen(Color.FromArgb(P_3 ? 54 : 32, 216, 179, 106), 1f))
			{
				P_0.DrawLine(pen4, P_1.X + num2 * (P_2 - 10f), P_1.Y + num3 * (P_2 - 10f), P_1.X + num2 * (P_2 - 58f), P_1.Y + num3 * (P_2 - 58f));
			}
			string p_2 = CGGTOX0KRv[i];
			float num4 = NdAs44SqO3(P_0, p_2, p_, 1.2f);
			cAoseO7Jgf(P_0, p_2, p_, Color.FromArgb(P_3 ? 205 : 140, 216, 198, 162), P_1.X + num2 * (P_2 - 44f) - num4 / 2f, P_1.Y + num3 * (P_2 - 44f) - 6f, 1.2f);
			using Pen pen5 = new Pen(Color.FromArgb(P_3 ? 96 : 60, 226, 200, 150), 1.4f);
			P_0.DrawLine(pen5, P_1.X + num2 * (P_2 - 11f), P_1.Y + num3 * (P_2 - 11f), P_1.X + num2 * (P_2 - 19f), P_1.Y + num3 * (P_2 - 19f));
		}
		Font p_3 = piSscO7GGc(10f);
		for (int j = 0; j < StarLabels.Length; j++)
		{
			double num5 = (double)(j * 90 + 45) * Math.PI / 180.0;
			float num6 = (float)Math.Cos(num5);
			float num7 = (float)Math.Sin(num5);
			float num8 = P_2 - 56f;
			float num9 = NdAs44SqO3(P_0, StarLabels[j], p_3, 1.2f);
			cAoseO7Jgf(P_0, StarLabels[j], p_3, Color.FromArgb(P_3 ? 128 : 84, 218, 196, 148), P_1.X + num6 * num8 - num9 / 2f, P_1.Y + num7 * num8 - 5f, 1.2f);
		}
		for (int k = 0; k < 28; k++)
		{
			double num10 = ((double)k * 12.857142857142858 - 90.0) * Math.PI / 180.0;
			float num11 = (float)Math.Cos(num10);
			float num12 = (float)Math.Sin(num10);
			float num13 = P_2 - 80f;
			using SolidBrush brush = new SolidBrush(Color.FromArgb(P_3 ? 66 : 40, 238, 226, 196));
			P_0.FillEllipse(brush, P_1.X + num11 * num13 - 1f, P_1.Y + num12 * num13 - 1f, 2f, 2f);
		}
		for (int l = 0; l < 8; l++)
		{
			double num14 = (double)(l * 45 - 90) * Math.PI / 180.0;
			float x = P_1.X + (float)Math.Cos(num14) * (P_2 + 24f);
			float y = P_1.Y + (float)Math.Sin(num14) * (P_2 + 24f);
			dNqsjcTFN3(P_0, new PointF(x, y), l9NTdSwwiW[l], P_3 ? 80 : 44);
		}
		using (Pen pen6 = new Pen(Color.FromArgb(P_3 ? 54 : 30, 216, 179, 106), 1f))
		{
			P_0.DrawLine(pen6, P_1.X - 22f, P_1.Y, P_1.X + 22f, P_1.Y);
			P_0.DrawLine(pen6, P_1.X, P_1.Y - 22f, P_1.X, P_1.Y + 22f);
		}
		using SolidBrush brush2 = new SolidBrush(Color.FromArgb(P_3 ? 150 : 90, 232, 206, 146));
		P_0.FillEllipse(brush2, P_1.X - 2.4f, P_1.Y - 2.4f, 4.8f, 4.8f);
	}

	private static void dNqsjcTFN3(Graphics P_0, PointF P_1, int[] P_2, int P_3)
	{
		using Pen pen = new Pen(Color.FromArgb(P_3, 216, 179, 106), 1.7f);
		int num = 0;
		do
		{
			float num2 = P_1.Y - 5.4f + (float)num * 5.4f;
			if (P_2[num] == 1)
			{
				P_0.DrawLine(pen, P_1.X - 9f, num2, P_1.X + 9f, num2);
			}
			else
			{
				P_0.DrawLine(pen, P_1.X - 9f, num2, P_1.X - 2.4f, num2);
				P_0.DrawLine(pen, P_1.X + 2.4f, num2, P_1.X + 9f, num2);
			}
			num++;
		}
		while (num < 3);
	}

	public static void XqusZkqM9P(Graphics P_0, RectangleF P_1, string P_2, bool P_3 = false)
	{
		using (SolidBrush brush = new SolidBrush(P_3 ? Color.FromArgb(232, 60, 110, 92) : Color.FromArgb(232, ublT6DtwGd)))
		{
			using GraphicsPath path = AGjsJcoASl(P_1, 3f);
			P_0.FillPath(brush, path);
		}
		using (Pen pen = new Pen(Color.FromArgb(120, 255, 236, 208), 1f))
		{
			using GraphicsPath path2 = AGjsJcoASl(RectangleF.Inflate(P_1, -2.2f, -2.2f), 2f);
			P_0.DrawPath(pen, path2);
		}
		Font p_ = piSscO7GGc(P_1.Height * 0.52f);
		float num = NdAs44SqO3(P_0, P_2, p_, 2.5f);
		cAoseO7Jgf(P_0, P_2, p_, Color.FromArgb(235, 255, 244, 226), P_1.X + (P_1.Width - num) / 2f, P_1.Y + P_1.Height * 0.19f, 2.5f);
	}

	static LauncherDrawingTheme()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		ublT6DtwGd = Color.FromArgb(179, 64, 47);
		XcLTotdgjL = Color.FromArgb(201, 80, 60);
		xvmTMOYJNN = Color.FromArgb(116, 183, 155);
		t2uTSOuRdQ = new Dictionary<(string, float, FontStyle), Font>();
		flETLMZN5e = -1;
		wRCT854qgx = new ColorMatrix(new float[5][]
		{
			new float[5] { 1f, 0f, 0f, 0f, 0f },
			new float[5] { 0f, 1f, 0f, 0f, 0f },
			new float[5] { 0f, 0f, 1f, 0f, 0f },
			new float[5] { 0f, 0f, 0f, 0.62f, 0f },
			new float[5] { 0.02f, 0.02f, 0.02f, 0f, 1f }
		});
		CGGTOX0KRv = new string[12]
		{
			"命宫", "兄弟", "夫妻", "子女", "财帛", "疾厄", "迁移", "交友", "官禄", "田宅",
			"福德", "父母"
		};
		fotTDUyrco = new string[12]
		{
			"子", "丑", "寅", "卯", "辰", "巳", "午", "未", "申", "酉",
			"戌", "亥"
		};
		StarLabels = new string[4] { "紫微", "天枢", "太阳", "太阴" };
		l9NTdSwwiW = new int[8][]
		{
			new int[3] { 1, 1, 1 },
			new int[3] { 1, 1, 0 },
			new int[3] { 1, 0, 1 },
			new int[3] { 1, 0, 0 },
			new int[3] { 0, 1, 1 },
			new int[3] { 0, 1, 0 },
			new int[3] { 0, 0, 1 },
			new int[3]
		};
	}
}
