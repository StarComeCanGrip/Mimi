using System;
using System.Drawing;

namespace MxClient.Core.Media;

internal static class RecordingPolicy
{
    internal static bool CanStart(bool enabled, bool inBattle, long startedAt, long previousStart,
        bool minimized, bool wild, bool routine, bool replay) =>
        enabled && inBattle && startedAt != 0 && startedAt != previousStart && !minimized && (replay || (!wild && !routine));

    internal static bool ShouldStop(bool inBattle, long startedAt, long recordedStart, long endedAt, long now) =>
        (!inBattle || startedAt != recordedStart) && (endedAt == 0 || now - endedAt >= 2000);

    internal static bool AtLimit(long bytes, long limit) => bytes >= limit - Math.Min(limit / 10, 4L * 1024 * 1024);

    internal static Size OutputSize(Rectangle source, GameRecorder.VideoPreset preset)
    {
        double scale = Math.Min(1, Math.Min((double)preset.MaxW / Math.Max(1, source.Width),
            (double)preset.MaxH / Math.Max(1, source.Height)));
        int Even(int dimension) => Math.Max(64, (int)(dimension * scale) & ~1);
        return new Size(Even(source.Width), Even(source.Height));
    }

    internal static Rectangle Fit(Rectangle source, int width, int height)
    {
        double scale = Math.Min((double)width / source.Width, (double)height / source.Height);
        int scaledWidth = Math.Max(1, (int)(source.Width * scale));
        int scaledHeight = Math.Max(1, (int)(source.Height * scale));
        return new Rectangle((width - scaledWidth) / 2, (height - scaledHeight) / 2, scaledWidth, scaledHeight);
    }
}

internal sealed class RecordingTimeline(int fps)
{
    private long _nextFrame;
    private long _lastWritten = -1;
    private long _lastLimitCheck;

    internal long FrameTicks { get; } = TimeSpan.TicksPerSecond / fps;
    internal TimeSpan Duration => TimeSpan.FromTicks((_lastWritten + 1) * FrameTicks);
    internal int Delay(long elapsedMs) => (int)Math.Max(0, _nextFrame * 1000 / fps - elapsedMs);

    internal long? Next(long elapsedMs, bool paused)
    {
        long frame = elapsedMs * fps / 1000;
        _nextFrame = Math.Max(frame, _lastWritten) + 1;
        if (paused || frame <= _lastWritten) return null;
        return frame;
    }

    internal void Written(long frame) => _lastWritten = frame;

    internal bool CheckLimit(long elapsedMs)
    {
        if (elapsedMs - _lastLimitCheck < 1000) return false;
        _lastLimitCheck = elapsedMs;
        return true;
    }
}
