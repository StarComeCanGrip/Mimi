using System;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

/// <summary>首次启动和外观设置共用的使用说明窗口。</summary>
internal sealed class HelpForm : ClientSurfaceForm
{
    public HelpForm()
    {
        Text = "奶龙微端 · 使用说明与免责声明";
        AutoScaleMode = AutoScaleMode.None;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = false;
        MaximizeBox = false;
        ClientSize = new Size(620, 590);
        MinimumSize = new Size(420, 360);
        Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 10f);
        BackColor = Color.FromArgb(30, 30, 31);
        ForeColor = Color.FromArgb(230, 230, 230);
        var helpTextBox = new TextBox
        {
            Bounds = new Rectangle(20, 18, 580, 512),
            Anchor = (AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right),
            Multiline = true,
            ReadOnly = true,
            WordWrap = true,
            ScrollBars = ScrollBars.Vertical,
            BorderStyle = BorderStyle.None,
            BackColor = BackColor,
            ForeColor = ForeColor,
            Text = ReadHelpText().Replace("\r\n", "\n").Replace("\n", "\r\n"),
            Margin = Padding.Empty
        };
        var closeButton = new Button
        {
            Text = "知道了",
            Bounds = new Rectangle(504, 546, 96, 30),
            Anchor = (AnchorStyles.Bottom | AnchorStyles.Right),
            DialogResult = DialogResult.OK,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(55, 55, 58),
            ForeColor = ForeColor,
            Margin = Padding.Empty,
            Cursor = Cursors.Hand
        };
        closeButton.FlatAppearance.BorderColor = Color.FromArgb(90, 90, 94);
        var licenseButton = new Button
        {
            Text = "MIT 许可与来源",
            Bounds = new Rectangle(20, 546, 164, 30),
            Anchor = AnchorStyles.Bottom | AnchorStyles.Left,
            FlatStyle = FlatStyle.Flat,
            BackColor = closeButton.BackColor,
            ForeColor = ForeColor,
            Cursor = Cursors.Hand
        };
        licenseButton.FlatAppearance.BorderColor = closeButton.FlatAppearance.BorderColor;
        licenseButton.Click += (_, _) => ShowLicense();
        Controls.Add(helpTextBox);
        Controls.Add(closeButton);
        Controls.Add(licenseButton);
        AcceptButton = closeButton;
        CancelButton = closeButton;
        HandleCreated += (_, _) =>
        {
            ClientAppearanceSettings.xsS6Omi003(this, true);
        };
        Shown += (_, _) =>
        {
            helpTextBox.SelectionStart = 0;
            helpTextBox.SelectionLength = 0;
            helpTextBox.ScrollToCaret();
            closeButton.Focus();
        };
    }

    private static string ReadHelpText()
    {
        return ReadEmbeddedText("Mimi.HelpText");
    }

    private void ShowLicense()
    {
        Rectangle workingArea = Screen.FromControl(this).WorkingArea;
        using var license = new ClientSurfaceForm
        {
            Text = "奶龙微端 · MIT 许可与来源",
            StartPosition = FormStartPosition.CenterParent,
            Size = new Size(Math.Min(760, workingArea.Width - 24), Math.Min(620, workingArea.Height - 24)),
            MinimumSize = new Size(420, 300),
            Font = Font,
            BackColor = BackColor,
            ForeColor = ForeColor,
            ShowInTaskbar = false,
            MinimizeBox = false,
            MaximizeBox = false
        };
        var close = new Button { Text = "关闭", Dock = DockStyle.Bottom, Height = 36, DialogResult = DialogResult.OK };
        var text = new TextBox
        {
            Dock = DockStyle.Fill,
            Multiline = true,
            ReadOnly = true,
            WordWrap = true,
            ScrollBars = ScrollBars.Vertical,
            BackColor = BackColor,
            ForeColor = ForeColor,
            Text = (ReadEmbeddedText("Mimi.LicenseNotice") + "\n\n" + ReadEmbeddedText("Mimi.MitLicense"))
                .Replace("\r\n", "\n").Replace("\n", "\r\n")
        };
        license.Controls.Add(text);
        license.Controls.Add(close);
        license.AcceptButton = close;
        license.CancelButton = close;
        license.ShowDialog(this);
    }

    private static string ReadEmbeddedText(string resourceName)
    {
        using Stream stream = typeof(HelpForm).Assembly.GetManifestResourceStream(resourceName)
            ?? throw new InvalidOperationException("内置说明资源缺失：" + resourceName);
        using var reader = new StreamReader(stream, Encoding.UTF8);
        return reader.ReadToEnd();
    }

    static HelpForm()
    {
        MainObfuscationRuntime.y9vKDXS2hFZ();
    }
}
