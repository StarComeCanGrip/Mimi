using System;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI;

using MxClient.UI.Layout;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class RecordingCompletionForm : ClientSurfaceForm
{
	private readonly Label gH7ynj1BOUu;

	private readonly Button nyeynZYZ2OS;

	private readonly Button UJvynUblTci;

	private readonly Button YL0ynm9jQL6;

	private readonly System.Windows.Forms.Timer cDDyntNnRJU;

	[CompilerGenerated]
	private string FV6ynwAm1lL;

	[CompilerGenerated]
	private Action<string>? brGynCletow;

	[CompilerGenerated]
	private Action<string>? V9Rynh9BSpQ;

	[CompilerGenerated]
	private Action<string>? VkFynXX07CC;

	protected override bool ShowWithoutActivation => true;

	public event Action<string>? jEbynVSyB3U
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = brGynCletow;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref brGynCletow, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = brGynCletow;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref brGynCletow, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? w2BynWlvqmS
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = V9Rynh9BSpQ;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref V9Rynh9BSpQ, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = V9Rynh9BSpQ;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref V9Rynh9BSpQ, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<string>? mkNynBeXnrA
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = VkFynXX07CC;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref VkFynXX07CC, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = VkFynXX07CC;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref VkFynXX07CC, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public string e9VynFn3hLe()
	{
		return FV6ynwAm1lL;
	}

	[SpecialName]
	[CompilerGenerated]
	private void Clhyn7URC2K(string P_0)
	{
		FV6ynwAm1lL = P_0;
	}

	public RecordingCompletionForm()
	{
		gH7ynj1BOUu = new Label
		{
			AutoSize = false,
			TextAlign = ContentAlignment.MiddleLeft
		};
		nyeynZYZ2OS = new Button
		{
			Text = "导出视频",
			FlatStyle = FlatStyle.System
		};
		UJvynUblTci = new Button
		{
			Text = "打开文件夹",
			FlatStyle = FlatStyle.System
		};
		YL0ynm9jQL6 = new Button
		{
			Text = "丢弃",
			FlatStyle = FlatStyle.System
		};
		cDDyntNnRJU = new System.Windows.Forms.Timer
		{
			Interval = 30000
		};
		FV6ynwAm1lL = "";
		base.FormBorderStyle = FormBorderStyle.None;
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.Manual;
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		BackColor = Color.FromArgb(38, 43, 51);
		ForeColor = Color.White;
		base.ClientSize = new Size(470, 40);
		gH7ynj1BOUu.SetBounds(10, 0, 210, 40);
		nyeynZYZ2OS.SetBounds(224, 7, 76, 26);
		UJvynUblTci.SetBounds(304, 7, 88, 26);
		YL0ynm9jQL6.SetBounds(396, 7, 64, 26);
		base.Controls.AddRange(new Control[4] { gH7ynj1BOUu, nyeynZYZ2OS, UJvynUblTci, YL0ynm9jQL6 });
		nyeynZYZ2OS.Click += delegate
		{
			string obj = e9VynFn3hLe();
			Hide();
			brGynCletow?.Invoke(obj);
		};
		UJvynUblTci.Click += delegate
		{
			V9Rynh9BSpQ?.Invoke(e9VynFn3hLe());
		};
		YL0ynm9jQL6.Click += delegate
		{
			string obj = e9VynFn3hLe();
			Hide();
			VkFynXX07CC?.Invoke(obj);
		};
		cDDyntNnRJU.Tick += delegate
		{
			cDDyntNnRJU.Stop();
			Hide();
		};
		UiScaleManager.GSPyFdn57jA(this, UiScaleManager.j2hyFnuv4WA);
	}

	public void IvnyndlmkOG(IWin32Window P_0, Rectangle P_1, string P_2, TimeSpan P_3, long P_4)
	{
		Clhyn7URC2K(P_2);
		gH7ynj1BOUu.Text = $"本场录像 {(int)P_3.TotalMinutes}:{P_3.Seconds:00} · {(double)P_4 / 1048576.0:0.0} MB";
		base.Location = new Point(P_1.Right - base.Width - 16, P_1.Bottom - base.Height - 16);
		cDDyntNnRJU.Stop();
		cDDyntNnRJU.Start();
		if (!base.Visible)
		{
			Show(P_0);
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs P_0)
	{
		if (P_0.CloseReason == CloseReason.UserClosing)
		{
			P_0.Cancel = true;
			Hide();
		}
		else
		{
			base.OnFormClosing(P_0);
		}
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			cDDyntNnRJU.Dispose();
		}
		base.Dispose(P_0);
	}

	[CompilerGenerated]
	private void UTkynYZEiqn(object? _, EventArgs P_1)
	{
		string obj = e9VynFn3hLe();
		Hide();
		brGynCletow?.Invoke(obj);
	}

	[CompilerGenerated]
	private void myLyn4LDIYI(object? _, EventArgs P_1)
	{
		V9Rynh9BSpQ?.Invoke(e9VynFn3hLe());
	}

	[CompilerGenerated]
	private void OTpynecXXie(object? _, EventArgs P_1)
	{
		string obj = e9VynFn3hLe();
		Hide();
		VkFynXX07CC?.Invoke(obj);
	}

	[CompilerGenerated]
	private void n56yniNbHKj(object? _, EventArgs P_1)
	{
		cDDyntNnRJU.Stop();
		Hide();
	}

	static RecordingCompletionForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
