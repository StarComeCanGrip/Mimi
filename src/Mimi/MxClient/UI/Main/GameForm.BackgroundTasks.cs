using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.UI;

public sealed partial class GameForm
{
    // Synchronous UI callbacks start these operations without blocking the event loop.
    // Observe their completion so failures do not become unobserved task exceptions.
    private async void ObserveUiTask(Task task, [CallerArgumentExpression(nameof(task))] string operation = "")
    {
        try
        {
            await task;
        }
        catch (OperationCanceledException) when (task.IsCanceled)
        {
            // Closing the window or canceling playback is a normal completion path.
        }
        catch (Exception exception)
        {
            Trace.WriteLine($"[UI task] {operation}: {exception}");
            if (!IsDisposed && !Disposing)
                SetStatus("操作失败：" + exception.Message);
        }
    }

    // Keep atomic field operations on the owning Form, which derives from MarshalByRefObject.
    private bool IsRoutineRunningVolatile() => Volatile.Read(ref EfdtO3WH86);

    private void ResetTheaterJumpPending() => Interlocked.Exchange(ref Hx3t5IR9G1, 0);

    private int TakePendingReplaySkipRounds() => Interlocked.Exchange(ref _pendingReplaySkipRounds, 0);
}
