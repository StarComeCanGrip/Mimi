using System;
using System.Diagnostics;
using System.Windows.Forms;
using MxClient.Core;
using MxClient.Core.Behavior;
using MxClient.Core.Behavior.Recovered;
using MxClient.Interop;

namespace MxClient.UI;

internal sealed class WindowRuntime : IDisposable
{
	private const int QuickHideId = 19800;
	private const int FlightId = 19801;
	private const int ControlAlt = 3;
	private readonly AppConfig _config;
	private readonly Action<string> _status;
	private readonly Stopwatch _clock = Stopwatch.StartNew();
	private readonly Timer _repaintTimer = new();
	private Action? _pendingRepaint;
	private long _lastRepaint;
	private int _timerPeriod;
	private nint _window;
	private bool _quickHideRegistered;
	private bool _flightRegistered;
	private bool _disposed;

	internal WindowRuntime(AppConfig config, Action<string> status)
	{
		_config = config;
		_status = status;
		Memory = new MemoryOptimizationController(config, () => ElapsedMilliseconds,
			DesktopNative.ReadWorkingSet, DesktopNative.TrimWorkingSet);
		_repaintTimer.Tick += OnRepaintTick;
	}

	internal MemoryOptimizationController Memory { get; }
	internal long ElapsedMilliseconds => _clock.ElapsedMilliseconds;
	internal int RepaintInterval { get; private set; } = 33;

	internal void RequestRepaint(Action repaint)
	{
		if (_disposed || repaint == null) return;
		_pendingRepaint = repaint;
		long remaining = RepaintInterval - (ElapsedMilliseconds - _lastRepaint);
		if (remaining <= 0) FlushRepaint();
		else if (!_repaintTimer.Enabled)
		{
			_repaintTimer.Interval = (int)remaining;
			_repaintTimer.Start();
		}
	}

	private void OnRepaintTick(object? sender, EventArgs args) => FlushRepaint();

	private void FlushRepaint()
	{
		_repaintTimer.Stop();
		var repaint = _pendingRepaint;
		_pendingRepaint = null;
		if (_disposed || repaint == null) return;
		_lastRepaint = ElapsedMilliseconds;
		repaint();
	}

	internal void ApplyPlaybackPreset(PlaybackPreset preset)
	{
		if (_disposed) return;
		if (_timerPeriod != preset.TimerMs)
		{
			if (_timerPeriod > 0) DesktopNative.EndPeriod((uint)_timerPeriod);
			_timerPeriod = preset.TimerMs;
			if (_timerPeriod > 0) DesktopNative.BeginPeriod((uint)_timerPeriod);
		}
		RepaintInterval = Math.Max(0, preset.RepaintMs);
		try
		{
			using var process = Process.GetCurrentProcess();
			var priority = preset.BoostPriority ? ProcessPriorityClass.AboveNormal : ProcessPriorityClass.Normal;
			if (process.PriorityClass != priority) process.PriorityClass = priority;
		}
		catch (Exception error)
		{
			Trace.WriteLine(error.Message);
		}
	}

	internal void AttachWindow(nint handle)
	{
		if (_disposed) return;
		if (handle != _window) ReleaseHotkeys();
		_window = handle;
		RefreshSettings();
	}

	internal void RefreshSettings()
	{
		if (_disposed) return;
		if (_window != 0)
		{
			UpdateHotkey(_config.QuickHide, ref _quickHideRegistered, QuickHideId, Keys.H, "快捷隐藏：热键被占用（Ctrl+Alt+H）");
			UpdateHotkey(_config.VipImitation, ref _flightRegistered, FlightId, Keys.Y, "御风术：热键被占用（Ctrl+Alt+Y）");
		}
		if (_config.OptimizationCycle < MemoryPolicy.MinCycleMs) _config.OptimizationCycle = MemoryPolicy.MinCycleMs;
	}

	private void UpdateHotkey(bool enabled, ref bool registered, int id, Keys key, string failure)
	{
		if (enabled == registered) return;
		if (!enabled)
		{
			DesktopNative.UnregisterHotKey(_window, id);
			registered = false;
			return;
		}
		registered = DesktopNative.RegisterHotKey(_window, id, ControlAlt, (int)key);
		if (!registered) _status(failure);
	}

	private void ReleaseHotkeys()
	{
		if (_window != 0 && _quickHideRegistered) DesktopNative.UnregisterHotKey(_window, QuickHideId);
		if (_window != 0 && _flightRegistered) DesktopNative.UnregisterHotKey(_window, FlightId);
		_quickHideRegistered = _flightRegistered = false;
		_window = 0;
	}

	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;
		_pendingRepaint = null;
		_repaintTimer.Dispose();
		ReleaseHotkeys();
		if (_timerPeriod > 0) DesktopNative.EndPeriod((uint)_timerPeriod);
	}
}
