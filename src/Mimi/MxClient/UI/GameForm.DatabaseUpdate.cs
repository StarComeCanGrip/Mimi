using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core;
using MxClient.Core.Data.Update;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private static int _databaseUpdateRunning;
    private CancellationTokenSource? _databaseUpdateCancellation;

    private async Task UpdateDatabaseAsync()
    {
        if (IsDisposed || Disposing || _databaseUpdateCancellation != null) return;
        if (Interlocked.CompareExchange(ref _databaseUpdateRunning, 1, 0) != 0)
        {
            SetStatus("其他窗口正在更新数据库，请稍后再试。");
            return;
        }
        using var cancellation = new CancellationTokenSource();
        _databaseUpdateCancellation = cancellation;
        void Report(string message)
        {
            if (IsDisposed || Disposing || _databaseUpdateCancellation != cancellation) return;
            SetStatus(message);
            GameData.SetUpdateNote(message);
            Vj9U14bgJf.Invalidate();
        }
        try
        {
            var progress = new Progress<string>(Report);
            var (result, loaded) = await Task.Run(async () =>
            {
                var saved = await UpdateService.Default.UpdateDirectoryAsync(GameData.DefaultDataDirectory,
                    cancellation.Token, progress).ConfigureAwait(false);
                return (saved, GameData.Initialize(force: true));
            }, cancellation.Token);
            if (!loaded)
            {
                Report("数据库已保存，但重新加载失败：" + GameData.StatusText);
                return;
            }
            foreach (var game in Application.OpenForms.OfType<GameForm>().ToArray())
                game.RefreshDatabaseCatalog();
            Report($"数据库更新完成：{result.Spirits:N0} 条宠物资料，{result.Skills:N0} 条技能。"
                + (result.BackupDirectory == null ? "" : "旧数据备份：" + result.BackupDirectory));
        }
        catch (OperationCanceledException) { Report("数据库更新已取消"); }
        catch (Exception ex) { Report("数据库更新失败：" + ex.Message); }
        finally
        {
            _databaseUpdateCancellation = null;
            Interlocked.Exchange(ref _databaseUpdateRunning, 0);
        }
    }

    private void RefreshDatabaseCatalog()
    {
        if (IsDisposed || Disposing || !IsHandleCreated) return;
        if (InvokeRequired)
        {
            try { BeginInvoke(new Action(RefreshDatabaseCatalog)); }
            catch (InvalidOperationException) { }
            return;
        }
        _battleWatcher?.AttachCatalog(GameData.Current);
    }
}
