using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Layout;
using MxClient.UI.Recovered;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Controls;

internal sealed class SegmentedChoiceControl : Control, IUiScalable
{
	[CompilerGenerated]
	private sealed class CallbackScope17_0
	{
		public int gDsHhFtMcPA;

		public SegmentedChoiceControl PHuHh7cRI0c;

		static CallbackScope17_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private int ddxx6pNrNm;

	private float S5vxoQOO0A;

	[CompilerGenerated]
	private string[] bxFxMehIGJ;

	[CompilerGenerated]
	private EventHandler? oW6xSohFem;

	public float UiScale
	{
		set
		{
			S5vxoQOO0A = UiScaleManager.UMdyFOqwu84(value);
			Invalidate();
		}
	}

	public event EventHandler? vbwxG0FwjO
	{
		[CompilerGenerated]
		add
		{
			EventHandler eventHandler = oW6xSohFem;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Combine(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref oW6xSohFem, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
		[CompilerGenerated]
		remove
		{
			EventHandler eventHandler = oW6xSohFem;
			EventHandler eventHandler2;
			do
			{
				eventHandler2 = eventHandler;
				EventHandler value2 = (EventHandler)Delegate.Remove(eventHandler2, value);
				eventHandler = Interlocked.CompareExchange(ref oW6xSohFem, value2, eventHandler2);
			}
			while ((object)eventHandler != eventHandler2);
		}
	}

	private int zc2xbA1VmL(float P_0)
	{
		return Math.Max(1, (int)Math.Round(P_0 * S5vxoQOO0A));
	}

	[SpecialName]
	[CompilerGenerated]
	public string[] Fi2xydGhn9()
	{
		return bxFxMehIGJ;
	}

	[SpecialName]
	[CompilerGenerated]
	public void ESDxghVBLH(string[] P_0)
	{
		bxFxMehIGJ = P_0;
	}

	[SpecialName]
	public int p7kx0U7AgR()
	{
		return ddxx6pNrNm;
	}

	[SpecialName]
	public void mLcxEkJ8QI(int P_0)
	{
		int num = Math.Clamp(P_0, 0, Math.Max(0, Fi2xydGhn9().Length - 1));
		if (num != ddxx6pNrNm)
		{
			ddxx6pNrNm = num;
			Invalidate();
			oW6xSohFem?.Invoke(this, EventArgs.Empty);
		}
	}

	public SegmentedChoiceControl()
	{
		S5vxoQOO0A = 1f;
		bxFxMehIGJ = Array.Empty<string>();
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		base.Height = 22;
		BackColor = Color.White;
		Cursor = Cursors.Hand;
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		graphics.Clear(ClientThemeManager.HW2yH1waNlv(base.Parent?.BackColor ?? Color.White));
		GeneralSettingsPanel.X7PMoiSkSv(graphics, new Rectangle(0, 0, base.Width, base.Height), GeneralSettingsPanel.NbwMVxZGAl(), GeneralSettingsPanel.d2lMtNa4FV, base.Enabled ? Color.White : ClientThemeManager.XH1y0BxwOkV);
		graphics.SmoothingMode = SmoothingMode.None;
		object obj = ((Fi2xydGhn9().Length == 0) ? "" : Fi2xydGhn9()[Math.Clamp(ddxx6pNrNm, 0, Fi2xydGhn9().Length - 1)]);
		string p_ = (string)obj;
		DpiTextMetrics.erUyMgry6Mk(graphics, p_, Font, new Rectangle(zc2xbA1VmL(4f), 0, Math.Max(1, base.Width - zc2xbA1VmL(22f)), base.Height), ClientThemeManager.vE9yHfQ4kRh(base.Enabled ? Color.FromArgb(51, 51, 51) : Color.Gray), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
		Color p_2 = ((!base.Enabled) ? Color.Gray : Color.FromArgb(102, 102, 102));
		using SolidBrush brush = new SolidBrush(ClientThemeManager.NOMy0bfvH6q(p_2));
		int num = base.Width - zc2xbA1VmL(10f);
		int num2 = zc2xbA1VmL(3f);
		graphics.FillPolygon(brush, new Point[3]
		{
			new Point(num - num2, zc2xbA1VmL(9f)),
			new Point(num + num2, zc2xbA1VmL(9f)),
			new Point(num, zc2xbA1VmL(13f))
		});
	}

	protected override void OnMouseDown(MouseEventArgs P_0)
	{
		AnimatedContextMenu animatedContextMenu = new AnimatedContextMenu
		{
			Font = Font,
			ShowImageMargin = false
		};
		for (int i = 0; i < Fi2xydGhn9().Length; i++)
		{
			CallbackScope17_0 CS_0024_003C_003E8__locals4 = new CallbackScope17_0();
			CS_0024_003C_003E8__locals4.PHuHh7cRI0c = this;
			CS_0024_003C_003E8__locals4.gDsHhFtMcPA = i;
			ToolStripMenuItem toolStripMenuItem = new ToolStripMenuItem(Fi2xydGhn9()[i])
			{
				Checked = (i == ddxx6pNrNm)
			};
			toolStripMenuItem.Click += delegate
			{
				CS_0024_003C_003E8__locals4.PHuHh7cRI0c.mLcxEkJ8QI(CS_0024_003C_003E8__locals4.gDsHhFtMcPA);
			};
			animatedContextMenu.Items.Add(toolStripMenuItem);
		}
		animatedContextMenu.Show(this, new Point(0, base.Height));
		base.OnMouseDown(P_0);
	}

	static SegmentedChoiceControl()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
