using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Forms;
using Mimi.Deobfuscation;

using MxClient.UI.Controls;


namespace MxClient.UI.Layout;

internal static class UiScaleManager
{
	internal sealed class Original : IEquatable<Original>
	{
		[CompilerGenerated]
		private  Rectangle nms0n4evwxC;

		[CompilerGenerated]
		private  Font d0M0neQyYxp;

		[CompilerGenerated]
		private  Size lpb0niFXBUJ;

		[CompilerGenerated]
		private  int cyi0nFvyCON;

		[CompilerGenerated]
		private Type o660nMrboQI
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.UI.Layout.UiScaleManager.Original).TypeHandle);
			}
		}

		public Original(Rectangle P_0, Font P_1, Size P_2, int P_3)
		{
			nms0n4evwxC = P_0;
			d0M0neQyYxp = P_1;
			lpb0niFXBUJ = P_2;
			cyi0nFvyCON = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public Rectangle HTt0nS0T6jb()
		{
			return nms0n4evwxC;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Jqv0nxxpWBs(Rectangle P_0)
		{
			nms0n4evwxC = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Font jhr0nr7qIB6()
		{
			return d0M0neQyYxp;
		}

		[SpecialName]
		[CompilerGenerated]
		public void pMY0n57AjvT(Font P_0)
		{
			d0M0neQyYxp = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public Size l7K0n8WjqcO()
		{
			return lpb0niFXBUJ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Guq0nO8VEqw(Size P_0)
		{
			lpb0niFXBUJ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int WjX0nJorftk()
		{
			return cyi0nFvyCON;
		}

		[SpecialName]
		[CompilerGenerated]
		public void In10ndS7DHj(int P_0)
		{
			cyi0nFvyCON = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Original");
			stringBuilder.Append(" { ");
			if (CdA0nP3KkPV(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool CdA0nP3KkPV(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Bounds = ");
			P_0.Append(HTt0nS0T6jb().ToString());
			P_0.Append(", Font = ");
			P_0.Append(jhr0nr7qIB6());
			P_0.Append(", Maximum = ");
			P_0.Append(l7K0n8WjqcO().ToString());
			P_0.Append(", DropDownWidth = ");
			P_0.Append(WjX0nJorftk().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Original? P_0, Original? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Original? P_0, Original? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(o660nMrboQI) * -1521134295 + EqualityComparer<Rectangle>.Default.GetHashCode(nms0n4evwxC)) * -1521134295 + EqualityComparer<Font>.Default.GetHashCode(d0M0neQyYxp)) * -1521134295 + EqualityComparer<Size>.Default.GetHashCode(lpb0niFXBUJ)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(cyi0nFvyCON);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Original);
		}

		[CompilerGenerated]
		public bool Equals(Original? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && o660nMrboQI == P_0.o660nMrboQI && EqualityComparer<Rectangle>.Default.Equals(nms0n4evwxC, P_0.nms0n4evwxC) && EqualityComparer<Font>.Default.Equals(d0M0neQyYxp, P_0.d0M0neQyYxp) && EqualityComparer<Size>.Default.Equals(lpb0niFXBUJ, P_0.lpb0niFXBUJ))
				{
					return EqualityComparer<int>.Default.Equals(cyi0nFvyCON, P_0.cyi0nFvyCON);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Original aVr0nGHeEK0()
		{
			return new Original(this);
		}

		[CompilerGenerated]
		private Original(Original P_0)
		{
			nms0n4evwxC = P_0.nms0n4evwxC;
			d0M0neQyYxp = P_0.d0M0neQyYxp;
			lpb0niFXBUJ = P_0.lpb0niFXBUJ;
			cyi0nFvyCON = P_0.cyi0nFvyCON;
		}

		[CompilerGenerated]
		public void qGC0n6T6vJg(out Rectangle P_0, out Font P_1, out Size P_2, out int P_3)
		{
			P_0 = HTt0nS0T6jb();
			P_1 = jhr0nr7qIB6();
			P_2 = l7K0n8WjqcO();
			P_3 = WjX0nJorftk();
		}

		static Original()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope10_0
	{
		public Dictionary<Control, Original> mPk0nIF81Sw;

		public bool M530nWR6Es6;
	}

	private static readonly ConditionalWeakTable<Control, Original> p7TyFFXBa0a;

	private static readonly ConditionalWeakTable<Font, Dictionary<float, Font>> BVpyF7VO8aq;

	public static float j2hyFnuv4WA;

	private static readonly ConditionalWeakTable<Control, object> tn6yFaMEC5Y;

	internal static float UMdyFOqwu84(float P_0)
	{
		return Math.Clamp(P_0, 0.45f, 4f);
	}

	internal static bool TePyFD86dDu(Keys P_0)
	{
		if (P_0 != (Keys.D0 | Keys.Control))
		{
			return P_0 == (Keys.NumPad0 | Keys.Control);
		}
		return true;
	}

	public static void mX9yFJiLYjF(Control P_0, float P_1)
	{
		if (P_0 == null)
		{
			return;
		}
		if (P_1 == 1f)
		{
			if (!tn6yFaMEC5Y.TryGetValue(P_0, out object _))
			{
				return;
			}
		}
		Dictionary<Control, Original> dictionary = aiTyF4VOMws(P_0, true);
		tn6yFaMEC5Y.GetValue(P_0, (Control _) => new object());
		foreach (Control control in P_0.Controls)
		{
			Sp3yFeG7rxj(control, P_1, dictionary);
		}
	}

	public static void GSPyFdn57jA(Form P_0, float P_1)
	{
		if (P_0 == null || Math.Abs(P_1 - 1f) < 0.001f)
		{
			return;
		}
		P_1 = Math.Max(0.45f, P_1);
		Dictionary<Control, Original> dictionary = aiTyF4VOMws(P_0);
		P_0.SuspendLayout();
		try
		{
			P_0.AutoScaleMode = AutoScaleMode.None;
			P_0.ClientSize = new Size((int)Math.Round((float)P_0.ClientSize.Width * P_1), (int)Math.Round((float)P_0.ClientSize.Height * P_1));
			foreach (Control control in P_0.Controls)
			{
				Sp3yFeG7rxj(control, P_1, dictionary);
			}
		}
		finally
		{
			P_0.ResumeLayout(performLayout: true);
		}
	}

	private static Original MW7yFYWpwGt(Control P_0)
	{
		return new Original(P_0.Bounds, P_0.Font, P_0.MaximumSize, (P_0 is ComboBox comboBox) ? comboBox.DropDownWidth : 0);
	}

	private static Dictionary<Control, Original> aiTyF4VOMws(Control P_0, bool P_1 = false)
	{
		CallbackScope10_0 _003C_003Ec__DisplayClass10_1 = default(CallbackScope10_0);
		_003C_003Ec__DisplayClass10_1.M530nWR6Es6 = P_1;
		_003C_003Ec__DisplayClass10_1.mPk0nIF81Sw = new Dictionary<Control, Original>();
		YdZyFidgk8y(P_0, ref _003C_003Ec__DisplayClass10_1);
		return _003C_003Ec__DisplayClass10_1.mPk0nIF81Sw;
	}

	private static void Sp3yFeG7rxj(Control P_0, float P_1, IReadOnlyDictionary<Control, Original> P_2)
	{
		Original rnexk40nKQO9dyxpW4eN2 = P_2[P_0];
		if (P_0 is ContainerControl containerControl)
		{
			containerControl.AutoScaleMode = AutoScaleMode.None;
		}
		P_0.Bounds = new Rectangle((int)Math.Round((float)rnexk40nKQO9dyxpW4eN2.HTt0nS0T6jb().Left * P_1), (int)Math.Round((float)rnexk40nKQO9dyxpW4eN2.HTt0nS0T6jb().Top * P_1), (int)Math.Round((float)rnexk40nKQO9dyxpW4eN2.HTt0nS0T6jb().Width * P_1), (int)Math.Round((float)rnexk40nKQO9dyxpW4eN2.HTt0nS0T6jb().Height * P_1));
		try
		{
			Font font = rnexk40nKQO9dyxpW4eN2.jhr0nr7qIB6();
			if (P_1 == 1f)
			{
				P_0.Font = font;
			}
			else
			{
				Dictionary<float, Font> value = BVpyF7VO8aq.GetValue(font, (Font _) => new Dictionary<float, Font>());
				if (!value.TryGetValue(P_1, out var value2))
				{
					value2 = (value[P_1] = new Font(font.FontFamily, font.Size * P_1, font.Style, font.Unit));
				}
				P_0.Font = value2;
			}
		}
		catch
		{
		}
		if (P_0 is UpDownBase)
		{
			return;
		}
		if (P_0 is IUiScalable xKqScQyFrhYFEeFxaCd2)
		{
			xKqScQyFrhYFEeFxaCd2.UiScale = P_1;
		}
		if (P_0 is ComboBox comboBox)
		{
			comboBox.Height = comboBox.PreferredHeight;
		}
		if (P_0 is ComboBox comboBox2 && rnexk40nKQO9dyxpW4eN2.WjX0nJorftk() > 0)
		{
			comboBox2.DropDownWidth = (int)Math.Round((float)rnexk40nKQO9dyxpW4eN2.WjX0nJorftk() * P_1);
		}
		if (P_0 is Label { MaximumSize: { Width: >0 } } label)
		{
			Size size = rnexk40nKQO9dyxpW4eN2.l7K0n8WjqcO();
			label.MaximumSize = new Size((int)Math.Round((float)size.Width * P_1), (size.Height > 0) ? ((int)Math.Round((float)size.Height * P_1)) : 0);
		}
		foreach (Control control in P_0.Controls)
		{
			Sp3yFeG7rxj(control, P_1, P_2);
		}
	}

	static UiScaleManager()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		p7TyFFXBa0a = new ConditionalWeakTable<Control, Original>();
		BVpyF7VO8aq = new ConditionalWeakTable<Font, Dictionary<float, Font>>();
		j2hyFnuv4WA = 1f;
		tn6yFaMEC5Y = new ConditionalWeakTable<Control, object>();
	}

	[CompilerGenerated]
	internal static void YdZyFidgk8y(Control P_0, ref CallbackScope10_0 P_1)
	{
		foreach (Control control in P_0.Controls)
		{
			P_1.mPk0nIF81Sw[control] = (P_1.M530nWR6Es6 ? p7TyFFXBa0a.GetValue(control, MW7yFYWpwGt) : MW7yFYWpwGt(control));
			if (!(control is UpDownBase))
			{
				YdZyFidgk8y(control, ref P_1);
			}
		}
	}
}
