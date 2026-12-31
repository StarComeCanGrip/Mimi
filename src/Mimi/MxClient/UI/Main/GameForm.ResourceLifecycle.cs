using MxClient.UI.Theming;
using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core.Net.Recovered;
using MxClient.Core.Resources;
using MxClient.Startup;
using MxClient.UI.Recovered;
using MxClient.UI.Wallpaper;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private async Task CompleteResourceCloseAsync()
    {
        _resourceCloseInProgress = true;
        Enabled = false;
        bool shouldClose = false;
        try
        {
            ResourceResetResult result = await ResourceProxyController.N4lguTBcvo8();
            if (IsDisposed)
                return;
            shouldClose = result.s6NgKdbSn1A() || ThemedMessageBox.KxVDa71I1h(this,
                "退出前资源清理尚未完成：\r\n" + result.aYtgKeOnUXj() + "\r\n\r\n仍要退出吗？残留映射可能影响其他辅助；选“否”可留在窗口重试。",
                ClientBrand.Name + " · 退出清理未完成", MessageBoxButtons.YesNo, MessageBoxIcon.Exclamation,
                MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                ThemedMessageBox.KxVDa71I1h(this, "退出清理未完成：" + ex.Message);
        }
        finally
        {
            _resourceCloseInProgress = false;
            if (!IsDisposed)
                Enabled = true;
            if (!shouldClose)
                ResourceProxyController.c0xguAE1GKZ();
        }
        if (shouldClose && !IsDisposed)
        {
            _resourceCloseApproved = true;
            BeginInvoke(new Action(Close));
        }
    }

    private async void ReleaseDisabledCompatibilityProxyAsync()
    {
        if (ApplicationStartup.GetConfig().OfflineMode || _httpsProxy == null || _releasingCompatibilityProxy)
            return;
        _releasingCompatibilityProxy = true;
        try
        {
            _httpsProxy.Dispose();
            _httpsProxy = null;
            ResourceResetResult result = await ResourceProxyController.WJAgKb55uSC(true);
            if (!IsDisposed && !result.s6NgKdbSn1A())
            {
                SetStatus(result.aYtgKeOnUXj());
                ThemedMessageBox.KxVDa71I1h(this, result.aYtgKeOnUXj(), ClientBrand.Name + " · 资源恢复",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed)
                SetStatus("资源拦截关闭未完成：" + ex.Message);
        }
        finally
        {
            _releasingCompatibilityProxy = false;
        }
    }

    private async Task PrepareStaticBackgroundAsync(FlashPlaybackResourceSession movie, string backgroundId, int revision)
    {
        try
        {
            string background = backgroundId.Length == 0 ? ""
                : await Task.Run(() => movie.lATgHl65XQV(SceneBackgroundStore.bKXydNY7VUi(backgroundId)));
            if (!IsDisposed && revision == jNHRWDTRj6 && movie == _playbackResources)
            {
                qlbR3WcP4S = background;
                AbTRqJO9mn = Environment.TickCount64 + 15000;
                RPkqLH4adk();
            }
        }
        catch (Exception ex)
        {
            if (!IsDisposed && revision == jNHRWDTRj6 && movie == _playbackResources)
                SetStatus("静态背景未应用：" + ex.Message);
        }
    }
}
