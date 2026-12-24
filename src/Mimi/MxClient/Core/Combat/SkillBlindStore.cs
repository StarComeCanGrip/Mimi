using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class SkillBlindStore
{
	private struct Target(uint P_0, byte P_1, uint P_2) : IEquatable<Target>
	{
		[CompilerGenerated]
		private uint jEVuVqFvvrb = P_0;

		[CompilerGenerated]
		private byte ziPuVvm03lR = P_1;

		[CompilerGenerated]
		private uint sFIuVB3fxRI = P_2;

		[SpecialName]
		[CompilerGenerated]
		public uint OMkuVFsORfp()
		{
			return jEVuVqFvvrb;
		}

		[SpecialName]
		[CompilerGenerated]
		public void vGxuV7JVNWF(uint P_0)
		{
			jEVuVqFvvrb = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte V5RuVadhNDx()
		{
			return ziPuVvm03lR;
		}

		[SpecialName]
		[CompilerGenerated]
		public void RvXuV3vOAUU(byte P_0)
		{
			ziPuVvm03lR = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint yghuVlSGLWN()
		{
			return sFIuVB3fxRI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void nJXuVIAK9XZ(uint P_0)
		{
			sFIuVB3fxRI = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Target");
			stringBuilder.Append(" { ");
			if (vCFuVeaGynu(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool vCFuVeaGynu(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(OMkuVFsORfp().ToString());
			P_0.Append(", Index = ");
			P_0.Append(V5RuVadhNDx().ToString());
			P_0.Append(", Skill = ");
			P_0.Append(yghuVlSGLWN().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Target P_0, Target P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Target P_0, Target P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<uint>.Default.GetHashCode(jEVuVqFvvrb) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(ziPuVvm03lR)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(sFIuVB3fxRI);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Target)
			{
				return Equals((Target)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Target P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(jEVuVqFvvrb, P_0.jEVuVqFvvrb) && EqualityComparer<byte>.Default.Equals(ziPuVvm03lR, P_0.ziPuVvm03lR))
			{
				return EqualityComparer<uint>.Default.Equals(sFIuVB3fxRI, P_0.sFIuVB3fxRI);
			}
			return false;
		}

		[CompilerGenerated]
		public void f3LuViTZXsY(out uint P_0, out byte P_1, out uint P_2)
		{
			P_0 = OMkuVFsORfp();
			P_1 = V5RuVadhNDx();
			P_2 = yghuVlSGLWN();
		}

		static Target()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Source(uint P_0, byte P_1, uint P_2) : IEquatable<Source>
	{
		[CompilerGenerated]
		private uint gftuV2ZYl0Z = P_0;

		[CompilerGenerated]
		private byte A9suV9lf8Zn = P_1;

		[CompilerGenerated]
		private uint k93uVkuwQq9 = P_2;

		[SpecialName]
		[CompilerGenerated]
		public uint e6GuVm2Bbdi()
		{
			return gftuV2ZYl0Z;
		}

		[SpecialName]
		[CompilerGenerated]
		public void O2yuVtsDHM7(uint P_0)
		{
			gftuV2ZYl0Z = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte iBkuVCNjTx8()
		{
			return A9suV9lf8Zn;
		}

		[SpecialName]
		[CompilerGenerated]
		public void qFTuVhXrv4q(byte P_0)
		{
			A9suV9lf8Zn = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint h2VuVRmnpYt()
		{
			return k93uVkuwQq9;
		}

		[SpecialName]
		[CompilerGenerated]
		public void yvouVQcK8gx(uint P_0)
		{
			k93uVkuwQq9 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Source");
			stringBuilder.Append(" { ");
			if (DtLuVZPYhRV(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool DtLuVZPYhRV(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(e6GuVm2Bbdi().ToString());
			P_0.Append(", Index = ");
			P_0.Append(iBkuVCNjTx8().ToString());
			P_0.Append(", Skill = ");
			P_0.Append(h2VuVRmnpYt().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Source P_0, Source P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Source P_0, Source P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<uint>.Default.GetHashCode(gftuV2ZYl0Z) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(A9suV9lf8Zn)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(k93uVkuwQq9);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Source)
			{
				return Equals((Source)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Source P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(gftuV2ZYl0Z, P_0.gftuV2ZYl0Z) && EqualityComparer<byte>.Default.Equals(A9suV9lf8Zn, P_0.A9suV9lf8Zn))
			{
				return EqualityComparer<uint>.Default.Equals(k93uVkuwQq9, P_0.k93uVkuwQq9);
			}
			return false;
		}

		[CompilerGenerated]
		public void SntuVUpg6GH(out uint P_0, out byte P_1, out uint P_2)
		{
			P_0 = e6GuVm2Bbdi();
			P_1 = iBkuVCNjTx8();
			P_2 = h2VuVRmnpYt();
		}

		static Source()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class UseCountState
	{
		internal readonly Dictionary<Source, int> WDJuVs5IY6H;

		internal HashSet<int> JfuuVTlr0sr;

		public UseCountState()
		{
			WDJuVs5IY6H = new Dictionary<Source, int>();
			JfuuVTlr0sr = new HashSet<int>();
		}

		static UseCountState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ExpirationState
	{
		internal readonly Dictionary<Source, uint> LiAuV184dyR;

		public ExpirationState()
		{
			LiAuV184dyR = new Dictionary<Source, uint>();
		}

		static ExpirationState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope16_0
	{
		public uint eUtulPTBOPl;

		static CallbackScope16_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_0
	{
		public uint muMul6pJg9b;

		public byte JqYuloBCLfS;

		static CallbackScope18_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope18_1
	{
		public KeyValuePair<Target, ExpirationState> mRNulSHg5iM;

		public CallbackScope18_0 hrtulxlDh14;

		static CallbackScope18_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope21_0
	{
		public UseCountState d7Aul509itI;

		public IReadOnlyCollection<Source> VEvulLSI2XX;

		static CallbackScope21_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope24_0
	{
		public uint Y4MulOZlfqX;

		static CallbackScope24_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel fJ4H5474ghd;

	public const uint RoundsKey = 2147483648u;

	private readonly Dictionary<Target, UseCountState> soYH5eR6gAH;

	private readonly Dictionary<Target, ExpirationState> nR3H5irZmug;

	private uint O9bH5FExMWD;

	public SkillBlindStore(CombatModel model)
	{
		fJ4H5474ghd = model;
		soYH5eR6gAH = new Dictionary<Target, UseCountState>();
		nR3H5irZmug = new Dictionary<Target, ExpirationState>();
	}

	private SpiritState? hPxH5Lf9EFn(uint P_0, byte P_1)
	{
		bool flag = P_0 == 0;
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			if (P_0 != fJ4H5474ghd.MyUin)
			{
				if (P_0 == fJ4H5474ghd.RivalUin)
				{
					return BattleState.Find(fJ4H5474ghd.RivalSpirits, P_1);
				}
				return null;
			}
			return BattleState.Find(fJ4H5474ghd.MySpirits, P_1);
		}
		return null;
	}

	public static int Remaining(SpiritState spirit, uint skillId)
	{
		return spirit.BlindUsesBySkill.GetValueOrDefault(skillId);
	}

	public static int RemainingRounds(SpiritState spirit, uint skillId)
	{
		return spirit.BlindUsesBySkill.GetValueOrDefault(skillId | 0x80000000u);
	}

	public void Reset()
	{
		soYH5eR6gAH.Clear();
		nR3H5irZmug.Clear();
		O9bH5FExMWD = 0u;
		foreach (SpiritState item in fJ4H5474ghd.MySpirits.Concat(fJ4H5474ghd.RivalSpirits))
		{
			item.BlindUsesBySkill.Clear();
		}
	}

	public IReadOnlyList<SkillBlindChangedEvent> Apply(uint round, int order, uint sourceUin, byte sourceIndex, uint sourceSkill, uint targetUin, byte targetIndex, uint skillId, int uses, bool replaceSource = false)
	{
		List<SkillBlindChangedEvent> list = new List<SkillBlindChangedEvent>();
		if (uses > 0 && skillId != 0 && sourceSkill != 0)
		{
			SpiritState spiritState = hPxH5Lf9EFn(targetUin, targetIndex);
			if (spiritState != null && spiritState.Id != 0)
			{
				spiritState = hPxH5Lf9EFn(sourceUin, sourceIndex);
				if (spiritState != null && spiritState.Id != 0)
				{
					Source source = new Source(sourceUin, sourceIndex, sourceSkill);
					Target target = new Target(targetUin, targetIndex, skillId);
					if (replaceSource)
					{
						KeyValuePair<Target, UseCountState>[] array = soYH5eR6gAH.ToArray();
						for (int i = 0; i < array.Length; i++)
						{
							KeyValuePair<Target, UseCountState> keyValuePair = array[i];
							if (!(keyValuePair.Key == target) && keyValuePair.Value.WDJuVs5IY6H.ContainsKey(source))
							{
								HleH5JttrUQ(keyValuePair.Value, new Source[1] { source });
								PM1H5diBgrd(keyValuePair.Key, keyValuePair.Value, round, order, list);
							}
						}
					}
					if (!soYH5eR6gAH.TryGetValue(target, out var value))
					{
						UseCountState useCountState = (soYH5eR6gAH[target] = new UseCountState());
						value = useCountState;
					}
					int value2;
					bool flag = value.WDJuVs5IY6H.TryGetValue(source, out value2);
					HashSet<int> jfuuVTlr0sr = value.JfuuVTlr0sr;
					value.WDJuVs5IY6H[source] = uses;
					if (jfuuVTlr0sr.Count != 0 && (!flag || value.WDJuVs5IY6H.Count != 1))
					{
						if (!flag)
						{
							HashSet<int> hashSet = new HashSet<int> { uses };
							int num = F6tH58jQ5DP(value);
							foreach (int item in jfuuVTlr0sr)
							{
								if (item != 0)
								{
									hashSet.Add(item);
									hashSet.Add((int)Math.Min(num, (long)item + (long)uses));
								}
							}
							value.JfuuVTlr0sr = hashSet;
						}
						else
						{
							int num2 = F6tH58jQ5DP(value);
							HashSet<int> hashSet2 = new HashSet<int> { uses };
							foreach (int item2 in jfuuVTlr0sr)
							{
								if (item2 > 0)
								{
									hashSet2.Add(Math.Min(item2, num2));
								}
								int p_ = (int)Math.Min(num2, (long)Math.Max(0, item2 - value2) + (long)uses);
								int p_2 = (int)Math.Min(num2, (long)item2 + (long)uses);
								ybFH5O4D0vZ(hashSet2, p_, p_2);
							}
							value.JfuuVTlr0sr = hashSet2;
						}
					}
					else
					{
						value.JfuuVTlr0sr = new HashSet<int> { uses };
					}
					PM1H5diBgrd(target, value, round, order, list);
					return list;
				}
			}
		}
		return list;
	}

	public IReadOnlyList<SkillBlindChangedEvent> ApplyRounds(uint round, int order, uint sourceUin, byte sourceIndex, uint sourceSkill, uint targetUin, byte targetIndex, uint skillId, int rounds)
	{
		List<SkillBlindChangedEvent> list = new List<SkillBlindChangedEvent>();
		if (rounds > 0 && skillId != 0 && sourceSkill != 0)
		{
			SpiritState spiritState = hPxH5Lf9EFn(targetUin, targetIndex);
			if (spiritState != null && spiritState.Id != 0)
			{
				spiritState = hPxH5Lf9EFn(sourceUin, sourceIndex);
				if (spiritState != null && spiritState.Id != 0)
				{
					Source key = new Source(sourceUin, sourceIndex, sourceSkill);
					Target target = new Target(targetUin, targetIndex, skillId);
					if (!nR3H5irZmug.TryGetValue(target, out var value))
					{
						ExpirationState expirationState = (nR3H5irZmug[target] = new ExpirationState());
						value = expirationState;
					}
					uint num = round + (uint)rounds;
					if (value.LiAuV184dyR.TryGetValue(key, out var value2) && value2 > num)
					{
						num = value2;
					}
					value.LiAuV184dyR[key] = num;
					rCFH5Y40nBC(target, value, round, order, list);
					return list;
				}
			}
		}
		return list;
	}

	public IReadOnlyList<SkillBlindChangedEvent> AdvanceRound(uint round)
	{
		CallbackScope16_0 CS_0024_003C_003E8__locals5 = new CallbackScope16_0();
		CS_0024_003C_003E8__locals5.eUtulPTBOPl = round;
		List<SkillBlindChangedEvent> list = new List<SkillBlindChangedEvent>();
		if (CS_0024_003C_003E8__locals5.eUtulPTBOPl <= O9bH5FExMWD)
		{
			return list;
		}
		O9bH5FExMWD = CS_0024_003C_003E8__locals5.eUtulPTBOPl;
		KeyValuePair<Target, ExpirationState>[] array = nR3H5irZmug.ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			KeyValuePair<Target, ExpirationState> keyValuePair = array[i];
			ExpirationState value = keyValuePair.Value;
			Source[] array2 = value.LiAuV184dyR.Where(delegate(KeyValuePair<Source, uint> p)
			{
				KeyValuePair<Source, uint> keyValuePair2 = p;
				return keyValuePair2.Value <= CS_0024_003C_003E8__locals5.eUtulPTBOPl;
			}).Select(delegate(KeyValuePair<Source, uint> p)
			{
				KeyValuePair<Source, uint> keyValuePair2 = p;
				return keyValuePair2.Key;
			}).ToArray();
			foreach (Source key in array2)
			{
				value.LiAuV184dyR.Remove(key);
			}
			rCFH5Y40nBC(keyValuePair.Key, value, CS_0024_003C_003E8__locals5.eUtulPTBOPl, 0, list);
		}
		return list;
	}

	public IReadOnlyList<SkillBlindChangedEvent> Consume(uint round, int order, uint ownerUin, byte index, uint skillId)
	{
		List<SkillBlindChangedEvent> list = new List<SkillBlindChangedEvent>();
		Target target = new Target(ownerUin, index, skillId);
		if (!soYH5eR6gAH.TryGetValue(target, out var value))
		{
			return list;
		}
		value.JfuuVTlr0sr = value.JfuuVTlr0sr.Select((int n) => Math.Max(0, n - 1)).ToHashSet();
		PM1H5diBgrd(target, value, round, order, list);
		return list;
	}

	public IReadOnlyList<SkillBlindChangedEvent> OnSwitch(uint round, int order, uint ownerUin, byte oldIndex, byte newIndex)
	{
		CallbackScope18_0 callbackScope18_ = new CallbackScope18_0();
		callbackScope18_.muMul6pJg9b = ownerUin;
		callbackScope18_.JqYuloBCLfS = oldIndex;
		List<SkillBlindChangedEvent> list = new List<SkillBlindChangedEvent>();
		if (callbackScope18_.JqYuloBCLfS != newIndex)
		{
			SpiritState spiritState = hPxH5Lf9EFn(callbackScope18_.muMul6pJg9b, callbackScope18_.JqYuloBCLfS);
			if (spiritState != null && spiritState.Id != 0)
			{
				spiritState = hPxH5Lf9EFn(callbackScope18_.muMul6pJg9b, newIndex);
				if (spiritState != null && spiritState.Id != 0)
				{
					KeyValuePair<Target, ExpirationState>[] array = nR3H5irZmug.ToArray();
					for (int i = 0; i < array.Length; i++)
					{
						CallbackScope18_1 CS_0024_003C_003E8__locals10 = new CallbackScope18_1();
						CS_0024_003C_003E8__locals10.hrtulxlDh14 = callbackScope18_;
						CS_0024_003C_003E8__locals10.mRNulSHg5iM = array[i];
						ExpirationState value = CS_0024_003C_003E8__locals10.mRNulSHg5iM.Value;
						Source[] array2 = value.LiAuV184dyR.Keys.Where((Source source) => (source.e6GuVm2Bbdi() == CS_0024_003C_003E8__locals10.hrtulxlDh14.muMul6pJg9b && source.iBkuVCNjTx8() == CS_0024_003C_003E8__locals10.hrtulxlDh14.JqYuloBCLfS) || (CS_0024_003C_003E8__locals10.mRNulSHg5iM.Key.OMkuVFsORfp() == CS_0024_003C_003E8__locals10.hrtulxlDh14.muMul6pJg9b && CS_0024_003C_003E8__locals10.mRNulSHg5iM.Key.V5RuVadhNDx() == CS_0024_003C_003E8__locals10.hrtulxlDh14.JqYuloBCLfS)).ToArray();
						if (array2.Length != 0)
						{
							Source[] array3 = array2;
							Source[] array4 = array3;
							foreach (Source key in array4)
							{
								value.LiAuV184dyR.Remove(key);
							}
							rCFH5Y40nBC(CS_0024_003C_003E8__locals10.mRNulSHg5iM.Key, value, round, order, list);
						}
					}
					return list;
				}
			}
		}
		return list;
	}

	private static int F6tH58jQ5DP(UseCountState P_0)
	{
		return (int)Math.Min(2147483647L, ((IEnumerable<int>)P_0.WDJuVs5IY6H.Values).Sum((Func<int, long>)((int g) => g)));
	}

	private static void ybFH5O4D0vZ(HashSet<int> P_0, int P_1, int P_2)
	{
		for (int i = P_1; i <= P_2; i++)
		{
			P_0.Add(i);
			if (i == int.MaxValue)
			{
				break;
			}
		}
	}

	private static HashSet<int> msjH5D29MHp(UseCountState P_0, IReadOnlyCollection<Source> P_1)
	{
		CallbackScope21_0 CS_0024_003C_003E8__locals10 = new CallbackScope21_0();
		CS_0024_003C_003E8__locals10.d7Aul509itI = P_0;
		CS_0024_003C_003E8__locals10.VEvulLSI2XX = P_1;
		if (CS_0024_003C_003E8__locals10.d7Aul509itI.WDJuVs5IY6H.Keys.All(((IEnumerable<Source>)CS_0024_003C_003E8__locals10.VEvulLSI2XX).Contains<Source>))
		{
			return new HashSet<int> { 0 };
		}
		int num = (int)Math.Min(2147483647L, CS_0024_003C_003E8__locals10.VEvulLSI2XX.Where(CS_0024_003C_003E8__locals10.d7Aul509itI.WDJuVs5IY6H.ContainsKey).Sum((Func<Source, long>)((Source source) => CS_0024_003C_003E8__locals10.d7Aul509itI.WDJuVs5IY6H[source])));
		int val = (int)Math.Min(2147483647L, CS_0024_003C_003E8__locals10.d7Aul509itI.WDJuVs5IY6H.Where((KeyValuePair<Source, int> p) => !CS_0024_003C_003E8__locals10.VEvulLSI2XX.Contains(p.Key)).Sum((Func<KeyValuePair<Source, int>, long>)((KeyValuePair<Source, int> p) => p.Value)));
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int item in CS_0024_003C_003E8__locals10.d7Aul509itI.JfuuVTlr0sr)
		{
			ybFH5O4D0vZ(hashSet, Math.Max(0, item - num), Math.Min(item, val));
		}
		return hashSet;
	}

	private static void HleH5JttrUQ(UseCountState P_0, IReadOnlyCollection<Source> P_1)
	{
		HashSet<int> jfuuVTlr0sr = msjH5D29MHp(P_0, P_1);
		foreach (Source item in P_1)
		{
			P_0.WDJuVs5IY6H.Remove(item);
		}
		P_0.JfuuVTlr0sr = jfuuVTlr0sr;
	}

	private void PM1H5diBgrd(Target P_0, UseCountState P_1, uint P_2, int P_3, List<SkillBlindChangedEvent> P_4)
	{
		SpiritState spiritState = hPxH5Lf9EFn(P_0.OMkuVFsORfp(), P_0.V5RuVadhNDx());
		if (spiritState != null)
		{
			int num = ((P_1.JfuuVTlr0sr.Count == 1) ? P_1.JfuuVTlr0sr.First() : (-1));
			if (num != 0 && P_1.JfuuVTlr0sr.Count != 0)
			{
				spiritState.BlindUsesBySkill[P_0.yghuVlSGLWN()] = num;
			}
			else
			{
				spiritState.BlindUsesBySkill.Remove(P_0.yghuVlSGLWN());
				soYH5eR6gAH.Remove(P_0);
				num = 0;
			}
			P_4.Add(new SkillBlindChangedEvent(P_2, P_3, P_0.OMkuVFsORfp(), P_0.V5RuVadhNDx(), P_0.yghuVlSGLWN(), num));
		}
		else
		{
			soYH5eR6gAH.Remove(P_0);
		}
	}

	private void rCFH5Y40nBC(Target P_0, ExpirationState P_1, uint P_2, int P_3, List<SkillBlindChangedEvent> P_4)
	{
		CallbackScope24_0 CS_0024_003C_003E8__locals3 = new CallbackScope24_0();
		CS_0024_003C_003E8__locals3.Y4MulOZlfqX = P_2;
		SpiritState spiritState = hPxH5Lf9EFn(P_0.OMkuVFsORfp(), P_0.V5RuVadhNDx());
		if (spiritState == null)
		{
			nR3H5irZmug.Remove(P_0);
			return;
		}
		int num;
		if (P_1.LiAuV184dyR.Count != 0)
		{
			num = (int)P_1.LiAuV184dyR.Values.Max((uint end) => Math.Max(0L, (long)end - (long)CS_0024_003C_003E8__locals3.Y4MulOZlfqX));
			if (num > 0)
			{
				spiritState.BlindUsesBySkill[P_0.yghuVlSGLWN() | 0x80000000u] = num;
				goto IL_00f3;
			}
		}
		spiritState.BlindUsesBySkill.Remove(P_0.yghuVlSGLWN() | 0x80000000u);
		nR3H5irZmug.Remove(P_0);
		num = 0;
		goto IL_00f3;
		IL_00f3:
		P_4.Add(new SkillBlindChangedEvent(CS_0024_003C_003E8__locals3.Y4MulOZlfqX, P_3, P_0.OMkuVFsORfp(), P_0.V5RuVadhNDx(), P_0.yghuVlSGLWN(), num, SkillBlindKind.Rounds));
	}

	static SkillBlindStore()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
