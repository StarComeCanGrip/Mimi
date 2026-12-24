using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using MxClient.UI.Theming;

namespace MxClient.UI.Rendering;

internal sealed partial class UiTransitionAnimator : IDisposable
{
	private Timer? animationTimer;
	private Control? animatedControl;
	private Action<double>? progressCallback;
	private Action? completionCallback;
	private long animationStartTimestamp;
	private int durationMilliseconds;

	internal static bool IsTransitionEnabled() =>
		ClientSkinPalette.UseCardWorkspace && ClientSkinPalette.MotionDuration > 0 && SystemInformation.IsMenuAnimationEnabled;

	internal bool IsRunning => progressCallback != null;

	internal void AnimateChildOffset(Control container, IEnumerable<Control> children)
	{
		Stop(true);
		if (!IsTransitionEnabled() || !container.Visible)
			return;

		(Control Control, int Top)[] originalPositions = children
			.Where(child => child.Visible && child.Dock == DockStyle.None)
			.Select(child => (child, child.Top))
			.ToArray();
		if (originalPositions.Length == 0)
			return;

		int offset = Math.Max(2, (int)Math.Round(container.DeviceDpi * 6 / 96d));
		Animate(container, progress =>
		{
			int currentOffset = (int)Math.Round(offset * (1d - progress));
			container.SuspendLayout();
			try
			{
				foreach ((Control control, int top) in originalPositions)
					if (!control.IsDisposed && control.Parent == container)
						control.Top = top + currentOffset;
			}
			finally { container.ResumeLayout(false); }
		});
	}

	internal static void AttachTabTransition(TabControl tabControl)
	{
		UiTransitionAnimator animator = new();
		tabControl.Disposed += (_, _) => animator.Dispose();
		tabControl.SelectedIndexChanged += (_, _) =>
		{
			animator.Stop(true);
			if (!IsTransitionEnabled() || !tabControl.Visible)
				return;
			TabPage? selectedTab = tabControl.SelectedTab;
			if (selectedTab == null || selectedTab.IsDisposed)
				return;

			Padding originalPadding = selectedTab.Padding;
			int offset = Math.Max(2, (int)Math.Round(tabControl.DeviceDpi * 6 / 96d));
			animator.Animate(selectedTab, progress =>
			{
				if (!selectedTab.IsDisposed)
					selectedTab.Padding = new Padding(originalPadding.Left, originalPadding.Top + (int)Math.Round(offset * (1d - progress)), originalPadding.Right, originalPadding.Bottom);
			});
		};
	}

	internal void Animate(Control control, Action<double> onProgress, Action? onCompleted = null, bool shortened = false)
	{
		Stop();
		if (control.IsDisposed || control.Disposing)
			return;

		if (!IsTransitionEnabled() || !control.Visible)
		{
			onProgress(1d);
			onCompleted?.Invoke();
			return;
		}

		animatedControl = control;
		progressCallback = onProgress;
		completionCallback = onCompleted;
		animationStartTimestamp = Environment.TickCount64;
		durationMilliseconds = shortened ? Math.Max(1, ClientSkinPalette.MotionDuration * 2 / 3) : ClientSkinPalette.MotionDuration;
		animationTimer ??= CreateTimer();
		onProgress(0d);
		animationTimer.Start();
	}

	private Timer CreateTimer()
	{
		Timer timer = new() { Interval = 16 };
		timer.Tick += OnAnimationTick;
		return timer;
	}

	private void OnAnimationTick(object? sender, EventArgs e)
	{
		Control? control = animatedControl;
		if (control == null || control.IsDisposed || control.Disposing)
		{
			Stop();
			return;
		}

		Form? form = control.FindForm();
		if (!IsTransitionEnabled() || !control.Visible || form == null || form.WindowState == FormWindowState.Minimized)
		{
			Stop(true);
			return;
		}

		double progress = Math.Clamp((Environment.TickCount64 - animationStartTimestamp) / (double)durationMilliseconds, 0d, 1d);
		if (progress < 1d)
			progressCallback?.Invoke(1d - Math.Pow(1d - progress, 3d));
		else
			Stop(true);
	}

	internal void Stop(bool invokeCompletion = false)
	{
		Action<double>? callback = progressCallback;
		Action? completed = completionCallback;
		animationTimer?.Stop();
		animatedControl = null;
		progressCallback = null;
		completionCallback = null;
		if (invokeCompletion)
		{
			callback?.Invoke(1d);
			completed?.Invoke();
		}
	}

	public void Dispose()
	{
		Stop();
		animationTimer?.Dispose();
		animationTimer = null;
	}
}
