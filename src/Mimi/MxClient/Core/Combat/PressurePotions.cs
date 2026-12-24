using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class PressurePotions
{
	internal sealed class DosePath : IEquatable<DosePath>
	{
		[CompilerGenerated]
		private PressurePotion r32ucl9EXWD;

		[CompilerGenerated]
		private int gNLucIhYoUy;

		[CompilerGenerated]
		private DosePath? P6OucW5Hav8;

		[CompilerGenerated]
		private Type TPmucYN9QKw
		{
			[CompilerGenerated]
			get
			{
				return typeof(DosePath);
			}
		}

		public DosePath(PressurePotion P_0, int P_1, DosePath? P_2)
		{
			r32ucl9EXWD = P_0;
			gNLucIhYoUy = P_1;
			P6OucW5Hav8 = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public PressurePotion iTSuc40yQra()
		{
			return r32ucl9EXWD;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ENvuced2fLm(PressurePotion P_0)
		{
			r32ucl9EXWD = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int RsnucFdh6Qf()
		{
			return gNLucIhYoUy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ceuuc7iICt3(int P_0)
		{
			gNLucIhYoUy = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public DosePath? sd1uca7rnU9()
		{
			return P6OucW5Hav8;
		}

		[SpecialName]
		[CompilerGenerated]
		public void lmwuc3F7IKE(DosePath? P_0)
		{
			P6OucW5Hav8 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DosePath");
			stringBuilder.Append(" { ");
			if (EX1ucOOt8wX(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool EX1ucOOt8wX(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Potion = ");
			P_0.Append(iTSuc40yQra().ToString());
			P_0.Append(", Count = ");
			P_0.Append(RsnucFdh6Qf().ToString());
			P_0.Append(", Previous = ");
			P_0.Append(sd1uca7rnU9());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(DosePath? P_0, DosePath? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(DosePath? P_0, DosePath? P_1)
		{
			if ((object)P_0 == P_1)
			{
				return true;
			}
			return P_0?.Equals(P_1) ?? false;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((EqualityComparer<Type>.Default.GetHashCode(TPmucYN9QKw) * -1521134295 + EqualityComparer<PressurePotion>.Default.GetHashCode(r32ucl9EXWD)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(gNLucIhYoUy)) * -1521134295 + EqualityComparer<DosePath>.Default.GetHashCode(P6OucW5Hav8);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as DosePath);
		}

		[CompilerGenerated]
		public bool Equals(DosePath? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && TPmucYN9QKw == P_0.TPmucYN9QKw && EqualityComparer<PressurePotion>.Default.Equals(r32ucl9EXWD, P_0.r32ucl9EXWD) && EqualityComparer<int>.Default.Equals(gNLucIhYoUy, P_0.gNLucIhYoUy))
				{
					return EqualityComparer<DosePath>.Default.Equals(P6OucW5Hav8, P_0.P6OucW5Hav8);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public DosePath IjIucDW6m0x()
		{
			return new DosePath(this);
		}

		[CompilerGenerated]
		private DosePath(DosePath original)
		{
			r32ucl9EXWD = original.r32ucl9EXWD;
			gNLucIhYoUy = original.gNLucIhYoUy;
			P6OucW5Hav8 = original.P6OucW5Hav8;
		}

		[CompilerGenerated]
		public void EH9ucJuOA5x(out PressurePotion P_0, out int P_1, out DosePath? P_2)
		{
			P_0 = iTSuc40yQra();
			P_1 = RsnucFdh6Qf();
			P_2 = sd1uca7rnU9();
		}

		static DosePath()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope13_0
	{
		public PressurePotion C7bucmgEq7v;

		static CallbackScope13_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope17_0
	{
		public long[] tLquct6qf5c;

		public int TJ2ucwrQrvj;

		public int K6HucCpTvgy;

		public int[] w17uchTZ1Ox;

		public DosePath?[] mQ1ucXavhg3;
	}

	private static readonly PressurePotion h9hHPqWvVFa;

	private static readonly PressurePotion r3xHPvN7080;

	private static readonly PressurePotion KvvHPB1dN2P;

	public const int MaxGuardianHp = 50;

	private static readonly int[] AchHPjggGB7;

	private static readonly PressurePotion[] VUCHPZ4uHfv;

	[CompilerGenerated]
	private static readonly IReadOnlyList<PressurePotion> stFHPUwMimb;

	public const uint InventoryCommand = 196643u;

	public static IReadOnlyList<PressurePotion> HpMedicines
	{
		[CompilerGenerated]
		get
		{
			return stFHPUwMimb;
		}
	}

	public static int? GuardianHpFor(uint id, uint level)
	{
		if (id == 0 && level == 0)
		{
			return 0;
		}
		bool flag = id - 1000001 <= 2;
		return (flag && level >= 1 && level <= 40) ? new int?(AchHPjggGB7[level]) : ((int?)null);
	}

	public static int? CoinPrice(uint item)
	{
		int? result;
		switch (item)
		{
		case 16842757u:
			result = 300;
			break;
		case 16842761u:
			result = 60;
			break;
		case 16842756u:
		case 16842763u:
			result = 200;
			break;
		case 16842758u:
			result = 400;
			break;
		case 16842755u:
		case 16842762u:
			result = 100;
			break;
		case 16842759u:
			result = 500;
			break;
		case 16842774u:
			result = 1000;
			break;
		case 16842754u:
			result = 10;
			break;
		default:
			result = null;
			break;
		}
		return result;
	}

	public static int? BagTargetForBattle(int target, int guardianHp)
	{
		if ((guardianHp >= 0 && guardianHp <= 50) || 1 == 0)
		{
			if (target != 0)
			{
				if (target > guardianHp && target <= 65535 + guardianHp)
				{
					return target - guardianHp;
				}
				return null;
			}
			return 0;
		}
		return null;
	}

	public static bool CanPrepareBattleTarget(int target, int guardianHp, int? maxHp, int? currentHp = null)
	{
		int? num = BagTargetForBattle(target, guardianHp);
		if (!num.HasValue)
		{
			return false;
		}
		int valueOrDefault = num.GetValueOrDefault();
		if (valueOrDefault == 0)
		{
			return true;
		}
		if (maxHp.HasValue)
		{
			int valueOrDefault2 = maxHp.GetValueOrDefault();
			if (valueOrDefault2 > 0 && valueOrDefault2 <= 65535 && valueOrDefault <= maxHp.Value)
			{
				if (valueOrDefault != maxHp.Value && ForTarget(valueOrDefault) == null)
				{
					if (!currentHp.HasValue || currentHp.GetValueOrDefault() < 0 || !(currentHp <= valueOrDefault))
					{
						return false;
					}
					return ForTarget(valueOrDefault - currentHp.Value) != null;
				}
				return true;
			}
		}
		return false;
	}

	private static bool NyEHPIsaKZP(PressurePotion P_0)
	{
		CallbackScope13_0 CS_0024_003C_003E8__locals4 = new CallbackScope13_0();
		CS_0024_003C_003E8__locals4.C7bucmgEq7v = P_0;
		return VUCHPZ4uHfv.Any((PressurePotion p) => p.ItemId == CS_0024_003C_003E8__locals4.C7bucmgEq7v.ItemId && p.Hp == CS_0024_003C_003E8__locals4.C7bucmgEq7v.Hp && p.FullHp == CS_0024_003C_003E8__locals4.C7bucmgEq7v.FullHp);
	}

	public static int AfterPotion(int hp, int maxHp, PressurePotion potion)
	{
		bool flag = !NyEHPIsaKZP(potion);
		if (!flag)
		{
			bool flag2 = ((maxHp <= 0 || maxHp > 65535) ? true : false);
			flag = flag2;
		}
		if (flag || hp < 0 || hp > maxHp)
		{
			throw new ArgumentException("无法确认HP药剂或用药前血量");
		}
		if (!potion.FullHp)
		{
			return Math.Min(maxHp, hp + potion.Hp);
		}
		return maxHp;
	}

	public static PressurePotion[]? ForBagTarget(int hp, int maxHp, IReadOnlyDictionary<uint, int> stock, bool allowPurchase = true)
	{
		return ForBagTargetFrom(0, hp, maxHp, stock, allowPurchase);
	}

	public static PressurePotion[]? ForBagTargetFrom(int currentHp, int hp, int maxHp, IReadOnlyDictionary<uint, int> stock, bool allowPurchase = true)
	{
		CallbackScope17_0 P_ = default(CallbackScope17_0);
		int value = 0;
		P_.TJ2ucwrQrvj = hp;
		P_.K6HucCpTvgy = maxHp;
		bool flag = currentHp < 0 || currentHp > P_.TJ2ucwrQrvj || P_.TJ2ucwrQrvj > P_.K6HucCpTvgy;
		if (!flag)
		{
			bool flag2 = ((P_.K6HucCpTvgy <= 0 || P_.K6HucCpTvgy > 65535) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			PressurePotion[] vUCHPZ4uHfv = VUCHPZ4uHfv;
			int num = 0;
			while (true)
			{
				if (num >= vUCHPZ4uHfv.Length)
				{
					P_.tLquct6qf5c = Enumerable.Repeat(long.MaxValue, P_.TJ2ucwrQrvj + 1).ToArray();
					P_.w17uchTZ1Ox = Enumerable.Repeat(int.MaxValue, P_.TJ2ucwrQrvj + 1).ToArray();
					P_.mQ1ucXavhg3 = new DosePath[P_.TJ2ucwrQrvj + 1];
					P_.tLquct6qf5c[currentHp] = (P_.w17uchTZ1Ox[currentHp] = 0);
					vUCHPZ4uHfv = VUCHPZ4uHfv;
					for (num = 0; num < vUCHPZ4uHfv.Length; num++)
					{
						PressurePotion p_ = vUCHPZ4uHfv[num];
						if (p_.FullHp && P_.TJ2ucwrQrvj != P_.K6HucCpTvgy)
						{
							continue;
						}
						int value2;
						int val = (stock.TryGetValue(p_.ItemId, out value2) ? value2 : 0);
						int val2 = (p_.FullHp ? 1 : ((P_.TJ2ucwrQrvj - currentHp + p_.Hp - 1) / p_.Hp));
						int num2 = Math.Min(val, val2);
						int num3 = 1;
						while (num2 > 0)
						{
							int num4 = Math.Min(num3, num2);
							num2 -= num4;
							for (int num5 = P_.TJ2ucwrQrvj - 1; num5 >= currentHp; num5--)
							{
								iNIHPW0Ixao(num5, p_, num4, 0, ref P_);
							}
							num3 *= 2;
						}
					}
					if (allowPurchase)
					{
						vUCHPZ4uHfv = VUCHPZ4uHfv;
						for (num = 0; num < vUCHPZ4uHfv.Length; num++)
						{
							PressurePotion p_2 = vUCHPZ4uHfv[num];
							int? num6 = CoinPrice(p_2.ItemId);
							if (num6.HasValue)
							{
								int valueOrDefault = num6.GetValueOrDefault();
								for (int i = currentHp; i < P_.TJ2ucwrQrvj; i++)
								{
									iNIHPW0Ixao(i, p_2, 1, valueOrDefault, ref P_);
								}
							}
						}
					}
					if (P_.tLquct6qf5c[P_.TJ2ucwrQrvj] != long.MaxValue)
					{
						List<PressurePotion> list = new List<PressurePotion>();
						DosePath dosePath = P_.mQ1ucXavhg3[P_.TJ2ucwrQrvj];
						while ((object)dosePath != null)
						{
							list.AddRange(Enumerable.Repeat(dosePath.iTSuc40yQra(), dosePath.RsnucFdh6Qf()));
							dosePath = dosePath.sd1uca7rnU9();
						}
						list.Reverse();
						return list.ToArray();
					}
					return null;
				}
				PressurePotion pressurePotion = vUCHPZ4uHfv[num];
				if (!stock.TryGetValue(pressurePotion.ItemId, out value) || (value >= 0 && value <= 65535))
				{
					num++;
					continue;
				}
				break;
			}
			throw new ArgumentException("HP药剂库存不完整", "stock");
		}
		return null;
	}

	public static Dictionary<uint, int> Purchases(PressurePotion[] needed, IReadOnlyDictionary<uint, int> stock)
	{
		if (needed.Length > 13110 || needed.Any((PressurePotion p) => !NyEHPIsaKZP(p)))
		{
			throw new ArgumentException("不是本次普通HP药剂方案", "needed");
		}
		Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
		foreach (IGrouping<uint, PressurePotion> item in needed.GroupBy(delegate(PressurePotion p)
		{
			PressurePotion pressurePotion = p;
			return pressurePotion.ItemId;
		}))
		{
			int value;
			int num = (stock.TryGetValue(item.Key, out value) ? value : 0);
			if (num < 0 || num > 65535)
			{
				throw new ArgumentException("HP药剂库存不完整", "stock");
			}
			if (num < item.Count())
			{
				if (!CoinPrice(item.Key).HasValue)
				{
					throw new InvalidOperationException("活动HP药剂库存已变化，请重新开始配药");
				}
				dictionary[item.Key] = item.Count() - num;
			}
		}
		return dictionary;
	}

	public static PressurePotion[]? ForTarget(int hp)
	{
		if (hp >= 0 && hp <= 65535)
		{
			for (int num = hp / KvvHPB1dN2P.Hp; num >= 0; num--)
			{
				int num2 = hp - num * KvvHPB1dN2P.Hp;
				if (num2 % h9hHPqWvVFa.Hp == 0)
				{
					return Enumerable.Repeat(KvvHPB1dN2P, num).Concat(Enumerable.Repeat(r3xHPvN7080, num2 / r3xHPvN7080.Hp)).Concat(Enumerable.Repeat(h9hHPqWvVFa, num2 % r3xHPvN7080.Hp / h9hHPqWvVFa.Hp))
						.ToArray();
				}
			}
			return null;
		}
		return null;
	}

	public static Dictionary<uint, int>? ReadInventory(byte[]? body)
	{
		if (body != null)
		{
			Dictionary<uint, int> result;
			try
			{
				CombatReader combatReader = new CombatReader(body);
				if (CombatCodec.ReadReturnCode(combatReader).Code == 0)
				{
					int num = combatReader.U16();
					if (combatReader.Remaining == num * 6)
					{
						Dictionary<uint, int> dictionary = new Dictionary<uint, int>();
						int num2 = 0;
						while (true)
						{
							if (num2 >= num)
							{
								result = dictionary;
								break;
							}
							if (dictionary.TryAdd(combatReader.U32(), combatReader.U16()))
							{
								num2++;
								continue;
							}
							result = null;
							break;
						}
					}
					else
					{
						result = null;
					}
				}
				else
				{
					result = null;
				}
			}
			catch (CombatDecodeException)
			{
				result = null;
			}
			return result;
		}
		return null;
	}

	static PressurePotions()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		while (true)
		{
			h9hHPqWvVFa = new PressurePotion(16842754u, 30, "小瓶HP药剂");
			int num = 11;
			while (true)
			{
				int num2 = num;
				while (true)
				{
					switch (num2)
					{
					case 1:
						return;
					case 3:
						stFHPUwMimb = Array.AsReadOnly(VUCHPZ4uHfv);
						return;
					default:
						AchHPjggGB7 = new int[41]
						{
							0, 1, 2, 3, 4, 7, 8, 9, 10, 11,
							13, 14, 15, 16, 17, 20, 21, 22, 23, 24,
							27, 28, 29, 30, 31, 32, 33, 34, 35, 36,
							37, 38, 39, 40, 41, 42, 43, 44, 45, 46,
							50
						};
						VUCHPZ4uHfv = new PressurePotion[14]
						{
							h9hHPqWvVFa,
							r3xHPvN7080,
							KvvHPB1dN2P,
							new PressurePotion(16842757u, 150, "特效HP药剂"),
							new PressurePotion(16842758u, 200, "超强HP药剂"),
							new PressurePotion(16842759u, 300, "超级HP药剂"),
							new PressurePotion(16842774u, 400, "高级HP药剂"),
							new PressurePotion(16842775u, 500, "大师HP药剂"),
							new PressurePotion(16842761u, 30, "小瓶巫医HP药剂"),
							new PressurePotion(16842762u, 60, "中瓶巫医HP药剂"),
							new PressurePotion(16842763u, 100, "大瓶巫医HP药剂"),
							new PressurePotion(16842760u, 200, "粉色棒棒糖"),
							new PressurePotion(16842765u, 0, "黄金HP药剂", FullHp: true),
							new PressurePotion(16842773u, 0, "炫彩HP药剂", FullHp: true)
						};
						goto case 3;
					case 991:
						continue;
					case 11:
						goto end_IL_0203;
					case 0:
						break;
					}
					goto end_IL_0240;
					end_IL_0203:
					break;
				}
				r3xHPvN7080 = new PressurePotion(16842755u, 60, "大瓶HP药剂");
				KvvHPB1dN2P = new PressurePotion(16842756u, 100, "特制HP药剂");
				num = 2;
				continue;
				end_IL_0240:
				break;
			}
		}
	}

	[CompilerGenerated]
	internal static void iNIHPW0Ixao(int P_0, PressurePotion P_1, int P_2, int P_3, ref CallbackScope17_0 P_4)
	{
		if (P_4.tLquct6qf5c[P_0] == long.MaxValue || P_0 == P_4.TJ2ucwrQrvj)
		{
			return;
		}
		int num = (P_1.FullHp ? P_4.K6HucCpTvgy : Math.Min(P_4.K6HucCpTvgy, P_0 + P_1.Hp * P_2));
		int num2 = num;
		if (num2 <= P_4.TJ2ucwrQrvj && num2 > P_0)
		{
			long num3 = P_4.tLquct6qf5c[P_0] + (long)P_3 * (long)P_2;
			int num4 = P_4.w17uchTZ1Ox[P_0] + P_2;
			if (num3 <= P_4.tLquct6qf5c[num2] && (num3 != P_4.tLquct6qf5c[num2] || num4 < P_4.w17uchTZ1Ox[num2]))
			{
				P_4.tLquct6qf5c[num2] = num3;
				P_4.w17uchTZ1Ox[num2] = num4;
				P_4.mQ1ucXavhg3[num2] = new DosePath(P_1, P_2, P_4.mQ1ucXavhg3[P_0]);
			}
		}
	}
}
