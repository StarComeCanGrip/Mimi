using System;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class SpellForge
{
	public const ushort MagicFlyWind = 513;

	public const ushort MagicWaterBreath = 257;

	public const ushort MagicBroomFly = 514;

	public const uint CmdMagicList = 196616u;

	public const uint CmdStateChange = 196623u;

	public const int StateBodyLen = 45;

	[CompilerGenerated]
	private static bool UPuHLhITELF;

	[CompilerGenerated]
	private static string DvyHLXVamxy;

	public const byte MotionFloat = 2;

	public static bool Enabled
	{
		[CompilerGenerated]
		get
		{
			return UPuHLhITELF;
		}
		[CompilerGenerated]
		set
		{
			UPuHLhITELF = value;
		}
	}

	public static string LastNote
	{
		[CompilerGenerated]
		get
		{
			return DvyHLXVamxy;
		}
		[CompilerGenerated]
		private set
		{
			DvyHLXVamxy = value;
		}
	}

	public static bool IsBoostMagic(int id)
	{
		if (id != 257 && id != 513)
		{
			return id == 514;
		}
		return true;
	}

	public static bool TryBoostMagicUse(ReadOnlySpan<byte> input, out byte[] output)
	{
		output = input.ToArray();
		if (input.Length >= 28)
		{
			if (input[0] == 149 && input[1] == 39)
			{
				if (BinaryPrimitives.ReadUInt32BigEndian(input.Slice(4, 4)) == 196616)
				{
					int num = BinaryPrimitives.ReadUInt16BigEndian(input.Slice(18, 2));
					int num2 = 20;
					if (num2 + num <= input.Length && num >= 8)
					{
						int num3 = BinaryPrimitives.ReadUInt16BigEndian(input.Slice(num2 + 4, 2));
						int num4 = num2 + 6 + num3;
						if (num4 + 2 <= input.Length)
						{
							int num5 = BinaryPrimitives.ReadUInt16BigEndian(input.Slice(num4, 2));
							num4 += 2;
							bool flag = false;
							int num6 = 0;
							while (num6 < num5 && num4 + 4 <= input.Length)
							{
								int id = BinaryPrimitives.ReadUInt16BigEndian(input.Slice(num4, 2));
								if (BinaryPrimitives.ReadUInt16BigEndian(input.Slice(num4 + 2, 2)) == 0 && IsBoostMagic(id))
								{
									BinaryPrimitives.WriteUInt16BigEndian(output.AsSpan(num4 + 2, 2), 100);
									flag = true;
								}
								num6++;
								num4 += 4;
							}
							object obj = ((!flag) ? "nothing" : "boosted");
							LastNote = (string)obj;
							return flag;
						}
						LastNote = "msg";
						return false;
					}
					LastNote = "len";
					return false;
				}
				LastNote = "cmd";
				return false;
			}
			LastNote = "no-adf";
			return false;
		}
		LastNote = "short";
		return false;
	}

	public static byte[] BuildFlyState(uint uin, byte stateType = 2, uint vipDays = 30u)
	{
		byte[] array = new byte[45];
		BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(0), uin);
		array[4] = stateType;
		array[5] = 1;
		BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(6), 0u);
		BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(11), 0u);
		BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(23), 0u);
		array[27] = 1;
		array[28] = 5;
		BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(30), vipDays);
		return array;
	}

	public static byte[] BuildLandState(uint uin, uint vipDays = 30u)
	{
		byte[] array = BuildFlyState(uin, 0, vipDays);
		array[5] = 0;
		BinaryPrimitives.WriteUInt32BigEndian(array.AsSpan(6), 0u);
		return array;
	}

	static SpellForge()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		DvyHLXVamxy = "";
	}
}
