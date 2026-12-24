using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;

namespace MxClient.Core.Media;

internal static class WindowVideoRecorder
{
    // Run on a worker thread: PrintWindow asks the Flash UI thread to paint.
    internal static int Record(nint window, string path, int fps, int maxWidth, int maxHeight,
        Action started, CancellationToken cancellation)
    {
        if (fps <= 0 || maxWidth < 2 || maxHeight < 2)
            throw new ArgumentOutOfRangeException(nameof(fps));
        if (!GetClientRect(window, out var bounds) || bounds.Right < 2 || bounds.Bottom < 2)
            throw new IOException("无法读取游戏窗口大小");
        double scale = Math.Min(1, Math.Min((double)maxWidth / bounds.Right, (double)maxHeight / bounds.Bottom));
        var size = new Size(Math.Max(2, (int)(bounds.Right * scale) & ~1),
            Math.Max(2, (int)(bounds.Bottom * scale) & ~1));
        using var writer = new FfmpegVideoWriter(path, fps, bounds.Right, bounds.Bottom, size.Width, size.Height);
        using var bitmap = new Bitmap(bounds.Right, bounds.Bottom, PixelFormat.Format32bppArgb);
        using var graphics = Graphics.FromImage(bitmap);
        var clock = Stopwatch.StartNew();
        int frames = 0;
        bool firstFrame = true;
        while (!cancellation.IsCancellationRequested)
        {
            if (!IsWindow(window) || IsIconic(GetAncestor(window, 2)))
                throw new IOException("游戏窗口已关闭或最小化，视频导出已停止");
            if (!GetClientRect(window, out var current) || current.Right != bounds.Right || current.Bottom != bounds.Bottom)
                throw new IOException("游戏窗口大小发生变化，请保持窗口大小后重新导出");
            nint dc = graphics.GetHdc();
            try
            {
                if (!PrintWindow(window, dc, 3))
                    throw new Win32Exception(Marshal.GetLastWin32Error(), "无法读取游戏画面");
            }
            finally
            {
                graphics.ReleaseHdc(dc);
            }
            // Keep elapsed video time when a capture takes longer than one frame interval.
            int dueFrames = checked((int)(clock.ElapsedMilliseconds * fps / 1000) + 1);
            do
            {
                writer.WriteFrame(bitmap);
                frames++;
            } while (frames < dueFrames && !cancellation.IsCancellationRequested);
            if (firstFrame)
            {
                firstFrame = false;
                started();
            }
            int wait = (int)Math.Max(0, (long)frames * 1000 / fps - clock.ElapsedMilliseconds);
            if (cancellation.WaitHandle.WaitOne(wait))
                break;
        }
        writer.Complete();
        return frames;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect { public int Left, Top, Right, Bottom; }

    [DllImport("user32.dll")]
    private static extern bool GetClientRect(nint window, out NativeRect bounds);
    [DllImport("user32.dll", SetLastError = true)]
    private static extern bool PrintWindow(nint window, nint dc, uint flags);
    [DllImport("user32.dll")]
    private static extern bool IsWindow(nint window);
    [DllImport("user32.dll")]
    private static extern bool IsIconic(nint window);
    [DllImport("user32.dll")]
    private static extern nint GetAncestor(nint window, uint flags);
}
