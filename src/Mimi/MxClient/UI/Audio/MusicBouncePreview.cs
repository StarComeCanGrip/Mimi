using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace MxClient.UI;

// DWM draws the live source window, including its native game control, into this borderless window.
internal sealed class MusicBouncePreview : Form
{
    private IntPtr _thumbnail;
    private Form? _source;
    private double _originalOpacity;
    private bool _originalAllowTransparency;
    internal Rectangle DisplayedFrame { get; private set; }

    internal MusicBouncePreview()
    {
        AutoScaleMode = AutoScaleMode.None;
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        ShowInTaskbar = false;
    }

    protected override bool ShowWithoutActivation => true;

    protected override CreateParams CreateParams
    {
        get
        {
            const int noActivate = 0x08000000;
            const int toolWindow = 0x80;
            var parameters = base.CreateParams;
            parameters.ExStyle |= noActivate | toolWindow;
            return parameters;
        }
    }

    internal static Rectangle GetFrame(Rectangle rest, long elapsedMs)
    {
        const int cycleMs = 330;
        double phase = (elapsedMs % cycleMs) / (double)cycleMs;
        // A deep compression followed by a smaller stretch, with the bottom edge planted.
        double wave = Math.Sin(Math.Tau * phase);
        double squash = wave * Math.Abs(wave) * (wave >= 0 ? 1 : 0.34);
        return GetBoundsForSquash(rest, squash);
    }

    private static Rectangle GetBoundsForSquash(Rectangle rest, double squash)
    {
        int width = Math.Max(1, (int)Math.Round(rest.Width * (1 + 0.14 * squash)));
        int height = Math.Max(1, (int)Math.Round(rest.Height * (1 - 0.22 * squash)));
        return new Rectangle(rest.X + (rest.Width - width) / 2, rest.Bottom - height, width, height);
    }

    internal bool TryPresent(Form source, Rectangle frame)
    {
        if (TopMost != source.TopMost) TopMost = source.TopMost;
        // Keep one composition surface throughout a cycle. Resizing an HWND on every tick
        // competes with Flash's painting and continuously reallocates window surfaces.
        var rest = source.Bounds;
        var envelope = Rectangle.Union(GetBoundsForSquash(rest, 1), GetBoundsForSquash(rest, -0.34));
        bool surfaceChanged = Bounds != envelope;
        if (surfaceChanged) Bounds = envelope;
        // A color-keyed destination can discard the thumbnail as transparent along
        // with its background. Keep the destination opaque and clip its actual HWND.
        if (surfaceChanged || DisplayedFrame != frame || Region == null)
        {
            Rectangle clip = frame;
            clip.Offset(-Left, -Top);
            Region = new Region(clip);
        }
        if (_thumbnail == IntPtr.Zero && DwmRegisterThumbnail(Handle, source.Handle, out _thumbnail) < 0)
            return false;

        // DWM expects physical pixels even when the client uses Windows' DPI compatibility mode.
        Point origin = PointToScreen(Point.Empty);
        Point topLeft = frame.Location;
        Point bottomRight = new Point(frame.Right, frame.Bottom);
        if (!LogicalToPhysicalPointForPerMonitorDPI(Handle, ref origin) ||
            !LogicalToPhysicalPointForPerMonitorDPI(Handle, ref topLeft) ||
            !LogicalToPhysicalPointForPerMonitorDPI(Handle, ref bottomRight))
            return false;
        var properties = new ThumbnailProperties
        {
            Flags = DestinationRect | VisibleFlag | SourceClientOnly,
            Destination = new NativeRect
            {
                Left = topLeft.X - origin.X, Top = topLeft.Y - origin.Y,
                Right = bottomRight.X - origin.X, Bottom = bottomRight.Y - origin.Y
            },
            Visible = true,
            ClientOnly = true
        };
        if (DwmUpdateThumbnailProperties(_thumbnail, ref properties) < 0)
            return false;
        if (_source == null)
        {
            Show(source);
            _source = source;
            _originalOpacity = source.Opacity;
            _originalAllowTransparency = source.AllowTransparency;
            // Keep the live ActiveX host composited even while the preview covers it.
            source.Opacity = 1.0 / 255;
        }
        DisplayedFrame = frame;
        return true;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (_source is { IsDisposed: false, Disposing: false } source)
            {
                source.Opacity = _originalOpacity;
                source.AllowTransparency = _originalAllowTransparency;
            }
            _source = null;
            if (_thumbnail != IntPtr.Zero)
            {
                DwmUnregisterThumbnail(_thumbnail);
                _thumbnail = IntPtr.Zero;
            }
        }
        base.Dispose(disposing);
    }

    private const int DestinationRect = 1, VisibleFlag = 8, SourceClientOnly = 16;

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect { public int Left, Top, Right, Bottom; }

    [StructLayout(LayoutKind.Sequential)]
    private struct ThumbnailProperties
    {
        public int Flags;
        public NativeRect Destination, Source;
        public byte Opacity;
        [MarshalAs(UnmanagedType.Bool)] public bool Visible;
        [MarshalAs(UnmanagedType.Bool)] public bool ClientOnly;
    }

    [DllImport("dwmapi.dll")]
    private static extern int DwmRegisterThumbnail(IntPtr destination, IntPtr source, out IntPtr thumbnail);
    [DllImport("dwmapi.dll")]
    private static extern int DwmUpdateThumbnailProperties(IntPtr thumbnail, ref ThumbnailProperties properties);
    [DllImport("dwmapi.dll")]
    private static extern int DwmUnregisterThumbnail(IntPtr thumbnail);
    [DllImport("user32.dll")]
    private static extern bool LogicalToPhysicalPointForPerMonitorDPI(IntPtr window, ref Point point);
}
