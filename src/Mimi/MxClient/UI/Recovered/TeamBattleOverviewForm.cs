using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Resources;
using MxClient.Interop;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class TeamBattleOverviewForm : ClientSurfaceForm
{
	private static readonly Dictionary<string, Image> G4DekeiU3J;

	private static readonly Color WAaepxjciM;

	private static readonly Color v7WesE1hBl;

	private readonly Font ELpeTt2BMn;

	private readonly Font oKYeA3Dir8;

	private readonly Font t53e1cOYr9;

	private BattlePetCardViewModel[]? lCuef3TlmH;

	private string a6WezT4a7v;

	private readonly List<(Rectangle, string)> IHsibtVtFl;

	private readonly DelayedTooltipController q0wiySODbQ;

	private readonly AnimationFrameTicker ICOigWGXQ0;

	private readonly bool dk9iHKqDFc;

	private Rectangle Anei0Or0KH;

	private int j1miuKeJ52;

	[CompilerGenerated]
	private Action? JnyiKSnoYF;

	[CompilerGenerated]
	private Action? MvbiPwbvm4;

	[CompilerGenerated]
	private Action? ysoiGl8TUa;

	public Func<bool>? xjye4nYIO4 { get; set; }

	private Form? ibFioeG5NJ;

	private bool BkDiM6V47J;

	private int fHSiSh93rJ;

	private int ulJixdb9Pc;

	private bool WfSicemKbn;

	private bool iq4ir4cNpj;

	private Point elhi5euS7e;

	private Point EDciLB9SVr;

	private bool bW0iOuXVmm;

	private int Iw4iDpKdJt;

	private readonly System.Windows.Forms.Timer QaQiJRC1QS;

	private int cS3idlsLKN;

	private float aGfiYbjhZ8;

	private int Vg2i4gjAoL;

	[CompilerGenerated]
	private bool LmmieM3EIp;

	private int nLJiiqDTdH;

	private readonly BattlePetCardRenderer eIyiFwtc6T;

	private readonly Dictionary<int, Font> HSfiaollZ6;

	protected override bool ShowWithoutActivation => true;

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams createParams = base.CreateParams;
			if (!dk9iHKqDFc)
			{
				createParams.ExStyle |= 128;
				createParams.ExStyle |= 134217728;
				return createParams;
			}
			return createParams;
		}
	}

	public event Action? mSTehqKHs0
	{
		[CompilerGenerated]
		add
		{
			Action action = JnyiKSnoYF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref JnyiKSnoYF, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = JnyiKSnoYF;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref JnyiKSnoYF, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? OZ1eQKEQO0
	{
		[CompilerGenerated]
		add
		{
			Action action = MvbiPwbvm4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref MvbiPwbvm4, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = MvbiPwbvm4;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref MvbiPwbvm4, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action? fIwe9MwMdG
	{
		[CompilerGenerated]
		add
		{
			Action action = ysoiGl8TUa;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref ysoiGl8TUa, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = ysoiGl8TUa;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref ysoiGl8TUa, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[SpecialName]
	public bool iQ5ee2CbWx()
	{
		if (!YMgeF54VId())
		{
			return BkDiM6V47J;
		}
		return false;
	}

	public TeamBattleOverviewForm(bool P_0 = false)
	{
		ELpeTt2BMn = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8f, FontStyle.Bold);
		oKYeA3Dir8 = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8f);
		t53e1cOYr9 = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 7.5f);
		a6WezT4a7v = "我方 · 等待战斗";
		IHsibtVtFl = new List<(Rectangle, string)>();
		q0wiySODbQ = new DelayedTooltipController();
		fHSiSh93rJ = 1;
		QaQiJRC1QS = new System.Windows.Forms.Timer
		{
			Interval = 15
		};
		aGfiYbjhZ8 = 1f;
		eIyiFwtc6T = new BattlePetCardRenderer();
		HSfiaollZ6 = new Dictionary<int, Font>();
		dk9iHKqDFc = P_0;
		if (P_0)
		{
			base.TopLevel = false;
		}
		base.AutoScaleMode = AutoScaleMode.None;
		base.FormBorderStyle = FormBorderStyle.None;
		Text = "本阵点兵 · 奶龙微端";
		base.ShowInTaskbar = !P_0;
		base.MaximizeBox = false;
		base.MinimizeBox = true;
		base.StartPosition = FormStartPosition.Manual;
		base.TopMost = false;
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		base.ClientSize = new Size(irIeZnEr2A(), Wf0emgj0ms());
		Iw4iDpKdJt = Wf0emgj0ms();
		QaQiJRC1QS.Tick += delegate
		{
			n2TeGIqe83();
		};
		ICOigWGXQ0 = new AnimationFrameTicker(delegate(int beLyl0vef1p)
		{
			eIyiFwtc6T.beLyl0vef1p = beLyl0vef1p;
			Invalidate();
		});
	}

	protected override void OnHandleCreated(EventArgs P_0)
	{
		base.OnHandleCreated(P_0);
		if (!dk9iHKqDFc)
		{
			WindowCornerStyle.NUDylxubD2Y(base.Handle);
		}
	}

	public void tVv4sRsndE(float P_0)
	{
		P_0 = UiScaleManager.UMdyFOqwu84(P_0);
		if (!(Math.Abs(P_0 - aGfiYbjhZ8) < 0.001f))
		{
			aGfiYbjhZ8 = P_0;
			Tnh414PM1y();
		}
	}

	internal void af14TSMxV2(int P_0)
	{
		if (dk9iHKqDFc && Vg2i4gjAoL != P_0)
		{
			Vg2i4gjAoL = P_0;
			Tnh414PM1y();
		}
	}

	internal Size MAV4Ae0uDx(int P_0)
	{
		return LineupGridLayout.UvuHvSKus6O(P_0, aGfiYbjhZ8, nLJiiqDTdH).YrXHvx9JdJo(aGfiYbjhZ8);
	}

	private void Tnh414PM1y()
	{
		q0wiySODbQ.goYozcp2wv(this);
		ICOigWGXQ0.CancelPendingSelection();
		base.ClientSize = SRxeB2FkCX().YrXHvx9JdJo(aGfiYbjhZ8);
		Iw4iDpKdJt = base.ClientSize.Height;
		if (bW0iOuXVmm)
		{
			base.Height = (int)Math.Round(22f * aGfiYbjhZ8);
		}
		Invalidate();
	}

	private Rectangle Lte4fNR4Nu(Rectangle P_0)
	{
		return new Rectangle((int)Math.Round((float)P_0.X * aGfiYbjhZ8), (int)Math.Round((float)P_0.Y * aGfiYbjhZ8), (int)Math.Round((float)P_0.Width * aGfiYbjhZ8), (int)Math.Round((float)P_0.Height * aGfiYbjhZ8));
	}

	private Font J154zPFihW(Font P_0)
	{
		return new Font(P_0.FontFamily, P_0.Size * aGfiYbjhZ8, P_0.Style, P_0.Unit);
	}

	private Point FOSebBXL7b(Point P_0)
	{
		if (!(Math.Abs(aGfiYbjhZ8 - 1f) < 0.001f))
		{
			return new Point((int)Math.Round((float)P_0.X / aGfiYbjhZ8), (int)Math.Round((float)P_0.Y / aGfiYbjhZ8));
		}
		return P_0;
	}

	public void j2IeywJqAi(Form P_0)
	{
		if (ibFioeG5NJ != P_0)
		{
			ibFioeG5NJ = P_0;
			P_0.Move += delegate
			{
				mEDeH7QNna();
			};
			P_0.Resize += delegate
			{
				mEDeH7QNna();
			};
			BkDiM6V47J = true;
			fHSiSh93rJ = 1;
			ulJixdb9Pc = 34;
			mEDeH7QNna();
		}
	}

	public void l41egwpQvy()
	{
		if (BkDiM6V47J)
		{
			mEDeH7QNna();
		}
	}

	[SpecialName]
	[CompilerGenerated]
	public bool YMgeF54VId()
	{
		return LmmieM3EIp;
	}

	[SpecialName]
	[CompilerGenerated]
	public void Gyye72EQny(bool P_0)
	{
		LmmieM3EIp = P_0;
	}

	private void mEDeH7QNna()
	{
		if (!YMgeF54VId() && BkDiM6V47J && ibFioeG5NJ != null && !ibFioeG5NJ.IsDisposed)
		{
			Rectangle workingArea = Screen.FromControl(ibFioeG5NJ).WorkingArea;
			int num = ((fHSiSh93rJ > 0) ? (ibFioeG5NJ.Right + 1) : (ibFioeG5NJ.Left - base.Width - 1));
			bool flag = num < ibFioeG5NJ.Right && num + base.Width > ibFioeG5NJ.Left;
			if (num + base.Width > workingArea.Right)
			{
				num = workingArea.Right - base.Width;
			}
			if (num < workingArea.Left)
			{
				num = workingArea.Left;
			}
			bool flag2 = flag | (num < ibFioeG5NJ.Right && num + base.Width > ibFioeG5NJ.Left);
			int val = ibFioeG5NJ.Top + ulJixdb9Pc;
			if (flag2)
			{
				val = Math.Max(val, ibFioeG5NJ.Top + 34);
			}
			val = Math.Max(workingArea.Top, Math.Min(val, workingArea.Bottom - base.Height));
			base.Location = new Point(num, val);
		}
	}

	private void vsqe0YIwI3()
	{
		if (ibFioeG5NJ == null)
		{
			return;
		}
		if (base.Top < ibFioeG5NJ.Bottom && base.Bottom > ibFioeG5NJ.Top)
		{
			int num = Math.Abs(base.Left - (ibFioeG5NJ.Right + 1));
			int num2 = Math.Abs(ibFioeG5NJ.Left - base.Width - 1 - base.Left);
			if (num <= 26 && num <= num2)
			{
				BkDiM6V47J = true;
				fHSiSh93rJ = 1;
				ulJixdb9Pc = base.Top - ibFioeG5NJ.Top;
				mEDeH7QNna();
			}
			else if (num2 <= 26)
			{
				BkDiM6V47J = true;
				fHSiSh93rJ = -1;
				ulJixdb9Pc = base.Top - ibFioeG5NJ.Top;
				mEDeH7QNna();
			}
			else
			{
				BkDiM6V47J = false;
			}
		}
		else
		{
			BkDiM6V47J = false;
		}
	}

	protected override void OnMouseDown(MouseEventArgs P_0)
	{
		base.OnMouseDown(P_0);
		if (P_0.Button != MouseButtons.Left)
		{
			return;
		}
		j1miuKeJ52 = 0;
		Point pt = FOSebBXL7b(P_0.Location);
		if (!dk9iHKqDFc && Anei0Or0KH.Contains(pt))
		{
			j1miuKeJ52 = 1;
			base.Capture = true;
			return;
		}
		q0wiySODbQ.goYozcp2wv(this);
		if (!dk9iHKqDFc)
		{
			WfSicemKbn = true;
			iq4ir4cNpj = false;
			elhi5euS7e = PointToScreen(P_0.Location);
			EDciLB9SVr = base.Location;
		}
		base.Capture = true;
		if (bW0iOuXVmm)
		{
			return;
		}
		int num = 0;
		while (!Tt0eMNXtA3(num).Contains(pt))
		{
			num++;
			if (num >= 6)
			{
				return;
			}
		}
		ICOigWGXQ0.ScheduleCardSelection(lCuef3TlmH, num);
	}

	protected override void OnMouseMove(MouseEventArgs P_0)
	{
		base.OnMouseMove(P_0);
		if (WfSicemKbn && base.Capture)
		{
			q0wiySODbQ.goYozcp2wv(this);
			if (ICOigWGXQ0.WasSelectionApplied())
			{
				return;
			}
			Point point = PointToScreen(P_0.Location);
			int num = point.X - elhi5euS7e.X;
			int num2 = point.Y - elhi5euS7e.Y;
			if (iq4ir4cNpj || Math.Abs(num) + Math.Abs(num2) > 3)
			{
				ICOigWGXQ0.CancelPendingSelection();
				if (!iq4ir4cNpj)
				{
					iq4ir4cNpj = true;
					BkDiM6V47J = false;
					ysoiGl8TUa?.Invoke();
				}
				base.Location = new Point(EDciLB9SVr.X + num, EDciLB9SVr.Y + num2);
			}
		}
		else
		{
			q0wiySODbQ.JSWoAUWs1t(this, EILeEs01To(P_0.Location), aGfiYbjhZ8);
		}
	}

	protected override void OnMouseLeave(EventArgs P_0)
	{
		q0wiySODbQ.goYozcp2wv(this);
		base.OnMouseLeave(P_0);
	}

	private string? EILeEs01To(Point P_0)
	{
		P_0 = FOSebBXL7b(P_0);
		for (int i = 0; i < 6; i++)
		{
			Rectangle rectangle = Tt0eMNXtA3(i);
			if (rectangle.Contains(P_0))
			{
				Rectangle r = ClientControlLayoutDefaults.j3xyH3CtlMi[i].iktyHGCL7YQ.R;
				Point p_ = new Point(r.X + (P_0.X - rectangle.X), r.Y + (P_0.Y - rectangle.Y));
				return eIyiFwtc6T.cYlyVtpjeRU(p_);
			}
		}
		foreach (var (rectangle2, result) in IHsibtVtFl)
		{
			if (rectangle2.Contains(P_0))
			{
				return result;
			}
		}
		return null;
	}

	internal void Sh0eu7ngDG()
	{
		if (q0wiySODbQ.nSDMyUv1bS() == this)
		{
			q0wiySODbQ.JSWoAUWs1t(this, EILeEs01To(PointToClient(System.Windows.Forms.Cursor.Position)), aGfiYbjhZ8);
		}
	}

	protected override void OnMouseUp(MouseEventArgs P_0)
	{
		base.OnMouseUp(P_0);
		if (P_0.Button != MouseButtons.Left)
		{
			return;
		}
		ICOigWGXQ0.CancelPendingSelection();
		if (j1miuKeJ52 == 0)
		{
			if (WfSicemKbn)
			{
				WfSicemKbn = false;
				base.Capture = false;
				if (iq4ir4cNpj)
				{
					Func<bool> func = xjye4nYIO4;
					if (func == null || !func())
					{
						vsqe0YIwI3();
					}
				}
			}
			else if (dk9iHKqDFc)
			{
				base.Capture = false;
			}
		}
		else
		{
			int num = j1miuKeJ52;
			j1miuKeJ52 = 0;
			base.Capture = false;
			if (num != 1)
			{
				MvbiPwbvm4?.Invoke();
			}
			else
			{
				JnyiKSnoYF?.Invoke();
			}
		}
	}

	protected override void OnMouseCaptureChanged(EventArgs P_0)
	{
		if (!base.Capture)
		{
			ICOigWGXQ0?.CancelPendingSelection();
		}
		base.OnMouseCaptureChanged(P_0);
	}

	public void ufReKmf6Dn()
	{
		if (!bW0iOuXVmm)
		{
			if (base.Height < Iw4iDpKdJt)
			{
				base.Height = Iw4iDpKdJt;
			}
		}
		else
		{
			CtPePro0SM();
		}
	}

	[SpecialName]
	public bool N5rea3B6F3()
	{
		return bW0iOuXVmm;
	}

	[SpecialName]
	public int o8CeV2q5VS()
	{
		return Iw4iDpKdJt;
	}

	[SpecialName]
	internal Size gNpeIQTkE8()
	{
		return new Size((int)Math.Round((float)irIeZnEr2A() * aGfiYbjhZ8), Iw4iDpKdJt);
	}

	[SpecialName]
	internal int eyveqHsW8U()
	{
		return Wf0emgj0ms();
	}

	private void CtPePro0SM()
	{
		bW0iOuXVmm = !bW0iOuXVmm;
		cS3idlsLKN = Iw4iDpKdJt;
		QaQiJRC1QS.Start();
	}

	private void n2TeGIqe83()
	{
		int value = cS3idlsLKN - base.Height;
		if (Math.Abs(value) <= 8)
		{
			base.Height = cS3idlsLKN;
			QaQiJRC1QS.Stop();
			Invalidate();
		}
		else
		{
			base.Height += Math.Sign(value) * Math.Max(8, Math.Abs(value) / 3);
		}
	}

	public void aope6UC3l7(BattlePetCardViewModel[]? cards, string P_1)
	{
		lCuef3TlmH = ((cards != null && cards.Length != 0) ? cards : null);
		a6WezT4a7v = P_1;
		int num = BattlePetCardRenderer.vfByVIODOLx(lCuef3TlmH);
		if (num != nLJiiqDTdH)
		{
			nLJiiqDTdH = num;
			Tnh414PM1y();
		}
		if (base.Visible)
		{
			Invalidate();
		}
	}

	public void z4meoLOBgT(Rectangle P_0)
	{
		Rectangle workingArea = Screen.FromRectangle(P_0).WorkingArea;
		int num = P_0.Right + 6;
		if (num + base.Width > workingArea.Right)
		{
			num = P_0.Left - base.Width - 6;
		}
		if (num < workingArea.Left)
		{
			num = workingArea.Right - base.Width;
		}
		int y = Math.Max(workingArea.Top, Math.Min(P_0.Top, workingArea.Bottom - base.Height));
		base.Location = new Point(num, y);
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		Graphics graphics = P_0.Graphics;
		using (SolidBrush brush = new SolidBrush(ClientThemeManager.HW2yH1waNlv(ClientThemeManager.XH1y0BxwOkV)))
		{
			graphics.FillRectangle(brush, base.ClientRectangle);
		}
		if (ClientSkinPalette.HasSkin)
		{
			ClientSkinPalette.DrawBackground(graphics, base.ClientRectangle);
		}
		graphics.SmoothingMode = SmoothingMode.None;
		IHsibtVtFl.Clear();
		bool flag = Math.Abs(aGfiYbjhZ8 - 1f) >= 0.001f;
		bool flag2 = flag && !GdiTextRenderer.zZxylqxPknd();
		GraphicsState gstate = graphics.Save();
		bool onhyE6hUXmo = ClientThemeManager.onhyE6hUXmo;
		if (flag)
		{
			graphics.ScaleTransform(aGfiYbjhZ8, aGfiYbjhZ8);
			ClientThemeManager.onhyE6hUXmo = true;
		}
		try
		{
			Rectangle p_ = new Rectangle(0, 0, irIeZnEr2A(), 22);
			ClientThemeManager.caEy0MiDoZg(graphics, ClientThemeManager.V4Ry03HliVo, p_);
			ClientThemeManager.LDNy0SFnJZh(graphics, ClientThemeManager.pRNy0lcxtcS, 0, p_.Bottom - 1, p_.Width, 1);
			Anei0Or0KH = new Rectangle(p_.Width - 22, 3, 18, 18);
			if (!dk9iHKqDFc)
			{
				if (ClientSkinPalette.HasSkin)
				{
					ClientSkinPalette.DrawSurface(graphics, Anei0Or0KH, ClientSkinPalette.Card, 5);
				}
				using Font font = (flag2 ? J154zPFihW(ClientThemeManager.xkcyEbAWtZs) : null);
				GdiTextRenderer.UIMyl52PwQ2(graphics, "×", font ?? ClientThemeManager.xkcyEbAWtZs, flag2 ? Lte4fNR4Nu(Anei0Or0KH) : Anei0Or0KH, ClientThemeManager.vE9yHfQ4kRh(Color.FromArgb(51, 51, 51)), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
			}
			Rectangle rectangle = new Rectangle(6, 0, p_.Width - 48, p_.Height);
			using (Font font2 = (flag2 ? J154zPFihW(ClientThemeManager.xkcyEbAWtZs) : null))
			{
				GdiTextRenderer.UIMyl52PwQ2(graphics, a6WezT4a7v, font2 ?? ClientThemeManager.xkcyEbAWtZs, flag2 ? Lte4fNR4Nu(rectangle) : rectangle, ClientThemeManager.vE9yHfQ4kRh(Color.FromArgb(51, 51, 51)), TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
			}
			pGheS4NWu1(graphics);
		}
		finally
		{
			ClientThemeManager.onhyE6hUXmo = onhyE6hUXmo;
			graphics.Restore(gstate);
		}
	}

	[SpecialName]
	private LineupGridLayout SRxeB2FkCX()
	{
		if (!dk9iHKqDFc || Vg2i4gjAoL <= 0)
		{
			return LineupGridLayout.J0IHvMh3pqB(nLJiiqDTdH);
		}
		return LineupGridLayout.UvuHvSKus6O(Vg2i4gjAoL, aGfiYbjhZ8, nLJiiqDTdH);
	}

	[SpecialName]
	private int irIeZnEr2A()
	{
		return SRxeB2FkCX().mJsHvLxR1cW();
	}

	[SpecialName]
	private int Wf0emgj0ms()
	{
		return SRxeB2FkCX().IKkHv7CLNPN();
	}

	private Rectangle Tt0eMNXtA3(int P_0)
	{
		return SRxeB2FkCX().PQHHvcrrXf9(P_0);
	}

	private void pGheS4NWu1(Graphics P_0)
	{
		eIyiFwtc6T.Cards = lCuef3TlmH;
		eIyiFwtc6T.udoylggr09r = nLJiiqDTdH;
		eIyiFwtc6T.HJFylE04nwH = false;
		eIyiFwtc6T.AQEylHbdxiQ = -1;
		eIyiFwtc6T.TdZyVwMooeI();
		TextRenderingHint textRenderingHint = P_0.TextRenderingHint;
		bool aTsyEGDDJNF = ClientThemeManager.aTsyEGDDJNF;
		P_0.TextRenderingHint = (GdiTextRenderer.zZxylqxPknd() ? TextRenderingHint.AntiAliasGridFit : TextRenderingHint.ClearTypeGridFit);
		ClientThemeManager.aTsyEGDDJNF = true;
		try
		{
			for (int i = 0; i < 6; i++)
			{
				Rectangle r = ClientControlLayoutDefaults.j3xyH3CtlMi[i].iktyHGCL7YQ.R;
				Rectangle rectangle = Tt0eMNXtA3(i);
				GraphicsState gstate = P_0.Save();
				P_0.TranslateTransform(rectangle.X - r.X, rectangle.Y - r.Y);
				eIyiFwtc6T.NQkyVhKmSRN(P_0, i);
				P_0.Restore(gstate);
			}
		}
		finally
		{
			ClientThemeManager.aTsyEGDDJNF = aTsyEGDDJNF;
			P_0.TextRenderingHint = textRenderingHint;
		}
	}

	private void bnIexf4EYW(Graphics P_0, int P_1, BattlePetCardViewModel? vm)
	{
		string text = null;
		Color p_ = default(Color);
		string text2 = null;
		Color color = default(Color);
		Rectangle p_2 = default(Rectangle);
		Rectangle rectangle = default(Rectangle);
		LinearGradientBrush linearGradientBrush = null;
		PpLevel ppLevel = PpLevel.Unknown;
		bool flag = false;
		Rectangle p_3 = default(Rectangle);
		string text3 = null;
		Rectangle p_4 = default(Rectangle);
		Image image = null;
		int num = 0;
		Color p_5 = default(Color);
		Rectangle rectangle2 = default(Rectangle);
		string text4 = null;
		Color color2 = default(Color);
		int num2 = 0;
		SkillBlindKind P_2 = SkillBlindKind.Uses;
		string text5 = null;
		string p_6 = null;
		int num3 = 0;
		Size size = default(Size);
		int num4 = 0;
		SolidBrush solidBrush = null;
		while (true)
		{
			Rectangle card = FloatGrid.Cell(P_1);
			while (true)
			{
				ClientThemeManager.LDNy0SFnJZh(P_0, ClientThemeManager.oluy0jZkiRd, card.X + 1, card.Y + 1, card.Width - 2, card.Height - 2);
				ClientThemeManager.LDNy0SFnJZh(P_0, Color.White, card.X + 1, card.Y + 1, card.Width - 2, 1);
				while (true)
				{
					ClientThemeManager.LDNy0SFnJZh(P_0, Color.White, card.X + 1, card.Y + card.Height - 2, card.Width - 2, 1);
					while (true)
					{
						ClientThemeManager.LDNy0SFnJZh(P_0, Color.White, card.X + 1, card.Y + 1, 1, card.Height - 2);
						ClientThemeManager.LDNy0SFnJZh(P_0, Color.White, card.X + card.Width - 1, card.Y + 1, 1, card.Height - 2);
						while (true)
						{
							IL_018c:
							ClientThemeManager.LDNy0SFnJZh(P_0, ClientThemeManager.USOy0Zv3DHP, card.X, card.Y, card.Width - 1, 1);
							while (true)
							{
								IL_01b7:
								ClientThemeManager.LDNy0SFnJZh(P_0, ClientThemeManager.USOy0Zv3DHP, card.X, card.Y + card.Height - 2, card.Width - 1, 1);
								while (true)
								{
									IL_01ef:
									ClientThemeManager.LDNy0SFnJZh(P_0, ClientThemeManager.USOy0Zv3DHP, card.X, card.Y, 1, card.Height - 1);
									while (true)
									{
										IL_021a:
										ClientThemeManager.LDNy0SFnJZh(P_0, ClientThemeManager.USOy0Zv3DHP, card.X + card.Width - 2, card.Y, 1, card.Height - 1);
										while (true)
										{
											IL_024f:
											if (vm == null)
											{
												return;
											}
											while (true)
											{
												IL_0269:
												if (vm.IsHealingTarget)
												{
													goto IL_0e66;
												}
												goto IL_0285;
												IL_0285:
												while (true)
												{
													IL_0285_2:
													Rectangle p_7 = FloatCard.TitleBand(card);
													while (true)
													{
														IL_0295:
														ClientThemeManager.caEy0MiDoZg(P_0, WAaepxjciM, p_7);
														while (true)
														{
															IL_02aa:
															ClientThemeManager.LDNy0SFnJZh(P_0, v7WesE1hBl, p_7.X, p_7.Bottom - 1, p_7.Width, 1);
															Rectangle rectangle3 = FloatCard.Title(card);
															if (vm.StatusTooltip.Length > 0)
															{
																IHsibtVtFl.Add((rectangle3, vm.StatusTooltip));
															}
															TextFormatFlags textFormatFlags = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | GdiTextRenderer.DvKylIwC64F();
															if (!vm.IsHealingTarget)
															{
																goto IL_0d1e;
															}
															goto IL_0d33;
															IL_0d1e:
															if (vm.HasReceivedHealing)
															{
																goto IL_0d33;
															}
															goto IL_032f;
															IL_0d69:
															DpiTextMetrics.erUyMgry6Mk(P_0, text5, ELpeTt2BMn, new Rectangle(rectangle3.X, rectangle3.Y, num3 + 1, rectangle3.Height), ClientThemeManager.vE9yHfQ4kRh(Color.Black), textFormatFlags);
															goto IL_0de8;
															IL_0d33:
															(text5, p_6) = BattleLogPrefixParser.XCXOjoykRX(vm.DisplayName);
															goto IL_0d50;
															IL_0d50:
															if (string.IsNullOrEmpty(text5))
															{
																num3 = 0;
																goto IL_0de8;
															}
															goto IL_0da5;
															IL_032f:
															DpiTextMetrics.erUyMgry6Mk(P_0, vm.DisplayName, ELpeTt2BMn, rectangle3, ClientThemeManager.vE9yHfQ4kRh(Color.Black), textFormatFlags);
															goto IL_035a;
															IL_0da5:
															size = DpiTextMetrics.sHdyMunLNbL(P_0, text5, ELpeTt2BMn, new Size(int.MaxValue, rectangle3.Height), textFormatFlags);
															goto IL_0dcb;
															IL_0dcb:
															num3 = size.Width;
															goto IL_0dd7;
															IL_0dd7:
															if (num3 > 0)
															{
																goto IL_0d69;
															}
															goto IL_0de8;
															IL_0de8:
															num4 = rectangle3.X + num3;
															goto IL_0df7;
															IL_0df7:
															DpiTextMetrics.erUyMgry6Mk(P_0, p_6, ELpeTt2BMn, new Rectangle(num4, rectangle3.Y, Math.Max(1, rectangle3.Right - num4), rectangle3.Height), ClientThemeManager.vE9yHfQ4kRh(Color.FromArgb(0, 60, 143)), textFormatFlags);
															goto IL_035a;
															IL_035a:
															while (true)
															{
																IL_035a_2:
																int num5 = 0;
																while (true)
																{
																	if (num5 >= 4)
																	{
																		goto IL_07fd;
																	}
																	text = vm.SkillNames[num5];
																	goto IL_0390;
																	IL_0384:
																	num5++;
																	continue;
																	IL_0390:
																	if (!string.IsNullOrEmpty(text))
																	{
																		goto IL_03a5;
																	}
																	goto IL_0424;
																	IL_0424:
																	if (string.IsNullOrEmpty(text))
																	{
																		goto IL_044e;
																	}
																	if (!vm.IsControlSkill[num5])
																	{
																		goto IL_045b;
																	}
																	goto IL_07f0;
																	IL_0897:
																	Color color3;
																	color = color3;
																	goto IL_0941;
																	IL_045b:
																	int num6;
																	if (!vm.IsDamagingSkill[num5])
																	{
																		num6 = 34;
																		goto IL_04a2;
																	}
																	Color color4 = Color.FromArgb(138, 43, 18);
																	goto IL_0c8e;
																	IL_044e:
																	text2 = vm.SkillPpLabels[num5];
																	goto IL_048a;
																	IL_04a2:
																	int num7 = num6;
																	while (true)
																	{
																		switch (num7)
																		{
																		case 80:
																			break;
																		case 21:
																			goto IL_018c;
																		case 42:
																			goto IL_01b7;
																		case 35:
																			goto IL_01ef;
																		case 67:
																			goto IL_021a;
																		case 6:
																			goto IL_024f;
																		case 54:
																			goto IL_0269;
																		case 57:
																			goto IL_0285_2;
																		case 79:
																			goto IL_0295;
																		case 9:
																			goto IL_02aa;
																		case 50:
																		case 75:
																			goto IL_032f;
																		case 36:
																			goto IL_035a_2;
																		case 27:
																		case 41:
																			goto IL_0384;
																		case 49:
																			goto IL_0390;
																		default:
																			goto IL_03a5;
																		case 30:
																			goto IL_03cc;
																		case 20:
																			goto IL_03d9;
																		case 45:
																			goto IL_03f2;
																		case 19:
																			goto IL_0424;
																		case 4:
																		case 26:
																			goto IL_044e;
																		case 53:
																			goto IL_045b;
																		case 18:
																			goto IL_048a;
																		case 12:
																		case 23:
																		case 46:
																			return;
																		case 1071:
																			continue;
																		case 78:
																			goto IL_07c2;
																		case 72:
																			goto IL_07f0;
																		case 13:
																			goto IL_07fd;
																		case 15:
																			goto IL_0809;
																		case 56:
																			goto IL_0847;
																		case 34:
																			goto IL_0858;
																		case 70:
																			goto IL_086e;
																		case 76:
																			goto IL_08a2;
																		case 43:
																			goto IL_0922;
																		case 39:
																			goto IL_0941;
																		case 59:
																			goto IL_0974;
																		case 83:
																			goto IL_0993;
																		case 71:
																			goto IL_099f;
																		case 64:
																			goto IL_09b0;
																		case 66:
																			goto IL_09c3;
																		case 11:
																			goto IL_09ce;
																		case 51:
																			goto IL_09e6;
																		case 2:
																			goto IL_09ef;
																		case 55:
																			goto IL_0a05;
																		case 3:
																			goto IL_0a11;
																		case 14:
																			goto IL_0a22;
																		case 17:
																			goto IL_0a38;
																		case 47:
																			goto IL_0a5d;
																		case 90:
																			goto IL_0a87;
																		case 10:
																			goto IL_0aac;
																		case 73:
																			goto IL_0ad3;
																		case 31:
																			goto IL_0adc;
																		case 33:
																		case 69:
																			goto IL_0b15;
																		case 7:
																			goto IL_0b3a;
																		case 63:
																			goto IL_0b8f;
																		case 61:
																			goto IL_0bb7;
																		case 58:
																			goto IL_0bea;
																		case 38:
																			goto IL_0bf8;
																		case 52:
																			goto IL_0c2f;
																		case 0:
																			goto IL_0c47;
																		case 5:
																			goto IL_0c55;
																		case 60:
																			goto IL_0c66;
																		case 29:
																		case 68:
																			goto IL_0c74;
																		case 74:
																			goto IL_0c80;
																		case 22:
																			goto IL_0c95;
																		case 1:
																			goto IL_0ca4;
																		case 82:
																			goto IL_0d1e;
																		case 8:
																		case 81:
																			goto IL_0d33;
																		case 77:
																			goto IL_0d50;
																		case 32:
																			goto IL_0d69;
																		case 62:
																			goto IL_0da5;
																		case 16:
																			goto IL_0dcb;
																		case 40:
																			goto IL_0dd7;
																		case 28:
																			goto IL_0df7;
																		case 65:
																			goto IL_0e66;
																		case 37:
																			goto IL_0e85;
																		case 44:
																			goto end_IL_012a;
																		case 24:
																			goto end_IL_0fcc;
																		case 25:
																			goto end_IL_0fd9;
																		}
																		break;
																	}
																	break;
																	IL_0c80:
																	ppLevel = PpReadout.Classify(text2);
																	goto IL_07c2;
																	IL_0858:
																	color4 = Color.FromArgb(30, 79, 138);
																	goto IL_0c8e;
																	IL_07fd:
																	p_2 = FloatCard.MarksRule(card);
																	goto IL_0809;
																	IL_0809:
																	ClientThemeManager.caEy0MiDoZg(P_0, Color.FromArgb(226, 226, 226), p_2);
																	w5xecDrHQ9(P_0, FloatCard.Badges(card), vm.Badges);
																	rectangle = FloatCard.Percent(card);
																	goto IL_0847;
																	IL_0847:
																	ClientThemeManager.caEy0MiDoZg(P_0, ClientThemeManager.Wipy0RBDAgW, rectangle);
																	goto IL_086e;
																	IL_086e:
																	if (vm.HealthPercent > 0)
																	{
																		linearGradientBrush = new LinearGradientBrush(rectangle, ClientThemeManager.ekTy0NBjrv8, ClientThemeManager.bqRy02uppba, LinearGradientMode.Horizontal);
																		goto IL_08a2;
																	}
																	goto IL_08c4;
																	IL_07c2:
																	if (!vm.IsConversionTarget)
																	{
																		goto IL_0974;
																	}
																	color = Color.FromArgb(139, 47, 181);
																	goto IL_0941;
																	IL_08a2:
																	try
																	{
																		P_0.FillRectangle(linearGradientBrush, rectangle);
																	}
																	finally
																	{
																		((IDisposable)linearGradientBrush)?.Dispose();
																	}
																	goto IL_08c4;
																	IL_08c4:
																	DpiTextMetrics.erUyMgry6Mk(P_0, Math.Clamp(vm.HealthPercent, 0, 100) + "%", t53e1cOYr9, rectangle, ClientThemeManager.vE9yHfQ4kRh((vm.HealthPercent > 0) ? Color.White : Color.FromArgb(102, 102, 102)), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | GdiTextRenderer.DvKylIwC64F());
																	goto IL_0993;
																	IL_0922:
																	if ((uint)(ppLevel - 1) <= 1u)
																	{
																		flag = true;
																		goto IL_0b15;
																	}
																	goto IL_09e6;
																	IL_0941:
																	Color p_8 = color;
																	DpiTextMetrics.erUyMgry6Mk(P_0, text2, t53e1cOYr9, FloatCard.SkillPp(card, num5), ClientThemeManager.vE9yHfQ4kRh(p_8), TextFormatFlags.NoPrefix | TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | GdiTextRenderer.DvKylIwC64F());
																	goto IL_0384;
																	IL_0974:
																	bool flag2 = vm.HighlightPp[num5];
																	if (!flag2)
																	{
																		goto IL_0922;
																	}
																	goto IL_0b1c;
																	IL_0993:
																	p_3 = FloatCard.HpText(card);
																	goto IL_099f;
																	IL_099f:
																	ClientThemeManager.caEy0MiDoZg(P_0, ClientThemeManager.FIky0hwhfRX, p_3);
																	goto IL_09b0;
																	IL_09b0:
																	J30erhhsmU(P_0, vm.HealthText, p_3);
																	goto IL_09c3;
																	IL_09c3:
																	text3 = vm.PortraitPath;
																	goto IL_09ce;
																	IL_09ce:
																	if (text3 == null)
																	{
																		num6 = 73;
																		goto IL_04a2;
																	}
																	goto IL_09ef;
																	IL_09e6:
																	flag = false;
																	goto IL_0b15;
																	IL_09ef:
																	p_4 = Rectangle.Inflate(FloatCard.Icon(card), 2, 2);
																	goto IL_0a05;
																	IL_0a05:
																	image = ax1eLg6DH0(text3);
																	goto IL_0a11;
																	IL_0a11:
																	if (image == null)
																	{
																		goto IL_0a38;
																	}
																	goto IL_0a22;
																	IL_0a22:
																	TransparentIconRenderer.PWZoZC29vC(P_0, p_4, text3, image, vm.IsDefeated);
																	goto IL_0a38;
																	IL_0a38:
																	ClientThemeManager.rjIyHzZyWZ1(P_0, Color.Black, p_4.X, p_4.Y, p_4.Width, 1);
																	goto IL_0a5d;
																	IL_0a5d:
																	ClientThemeManager.rjIyHzZyWZ1(P_0, Color.Black, p_4.X, p_4.Bottom - 1, p_4.Width, 1);
																	goto IL_0a87;
																	IL_0a87:
																	ClientThemeManager.rjIyHzZyWZ1(P_0, Color.Black, p_4.X, p_4.Y, 1, p_4.Height);
																	goto IL_0aac;
																	IL_0aac:
																	ClientThemeManager.rjIyHzZyWZ1(P_0, Color.Black, p_4.Right - 1, p_4.Y, 1, p_4.Height);
																	goto IL_0ad3;
																	IL_0ad3:
																	num = 0;
																	goto IL_0adc;
																	IL_0adc:
																	if (num < 3)
																	{
																		goto IL_0bea;
																	}
																	if (vm.IsHighlighted)
																	{
																		p_5 = Color.FromArgb(255, 154, 31);
																		goto IL_0b3a;
																	}
																	return;
																	IL_0bea:
																	rectangle2 = FloatCard.Equip(card, num);
																	goto IL_0bf8;
																	IL_0bf8:
																	ClientThemeManager.caEy0MiDoZg(P_0, Color.FromArgb(127, 64, 0), Rectangle.Inflate(rectangle2, 1, 1));
																	ClientThemeManager.caEy0MiDoZg(P_0, Color.FromArgb(255, 192, 127), rectangle2);
																	goto IL_0c2f;
																	IL_0c2f:
																	if (num < vm.EquipmentIcons.Length)
																	{
																		goto IL_0c47;
																	}
																	goto IL_0c74;
																	IL_0c47:
																	text4 = vm.EquipmentIcons[num];
																	goto IL_0c55;
																	IL_0c55:
																	if (text4 != null)
																	{
																		goto IL_0c66;
																	}
																	goto IL_0c74;
																	IL_0c66:
																	VfTe5X2URK(P_0, rectangle2, text4);
																	goto IL_0c74;
																	IL_0c74:
																	num++;
																	goto IL_0adc;
																	IL_0b15:
																	flag2 = flag;
																	goto IL_0b1c;
																	IL_0b1c:
																	if (!flag2)
																	{
																		goto IL_03cc;
																	}
																	color3 = ClientThemeManager.WuBy0XNRTbA;
																	goto IL_0897;
																	IL_0b3a:
																	ClientThemeManager.LDNy0SFnJZh(P_0, p_5, card.X + 1, card.Y + 1, card.Width - 2, 2);
																	ClientThemeManager.LDNy0SFnJZh(P_0, p_5, card.X + 1, card.Y + card.Height - 3, card.Width - 2, 2);
																	goto IL_0b8f;
																	IL_0b8f:
																	ClientThemeManager.LDNy0SFnJZh(P_0, p_5, card.X + 1, card.Y + 1, 2, card.Height - 2);
																	goto IL_0bb7;
																	IL_0bb7:
																	ClientThemeManager.LDNy0SFnJZh(P_0, p_5, card.X + card.Width - 3, card.Y + 1, 2, card.Height - 2);
																	return;
																	IL_03a5:
																	if (!vm.IsDamagingSkill[num5])
																	{
																		goto IL_03d9;
																	}
																	Color color5 = Color.FromArgb(200, 102, 0);
																	goto IL_03ec;
																	IL_03d9:
																	color5 = Color.FromArgb(30, 111, 200);
																	goto IL_03ec;
																	IL_03cc:
																	color3 = Color.Black;
																	goto IL_0897;
																	IL_03ec:
																	p_ = color5;
																	goto IL_03f2;
																	IL_03f2:
																	Rectangle rectangle4 = FloatCard.SkillName(card, num5);
																	ClientThemeManager.LDNy0SFnJZh(P_0, p_, rectangle4.X - 3, rectangle4.Y + 4, 2, rectangle4.Height - 8);
																	goto IL_0424;
																	IL_048a:
																	if (string.IsNullOrEmpty(text2))
																	{
																		goto IL_0384;
																	}
																	goto IL_0c80;
																	IL_07f0:
																	color4 = ClientThemeManager.qfDy0C9AOFC;
																	goto IL_0c8e;
																	IL_0c8e:
																	color2 = color4;
																	goto IL_0c95;
																	IL_0c95:
																	num2 = vm.GetBlindCount(num5, out P_2);
																	goto IL_0ca4;
																	IL_0ca4:
																	if (num2 != 0)
																	{
																		SkillBlindTextRenderer.sOXydOefkGJ(P_0, text, num2, FloatCard.SkillName(card, num5), color2, oKYeA3Dir8, P_2);
																	}
																	else
																	{
																		DpiTextMetrics.erUyMgry6Mk(P_0, text, oKYeA3Dir8, FloatCard.SkillName(card, num5), ClientThemeManager.vE9yHfQ4kRh(color2), TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | GdiTextRenderer.DvKylIwC64F());
																	}
																	goto IL_044e;
																}
																break;
															}
															break;
														}
														break;
													}
													break;
												}
												break;
												IL_0e66:
												solidBrush = new SolidBrush(ClientThemeManager.HW2yH1waNlv(Color.FromArgb(22, 0, 112, 216)));
												goto IL_0e85;
												IL_0e85:
												try
												{
													P_0.FillRectangle(solidBrush, card.X + 2, card.Y + 2, card.Width - 4, card.Height - 4);
													Color p_9 = Color.FromArgb(0, 112, 216);
													ClientThemeManager.LDNy0SFnJZh(P_0, p_9, card.X + 1, card.Y + 1, card.Width - 2, 2);
													ClientThemeManager.LDNy0SFnJZh(P_0, p_9, card.X + 1, card.Y + card.Height - 3, card.Width - 2, 2);
													ClientThemeManager.LDNy0SFnJZh(P_0, p_9, card.X + 1, card.Y + 1, 2, card.Height - 2);
													ClientThemeManager.LDNy0SFnJZh(P_0, p_9, card.X + card.Width - 3, card.Y + 1, 2, card.Height - 2);
												}
												finally
												{
													((IDisposable)solidBrush)?.Dispose();
												}
												goto IL_0285;
											}
											break;
										}
										break;
									}
									break;
								}
								break;
							}
							break;
						}
						continue;
						end_IL_012a:
						break;
					}
					continue;
					end_IL_0fcc:
					break;
				}
				continue;
				end_IL_0fd9:
				break;
			}
		}
	}

	private void w5xecDrHQ9(Graphics P_0, Rectangle P_1, List<BattleBadgeViewModel> P_2)
	{
		List<BattleBadgeViewModel> list = P_2.Where((BattleBadgeViewModel b) => b.ShowIcon).ToList();
		if (list.Count == 0)
		{
			return;
		}
		int num = BadgeLayout.Capacity(P_1.Width, P_1.Height);
		int num2 = ((list.Count <= num) ? list.Count : (num - 1));
		for (int num3 = 0; num3 < num2; num3++)
		{
			Rectangle rectangle = BadgeLayout.Slot(P_1, num3);
			BattleBadgeViewModel battleBadgeViewModel = list[num3];
			string text = battleBadgeViewModel.Icon;
			BattleBadgeRenderer.EB6oRVgXcR(P_0, rectangle, battleBadgeViewModel, (text != null) ? ax1eLg6DH0(text) : null);
			string text2 = BattleBadgeRenderer.PnAoXVWQUW(battleBadgeViewModel);
			if (text2.Length > 0)
			{
				IHsibtVtFl.Add((rectangle, text2));
			}
		}
		if (num2 < list.Count)
		{
			Rectangle rectangle2 = BadgeLayout.Slot(P_1, num2);
			BattleBadgeRenderer.JBIoQUZvgk(P_0, rectangle2, list.Count - num2);
			IHsibtVtFl.Add((rectangle2, $"还有 {list.Count - num2} 个标记未显示"));
		}
	}

	private void J30erhhsmU(Graphics P_0, string P_1, Rectangle P_2)
	{
		if (string.IsNullOrEmpty(P_1))
		{
			return;
		}
		Font p_ = t53e1cOYr9;
		int width = DpiTextMetrics.Q4HyMEc4rjB(P_1, t53e1cOYr9, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding).Width;
		int num = P_2.Width - 4;
		if (width > num && num > 0)
		{
			int num2 = (int)Math.Max(12.0, Math.Floor(t53e1cOYr9.Size * (float)num / (float)width * 2f));
			if (!HSfiaollZ6.TryGetValue(num2, out var value))
			{
				Font font = (HSfiaollZ6[num2] = new Font(t53e1cOYr9.FontFamily, (float)num2 / 2f, t53e1cOYr9.Style, GraphicsUnit.Pixel));
				value = font;
			}
			p_ = value;
		}
		if (ClientThemeManager.onhyE6hUXmo)
		{
			ClientThemeManager.AcZy0eWxiPe(P_0, P_1, p_, P_2, Color.White, P_5: true);
		}
		else
		{
			DpiTextMetrics.erUyMgry6Mk(P_0, P_1, p_, P_2, ClientThemeManager.vE9yHfQ4kRh(Color.White), TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding | GdiTextRenderer.DvKylIwC64F());
		}
	}

	private static void VfTe5X2URK(Graphics P_0, Rectangle P_1, string P_2)
	{
		Image image = ax1eLg6DH0(P_2);
		if (image != null)
		{
			PixelAlignedImageRenderer.Jl72jdLPgw(P_0, image, P_1);
		}
	}

	private static Image? ax1eLg6DH0(string P_0)
	{
		if (NamedImageCache.iaAz6eqf2V(P_0, out Image image))
		{
			return image;
		}
		if (G4DekeiU3J.TryGetValue(P_0, out var value))
		{
			return value;
		}
		Image image2 = null;
		try
		{
			using FileStream stream = File.OpenRead(Path.IsPathRooted(P_0) ? P_0 : Path.Combine(AppContext.BaseDirectory, P_0.Replace('/', Path.DirectorySeparatorChar)));
			using Image original = Image.FromStream(stream);
			image2 = new Bitmap(original);
		}
		catch
		{
		}
		if (image2 != null)
		{
			G4DekeiU3J[P_0] = image2;
		}
		return image2;
	}

	protected override void Dispose(bool P_0)
	{
		base.Dispose(P_0);
		if (P_0)
		{
			ELpeTt2BMn.Dispose();
			oKYeA3Dir8.Dispose();
			t53e1cOYr9.Dispose();
			q0wiySODbQ.Dispose();
			ICOigWGXQ0.Dispose();
			QaQiJRC1QS.Dispose();
		}
	}

	static TeamBattleOverviewForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		G4DekeiU3J = new Dictionary<string, Image>();
		WAaepxjciM = Color.FromArgb(234, 241, 251);
		v7WesE1hBl = Color.FromArgb(201, 219, 243);
	}

	[CompilerGenerated]
	private void UyAe8voIjV(object? _, EventArgs P_1)
	{
		n2TeGIqe83();
	}

	[CompilerGenerated]
	private void YK4eOZCaKa(int P_0)
	{
		eIyiFwtc6T.beLyl0vef1p = P_0;
		Invalidate();
	}

	[CompilerGenerated]
	private void UfNeDml6ml(object? _, EventArgs P_1)
	{
		mEDeH7QNna();
	}

	[CompilerGenerated]
	private void ieCeJNTUDh(object? _, EventArgs P_1)
	{
		mEDeH7QNna();
	}
}
