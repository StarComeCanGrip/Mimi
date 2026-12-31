using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class AcknowledgmentsForm : ClientSurfaceForm
{
    internal const string ProfileUrl = "https://space.bilibili.com/1830397102";

    internal AcknowledgmentsForm()
    {
        Text = ClientBrand.Name + " · 致谢乘物游心";
        Icon = ClientBrand.WindowIcon;
        AutoScaleMode = AutoScaleMode.None;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(720, 640);
        MinimumSize = new Size(460, 360);
        ShowInTaskbar = false;
        MinimizeBox = false;
        Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 10f);
        BackColor = ClientSkinPalette.HasSkin ? ClientSkinPalette.Panel : SystemColors.Control;
        ForeColor = ClientSkinPalette.HasSkin ? ClientSkinPalette.Text : SystemColors.ControlText;
        Padding = new Padding(20);

        var header = new Panel { Dock = DockStyle.Top, Height = 122 };
        var introduction = new Label
        {
            Text = "感谢 B 站 UP 主「乘物游心」！\r\n本软件基于他的天机微端开发，欢迎关注原作者、为喜欢的作品点赞。",
            Dock = DockStyle.Top, Height = 66, AutoSize = false
        };
        var profile = new Button
        {
            Text = "去 B 站关注乘物游心", AccessibleDescription = ProfileUrl,
            Bounds = new Rectangle(0, 72, 240, 36), FlatStyle = FlatStyle.Flat,
            BackColor = ClientSkinPalette.HasSkin ? ClientSkinPalette.Selected : SystemColors.Control,
            ForeColor = ForeColor, Cursor = Cursors.Hand
        };
        profile.Click += (_, _) =>
        {
            try
            {
                Process.Start(new ProcessStartInfo(ProfileUrl) { UseShellExecute = true });
            }
            catch (Exception exception) when (exception is Win32Exception or InvalidOperationException)
            {
                ThemedMessageBox.KxVDa71I1h(this, "未能打开浏览器，请复制主页地址访问：\r\n" + ProfileUrl,
                    "乘物游心的 B 站主页", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        };
        header.Controls.Add(profile);
        header.Controls.Add(introduction);

        using Stream stream = typeof(AcknowledgmentsForm).Assembly.GetManifestResourceStream("Mimi.Acknowledgments")
            ?? throw new InvalidOperationException("内置致谢资源缺失");
        using var reader = new StreamReader(stream, Encoding.UTF8);
        var body = new TextBox
        {
            AccessibleName = "致谢乘物游心正文", Dock = DockStyle.Fill,
            Multiline = true, ReadOnly = true, WordWrap = true, ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.None, BackColor = BackColor, ForeColor = ForeColor,
            Text = reader.ReadToEnd().Replace("\r\n", "\n").Replace("\n", "\r\n")
        };
        var close = new Button { Text = "关闭", Dock = DockStyle.Bottom, Height = 36, DialogResult = DialogResult.OK };
        Controls.Add(body);
        Controls.Add(close);
        Controls.Add(header);
        AcceptButton = close;
        CancelButton = close;
        Shown += (_, _) =>
        {
            body.Select(0, 0);
            body.ScrollToCaret();
            profile.Focus();
        };
    }
}
