using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Resources;

internal static class ResourceReplacementTemplates
{
	public struct Entry : IEquatable<Entry>
	{
		[CompilerGenerated]
		private readonly string bDX02M7Hj8X;

		[CompilerGenerated]
		private string z5B02SEOYcU;

		[CompilerGenerated]
		private readonly Func<string, string> DDh02xb2A4r;

		[CompilerGenerated]
		private string xCx02cRpQYH;

		public string Name
		{
			[CompilerGenerated]
			get
			{
				return bDX02M7Hj8X;
			}
			[CompilerGenerated]
			init
			{
				bDX02M7Hj8X = value;
			}
		}

		public Func<string, string> Build
		{
			[CompilerGenerated]
			get
			{
				return DDh02xb2A4r;
			}
			[CompilerGenerated]
			init
			{
				DDh02xb2A4r = value;
			}
		}

		public Entry(string P_0, string P_1, Func<string, string> P_2, string P_3)
		{
			bDX02M7Hj8X = P_0;
			z5B02SEOYcU = P_1;
			DDh02xb2A4r = P_2;
			xCx02cRpQYH = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public string EhE0201RVB3()
		{
			return z5B02SEOYcU;
		}

		[SpecialName]
		[CompilerGenerated]
		public void jqP02EcVwGu(string P_0)
		{
			z5B02SEOYcU = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string cir02GweXox()
		{
			return xCx02cRpQYH;
		}

		[SpecialName]
		[CompilerGenerated]
		public void XC3026IQ7bX(string P_0)
		{
			xCx02cRpQYH = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Entry");
			stringBuilder.Append(" { ");
			if (Sud02bRFq2J(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Sud02bRFq2J(StringBuilder P_0)
		{
			P_0.Append("Name = ");
			P_0.Append((object?)Name);
			P_0.Append(", Example = ");
			P_0.Append((object?)EhE0201RVB3());
			P_0.Append(", Build = ");
			P_0.Append(Build);
			P_0.Append(", Hint = ");
			P_0.Append((object?)cir02GweXox());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Entry P_0, Entry P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Entry P_0, Entry P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<string>.Default.GetHashCode(bDX02M7Hj8X) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(z5B02SEOYcU)) * -1521134295 + EqualityComparer<Func<string, string>>.Default.GetHashCode(DDh02xb2A4r)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(xCx02cRpQYH);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Entry)
			{
				return Equals((Entry)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Entry P_0)
		{
			if (EqualityComparer<string>.Default.Equals(bDX02M7Hj8X, P_0.bDX02M7Hj8X) && EqualityComparer<string>.Default.Equals(z5B02SEOYcU, P_0.z5B02SEOYcU) && EqualityComparer<Func<string, string>>.Default.Equals(DDh02xb2A4r, P_0.DDh02xb2A4r))
			{
				return EqualityComparer<string>.Default.Equals(xCx02cRpQYH, P_0.xCx02cRpQYH);
			}
			return false;
		}

		[CompilerGenerated]
		public void YDa02yqVtm4(out string P_0, out string P_1, out Func<string, string> P_2, out string P_3)
		{
			P_0 = Name;
			P_1 = EhE0201RVB3();
			P_2 = Build;
			P_3 = cir02GweXox();
		}

		static Entry()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public static readonly Entry[] qoWguicrmmk;

	static ResourceReplacementTemplates()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		qoWguicrmmk = new Entry[7]
		{
			new Entry("宠物模型 · 战斗", "/res/combat/spirits/3432-.swf", (string id) => "/res/combat/spirits/" + id + "-.swf", "填宠物编号，例如 3432"),
			new Entry("宠物形象 · 背包/图鉴", "/res/spirit/2805-.swf", (string id) => "/res/spirit/" + id + "-.swf", "填宠物编号，例如 2805"),
			new Entry("宠物出场预览", "/res/combat/previews/2865-idle.swf", (string id) => "/res/combat/previews/" + id + "-idle.swf", "填宠物编号，例如 2865"),
			new Entry("宠物图标 · 界面", "/res/combat/icons/3141-.png", (string id) => "/res/combat/icons/" + id + "-.png", "填宠物编号，例如 3141"),
			new Entry("场景背景", "/res/scene/13/scene.swf", (string id) => "/res/scene/" + id + "/scene.swf", "填场景号，例如 13"),
			new Entry("技能特效（整组）", "/h5\\/cdn\\/gaf\\/skill\\/4079\\//", (string id) => "/h5\\/cdn\\/gaf\\/skill\\/" + id + "\\//", "填技能编号，例如 4079（正则，需开进图加速）"),
			new Entry("自定义", "", (string _) => "", "自己写完整路径或正则")
		};
	}
}
