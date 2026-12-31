using System;
using System.ComponentModel;
using System.Threading;

namespace MxClient.UI;

// Flash can keep the message queue too busy for low-priority WM_TIMER messages.
// Post one UI frame, then arm the next tick only after that frame finishes.
internal sealed class MusicBounceFrameTimer : IDisposable
{
    private readonly SynchronizationContext _ui;
    private readonly Func<int> _drawFrame;
    private readonly SendOrPostCallback _onFrame;
    private Timer? _timer;

    internal MusicBounceFrameTimer(SynchronizationContext ui, Func<int> drawFrame)
    {
        _ui = ui;
        _drawFrame = drawFrame;
        _onFrame = DrawOnUiThread;
        _timer = new Timer(PostFrame);
        _timer.Change(0, Timeout.Infinite);
    }

    private void PostFrame(object? state)
    {
        if (Volatile.Read(ref _timer) == null) return;
        try { _ui.Post(_onFrame, null); }
        catch (InvalidAsynchronousStateException) { Dispose(); }
        catch (InvalidOperationException) { Dispose(); }
    }

    private void DrawOnUiThread(object? state)
    {
        if (_timer == null) return;
        int nextDelay = _drawFrame();
        _timer?.Change(nextDelay, Timeout.Infinite);
    }

    public void Dispose() => Interlocked.Exchange(ref _timer, null)?.Dispose();
}
