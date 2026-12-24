using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Pet.Recovered;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class EmergencyActionsForm : ClientSurfaceForm
{
	[CompilerGenerated]
	private sealed class CallbackScope29_0
	{
		public EmergencyActionsForm FohH29Z9sQh;

		public Action<int> zsrH2kULF7v;

		public Action ApxH2pBgIxy;

		public Action Do7H2sh8mBt;

		static CallbackScope29_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope39_0
	{
		public IReadOnlySet<int> KZKH218455y;

		public IReadOnlyList<EmergencyPetOption> wPwH2fFGiQL;

		internal bool YTUH2TO5Uge(int index)
		{
			CallbackScope39_1 CS_0024_003C_003E8__locals4 = new CallbackScope39_1();
			CS_0024_003C_003E8__locals4.n4oH9b7ADGR = index;
			if (CS_0024_003C_003E8__locals4.n4oH9b7ADGR > 0 && !KZKH218455y.Contains(CS_0024_003C_003E8__locals4.n4oH9b7ADGR))
			{
				return wPwH2fFGiQL.Any((EmergencyPetOption p) => p.qWvxCORXH4() == CS_0024_003C_003E8__locals4.n4oH9b7ADGR);
			}
			return false;
		}

		static CallbackScope39_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope39_1
	{
		public int n4oH9b7ADGR;

		static CallbackScope39_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope40_0
	{
		public int TrrH9g73Cqa;

		static CallbackScope40_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope42_0
	{
		public int k6DH90FL1iN;

		static CallbackScope42_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope43_0
	{
		public int F8TH9u3RMPA;

		public EmergencyActionsForm FQEH9Ka6FBU;

		static CallbackScope43_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope43_1
	{
		public int SYaH9GKoU3b;

		public CallbackScope43_0 RK9H96xtVgP;

		static CallbackScope43_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope43_2
	{
		public int wgnH9Mv7L4Y;

		public int weWH9Sejvd4;

		public ushort pQlH9xaSA0a;

		public EmergencyActionsForm zBVH9cHJB3v;

		static CallbackScope43_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope44_0
	{
		public Action WeAH95EaPy3;

		static CallbackScope44_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Color jG4d2Vk6b2;

	private static readonly Color katd9eXkXj;

	private readonly Func<(IReadOnlyList<EmergencyPetOption>, int, IReadOnlySet<int>, bool)> PGAdk7kgLl;

	private readonly Action<int, ushort> jjRdpfyTa5;

	private readonly Action<int, ushort> UMkdsBGN08;

	private readonly Action<int, int> nf2dTwIbNx;

	private readonly CheckBox bvodA13mjb;

	private readonly Button Cpnd19nTDj;

	private readonly Button IyAdfbac5m;

	private readonly Label olFdzavn0L;

	private readonly TableLayoutPanel IVXYbxeQ5h;

	private readonly TableLayoutPanel iocYyv3Lp4;

	private readonly Label toXYgNu8ib;

	private float CmvYHnTTos;

	private readonly TableLayoutPanel YvmY0QKOEE;

	private int z1AYEmyyJM;

	private bool g67YuFOIys;

	private bool wqkYKmxIcn;

	private bool EVbYP1PTsR;

	private EmergencyPetOption[] FmnYGvY1uw;

	private readonly HashSet<int> PT7Y6C5vxF;

	private int JnEYoMxtZt;

	private int stwYMe1d8W;

	private bool fgCYSQXEnX;

	private bool Y0uYxVkb6r;

	private readonly ToolTip LQDYcK6JL3;

	private Font? UAqYrBR34a;

	private Font? gC3Y51q2Zw;

	private int mDFdlTxkpZ(int P_0)
	{
		return (int)Math.Round((float)P_0 * CmvYHnTTos);
	}

	public EmergencyActionsForm(Func<(IReadOnlyList<EmergencyPetOption>, int, IReadOnlySet<int>, bool)> data, Action<int, ushort> P_1, Action<int> P_2, Action P_3, Action<int, ushort> P_4, Action<int, int> P_5, Action P_6)
	{
		bvodA13mjb = new CheckBox
		{
			Text = "预约执行",
			AutoSize = true
		};
		olFdzavn0L = new Label
		{
			AutoSize = false,
			TextAlign = ContentAlignment.MiddleLeft
		};
		IVXYbxeQ5h = new BufferedTableLayoutPanel
		{
			ColumnCount = 2,
			RowCount = 3
		};
		iocYyv3Lp4 = new BufferedTableLayoutPanel
		{
			ColumnCount = 2,
			RowCount = 2
		};
		toXYgNu8ib = new Label
		{
			AutoSize = false,
			AutoEllipsis = true,
			TextAlign = ContentAlignment.MiddleLeft
		};
		g67YuFOIys = true;
		FmnYGvY1uw = Array.Empty<EmergencyPetOption>();
		PT7Y6C5vxF = new HashSet<int>();
		LQDYcK6JL3 = ThemedToolTips.pIXDsYlKFw(new ToolTip());
		CallbackScope29_0 CS_0024_003C_003E8__locals15 = new CallbackScope29_0();
		CS_0024_003C_003E8__locals15.zsrH2kULF7v = P_2;
		CS_0024_003C_003E8__locals15.ApxH2pBgIxy = P_6;
		CS_0024_003C_003E8__locals15.Do7H2sh8mBt = P_3;
		CS_0024_003C_003E8__locals15.FohH29Z9sQh = this;
		PGAdk7kgLl = data;
		jjRdpfyTa5 = P_1;
		UMkdsBGN08 = P_4;
		nf2dTwIbNx = P_5;
		Text = "奶龙微端 · 应急操作";
		base.FormBorderStyle = FormBorderStyle.FixedToolWindow;
		base.ShowInTaskbar = false;
		base.StartPosition = FormStartPosition.Manual;
		base.TopMost = true;
		base.AutoScaleMode = AutoScaleMode.None;
		BufferedTableLayoutPanel bufferedTableLayoutPanel = new BufferedTableLayoutPanel
		{
			ColumnCount = 1,
			Margin = Padding.Empty
		};
		YvmY0QKOEE = bufferedTableLayoutPanel;
		TableLayoutPanel tableLayoutPanel = bufferedTableLayoutPanel;
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		int num = 0;
		do
		{
			IVXYbxeQ5h.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			iocYyv3Lp4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50f));
			iocYyv3Lp4.RowStyles.Add(new RowStyle(SizeType.Absolute));
			num++;
		}
		while (num < 2);
		for (int i = 0; i < 3; i++)
		{
			IVXYbxeQ5h.RowStyles.Add(new RowStyle(SizeType.Absolute));
		}
		Cpnd19nTDj = mZWdXiZpXt("换宠", jG4d2Vk6b2, delegate
		{
			CS_0024_003C_003E8__locals15.FohH29Z9sQh.nbSdCxPwXH(CS_0024_003C_003E8__locals15.zsrH2kULF7v);
		});
		Cpnd19nTDj.AutoEllipsis = true;
		LQDYcK6JL3.SetToolTip(bvodA13mjb, "勾选后点一个技能，或选后排宠物再点“下回合换上”。每次只预约一个行动，取消勾选可撤销。");
		bvodA13mjb.CheckedChanged += delegate
		{
			CS_0024_003C_003E8__locals15.FohH29Z9sQh.IQ3dW0TgpT();
		};
		bvodA13mjb.Click += delegate
		{
			if (CS_0024_003C_003E8__locals15.FohH29Z9sQh.bvodA13mjb.Checked)
			{
				CS_0024_003C_003E8__locals15.FohH29Z9sQh.ll3dZx9djy("请选择技能，或选后排宠物再点“下回合换上”。");
			}
			else
			{
				CS_0024_003C_003E8__locals15.ApxH2pBgIxy();
			}
		};
		IyAdfbac5m = mZWdXiZpXt("强进对局", SystemColors.Control, delegate
		{
			if (!CS_0024_003C_003E8__locals15.FohH29Z9sQh.wqkYKmxIcn)
			{
				CS_0024_003C_003E8__locals15.FohH29Z9sQh.ll3dZx9djy("正在提交进入对局请求……");
				CS_0024_003C_003E8__locals15.Do7H2sh8mBt();
			}
			else
			{
				CS_0024_003C_003E8__locals15.FohH29Z9sQh.Hide();
			}
		});
		IyAdfbac5m.ForeColor = SystemColors.ControlText;
		IyAdfbac5m.FlatAppearance.BorderSize = 1;
		IyAdfbac5m.FlatAppearance.BorderColor = SystemColors.ControlDark;
		Control[] array = new Control[7] { olFdzavn0L, IVXYbxeQ5h, Cpnd19nTDj, iocYyv3Lp4, bvodA13mjb, toXYgNu8ib, IyAdfbac5m };
		foreach (Control control in array)
		{
			control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
			int row = tableLayoutPanel.RowCount++;
			tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
			tableLayoutPanel.Controls.Add(control, 0, row);
		}
		bvodA13mjb.Anchor = AnchorStyles.Left;
		BufferedPanel bufferedPanel = new BufferedPanel
		{
			Dock = DockStyle.Fill,
			AutoScroll = true
		};
		bufferedPanel.Controls.Add(tableLayoutPanel);
		base.Controls.Add(bufferedPanel);
		oBxdv6S1Xh(UiScaleManager.j2hyFnuv4WA);
		vHSdU50a7m(P_0: false, P_1: false);
		ClientThemeManager.j9Ey0EZQ9HN(this);
		base.KeyPreview = true;
		base.KeyDown += delegate(object? _, KeyEventArgs e)
		{
			if (e.KeyCode == Keys.Escape)
			{
				CS_0024_003C_003E8__locals15.FohH29Z9sQh.Hide();
			}
		};
	}

	public void aKwdIyHOnG(Point P_0, IWin32Window P_1, string? reason)
	{
		olFdzavn0L.Text = (string.IsNullOrEmpty(reason) ? "出战阵容" : ("出战阵容 · 检测到" + reason));
		olFdzavn0L.ForeColor = (string.IsNullOrEmpty(reason) ? ForeColor : katd9eXkXj);
		ll3dZx9djy("");
		IQ3dW0TgpT();
		Rectangle workingArea = Screen.FromPoint(P_0).WorkingArea;
		yWHdjtRPLP(workingArea);
		pSFdBfSEKJ(new Point(P_0.X, P_0.Y - base.Height), workingArea);
		if (!base.Visible)
		{
			Show(P_1);
		}
		Activate();
	}

	public void IQ3dW0TgpT(bool P_0 = false)
	{
		if (!base.IsDisposed)
		{
			var (p_, p_2, p_3, p_4) = PGAdk7kgLl();
			Va1dmravqg(p_, p_2, p_3, p_4, P_0);
		}
	}

	public void xYhdq7ZB8s()
	{
		bvodA13mjb.Checked = false;
	}

	internal void oBxdv6S1Xh(float P_0)
	{
		P_0 = UiScaleManager.UMdyFOqwu84(P_0);
		if (Math.Abs(P_0 - CmvYHnTTos) < 0.001f)
		{
			return;
		}
		CmvYHnTTos = P_0;
		Font uAqYrBR34a = UAqYrBR34a;
		Font font = gC3Y51q2Zw;
		Font = (UAqYrBR34a = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", Math.Max(6f, 9f * P_0)));
		gC3Y51q2Zw = new Font(Font, FontStyle.Bold);
		Label label = olFdzavn0L;
		TableLayoutPanel tableLayoutPanel = iocYyv3Lp4;
		Button cpnd19nTDj = Cpnd19nTDj;
		Font font2 = (IyAdfbac5m.Font = gC3Y51q2Zw);
		Font font4 = font2;
		font2 = (cpnd19nTDj.Font = font4);
		Font font6 = font2;
		font2 = (tableLayoutPanel.Font = font6);
		Font font8 = font2;
		label.Font = font8;
		YvmY0QKOEE.Padding = new Padding(mDFdlTxkpZ(6));
		int num = Math.Max(1, mDFdlTxkpZ(1));
		foreach (Control control in YvmY0QKOEE.Controls)
		{
			control.Margin = new Padding(0, num, 0, num);
		}
		foreach (Control control2 in IVXYbxeQ5h.Controls)
		{
			control2.Margin = new Padding(mDFdlTxkpZ(2));
		}
		foreach (Control control3 in iocYyv3Lp4.Controls)
		{
			control3.Margin = new Padding(mDFdlTxkpZ(2));
		}
		font?.Dispose();
		uAqYrBR34a?.Dispose();
		if (base.Visible)
		{
			yWHdjtRPLP(Screen.FromControl(this).WorkingArea);
		}
	}

	private void pSFdBfSEKJ(Point P_0, Rectangle P_1)
	{
		base.Location = new Point(Math.Clamp(P_0.X, P_1.Left, Math.Max(P_1.Left, P_1.Right - base.Width)), Math.Clamp(P_0.Y, P_1.Top, Math.Max(P_1.Top, P_1.Bottom - base.Height)));
	}

	protected override void OnDpiChanged(DpiChangedEventArgs P_0)
	{
		P_0.Cancel = true;
		base.OnDpiChanged(P_0);
		if (base.Visible)
		{
			yWHdjtRPLP(Screen.FromRectangle(P_0.SuggestedRectangle).WorkingArea);
		}
	}

	private void yWHdjtRPLP(Rectangle P_0)
	{
		int num = Math.Max(WGZdRc0cMb(IVXYbxeQ5h), WGZdRc0cMb(iocYyv3Lp4));
		Control[] array = new Control[4] { olFdzavn0L, Cpnd19nTDj, bvodA13mjb, IyAdfbac5m };
		Size size = default(Size);
		foreach (Control control in array)
		{
			num = Math.Max(num, control.GetPreferredSize(Size.Empty).Width);
		}
		olFdzavn0L.Height = olFdzavn0L.GetPreferredSize(Size.Empty).Height + mDFdlTxkpZ(4);
		bool flag = toXYgNu8ib.Text.Length > 0;
		toXYgNu8ib.Margin = (flag ? olFdzavn0L.Margin : Padding.Empty);
		toXYgNu8ib.Height = (flag ? (Font.Height + mDFdlTxkpZ(4)) : 0);
		Cpnd19nTDj.Height = Math.Max(mDFdlTxkpZ(26), Cpnd19nTDj.GetPreferredSize(Size.Empty).Height);
		IyAdfbac5m.Height = Math.Max(mDFdlTxkpZ(26), IyAdfbac5m.GetPreferredSize(Size.Empty).Height);
		int num2 = Math.Max(mDFdlTxkpZ(310), num + YvmY0QKOEE.Padding.Horizontal);
		size = new Size(num2, YvmY0QKOEE.GetPreferredSize(new Size(num2, 0)).Height);
		YvmY0QKOEE.Size = size;
		Size size2 = P_0.Size - (base.Size - base.ClientSize);
		base.ClientSize = new Size(Math.Clamp(num2 + ((size.Height > size2.Height) ? SystemInformation.VerticalScrollBarWidth : 0), 1, Math.Max(1, size2.Width)), Math.Clamp(size.Height + ((num2 > size2.Width) ? SystemInformation.HorizontalScrollBarHeight : 0), 1, Math.Max(1, size2.Height)));
		if (base.Visible)
		{
			pSFdBfSEKJ(base.Location, P_0);
		}
	}

	public void ll3dZx9djy(string P_0)
	{
		if (!base.IsDisposed)
		{
			bool flag = toXYgNu8ib.Text.Length > 0;
			toXYgNu8ib.Text = P_0 ?? "";
			bool flag2 = toXYgNu8ib.Text.Length > 0;
			LQDYcK6JL3.SetToolTip(toXYgNu8ib, toXYgNu8ib.Text);
			if (base.Visible && flag != flag2)
			{
				yWHdjtRPLP(Screen.FromControl(this).WorkingArea);
			}
		}
	}

	public void vHSdU50a7m(bool P_0, bool P_1)
	{
		if (!base.IsDisposed)
		{
			wqkYKmxIcn = P_0;
			IyAdfbac5m.Enabled = P_0 || P_1;
			IyAdfbac5m.Text = (P_0 ? "返回对局" : "强进对局");
			LQDYcK6JL3.SetToolTip(IyAdfbac5m, P_0 ? "收起应急窗口，回到游戏画面。" : "卡在匹配时，点击尝试进入对局。");
		}
	}

	private void Va1dmravqg(IReadOnlyList<EmergencyPetOption> P_0, int P_1, IReadOnlySet<int> P_2, bool P_3, bool P_4 = false)
	{
		CallbackScope39_0 CS_0024_003C_003E8__locals15 = new CallbackScope39_0();
		CS_0024_003C_003E8__locals15.KZKH218455y = P_2;
		CS_0024_003C_003E8__locals15.wPwH2fFGiQL = P_0;
		bvodA13mjb.Enabled = P_1 > 0 && !CS_0024_003C_003E8__locals15.KZKH218455y.Contains(P_1);
		if (P_4)
		{
			g67YuFOIys = true;
			z1AYEmyyJM = 0;
			ll3dZx9djy("");
		}
		if (!g67YuFOIys && z1AYEmyyJM == P_1)
		{
			g67YuFOIys = true;
		}
		if (g67YuFOIys || !CS_0024_003C_003E8__locals15.YTUH2TO5Uge(z1AYEmyyJM))
		{
			g67YuFOIys = true;
			z1AYEmyyJM = (CS_0024_003C_003E8__locals15.YTUH2TO5Uge(P_1) ? P_1 : (CS_0024_003C_003E8__locals15.wPwH2fFGiQL.FirstOrDefault((EmergencyPetOption p) => !CS_0024_003C_003E8__locals15.KZKH218455y.Contains(p.qWvxCORXH4()))?.qWvxCORXH4() ?? 0));
		}
		bool flag = EVbYP1PTsR && P_1 == JnEYoMxtZt && z1AYEmyyJM == stwYMe1d8W && P_3 == fgCYSQXEnX && bvodA13mjb.Checked == Y0uYxVkb6r && CS_0024_003C_003E8__locals15.wPwH2fFGiQL.Count == FmnYGvY1uw.Length && PT7Y6C5vxF.SetEquals(CS_0024_003C_003E8__locals15.KZKH218455y);
		int num = 0;
		while (flag && num < CS_0024_003C_003E8__locals15.wPwH2fFGiQL.Count)
		{
			EmergencyPetOption emergencyPetOption = CS_0024_003C_003E8__locals15.wPwH2fFGiQL[num];
			EmergencyPetOption emergencyPetOption2 = FmnYGvY1uw[num];
			flag = emergencyPetOption.qWvxCORXH4() == emergencyPetOption2.qWvxCORXH4() && emergencyPetOption.Name == emergencyPetOption2.Name && emergencyPetOption.QH4xNibRQg().Count == emergencyPetOption2.QH4xNibRQg().Count;
			int num2 = 0;
			while (flag && num2 < emergencyPetOption.QH4xNibRQg().Count)
			{
				flag = emergencyPetOption.QH4xNibRQg()[num2].Id == emergencyPetOption2.QH4xNibRQg()[num2].Id && emergencyPetOption.QH4xNibRQg()[num2].Name == emergencyPetOption2.QH4xNibRQg()[num2].Name;
				num2++;
			}
			num++;
		}
		if (!flag)
		{
			DLydhJ36Yg(CS_0024_003C_003E8__locals15.wPwH2fFGiQL, P_1, CS_0024_003C_003E8__locals15.KZKH218455y, P_3);
			FmnYGvY1uw = CS_0024_003C_003E8__locals15.wPwH2fFGiQL.Select(delegate(EmergencyPetOption p)
			{
				EmergencyPetOption emergencyPetOption3 = p.c3JxU15M1x();
				emergencyPetOption3.VfCx2r8s0X(p.QH4xNibRQg().ToArray());
				return emergencyPetOption3;
			}).ToArray();
			PT7Y6C5vxF.Clear();
			PT7Y6C5vxF.UnionWith(CS_0024_003C_003E8__locals15.KZKH218455y);
			JnEYoMxtZt = P_1;
			stwYMe1d8W = z1AYEmyyJM;
			fgCYSQXEnX = P_3;
			Y0uYxVkb6r = bvodA13mjb.Checked;
			EVbYP1PTsR = true;
			if (base.Visible)
			{
				yWHdjtRPLP(Screen.FromControl(this).WorkingArea);
			}
		}
	}

	private void rhTdtCJbtD(int P_0)
	{
		CallbackScope40_0 CS_0024_003C_003E8__locals5 = new CallbackScope40_0();
		CS_0024_003C_003E8__locals5.TrrH9g73Cqa = P_0;
		var (readOnlyList, num, readOnlySet, p_) = PGAdk7kgLl();
		if (!readOnlySet.Contains(CS_0024_003C_003E8__locals5.TrrH9g73Cqa) && readOnlyList.Any((EmergencyPetOption p) => p.qWvxCORXH4() == CS_0024_003C_003E8__locals5.TrrH9g73Cqa))
		{
			z1AYEmyyJM = CS_0024_003C_003E8__locals5.TrrH9g73Cqa;
			g67YuFOIys = CS_0024_003C_003E8__locals5.TrrH9g73Cqa == num;
		}
		Va1dmravqg(readOnlyList, num, readOnlySet, p_);
	}

	private void Re3dwbl5Eq(int P_0, int P_1, ushort P_2)
	{
		var (readOnlyList, p_, readOnlySet, p_2) = PGAdk7kgLl();
		Va1dmravqg(readOnlyList, p_, readOnlySet, p_2);
		EmergencyPetOption emergencyPetOption = readOnlyList.FirstOrDefault((EmergencyPetOption k1JJEGxB5h6wMjsLrUW2) => k1JJEGxB5h6wMjsLrUW2.qWvxCORXH4() == z1AYEmyyJM);
		EmergencySkillOption emergencySkillOption = (((object)emergencyPetOption != null && P_1 < emergencyPetOption.QH4xNibRQg().Count) ? emergencyPetOption.QH4xNibRQg()[P_1] : null);
		if ((object)emergencyPetOption == null || readOnlySet.Contains(emergencyPetOption.qWvxCORXH4()) || emergencyPetOption.qWvxCORXH4() != P_0 || (object)emergencySkillOption == null || emergencySkillOption.Id == 0 || emergencySkillOption.Id != P_2)
		{
			ll3dZx9djy("宠物或技能已变化，请确认当前列表后重新点击。");
		}
		else if (!bvodA13mjb.Checked)
		{
			ll3dZx9djy("正在提交技能请求……");
			jjRdpfyTa5(emergencyPetOption.qWvxCORXH4(), emergencySkillOption.Id);
		}
		else
		{
			UMkdsBGN08(emergencyPetOption.qWvxCORXH4(), emergencySkillOption.Id);
		}
	}

	private void nbSdCxPwXH(Action<int> P_0)
	{
		CallbackScope42_0 CS_0024_003C_003E8__locals7 = new CallbackScope42_0();
		CS_0024_003C_003E8__locals7.k6DH90FL1iN = z1AYEmyyJM;
		var (readOnlyList, num, readOnlySet, flag) = PGAdk7kgLl();
		Va1dmravqg(readOnlyList, num, readOnlySet, flag);
		bool flag2 = (bvodA13mjb.Checked ? (!bvodA13mjb.Enabled) : (!flag));
		if (!flag2 && z1AYEmyyJM == CS_0024_003C_003E8__locals7.k6DH90FL1iN && CS_0024_003C_003E8__locals7.k6DH90FL1iN != num && !readOnlySet.Contains(CS_0024_003C_003E8__locals7.k6DH90FL1iN) && readOnlyList.Any((EmergencyPetOption p) => p.qWvxCORXH4() == CS_0024_003C_003E8__locals7.k6DH90FL1iN))
		{
			if (!bvodA13mjb.Checked)
			{
				ll3dZx9djy("正在提交换宠请求……");
				P_0(CS_0024_003C_003E8__locals7.k6DH90FL1iN);
			}
			else
			{
				nf2dTwIbNx(num, CS_0024_003C_003E8__locals7.k6DH90FL1iN);
			}
		}
		else
		{
			ll3dZx9djy("当前无法换上所选宠物，请确认出战位和存活状态。");
		}
	}

	private void DLydhJ36Yg(IReadOnlyList<EmergencyPetOption> P_0, int P_1, IReadOnlySet<int> P_2, bool P_3)
	{
		IVXYbxeQ5h.SuspendLayout();
		foreach (Control item in IVXYbxeQ5h.Controls.Cast<Control>().ToList())
		{
			item.Dispose();
		}
		IVXYbxeQ5h.Controls.Clear();
		CallbackScope43_0 callbackScope43_ = new CallbackScope43_0();
		callbackScope43_.FQEH9Ka6FBU = this;
		callbackScope43_.F8TH9u3RMPA = 1;
		while (callbackScope43_.F8TH9u3RMPA <= 6)
		{
			CallbackScope43_1 CS_0024_003C_003E8__locals16 = new CallbackScope43_1();
			CS_0024_003C_003E8__locals16.RK9H96xtVgP = callbackScope43_;
			EmergencyPetOption emergencyPetOption = P_0.FirstOrDefault((EmergencyPetOption candidate) => candidate.qWvxCORXH4() == CS_0024_003C_003E8__locals16.RK9H96xtVgP.F8TH9u3RMPA);
			if ((object)emergencyPetOption == null)
			{
				IVXYbxeQ5h.Controls.Add(new Label
				{
					Dock = DockStyle.Fill,
					Margin = new Padding(mDFdlTxkpZ(2)),
					Text = $"{CS_0024_003C_003E8__locals16.RK9H96xtVgP.F8TH9u3RMPA} · —",
					ForeColor = SystemColors.GrayText,
					TextAlign = ContentAlignment.MiddleCenter
				}, (CS_0024_003C_003E8__locals16.RK9H96xtVgP.F8TH9u3RMPA - 1) % 2, (CS_0024_003C_003E8__locals16.RK9H96xtVgP.F8TH9u3RMPA - 1) / 2);
			}
			else
			{
				bool flag = P_2.Contains(emergencyPetOption.qWvxCORXH4());
				string value = ((emergencyPetOption.qWvxCORXH4() == P_1) ? "★ " : "");
				Button button = new Button
				{
					Text = $"{value}{CS_0024_003C_003E8__locals16.RK9H96xtVgP.F8TH9u3RMPA} · {emergencyPetOption.Name}",
					Dock = DockStyle.Fill,
					Margin = new Padding(mDFdlTxkpZ(2)),
					UseMnemonic = false,
					AutoEllipsis = true,
					AutoSizeMode = AutoSizeMode.GrowAndShrink,
					FlatStyle = FlatStyle.Flat,
					Enabled = !flag,
					BackColor = ((emergencyPetOption.qWvxCORXH4() == z1AYEmyyJM) ? jG4d2Vk6b2 : SystemColors.Control),
					ForeColor = ((emergencyPetOption.qWvxCORXH4() == z1AYEmyyJM) ? Color.White : (flag ? SystemColors.GrayText : SystemColors.ControlText))
				};
				button.FlatAppearance.BorderColor = ((emergencyPetOption.qWvxCORXH4() == z1AYEmyyJM) ? jG4d2Vk6b2 : SystemColors.ControlDark);
				CS_0024_003C_003E8__locals16.SYaH9GKoU3b = emergencyPetOption.qWvxCORXH4();
				button.Click += delegate
				{
					CS_0024_003C_003E8__locals16.RK9H96xtVgP.FQEH9Ka6FBU.rhTdtCJbtD(CS_0024_003C_003E8__locals16.SYaH9GKoU3b);
				};
				LQDYcK6JL3.SetToolTip(button, $"{emergencyPetOption.qWvxCORXH4()} 号 {emergencyPetOption.Name}{(flag ? "（已阵亡）" : ((emergencyPetOption.qWvxCORXH4() == P_1) ? "（当前出战）" : ""))}");
				IVXYbxeQ5h.Controls.Add(button, (CS_0024_003C_003E8__locals16.RK9H96xtVgP.F8TH9u3RMPA - 1) % 2, (CS_0024_003C_003E8__locals16.RK9H96xtVgP.F8TH9u3RMPA - 1) / 2);
			}
			callbackScope43_.F8TH9u3RMPA++;
		}
		IVXYbxeQ5h.ResumeLayout();
		iocYyv3Lp4.SuspendLayout();
		foreach (Control item2 in iocYyv3Lp4.Controls.Cast<Control>().ToList())
		{
			item2.Dispose();
		}
		iocYyv3Lp4.Controls.Clear();
		EmergencyPetOption emergencyPetOption2 = P_0.FirstOrDefault((EmergencyPetOption k1JJEGxB5h6wMjsLrUW3) => k1JJEGxB5h6wMjsLrUW3.qWvxCORXH4() == z1AYEmyyJM);
		bool flag2 = (object)emergencyPetOption2 != null && !P_2.Contains(z1AYEmyyJM);
		string value2 = (bvodA13mjb.Checked ? "下回合换上" : "换上");
		Cpnd19nTDj.Text = (((object)emergencyPetOption2 != null && z1AYEmyyJM != P_1) ? $"{value2} {emergencyPetOption2.qWvxCORXH4()} 号 · {emergencyPetOption2.Name}" : "换宠");
		Cpnd19nTDj.Enabled = flag2 && (bvodA13mjb.Checked ? bvodA13mjb.Enabled : P_3) && z1AYEmyyJM != P_1;
		Cpnd19nTDj.BackColor = (Cpnd19nTDj.Enabled ? jG4d2Vk6b2 : ClientThemeManager.HW2yH1waNlv(SystemColors.Control));
		Cpnd19nTDj.ForeColor = (Cpnd19nTDj.Enabled ? Color.White : ClientThemeManager.vE9yHfQ4kRh(SystemColors.GrayText));
		for (int num = 0; num < 4; num++)
		{
			EmergencySkillOption emergencySkillOption = (((object)emergencyPetOption2 != null && num < emergencyPetOption2.QH4xNibRQg().Count) ? emergencyPetOption2.QH4xNibRQg()[num] : null);
			Button button2 = new Button
			{
				Dock = DockStyle.Fill,
				Margin = new Padding(mDFdlTxkpZ(2)),
				FlatStyle = FlatStyle.Flat,
				Text = (((object)emergencySkillOption == null || emergencySkillOption.Id == 0) ? "—" : ((emergencySkillOption.Name.Length > 0) ? emergencySkillOption.Name : ("#" + emergencySkillOption.Id))),
				Enabled = (flag2 && (object)emergencySkillOption != null && emergencySkillOption.Id != 0),
				UseMnemonic = false,
				AutoSizeMode = AutoSizeMode.GrowAndShrink
			};
			button2.FlatAppearance.BorderColor = SystemColors.ControlDark;
			if ((object)emergencySkillOption != null && emergencySkillOption.Id != 0)
			{
				CallbackScope43_2 CS_0024_003C_003E8__locals20 = new CallbackScope43_2();
				CS_0024_003C_003E8__locals20.zBVH9cHJB3v = this;
				CS_0024_003C_003E8__locals20.pQlH9xaSA0a = emergencySkillOption.Id;
				CS_0024_003C_003E8__locals20.wgnH9Mv7L4Y = z1AYEmyyJM;
				CS_0024_003C_003E8__locals20.weWH9Sejvd4 = num;
				button2.Click += delegate
				{
					CS_0024_003C_003E8__locals20.zBVH9cHJB3v.Re3dwbl5Eq(CS_0024_003C_003E8__locals20.wgnH9Mv7L4Y, CS_0024_003C_003E8__locals20.weWH9Sejvd4, CS_0024_003C_003E8__locals20.pQlH9xaSA0a);
				};
			}
			iocYyv3Lp4.Controls.Add(button2, num % 2, num / 2);
		}
		iocYyv3Lp4.ResumeLayout();
		ClientThemeManager.RmGy0ym2V0k(IVXYbxeQ5h);
		ClientThemeManager.RmGy0ym2V0k(iocYyv3Lp4);
	}

	private Button mZWdXiZpXt(string P_0, Color P_1, Action P_2)
	{
		CallbackScope44_0 CS_0024_003C_003E8__locals2 = new CallbackScope44_0();
		CS_0024_003C_003E8__locals2.WeAH95EaPy3 = P_2;
		Button button = new Button();
		button.Text = P_0;
		button.FlatStyle = FlatStyle.Flat;
		button.BackColor = P_1;
		button.ForeColor = Color.White;
		button.AutoSizeMode = AutoSizeMode.GrowAndShrink;
		button.FlatAppearance.BorderSize = 0;
		button.Click += delegate
		{
			CS_0024_003C_003E8__locals2.WeAH95EaPy3();
		};
		return button;
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			LQDYcK6JL3.Dispose();
		}
		base.Dispose(P_0);
		if (P_0)
		{
			gC3Y51q2Zw?.Dispose();
			UAqYrBR34a?.Dispose();
		}
	}

	protected override void OnFormClosing(FormClosingEventArgs P_0)
	{
		if (P_0.CloseReason != CloseReason.UserClosing)
		{
			base.OnFormClosing(P_0);
			return;
		}
		P_0.Cancel = true;
		Hide();
	}

	static EmergencyActionsForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		jG4d2Vk6b2 = Color.FromArgb(36, 91, 154);
		katd9eXkXj = Color.FromArgb(192, 57, 43);
	}

	[CompilerGenerated]
	private int WGZdRc0cMb(TableLayoutPanel P_0)
	{
		int num = 0;
		int num2 = mDFdlTxkpZ(26);
		foreach (Control control in P_0.Controls)
		{
			Size size = control.GetPreferredSize(Size.Empty) + control.Margin.Size;
			num = Math.Max(num, size.Width);
			num2 = Math.Max(num2, size.Height);
		}
		foreach (RowStyle item in (IEnumerable)P_0.RowStyles)
		{
			item.Height = num2;
		}
		P_0.Height = P_0.RowCount * num2;
		return P_0.ColumnCount * num;
	}

	[CompilerGenerated]
	private bool zTudQgDA1V(EmergencyPetOption P_0)
	{
		return P_0.qWvxCORXH4() == z1AYEmyyJM;
	}

	[CompilerGenerated]
	private bool Cp2dNuf7a6(EmergencyPetOption P_0)
	{
		return P_0.qWvxCORXH4() == z1AYEmyyJM;
	}
}
