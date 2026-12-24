using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class BanPickForm : ClientSurfaceForm
{
	private sealed class BanPickPetOption : IEquatable<BanPickPetOption>
	{

		[CompilerGenerated]
		private Type gij04ShZ5xS
		{
			[CompilerGenerated]
			get
			{
				return typeof(BanPickPetOption);
			}
		}

		public int Id { get; init; }

		public string Name { get; init; }

		[CompilerGenerated]
		private bool QrR04d9k1PN;

		public BanPickPetOption(int P_0, string P_1, bool P_2)
		{
			this.Id = P_0;
			this.Name = P_1;
			QrR04d9k1PN = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Y2e04LYu94p()
		{
			return QrR04d9k1PN;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bgD048nJL5A(bool P_0)
		{
			QrR04d9k1PN = P_0;
		}

		public override string ToString()
		{
			if (!Y2e04LYu94p())
			{
				return $"{Name} ({Id})";
			}
			return Name;
		}

		[CompilerGenerated]
		private bool OeU04G03HfA(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Id = ");
			P_0.Append(Id.ToString());
			P_0.Append(", Name = ");
			P_0.Append((object?)Name);
			P_0.Append(", Header = ");
			P_0.Append(Y2e04LYu94p().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(BanPickPetOption? P_0, BanPickPetOption? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(BanPickPetOption? P_0, BanPickPetOption? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(gij04ShZ5xS) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Id)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(QrR04d9k1PN);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as BanPickPetOption);
		}

		[CompilerGenerated]
		public bool Equals(BanPickPetOption? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 == null || !(gij04ShZ5xS == P_0.gij04ShZ5xS) || !EqualityComparer<int>.Default.Equals(this.Id, P_0.Id) || !EqualityComparer<string>.Default.Equals(this.Name, P_0.Name))
				{
					return false;
				}
				return EqualityComparer<bool>.Default.Equals(QrR04d9k1PN, P_0.QrR04d9k1PN);
			}
			return true;
		}

		[CompilerGenerated]
		public BanPickPetOption r11046DpTC5()
		{
			return new BanPickPetOption(this);
		}

		[CompilerGenerated]
		private BanPickPetOption(BanPickPetOption P_0)
		{
			this.Id = P_0.Id;
			this.Name = P_0.Name;
			QrR04d9k1PN = P_0.QrR04d9k1PN;
		}

		[CompilerGenerated]
		public void QaO04oJPyuX(out int P_0, out string P_1, out bool P_2)
		{
			P_0 = Id;
			P_1 = Name;
			P_2 = Y2e04LYu94p();
		}

		static BanPickPetOption()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope50_0
	{
		public BanPickForm KCs04lmIDQY;

		public string hUP04IIElNe;

		public HashSet<int> wML04Ww6m9w;

		internal bool qmf04ayyAUL(int id, string name)
		{
			if (!KCs04lmIDQY.PJryc7AhvfU.Used(id))
			{
				if (hUP04IIElNe.Length != 0 && !name.Contains(hUP04IIElNe, StringComparison.OrdinalIgnoreCase))
				{
					return id.ToString().Contains(hUP04IIElNe);
				}
				return true;
			}
			return false;
		}

		static CallbackScope50_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly Color jAryciyqR0N;

	private static readonly Color lgbycFiZIql;

	private readonly RecruitBoard PJryc7AhvfU;

	private readonly ToolTip IZVycnB5Mxw;

	private int MlvycatOteK;

	private readonly bool NkDyc3tEja4;

	private readonly bool gu4ycVDMpj7;

	private readonly IReadOnlyList<(int, string)> OXNyclKkMKF;

	private readonly Dictionary<int, string> O6iycIXU2e2;

	private readonly Func<int, Action, string?> b9oycWZylLG;

	private readonly Dictionary<string, Image?> gIGycqUspUN;

	private readonly TextBox CCaycvWB45u;

	private readonly ListBox hSoycBGBiCV;

	private readonly Button I63ycjP8MVY;

	private readonly Button NCLycZZRych;

	private readonly System.Windows.Forms.Timer lMuycUKZOQj;

	private long zrBycm2etbG;

	private bool p64yct6ItZa;

	private string X0AycwJT4Xr;

	private readonly Font gu9ycCWtELi;

	private readonly Font urYychcQLu3;

	private readonly Font y0aycXXvS59;

	private readonly Font raCycRUwXOY;

	private readonly Font XHHycQev9LG;

	private readonly Font jK1ycNLgw0w;

	public Func<RecruitMsg, int, bool>? I9Yyc20Zgiq;

	[CompilerGenerated]
	private Action<string>? NJ9yc9pSYSq;

	[CompilerGenerated]
	private Action<IReadOnlyList<int>>? ElVyck0hXY5;

	public event Action<string>? yCiycdjSnJd
	{
		[CompilerGenerated]
		add
		{
			Action<string> action = NJ9yc9pSYSq;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref NJ9yc9pSYSq, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<string> action = NJ9yc9pSYSq;
			Action<string> action2;
			do
			{
				action2 = action;
				Action<string> value2 = (Action<string>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref NJ9yc9pSYSq, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public event Action<IReadOnlyList<int>>? rD1yceqDp5h
	{
		[CompilerGenerated]
		add
		{
			Action<IReadOnlyList<int>> action = ElVyck0hXY5;
			Action<IReadOnlyList<int>> action2;
			do
			{
				action2 = action;
				Action<IReadOnlyList<int>> value2 = (Action<IReadOnlyList<int>>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref ElVyck0hXY5, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<IReadOnlyList<int>> action = ElVyck0hXY5;
			Action<IReadOnlyList<int>> action2;
			do
			{
				action2 = action;
				Action<IReadOnlyList<int>> value2 = (Action<IReadOnlyList<int>>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref ElVyck0hXY5, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[SpecialName]
	public RecruitBoard nIPyccX8rxG()
	{
		return PJryc7AhvfU;
	}

	public BanPickForm(IReadOnlyList<(int, string)> pool, bool P_1, bool P_2, string P_3, Func<int, Action, string?> iconPath, bool P_5 = false)
	{
		IZVycnB5Mxw = ThemedToolTips.pIXDsYlKFw(new ToolTip());
		MlvycatOteK = -1;
		gIGycqUspUN = new Dictionary<string, Image>();
		CCaycvWB45u = new TextBox
		{
			PlaceholderText = "搜名字或编号"
		};
		hSoycBGBiCV = new ListBox
		{
			DrawMode = DrawMode.OwnerDrawFixed,
			ItemHeight = 40,
			IntegralHeight = false,
			BorderStyle = BorderStyle.FixedSingle
		};
		I63ycjP8MVY = new Button
		{
			Height = 34,
			FlatStyle = FlatStyle.Flat
		};
		NCLycZZRych = new Button
		{
			Text = "取消 BP",
			Height = 34,
			FlatStyle = FlatStyle.Flat
		};
		lMuycUKZOQj = new System.Windows.Forms.Timer
		{
			Interval = 1000
		};
		X0AycwJT4Xr = "";
		PJryc7AhvfU = new RecruitBoard
		{
			MagicMode = P_5
		};
		OXNyclKkMKF = pool;
		O6iycIXU2e2 = (from p in pool
			group p by p.Item1).ToDictionary((IGrouping<int, (int Id, string Name)> g) => g.Key, (IGrouping<int, (int Id, string Name)> g) => g.First().Name);
		NkDyc3tEja4 = P_1;
		gu4ycVDMpj7 = P_2;
		b9oycWZylLG = iconPath;
		Text = P_3;
		base.FormBorderStyle = FormBorderStyle.FixedDialog;
		base.MaximizeBox = (base.MinimizeBox = false);
		base.StartPosition = FormStartPosition.CenterParent;
		Font = new Font("Microsoft YaHei UI", 9f);
		gu9ycCWtELi = new Font(Font, FontStyle.Bold);
		urYychcQLu3 = new Font(Font.FontFamily, 12f, FontStyle.Bold);
		y0aycXXvS59 = new Font(Font.FontFamily, 11f, FontStyle.Bold);
		raCycRUwXOY = new Font(Font.FontFamily, 7.5f);
		XHHycQev9LG = new Font(Font.FontFamily, 7f);
		jK1ycNLgw0w = new Font(Font.FontFamily, 9.5f, FontStyle.Bold);
		DoubleBuffered = true;
		base.ClientSize = new Size(724, 552);
		int num = 212;
		CCaycvWB45u.SetBounds(num, 56, 300, 26);
		hSoycBGBiCV.SetBounds(num, 88, 300, 404);
		I63ycjP8MVY.SetBounds(num, 504, 146, 34);
		NCLycZZRych.SetBounds(num + 154, 504, 146, 34);
		base.Controls.AddRange(new Control[4] { CCaycvWB45u, hSoycBGBiCV, I63ycjP8MVY, NCLycZZRych });
		CCaycvWB45u.TextChanged += delegate
		{
			at7ycyh2Zcb();
		};
		hSoycBGBiCV.DrawItem += VHiycgH7leC;
		hSoycBGBiCV.DoubleClick += delegate
		{
			XmqyxAOhmUe();
		};
		hSoycBGBiCV.MouseMove += delegate(object? _, MouseEventArgs e)
		{
			int num2 = hSoycBGBiCV.IndexFromPoint(e.Location);
			if (num2 != MlvycatOteK)
			{
				MlvycatOteK = num2;
				object obj = ((num2 < 0 || !(hSoycBGBiCV.Items[num2] is BanPickPetOption banPickPetOption) || banPickPetOption.Y2e04LYu94p()) ? null : CUGyxTiYTM1(banPickPetOption.Id));
				string text = (string)obj;
				IZVycnB5Mxw.SetToolTip(hSoycBGBiCV, text ?? "");
			}
		};
		I63ycjP8MVY.Click += delegate
		{
			XmqyxAOhmUe();
		};
		NCLycZZRych.Click += delegate
		{
			jDZycbZl5Sf("你取消了 BP");
		};
		lMuycUKZOQj.Tick += delegate
		{
			OiByxz5H7Df();
		};
		base.FormClosing += delegate
		{
			if (!p64yct6ItZa && !PJryc7AhvfU.Done)
			{
				jDZycbZl5Sf("你关闭了 BP 窗口", P_1: false);
			}
		};
		UiScaleManager.GSPyFdn57jA(this, UiScaleManager.j2hyFnuv4WA);
		ClientThemeManager.j9Ey0EZQ9HN(this);
		zrBycm2etbG = Environment.TickCount64;
		lMuycUKZOQj.Start();
		kVeyxfp4y3e();
	}

	public string? VA5yxphQr8U(RecruitMsg P_0, int P_1)
	{
		string? text = PJryc7AhvfU.Apply(!gu4ycVDMpj7, P_0, P_1);
		if (text == null)
		{
			pXLyx1TQTrd();
		}
		return text;
	}

	public void QUjyxsyKUqM(string P_0)
	{
		lMuycUKZOQj.Stop();
		p64yct6ItZa = true;
		X0AycwJT4Xr = P_0;
		if (!base.IsDisposed)
		{
			Close();
		}
	}

	[SpecialName]
	private bool UOTyc5xjIML()
	{
		if (!PJryc7AhvfU.Done)
		{
			if (!NkDyc3tEja4)
			{
				return PJryc7AhvfU.TurnIsA == gu4ycVDMpj7;
			}
			return true;
		}
		return false;
	}

	private string? CUGyxTiYTM1(int P_0)
	{
		if (!PJryc7AhvfU.Done)
		{
			return PJryc7AhvfU.Check(PJryc7AhvfU.TurnIsA, P_0);
		}
		return "BP 已经结束";
	}

	private void XmqyxAOhmUe()
	{
		if (!UOTyc5xjIML() || !(hSoycBGBiCV.SelectedItem is BanPickPetOption banPickPetOption) || banPickPetOption.Y2e04LYu94p())
		{
			return;
		}
		string text = CUGyxTiYTM1(banPickPetOption.Id);
		if (text != null)
		{
			X0AycwJT4Xr = text;
			Invalidate();
			return;
		}
		RecruitMsg recruitMsg = (PJryc7AhvfU.IsBanPhase ? RecruitMsg.Ban : RecruitMsg.Pick);
		bool sideA = (NkDyc3tEja4 ? PJryc7AhvfU.TurnIsA : gu4ycVDMpj7);
		string text2 = PJryc7AhvfU.Apply(sideA, recruitMsg, banPickPetOption.Id);
		if (text2 != null)
		{
			X0AycwJT4Xr = text2;
			Invalidate();
			return;
		}
		if (!NkDyc3tEja4)
		{
			Func<RecruitMsg, int, bool> i9Yyc20Zgiq = I9Yyc20Zgiq;
			if (i9Yyc20Zgiq != null && !i9Yyc20Zgiq(recruitMsg, banPickPetOption.Id))
			{
				jDZycbZl5Sf("暗号没发出去（不在场景里或正在对战），BP 已取消");
				return;
			}
		}
		pXLyx1TQTrd();
	}

	private void pXLyx1TQTrd()
	{
		zrBycm2etbG = Environment.TickCount64;
		X0AycwJT4Xr = "";
		kVeyxfp4y3e();
		if (PJryc7AhvfU.Done)
		{
			lMuycUKZOQj.Stop();
			List<int> source = (NkDyc3tEja4 ? PJryc7AhvfU.PickA : (gu4ycVDMpj7 ? PJryc7AhvfU.PickA : PJryc7AhvfU.PickB));
			ElVyck0hXY5?.Invoke(source.ToList());
		}
	}

	private void kVeyxfp4y3e()
	{
		I63ycjP8MVY.Enabled = UOTyc5xjIML();
		I63ycjP8MVY.Text = (PJryc7AhvfU.Done ? "已完成" : (PJryc7AhvfU.IsBanPhase ? "禁用" : "选择"));
		Color color = (PJryc7AhvfU.Done ? Color.Gray : ((!PJryc7AhvfU.TurnIsA) ? lgbycFiZIql : jAryciyqR0N));
		I63ycjP8MVY.BackColor = (UOTyc5xjIML() ? color : SystemColors.Control);
		I63ycjP8MVY.ForeColor = (UOTyc5xjIML() ? Color.White : SystemColors.GrayText);
		at7ycyh2Zcb();
		Invalidate();
	}

	private void OiByxz5H7Df()
	{
		if (MTUyc8ripUy() > 0)
		{
			Invalidate(new Rectangle(0, 0, base.ClientSize.Width, 48));
		}
		else
		{
			jDZycbZl5Sf("这一步超过 60 秒，BP 自动取消");
		}
	}

	[SpecialName]
	private int MTUyc8ripUy()
	{
		return 60 - (int)((Environment.TickCount64 - zrBycm2etbG) / 1000);
	}

	private void jDZycbZl5Sf(string P_0, bool P_1 = true)
	{
		if (!p64yct6ItZa)
		{
			lMuycUKZOQj.Stop();
			p64yct6ItZa = true;
			NJ9yc9pSYSq?.Invoke(P_0);
			if (P_1 && !base.IsDisposed)
			{
				Close();
			}
		}
	}

	private void at7ycyh2Zcb()
	{
		CallbackScope50_0 CS_0024_003C_003E8__locals7 = new CallbackScope50_0();
		CS_0024_003C_003E8__locals7.KCs04lmIDQY = this;
		CS_0024_003C_003E8__locals7.hUP04IIElNe = CCaycvWB45u.Text.Trim();
		int? num = (hSoycBGBiCV.SelectedItem as BanPickPetOption)?.Id;
		List<int> list = (from id in RecruitBoard.Common.Where(O6iycIXU2e2.ContainsKey)
			where CS_0024_003C_003E8__locals7.qmf04ayyAUL(id, CS_0024_003C_003E8__locals7.KCs04lmIDQY.O6iycIXU2e2[id])
			select id).ToList();
		CS_0024_003C_003E8__locals7.wML04Ww6m9w = list.ToHashSet();
		List<(int, string)> list2 = OXNyclKkMKF.Where<(int, string)>(((int Id, string Name) p) => !CS_0024_003C_003E8__locals7.wML04Ww6m9w.Contains(p.Id) && CS_0024_003C_003E8__locals7.qmf04ayyAUL(p.Id, p.Name)).ToList();
		hSoycBGBiCV.BeginUpdate();
		hSoycBGBiCV.Items.Clear();
		if (list.Count > 0)
		{
			hSoycBGBiCV.Items.Add(new BanPickPetOption(0, $"常用（天梯常见 {list.Count} 只）" + (PJryc7AhvfU.MagicMode ? "\u3000· 色块数字 = 魔力" : ""), P_2: true));
			foreach (int item in list)
			{
				hSoycBGBiCV.Items.Add(new BanPickPetOption(item, O6iycIXU2e2[item], P_2: false));
			}
		}
		if (list2.Count > 0)
		{
			hSoycBGBiCV.Items.Add(new BanPickPetOption(0, $"全部（编号 {2000}~{4000}）", P_2: true));
			foreach (var item2 in list2)
			{
				hSoycBGBiCV.Items.Add(new BanPickPetOption(item2.Item1, item2.Item2, P_2: false));
			}
		}
		foreach (object item3 in hSoycBGBiCV.Items)
		{
			if (item3 is BanPickPetOption banPickPetOption && !banPickPetOption.Y2e04LYu94p() && banPickPetOption.Id == num)
			{
				hSoycBGBiCV.SelectedItem = banPickPetOption;
				break;
			}
		}
		hSoycBGBiCV.EndUpdate();
	}

	private void VHiycgH7leC(object? sender, DrawItemEventArgs P_1)
	{
		if (P_1.Index < 0 || !(hSoycBGBiCV.Items[P_1.Index] is BanPickPetOption banPickPetOption))
		{
			return;
		}
		Graphics graphics = P_1.Graphics;
		Rectangle bounds = P_1.Bounds;
		bool dGayE0bpXES = ClientThemeManager.DGayE0bpXES;
		Color color = (dGayE0bpXES ? Color.FromArgb(43, 43, 43) : Color.White);
		Color color2 = (dGayE0bpXES ? Color.FromArgb(238, 238, 238) : Color.FromArgb(34, 34, 34));
		Color color3 = color2;
		Color color4 = Color.FromArgb(153, 153, 153);
		if (ClientSkinPalette.HasSkin)
		{
			color = ClientSkinPalette.Card;
			color3 = ClientSkinPalette.Text;
			color4 = ClientSkinPalette.Muted;
		}
		if (!banPickPetOption.Y2e04LYu94p())
		{
			bool flag = (P_1.State & DrawItemState.Selected) != 0;
			bool flag2 = CUGyxTiYTM1(banPickPetOption.Id) != null;
			Color color5 = (PJryc7AhvfU.Done ? Color.Gray : ((!PJryc7AhvfU.TurnIsA) ? lgbycFiZIql : jAryciyqR0N));
			Color baseColor = color5;
			if (!ClientSkinPalette.HasSkin)
			{
				Color color6;
				if (flag)
				{
					int alpha = (dGayE0bpXES ? 90 : 40);
					color6 = Color.FromArgb(alpha, baseColor);
				}
				else
				{
					color6 = color;
				}
				using SolidBrush brush = new SolidBrush(color6);
				graphics.FillRectangle(brush, bounds);
			}
			else
			{
				ClientSkinPalette.DrawSurface(graphics, bounds, flag ? ClientSkinPalette.Selected : ClientSkinPalette.Card, 0);
			}
			Rectangle rectangle = new Rectangle(bounds.X + 6, bounds.Y + 4, 32, 32);
			JOwycEgmrSy(graphics, banPickPetOption.Id, rectangle);
			if (flag2)
			{
				using SolidBrush brush2 = new SolidBrush(Color.FromArgb(170, color));
				graphics.FillRectangle(brush2, rectangle);
			}
			Color color7 = ((!flag2) ? color3 : color4);
			Color p_ = color7;
			int num = ((!PJryc7AhvfU.MagicMode) ? 70 : ((int)Math.Round((float)(102 * base.DeviceDpi) / 96f)));
			DpiTextMetrics.erUyMgry6Mk(graphics, banPickPetOption.Name, Font, new Rectangle(bounds.X + 46, bounds.Y, Math.Max(40, bounds.Width - 46 - num), bounds.Height), p_, TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter);
			if (PJryc7AhvfU.MagicMode)
			{
				int num2 = RecruitBoard.Magic(banPickPetOption.Id);
				Color color8 = ((num2 >= 5) ? Color.FromArgb(201, 162, 39) : (num2 switch
				{
					3 => Color.FromArgb(123, 79, 201), 
					2 => Color.FromArgb(44, 111, 175), 
					4 => Color.FromArgb(166, 124, 0), 
					_ => Color.FromArgb(90, 100, 114), 
				}));
				Color baseColor2 = color8;
				float num3 = (float)base.DeviceDpi / 96f;
				int num4 = (int)Math.Round(24f * num3);
				int num5 = (int)Math.Round(20f * num3);
				Rectangle p_2 = new Rectangle(bounds.Right - (int)Math.Round(70f * num3) - num4, bounds.Y + (bounds.Height - num5) / 2, num4, num5);
				SmoothingMode smoothingMode = graphics.SmoothingMode;
				graphics.SmoothingMode = SmoothingMode.AntiAlias;
				using (GraphicsPath graphicsPath = new GraphicsPath())
				{
					int num6 = (int)Math.Round(5f * num3);
					graphicsPath.AddArc(p_2.X, p_2.Y, num6 * 2, num6 * 2, 180f, 90f);
					graphicsPath.AddArc(p_2.Right - num6 * 2, p_2.Y, num6 * 2, num6 * 2, 270f, 90f);
					graphicsPath.AddArc(p_2.Right - num6 * 2, p_2.Bottom - num6 * 2, num6 * 2, num6 * 2, 0f, 90f);
					graphicsPath.AddArc(p_2.X, p_2.Bottom - num6 * 2, num6 * 2, num6 * 2, 90f, 90f);
					graphicsPath.CloseFigure();
					using SolidBrush brush3 = new SolidBrush(Color.FromArgb(flag2 ? 90 : 255, baseColor2));
					graphics.FillPath(brush3, graphicsPath);
				}
				graphics.SmoothingMode = smoothingMode;
				DpiTextMetrics.erUyMgry6Mk(graphics, num2.ToString(), jK1ycNLgw0w, p_2, Color.FromArgb(flag2 ? 200 : 255, 255, 255, 255), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
			}
			DpiTextMetrics.erUyMgry6Mk(graphics, banPickPetOption.Id.ToString(), Font, new Rectangle(bounds.Right - 64, bounds.Y, 58, bounds.Height), color4, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
			return;
		}
		if (!ClientSkinPalette.HasSkin)
		{
			Color color9 = ((!dGayE0bpXES) ? Color.FromArgb(240, 240, 240) : Color.FromArgb(58, 58, 58));
			using SolidBrush brush4 = new SolidBrush(color9);
			graphics.FillRectangle(brush4, bounds);
		}
		else
		{
			ClientSkinPalette.DrawSurface(graphics, bounds, ClientSkinPalette.Panel, 0);
		}
		DpiTextMetrics.erUyMgry6Mk(graphics, banPickPetOption.Name, gu9ycCWtELi, new Rectangle(bounds.X + 8, bounds.Y, bounds.Width - 8, bounds.Height), color3, TextFormatFlags.VerticalCenter);
	}

	protected override void OnPaint(PaintEventArgs P_0)
	{
		base.OnPaint(P_0);
		Graphics graphics = P_0.Graphics;
		graphics.SmoothingMode = SmoothingMode.AntiAlias;
		bool dGayE0bpXES = ClientThemeManager.DGayE0bpXES;
		Color color = (dGayE0bpXES ? Color.FromArgb(238, 238, 238) : Color.FromArgb(34, 34, 34));
		Color color2 = (PJryc7AhvfU.Done ? Color.SeaGreen : (PJryc7AhvfU.TurnIsA ? jAryciyqR0N : lgbycFiZIql));
		string p_ = ((X0AycwJT4Xr.Length > 0) ? X0AycwJT4Xr : (PJryc7AhvfU.Done ? "BP 完成" : (PJryc7AhvfU.StepText(gu4ycVDMpj7, NkDyc3tEja4) + $" · 剩 {Math.Max(0, MTUyc8ripUy())} 秒")));
		if (ClientSkinPalette.HasSkin)
		{
			ClientSkinPalette.DrawSurface(graphics, new Rectangle(0, 0, base.ClientSize.Width, 44), ClientSkinPalette.Panel, ClientSkinPalette.Radius);
		}
		else
		{
			using SolidBrush brush = new SolidBrush(Color.FromArgb(dGayE0bpXES ? 70 : 28, color2));
			graphics.FillRectangle(brush, 0, 0, base.ClientSize.Width, 44);
		}
		DpiTextMetrics.erUyMgry6Mk(graphics, p_, urYychcQLu3, new Rectangle(0, 0, base.ClientSize.Width, 44), (X0AycwJT4Xr.Length > 0) ? color : color2, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
		string p_2 = (PJryc7AhvfU.Done ? "已完成" : (PJryc7AhvfU.IsBanPhase ? "① 禁用（红先）  ② 选择" : "① 禁用  ② 选择（蓝先）"));
		DpiTextMetrics.erUyMgry6Mk(graphics, p_2, raCycRUwXOY, new Rectangle(10, 0, 180, 44), Color.FromArgb(136, 136, 136), TextFormatFlags.VerticalCenter);
		DpiTextMetrics.erUyMgry6Mk(graphics, PJryc7AhvfU.MagicMode ? $"魔力赛制 · 每队 ≤ {16}" : "标准赛制", raCycRUwXOY, new Rectangle(base.ClientSize.Width - 190, 0, 180, 44), Color.FromArgb(136, 136, 136), TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
		qcZycHEbHNf(graphics, new Rectangle(16, 56, 180, 400), P_2: true, color);
		qcZycHEbHNf(graphics, new Rectangle(base.ClientSize.Width - 16 - 180, 56, 180, 400), P_2: false, color);
	}

	private void qcZycHEbHNf(Graphics P_0, Rectangle P_1, bool P_2, Color P_3)
	{
		Color color = (P_2 ? jAryciyqR0N : lgbycFiZIql);
		bool flag = !PJryc7AhvfU.Done && PJryc7AhvfU.TurnIsA == P_2;
		bool flag2 = !PJryc7AhvfU.Done && !flag;
		if (!ClientSkinPalette.HasSkin)
		{
			using (SolidBrush brush = new SolidBrush(Color.FromArgb(flag ? 36 : 12, color)))
			{
				P_0.FillRectangle(brush, P_1);
			}
			using Pen pen = new Pen(Color.FromArgb(flag2 ? 90 : 255, color), flag ? 3f : 1f);
			P_0.DrawRectangle(pen, P_1);
		}
		else
		{
			ClientSkinPalette.DrawSurface(P_0, P_1, flag ? ClientSkinPalette.Selected : ClientSkinPalette.Card, ClientSkinPalette.Radius);
			ClientThemeManager.oyPy0LG1BpL(P_0, Color.FromArgb(flag2 ? 90 : 255, color), P_1, ClientSkinPalette.Radius, (!flag) ? 1 : 2);
		}
		string text = (P_2 ? "红方" : "蓝方");
		if (!NkDyc3tEja4)
		{
			text += ((P_2 == gu4ycVDMpj7) ? "（你）" : "（对方）");
		}
		DpiTextMetrics.erUyMgry6Mk(P_0, text, y0aycXXvS59, new Rectangle(P_1.X, P_1.Y + 6, P_1.Width, 24), Color.FromArgb(flag2 ? 140 : 255, color), TextFormatFlags.HorizontalCenter);
		List<int> list = (P_2 ? PJryc7AhvfU.BanA : PJryc7AhvfU.BanB);
		List<int> p_ = list;
		List<int> p_2 = (P_2 ? PJryc7AhvfU.PickA : PJryc7AhvfU.PickB);
		int p_3 = P_1.Y + 40;
		p_3 = wT2yc05J5sR(P_0, P_1, p_3, "禁用", p_, color, flag2, P_3, P_8: true);
		object obj = ((!PJryc7AhvfU.MagicMode) ? "选择" : $"选择 · 魔力 {PJryc7AhvfU.TeamMagic(P_2)}/{16}");
		string p_4 = (string)obj;
		wT2yc05J5sR(P_0, P_1, p_3 + 10, p_4, p_2, color, flag2, P_3, P_8: false);
	}

	private int wT2yc05J5sR(Graphics P_0, Rectangle P_1, int P_2, string P_3, List<int> P_4, Color P_5, bool P_6, Color P_7, bool P_8)
	{
		DpiTextMetrics.PqIyMyQDlL7(P_0, P_3, Font, new Rectangle(P_1.X + 12, P_2, P_1.Width - 24, 18), Color.FromArgb(P_6 ? 140 : 255, P_7));
		P_2 += 22;
		int num = P_1.X + (P_1.Width - 156) / 2;
		for (int i = 0; i < 6; i++)
		{
			Rectangle rectangle = new Rectangle(num + i % 3 * 54, P_2 + i / 3 * 70, 48, 48);
			if (ClientSkinPalette.HasSkin)
			{
				ClientSkinPalette.DrawSurface(P_0, rectangle, ClientSkinPalette.Panel, 6);
			}
			using (Pen pen = new Pen(Color.FromArgb(P_6 ? 70 : 160, P_5))
			{
				DashStyle = ((i >= P_4.Count) ? DashStyle.Dash : DashStyle.Solid)
			})
			{
				P_0.DrawRectangle(pen, rectangle);
			}
			if (i >= P_4.Count)
			{
				continue;
			}
			JOwycEgmrSy(P_0, P_4[i], Rectangle.Inflate(rectangle, -3, -3));
			if (P_8)
			{
				using Pen pen2 = new Pen(Color.FromArgb(200, 85, 85, 85), 3f);
				P_0.DrawLine(pen2, rectangle.Left + 4, rectangle.Bottom - 4, rectangle.Right - 4, rectangle.Top + 4);
			}
			string value;
			string p_ = (O6iycIXU2e2.TryGetValue(P_4[i], out value) ? value : ("#" + P_4[i]));
			DpiTextMetrics.erUyMgry6Mk(P_0, p_, raCycRUwXOY, new Rectangle(rectangle.X - 4, rectangle.Bottom + 1, rectangle.Width + 8, 14), Color.FromArgb(P_6 ? 140 : 255, P_7), TextFormatFlags.EndEllipsis | TextFormatFlags.HorizontalCenter);
		}
		return P_2 + 140;
	}

	private void JOwycEgmrSy(Graphics P_0, int P_1, Rectangle P_2)
	{
		string text = b9oycWZylLG(P_1, delegate
		{
			try
			{
				BeginInvoke(delegate
				{
					hSoycBGBiCV.Invalidate();
					Invalidate();
				});
			}
			catch
			{
			}
		});
		Image value = null;
		if (text != null && !gIGycqUspUN.TryGetValue(text, out value))
		{
			try
			{
				value = Image.FromFile(text);
			}
			catch
			{
				value = null;
			}
			gIGycqUspUN[text] = value;
		}
		if (value != null)
		{
			PixelAlignedImageRenderer.Jl72jdLPgw(P_0, value, P_2);
			return;
		}
		using SolidBrush brush = new SolidBrush(Color.FromArgb(48, 136, 136, 136));
		P_0.FillRectangle(brush, P_2);
		DpiTextMetrics.erUyMgry6Mk(P_0, P_1.ToString(), XHHycQev9LG, P_2, Color.Gray, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
	}

	protected override void Dispose(bool P_0)
	{
		if (P_0)
		{
			lMuycUKZOQj.Dispose();
			IZVycnB5Mxw.Dispose();
			gu9ycCWtELi.Dispose();
			urYychcQLu3.Dispose();
			y0aycXXvS59.Dispose();
			raCycRUwXOY.Dispose();
			XHHycQev9LG.Dispose();
			jK1ycNLgw0w.Dispose();
			foreach (Image value in gIGycqUspUN.Values)
			{
				value?.Dispose();
			}
			gIGycqUspUN.Clear();
		}
		base.Dispose(P_0);
	}

	static BanPickForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		jAryciyqR0N = Color.FromArgb(192, 57, 43);
		lgbycFiZIql = Color.FromArgb(44, 111, 175);
	}

	[CompilerGenerated]
	private void ou7ycucW6sg(object? _, EventArgs P_1)
	{
		at7ycyh2Zcb();
	}

	[CompilerGenerated]
	private void wZeycKeFfwd(object? _, EventArgs P_1)
	{
		XmqyxAOhmUe();
	}

	[CompilerGenerated]
	private void ehKycP8Qrbv(object? _, MouseEventArgs P_1)
	{
		int num = hSoycBGBiCV.IndexFromPoint(P_1.Location);
		if (num != MlvycatOteK)
		{
			MlvycatOteK = num;
			object obj = ((num < 0 || !(hSoycBGBiCV.Items[num] is BanPickPetOption banPickPetOption) || banPickPetOption.Y2e04LYu94p()) ? null : CUGyxTiYTM1(banPickPetOption.Id));
			string text = (string)obj;
			IZVycnB5Mxw.SetToolTip(hSoycBGBiCV, text ?? "");
		}
	}

	[CompilerGenerated]
	private void JLIycGge8h7(object? _, EventArgs P_1)
	{
		XmqyxAOhmUe();
	}

	[CompilerGenerated]
	private void gEKyc6WKyyi(object? _, EventArgs P_1)
	{
		jDZycbZl5Sf("你取消了 BP");
	}

	[CompilerGenerated]
	private void ioXycoVCcH6(object? _, EventArgs P_1)
	{
		OiByxz5H7Df();
	}

	[CompilerGenerated]
	private void v1hycMhhCSu(object? _, FormClosingEventArgs P_1)
	{
		if (!p64yct6ItZa && !PJryc7AhvfU.Done)
		{
			jDZycbZl5Sf("你关闭了 BP 窗口", P_1: false);
		}
	}

	[CompilerGenerated]
	private void gqAycSuHtAY()
	{
		try
		{
			BeginInvoke(delegate
			{
				hSoycBGBiCV.Invalidate();
				Invalidate();
			});
		}
		catch
		{
		}
	}

	[CompilerGenerated]
	private void pGnycxvQoGI()
	{
		hSoycBGBiCV.Invalidate();
		Invalidate();
	}
}
