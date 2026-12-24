using System;
using System.Drawing;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

public static class CardBadgeLayout
{
	public const int Columns = 7;

	public const int LowerColumns = 4;

	public const int Rows = 3;

	public const int Capacity = 15;

	public const int IconSize = 18;

	public const int PitchX = 18;

	public const int PitchY = 19;

	public const int CompactIconSize = 16;

	public const int CompactPitchY = 17;

	public const int CompactCapacity = 8;

	public const int DefaultExtraHeight = 0;

	public const int TwoRowExtraHeight = 17;

	public const int FullExtraHeight = 28;

	public const int SkillTop = 18;

	public const int SkillPitch = 19;

	public const int SkillRowHeight = 17;

	public const int EquipmentSize = 24;

	public const int EquipmentGap = 2;

	public const int EquipmentCount = 3;

	public const int EquipmentColumns = 3;

	public static int ExtraHeight(int count, int cardWidth = 156, bool fixedExpanded = false)
	{
		if (!fixedExpanded)
		{
			if (count > 8)
			{
				if (count > 11)
				{
					return 28;
				}
				return 17;
			}
			return 0;
		}
		return 28;
	}

	public static int DirectCount(int count)
	{
		return Math.Clamp(count, 0, (count > 15) ? 14 : 15);
	}

	public static int HiddenCount(int count)
	{
		return Math.Max(0, count - DirectCount(count));
	}

	public static Rectangle SkillRow(Rectangle card, Rectangle original, int row)
	{
		if ((uint)row >= 4u)
		{
			throw new ArgumentOutOfRangeException("row");
		}
		return new Rectangle(original.X, card.Y + 18 + row * 19, original.Width, 17);
	}

	public static Rectangle EquipmentSlot(Rectangle card, Rectangle original, int column)
	{
		if ((uint)column >= 3u)
		{
			throw new ArgumentOutOfRangeException("column");
		}
		int num2 = 76;
		return new Rectangle(card.Right - 3 - num2 + column * 26, card.Bottom - 4 - 24, 24, 24);
	}

	public static Rectangle Slot(Rectangle card, int index, int visibleCount = 0)
	{
		if ((uint)index < 15u)
		{
			if (card.Height >= 145)
			{
				if (card.Height >= 156)
				{
					int num2 = ((index >= 7) ? (1 + (index - 7) / 4) : 0);
					int num3;
					if (index >= 7)
					{
						num3 = (index - 7) % 4;
					}
					else
					{
						num3 = index;
					}
					int num4 = num3;
					return new Rectangle(card.X + 2 + num4 * 18, card.Bottom - 38 - 18 - 2 + num2 * 19, 18, 18);
				}
				if (index >= 11)
				{
					throw new ArgumentOutOfRangeException("index", "两排卡片只容纳十一个标记");
				}
				if (index >= 7)
				{
					return new Rectangle(card.X + 2 + (index - 7) * 18, card.Bottom - 18 - 2, 18, 18);
				}
				return new Rectangle(card.X + 2 + index * 18, card.Y + 98, 18, 18);
			}
			if (visibleCount <= 4)
			{
				if (index >= 4)
				{
					throw new ArgumentOutOfRangeException("index", "紧凑卡片只容纳四个标记");
				}
				return new Rectangle(card.X + 2 + index * 18, card.Bottom - 18 - 2, 18, 18);
			}
			if (index >= 8)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			return new Rectangle(card.X + 2 + index % 4 * 18, card.Bottom - 2 - 16 - 17 + index / 4 * 17, 16, 16);
		}
		throw new ArgumentOutOfRangeException("index");
	}

	public static Rectangle ZhanYeCountSlot(Rectangle slot)
	{
		int num = 1;
		int num2 = default(int);
		while (true)
		{
			switch (num)
			{
			case 989:
				continue;
			default:
				num2 = Math.Max(1, (int)Math.Round((float)slot.Width * 7f / 17f));
				break;
			case 0:
				break;
			}
			break;
		}
		int num3 = Math.Max(1, (int)Math.Round((float)slot.Height * 14f / 17f));
		return new Rectangle(slot.Right - num2, slot.Bottom - num3, num2, num3);
	}

	static CardBadgeLayout()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
