using System;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core;
using MxClient.Core.Data.Update;
using MxClient.Core.Diagnostics;
using MxClient.Core.Privacy;
using MxClient.Core.Server;
using MxClient.Core.Server.Recovered;
using MxClient.Interop;
using MxClient.UI;
using MxClient.UI.Recovered;

namespace MxClient.Startup;

internal static partial class ApplicationStartup
{
    private static int RunDesktop(string[] args, int windowSlot)
    {
        if (windowSlot > 1)
        {
            // Keep the existing directory name so multiple windows retain isolated caches.
            string temporaryDirectory = Path.Combine(Path.GetTempPath(), "tianji" + windowSlot);
            try
            {
                Directory.CreateDirectory(temporaryDirectory);
                Environment.SetEnvironmentVariable("TEMP", temporaryDirectory);
                Environment.SetEnvironmentVariable("TMP", temporaryDirectory);
            }
            catch
            {
                // Preserve the original fallback to the system temporary directory.
            }
        }

        AppConfig.BoRyIjJES3W(windowSlot);
        startupStage = "读取本机配置";
        ExceptionDiagnostics.NTCgx3IsmQo(AppConfig.OwnPath("diagnostics"), windowSlot);
        UnhandledExceptionReporter.OesdKCrd6d();
        SetConfig(AppConfig.Load());
        ConfigureWindowsForms(GetConfig());
        MimiPresence.TerminateRequested += zMEGUQmaeu;
        UnhandledExceptionReporter.uFHdPOYxRr(GetConfig().SuppressErrors);

        startupStage = "群验证";
        using var startupCancellation = new CancellationTokenSource();
        Task<bool> startupVerification = null;
        bool launchLocalTest = LocalTestPrivacy.OperatorServicesDisabled;
        if (!launchLocalTest)
        {
            if (!GroupVerificationClient.saiypSSHVOh(GetConfig()))
                GroupVerificationClient.uH7ypGk9F1T(GetConfig());

            if (GroupVerificationClient.saiypSSHVOh(GetConfig()))
            {
                GroupVerificationClient.seFyp6LmZOl(GetConfig());
                startupVerification = GroupVerificationClient.cpyypcHttDL(GetConfig(), startupCancellation.Token);
            }
            else
            {
                using var verificationForm = new GroupVerificationForm(GetConfig(), () => 0u);
#if DEBUG
                verificationForm.EnableDebugEntry();
#endif
                DialogResult verificationResult = verificationForm.ShowDialog();
#if DEBUG
                launchLocalTest = verificationForm.DebugModeRequested;
#endif
                if (!launchLocalTest && verificationResult != DialogResult.OK)
                    return 0;
            }
        }

        startupStage = "加载游戏资料";
        Task<bool> loadingData = Task.Run(() => GameData.Initialize());
        SetGameApi(new RocoApi(GetConfig()));
        LegacyBrowserFeatureControl.Yb86uOd76T();
        if (launchLocalTest)
        {
            if (!loadingData.GetAwaiter().GetResult())
            {
                MessageBox.Show("无法加载游戏资料。请检查 EXE 旁的 data 文件夹，修正后重新启动。\n\n" + GameData.StatusText + "\n\n资料目录：" + GameData.SourceDir,
                    "奶龙微端 · 数据库加载失败", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 1;
            }

            startupStage = "打开本地测试主界面";
            using var mainWindow = GameForm.ForLogin();
            mainWindow.Text += " · 本地测试（运营方联网已关闭）";
            mainWindow.SetStatus(LocalTestPrivacy.DisabledMessage);
            startupStage = null;
            Application.Run(mainWindow);
            ExceptionDiagnostics.TAKgxVAnHNN();
            return 0;
        }

        startupStage = "打开启动器";
        var launcher = new LauncherForm(startupVerification, loadingData);
        launcher.FormClosed += (_, _) =>
        {
            startupCancellation.Cancel();
            if (!MainWindowStarted)
                Application.Exit();
        };
        launcher.a6ukfIlUbK += () =>
        {
            try
            {
                UpdateService.Default.StatusChanged += status => GameData.SetUpdateNote(status.ShortNote);
                UpdateService.Default.StartBackground(args.Any(argument => argument.Equals("--reload-data", StringComparison.OrdinalIgnoreCase)));
            }
            catch
            {
                // The retained launcher treats background updates as optional.
            }
        };
        launcher.Show();
        startupStage = null;
        Application.Run();
        ExceptionDiagnostics.TAKgxVAnHNN();
        return 0;
    }
}
