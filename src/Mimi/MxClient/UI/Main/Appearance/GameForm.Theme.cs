using System;
using System.Drawing;
using System.Windows.Forms;
using System.Threading.Tasks;
using MxClient.Core;
using MxClient.Core.Combat;
using MxClient.Startup;
using MxClient.UI.Controls;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private OutlinedActionButton? _themeButton;
    private OutlinedActionButton? _aodenuoButton;

    private Rectangle GetThemeButtonBounds()
    {
        var next = ShowTitleMusicControls ? GetTitleMusicButtonBounds() : GetMergeButtonBounds();
        return new Rectangle(next.Left - 58, next.Top, 52, next.Height);
    }

    private Rectangle GetAodenuoButtonBounds()
    {
        var theme = GetThemeButtonBounds();
        return new Rectangle(theme.Left - 78, theme.Top, 74, theme.Height);
    }

    private void CreateThemeSelector()
    {
        var menu = new ContextMenuStrip();
        var button = new OutlinedActionButton { Text = "主题", AccessibleName = "切换界面主题", Font = _mergeWindowButton.Font };
        _themeButton = button;
        var milkDragon = new ToolStripMenuItem("奶龙原生", null, (_, _) => SelectBuiltInTheme(BuiltInTheme.MilkDragon));
        var miku = new ToolStripMenuItem("初音未来", null, (_, _) => SelectBuiltInTheme(BuiltInTheme.HatsuneMiku));
        var kobe = new ToolStripMenuItem("科比", null, (_, _) => SelectBuiltInTheme(BuiltInTheme.Kobe));
        var dreamGalaxy = new ToolStripMenuItem("挽梦坠星河", null, (_, _) => SelectBuiltInTheme(BuiltInTheme.DreamGalaxy));
        var custom = new ToolStripMenuItem("自定义外观", null, (_, _) => SelectBuiltInTheme(null));
        menu.Items.AddRange(new ToolStripItem[] { milkDragon, miku, kobe, dreamGalaxy, custom });
        menu.Opening += (_, _) =>
        {
            var config = ApplicationStartup.GetConfig();
            milkDragon.Checked = ClientSkinPalette.IsMilkDragon;
            miku.Checked = ClientSkinPalette.IsMiku;
            kobe.Checked = ClientSkinPalette.ActiveBuiltInTheme == BuiltInTheme.Kobe;
            dreamGalaxy.Checked = ClientSkinPalette.ActiveBuiltInTheme == BuiltInTheme.DreamGalaxy;
            custom.Visible = config.ClientUiTheme?.IsValid() == true || !string.IsNullOrEmpty(config.ThemeArtworkId);
            custom.Checked = !ClientSkinPalette.ActiveBuiltInTheme.HasValue;
        };
        button.Click += (_, _) => menu.Show(button, new Point(0, button.Height));
        button.Disposed += (_, _) => menu.Dispose();
        Controls.Add(button);

        var aodenuo = new OutlinedActionButton
        {
            Text = "奥德诺卡PP",
            AccessibleName = "一键卡奥德诺PP和压血",
            Font = _mergeWindowButton.Font
        };
        _aodenuoButton = aodenuo;
        aodenuo.Click += (_, _) => ObserveUiTask(RunAodenuoQuickRoutineAsync());
        Controls.Add(aodenuo);
    }

    private async Task RunAodenuoQuickRoutineAsync()
    {
        string message = await ExecuteBattleRoutineAsync(
            "奥德诺卡PP和压血",
            (fight, ct) =>
            {
                // 例程已刷新背包，此时再选目标，避免使用上次的队伍缓存。
                TeamPet? target = AodenuoSuppression.SelectedAodenuoTarget(JJbV0t7Qwi());
                if (target == null)
                    throw new InvalidOperationException("队伍中没有携带【震引明光】的钧霆奥德诺。");
                return RunAodenuoSuppressionAsync(fight, OneHpPetKey.Of(target), ct);
            },
            355,
            toolbarPressure: true);
        if (!IsDisposed && !Disposing) SetStatus(message);
    }

    private void SelectBuiltInTheme(BuiltInTheme? theme)
    {
        var config = ApplicationStartup.GetConfig();
        config.SelectedBuiltInTheme = theme;
        RefreshClientAppearance();
        if (!config.TrySave()) SetStatus("主题已切换，保存失败，本次运行有效。");
    }

    private void ApplyThemeBrand()
    {
        if (_musicCancellation != null && _musicIsKobe != ClientSkinPalette.IsKobe)
        {
            StopMusic();
            ObserveUiTask(ToggleMusicAsync());
        }
        Text = AreWindowsMerged() ? ClientBrand.Name + " · 合并窗体" : ClientBrand.Name;
        Icon = ClientBrand.WindowIcon;
        if (_trayIcon != null)
        {
            _trayIcon.Icon = Icon;
            _trayIcon.Text = ClientBrand.Name;
            if (_trayIcon.ContextMenuStrip?.Items.Count > 0)
                _trayIcon.ContextMenuStrip.Items[0].Text = "显示" + ClientBrand.Name;
        }
    }
}
