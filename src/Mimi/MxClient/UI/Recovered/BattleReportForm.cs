using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Replay.Recovered;
using MxClient.Interop;
using MxClient.Startup;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class BattleReportForm : ClientSurfaceForm
{
	private struct CharacterFormat
	{
		public uint OFmHQ4XRNYa;

		public uint KcAHQenhJiK;

		public ushort m1RHQi7Yw9O;

		public ushort y0hHQFor04i;

		public int s16HQ7KeGPY;

		public int mwZHQnri9Yk;

		public int wYHHQahpPUk;

		public ushort wS0HQ3SqZY1;

		public short RvxHQV3iOMP;

		[MarshalAs(UnmanagedType.ByValArray, SizeConst = 32)]
		public int[] vHCHQlNXDHT;

		public int GbfHQI6IN5y;

		public int mqkHQWcFr0F;

		public int VCwHQqhFyS4;

		public short nvkHQvLLbY2;

		public byte CfrHQBM2Xik;

		public byte VsMHQjUkT3d;

		public ushort DlUHQZY2T4h;

		public ushort H2KHQUQvi3Z;

		public ushort lTUHQmf6RGA;

		public ushort jp4HQttVcOM;

		public ushort SJ8HQwc2qch;

		public ushort qAfHQCgkJ9Q;

		public ushort o9WHQhaTAyh;

		public ushort JDKHQXVNWDw;
	}

	private sealed class ProgressMilestoneLabel : Label
	{
		[StructLayout(LayoutKind.Auto)]
		[CompilerGenerated]
		internal struct CallbackScope22_0
		{
			public TimeWheelProgress BBZKMS9mFtX;

			public int[] hfrKMxx4XbS;

			public RectangleF RFGKMcUZ6Q1;
		}

		private CharacterRange[] fXwHNEMW6Yt;

		private readonly ToolTip nvUHNuycW6A;

		[CompilerGenerated]
		private string A6RHNKqIPvQ;

		public TimeWheelProgress? SCfHNbpY7KR { get; private set; }

		public TimeWheelProgress? eQ7HNgfEiKM
		{
			get
			{
				TimeWheelProgress sCfHNbpY7KR = SCfHNbpY7KR;
				if ((object)sCfHNbpY7KR == null || sCfHNbpY7KR.Min >= sCfHNbpY7KR.Limit)
				{
					return null;
				}
				return sCfHNbpY7KR;
			}
		}

		internal void M2OHQQH6FRf(Graphics P_0, Rectangle P_1)
		{
			if (!base.Visible || base.ClientSize.Width <= 0 || base.ClientSize.Height <= 0)
			{
				return;
			}
			Rectangle b = new Rectangle(P_1.X + base.Left, P_1.Y + base.Top, base.ClientSize.Width, base.ClientSize.Height);
			Rectangle rect = Rectangle.Intersect(P_1, b);
			if (rect.IsEmpty)
			{
				return;
			}
			GraphicsState gstate = P_0.Save();
			try
			{
				P_0.SetClip(rect, CombineMode.Intersect);
				P_0.TranslateTransform(b.X, b.Y);
				using PaintEventArgs e = new PaintEventArgs(P_0, base.ClientRectangle);
				OnPaintBackground(e);
				OnPaint(e);
				if (BorderStyle != BorderStyle.None)
				{
					ControlPaint.DrawBorder(P_0, base.ClientRectangle, ClientThemeManager.pRNy0lcxtcS, ButtonBorderStyle.Solid);
				}
			}
			finally
			{
				P_0.Restore(gstate);
			}
		}

		protected override void OnPaintBackground(PaintEventArgs P_0)
		{
			base.OnPaintBackground(P_0);
			if (ClientSkinPalette.HasSkin)
			{
				ClientSkinPalette.DrawSurface(P_0.Graphics, base.ClientRectangle, ClientSkinPalette.Card, Math.Max(4, ClientSkinPalette.Radius * base.DeviceDpi / 96));
			}
		}

		[SpecialName]
		[CompilerGenerated]
		public string DZKHQpfl9Is()
		{
			return A6RHNKqIPvQ;
		}

		[SpecialName]
		[CompilerGenerated]
		private void hYIHQseHAXg(string P_0)
		{
			A6RHNKqIPvQ = P_0;
		}

		[SpecialName]
		public bool MNPHQA9spoR()
		{
			return fXwHNEMW6Yt.Length != 0;
		}

		[SpecialName]
		public int FXQHNHAbi55()
		{
			if ((object)eQ7HNgfEiKM != null)
			{
				return Font.Height + 14;
			}
			return 0;
		}

		public void q50HQNnf0Ho(TimeWheelProgress? P_0)
		{
			SCfHNbpY7KR = (((object)P_0 != null && P_0.Display != null) ? P_0 : null);
			nvUHNuycW6A.SetToolTip(this, P_0?.Tip + (((object)eQ7HNgfEiKM == null) ? "" : "\n进度条节点间距已压缩，标注数值仍为实际触发点。"));
			Invalidate();
		}

		protected override void Dispose(bool P_0)
		{
			if (P_0)
			{
				nvUHNuycW6A.Dispose();
			}
			base.Dispose(P_0);
		}

		public void laDHQ2MBR8d(string P_0)
		{
			if (!(DZKHQpfl9Is() == P_0))
			{
				hYIHQseHAXg(P_0);
				StrikethroughTextRenderer.PreparedText preparedText = StrikethroughTextRenderer.OE0zro8ujY(P_0);
				fXwHNEMW6Yt = preparedText.StrikeRanges;
				Text = preparedText.CleanText;
				Invalidate();
			}
		}

		public int u67HQ9Ua7nx(int P_0)
		{
			int num = ((BorderStyle != BorderStyle.None) ? 2 : 0);
			using Graphics graphics = CreateGraphics();
			using StringFormat format = StringFormat.GenericDefault;
			int width = Math.Max(1, P_0 - base.Padding.Horizontal - num);
			return (int)Math.Ceiling(graphics.MeasureString(Text, Font, width, format).Height) + base.Padding.Vertical + num;
		}

		protected override void OnPaint(PaintEventArgs P_0)
		{
			RectangleF p_ = new RectangleF(base.Padding.Left, base.Padding.Top, Math.Max(0, base.ClientSize.Width - base.Padding.Horizontal), Math.Max(0, base.ClientSize.Height - base.Padding.Vertical - FXQHNHAbi55()));
			bool flag = !MNPHQA9spoR() && (object)eQ7HNgfEiKM == null && !GdiTextRenderer.zZxylqxPknd();
			if (!flag || base.UseCompatibleTextRendering)
			{
				TextRenderingHint textRenderingHint = P_0.Graphics.TextRenderingHint;
				try
				{
					P_0.Graphics.TextRenderingHint = (GdiTextRenderer.zZxylqxPknd() ? TextRenderingHint.AntiAliasGridFit : TextRenderingHint.ClearTypeGridFit);
					if (flag)
					{
						base.OnPaint(P_0);
						return;
					}
					StrikethroughTextRenderer.tqMz5eIIOO(P_0.Graphics, Text, Font, ForeColor, p_, fXwHNEMW6Yt);
				}
				finally
				{
					P_0.Graphics.TextRenderingHint = textRenderingHint;
				}
				CallbackScope22_0 P_1 = new CallbackScope22_0
				{
					BBZKMS9mFtX = eQ7HNgfEiKM
				};
				if ((object)P_1.BBZKMS9mFtX == null || p_.Width < 20f)
				{
					return;
				}
				P_1.RFGKMcUZ6Q1 = new RectangleF(p_.Left + 3f, p_.Bottom + 4f, Math.Min(p_.Width - 6f, 260f * (float)base.DeviceDpi / 96f), 5f);
				P_1.hfrKMxx4XbS = P_1.BBZKMS9mFtX.Nodes;
				using SolidBrush brush = new SolidBrush(Color.FromArgb(65, ForeColor));
				using SolidBrush brush2 = new SolidBrush(ClientSkinPalette.HasSkin ? ClientSkinPalette.Accent : Color.FromArgb(47, 149, 186));
				using SolidBrush brush3 = new SolidBrush(ForeColor);
				using Pen pen = new Pen(ForeColor, 1f);
				P_0.Graphics.FillRectangle(brush, P_1.RFGKMcUZ6Q1);
				P_0.Graphics.FillRectangle(brush2, P_1.RFGKMcUZ6Q1.Left, P_1.RFGKMcUZ6Q1.Top, q6FHQkEvWNl(P_1.BBZKMS9mFtX.Min, ref P_1) - P_1.RFGKMcUZ6Q1.Left, P_1.RFGKMcUZ6Q1.Height);
				P_0.Graphics.DrawLine(pen, q6FHQkEvWNl(P_1.BBZKMS9mFtX.Min, ref P_1), P_1.RFGKMcUZ6Q1.Top - 3f, q6FHQkEvWNl(P_1.BBZKMS9mFtX.Min, ref P_1), P_1.RFGKMcUZ6Q1.Bottom + 2f);
				P_0.Graphics.FillEllipse(brush2, q6FHQkEvWNl(P_1.BBZKMS9mFtX.Min, ref P_1) - 3f, P_1.RFGKMcUZ6Q1.Top - 3f, 6f, 6f);
				using Font font = new Font(Font.FontFamily, Font.Size * 0.85f, FontStyle.Regular, Font.Unit);
				float num = p_.Left - 3f;
				int[] array = P_1.hfrKMxx4XbS;
				for (int i = 0; i < array.Length; i++)
				{
					int num2 = array[i];
					float num3 = q6FHQkEvWNl(num2, ref P_1);
					P_0.Graphics.DrawLine(pen, num3, P_1.RFGKMcUZ6Q1.Top, num3, P_1.RFGKMcUZ6Q1.Bottom + 3f);
					string text = num2.ToString();
					float width = P_0.Graphics.MeasureString(text, font).Width;
					float num4 = Math.Clamp(num3 - width / 2f, p_.Left, Math.Max(p_.Left, p_.Right - width));
					if (!(num4 < num + 3f))
					{
						P_0.Graphics.DrawString(text, font, brush3, num4, P_1.RFGKMcUZ6Q1.Bottom + 3f);
						num = num4 + width;
					}
				}
				return;
			}
			base.OnPaint(P_0);
		}

		public ProgressMilestoneLabel()
		{
			fXwHNEMW6Yt = Array.Empty<CharacterRange>();
			nvUHNuycW6A = ThemedToolTips.pIXDsYlKFw(new ToolTip
			{
				AutoPopDelay = 20000,
				ShowAlways = true
			});
			A6RHNKqIPvQ = "";
		}

		[CompilerGenerated]
		internal static float q6FHQkEvWNl(long P_0, ref CallbackScope22_0 P_1)
		{
			double num = Math.Clamp(P_0, 0.0, P_1.BBZKMS9mFtX.Limit);
			if (num <= (double)P_1.hfrKMxx4XbS[0])
			{
				return P_1.RFGKMcUZ6Q1.Left + P_1.RFGKMcUZ6Q1.Width * 0.18f * (float)(num / (double)Math.Max(1, P_1.hfrKMxx4XbS[0]));
			}
			for (int i = 1; i < P_1.hfrKMxx4XbS.Length; i++)
			{
				if (num <= (double)P_1.hfrKMxx4XbS[i])
				{
					return P_1.RFGKMcUZ6Q1.Left + P_1.RFGKMcUZ6Q1.Width * (0.18f + 0.82f * ((float)(i - 1) + (float)((num - (double)P_1.hfrKMxx4XbS[i - 1]) / (double)(P_1.hfrKMxx4XbS[i] - P_1.hfrKMxx4XbS[i - 1]))) / (float)(P_1.hfrKMxx4XbS.Length - 1));
				}
			}
			return P_1.RFGKMcUZ6Q1.Right;
		}

		static ProgressMilestoneLabel()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ReportDecorationControl : Control
	{

		public ReportDecorationControl()
		{
			SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
			Cursor = Cursors.Hand;
		}

		protected override void OnPaint(PaintEventArgs P_0)
		{
			Graphics graphics = P_0.Graphics;
			using (SolidBrush brush = new SolidBrush(ClientThemeManager.HW2yH1waNlv(Color.FromArgb(233, 233, 233))))
			{
				graphics.FillRectangle(brush, base.ClientRectangle);
			}
			if (ClientSkinPalette.HasSkin)
			{
				ClientSkinPalette.DrawSurface(graphics, base.ClientRectangle, ClientSkinPalette.Card, 5);
			}
			using Pen pen = new Pen(ClientThemeManager.NOMy0bfvH6q(Color.FromArgb(68, 68, 68)));
			graphics.DrawRectangle(pen, 3, 2, 9, 11);
			graphics.DrawRectangle(pen, 6, 5, 9, 11);
		}

		static ReportDecorationControl()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope128_0
	{
		public BattleReportForm bqEHN8duEHB;

		public ToolStripItem PKrHNORV9li;

		public ToolStripItem dvsHNDy34Yf;

		public ContextMenuStrip T5wHNJvjLVH;

		static CallbackScope128_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Color gvN8BrJbAp;

	private float X3o8jqY31P;

	private readonly Font mQR8ZjV1KO;

	private readonly Font T6d8U7ICjm;

	private float qKk8mIEVbD;

	private bool AAn8tqwKKm;

	[CompilerGenerated]
	private Action<float>? v0G8wdbq6O;

	private readonly BattleBroadcast TFb8CCBAOf;

	private readonly bool JxF8hVTDmM;

	private readonly ScrollAwareRichTextBox MWx8XKV6it;

	private readonly Panel hI78RTkg0i;

	private readonly ProgressMilestoneLabel XQ78QOYudg;

	private readonly ProgressMilestoneLabel N6v8NUFPke;

	private int T1b82pJ5eq;

	private readonly BattleBroadcast.BroadcastCursor tVk89R1CTN;

	private readonly List<string> XnW8kP8HL1;

	private readonly List<int> qiV8pugvGu;

	private readonly List<int> GSN8sNwLaS;

	private BattleReportSections GVD8Tss1Q2;

	private bool aww8AEmieY;

	private int YhD81IPtAS;

	private bool DZA8fxGat7;

	private readonly bool wNW8z4GQOR;

	private (int, int)? rWEOb1ukyl;

	private bool xU6Oyakn37;

	private int ngZOg1qe6B;

	private bool eH2OH2wtem;

	private Form? Dy6O0h9tFq;

	private string nENOECZFA9;

	[CompilerGenerated]
	private bool ou0OuMskXm;

	private Rectangle SlsOKFDqoB;

	private Rectangle S6JOPHHt7N;

	private Rectangle uvtOGgUyx3;

	private Point CNNO6BGgPL;

	private bool SlwOovCjEU;

	private bool tceOMAwD8p;

	private bool EXcOSxAYue;

	private bool LZhOxKIOpT;

	private RecoveredFlagsEnum zRsOcqSd0I;

	private Rectangle eP2Or8m36A;

	private Point jAhO5SVnGO;

	[CompilerGenerated]
	private Action? ogSOLlY4TV;

	[CompilerGenerated]
	private Action? gNEO8vqkKT;

	private static readonly Color gDWOOfZSpJ;

	private static readonly Color EQoODpgCwV;

	private static readonly Color OfpOJaOdcY;

	public (int, int) EKv87X4rnl => (tVk89R1CTN.Generation, tVk89R1CTN.Position);

	public event Action<float>? ejM83IdFWa
	{
		[CompilerGenerated]
		add
		{
			Action<float> action = v0G8wdbq6O;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref v0G8wdbq6O, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<float> action = v0G8wdbq6O;
			Action<float> action2;
			do
			{
				action2 = action;
				Action<float> value2 = (Action<float>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref v0G8wdbq6O, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? Cw08I8M2qT
	{
		[CompilerGenerated]
		add
		{
			Action action = ogSOLlY4TV;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref ogSOLlY4TV, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = ogSOLlY4TV;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref ogSOLlY4TV, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? PXH8vLSbtK
	{
		[CompilerGenerated]
		add
		{
			Action action = gNEO8vqkKT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref gNEO8vqkKT, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = gNEO8vqkKT;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref gNEO8vqkKT, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[SpecialName]
	private float PBX8GIr0Fb()
	{
		return T6d8U7ICjm.Size * X3o8jqY31P * qKk8mIEVbD / 10.5f;
	}

	[SpecialName]
	private static bool CPC8o3wNTe()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return SkinArtworkCache.uaEyIbWa6ZU();
		}
		return false;
	}

	public void AmsL3nmy7e(string P_0)
	{
		if (!ApplicationStartup.GetConfig().IsStuckMonitor)
		{
			P_0 = "";
		}
		if (!base.IsDisposed && !(nENOECZFA9 == P_0))
		{
			nENOECZFA9 = P_0;
			Invalidate(new Rectangle(0, 0, base.ClientSize.Width, yd4LqFSo6t(NlP8SZXRXy())));
		}
	}

	[DllImport("user32.dll", EntryPoint = "SendMessageW")]
	private static extern nint jr5LVFZNv1(nint P_0, uint P_1, nint P_2, ref Point P_3);

	[DllImport("user32.dll", EntryPoint = "SendMessageW")]
	private static extern nint tC7Lli4n3T(nint P_0, uint P_1, nint P_2, nint P_3);

	[DllImport("user32.dll", EntryPoint = "SendMessageW")]
	private static extern nint cnPLIyZ39p(nint P_0, uint P_1, nint P_2, ref CharacterFormat P_3);

	public BattleReportForm(BattleBroadcast P_0, bool P_1 = false, bool P_2 = false, float P_3 = 10.5f)
	{
		X3o8jqY31P = 1f;
		mQR8ZjV1KO = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		T6d8U7ICjm = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 10.5f);
		MWx8XKV6it = new ScrollAwareRichTextBox();
		hI78RTkg0i = new BufferedPanel
		{
			AutoScroll = true,
			Visible = false
		};
		XQ78QOYudg = new ProgressMilestoneLabel
		{
			UseMnemonic = false,
			BorderStyle = BorderStyle.FixedSingle,
			Padding = new Padding(4)
		};
		N6v8NUFPke = new ProgressMilestoneLabel
		{
			UseMnemonic = false,
			BorderStyle = BorderStyle.FixedSingle,
			Padding = new Padding(4)
		};
		tVk89R1CTN = new BattleBroadcast.BroadcastCursor();
		XnW8kP8HL1 = new List<string>();
		qiV8pugvGu = new List<int>();
		GSN8sNwLaS = new List<int>();
		GVD8Tss1Q2 = BattleReportSections.All;
		xU6Oyakn37 = CPC8o3wNTe();
		ngZOg1qe6B = ClientSkinPalette.Revision;
		eH2OH2wtem = ClientThemeManager.DGayE0bpXES;
		nENOECZFA9 = "";
		TFb8CCBAOf = P_0;
		JxF8hVTDmM = P_1;
		wNW8z4GQOR = P_2;
		qKk8mIEVbD = BattleReportLineMetrics.ClampReportScale(P_3);
		if (P_1)
		{
			base.TopLevel = false;
		}
		Text = "战斗播报 - 奶龙微端";
		base.AutoScaleMode = AutoScaleMode.None;
		base.FormBorderStyle = FormBorderStyle.None;
		MinimumSize = new Size(220, 160);
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.Manual;
		base.ClientSize = new Size(340, 720);
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		Font = mQR8ZjV1KO;
		SetStyle(ControlStyles.ResizeRedraw | ControlStyles.OptimizedDoubleBuffer, value: true);
		MWx8XKV6it.Bounds = Rectangle.Inflate(UPQ8cNMcbK(), -yd4LqFSo6t(6), -yd4LqFSo6t(6));
		MWx8XKV6it.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		MWx8XKV6it.ReadOnly = true;
		MWx8XKV6it.ScrollBars = RichTextBoxScrollBars.Vertical;
		MWx8XKV6it.WordWrap = false;
		MWx8XKV6it.BorderStyle = BorderStyle.None;
		MWx8XKV6it.DetectUrls = false;
		MWx8XKV6it.BackColor = (xU6Oyakn37 ? SkinArtworkCache.i7pyIOWucQq : ClientThemeManager.HW2yH1waNlv(gvN8BrJbAp));
		MWx8XKV6it.ForeColor = DKn8HkgrDw(gDWOOfZSpJ);
		MWx8XKV6it.Font = T6d8U7ICjm;
		wGKLBTm4es();
		f5N80Lg1eB();
		base.Controls.Add(MWx8XKV6it);
		hI78RTkg0i.Controls.Add(XQ78QOYudg);
		hI78RTkg0i.Controls.Add(N6v8NUFPke);
		base.Controls.Add(hI78RTkg0i);
		if (!wNW8z4GQOR)
		{
			TFb8CCBAOf.Changed += HZaLpWgob0;
		}
		base.Disposed += delegate
		{
			jBZLXkpUuE();
		};
		wJRL1GQ6Fs();
	}

	public void MIHLWpJ5Ij(float P_0)
	{
		P_0 = UiScaleManager.UMdyFOqwu84(P_0);
		if (!(Math.Abs(P_0 - X3o8jqY31P) < 0.001f))
		{
			float x3o8jqY31P = X3o8jqY31P;
			Size clientSize = base.ClientSize;
			X3o8jqY31P = P_0;
			Font font = Font;
			Font = new Font(mQR8ZjV1KO.FontFamily, mQR8ZjV1KO.Size * P_0, mQR8ZjV1KO.Style, mQR8ZjV1KO.Unit);
			wGKLBTm4es();
			if (font != mQR8ZjV1KO)
			{
				font?.Dispose();
			}
			MinimumSize = new Size(yd4LqFSo6t(220), yd4LqFSo6t(160));
			base.ClientSize = (LZhOxKIOpT ? new Size((int)Math.Round((float)clientSize.Width * P_0 / x3o8jqY31P), (int)Math.Round((float)clientSize.Height * P_0 / x3o8jqY31P)) : new Size(yd4LqFSo6t(340), yd4LqFSo6t(720)));
			MWx8XKV6it.Bounds = Rectangle.Inflate(UPQ8cNMcbK(), -yd4LqFSo6t(6), -yd4LqFSo6t(6));
			wJRL1GQ6Fs(P_0: true);
			Invalidate();
		}
	}

	private int yd4LqFSo6t(int P_0)
	{
		return (int)Math.Round((float)P_0 * X3o8jqY31P);
	}

	public void e60Lv85TjY(float P_0)
	{
		P_0 = BattleReportLineMetrics.ClampReportScale(P_0);
		if (!(Math.Abs(P_0 - qKk8mIEVbD) < 0.001f))
		{
			qKk8mIEVbD = P_0;
			wGKLBTm4es();
			wJRL1GQ6Fs(P_0: true);
			Invalidate();
		}
	}

	private void wGKLBTm4es()
	{
		Font font = MWx8XKV6it.Font;
		MWx8XKV6it.Font = new Font(T6d8U7ICjm.FontFamily, PBX8GIr0Fb(), FontStyle.Regular, GraphicsUnit.Pixel);
		if (font != T6d8U7ICjm)
		{
			font.Dispose();
		}
		h45LZT2inN();
	}

	public void AIMLj5Y8HI(string P_0, string P_1, TimeWheelProgress? mineWheel = null, TimeWheelProgress? rivalWheel = null)
	{
		if (!BattleDisplayOptionCatalog.ShowReportSummary(ApplicationStartup.GetConfig(), mine: true))
		{
			P_0 = "";
			mineWheel = null;
		}
		if (!BattleDisplayOptionCatalog.ShowReportSummary(ApplicationStartup.GetConfig(), mine: false))
		{
			P_1 = "";
			rivalWheel = null;
		}
		if (!base.IsDisposed && (!(XQ78QOYudg.DZKHQpfl9Is() == P_0) || !(N6v8NUFPke.DZKHQpfl9Is() == P_1) || !(XQ78QOYudg.SCfHNbpY7KR == mineWheel) || !(N6v8NUFPke.SCfHNbpY7KR == rivalWheel)))
		{
			XQ78QOYudg.laDHQ2MBR8d(P_0);
			N6v8NUFPke.laDHQ2MBR8d(P_1);
			XQ78QOYudg.q50HQNnf0Ho(mineWheel);
			N6v8NUFPke.q50HQNnf0Ho(rivalWheel);
			h45LZT2inN();
			MWx8XKV6it.Bounds = Rectangle.Inflate(UPQ8cNMcbK(), -yd4LqFSo6t(6), -yd4LqFSo6t(6));
			Invalidate();
		}
	}

	private void h45LZT2inN()
	{
		if (hI78RTkg0i == null || MWx8XKV6it == null)
		{
			return;
		}
		int y = -hI78RTkg0i.AutoScrollPosition.Y;
		hI78RTkg0i.AutoScrollPosition = Point.Empty;
		bool flag = XQ78QOYudg.Text.Length > 0 || N6v8NUFPke.Text.Length > 0;
		int num = Math.Max(1, base.ClientSize.Width - yd4LqFSo6t(12));
		int width = Math.Max(1, num - SystemInformation.VerticalScrollBarWidth - yd4LqFSo6t(10));
		int num2 = 0;
		ProgressMilestoneLabel[] array = new ProgressMilestoneLabel[2] { XQ78QOYudg, N6v8NUFPke };
		foreach (ProgressMilestoneLabel progressMilestoneLabel in array)
		{
			progressMilestoneLabel.Visible = progressMilestoneLabel.Text.Length > 0;
			progressMilestoneLabel.Font = MWx8XKV6it.Font;
			progressMilestoneLabel.BackColor = MWx8XKV6it.BackColor;
			progressMilestoneLabel.BorderStyle = ((!ClientSkinPalette.HasSkin) ? BorderStyle.FixedSingle : BorderStyle.None);
			progressMilestoneLabel.ForeColor = DKn8HkgrDw(gDWOOfZSpJ);
			if (progressMilestoneLabel.Text.Length != 0)
			{
				int num3 = Math.Max(1, num - SystemInformation.VerticalScrollBarWidth);
				int num4 = ((progressMilestoneLabel.MNPHQA9spoR() || (object)progressMilestoneLabel.eQ7HNgfEiKM != null) ? progressMilestoneLabel.u67HQ9Ua7nx(num3) : (DpiTextMetrics.Q4HyMEc4rjB(progressMilestoneLabel.Text, progressMilestoneLabel.Font, new Size(width, int.MaxValue), TextFormatFlags.NoPrefix | TextFormatFlags.WordBreak).Height + yd4LqFSo6t(10)));
				int num5 = num4;
				num5 += progressMilestoneLabel.FXQHNHAbi55();
				progressMilestoneLabel.Bounds = new Rectangle(0, num2, num3, num5);
				num2 += num5 + yd4LqFSo6t(4);
			}
		}
		T1b82pJ5eq = (flag ? Math.Min(Math.Max(0, num2), Math.Max(0, base.ClientSize.Height - yd4LqFSo6t(NlP8SZXRXy() + p488eLrIDa() + 12 + 56))) : 0);
		hI78RTkg0i.Visible = flag && T1b82pJ5eq > 0;
		hI78RTkg0i.Bounds = new Rectangle(yd4LqFSo6t(6), yd4LqFSo6t(NlP8SZXRXy() + 6), num, T1b82pJ5eq);
		hI78RTkg0i.AutoScrollMinSize = new Size(0, num2);
		hI78RTkg0i.AutoScrollPosition = new Point(0, y);
		MWx8XKV6it.Bounds = Rectangle.Inflate(UPQ8cNMcbK(), -yd4LqFSo6t(6), -yd4LqFSo6t(6));
	}

	protected override void OnResize(EventArgs P_0)
	{
		base.OnResize(P_0);
		if (MWx8XKV6it == null)
		{
			return;
		}
		h45LZT2inN();
		MWx8XKV6it.Bounds = Rectangle.Inflate(UPQ8cNMcbK(), -yd4LqFSo6t(6), -yd4LqFSo6t(6));
		if (!base.IsHandleCreated || base.IsDisposed || base.Disposing || AAn8tqwKKm)
		{
			return;
		}
		AAn8tqwKKm = true;
		try
		{
			BeginInvoke(delegate
			{
				AAn8tqwKKm = false;
				if (!base.IsDisposed && !base.Disposing)
				{
					wJRL1GQ6Fs(P_0: true);
				}
			});
		}
		catch (InvalidOperationException)
		{
			AAn8tqwKKm = false;
		}
	}

	public void UA0LUSE4Ae()
	{
		bool num = xU6Oyakn37 != CPC8o3wNTe() || eH2OH2wtem != ClientThemeManager.DGayE0bpXES || ngZOg1qe6B != ClientSkinPalette.Revision;
		ngZOg1qe6B = ClientSkinPalette.Revision;
		xU6Oyakn37 = CPC8o3wNTe();
		eH2OH2wtem = ClientThemeManager.DGayE0bpXES;
		MWx8XKV6it.BackColor = (xU6Oyakn37 ? SkinArtworkCache.i7pyIOWucQq : ClientThemeManager.HW2yH1waNlv(gvN8BrJbAp));
		h45LZT2inN();
		if (num)
		{
			MWx8XKV6it.ForeColor = DKn8HkgrDw(gDWOOfZSpJ);
			wJRL1GQ6Fs(P_0: true);
		}
		Invalidate();
	}

	protected override void OnHandleCreated(EventArgs P_0)
	{
		base.OnHandleCreated(P_0);
		if (!JxF8hVTDmM)
		{
			WindowCornerStyle.NUDylxubD2Y(base.Handle);
		}
	}

	protected override void OnShown(EventArgs P_0)
	{
		base.OnShown(P_0);
		MWx8XKV6it.cVGySUixIcy();
	}

	[SpecialName]
	private int NlP8SZXRXy()
	{
		return Math.Max(JxF8hVTDmM ? 16 : 16, (int)Math.Ceiling(Font.Size / X3o8jqY31P) + 4);
	}

	[SpecialName]
	private Rectangle UPQ8cNMcbK()
	{
		return Rectangle.FromLTRB(yd4LqFSo6t(6), yd4LqFSo6t(NlP8SZXRXy() + 6) + T1b82pJ5eq, base.ClientSize.Width - yd4LqFSo6t(6), base.ClientSize.Height - yd4LqFSo6t(p488eLrIDa() + 6));
	}

	private Point DXdLmNP1bf(Point P_0)
	{
		if (!(Math.Abs(X3o8jqY31P - 1f) < 0.001f))
		{
			return new Point((int)Math.Round((float)P_0.X / X3o8jqY31P), (int)Math.Round((float)P_0.Y / X3o8jqY31P));
		}
		return P_0;
	}

	public void QF3LtAN6wQ(Form P_0)
	{
		if (Dy6O0h9tFq != P_0)
		{
			LFFLRDI9CS();
			Dy6O0h9tFq = P_0;
			P_0.Move += aPoLwcLwwH;
			P_0.Resize += aPoLwcLwwH;
		}
		EXcOSxAYue = false;
		degLhBiwyr();
	}

	private void aPoLwcLwwH(object? sender, EventArgs P_1)
	{
		degLhBiwyr();
	}

	public void Vd9LCvvMNO()
	{
		if (!LZhOxKIOpT)
		{
			Form dy6O0h9tFq = Dy6O0h9tFq;
			if (dy6O0h9tFq != null && !dy6O0h9tFq.IsDisposed)
			{
				Rectangle workingArea = Screen.FromControl(this).WorkingArea;
				int num = (base.Top = Math.Clamp(base.Top, workingArea.Top, Math.Max(workingArea.Top, workingArea.Bottom - MinimumSize.Height)));
				int num3 = num;
				base.Height = Math.Max(MinimumSize.Height, Math.Min(dy6O0h9tFq.Height, workingArea.Bottom - num3));
			}
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool qYc85H7Sn9()
	{
		return ou0OuMskXm;
	}

	[SpecialName]
	[CompilerGenerated]
	public void df48LfiNXI(bool P_0)
	{
		ou0OuMskXm = P_0;
	}

	private void degLhBiwyr()
	{
		if (!qYc85H7Sn9() && !EXcOSxAYue && Dy6O0h9tFq != null && !Dy6O0h9tFq.IsDisposed)
		{
			Rectangle workingArea = Screen.FromControl(Dy6O0h9tFq).WorkingArea;
			int num = Math.Max(workingArea.Top, Dy6O0h9tFq.Top);
			int val = Math.Min(Dy6O0h9tFq.Height, workingArea.Bottom - num);
			int num2 = Dy6O0h9tFq.Right + 1;
			if (num2 + base.Width > workingArea.Right)
			{
				num2 = Math.Max(workingArea.Left, Dy6O0h9tFq.Left - base.Width - 1);
			}
			base.Location = new Point(num2, num);
			base.Height = Math.Max(yd4LqFSo6t(320), val);
		}
	}

	private void jBZLXkpUuE()
	{
		if (aww8AEmieY)
		{
			return;
		}
		aww8AEmieY = true;
		TFb8CCBAOf.Changed -= HZaLpWgob0;
		LFFLRDI9CS();
		foreach (Font item in new HashSet<Font>(ReferenceEqualityComparer.Instance) { MWx8XKV6it.Font, T6d8U7ICjm, Font, mQR8ZjV1KO })
		{
			item.Dispose();
		}
	}

	private void LFFLRDI9CS()
	{
		if (Dy6O0h9tFq != null)
		{
			Dy6O0h9tFq.Move -= aPoLwcLwwH;
			Dy6O0h9tFq.Resize -= aPoLwcLwwH;
			Dy6O0h9tFq = null;
		}
	}

	[SpecialName]
	public bool iTA8O5rmeL()
	{
		return EXcOSxAYue;
	}

	[SpecialName]
	public bool u1Y8JVx5m8()
	{
		return LZhOxKIOpT;
	}

	[SpecialName]
	public bool Vqi8YDxOEt()
	{
		if (!qYc85H7Sn9())
		{
			return !EXcOSxAYue;
		}
		return false;
	}

	protected override void WndProc(ref Message P_0)
	{
		if (GdiTextRenderer.lxkylDCMu9f(in P_0) && P_0.WParam != IntPtr.Zero && MWx8XKV6it != null && hI78RTkg0i != null)
		{
			if ((((IntPtr)P_0.LParam).ToInt64() & 1) != 0L && !base.Visible)
			{
				P_0.Result = IntPtr.Zero;
				return;
			}
			using GdiTextRenderer.SavedDeviceContext savedDeviceContext = GdiTextRenderer.XroylYKjRFs(this, in P_0);
			if (savedDeviceContext.WasSaved && GdiTextRenderer.PDDylJtPgsR(P_0.WParam, base.ClientRectangle, KkVLQ6lP3Y))
			{
				P_0.Result = IntPtr.Zero;
				return;
			}
		}
		base.WndProc(ref P_0);
	}

	private bool KkVLQ6lP3Y(Graphics P_0)
	{
		IppLNOy3WI(P_0);
		if (hI78RTkg0i.Visible)
		{
			Rectangle rectangle = new Rectangle(hI78RTkg0i.Location, hI78RTkg0i.ClientSize);
			using SolidBrush brush = new SolidBrush(MWx8XKV6it.BackColor);
			P_0.FillRectangle(brush, rectangle);
			XQ78QOYudg.M2OHQQH6FRf(P_0, rectangle);
			N6v8NUFPke.M2OHQQH6FRf(P_0, rectangle);
		}
		if (MWx8XKV6it.Visible && !GdiTextRenderer.fDKyldCTbqf(P_0, MWx8XKV6it.Bounds, MWx8XKV6it.eU9ySwyjju9))
		{
			MWx8XKV6it.by7yShNKDG6(P_0, MWx8XKV6it.Location);
		}
		return true;
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		if (!GdiTextRenderer.zZxylqxPknd() || !GdiTextRenderer.fDKyldCTbqf(P_0.Graphics, base.ClientRectangle, KkVLQ6lP3Y))
		{
			IppLNOy3WI(P_0.Graphics);
		}
	}

	private void IppLNOy3WI(Graphics P_0)
	{
		using (SolidBrush brush = new SolidBrush(ClientThemeManager.HW2yH1waNlv(ClientThemeManager.XH1y0BxwOkV)))
		{
			P_0.FillRectangle(brush, base.ClientRectangle);
		}
		if (ClientSkinPalette.HasSkin)
		{
			ClientSkinPalette.DrawBackground(P_0, base.ClientRectangle);
		}
		Rectangle rectangle = new Rectangle(0, 0, base.ClientSize.Width, yd4LqFSo6t(NlP8SZXRXy()));
		ClientThemeManager.caEy0MiDoZg(P_0, ClientThemeManager.V4Ry03HliVo, rectangle);
		SkinArtworkCache.EZ3ylNicByL(P_0, rectangle);
		ClientThemeManager.LDNy0SFnJZh(P_0, xU6Oyakn37 ? SkinArtworkCache.TxiyI8JXXrq : ClientThemeManager.pRNy0lcxtcS, 0, rectangle.Bottom - Math.Max(1, yd4LqFSo6t(1)), rectangle.Width, Math.Max(1, yd4LqFSo6t(1)));
		SlsOKFDqoB = new Rectangle(rectangle.Right - yd4LqFSo6t(24), yd4LqFSo6t(2), yd4LqFSo6t(20), yd4LqFSo6t(NlP8SZXRXy() - 4));
		int num = (JxF8hVTDmM ? (rectangle.Right - yd4LqFSo6t(6)) : (SlsOKFDqoB.Left - yd4LqFSo6t(4)));
		uvtOGgUyx3 = new Rectangle(num - yd4LqFSo6t(20), 0, yd4LqFSo6t(20), rectangle.Height);
		Rectangle p_ = new Rectangle(uvtOGgUyx3.Left - yd4LqFSo6t(32), 0, yd4LqFSo6t(32), rectangle.Height);
		S6JOPHHt7N = new Rectangle(p_.Left - yd4LqFSo6t(20), 0, yd4LqFSo6t(20), rectangle.Height);
		Color p_2 = (xU6Oyakn37 ? SkinArtworkCache.SjUyILSI3YO : ClientThemeManager.vE9yHfQ4kRh(Color.FromArgb(51, 51, 51)));
		TextFormatFlags p_3 = TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
		if (ClientSkinPalette.HasSkin)
		{
			ClientSkinPalette.DrawSurface(P_0, Rectangle.Inflate(S6JOPHHt7N, -1, -2), ClientSkinPalette.Card, 5);
			ClientSkinPalette.DrawSurface(P_0, Rectangle.Inflate(uvtOGgUyx3, -1, -2), ClientSkinPalette.Card, 5);
			if (!JxF8hVTDmM)
			{
				ClientSkinPalette.DrawSurface(P_0, SlsOKFDqoB, ClientSkinPalette.Card, 5);
			}
		}
		GdiTextRenderer.UIMyl52PwQ2(P_0, "A−", Font, S6JOPHHt7N, p_2, p_3);
		GdiTextRenderer.UIMyl52PwQ2(P_0, qKk8mIEVbD.ToString("0.#", CultureInfo.InvariantCulture), Font, p_, p_2, p_3);
		GdiTextRenderer.UIMyl52PwQ2(P_0, "A+", Font, uvtOGgUyx3, p_2, p_3);
		GdiTextRenderer.UIMyl52PwQ2(P_0, "战斗播报", Font, new Rectangle(yd4LqFSo6t(8), 0, Math.Max(0, S6JOPHHt7N.Left - yd4LqFSo6t(12)), rectangle.Height), xU6Oyakn37 ? SkinArtworkCache.SjUyILSI3YO : ClientThemeManager.vE9yHfQ4kRh(Color.FromArgb(51, 51, 51)), TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
		GdiTextRenderer.UIMyl52PwQ2(P_0, nENOECZFA9, Font, new Rectangle(yd4LqFSo6t(80), 0, Math.Max(0, S6JOPHHt7N.Left - yd4LqFSo6t(86)), rectangle.Height), ClientThemeManager.vE9yHfQ4kRh(OfpOJaOdcY), TextFormatFlags.EndEllipsis | TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
		if (!JxF8hVTDmM)
		{
			using Pen pen = new Pen(ClientThemeManager.NOMy0bfvH6q(Color.FromArgb(102, 102, 102)));
			int num2 = rectangle.Height / 2;
			int num3 = Math.Max(1, yd4LqFSo6t(4));
			int num4 = Math.Max(1, yd4LqFSo6t(5));
			P_0.DrawLine(pen, SlsOKFDqoB.X + num4, num2 - num3, SlsOKFDqoB.Right - num4, num2 + num3);
			P_0.DrawLine(pen, SlsOKFDqoB.X + num4, num2 + num3, SlsOKFDqoB.Right - num4, num2 - num3);
		}
		Rectangle p_4 = UPQ8cNMcbK();
		ClientThemeManager.QaAy05P3mxZ(P_0, MWx8XKV6it.BackColor, p_4, yd4LqFSo6t(ClientThemeManager.jxQy0F2LrfL()), !xU6Oyakn37);
		ClientThemeManager.oyPy0LG1BpL(P_0, xU6Oyakn37 ? SkinArtworkCache.TxiyI8JXXrq : Color.FromArgb(216, 216, 216), p_4, yd4LqFSo6t(ClientThemeManager.jxQy0F2LrfL()));
		if (!JxF8hVTDmM)
		{
			int num5 = yd4LqFSo6t(22);
			ClientThemeManager.LDNy0SFnJZh(P_0, ClientThemeManager.pRNy0lcxtcS, (base.ClientSize.Width - num5) / 2, base.ClientSize.Height - yd4LqFSo6t(4), num5, Math.Max(1, yd4LqFSo6t(1)));
		}
	}

	[SpecialName]
	private int p488eLrIDa()
	{
		if (!JxF8hVTDmM)
		{
			return 8;
		}
		return 0;
	}

	private bool wACL27HDSm(int P_0)
	{
		if (P_0 >= UPQ8cNMcbK().Bottom)
		{
			return P_0 < base.ClientSize.Height;
		}
		return false;
	}

	private RecoveredFlagsEnum zlOL9EXHW6(Point P_0)
	{
		if (!JxF8hVTDmM && !SlsOKFDqoB.Contains(P_0))
		{
			return BattleReportLineMetrics.GetResizeEdge(P_0, base.ClientSize, Math.Max(4, yd4LqFSo6t(5)));
		}
		return (RecoveredFlagsEnum)0;
	}

	private static Cursor DvjLkhV0Og(RecoveredFlagsEnum P_0)
	{
		switch (P_0)
		{
		case (RecoveredFlagsEnum)5:
		case (RecoveredFlagsEnum)10:
			return Cursors.SizeNWSE;
		default:
			return Cursors.Default;
		case (RecoveredFlagsEnum)6:
		case (RecoveredFlagsEnum)9:
			return Cursors.SizeNESW;
		case (RecoveredFlagsEnum)4:
		case (RecoveredFlagsEnum)8:
			return Cursors.SizeNS;
		case (RecoveredFlagsEnum)1:
		case (RecoveredFlagsEnum)2:
			return Cursors.SizeWE;
		}
	}

	protected override void OnMouseDown(MouseEventArgs P_0)
	{
		base.OnMouseDown(P_0);
		if (P_0.Button != MouseButtons.Left)
		{
			return;
		}
		if (!S6JOPHHt7N.Contains(P_0.Location) && !uvtOGgUyx3.Contains(P_0.Location))
		{
			if (JxF8hVTDmM)
			{
				return;
			}
			if (!SlsOKFDqoB.Contains(P_0.Location))
			{
				RecoveredFlagsEnum recoveredFlagsEnum = zlOL9EXHW6(P_0.Location);
				if (recoveredFlagsEnum != 0)
				{
					LZhOxKIOpT = (EXcOSxAYue = true);
					zRsOcqSd0I = recoveredFlagsEnum;
					eP2Or8m36A = base.Bounds;
					jAhO5SVnGO = System.Windows.Forms.Cursor.Position;
					ogSOLlY4TV?.Invoke();
					base.Capture = true;
					Cursor = DvjLkhV0Og(recoveredFlagsEnum);
				}
				else if (P_0.Y < yd4LqFSo6t(NlP8SZXRXy() + 6) || wACL27HDSm(P_0.Y))
				{
					SlwOovCjEU = true;
					tceOMAwD8p = false;
					CNNO6BGgPL = P_0.Location;
					base.Capture = true;
				}
			}
			else
			{
				Close();
			}
		}
		else
		{
			e60Lv85TjY(qKk8mIEVbD + (uvtOGgUyx3.Contains(P_0.Location) ? 0.5f : (-0.5f)));
			v0G8wdbq6O?.Invoke(qKk8mIEVbD);
		}
	}

	protected override void OnMouseMove(MouseEventArgs P_0)
	{
		base.OnMouseMove(P_0);
		if (!SlwOovCjEU && zRsOcqSd0I == (RecoveredFlagsEnum)0 && (S6JOPHHt7N.Contains(P_0.Location) || uvtOGgUyx3.Contains(P_0.Location)))
		{
			Cursor = Cursors.Hand;
		}
		else if (!JxF8hVTDmM)
		{
			if (zRsOcqSd0I != 0 && base.Capture)
			{
				Point position = System.Windows.Forms.Cursor.Position;
				base.Bounds = BattleReportLineMetrics.MoveResizeBounds(eP2Or8m36A, new Point(position.X - jAhO5SVnGO.X, position.Y - jAhO5SVnGO.Y), zRsOcqSd0I, MinimumSize);
			}
			else if (SlwOovCjEU && base.Capture)
			{
				int num = P_0.X - CNNO6BGgPL.X;
				int num2 = P_0.Y - CNNO6BGgPL.Y;
				if (!tceOMAwD8p)
				{
					if (Math.Abs(num) + Math.Abs(num2) <= 3)
					{
						return;
					}
					tceOMAwD8p = true;
					EXcOSxAYue = true;
					ogSOLlY4TV?.Invoke();
				}
				base.Location = new Point(base.Left + num, base.Top + num2);
			}
			else
			{
				RecoveredFlagsEnum recoveredFlagsEnum = zlOL9EXHW6(P_0.Location);
				Cursor = ((recoveredFlagsEnum != 0) ? DvjLkhV0Og(recoveredFlagsEnum) : (wACL27HDSm(P_0.Y) ? Cursors.SizeAll : Cursors.Default));
			}
		}
		else
		{
			Cursor = Cursors.Default;
		}
	}

	protected override void OnMouseUp(MouseEventArgs P_0)
	{
		base.OnMouseUp(P_0);
		if (P_0.Button == MouseButtons.Left && zRsOcqSd0I != 0)
		{
			zRsOcqSd0I = (RecoveredFlagsEnum)0;
			base.Capture = false;
			Cursor = Cursors.Default;
		}
		else if (P_0.Button == MouseButtons.Left && SlwOovCjEU)
		{
			SlwOovCjEU = false;
			base.Capture = false;
			if (tceOMAwD8p)
			{
				gNEO8vqkKT?.Invoke();
			}
		}
	}

	protected override void OnMouseLeave(EventArgs P_0)
	{
		base.OnMouseLeave(P_0);
		if (!base.Capture)
		{
			Cursor = Cursors.Default;
		}
	}

	protected override void OnMouseCaptureChanged(EventArgs P_0)
	{
		base.OnMouseCaptureChanged(P_0);
		if (!base.Capture)
		{
			zRsOcqSd0I = (RecoveredFlagsEnum)0;
			SlwOovCjEU = false;
			Cursor = Cursors.Default;
		}
	}

	private void HZaLpWgob0()
	{
		z1oLsTM8yh();
	}

	public void z1oLsTM8yh()
	{
		if (!base.IsHandleCreated || base.IsDisposed || base.Disposing)
		{
			return;
		}
		if (base.InvokeRequired)
		{
			if (DZA8fxGat7)
			{
				return;
			}
			DZA8fxGat7 = true;
			try
			{
				BeginInvoke(delegate
				{
					DZA8fxGat7 = false;
					wJRL1GQ6Fs();
				});
				return;
			}
			catch
			{
				DZA8fxGat7 = false;
				return;
			}
		}
		if (DZA8fxGat7)
		{
			DZA8fxGat7 = false;
		}
		wJRL1GQ6Fs();
	}

	public void mBLLTaYEck(BattleSnapshot P_0)
	{
		rWEOb1ukyl = (P_0.BroadcastGeneration, P_0.BroadcastRevision);
		wJRL1GQ6Fs();
		if (tVk89R1CTN.Generation == P_0.BroadcastGeneration)
		{
			Text = (string.IsNullOrEmpty(P_0.State.RivalName) ? "战斗播报 - 奶龙微端" : ("战斗播报 - " + P_0.State.RivalName + " | 奶龙微端"));
		}
	}

	public void R1gLAcQ4Pw()
	{
		Update();
		MWx8XKV6it.Update();
	}

	private void wJRL1GQ6Fs(bool P_0 = false)
	{
		if (base.IsDisposed)
		{
			return;
		}
		if (wNW8z4GQOR)
		{
			(int, int)? tuple = rWEOb1ukyl;
			if (!tuple.HasValue)
			{
				return;
			}
		}
		if (!wNW8z4GQOR && !string.IsNullOrEmpty(TFb8CCBAOf.Rival))
		{
			Text = "战斗播报 - " + TFb8CCBAOf.Rival + " | 奶龙微端";
		}
		int generation = tVk89R1CTN.Generation;
		int oINEyVdkncW = tVk89R1CTN.OINEyVdkncW;
		BattleReportSections battleReportSections = BattleDisplayOptionCatalog.GetReportSections(ApplicationStartup.GetConfig());
		if (P_0 || battleReportSections != GVD8Tss1Q2)
		{
			tVk89R1CTN.Generation = -1;
		}
		GVD8Tss1Q2 = battleReportSections;
		if (!TFb8CCBAOf.AD2gDC3ft3L(tVk89R1CTN, XnW8kP8HL1, qiV8pugvGu, rWEOb1ukyl, P_4: true, battleReportSections))
		{
			return;
		}
		bool flag = XnW8kP8HL1.Any((string line) => line.Length > 0);
		if (tVk89R1CTN.Reset || flag)
		{
			bool flag2 = generation != tVk89R1CTN.Generation;
			bool flag3 = flag2 || MWx8XKV6it.PYWyS1W0AcZ();
			bool reset = tVk89R1CTN.Reset;
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			int num5 = 0;
			int? num6 = null;
			int p_ = 0;
			Point P_1 = default(Point);
			if (!flag3)
			{
				num = MWx8XKV6it.SelectionStart;
				num2 = MWx8XKV6it.SelectionLength;
				jr5LVFZNv1(MWx8XKV6it.Handle, 1245u, IntPtr.Zero, ref P_1);
				if (reset)
				{
					num3 = MWx8XKV6it.GetCharIndexFromPosition(Point.Empty);
					num4 = MWx8XKV6it.GetPositionFromCharIndex(num3).Y;
					int num7 = Math.Clamp(tVk89R1CTN.OINEyVdkncW - oINEyVdkncW, 0, GSN8sNwLaS.Count);
					num5 = GSN8sNwLaS.Take(num7).Sum();
					if (num7 < GSN8sNwLaS.Count)
					{
						num6 = GSN8sNwLaS[num7];
					}
				}
			}
			tC7Lli4n3T(MWx8XKV6it.Handle, 11u, IntPtr.Zero, IntPtr.Zero);
			MWx8XKV6it.SuspendLayout();
			try
			{
				if (tVk89R1CTN.Reset)
				{
					MWx8XKV6it.Clear();
					YhD81IPtAS = 0;
					GSN8sNwLaS.Clear();
					tVk89R1CTN.Reset = false;
				}
				using Font p_2 = A3w8b8cYxT(PBX8GIr0Fb(), MWx8XKV6it.DeviceDpi);
				for (int num8 = 0; num8 < XnW8kP8HL1.Count; num8++)
				{
					int textLength = MWx8XKV6it.TextLength;
					if (XnW8kP8HL1[num8].Length > 0)
					{
						ojQLfV8I3n(XnW8kP8HL1[num8], qiV8pugvGu[num8], p_2);
					}
					GSN8sNwLaS.Add(MWx8XKV6it.TextLength - textLength);
				}
				if (num6.HasValue)
				{
					int valueOrDefault = num6.GetValueOrDefault();
					if (GSN8sNwLaS.Count > 0)
					{
						p_ = GSN8sNwLaS[0] - valueOrDefault;
					}
				}
				MWx8XKV6it.ClearUndo();
			}
			finally
			{
				MWx8XKV6it.ResumeLayout();
				if (!flag3)
				{
					int num9 = (reset ? BattleReportLineMetrics.MapTextIndex(num, num5, p_, MWx8XKV6it.TextLength) : Math.Min(num, MWx8XKV6it.TextLength));
					int num10 = (reset ? BattleReportLineMetrics.MapTextIndex(num + num2, num5, p_, MWx8XKV6it.TextLength) : Math.Min(num + num2, MWx8XKV6it.TextLength));
					MWx8XKV6it.Select(num9, Math.Max(0, num10 - num9));
					if (reset)
					{
						int index = BattleReportLineMetrics.MapTextIndex(num3, num5, p_, MWx8XKV6it.TextLength);
						Point P_2 = default(Point);
						jr5LVFZNv1(MWx8XKV6it.Handle, 1245u, IntPtr.Zero, ref P_2);
						P_1.Y = Math.Max(0, P_2.Y + MWx8XKV6it.GetPositionFromCharIndex(index).Y - ((num3 >= num5) ? num4 : 0));
					}
					jr5LVFZNv1(MWx8XKV6it.Handle, 1246u, IntPtr.Zero, ref P_1);
				}
				tC7Lli4n3T(MWx8XKV6it.Handle, 11u, new IntPtr(1), IntPtr.Zero);
				MWx8XKV6it.Invalidate();
			}
			if (flag3 && (flag2 || flag))
			{
				MWx8XKV6it.cVGySUixIcy();
			}
			string environmentVariable = Environment.GetEnvironmentVariable("TIANJI_RTF_DUMP");
			if (environmentVariable != null && environmentVariable.Length > 0)
			{
				try
				{
					File.WriteAllText(environmentVariable, MWx8XKV6it.Rtf);
				}
				catch
				{
				}
			}
		}
		else
		{
			GSN8sNwLaS.AddRange(Enumerable.Repeat(0, XnW8kP8HL1.Count));
		}
	}

	private void ojQLfV8I3n(string P_0, int P_1, Font P_2)
	{
		if (!P_0.StartsWith("===Round:", StringComparison.Ordinal) || !P_0.EndsWith("===", StringComparison.Ordinal) || !int.TryParse(P_0.AsSpan("===Round:".Length, P_0.Length - "===Round:".Length - 3), out var result))
		{
			if (P_0.StartsWith("[Round-", StringComparison.Ordinal))
			{
				int num = P_0.IndexOf("] ", StringComparison.Ordinal);
				if (num > "[Round-".Length && int.TryParse(P_0.AsSpan("[Round-".Length, num - "[Round-".Length), out var result2))
				{
					P_1 = result2;
					string text = P_0;
					int num2 = num + 2;
					P_0 = text.Substring(num2, text.Length - num2);
				}
			}
			P_0 = P_0.Replace('\r', ' ').Replace('\n', ' ');
			if (!P_0.StartsWith("历经", StringComparison.Ordinal) || !P_0.EndsWith("战斗结束。", StringComparison.Ordinal))
			{
				sVyLzN9fH5(P_1, P_2);
			}
			using Font font = s9s8yNngOd(P_0, P_2);
			Font p_ = font ?? P_2;
			Color color = ((P_0.StartsWith("⚠", StringComparison.Ordinal) || P_0.StartsWith("[卡秒]", StringComparison.Ordinal)) ? OfpOJaOdcY : ((!BattleReportLineMetrics.IsBattleActionOrSwitchLine(P_0)) ? EQoODpgCwV : gDWOOfZSpJ));
			Color p_2 = color;
			int num3 = 0;
			foreach (var (num4, num5) in from range in BattleBroadcast.FbUgJrpwCiX(P_0).Concat(BattleBroadcast.a8QgJx672wl(P_0)).Concat(BattleReportLineMetrics.FindImplicitSettlementRanges(P_0))
				orderby range.Item1
				select range)
			{
				if (num4 > num3)
				{
					string text2 = P_0;
					int num6 = num3;
					YVa8gi9Lfu(text2.Substring(num6, num4 - num6), p_2, p_);
				}
				YVa8gi9Lfu(P_0.Substring(num4, num5), OfpOJaOdcY, p_);
				num3 = num4 + num5;
			}
			if (num3 < P_0.Length)
			{
				string text3 = P_0;
				int num7 = num3;
				YVa8gi9Lfu(text3.Substring(num7, text3.Length - num7), p_2, p_);
			}
			YVa8gi9Lfu(Environment.NewLine, gDWOOfZSpJ, p_);
			return;
		}
		sVyLzN9fH5(result, P_2);
	}

	private void sVyLzN9fH5(int P_0, Font P_1)
	{
		if (P_0 <= 0 || P_0 == YhD81IPtAS)
		{
			return;
		}
		string text = $"====Round:{P_0}====";
		using Font font = s9s8yNngOd(text, P_1);
		YVa8gi9Lfu(text + Environment.NewLine, gDWOOfZSpJ, font ?? P_1, P_3: true);
		YhD81IPtAS = P_0;
	}

	private Font A3w8b8cYxT(float P_0, int P_1)
	{
		return new Font(T6d8U7ICjm.FontFamily, P_0 * 72f / (float)P_1, T6d8U7ICjm.Style, GraphicsUnit.Point, T6d8U7ICjm.GdiCharSet, T6d8U7ICjm.GdiVerticalFont);
	}

	private Font? s9s8yNngOd(string P_0, Font P_1)
	{
		int num = Math.Max(1, MWx8XKV6it.ClientSize.Width - SystemInformation.VerticalScrollBarWidth - yd4LqFSo6t(6));
		int width = DpiTextMetrics.Q4HyMEc4rjB(P_0, P_1, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width;
		if (width > num)
		{
			float num2 = Math.Max(0.25f, BattleReportLineMetrics.CalculateReportTextScale(PBX8GIr0Fb(), width, num));
			int num3 = 0;
			Font font;
			while (true)
			{
				font = A3w8b8cYxT(num2, MWx8XKV6it.DeviceDpi);
				if (DpiTextMetrics.Q4HyMEc4rjB(P_0, font, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding).Width <= num || num2 <= 0.25f)
				{
					break;
				}
				font.Dispose();
				num2 = Math.Max(0.25f, num2 * 0.9f);
				num3++;
				if (num3 >= 12)
				{
					return A3w8b8cYxT(num2, MWx8XKV6it.DeviceDpi);
				}
			}
			return font;
		}
		return null;
	}

	private void YVa8gi9Lfu(string P_0, Color P_1, Font P_2, bool P_3 = false)
	{
		MWx8XKV6it.SelectionStart = MWx8XKV6it.TextLength;
		MWx8XKV6it.SelectionLength = 0;
		MWx8XKV6it.SelectionColor = DKn8HkgrDw(P_1);
		MWx8XKV6it.SelectionFont = P_2;
		float num = P_2.SizeInPoints * (float)MWx8XKV6it.DeviceDpi / 72f;
		float num2 = num / 14f;
		float num3 = 1440f / (float)Math.Max(1, MWx8XKV6it.DeviceDpi);
		CharacterFormat characterFormat = new CharacterFormat
		{
			OFmHQ4XRNYa = (uint)Marshal.SizeOf<CharacterFormat>(),
			KcAHQenhJiK = 448u,
			vHCHQlNXDHT = new int[32],
			GbfHQI6IN5y = ((P_3 && MWx8XKV6it.TextLength > 0) ? ((int)Math.Round(2f * num2 * num3)) : 0),
			mqkHQWcFr0F = ((!P_3) ? ((int)Math.Round(num2 * num3)) : 0)
		};
		characterFormat.VCwHQqhFyS4 = (int)Math.Round(Math.Ceiling(num * 1.2f) * (double)num3);
		characterFormat.CfrHQBM2Xik = 3;
		CharacterFormat P_4 = characterFormat;
		cnPLIyZ39p(MWx8XKV6it.Handle, 1095u, IntPtr.Zero, ref P_4);
		MWx8XKV6it.AppendText(P_0);
	}

	private Color DKn8HkgrDw(Color P_0)
	{
		if (!xU6Oyakn37)
		{
			return ClientThemeManager.vE9yHfQ4kRh(P_0);
		}
		if (P_0 == OfpOJaOdcY)
		{
			return Color.FromArgb(166, 50, 55);
		}
		if (P_0 == EQoODpgCwV)
		{
			return Color.FromArgb(106, 95, 82);
		}
		return Color.FromArgb(48, 48, 57);
	}

	private void f5N80Lg1eB()
	{
		CallbackScope128_0 CS_0024_003C_003E8__locals15 = new CallbackScope128_0();
		CS_0024_003C_003E8__locals15.bqEHN8duEHB = this;
		CS_0024_003C_003E8__locals15.T5wHNJvjLVH = new ContextMenuStrip();
		CS_0024_003C_003E8__locals15.PKrHNORV9li = CS_0024_003C_003E8__locals15.T5wHNJvjLVH.Items.Add("导出整局 Word…", null, delegate
		{
			CS_0024_003C_003E8__locals15.bqEHN8duEHB.tvu8EybhGw();
		});
		CS_0024_003C_003E8__locals15.dvsHNDy34Yf = CS_0024_003C_003E8__locals15.T5wHNJvjLVH.Items.Add("复制", null, delegate
		{
			CS_0024_003C_003E8__locals15.bqEHN8duEHB.MWx8XKV6it.Copy();
		});
		CS_0024_003C_003E8__locals15.T5wHNJvjLVH.Opening += delegate
		{
			CS_0024_003C_003E8__locals15.PKrHNORV9li.Enabled = CS_0024_003C_003E8__locals15.bqEHN8duEHB.MWx8XKV6it.TextLength > 0;
			CS_0024_003C_003E8__locals15.dvsHNDy34Yf.Enabled = CS_0024_003C_003E8__locals15.bqEHN8duEHB.MWx8XKV6it.SelectionLength > 0;
		};
		MWx8XKV6it.ContextMenuStrip = CS_0024_003C_003E8__locals15.T5wHNJvjLVH;
		base.Disposed += delegate
		{
			CS_0024_003C_003E8__locals15.T5wHNJvjLVH.Dispose();
		};
	}

	private void tvu8EybhGw()
	{
		IWin32Window owner = (base.TopLevel ? this : (base.Owner ?? base.TopLevelControl ?? this));
		BattleReportSnapshot battleReportSnapshot = BattleReportSnapshot.UAwgeeFQk8r(TFb8CCBAOf, tVk89R1CTN.Generation);
		if ((object)battleReportSnapshot != null && battleReportSnapshot.kJDgelUZM5Q.Count != 0)
		{
			using (SaveFileDialog saveFileDialog = new SaveFileDialog
			{
				Filter = "Word 文档 (*.docx)|*.docx",
				DefaultExt = "docx",
				AddExtension = true,
				FileName = $"战斗播报-{DateTime.Now:yyyyMMdd-HHmmss}.docx",
				RestoreDirectory = true
			})
			{
				if (saveFileDialog.ShowDialog(owner) != DialogResult.OK)
				{
					return;
				}
				string text = Path.Combine(Path.GetDirectoryName(saveFileDialog.FileName), $".tianji-battle-report-{Guid.NewGuid():N}.tmp");
				try
				{
					using (FileStream p_ = new FileStream(text, FileMode.CreateNew, FileAccess.Write, FileShare.None))
					{
						BattleReportDocxExporter.MLogeU7D5Fs(p_, battleReportSnapshot);
					}
					File.Move(text, saveFileDialog.FileName, overwrite: true);
					return;
				}
				catch (Exception ex) when (((Func<bool>)delegate
				{
					// Could not convert BlockContainer to single expression
					Exception ex2 = ex;
					return ((Func<bool>)(() => ((ex2 is IOException || ex2 is UnauthorizedAccessException || ex2 is ArgumentException || ex2 is XmlException) ? 1 : 0) != 0))();
				}).Invoke())
				{
					MessageBox.Show(owner, "无法保存 Word，请检查文件是否正在使用、保存位置是否可写。", "导出战斗播报", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
					return;
				}
				finally
				{
					try
					{
						File.Delete(text);
					}
					catch (Exception ex3) when (((Func<bool>)delegate
					{
						// Could not convert BlockContainer to single expression
						Exception obj = ex3;
						return ((Func<bool>)delegate
						{
							Exception ex4 = obj;
							int value = default(int);
							Unsafe.SkipInit<int>(out value);
							if (ex4 == null)
							{
								value = 0;
							}
							else
							{
								Exception ex5 = ex4;
								value = ((((ex5 is IOException || ex5 is UnauthorizedAccessException) ? 1 : 0) != 0) ? 1 : 0);
							}
							return (byte)value != 0;
						})();
					}).Invoke())
					{
					}
				}
			}
		}
		MessageBox.Show(owner, ((object)battleReportSnapshot == null) ? "播报刚切换对局，请刷新后再导出。" : "当前没有可以导出的战斗播报。", "导出战斗播报", MessageBoxButtons.OK, MessageBoxIcon.Asterisk);
	}

	static BattleReportForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		gvN8BrJbAp = Color.FromArgb(250, 250, 250);
		gDWOOfZSpJ = Color.FromArgb(34, 34, 34);
		EQoODpgCwV = Color.FromArgb(98, 104, 112);
		OfpOJaOdcY = Color.FromArgb(208, 42, 42);
	}

	[CompilerGenerated]
	private void Nas8umxTLQ(object? _, EventArgs P_1)
	{
		jBZLXkpUuE();
	}

	[CompilerGenerated]
	private void kZj8KZV9WL()
	{
		AAn8tqwKKm = false;
		if (!base.IsDisposed && !base.Disposing)
		{
			wJRL1GQ6Fs(P_0: true);
		}
	}

	[CompilerGenerated]
	private void C2M8PCiF4j()
	{
		DZA8fxGat7 = false;
		wJRL1GQ6Fs();
	}
}
