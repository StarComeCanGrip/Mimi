using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class PandoraMechanics
{
	private struct PandoraCounterObservation
	{
		public uint LVyu0Y5GgZI;

		public int uGEu04P6YYW;

		public int wxju0eFUNWl;
	}

	private struct ShadowCost(int P_0, int P_1, int P_2, int P_3, int P_4, int P_5) : IEquatable<ShadowCost>
	{
		[CompilerGenerated]
		private int kSKu0Xrq93p = P_0;

		[CompilerGenerated]
		private int ziFu0RJeAYO = P_1;

		[CompilerGenerated]
		private int zAau0QAL0G9 = P_2;

		[CompilerGenerated]
		private int Ceou0N7SAAu = P_3;

		[CompilerGenerated]
		private int As8u02NvOTC = P_4;

		[CompilerGenerated]
		private int xAMu09vh7b4 = P_5;

		[SpecialName]
		[CompilerGenerated]
		public int TV4u0n2bnhJ()
		{
			return kSKu0Xrq93p;
		}

		[SpecialName]
		[CompilerGenerated]
		public void iWwu0aAJ4bF(int P_0)
		{
			kSKu0Xrq93p = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int cxxu0VLhxY9()
		{
			return ziFu0RJeAYO;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Xj6u0lLCed7(int P_0)
		{
			ziFu0RJeAYO = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int G1qu0Wb61hH()
		{
			return zAau0QAL0G9;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xQvu0q7owe7(int P_0)
		{
			zAau0QAL0G9 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int B5Hu0BWDMgS()
		{
			return Ceou0N7SAAu;
		}

		[SpecialName]
		[CompilerGenerated]
		public void MObu0jYJhHv(int P_0)
		{
			Ceou0N7SAAu = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int yTQu0UVXfrC()
		{
			return As8u02NvOTC;
		}

		[SpecialName]
		[CompilerGenerated]
		public void obhu0maXvOj(int P_0)
		{
			As8u02NvOTC = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int vt5u0wEAg4T()
		{
			return xAMu09vh7b4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void sjPu0C1WPWE(int P_0)
		{
			xAMu09vh7b4 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ShadowCost");
			stringBuilder.Append(" { ");
			if (EDTu0FNFhFo(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool EDTu0FNFhFo(StringBuilder P_0)
		{
			P_0.Append("Side = ");
			P_0.Append(TV4u0n2bnhJ().ToString());
			P_0.Append(", Index = ");
			P_0.Append(cxxu0VLhxY9().ToString());
			P_0.Append(", OwnerIndex = ");
			P_0.Append(G1qu0Wb61hH().ToString());
			P_0.Append(", Before = ");
			P_0.Append(B5Hu0BWDMgS().ToString());
			P_0.Append(", After = ");
			P_0.Append(yTQu0UVXfrC().ToString());
			P_0.Append(", Maximum = ");
			P_0.Append(vt5u0wEAg4T().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(ShadowCost P_0, ShadowCost P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(ShadowCost P_0, ShadowCost P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<int>.Default.GetHashCode(kSKu0Xrq93p) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(ziFu0RJeAYO)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(zAau0QAL0G9)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Ceou0N7SAAu)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(As8u02NvOTC)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(xAMu09vh7b4);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is ShadowCost)
			{
				return Equals((ShadowCost)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(ShadowCost P_0)
		{
			if (EqualityComparer<int>.Default.Equals(kSKu0Xrq93p, P_0.kSKu0Xrq93p) && EqualityComparer<int>.Default.Equals(ziFu0RJeAYO, P_0.ziFu0RJeAYO) && EqualityComparer<int>.Default.Equals(zAau0QAL0G9, P_0.zAau0QAL0G9) && EqualityComparer<int>.Default.Equals(Ceou0N7SAAu, P_0.Ceou0N7SAAu) && EqualityComparer<int>.Default.Equals(As8u02NvOTC, P_0.As8u02NvOTC))
			{
				return EqualityComparer<int>.Default.Equals(xAMu09vh7b4, P_0.xAMu09vh7b4);
			}
			return false;
		}

		[CompilerGenerated]
		public void YXAu07ClgWb(out int P_0, out int P_1, out int P_2, out int P_3, out int P_4, out int P_5)
		{
			P_0 = TV4u0n2bnhJ();
			P_1 = cxxu0VLhxY9();
			P_2 = G1qu0Wb61hH();
			P_3 = B5Hu0BWDMgS();
			P_4 = yTQu0UVXfrC();
			P_5 = vt5u0wEAg4T();
		}

		static ShadowCost()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class PandoraSettlementFlags
	{
		public bool K0eu0pRX3OI;

		public bool fV9u0sTAxws;

		public bool sjsu0Tw4s5i;

		public bool yFxu0AlTrj2;

		public bool mvIu010cYvn;

		public bool IZwu0f3mSWp;

		public bool cBju0zGhRdC;

		public PandoraCounterObservation CbeuEb7bUKk;

		public PandoraCounterObservation LW1uEyyoGVZ;

		public readonly bool[] dC3uEgkSJDg;

		public readonly bool[] C4ouEHomdLn;

		public uint FirstCastAccountId;

		public List<ushort[]>? FirstCastHpSnapshots;

		public readonly int[] hSiuEuxgrds;

		public readonly int[] TDSuEK9hKU2;

		public readonly int[,] PQWuEPl32Tc;

		public readonly HashSet<ShadowCost> lPJuEGD5d88;

		public PandoraSettlementFlags()
		{
			dC3uEgkSJDg = new bool[2];
			C4ouEHomdLn = new bool[2];
			hSiuEuxgrds = new int[2];
			TDSuEK9hKU2 = new int[2];
			PQWuEPl32Tc = new int[2, 7];
			lPJuEGD5d88 = new HashSet<ShadowCost>();
		}

		static PandoraSettlementFlags()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope33_0
	{
		public uint CpxuEL7qxXB;

		static CallbackScope33_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope40_0
	{
		public AttackResInfo J5XuEJtOXuj;

		public BattleState WGZuEdSBWxs;

		public SpiritState VUBuEYHC0Mc;

		static CallbackScope40_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope40_1
	{
		public int UsYuEe3QjS4;

		public CallbackScope40_0 UctuEiW7VLQ;

		internal bool tI5uE40S1D4(SpiritState? mate)
		{
			CallbackScope40_2 CS_0024_003C_003E8__locals10 = new CallbackScope40_2();
			CS_0024_003C_003E8__locals10.QQguEnCTCwo = this;
			CS_0024_003C_003E8__locals10.JhUuE7OFMmc = mate;
			if (CS_0024_003C_003E8__locals10.JhUuE7OFMmc != null && CS_0024_003C_003E8__locals10.JhUuE7OFMmc.Hp > 0 && CS_0024_003C_003E8__locals10.JhUuE7OFMmc.MaxHp > 0 && CS_0024_003C_003E8__locals10.JhUuE7OFMmc.Hp * 2 <= CS_0024_003C_003E8__locals10.JhUuE7OFMmc.MaxHp)
			{
				return UctuEiW7VLQ.J5XuEJtOXuj.AttackAffects.Count(delegate(AttackAffect f)
				{
					if (f.Id == npIHHVk0l9J(CS_0024_003C_003E8__locals10.QQguEnCTCwo.UctuEiW7VLQ.WGZuEdSBWxs, CS_0024_003C_003E8__locals10.QQguEnCTCwo.UsYuEe3QjS4) && f.Index == CS_0024_003C_003E8__locals10.JhUuE7OFMmc.Index && !f.IsPp)
					{
						HpVar hpVar = f.HpVar;
						if ((object)hpVar != null && hpVar.HitTimes == 0 && hpVar.HpV == 0 && hpVar.HpLeft == 0 && !f.HasAllHp && f.ProVars == new SpiritProps(0, 0, 0, 0, -1, 0, 0, 0) && f.BuffVars.Count == 0)
						{
							return f.ImmunityVars.Count == 0;
						}
					}
					return false;
				}) == 1;
			}
			return false;
		}

		static CallbackScope40_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope40_2
	{
		public SpiritState JhUuE7OFMmc;

		public CallbackScope40_1 QQguEnCTCwo;

		static CallbackScope40_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private readonly PandoraCounterObservation[,] stUHHmR6ogY;

	private readonly PandoraCounterObservation[,] vXMHHt3HqXb;

	private readonly bool[] t1iHHwhfpd1;

	private readonly int[] U6GHHCBVpou;

	private readonly int[] zCXHHhFNNDR;

	private readonly int[] KdqHHXdpqA4;

	private bool _isSettlementActive;

	private bool _hasSeenTeamHpSnapshot;

	private SpiritState? wHQHHNVE3Bd;

	private uint OohHH2qFgZO;

	private readonly Dictionary<string, PandoraSettlementFlags> NOYHH9uMgKF;

	private readonly Dictionary<uint, string> mZgHHkMaY9U;

	private readonly Dictionary<(string, uint, int, int), int> MoFHHpVoUZ3;

	private readonly HashSet<(string, uint, int, int, int)> GpJHHswmvV2;

	private readonly Dictionary<(uint, int), uint> cAhHHTZjBic;

	private readonly HashSet<(uint, int)> bU2HHAJPcqE;

	private PandoraSettlementFlags? _currentSettlement;

	private string _currentActionKey;

	public void Reset()
	{
		Array.Clear(stUHHmR6ogY);
		Array.Clear(vXMHHt3HqXb);
		Array.Clear(KdqHHXdpqA4);
		_isSettlementActive = false;
		wHQHHNVE3Bd = null;
		OohHH2qFgZO = 0u;
		NOYHH9uMgKF.Clear();
		mZgHHkMaY9U.Clear();
		MoFHHpVoUZ3.Clear();
		GpJHHswmvV2.Clear();
		cAhHHTZjBic.Clear();
		bU2HHAJPcqE.Clear();
		_currentSettlement = null;
		_currentActionKey = "";
	}

	internal static bool rrNHH7Kgl8D(SpiritState? P_0, bool P_1)
	{
		if (P_0 != null && P_0.Id == 3407)
		{
			if (BloodRules.HasAwakenedTalent(P_0, 127))
			{
				return true;
			}
			if (!P_1)
			{
				return P_0.TalentId == 0;
			}
			return false;
		}
		return false;
	}

	private static bool mTcHHn6Ta27(uint P_0, Func<uint, bool>? P_1)
	{
		if (P_0 - 3912 > 2)
		{
			return P_1?.Invoke(P_0) ?? false;
		}
		return true;
	}

	private static void TlsHHaOxOgS(SpiritState P_0)
	{
		P_0.Demon = Math.Min(4, P_0.Demon + 1);
	}

	private static List<SpiritState> TQ2HH3RgjRJ(BattleState P_0, int P_1)
	{
		if (P_1 != 0)
		{
			return P_0.RivalSpirits;
		}
		return P_0.MySpirits;
	}

	private static uint npIHHVk0l9J(BattleState P_0, int P_1)
	{
		if (P_1 != 0)
		{
			return P_0.RivalUin;
		}
		return P_0.MyUin;
	}

	private static int HaSHHlcbcT3(BattleState P_0, uint P_1)
	{
		if (P_1 != P_0.MyUin)
		{
			if (P_1 != P_0.RivalUin)
			{
				return -1;
			}
			return 1;
		}
		return 0;
	}

	private bool fXKHHIwoRtp(uint P_0)
	{
		CallbackScope33_0 CS_0024_003C_003E8__locals5 = new CallbackScope33_0();
		CS_0024_003C_003E8__locals5.CpxuEL7qxXB = P_0;
		_isSettlementActive = false;
		_currentSettlement = null;
		wHQHHNVE3Bd = null;
		if (CS_0024_003C_003E8__locals5.CpxuEL7qxXB < OohHH2qFgZO)
		{
			return false;
		}
		if (CS_0024_003C_003E8__locals5.CpxuEL7qxXB > OohHH2qFgZO)
		{
			OohHH2qFgZO = CS_0024_003C_003E8__locals5.CpxuEL7qxXB;
			NOYHH9uMgKF.Clear();
			mZgHHkMaY9U.Clear();
			GpJHHswmvV2.Clear();
			MoFHHpVoUZ3.Clear();
			(uint, int)[] array = cAhHHTZjBic.Where(delegate(KeyValuePair<(uint, int), uint> p)
			{
				KeyValuePair<(uint, int), uint> keyValuePair = p;
				return keyValuePair.Value < CS_0024_003C_003E8__locals5.CpxuEL7qxXB;
			}).Select(delegate(KeyValuePair<(uint, int), uint> p)
			{
				KeyValuePair<(uint, int), uint> keyValuePair = p;
				return keyValuePair.Key;
			}).ToArray();
			foreach ((uint, int) key in array)
			{
				cAhHHTZjBic.Remove(key);
			}
		}
		return true;
	}

	public void BeginFrame(uint round)
	{
		fXKHHIwoRtp(round);
		MoFHHpVoUZ3.Clear();
	}

	private bool u1xHHWChkjK(uint P_0, int P_1)
	{
		if (cAhHHTZjBic.TryGetValue((P_0, P_1), out var value))
		{
			return value >= OohHH2qFgZO;
		}
		return false;
	}

	private void ixDHHq6qQxw(BattleState P_0, PandoraSettlementFlags P_1, int P_2)
	{
		if (!P_1.C4ouEHomdLn[P_2])
		{
			return;
		}
		P_1.dC3uEgkSJDg[P_2] = (t1iHHwhfpd1[P_2] = true);
		foreach (ShadowCost item in P_1.lPJuEGD5d88)
		{
			if (item.TV4u0n2bnhJ() == P_2 && item.G1qu0Wb61hH() == P_1.hSiuEuxgrds[P_2])
			{
				SpiritState spiritState = BattleState.Find(TQ2HH3RgjRJ(P_0, P_2), item.cxxu0VLhxY9());
				if (spiritState != null)
				{
					spiritState.PandoraShadow = true;
				}
			}
		}
	}

	private PandoraSettlementFlags nfDHHvEAOkJ(BattleState P_0, string P_1, bool P_2)
	{
		if (!NOYHH9uMgKF.TryGetValue(P_1, out var value))
		{
			value = new PandoraSettlementFlags
			{
				K0eu0pRX3OI = P_2
			};
			for (int i = 0; i < 2; i++)
			{
				value.hSiuEuxgrds[i] = KdqHHXdpqA4[i];
				value.C4ouEHomdLn[i] = BattleState.Find(TQ2HH3RgjRJ(P_0, i), KdqHHXdpqA4[i])?.PandoraShadowUnlocked ?? false;
				foreach (SpiritState item in TQ2HH3RgjRJ(P_0, i))
				{
					if (!item.Died)
					{
						int index = item.Index;
						if (index >= 1 && index <= 6)
						{
							value.TDSuEK9hKU2[i] |= 1 << item.Index;
						}
					}
				}
			}
			NOYHH9uMgKF.Add(P_1, value);
		}
		_currentActionKey = P_1;
		_currentSettlement = value;
		_isSettlementActive = true;
		wHQHHNVE3Bd = null;
		_hasSeenTeamHpSnapshot = false;
		bU2HHAJPcqE.Clear();
		Array.Copy(value.hSiuEuxgrds, U6GHHCBVpou, 2);
		Array.Copy(value.TDSuEK9hKU2, zCXHHhFNNDR, 2);
		Array.Copy(value.dC3uEgkSJDg, t1iHHwhfpd1, 2);
		return value;
	}

	public void BeforeBuff(BattleState state, BuffAffect buff, uint round)
	{
		if (fXKHHIwoRtp(round))
		{
			nfDHHvEAOkJ(state, $"buff/{buff.Id}/{buff.Index}/{buff.BuffId}/{buff.IsRemove}", P_2: false);
		}
	}

	public void Switched(BattleState state, uint uid, int from, int to, bool explicitChange = false)
	{
		int num = HaSHHlcbcT3(state, uid);
		bool flag = num < 0;
		if (!flag)
		{
			bool flag2 = ((to < 1 || to > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		int num2 = ((KdqHHXdpqA4[num] <= 0) ? from : KdqHHXdpqA4[num]);
		int num3 = num2;
		if (explicitChange && num3 != to)
		{
			cAhHHTZjBic[(uid, num3)] = Math.Max(OohHH2qFgZO, state.Round) + 1;
		}
		cAhHHTZjBic.Remove((uid, to));
		if (num3 != to)
		{
			List<SpiritState> list = TQ2HH3RgjRJ(state, num);
			SpiritState spiritState = BattleState.Find(list, to);
			if (spiritState == null || spiritState.Id == 0)
			{
				return;
			}
			KdqHHXdpqA4[num] = to;
			if (num3 >= 1 && num3 <= 6)
			{
				stUHHmR6ogY[num, num3] = default(PandoraCounterObservation);
				vXMHHt3HqXb[num, num3] = default(PandoraCounterObservation);
			}
			if (spiritState.Died || !spiritState.Stages.Any((int x) => x < 0))
			{
				return;
			}
			bool flag3 = false;
			foreach (SpiritState item in list)
			{
				if (!item.Died && rrNHH7Kgl8D(item, num == 0) && Math.Abs(item.Index - to) == 1)
				{
					TlsHHaOxOgS(item);
					flag3 = true;
				}
			}
			if (!flag3)
			{
				return;
			}
			for (int num4 = 0; num4 < spiritState.Stages.Length; num4++)
			{
				if (spiritState.Stages[num4] < 0)
				{
					spiritState.Stages[num4] = 0;
				}
			}
		}
		else
		{
			KdqHHXdpqA4[num] = to;
		}
	}

	public void BeforeAttack(BattleState state, AttackResInfo attack, uint round, bool activeSkill, Func<uint, bool>? power, int mineActive, int rivalActive, Func<AttackResInfo, int, bool>? isFollowup = null, int order = 0)
	{
		CallbackScope40_0 CS_0024_003C_003E8__locals81 = new CallbackScope40_0();
		CS_0024_003C_003E8__locals81.J5XuEJtOXuj = attack;
		CS_0024_003C_003E8__locals81.WGZuEdSBWxs = state;
		if (!fXKHHIwoRtp(round))
		{
			return;
		}
		string text = $"attack/{CS_0024_003C_003E8__locals81.J5XuEJtOXuj.OffenseId}/{CS_0024_003C_003E8__locals81.J5XuEJtOXuj.OffenseIndex}/{CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillType}/{CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillId}/{CS_0024_003C_003E8__locals81.J5XuEJtOXuj.DefenseId}/{CS_0024_003C_003E8__locals81.J5XuEJtOXuj.DefenseIndex}";
		if (KdqHHXdpqA4[0] == 0)
		{
			KdqHHXdpqA4[0] = CS_0024_003C_003E8__locals81.WGZuEdSBWxs.MyActiveIndex;
		}
		if (KdqHHXdpqA4[1] == 0)
		{
			KdqHHXdpqA4[1] = CS_0024_003C_003E8__locals81.WGZuEdSBWxs.RivalActiveIndex;
		}
		byte skillType;
		if (!NOYHH9uMgKF.ContainsKey(text))
		{
			skillType = CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillType;
			if (skillType >= 1 && skillType <= 4)
			{
				if (!u1xHHWChkjK(CS_0024_003C_003E8__locals81.WGZuEdSBWxs.MyUin, mineActive) || (CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillType == 2 && CS_0024_003C_003E8__locals81.J5XuEJtOXuj.OffenseId == CS_0024_003C_003E8__locals81.WGZuEdSBWxs.MyUin))
				{
					Switched(CS_0024_003C_003E8__locals81.WGZuEdSBWxs, CS_0024_003C_003E8__locals81.WGZuEdSBWxs.MyUin, KdqHHXdpqA4[0], mineActive);
				}
				if (!u1xHHWChkjK(CS_0024_003C_003E8__locals81.WGZuEdSBWxs.RivalUin, rivalActive) || (CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillType == 2 && CS_0024_003C_003E8__locals81.J5XuEJtOXuj.OffenseId == CS_0024_003C_003E8__locals81.WGZuEdSBWxs.RivalUin))
				{
					Switched(CS_0024_003C_003E8__locals81.WGZuEdSBWxs, CS_0024_003C_003E8__locals81.WGZuEdSBWxs.RivalUin, KdqHHXdpqA4[1], rivalActive);
				}
			}
		}
		skillType = CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillType;
		bool flag = skillType >= 1 && skillType <= 4 && (CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillType == 2 || !u1xHHWChkjK(CS_0024_003C_003E8__locals81.J5XuEJtOXuj.OffenseId, CS_0024_003C_003E8__locals81.J5XuEJtOXuj.OffenseIndex));
		if (flag && !mZgHHkMaY9U.ContainsKey(CS_0024_003C_003E8__locals81.J5XuEJtOXuj.OffenseId))
		{
			mZgHHkMaY9U[CS_0024_003C_003E8__locals81.J5XuEJtOXuj.OffenseId] = text;
		}
		bool p_ = flag && CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillType == 1 && CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillId != 0 && mZgHHkMaY9U.GetValueOrDefault(CS_0024_003C_003E8__locals81.J5XuEJtOXuj.OffenseId) == text;
		PandoraSettlementFlags pandoraSettlementFlags = nfDHHvEAOkJ(CS_0024_003C_003E8__locals81.WGZuEdSBWxs, text, p_);
		p_ = pandoraSettlementFlags.K0eu0pRX3OI;
		CallbackScope40_1 callbackScope40_ = new CallbackScope40_1();
		callbackScope40_.UctuEiW7VLQ = CS_0024_003C_003E8__locals81;
		callbackScope40_.UsYuEe3QjS4 = 0;
		bool pandoraShadow;
		while (callbackScope40_.UsYuEe3QjS4 < 2)
		{
			List<SpiritState> list = TQ2HH3RgjRJ(callbackScope40_.UctuEiW7VLQ.WGZuEdSBWxs, callbackScope40_.UsYuEe3QjS4);
			SpiritState spiritState = BattleState.Find(list, U6GHHCBVpou[callbackScope40_.UsYuEe3QjS4]);
			if (rrNHH7Kgl8D(spiritState, callbackScope40_.UsYuEe3QjS4 == 0) && !spiritState.Died)
			{
				if (callbackScope40_.UctuEiW7VLQ.J5XuEJtOXuj.DefenseId == npIHHVk0l9J(callbackScope40_.UctuEiW7VLQ.WGZuEdSBWxs, callbackScope40_.UsYuEe3QjS4) && callbackScope40_.UctuEiW7VLQ.J5XuEJtOXuj.DefenseIndex == spiritState.Index && callbackScope40_.UctuEiW7VLQ.J5XuEJtOXuj.OffenseId == npIHHVk0l9J(callbackScope40_.UctuEiW7VLQ.WGZuEdSBWxs, 1 - callbackScope40_.UsYuEe3QjS4) && mTcHHn6Ta27(callbackScope40_.UctuEiW7VLQ.J5XuEJtOXuj.SkillId, power) && callbackScope40_.UctuEiW7VLQ.J5XuEJtOXuj.IsHurt && IgUHHZo3SCT(callbackScope40_.UctuEiW7VLQ.J5XuEJtOXuj, npIHHVk0l9J(callbackScope40_.UctuEiW7VLQ.WGZuEdSBWxs, callbackScope40_.UsYuEe3QjS4), spiritState))
				{
					ixDHHq6qQxw(callbackScope40_.UctuEiW7VLQ.WGZuEdSBWxs, pandoraSettlementFlags, callbackScope40_.UsYuEe3QjS4);
				}
				if (pandoraSettlementFlags.C4ouEHomdLn[callbackScope40_.UsYuEe3QjS4] && callbackScope40_.UctuEiW7VLQ.J5XuEJtOXuj != null && callbackScope40_.UctuEiW7VLQ.J5XuEJtOXuj.SkillId == 2551 && callbackScope40_.UctuEiW7VLQ.J5XuEJtOXuj.SkillType == 1 && !callbackScope40_.UctuEiW7VLQ.J5XuEJtOXuj.IsMiss && callbackScope40_.UctuEiW7VLQ.J5XuEJtOXuj.OffenseId == npIHHVk0l9J(callbackScope40_.UctuEiW7VLQ.WGZuEdSBWxs, 1 - callbackScope40_.UsYuEe3QjS4) && callbackScope40_.UctuEiW7VLQ.J5XuEJtOXuj.DefenseId == npIHHVk0l9J(callbackScope40_.UctuEiW7VLQ.WGZuEdSBWxs, callbackScope40_.UsYuEe3QjS4) && callbackScope40_.UctuEiW7VLQ.J5XuEJtOXuj.DefenseIndex == spiritState.Index)
				{
					SpiritState spiritState2 = BattleState.Find(list, spiritState.Index - 1);
					SpiritState spiritState3 = BattleState.Find(list, spiritState.Index + 1);
					if (callbackScope40_.tI5uE40S1D4(spiritState2) && callbackScope40_.tI5uE40S1D4(spiritState3))
					{
						bool flag2 = (spiritState3.PandoraShadow = true);
						pandoraShadow = flag2;
						spiritState2.PandoraShadow = pandoraShadow;
					}
				}
			}
			callbackScope40_.UsYuEe3QjS4++;
		}
		int num = HaSHHlcbcT3(CS_0024_003C_003E8__locals81.WGZuEdSBWxs, CS_0024_003C_003E8__locals81.J5XuEJtOXuj.OffenseId);
		pandoraShadow = num < 0;
		if (!pandoraShadow)
		{
			skillType = CS_0024_003C_003E8__locals81.J5XuEJtOXuj.OffenseIndex;
			pandoraShadow = ((skillType < 1 || skillType > 6) ? true : false);
		}
		if (pandoraShadow)
		{
			return;
		}
		CS_0024_003C_003E8__locals81.VUBuEYHC0Mc = BattleState.Find(TQ2HH3RgjRJ(CS_0024_003C_003E8__locals81.WGZuEdSBWxs, num), CS_0024_003C_003E8__locals81.J5XuEJtOXuj.OffenseIndex);
		if (!rrNHH7Kgl8D(CS_0024_003C_003E8__locals81.VUBuEYHC0Mc, num == 0) || CS_0024_003C_003E8__locals81.VUBuEYHC0Mc.Died)
		{
			return;
		}
		if (!pandoraSettlementFlags.fV9u0sTAxws)
		{
			pandoraSettlementFlags.fV9u0sTAxws = true;
			pandoraSettlementFlags.CbeuEb7bUKk = stUHHmR6ogY[num, CS_0024_003C_003E8__locals81.VUBuEYHC0Mc.Index];
			pandoraSettlementFlags.LW1uEyyoGVZ = vXMHHt3HqXb[num, CS_0024_003C_003E8__locals81.VUBuEYHC0Mc.Index];
		}
		PandoraCounterObservation chain = pandoraSettlementFlags.CbeuEb7bUKk;
		PandoraCounterObservation chain2 = pandoraSettlementFlags.LW1uEyyoGVZ;
		if (p_ && CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillId == 3911 && Pending(chain, round))
		{
			pandoraSettlementFlags.IZwu0f3mSWp |= a8RHHBa7Kfq(CS_0024_003C_003E8__locals81.WGZuEdSBWxs, CS_0024_003C_003E8__locals81.J5XuEJtOXuj, num, chain.uGEu04P6YYW, out var P_);
			pandoraSettlementFlags.mvIu010cYvn |= P_;
			if (!pandoraSettlementFlags.IZwu0f3mSWp || pandoraSettlementFlags.mvIu010cYvn)
			{
				chain = default(PandoraCounterObservation);
			}
		}
		if (p_ && CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillId == 3913 && Pending(chain2, round))
		{
			pandoraSettlementFlags.cBju0zGhRdC |= RneHHjin4Cy(CS_0024_003C_003E8__locals81.J5XuEJtOXuj, CS_0024_003C_003E8__locals81.VUBuEYHC0Mc.Index);
			if (pandoraSettlementFlags.cBju0zGhRdC)
			{
				chain2 = default(PandoraCounterObservation);
			}
		}
		bool flag4 = (CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillId == 3913 && Pending(chain2, round)) || (CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillId == 3911 && Pending(chain, round));
		if (!CS_0024_003C_003E8__locals81.VUBuEYHC0Mc.PandoraShadowUnlocked && activeSkill && flag && CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillType == 1 && CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillId != 0 && U6GHHCBVpou[num] == CS_0024_003C_003E8__locals81.VUBuEYHC0Mc.Index && !flag4 && (GuardFormulaObserver.X70gs7eKm0x(CS_0024_003C_003E8__locals81.J5XuEJtOXuj) || CS_0024_003C_003E8__locals81.J5XuEJtOXuj.AttackAffects.Any((AttackAffect af) => af.HasAllHp)) && (isFollowup == null || !isFollowup(CS_0024_003C_003E8__locals81.J5XuEJtOXuj, order)))
		{
			bool[] c4ouEHomdLn = pandoraSettlementFlags.C4ouEHomdLn;
			bool flag2 = (CS_0024_003C_003E8__locals81.VUBuEYHC0Mc.PandoraShadowUnlocked = true);
			pandoraShadow = flag2;
			c4ouEHomdLn[num] = pandoraShadow;
			pandoraSettlementFlags.FirstCastAccountId = CS_0024_003C_003E8__locals81.J5XuEJtOXuj.OffenseId;
			pandoraSettlementFlags.FirstCastHpSnapshots = new List<ushort[]>();
		}
		if (p_ && !flag4 && mTcHHn6Ta27(CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillId, power))
		{
			if (!pandoraSettlementFlags.sjsu0Tw4s5i)
			{
				if (CS_0024_003C_003E8__locals81.VUBuEYHC0Mc.Demon > 0)
				{
					CS_0024_003C_003E8__locals81.VUBuEYHC0Mc.Demon--;
				}
				pandoraSettlementFlags.sjsu0Tw4s5i = true;
			}
			ixDHHq6qQxw(CS_0024_003C_003E8__locals81.WGZuEdSBWxs, pandoraSettlementFlags, num);
		}
		skillType = CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillType;
		if ((skillType != 1 && skillType != 5) || (CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillType == 5 && CS_0024_003C_003E8__locals81.J5XuEJtOXuj.AttackAffects.Count == 0) || (!p_ && CS_0024_003C_003E8__locals81.J5XuEJtOXuj.AttackAffects.Count <= 0 && !CS_0024_003C_003E8__locals81.J5XuEJtOXuj.IsMiss))
		{
			return;
		}
		if (CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillId != 3911)
		{
			if (CS_0024_003C_003E8__locals81.J5XuEJtOXuj.SkillId != 3913)
			{
				return;
			}
			List<SpiritState> source = TQ2HH3RgjRJ(CS_0024_003C_003E8__locals81.WGZuEdSBWxs, num);
			int length = (source.Any((SpiritState x) => Math.Abs(x.Index - CS_0024_003C_003E8__locals81.VUBuEYHC0Mc.Index) == 1 && x.Hp > 41) ? 2 : 3);
			if (Step(ref chain2, round, p_, length) && chain2.uGEu04P6YYW == 1)
			{
				ixDHHq6qQxw(CS_0024_003C_003E8__locals81.WGZuEdSBWxs, pandoraSettlementFlags, num);
				if (!pandoraSettlementFlags.yFxu0AlTrj2 && source.Any((SpiritState x) => x.Index != CS_0024_003C_003E8__locals81.VUBuEYHC0Mc.Index && x.PandoraShadow && x.Died))
				{
					wHQHHNVE3Bd = CS_0024_003C_003E8__locals81.VUBuEYHC0Mc;
				}
			}
			vXMHHt3HqXb[num, CS_0024_003C_003E8__locals81.VUBuEYHC0Mc.Index] = chain2;
			return;
		}
		if (Step(ref chain, round, p_, 3))
		{
			if (chain.uGEu04P6YYW == 1)
			{
				ixDHHq6qQxw(CS_0024_003C_003E8__locals81.WGZuEdSBWxs, pandoraSettlementFlags, num);
			}
			if (chain.uGEu04P6YYW == 3 && !pandoraSettlementFlags.yFxu0AlTrj2)
			{
				wHQHHNVE3Bd = CS_0024_003C_003E8__locals81.VUBuEYHC0Mc;
			}
		}
		stUHHmR6ogY[num, CS_0024_003C_003E8__locals81.VUBuEYHC0Mc.Index] = chain;
	}

	private static bool Pending(PandoraCounterObservation chain, uint round)
	{
		if (chain.uGEu04P6YYW > 0 && chain.uGEu04P6YYW < chain.wxju0eFUNWl)
		{
			return chain.LVyu0Y5GgZI + 1 == round;
		}
		return false;
	}

	internal static bool a8RHHBa7Kfq(BattleState P_0, AttackResInfo P_1, int P_2, int P_3, out bool P_4)
	{
		P_4 = false;
		bool flag = false;
		bool flag2 = false;
		bool flag3 = false;
		List<SpiritState> list = TQ2HH3RgjRJ(P_0, P_2);
		List<SpiritState> list2 = TQ2HH3RgjRJ(P_0, 1 - P_2);
		foreach (AttackAffect attackAffect in P_1.AttackAffects)
		{
			if (attackAffect.Id == npIHHVk0l9J(P_0, P_2))
			{
				if ((!attackAffect.IsPp || attackAffect.HpVar.HitTimes > 0) && Math.Abs(attackAffect.Index - P_1.OffenseIndex) == 1)
				{
					SpiritState spiritState = BattleState.Find(list, attackAffect.Index);
					if (attackAffect.HpVar.HpV < 0 || (spiritState != null && attackAffect.HpVar.HitTimes > 0 && attackAffect.HpVar.HpLeft < spiritState.Hp))
					{
						P_4 = true;
						return false;
					}
					if (attackAffect.ProVars.Dp < 0)
					{
						flag3 = true;
					}
				}
				if (attackAffect.HasAllHp)
				{
					int[] array = new int[2]
					{
						P_1.OffenseIndex - 1,
						P_1.OffenseIndex + 1
					};
					foreach (int num in array)
					{
						if (num >= 1 && num <= 6 && attackAffect.AllSpiritsHp.Count >= num)
						{
							SpiritState spiritState2 = BattleState.Find(list, num);
							if (spiritState2 != null && attackAffect.AllSpiritsHp[num - 1] < spiritState2.Hp)
							{
								P_4 = true;
								return false;
							}
						}
					}
				}
				if ((!attackAffect.IsPp || attackAffect.HpVar.HitTimes > 0) && attackAffect.Index == P_1.OffenseIndex && attackAffect.HpVar.HpV > 0)
				{
					flag2 = true;
				}
			}
			else if ((!attackAffect.IsPp || attackAffect.HpVar.HitTimes > 0) && attackAffect.Id == npIHHVk0l9J(P_0, 1 - P_2) && attackAffect.Index == P_1.DefenseIndex)
			{
				SpiritState spiritState3 = BattleState.Find(list2, attackAffect.Index);
				if (attackAffect.HpVar.HpV < 0 || (spiritState3 != null && attackAffect.HpVar.HitTimes > 0 && attackAffect.HpVar.HpLeft < spiritState3.Hp))
				{
					flag = true;
				}
			}
		}
		if (!(flag && flag2))
		{
			return P_3 == 2 && flag3;
		}
		return true;
	}

	internal static bool RneHHjin4Cy(AttackResInfo P_0, int P_1)
	{
		List<ushort> list = null;
		bool flag = false;
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (attackAffect.Id != P_0.OffenseId)
			{
				continue;
			}
			if (attackAffect.Index == P_1 && (!attackAffect.IsPp || attackAffect.HpVar.HitTimes > 0) && attackAffect.HpVar.HpV > 0)
			{
				flag = true;
			}
			if (!attackAffect.HasAllHp || attackAffect.AllSpiritsHp.Count < 6)
			{
				continue;
			}
			if (list != null)
			{
				int[] array = new int[2]
				{
					P_1 - 1,
					P_1 + 1
				};
				foreach (int num in array)
				{
					if (num < 1 || num > 6)
					{
						continue;
					}
					int num2 = attackAffect.AllSpiritsHp[num - 1];
					if (num2 > 0)
					{
						int num3 = list[num - 1] - num2;
						if (num3 > 0 && num3 <= 40)
						{
							flag = true;
						}
					}
				}
			}
			list = attackAffect.AllSpiritsHp;
		}
		return list != null && flag;
	}

	private static bool IgUHHZo3SCT(AttackResInfo P_0, uint P_1, SpiritState P_2)
	{
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (attackAffect.Id == P_1)
			{
				if (attackAffect.Index == P_2.Index && (!attackAffect.IsPp || attackAffect.HpVar.HitTimes > 0) && (attackAffect.HpVar.HpV < 0 || (attackAffect.HpVar.HitTimes > 0 && attackAffect.HpVar.HpLeft < P_2.Hp)))
				{
					return true;
				}
				if (attackAffect.HasAllHp && attackAffect.AllSpiritsHp.Count >= P_2.Index && attackAffect.AllSpiritsHp[P_2.Index - 1] < P_2.Hp)
				{
					return true;
				}
			}
		}
		return false;
	}

	private static bool Step(ref PandoraCounterObservation chain, uint round, bool primary, int length)
	{
		if (chain.uGEu04P6YYW <= 0 || chain.LVyu0Y5GgZI != round)
		{
			if (chain.uGEu04P6YYW <= 0 || chain.uGEu04P6YYW >= chain.wxju0eFUNWl || chain.LVyu0Y5GgZI + 1 != round)
			{
				chain = default(PandoraCounterObservation);
				if (!primary)
				{
					return false;
				}
				chain = new PandoraCounterObservation
				{
					LVyu0Y5GgZI = round,
					uGEu04P6YYW = 1,
					wxju0eFUNWl = length
				};
				return true;
			}
			chain.LVyu0Y5GgZI = round;
			chain.uGEu04P6YYW++;
			return true;
		}
		return false;
	}

	public void AfterAttack(BattleState state, bool completed)
	{
		if (completed && _isSettlementActive)
		{
			PandoraSettlementFlags settlement = _currentSettlement;
			if (settlement != null)
			{
				for (int i = 0; i < 2; i++)
				{
					foreach (SpiritState item in TQ2HH3RgjRJ(state, i))
					{
						if (item.Died)
						{
							continue;
						}
						int index = item.Index;
						if (index >= 1 && index <= 6 && bU2HHAJPcqE.Contains((npIHHVk0l9J(state, i), item.Index)))
						{
							int num = settlement.PQWuEPl32Tc[i, item.Index];
							settlement.PQWuEPl32Tc[i, item.Index] = 0;
							for (int j = 0; j < num; j++)
							{
								TlsHHaOxOgS(item);
							}
						}
					}
				}
			}
		}
		if (completed && _isSettlementActive)
		{
			SpiritState spiritState = wHQHHNVE3Bd;
			if (spiritState != null)
			{
				PandoraSettlementFlags pendingSettlement = _currentSettlement;
				if (pendingSettlement != null && !pendingSettlement.yFxu0AlTrj2)
				{
					TlsHHaOxOgS(spiritState);
					pendingSettlement.yFxu0AlTrj2 = true;
				}
			}
		}
		bU2HHAJPcqE.Clear();
		wHQHHNVE3Bd = null;
		_isSettlementActive = false;
	}

	internal bool ObserveTeamHpSnapshot(uint ownerId, List<ushort> teamHp)
	{
		var snapshots = _currentSettlement?.FirstCastHpSnapshots;
		if (snapshots == null || ownerId != _currentSettlement.FirstCastAccountId)
		{
			return false;
		}
		bool isFirstSnapshot = !_hasSeenTeamHpSnapshot;
		_hasSeenTeamHpSnapshot = true;
		foreach (ushort[] snapshot in snapshots)
		{
			if (teamHp.SequenceEqual(snapshot))
			{
				return isFirstSnapshot;
			}
		}
		snapshots.Add(teamHp.ToArray());
		return false;
	}

	public void HpChanged(BattleState state, uint uid, SpiritState sp, int before, int after, bool repeatedFirstCastHp = false)
	{
		if (!_isSettlementActive || before == after || (repeatedFirstCastHp && before > after && after > 0 && after * 2 <= sp.MaxHp))
		{
			return;
		}
		(string, uint, int, int) key = (_currentActionKey, uid, sp.Index, after);
		int valueOrDefault = MoFHHpVoUZ3.GetValueOrDefault(key);
		MoFHHpVoUZ3[key] = valueOrDefault + 1;
		if (!GpJHHswmvV2.Add((_currentActionKey, uid, sp.Index, after, valueOrDefault)))
		{
			return;
		}
		int num = HaSHHlcbcT3(state, uid);
		if (num < 0)
		{
			return;
		}
		List<SpiritState> list = TQ2HH3RgjRJ(state, num);
		if (before <= 0 && after > 0 && rrNHH7Kgl8D(sp, num == 0))
		{
			bU2HHAJPcqE.Add((uid, sp.Index));
		}
		PandoraSettlementFlags settlement = _currentSettlement;
		if (settlement != null && settlement.C4ouEHomdLn[num] && before > after && after > 0 && sp.MaxHp > 0 && after * 2 <= sp.MaxHp && Math.Abs(sp.Index - settlement.hSiuEuxgrds[num]) == 1)
		{
			int num2 = settlement.hSiuEuxgrds[num];
			if (rrNHH7Kgl8D(BattleState.Find(list, num2), num == 0) && num2 >= 1 && num2 <= 6 && (settlement.TDSuEK9hKU2[num] & (1 << num2)) != 0)
			{
				settlement.lPJuEGD5d88.Add(new ShadowCost(num, sp.Index, num2, before, after, sp.MaxHp));
				if (settlement.dC3uEgkSJDg[num])
				{
					sp.PandoraShadow = true;
				}
			}
		}
		if (before <= 0 || after != 0 || !sp.PandoraShadow)
		{
			return;
		}
		foreach (SpiritState item in list)
		{
			if (item.Index == sp.Index || !rrNHH7Kgl8D(item, num == 0))
			{
				continue;
			}
			if (item.Died)
			{
				if (!_isSettlementActive)
				{
					continue;
				}
				int index = item.Index;
				if (index >= 1 && index <= 6 && (zCXHHhFNNDR[num] & (1 << item.Index)) != 0)
				{
					PandoraSettlementFlags pendingSettlement = _currentSettlement;
					if (pendingSettlement != null)
					{
						pendingSettlement.PQWuEPl32Tc[num, item.Index]++;
					}
				}
			}
			else
			{
				TlsHHaOxOgS(item);
			}
		}
	}

	public PandoraMechanics()
	{
		stUHHmR6ogY = new PandoraCounterObservation[2, 7];
		vXMHHt3HqXb = new PandoraCounterObservation[2, 7];
		t1iHHwhfpd1 = new bool[2];
		U6GHHCBVpou = new int[2];
		zCXHHhFNNDR = new int[2];
		KdqHHXdpqA4 = new int[2];
		NOYHH9uMgKF = new Dictionary<string, PandoraSettlementFlags>(StringComparer.Ordinal);
		mZgHHkMaY9U = new Dictionary<uint, string>();
		MoFHHpVoUZ3 = new Dictionary<(string, uint, int, int), int>();
		GpJHHswmvV2 = new HashSet<(string, uint, int, int, int)>();
		cAhHHTZjBic = new Dictionary<(uint, int), uint>();
		bU2HHAJPcqE = new HashSet<(uint, int)>();
		_currentActionKey = "";
	}

	static PandoraMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
