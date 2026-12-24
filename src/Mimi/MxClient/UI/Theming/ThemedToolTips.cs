using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;

using MxClient.UI.Rendering;
using MxClient.UI.Theming;


namespace MxClient.UI.Theming;

internal static class ThemedToolTips
{
	private sealed class TooltipThemeState
	{
		public bool Au6HNhLcOKq;

		public bool BxpHNXKZHIe;

		public bool LLrHNR1cOfC;

		public bool YBpHNQsQOos;

		public TooltipThemeState()
		{
		}

		static TooltipThemeState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope3_0
	{
		public TooltipThemeState xhYHNT5aFFA;

		public ToolTip XXJHNABEO0H;

		public CallbackScope3_0()
		{
		}

		static CallbackScope3_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly ConditionalWeakTable<ToolTip, TooltipThemeState> JEiD1f83Pf;

	private static readonly List<WeakReference<ToolTip>> tVkDfNLver;

	public static ToolTip pIXDsYlKFw(ToolTip P_0)
	{
		CallbackScope3_0 CS_0024_003C_003E8__locals24 = new CallbackScope3_0();
		CS_0024_003C_003E8__locals24.XXJHNABEO0H = P_0;
		if (JEiD1f83Pf.TryGetValue(CS_0024_003C_003E8__locals24.XXJHNABEO0H, out TooltipThemeState _) || CS_0024_003C_003E8__locals24.XXJHNABEO0H.OwnerDraw)
		{
			return CS_0024_003C_003E8__locals24.XXJHNABEO0H;
		}
		if (tVkDfNLver.Count >= 32)
		{
			tVkDfNLver.RemoveAll((WeakReference<ToolTip> w) => !w.TryGetTarget(out ToolTip target) || !JEiD1f83Pf.TryGetValue(target, out TooltipThemeState value2) || value2.YBpHNQsQOos);
		}
		CS_0024_003C_003E8__locals24.xhYHNT5aFFA = new TooltipThemeState
		{
			Au6HNhLcOKq = CS_0024_003C_003E8__locals24.XXJHNABEO0H.OwnerDraw,
			BxpHNXKZHIe = CS_0024_003C_003E8__locals24.XXJHNABEO0H.UseAnimation,
			LLrHNR1cOfC = CS_0024_003C_003E8__locals24.XXJHNABEO0H.UseFading
		};
		JEiD1f83Pf.Add(CS_0024_003C_003E8__locals24.XXJHNABEO0H, CS_0024_003C_003E8__locals24.xhYHNT5aFFA);
		tVkDfNLver.Add(new WeakReference<ToolTip>(CS_0024_003C_003E8__locals24.XXJHNABEO0H));
		CS_0024_003C_003E8__locals24.XXJHNABEO0H.Disposed += delegate
		{
			CS_0024_003C_003E8__locals24.xhYHNT5aFFA.YBpHNQsQOos = true;
		};
		CS_0024_003C_003E8__locals24.XXJHNABEO0H.Popup += delegate(object? _, PopupEventArgs e)
		{
			if (ClientSkinPalette.HasSkin && !CS_0024_003C_003E8__locals24.XXJHNABEO0H.IsBalloon)
			{
				if (CS_0024_003C_003E8__locals24.XXJHNABEO0H.ToolTipTitle.Length == 0 && CS_0024_003C_003E8__locals24.XXJHNABEO0H.ToolTipIcon == ToolTipIcon.None)
				{
					e.ToolTipSize = new Size(e.ToolTipSize.Width + 10, e.ToolTipSize.Height + 6);
				}
			}
		};
		CS_0024_003C_003E8__locals24.XXJHNABEO0H.Draw += delegate(object? _, DrawToolTipEventArgs e)
		{
			if (ClientSkinPalette.HasSkin)
			{
				if (CS_0024_003C_003E8__locals24.XXJHNABEO0H.ToolTipTitle.Length <= 0 && CS_0024_003C_003E8__locals24.XXJHNABEO0H.ToolTipIcon == ToolTipIcon.None)
				{
					using (SolidBrush brush = new SolidBrush(ClientSkinPalette.Card))
					{
						e.Graphics.FillRectangle(brush, e.Bounds);
					}
					ClientSkinPalette.DrawSurface(e.Graphics, e.Bounds, ClientSkinPalette.Card, ClientSkinPalette.Radius);
					DpiTextMetrics.erUyMgry6Mk(e.Graphics, e.ToolTipText, e.Font, Rectangle.Inflate(e.Bounds, -5, -3), ClientThemeManager.vE9yHfQ4kRh(CS_0024_003C_003E8__locals24.XXJHNABEO0H.ForeColor), TextFormatFlags.NoPrefix | TextFormatFlags.WordBreak | TextFormatFlags.NoPadding);
					return;
				}
			}
			else
			{
			}
			e.DrawBackground();
			e.DrawBorder();
			e.DrawText();
		};
		n2pDT6yFv5(CS_0024_003C_003E8__locals24.XXJHNABEO0H, CS_0024_003C_003E8__locals24.xhYHNT5aFFA);
		return CS_0024_003C_003E8__locals24.XXJHNABEO0H;
	}

	private static void n2pDT6yFv5(ToolTip P_0, TooltipThemeState P_1)
	{
		P_0.OwnerDraw = (ClientSkinPalette.HasSkin ? (!P_0.IsBalloon && P_0.ToolTipTitle.Length == 0 && P_0.ToolTipIcon == ToolTipIcon.None) : P_1.Au6HNhLcOKq);
		P_0.UseAnimation = P_1.BxpHNXKZHIe && (!ClientSkinPalette.HasSkin || ClientSkinPalette.MotionDuration > 0);
		P_0.UseFading = P_1.LLrHNR1cOfC && (!ClientSkinPalette.HasSkin || ClientSkinPalette.MotionDuration > 0);
	}

	public static void SLTDAXJ1Oe()
	{
		for (int num2 = tVkDfNLver.Count - 1; num2 >= 0; num2--)
		{
			if (!tVkDfNLver[num2].TryGetTarget(out ToolTip target) || !JEiD1f83Pf.TryGetValue(target, out TooltipThemeState value) || value.YBpHNQsQOos)
			{
				tVkDfNLver.RemoveAt(num2);
			}
			else
			{
				n2pDT6yFv5(target, value);
			}
		}
	}

	static ThemedToolTips()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		JEiD1f83Pf = new ConditionalWeakTable<ToolTip, TooltipThemeState>();
		tVkDfNLver = new List<WeakReference<ToolTip>>();
	}
}
