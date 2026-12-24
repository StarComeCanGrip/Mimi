using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Behavior;

public readonly record struct NativeNavigationHealth(
    bool World,
    bool Mounted,
    int ReadyIcons,
    bool Battle)
{

	public bool Ready
	{
		get
		{
			if (World && Mounted)
			{
				return ReadyIcons == 4;
			}
			return false;
		}
	}

	public static bool TryParse(string? text, out NativeNavigationHealth health)
	{
		health = default(NativeNavigationHealth);
		bool flag = text == null || text.Length != 9 || text[0] != '4' || text[1] != '|' || text[3] != '|' || text[5] != '|' || text[7] != '|';
		if (!flag)
		{
			char c = text[2];
			bool flag2 = ((c == '0' || c == '1') ? true : false);
			flag = !flag2;
		}
		bool flag3 = flag;
		if (!flag3)
		{
			char c = text[4];
			bool flag2 = ((c == '0' || c == '1') ? true : false);
			flag3 = !flag2;
		}
		bool flag4 = flag3;
		if (!flag4)
		{
			char c = text[6];
			bool flag2 = ((c < '0' || c > '4') ? true : false);
			flag4 = flag2;
		}
		bool flag5 = flag4;
		if (!flag5)
		{
			char c = text[8];
			bool flag2;
			if (c != '0' && c != '1')
			{
				flag2 = false;
			}
			else
			{
				flag2 = true;
			}
			flag5 = !flag2;
		}
		if (flag5)
		{
			return false;
		}
		health = new NativeNavigationHealth(text[2] == '1', text[4] == '1', text[6] - 48, text[8] == '1');
		return true;
	}

	static NativeNavigationHealth()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

