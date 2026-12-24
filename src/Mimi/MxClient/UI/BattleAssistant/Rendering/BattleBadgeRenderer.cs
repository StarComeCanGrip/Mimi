using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.UI.Recovered;
using MxClient.UI.Theming;

namespace MxClient.UI.Rendering;

internal static class BattleBadgeRenderer
{
	private static readonly Color lkTo9MBP4K;

	private static readonly Font vP8okYfBrm;

	private static readonly Point[] ewjopEbOjW;

	public static string PnAoXVWQUW(BattleBadgeViewModel P_0)
	{
		bool flag;
		switch (P_0.Key)
		{
		default:
			flag = false;
			break;
		case "healing_rate_down":
		case "healing_rate_up":
		case "healing_block":
			flag = true;
			break;
		}
		if (flag)
		{
			return BattleMarkTextNormalizer.eqZHI9t2mUv(P_0.Tip);
		}
		return BattleMarkTextNormalizer.oQ0HIsyA2cq(P_0.Key, (!string.IsNullOrEmpty(P_0.Tip)) ? P_0.Tip : P_0.Text, P_0.Count, P_0.Summary);
	}

	public static void EB6oRVgXcR(Graphics P_0, Rectangle P_1, BattleBadgeViewModel P_2, Image? icon)
	{
		if (!P_2.ShowIcon)
		{
			return;
		}
		if (icon == null)
		{
			Color color = ((P_2.Back.A > 0) ? P_2.Back : (ClientSkinPalette.HasSkin ? ClientSkinPalette.Accent : lkTo9MBP4K));
			if (!ClientSkinPalette.HasSkin)
			{
				ClientThemeManager.caEy0MiDoZg(P_0, color, P_1);
			}
			else
			{
				ClientSkinPalette.DrawAccent(P_0, P_1, color);
			}
			string text = PnAoXVWQUW(P_2);
			object obj = ((text.Length > 0) ? text : "标记");
			string p_ = MarkIcons.FallbackText((string)obj);
			if (ClientThemeManager.onhyE6hUXmo || ClientThemeManager.aTsyEGDDJNF || GdiTextRenderer.zZxylqxPknd())
			{
				ClientThemeManager.AcZy0eWxiPe(P_0, p_, ClientThemeManager.TCUyEgya343, P_1, Color.White, P_5: true);
			}
			else
			{
				DpiTextMetrics.erUyMgry6Mk(P_0, p_, ClientThemeManager.TCUyEgya343, P_1, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding);
			}
		}
		else
		{
			PixelAlignedImageRenderer.Jl72jdLPgw(P_0, icon, P_1);
		}
		if (string.IsNullOrEmpty(P_2.Count))
		{
			return;
		}
		Rectangle rectangle = P_1;
		if (P_2.Key == "zhanye")
		{
			rectangle = CardBadgeLayout.ZhanYeCountSlot(P_1);
			if (!ClientSkinPalette.HasSkin)
			{
				ClientThemeManager.QaAy05P3mxZ(P_0, Color.FromArgb(36, 49, 64), rectangle, 2);
			}
			else
			{
				ClientSkinPalette.DrawAccent(P_0, rectangle, ClientSkinPalette.Accent, 2);
			}
		}
		K62oNeItp1(P_0, rectangle, P_2.Count, P_2.CountColor ?? Color.White, P_2.Key == "zhanye");
	}

	public static void JBIoQUZvgk(Graphics P_0, Rectangle P_1, int P_2)
	{
		Color p_ = Color.FromArgb(233, 233, 233);
		Color p_2 = Color.FromArgb(191, 191, 191);
		if (!ClientSkinPalette.HasSkin)
		{
			ClientThemeManager.caEy0MiDoZg(P_0, p_, P_1);
			ClientThemeManager.LDNy0SFnJZh(P_0, p_2, P_1.X, P_1.Y, P_1.Width, 1);
			ClientThemeManager.LDNy0SFnJZh(P_0, p_2, P_1.X, P_1.Bottom - 1, P_1.Width, 1);
			ClientThemeManager.LDNy0SFnJZh(P_0, p_2, P_1.X, P_1.Y, 1, P_1.Height);
			ClientThemeManager.LDNy0SFnJZh(P_0, p_2, P_1.Right - 1, P_1.Y, 1, P_1.Height);
			ClientThemeManager.tXRy0YFbY7q(P_0, "+" + P_2, P_1, Color.FromArgb(68, 68, 68), P_4: true);
		}
		else
		{
			ClientSkinPalette.DrawSurface(P_0, P_1, ClientSkinPalette.Selected, 4);
			ClientThemeManager.tXRy0YFbY7q(P_0, "+" + P_2, P_1, ClientSkinPalette.Text, P_4: true);
		}
	}

