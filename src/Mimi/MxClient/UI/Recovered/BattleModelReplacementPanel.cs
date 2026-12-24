using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;
using MxClient.Core.Net;
using MxClient.Core.Pet.Recovered;
using MxClient.UI.Controls;
using MxClient.UI.Layout;
using MxClient.UI.Rendering;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class BattleModelReplacementPanel : UserControl
{
	[CompilerGenerated]
	private sealed class CallbackScope27_0
	{
		public RadioButton tvf04pThOGU;

		public BattleModelReplacementPanel dTs04sr2mjH;

		static CallbackScope27_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope27_1
	{
		public RadioButton Ou3041dYyTN;

		public RadioButton DrK04fpNxZU;

		public BattleModelReplacementPanel cw904zVhiUf;

		static CallbackScope27_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope28_0
	{
		public ResourceReplacementForm peS0eyJ4Kx6;

		static CallbackScope28_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope31_0
	{
		public Action zNS0eHeSTfp;

		static CallbackScope31_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope37_0
	{
		public string Y9k0eEpip8L;

		static CallbackScope37_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope42_0
	{
		public uint wuE0eKuJPTb;

		public BattleModelReplacementPanel ybk0ePrhtN9;

		static CallbackScope42_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope46_0
	{
		public uint GY90e6aQ2Cr;

		static CallbackScope46_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope48_0
	{
		public uint DJX0eMLvAsC;

		static CallbackScope48_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private float WcKyrl4YnMF;

	private readonly Func<CombatCatalog?> htuyrIPVUPH;

	private readonly Action<string>? zeTyrWN3xL2;

	private RemodelConfig b8HyrqZkScy;

	private readonly RadioButton ojbyrvAK9qh;

	private readonly RadioButton RE1yrBpusnp;

	private readonly RadioButton LCeyrjM3U3l;

	private readonly CheckBox yEayrZBWZsg;

	private readonly ComboBox Ai1yrUTRWvC;

	private readonly ComboBox Bgryrm3MARl;

	private readonly ComboBox Yc2yrtpjpvL;

	private readonly ComboBox PDEyrwCD9KB;

	private readonly TextBox JbMyrCPNGMi;

	private readonly ListView DGqyrh4uPXj;

	private readonly ListView IM0yrXkMbbT;

	private readonly RadioButton[] an7yrRd3Vi3;

	private readonly RadioButton[] jYkyrQrwITF;

	private bool XnDyrNGTZGy;

	private bool a9Vyr2thudX;

	[CompilerGenerated]
	private Action<RemodelConfig>? txsyr9Rfimb;

	private readonly List<int> FWoyrkBFZyF;

	public event Action<RemodelConfig>? pL4yrVtEvfw
	{
		[CompilerGenerated]
		add
		{
			Action<RemodelConfig> action = txsyr9Rfimb;
			Action<RemodelConfig> action2;
			do
			{
				action2 = action;
				Action<RemodelConfig> value2 = (Action<RemodelConfig>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref txsyr9Rfimb, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<RemodelConfig> action = txsyr9Rfimb;
			Action<RemodelConfig> action2;
			do
			{
				action2 = action;
				Action<RemodelConfig> value2 = (Action<RemodelConfig>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref txsyr9Rfimb, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	[SpecialName]
	private static Font TsKyrikZxu3()
	{
		return ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8.5f);
	}

	[SpecialName]
	private static Font wj1yr7Rfdex()
	{
		return ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 8f);
	}

	public BattleModelReplacementPanel(RemodelConfig P_0, Func<CombatCatalog?> catalog, Action<string>? status)
	{
		WcKyrl4YnMF = 1f;
		ojbyrvAK9qh = new RadioButton();
		RE1yrBpusnp = new RadioButton();
		LCeyrjM3U3l = new RadioButton();
		yEayrZBWZsg = new CheckBox();
		Ai1yrUTRWvC = new ComboBox();
		Bgryrm3MARl = new ComboBox();
		Yc2yrtpjpvL = new ComboBox();
		PDEyrwCD9KB = new ComboBox();
		JbMyrCPNGMi = new TextBox();
		DGqyrh4uPXj = new ListView();
		IM0yrXkMbbT = new ListView();
		an7yrRd3Vi3 = new RadioButton[3]
		{
			new RadioButton(),
			new RadioButton(),
			new RadioButton()
		};
		jYkyrQrwITF = new RadioButton[3]
		{
			new RadioButton(),
			new RadioButton(),
			new RadioButton()
		};
		FWoyrkBFZyF = new List<int>();
		b8HyrqZkScy = P_0;
		htuyrIPVUPH = catalog;
		zeTyrWN3xL2 = status;
		base.AutoScaleMode = AutoScaleMode.None;
		SetStyle(ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, value: true);
		BackColor = ClientThemeManager.XH1y0BxwOkV;
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		base.Bounds = ClientControlLayoutDefaults.hCbyHesKAi1;
		GroupBox p_ = Group("作用对象", 4, 84);
		CQLycAF1n5M(p_, ojbyrvAK9qh, "双方全体", 4, 22);
		CQLycAF1n5M(p_, RE1yrBpusnp, "我方全体", 4, 52);
		CQLycAF1n5M(p_, LCeyrjM3U3l, "对方全体", 4, 82);
		RadioButton[] array = new RadioButton[3] { ojbyrvAK9qh, RE1yrBpusnp, LCeyrjM3U3l };
		for (int i = 0; i < array.Length; i++)
		{
			CallbackScope27_0 CS_0024_003C_003E8__locals12 = new CallbackScope27_0();
			CS_0024_003C_003E8__locals12.dTs04sr2mjH = this;
			CS_0024_003C_003E8__locals12.tvf04pThOGU = array[i];
			CS_0024_003C_003E8__locals12.tvf04pThOGU.CheckedChanged += delegate
			{
				if (!CS_0024_003C_003E8__locals12.dTs04sr2mjH.XnDyrNGTZGy && CS_0024_003C_003E8__locals12.tvf04pThOGU.Checked)
				{
					CS_0024_003C_003E8__locals12.dTs04sr2mjH.VrUyrGNgjKq();
				}
			};
		}
		GroupBox groupBox = Group("改模规则", 92, 394);
		yEayrZBWZsg.Text = "修改生效";
		yEayrZBWZsg.Left = 8;
		yEayrZBWZsg.Top = 18;
		yEayrZBWZsg.Width = 74;
		yEayrZBWZsg.Font = wj1yr7Rfdex();
		yEayrZBWZsg.CheckedChanged += delegate
		{
			if (!XnDyrNGTZGy)
			{
				VrUyrGNgjKq();
			}
		};
		groupBox.Controls.Add(yEayrZBWZsg);
		Bb2yczeLeo6(groupBox, Ai1yrUTRWvC, 82, 17, 90, "原编号或名字");
		groupBox.Controls.Add(new Label
		{
			Text = "→",
			Left = 175,
			Top = 20,
			Width = 14,
			Font = TsKyrikZxu3(),
			ForeColor = Color.FromArgb(85, 85, 85)
		});
		Bb2yczeLeo6(groupBox, Bgryrm3MARl, 191, 17, 90, "新编号或名字");
		JbMyrCPNGMi.Left = 285;
		JbMyrCPNGMi.Top = 17;
		JbMyrCPNGMi.Width = 60;
		JbMyrCPNGMi.Height = 22;
		JbMyrCPNGMi.Font = wj1yr7Rfdex();
		JbMyrCPNGMi.PlaceholderText = "备注";
		groupBox.Controls.Add(JbMyrCPNGMi);
		GLgyc1FsJkZ(groupBox, "形态", 350, 16, 36, oX7yrP1YbDn);
		A8Mycfti7Mx(groupBox, DGqyrh4uPXj, 8, 44, 302, 76, ("原编号", 98), ("新编号", 98), ("备注", 102));
		DGqyrh4uPXj.SelectedIndexChanged += delegate
		{
			MLXyr611jL0();
		};
		GLgyc1FsJkZ(groupBox, "+", 316, 44, 32, RSsyrMDUHLx);
		GLgyc1FsJkZ(groupBox, "×", 352, 44, 32, nI6yrSa1nO6);
		GLgyc1FsJkZ(groupBox, "导入", 316, 72, 32, R4ZyrrLY9Aj);
		GLgyc1FsJkZ(groupBox, "导出", 352, 72, 32, xbHyr5IZ8tf);
		GLgyc1FsJkZ(groupBox, "资源替换", 316, 98, 68, yBgycT0qOH6);
		GroupBox p_2 = Group("我方外观", 490, 84);
		GroupBox p_3 = Group("对方外观", 578, 84);
		string[] array2 = new string[3] { "维持原样", "启用更改", "屏蔽外观" };
		int num = 0;
		do
		{
			CallbackScope27_1 CS_0024_003C_003E8__locals18 = new CallbackScope27_1();
			CS_0024_003C_003E8__locals18.cw904zVhiUf = this;
			CQLycAF1n5M(p_2, an7yrRd3Vi3[num], array2[num], 8, 22 + num * 30);
			CQLycAF1n5M(p_3, jYkyrQrwITF[num], array2[num], 8, 22 + num * 30);
			CS_0024_003C_003E8__locals18.Ou3041dYyTN = an7yrRd3Vi3[num];
			CS_0024_003C_003E8__locals18.DrK04fpNxZU = jYkyrQrwITF[num];
			CS_0024_003C_003E8__locals18.Ou3041dYyTN.CheckedChanged += delegate
			{
				if (!CS_0024_003C_003E8__locals18.cw904zVhiUf.XnDyrNGTZGy && CS_0024_003C_003E8__locals18.Ou3041dYyTN.Checked)
				{
					CS_0024_003C_003E8__locals18.cw904zVhiUf.VrUyrGNgjKq();
				}
			};
			CS_0024_003C_003E8__locals18.DrK04fpNxZU.CheckedChanged += delegate
			{
				if (!CS_0024_003C_003E8__locals18.cw904zVhiUf.XnDyrNGTZGy && CS_0024_003C_003E8__locals18.DrK04fpNxZU.Checked)
				{
					CS_0024_003C_003E8__locals18.cw904zVhiUf.VrUyrGNgjKq();
				}
			};
			num++;
		}
		while (num < 3);
		GroupBox groupBox2 = Group("外观规则", 666, 284);
		Bb2yczeLeo6(groupBox2, Yc2yrtpjpvL, 8, 17, 128, "宠物（下拉里是有皮肤的宠物，也可以输编号 / 名字）");
		Yc2yrtpjpvL.SelectedIndexChanged += delegate
		{
			VJQyruXrTEf(SkfyrH0NExi(Yc2yrtpjpvL.Text), 0);
		};
		Yc2yrtpjpvL.Leave += delegate
		{
			VJQyruXrTEf(SkfyrH0NExi(Yc2yrtpjpvL.Text), AvRyrKjw3xF());
		};
		PDEyrwCD9KB.Left = 8;
		PDEyrwCD9KB.Top = 44;
		PDEyrwCD9KB.Width = 128;
		PDEyrwCD9KB.Font = wj1yr7Rfdex();
		PDEyrwCD9KB.DropDownStyle = ComboBoxStyle.DropDownList;
		PDEyrwCD9KB.DropDownWidth = 160;
		groupBox2.Controls.Add(PDEyrwCD9KB);
		VJQyruXrTEf(0u, 0);
		GLgyc1FsJkZ(groupBox2, "应用", 8, 72, 61, mF4yrxvMQvf);
		GLgyc1FsJkZ(groupBox2, "移除", 75, 72, 61, VPZyrc8W03g);
		groupBox2.Controls.Add(new Label
		{
			Text = "背包即时，对战下场",
			Left = 8,
			Top = 102,
			Width = 128,
			Height = 16,
			Font = wj1yr7Rfdex(),
			ForeColor = Color.FromArgb(153, 153, 153)
		});
		A8Mycfti7Mx(groupBox2, IM0yrXkMbbT, 142, 17, 137, 103, ("宠物", 67), ("外观", 66));
		IM0yrXkMbbT.SelectedIndexChanged += delegate
		{
			wYdyrom1v64();
		};
		QFyyr0yMZcv();
		ThemedControlPainter.Tmcy8QTP58K(this);
	}

	private void yBgycT0qOH6()
	{
		CallbackScope28_0 CS_0024_003C_003E8__locals8 = new CallbackScope28_0();
		CS_0024_003C_003E8__locals8.peS0eyJ4Kx6 = new ResourceReplacementForm();
		try
		{
			UiScaleManager.GSPyFdn57jA(CS_0024_003C_003E8__locals8.peS0eyJ4Kx6, WcKyrl4YnMF);
			ClientThemeManager.j9Ey0EZQ9HN(CS_0024_003C_003E8__locals8.peS0eyJ4Kx6);
			CS_0024_003C_003E8__locals8.peS0eyJ4Kx6.HandleCreated += delegate
			{
				ClientAppearanceSettings.xsS6Omi003(CS_0024_003C_003E8__locals8.peS0eyJ4Kx6, ClientThemeManager.DGayE0bpXES);
			};
			CS_0024_003C_003E8__locals8.peS0eyJ4Kx6.ShowDialog(FindForm());
			int num = MorphRuleSet.Load().Rules.Count((MorphRule r) => r.Enabled);
			zeTyrWN3xL2?.Invoke((num == 0) ? "资源替换：暂无启用规则" : $"资源替换：已启用 {num} 条规则");
		}
		finally
		{
			if (CS_0024_003C_003E8__locals8.peS0eyJ4Kx6 != null)
			{
				((IDisposable)CS_0024_003C_003E8__locals8.peS0eyJ4Kx6).Dispose();
			}
		}
	}

	private GroupBox Group(string text, int left, int width)
	{
		GroupBox groupBox = new GroupBox
		{
			Text = text,
			Left = left,
			Top = 2,
			Width = width,
			Height = 126,
			Font = wj1yr7Rfdex(),
			ForeColor = Color.FromArgb(68, 68, 68),
			BackColor = Color.Transparent
		};
		base.Controls.Add(groupBox);
		return groupBox;
	}

	private static void CQLycAF1n5M(Control P_0, RadioButton P_1, string P_2, int P_3, int P_4)
	{
		P_1.Text = P_2;
		P_1.Left = P_3;
		P_1.Top = P_4;
		P_1.Width = 76;
		P_1.Height = 22;
		P_1.Font = wj1yr7Rfdex();
		P_0.Controls.Add(P_1);
	}

	private static void GLgyc1FsJkZ(Control P_0, string P_1, int P_2, int P_3, int P_4, Action P_5)
	{
		CallbackScope31_0 CS_0024_003C_003E8__locals2 = new CallbackScope31_0();
		CS_0024_003C_003E8__locals2.zNS0eHeSTfp = P_5;
		Button button = new Button
		{
			Text = P_1,
			Left = P_2,
			Top = P_3,
			Width = P_4,
			Height = 24,
			FlatStyle = FlatStyle.System,
			Font = TsKyrikZxu3()
		};
		button.Click += delegate
		{
			CS_0024_003C_003E8__locals2.zNS0eHeSTfp();
		};
		P_0.Controls.Add(button);
	}

	private static void A8Mycfti7Mx(Control P_0, ListView P_1, int P_2, int P_3, int P_4, int P_5, params (string, int)[] cols)
	{
		P_1.Left = P_2;
		P_1.Top = P_3;
		P_1.Width = P_4;
		P_1.Height = P_5;
		P_1.View = View.Details;
		P_1.FullRowSelect = true;
		P_1.MultiSelect = false;
		P_1.HideSelection = false;
		P_1.HeaderStyle = ColumnHeaderStyle.Nonclickable;
		P_1.Font = wj1yr7Rfdex();
		P_1.BorderStyle = BorderStyle.FixedSingle;
		for (int i = 0; i < cols.Length; i++)
		{
			var (text, width) = cols[i];
			P_1.Columns.Add(text, width);
		}
		P_0.Controls.Add(P_1);
	}

	private void Bb2yczeLeo6(Control P_0, ComboBox P_1, int P_2, int P_3, int P_4, string P_5)
	{
		P_1.Left = P_2;
		P_1.Top = P_3;
		P_1.Width = P_4;
		P_1.Font = wj1yr7Rfdex();
		P_1.DropDownStyle = ComboBoxStyle.DropDown;
		P_1.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
		P_1.AutoCompleteSource = AutoCompleteSource.ListItems;
		P_1.MaxDropDownItems = 16;
		P_1.Enter += delegate
		{
			w6oyrbXxHLT();
		};
		P_1.DropDown += delegate
		{
			w6oyrbXxHLT();
		};
		ThemedToolTips.pIXDsYlKFw(new ToolTip()).SetToolTip(P_1, P_5);
		P_0.Controls.Add(P_1);
	}

	private void w6oyrbXxHLT()
	{
		if (a9Vyr2thudX)
		{
			return;
		}
		CombatCatalog combatCatalog = htuyrIPVUPH();
		if (combatCatalog != null)
		{
			a9Vyr2thudX = true;
			object[] items = ((IEnumerable<uint>)PetAppearanceCatalog.CW3H6txqajB()).Select((Func<uint, object>)((uint P_0) => hTTyrgUd0Yc(P_0))).OrderBy<object, string>((object x) => (string)x, StringComparer.CurrentCulture).ToArray();
			string text = Yc2yrtpjpvL.Text;
			Yc2yrtpjpvL.Items.AddRange(items);
			Yc2yrtpjpvL.Text = text;
			object[] items2 = ((IEnumerable<CombatSpirit>)(from s in combatCatalog.AllSpirits
				where !string.IsNullOrWhiteSpace(s.Name)
				orderby s.Id
				select s)).Select((Func<CombatSpirit, object>)((CombatSpirit s) => dVHyry8ipeh(s.Id, s.Name))).ToArray();
			ComboBox[] array = new ComboBox[2] { Ai1yrUTRWvC, Bgryrm3MARl };
			foreach (ComboBox obj in array)
			{
				string text2 = obj.Text;
				obj.BeginUpdate();
				obj.Items.AddRange(items2);
				obj.EndUpdate();
				obj.Text = text2;
			}
		}
	}

	private static string dVHyry8ipeh(uint P_0, string? name)
	{
		if (!string.IsNullOrEmpty(name))
		{
			return $"{name} #{P_0}";
		}
		return P_0.ToString();
	}

	private string hTTyrgUd0Yc(uint P_0)
	{
		return dVHyry8ipeh(P_0, htuyrIPVUPH()?.Spirit(P_0)?.Name);
	}

	private uint SkfyrH0NExi(string P_0)
	{
		CallbackScope37_0 CS_0024_003C_003E8__locals8 = new CallbackScope37_0();
		CS_0024_003C_003E8__locals8.Y9k0eEpip8L = P_0;
		CS_0024_003C_003E8__locals8.Y9k0eEpip8L = (CS_0024_003C_003E8__locals8.Y9k0eEpip8L ?? "").Trim();
		if (CS_0024_003C_003E8__locals8.Y9k0eEpip8L.Length == 0)
		{
			return 0u;
		}
		int num = CS_0024_003C_003E8__locals8.Y9k0eEpip8L.LastIndexOf('#');
		if (num >= 0)
		{
			string text = CS_0024_003C_003E8__locals8.Y9k0eEpip8L;
			int num2 = num + 1;
			if (uint.TryParse(text.Substring(num2, text.Length - num2).Trim(), out var result))
			{
				return result;
			}
		}
		if (uint.TryParse(CS_0024_003C_003E8__locals8.Y9k0eEpip8L, out var result2))
		{
			return result2;
		}
		CombatCatalog combatCatalog = htuyrIPVUPH();
		if (combatCatalog == null)
		{
			return 0u;
		}
		return (from s in combatCatalog.AllSpirits
			where s.Name == CS_0024_003C_003E8__locals8.Y9k0eEpip8L
			orderby s.Id
			select s).FirstOrDefault()?.Id ?? 0;
	}

	private void QFyyr0yMZcv()
	{
		XnDyrNGTZGy = true;
		try
		{
			ojbyrvAK9qh.Checked = b8HyrqZkScy.Scope == RemodelScope.Both;
			RE1yrBpusnp.Checked = b8HyrqZkScy.Scope == RemodelScope.Mine;
			LCeyrjM3U3l.Checked = b8HyrqZkScy.Scope == RemodelScope.Rival;
			yEayrZBWZsg.Checked = b8HyrqZkScy.Enabled;
			int num = 0;
			do
			{
				an7yrRd3Vi3[num].Checked = b8HyrqZkScy.MineLook == (RemodelLook)num;
				jYkyrQrwITF[num].Checked = b8HyrqZkScy.RivalLook == (RemodelLook)num;
				num++;
			}
			while (num < 3);
			C7wyrEyiS56();
		}
		finally
		{
			XnDyrNGTZGy = false;
		}
	}

	private void C7wyrEyiS56()
	{
		DGqyrh4uPXj.BeginUpdate();
		DGqyrh4uPXj.Items.Clear();
		foreach (RemodelRule rule in b8HyrqZkScy.Rules)
		{
			DGqyrh4uPXj.Items.Add(new ListViewItem(new string[3]
			{
				hTTyrgUd0Yc(rule.From),
				hTTyrgUd0Yc(rule.To),
				rule.Note
			}));
		}
		DGqyrh4uPXj.EndUpdate();
		IM0yrXkMbbT.BeginUpdate();
		IM0yrXkMbbT.Items.Clear();
		foreach (RemodelLookRule look in b8HyrqZkScy.Looks)
		{
			IM0yrXkMbbT.Items.Add(new ListViewItem(new string[2]
			{
				hTTyrgUd0Yc(look.Pet),
				PetAppearanceCatalog.RFJH6mGCR8Q(look.Pet, look.Skin)
			}));
		}
		IM0yrXkMbbT.EndUpdate();
	}

	private void VJQyruXrTEf(uint P_0, int P_1)
	{
		PDEyrwCD9KB.BeginUpdate();
		PDEyrwCD9KB.Items.Clear();
		FWoyrkBFZyF.Clear();
		PDEyrwCD9KB.Items.Add("原始外观");
		FWoyrkBFZyF.Add(0);
		PetAppearanceCatalog.Skin[] array = ((P_0 == 0) ? Array.Empty<PetAppearanceCatalog.Skin>() : PetAppearanceCatalog.q4IH6Z7Pt4M(P_0));
		if (array.Length == 0)
		{
			if (P_0 != 0)
			{
				for (int i = 1; i <= 8; i++)
				{
					PDEyrwCD9KB.Items.Add("外观 " + i);
					FWoyrkBFZyF.Add(i);
				}
			}
		}
		else
		{
			PetAppearanceCatalog.Skin[] array2 = array;
			for (int j = 0; j < array2.Length; j++)
			{
				PetAppearanceCatalog.Skin skin = array2[j];
				PDEyrwCD9KB.Items.Add(skin.Name);
				FWoyrkBFZyF.Add(skin.N);
			}
		}
		PDEyrwCD9KB.EndUpdate();
		int num = FWoyrkBFZyF.IndexOf(P_1);
		if (num < 0 && P_1 > 0)
		{
			PDEyrwCD9KB.Items.Add("外观 " + P_1);
			FWoyrkBFZyF.Add(P_1);
			num = FWoyrkBFZyF.Count - 1;
		}
		PDEyrwCD9KB.SelectedIndex = Math.Max(0, num);
	}

	private int AvRyrKjw3xF()
	{
		if (PDEyrwCD9KB.SelectedIndex < 0 || PDEyrwCD9KB.SelectedIndex >= FWoyrkBFZyF.Count)
		{
			return 0;
		}
		return FWoyrkBFZyF[PDEyrwCD9KB.SelectedIndex];
	}

	private void oX7yrP1YbDn()
	{
		uint num = SkfyrH0NExi(Ai1yrUTRWvC.Text);
		if (num != 0)
		{
			uint[] array = PetAppearanceCatalog.zvUH6UHpR6s(num);
			if (array.Length != 0)
			{
				AnimatedContextMenu animatedContextMenu = new AnimatedContextMenu
				{
					Font = wj1yr7Rfdex(),
					ShowImageMargin = false
				};
				uint[] array2 = array;
				foreach (uint wuE0eKuJPTb in array2)
				{
					CallbackScope42_0 CS_0024_003C_003E8__locals9 = new CallbackScope42_0();
					CS_0024_003C_003E8__locals9.ybk0ePrhtN9 = this;
					CS_0024_003C_003E8__locals9.wuE0eKuJPTb = wuE0eKuJPTb;
					animatedContextMenu.Items.Add(hTTyrgUd0Yc(CS_0024_003C_003E8__locals9.wuE0eKuJPTb), null, delegate
					{
						CS_0024_003C_003E8__locals9.ybk0ePrhtN9.Bgryrm3MARl.Text = CS_0024_003C_003E8__locals9.ybk0ePrhtN9.hTTyrgUd0Yc(CS_0024_003C_003E8__locals9.wuE0eKuJPTb);
						CS_0024_003C_003E8__locals9.ybk0ePrhtN9.zeTyrWN3xL2?.Invoke("改模助手：新编号 = " + CS_0024_003C_003E8__locals9.ybk0ePrhtN9.hTTyrgUd0Yc(CS_0024_003C_003E8__locals9.wuE0eKuJPTb) + "（点「+」加成规则）");
					});
				}
				animatedContextMenu.Show(Bgryrm3MARl, new Point(0, Bgryrm3MARl.Height));
			}
			else
			{
				zeTyrWN3xL2?.Invoke("改模助手：" + hTTyrgUd0Yc(num) + " 没有别的形态（游戏配置里没找到同系列的其他模型）");
			}
		}
		else
		{
			zeTyrWN3xL2?.Invoke("改模助手：先在原编号里选一只宠，再点「形态」");
		}
	}

	private void VrUyrGNgjKq()
	{
		b8HyrqZkScy.Scope = (RE1yrBpusnp.Checked ? RemodelScope.Mine : (LCeyrjM3U3l.Checked ? RemodelScope.Rival : RemodelScope.Both));
		b8HyrqZkScy.Enabled = yEayrZBWZsg.Checked;
		b8HyrqZkScy.MineLook = (RemodelLook)Math.Max(0, Array.FindIndex(an7yrRd3Vi3, (RadioButton r) => r.Checked));
		b8HyrqZkScy.RivalLook = (RemodelLook)Math.Max(0, Array.FindIndex(jYkyrQrwITF, (RadioButton r) => r.Checked));
		b8HyrqZkScy.Save();
		txsyr9Rfimb?.Invoke(RemodelConfig.FromJson(b8HyrqZkScy.ToJson()));
	}

	private void MLXyr611jL0()
	{
		if (DGqyrh4uPXj.SelectedIndices.Count != 0)
		{
			int num = DGqyrh4uPXj.SelectedIndices[0];
			if (num >= 0 && num < b8HyrqZkScy.Rules.Count)
			{
				RemodelRule remodelRule = b8HyrqZkScy.Rules[num];
				Ai1yrUTRWvC.Text = hTTyrgUd0Yc(remodelRule.From);
				Bgryrm3MARl.Text = hTTyrgUd0Yc(remodelRule.To);
				JbMyrCPNGMi.Text = remodelRule.Note;
			}
		}
	}

	private void wYdyrom1v64()
	{
		if (IM0yrXkMbbT.SelectedIndices.Count != 0)
		{
			int num = IM0yrXkMbbT.SelectedIndices[0];
			if (num >= 0 && num < b8HyrqZkScy.Looks.Count)
			{
				Yc2yrtpjpvL.Text = hTTyrgUd0Yc(b8HyrqZkScy.Looks[num].Pet);
				VJQyruXrTEf(b8HyrqZkScy.Looks[num].Pet, b8HyrqZkScy.Looks[num].Skin);
			}
		}
	}

	private void RSsyrMDUHLx()
	{
		CallbackScope46_0 CS_0024_003C_003E8__locals6 = new CallbackScope46_0();
		CS_0024_003C_003E8__locals6.GY90e6aQ2Cr = SkfyrH0NExi(Ai1yrUTRWvC.Text);
		uint num = SkfyrH0NExi(Bgryrm3MARl.Text);
		if (CS_0024_003C_003E8__locals6.GY90e6aQ2Cr != 0 && num != 0)
		{
			if (CS_0024_003C_003E8__locals6.GY90e6aQ2Cr == num)
			{
				zeTyrWN3xL2?.Invoke("改模助手：原编号和新编号一样，不用加");
				return;
			}
			RemodelRule remodelRule = b8HyrqZkScy.Rules.FirstOrDefault((RemodelRule r) => r.From == CS_0024_003C_003E8__locals6.GY90e6aQ2Cr);
			if (remodelRule == null)
			{
				b8HyrqZkScy.Rules.Add(new RemodelRule
				{
					From = CS_0024_003C_003E8__locals6.GY90e6aQ2Cr,
					To = num,
					Note = JbMyrCPNGMi.Text.Trim()
				});
			}
			else
			{
				remodelRule.To = num;
				remodelRule.Note = JbMyrCPNGMi.Text.Trim();
			}
			if (!yEayrZBWZsg.Checked)
			{
				XnDyrNGTZGy = true;
				yEayrZBWZsg.Checked = true;
				XnDyrNGTZGy = false;
			}
			C7wyrEyiS56();
			VrUyrGNgjKq();
			zeTyrWN3xL2?.Invoke($"改模助手：{hTTyrgUd0Yc(CS_0024_003C_003E8__locals6.GY90e6aQ2Cr)} → {hTTyrgUd0Yc(num)}（下一场开战生效）");
		}
		else
		{
			zeTyrWN3xL2?.Invoke("改模助手：原编号 / 新编号没认出来（填编号，或从下拉里选名字）");
		}
	}

	private void nI6yrSa1nO6()
	{
		if (DGqyrh4uPXj.SelectedIndices.Count != 0)
		{
			int num = DGqyrh4uPXj.SelectedIndices[0];
			if (num >= 0 && num < b8HyrqZkScy.Rules.Count)
			{
				b8HyrqZkScy.Rules.RemoveAt(num);
				C7wyrEyiS56();
				VrUyrGNgjKq();
			}
		}
	}

	private void mF4yrxvMQvf()
	{
		CallbackScope48_0 CS_0024_003C_003E8__locals6 = new CallbackScope48_0();
		CS_0024_003C_003E8__locals6.DJX0eMLvAsC = SkfyrH0NExi(Yc2yrtpjpvL.Text);
		if (CS_0024_003C_003E8__locals6.DJX0eMLvAsC != 0)
		{
			int num = AvRyrKjw3xF();
			RemodelLookRule remodelLookRule = b8HyrqZkScy.Looks.FirstOrDefault((RemodelLookRule l) => l.Pet == CS_0024_003C_003E8__locals6.DJX0eMLvAsC);
			if (remodelLookRule != null)
			{
				remodelLookRule.Skin = num;
			}
			else
			{
				b8HyrqZkScy.Looks.Add(new RemodelLookRule
				{
					Pet = CS_0024_003C_003E8__locals6.DJX0eMLvAsC,
					Skin = num
				});
			}
			C7wyrEyiS56();
			VrUyrGNgjKq();
			zeTyrWN3xL2?.Invoke($"改模助手：{hTTyrgUd0Yc(CS_0024_003C_003E8__locals6.DJX0eMLvAsC)} 外观 → {PetAppearanceCatalog.RFJH6mGCR8Q(CS_0024_003C_003E8__locals6.DJX0eMLvAsC, num)}（我方/对方外观选「启用更改」才生效）");
		}
		else
		{
			zeTyrWN3xL2?.Invoke("改模助手：外观规则的宠物没认出来");
		}
	}

	private void VPZyrc8W03g()
	{
		if (IM0yrXkMbbT.SelectedIndices.Count != 0)
		{
			int num = IM0yrXkMbbT.SelectedIndices[0];
			if (num >= 0 && num < b8HyrqZkScy.Looks.Count)
			{
				b8HyrqZkScy.Looks.RemoveAt(num);
				C7wyrEyiS56();
				VrUyrGNgjKq();
			}
		}
	}

	private void R4ZyrrLY9Aj()
	{
		using OpenFileDialog openFileDialog = new OpenFileDialog
		{
			Filter = "改模规则 (*.json)|*.json|所有文件|*.*",
			Title = "导入改模规则"
		};
		if (openFileDialog.ShowDialog(this) != DialogResult.OK)
		{
			return;
		}
		try
		{
			b8HyrqZkScy = RemodelConfig.FromJson(File.ReadAllText(openFileDialog.FileName));
			QFyyr0yMZcv();
			VrUyrGNgjKq();
			zeTyrWN3xL2?.Invoke($"改模助手：已导入 {b8HyrqZkScy.Rules.Count} 条改模规则、{b8HyrqZkScy.Looks.Count} 条外观规则");
		}
		catch (Exception ex)
		{
			zeTyrWN3xL2?.Invoke("改模助手：导入失败 —— " + ex.Message);
		}
	}

	private void xbHyr5IZ8tf()
	{
		using SaveFileDialog saveFileDialog = new SaveFileDialog
		{
			Filter = "改模规则 (*.json)|*.json",
			FileName = "remodel.json",
			Title = "导出改模规则"
		};
		if (saveFileDialog.ShowDialog(this) != DialogResult.OK)
		{
			return;
		}
		try
		{
			File.WriteAllText(saveFileDialog.FileName, b8HyrqZkScy.ToJson());
			zeTyrWN3xL2?.Invoke("改模助手：已导出 " + saveFileDialog.FileName);
		}
		catch (Exception ex)
		{
			zeTyrWN3xL2?.Invoke("改模助手：导出失败 —— " + ex.Message);
		}
	}

	public void kZIyrLktacf(float P_0)
	{
		WcKyrl4YnMF = UiScaleManager.UMdyFOqwu84(P_0);
		UiScaleManager.mX9yFJiLYjF(this, WcKyrl4YnMF);
		Invalidate();
	}

	[CompilerGenerated]
	private void GbOyr8cu33j(object? _, EventArgs P_1)
	{
		if (!XnDyrNGTZGy)
		{
			VrUyrGNgjKq();
		}
	}

	[CompilerGenerated]
	private void ufmyrOA44eJ(object? _, EventArgs P_1)
	{
		MLXyr611jL0();
	}

	[CompilerGenerated]
	private void bRayrDrrSjE(object? _, EventArgs P_1)
	{
		VJQyruXrTEf(SkfyrH0NExi(Yc2yrtpjpvL.Text), 0);
	}

	[CompilerGenerated]
	private void wPmyrJQ9EAC(object? _, EventArgs P_1)
	{
		VJQyruXrTEf(SkfyrH0NExi(Yc2yrtpjpvL.Text), AvRyrKjw3xF());
	}

	[CompilerGenerated]
	private void tbTyrdabxyi(object? _, EventArgs P_1)
	{
		wYdyrom1v64();
	}

	[CompilerGenerated]
	private void dEhyrY0HY0H(object? _, EventArgs P_1)
	{
		w6oyrbXxHLT();
	}

	[CompilerGenerated]
	private void lG4yr49DHuW(object? _, EventArgs P_1)
	{
		w6oyrbXxHLT();
	}

	[CompilerGenerated]
	private object PsFyrehvW6F(uint P_0)
	{
		return hTTyrgUd0Yc(P_0);
	}

	static BattleModelReplacementPanel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
