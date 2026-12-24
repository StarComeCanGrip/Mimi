using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class GuardConditionalRules
{
	[CompilerGenerated]
	private sealed class CallbackScope0_0
	{
		public int IilEwmiLSKt;

		static CallbackScope0_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public static int? ResolveTeamDuration(uint skillId, CombatModel model, CombatCatalog? cat, uint casterUin, int casterIndex)
	{
		CallbackScope0_0 CS_0024_003C_003E8__locals5 = new CallbackScope0_0();
		CS_0024_003C_003E8__locals5.IilEwmiLSKt = casterIndex;
		bool flag = ((skillId == 3121 || skillId == 3303) ? true : false);
		int num = ((!flag || model == null || cat == null || model.StartedAt == default(DateTime) || casterUin == 0) ? 1 : 0);
		bool flag2 = (byte)num != 0;
		if (!flag2)
		{
			bool flag3 = ((CS_0024_003C_003E8__locals5.IilEwmiLSKt < 1 || CS_0024_003C_003E8__locals5.IilEwmiLSKt > 6) ? true : false);
			flag2 = flag3;
		}
		if (!flag2)
		{
			object obj = ((casterUin == model.MyUin) ? model.MySpirits : ((casterUin != model.RivalUin) ? null : model.RivalSpirits));
			List<SpiritState> list = (List<SpiritState>)obj;
			flag2 = list == null;
			if (!flag2)
			{
				int count = list.Count;
				flag = ((count < 1 || count > 6) ? true : false);
				flag2 = flag;
			}
			if (flag2 || list.Any((SpiritState sp) => sp.Id == 0))
			{
				return null;
			}
			int gHjEwwxeeL0 = 1;
			while (true)
			{
				if (gHjEwwxeeL0 <= list.Count)
				{
					if (list.Count((SpiritState sp) => sp.Index == gHjEwwxeeL0) != 1)
					{
						break;
					}
					gHjEwwxeeL0++;
					continue;
				}
				if (list.Any((SpiritState sp) => sp.Index == CS_0024_003C_003E8__locals5.IilEwmiLSKt))
				{
					int num2 = ((skillId != 3121) ? 7 : 4);
					int value = num2;
					int num3 = 0;
					foreach (SpiritState item in list)
					{
						if (skillId != 3121 || item.Index != CS_0024_003C_003E8__locals5.IilEwmiLSKt)
						{
							int[] array = cat.Spirit(item.Id)?.Features;
							flag2 = array == null;
							if (!flag2)
							{
								int count = array.Length;
								flag = ((count < 1 || count > 2) ? true : false);
								flag2 = flag;
							}
							if (flag2 || array.Any((int x) => (x < 1 || x > 21) ? true : false))
							{
								return null;
							}
							if (array.Contains(value))
							{
								num3++;
							}
						}
					}
					return (skillId == 3121) ? Math.Min(7, 4 + num3) : Math.Min(8, 5 + num3);
				}
				return null;
			}
			return null;
		}
		return null;
	}

	static GuardConditionalRules()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
