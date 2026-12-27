using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal sealed class DockableWorkspacePanel : BufferedPanel
{
    private readonly UiTransitionAnimator _transition = new();
    private readonly Panel _header = new BufferedPanel { Dock = DockStyle.Top };
    private readonly Label _title;
    private readonly Button _dockButton;
    private readonly Button? _closeButton;
    private int _buttonWidth;
    private int _dockedHeaderWidth;
    private int _dragThreshold;
    private Rectangle _workspace;
    private Rectangle _dockedBounds;
    private Point _pointerStart;
    private Point _panelStart;
    private bool _pressed;
    private bool _dragging;

    internal Panel Content { get; } = new BufferedPanel { Dock = DockStyle.Fill };
    internal string Title { set => _title.Text = value; }
    internal Button? ExtraButton { get; }
    internal bool IsFloating { get; private set; }
    internal bool WantsVisible { get; private set; }
    internal event Action? ReturnedToDock;

    internal DockableWorkspacePanel(string title, int headerHeight, float scale, Action? pin = null,
        Action? close = null, string? extraText = null, Action? extraAction = null, int dockedHeaderWidth = 0)
    {
        Visible = false;
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        _title = new Label { Text = title, TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };
        _header.Controls.Add(_title);
        if (close != null)
            _closeButton = AddButton("关闭", close);
        _dockButton = AddButton(pin == null ? "浮出" : "固定", pin ?? ToggleFloating);
        if (extraAction != null && extraText != null)
            ExtraButton = AddButton(extraText, extraAction);
        _header.Resize += (_, _) => LayoutHeader();
        Controls.Add(Content);
        Controls.Add(_header);
        ApplyScale(headerHeight, scale, dockedHeaderWidth);
        if (pin == null)
        {
            EnableDragging(_header);
            EnableDragging(_title);
        }
    }

    private Button AddButton(string text, Action action)
    {
        var button = new OutlinedActionButton { Text = text, AccessibleName = text, Margin = Padding.Empty };
        button.Click += (_, _) => action();
        _header.Controls.Add(button);
        return button;
    }

    internal void ApplyScale(int headerHeight, float scale, int dockedHeaderWidth)
    {
        _buttonWidth = Math.Max(36, (int)Math.Round(68f * scale));
        _dragThreshold = Math.Max(4, (int)Math.Round(5f * scale));
        _dockedHeaderWidth = dockedHeaderWidth;
        _header.Height = headerHeight;
        _title.Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 10f * scale, FontStyle.Bold);
        LayoutHeader();
    }

    private void LayoutHeader()
    {
        int width = !IsFloating && _dockedHeaderWidth > 0 ? Math.Min(_header.Width, _dockedHeaderWidth) : _header.Width;
        int right = width - 3;
        void Place(Button? button)
        {
            if (button == null)
                return;
            right -= _buttonWidth + 2;
            button.Bounds = new Rectangle(right, 3, _buttonWidth, Math.Max(1, _header.Height - 6));
        }
        Place(_closeButton);
        Place(_dockButton);
        Place(ExtraButton);
        _title.Bounds = new Rectangle(8, 0, Math.Max(0, right - 12), _header.Height);
    }

    internal void SetDockButtonText(string text)
    {
        _dockButton.Text = text;
        _dockButton.AccessibleName = text;
    }

    internal void ApplyTheme()
    {
        BackColor = Content.BackColor = _header.BackColor = ClientSkinPalette.Panel;
        _title.ForeColor = ClientSkinPalette.Text;
        foreach (var button in _header.Controls.OfType<Button>())
        {
            button.BackColor = ClientSkinPalette.Card;
            button.ForeColor = ClientSkinPalette.Text;
            HoverAnimationPainter.Attach(button);
        }
    }

    internal void SetWorkspaceBounds(Rectangle dock, Rectangle workspace)
    {
        if (_dockedBounds == dock && _workspace == workspace)
            return;
        _transition.Stop(invokeCompletion: !WantsVisible);
        _dockedBounds = dock;
        _workspace = workspace;
        Bounds = IsFloating ? new Rectangle(WorkspaceCardLayout.ClampOrigin(Location, dock.Size, workspace), dock.Size) : dock;
        if (!WantsVisible)
            Hide();
    }

    internal void SetCardVisible(bool visible, bool animate = false, Action? hidden = null)
    {
        if (WantsVisible == visible && (Visible == visible || _transition.IsRunning))
            return;
        WantsVisible = visible;
        _transition.Stop();
        if (visible)
        {
            bool opening = !Visible;
            if (opening)
            {
                Show();
                BringToFront();
            }
            if (animate && opening)
            {
                var target = IsFloating ? Location : _dockedBounds.Location;
                AnimateMove(new Point(target.X, target.Y + _dragThreshold * 2), target);
            }
            else if (!IsFloating)
                Bounds = _dockedBounds;
        }
        else if (animate && Visible)
        {
            var origin = Location;
            var target = new Point(origin.X, origin.Y + _dragThreshold * 2);
            _transition.Animate(this, progress => Location = Interpolate(origin, target, progress), () =>
            {
                Hide();
                Location = IsFloating ? origin : _dockedBounds.Location;
                hidden?.Invoke();
            }, shortened: true);
        }
        else
        {
            Hide();
            hidden?.Invoke();
        }
    }

    internal void ResetCard()
    {
        _transition.Stop();
        _pressed = _dragging = WantsVisible = false;
        Hide();
        if (!IsFloating)
            Bounds = _dockedBounds;
    }

    private void ToggleFloating()
    {
        if (IsFloating)
        {
            ReturnToDock();
            return;
        }
        var origin = Location;
        BeginFloating();
        AnimateMove(origin, WorkspaceCardLayout.FloatOrigin(origin, Size, _workspace));
    }

    private void BeginFloating()
    {
        IsFloating = true;
        LayoutHeader();
        SetDockButtonText("归位");
        BringToFront();
    }

    internal void ReturnToDock()
    {
        if (!IsFloating)
            return;
        IsFloating = false;
        LayoutHeader();
        SetDockButtonText("浮出");
        _transition.Stop();
        if (Visible)
            AnimateMove(Location, _dockedBounds.Location);
        else
            Bounds = _dockedBounds;
        ReturnedToDock?.Invoke();
    }

    private void EnableDragging(Control handle)
    {
        handle.Cursor = Cursors.SizeAll;
        handle.MouseDown += BeginDrag;
        handle.MouseMove += MoveDrag;
        handle.MouseUp += EndDrag;
        handle.MouseCaptureChanged += (_, _) =>
        {
            if (!handle.Capture)
                _pressed = false;
        };
    }

    private void BeginDrag(object? sender, MouseEventArgs mouse)
    {
        if (mouse.Button != MouseButtons.Left || sender is not Control handle)
            return;
        _transition.Stop();
        _pointerStart = handle.PointToScreen(mouse.Location);
        _panelStart = Location;
        _pressed = true;
        _dragging = false;
        handle.Capture = true;
    }

    private void MoveDrag(object? sender, MouseEventArgs mouse)
    {
        if (!_pressed || sender is not Control { Capture: true } handle)
            return;
        var pointer = handle.PointToScreen(mouse.Location);
        var delta = new Point(pointer.X - _pointerStart.X, pointer.Y - _pointerStart.Y);
        if (!_dragging)
        {
            if (!WorkspaceCardLayout.ShouldStartDrag(delta, _dragThreshold))
                return;
            _dragging = true;
            BeginFloating();
        }
        Location = WorkspaceCardLayout.ClampOrigin(_panelStart + (Size)delta, Size, _workspace);
    }

    private void EndDrag(object? sender, MouseEventArgs mouse)
    {
        if (mouse.Button != MouseButtons.Left || sender is not Control handle)
            return;
        bool moved = _pressed && _dragging;
        _pressed = _dragging = false;
        handle.Capture = false;
        if (moved && WorkspaceCardLayout.IsNearDock(Bounds, _dockedBounds, _dragThreshold * 4))
            ReturnToDock();
    }

    private void AnimateMove(Point start, Point end) =>
        _transition.Animate(this, progress => Location = Interpolate(start, end, progress));

    private static Point Interpolate(Point start, Point end, double progress) => new(
        (int)Math.Round(start.X + (end.X - start.X) * progress),
        (int)Math.Round(start.Y + (end.Y - start.Y) * progress));

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            _transition.Dispose();
        base.Dispose(disposing);
    }
}
