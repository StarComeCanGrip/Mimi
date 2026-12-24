using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Accessibility;

namespace MxClient.UI.Controls;

internal sealed partial class FlashActiveXHost
{
    private Timer? printMenuTimer;
    private bool? previousPrintMenuSetting;

    internal void ShowGamePrintDialog(Action<string> reportStatus)
    {
        if (printMenuTimer != null)
            return;
        if (!IsHandleCreated || IsDisposed || Disposing)
        {
            reportStatus("一键打印：游戏控件尚未就绪");
            return;
        }

        nint gameWindow = Handle;
        uint thread = PrintNative.GetWindowThreadProcessId(gameWindow, out uint process);
        if (process != Environment.ProcessId || PrintNative.ClassName(gameWindow) != "MacromediaFlashPlayerActiveX")
        {
            reportStatus("一键打印：当前控件没有可用的 Flash 打印入口");
            return;
        }

        previousPrintMenuSetting = f9j4uyS6ZE("Menu") as bool?;
        if (!VSe40MR9nt("Menu", true))
        {
            reportStatus("一键打印：无法打开游戏打印菜单");
            return;
        }

        long deadline = Environment.TickCount64 + 2000;
        printMenuTimer = new Timer { Interval = 25 };
        printMenuTimer.Tick += (_, _) =>
        {
            if (IsDisposed || Disposing)
            {
                FinishPrintMenuRequest();
                return;
            }

            var threadInfo = new PrintNative.GuiThreadInfo { Size = (uint)Marshal.SizeOf<PrintNative.GuiThreadInfo>() };
            nint menuWindow = 0;
            // Restrict selection to the menu owned by this exact Flash HWND on this UI thread.
            if (PrintNative.GetGUIThreadInfo(thread, ref threadInfo) && threadInfo.MenuOwner == gameWindow)
            {
                PrintNative.EnumThreadWindows(thread, (window, _) =>
                {
                    if (PrintNative.ClassName(window) == "#32768")
                        menuWindow = window;
                    return true;
                }, 0);
            }

            if (menuWindow == 0)
            {
                if (Environment.TickCount64 >= deadline)
                {
                    FinishPrintMenuRequest();
                    reportStatus("一键打印：游戏打印菜单未响应，请稍后重试");
                }
                return;
            }

            printMenuTimer.Stop();
            IAccessible? accessible = null;
            try
            {
                var info = new PrintNative.MenuBarInfo { Size = (uint)Marshal.SizeOf<PrintNative.MenuBarInfo>() };
                if (!PrintNative.GetMenuBarInfo(menuWindow, -4, 0, ref info))
                    throw new InvalidOperationException("无法读取游戏菜单");

                for (int index = 0; index < PrintNative.GetMenuItemCount(info.Menu); index++)
                {
                    var text = new StringBuilder(256);
                    PrintNative.GetMenuString(info.Menu, (uint)index, text, text.Capacity, 0x400);
                    string label = text.ToString().Replace("&", "").Trim().TrimEnd('.', '…');
                    if (label != "打印" && label != "列印" && !label.Equals("Print", StringComparison.OrdinalIgnoreCase))
                        continue;

                    Guid accessibleId = typeof(IAccessible).GUID;
                    Marshal.ThrowExceptionForHR(PrintNative.AccessibleObjectFromWindow(menuWindow, 0xFFFFFFFC, ref accessibleId, out accessible));
                    accessible.accDoDefaultAction(index + 1);
                    reportStatus("一键打印：已请求游戏打印对话框，取消或关闭后返回游戏");
                    return;
                }
                throw new InvalidOperationException("游戏菜单没有打印选项");
            }
            catch (Exception exception) when (exception is COMException or InvalidOperationException)
            {
                PrintNative.PostMessage(menuWindow, 0x001F, 0, 0);
                reportStatus("一键打印：" + exception.Message);
            }
            finally
            {
                if (accessible != null)
                    Marshal.ReleaseComObject(accessible);
                FinishPrintMenuRequest();
            }
        };

        printMenuTimer.Start();
        PrintNative.PostMessage(gameWindow, 0x0204, 2, 0x00080008);
        PrintNative.PostMessage(gameWindow, 0x0205, 0, 0x00080008);
    }

    private void FinishPrintMenuRequest()
    {
        printMenuTimer?.Stop();
        printMenuTimer?.Dispose();
        printMenuTimer = null;
        if (previousPrintMenuSetting.HasValue && IsHandleCreated && !IsDisposed)
            VSe40MR9nt("Menu", previousPrintMenuSetting.Value);
        previousPrintMenuSetting = null;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            FinishPrintMenuRequest();
        base.Dispose(disposing);
    }

    private static class PrintNative
    {
        internal delegate bool WindowCallback(nint window, nint parameter);
        [StructLayout(LayoutKind.Sequential)] internal struct Rect { public int Left, Top, Right, Bottom; }
        [StructLayout(LayoutKind.Sequential)] internal struct GuiThreadInfo
        {
            public uint Size, Flags;
            public nint Active, Focus, Capture, MenuOwner, MoveSize, Caret;
            public Rect CaretRect;
        }
        [StructLayout(LayoutKind.Sequential)] internal struct MenuBarInfo
        {
            public uint Size;
            public Rect Rectangle;
            public nint Menu, Window;
            public uint Flags;
        }
        [DllImport("user32.dll")] internal static extern uint GetWindowThreadProcessId(nint window, out uint process);
        [DllImport("user32.dll")] internal static extern bool GetGUIThreadInfo(uint thread, ref GuiThreadInfo info);
        [DllImport("user32.dll")] internal static extern bool EnumThreadWindows(uint thread, WindowCallback callback, nint parameter);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetClassName(nint window, StringBuilder text, int count);
        [DllImport("user32.dll")] internal static extern bool GetMenuBarInfo(nint window, int objectId, int itemId, ref MenuBarInfo info);
        [DllImport("user32.dll")] internal static extern int GetMenuItemCount(nint menu);
        [DllImport("user32.dll", CharSet = CharSet.Unicode)] internal static extern int GetMenuString(nint menu, uint item, StringBuilder text, int count, uint flags);
        [DllImport("user32.dll")] internal static extern bool PostMessage(nint window, uint message, nint wParam, nint lParam);
        [DllImport("oleacc.dll")] internal static extern int AccessibleObjectFromWindow(nint window, uint objectId, ref Guid interfaceId, [MarshalAs(UnmanagedType.Interface)] out IAccessible accessible);

        internal static string ClassName(nint window)
        {
            var text = new StringBuilder(128);
            GetClassName(window, text, text.Capacity);
            return text.ToString();
        }
    }
}
