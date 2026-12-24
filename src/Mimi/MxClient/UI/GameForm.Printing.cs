using System;
using System.Drawing;
using System.Runtime.InteropServices;
using Microsoft.Web.WebView2.Core;
using MxClient.UI.Controls;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private OutlinedActionButton? quickPrintButton;

    private void CreateQuickPrintButton()
    {
        quickPrintButton = new OutlinedActionButton { Text = "一键打印", Font = _mergeWindowButton.Font };
        quickPrintButton.Click += (_, _) => PrintCurrentGamePage();
        Controls.Add(quickPrintButton);
    }

    private void LayoutQuickPrintButton()
    {
        if (quickPrintButton == null)
            return;

        Rectangle liveButton = GetMergeButtonBounds();
        quickPrintButton.Bounds = fwi77cqedO(new Rectangle(liveButton.Right + 6, liveButton.Top, 84, liveButton.Height));
        quickPrintButton.Font = _mergeWindowButton.Font;
    }

    private void PrintCurrentGamePage()
    {
        try
        {
            if (_gameFlashHost != null && !_gameFlashHost.IsDisposed)
            {
                _gameFlashHost.ShowGamePrintDialog(SetStatus);
                return;
            }

            if (_loginBrowser?.CoreWebView2 != null)
            {
                _loginBrowser.CoreWebView2.ShowPrintUI(CoreWebView2PrintDialogKind.System);
                SetStatus("一键打印：已打开当前网页的打印对话框，取消或关闭后返回页面");
                return;
            }

            SetStatus("一键打印：当前网页或游戏控件尚未就绪");
        }
        catch (Exception exception) when (exception is COMException or InvalidOperationException)
        {
            SetStatus("一键打印：无法打开打印对话框（" + exception.Message + "）");
        }
    }
}
