using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core;

using MxClient.UI.Theming;

namespace MxClient.UI;

public sealed class SceneListForm : ClientSurfaceForm
{
	[CompilerGenerated]
	private sealed class CallbackScope10_0
	{
		public int bWs0iGTmNx3;

		public CallbackScope10_0()
		{
		}

		static CallbackScope10_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly ListBox ziLyJOajrMT;

	private readonly List<(int, int, string)> p7nyJDwqy08;

	public int SelectedScene { get; private set; }

	[CompilerGenerated]
	private Action<int, int>? Cv3yJdqLqsC;

	public event Action<int, int>? Picked
	{
		[CompilerGenerated]
		add
		{
			Action<int, int> action = Cv3yJdqLqsC;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref Cv3yJdqLqsC, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<int, int> action = Cv3yJdqLqsC;
			Action<int, int> action2;
			do
			{
				action2 = action;
				Action<int, int> value2 = (Action<int, int>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref Cv3yJdqLqsC, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public SceneListForm(int current, bool dropdown = false)
	{
		base.AutoScaleMode = AutoScaleMode.None;
		if (dropdown)
		{
			base.FormBorderStyle = FormBorderStyle.None;
			base.ShowInTaskbar = false;
			base.KeyPreview = true;
			base.KeyDown += delegate(object? _, KeyEventArgs P_1)
			{
				if (P_1.KeyCode == Keys.Escape)
				{
					Close();
				}
			};
		}
		else
		{
			base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
			Text = "场景列表";
		}
		base.StartPosition = FormStartPosition.Manual;
		base.ClientSize = new Size(320, 420);
		BackColor = Color.FromArgb(247, 247, 247);
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		p7nyJDwqy08 = SceneCatalog.All().ToList();
		ziLyJOajrMT = new ListBox
		{
			Left = 6,
			Top = 6,
			Width = 308,
			Height = 408,
			IntegralHeight = false,
			Font = Font,
			BorderStyle = BorderStyle.FixedSingle
		};
		ziLyJOajrMT.DoubleClick += delegate
		{
			kASyJcct2Wj();
		};
		ziLyJOajrMT.KeyDown += delegate(object? _, KeyEventArgs P_1)
		{
			if (P_1.KeyCode == Keys.Return)
			{
				kASyJcct2Wj();
				P_1.Handled = true;
			}
		};
		base.Controls.Add(ziLyJOajrMT);
		rDJyJxAkjRG();
		int num2 = ziLyJOajrMT.Items.IndexOf(XxAyJSuOgwv(current));
		if (num2 >= 0)
		{
			ziLyJOajrMT.SelectedIndex = num2;
			ziLyJOajrMT.TopIndex = Math.Max(0, num2 - 4);
		}
	}

	private string XxAyJSuOgwv(int P_0)
	{
		CallbackScope10_0 CS_0024_003C_003E8__locals3 = new CallbackScope10_0();
		CS_0024_003C_003E8__locals3.bWs0iGTmNx3 = P_0;
		(int, int, string) tuple = p7nyJDwqy08.FirstOrDefault<(int, int, string)>(((int Id, int Ver, string Name) x) => x.Id == CS_0024_003C_003E8__locals3.bWs0iGTmNx3);
		if (tuple.Item3 != null)
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(2, 3);
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Item1);
			defaultInterpolatedStringHandler.AppendFormatted((tuple.Item2 > 1) ? ("." + tuple.Item2) : "");
			defaultInterpolatedStringHandler.AppendLiteral("  ");
			defaultInterpolatedStringHandler.AppendFormatted(tuple.Item3);
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
		return CS_0024_003C_003E8__locals3.bWs0iGTmNx3.ToString();
	}

	private void rDJyJxAkjRG()
	{
		ziLyJOajrMT.BeginUpdate();
		ziLyJOajrMT.Items.Clear();
		foreach (var item in p7nyJDwqy08)
		{
			ziLyJOajrMT.Items.Add($"{item.Item1}{((item.Item2 > 1) ? ("." + item.Item2) : "")}  {item.Item3}");
		}
		ziLyJOajrMT.EndUpdate();
		if (ziLyJOajrMT.Items.Count > 0)
		{
			ziLyJOajrMT.SelectedIndex = 0;
		}
	}

	private void kASyJcct2Wj()
	{
		int selectedIndex = ziLyJOajrMT.SelectedIndex;
		if (selectedIndex >= 0)
		{
			if (selectedIndex >= p7nyJDwqy08.Count)
			{
				return;
			}
			(int, int, string) tuple = p7nyJDwqy08[selectedIndex];
			(SelectedScene, _, _) = tuple;
			Cv3yJdqLqsC?.Invoke(tuple.Item1, tuple.Item2);
			Close();
		}
	}

	protected override void OnShown(EventArgs e)
	{
		base.OnShown(e);
		ziLyJOajrMT.Focus();
	}

	[CompilerGenerated]
	private void cQcyJrFXi0u(object? _, KeyEventArgs P_1)
	{
		if (P_1.KeyCode == Keys.Escape)
		{
			Close();
		}
	}

	[CompilerGenerated]
	private void Qg4yJ50I0gB(object? _, EventArgs P_1)
	{
		kASyJcct2Wj();
	}

	[CompilerGenerated]
	private void lu7yJLOGOSa(object? _, KeyEventArgs P_1)
	{
		if (P_1.KeyCode == Keys.Return)
		{
			kASyJcct2Wj();
			P_1.Handled = true;
		}
	}

	static SceneListForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
