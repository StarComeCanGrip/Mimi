using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class NightKingMechanics
{
	internal struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint kZRugfAp0Qt = P_0;

		[CompilerGenerated]
		private byte iTougzbUad5 = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint w1yugkAWQ7W()
		{
			return kZRugfAp0Qt;
		}

		[SpecialName]
		[CompilerGenerated]
		public void vKHugpx5HZw(uint P_0)
		{
			kZRugfAp0Qt = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte WOVugTgF6tY()
		{
			return iTougzbUad5;
		}

		[SpecialName]
		[CompilerGenerated]
		public void IFougAhBFgh(byte P_0)
		{
			iTougzbUad5 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (Hfuug2Wd8vi(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool Hfuug2Wd8vi(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(w1yugkAWQ7W().ToString());
			P_0.Append(", Index = ");
			P_0.Append(WOVugTgF6tY().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Pet P_0, Pet P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Pet P_0, Pet P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<uint>.Default.GetHashCode(kZRugfAp0Qt) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(iTougzbUad5);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Pet)
			{
				return Equals((Pet)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Pet P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(kZRugfAp0Qt, P_0.kZRugfAp0Qt))
			{
				return EqualityComparer<byte>.Default.Equals(iTougzbUad5, P_0.iTougzbUad5);
			}
			return false;
		}

		[CompilerGenerated]
		public void psjug9f7CyR(out uint P_0, out byte P_1)
		{
			P_0 = w1yugkAWQ7W();
			P_1 = WOVugTgF6tY();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	internal sealed class NightKingCandidateState
	{
		public HashSet<int> NbkuHyeBw5t;

		public bool o0JuHgCpR21;

		public readonly HashSet<(uint, Pet)> VtVuHHhyNsr;

		public NightKingCandidateState()
		{
			NbkuHyeBw5t = new HashSet<int> { 0 };
			VtVuHHhyNsr = new HashSet<(uint, Pet)>();
		}

		static NightKingCandidateState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class NightKingActionObservation
	{
		public NightKingCandidateState StVuHERtnqa;

		public int[] HODuHuaiTpr;

		public Pet BjwuHKshQU3;

		public uint YuiuHPJeXNE;

		public bool qLauHGNvdgO;

		public bool HbGuH61QIcn;

		public bool pTguHoY4g0k;

		public readonly HashSet<int> iouuHMIrlbH;

		public int ypvuHS4EGmc;

		public int wHCuHxgArnc;

		public readonly HashSet<string> taDuHcs6H5w;

		public NightKingActionObservation()
		{
			iouuHMIrlbH = new HashSet<int>();
			taDuHcs6H5w = new HashSet<string>(StringComparer.Ordinal);
		}

		static NightKingActionObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope33_0
	{
		public Pet SGZuHJxFW8k;

		static CallbackScope33_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope38_0
	{
		public NightKingCandidateState PeRuHYSX9l8;
	}

	[CompilerGenerated]
	private sealed class CallbackScope38_1
	{
		public int DhGuHe5e838;

		public bool JnNuHiRB3Xi;

		static CallbackScope38_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel QRyHgjKQWIX;

	public const uint Species = 2980u;

	public const uint Guard = 2710u;

	public const uint Flame = 2711u;

	public const uint Bone = 2712u;

	public const uint Star = 2713u;

	public const ushort Talent = 35;

	private readonly Dictionary<Pet, NightKingCandidateState> y3WHgZEq6Hs;

	private readonly Dictionary<uint, byte> FwBHgUhGCPU;

	private readonly Dictionary<uint, (byte, uint, byte)> X8MHgmDBn1k;

	private readonly Dictionary<Pet, NightKingActionObservation> YEHHgt6ZcdC;

	private readonly Dictionary<AttackResInfo, int> VR4HgwmiTKh;

	private readonly Dictionary<Pet, uint> nnTHgCZjqHa;

	private readonly HashSet<(uint, byte, uint, byte)> AwpHghLniDv;

	private uint BKDHgXfB4po;

	private uint uHXHgRi8Fx3;

	private bool H3oHgQ0UGZO;

	private CombatCatalog? gLMHgNhn37K;

	public NightKingMechanics(CombatModel model)
	{
		QRyHgjKQWIX = model;
		y3WHgZEq6Hs = new Dictionary<Pet, NightKingCandidateState>();
		FwBHgUhGCPU = new Dictionary<uint, byte>();
		X8MHgmDBn1k = new Dictionary<uint, (byte, uint, byte)>();
		YEHHgt6ZcdC = new Dictionary<Pet, NightKingActionObservation>();
		VR4HgwmiTKh = new Dictionary<AttackResInfo, int>();
		nnTHgCZjqHa = new Dictionary<Pet, uint>();
		AwpHghLniDv = new HashSet<(uint, byte, uint, byte)>();
	}

	private bool ue0HgF75w2t(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != QRyHgjKQWIX.MyUin)
			{
				return P_0 == QRyHgjKQWIX.RivalUin;
			}
			return true;
		}
		return false;
	}

	private uint QaRHg7lgn04(uint P_0)
	{
		if (P_0 != QRyHgjKQWIX.MyUin)
		{
			return QRyHgjKQWIX.MyUin;
		}
		return QRyHgjKQWIX.RivalUin;
	}

	private SpiritState? hTyHgnEBiLw(Pet P_0)
	{
		if (!ue0HgF75w2t(P_0.w1yugkAWQ7W()))
		{
			return null;
		}
		return BattleState.Find((P_0.w1yugkAWQ7W() == QRyHgjKQWIX.MyUin) ? QRyHgjKQWIX.MySpirits : QRyHgjKQWIX.RivalSpirits, P_0.WOVugTgF6tY());
	}

	private bool RUxHga3yo1f(Pet P_0)
	{
		SpiritState spiritState = hTyHgnEBiLw(P_0);
		if (spiritState != null)
		{
			if (!BloodRules.HasAwakenedTalent(spiritState, 35))
			{
				if (P_0.w1yugkAWQ7W() == QRyHgjKQWIX.RivalUin && spiritState.Id == 2980)
				{
					return spiritState.TalentId == 0;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private NightKingCandidateState? sh3Hg37h8Ry(Pet P_0)
	{
		if (!RUxHga3yo1f(P_0))
		{
			return null;
		}
		if (!y3WHgZEq6Hs.TryGetValue(P_0, out var value))
		{
			NightKingCandidateState nightKingCandidateState = (y3WHgZEq6Hs[P_0] = new NightKingCandidateState());
			value = nightKingCandidateState;
		}
		return value;
	}

	public void Reset()
	{
		y3WHgZEq6Hs.Clear();
		FwBHgUhGCPU.Clear();
		X8MHgmDBn1k.Clear();
		YEHHgt6ZcdC.Clear();
		nnTHgCZjqHa.Clear();
		AwpHghLniDv.Clear();
		VR4HgwmiTKh.Clear();
		BKDHgXfB4po = (uHXHgRi8Fx3 = 0u);
		H3oHgQ0UGZO = false;
		gLMHgNhn37K = null;
		foreach (SpiritState item in QRyHgjKQWIX.MySpirits.Concat(QRyHgjKQWIX.RivalSpirits))
		{
			item.TalentDisplayMarks.Remove("night_king/self");
			item.TalentDisplayMarks.Remove("night_king/execute");
		}
	}

	public void Begin()
	{
		H3oHgQ0UGZO = true;
		FwBHgUhGCPU[QRyHgjKQWIX.MyUin] = (byte)QRyHgjKQWIX.MyActiveIndex;
		FwBHgUhGCPU[QRyHgjKQWIX.RivalUin] = (byte)QRyHgjKQWIX.RivalActiveIndex;
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(QRyHgjKQWIX.MyUin, QRyHgjKQWIX.MySpirits),
			(QRyHgjKQWIX.RivalUin, QRyHgjKQWIX.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (num, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				NightKingCandidateState nightKingCandidateState = sh3Hg37h8Ry(new Pet(num, (byte)item.Index));
				if (nightKingCandidateState != null && FwBHgUhGCPU.GetValueOrDefault(num) == item.Index)
				{
					nightKingCandidateState.o0JuHgCpR21 = true;
				}
			}
		}
		nluHgvmHvho();
	}

	private void yKpHgV5b7lE(uint P_0, byte P_1, uint P_2, bool P_3 = false)
	{
		bool flag = !ue0HgF75w2t(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = hTyHgnEBiLw(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = FwBHgUhGCPU.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1 || (!P_3 && nnTHgCZjqHa.GetValueOrDefault(new Pet(P_0, P_1)) >= P_2 && P_2 != 0))
		{
			return;
		}
		nnTHgCZjqHa.Remove(new Pet(P_0, P_1));
		if (valueOrDefault > 0)
		{
			Pet key = new Pet(P_0, valueOrDefault);
			nnTHgCZjqHa[key] = P_2;
			if (y3WHgZEq6Hs.TryGetValue(key, out var value))
			{
				value.NbkuHyeBw5t = value.NbkuHyeBw5t.Select((int n) => n - n / 2).ToHashSet();
			}
			YEHHgt6ZcdC.Remove(key);
		}
		FwBHgUhGCPU[P_0] = P_1;
		NightKingCandidateState nightKingCandidateState = sh3Hg37h8Ry(new Pet(P_0, P_1));
		if (nightKingCandidateState != null)
		{
			nightKingCandidateState.NbkuHyeBw5t = new HashSet<int> { nightKingCandidateState.o0JuHgCpR21 ? 2 : 0 };
			nightKingCandidateState.o0JuHgCpR21 = true;
		}
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		if (!H3oHgQ0UGZO)
		{
			Begin();
		}
		yKpHgV5b7lE(cs.Id, cs.NewIndex, Math.Max(BKDHgXfB4po, QRyHgjKQWIX.Round) + 1, P_3: true);
		nluHgvmHvho();
	}

	public void ObserveRound(FightResult result, CombatCatalog? catalog, Action<string>? trace = null)
	{
		NightKingActionObservation value = null;
		NightKingCandidateState value2 = null;
		VR4HgwmiTKh.Clear();
		if (!H3oHgQ0UGZO)
		{
			Begin();
		}
		if (y3WHgZEq6Hs.Count == 0 || result.Round < BKDHgXfB4po || result.Round < QRyHgjKQWIX.Round)
		{
			return;
		}
		gLMHgNhn37K = catalog ?? gLMHgNhn37K;
		if (result.Round != BKDHgXfB4po)
		{
			BKDHgXfB4po = result.Round;
			X8MHgmDBn1k.Clear();
			YEHHgt6ZcdC.Clear();
			AwpHghLniDv.Clear();
		}
		foreach (AttackResInfo item2 in result.Blocks.Select((FightBlock fightBlock) => fightBlock.Value).OfType<AttackResInfo>())
		{
			CallbackScope33_0 CS_0024_003C_003E8__locals8 = new CallbackScope33_0();
			if (!ue0HgF75w2t(item2.OffenseId))
			{
				continue;
			}
			byte skillType = item2.SkillType;
			if (skillType >= 1 && skillType <= 4)
			{
				X8MHgmDBn1k.TryAdd(item2.OffenseId, (item2.OffenseIndex, item2.SkillId, item2.SkillType));
			}
			skillType = item2.SkillType;
			if (skillType >= 1 && skillType <= 4 && AwpHghLniDv.Add((item2.OffenseId, item2.OffenseIndex, item2.SkillId, item2.SkillType)))
			{
				if (item2.SkillType != 2)
				{
					yKpHgV5b7lE(item2.OffenseId, item2.OffenseIndex, result.Round);
				}
				else
				{
					uint skillId = item2.SkillId;
					if (skillId >= 1 && skillId <= 6)
					{
						yKpHgV5b7lE(item2.OffenseId, (byte)item2.SkillId, result.Round, P_3: true);
					}
				}
				yKpHgV5b7lE(item2.DefenseId, item2.DefenseIndex, result.Round);
			}
			Pet pet = new Pet(item2.OffenseId, item2.OffenseIndex);
			if (FwBHgUhGCPU.GetValueOrDefault(pet.w1yugkAWQ7W()) != pet.WOVugTgF6tY())
			{
				continue;
			}
			int num;
			uint skillId2;
			if (item2.SkillType != 1)
			{
				num = 0;
			}
			else
			{
				(byte, uint, byte) valueOrDefault = X8MHgmDBn1k.GetValueOrDefault(item2.OffenseId);
				skillType = valueOrDefault.Item1;
				uint skillId = valueOrDefault.Item2;
				byte item = valueOrDefault.Item3;
				byte offenseIndex = item2.OffenseIndex;
				skillId2 = item2.SkillId;
				byte skillType2 = item2.SkillType;
				num = ((skillType == offenseIndex && skillId == skillId2) ? ((item == skillType2) ? 1 : 0) : 0);
			}
			bool flag = (byte)num != 0;
			if (flag && item2.SkillId == 2711 && y3WHgZEq6Hs.TryGetValue(pet, out value2) && value2.NbkuHyeBw5t.Count == 1)
			{
				VR4HgwmiTKh[item2] = value2.NbkuHyeBw5t.Single();
			}
			skillId2 = item2.SkillId;
			bool flag2 = skillId2 - 2712 <= 1;
			bool flag3 = flag2;
			if (flag3)
			{
				goto IL_09ac;
			}
			object obj = gLMHgNhn37K?.Skill(item2.SkillId);
			CombatSkill combatSkill = (CombatSkill)obj;
			bool flag4;
			if (combatSkill != null)
			{
				int damageType = combatSkill.DamageType;
				if ((uint)(damageType - 1) <= 1u)
				{
					flag4 = true;
					goto IL_09e3;
				}
			}
			flag4 = false;
			goto IL_09e3;
			IL_09e3:
			flag3 = flag4;
			goto IL_09ac;
			IL_09ac:
			bool flag5 = flag3;
			bool flag6 = item2.SkillType == 5 && YEHHgt6ZcdC.TryGetValue(pet, out value) && value.YuiuHPJeXNE == item2.SkillId;
			if ((!flag && !flag6) || !flag5)
			{
				continue;
			}
			NightKingCandidateState nightKingCandidateState = sh3Hg37h8Ry(pet);
			if (nightKingCandidateState == null)
			{
				continue;
			}
			CS_0024_003C_003E8__locals8.SGZuHJxFW8k = new Pet(QaRHg7lgn04(pet.w1yugkAWQ7W()), FwBHgUhGCPU.GetValueOrDefault(QaRHg7lgn04(pet.w1yugkAWQ7W())));
			SpiritState spiritState = hTyHgnEBiLw(CS_0024_003C_003E8__locals8.SGZuHJxFW8k);
			if (spiritState == null)
			{
				continue;
			}
			if (!YEHHgt6ZcdC.TryGetValue(pet, out var value3))
			{
				Dictionary<Pet, NightKingActionObservation> yEHHgt6ZcdC = YEHHgt6ZcdC;
				Pet key = pet;
				NightKingActionObservation nightKingActionObservation = new NightKingActionObservation();
				nightKingActionObservation.StVuHERtnqa = nightKingCandidateState;
				nightKingActionObservation.HODuHuaiTpr = nightKingCandidateState.NbkuHyeBw5t.ToArray();
				nightKingActionObservation.BjwuHKshQU3 = CS_0024_003C_003E8__locals8.SGZuHJxFW8k;
				nightKingActionObservation.YuiuHPJeXNE = item2.SkillId;
				NightKingActionObservation nightKingActionObservation2 = nightKingActionObservation;
				skillId2 = item2.SkillId;
				flag3 = skillId2 - 2712 <= 1;
				nightKingActionObservation2.qLauHGNvdgO = flag3 && !nightKingCandidateState.VtVuHHhyNsr.Contains((item2.SkillId, CS_0024_003C_003E8__locals8.SGZuHJxFW8k));
				nightKingActionObservation.ypvuHS4EGmc = spiritState.MaxHp;
				nightKingActionObservation.wHCuHxgArnc = ((item2.Weather != 0) ? item2.Weather : ((QRyHgjKQWIX.State.WeatherEndRound > result.Round) ? QRyHgjKQWIX.State.WeatherId : 0));
				NightKingActionObservation nightKingActionObservation3 = (yEHHgt6ZcdC[key] = nightKingActionObservation);
				value3 = nightKingActionObservation3;
			}
			if (value3.YuiuHPJeXNE != item2.SkillId || value3.BjwuHKshQU3 != CS_0024_003C_003E8__locals8.SGZuHJxFW8k)
			{
				continue;
			}
			value3.pTguHoY4g0k |= item2.IsMiss;
			if (item2.Weather != 0)
			{
				value3.wHCuHxgArnc = item2.Weather;
			}
			foreach (AttackAffect item3 in item2.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals8.SGZuHJxFW8k.w1yugkAWQ7W() && f.Index == CS_0024_003C_003E8__locals8.SGZuHJxFW8k.WOVugTgF6tY()))
			{
				if (value3.taDuHcs6H5w.Add(JsonSerializer.Serialize(new { item3.Id, item3.Index, item3.IsPp, item3.HpVar })) && (item3.HpVar.HitTimes != 0 || (!item3.IsPp && item3.HpVar.HpV != 0)) && item3.HpVar.HpV < 0)
				{
					value3.HbGuH61QIcn = true;
					value3.iouuHMIrlbH.Add(item3.HpVar.HpLeft);
				}
			}
			if (!value3.HbGuH61QIcn || value3.pTguHoY4g0k)
			{
				continue;
			}
			if (value3.qLauHGNvdgO)
			{
				nightKingCandidateState.VtVuHHhyNsr.Add((value3.YuiuHPJeXNE, CS_0024_003C_003E8__locals8.SGZuHJxFW8k));
			}
			HashSet<int> hashSet = new HashSet<int>();
			int[] hODuHuaiTpr = value3.HODuHuaiTpr;
			foreach (int num2 in hODuHuaiTpr)
			{
				int num3 = Math.Min(5, num2 + (value3.qLauHGNvdgO ? 1 : 0));
				if (value3.iouuHMIrlbH.Count > 0 && value3.ypvuHS4EGmc > 0)
				{
					int num4 = 10 + num3 + (HhBHgI6h2W3(value3.wHCuHxgArnc) ? 5 : 0);
					foreach (int item4 in value3.iouuHMIrlbH)
					{
						hashSet.Add((100L * (long)item4 < (long)value3.ypvuHS4EGmc * (long)num4) ? (num3 - num3 / 2) : Math.Min(5, num3 + 1));
					}
				}
				else
				{
					hashSet.Add(num3 - num3 / 2);
					hashSet.Add(Math.Min(5, num3 + 1));
				}
			}
			nightKingCandidateState.NbkuHyeBw5t = hashSet;
			trace?.Invoke($"night-king round={result.Round} index={pet.WOVugTgF6tY()} inheritance={string.Join('/', hashSet.Order())}");
		}
		nluHgvmHvho();
	}

	internal int? ty2Hglt0nY4(AttackResInfo P_0)
	{
		if (!VR4HgwmiTKh.TryGetValue(P_0, out var value))
		{
			return null;
		}
		return value;
	}

	private bool HhBHgI6h2W3(int P_0)
	{
		object obj = gLMHgNhn37K?.Weather(P_0)?.Tooltip;
		if (obj == null)
		{
			obj = "";
		}
		string text = ((string)obj).Split('：')[0];
		if (!text.Contains("血月", StringComparison.Ordinal))
		{
			return text.Contains("暗黑城", StringComparison.Ordinal);
		}
		return true;
	}

	public bool RefreshDisplay(CombatCatalog? catalog, uint? decisionRound = null)
	{
		gLMHgNhn37K = catalog ?? gLMHgNhn37K;
		uHXHgRi8Fx3 = Math.Max(uHXHgRi8Fx3, decisionRound ?? QRyHgjKQWIX.Round);
		return nluHgvmHvho();
	}

	private static string lfQHgWXWvQm(int P_0, int[] P_1)
	{
		if (P_0 <= 0)
		{
			if (P_1.Length == 1)
			{
				return $"斩杀<{P_1[0]}%";
			}
			return $"斩杀线{P_1[0]}%～{P_1[^1]}%";
		}
		int num = (int)(((long)P_0 * (long)P_1[0] - 1) / 100);
		int num2 = (int)(((long)P_0 * (long)P_1[^1] - 1) / 100);
		if (num == num2)
		{
			return $"斩杀≤{num}血";
		}
		return $"斩杀线{num}～{num2}血";
	}

	private TalentDisplayMark? tQGHgqIRWvS(Pet P_0, NightKingCandidateState P_1, SpiritState P_2)
	{
		CallbackScope38_0 P_3 = new CallbackScope38_0
		{
			PeRuHYSX9l8 = P_1
		};
		if (QRyHgjKQWIX.Finished == 0 && !P_2.Died && FwBHgUhGCPU.GetValueOrDefault(P_0.w1yugkAWQ7W()) == P_0.WOVugTgF6tY())
		{
			Pet pet = new Pet(QaRHg7lgn04(P_0.w1yugkAWQ7W()), FwBHgUhGCPU.GetValueOrDefault(QaRHg7lgn04(P_0.w1yugkAWQ7W())));
			SpiritState spiritState = hTyHgnEBiLw(pet);
			if (spiritState != null && spiritState.Id != 0 && !spiritState.Died)
			{
				uint num = Math.Max(uHXHgRi8Fx3, Math.Max(BKDHgXfB4po, QRyHgjKQWIX.Round));
				bool flag = QRyHgjKQWIX.State.WeatherEndRound > num && HhBHgI6h2W3(QRyHgjKQWIX.State.WeatherId);
				string text = lfQHgWXWvQm(spiritState.MaxHp, v3mHgBfjjqu(0, flag, ref P_3));
				string text2 = "当前" + text + $"；目标#{pet.WOVugTgF6tY()}，最大精力" + ((spiritState.MaxHp > 0) ? spiritState.MaxHp.ToString() : "未知") + "。\n按当前血之传承与天气计算；主动威力技能造成伤害后，剩余精力严格低于最大精力的(10+n)%才触发，血月或暗黑城再加5个百分点（不叠加）。\n范围表示血之传承层数尚未确定；各候选血线均取严格低于百分比的最大整数。";
				(uint, string)[] array = new(uint, string)[2]
				{
					(2712u, "漆骨生花"),
					(2713u, "呼星唤魅")
				};
				for (int i = 0; i < array.Length; i++)
				{
					var (num2, text3) = array[i];
					if (P_2.SkillIds.Contains((ushort)num2))
					{
						int num3 = ((!P_3.PeRuHYSX9l8.VtVuHHhyNsr.Contains((num2, pet))) ? 1 : 0);
						text2 = text2 + "\n" + text3 + "：" + lfQHgWXWvQm(spiritState.MaxHp, v3mHgBfjjqu(num3, num2 == 2712 || flag, ref P_3)) + ((num3 == 1) ? "（命中新目标先加1层，上限5" : "（已命中过此目标") + ((num2 == 2712) ? "；以本招命中且血月生效为前提）。" : "；按当前天气，命中并造成威力伤害后判定）。");
					}
				}
				return new TalentDisplayMark("blood_inheritance", text2, null, HoverOnly: true, text);
			}
			return null;
		}
		return null;
	}

	private bool nluHgvmHvho()
	{
		bool flag = false;
		foreach (KeyValuePair<Pet, NightKingCandidateState> y3WHgZEq6H in y3WHgZEq6Hs)
		{
			y3WHgZEq6H.Deconstruct(out var key, out var value);
			Pet p_ = key;
			NightKingCandidateState nightKingCandidateState = value;
			SpiritState spiritState = hTyHgnEBiLw(p_);
			if (spiritState == null)
			{
				continue;
			}
			string text = ((nightKingCandidateState.NbkuHyeBw5t.Count != 1) ? (nightKingCandidateState.NbkuHyeBw5t.Min() + "～" + nightKingCandidateState.NbkuHyeBw5t.Max()) : nightKingCandidateState.NbkuHyeBw5t.Single().ToString());
			string text2 = text;
			TalentDisplayMark talentDisplayMark = new TalentDisplayMark("blood_inheritance", "血之传承：" + text2 + "/5\n首次登场0层，再次登场置2层；换下或触发斩杀损失一半，损失量向下取整。\n漆骨/呼星命中新目标先额外加1层；主动威力伤害后未达斩杀线再加1层。\n斩杀线为最大精力的(10+n)%，血月或暗黑城再加5%；严格低于该值才斩杀。\n寂愁期间减伤(25+2n)%；堕魂未受先手伤害时减疗(15+5n)%。", null, HoverOnly: true, "血之传承" + text2 + "/5");
			if (spiritState.TalentDisplayMarks.GetValueOrDefault("night_king/self") != talentDisplayMark)
			{
				spiritState.TalentDisplayMarks["night_king/self"] = talentDisplayMark;
				flag = true;
			}
			TalentDisplayMark talentDisplayMark2 = tQGHgqIRWvS(p_, nightKingCandidateState, spiritState);
			if ((object)talentDisplayMark2 != null)
			{
				if (spiritState.TalentDisplayMarks.GetValueOrDefault("night_king/execute") != talentDisplayMark2)
				{
					spiritState.TalentDisplayMarks["night_king/execute"] = talentDisplayMark2;
					flag = true;
				}
			}
			else
			{
				flag |= spiritState.TalentDisplayMarks.Remove("night_king/execute");
			}
		}
		return flag;
	}

	[CompilerGenerated]
	internal static int[] v3mHgBfjjqu(int P_0, bool P_1, ref CallbackScope38_0 P_2)
	{
		CallbackScope38_1 CS_0024_003C_003E8__locals4 = new CallbackScope38_1();
		CS_0024_003C_003E8__locals4.DhGuHe5e838 = P_0;
		CS_0024_003C_003E8__locals4.JnNuHiRB3Xi = P_1;
		return P_2.PeRuHYSX9l8.NbkuHyeBw5t.Select((int n) => 10 + Math.Min(5, n + CS_0024_003C_003E8__locals4.DhGuHe5e838) + (CS_0024_003C_003E8__locals4.JnNuHiRB3Xi ? 5 : 0)).Distinct().Order()
			.ToArray();
	}

	static NightKingMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
