using System;
using System.Drawing;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class FloatCard
{
	public const int TitleH = 15;

	public const int SkillTop = 20;

	public const int SkillPitch = 17;

	public const int MarksTop = 112;

	public const int MarksH = 36;

	public static Rectangle Title(Rectangle card, int reservedRight = 0)
	{
		return new Rectangle(card.X + 4, card.Y + 2, Math.Max(58, card.Width - 8 - reservedRight), 15);
	}

	public static Rectangle TitleBand(Rectangle card)
	{
		return new Rectangle(card.X + 1, card.Y + 1, card.Width - 2, 17);
	}

	public static Rectangle SkillName(Rectangle card, int slot)
	{
		return new Rectangle(card.X + 4, card.Y + 20 + slot * 17, 84, 16);
	}

	public static Rectangle SkillPp(Rectangle card, int slot)
	{
		return new Rectangle(card.X + 88, card.Y + 20 + slot * 17, 40, 16);
	}

	public static Rectangle Percent(Rectangle card)
	{
		return new Rectangle(card.X + 132, card.Y + 20, 48, 18);
	}

	public static Rectangle HpText(Rectangle card)
	{
		return new Rectangle(card.X + 132, card.Y + 20 + 20, 48, 18);
	}

	public static Rectangle Icon(Rectangle card)
	{
		return new Rectangle(card.X + 148, card.Y + 20 + 42, 32, 32);
	}

	public static Rectangle Equip(Rectangle card, int i)
	{
		return new Rectangle(card.X + 4 + i * 24, card.Y + 88, 20, 20);
	}

	public static Rectangle Badges(Rectangle card)
	{
		return new Rectangle(card.X + 4, card.Y + 112, card.Width - 8, 36);
	}

	public static Rectangle MarksRule(Rectangle card)
	{
		return new Rectangle(card.X + 4, card.Y + 112 - 2, card.Width - 8, 1);
	}

	static FloatCard()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
