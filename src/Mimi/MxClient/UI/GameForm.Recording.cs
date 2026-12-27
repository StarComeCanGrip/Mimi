using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core.Media;
using MxClient.Core.Replay;
using MxClient.Startup;
using MxClient.UI.Recovered;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private GameRecorder? _screenRecorder;
    private RecordingCompletionForm? _recordingCompletion;
    private long _recordedBattleStart;
    private bool _encoderAvailable;
    private bool _recordingCloseSubscribed;
    private long _nextVideoTrim;
    private Task _videoTrim = Task.CompletedTask;

    private void ShowRecordingStorageSettings()
    {
        var previous = RecordingStorage.Current;
        using var dialog = new RecordingStorageSettingsForm(previous);
        ClientThemeManager.j9Ey0EZQ9HN(dialog);
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        var current = RecordingStorage.Current;
        SynchronizeReplayFolder();
        if (dialog.jAjyxX5NBBa is { } migration)
        {
            RequestReplayListRefresh();
            SetStatus($"旧文件迁移：已搬 {migration.Moved} 份，去重 {migration.Deduplicated} 份，保留 {migration.Skipped} 项。");
            return;
        }
        if (current.VideoLimitGb != previous.VideoLimitGb || !RecordingStorage.SameFolder(previous.VideoDirectory, current.VideoDirectory))
            _ = Task.Run(() => TrimRecordingFolder(current));
        SetStatus($"存储设置已保存，自动录屏上限 {current.VideoLimitGb:0.#} GB。");
    }

    private static void TrimRecordingFolder(RecordingStorage storage)
    {
        var current = RecordingStorage.Current;
        long limit = RecordingStorage.SameFolder(storage.VideoDirectory, current.VideoDirectory) ? current.LimitBytes : storage.LimitBytes;
        RecordingStorage.TrimVideos(storage.VideoDirectory, limit);
    }

    private void RefreshScreenRecording()
    {
        SynchronizeReplayFolder();
        CheckReplayRetention();
        var battle = _battleWatcher;
        bool minimized = WindowState == FormWindowState.Minimized;
        if (_screenRecorder is { } recorder)
        {
            var storage = RecordingStorage.Current;
            long now = Environment.TickCount64;
            if (RecordingStorage.SameFolder(Path.GetDirectoryName(recorder.FilePath), storage.VideoDirectory))
            {
                recorder.LimitBytes = storage.LimitBytes;
                if (now >= _nextVideoTrim && _videoTrim.IsCompleted)
                {
                    _nextVideoTrim = now + 15000;
                    _videoTrim = Task.Run(() => TrimRecordingFolder(storage));
                }
            }
            recorder.Paused = minimized;
            if (!minimized) recorder.SetRegion(RecordingRegion());
            if (battle == null || RecordingPolicy.ShouldStop(battle.InBattle, battle.BattleStartedAt, _recordedBattleStart, battle.BattleEndedAt, now))
                StopScreenRecording();
            return;
        }

        if (battle == null || !ApplicationStartup.GetConfig().RecordVideo || !battle.InBattle) return;
        long started = battle.BattleStartedAt;
        bool replay = C6SUb93R86();
        if (!RecordingPolicy.CanStart(true, true, started, _recordedBattleStart, minimized, battle.LastBattleWild,
            battle.CurrentBattleByRoutine || IsRoutineRunning(), replay)) return;
        _recordedBattleStart = started;
        if (!CheckScreenEncoder("对局录屏已关闭：")) return;
        StartScreenRecording(replay ? "回放" : battle.LastCombatType == 17 ? "天梯" : "对战");
    }

    private void StartScreenRecording(string kind)
    {
        if (!_recordingCloseSubscribed)
        {
            FormClosed += CloseScreenRecording;
            _recordingCloseSubscribed = true;
        }
        _recordingCompletion?.Hide();
        var storage = RecordingStorage.Current;
        string path = Path.Combine(storage.VideoDirectory, RecordingStorage.VideoName(kind, DateTime.Now));
        var config = ApplicationStartup.GetConfig();
        var preset = GameRecorder.Preset(config.RecordVideoQuality, config.RecordVideoFps);
        var recorder = new GameRecorder(path, RecordingRegion(), preset, storage.LimitBytes);
        recorder.Finished += completed =>
        {
            try { TrimRecordingFolder(storage); }
            finally
            {
                if (!IsDisposed && !Disposing && IsHandleCreated)
                {
                    try { BeginInvoke(() => CompleteScreenRecording(completed)); }
                    catch (InvalidOperationException) { }
                }
            }
        };
        _screenRecorder = recorder;
        try { recorder.Start(); }
        catch (Exception failure)
        {
            _screenRecorder = null;
            SetStatus("对局录屏失败：" + failure.Message);
            return;
        }
        cl5atN1WIo($"video start {recorder.Width}x{recorder.Height} {preset} {path}");
    }

    private void StopScreenRecording()
    {
        var current = _screenRecorder;
        _screenRecorder = null;
        current?.Stop();
    }

    private void CloseScreenRecording(object? sender, FormClosedEventArgs args)
    {
        StopScreenRecording();
        _recordingCompletion?.Dispose();
        _recordingCompletion = null;
    }

    private void CompleteScreenRecording(GameRecorder recorder)
    {
        if (IsDisposed || Disposing) return;
        if (_screenRecorder == recorder) _screenRecorder = null;
        long bytes = 0;
        try { bytes = new FileInfo(recorder.FilePath).Length; }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        cl5atN1WIo($"video done frames={recorder.Frames} dur={recorder.Duration} bytes={bytes} fastScale={recorder.Downgraded} err={recorder.Error}");
        if (recorder.Error != null)
        {
            if (recorder.Frames == 0) ReplayVideoPublication.TryDelete(recorder.FilePath);
            SetStatus("对局录屏失败：" + recorder.Error);
            return;
        }
        if (!File.Exists(recorder.FilePath))
        {
            SetStatus("录屏已按容量上限清理。");
            return;
        }
        if (recorder.StoppedAtLimit) SetStatus("这场录屏已达容量上限，已保存录到的部分。");
        if (_recordingCompletion == null || _recordingCompletion.IsDisposed) _recordingCompletion = CreateRecordingCompletion();
        _recordingCompletion.IvnyndlmkOG(this, Bounds, recorder.FilePath, recorder.Duration, bytes);
    }

    private Rectangle RecordingRegion()
    {
        var region = Bounds;
        if (_battleReportWindow is { IsDisposed: false, Visible: true } report) region = Rectangle.Union(region, report.Bounds);
        if (_teamOverviewWindow is { IsDisposed: false, Visible: true } overview) region = Rectangle.Union(region, overview.Bounds);
        var visible = Rectangle.Intersect(region, SystemInformation.VirtualScreen);
        return visible.Width > 16 && visible.Height > 16 ? visible : region;
    }

    private bool CheckScreenEncoder(string failurePrefix)
    {
        if (_encoderAvailable) return true;
        if (GameRecorder.Probe() is not { } failure) return _encoderAvailable = true;
        ApplicationStartup.GetConfig().RecordVideo = false;
        SaveRecordingSettings();
        _recordingPanel?.SetScreenRecording(false);
        SetStatus(failurePrefix + failure);
        cl5atN1WIo("video probe failed: " + failure);
        return false;
    }

    private static void SaveRecordingSettings()
    {
        try { ApplicationStartup.GetConfig().Save(); }
        catch (Exception error) { cl5atN1WIo("video settings: " + error.Message); }
    }

    private static string RecordingQualityLabel()
    {
        var config = ApplicationStartup.GetConfig();
        int tier = Math.Clamp(config.RecordVideoQuality, 0, 2);
        var preset = GameRecorder.Preset(tier, config.RecordVideoFps);
        return $"{GameRecorder.QualityNames[tier]} · {preset.Fps} 帧";
    }

    private void SetScreenRecordingEnabled(bool enabled)
    {
        if (enabled && !CheckScreenEncoder("不能开启对局录屏：")) return;
        ApplicationStartup.GetConfig().RecordVideo = enabled;
        SaveRecordingSettings();
        if (!enabled) StopScreenRecording();
        SetStatus(enabled ? $"对局录屏已开启（{RecordingQualityLabel()}）：天梯 / 系别 / 自由对战自动录，打完可导出视频" : "对局录屏已关闭");
    }

    private void ChangeScreenRecordingOptions(int fps, int quality)
    {
        var config = ApplicationStartup.GetConfig();
        config.RecordVideoFps = fps;
        config.RecordVideoQuality = quality;
        SaveRecordingSettings();
        SetStatus("录屏设置：" + RecordingQualityLabel() + (_screenRecorder != null ? "（下一场生效）" : ""));
    }
}
