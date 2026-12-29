using System;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using MxClient.Core.Combat;

namespace MxClient.UI.Controls;

// A single local OCR process for the lifetime of an auto-match run. Frames never go to the AI.
internal sealed class MatchButtonReader : IDisposable
{
    private readonly Process _worker;
    private bool _ready;

    internal MatchButtonReader()
    {
        using var script = new StreamReader(typeof(MatchButtonReader).Assembly.GetManifestResourceStream("Mimi.MatchButtons.ps1")!);
        var info = new ProcessStartInfo(Path.Combine(Environment.SystemDirectory, "WindowsPowerShell", "v1.0", "powershell.exe"))
        {
            CreateNoWindow = true, WindowStyle = ProcessWindowStyle.Hidden, UseShellExecute = false,
            RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
            StandardInputEncoding = Encoding.ASCII, StandardOutputEncoding = Encoding.UTF8,
            ArgumentList = { "-NoProfile", "-NonInteractive", "-Command", script.ReadToEnd() }
        };
        _worker = Process.Start(info) ?? throw new InvalidOperationException("无法启动本地文字识别");
        _worker.BeginErrorReadLine();
    }

    internal async Task<MatchLabel[]> ReadAsync(Bitmap image)
    {
        if (!_ready)
        {
            var response = await _worker.StandardOutput.ReadLineAsync().ConfigureAwait(false);
            if (response == "NO_LANGUAGE") throw new InvalidOperationException("请先安装 Windows 简体中文 OCR 语言包");
            if (response != "READY") throw new InvalidOperationException("Windows 文字识别启动失败");
            _ready = true;
        }
        using var stream = new MemoryStream();
        image.Save(stream, ImageFormat.Png);
        await _worker.StandardInput.WriteLineAsync(Convert.ToBase64String(stream.GetBuffer(), 0, (int)stream.Length)).ConfigureAwait(false);
        string json = await _worker.StandardOutput.ReadLineAsync().ConfigureAwait(false)
            ?? throw new InvalidOperationException("本地文字识别已退出");
        return JsonSerializer.Deserialize<MatchLabel[]>(json) ?? [];
    }

    // The game may navigate or open a modal while OCR runs. Compare the button area on a fresh capture.
    internal static bool SameButton(Bitmap source, Bitmap latest, MatchLabel label)
    {
        if (source.Size != latest.Size) return false;
        int checkedPixels = 0, changed = 0;
        for (int y = label.Y - 10; y <= label.Y + 10; y += 2)
        for (int x = label.X - 32; x <= label.X + 32; x += 2)
        {
            if ((uint)x >= source.Width || (uint)y >= source.Height) continue;
            var a = source.GetPixel(x, y);
            var b = latest.GetPixel(x, y);
            if (Math.Abs(a.R - b.R) + Math.Abs(a.G - b.G) + Math.Abs(a.B - b.B) > 90) changed++;
            checkedPixels++;
        }
        return checkedPixels > 0 && changed * 10 <= checkedPixels;
    }

    public void Dispose()
    {
        try { if (!_worker.HasExited) _worker.Kill(); }
        catch (Exception ex) when (ex is InvalidOperationException or System.ComponentModel.Win32Exception) { }
        finally { _worker.Dispose(); }
    }
}
