using System;
using System.Drawing;
using System.Threading;

namespace MxClient.Core.Media;

public sealed partial class GameRecorder
{
    public readonly record struct VideoPreset(int Fps, int MaxW, int MaxH, uint BitRate, uint Quality);

    public static readonly int[] FpsChoices = [24, 30, 60];
    public static readonly string[] QualityNames = ["流畅", "高清", "原画"];

    private readonly object _gate = new();
    private readonly ManualResetEventSlim _stop = new(false);
    private Rectangle _region;
    private long _limitBytes;
    private Thread? _worker;

    public VideoPreset Settings { get; }
    public string FilePath { get; }
    public int Width { get; }
    public int Height { get; }
    public bool StoppedAtLimit { get; private set; }
    public TimeSpan Duration { get; private set; }
    public int Frames { get; private set; }
    public string? Error { get; private set; }
    public bool Downgraded { get; private set; }
    public volatile bool Paused;
    public bool Running => Volatile.Read(ref _worker)?.IsAlive == true;
    public event Action<GameRecorder>? Finished;

    internal long LimitBytes
    {
        get => Interlocked.Read(ref _limitBytes);
        set => Interlocked.Exchange(ref _limitBytes, value);
    }

    public static VideoPreset Preset(int quality, int fps)
    {
        if (Array.IndexOf(FpsChoices, fps) < 0) fps = 24;
        double factor = fps switch { 60 => 1.8, 30 => 1.2, _ => 1.0 };
        return Math.Clamp(quality, 0, 2) switch
        {
            1 => new(fps, 1920, 1080, (uint)(2_500_000 * factor), 70),
            2 => new(fps, 2560, 1440, (uint)(5_000_000 * factor), 80),
            _ => new(fps, 1280, 720, (uint)(1_000_000 * factor), 60)
        };
    }

    public GameRecorder(string filePath, Rectangle region, VideoPreset settings, long limitBytes)
    {
        FilePath = filePath;
        Settings = settings;
        _limitBytes = limitBytes;
        _region = region;
        var output = RecordingPolicy.OutputSize(region, settings);
        Width = output.Width;
        Height = output.Height;
    }

    public void SetRegion(Rectangle region)
    {
        if (region.Width <= 0 || region.Height <= 0) return;
        lock (_gate) _region = region;
    }

    public void Start()
    {
        lock (_gate)
        {
            if (_worker != null) return;
            var worker = new Thread(Record)
            {
                IsBackground = true,
                Name = nameof(GameRecorder),
                Priority = ThreadPriority.BelowNormal
            };
            worker.SetApartmentState(ApartmentState.MTA);
            _worker = worker;
            try { worker.Start(); }
            catch
            {
                _worker = null;
                throw;
            }
        }
    }

    public void Stop() => _stop.Set();

    private void Record()
    {
        try { CaptureVideo(); }
        catch (Exception failure) { Error = failure.Message; }
        if (Frames == 0 && Error == null) Error = "没有录到画面";
        try { Finished?.Invoke(this); }
        catch (Exception failure) { System.Diagnostics.Debug.WriteLine(failure); }
    }
}
