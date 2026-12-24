using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Controls;
using MxClient.UI.Wallpaper;

namespace MxClient.UI.Recovered;

internal sealed class WallpaperPickerForm : ClientSurfaceForm
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct ConstructorCallback8_4StateMachine : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public WallpaperPickerForm _003C_003E4__this;

		private TaskAwaiter<List<WallpaperProject>> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			WallpaperPickerForm wallpaperPickerForm = _003C_003E4__this;
			try
			{
				TaskAwaiter<List<WallpaperProject>> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<List<WallpaperProject>>);
					_003C_003E1__state = -1;
				}
				else
				{
					Func<List<WallpaperProject>> function = WallpaperProjectStore.Sc11uaktvh;
					awaiter = Task.Run(function).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						_003C_003E1__state = 0;
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
				}
				List<WallpaperProject> result = awaiter.GetResult();
				if (!wallpaperPickerForm.IsDisposed)
				{
					wallpaperPickerForm.EnO1i53n90.Items.AddRange(result.Cast<object>().ToArray());
					if (wallpaperPickerForm.EnO1i53n90.Items.Count != 0)
					{
						if ((object)wallpaperPickerForm.Selection == null)
						{
							wallpaperPickerForm.EnO1i53n90.SelectedIndex = 0;
						}
					}
					else
					{
						wallpaperPickerForm.oqg173HtVX.Text = "未找到本机壁纸。可以手动打开壁纸目录下的 project.json。";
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

		static ConstructorCallback8_4StateMachine()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private static class CachedMethodGroupDelegates
	{

		static CachedMethodGroupDelegates()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly ListBox EnO1i53n90;

	private readonly Panel Mx51FMqEQe;

	private readonly Label oqg173HtVX;

	private readonly Button frV1nR3INl;

	private readonly Timer eYa1aLbiFK;

	private AnimatedWallpaperImage? If413lhn9N;

	public WallpaperProject? Selection => EnO1i53n90.SelectedItem as WallpaperProject;

	public WallpaperPickerForm()
	{
		EnO1i53n90 = new ListBox
		{
			Dock = DockStyle.Fill,
			IntegralHeight = false
		};
		Mx51FMqEQe = new Panel
		{
			Dock = DockStyle.Fill,
			BackColor = Color.FromArgb(25, 28, 36)
		};
		oqg173HtVX = new Label
		{
			Dock = DockStyle.Fill,
			AutoEllipsis = true,
			TextAlign = ContentAlignment.MiddleLeft
		};
		frV1nR3INl = new Button
		{
			Text = "应用",
			DialogResult = DialogResult.OK,
			AutoSize = true,
			Enabled = false
		};
		eYa1aLbiFK = new Timer();
		Text = "选择 Wallpaper Engine 壁纸";
		base.StartPosition = FormStartPosition.CenterParent;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.ShowInTaskbar = false;
		base.AutoScaleMode = AutoScaleMode.None;
		base.ClientSize = new Size(640, 355);
		Button button = new Button
		{
			Text = "手动选择项目…",
			AutoSize = true
		};
		Button button2 = new Button
		{
			Text = "取消",
			DialogResult = DialogResult.Cancel,
			AutoSize = true
		};
		BufferedFlowLayoutPanel bufferedFlowLayoutPanel = new BufferedFlowLayoutPanel
		{
			Dock = DockStyle.Fill,
			AutoSize = true,
			FlowDirection = FlowDirection.RightToLeft
		};
		bufferedFlowLayoutPanel.Controls.AddRange(new Control[3] { button2, frV1nR3INl, button });
		BufferedTableLayoutPanel bufferedTableLayoutPanel = new BufferedTableLayoutPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(10),
			ColumnCount = 2,
			RowCount = 3
		};
		bufferedTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42f));
		bufferedTableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58f));
		bufferedTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		bufferedTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 36f));
		bufferedTableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		bufferedTableLayoutPanel.Controls.Add(EnO1i53n90, 0, 0);
		bufferedTableLayoutPanel.Controls.Add(Mx51FMqEQe, 1, 0);
		bufferedTableLayoutPanel.Controls.Add(oqg173HtVX, 0, 1);
		bufferedTableLayoutPanel.Controls.Add(bufferedFlowLayoutPanel, 0, 2);
		bufferedTableLayoutPanel.SetColumnSpan(oqg173HtVX, 2);
		bufferedTableLayoutPanel.SetColumnSpan(bufferedFlowLayoutPanel, 2);
		base.Controls.Add(bufferedTableLayoutPanel);
		base.AcceptButton = frV1nR3INl;
		base.CancelButton = button2;
		oqg173HtVX.Text = "正在查找本机壁纸…";
		EnO1i53n90.SelectedIndexChanged += delegate
		{
			qqx18ZlPD6();
		};
		Mx51FMqEQe.Paint += delegate(object? _, PaintEventArgs P_1)
		{
			try
			{
				If413lhn9N?.usxAOgDQ07(P_1.Graphics, Mx51FMqEQe.Width, Mx51FMqEQe.Height);
			}
			catch (Exception ex) when (((Func<bool>)delegate
			{
				// Could not convert BlockContainer to single expression
				Exception obj = ex;
				return ((Func<bool>)delegate
				{
					Exception ex2 = obj;
					return ex2 != null && LauncherForm.Wd19d4Q7t4(ex2);
				})();
			}).Invoke())
			{
				orv1Oft4md();
			}
		};
		eYa1aLbiFK.Tick += delegate
		{
			if (If413lhn9N == null)
			{
				return;
			}
			try
			{
				If413lhn9N.pIiA8cBBik();
				eYa1aLbiFK.Interval = If413lhn9N.UPSAY4nduQ();
				Mx51FMqEQe.Invalidate();
			}
			catch (Exception p_) when (LauncherForm.Wd19d4Q7t4(p_))
			{
				orv1Oft4md();
			}
		};
		button.Click += delegate
		{
			bwW1LNKv8G();
		};
		base.Shown += [AsyncStateMachine(typeof(ConstructorCallback8_4StateMachine))] (object? _, EventArgs P_1) =>
		{
			ConstructorCallback8_4StateMachine stateMachine = default(ConstructorCallback8_4StateMachine);
			stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
			stateMachine._003C_003E4__this = this;
			stateMachine._003C_003E1__state = -1;
			stateMachine._003C_003Et__builder.Start(ref stateMachine);
		};
	}

	private void bwW1LNKv8G()
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Title = "选择 Wallpaper Engine 项目或视频",
			Filter = "Wallpaper Engine 项目 (project.json)|project.json|本地视频 (*.mp4)|*.mp4",
			CheckFileExists = true,
			RestoreDirectory = true
		};
		if (openFileDialog.ShowDialog(this) == DialogResult.OK)
		{
			WallpaperProject wallpaperProject = (string.Equals(Path.GetExtension(openFileDialog.FileName), ".mp4", StringComparison.OrdinalIgnoreCase) ? new WallpaperProject(Path.GetFileNameWithoutExtension(openFileDialog.FileName), "视频", null, openFileDialog.FileName) : WallpaperProjectStore.hdN1KE7A4F(openFileDialog.FileName));
			if ((object)wallpaperProject != null)
			{
				int num = EnO1i53n90.Items.IndexOf(wallpaperProject);
				EnO1i53n90.SelectedIndex = ((num >= 0) ? num : EnO1i53n90.Items.Add(wallpaperProject));
			}
			else
			{
				oqg173HtVX.Text = "这个项目没有可用的预览图或 MP4 视频。";
			}
		}
	}

	private void qqx18ZlPD6()
	{
		orv1Oft4md();
		WallpaperProject selection = Selection;
		string text = selection?.Preview;
		if (text != null)
		{
			try
			{
				If413lhn9N = AnimatedWallpaperImage.S1HAroHLfW(text);
			}
			catch (Exception p_) when (LauncherForm.Wd19d4Q7t4(p_))
			{
			}
		}
		AnimatedWallpaperImage if413lhn9N = If413lhn9N;
		if (if413lhn9N != null && if413lhn9N.ixxAJVgJLT())
		{
			eYa1aLbiFK.Interval = If413lhn9N.UPSAY4nduQ();
			eYa1aLbiFK.Start();
		}
		Mx51FMqEQe.Invalidate();
		frV1nR3INl.Enabled = If413lhn9N != null || selection?.Video != null;
		oqg173HtVX.Text = (((object)selection != null && selection.Video != null) ? "应用后，启动器将静音循环播放原视频。" : ((If413lhn9N != null) ? "启动器使用此项目自带的预览图。" : "这张壁纸没有可用的预览。"));
	}

	private void orv1Oft4md()
	{
		eYa1aLbiFK.Stop();
		If413lhn9N?.Dispose();
		If413lhn9N = null;
		Mx51FMqEQe.Invalidate();
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			eYa1aLbiFK.Dispose();
			If413lhn9N?.Dispose();
		}
		base.Dispose(P_0);
	}

	[CompilerGenerated]
	private void hwP1DSNhBj(object? _, EventArgs P_1)
	{
		qqx18ZlPD6();
	}

	[CompilerGenerated]
	private void NMV1JX6K9x(object? _, PaintEventArgs P_1)
	{
		try
		{
			If413lhn9N?.usxAOgDQ07(P_1.Graphics, Mx51FMqEQe.Width, Mx51FMqEQe.Height);
		}
		catch (Exception ex) when (((Func<bool>)delegate
		{
			// Could not convert BlockContainer to single expression
			Exception obj = ex;
			return ((Func<bool>)delegate
			{
				Exception ex2 = obj;
				return ex2 != null && LauncherForm.Wd19d4Q7t4(ex2);
			})();
		}).Invoke())
		{
			orv1Oft4md();
		}
	}

	[CompilerGenerated]
	private void jJ91dUV0BS(object? _, EventArgs P_1)
	{
		if (If413lhn9N == null)
		{
			return;
		}
		try
		{
			If413lhn9N.pIiA8cBBik();
			eYa1aLbiFK.Interval = If413lhn9N.UPSAY4nduQ();
			Mx51FMqEQe.Invalidate();
		}
		catch (Exception p_) when (LauncherForm.Wd19d4Q7t4(p_))
		{
			orv1Oft4md();
		}
	}

	[CompilerGenerated]
	private void UeE1YrlEXp(object? _, EventArgs P_1)
	{
		bwW1LNKv8G();
	}

	[AsyncStateMachine(typeof(ConstructorCallback8_4StateMachine))]
	[CompilerGenerated]
	private void rKI14Awvlc(object? _, EventArgs P_1)
	{
		ConstructorCallback8_4StateMachine stateMachine = default(ConstructorCallback8_4StateMachine);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003E1__state = -1;
		stateMachine._003C_003Et__builder.Start(ref stateMachine);
	}

	static WallpaperPickerForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
