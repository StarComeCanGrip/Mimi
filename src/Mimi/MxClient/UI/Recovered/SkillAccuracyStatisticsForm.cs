using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using Mimi.Deobfuscation;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed class SkillAccuracyStatisticsForm : ClientSurfaceForm
{
	private sealed class Card : IEquatable<Card>
	{

		[CompilerGenerated]
		private Type kU10iFSmHSt
		{
			[CompilerGenerated]
			get
			{
				return typeof(Card);
			}
		}

		public string Name { get; init; }

		[CompilerGenerated]
		private string Mxc0iU8nKri;

		[CompilerGenerated]
		private string qJt0imCaK6V;

		public string Kind { get; init; }

		public string Source { get; init; }

		public Card(string P_0, string P_1, string P_2, string P_3, string P_4)
		{
			this.Name = P_0;
			Mxc0iU8nKri = P_1;
			qJt0imCaK6V = P_2;
			this.Kind = P_3;
			this.Source = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public string xPx0iabik4n()
		{
			return Mxc0iU8nKri;
		}

		[SpecialName]
		[CompilerGenerated]
		public void rFa0i3hLk3W(string P_0)
		{
			Mxc0iU8nKri = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string kWt0ilE568m()
		{
			return qJt0imCaK6V;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HLg0iIJgr1v(string P_0)
		{
			qJt0imCaK6V = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Card");
			stringBuilder.Append(" { ");
			if (lgK0iYCsYqG(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool lgK0iYCsYqG(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Name = ");
			P_0.Append((object?)Name);
			P_0.Append(", Hit = ");
			P_0.Append((object?)xPx0iabik4n());
			P_0.Append(", Number = ");
			P_0.Append((object?)kWt0ilE568m());
			P_0.Append(", Kind = ");
			P_0.Append((object?)Kind);
			P_0.Append(", Source = ");
			P_0.Append((object?)Source);
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Card? P_0, Card? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Card? P_0, Card? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(kU10iFSmHSt) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(Mxc0iU8nKri)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(qJt0imCaK6V)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Source);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Card);
		}

		[CompilerGenerated]
		public bool Equals(Card? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && kU10iFSmHSt == P_0.kU10iFSmHSt && EqualityComparer<string>.Default.Equals(this.Name, P_0.Name) && EqualityComparer<string>.Default.Equals(Mxc0iU8nKri, P_0.Mxc0iU8nKri) && EqualityComparer<string>.Default.Equals(qJt0imCaK6V, P_0.qJt0imCaK6V) && EqualityComparer<string>.Default.Equals(this.Kind, P_0.Kind))
				{
					return EqualityComparer<string>.Default.Equals(this.Source, P_0.Source);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Card gZb0i45wag2()
		{
			return new Card(this);
		}

		[CompilerGenerated]
		private Card(Card P_0)
		{
			this.Name = P_0.Name;
			Mxc0iU8nKri = P_0.Mxc0iU8nKri;
			qJt0imCaK6V = P_0.qJt0imCaK6V;
			this.Kind = P_0.Kind;
			this.Source = P_0.Source;
		}

		[CompilerGenerated]
		public void th70ieNeik3(out string P_0, out string P_1, out string P_2, out string P_3, out string P_4)
		{
			P_0 = Name;
			P_1 = xPx0iabik4n();
			P_2 = kWt0ilE568m();
			P_3 = Kind;
			P_4 = Source;
		}

		static Card()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope1_0
	{
		public TextBox Jep0ip9dotN;

		public Card[] W1h0isi9TFH;

		public List<Card> jWx0iT9cxfP;

		public string Q9T0iAqr1c8;

		public ListView lCC0i1Nk74b;

		public Label Fwi0ifxjULV;

		public FlowLayoutPanel iGZ0izr241M;

		internal void N4R0iNHOKsn()
		{
			CallbackScope1_1 CS_0024_003C_003E8__locals7 = new CallbackScope1_1();
			CS_0024_003C_003E8__locals7.RY90FgKXxfj = this;
			CS_0024_003C_003E8__locals7.b1k0Fy4aOGT = Jep0ip9dotN.Text.Trim();
			W1h0isi9TFH = jWx0iT9cxfP.Where((Card c) => (CS_0024_003C_003E8__locals7.RY90FgKXxfj.Q9T0iAqr1c8 == "全部" || c.xPx0iabik4n() == CS_0024_003C_003E8__locals7.RY90FgKXxfj.Q9T0iAqr1c8) && (c.Name.Contains(CS_0024_003C_003E8__locals7.b1k0Fy4aOGT, StringComparison.OrdinalIgnoreCase) || c.kWt0ilE568m().Contains(CS_0024_003C_003E8__locals7.b1k0Fy4aOGT))).ToArray();
			lCC0i1Nk74b.VirtualListSize = W1h0isi9TFH.Length;
			lCC0i1Nk74b.Invalidate();
			Fwi0ifxjULV.Text = ((CS_0024_003C_003E8__locals7.b1k0Fy4aOGT.Length == 0) ? "按洛克宝典技能卡统计" : $"找到 {W1h0isi9TFH.Length} 张技能卡");
		}

		internal void p6o0i93dnJE(string label, int total)
		{
			CallbackScope1_2 CS_0024_003C_003E8__locals11 = new CallbackScope1_2();
			CS_0024_003C_003E8__locals11.kOZ0FuwARUy = this;
			CS_0024_003C_003E8__locals11.MGa0FETKpOt = label;
			CS_0024_003C_003E8__locals11.hmI0F0ygRor = new RadioButton
			{
				Text = $"{CS_0024_003C_003E8__locals11.MGa0FETKpOt}（{total}）",
				AutoSize = true,
				Checked = (CS_0024_003C_003E8__locals11.MGa0FETKpOt == "全部")
			};
			CS_0024_003C_003E8__locals11.hmI0F0ygRor.CheckedChanged += delegate
			{
				if (CS_0024_003C_003E8__locals11.hmI0F0ygRor.Checked)
				{
					CS_0024_003C_003E8__locals11.kOZ0FuwARUy.Q9T0iAqr1c8 = CS_0024_003C_003E8__locals11.MGa0FETKpOt;
					CS_0024_003C_003E8__locals11.kOZ0FuwARUy.N4R0iNHOKsn();
				}
			};
			iGZ0izr241M.Controls.Add(CS_0024_003C_003E8__locals11.hmI0F0ygRor);
		}

		static CallbackScope1_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope1_1
	{
		public string b1k0Fy4aOGT;

		public CallbackScope1_0 RY90FgKXxfj;

		static CallbackScope1_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope1_2
	{
		public RadioButton hmI0F0ygRor;

		public string MGa0FETKpOt;

		public CallbackScope1_0 kOZ0FuwARUy;

		static CallbackScope1_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public SkillAccuracyStatisticsForm()
	{
		CallbackScope1_0 CS_0024_003C_003E8__locals29 = new CallbackScope1_0();
		Text = "必中／非必中技能统计";
		Font = ClientFontManager.Xi3yi1K7ByU("Microsoft YaHei UI", 9f);
		base.StartPosition = FormStartPosition.CenterParent;
		base.ClientSize = new Size(580, 460);
		MinimumSize = new Size(480, 320);
		base.MinimizeBox = false;
		TableLayoutPanel tableLayoutPanel = new TableLayoutPanel
		{
			Dock = DockStyle.Fill,
			Padding = new Padding(10),
			ColumnCount = 1,
			RowCount = 4
		};
		tableLayoutPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
		tableLayoutPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
		CS_0024_003C_003E8__locals29.iGZ0izr241M = new FlowLayoutPanel
		{
			AutoSize = true,
			Dock = DockStyle.Fill
		};
		CS_0024_003C_003E8__locals29.Jep0ip9dotN = new TextBox
		{
			Dock = DockStyle.Fill,
			PlaceholderText = "搜索技能名称或游戏编号"
		};
		CS_0024_003C_003E8__locals29.lCC0i1Nk74b = new ListView
		{
			Dock = DockStyle.Fill,
			View = View.Details,
			VirtualMode = true,
			FullRowSelect = true,
			MultiSelect = false,
			HeaderStyle = ColumnHeaderStyle.Nonclickable
		};
		CS_0024_003C_003E8__locals29.lCC0i1Nk74b.Columns.Add("技能名称", 145);
		CS_0024_003C_003E8__locals29.lCC0i1Nk74b.Columns.Add("命中类型", 78);
		CS_0024_003C_003E8__locals29.lCC0i1Nk74b.Columns.Add("游戏编号", 80);
		CS_0024_003C_003E8__locals29.lCC0i1Nk74b.Columns.Add("技能类型", 78);
		CS_0024_003C_003E8__locals29.lCC0i1Nk74b.Columns.Add("分类依据", 145);
		CS_0024_003C_003E8__locals29.Fwi0ifxjULV = new Label
		{
			AutoSize = true,
			Anchor = AnchorStyles.Left
		};
		Button button = new Button
		{
			Text = "关闭",
			AutoSize = true,
			DialogResult = DialogResult.Cancel
		};
		TableLayoutPanel tableLayoutPanel2 = new TableLayoutPanel
		{
			AutoSize = true,
			Dock = DockStyle.Fill,
			ColumnCount = 2,
			RowCount = 1
		};
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
		tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
		tableLayoutPanel2.Controls.Add(CS_0024_003C_003E8__locals29.Fwi0ifxjULV, 0, 0);
		tableLayoutPanel2.Controls.Add(button, 1, 0);
		tableLayoutPanel.Controls.Add(CS_0024_003C_003E8__locals29.iGZ0izr241M, 0, 0);
		tableLayoutPanel.Controls.Add(CS_0024_003C_003E8__locals29.Jep0ip9dotN, 0, 1);
		tableLayoutPanel.Controls.Add(CS_0024_003C_003E8__locals29.lCC0i1Nk74b, 0, 2);
		tableLayoutPanel.Controls.Add(tableLayoutPanel2, 0, 3);
		base.Controls.Add(tableLayoutPanel);
		base.CancelButton = button;
		using Stream stream = typeof(SkillAccuracyStatisticsForm).Assembly.GetManifestResourceStream("Tianji.Combat.SkillHit");
		if (stream == null)
		{
			CS_0024_003C_003E8__locals29.Jep0ip9dotN.Enabled = false;
			CS_0024_003C_003E8__locals29.Fwi0ifxjULV.Text = "技能分类清单未载入";
			return;
		}
		using StreamReader streamReader = new StreamReader(stream, Encoding.UTF8);
		CS_0024_003C_003E8__locals29.jWx0iT9cxfP = new List<Card>();
		while (true)
		{
			string text = streamReader.ReadLine();
			if (text == null)
			{
				break;
			}
			string[] array = text.Split('\t');
			CS_0024_003C_003E8__locals29.jWx0iT9cxfP.Add(new Card(array[0], array[1], array[2], array[3], array[4]));
		}
		CS_0024_003C_003E8__locals29.W1h0isi9TFH = Array.Empty<Card>();
		CS_0024_003C_003E8__locals29.Q9T0iAqr1c8 = "全部";
		CS_0024_003C_003E8__locals29.lCC0i1Nk74b.RetrieveVirtualItem += delegate(object? _, RetrieveVirtualItemEventArgs e)
		{
			Card card = CS_0024_003C_003E8__locals29.W1h0isi9TFH[e.ItemIndex];
			e.Item = new ListViewItem(new string[5]
			{
				card.Name,
				card.xPx0iabik4n(),
				card.kWt0ilE568m(),
				card.Kind,
				card.Source
			});
		};
		CS_0024_003C_003E8__locals29.p6o0i93dnJE("全部", CS_0024_003C_003E8__locals29.jWx0iT9cxfP.Count);
		foreach (IGrouping<string, Card> item in from c in CS_0024_003C_003E8__locals29.jWx0iT9cxfP
			group c by c.xPx0iabik4n() into g
			orderby (!(g.Key == "必中")) ? ((g.Key == "非必中") ? 1 : 2) : 0
			select g)
		{
			CS_0024_003C_003E8__locals29.p6o0i93dnJE(item.Key, item.Count());
		}
		CS_0024_003C_003E8__locals29.Jep0ip9dotN.TextChanged += delegate
		{
			CS_0024_003C_003E8__locals29.N4R0iNHOKsn();
		};
		CS_0024_003C_003E8__locals29.N4R0iNHOKsn();
		base.ActiveControl = CS_0024_003C_003E8__locals29.Jep0ip9dotN;
	}

	static SkillAccuracyStatisticsForm()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
