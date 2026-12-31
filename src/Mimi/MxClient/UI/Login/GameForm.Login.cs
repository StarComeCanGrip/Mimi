using MxClient.UI.Theming;
using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using MxClient.Core;
using MxClient.Core.Diagnostics;
namespace MxClient.UI;

public sealed partial class GameForm
{

    private async Task InitializeLoginBrowserAsync(WebView2 view)
    {
        try
        {
            string profileDirectory = AppConfig.BrowserDirectory;
            Directory.CreateDirectory(profileDirectory);
            bool? needsMapping = await NetworkConnectivityDiagnostics.f64grJhAq2M();
            if (!FLKI6EbGs6(view))
                return;
            bool mapped = needsMapping == true;
            var options = new CoreWebView2EnvironmentOptions(mapped
                ? "--hide-scrollbars --host-resolver-rules=\"MAP localhost.ptlogin2.qq.com 127.0.0.1\""
                : "--hide-scrollbars");
            CoreWebView2Environment environment;
            try
            {
                environment = await CoreWebView2Environment.CreateAsync(null, profileDirectory, options);
                if (!FLKI6EbGs6(view))
                    return;
                await view.EnsureCoreWebView2Async(environment);
            }
            catch (Exception ex) when (mapped && ex.HResult == -2147019873 && FLKI6EbGs6(view))
            {
                mapped = false;
                environment = await CoreWebView2Environment.CreateAsync(null, profileDirectory,
                    new CoreWebView2EnvironmentOptions("--hide-scrollbars"));
                if (!FLKI6EbGs6(view))
                    return;
                await view.EnsureCoreWebView2Async(environment);
            }
            if (!FLKI6EbGs6(view))
                return;
            CoreWebView2 browser = view.CoreWebView2;
            view.ZoomFactor = Math.Clamp((double)n8MUvkLxHJ * 96.0 / view.DeviceDpi, 0.25, 4.0);
            if (_clearLoginCookiesOnInit)
            {
                try { browser.CookieManager.DeleteAllCookies(); }
                catch { }
                _clearLoginCookiesOnInit = false;
            }
            browser.Settings.AreDefaultContextMenusEnabled = false;
            browser.Settings.IsStatusBarEnabled = false;
            browser.Settings.AreDevToolsEnabled = false;
            ExceptionDiagnostics.neggxWHy6IB("qq_login_view", ExceptionDiagnostics.SFPgxqJyY4E(
                ("runtime", environment.BrowserVersionString), ("dnsNeedsMapping", needsMapping),
                ("loopbackMappingRequested", mapped)));
            var diagnostics = new NetworkConnectivityDiagnostics((port, stage, item) =>
                ExceptionDiagnostics.neggxWHy6IB("qq_quick_login", ExceptionDiagnostics.SFPgxqJyY4E(
                    ("port", port), ("stage", stage), ("result", item))));
            browser.WebResourceResponseReceived += (_, args) =>
            {
                if (FLKI6EbGs6(view))
                    diagnostics.KOcgre2grhm(args.Request.Uri, args.Response.StatusCode);
            };
            browser.ServerCertificateErrorDetected += (_, args) =>
            {
                if (FLKI6EbGs6(view))
                    diagnostics.EdqgriPb8bD(args.RequestUri);
            };
            browser.NavigationStarting += (_, args) =>
            {
                if (!FLKI6EbGs6(view))
                    return;
                if (string.Equals(args.Uri, "https://17roco.qq.com/login.html", StringComparison.OrdinalIgnoreCase))
                {
                    diagnostics.J7hgr4yLMqQ();
                    KgEhub9vUg = "";
                    YunhE8YV1Q = false;
                }
                if (args.Uri.Contains("graph.qq.com", StringComparison.OrdinalIgnoreCase))
                    SetStatus("[" + ClientBrand.Name + "]请在页面里勾选「全选」并点「同意」，授权后会自动进入");
                if (pyhIx18Mad(args.Uri, out string ticket))
                {
                    args.Cancel = true;
                    _ = SGeIcVuOL1(view, ticket);
                }
            };
            browser.FrameNavigationStarting += (_, args) =>
            {
                if (FLKI6EbGs6(view) && pyhIx18Mad(args.Uri, out string ticket))
                {
                    args.Cancel = true;
                    _ = SGeIcVuOL1(view, ticket);
                }
            };
            browser.SourceChanged += (_, args) =>
            {
                if (FLKI6EbGs6(view) && pyhIx18Mad(view.Source?.ToString() ?? "", out string ticket))
                    _ = SGeIcVuOL1(view, ticket);
            };
            browser.NewWindowRequested += (_, args) =>
            {
                args.Handled = true;
                if (FLKI6EbGs6(view) && !string.IsNullOrEmpty(args.Uri))
                    browser.Navigate(args.Uri);
            };
            try
            {
                foreach (var (eventName, kind) in new[]
                {
                    ("Network.requestWillBeSent", "request"),
                    ("Network.responseReceived", "response"),
                    ("Network.loadingFailed", "failure")
                })
                {
                    browser.GetDevToolsProtocolEventReceiver(eventName).DevToolsProtocolEventReceived += (_, args) =>
                    {
                        if (FLKI6EbGs6(view))
                            diagnostics.nFYgrFw5M7v(kind, args.ParameterObjectAsJson);
                    };
                }
                await browser.CallDevToolsProtocolMethodAsync("Network.enable", "{}").WaitAsync(TimeSpan.FromSeconds(1));
            }
            catch { }
            if (FLKI6EbGs6(view))
            {
                browser.Navigate("https://17roco.qq.com/login.html");
                _ = FitLoginZoomAsync(view, browser, true);
            }
        }
        catch (Exception ex)
        {
            if (FLKI6EbGs6(view))
            {
                _loginBrowser = null;
                rQSUAayTSL.Controls.Remove(view);
                view.Dispose();
                ExceptionDiagnostics.neggxWHy6IB("qq_login_init_failed", ExceptionDiagnostics.SFPgxqJyY4E(("hresult", ex.HResult)));
                SetStatus("[" + ClientBrand.Name + "]登录页初始化失败：" + ex.Message);
            }
        }
    }
}
