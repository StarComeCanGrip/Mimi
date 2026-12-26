using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using MxClient.UI.Controls;
using MxClient.UI.Theming;

namespace MxClient.UI.Rendering;

internal static class HoverAnimationPainter
{
	private const int TimerIntervalMilliseconds = 16;
	private const int MaximumAnimatedControls = 32;

	private sealed class AnimationState
	{
		public float Opacity;
		public float StartOpacity;
		public float TargetOpacity;
		public long StartTimestamp;
		public int DurationMilliseconds;
	}

	private static readonly ConditionalWeakTable<Control, AnimationState> States = new();
	private static readonly List<Control> ActiveControls = new();
	private static Timer? animationTimer;

	public static void Attach(Control control)
	{
		if (!SupportsHoverAnimation(control) || control.IsDisposed || control.Disposing || States.TryGetValue(control, out _))
			return;

		States.Add(control, new AnimationState());
		control.MouseEnter += (_, _) => SetTargetOpacity(control, 1f);
		control.MouseLeave += (_, _) => SetTargetOpacity(control, 0f);
		control.MouseDown += (_, _) => SetTargetOpacity(control, 0.35f);
		control.MouseUp += (_, mouse) =>
		{
			if (HasLiveHandle(control))
				SetTargetOpacity(control, control.ClientRectangle.Contains(mouse.Location) ? 1f : 0f);
		};
		control.GotFocus += (_, _) => SetTargetOpacity(control, 1f);
		control.LostFocus += (_, _) => SetTargetOpacity(control, 0f);
		control.VisibleChanged += (_, _) =>
		{
			if (!control.Visible)
				StopAnimation(control);
		};
		control.EnabledChanged += (_, _) =>
		{
			if (!control.Enabled)
				StopAnimation(control);
		};
		control.HandleDestroyed += (_, _) => StopAnimation(control);
		control.Disposed += (_, _) => States.Remove(control);

		if (control is not OutlinedActionButton)
			control.Paint += (_, eventArgs) => Paint(control, eventArgs.Graphics);
	}

	public static void Paint(Control control, Graphics graphics)
	{
		if (!ClientSkinPalette.HasSkin || !States.TryGetValue(control, out AnimationState? state) ||
			state.Opacity <= 0f || control.Width < 5 || control.Height < 5)
			return;

		using Pen borderPen = new(
			Color.FromArgb((int)(120f * state.Opacity), ClientSkinPalette.Accent));
		using GraphicsPath borderPath = ClientThemeManager.VCJy0O4OWI7(
			Rectangle.Inflate(control.ClientRectangle, -2, -2),
			ClientThemeManager.BXGy0nmx8wB());

		SmoothingMode previousSmoothingMode = graphics.SmoothingMode;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		graphics.DrawPath(borderPen, borderPath);
		graphics.SmoothingMode = previousSmoothingMode;
	}

	public static void ResetAll()
	{
		foreach (Control control in States.Select(entry => entry.Key).ToArray())
			StopAnimation(control);

		animationTimer?.Stop();
	}

	private static bool SupportsHoverAnimation(Control control) =>
		control is Button or CheckBox or RadioButton or ComboBox or TabControl or
			ThemedNumericInput or SegmentedChoiceControl;

	private static bool HasLiveHandle(Control control) =>
		!control.IsDisposed && !control.Disposing && control.IsHandleCreated;

	private static bool CanAnimate(Control control)
	{
		if (!HasLiveHandle(control) || !ClientSkinPalette.HasSkin || ClientSkinPalette.MotionDuration <= 0 ||
			!control.Visible || !control.Enabled)
			return false;

		Form? form = control.FindForm();
		return form != null && form.WindowState != FormWindowState.Minimized;
	}

	private static void SetTargetOpacity(Control control, float targetOpacity)
	{
		if (!States.TryGetValue(control, out AnimationState? state))
			return;

		if (!CanAnimate(control))
		{
			StopAnimation(control);
			return;
		}

		state.StartOpacity = state.Opacity;
		state.TargetOpacity = targetOpacity;
		state.StartTimestamp = Stopwatch.GetTimestamp();
		state.DurationMilliseconds = ClientSkinPalette.MotionDuration;

		if (!ActiveControls.Contains(control))
		{
			if (ActiveControls.Count >= MaximumAnimatedControls)
				StopAnimation(ActiveControls[0]);

			ActiveControls.Add(control);
		}

		EnsureAnimationTimer().Start();
	}

	private static Timer EnsureAnimationTimer()
	{
		if (animationTimer != null)
			return animationTimer;

		animationTimer = new Timer { Interval = TimerIntervalMilliseconds };
		animationTimer.Tick += OnAnimationTimerTick;
		return animationTimer;
	}

	private static void OnAnimationTimerTick(object? sender, EventArgs eventArgs)
	{
		for (int index = ActiveControls.Count - 1; index >= 0; index--)
		{
			Control control = ActiveControls[index];
			if (!CanAnimate(control))
			{
				StopAnimation(control);
				continue;
			}

			if (!States.TryGetValue(control, out AnimationState? state))
			{
				ActiveControls.RemoveAt(index);
				continue;
			}

			double elapsedMilliseconds = Stopwatch.GetElapsedTime(state.StartTimestamp).TotalMilliseconds;
			float progress = Math.Clamp(
				(float)(elapsedMilliseconds / Math.Max(1, state.DurationMilliseconds)), 0f, 1f);
			float easedProgress = EaseOutCubic(progress);
			state.Opacity = state.StartOpacity +
				(state.TargetOpacity - state.StartOpacity) * easedProgress;

			if (progress >= 1f)
				ActiveControls.RemoveAt(index);
			control.Invalidate();
		}

		if (ActiveControls.Count == 0)
			animationTimer?.Stop();
	}

	private static float EaseOutCubic(float progress) =>
		1f - (1f - progress) * (1f - progress) * (1f - progress);

	private static void StopAnimation(Control control)
	{
		ActiveControls.Remove(control);
		if (States.TryGetValue(control, out AnimationState? state))
		{
			state.Opacity = 0f;
			state.StartOpacity = 0f;
			state.TargetOpacity = 0f;
		}

		if (HasLiveHandle(control))
			control.Invalidate();

		if (ActiveControls.Count == 0)
			animationTimer?.Stop();
	}
}
