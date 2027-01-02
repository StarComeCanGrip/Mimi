using System;
using System.Drawing;
using System.Windows.Forms;
using MxClient.Startup;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private float ResolveWindowScale(int percent)
    {
        float? fixedScale = WindowScalePolicy.FixedScale(ApplicationStartup.GetConfig().UiAutoScale,
            percent, Environment.GetEnvironmentVariable("TIANJI_UI_SCALE"), ScaleOverride);
        if (fixedScale.HasValue)
            return fixedScale.Value;

        var screen = IsHandleCreated ? Screen.FromControl(this) : Screen.FromPoint(Cursor.Position);
        using var graphics = Graphics.FromHwnd(IntPtr.Zero);
        float desktopDpi = graphics.DpiX;
        int systemDpi = DpiTextMetrics.qcJyMKeUPcI();
        var mode = Application.HighDpiMode;
        float layoutDpi = WindowScalePolicy.LayoutDpi(mode, systemDpi, desktopDpi);
        float scale = WindowScalePolicy.GameScale(layoutDpi / 96f, screen.WorkingArea.Size, percent);
        qtOILAAUid($"window-scale-input mode={mode} system-dpi={systemDpi} desktop-dpi={desktopDpi} layout-dpi={layoutDpi} ui={scale:0.###}");
        return scale;
    }

    private void ApplyInitialWindowScale()
    {
        n1WQKNnoJF = ApplicationStartup.GetConfig().WindowScalePercent;
        n8MUvkLxHJ = ResolveWindowScale(n1WQKNnoJF);
        UiScaleManager.j2hyFnuv4WA = n8MUvkLxHJ;
        var size = WindowScalePolicy.ScaledSize(WindowScalePolicy.GameSize, n8MUvkLxHJ);
        ClientSize = size;
        MinimumSize = size;
        MaximumSize = size;
        var area = SystemInformation.WorkingArea;
        qtOILAAUid($"ui-scale={n8MUvkLxHJ:0.###} client={size.Width}x{size.Height} screen={area.Width}x{area.Height}");
    }

    private void RefreshWindowScale()
    {
        int percent = ApplicationStartup.GetConfig().WindowScalePercent;
        if (percent == n1WQKNnoJF)
            return;

        float previous = n8MUvkLxHJ;
        n1WQKNnoJF = percent;
        n8MUvkLxHJ = ResolveWindowScale(percent);
        if (Math.Abs(previous - n8MUvkLxHJ) < 0.001f)
            return;

        UiScaleManager.j2hyFnuv4WA = n8MUvkLxHJ;
        SuspendLayout();
        try
        {
            var viewport = fwi77cqedO(ClientControlLayoutDefaults.khLyHYsv89Z);
            ScaleGameViewport(viewport);
            ScaleAssistantPanels();
            ScaleDetachedPanel(viewport.Width);
            a84vxnWXfp();
            if (qOWt8litlb != null)
                qOWt8litlb.Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f * n8MUvkLxHJ);
            if (_mergeWindowButton != null)
                _mergeWindowButton.Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f * n8MUvkLxHJ);
            if (_aodenuoButton != null)
                _aodenuoButton.Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f * n8MUvkLxHJ);
            LayoutGameWindow();
            Yqv7Sa1A6M();
            UpdateEmergencyButton();
            ScaleReportWindows();
            gVu3iEG1Zl();
            var area = Screen.FromControl(this).WorkingArea;
            Location = new Point(Math.Clamp(Left, area.Left, Math.Max(area.Left, area.Right - Width)),
                Math.Clamp(Top, area.Top, Math.Max(area.Top, area.Bottom - Height)));
        }
        finally
        {
            ResumeLayout(performLayout: true);
        }
        Invalidate(invalidateChildren: true);
        FPMhhTaG9A?.Invalidate(invalidateChildren: true);
    }

    private void ScaleGameViewport(Rectangle bounds)
    {
        rQSUAayTSL.rXeDu32xvc(n8MUvkLxHJ);
        rQSUAayTSL.Width = bounds.Width;
        if (_gameFlashHost != null)
            _gameFlashHost.Bounds = bounds;
        if (_loginBrowser is { } browser)
        {
            browser.Bounds = bounds;
            if (browser.CoreWebView2 is { } core)
                ObserveUiTask(FitLoginZoomAsync(browser, core));
        }
        if (nEstjKqHyM != null)
        {
            nEstjKqHyM.Bounds = bounds;
            UiScaleManager.mX9yFJiLYjF(nEstjKqHyM, n8MUvkLxHJ);
        }
        if (VYsRGaIfcA != null)
            VYsRGaIfcA.Bounds = bounds;
    }

    private void ScaleAssistantPanels()
    {
        SetPanelBounds(fPIlE0q1Y1(), hkfUfgYdPt, Vj9U14bgJf, _battleAssistantPanel, _aiAssistantPanel,
            jYkUa6qCB1, _entertainmentPanel, pTBCSkb7A8);
        SetPanelBounds(fwi77cqedO(ClientControlLayoutDefaults.hCbyHesKAi1),
            _teamManagementPanel, KYbX8bstmY, _recordingPanel);
        hkfUfgYdPt.KYv6IXFnmB(n8MUvkLxHJ);
        Vj9U14bgJf.MrwMMfT3x0(n8MUvkLxHJ);
        _battleAssistantPanel.ApplyScale(n8MUvkLxHJ);
        _aiAssistantPanel.ApplyScale(n8MUvkLxHJ);
        _teamManagementPanel.t3fyKcMnhYf(n8MUvkLxHJ);
        jYkUa6qCB1?.eqqyHWCtRNs(n8MUvkLxHJ);
        _entertainmentPanel?.eqqyHWCtRNs(n8MUvkLxHJ);
        pTBCSkb7A8?.eqqyHWCtRNs(n8MUvkLxHJ);
        KYbX8bstmY?.kZIyrLktacf(n8MUvkLxHJ);
        _recordingPanel?.ApplyScale(n8MUvkLxHJ);
    }

    private static void SetPanelBounds(Rectangle bounds, params Control?[] panels)
    {
        foreach (var panel in panels)
            if (panel != null)
                panel.Bounds = bounds;
    }

    private void ScaleDetachedPanel(int width)
    {
        if (C4Yhwk9Auy is not { IsDisposed: false } || FPMhhTaG9A == null || O7OhC6ANJ2 == null)
            return;
        FPMhhTaG9A.rXeDu32xvc(n8MUvkLxHJ);
        FPMhhTaG9A.SetBounds(0, -aG9IaZfYAU(589), width, KwtZQnqAOq());
        O7OhC6ANJ2.Width = width;
        C4Yhwk9Auy.ClientSize = new Size(width, aG9IaZfYAU(765 + AihjfY658E() - 589));
    }

    private void ScaleReportWindows()
    {
        _emergencyForm?.ApplyUiScale(n8MUvkLxHJ);
        if (_teamOverviewWindow is { IsDisposed: false })
            _teamOverviewWindow.tVv4sRsndE(n8MUvkLxHJ);
        if (_battleReportWindow is { IsDisposed: false })
            _battleReportWindow.MIHLWpJ5Ij(n8MUvkLxHJ);
        if (_replayReport is { IsDisposed: false })
            _replayReport.MIHLWpJ5Ij(n8MUvkLxHJ);
    }
}
