using System;
using System.Drawing;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core.Audio;
using MxClient.Startup;
using MxClient.UI.Layout;
using MxClient.UI.Controls;
using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private CancellationTokenSource? _musicCancellation;
    private bool _musicPlaying;
    private bool _musicIsKobe;
    private bool _musicWindowMoving;
    private MusicBounceFrameTimer? _musicBounceTimer;
    private MusicBouncePreview? _bouncePreview;
    private Rectangle _bounceHoverArea;
    private long _bounceStartedAt;
    private OutlinedActionButton? _titleMusicButton;
    private CheckBox? _titleBounceCheckBox;

    private void CreateTitleMusicControls()
    {
        _titleMusicButton = new OutlinedActionButton { Text = "打开音乐", Font = _mergeWindowButton.Font };
        _titleMusicButton.Click += (_, _) => ObserveUiTask(ToggleMusicAsync());
        _titleBounceCheckBox = new CheckBox
        {
            Text = "保持Q弹",
            Font = _mergeWindowButton.Font,
            Checked = ApplicationStartup.GetConfig().MusicBounceEnabled
        };
        _titleBounceCheckBox.CheckedChanged += (_, _) => SetMusicBounceEnabled(_titleBounceCheckBox.Checked);
        Controls.Add(_titleMusicButton);
        Controls.Add(_titleBounceCheckBox);
    }

    private Rectangle GetTitleMusicButtonBounds() => new(GetMergeButtonBounds().Left - 150, 4, 70, 22);

    private bool ShowTitleMusicControls => GetFoldedToolbarHeight() > 0 || tKKZvCSYPj();

    private void LayoutTitleMusicControls()
    {
        _titleMusicButton.Visible = _titleBounceCheckBox.Visible = ShowTitleMusicControls;
        var music = GetTitleMusicButtonBounds();
        _titleMusicButton.Bounds = fwi77cqedO(music);
        _titleBounceCheckBox.Bounds = fwi77cqedO(new Rectangle(music.Right + 3, music.Top, 74, music.Height));
    }

    private void SetMusicBounceEnabled(bool enabled)
    {
        var config = ApplicationStartup.GetConfig();
        if (config.MusicBounceEnabled == enabled) return;
        config.MusicBounceEnabled = enabled;
        if (_titleBounceCheckBox != null) _titleBounceCheckBox.Checked = enabled;
        RefreshMusicBounce();
        RedrawMusicButton();
        config.Save();
    }

    private async Task ToggleMusicAsync()
    {
        if (_musicCancellation != null)
        {
            StopMusic();
            SetStatus("音乐已关闭");
            return;
        }

        using var cancellation = new CancellationTokenSource();
        _musicCancellation = cancellation;
        bool kobe = _musicIsKobe = ClientSkinPalette.IsKobe;
        var ui = SynchronizationContext.Current!;
        RedrawMusicButton();
        try
        {
            string path = Path.Combine(AppContext.BaseDirectory, "assets", "music", kobe ? "BV1ib421E7L5.m4a" : "BV1T14z6FEuK.m4a");
            await Task.Run(() => MusicPlayback.Play(path, () => ui.Post(_ =>
            {
                if (_musicCancellation != cancellation || IsDisposed || Disposing) return;
                _musicPlaying = true;
                SetStatus(kobe ? "正在单曲循环《See You Again》二倍速版" : "正在单曲循环《朋友的酒》DJ 版");
                RefreshMusicBounce();
            }, null), cancellation.Token));
        }
        catch (OperationCanceledException) when (cancellation.IsCancellationRequested) { }
        catch (Exception ex)
        {
            if (_musicCancellation == cancellation) SetStatus("音乐播放失败：" + ex.GetBaseException().Message);
        }
        finally
        {
            if (_musicCancellation == cancellation) StopMusic();
        }
    }

    private void StopMusic()
    {
        var cancellation = _musicCancellation;
        _musicCancellation = null;
        _musicPlaying = false;
        cancellation?.Cancel();
        StopMusicBounce();
        if (cancellation != null) RedrawMusicButton();
    }

    private void RedrawMusicButton()
    {
        if (_titleMusicButton != null) _titleMusicButton.Text = _musicCancellation == null ? "打开音乐" : "关闭音乐";
        c0v7airI71(new Rectangle(0, 0, 959, ClientControlLayoutDefaults.pVdyHd04ooa.Height));
    }

    private void RefreshMusicBounce()
    {
        if (!_musicPlaying || _musicWindowMoving || WindowState != FormWindowState.Normal ||
            !Visible || !ApplicationStartup.GetConfig().MusicBounceEnabled)
        {
            StopMusicBounce();
            return;
        }
        if (_musicBounceTimer != null) return;
        _bounceStartedAt = Environment.TickCount64;
        _musicBounceTimer = new MusicBounceFrameTimer(SynchronizationContext.Current!, UpdateMusicBounce);
    }

    private int UpdateMusicBounce()
    {
        const int frameIntervalMs = 33;
        var rest = Bounds;
        var mouse = System.Windows.Forms.Cursor.Position;
        long now = Environment.TickCount64;
        var next = MusicBouncePreview.GetFrame(rest, now - _bounceStartedAt);
        var current = _bouncePreview?.DisplayedFrame ?? rest;
        if (rest.Contains(mouse) || current.Contains(mouse) || next.Contains(mouse) || _bounceHoverArea.Contains(mouse))
        {
            if (!_bounceHoverArea.Contains(mouse))
                _bounceHoverArea = Rectangle.Union(rest, current.Contains(mouse) ? current : next);
            CloseBouncePreview();
            _bounceStartedAt = now;
            return 66;
        }
        _bounceHoverArea = Rectangle.Empty;
        _bouncePreview ??= new MusicBouncePreview();
        if (!_bouncePreview.TryPresent(this, next))
        {
            CloseBouncePreview();
            return 500;
        }
        return frameIntervalMs;
    }

    private void CloseBouncePreview()
    {
        _bouncePreview?.Dispose();
        _bouncePreview = null;
    }

    private void StopMusicBounce()
    {
        _musicBounceTimer?.Dispose();
        _musicBounceTimer = null;
        CloseBouncePreview();
        _bounceHoverArea = Rectangle.Empty;
    }
}
