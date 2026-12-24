using System.Collections.Generic;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public static class AttrChart
{
	public const int Mech = 17;

	public static readonly string[] Names;

	private static readonly sbyte[,] NetgDSrwZGp;

	public static int Of(int a, int d)
	{
		if (a < 1 || a > 21 || d < 1 || d > 21)
		{
			return 0;
		}
		return NetgDSrwZGp[a - 1, d - 1];
	}

	public static string Name(int id)
	{
		if (id < 1 || id > 21)
		{
			return "";
		}
		return Names[id - 1];
	}

	public static bool IsGod(int id)
	{
		if ((uint)(id - 19) <= 2u)
		{
			return true;
		}
		return false;
	}

	public static IEnumerable<int> Restrains(int a)
	{
		int num2 = default(int);
		int d = default(int);
		while (true)
		{
			int num = num2;
			if (num == 0)
			{
				d = 1;
				goto IL_001a;
			}
			if (num != 1)
			{
				break;
			}
			goto IL_0069;
			IL_001a:
			if (d > 21)
			{
				break;
			}
			if (Of(a, d) == 1)
			{
				yield return d;
				continue;
			}
			goto IL_0069;
			IL_0069:
			d++;
			goto IL_001a;
		}
	}

	static AttrChart()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		Names = new string[21]
		{
			"普通", "火", "水", "电", "草", "冰", "武", "毒", "土", "翼",
			"萌", "虫", "石", "幽灵", "龙", "恶魔", "机械", "光", "神火", "神草",
			"神水"
		};
		NetgDSrwZGp = new sbyte[21, 21]
		{
			{
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, -1, 0, 0, 0, -1, 0, 0, 0,
				0
			},
			{
				0, 0, -1, 0, 1, 1, 0, 0, 0, 0,
				0, 1, -1, 0, -1, 0, 1, 0, 0, 0,
				-1
			},
			{
				0, 1, 0, 0, -1, 0, 0, 0, 1, 0,
				0, 0, 1, 0, -1, 0, 0, 0, 0, -1,
				0
			},
			{
				0, 0, 1, -1, -1, 0, 0, 0, 0, 1,
				0, 0, 0, 0, -1, 0, 0, 0, 0, -1,
				0
			},
			{
				0, -1, 1, 0, -1, 0, 0, -1, 1, -1,
				0, -1, 1, 0, -1, 0, -1, 0, -1, -1,
				0
			},
			{
				0, -1, -1, 0, 1, -1, 0, 0, 1, 1,
				0, 0, 0, 0, 1, 0, -1, 0, -1, 0,
				-1
			},
			{
				1, 0, 0, 0, 0, 1, 0, -1, 0, -1,
				-1, -1, 1, 0, 0, 1, 1, 0, 0, 0,
				0
			},
			{
				0, 0, 0, 0, 1, 0, 0, -1, -1, 0,
				0, 0, -1, -1, 0, 0, 0, 0, 0, 0,
				0
			},
			{
				0, 1, 0, 1, -1, 0, 0, 1, 0, 0,
				0, -1, 1, 0, 0, 0, 1, 0, 0, -1,
				0
			},
			{
				0, 0, 0, -1, 1, 0, 1, 0, 0, 0,
				0, 1, -1, 0, 0, 0, -1, 0, 0, 0,
				0
			},
			{
				0, 0, 0, 0, 0, 0, 1, 1, 0, 0,
				-1, 0, 0, 0, 0, 0, -1, 0, 0, 0,
				0
			},
			{
				0, -1, 0, 0, 1, 0, -1, -1, 0, -1,
				1, 0, 0, -1, 0, 1, -1, 0, -1, 0,
				0
			},
			{
				0, 1, 0, 0, 0, 1, -1, 0, -1, 1,
				0, 1, 0, 0, 0, 0, -1, 0, 0, 0,
				0
			},
			{
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				1, 0, 0, 1, 0, -1, -1, 0, 0, 0,
				0
			},
			{
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 1, 0, -1, 0, 0, 0,
				0
			},
			{
				0, 0, 0, 0, 0, 0, -1, 0, 0, 0,
				1, 0, 0, 1, 0, -1, -1, 0, 0, 0,
				0
			},
			{
				0, -1, -1, -1, 0, 1, 0, 0, 0, 0,
				0, 0, 1, 0, 0, 0, -1, 0, -1, 0,
				-1
			},
			{
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0, 0, 0, 0, 0, 0, 0, 0, 0, 0,
				0
			},
			{
				1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
				1, 1, 1, 1, 1, 1, 1, 1, 0, 1,
				-1
			},
			{
				1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
				1, 1, 1, 1, 1, 1, 1, 1, -1, 0,
				1
			},
			{
				1, 1, 1, 1, 1, 1, 1, 1, 1, 1,
				1, 1, 1, 1, 1, 1, 1, 1, 1, -1,
				0
			}
		};
	}
}
