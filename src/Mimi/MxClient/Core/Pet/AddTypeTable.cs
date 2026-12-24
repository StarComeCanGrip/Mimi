using System;
using System.Linq;
using Mimi.Deobfuscation;


namespace MxClient.Core.Pet;

public static class AddTypeTable
{
	private static readonly int[] EJHyfaRI09S;

	private static readonly (int, int, int, int, int)[] uNpyf3PcuWu;

	public static int? Lookup(int atk, int ma, int hp, int def, int md)
	{
		int num2 = Array.IndexOf(uNpyf3PcuWu, (atk, ma, hp, def, md));
		if (num2 >= 0)
		{
			return num2 + 1;
		}
		return null;
	}

	static AddTypeTable()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		EJHyfaRI09S = new int[3] { 0, 10, 20 };
		uNpyf3PcuWu = (from hp in EJHyfaRI09S
			from atk in EJHyfaRI09S
			from ma in EJHyfaRI09S
			from def in EJHyfaRI09S
			let md = 50 - hp - atk - ma - def
			where EJHyfaRI09S.Contains(md)
			select (atk, ma, hp, def, md)).ToArray();
	}
}
