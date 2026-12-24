using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Controls;
using MxClient.UI.Recovered;
using MxClient.UI.Rendering;

namespace MxClient.UI.Theming;

internal static class ClientThemeManager
{
	private sealed class OriginalControlTheme
	{
		public Color? IaI08XhQv65;

		public Color? tTb08RlajeH;

		public Color mnd08Qn4GZh;

		public FlatStyle? uP408N9U6Ip;

		public BorderStyle? IRD0822yEwa;

		public bool nOG089CHsQI;

		public bool kRt08kYhiO1;

		public bool mgH08pF2ktO;

		public int LfX08sFjluL;

		public DrawMode? umD08TTT80s;

		public TabDrawMode? QC408AV4rpm;

		static OriginalControlTheme()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_0
	{
		public TabControl rPp0O06eR6Z;

		static CallbackScope55_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope56_0
	{
		public ButtonBase WAy0Ouc8C7o;

		static CallbackScope56_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope58_0
	{
		public ListView Q4j0O6pUTZo;

		static CallbackScope58_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public static Color V4Ry03HliVo;

	public static readonly Color IQ2y0VBRgEP;

	public static readonly Color pRNy0lcxtcS;

	public static readonly Color zAjy0I7Uch0;

	public static readonly Color hFIy0WL8cJK;

	public static readonly Color GDNy0qAoiNC;

	public static readonly Color KeRy0v9rx0M;

	public static Color XH1y0BxwOkV;

	public static Color oluy0jZkiRd;

	public static readonly Color USOy0Zv3DHP;

	public static Color qVSy0UllGDZ;

	public static Color eqEy0mk9blk;

	public static readonly Color IE8y0tlqpsF;

	public static Color XtOy0wdB8lV;

	public static readonly Color qfDy0C9AOFC;

	public static readonly Color FIky0hwhfRX;

	public static readonly Color WuBy0XNRTbA;

	public static readonly Color Wipy0RBDAgW;

	public static readonly Color uaZy0QaU3hr;

	public static readonly Color ekTy0NBjrv8;

	public static readonly Color bqRy02uppba;

	public static readonly Color EZFy09dCIN7;

	public static readonly Color OgUy0k36D8L;

	public static readonly Color sLwy0pwPoJX;

	public static readonly Color krdy0sgBmPV;

	public static readonly Color fr5y0TdQ2e5;

	public static readonly Color jdsy0AKnLHx;

	public static readonly Color lKIy016xAC4;

	public static readonly Color h4Ty0fWJGa0;

	public static readonly Color Ddfy0zNG5uh;

	public static readonly Font xkcyEbAWtZs;

	private static readonly Font QjqyEyLgoii;

	public static readonly Font TCUyEgya343;

	public static readonly Font irpyEHcFZJN;

	public static bool DGayE0bpXES;

	private static readonly (int, int)[] eE9yEELVFb9;

	private static readonly (int, int)[] KPjyEu7pxSG;

	private static readonly ConditionalWeakTable<Control, OriginalControlTheme> lYIyEKC0qKC;

	private static readonly ConditionalWeakTable<Control, object> themedComboBoxes;

	public static bool aTsyEGDDJNF;

	public static bool onhyE6hUXmo;

	public static float l13yEocK6jZ;

	private static Font? sZdyEMr44Pt;

	private static Font? YEhyESBRZey;

	private static float yYRyEx2UrUJ;

	private static readonly StringFormat A4byEc33G5f;

	private static readonly StringFormat gYuyErr1VBq;

	public static int RpryE5Zx0Ic;

	private static readonly Dictionary<int, Font> gaPyELJ0GFa;

	public static readonly Dictionary<string, Point> UDDyE8hs146;

	private static int nISyHp2Sa39(int P_0, (int, int)[] map)
	{
		if (P_0 > map[0].Item1)
		{
			int num = 1;
			while (true)
			{
				if (num >= map.Length)
				{
					return map[^1].Item2;
				}
				if (P_0 <= map[num].Item1)
				{
					break;
				}
				num++;
			}
			var (num2, num3) = map[num - 1];
			var (num4, num5) = map[num];
			return num3 + (num5 - num3) * (P_0 - num2) / Math.Max(1, num4 - num2);
		}
		return map[0].Item2;
	}

	private static int ld2yHswNUxN(Color P_0)
	{
		return Math.Max(P_0.R, Math.Max(P_0.G, P_0.B)) - Math.Min(P_0.R, Math.Min(P_0.G, P_0.B));
	}

	private static int PmKyHTB3kJB(Color P_0)
	{
		return (P_0.R + P_0.G + P_0.B) / 3;
	}

	private static Color JXyyHAnZje2(Color P_0, int P_1)
	{
		return Color.FromArgb(P_0.A, P_1, P_1, P_1);
	}

	public static Color HW2yH1waNlv(Color P_0)
	{
		if (!ClientSkinPalette.HasSkin)
		{
			if (!DGayE0bpXES)
			{
				return SkinArtworkCache.n1gylXg29bO(P_0);
			}
			if (P_0.A == 0)
			{
				return P_0;
			}
			int num = ld2yHswNUxN(P_0);
			int num2 = PmKyHTB3kJB(P_0);
			if (num2 >= 144)
			{
				if (num >= 12)
				{
					if (num >= 60 || num2 < 192)
					{
						return P_0;
					}
					int num3 = nISyHp2Sa39(num2, eE9yEELVFb9) + 22;
					return Color.FromArgb(P_0.A, Math.Clamp(num3 + (P_0.R - num2) * 6 / 10, 0, 255), Math.Clamp(num3 + (P_0.G - num2) * 6 / 10, 0, 255), Math.Clamp(num3 + (P_0.B - num2) * 6 / 10, 0, 255));
				}
				if (SkinArtworkCache.uaEyIbWa6ZU())
				{
					Color baseColor = ((num2 >= 249) ? SkinArtworkCache.wnGyIr0ym9b : ((num2 < 239) ? SkinArtworkCache.aKcyI5qy02P : SkinArtworkCache.xZoyIcOGec0));
					return Color.FromArgb(P_0.A, baseColor);
				}
				return JXyyHAnZje2(P_0, nISyHp2Sa39(num2, eE9yEELVFb9));
			}
			return P_0;
		}
		return ClientSkinPalette.MapSurface(P_0);
	}

	public static Color vE9yHfQ4kRh(Color P_0)
	{
		if (ClientSkinPalette.HasSkin)
		{
			return ClientSkinPalette.MapText(P_0);
		}
		if (DGayE0bpXES && P_0.A != 0)
		{
			int num = PmKyHTB3kJB(P_0);
			if (ld2yHswNUxN(P_0) < 12)
			{
				if (num >= 144)
				{
					return P_0;
				}
				return JXyyHAnZje2(P_0, nISyHp2Sa39(num, KPjyEu7pxSG));
			}
			if (num >= 128)
			{
				return P_0;
			}
			return Color.FromArgb(P_0.A, (P_0.R + 255) / 2, (P_0.G + 255) / 2, (P_0.B + 255) / 2);
		}
		return P_0;
	}

	public static void rjIyHzZyWZ1(Graphics P_0, Color P_1, int P_2, int P_3, int P_4, int P_5)
	{
		if (P_4 <= 0 || P_5 <= 0)
		{
			return;
		}
		using SolidBrush brush = new SolidBrush(NOMy0bfvH6q(P_1));
		P_0.FillRectangle(brush, P_2, P_3, P_4, P_5);
	}

	public static Color NOMy0bfvH6q(Color P_0)
	{
		if (ClientSkinPalette.HasSkin)
		{
			return ClientSkinPalette.MapEdge(P_0);
		}
		if (!DGayE0bpXES)
		{
			return SkinArtworkCache.HRfylRMcJqj(P_0);
		}
		if (P_0.A == 0 || ld2yHswNUxN(P_0) >= 12)
		{
			return P_0;
		}
		int num = PmKyHTB3kJB(P_0);
		if (SkinArtworkCache.uaEyIbWa6ZU() && num >= 144)
		{
			return Color.FromArgb(P_0.A, SkinArtworkCache.TxiyI8JXXrq);
		}
		if (num >= 144)
		{
			return JXyyHAnZje2(P_0, Math.Min(128, nISyHp2Sa39(num, eE9yEELVFb9) + 48));
		}
		return JXyyHAnZje2(P_0, nISyHp2Sa39(num, KPjyEu7pxSG));
	}

	public static void RmGy0ym2V0k(Control P_0)
	{
		foreach (Control control in P_0.Controls)
		{
			fmRy0Hce4Ho(control);
		}
	}

	internal static bool pcby0gWErQl(Control P_0)
	{
		if ((!(P_0 is FlashActiveXHost) && !(P_0 is IThemeExcludedSurface)) || 1 == 0)
		{
			return (P_0.GetType().Namespace ?? "").StartsWith("Microsoft.Web.WebView2", StringComparison.Ordinal);
		}
		return true;
	}

	internal static void fmRy0Hce4Ho(Control P_0, bool P_1 = false)
	{
		if (pcby0gWErQl(P_0) || (P_0 is RichTextBox && P_0.Parent is BattleReportForm))
		{
			return;
		}
		if (!P_1 || P_0.Visible)
		{
			fily0ujcp95(P_0, P_0.GetType().Namespace == typeof(Control).Namespace);
			if (P_0.HasChildren)
			{
				foreach (Control control in P_0.Controls)
				{
					fmRy0Hce4Ho(control, P_1);
				}
			}
			if (P_1 && P_0 is BattleReportForm battleReportForm)
			{
				battleReportForm.UA0LUSE4Ae();
			}
			P_0.Invalidate();
		}
		else
		{
			P_0.VisibleChanged -= pSay00qtHGu;
			P_0.VisibleChanged += pSay00qtHGu;
		}
	}

	private static void pSay00qtHGu(object? sender, EventArgs P_1)
	{
		if (sender is Control { Visible: not false, IsDisposed: false, Disposing: false } control)
		{
			control.VisibleChanged -= pSay00qtHGu;
			fmRy0Hce4Ho(control, P_1: true);
		}
	}

	public static void j9Ey0EZQ9HN(Form P_0)
	{
		if (!pcby0gWErQl(P_0))
		{
			fily0ujcp95(P_0, P_1: false);
			RmGy0ym2V0k(P_0);
			if (ClientSkinPalette.HasSkin)
			{
				ThemedControlPainter.Tmcy8QTP58K(P_0);
			}
		}
	}

	private static void fily0ujcp95(Control P_0, bool P_1)
	{
		if (lYIyEKC0qKC.TryGetValue(P_0, out var value))
		{
			if ((DGayE0bpXES || ClientSkinPalette.HasSkin) && value.mgH08pF2ktO == DGayE0bpXES && value.LfX08sFjluL == ClientSkinPalette.Revision && value.kRt08kYhiO1 == SkinArtworkCache.uaEyIbWa6ZU())
			{
				return;
			}
			QLMy0KhmnNF(P_0, value);
		}
		if (!DGayE0bpXES && !ClientSkinPalette.HasSkin)
		{
			return;
		}
		PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(P_0);
		Color backColor = P_0.BackColor;
		Color foreColor = P_0.ForeColor;
		OriginalControlTheme originalControlTheme = new OriginalControlTheme
		{
			IaI08XhQv65 = (properties["BackColor"].ShouldSerializeValue(P_0) ? new Color?(backColor) : ((Color?)null)),
			tTb08RlajeH = (properties["ForeColor"].ShouldSerializeValue(P_0) ? new Color?(foreColor) : ((Color?)null)),
			kRt08kYhiO1 = SkinArtworkCache.uaEyIbWa6ZU(),
			mgH08pF2ktO = DGayE0bpXES,
			LfX08sFjluL = ClientSkinPalette.Revision
		};
		if (P_0 is ButtonBase buttonBase)
		{
			originalControlTheme.uP408N9U6Ip = buttonBase.FlatStyle;
			originalControlTheme.mnd08Qn4GZh = buttonBase.FlatAppearance.BorderColor;
		}
		if (P_0 is ComboBox comboBox)
		{
			originalControlTheme.uP408N9U6Ip = comboBox.FlatStyle;
			originalControlTheme.umD08TTT80s = comboBox.DrawMode;
		}
		if (P_0 is TextBoxBase textBoxBase)
		{
			originalControlTheme.IRD0822yEwa = textBoxBase.BorderStyle;
		}
		if (P_0 is UpDownBase upDownBase)
		{
			originalControlTheme.IRD0822yEwa = upDownBase.BorderStyle;
		}
		if (P_0 is ListView listView)
		{
			originalControlTheme.nOG089CHsQI = listView.OwnerDraw;
			originalControlTheme.IRD0822yEwa = listView.BorderStyle;
		}
		if (P_0 is ListBox listBox)
		{
			originalControlTheme.IRD0822yEwa = listBox.BorderStyle;
		}
		if (P_0 is TreeView treeView)
		{
			originalControlTheme.IRD0822yEwa = treeView.BorderStyle;
		}
		if (P_0 is TabControl tabControl)
		{
			originalControlTheme.QC408AV4rpm = tabControl.DrawMode;
		}
		lYIyEKC0qKC.Add(P_0, originalControlTheme);
		P_0.BackColor = (ClientSkinPalette.HasSkin ? ClientSkinPalette.ControlBackground(P_0, backColor) : HW2yH1waNlv(backColor));
		P_0.ForeColor = (ClientSkinPalette.HasSkin ? ClientSkinPalette.ControlText(foreColor, P_0.BackColor) : vE9yHfQ4kRh(foreColor));
		ClientSkinPalette.AttachHover(P_0);
		if (P_0 is ComboBox comboBox2)
		{
			comboBox2.FlatStyle = FlatStyle.Flat;
			if (comboBox2.DropDownStyle == ComboBoxStyle.DropDownList)
			{
				EnableThemedComboItems(comboBox2);
				comboBox2.DrawMode = DrawMode.OwnerDrawFixed;
			}
		}
		if (P_0 is UpDownBase { BorderStyle: BorderStyle.Fixed3D } upDownBase2)
		{
			upDownBase2.BorderStyle = BorderStyle.FixedSingle;
		}
		if (ClientSkinPalette.HasSkin)
		{
			if (P_0 is ListBox { BorderStyle: BorderStyle.Fixed3D } listBox2)
			{
				listBox2.BorderStyle = BorderStyle.FixedSingle;
			}
			if (P_0 is ListView { BorderStyle: BorderStyle.Fixed3D } listView2)
			{
				listView2.BorderStyle = BorderStyle.FixedSingle;
			}
			if (P_0 is TreeView { BorderStyle: BorderStyle.Fixed3D } treeView2)
			{
				treeView2.BorderStyle = BorderStyle.FixedSingle;
			}
			if (P_0.GetType() == typeof(TabControl) && P_0 is TabControl { DrawMode: TabDrawMode.Normal } tabControl2)
			{
				LW3y0PICeLW(tabControl2);
				tabControl2.DrawMode = TabDrawMode.OwnerDrawFixed;
			}
		}
		if (!P_1)
		{
			return;
		}
		if (P_0 is ButtonBase { FlatStyle: var flatStyle } buttonBase2)
		{
			if ((uint)(flatStyle - 2) <= 1u)
			{
				buttonBase2.FlatStyle = FlatStyle.Flat;
				buttonBase2.BackColor = HW2yH1waNlv(Color.FromArgb(253, 253, 253));
				buttonBase2.FlatAppearance.BorderColor = NOMy0bfvH6q(Color.FromArgb(208, 208, 208));
			}
			iosy0GU1ZeR(buttonBase2);
		}
		if (P_0 is TextBoxBase { BorderStyle: BorderStyle.Fixed3D } textBoxBase2)
		{
			textBoxBase2.BorderStyle = BorderStyle.FixedSingle;
		}
		if (P_0 is ListView listView3)
		{
			Wnay0ooZQJc(listView3);
			listView3.OwnerDraw = true;
		}
	}

	private static void QLMy0KhmnNF(Control P_0, OriginalControlTheme P_1)
	{
		lYIyEKC0qKC.Remove(P_0);
		Color? iaI08XhQv = P_1.IaI08XhQv65;
		if (!iaI08XhQv.HasValue)
		{
			P_0.ResetBackColor();
		}
		else
		{
			Color valueOrDefault = iaI08XhQv.GetValueOrDefault();
			P_0.BackColor = valueOrDefault;
		}
		iaI08XhQv = P_1.tTb08RlajeH;
		if (!iaI08XhQv.HasValue)
		{
			P_0.ResetForeColor();
		}
		else
		{
			Color valueOrDefault2 = iaI08XhQv.GetValueOrDefault();
			P_0.ForeColor = valueOrDefault2;
		}
		if (P_0 is ButtonBase buttonBase)
		{
			FlatStyle? uP408N9U6Ip = P_1.uP408N9U6Ip;
			if (uP408N9U6Ip.HasValue)
			{
				FlatStyle valueOrDefault3 = uP408N9U6Ip.GetValueOrDefault();
				buttonBase.FlatStyle = valueOrDefault3;
				buttonBase.FlatAppearance.BorderColor = P_1.mnd08Qn4GZh;
			}
		}
		if (P_0 is ComboBox comboBox)
		{
			FlatStyle? uP408N9U6Ip2 = P_1.uP408N9U6Ip;
			if (uP408N9U6Ip2.HasValue)
			{
				FlatStyle valueOrDefault4 = uP408N9U6Ip2.GetValueOrDefault();
				comboBox.FlatStyle = valueOrDefault4;
			}
			DrawMode? umD08TTT80s = P_1.umD08TTT80s;
			if (umD08TTT80s.HasValue)
			{
				DrawMode valueOrDefault5 = umD08TTT80s.GetValueOrDefault();
				comboBox.DrawMode = valueOrDefault5;
			}
		}
		if (P_0 is UpDownBase upDownBase)
		{
			BorderStyle? iRD0822yEwa = P_1.IRD0822yEwa;
			if (iRD0822yEwa.HasValue)
			{
				BorderStyle valueOrDefault6 = iRD0822yEwa.GetValueOrDefault();
				upDownBase.BorderStyle = valueOrDefault6;
			}
		}
		if (P_0 is TextBoxBase textBoxBase)
		{
			BorderStyle? iRD0822yEwa2 = P_1.IRD0822yEwa;
			if (iRD0822yEwa2.HasValue)
			{
				BorderStyle valueOrDefault7 = iRD0822yEwa2.GetValueOrDefault();
				textBoxBase.BorderStyle = valueOrDefault7;
			}
		}
		if (P_0 is ListView listView)
		{
			listView.OwnerDraw = P_1.nOG089CHsQI;
			BorderStyle? iRD0822yEwa3 = P_1.IRD0822yEwa;
			if (iRD0822yEwa3.HasValue)
			{
				BorderStyle valueOrDefault8 = iRD0822yEwa3.GetValueOrDefault();
				listView.BorderStyle = valueOrDefault8;
			}
		}
		if (P_0 is ListBox listBox)
		{
			BorderStyle? iRD0822yEwa4 = P_1.IRD0822yEwa;
			if (iRD0822yEwa4.HasValue)
			{
				BorderStyle valueOrDefault9 = iRD0822yEwa4.GetValueOrDefault();
				listBox.BorderStyle = valueOrDefault9;
			}
		}
		if (P_0 is TreeView treeView)
		{
			BorderStyle? iRD0822yEwa5 = P_1.IRD0822yEwa;
			if (iRD0822yEwa5.HasValue)
			{
				BorderStyle valueOrDefault10 = iRD0822yEwa5.GetValueOrDefault();
				treeView.BorderStyle = valueOrDefault10;
			}
		}
		if (P_0 is TabControl tabControl)
		{
			TabDrawMode? qC408AV4rpm = P_1.QC408AV4rpm;
			if (qC408AV4rpm.HasValue)
			{
				TabDrawMode valueOrDefault11 = qC408AV4rpm.GetValueOrDefault();
				tabControl.DrawMode = valueOrDefault11;
			}
		}
	}

	private static void LW3y0PICeLW(TabControl P_0)
	{
		CallbackScope55_0 CS_0024_003C_003E8__locals10 = new CallbackScope55_0();
		CS_0024_003C_003E8__locals10.rPp0O06eR6Z = P_0;
		if (themedComboBoxes.TryGetValue(CS_0024_003C_003E8__locals10.rPp0O06eR6Z, out var _))
		{
			return;
		}
		themedComboBoxes.Add(CS_0024_003C_003E8__locals10.rPp0O06eR6Z, CS_0024_003C_003E8__locals10.rPp0O06eR6Z);
		CS_0024_003C_003E8__locals10.rPp0O06eR6Z.DrawItem += delegate(object? _, DrawItemEventArgs e)
		{
			if (ClientSkinPalette.HasSkin && e.Index >= 0 && e.Index < CS_0024_003C_003E8__locals10.rPp0O06eR6Z.TabPages.Count)
			{
				TabPage tabPage = CS_0024_003C_003E8__locals10.rPp0O06eR6Z.TabPages[e.Index];
				Rectangle p_ = Rectangle.Inflate(e.Bounds, -1, -1);
				ClientSkinPalette.DrawSurface(e.Graphics, p_, (e.Index == CS_0024_003C_003E8__locals10.rPp0O06eR6Z.SelectedIndex) ? ClientSkinPalette.Selected : ClientSkinPalette.Panel, 6);
				int num = 4;
				ImageList imageList = CS_0024_003C_003E8__locals10.rPp0O06eR6Z.ImageList;
				if (imageList != null)
				{
					int num2 = (string.IsNullOrEmpty(tabPage.ImageKey) ? tabPage.ImageIndex : imageList.Images.IndexOfKey(tabPage.ImageKey));
					int num3 = num2;
					if (num3 >= 0 && num3 < imageList.Images.Count)
					{
						Image image = imageList.Images[num3];
						e.Graphics.DrawImage(image, p_.X + 4, p_.Y + (p_.Height - image.Height) / 2, image.Width, image.Height);
						num += image.Width + 3;
					}
				}
				DpiTextMetrics.erUyMgry6Mk(e.Graphics, tabPage.Text, CS_0024_003C_003E8__locals10.rPp0O06eR6Z.Font, new Rectangle(p_.X + num, p_.Y, Math.Max(0, p_.Width - num - 4), p_.Height), ClientSkinPalette.Text, TextFormatFlags.EndEllipsis | TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
				if ((e.State & DrawItemState.Focus) != DrawItemState.None)
				{
					e.DrawFocusRectangle();
				}
			}
		};
	}

	private static void iosy0GU1ZeR(ButtonBase P_0)
	{
		CallbackScope56_0 CS_0024_003C_003E8__locals12 = new CallbackScope56_0();
		CS_0024_003C_003E8__locals12.WAy0Ouc8C7o = P_0;
		if (themedComboBoxes.TryGetValue(CS_0024_003C_003E8__locals12.WAy0Ouc8C7o, out var _))
		{
			return;
		}
		themedComboBoxes.Add(CS_0024_003C_003E8__locals12.WAy0Ouc8C7o, CS_0024_003C_003E8__locals12.WAy0Ouc8C7o);
		CS_0024_003C_003E8__locals12.WAy0Ouc8C7o.Paint += delegate(object? _, PaintEventArgs e)
		{
			if (DGayE0bpXES && !CS_0024_003C_003E8__locals12.WAy0Ouc8C7o.Enabled && CS_0024_003C_003E8__locals12.WAy0Ouc8C7o is Button)
			{
				Rectangle rect = Rectangle.Inflate(CS_0024_003C_003E8__locals12.WAy0Ouc8C7o.ClientRectangle, -2, -2);
				using (SolidBrush brush = new SolidBrush(CS_0024_003C_003E8__locals12.WAy0Ouc8C7o.BackColor))
				{
					e.Graphics.FillRectangle(brush, rect);
				}
				DpiTextMetrics.erUyMgry6Mk(e.Graphics, CS_0024_003C_003E8__locals12.WAy0Ouc8C7o.Text, CS_0024_003C_003E8__locals12.WAy0Ouc8C7o.Font, CS_0024_003C_003E8__locals12.WAy0Ouc8C7o.ClientRectangle, Color.FromArgb(140, 140, 140), TextFormatFlags.EndEllipsis | TextFormatFlags.HorizontalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
			}
		};
	}

    private static void EnableThemedComboItems(ComboBox combo)
    {
        if (themedComboBoxes.TryGetValue(combo, out _))
            return;

        themedComboBoxes.Add(combo, combo);
        combo.DrawItem += DrawComboItem;
    }

    private static void DrawComboItem(object? sender, DrawItemEventArgs e)
    {
        if (sender is not ComboBox combo)
            return;

        bool editing = e.State.HasFlag(DrawItemState.ComboBoxEdit);
        bool selected = !editing && e.State.HasFlag(DrawItemState.Selected);
        Color fill = combo.BackColor;
        Color text = combo.Enabled ? combo.ForeColor : SystemColors.GrayText;
        if (selected)
        {
            fill = ClientSkinPalette.HasSkin ? ClientSkinPalette.Selected : Color.FromArgb(60, 90, 128);
            text = ClientSkinPalette.HasSkin ? ClientSkinPalette.Text : Color.White;
        }

        using var brush = new SolidBrush(fill);
        e.Graphics.FillRectangle(brush, e.Bounds);
        string label = e.Index >= 0 && e.Index < combo.Items.Count
            ? combo.GetItemText(combo.Items[e.Index]) : editing ? combo.Text : "";
        var bounds = new Rectangle(e.Bounds.X + 2, e.Bounds.Y, e.Bounds.Width - 2, e.Bounds.Height);
        DpiTextMetrics.erUyMgry6Mk(e.Graphics, label, e.Font ?? combo.Font, bounds, text,
            TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
    }

	private static void Wnay0ooZQJc(ListView P_0)
	{
		CallbackScope58_0 CS_0024_003C_003E8__locals8 = new CallbackScope58_0();
		CS_0024_003C_003E8__locals8.Q4j0O6pUTZo = P_0;
		if (themedComboBoxes.TryGetValue(CS_0024_003C_003E8__locals8.Q4j0O6pUTZo, out var _))
		{
			return;
		}
		themedComboBoxes.Add(CS_0024_003C_003E8__locals8.Q4j0O6pUTZo, CS_0024_003C_003E8__locals8.Q4j0O6pUTZo);
		CS_0024_003C_003E8__locals8.Q4j0O6pUTZo.DrawColumnHeader += delegate(object? _, DrawListViewColumnHeaderEventArgs e)
		{
			if (DGayE0bpXES || ClientSkinPalette.HasSkin)
			{
				using (SolidBrush brush = new SolidBrush(ClientSkinPalette.HasSkin ? ClientSkinPalette.Panel : Color.FromArgb(51, 51, 52)))
				{
					e.Graphics.FillRectangle(brush, e.Bounds);
				}
				Color color = (ClientSkinPalette.HasSkin ? ClientSkinPalette.Edge : Color.FromArgb(85, 85, 86));
				using (Pen pen = new Pen(color))
				{
					e.Graphics.DrawLine(pen, e.Bounds.Right - 1, e.Bounds.Top, e.Bounds.Right - 1, e.Bounds.Bottom - 1);
					e.Graphics.DrawLine(pen, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right - 1, e.Bounds.Bottom - 1);
				}
				Rectangle p_ = new Rectangle(e.Bounds.X + 4, e.Bounds.Y, e.Bounds.Width - 6, e.Bounds.Height);
				DpiTextMetrics.erUyMgry6Mk(e.Graphics, e.Header?.Text ?? "", e.Font ?? CS_0024_003C_003E8__locals8.Q4j0O6pUTZo.Font, p_, ClientSkinPalette.HasSkin ? ClientSkinPalette.Text : Color.FromArgb(230, 230, 230), TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter);
			}
			else
			{
				e.DrawDefault = true;
			}
		};
		CS_0024_003C_003E8__locals8.Q4j0O6pUTZo.DrawItem += delegate(object? _, DrawListViewItemEventArgs e)
		{
			e.DrawDefault = true;
		};
		CS_0024_003C_003E8__locals8.Q4j0O6pUTZo.DrawSubItem += delegate(object? _, DrawListViewSubItemEventArgs e)
		{
			e.DrawDefault = true;
		};
	}

	public static void caEy0MiDoZg(Graphics P_0, Color P_1, Rectangle P_2)
	{
		if (P_2.Width <= 0 || P_2.Height <= 0)
		{
			return;
		}
		if (ClientSkinPalette.HasSkin && P_2.Width >= 24 && P_2.Height >= 18 && ClientSkinPalette.IsSurface(HW2yH1waNlv(P_1)))
		{
			ClientSkinPalette.DrawSurface(P_0, P_2, HW2yH1waNlv(P_1), BXGy0nmx8wB());
			return;
		}
		using SolidBrush brush = new SolidBrush(HW2yH1waNlv(P_1));
		P_0.FillRectangle(brush, P_2);
	}

	public static void LDNy0SFnJZh(Graphics P_0, Color P_1, int P_2, int P_3, int P_4, int P_5)
	{
		caEy0MiDoZg(P_0, P_1, new Rectangle(P_2, P_3, P_4, P_5));
	}

	public static void tnny0xTpoOR(Graphics P_0, Color P_1, Rectangle P_2)
	{
		LDNy0SFnJZh(P_0, P_1, P_2.X, P_2.Y, P_2.Width, 1);
		LDNy0SFnJZh(P_0, P_1, P_2.X, P_2.Y + P_2.Height - 1, P_2.Width, 1);
		LDNy0SFnJZh(P_0, P_1, P_2.X, P_2.Y, 1, P_2.Height);
		LDNy0SFnJZh(P_0, P_1, P_2.X + P_2.Width - 1, P_2.Y, 1, P_2.Height);
	}

	public static void epOy0cgQ5eb(Graphics P_0, Rectangle P_1, Color P_2, int P_3 = 0)
	{
		Point[] array = new Point[3]
		{
			P_1.Location,
			new Point(P_1.Right, P_1.Bottom),
			new Point(P_1.Right - P_3, P_1.Bottom - P_3)
		};
		P_0.TransformPoints(CoordinateSpace.Device, CoordinateSpace.World, array);
		Point point = array[0];
		int num = array[1].X - 1;
		int num2 = array[1].Y - 1;
		if (num <= point.X || num2 <= point.Y)
		{
			return;
		}
		GraphicsState gstate = P_0.Save();
		try
		{
			P_0.ResetTransform();
			P_0.PageUnit = GraphicsUnit.Pixel;
			P_0.PageScale = 1f;
			P_0.SmoothingMode = SmoothingMode.None;
			P_0.PixelOffsetMode = PixelOffsetMode.None;
			using Pen pen = new Pen(P_2, 1f);
			P_0.DrawRectangle(pen, point.X, point.Y, num - point.X, num2 - point.Y);
			if (P_3 > 0)
			{
				Point point2 = array[2];
				P_0.DrawLine(pen, point2.X, point2.Y, num - 1, point2.Y);
				P_0.DrawLine(pen, point2.X, point2.Y + 1, point2.X, num2 - 1);
			}
		}
		finally
		{
			P_0.Restore(gstate);
		}
	}

	public static void rHgy0rMqCvV(Graphics P_0, Rectangle P_1, Color P_2, Color P_3, Color P_4, int P_5)
	{
		if (!ClientSkinPalette.HasSkin)
		{
			SmoothingMode smoothingMode = P_0.SmoothingMode;
			P_0.SmoothingMode = SmoothingMode.AntiAlias;
			using (GraphicsPath path = VCJy0O4OWI7(P_1, P_5))
			{
				using SolidBrush brush = new SolidBrush(HW2yH1waNlv(P_2));
				P_0.FillPath(brush, path);
				using Pen pen = new Pen(NOMy0bfvH6q(P_3));
				P_0.DrawPath(pen, path);
			}
			using (Pen pen2 = new Pen(NOMy0bfvH6q(P_4)))
			{
				P_0.DrawLine(pen2, P_1.X + 2, P_1.Y + P_1.Height - 1, P_1.X + P_1.Width - 3, P_1.Y + P_1.Height - 1);
			}
			P_0.SmoothingMode = smoothingMode;
		}
		else
		{
			ClientSkinPalette.DrawSurface(P_0, P_1, HW2yH1waNlv(P_2), BXGy0nmx8wB());
			oyPy0LG1BpL(P_0, P_3, P_1, BXGy0nmx8wB());
		}
	}

	[SpecialName]
	public static int jxQy0F2LrfL()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return 4;
		}
		return ClientSkinPalette.Radius;
	}

	[SpecialName]
	public static int BXGy0nmx8wB()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return 3;
		}
		return Math.Min(8, ClientSkinPalette.Radius);
	}

	public static void QaAy05P3mxZ(Graphics P_0, Color P_1, Rectangle P_2, int P_3, bool P_4 = true)
	{
		if (P_2.Width <= 0 || P_2.Height <= 0)
		{
			return;
		}
		if (ClientSkinPalette.HasSkin && P_4 && ClientSkinPalette.IsSurface(HW2yH1waNlv(P_1)))
		{
			ClientSkinPalette.DrawSurface(P_0, P_2, HW2yH1waNlv(P_1), P_3);
			return;
		}
		SmoothingMode smoothingMode = P_0.SmoothingMode;
		P_0.SmoothingMode = SmoothingMode.AntiAlias;
		Color color = (P_4 ? HW2yH1waNlv(P_1) : P_1);
		using (GraphicsPath path = VCJy0O4OWI7(P_2, P_3))
		{
			using SolidBrush brush = new SolidBrush(color);
			using Pen pen = new Pen(color, 1f);
			P_0.FillPath(brush, path);
			P_0.DrawPath(pen, path);
		}
		P_0.SmoothingMode = smoothingMode;
	}

	public static void oyPy0LG1BpL(Graphics P_0, Color P_1, Rectangle P_2, int P_3, int P_4 = 1)
	{
		if (P_2.Width <= 0 || P_2.Height <= 0)
		{
			return;
		}
		SmoothingMode smoothingMode = P_0.SmoothingMode;
		P_0.SmoothingMode = SmoothingMode.AntiAlias;
		using (Pen pen = new Pen(NOMy0bfvH6q(P_1), 1f))
		{
			for (int i = 0; i < P_4; i++)
			{
				Rectangle p_ = Rectangle.Inflate(P_2, -i, -i);
				if (p_.Width <= 0 || p_.Height <= 0)
				{
					break;
				}
				using GraphicsPath path = VCJy0O4OWI7(p_, Math.Max(0, P_3 - i));
				P_0.DrawPath(pen, path);
			}
		}
		P_0.SmoothingMode = smoothingMode;
	}

	public static GraphicsPath xd1y08DMVlb(Rectangle P_0, int P_1)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		int num = P_1 * 2;
		if (num <= 0)
		{
			graphicsPath.AddRectangle(P_0);
			return graphicsPath;
		}
		graphicsPath.AddLine(P_0.X, P_0.Bottom, P_0.X, P_0.Y + P_1);
		graphicsPath.AddArc(P_0.X, P_0.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(P_0.Right - num - 1, P_0.Y, num, num, 270f, 90f);
		graphicsPath.AddLine(P_0.Right - 1, P_0.Y + P_1, P_0.Right - 1, P_0.Bottom);
		return graphicsPath;
	}

	public static GraphicsPath VCJy0O4OWI7(Rectangle P_0, int P_1)
	{
		GraphicsPath graphicsPath = new GraphicsPath();
		int num = P_1 * 2;
		if (num <= 0)
		{
			graphicsPath.AddRectangle(P_0);
			return graphicsPath;
		}
		graphicsPath.AddArc(P_0.X, P_0.Y, num, num, 180f, 90f);
		graphicsPath.AddArc(P_0.Right - num - 1, P_0.Y, num, num, 270f, 90f);
		graphicsPath.AddArc(P_0.Right - num - 1, P_0.Bottom - num - 1, num, num, 0f, 90f);
		graphicsPath.AddArc(P_0.X, P_0.Bottom - num - 1, num, num, 90f, 90f);
		graphicsPath.CloseFigure();
		return graphicsPath;
	}

	private static Font khiy0Dwf82b(bool P_0 = false)
	{
		if (sZdyEMr44Pt == null || Math.Abs(yYRyEx2UrUJ - l13yEocK6jZ) > 0.001f)
		{
			sZdyEMr44Pt?.Dispose();
			YEhyESBRZey?.Dispose();
			YEhyESBRZey = null;
			sZdyEMr44Pt = new Font(xkcyEbAWtZs.FontFamily, xkcyEbAWtZs.Size * l13yEocK6jZ, xkcyEbAWtZs.Style, xkcyEbAWtZs.Unit);
			yYRyEx2UrUJ = l13yEocK6jZ;
		}
		if (!P_0)
		{
			return sZdyEMr44Pt;
		}
		Font font = YEhyESBRZey;
		if (font == null)
		{
			font = (YEhyESBRZey = new Font(QjqyEyLgoii.FontFamily, QjqyEyLgoii.Size * l13yEocK6jZ, QjqyEyLgoii.Style, QjqyEyLgoii.Unit));
		}
		return font;
	}

	private static Rectangle V7Fy0JNU6Cf(Rectangle P_0, int P_1, int P_2)
	{
		return new Rectangle((int)Math.Round((float)(P_0.X + P_1) * l13yEocK6jZ), (int)Math.Round((float)(P_0.Y + P_2) * l13yEocK6jZ), (int)Math.Round((float)P_0.Width * l13yEocK6jZ), (int)Math.Round((float)P_0.Height * l13yEocK6jZ));
	}

	public static void MLCy0dJJM1f(Graphics P_0, string P_1, Rectangle P_2, Color P_3, bool P_4, int P_5 = 0, int P_6 = 0, bool P_7 = false)
	{
		if (string.IsNullOrEmpty(P_1))
		{
			return;
		}
		P_3 = vE9yHfQ4kRh(P_3);
		P_6 += RpryE5Zx0Ic;
		if (GdiTextRenderer.zZxylqxPknd())
		{
			using (SolidBrush p_ = new SolidBrush(P_3))
			{
				GdiTextRenderer.nqFylLUu7o7(P_0, P_1, P_7 ? QjqyEyLgoii : xkcyEbAWtZs, p_, new RectangleF(P_2.X + P_5, P_2.Y + P_6, P_2.Width, P_2.Height), P_4 ? gYuyErr1VBq : A4byEc33G5f);
				return;
			}
		}
		if (Math.Abs(l13yEocK6jZ - 1f) >= 0.001f)
		{
			TextFormatFlags textFormatFlags = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding;
			textFormatFlags = (TextFormatFlags)((int)textFormatFlags | (P_4 ? 1 : 0));
			DpiTextMetrics.erUyMgry6Mk(P_0, P_1, khiy0Dwf82b(P_7), V7Fy0JNU6Cf(P_2, P_5, P_6), P_3, textFormatFlags);
			return;
		}
		RectangleF layoutRectangle = new RectangleF(P_2.X + P_5, P_2.Y + P_6, P_2.Width, P_2.Height);
		if (!aTsyEGDDJNF)
		{
			TextFormatFlags textFormatFlags2 = TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding;
			textFormatFlags2 = (TextFormatFlags)((int)textFormatFlags2 | (P_4 ? 1 : 0));
			DpiTextMetrics.erUyMgry6Mk(P_0, P_1, P_7 ? QjqyEyLgoii : xkcyEbAWtZs, new Rectangle(P_2.X + P_5, P_2.Y + P_6, P_2.Width, P_2.Height), P_3, textFormatFlags2);
			return;
		}
		using SolidBrush brush = new SolidBrush(P_3);
		P_0.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
		P_0.DrawString(P_1, P_7 ? QjqyEyLgoii : xkcyEbAWtZs, brush, layoutRectangle, P_4 ? gYuyErr1VBq : A4byEc33G5f);
	}

	public static void tXRy0YFbY7q(Graphics P_0, string P_1, Rectangle P_2, Color P_3, bool P_4, int P_5 = 0, int P_6 = 0)
	{
		if (string.IsNullOrEmpty(P_1))
		{
			return;
		}
		int num = ((!GdiTextRenderer.zZxylqxPknd()) ? DpiTextMetrics.Q4HyMEc4rjB(P_1, xkcyEbAWtZs, Size.Empty, TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding).Width : ((int)Math.Ceiling(P_0.MeasureString(P_1, xkcyEbAWtZs, int.MaxValue, A4byEc33G5f).Width)));
		int num2 = num;
		int num3 = P_2.Width - 2;
		if (num2 > num3 && num3 > 0)
		{
			P_3 = vE9yHfQ4kRh(P_3);
			P_6 += RpryE5Zx0Ic;
			float num4 = Math.Max(7f, (float)Math.Floor(xkcyEbAWtZs.Size * (float)num3 / (float)num2 * 2f) / 2f);
			Font font = gZXy04AfbNg(num4);
			if (GdiTextRenderer.zZxylqxPknd())
			{
				using (SolidBrush p_ = new SolidBrush(P_3))
				{
					GdiTextRenderer.nqFylLUu7o7(P_0, P_1, font, p_, new RectangleF(P_2.X + P_5, P_2.Y + P_6, P_2.Width, P_2.Height), P_4 ? gYuyErr1VBq : A4byEc33G5f);
					return;
				}
			}
			TextFormatFlags textFormatFlags = (TextFormatFlags)(0x10000824 | (P_4 ? 1 : 0));
			if (!(Math.Abs(l13yEocK6jZ - 1f) >= 0.001f))
			{
				if (aTsyEGDDJNF)
				{
					using SolidBrush brush = new SolidBrush(P_3);
					P_0.DrawString(P_1, font, brush, new RectangleF(P_2.X + P_5, P_2.Y + P_6, P_2.Width, P_2.Height), P_4 ? gYuyErr1VBq : A4byEc33G5f);
					return;
				}
				DpiTextMetrics.erUyMgry6Mk(P_0, P_1, font, new Rectangle(P_2.X + P_5, P_2.Y + P_6, P_2.Width, P_2.Height), P_3, textFormatFlags | TextFormatFlags.PreserveGraphicsClipping);
			}
			else
			{
				Font p_2 = gZXy04AfbNg(num4 * l13yEocK6jZ);
				DpiTextMetrics.erUyMgry6Mk(P_0, P_1, p_2, V7Fy0JNU6Cf(P_2, P_5, P_6), P_3, textFormatFlags);
			}
		}
		else
		{
			MLCy0dJJM1f(P_0, P_1, P_2, P_3, P_4, P_5, P_6);
		}
	}

	public static Font gZXy04AfbNg(float P_0)
	{
		int num = (int)Math.Round(P_0 * 2f);
		if (!gaPyELJ0GFa.TryGetValue(num, out var value))
		{
			return gaPyELJ0GFa[num] = new Font(xkcyEbAWtZs.FontFamily, (float)num / 2f, xkcyEbAWtZs.Style, GraphicsUnit.Pixel);
		}
		return value;
	}

	public static void AcZy0eWxiPe(Graphics P_0, string P_1, Font P_2, Rectangle P_3, Color P_4, bool P_5)
	{
		if (string.IsNullOrEmpty(P_1))
		{
			return;
		}
		P_4 = vE9yHfQ4kRh(P_4);
		using SolidBrush solidBrush = new SolidBrush(P_4);
		if (GdiTextRenderer.zZxylqxPknd())
		{
			GdiTextRenderer.nqFylLUu7o7(P_0, P_1, P_2, solidBrush, P_3, P_5 ? gYuyErr1VBq : A4byEc33G5f);
		}
		else
		{
			P_0.DrawString(P_1, P_2, solidBrush, P_3, P_5 ? gYuyErr1VBq : A4byEc33G5f);
		}
	}

	public static void H2my0ikcAEq(Graphics P_0, string P_1, string P_2, Rectangle P_3, Color P_4, Color P_5, bool P_6, int P_7 = 0, int P_8 = 0)
	{
		if (!string.IsNullOrEmpty(P_2))
		{
			P_4 = vE9yHfQ4kRh(P_4);
			P_5 = vE9yHfQ4kRh(P_5);
			P_8 += RpryE5Zx0Ic;
			if (!(Math.Abs(l13yEocK6jZ - 1f) >= 0.001f) || aTsyEGDDJNF || GdiTextRenderer.zZxylqxPknd())
			{
				if (aTsyEGDDJNF || GdiTextRenderer.zZxylqxPknd())
				{
					using (SolidBrush solidBrush = new SolidBrush(P_4))
					{
						using SolidBrush solidBrush2 = new SolidBrush(P_5);
						SizeF sizeF = (string.IsNullOrEmpty(P_1) ? SizeF.Empty : P_0.MeasureString(P_1, xkcyEbAWtZs, int.MaxValue, A4byEc33G5f));
						SizeF sizeF2 = P_0.MeasureString(P_2, xkcyEbAWtZs, int.MaxValue, A4byEc33G5f);
						float num = (float)(P_3.X + P_7) + (P_6 ? Math.Max(0f, ((float)P_3.Width - sizeF.Width - sizeF2.Width) / 2f) : 0f);
						RectangleF rectangleF = new RectangleF(num + sizeF.Width, P_3.Y + P_8, (float)P_3.Right - (num + sizeF.Width), P_3.Height);
						if (GdiTextRenderer.zZxylqxPknd())
						{
							if (sizeF.Width > 0f)
							{
								GdiTextRenderer.nqFylLUu7o7(P_0, P_1, xkcyEbAWtZs, solidBrush, new RectangleF(num, P_3.Y + P_8, Math.Min(sizeF.Width, (float)P_3.Right - num), P_3.Height), A4byEc33G5f);
							}
							GdiTextRenderer.nqFylLUu7o7(P_0, P_2, xkcyEbAWtZs, solidBrush2, rectangleF, A4byEc33G5f);
						}
						else
						{
							if (sizeF.Width > 0f)
							{
								P_0.DrawString(P_1, xkcyEbAWtZs, solidBrush, new RectangleF(num, P_3.Y + P_8, sizeF.Width + 2f, P_3.Height), A4byEc33G5f);
							}
							P_0.DrawString(P_2, xkcyEbAWtZs, solidBrush2, rectangleF, A4byEc33G5f);
						}
						return;
					}
				}
				int num2 = ((!string.IsNullOrEmpty(P_1)) ? DpiTextMetrics.sHdyMunLNbL(P_0, P_1, xkcyEbAWtZs, new Size(int.MaxValue, P_3.Height), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding).Width : 0);
				int width = DpiTextMetrics.sHdyMunLNbL(P_0, P_2, xkcyEbAWtZs, new Size(int.MaxValue, P_3.Height), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding).Width;
				int num3 = P_3.X + P_7 + (P_6 ? Math.Max(0, (P_3.Width - num2 - width) / 2) : 0);
				if (num2 > 0)
				{
					DpiTextMetrics.erUyMgry6Mk(P_0, P_1, xkcyEbAWtZs, new Rectangle(num3, P_3.Y + P_8, num2 + 1, P_3.Height), P_4, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding);
				}
				DpiTextMetrics.erUyMgry6Mk(P_0, P_2, xkcyEbAWtZs, new Rectangle(num3 + num2, P_3.Y + P_8, P_3.Right - (num3 + num2), P_3.Height), P_5, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding);
			}
			else
			{
				Font p_ = khiy0Dwf82b();
				int num4 = ((!string.IsNullOrEmpty(P_1)) ? DpiTextMetrics.sHdyMunLNbL(P_0, P_1, p_, new Size(int.MaxValue, (int)Math.Round((float)P_3.Height * l13yEocK6jZ)), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding).Width : 0);
				int width2 = DpiTextMetrics.sHdyMunLNbL(P_0, P_2, p_, new Size(int.MaxValue, (int)Math.Round((float)P_3.Height * l13yEocK6jZ)), TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding).Width;
				int num5 = (int)Math.Round((float)(P_3.X + P_7) * l13yEocK6jZ) + (P_6 ? (Math.Max(0, (int)Math.Round((float)P_3.Width * l13yEocK6jZ) - num4 - width2) / 2) : 0);
				int y = (int)Math.Round((float)(P_3.Y + P_8) * l13yEocK6jZ);
				int height = (int)Math.Round((float)P_3.Height * l13yEocK6jZ);
				if (num4 > 0)
				{
					DpiTextMetrics.erUyMgry6Mk(P_0, P_1, p_, new Rectangle(num5, y, num4 + 1, height), P_4, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding);
				}
				DpiTextMetrics.erUyMgry6Mk(P_0, P_2, p_, new Rectangle(num5 + num4, y, (int)Math.Round((float)P_3.Width * l13yEocK6jZ) - num4, height), P_5, TextFormatFlags.NoPrefix | TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.PreserveGraphicsClipping | TextFormatFlags.NoPadding);
			}
		}
		else
		{
			MLCy0dJJM1f(P_0, P_1, P_3, P_4, P_6, P_7, P_8);
		}
	}

	static ClientThemeManager()
	{
		while (true)
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
			while (true)
			{
				V4Ry03HliVo = Color.FromArgb(240, 240, 240);
				while (true)
				{
					IL_0037:
					IQ2y0VBRgEP = Color.White;
					while (true)
					{
						IL_0048:
						pRNy0lcxtcS = Color.FromArgb(185, 185, 185);
						while (true)
						{
							IL_0068:
							zAjy0I7Uch0 = Color.FromArgb(211, 211, 211);
							while (true)
							{
								IL_0088:
								hFIy0WL8cJK = Color.FromArgb(243, 243, 243);
								while (true)
								{
									IL_00a8:
									GDNy0qAoiNC = Color.FromArgb(249, 249, 249);
									int num = 4;
									while (true)
									{
										IL_00ca:
										int num2 = num;
										while (true)
										{
											switch (num2)
											{
											case 20:
												break;
											case 25:
												goto IL_0037;
											case 9:
												goto IL_0048;
											case 5:
												goto IL_0068;
											case 14:
												goto IL_0088;
											case 17:
												goto IL_00a8;
											case 13:
												XtOy0wdB8lV = Color.FromArgb(0, 0, 255);
												num = 24;
												goto IL_00ca;
											default:
												WuBy0XNRTbA = Color.FromArgb(255, 0, 0);
												goto case 8;
											case 29:
												Ddfy0zNG5uh = Color.FromArgb(20, 24, 28);
												goto case 11;
											case 23:
												sLwy0pwPoJX = Color.FromArgb(186, 186, 186);
												goto case 1;
											case 7:
												irpyEHcFZJN = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 7.5f, FontStyle.Bold);
												num = 6;
												goto IL_00ca;
											case 8:
												Wipy0RBDAgW = Color.FromArgb(230, 230, 230);
												uaZy0QaU3hr = Color.FromArgb(188, 188, 188);
												goto case 0;
											case 15:
												l13yEocK6jZ = 1f;
												A4byEc33G5f = new StringFormat(StringFormat.GenericTypographic)
												{
													Alignment = StringAlignment.Near,
													LineAlignment = StringAlignment.Center,
													FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip)
												};
												gYuyErr1VBq = new StringFormat(StringFormat.GenericTypographic)
												{
													Alignment = StringAlignment.Center,
													LineAlignment = StringAlignment.Center,
													FormatFlags = (StringFormatFlags.NoWrap | StringFormatFlags.NoClip)
												};
												goto case 12;
											case 28:
												lYIyEKC0qKC = new ConditionalWeakTable<Control, OriginalControlTheme>();
												themedComboBoxes = new ConditionalWeakTable<Control, object>();
												goto case 15;
											case 36:
												USOy0Zv3DHP = Color.FromArgb(165, 165, 165);
												goto case 18;
											case 12:
												gaPyELJ0GFa = new Dictionary<int, Font>();
												goto case 19;
											case 4:
												KeRy0v9rx0M = Color.FromArgb(229, 229, 229);
												XH1y0BxwOkV = Color.FromArgb(249, 249, 249);
												oluy0jZkiRd = Color.FromArgb(248, 248, 248);
												num = 36;
												goto IL_00ca;
											case 18:
												qVSy0UllGDZ = Color.FromArgb(232, 240, 255);
												goto case 3;
											case 10:
												KPjyEu7pxSG = new(int, int)[7]
												{
													(0, 255),
													(26, 242),
													(51, 230),
													(68, 216),
													(102, 184),
													(136, 156),
													(144, 152)
												};
												goto case 28;
											case 16:
												lKIy016xAC4 = Color.FromArgb(102, 102, 102);
												h4Ty0fWJGa0 = Color.FromArgb(243, 243, 243);
												goto case 29;
											case 1:
												krdy0sgBmPV = Color.FromArgb(254, 254, 254);
												goto case 2;
											case 27:
												OgUy0k36D8L = Color.FromArgb(208, 208, 208);
												num = 23;
												goto IL_00ca;
											case 19:
												UDDyE8hs146 = new Dictionary<string, Point>
												{
													["toolbar"] = new Point(0, 0),
													["tab"] = new Point(0, 1),
													["tabActive"] = new Point(0, 0),
													["btn"] = new Point(0, 1),
													["check"] = new Point(0, 0),
													["combo"] = new Point(0, 0),
													["cardTitle"] = new Point(0, 0),
													["skill"] = new Point(0, 0),
													["pp"] = new Point(0, 0),
													["hp"] = new Point(0, 0),
													["bar"] = new Point(0, 0),
													["status"] = new Point(0, 0),
													["statusMsg"] = new Point(0, 1)
												};
												return;
											case 3:
												eqEy0mk9blk = Color.FromArgb(255, 248, 220);
												IE8y0tlqpsF = Color.FromArgb(155, 160, 170);
												goto case 13;
											case 26:
												return;
											case 2:
												fr5y0TdQ2e5 = Color.FromArgb(220, 220, 220);
												jdsy0AKnLHx = Color.FromArgb(131, 131, 131);
												goto case 16;
											case 24:
												qfDy0C9AOFC = Color.FromArgb(224, 16, 16);
												FIky0hwhfRX = Color.FromArgb(0, 136, 255);
												goto default;
											case 6:
												eE9yEELVFb9 = new(int, int)[9]
												{
													(144, 130),
													(165, 120),
													(185, 104),
													(208, 85),
													(229, 60),
													(236, 48),
													(240, 30),
													(249, 41),
													(255, 45)
												};
												goto case 10;
											case 11:
												xkcyEbAWtZs = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
												QjqyEyLgoii = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f, FontStyle.Bold);
												TCUyEgya343 = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 7.5f);
												goto case 7;
											case 0:
												ekTy0NBjrv8 = Color.FromArgb(255, 34, 102);
												bqRy02uppba = Color.FromArgb(255, 34, 142);
												EZFy09dCIN7 = Color.FromArgb(253, 253, 253);
												goto case 27;
											case 1017:
												continue;
											case 21:
												goto end_IL_0016;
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
						break;
					}
					break;
				}
				continue;
				end_IL_0016:
				break;
			}
		}
	}
}
