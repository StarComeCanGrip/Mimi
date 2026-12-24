using System.Drawing;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.UI.Theming;


namespace MxClient.UI.Theming;

internal static class CardColorPalette
{

	public static Color Card
	{
		get
		{
			if (!ClientSkinPalette.HasSkin)
			{
				if (!a0tybavYSk5())
				{
					return Color.White;
				}
				return Color.FromArgb(37, 37, 37);
			}
			return ClientSkinPalette.Card;
		}
	}

	[SpecialName]
	private static bool a0tybavYSk5()
	{
		return ClientThemeManager.DGayE0bpXES;
	}

	[SpecialName]
	public static Color WmrybVUOOT4()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			if (!a0tybavYSk5())
			{
				return Color.FromArgb(43, 43, 43);
			}
			return Color.FromArgb(236, 232, 225);
		}
		return ClientSkinPalette.Text;
	}

	[SpecialName]
	public static Color FJBybIxeD3I()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			if (!a0tybavYSk5())
			{
				return Color.FromArgb(138, 134, 126);
			}
			return Color.FromArgb(156, 150, 140);
		}
		return ClientSkinPalette.Muted;
	}

	[SpecialName]
	public static Color he1ybvfMGQD()
	{
		if (ClientSkinPalette.HasSkin)
		{
			return ClientSkinPalette.Edge;
		}
		if (!a0tybavYSk5())
		{
			return Color.FromArgb(232, 227, 217);
		}
		return Color.FromArgb(58, 56, 52);
	}

	[SpecialName]
	public static Color qGoybjVc78X()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return Color.FromArgb(194, 155, 78);
		}
		return ClientSkinPalette.Accent;
	}

	[SpecialName]
	public static Color d93ybUpAdcg()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			return Color.FromArgb(212, 175, 99);
		}
		return ClientSkinPalette.Accent;
	}

	[SpecialName]
	public static Color pbmybtGPQkY()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			if (!a0tybavYSk5())
			{
				return Color.FromArgb(250, 247, 241);
			}
			return Color.FromArgb(54, 52, 48);
		}
		return ClientSkinPalette.Panel;
	}

	[SpecialName]
	public static Color WJsybCYr2Cj()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			if (!a0tybavYSk5())
			{
				return Color.FromArgb(251, 246, 234);
			}
			return Color.FromArgb(46, 44, 40);
		}
		return ClientSkinPalette.Selected;
	}

	[SpecialName]
	public static Color eOWybXoQGYp()
	{
		if (!ClientSkinPalette.HasSkin)
		{
			if (!a0tybavYSk5())
			{
				return Color.FromArgb(246, 236, 214);
			}
			return Color.FromArgb(58, 51, 36);
		}
		return ClientSkinPalette.Selected;
	}

	[SpecialName]
	public static Color LAnybQ9GVuU()
	{
		return Color.FromArgb(169, 61, 50);
	}

	static CardColorPalette()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
