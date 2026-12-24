using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public static class BuffNames
{
	[CompilerGenerated]
	private sealed class CallbackScope2_0
	{
		public string x3DExjGW3lV;

		public CallbackScope2_0()
		{
		}

		static CallbackScope2_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly byte[] SbggZtMhPyj;

	public static bool IsControl(byte id)
	{
		return Array.IndexOf(SbggZtMhPyj, id) >= 0;
	}

	internal static bool euvgZmIVEWB(string P_0)
	{
		CallbackScope2_0 CS_0024_003C_003E8__locals2 = new CallbackScope2_0();
		CS_0024_003C_003E8__locals2.x3DExjGW3lV = P_0;
		return SbggZtMhPyj.Any((byte id) => Status(id) == CS_0024_003C_003E8__locals2.x3DExjGW3lV);
	}

	public static string Status(byte id)
	{
		string result;
		switch (id)
		{
		case 9:
			result = "寄生";
			break;
		case 1:
			result = "睡眠";
			break;
		case 7:
			result = "混乱";
			break;
		case 5:
			result = "中毒";
			break;
		case 3:
			result = "烧伤";
			break;
		case 12:
			result = "恶梦";
			break;
		case 8:
			result = "恐惧";
			break;
		case 4:
			result = "冰冻";
			break;
		case 10:
			result = "诅咒";
			break;
		case 2:
			result = "麻醉";
			break;
		case 11:
			result = "迷惑";
			break;
		default:
			result = "";
			break;
		case 13:
			result = "束缚";
			break;
		case 6:
			result = "剧毒";
			break;
		}
		return result;
	}

	static BuffNames()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		SbggZtMhPyj = new byte[7] { 1, 2, 4, 7, 8, 11, 13 };
	}
}
