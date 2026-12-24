using System;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core;
using MxClient.Core.Data.Update;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private CancellationTokenSource? _databaseUpdateCancellation;

    private async Task UpdateDatabaseAsync()
    {
        if (_databaseUpdateCancellation != null) return;
        using var cancellation = new CancellationTokenSource();
        _databaseUpdateCancellation = cancellation;
        void Report(string message)
        {
            if (IsDisposed || Disposing) return;
            SetStatus(message);
            GameData.SetUpdateNote(message);
            Vj9U14bgJf.Invalidate();
        }
        try
        {
            var progress = new Progress<string>(Report);
            var result = await Task.Run(() => UpdateService.Default.UpdateDirectoryAsync(GameData.DefaultDataDirectory,
                cancellation.Token, progress), cancellation.Token);
            if (IsDisposed || Disposing) return;
            if (!GameData.Initialize(force: true))
            {
                Report("数据库已保存，但重新加载失败：" + GameData.StatusText);
                return;
            }
            foreach (Form form in Application.OpenForms)
                if (form is GameForm game) game._battleWatcher?.AttachCatalog(GameData.Current);
            Report($"数据库更新完成：{result.Spirits:N0} 条宠物资料，{result.Skills:N0} 条技能。"
                + (result.BackupDirectory == null ? "" : "旧数据备份：" + result.BackupDirectory));
        }
        catch (OperationCanceledException) { Report("数据库更新已取消"); }
        catch (Exception ex) { Report("数据库更新失败：" + ex.Message); }
        finally { _databaseUpdateCancellation = null; }
    }
}
