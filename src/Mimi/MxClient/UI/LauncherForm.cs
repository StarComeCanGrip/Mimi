using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Diagnostics;
using MxClient.Core.Server;
using MxClient.Core.Server.Recovered;
using MxClient.Core.Update;
using MxClient.Startup;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Recovered;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;
using MxClient.UI.Wallpaper;

namespace MxClient.UI;

public sealed class LauncherForm : ClientSurfaceForm
{
	private sealed class LauncherRememberCheckBox : CheckBox
	{
		private Bitmap? lgY0rrxjIOn;

		public int oRx0rSj15Fc()
		{
			using Graphics graphics = CreateGraphics();
			int width = CheckBoxRenderer.GetGlyphSize(graphics, CheckBoxState.UncheckedNormal).Width;
			int width2 = DpiTextMetrics.sHdyMunLNbL(graphics, Text, Font, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding).Width;
			return width + LogicalToDeviceUnits(3) + width2;
		}

		private void tBS0rxCdv5j(PaintEventArgs P_0)
		{
			if (!(base.Parent is LauncherForm launcherForm) || base.ClientSize.Width <= 0 || base.ClientSize.Height <= 0)
			{
				base.OnPaintBackground(P_0);
				return;
			}
			if (lgY0rrxjIOn == null || lgY0rrxjIOn.Size != base.ClientSize)
			{
				lgY0rrxjIOn?.Dispose();
				lgY0rrxjIOn = new Bitmap(base.ClientSize.Width, base.ClientSize.Height);
			}
			using (Graphics graphics = Graphics.FromImage(lgY0rrxjIOn))
			{
				graphics.TranslateTransform(-base.Left, -base.Top);
				launcherForm.Hjp9hDfn3F(graphics);
			}
			P_0.Graphics.DrawImageUnscaled(lgY0rrxjIOn, 0, 0);
		}

		private Color hLN0rccthat(Rectangle P_0)
		{
			Bitmap bitmap = lgY0rrxjIOn;
			if (bitmap == null || P_0.Width <= 0)
			{
				return SystemColors.ControlText;
			}
			int num = 0;
			int num2 = 1;
			do
			{
				Color pixel = bitmap.GetPixel(P_0.Left + P_0.Width * num2 / 6, P_0.Height / 2);
				num += (299 * pixel.R + 587 * pixel.G + 114 * pixel.B) / 1000;
				num2 += 2;
			}
			while (num2 <= 5);
			if (num < 384)
			{
				return Color.White;
			}
			return Color.Black;
		}

