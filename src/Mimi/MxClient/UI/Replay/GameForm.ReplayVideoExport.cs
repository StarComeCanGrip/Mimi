using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core.Media;
using MxClient.Core.Replay.Recovered;
using MxClient.Core.Diag;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private CancellationTokenSource? _fastVideoCancellation;

    private async Task ExportReplayVideoAsync(string file, bool mirror)
    {
        if (_fastVideoCancellation != null || _replayCancellation != null || !IsSelectedReplayCurrent(file))
            return;
        var battle = await ChooseReplayBattleAsync(file);
        if (battle == null || _fastVideoCancellation != null || _replayCancellation != null)
            return;
        using var dialog = new SaveFileDialog
        {
            Title = "导出对战视频（无声 MP4）",
            Filter = "MP4 视频|*.mp4",
            DefaultExt = "mp4",
            FileName = ReplayExportName(battle) + ".mp4",
            InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyVideos),
            RestoreDirectory = true
        };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        if (!ReplayAccountStorage.IsExportOutsideRoot(dialog.FileName, ".mp4", BattleRecorder.RootDir))
        {
            _recordingPanel?.SetStatus("请在游戏回放文件夹以外的位置保存 MP4 视频");
            return;
        }
        if (IsDisposed || Disposing || _fastVideoCancellation != null || _replayCancellation != null || !IsSelectedReplayCurrent(file)) return;
        using var cancellation = new CancellationTokenSource();
        _fastVideoCancellation = cancellation;
        void Report(string message)
        {
            if (IsDisposed || Disposing || _fastVideoCancellation != cancellation) return;
            SetStatus(message);
            if (_recordingPanel is { IsDisposed: false } panel) panel.SetStatus(message);
        }
        var clock = Stopwatch.StartNew();
        try
        {
            if (_recordingPanel is { IsDisposed: false } panel) panel.SetVideoExporting(true);
            await FastReplayVideoExporter.ExportBattleAsync(battle, dialog.FileName, mirror, cancellation.Token,
                new Progress<string>(Report));
            Report($"视频已保存（{clock.Elapsed.TotalSeconds:F1} 秒）：{dialog.FileName}");
        }
        catch (OperationCanceledException) { Report("视频导出已取消"); }
        catch (Exception ex) { Report("视频导出失败：" + ex.Message); }
        finally
        {
            _fastVideoCancellation = null;
            if (!IsDisposed && !Disposing && _recordingPanel is { IsDisposed: false } panel) panel.SetVideoExporting(false);
        }
    }
}