	internal static void K62oNeItp1(Graphics P_0, Rectangle P_1, string P_2, Color P_3, bool P_4 = false)
	{
		Font irpyEHcFZJN = ClientThemeManager.irpyEHcFZJN;
		using StringFormat stringFormat = StringFormat.GenericTypographic;
		SizeF sizeF = P_0.MeasureString(P_2, irpyEHcFZJN, PointF.Empty, stringFormat);
		if (sizeF.IsEmpty)
		{
			return;
		}
		float num = ((!P_4) ? 2f : 0f);
		float num2 = num;
		float num3 = Math.Min(1f, Math.Min(((float)P_1.Width - num2) / sizeF.Width, ((float)P_1.Height - num2) / sizeF.Height));
		using SolidBrush solidBrush = new SolidBrush(Color.FromArgb(238, 16, 18, 22));
		using SolidBrush solidBrush2 = new SolidBrush(P_3);
		GraphicsState gstate = P_0.Save();
		try
		{
			P_0.SetClip(P_1, CombineMode.Intersect);
			P_0.TranslateTransform(P_4 ? ((float)P_1.Left + ((float)P_1.Width - sizeF.Width * num3) / 2f) : ((float)(P_1.Right - 1) - sizeF.Width * num3), P_4 ? ((float)P_1.Top + ((float)P_1.Height - sizeF.Height * num3) / 2f) : ((float)P_1.Bottom - sizeF.Height * num3));
			P_0.ScaleTransform(num3, num3);
			P_0.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
			if (!P_4)
			{
				Point[] array = ewjopEbOjW;
				for (int i = 0; i < array.Length; i++)
				{
					Point point = array[i];
					P_0.DrawString(P_2, irpyEHcFZJN, point.IsEmpty ? solidBrush2 : solidBrush, new PointF(point.X, point.Y), stringFormat);
				}
			}
			else
			{
				P_0.DrawString(P_2, irpyEHcFZJN, solidBrush2, PointF.Empty, stringFormat);
			}
		}
		finally
		{
			P_0.Restore(gstate);
		}
	}

	internal static void Hryo2XS2Wy(Graphics P_0, Rectangle P_1, string P_2, Color P_3)
	{
		Color color = Color.FromArgb(238, 16, 18, 22);
		Point[] array = ewjopEbOjW;
		for (int i = 0; i < array.Length; i++)
		{
			Point point = array[i];
			Rectangle p_ = new Rectangle(P_1.X + point.X, P_1.Y + point.Y, P_1.Width, P_1.Height);
			Color color2 = ((!point.IsEmpty) ? color : P_3);
			Color p_2 = color2;
			if (ClientThemeManager.onhyE6hUXmo || ClientThemeManager.aTsyEGDDJNF || GdiTextRenderer.zZxylqxPknd())
			{
				ClientThemeManager.AcZy0eWxiPe(P_0, P_2, vP8okYfBrm, p_, p_2, P_5: true);
			}
			else
			{
				DpiTextMetrics.erUyMgry6Mk(P_0, P_2, vP8okYfBrm, p_, p_2, TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding);
			}
		}
	}

	static BattleBadgeRenderer()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		lkTo9MBP4K = Color.FromArgb(138, 75, 8);
		vP8okYfBrm = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8f, FontStyle.Bold);
		ewjopEbOjW = new Point[5]
		{
			new Point(-1, 0),
			new Point(1, 0),
			new Point(0, -1),
			new Point(0, 1),
			Point.Empty
		};
	}
}
