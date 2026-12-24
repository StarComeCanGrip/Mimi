using System;
using System.Drawing;
using System.Windows.Forms;
using MxClient.Startup;
using MxClient.UI.Recovered;
using MxClient.UI.Layout;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private void QueueFirstRunHelp()
    {
        var config = ApplicationStartup.GetConfig();
        if (SnapshotMode || (config.HelpShownOnce && config.AcknowledgmentsShownOnce))
            return;

        BeginInvoke(() =>
        {
            if (IsDisposed || Disposing)
                return;
            if (!config.AcknowledgmentsShownOnce)
                ShowAcknowledgments();
            if (!IsDisposed && !Disposing && !config.HelpShownOnce)
                ShowHelp();
        });
    }

    private void ShowHelp()
    {
        if (SnapshotMode || IsDisposed || Disposing)
            return;

        try
        {
            using var help = new HelpForm();
            UiScaleManager.GSPyFdn57jA(help, n8MUvkLxHJ);
            Rectangle workingArea = Screen.FromControl(this).WorkingArea;
            help.Size = new Size(Math.Min(help.Width, workingArea.Width - 24), Math.Min(help.Height, workingArea.Height - 24));
            help.ShowDialog(this);
            ApplicationStartup.GetConfig().HelpShownOnce = true;
            ApplicationStartup.GetConfig().Save();
        }
        catch (Exception exception)
        {
            SetStatus("使用说明：打开失败（" + exception.Message + "）");
        }
    }

    private void ShowAcknowledgments()
    {
        using var thanks = new AcknowledgmentsForm();
        UiScaleManager.GSPyFdn57jA(thanks, n8MUvkLxHJ);
        Rectangle workingArea = Screen.FromControl(this).WorkingArea;
        thanks.Size = new Size(Math.Min(thanks.Width, workingArea.Width - 24), Math.Min(thanks.Height, workingArea.Height - 24));
        thanks.ShowDialog(this);
        var config = ApplicationStartup.GetConfig();
        config.AcknowledgmentsShownOnce = true;
        if (!config.TrySave())
            SetStatus("致谢已阅读，保存失败，下次启动可能再次显示。");
    }
}
