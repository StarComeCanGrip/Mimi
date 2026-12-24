using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace MxClient.Core.Media;

internal sealed class FfmpegVideoWriter : IDisposable
{
    private readonly Process encoder;
    private readonly Task<string> errors;
    private readonly byte[] frame;
    private readonly int width, height;

    internal FfmpegVideoWriter(string path, int fps, int width, int height, int outputWidth, int outputHeight)
    {
        this.width = width;
        this.height = height;
        frame = new byte[checked(width * height * 4)];
        string ffmpeg = Path.Combine(AppContext.BaseDirectory, "replay-video", "ffmpeg.exe");
        if (!File.Exists(ffmpeg))
            throw new IOException("缺少视频编码组件，请使用完整程序目录");
        var start = new ProcessStartInfo(ffmpeg)
        {
            UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true,
            RedirectStandardError = true, StandardErrorEncoding = Encoding.UTF8
        };
        foreach (string argument in new[] { "-hide_banner", "-loglevel", "error", "-y",
            "-f", "rawvideo", "-pixel_format", "bgra", "-video_size", $"{width}x{height}",
            "-framerate", fps.ToString(CultureInfo.InvariantCulture), "-i", "pipe:0", "-an",
            "-vf", $"scale={outputWidth}:{outputHeight}:flags=bilinear", "-c:v", "libx264",
            "-preset", "veryfast", "-crf", "20", "-pix_fmt", "yuv420p", "-movflags", "+faststart",
            Path.GetFullPath(path) })
            start.ArgumentList.Add(argument);
        encoder = Process.Start(start) ?? throw new IOException("无法启动视频编码组件");
        errors = encoder.StandardError.ReadToEndAsync();
    }

    internal void WriteFrame(Bitmap bitmap)
    {
        var pixels = bitmap.LockBits(new Rectangle(0, 0, width, height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        try
        {
            // Copy rows so the pipe always receives packed BGRA, including bottom-up bitmaps.
            for (int y = 0; y < height; y++)
                Marshal.Copy(pixels.Scan0 + y * pixels.Stride, frame, y * width * 4, width * 4);
        }
        finally { bitmap.UnlockBits(pixels); }
        try
        {
            encoder.StandardInput.BaseStream.Write(frame);
        }
        catch (IOException ex)
        {
            if (!encoder.HasExited) encoder.Kill(entireProcessTree: true);
            encoder.WaitForExit();
            throw new IOException("视频编码失败：" + errors.GetAwaiter().GetResult().Trim(), ex);
        }
    }

    internal void Complete()
    {
        encoder.StandardInput.Close();
        if (!encoder.WaitForExit(30_000))
            throw new IOException("视频编码组件未能及时完成 MP4 文件");
        if (encoder.ExitCode != 0)
            throw new IOException("视频编码失败：" + errors.GetAwaiter().GetResult().Trim());
    }

    public void Dispose()
    {
        if (!encoder.HasExited) encoder.Kill(entireProcessTree: true);
        encoder.WaitForExit();
        encoder.Dispose();
    }
}