		protected override void OnPaint(PaintEventArgs P_0)
		{
			tBS0rxCdv5j(P_0);
			bool flag = base.ClientRectangle.Contains(PointToClient(Control.MousePosition));
			bool flag2 = flag && base.Capture && Control.MouseButtons == MouseButtons.Left;
			CheckBoxState state = (base.Checked ? (flag2 ? CheckBoxState.CheckedPressed : ((!flag) ? CheckBoxState.CheckedNormal : CheckBoxState.CheckedHot)) : (flag2 ? CheckBoxState.UncheckedPressed : ((!flag) ? CheckBoxState.UncheckedNormal : CheckBoxState.UncheckedHot)));
			if (!base.Enabled)
			{
				state = (base.Checked ? CheckBoxState.CheckedDisabled : CheckBoxState.UncheckedDisabled);
			}
			Size glyphSize = CheckBoxRenderer.GetGlyphSize(P_0.Graphics, state);
			CheckBoxRenderer.DrawCheckBox(P_0.Graphics, new Point(0, (base.Height - glyphSize.Height) / 2), state);
			int num = LogicalToDeviceUnits(3);
			Rectangle rectangle = Rectangle.FromLTRB(glyphSize.Width + num, 0, base.Width, base.Height);
			DpiTextMetrics.erUyMgry6Mk(P_0.Graphics, Text, Font, rectangle, hLN0rccthat(rectangle), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
			if (Focused && ShowFocusCues)
			{
				ControlPaint.DrawFocusRectangle(P_0.Graphics, rectangle);
			}
		}

		protected override void Dispose(bool P_0)
		{
			if (P_0)
			{
				lgY0rrxjIOn?.Dispose();
			}
			base.Dispose(P_0);
		}

		static LauncherRememberCheckBox()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class LauncherActionButton : Button
	{
		public LauncherActionButton()
		{
			base.FlatStyle = FlatStyle.Flat;
			BackColor = Color.FromArgb(240, 220, 168);
			ForeColor = Color.FromArgb(48, 37, 25);
			base.FlatAppearance.MouseOverBackColor = Color.FromArgb(255, 244, 217);
			base.FlatAppearance.MouseDownBackColor = Color.FromArgb(218, 193, 138);
			Cursor = Cursors.Hand;
			base.UseVisualStyleBackColor = false;
		}

		protected override void OnPaint(PaintEventArgs P_0)
		{
			if (base.Enabled)
			{
				base.OnPaint(P_0);
				return;
			}
			P_0.Graphics.Clear(BackColor);
			if (base.Width < 2 || base.Height < 2)
			{
				return;
			}
			using Pen pen = new Pen(base.FlatAppearance.BorderColor);
			P_0.Graphics.DrawRectangle(pen, 0, 0, base.Width - 1, base.Height - 1);
			DpiTextMetrics.erUyMgry6Mk(P_0.Graphics, Text, Font, base.ClientRectangle, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
		}

		static LauncherActionButton()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback97_1StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public LauncherForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LauncherForm p_ = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = DiagnosticExportDialog.AlLde3mvIH(p_).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter);
					_003C_003E1__state = -1;
				}
				awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static ConstructorCallback97_1StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback97_4StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public LauncherForm _003C_003E4__this;

		private TaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LauncherForm launcherForm = _003C_003E4__this;
			try
			{
				TaskAwaiter awaiter;
				if (num != 0)
				{
					awaiter = launcherForm.T5r9YvwPIl().GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				else
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter);
					_003C_003E1__state = -1;
				}
				awaiter.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static ConstructorCallback97_4StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope116_0
	{
		public WallpaperProject a1O0rJ6D32B;

		public CancellationToken hJX0rdNX2v9;

		static CallbackScope116_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope119_0
	{
		public CancellationToken APN0r4P6tQB;

		public WallpaperProject UYH0reDjy9a;

		static CallbackScope119_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope154_0
	{
		public ReleaseNotesForm ipR0rFKdsn6;

		static CallbackScope154_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope180_0
	{
		public LauncherForm rn90rnbq0k6;

		public IReadOnlyList<ServerNotice> B3r0raoP13d;

		static CallbackScope180_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct BeginAutoRegisterStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public LauncherForm _003C_003E4__this;

		private ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LauncherForm launcherForm = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_00d6;
				}
				if (MimiServerLicense.Enabled && !launcherForm.VrDpX3561Y)
				{
					ServerLicenseState current = MimiServerLicense.Current;
					if (current == null)
					{
						goto IL_0083;
					}
					string token = current.Token;
					if (token == null || token.Length <= 0)
					{
						goto IL_0083;
					}
				}
				goto end_IL_0011;
				IL_00d6:
				try
				{
					ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						awaiter = MimiServerLicense.EnsureOpenAsync(launcherForm._clientVersion).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					ServerLicenseResult result = awaiter.GetResult();
					if (!launcherForm.IsDisposed)
					{
						if ((object)result == null || !result.Valid || result.State == null)
						{
							launcherForm.F6XpqsVSt5 = "进游戏后登记";
							launcherForm._registrationFailed = false;
							launcherForm.f1DpjJQVIc = ((result.Message.Length > 0) ? result.Message : result.Reason);
							launcherForm.NsT9wQubsH();
							launcherForm.Invalidate();
						}
						else
						{
							launcherForm.lwOkcrRXmF(result);
						}
					}
				}
				catch (Exception ex)
				{
					if (!launcherForm.IsDisposed)
					{
						launcherForm.F6XpqsVSt5 = "进游戏后登记";
						launcherForm._registrationFailed = false;
						launcherForm.f1DpjJQVIc = ex.Message;
						launcherForm.NsT9wQubsH();
						launcherForm.Invalidate();
					}
				}
				finally
				{
					if (num < 0)
					{
						launcherForm.VrDpX3561Y = false;
					}
				}
				goto end_IL_0011;
				IL_0083:
				if (!string.IsNullOrWhiteSpace(MimiIdentity.Qq))
				{
					launcherForm.VrDpX3561Y = true;
					launcherForm.F6XpqsVSt5 = "自动登记中…";
					launcherForm.Invalidate();
					goto IL_00d6;
				}
				launcherForm.F6XpqsVSt5 = "进游戏后登记";
				launcherForm.NsT9wQubsH();
				launcherForm.Invalidate();
				end_IL_0011:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static BeginAutoRegisterStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ChooseWallpaperEngineAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LauncherForm _003C_003E4__this;

		private CallbackScope116_0 _003C_003E8__1;

		private WallpaperProject _003Cprevious_003E5__2;

		private TaskAwaiter<WallpaperProject> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LauncherForm launcherForm = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0101;
				}
				_003C_003E8__1 = new CallbackScope116_0();
				if (!launcherForm.N53pkUyoNe)
				{
					WallpaperPickerForm wallpaperPickerForm = new WallpaperPickerForm();
					try
					{
						if (wallpaperPickerForm.ShowDialog(launcherForm) == DialogResult.OK)
						{
							_003C_003E8__1.a1O0rJ6D32B = wallpaperPickerForm.Selection;
							goto IL_00a2;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)wallpaperPickerForm)?.Dispose();
						}
					}
				}
				goto end_IL_0014;
				IL_00a2:
				if ((object)_003C_003E8__1.a1O0rJ6D32B != null)
				{
					_003Cprevious_003E5__2 = ok39eW6XL8();
					launcherForm.N53pkUyoNe = true;
					launcherForm.BUSp85lIAn.Enabled = false;
					launcherForm.AbQkYVUIf6("正在保存壁纸，请稍候…");
					_003C_003E8__1.hJX0rdNX2v9 = launcherForm.mmfppqlXcq.Token;
					goto IL_0101;
				}
				goto end_IL_0014;
				IL_0101:
				Exception ex2 = null;
				try
				{
					TaskAwaiter<WallpaperProject> awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<WallpaperProject>);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						ChooseWallpaperEngineAsyncStateMachine callbackState3 = this;
						awaiter = Task.Run(() => WallpaperProjectStore.Vie10Qj3yo(RCxkkHYKFA(), UgM94N5lTW(callbackState3._003C_003E8__1.a1O0rJ6D32B), callbackState3._003C_003E8__1.hJX0rdNX2v9), _003C_003E8__1.hJX0rdNX2v9).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					WallpaperProject result = awaiter.GetResult();
					if (!launcherForm.IsDisposed && !launcherForm.Disposing && launcherForm.Ikv9FBj1p2(result, P_1: true))
					{
						WallpaperProjectStore.Uxn1ElNhZw(RCxkkHYKFA(), _003Cprevious_003E5__2, result);
					}
				}
				catch (OperationCanceledException) when (_003C_003E8__1.hJX0rdNX2v9.IsCancellationRequested)
				{
				}
				catch (Exception ex4) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					Exception obj = ex4;
					return ((Func<bool>)delegate
					{
						Exception ex5 = obj;
						int value = default(int);
						Unsafe.SkipInit<int>(out value);
						if (ex5 == null)
						{
							value = 0;
						}
						else
						{
							ex2 = ex5;
							value = (Wd19d4Q7t4(ex2) ? 1 : 0);
						}
						return (byte)value != 0;
					})();
				}).Invoke())
				{
					ExceptionDiagnostics.mnOgxveYiC5(ex2, "launcher_wallpaper_save", P_2: false);
					if (!launcherForm.IsDisposed && !launcherForm.Disposing)
					{
						launcherForm.AbQkYVUIf6("壁纸未能保存，已保留原设置。请检查文件和磁盘空间。", P_1: true);
					}
				}
				finally
				{
					if (num < 0)
					{
						launcherForm.N53pkUyoNe = false;
						if (!launcherForm.IsDisposed && !launcherForm.Disposing)
						{
							launcherForm.BUSp85lIAn.Enabled = !launcherForm.enteringGame;
						}
					}
				}
				end_IL_0014:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cprevious_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cprevious_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static ChooseWallpaperEngineAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}


	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RestoreWallpaperEngineBackgroundAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LauncherForm _003C_003E4__this;

		private CallbackScope119_0 _003C_003E8__1;

		private WallpaperProject _003Cstored_003E5__2;

		private TaskAwaiter<WallpaperProject> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LauncherForm launcherForm = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_007a;
				}
				_003C_003E8__1 = new CallbackScope119_0();
				if (!launcherForm.N53pkUyoNe && File.Exists(RCxkkHYKFA()))
				{
					launcherForm.N53pkUyoNe = true;
					launcherForm.BUSp85lIAn.Enabled = false;
					_003C_003E8__1.APN0r4P6tQB = launcherForm.mmfppqlXcq.Token;
					goto IL_007a;
				}
				goto end_IL_0011;
				IL_007a:
				try
				{
					TaskAwaiter<WallpaperProject> awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<WallpaperProject>);
						num = (_003C_003E1__state = -1);
						goto IL_01a0;
					}
					_003Cstored_003E5__2 = WallpaperProjectStore.UIqAThsc2B(RCxkkHYKFA());
					if ((object)_003Cstored_003E5__2 == null)
					{
						throw new InvalidDataException("壁纸设置格式无法识别。");
					}
					_003C_003E8__1.UYH0reDjy9a = WallpaperProjectStore.hJW1bqh7dE(_003Cstored_003E5__2);
					if (launcherForm.Ikv9FBj1p2(_003C_003E8__1.UYH0reDjy9a, P_1: false))
					{
						if (WallpaperProjectStore.kUL1gisVtA(RCxkkHYKFA(), _003C_003E8__1.UYH0reDjy9a))
						{
							goto IL_01f0;
						}
						RestoreWallpaperEngineBackgroundAsyncStateMachine callbackState1 = this;
						awaiter = Task.Run(() => WallpaperProjectStore.Vie10Qj3yo(RCxkkHYKFA(), UgM94N5lTW(callbackState1._003C_003E8__1.UYH0reDjy9a), callbackState1._003C_003E8__1.APN0r4P6tQB), _003C_003E8__1.APN0r4P6tQB).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
						goto IL_01a0;
					}
					goto end_IL_007a;
					IL_01a0:
					WallpaperProject result = awaiter.GetResult();
					if (!launcherForm.IsDisposed && !launcherForm.Disposing)
					{
						launcherForm.Ikv9FBj1p2(result, P_1: false);
						WallpaperProjectStore.Uxn1ElNhZw(RCxkkHYKFA(), _003Cstored_003E5__2, result);
						goto IL_01f0;
					}
					goto end_IL_007a;
					IL_01f0:
					_003Cstored_003E5__2 = null;
					end_IL_007a:;
				}
				catch (OperationCanceledException) when (_003C_003E8__1.APN0r4P6tQB.IsCancellationRequested)
				{
				}
				catch (Exception ex2) when (Wd19d4Q7t4(ex2) || ex2 is JsonException)
				{
					ExceptionDiagnostics.mnOgxveYiC5(ex2, "launcher_wallpaper_restore", P_2: false);
					if (!launcherForm.IsDisposed && !launcherForm.Disposing)
					{
						launcherForm.AbQkYVUIf6("壁纸未能完整恢复，请重新选择一次。", P_1: true);
					}
				}
				finally
				{
					if (num < 0)
					{
						launcherForm.N53pkUyoNe = false;
						if (!launcherForm.IsDisposed && !launcherForm.Disposing)
						{
							launcherForm.BUSp85lIAn.Enabled = !launcherForm.enteringGame;
						}
					}
				}
				end_IL_0011:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static RestoreWallpaperEngineBackgroundAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct RunAutoUpdateAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public string version;

		public string notes;

		public LauncherForm _003C_003E4__this;

		private CallbackScope154_0 _003C_003E8__1;

		private SelfUpdate.Package _003Cpkg_003E5__2;

		private ConfiguredTaskAwaitable<SelfUpdate.Package?>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LauncherForm launcherForm = _003C_003E4__this;
			try
			{
				if ((uint)num > 1u)
				{
					_003C_003E8__1 = new CallbackScope154_0();
					_003C_003E8__1.ipR0rFKdsn6 = new ReleaseNotesForm(MimiUpdatePrompt.y2Kyk950Xwc(version, notes), ClientBrand.Name + " · 自动更新", P_2: true);
				}
				try
				{
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
					ConfiguredTaskAwaitable<SelfUpdate.Package>.ConfiguredTaskAwaiter awaiter2;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
							num = (_003C_003E1__state = -1);
							goto IL_0260;
						}
						UiScaleManager.GSPyFdn57jA(_003C_003E8__1.ipR0rFKdsn6, launcherForm.qQupl6gDLs);
						_003C_003E8__1.ipR0rFKdsn6.Show(launcherForm);
						RunAutoUpdateAsyncStateMachine callbackState2 = this;
						Progress<(long, long)> progress = new Progress<(long, long)>(delegate((long Done, long Total) p)
						{
							double p_ = ((p.Total > 0) ? ((double)p.Done / (double)p.Total) : 0.0);
							callbackState2._003C_003E8__1.ipR0rFKdsn6.RSTyFliydLb(p_, "正在下载 " + Joo9zk195s(p.Done) + " / " + Joo9zk195s(p.Total));
						});
						awaiter2 = SelfUpdate.DownloadAsync("stable", progress).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
					}
					else
					{
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<SelfUpdate.Package>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					SelfUpdate.Package result = awaiter2.GetResult();
					_003Cpkg_003E5__2 = result;
					if ((object)_003Cpkg_003E5__2 != null)
					{
						if (!ApplicationStartup.ifv6gjersF)
						{
							_003C_003E8__1.ipR0rFKdsn6.RSTyFliydLb(1.0, "下载完成，正在重启…");
							awaiter = Task.Delay(500).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 1);
								_003C_003Eu__2 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0260;
						}
						_003C_003E8__1.ipR0rFKdsn6.Close();
						launcherForm.AbQkYVUIf6("新版本已下载，但已进游戏：退出游戏后下次启动会自动更新");
					}
					else
					{
						_003C_003E8__1.ipR0rFKdsn6.Close();
						launcherForm.AbQkYVUIf6("自动更新失败，请手动下载新版本", P_1: true);
					}
					goto end_IL_004d;
					IL_0260:
					awaiter.GetResult();
					if (!SelfUpdate.ApplyAndRestart(_003Cpkg_003E5__2))
					{
						_003C_003E8__1.ipR0rFKdsn6.Close();
						launcherForm.AbQkYVUIf6("无法替换程序文件，请手动覆盖", P_1: true);
					}
					else
					{
						_003C_003E8__1.ipR0rFKdsn6.Close();
						Application.Exit();
					}
					end_IL_004d:;
				}
				finally
				{
					if (num < 0 && _003C_003E8__1.ipR0rFKdsn6 != null)
					{
						((IDisposable)_003C_003E8__1.ipR0rFKdsn6).Dispose();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003E8__1 = null;
				_003Cpkg_003E5__2 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003E8__1 = null;
			_003Cpkg_003E5__2 = null;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static RunAutoUpdateAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ShowNotesAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LauncherForm _003C_003E4__this;

		private ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LauncherForm launcherForm = _003C_003E4__this;
			try
			{
				if (num == 0)
				{
					goto IL_0051;
				}
				if (!launcherForm.Gf0peV1oKP)
				{
					launcherForm.Gf0peV1oKP = true;
					launcherForm.Invalidate();
					goto IL_0051;
				}
				goto end_IL_0022;
				IL_0051:
				try
				{
					ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<string>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					else
					{
						awaiter = MimiNotesClient.LoadAsync(launcherForm._clientVersion).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					ReleaseNotesForm releaseNotesForm = new ReleaseNotesForm(launcherForm.wHZp4LHXgy = awaiter.GetResult());
					try
					{
						UiScaleManager.GSPyFdn57jA(releaseNotesForm, launcherForm.qQupl6gDLs);
						releaseNotesForm.ShowDialog(launcherForm);
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)releaseNotesForm)?.Dispose();
						}
					}
				}
				catch (Exception ex)
				{
					launcherForm.AbQkYVUIf6("更新说明拉取失败：" + ex.Message, P_1: true);
				}
				finally
				{
					if (num < 0)
					{
						launcherForm.Gf0peV1oKP = false;
						launcherForm.Invalidate();
					}
				}
				end_IL_0022:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static ShowNotesAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ShowUpdatePromptAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LauncherForm _003C_003E4__this;

		private ConfiguredTaskAwaitable<(string Version, string Notes)?>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private ConfiguredTaskAwaitable.ConfiguredTaskAwaiter _003C_003Eu__2;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LauncherForm launcherForm = _003C_003E4__this;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<(string, string)?>.ConfiguredTaskAwaiter awaiter3;
					ConfiguredTaskAwaitable<(string, string)?>.ConfiguredTaskAwaiter awaiter2;
					ConfiguredTaskAwaitable.ConfiguredTaskAwaiter awaiter;
					(string, string)? result;
					(string, string)? result2;
					(string, string)? result3;
					(string, string) valueOrDefault;
					string reason;
					switch (num)
					{
					case 0:
						awaiter3 = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<(string, string)?>.ConfiguredTaskAwaiter);
						_003C_003E1__state = -1;
						goto IL_046b;
					default:
						if (ApplicationStartup.ifv6gjersF)
						{
							awaiter3 = SelfUpdate.CheckAsync(launcherForm._clientVersion).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
							if (!awaiter3.IsCompleted)
							{
								_003C_003E1__state = 0;
								_003C_003Eu__1 = awaiter3;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
								return;
							}
							goto IL_046b;
						}
						awaiter3 = SelfUpdate.CheckAsync(launcherForm._clientVersion).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
						if (awaiter3.IsCompleted)
						{
							goto IL_024e;
						}
						_003C_003E1__state = 1;
						_003C_003Eu__1 = awaiter3;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter3, ref this);
						return;
					case 1:
						awaiter3 = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<(string, string)?>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_024e;
					case 3:
						awaiter2 = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<(string, string)?>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_01cf;
					case 2:
						{
							awaiter = _003C_003Eu__2;
							_003C_003Eu__2 = default(ConfiguredTaskAwaitable.ConfiguredTaskAwaiter);
							_003C_003E1__state = -1;
							break;
						}
						IL_01cf:
						result = awaiter2.GetResult();
						if (result.HasValue && !launcherForm.IsDisposed)
						{
							ReleaseNotesForm releaseNotesForm = new ReleaseNotesForm(result.Value.Item2, result.Value.Item1);
							try
							{
								UiScaleManager.GSPyFdn57jA(releaseNotesForm, launcherForm.qQupl6gDLs);
								releaseNotesForm.ShowDialog(launcherForm);
							}
							finally
							{
								if (num < 0)
								{
									((IDisposable)releaseNotesForm)?.Dispose();
								}
							}
						}
						goto end_IL_0032;
						IL_046b:
						result2 = awaiter3.GetResult();
						if (result2.HasValue)
						{
							launcherForm.AbQkYVUIf6("有新版本 " + result2.GetValueOrDefault().Item1 + "，退出游戏后会自动更新");
						}
						goto end_IL_0032;
						IL_024e:
						result3 = awaiter3.GetResult();
						if (!result3.HasValue)
						{
							goto IL_0403;
						}
						valueOrDefault = result3.GetValueOrDefault();
						if (launcherForm.IsDisposed)
						{
							goto IL_0403;
						}
						if (!UpdateThrottle.ShouldPrompt(valueOrDefault.Item1, out reason))
						{
							launcherForm.AbQkYVUIf6("有新版本 " + valueOrDefault.Item1 + "，可在「检查更新」里手动更新");
						}
						else
						{
							object obj = (valueOrDefault.Item2 ?? "").Split('\n').FirstOrDefault()?.Trim();
							if (obj == null)
							{
								obj = "";
							}
							string text = (string)obj;
							if (ThemedMessageBox.KxVDa71I1h(launcherForm, "发现新版本 " + valueOrDefault.Item1 + "。\r\n\r\n" + text + "\r\n\r\n现在更新吗？（选「否」本次不再提示，可在启动器里手动更新）", ClientBrand.Name + " · 发现新版本", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
							{
								UpdateThrottle.MarkAuto(valueOrDefault.Item1);
								awaiter = launcherForm.b159fH6mdP(valueOrDefault.Item1, valueOrDefault.Item2).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
								if (!awaiter.IsCompleted)
								{
									_003C_003E1__state = 2;
									_003C_003Eu__2 = awaiter;
									_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
									return;
								}
								break;
							}
							UpdateThrottle.Snooze(valueOrDefault.Item1);
							launcherForm.AbQkYVUIf6("已跳过 " + valueOrDefault.Item1 + "，需要时可手动更新");
						}
						goto end_IL_0032;
						IL_0403:
						awaiter2 = MimiUpdatePrompt.TryBuildAsync(launcherForm._clientVersion).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
						if (!awaiter2.IsCompleted)
						{
							_003C_003E1__state = 3;
							_003C_003Eu__1 = awaiter2;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter2, ref this);
							return;
						}
						goto IL_01cf;
					}
					awaiter.GetResult();
					end_IL_0032:;
				}
				catch
				{
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static ShowUpdatePromptAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct VerifyWithServerAsyncStateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder _003C_003Et__builder;

		public LauncherForm _003C_003E4__this;

		private bool _003CopenMode_003E5__2;

		private ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			LauncherForm launcherForm = _003C_003E4__this;
			try
			{
				try
				{
					ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter awaiter;
					if (num == 0)
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
						goto IL_0499;
					}
					if (num != 1)
					{
						_003CopenMode_003E5__2 = string.IsNullOrWhiteSpace(launcherForm.licenseKeyInput.k3Hyev7au0S());
						if (_003CopenMode_003E5__2)
						{
							awaiter = MimiServerLicense.OpenAsync(launcherForm._clientVersion).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
							if (!awaiter.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = awaiter;
								_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
								return;
							}
							goto IL_0499;
						}
						awaiter = MimiServerLicense.ActivateAsync(launcherForm.licenseKeyInput.k3Hyev7au0S(), launcherForm._clientVersion).ConfigureAwait(continueOnCapturedContext: true).GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 1);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(ConfiguredTaskAwaitable<ServerLicenseResult>.ConfiguredTaskAwaiter);
						num = (_003C_003E1__state = -1);
					}
					ServerLicenseResult result = awaiter.GetResult();
					goto IL_0200;
					IL_0179:
					launcherForm._registrationValid = false;
					launcherForm._registrationFailed = true;
					ServerLicenseResult serverLicenseResult;
					string reason = serverLicenseResult.Reason;
					string f1DpjJQVIc = ((reason == "CLIENT_TOO_OLD") ? MimiServerLicense.UpdatePrompt : ((!(reason == "BLACKLISTED")) ? VEWkOJmpN3(serverLicenseResult.Reason, serverLicenseResult.Message) : (string.IsNullOrWhiteSpace(serverLicenseResult.Message) ? "该 QQ 已被禁用" : serverLicenseResult.Message)));
					launcherForm.f1DpjJQVIc = f1DpjJQVIc;
					launcherForm.AbQkYVUIf6(launcherForm.f1DpjJQVIc, P_1: true);
					goto end_IL_0016;
					IL_0200:
					serverLicenseResult = result;
					if (!serverLicenseResult.Valid)
					{
						goto IL_0179;
					}
					ServerLicenseState state = serverLicenseResult.State;
					if (state == null)
					{
						goto IL_0179;
					}
					if (_003CopenMode_003E5__2)
					{
						launcherForm._registrationValid = true;
						launcherForm._registrationFailed = false;
						launcherForm.aijpIZHtlM = state.LicenseExpiresAt.LocalDateTime;
						launcherForm.eV6pWytYTO = Math.Max(1, (int)Math.Ceiling((launcherForm.aijpIZHtlM - DateTime.Now).TotalDays));
						launcherForm.F6XpqsVSt5 = "QQ " + MimiIdentity.Qq + "（试玩）";
						launcherForm.licenseKeyInput.xncyeV7ulmM("");
						launcherForm.AbQkYVUIf6($"试玩授权成功，{launcherForm.eV6pWytYTO} 天内可用（QQ {MimiIdentity.Qq}）");
						IReadOnlyList<ServerNotice> readOnlyList = MimiServerLicense.TakeNewNotices();
						if (readOnlyList.Count > 0)
						{
							launcherForm.ohYk8d4Fs6(readOnlyList);
						}
					}
					else
					{
						string text = MimiLicense.Format(launcherForm.licenseKeyInput.k3Hyev7au0S());
						launcherForm.CYUp79nDbh.Key = text;
						launcherForm.CYUp79nDbh.Activated = DateTime.Now;
						launcherForm.CYUp79nDbh.Expires = state.LicenseExpiresAt.LocalDateTime;
						launcherForm.CYUp79nDbh.Device = state.Device;
						MimiLicense.Save(launcherForm.CYUp79nDbh);
						launcherForm._registrationValid = launcherForm.CYUp79nDbh.IsValid;
						launcherForm.aijpIZHtlM = launcherForm.CYUp79nDbh.Expires;
						launcherForm.eV6pWytYTO = launcherForm.CYUp79nDbh.DaysLeft;
						launcherForm.F6XpqsVSt5 = "已绑定";
						launcherForm.licenseKeyInput.xncyeV7ulmM(text);
						launcherForm._registrationFailed = false;
						launcherForm.AbQkYVUIf6(serverLicenseResult.OfflineGrace ? $"服务端不可达，离线宽限到 {state.GraceUntil.LocalDateTime:MM-dd HH:mm}" : $"验证成功，已授权 {launcherForm.eV6pWytYTO} 天");
						IReadOnlyList<ServerNotice> readOnlyList2 = MimiServerLicense.TakeNewNotices();
						if (readOnlyList2.Count > 0)
						{
							launcherForm.ohYk8d4Fs6(readOnlyList2);
						}
					}
					goto end_IL_0016;
					IL_0499:
					result = awaiter.GetResult();
					goto IL_0200;
					end_IL_0016:;
				}
				catch (Exception ex)
				{
					launcherForm._registrationValid = false;
					launcherForm._registrationFailed = true;
					launcherForm.f1DpjJQVIc = "验证失败：";
					launcherForm.AbQkYVUIf6(ex.Message, P_1: true);
				}
				finally
				{
					if (num < 0)
					{
						launcherForm.wnspZBYaKj = false;
						launcherForm.NsT9wQubsH();
						launcherForm.QueueLoginAfterVerificationFailure();
					}
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			SetStateMachine(stateMachine);
		}

		static VerifyWithServerAsyncStateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly PointF jIckz8M10C;

	private static readonly RectangleF uKlpbZvfjE;

	private static readonly RectangleF jUvpytg6JB;

	private static readonly RectangleF y2upgt8iDu;

	private static readonly RectangleF M1JpHy7SsB;

	private static readonly RectangleF M7Lp0EF3O4;

	private static readonly RectangleF rrWpEgJJ2w;

	private static readonly RectangleF CLwpu3ed35;

	private static readonly RectangleF yF2pKfewhO;

	private static readonly RectangleF eEDpPgN0KS;

	private static readonly RectangleF EWgpGW3D3R;

	private static readonly RectangleF MinimizeButtonBounds;

	private static readonly RectangleF CloseButtonBounds;

	private static readonly RectangleF RegistrationBadgeBounds;

	private static readonly RectangleF w8ApSggGsX;

	private static readonly RectangleF WS1pxuTCZH;

	private static readonly RectangleF wllpcNa39A;

	private readonly LicenseKeyInput licenseKeyInput;

	private readonly LauncherRememberCheckBox E2ip5gACGc;

	private readonly LauncherActionButton ykOpL3kIHS;

	private readonly LauncherActionButton BUSp85lIAn;

	private readonly ContextMenuStrip qdDpOR6DSu;

	private readonly ToolStripMenuItem c1UpDhaNXK;

	private readonly AnimatedTextInput ko8pJWTnNA;

	private readonly AnimatedTextInput oMVpdRCLkh;

	private string cjDpYcC1SG;

	private string wHZp4LHXgy;

	private bool Gf0peV1oKP;

	private readonly System.Windows.Forms.Timer BiOpihcraF;

	private readonly System.Windows.Forms.Timer V9NpFPldHa;

	private MimiLicense CYUp79nDbh;

	private string _clientVersion;

	private bool requiresClientUpgrade;

	private string LyBp3ADZWR;

	private string QKDpVk0FmL;

	private float qQupl6gDLs;

	private DateTime aijpIZHtlM;

	private int eV6pWytYTO;

	private string F6XpqsVSt5;

	private bool _registrationValid;

	private bool _registrationFailed;

	private string f1DpjJQVIc;

	private bool wnspZBYaKj;

	private int NXUpUobior;

	private bool enteringGame;

	private Task<bool>? startupVerificationTask;

	private Task? dataLoadingTask;

	private bool enterWhenReady;

	[CompilerGenerated]
	private Action? startupReadyHandlers;

	private bool VrDpX3561Y;

	private Bitmap? vcapRwPygC;

	private Bitmap? Gl1pQqy2rD;

	private AnimatedWallpaperImage? ASLpNRxjmW;

	private VideoWallpaperPlayer? exHp2nWW5Z;

	private int yoNp9e8bDJ;

	private bool N53pkUyoNe;

	private readonly CancellationTokenSource mmfppqlXcq;

	private int YRIps2LUXT;

	private readonly System.Windows.Forms.Timer QeppTXDxoI;

	private readonly Stopwatch VpypAQhTvb;

	private bool yIup1npdX9;

	private int ACgpfGoc5P;

	private int vpkpzOPgbr;

	private int znRsb097vL;

	private string? OEmsyihR0Y;

	private bool QWTsgGtCNd;

	private bool sJbsHMhMAI;

	[CompilerGenerated]
	private float tnws0PQadY;

	internal string? uSGkRX6lCr { get; set; }

	private bool loginFallbackPending;

	private bool loginFallbackAttempted;

	internal event Action? a6ukfIlUbK
	{
		[CompilerGenerated]
		add
		{
			Action action = startupReadyHandlers;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref startupReadyHandlers, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = startupReadyHandlers;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref startupReadyHandlers, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[DllImport("user32.dll", EntryPoint = "ReleaseCapture")]
	private static extern bool an39L9Uyed();

	[DllImport("user32.dll", EntryPoint = "SendMessage")]
	private static extern nint uj598xcaYn(nint P_0, int P_1, nint P_2, nint P_3);

	[SpecialName]
	[CompilerGenerated]
	internal float TAuktsCMHW()
	{
		return tnws0PQadY;
	}

	[SpecialName]
	[CompilerGenerated]
	internal void rkbkwdWYJV(float P_0)
	{
		tnws0PQadY = P_0;
	}

	public LauncherForm()
		: this(null, null)
	{
	}

	internal LauncherForm(Task<bool>? startupVerification, Task? loadingData)
	{
		licenseKeyInput = new LicenseKeyInput();
		E2ip5gACGc = new LauncherRememberCheckBox
		{
			Text = "用户须知",
			AccessibleDescription = "勾选后，启动时不再显示用户须知。",
			BackColor = Color.Transparent,
			Cursor = Cursors.Hand
		};
		ykOpL3kIHS = new LauncherActionButton
		{
			Text = "导出诊断",
			AccessibleDescription = "导出诊断文件（Ctrl+D）",
			TabStop = false
		};
		BUSp85lIAn = new LauncherActionButton
		{
			Text = "背景设置"
		};
		qdDpOR6DSu = new AnimatedContextMenu();
		c1UpDhaNXK = new ToolStripMenuItem("恢复默认雪景");
		AnimatedTextInput animatedTextInput = new AnimatedTextInput();
		animatedTextInput.Ir8yigiWwSR(12);
		animatedTextInput.JtlyiEdPKJT(P_0: false);
		animatedTextInput.WlFyiPc1p8V("QQ 号");
		ko8pJWTnNA = animatedTextInput;
		AnimatedTextInput animatedTextInput2 = new AnimatedTextInput();
		animatedTextInput2.Ir8yigiWwSR(4);
		animatedTextInput2.JtlyiEdPKJT(P_0: true);
		animatedTextInput2.WlFyiPc1p8V("验证码");
		oMVpdRCLkh = animatedTextInput2;
		cjDpYcC1SG = "";
		wHZp4LHXgy = "";
		BiOpihcraF = new System.Windows.Forms.Timer
		{
			Interval = 3600
		};
		V9NpFPldHa = new System.Windows.Forms.Timer
		{
			Interval = 140
		};
		_clientVersion = "1.1.71";
		LyBp3ADZWR = "";
		QKDpVk0FmL = "";
		qQupl6gDLs = 1f;
		F6XpqsVSt5 = "未绑定";
		f1DpjJQVIc = "";
		yoNp9e8bDJ = 100;
		mmfppqlXcq = new CancellationTokenSource();
		QeppTXDxoI = new System.Windows.Forms.Timer
		{
			Interval = 16
		};
		VpypAQhTvb = new Stopwatch();
		ACgpfGoc5P = -1;
		vpkpzOPgbr = -1;
		znRsb097vL = -1;
		startupVerificationTask = startupVerification;
		dataLoadingTask = loadingData;
		ClientAppearanceSettings.Apply(ApplicationStartup.GetConfig());
		licenseKeyInput.ForeColor = LauncherDrawingTheme.OZ3sQW3yRZ();
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		base.AutoScaleMode = AutoScaleMode.None;
		base.FormBorderStyle = FormBorderStyle.None;
		base.StartPosition = FormStartPosition.CenterScreen;
		BackColor = LauncherDrawingTheme.XVmsU52UeI();
		ApplyThemeBrand();
		base.KeyPreview = true;
		DoubleBuffered = true;
		E2ip5gACGc.Checked = StartupUserNotice.S6QTn7Zbow();
		E2ip5gACGc.Click += delegate
		{
			if (!StartupUserNotice.YFZTeGxMvL(E2ip5gACGc.Checked))
			{
				E2ip5gACGc.Checked = StartupUserNotice.S6QTn7Zbow();
				AbQkYVUIf6("未能保存用户须知设置", P_1: true);
			}
		};
		base.Controls.Add(E2ip5gACGc);
		ykOpL3kIHS.FlatAppearance.BorderColor = (BUSp85lIAn.FlatAppearance.BorderColor = LauncherDrawingTheme.ebns2DCbOe());
		ykOpL3kIHS.Click += [AsyncStateMachine(typeof(ConstructorCallback97_1StateMachine))] (object? _, EventArgs P_1) =>
		{
			ConstructorCallback97_1StateMachine stateMachine = default(ConstructorCallback97_1StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
		base.Controls.Add(ykOpL3kIHS);
		BUSp85lIAn.Click += delegate
		{
			qdDpOR6DSu.Show(BUSp85lIAn, new Point(0, BUSp85lIAn.Height));
		};
		qdDpOR6DSu.Items.Add("更换背景图片…", null, delegate
		{
			AjD97hQAZS();
		});
		qdDpOR6DSu.Items.Add("从 Wallpaper Engine 选择…", null, [AsyncStateMachine(typeof(ConstructorCallback97_4StateMachine))] (object? _, EventArgs P_1) =>
		{
			ConstructorCallback97_4StateMachine stateMachine = default(ConstructorCallback97_4StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		});
		qdDpOR6DSu.Items.Add(new ToolStripSeparator());
		qdDpOR6DSu.Items.Add("调整背景亮度…", null, delegate
		{
			WA69Jm7c6P();
		});
		qdDpOR6DSu.Items.Add(c1UpDhaNXK);
		qdDpOR6DSu.Opening += delegate
		{
			c1UpDhaNXK.Enabled = File.Exists(dVEkQaosHC()) || File.Exists(kHEk2lHfBV()) || File.Exists(RCxkkHYKFA());
		};
		c1UpDhaNXK.Click += delegate
		{
			Ifs93goMXU();
		};
		base.Controls.Add(BUSp85lIAn);
		Exception ex = null;
		try
		{
			aPa9D95MhS(WallpaperBrightnessStore.DeZ9SWGVdn(JnVksmEdwv()));
		}
		catch (Exception ex2) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception obj4 = ex2;
			return ((Func<bool>)delegate
			{
				Exception ex3 = obj4;
				int value = default(int);
				Unsafe.SkipInit<int>(out value);
				if (ex3 == null)
				{
					value = 0;
				}
				else
				{
					ex = ex3;
					value = ((Wd19d4Q7t4(ex) || ex is JsonException) ? 1 : 0);
				}
				return (byte)value != 0;
			})();
		}).Invoke())
		{
			ExceptionDiagnostics.mnOgxveYiC5(ex, "launcher_background_brightness_load", P_2: false);
		}
		L1R9BDUQFX();
		string text = (File.Exists(dVEkQaosHC()) ? dVEkQaosHC() : kHEk2lHfBV());
		if (File.Exists(text))
		{
			try
			{
				ASLpNRxjmW = AnimatedWallpaperImage.S1HAroHLfW(text);
			}
			catch (Exception p_) when (Wd19d4Q7t4(p_))
			{
			}
		}
		QeppTXDxoI.Tick += delegate
		{
			FcM9vjh4po();
		};
		Version version = Assembly.GetExecutingAssembly().GetName().Version ?? new Version(1, 0, 5, 0);
		_clientVersion = version.Major + "." + version.Minor + "." + version.Build;
		CYUp79nDbh = (MimiServerLicense.Enabled ? MimiLicense.LoadOrCreate(allowCreate: false) : MimiLicense.LoadOrCreate());
		if (MimiServerLicense.Enabled)
		{
			MimiIdentity.SetQq(ApplicationStartup.GetConfig().LastUin);
			MimiServerLicense.TryApplyCached(CYUp79nDbh, _clientVersion);
			MimiPresence.NoticesReceived += ohYk8d4Fs6;
		}
		aijpIZHtlM = CYUp79nDbh.Expires;
		eV6pWytYTO = CYUp79nDbh.DaysLeft;
		_registrationValid = CYUp79nDbh.IsValid;
		F6XpqsVSt5 = (CYUp79nDbh.IsValid ? "已绑定" : "未绑定");
		if (MimiServerLicense.Enabled && !MimiServerLicense.IsClientSupported(_clientVersion))
		{
			requiresClientUpgrade = true;
			LyBp3ADZWR = MimiServerLicense.MinClientVersion ?? MimiServerLicense.Load()?.MinClientVersion ?? "最新版";
			QKDpVk0FmL = MimiServerLicense.DownloadHint ?? MimiServerLicense.Load()?.DownloadHint ?? "";
		}
		if (_registrationValid)
		{
			licenseKeyInput.xncyeV7ulmM(CYUp79nDbh.Key);
		}
		licenseKeyInput.BackColor = LauncherDrawingTheme.X9qsf7G4U7();
		ko8pJWTnNA.H9syi5MQJvl(1f);
		oMVpdRCLkh.H9syi5MQJvl(1f);
		ko8pJWTnNA.ulvyiDd6717 += delegate
		{
			_registrationFailed = false;
			Invalidate();
		};
		oMVpdRCLkh.ulvyiDd6717 += delegate
		{
			_registrationFailed = false;
			Invalidate();
		};
		licenseKeyInput.SUGyeNl97IQ += delegate
		{
			_registrationFailed = false;
			bool flag = string.Equals(MimiLicense.Normalize(licenseKeyInput.k3Hyev7au0S()), MimiLicense.Normalize(CYUp79nDbh.Key), StringComparison.Ordinal);
			_registrationValid = CYUp79nDbh.IsValid && flag;
			aijpIZHtlM = CYUp79nDbh.Expires;
			eV6pWytYTO = CYUp79nDbh.DaysLeft;
			F6XpqsVSt5 = (_registrationValid ? "已绑定" : "未绑定");
			NsT9wQubsH();
		};
		licenseKeyInput.MouseEnter += delegate
		{
			vpkpzOPgbr = -1;
			Invalidate();
		};
		licenseKeyInput.GotFocus += delegate
		{
			Invalidate();
		};
		licenseKeyInput.LostFocus += delegate
		{
			Invalidate();
		};
		BiOpihcraF.Tick += delegate
		{
			BiOpihcraF.Stop();
			OEmsyihR0Y = null;
			QWTsgGtCNd = false;
			Invalidate();
		};
		V9NpFPldHa.Tick += delegate
		{
			NGLk5IEHMS();
		};
	}

	protected override void OnHandleCreated(EventArgs e)
	{
		base.OnHandleCreated(e);
		lCn9marl4F();
	}

	protected override void OnLoad(EventArgs e)
	{
		base.OnLoad(e);
		lCn9marl4F();
		kse9UpA7CJ();
		YJH9j2JuNY();
		if (uSGkRX6lCr == null)
		{
			base.ActiveControl = null;
		}
	}

	protected override async void OnShown(EventArgs e)
	{
		base.OnShown(e);
		if (uSGkRX6lCr == null)
		{
			licenseKeyInput.Focus();
		}
		UpdateBackgroundAnimation();
		Task<bool>? verification = startupVerificationTask;
		if (verification != null)
		{
			bool verified;
			try
			{
				verified = await verification && GroupVerificationClient.saiypSSHVOh(ApplicationStartup.GetConfig());
			}
			catch (Exception exception)
			{
				ExceptionDiagnostics.mnOgxveYiC5(exception, "launcher_verification", false);
				verified = GroupVerificationClient.saiypSSHVOh(ApplicationStartup.GetConfig());
			}
			if (IsDisposed || Disposing)
			{
				return;
			}
			if (!verified)
			{
				try
				{
					using GroupVerificationForm dialog = new GroupVerificationForm(ApplicationStartup.GetConfig(), () => 0u);
					if (dialog.ShowDialog(this) != DialogResult.OK)
					{
						Close();
						return;
					}
				}
				catch (Exception exception)
				{
					ApplicationStartup.ReportStartupFailure("打开群验证窗口", exception);
					Close();
					return;
				}
			}
			startupVerificationTask = null;
			Invalidate();
		}
		Task? loading = dataLoadingTask;
		if (loading != null)
		{
			try
			{
				await loading;
			}
			catch (Exception exception)
			{
				if (!IsDisposed && !Disposing)
				{
					ApplicationStartup.ReportStartupFailure("加载游戏资料", exception);
					Close();
				}
				return;
			}
			if (IsDisposed || Disposing)
			{
				return;
			}
			dataLoadingTask = null;
			Invalidate();
		}
		startupReadyHandlers?.Invoke();
		if (MimiServerLicense.Enabled)
		{
			MimiPresence.Start();
		}
		if (requiresClientUpgrade)
		{
			BeginInvoke(PromptRequiredUpgrade);
			return;
		}
		if (uSGkRX6lCr == null)
		{
			BeginAutomaticRegistration();
		}
		if (enterWhenReady)
		{
			enterWhenReady = false;
			BeginEnterGame();
			if (IsDisposed || Disposing || enteringGame)
			{
				return;
			}
		}
		if (uSGkRX6lCr == null)
		{
			_ = RestoreWallpaperBackgroundAsync();
		}
		_ = ShowUpdatePromptAsync();
	}

	protected override void OnVisibleChanged(EventArgs e)
	{
		base.OnVisibleChanged(e);
		UpdateBackgroundAnimation();
	}

	protected override void OnActivated(EventArgs e)
	{
		base.OnActivated(e);
		E2ip5gACGc.Checked = StartupUserNotice.S6QTn7Zbow();
	}

	protected override void OnResize(EventArgs e)
	{
		base.OnResize(e);
		UpdateBackgroundAnimation();
	}

	private void UpdateBackgroundAnimation()
	{
		if (QeppTXDxoI != null && VpypAQhTvb != null && !base.Disposing && !base.IsDisposed)
		{
			bool flag = !enteringGame && base.IsHandleCreated && base.Visible && base.WindowState != FormWindowState.Minimized && uSGkRX6lCr == null;
			exHp2nWW5Z?.dr6Tloa1eN(flag);
			bool flag2 = flag && exHp2nWW5Z == null && (ASLpNRxjmW?.ixxAJVgJLT() ?? (Gl1pQqy2rD != null));
			if (flag2)
			{
				QeppTXDxoI.Interval = ASLpNRxjmW?.UPSAY4nduQ() ?? 16;
			}
			QeppTXDxoI.Enabled = flag2;
			if (flag2 && ASLpNRxjmW == null)
			{
				VpypAQhTvb.Start();
			}
			else
			{
				VpypAQhTvb.Stop();
			}
		}
	}

	[SpecialName]
	private static string dVEkQaosHC()
	{
		return AppConfig.OwnPath("launcher-background.image");
	}

	[SpecialName]
	private static string kHEk2lHfBV()
	{
		return AppConfig.OwnPath("launcher-background.gif");
	}

	[SpecialName]
	private static string RCxkkHYKFA()
	{
		return AppConfig.OwnPath("launcher-wallpaper-engine.json");
	}

	[SpecialName]
	private static string JnVksmEdwv()
	{
		return AppConfig.OwnPath("launcher-background-settings.json");
	}

	private void aPa9D95MhS(int P_0)
	{
		yoNp9e8bDJ = WallpaperBrightnessStore.u8D9oB8rXo(P_0);
		Invalidate();
	}

	private void WA69Jm7c6P()
	{
		if (N53pkUyoNe)
		{
			return;
		}
		int p_ = yoNp9e8bDJ;
		using WallpaperBrightnessForm wallpaperBrightnessForm = new WallpaperBrightnessForm(p_, aPa9D95MhS);
		DialogResult dialogResult = wallpaperBrightnessForm.ShowDialog(this);
		if (base.IsDisposed || base.Disposing)
		{
			return;
		}
		if (dialogResult != DialogResult.OK)
		{
			aPa9D95MhS(p_);
			return;
		}
		Exception ex = null;
		try
		{
			WallpaperBrightnessStore.cSC9xfELpe(JnVksmEdwv(), yoNp9e8bDJ);
			AbQkYVUIf6($"背景亮度已保存：{yoNp9e8bDJ}%");
		}
		catch (Exception ex2) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception obj = ex2;
			return ((Func<bool>)delegate
			{
				Exception ex3 = obj;
				int value = default(int);
				Unsafe.SkipInit<int>(out value);
				if (ex3 == null)
				{
					value = 0;
				}
				else
				{
					ex = ex3;
					value = (Wd19d4Q7t4(ex) ? 1 : 0);
				}
				return (byte)value != 0;
			})();
		}).Invoke())
		{
			aPa9D95MhS(p_);
			ExceptionDiagnostics.mnOgxveYiC5(ex, "launcher_background_brightness_save", P_2: false);
			AbQkYVUIf6("亮度未能保存，已恢复原设置。", P_1: true);
		}
	}

	internal static bool Wd19d4Q7t4(Exception P_0)
	{
		if (!(P_0 is InvalidDataException) && !(P_0 is IOException) && !(P_0 is UnauthorizedAccessException) && !(P_0 is ArgumentException) && !(P_0 is ExternalException) && !(P_0 is OutOfMemoryException) && !(P_0 is NotSupportedException))
		{
			return false;
		}
		return true;
	}

	[AsyncStateMachine(typeof(ChooseWallpaperEngineAsyncStateMachine))]
	private Task T5r9YvwPIl()
	{
		ChooseWallpaperEngineAsyncStateMachine stateMachine = default(ChooseWallpaperEngineAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static WallpaperProject UgM94N5lTW(WallpaperProject P_0)
	{
		P_0 = WallpaperProjectStore.hJW1bqh7dE(P_0);
		bool flag = false;
		string preview = P_0.Preview;
		if (preview != null && WallpaperProjectStore.UvD1MaKpnL(preview))
		{
			try
			{
				using (AnimatedWallpaperImage.S1HAroHLfW(preview))
				{
					flag = true;
				}
			}
			catch (Exception p_) when (Wd19d4Q7t4(p_))
			{
			}
		}
		string video = P_0.Video;
		bool flag2 = video != null && WallpaperProjectStore.UvD1MaKpnL(video) && string.Equals(Path.GetExtension(video), ".mp4", StringComparison.OrdinalIgnoreCase) && File.Exists(video);
		if (!flag && !flag2)
		{
			throw new InvalidDataException("壁纸文件无法读取，请重新选择。");
		}
		WallpaperProject wallpaperProject = P_0.jOwAVxQ2V6();
		wallpaperProject.Preview = (flag ? P_0.Preview : null);
		return wallpaperProject;
	}

	private static WallpaperProject? ok39eW6XL8()
	{
		try
		{
			return WallpaperProjectStore.UIqAThsc2B(RCxkkHYKFA());
		}
		catch (Exception ex) when (Wd19d4Q7t4(ex) || ex is JsonException)
		{
			return null;
		}
	}

	[AsyncStateMachine(typeof(RestoreWallpaperEngineBackgroundAsyncStateMachine))]
	private Task RestoreWallpaperBackgroundAsync()
	{
		RestoreWallpaperEngineBackgroundAsyncStateMachine stateMachine = default(RestoreWallpaperEngineBackgroundAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private bool Ikv9FBj1p2(WallpaperProject P_0, bool P_1)
	{
		AnimatedWallpaperImage animatedWallpaperImage = null;
		bool result;
		try
		{
			string preview = P_0.Preview;
			if (preview != null && WallpaperProjectStore.UvD1MaKpnL(preview) && File.Exists(preview))
			{
				try
				{
					animatedWallpaperImage = AnimatedWallpaperImage.S1HAroHLfW(preview);
				}
				catch (Exception p_) when (Wd19d4Q7t4(p_))
				{
				}
			}
			string text = P_0.Video;
			if (text != null && (!WallpaperProjectStore.UvD1MaKpnL(text) || !string.Equals(Path.GetExtension(text), ".mp4", StringComparison.OrdinalIgnoreCase) || !File.Exists(text)))
			{
				text = null;
			}
			if (text == null && animatedWallpaperImage == null)
			{
				ExceptionDiagnostics.mnOgxveYiC5(new FileNotFoundException("保存的壁纸文件无法读取。"), "launcher_wallpaper_restore", P_2: false);
				AbQkYVUIf6("壁纸文件无法读取，请重新选择一次。", P_1: true);
				result = false;
			}
			else
			{
				P269lKKf6S(null);
				if (animatedWallpaperImage != null)
				{
					ASLpNRxjmW?.Dispose();
					ASLpNRxjmW = animatedWallpaperImage;
					animatedWallpaperImage = null;
				}
				if (text != null)
				{
					try
					{
						P269lKKf6S(new VideoWallpaperPlayer(text));
					}
					catch (Exception ex) when (Wd19d4Q7t4(ex) || ex is ThreadStateException)
					{
						ExceptionDiagnostics.mnOgxveYiC5(ex, "launcher_wallpaper_video", P_2: false);
					}
				}
				UpdateBackgroundAnimation();
				if (exHp2nWW5Z == null && P_0.Video != null)
				{
					AbQkYVUIf6("视频无法播放，已显示备用背景。", P_1: true);
				}
				else if (P_1)
				{
					AbQkYVUIf6((exHp2nWW5Z != null) ? "视频壁纸已保存，重启后保留" : "壁纸预览已保存，重启后保留");
				}
				mCn9qfmS12();
				Invalidate();
				result = true;
			}
		}
		finally
		{
			animatedWallpaperImage?.Dispose();
		}
		return result;
	}

	private void AjD97hQAZS()
	{
		if (N53pkUyoNe)
		{
			return;
		}
		using OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "选择启动器背景",
			Filter = "背景图片 (*.jpg;*.jpeg;*.png;*.gif)|*.jpg;*.jpeg;*.png;*.gif|静态图片 (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png|GIF 图片 (*.gif)|*.gif",
			CheckFileExists = true,
			RestoreDirectory = true
		};
		if (openFileDialog.ShowDialog(this) != DialogResult.OK)
		{
			return;
		}
		try
		{
			meC9n51rK4(openFileDialog.FileName);
		}
		catch (InvalidDataException ex)
		{
			AbQkYVUIf6(ex.Message, P_1: true);
		}
		catch (Exception p_) when (Wd19d4Q7t4(p_))
		{
			AbQkYVUIf6("无法使用这张图片，请检查文件或另选一张。", P_1: true);
		}
	}

	private void meC9n51rK4(string P_0)
	{
		WallpaperProject p_ = ok39eW6XL8();
		AnimatedWallpaperImage animatedWallpaperImage = AnimatedWallpaperImage.S1HAroHLfW(P_0);
		try
		{
			fee9ajBrqw(animatedWallpaperImage);
		}
		catch
		{
			animatedWallpaperImage.Dispose();
			throw;
		}
		Uek9VwTJ0L(animatedWallpaperImage);
		WallpaperProjectStore.Uxn1ElNhZw(RCxkkHYKFA(), p_);
		AbQkYVUIf6("背景已更换");
	}

	private static void fee9ajBrqw(AnimatedWallpaperImage P_0)
	{
		P_0.uKOALwgD6C(dVEkQaosHC());
		File.Delete(RCxkkHYKFA());
	}

	private void Ifs93goMXU()
	{
		if (!N53pkUyoNe)
		{
			WallpaperProject p_ = ok39eW6XL8();
			try
			{
				File.Delete(kHEk2lHfBV());
				File.Delete(dVEkQaosHC());
				File.Delete(RCxkkHYKFA());
			}
			catch (Exception p_2) when (Wd19d4Q7t4(p_2))
			{
				AbQkYVUIf6("暂时无法恢复默认背景，请稍后重试。", P_1: true);
				return;
			}
			Uek9VwTJ0L(null);
			WallpaperProjectStore.Uxn1ElNhZw(RCxkkHYKFA(), p_);
			AbQkYVUIf6("已恢复默认雪景");
		}
	}

	private void Uek9VwTJ0L(AnimatedWallpaperImage? P_0)
	{
		P269lKKf6S(null);
		ASLpNRxjmW?.Dispose();
		ASLpNRxjmW = P_0;
		UpdateBackgroundAnimation();
		Invalidate();
	}

	private void P269lKKf6S(VideoWallpaperPlayer? P_0)
	{
		VideoWallpaperPlayer videoWallpaperPlayer = exHp2nWW5Z;
		if (videoWallpaperPlayer != null)
		{
			videoWallpaperPlayer.VTcTfmtmOo -= yZJ9IqTsYu;
			videoWallpaperPlayer.Dispose();
		}
		exHp2nWW5Z = P_0;
		if (P_0 != null)
		{
			P_0.VTcTfmtmOo += yZJ9IqTsYu;
		}
	}

	private void yZJ9IqTsYu()
	{
		if (Interlocked.Exchange(ref YRIps2LUXT, 1) == 0)
		{
			try
			{
				BeginInvoke(B0O9WOwCJM);
			}
			catch (InvalidOperationException)
			{
				Interlocked.Exchange(ref YRIps2LUXT, 0);
			}
		}
	}

	private void B0O9WOwCJM()
	{
		Interlocked.Exchange(ref YRIps2LUXT, 0);
		mCn9qfmS12();
	}

	private void mCn9qfmS12()
	{
		if (enteringGame || base.IsDisposed || base.Disposing)
		{
			return;
		}
		VideoWallpaperPlayer videoWallpaperPlayer = exHp2nWW5Z;
		if (videoWallpaperPlayer != null)
		{
			if (videoWallpaperPlayer.PilTsiRNvm())
			{
				P269lKKf6S(null);
				UpdateBackgroundAnimation();
				AbQkYVUIf6("视频已停止，已切换到备用背景。", P_1: true);
			}
			if (base.Visible && base.WindowState != FormWindowState.Minimized)
			{
				Invalidate();
			}
		}
	}

	private void FcM9vjh4po()
	{
		AnimatedWallpaperImage aSLpNRxjmW = ASLpNRxjmW;
		if (aSLpNRxjmW != null && aSLpNRxjmW.ixxAJVgJLT())
		{
			try
			{
				ASLpNRxjmW.pIiA8cBBik();
				QeppTXDxoI.Interval = ASLpNRxjmW.UPSAY4nduQ();
			}
			catch (Exception p_) when (Wd19d4Q7t4(p_))
			{
				Uek9VwTJ0L(null);
				AbQkYVUIf6("背景读取失败，已恢复默认雪景。", P_1: true);
			}
		}
		Invalidate();
	}

	private void L1R9BDUQFX()
	{
		try
		{
			using Stream stream = typeof(LauncherForm).Assembly.GetManifestResourceStream("MxClient.LauncherSnowBackground");
			if (stream == null)
			{
				return;
			}
			using Image original = Image.FromStream(stream);
			Gl1pQqy2rD = new Bitmap(original);
		}
		catch
		{
			Gl1pQqy2rD = null;
		}
	}

	protected override void OnDpiChanged(DpiChangedEventArgs e)
	{
		base.OnDpiChanged(e);
		lCn9marl4F();
		Invalidate();
	}

	private void YJH9j2JuNY()
	{
		rZr9Z83CcG();
		NsT9wQubsH();
	}

	private void rZr9Z83CcG()
	{
		string text = uSGkRX6lCr;
		switch (text)
		{
		case "unverified":
			_registrationValid = false;
			_registrationFailed = false;
			licenseKeyInput.xncyeV7ulmM("");
			aijpIZHtlM = DateTime.Now.AddDays(-1.0);
			eV6pWytYTO = 0;
			F6XpqsVSt5 = "未绑定";
			return;
		case "verify":
			_registrationValid = true;
			_registrationFailed = false;
			licenseKeyInput.xncyeV7ulmM("DEMO-DEMO-DEMO-DEMO");
			aijpIZHtlM = DateTime.Now.AddDays(30.0);
			eV6pWytYTO = 30;
			F6XpqsVSt5 = "已绑定";
			OEmsyihR0Y = null;
			QWTsgGtCNd = false;
			return;
		case "error":
			_registrationValid = false;
			_registrationFailed = true;
			licenseKeyInput.xncyeV7ulmM("0000-0000-0000-0000");
			aijpIZHtlM = DateTime.Now.AddDays(-1.0);
			eV6pWytYTO = 0;
			F6XpqsVSt5 = "未绑定";
			OEmsyihR0Y = null;
			QWTsgGtCNd = true;
			f1DpjJQVIc = "卡密已过期，请重新验证";
			return;
		}
		if (text == "hover")
		{
			_registrationValid = true;
			aijpIZHtlM = DateTime.Now.AddDays(30.0);
			eV6pWytYTO = 30;
			F6XpqsVSt5 = "已绑定";
			vpkpzOPgbr = 10;
		}
		else if (text == "starting")
		{
			_registrationValid = true;
			aijpIZHtlM = DateTime.Now.AddDays(30.0);
			eV6pWytYTO = 30;
			F6XpqsVSt5 = "已绑定";
			enteringGame = true;
		}
	}

	private void kse9UpA7CJ()
	{
		Rectangle workingArea = Screen.FromControl(this).WorkingArea;
		base.Location = new Point(workingArea.X + Math.Max(0, (workingArea.Width - base.Width) / 2), workingArea.Y + Math.Max(0, (workingArea.Height - base.Height) / 2));
	}

	private void lCn9marl4F()
	{
		qQupl6gDLs = ((TAuktsCMHW() > 0f) ? TAuktsCMHW() : naT9tf7jCN((float)base.DeviceDpi / 96f, Screen.FromControl(this).WorkingArea.Size, ApplicationStartup.GetConfig().WindowScalePercent));
		MinimumSize = Size.Empty;
		MaximumSize = Size.Empty;
		base.ClientSize = new Size((int)Math.Round(1080f * qQupl6gDLs), (int)Math.Round(680f * qQupl6gDLs));
		Size size = (MaximumSize = base.Size);
		Size minimumSize = size;
		MinimumSize = minimumSize;
		licenseKeyInput.awUyeZ6cP7y(qQupl6gDLs);
		ko8pJWTnNA.H9syi5MQJvl(qQupl6gDLs);
		oMVpdRCLkh.H9syi5MQJvl(qQupl6gDLs);
		vtR9CnDsC1();
	}

	internal static float naT9tf7jCN(float P_0, Size P_1, int P_2)
	{
		float num = Math.Min(((float)P_1.Width - 48f) / 1080f, ((float)P_1.Height - 48f) / 680f);
		return Math.Max(0.72f, Math.Min(P_0, (num > 0f) ? num : 1f)) * ((float)P_2 / 100f);
	}

	private void NsT9wQubsH()
	{
		licenseKeyInput.iNCyetYNnqW(_registrationFailed);
		licenseKeyInput.Invalidate();
		Invalidate();
	}

	private void vtR9CnDsC1()
	{
		if (!(qQupl6gDLs <= 0f))
		{
			licenseKeyInput.Bounds = xHdkmMBYqD(jUvpytg6JB);
			ko8pJWTnNA.Bounds = xHdkmMBYqD(rrWpEgJJ2w);
			oMVpdRCLkh.Bounds = xHdkmMBYqD(yF2pKfewhO);
			ykOpL3kIHS.Bounds = xHdkmMBYqD(w8ApSggGsX);
			ykOpL3kIHS.Font = LauncherDrawingTheme.uIwsrX8s8c(11f * qQupl6gDLs);
			BUSp85lIAn.Bounds = xHdkmMBYqD(WS1pxuTCZH);
			BUSp85lIAn.Font = ykOpL3kIHS.Font;
			E2ip5gACGc.Font = ykOpL3kIHS.Font;
			int num = E2ip5gACGc.oRx0rSj15Fc();
			E2ip5gACGc.SetBounds((int)Math.Round(M7Lp0EF3O4.Right * qQupl6gDLs) - num, (int)Math.Round((M7Lp0EF3O4.Bottom + 10f) * qQupl6gDLs), num, (int)Math.Round(30f * qQupl6gDLs));
		}
	}

	protected override void OnPaint(PaintEventArgs e)
	{
		Graphics graphics = e.Graphics;
		Hjp9hDfn3F(graphics);
		WUP9NTntaD(graphics);
		DrawLauncherHeader(graphics);
		JPw9kP8Go0(graphics);
		C8mkyXG4CC(graphics);
		m1qk0J1Lji(graphics);
		RRUkE1GPT0(graphics);
		vvHk6R2b6f(graphics);
	}

	private void Hjp9hDfn3F(Graphics P_0)
	{
		P_0.Clear(LauncherDrawingTheme.XVmsU52UeI());
		P_0.SmoothingMode = SmoothingMode.AntiAlias;
		P_0.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
		P_0.InterpolationMode = InterpolationMode.HighQualityBicubic;
		P_0.PixelOffsetMode = PixelOffsetMode.HighQuality;
		P_0.ScaleTransform(qQupl6gDLs, qQupl6gDLs);
		shG9XOxxVX(P_0);
	}

	private void shG9XOxxVX(Graphics P_0)
	{
		if (ClientSkinPalette.IsKobe)
		{
			ClientSkinPalette.DrawBackground(P_0, new Rectangle(0, 0, 1080, 680));
			return;
		}
		Exception obj2 = default(Exception);
		Unsafe.SkipInit<Exception>(out obj2);
		bool flag = false;
		try
		{
			flag = exHp2nWW5Z?.oHbTIEpZCl(P_0, 1080, 680) ?? false;
			if (!flag && ASLpNRxjmW != null)
			{
				ASLpNRxjmW.usxAOgDQ07(P_0, 1080, 680);
				flag = true;
			}
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception obj3 = ex;
			return ((Func<bool>)delegate
			{
				obj2 = obj3;
				return obj2 != null && Wd19d4Q7t4(obj2);
			})();
		}).Invoke())
		{
			Uek9VwTJ0L(null);
			AbQkYVUIf6("背景读取失败，已恢复默认雪景。", P_1: true);
		}
		if (!flag)
		{
			AnimatedWallpaperImage.V35ADfaqEF(P_0, nE39RWJVa2(), 1080, 680);
			if (Gl1pQqy2rD != null)
			{
				LauncherParticleRenderer.tEGsGgwoW5(P_0, 1080f, 680f, VpypAQhTvb.Elapsed.TotalSeconds);
			}
		}
		int num = WallpaperBrightnessStore.WDd9Me96Nq(yoNp9e8bDJ);
		if (num <= 0)
		{
			return;
		}
		using SolidBrush brush = new SolidBrush(Color.FromArgb(num, Color.Black));
		P_0.FillRectangle(brush, 0, 0, 1080, 680);
	}

	private Bitmap nE39RWJVa2()
	{
		if (vcapRwPygC == null || yIup1npdX9 != _registrationValid)
		{
			vcapRwPygC?.Dispose();
			Bitmap bitmap = new Bitmap(1080, 680);
			using (Graphics graphics = Graphics.FromImage(bitmap))
			{
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
				if (Gl1pQqy2rD == null)
				{
					graphics.DrawImage(LauncherDrawingTheme.zxAslcAu8B(1080, 680), new Rectangle(0, 0, 1080, 680));
					LauncherDrawingTheme.KFusO4bsRt(graphics, new PointF(760f, 90f), 420f, 240f, Color.FromArgb(74, 53, 120), 58);
					LauncherDrawingTheme.KFusO4bsRt(graphics, new PointF(220f, 640f), 360f, 200f, Color.FromArgb(30, 58, 98), 44);
					LauncherDrawingTheme.D64sDPI9ye(graphics, new PointF(1048f, 650f), 68f);
					graphics.DrawImage(LauncherDrawingTheme.KtfsILfBvX(1080, 680), new Rectangle(0, 0, 1080, 680));
					LauncherDrawingTheme.msAsqj41HC(graphics, new PointF(1090f, 330f), 430f, _registrationValid);
					LauncherDrawingTheme.XabsB8if5Z(graphics, jIckz8M10C, 206f, _registrationValid);
					if (_registrationValid)
					{
						LauncherDrawingTheme.OuPsvHIq14(graphics, new PointF(784f, 470f), 250f, 120f);
					}
				}
				else
				{
					float num = Math.Max(1080f / (float)Gl1pQqy2rD.Width, 680f / (float)Gl1pQqy2rD.Height);
					float num2 = (float)Gl1pQqy2rD.Width * num;
					float num3 = (float)Gl1pQqy2rD.Height * num;
					graphics.DrawImage(Gl1pQqy2rD, new RectangleF((1080f - num2) / 2f, (680f - num3) / 2f, num2, num3));
				}
			}
			vcapRwPygC = bitmap;
			yIup1npdX9 = _registrationValid;
			ACgpfGoc5P++;
			return bitmap;
		}
		return vcapRwPygC;
	}

	private Bitmap? jnv9Q8UH9o()
	{
		if (ClientSkinPalette.HasSkin || ASLpNRxjmW != null || exHp2nWW5Z != null)
		{
			return null;
		}
		return LauncherDrawingTheme.bdDsW5GmCq(nE39RWJVa2(), ACgpfGoc5P);
	}

	private void WUP9NTntaD(Graphics P_0)
	{
		if (ClientSkinPalette.IsKobe)
		{
			KobeThemeArtwork.DrawBanner(P_0, new Rectangle((int)jIckz8M10C.X - 220, 244, 440, 112));
			LauncherDrawingTheme.TO0sFCaAyX(P_0, ClientBrand.Name, LauncherDrawingTheme.piSscO7GGc(34f), ClientSkinPalette.Text, new RectangleF(jIckz8M10C.X - 220, 176, 440, 60));
			LauncherDrawingTheme.TO0sFCaAyX(P_0, "热爱 · 专注 · 永不言弃", LauncherDrawingTheme.piSscO7GGc(15f), ClientSkinPalette.Muted, new RectangleF(jIckz8M10C.X - 220, 372, 440, 40));
			return;
		}
		LauncherDrawingTheme.KFusO4bsRt(P_0, new PointF(jIckz8M10C.X, 292f), 200f, 104f, LauncherDrawingTheme.pEUT0NISv2(), 26);
		Font p_ = LauncherDrawingTheme.piSscO7GGc(ClientBrand.Name.Length > 4 ? 52f : 86f);
		float num = LauncherDrawingTheme.NdAs44SqO3(P_0, ClientBrand.Name, p_, 12f);
		float num2 = jIckz8M10C.X - num / 2f + 4f;
		using (LinearGradientBrush p_2 = new LinearGradientBrush(new RectangleF(num2, 214f, 1f, 94f), LauncherDrawingTheme.pSATbrHbhV(), ClientSkinPalette.HasSkin ? LauncherDrawingTheme.pEUT0NISv2() : Color.FromArgb(168, 131, 69), LinearGradientMode.Vertical))
		{
			LauncherDrawingTheme.QBIsxG7b5X(P_0, ClientBrand.Name, p_, p_2, num2, 210f, 12f);
		}
		Font p_3 = LauncherDrawingTheme.piSscO7GGc(15f);
		float num3 = LauncherDrawingTheme.NdAs44SqO3(P_0, "奇门遁甲 · 紫微斗数", p_3, 4.4f);
		LauncherDrawingTheme.KQHsSjt528(P_0, "奇门遁甲 · 紫微斗数", p_3, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.pEUT0NISv2(), 200), jIckz8M10C.X - num3 / 2f, 328f, 4.4f);
		LauncherDrawingTheme.pxOsnoMpgQ(P_0, jIckz8M10C.X - 96f, 358f, 192f, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.pEUT0NISv2(), 64));
		Font p_4 = LauncherDrawingTheme.piSscO7GGc(12.5f);
		float num4 = LauncherDrawingTheme.NdAs44SqO3(P_0, "计数 · 对战 · 本阵点兵 · 回放", p_4, 2.6f);
		LauncherDrawingTheme.KQHsSjt528(P_0, "计数 · 对战 · 本阵点兵 · 回放", p_4, Color.FromArgb(198, 192, 177), jIckz8M10C.X - num4 / 2f, 370f, 2.6f);
		Font p_5 = LauncherDrawingTheme.piSscO7GGc(10.5f);
		float num5 = LauncherDrawingTheme.NdAs44SqO3(P_0, "观 星 台", p_5, 6f);
		LauncherDrawingTheme.KQHsSjt528(P_0, "观 星 台", p_5, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.pEUT0NISv2(), 96), jIckz8M10C.X - num5 / 2f, 568f, 6f);
	}

	internal void ApplyThemeBrand()
	{
		Text = ClientBrand.Name + "（学习版）";
		Icon = ClientBrand.WindowIcon;
	}

	private void DrawLauncherHeader(Graphics graphics)
	{
		graphics.DrawImage(ClientBrand.TitleIcon, new Rectangle(52, 22, 16, 16));
		LauncherDrawingTheme.KQHsSjt528(graphics, ClientBrand.Name, LauncherDrawingTheme.uIwsrX8s8c(10f), LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.tklTgkCdXr(), 225), 78f, 23f, 1.8f);
		LauncherDrawingTheme.KQHsSjt528(graphics, "学习版", LauncherDrawingTheme.uIwsrX8s8c(10f), LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.pEUT0NISv2(), 170), 216f, 23.5f, 1.2f);
		LauncherDrawingTheme.o3lsY17wC4(graphics, RegistrationBadgeBounds, 12f, 0, null, jnv9Q8UH9o());
		bool registered = _registrationValid;
		bool failed = _registrationFailed;
		bool themed = ClientSkinPalette.HasSkin;
		string statusText;
		Color indicatorColor;
		Color textColor;
		if (failed)
		{
			statusText = "登记失败";
			indicatorColor = LauncherDrawingTheme.XcLTotdgjL;
			textColor = themed ? LauncherDrawingTheme.cGJTPshNmw() : Color.FromArgb(232, 156, 134);
		}
		else if (registered)
		{
			statusText = "已登记";
			indicatorColor = LauncherDrawingTheme.xvmTMOYJNN;
			textColor = themed ? LauncherDrawingTheme.VPQTulljrr() : Color.FromArgb(207, 232, 220);
		}
		else
		{
			statusText = "待登记";
			indicatorColor = LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.u3jsAEsLPA(), 220);
			textColor = themed ? ClientSkinPalette.Muted : LauncherDrawingTheme.OgassWGul9();
		}
		using var indicator = new SolidBrush(indicatorColor);
		graphics.FillEllipse(indicator, RegistrationBadgeBounds.X + 14f, RegistrationBadgeBounds.Y + 11.5f, 5f, 5f);
		LauncherDrawingTheme.cAoseO7Jgf(graphics, statusText, LauncherDrawingTheme.uIwsrX8s8c(11f), textColor, RegistrationBadgeBounds.X + 26f, RegistrationBadgeBounds.Y + 7f, 1.2f);
		LauncherDrawingTheme.cAoseO7Jgf(graphics, "v" + _clientVersion, LauncherDrawingTheme.d6Ls5EiKVm(9.5f), LauncherDrawingTheme.u3jsAEsLPA(), RegistrationBadgeBounds.Right - 46f, RegistrationBadgeBounds.Y + 8.5f, 0.4f);
		DrawWindowButton(graphics, MinimizeButtonBounds, 1, isCloseButton: false);
		DrawWindowButton(graphics, CloseButtonBounds, 3, isCloseButton: true);
	}

	private void DrawWindowButton(Graphics graphics, RectangleF bounds, int buttonIndex, bool isCloseButton)
	{
		bool hovered = vpkpzOPgbr == buttonIndex;
		if (hovered)
		{
			using SolidBrush brush = new SolidBrush(isCloseButton ? LauncherDrawingTheme.ublT6DtwGd : Color.FromArgb(36, 255, 255, 255));
			using GraphicsPath path = LauncherDrawingTheme.AGjsJcoASl(bounds, 6f);
			graphics.FillPath(brush, path);
		}
		Color color = (hovered ? Color.White : LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.tklTgkCdXr(), 190));
		using Pen pen = new Pen(color, 1.2f);
		float centerX = bounds.X + bounds.Width / 2f;
		float centerY = bounds.Y + bounds.Height / 2f;
		if (!isCloseButton)
		{
			graphics.DrawLine(pen, centerX - 5f, centerY + 1f, centerX + 5f, centerY + 1f);
			return;
		}
		graphics.DrawLine(pen, centerX - 4.5f, centerY - 4.5f, centerX + 4.5f, centerY + 4.5f);
		graphics.DrawLine(pen, centerX + 4.5f, centerY - 4.5f, centerX - 4.5f, centerY + 4.5f);
	}

	private void JPw9kP8Go0(Graphics P_0)
	{
		Bitmap frost = jnv9Q8UH9o();
		LauncherDrawingTheme.o3lsY17wC4(P_0, uKlpbZvfjE, 14f, 0, _registrationFailed ? new Color?(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.XcLTotdgjL, 120)) : ((Color?)null), frost);
		LauncherDrawingTheme.HG3sabVOhe(P_0, uKlpbZvfjE, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 76));
		LauncherDrawingTheme.gZgsVbSJ4B(P_0, RectangleF.Inflate(uKlpbZvfjE, -6f, -6f), LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 110), 14f, 0f);
		using (Pen pen = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 150), 1.1f))
		{
			P_0.DrawEllipse(pen, uKlpbZvfjE.X + 14f, uKlpbZvfjE.Y + 15f, 8f, 8f);
			P_0.DrawLine(pen, uKlpbZvfjE.X + 22f, uKlpbZvfjE.Y + 19f, uKlpbZvfjE.X + 27f, uKlpbZvfjE.Y + 19f);
		}
		LauncherDrawingTheme.cAoseO7Jgf(P_0, "Q Q 登 记", LauncherDrawingTheme.uIwsrX8s8c(10f), LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 205), uKlpbZvfjE.X + 34f, uKlpbZvfjE.Y + 19f, 1.6f);
		object obj = (_registrationFailed ? "登记失败" : ((!_registrationValid) ? ((!string.IsNullOrWhiteSpace(MimiIdentity.Qq)) ? "正在登记 QQ…" : "启动游戏后自动识别") : "已自动登记"));
		string p_ = (string)obj;
		Font p_2 = LauncherDrawingTheme.uIwsrX8s8c(10f);
		float num = LauncherDrawingTheme.NdAs44SqO3(P_0, p_, p_2, 0.8f);
		Color p_3 = (ClientSkinPalette.HasSkin ? (_registrationFailed ? LauncherDrawingTheme.cGJTPshNmw() : (_registrationValid ? LauncherDrawingTheme.VPQTulljrr() : ClientSkinPalette.Muted)) : (_registrationFailed ? Color.FromArgb(232, 156, 134) : (_registrationValid ? Color.FromArgb(157, 202, 180) : LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OgassWGul9(), 200))));
		LauncherDrawingTheme.cAoseO7Jgf(P_0, p_, p_2, p_3, wllpcNa39A.X - 12f - num, uKlpbZvfjE.Y + 19f, 0.8f);
		RectangleF cLwpu3ed = CLwpu3ed35;
		using (GraphicsPath path = LauncherDrawingTheme.AGjsJcoASl(cLwpu3ed, 12f))
		{
			using LinearGradientBrush brush = new LinearGradientBrush(cLwpu3ed, Color.FromArgb(34, 238, 222, 190), Color.FromArgb(10, 238, 222, 190), 90f);
			P_0.FillPath(brush, path);
		}
		using (Pen pen2 = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 120), 1f))
		{
			using GraphicsPath path2 = LauncherDrawingTheme.AGjsJcoASl(RectangleF.Inflate(cLwpu3ed, -0.5f, -0.5f), 12f);
			P_0.DrawPath(pen2, path2);
		}
		float num2 = cLwpu3ed.X + 26f;
		float num3 = cLwpu3ed.Y + 30f;
		float num4 = 26f;
		using (Pen pen3 = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 190), 1.6f))
		{
			P_0.DrawEllipse(pen3, num2, num3, num4, num4);
			P_0.DrawArc(pen3, num2 + 7f, num3 + 7f, num4 - 14f, num4 - 14f, 40f, 280f);
			using SolidBrush brush2 = new SolidBrush(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 190));
			P_0.FillEllipse(brush2, num2 + 11f, num3 + 8f, 4f, 4f);
		}
		LauncherDrawingTheme.cAoseO7Jgf(P_0, "自 动 登 记", LauncherDrawingTheme.uIwsrX8s8c(15f), LauncherDrawingTheme.zwYsklbTWh(), cLwpu3ed.X + 74f, cLwpu3ed.Y + 20f, 2f);
		LauncherDrawingTheme.cAoseO7Jgf(P_0, _registrationValid ? "已识别游戏 QQ，无需扫码" : (string.IsNullOrWhiteSpace(MimiIdentity.Qq) ? "打开游戏后识别登录 QQ，自动登记" : "正在识别 QQ，请稍候…"), LauncherDrawingTheme.uIwsrX8s8c(9.5f), LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OgassWGul9(), 190), cLwpu3ed.X + 76f, cLwpu3ed.Y + 48f, 0.8f);
		VT09ssx9YW(P_0);
	}

	private void yO29pCSRJj(Graphics P_0)
	{
		RectangleF rectangleF = eEDpPgN0KS;
		using (SolidBrush brush = new SolidBrush(Color.FromArgb(90, 0, 0, 0)))
		{
			using GraphicsPath path = LauncherDrawingTheme.AGjsJcoASl(rectangleF, 8f);
			P_0.FillPath(brush, path);
		}
		using (Pen pen = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 90), 1f))
		{
			using GraphicsPath path2 = LauncherDrawingTheme.AGjsJcoASl(RectangleF.Inflate(rectangleF, -0.5f, -0.5f), 8f);
			P_0.DrawPath(pen, path2);
		}
		if (cjDpYcC1SG.Length == 0)
		{
			return;
		}
		Font p_ = LauncherDrawingTheme.d6Ls5EiKVm(15f);
		Random random = new Random(cjDpYcC1SG.GetHashCode());
		float num = Math.Clamp((rectangleF.Width - 40f) / 4f, 22f, 34f);
		float num2 = rectangleF.X + (rectangleF.Width - num * 4f) / 2f + 6f;
		float dy = rectangleF.Y + rectangleF.Height / 2f;
		string text = cjDpYcC1SG;
		foreach (char c in text)
		{
			GraphicsState gstate = P_0.Save();
			P_0.TranslateTransform(num2, dy);
			P_0.RotateTransform(random.Next(-14, 15));
			LauncherDrawingTheme.cAoseO7Jgf(P_0, c.ToString(), p_, LauncherDrawingTheme.OZ3sQW3yRZ(), -5f, -10f, 0.6f);
			P_0.Restore(gstate);
			num2 += num;
		}
		using Pen pen2 = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 55), 1f);
		P_0.DrawLine(pen2, rectangleF.X + 8f, rectangleF.Y + 9f, rectangleF.Right - 8f, rectangleF.Bottom - 8f);
		P_0.DrawLine(pen2, rectangleF.X + 10f, rectangleF.Bottom - 9f, rectangleF.Right - 10f, rectangleF.Y + 8f);
	}

	private void VT09ssx9YW(Graphics P_0)
	{
		bool flag = vpkpzOPgbr == 13;
		Font p_ = LauncherDrawingTheme.uIwsrX8s8c(10f);
		string p_2 = (Gf0peV1oKP ? "载入中…" : "更新说明 ›");
		float num = LauncherDrawingTheme.NdAs44SqO3(P_0, p_2, p_, 0.6f);
		LauncherDrawingTheme.cAoseO7Jgf(P_0, p_2, p_, flag ? LauncherDrawingTheme.OZ3sQW3yRZ() : LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 195), EWgpGW3D3R.Right - num, EWgpGW3D3R.Y + 3f, 0.6f);
		using Pen pen = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), flag ? 170 : 80), 1f);
		P_0.DrawLine(pen, EWgpGW3D3R.Right - num, EWgpGW3D3R.Y + 19f, EWgpGW3D3R.Right, EWgpGW3D3R.Y + 19f);
	}

	private void Ome9TKYNIr()
	{
		char[] array = new char[4];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = "23456789ABCDEFGHJKLMNPQRSTUVWXYZ"[Random.Shared.Next("23456789ABCDEFGHJKLMNPQRSTUVWXYZ".Length)];
		}
		cjDpYcC1SG = new string(array);
		oMVpdRCLkh.Q4byix3jB2U("");
		Invalidate();
	}

	private void PromptRequiredUpgrade()
	{
		if (base.IsDisposed || base.Disposing)
		{
			return;
		}
		try
		{
			using RequiredUpdateForm requiredUpdateForm = new RequiredUpdateForm(_clientVersion, LyBp3ADZWR, QKDpVk0FmL);
			UiScaleManager.GSPyFdn57jA(requiredUpdateForm, qQupl6gDLs);
			requiredUpdateForm.ShowDialog(this);
		}
		catch (Exception exception)
		{
			ExceptionDiagnostics.mnOgxveYiC5(exception, "launcher_update_required", P_2: false);
			string text = ((QKDpVk0FmL.Length > 0) ? QKDpVk0FmL : AutoUpdate.FallbackManualUrl());
			try
			{
				ThemedMessageBox.KxVDa71I1h(this, "奶龙版本过低，无法使用。\n\n当前版本：" + _clientVersion + "\n最低版本：" + LyBp3ADZWR + "\n\n请手动下载新版本后重新打开：\n" + text, ClientBrand.Name + " · 需要更新", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
			}
			catch
			{
			}
		}
		Environment.Exit(0);
	}

	[AsyncStateMachine(typeof(ShowUpdatePromptAsyncStateMachine))]
	private Task ShowUpdatePromptAsync()
	{
		ShowUpdatePromptAsyncStateMachine stateMachine = default(ShowUpdatePromptAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(RunAutoUpdateAsyncStateMachine))]
	private Task b159fH6mdP(string P_0, string P_1)
	{
		RunAutoUpdateAsyncStateMachine stateMachine = default(RunAutoUpdateAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine.version = P_0;
		stateMachine.notes = P_1;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private static string Joo9zk195s(long P_0)
	{
		if (P_0 < 1048576)
		{
			return ((double)P_0 / 1024.0).ToString("0") + " KB";
		}
		return ((double)P_0 / 1048576.0).ToString("0.0") + " MB";
	}

	[AsyncStateMachine(typeof(ShowNotesAsyncStateMachine))]
	private Task RVhkbD7sbM()
	{
		ShowNotesAsyncStateMachine stateMachine = default(ShowNotesAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void C8mkyXG4CC(Graphics P_0)
	{
		LauncherDrawingTheme.o3lsY17wC4(P_0, M1JpHy7SsB, 14f, 0, null, jnv9Q8UH9o());
		LauncherDrawingTheme.HG3sabVOhe(P_0, M1JpHy7SsB, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 60));
		LauncherDrawingTheme.gZgsVbSJ4B(P_0, RectangleF.Inflate(M1JpHy7SsB, -6f, -6f), LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 88), 12f, 0f);
		bool flag = _registrationValid;
		f6AkuHfHD4(P_0, M1JpHy7SsB.X + 12f, M1JpHy7SsB.Y + 22f);
		yqakHfQOJP(P_0, M1JpHy7SsB.X + 24f, M1JpHy7SsB.Y + 22f, "到期日", flag ? aijpIZHtlM.ToString("yyyy-MM-dd") : "—", P_5: false);
		bpQkgCDbyB(P_0, M1JpHy7SsB.X + 165f, M1JpHy7SsB.Y + 22f, 62f);
		KhykKl6qoU(P_0, M1JpHy7SsB.X + 177f, M1JpHy7SsB.Y + 22f);
		yqakHfQOJP(P_0, M1JpHy7SsB.X + 189f, M1JpHy7SsB.Y + 22f, "剩余", flag ? (eV6pWytYTO + " 天") : "—", flag && eV6pWytYTO <= 7);
		bpQkgCDbyB(P_0, M1JpHy7SsB.X + 318f, M1JpHy7SsB.Y + 22f, 62f);
		k36kPIsyoM(P_0, M1JpHy7SsB.X + 330f, M1JpHy7SsB.Y + 22f);
		yqakHfQOJP(P_0, M1JpHy7SsB.X + 342f, M1JpHy7SsB.Y + 22f, "设备", F6XpqsVSt5, P_5: false);
	}

	private void bpQkgCDbyB(Graphics P_0, float P_1, float P_2, float P_3)
	{
		LauncherDrawingTheme.xkIs3epUj5(P_0, P_1, P_2 + 4f, P_3, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 40));
	}

	private void yqakHfQOJP(Graphics P_0, float P_1, float P_2, string P_3, string P_4, bool P_5)
	{
		LauncherDrawingTheme.cAoseO7Jgf(P_0, P_3, LauncherDrawingTheme.uIwsrX8s8c(10f), ClientSkinPalette.HasSkin ? ClientSkinPalette.Muted : Color.FromArgb(194, 203, 216), P_1, P_2, 1.4f);
		LauncherDrawingTheme.cAoseO7Jgf(P_0, P_4, LauncherDrawingTheme.d6Ls5EiKVm(12.5f), (!P_5) ? LauncherDrawingTheme.zwYsklbTWh() : (ClientSkinPalette.HasSkin ? LauncherDrawingTheme.cGJTPshNmw() : Color.FromArgb(226, 140, 116)), P_1, P_2 + 20f, 0.4f);
	}

	private void m1qk0J1Lji(Graphics P_0)
	{
		RectangleF m7Lp0EF3O = M7Lp0EF3O4;
		bool flag = vpkpzOPgbr == 10;
		if (!ClientSkinPalette.HasSkin)
		{
			Color color = ((!flag) ? Color.FromArgb(179, 64, 47) : Color.FromArgb(199, 74, 56));
			Color color2 = color;
			Color color3 = ((!flag) ? Color.FromArgb(110, 32, 24) : Color.FromArgb(122, 36, 24));
			Color color4 = color3;
			using (LinearGradientBrush brush = new LinearGradientBrush(m7Lp0EF3O, color2, color4, LinearGradientMode.Vertical))
			{
				using GraphicsPath path = LauncherDrawingTheme.AGjsJcoASl(m7Lp0EF3O, 14f);
				P_0.FillPath(brush, path);
			}
			using (LinearGradientBrush brush2 = new LinearGradientBrush(new RectangleF(m7Lp0EF3O.X, m7Lp0EF3O.Y, m7Lp0EF3O.Width, m7Lp0EF3O.Height * 0.42f), Color.FromArgb(26, 255, 236, 200), Color.FromArgb(0, 255, 236, 200), LinearGradientMode.Vertical))
			{
				using GraphicsPath path2 = LauncherDrawingTheme.AGjsJcoASl(new RectangleF(m7Lp0EF3O.X, m7Lp0EF3O.Y, m7Lp0EF3O.Width, m7Lp0EF3O.Height * 0.42f), 14f);
				P_0.FillPath(brush2, path2);
			}
			LauncherDrawingTheme.NtysddYMBp(P_0, m7Lp0EF3O, 14f, 22);
			using (Pen pen = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OZ3sQW3yRZ(), flag ? 190 : 120), 1f))
			{
				using GraphicsPath path3 = LauncherDrawingTheme.AGjsJcoASl(RectangleF.Inflate(m7Lp0EF3O, -0.5f, -0.5f), 14f);
				P_0.DrawPath(pen, path3);
			}
			LauncherDrawingTheme.HG3sabVOhe(P_0, RectangleF.Inflate(m7Lp0EF3O, -8f, -8f), LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OZ3sQW3yRZ(), 55));
			LauncherDrawingTheme.gZgsVbSJ4B(P_0, RectangleF.Inflate(m7Lp0EF3O, -12f, -12f), LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OZ3sQW3yRZ(), 155), 22f, 0f);
			Xs6kGmdSYx(P_0, new PointF(m7Lp0EF3O.X + m7Lp0EF3O.Width / 2f, m7Lp0EF3O.Y + 7f), 4f, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OZ3sQW3yRZ(), 120));
			Xs6kGmdSYx(P_0, new PointF(m7Lp0EF3O.X + m7Lp0EF3O.Width / 2f, m7Lp0EF3O.Bottom - 7f), 4f, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OZ3sQW3yRZ(), 120));
		}
		else
		{
			ClientSkinPalette.DrawSurface(P_0, Rectangle.Round(m7Lp0EF3O), flag ? ClientSkinPalette.Selected : ClientSkinPalette.Panel, 14);
		}
		PointF pointF = new PointF(m7Lp0EF3O.Right - 66f, m7Lp0EF3O.Y + 66f);
		using (Pen pen2 = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OZ3sQW3yRZ(), flag ? 200 : 170), 1f))
		{
			P_0.DrawEllipse(pen2, pointF.X - 30f, pointF.Y - 30f, 60f, 60f);
			P_0.DrawEllipse(pen2, pointF.X - 21f, pointF.Y - 21f, 42f, 42f);
		}
		for (int i = 0; i < 8; i++)
		{
			double num = (double)(i * 45 - 90) * Math.PI / 180.0;
			float num2 = (float)Math.Cos(num);
			float num3 = (float)Math.Sin(num);
			using Pen pen3 = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OZ3sQW3yRZ(), 90), 1f);
			P_0.DrawLine(pen3, pointF.X + num2 * 30f, pointF.Y + num3 * 30f, pointF.X + num2 * 35f, pointF.Y + num3 * 35f);
		}
		using (SolidBrush brush3 = new SolidBrush(LauncherDrawingTheme.OZ3sQW3yRZ()))
		{
			P_0.FillPolygon(brush3, new PointF[3]
			{
				new PointF(pointF.X, pointF.Y - 15f),
				new PointF(pointF.X + 4.2f, pointF.Y),
				new PointF(pointF.X - 4.2f, pointF.Y)
			});
		}
		using (SolidBrush brush4 = new SolidBrush(Color.FromArgb(120, 0, 0, 0)))
		{
			P_0.FillPolygon(brush4, new PointF[3]
			{
				new PointF(pointF.X, pointF.Y + 15f),
				new PointF(pointF.X + 4.2f, pointF.Y),
				new PointF(pointF.X - 4.2f, pointF.Y)
			});
		}
		object obj = ((!enteringGame) ? "启 动" : "启 动 中");
		string p_ = (string)obj;
		LauncherDrawingTheme.cAoseO7Jgf(P_0, p_, LauncherDrawingTheme.piSscO7GGc(38f), LauncherDrawingTheme.zwYsklbTWh(), m7Lp0EF3O.X + 32f, m7Lp0EF3O.Y + 34f, 8f);
		object obj2;
		if (enterWhenReady)
		{
			obj2 = "准备就绪后自动进入游戏…";
		}
		else if (startupVerificationTask == null)
		{
			if (dataLoadingTask != null)
			{
				obj2 = "正在加载游戏资料…";
			}
			else
			{
				obj2 = OEmsyihR0Y;
				if (obj2 == null)
				{
					obj2 = ((!enteringGame) ? ((!_registrationValid) ? "直接启动 · 进游戏后自动登记 QQ" : "ENTER · 进入" + ClientBrand.Name) : "正在打开登录窗口…");
				}
			}
		}
		else
		{
			obj2 = "正在核对群验证…";
		}
		string p_2 = (string)obj2;
		Color color5 = ((!ClientSkinPalette.HasSkin) ? ((!QWTsgGtCNd) ? LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.OZ3sQW3yRZ(), 200) : Color.FromArgb(242, 178, 156)) : (QWTsgGtCNd ? LauncherDrawingTheme.cGJTPshNmw() : ClientSkinPalette.Muted));
		Color p_3 = color5;
		LauncherDrawingTheme.cAoseO7Jgf(P_0, p_2, LauncherDrawingTheme.uIwsrX8s8c(10.5f), p_3, m7Lp0EF3O.X + 35f, m7Lp0EF3O.Y + 98f, 1.1f);
	}

	private void RRUkE1GPT0(Graphics P_0)
	{
		LauncherDrawingTheme.pxOsnoMpgQ(P_0, 42f, 600f, 996f, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.pEUT0NISv2(), 30));
		LauncherDrawingTheme.KQHsSjt528(P_0, ClientBrand.Name + "（学习版）", LauncherDrawingTheme.uIwsrX8s8c(10f), ClientSkinPalette.HasSkin ? LauncherDrawingTheme.tklTgkCdXr() : Color.FromArgb(201, 195, 180), 44f, 612f, 1.2f);
		string p_ = "ENTER 启动   ·   ESC 退出";
		Font p_2 = LauncherDrawingTheme.uIwsrX8s8c(10f);
		LauncherDrawingTheme.NdAs44SqO3(P_0, p_, p_2, 1f);
		LauncherDrawingTheme.KQHsSjt528(P_0, p_, p_2, ClientSkinPalette.HasSkin ? LauncherDrawingTheme.tklTgkCdXr() : Color.FromArgb(194, 202, 212), 300f, 612f, 1f);
		string p_3 = "v" + _clientVersion + " · 学习版";
		Font p_4 = LauncherDrawingTheme.d6Ls5EiKVm(10.5f);
		float num = LauncherDrawingTheme.NdAs44SqO3(P_0, p_3, p_4, 0.4f);
		LauncherDrawingTheme.KQHsSjt528(P_0, p_3, p_4, ClientSkinPalette.HasSkin ? LauncherDrawingTheme.tklTgkCdXr() : Color.FromArgb(210, 204, 188), M7Lp0EF3O4.Right - num, 610f, 0.4f);
	}

	private static void f6AkuHfHD4(Graphics P_0, float P_1, float P_2)
	{
		using Pen pen = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 150), 1f);
		P_0.DrawRectangle(pen, P_1, P_2 + 1f, 9f, 9f);
		P_0.DrawLine(pen, P_1, P_2 + 4f, P_1 + 9f, P_2 + 4f);
		P_0.DrawLine(pen, P_1 + 3f, P_2 - 1f, P_1 + 3f, P_2 + 1f);
		P_0.DrawLine(pen, P_1 + 6f, P_2 - 1f, P_1 + 6f, P_2 + 1f);
	}

	private static void KhykKl6qoU(Graphics P_0, float P_1, float P_2)
	{
		using Pen pen = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 150), 1f);
		P_0.DrawEllipse(pen, P_1, P_2, 10f, 10f);
		P_0.DrawLine(pen, P_1 + 5f, P_2 + 2.5f, P_1 + 5f, P_2 + 5.5f);
		P_0.DrawLine(pen, P_1 + 5f, P_2 + 5.5f, P_1 + 7.5f, P_2 + 6.5f);
	}

	private static void k36kPIsyoM(Graphics P_0, float P_1, float P_2)
	{
		using Pen pen = new Pen(LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.JiIsXClNhl(), 150), 1f);
		P_0.DrawRectangle(pen, P_1, P_2, 10f, 7f);
		P_0.DrawLine(pen, P_1 + 3f, P_2 + 8f, P_1 + 7f, P_2 + 8f);
		P_0.DrawLine(pen, P_1 + 5f, P_2 + 7f, P_1 + 5f, P_2 + 8f);
	}

	private static void Xs6kGmdSYx(Graphics P_0, PointF P_1, float P_2, Color P_3)
	{
		using SolidBrush brush = new SolidBrush(P_3);
		P_0.FillPolygon(brush, new PointF[4]
		{
			new PointF(P_1.X, P_1.Y - P_2),
			new PointF(P_1.X + P_2, P_1.Y),
			new PointF(P_1.X, P_1.Y + P_2),
			new PointF(P_1.X - P_2, P_1.Y)
		});
	}

	private void vvHk6R2b6f(Graphics P_0)
	{
		RectangleF p_ = new RectangleF(18f, 18f, 1044f, 618f);
		RectangleF p_2 = new RectangleF(24f, 24f, 1032f, 606f);
		LauncherDrawingTheme.HG3sabVOhe(P_0, p_, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.pEUT0NISv2(), 82));
		LauncherDrawingTheme.HG3sabVOhe(P_0, new RectangleF(21f, 21f, 1038f, 612f), LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.pEUT0NISv2(), 38));
		LauncherDrawingTheme.HG3sabVOhe(P_0, p_2, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.pEUT0NISv2(), 30));
		LauncherDrawingTheme.gZgsVbSJ4B(P_0, p_, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.pEUT0NISv2(), 160), 30f, 0f);
		LauncherDrawingTheme.gZgsVbSJ4B(P_0, p_2, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.pEUT0NISv2(), 54), 14f, 0f);
		PointF[] array = new PointF[4]
		{
			new PointF(18f, 18f),
			new PointF(1062f, 18f),
			new PointF(18f, 636f),
			new PointF(1062f, 636f)
		};
		foreach (PointF p_3 in array)
		{
			Xs6kGmdSYx(P_0, p_3, 5f, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.pSATbrHbhV(), 150));
		}
		Xs6kGmdSYx(P_0, new PointF(540f, 18f), 4f, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.pEUT0NISv2(), 110));
		Xs6kGmdSYx(P_0, new PointF(540f, 636f), 4f, LauncherDrawingTheme.HwJs8YSXjn(LauncherDrawingTheme.pEUT0NISv2(), 110));
	}

	private PointF cMHko55s1X(Point P_0)
	{
		return new PointF((float)P_0.X / qQupl6gDLs, (float)P_0.Y / qQupl6gDLs);
	}

	private int YW2kM6uBJG(PointF P_0)
	{
		if (MinimizeButtonBounds.Contains(P_0))
		{
			return 1;
		}
		if (CloseButtonBounds.Contains(P_0))
		{
			return 3;
		}
		if (eEDpPgN0KS.Contains(P_0))
		{
			return 12;
		}
		if (!EWgpGW3D3R.Contains(P_0))
		{
			if (licenseKeyInput.k3Hyev7au0S().Length <= 0 || !wllpcNa39A.Contains(P_0))
			{
				if (M7Lp0EF3O4.Contains(P_0))
				{
					return 10;
				}
				return -1;
			}
			return 5;
		}
		return 13;
	}

	protected override void OnMouseMove(MouseEventArgs e)
	{
		PointF p_ = cMHko55s1X(e.Location);
		int num = YW2kM6uBJG(p_);
		if (num != vpkpzOPgbr)
		{
			vpkpzOPgbr = num;
			Invalidate();
		}
		Cursor = ((num != -1) ? Cursors.Hand : ((p_.Y < 64f) ? Cursors.SizeAll : Cursors.Default));
		base.OnMouseMove(e);
	}

	protected override void OnMouseLeave(EventArgs e)
	{
		vpkpzOPgbr = -1;
		Cursor = Cursors.Default;
		Invalidate();
		base.OnMouseLeave(e);
	}

	protected override void OnMouseDown(MouseEventArgs e)
	{
		PointF p_ = cMHko55s1X(e.Location);
		int num = YW2kM6uBJG(p_);
		if (num != -1)
		{
			znRsb097vL = num;
			Invalidate();
			return;
		}
		if (p_.Y < 64f)
		{
			an39L9Uyed();
			uj598xcaYn(base.Handle, 161, 2, IntPtr.Zero);
		}
		base.OnMouseDown(e);
	}

	protected override void OnMouseUp(MouseEventArgs e)
	{
		PointF p_ = cMHko55s1X(e.Location);
		int num = YW2kM6uBJG(p_);
		if (znRsb097vL != -1 && znRsb097vL == num && num != 10)
		{
			iHxkSot0Rw(num);
		}
		else if (znRsb097vL == 10 && num == 10)
		{
			iHxkSot0Rw(num);
		}
		znRsb097vL = -1;
		Invalidate();
		base.OnMouseUp(e);
	}

	protected override void OnKeyDown(KeyEventArgs e)
	{
		if (UiScaleManager.TePyFD86dDu(e.KeyData))
		{
			if (ApplicationStartup.GetConfig().WindowScalePercent != 100)
			{
				ApplicationStartup.GetConfig().WindowScalePercent = 100;
				lCn9marl4F();
				kse9UpA7CJ();
				ApplicationStartup.GetConfig().Save();
			}
			e.SuppressKeyPress = true;
		}
		else if (e.KeyData != (Keys.D | Keys.Control))
		{
			if (e.KeyCode == Keys.Escape)
			{
				Close();
				e.Handled = true;
			}
			else if (e.KeyCode != Keys.Return)
			{
				base.OnKeyDown(e);
			}
			else
			{
				BeginEnterGame();
				e.Handled = true;
				e.SuppressKeyPress = true;
			}
		}
		else
		{
			ykOpL3kIHS.PerformClick();
			e.Handled = true;
			e.SuppressKeyPress = true;
		}
	}

	private void iHxkSot0Rw(int P_0)
	{
		switch (P_0)
		{
		case 5:
			sJbsHMhMAI = !sJbsHMhMAI;
			licenseKeyInput.a3myehuluMF(!sJbsHMhMAI);
			NsT9wQubsH();
			break;
		case 13:
			RVhkbD7sbM();
			break;
		case 3:
			Close();
			break;
		case 12:
			Ome9TKYNIr();
			break;
		case 6:
		case 7:
		case 8:
		case 9:
		case 11:
			break;
		case 1:
			base.WindowState = FormWindowState.Minimized;
			break;
		case 2:
			AbQkYVUIf6("启动器为固定尺寸 1080×680");
			break;
		case 10:
			BeginEnterGame();
			break;
		case 4:
			tqPkrsE1jc();
			break;
		}
	}

	[AsyncStateMachine(typeof(BeginAutoRegisterStateMachine))]
	private void BeginAutomaticRegistration()
	{
		BeginAutoRegisterStateMachine stateMachine = default(BeginAutoRegisterStateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	private void lwOkcrRXmF(ServerLicenseResult P_0)
	{
		ServerLicenseState state = P_0.State;
		if (state == null)
		{
			_registrationValid = false;
			_registrationFailed = true;
			f1DpjJQVIc = VEWkOJmpN3(P_0.Reason, P_0.Message);
			AbQkYVUIf6(f1DpjJQVIc, P_1: true);
			NsT9wQubsH();
			return;
		}
		_registrationValid = true;
		_registrationFailed = false;
		aijpIZHtlM = state.LicenseExpiresAt.LocalDateTime;
		eV6pWytYTO = Math.Max(1, (int)Math.Ceiling((aijpIZHtlM - DateTime.Now).TotalDays));
		F6XpqsVSt5 = "QQ " + MimiIdentity.Qq + "（试玩）";
		licenseKeyInput.xncyeV7ulmM("");
		AbQkYVUIf6($"授权成功，{eV6pWytYTO} 天内可用（QQ {MimiIdentity.Qq}）");
		IReadOnlyList<ServerNotice> readOnlyList = MimiServerLicense.TakeNewNotices();
		if (readOnlyList.Count > 0)
		{
			ohYk8d4Fs6(readOnlyList);
		}
		NsT9wQubsH();
		Invalidate();
	}

	private void tqPkrsE1jc()
	{
		if (wnspZBYaKj)
		{
			return;
		}
		if ((!MimiServerLicense.Enabled || !string.IsNullOrWhiteSpace(licenseKeyInput.k3Hyev7au0S())) && !MimiLicense.IsWellFormed(licenseKeyInput.k3Hyev7au0S()))
		{
			AbQkYVUIf6("卡密格式：16 位字母或数字（内测可直接留空，填 QQ 即可）", P_1: true);
			licenseKeyInput.Focus();
			return;
		}
		int length = ko8pJWTnNA.Ni5yiSLcCva().Length;
		if ((length < 5 || length > 12) ? true : false)
		{
			AbQkYVUIf6("请先填 QQ 号（授权绑定用）", P_1: true);
			ko8pJWTnNA.Focus();
		}
		else if (cjDpYcC1SG.Length == 0 || !string.Equals(oMVpdRCLkh.Ni5yiSLcCva(), cjDpYcC1SG, StringComparison.OrdinalIgnoreCase))
		{
			AbQkYVUIf6("验证码不对，已换一张", P_1: true);
			Ome9TKYNIr();
			oMVpdRCLkh.Focus();
		}
		else
		{
			MimiIdentity.SetQq(ko8pJWTnNA.Ni5yiSLcCva());
			wnspZBYaKj = true;
			NXUpUobior = 0;
			V9NpFPldHa.Start();
			NsT9wQubsH();
		}
	}

	private void NGLk5IEHMS()
	{
		NXUpUobior++;
		if (NXUpUobior < 6)
		{
			Invalidate();
			return;
		}
		V9NpFPldHa.Stop();
		if (!MimiServerLicense.Enabled)
		{
			try
			{
				CYUp79nDbh = MimiLicense.Activate(licenseKeyInput.k3Hyev7au0S());
				_registrationValid = CYUp79nDbh.IsValid;
				aijpIZHtlM = CYUp79nDbh.Expires;
				eV6pWytYTO = CYUp79nDbh.DaysLeft;
				F6XpqsVSt5 = "已绑定";
				licenseKeyInput.xncyeV7ulmM(CYUp79nDbh.Key);
				_registrationFailed = false;
				AbQkYVUIf6($"验证成功，已授权 {30} 天");
			}
			catch (Exception ex)
			{
				_registrationValid = false;
				_registrationFailed = true;
				f1DpjJQVIc = ((ex is ArgumentException) ? "卡密格式应为 16 位字母或数字" : "卡密无效，请核对后重试");
				AbQkYVUIf6(f1DpjJQVIc, P_1: true);
			}
			wnspZBYaKj = false;
			NsT9wQubsH();
		}
		else
		{
			EDjkLxGap0();
		}
	}

	[AsyncStateMachine(typeof(VerifyWithServerAsyncStateMachine))]
	private Task EDjkLxGap0()
	{
		VerifyWithServerAsyncStateMachine stateMachine = default(VerifyWithServerAsyncStateMachine);
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	private void ohYk8d4Fs6(IReadOnlyList<ServerNotice> P_0)
	{
		CallbackScope180_0 CS_0024_003C_003E8__locals5 = new CallbackScope180_0();
		CS_0024_003C_003E8__locals5.rn90rnbq0k6 = this;
		CS_0024_003C_003E8__locals5.B3r0raoP13d = P_0;
		if (base.IsDisposed || !base.IsHandleCreated)
		{
			return;
		}
		if (base.InvokeRequired)
		{
			BeginInvoke(delegate
			{
				CS_0024_003C_003E8__locals5.rn90rnbq0k6.ohYk8d4Fs6(CS_0024_003C_003E8__locals5.B3r0raoP13d);
			});
			return;
		}
		ServerNotice serverNotice = CS_0024_003C_003E8__locals5.B3r0raoP13d.FirstOrDefault();
		if ((object)serverNotice != null)
		{
			string text = ((serverNotice.Severity == "critical") ? "【重要】" : (serverNotice.Mandatory ? "【必读】" : ""));
			AbQkYVUIf6(text + serverNotice.Title, serverNotice.Severity != "info");
		}
	}

	private static string VEWkOJmpN3(string P_0, string P_1)
	{
		string result;
		if (P_0 != null)
		{
			switch (P_0.Length)
			{
			case 17:
				break;
			case 7:
				goto IL_0098;
			case 11:
				goto IL_00c4;
			case 14:
				goto IL_014c;
			case 18:
				goto IL_016f;
			case 15:
				goto IL_0191;
			default:
				goto IL_01b4;
			case 13:
				goto IL_01cb;
			case 16:
				goto IL_01ee;
			}
			if (P_0 == "TOKEN_EPOCH_STALE")
			{
				result = "授权已变更，请重新激活";
				goto IL_00bb;
			}
		}
		goto IL_01b4;
		IL_01b4:
		result = (string.IsNullOrWhiteSpace(P_1) ? "卡密无效，请核对后重试" : P_1);
		goto IL_00bb;
		IL_0098:
		if (!(P_0 == "OFFLINE"))
		{
			goto IL_01b4;
		}
		result = "服务端不可达，请检查网络";
		goto IL_00bb;
		IL_00bb:
		return result;
		IL_014c:
		if (P_0 == "CLIENT_TOO_OLD")
		{
			result = "请更新客户端后再登录";
			goto IL_00bb;
		}
		goto IL_01b4;
		IL_01ee:
		if (!(P_0 == "ACTIVATION_LIMIT"))
		{
			goto IL_01b4;
		}
		result = "该卡密激活次数已用完";
		goto IL_00bb;
		IL_016f:
		if (P_0 == "INVALID_KEY_FORMAT")
		{
			result = "卡密格式应为 16 位字母或数字";
			goto IL_00bb;
		}
		goto IL_01b4;
		IL_01cb:
		if (P_0 == "KEY_NOT_FOUND")
		{
			result = "卡密不存在";
			goto IL_00bb;
		}
		goto IL_01b4;
		IL_00c4:
		char c = P_0[4];
		if (c != 'E')
		{
			if (c != 'K')
			{
				if (c == 'R' && P_0 == "KEY_REVOKED")
				{
					result = "卡密已吊销";
					goto IL_00bb;
				}
			}
			else if (P_0 == "BLACKLISTED")
			{
				result = "该 QQ 已被禁用";
				goto IL_00bb;
			}
		}
		else if (P_0 == "KEY_EXPIRED")
		{
			result = "卡密已过期";
			goto IL_00bb;
		}
		goto IL_01b4;
		IL_0191:
		if (P_0 == "DEVICE_MISMATCH")
		{
			result = "该卡密已绑定其它设备";
			goto IL_00bb;
		}
		goto IL_01b4;
	}

	private void BeginEnterGame()
	{
		if (startupVerificationTask == null && dataLoadingTask == null)
		{
			if (Q6BkJ42cJT())
			{
				PromptRequiredUpgrade();
			}
			else if (!enteringGame)
			{
				bool flag = false;
				enteringGame = true;
				try
				{
					flag = StartupUserNotice.vPDTiy5yBX(this);
				}
				finally
				{
					enteringGame = flag;
					E2ip5gACGc.Checked = StartupUserNotice.S6QTn7Zbow();
				}
				if (flag)
				{
					BUSp85lIAn.Enabled = false;
					UpdateBackgroundAnimation();
					Refresh();
					d9qkdZ17VF();
				}
			}
		}
		else
		{
			enterWhenReady = true;
			Invalidate();
		}
	}

	private bool Q6BkJ42cJT()
	{
		if (MimiServerLicense.Enabled && !MimiServerLicense.IsClientSupported(_clientVersion))
		{
			requiresClientUpgrade = true;
			LyBp3ADZWR = MimiServerLicense.MinClientVersion ?? MimiServerLicense.Load()?.MinClientVersion ?? LyBp3ADZWR;
			QKDpVk0FmL = MimiServerLicense.DownloadHint ?? MimiServerLicense.Load()?.DownloadHint ?? QKDpVk0FmL;
			return true;
		}
		return false;
	}

	private void d9qkdZ17VF()
	{
		if (!Q6BkJ42cJT())
		{
			try
			{
				ApplicationStartup.MainWindowStarted = true;
				ApplicationStartup.ifv6gjersF = true;
				GameForm.ForLogin().Show();
				Close();
				return;
			}
			catch (Exception ex)
			{
				ExceptionDiagnostics.mnOgxveYiC5(ex, "launcher_launch", P_2: false);
				ApplicationStartup.MainWindowStarted = false;
				ApplicationStartup.ifv6gjersF = false;
				enteringGame = false;
				BUSp85lIAn.Enabled = true;
				Show();
				UpdateBackgroundAnimation();
				mCn9qfmS12();
				AbQkYVUIf6("启动失败：" + ex.Message, P_1: true);
				return;
			}
		}
		enteringGame = false;
		BUSp85lIAn.Enabled = true;
		UpdateBackgroundAnimation();
		PromptRequiredUpgrade();
	}

	private void AbQkYVUIf6(string P_0, bool P_1 = false)
	{
		if (P_0.Length > 40)
		{
			P_0 = P_0.Substring(0, 40) + "…";
		}
		OEmsyihR0Y = P_0;
		QWTsgGtCNd = P_1;
		BiOpihcraF.Stop();
		BiOpihcraF.Start();
		Invalidate();
	}

	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			MimiPresence.NoticesReceived -= ohYk8d4Fs6;
			QeppTXDxoI.Stop();
			if (!mmfppqlXcq.IsCancellationRequested)
			{
				mmfppqlXcq.Cancel();
			}
			mmfppqlXcq.Dispose();
			QeppTXDxoI.Dispose();
			qdDpOR6DSu.Dispose();
			VpypAQhTvb.Stop();
			P269lKKf6S(null);
			ASLpNRxjmW?.Dispose();
			Gl1pQqy2rD?.Dispose();
			vcapRwPygC?.Dispose();
			BiOpihcraF.Dispose();
			V9NpFPldHa.Dispose();
			licenseKeyInput.Dispose();
		}
		base.Dispose(disposing);
	}

	static LauncherForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		jIckz8M10C = new PointF(300f, 318f);
		uKlpbZvfjE = new RectangleF(576f, 112f, 460f, 152f);
		jUvpytg6JB = new RectangleF(600f, 166f, 316f, 48f);
		y2upgt8iDu = new RectangleF(928f, 166f, 84f, 48f);
		M1JpHy7SsB = new RectangleF(576f, 282f, 460f, 98f);
		M7Lp0EF3O4 = new RectangleF(576f, 398f, 460f, 150f);
		rrWpEgJJ2w = new RectangleF(600f, 166f, 232f, 48f);
		CLwpu3ed35 = new RectangleF(600f, 166f, 412f, 84f);
		yF2pKfewhO = new RectangleF(600f, 222f, 168f, 34f);
		eEDpPgN0KS = new RectangleF(776f, 222f, 236f, 34f);
		EWgpGW3D3R = new RectangleF(744f, 46f, 108f, 22f);
		MinimizeButtonBounds = new RectangleF(996f, 30f, 30f, 30f);
		CloseButtonBounds = new RectangleF(1032f, 30f, 30f, 30f);
		RegistrationBadgeBounds = new RectangleF(842f, 31f, 142f, 28f);
		w8ApSggGsX = new RectangleF(630f, 31f, 94f, 28f);
		WS1pxuTCZH = new RectangleF(524f, 31f, 94f, 28f);
		wllpcNa39A = new RectangleF(972f, 128f, 40f, 22f);
	}

	[CompilerGenerated]
	private void iP3k4SWrMt(object? _, EventArgs P_1)
	{
		if (!StartupUserNotice.YFZTeGxMvL(E2ip5gACGc.Checked))
		{
			E2ip5gACGc.Checked = StartupUserNotice.S6QTn7Zbow();
			AbQkYVUIf6("未能保存用户须知设置", P_1: true);
		}
	}

	[AsyncStateMachine(typeof(ConstructorCallback97_1StateMachine))]
	[CompilerGenerated]
	private void FDqkeKCHCk(object? _, EventArgs P_1)
	{
		ConstructorCallback97_1StateMachine stateMachine = default(ConstructorCallback97_1StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[CompilerGenerated]
	private void K04kibbBZS(object? _, EventArgs P_1)
	{
		qdDpOR6DSu.Show(BUSp85lIAn, new Point(0, BUSp85lIAn.Height));
	}

	[CompilerGenerated]
	private void fd6kFQHQtT(object? _, EventArgs P_1)
	{
		AjD97hQAZS();
	}

	[AsyncStateMachine(typeof(ConstructorCallback97_4StateMachine))]
	[CompilerGenerated]
	private void ILvk7OqBLo(object? _, EventArgs P_1)
	{
		ConstructorCallback97_4StateMachine stateMachine = default(ConstructorCallback97_4StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	[CompilerGenerated]
	private void Oa4knZmNYr(object? _, EventArgs P_1)
	{
		WA69Jm7c6P();
	}

	[CompilerGenerated]
	private void uljkax3PJG(object? _, CancelEventArgs P_1)
	{
		c1UpDhaNXK.Enabled = File.Exists(dVEkQaosHC()) || File.Exists(kHEk2lHfBV()) || File.Exists(RCxkkHYKFA());
	}

	[CompilerGenerated]
	private void Js5k3GehAm(object? _, EventArgs P_1)
	{
		Ifs93goMXU();
	}

	[CompilerGenerated]
	private void TeKkVs0PZO(object? _, EventArgs P_1)
	{
		FcM9vjh4po();
	}

	[CompilerGenerated]
	private void StiklBlcT3(object? _, EventArgs P_1)
	{
		_registrationFailed = false;
		Invalidate();
	}

	[CompilerGenerated]
	private void Jm6kIoK3oR(object? _, EventArgs P_1)
	{
		_registrationFailed = false;
		Invalidate();
	}

	[CompilerGenerated]
	private void L25kWo9Ny9(object? _, EventArgs P_1)
	{
		_registrationFailed = false;
		bool flag = string.Equals(MimiLicense.Normalize(licenseKeyInput.k3Hyev7au0S()), MimiLicense.Normalize(CYUp79nDbh.Key), StringComparison.Ordinal);
		_registrationValid = CYUp79nDbh.IsValid && flag;
		aijpIZHtlM = CYUp79nDbh.Expires;
		eV6pWytYTO = CYUp79nDbh.DaysLeft;
		F6XpqsVSt5 = (_registrationValid ? "已绑定" : "未绑定");
		NsT9wQubsH();
	}

	[CompilerGenerated]
	private void H4BkqFki31(object? _, EventArgs P_1)
	{
		vpkpzOPgbr = -1;
		Invalidate();
	}

	[CompilerGenerated]
	private void SZDkvpygSl(object? _, EventArgs P_1)
	{
		Invalidate();
	}

	[CompilerGenerated]
	private void W2ZkBvprPt(object? _, EventArgs P_1)
	{
		Invalidate();
	}

	[CompilerGenerated]
	private void d4xkjTCDYw(object? _, EventArgs P_1)
	{
		BiOpihcraF.Stop();
		OEmsyihR0Y = null;
		QWTsgGtCNd = false;
		Invalidate();
	}

	[CompilerGenerated]
	private void VgjkZmKgiP(object? _, EventArgs P_1)
	{
		NGLk5IEHMS();
	}


	[CompilerGenerated]
	private Rectangle xHdkmMBYqD(RectangleF P_0)
	{
		return new Rectangle((int)Math.Round(P_0.X * qQupl6gDLs), (int)Math.Round(P_0.Y * qQupl6gDLs), (int)Math.Round(P_0.Width * qQupl6gDLs), (int)Math.Round(P_0.Height * qQupl6gDLs));
	}

	private void QueueLoginAfterVerificationFailure()
	{
		if (loginFallbackPending || loginFallbackAttempted || !_registrationFailed || _registrationValid || wnspZBYaKj || enteringGame || base.IsDisposed || base.Disposing || !base.IsHandleCreated)
		{
			return;
		}
		loginFallbackPending = true;
		try
		{
			BeginInvoke(OpenLoginAfterVerificationFailure);
		}
		catch (InvalidOperationException)
		{
			loginFallbackPending = false;
		}
	}

	private void OpenLoginAfterVerificationFailure()
	{
		loginFallbackPending = false;
		if (!loginFallbackAttempted && _registrationFailed && !_registrationValid && !wnspZBYaKj && !enteringGame && !base.IsDisposed && !base.Disposing && base.IsHandleCreated)
		{
			loginFallbackAttempted = true;
			enteringGame = true;
			d9qkdZ17VF();
		}
	}
}
