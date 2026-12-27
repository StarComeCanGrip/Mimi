using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;

namespace MxClient.Core.Media;

public sealed partial class GameRecorder
{
    private unsafe void CaptureVideo()
    {
        CheckResult(MediaFoundationNative.MFStartup(131184u, 0u), "MFStartup");
        nint writer = 0, desktop = 0, canvas = 0, bitmap = 0, previous = 0;
        try
        {
            uint stream;
            try { writer = OpenWriter(FilePath, Width, Height, Settings, true, out stream); }
            catch { writer = OpenWriter(FilePath, Width, Height, Settings, false, out stream); }
            desktop = ScreenCaptureNative.VBF0k1lAI3U(0);
            if (desktop == 0) throw new InvalidOperationException("GetDC 失败");
            canvas = ScreenCaptureNative.Dui0kz2EvSx(desktop);
            if (canvas == 0) throw new InvalidOperationException("CreateCompatibleDC 失败");
            var header = new ScreenCaptureNative.BitmapInfoHeader
            {
                L98KOQ5TLKg = (uint)sizeof(ScreenCaptureNative.BitmapInfoHeader),
                ngYKONFpB9R = Width,
                e3dKO24lwwj = -Height,
                SMFKO9UxKRy = 1,
                LTUKOkqMqVZ = 32
            };
            bitmap = ScreenCaptureNative.dRO0pybiAec(canvas, ref header, 0, out var pixels, 0, 0);
            if (bitmap == 0 || pixels == 0) throw new InvalidOperationException("CreateDIBSection 失败");
            previous = ScreenCaptureNative.aWV0pgTXlnt(canvas, bitmap);
            if (previous == 0) throw new InvalidOperationException("SelectObject 失败");
            ScreenCaptureNative.cY00p0YCrIe(canvas, 4);
            ScreenCaptureNative.Xl20pExVXO5(canvas, 0, 0, 0);
            RecordFrames(writer, stream, desktop, canvas, pixels);
            CheckResult(ComVTableAccess.sWu0kFTEqxM(writer, 11), "Finalize");
        }
        finally
        {
            if (previous != 0) ScreenCaptureNative.aWV0pgTXlnt(canvas, previous);
            if (bitmap != 0) ScreenCaptureNative.gZs0pHsfxXD(bitmap);
            if (canvas != 0) ScreenCaptureNative.Re30pbH8k3l(canvas);
            if (desktop != 0) ScreenCaptureNative.l6u0kfl2LAl(0, desktop);
            if (writer != 0) Marshal.Release(writer);
            MediaFoundationNative.TRD0kvYoCAX();
        }
    }

    private void RecordFrames(nint writer, uint stream, nint desktop, nint canvas, nint pixels)
    {
        int frameBytes = checked(Width * Height * 4);
        var timeline = new RecordingTimeline(Settings.Fps);
        var file = new FileInfo(FilePath);
        double captureCost = 0;
        var clock = Stopwatch.StartNew();
        while (!_stop.IsSet)
        {
            int delay = timeline.Delay(clock.ElapsedMilliseconds);
            if (delay > 0 && _stop.Wait(delay)) break;
            if (timeline.Next(clock.ElapsedMilliseconds, Paused) is not long frame) continue;
            if (timeline.CheckLimit(clock.ElapsedMilliseconds))
            {
                file.Refresh();
                if (file.Exists && RecordingPolicy.AtLimit(file.Length, LimitBytes))
                {
                    StoppedAtLimit = true;
                    break;
                }
            }
            long started = Stopwatch.GetTimestamp();
            CopyScreen(desktop, canvas);
            captureCost = captureCost * 0.9 + Stopwatch.GetElapsedTime(started).TotalMilliseconds * 0.1;
            if (!Downgraded && Frames > Settings.Fps && captureCost > 500.0 / Settings.Fps)
            {
                ScreenCaptureNative.cY00p0YCrIe(canvas, 3);
                Downgraded = true;
            }
            WriteFrame(writer, stream, pixels, frameBytes, frame * timeline.FrameTicks, timeline.FrameTicks);
            timeline.Written(frame);
            Frames++;
        }
        Duration = timeline.Duration;
    }

    private void CopyScreen(nint desktop, nint canvas)
    {
        Rectangle source;
        lock (_gate) source = _region;
        var destination = RecordingPolicy.Fit(source, Width, Height);
        if (destination.Width != Width || destination.Height != Height)
            ScreenCaptureNative.wjs0pu2OUGI(canvas, 0, 0, Width, Height, 66u);
        ScreenCaptureNative.weT0pKp7i6F(canvas, destination.X, destination.Y, destination.Width, destination.Height,
            desktop, source.X, source.Y, source.Width, source.Height, 1087111200u);
    }
}
