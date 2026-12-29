using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MxClient.UI.Controls;

internal sealed partial class FlashActiveXHost
{
    internal bool HasMatchWindow(nint window, Size size) =>
        !IsDisposed && !Disposing && Visible && Enabled && IsHandleCreated &&
        Handle == window && ClientSize == size && size.Width > 0 && size.Height > 0 &&
        PrintNative.GetWindowThreadProcessId(window, out uint process) != 0 &&
        process == Environment.ProcessId && PrintNative.ClassName(window) == "MacromediaFlashPlayerActiveX";

    // Only capture the embedded player, even when another application is in front.
    internal static Bitmap CaptureMatchWindow(nint window, Size size)
    {
        var bitmap = new Bitmap(size.Width, size.Height, PixelFormat.Format32bppRgb);
        try
        {
            using var graphics = Graphics.FromImage(bitmap);
            nint dc = graphics.GetHdc();
            try
            {
                if (!MatchNative.PrintWindow(window, dc, 3)) throw new InvalidOperationException("无法读取游戏画面");
            }
            finally { graphics.ReleaseHdc(dc); }
            return bitmap;
        }
        catch { bitmap.Dispose(); throw; }
    }

    internal bool ClickMatchButton(nint window, Size size, Point point)
    {
        if (!HasMatchWindow(window, size) || !ClientRectangle.Contains(point) || Control.MouseButtons != MouseButtons.None) return false;
        nint position = point.X | (point.Y << 16);
        // Dispatch on the player's owning UI thread. Do not move the desktop cursor or queue delayed clicks.
        MatchNative.SendMessage(window, 0x0200, 0, position);
        if (!HasMatchWindow(window, size)) return false;
        MatchNative.SendMessage(window, 0x0201, 1, position);
        if (IsHandleCreated && Handle == window) MatchNative.SendMessage(window, 0x0202, 0, position);
        return true;
    }

    private static class MatchNative
    {
        [DllImport("user32.dll")]
        internal static extern bool PrintWindow(nint window, nint dc, uint flags);
        [DllImport("user32.dll", EntryPoint = "SendMessageW")]
        internal static extern nint SendMessage(nint window, uint message, nint wParam, nint lParam);
    }
}
