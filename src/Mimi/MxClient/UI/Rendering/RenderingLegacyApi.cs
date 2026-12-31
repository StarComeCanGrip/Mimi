using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;

namespace MxClient.UI.Rendering;

internal static partial class DpiTextMetrics
{
	internal static int qcJyMKeUPcI() => SystemDpi;
	internal static bool NGQyMGsQ7fy() => NeedsDpiFontConversion;
	internal static Font y8CyozfxMqE(Font font, int dpi) => ConvertPixelFontToPoints(font, dpi);
	internal static void PqIyMyQDlL7(IDeviceContext dc, string? text, Font? font, Rectangle bounds, Color color) => DrawText(dc, text, font, bounds, color);
	internal static void erUyMgry6Mk(IDeviceContext dc, string? P_1, Font? P_2, Rectangle P_3, Color P_4, TextFormatFlags P_5) => DrawText(dc, P_1, P_2, P_3, P_4, P_5);
	internal static void NslyMH50jvt(IDeviceContext dc, string? text, Font? font, Point location, Color color, TextFormatFlags flags) => DrawTextAt(dc, text, font, location, color, flags);
	internal static Size u36yM00rOhn(string? text, Font? font) => MeasureText(text, font);
	internal static Size Q4HyMEc4rjB(string? text, Font? font, Size proposedSize, TextFormatFlags flags) => MeasureText(text, font, proposedSize, flags);
	internal static Size sHdyMunLNbL(IDeviceContext dc, string? text, Font? font, Size proposedSize, TextFormatFlags flags) => MeasureText(dc, text, font, proposedSize, flags);
}

internal static partial class GdiTextRenderer
{
	internal static TextFormatFlags DvKylIwC64F() => GraphicsTextFormatFlags();
	internal static void UIMyl52PwQ2(Graphics graphics, string text, Font font, Rectangle bounds, Color color, TextFormatFlags flags) => DrawText(graphics, text, font, bounds, color, flags);
	internal static void nqFylLUu7o7(Graphics graphics, string text, Font font, Brush brush, RectangleF bounds, StringFormat format) => DrawString(graphics, text, font, brush, bounds, format);
	internal static int CZqyl8aV1NT(Graphics graphics, string text, Font font) => MeasureTextWidth(graphics, text, font);
	internal static bool zZxylqxPknd() => UsesGraphicsTextRendering();
	internal static bool vbuylOnhvlG(int message) => IsTextRenderMessage(message);
	internal static bool lxkylDCMu9f(in Message message) => IsTextRenderMessage(in message);
	internal unsafe static bool PDDylJtPgsR(nint hdc, Rectangle bounds, Func<Graphics, bool> draw) => RenderBitmapToHdc(hdc, bounds, draw);
	internal static bool fDKyldCTbqf(Graphics graphics, Rectangle bounds, Func<Graphics, bool> draw) => RenderToGraphics(graphics, bounds, draw);
	internal static SavedDeviceContext XroylYKjRFs(Control control, in Message message) => SaveDeviceContextForMessage(control, in message);
}

internal static partial class PixelAlignedImageRenderer
{
	public static float I8S2BEvee3(Graphics graphics) => GetTransformScale(graphics);
	public static void Jl72jdLPgw(Graphics graphics, Image image, Rectangle destination, ImageAttributes? attributes = null) => DrawImage(graphics, image, destination, attributes);
}

internal static partial class SkillBlindTextRenderer
{
	public static void OHkyd8weAuk(Graphics P_0, string P_1, int P_2, Rectangle P_3, Color P_4, int P_5 = 0, int P_6 = 0, bool P_7 = false, MxClient.Core.Combat.SkillBlindKind P_8 = MxClient.Core.Combat.SkillBlindKind.Uses) => DrawSkillText(P_0, P_1, P_2, P_3, P_4, P_5, P_6, P_7, P_8);
	public static void sOXydOefkGJ(Graphics graphics, string text, int uses, Rectangle bounds, Color color, Font font, MxClient.Core.Combat.SkillBlindKind kind = MxClient.Core.Combat.SkillBlindKind.Uses) => DrawSkillTextWithFont(graphics, text, uses, bounds, color, font, kind);
}

internal static partial class StrikethroughTextRenderer
{
	internal static PreparedText OE0zro8ujY(string text) => PrepareText(text);
	internal static void tqMz5eIIOO(Graphics graphics, string text, Font font, Color color, RectangleF bounds, CharacterRange[] strikeRanges, CharacterRange[]? redHighlights = null) => DrawPreparedText(graphics, text, font, color, bounds, strikeRanges, redHighlights);
}

internal static partial class ThemedBackgroundPainter
{
	public static void SOODhvkxfn(Control control, Graphics graphics) => PaintBackground(control, graphics);
}

internal static partial class ThemedControlPainter
{
	public static void Tmcy8QTP58K(Control control) => AttachTheme(control);
	internal static Color Hvay82Owt0x(Control control) => GetOpaqueParentColor(control);
}

internal static partial class TransparentIconRenderer
{
	public static void PWZoZC29vC(Graphics graphics, Rectangle destination, string cacheKey, Image image, bool grayscale) => DrawIcon(graphics, destination, cacheKey, image, grayscale);
	public static void TJ0oUlWFtB(Graphics graphics, Rectangle destination, string cacheKey, Image image) => DrawIconPixels(graphics, destination, cacheKey, image);
}

internal static partial class LauncherParticleRenderer
{
	public static void tEGsGgwoW5(Graphics graphics, float width, float height, double elapsedSeconds) => DrawSnow(graphics, width, height, elapsedSeconds);
}

internal sealed partial class UiTransitionAnimator
{
	internal static bool wYQJuZxVeg() => IsTransitionEnabled();
	internal bool tY5JPxSdUU() => IsRunning;
	internal void MrLJyrfN6L(Control control, System.Collections.Generic.IEnumerable<Control> children) => AnimateChildOffset(control, children);
	internal static void YXRJgdqfyY(TabControl tabControl) => AttachTabTransition(tabControl);
	internal void Bc6JHEIIEK(Control control, Action<double> progress, Action? completed = null, bool P_3 = false) => Animate(control, progress, completed, P_3);
	internal void La0JE8eue3(bool P_0 = false) => Stop(P_0);
}
