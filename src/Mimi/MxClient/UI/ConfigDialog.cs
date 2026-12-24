using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using MxClient.Core;
using MxClient.Startup;
using MxClient.UI.Controls;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed class ConfigDialog : ClientSurfaceForm
{
    private readonly List<(PropertyInfo Setting, CheckBox Editor)> settings = new();
    private readonly Bitmap avatar;
    private readonly bool borderless;

    public ConfigDialog(bool dark = false)
    {
        borderless = dark;
        var fallback = dark || ClientThemeManager.DGayE0bpXES ? ClientUiSkin.MilkDragonDark : ClientUiSkin.MilkDragonLight;
        bool usePalette = ClientSkinPalette.HasSkin && (!dark || ClientThemeManager.DGayE0bpXES);
        BackColor = usePalette ? ClientSkinPalette.Background : ColorTranslator.FromHtml(fallback.Background);
        ForeColor = usePalette ? ClientSkinPalette.Text : ColorTranslator.FromHtml(fallback.Text);
        Color selected = usePalette ? ClientSkinPalette.Selected : ColorTranslator.FromHtml(fallback.Selected);
        Text = ClientBrand.Name + " · 设置";
        Icon = ClientBrand.WindowIcon;
        ClientSize = new Size(420, 600);
        StartPosition = FormStartPosition.CenterParent;
        if (borderless)
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
        }

        avatar = ClientBrand.CreateSettingsAvatar();

        var options = new BufferedPanel { Dock = DockStyle.Fill, AutoScroll = true, BackColor = BackColor };
        AddSettings(options, ApplicationStartup.GetConfig());
        var save = new Button
        {
            Text = "保存", Dock = DockStyle.Bottom, Height = 36,
            FlatStyle = FlatStyle.Flat, BackColor = selected, ForeColor = ForeColor
        };
        save.Click += SaveSettings;
        Controls.Add(options);
        Controls.Add(save);
        Controls.Add(CreateHeader(selected));
    }

    private Control CreateHeader(Color background)
    {
        var header = new BufferedPanel { Dock = DockStyle.Top, Height = ClientSkinPalette.IsKobe ? 164 : 52, BackColor = background };
        if (ClientSkinPalette.IsKobe)
            header.Paint += (_, e) => KobeThemeArtwork.DrawBanner(e.Graphics, new Rectangle(0, 52, header.Width, 112));
        var portrait = new PictureBox
        {
            Image = avatar, SizeMode = PictureBoxSizeMode.Zoom,
            Bounds = new Rectangle(10, 6, 40, 40), AccessibleName = ClientBrand.ShortName == "奶龙" ? "奶蛙头像" : ClientBrand.ShortName + "头像"
        };
        var title = new Label
        {
            Text = ClientBrand.Name + " · 设置", AutoSize = false, TextAlign = ContentAlignment.MiddleLeft,
            Bounds = new Rectangle(60, 0, 200, 52)
        };
        header.Controls.Add(portrait);
        header.Controls.Add(title);
        if (borderless)
        {
            header.MouseDown += DragHeader;
            portrait.MouseDown += DragHeader;
            title.MouseDown += DragHeader;
            var close = new Button
            {
                Text = "×", AccessibleName = "关闭", Dock = DockStyle.Right, Width = 44,
                FlatStyle = FlatStyle.Flat, BackColor = background, TabStop = false
            };
            if (ClientSkinPalette.IsKobe)
            {
                close.Dock = DockStyle.None;
                close.Size = new Size(44, 52);
                close.Location = new Point(header.Width - close.Width, 0);
                close.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            }
            close.FlatAppearance.BorderSize = 0;
            close.Click += (_, _) => Close();
            header.Controls.Add(close);
        }
        return header;
    }

    private void AddSettings(Control parent, AppConfig config)
    {
        foreach (var setting in typeof(AppConfig).GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (setting.PropertyType != typeof(bool) || setting.SetMethod?.IsPublic != true ||
                setting.GetMethod?.IsPublic != true || setting.GetIndexParameters().Length != 0)
                continue;

            CheckBox editor = borderless ? new AnimatedCheckBox() : new CheckBox();
            editor.Text = setting.Name;
            editor.Bounds = new Rectangle(12, 8 + settings.Count * 26, 380, 24);
            editor.Checked = (bool)setting.GetValue(config)!;
            parent.Controls.Add(editor);
            settings.Add((setting, editor));
        }
    }

    private void SaveSettings(object? sender, EventArgs e)
    {
        var config = ApplicationStartup.GetConfig();
        foreach (var (setting, editor) in settings)
            setting.SetValue(config, editor.Checked);
        config.Save();
        Close();
    }

    private void DragHeader(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
            return;

        const int nonClientLeftButtonDown = 0x00A1;
        const int caption = 2;
        ReleaseCapture();
        SendMessage(Handle, nonClientLeftButtonDown, caption, 0);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            avatar?.Dispose();
        base.Dispose(disposing);
    }

    [DllImport("user32.dll")]
    private static extern bool ReleaseCapture();

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern nint SendMessage(nint window, int message, nint wParam, nint lParam);
}
