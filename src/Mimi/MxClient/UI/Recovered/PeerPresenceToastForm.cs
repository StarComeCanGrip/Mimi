using System;
using System.Drawing;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Interop;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class PeerPresenceToastForm : ClientSurfaceForm
{
	private static readonly Color SZnyiIPC2WT;

	private static readonly Color G18yiW7HHRA;

	private static readonly Color eXIyiqA4W7p;

	private static readonly Color Eg7yivWlOFS;

	private static readonly Color GjUyiByJHgn;

	private readonly Font VrZyijOH2Df;

	private readonly Font hgvyiZuJnMq;

	private string eLEyiUZ17Pq;

	private string zuTyim0ZsIA;

	private int UQhyitS5ynA;

	private int f5RyiwUhRrH;

	private string knWyiCTsPC0;

	protected override bool ShowWithoutActivation => true;

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			createParams.ExStyle |= 134217888;
			return createParams;
		}
	}

	public PeerPresenceToastForm()
	{
		VrZyijOH2Df = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f, FontStyle.Bold);
		hgvyiZuJnMq = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8f);
		eLEyiUZ17Pq = "";
		zuTyim0ZsIA = "";
		knWyiCTsPC0 = "";
		base.AutoScaleMode = AutoScaleMode.None;
		base.FormBorderStyle = FormBorderStyle.None;
		base.ShowInTaskbar = false;
		base.TopMost = false;
		base.Opacity = 0.98;
		base.StartPosition = FormStartPosition.Manual;
		BackColor = SZnyiIPC2WT;
		DoubleBuffered = true;
		base.ClientSize = new Size(348, 24);
	}

	protected override void WndProc(ref Message P_0)
	{
		if (P_0.Msg != 132)
		{
			base.WndProc(ref P_0);
		}
		else
		{
			P_0.Result = new IntPtr(-1);
		}
	}

	protected override void OnHandleCreated(EventArgs P_0)
	{
		base.OnHandleCreated(P_0);
		try
		{
			WindowCornerStyle.NUDylxubD2Y(base.Handle);
		}
		catch
		{
		}
	}

	public void OkTyiVogVdK(string P_0, string P_1, bool P_2)
	{
		string text = P_0 + "|" + P_1 + "|" + P_2;
		if (!(text == knWyiCTsPC0))
		{
			knWyiCTsPC0 = text;
			string text2 = (string.IsNullOrWhiteSpace(P_0) ? "奶龙用户" : P_0.Trim());
			if (text2.Length > 18)
			{
				text2 = text2.Substring(0, 18) + "…";
			}
			eLEyiUZ17Pq = "对方也是奶龙用户 · 昵称 " + text2;
			zuTyim0ZsIA = (string.IsNullOrWhiteSpace(P_1) ? "" : P_1);
			if (!P_2)
			{
				zuTyim0ZsIA = ((zuTyim0ZsIA.Length > 0) ? (zuTyim0ZsIA + " · ") : "") + "聊天未开（设置里可开）";
			}
			UQhyitS5ynA = eAtyilxIES5(eLEyiUZ17Pq, VrZyijOH2Df);
			f5RyiwUhRrH = ((zuTyim0ZsIA.Length != 0) ? eAtyilxIES5(zuTyim0ZsIA, hgvyiZuJnMq) : 0);
			base.Width = Math.Max(220, UQhyitS5ynA + f5RyiwUhRrH + 30);
			Invalidate();
		}
	}

	private static int eAtyilxIES5(string P_0, Font P_1)
	{
		return DpiTextMetrics.Q4HyMEc4rjB(P_0, P_1, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		Rectangle rect = new Rectangle(0, 0, base.Width - 1, base.Height - 1);
		using (SolidBrush brush = new SolidBrush(SZnyiIPC2WT))
		{
			graphics.FillRectangle(brush, rect);
		}
		using (Pen pen = new Pen(G18yiW7HHRA))
		{
			graphics.DrawRectangle(pen, rect);
		}
		using (SolidBrush brush2 = new SolidBrush(eXIyiqA4W7p))
		{
			graphics.FillRectangle(brush2, 0, 0, 3, base.Height);
		}
		DpiTextMetrics.erUyMgry6Mk(P_3: new Rectangle(10, 0, Math.Max(10, base.Width - 10 - f5RyiwUhRrH - 12), base.Height), dc: graphics, P_1: eLEyiUZ17Pq, P_2: VrZyijOH2Df, P_4: Eg7yivWlOFS, P_5: TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
		if (zuTyim0ZsIA.Length > 0)
		{
			DpiTextMetrics.erUyMgry6Mk(graphics, zuTyim0ZsIA, hgvyiZuJnMq, new Rectangle(base.Width - f5RyiwUhRrH - 10, 0, f5RyiwUhRrH, base.Height), GjUyiByJHgn, TextFormatFlags.NoPrefix | TextFormatFlags.Right | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
		}
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			VrZyijOH2Df.Dispose();
			hgvyiZuJnMq.Dispose();
		}
		base.Dispose(P_0);
	}

	static PeerPresenceToastForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		SZnyiIPC2WT = Color.FromArgb(30, 34, 40);
		G18yiW7HHRA = Color.FromArgb(58, 68, 82);
		eXIyiqA4W7p = Color.FromArgb(10, 132, 255);
		Eg7yivWlOFS = Color.FromArgb(236, 239, 243);
		GjUyiByJHgn = Color.FromArgb(154, 164, 178);
	}
}
