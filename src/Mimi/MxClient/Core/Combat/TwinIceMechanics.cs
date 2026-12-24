using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class TwinIceMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint rhIuTojICCl = P_0;

		[CompilerGenerated]
		private byte wjduTMbuGUx = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint CCQuTETeGKu()
		{
			return rhIuTojICCl;
		}

		[SpecialName]
		[CompilerGenerated]
		public void PehuTu2jy23(uint P_0)
		{
			rhIuTojICCl = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte oWtuTPiYGeC()
		{
			return wjduTMbuGUx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void qj8uTGBloJ5(byte P_0)
		{
			wjduTMbuGUx = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (LOWuTHjBCMP(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool LOWuTHjBCMP(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(CCQuTETeGKu().ToString());
			P_0.Append(", Index = ");
			P_0.Append(oWtuTPiYGeC().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(rhIuTojICCl) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(wjduTMbuGUx);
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
			if (EqualityComparer<uint>.Default.Equals(rhIuTojICCl, P_0.rhIuTojICCl))
			{
				return EqualityComparer<byte>.Default.Equals(wjduTMbuGUx, P_0.wjduTMbuGUx);
			}
			return false;
		}

		[CompilerGenerated]
		public void VxuuT0GlW7q(out uint P_0, out byte P_1)
		{
			P_0 = CCQuTETeGKu();
			P_1 = oWtuTPiYGeC();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class TwinIceCounterState
	{
		public int j8TuTxmNElf;

		public int MPEuTc2RqT1;

		public uint kXkuTrZpCqa;

		public uint NK6uT5EOrV7;

		public uint JTYuTLppx9q;

		public bool VBpuT8qahIQ;

		static TwinIceCounterState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Ambiguous : IEquatable<Ambiguous>
	{
		[CompilerGenerated]
		private int kwguTvkRNOZ;

		[CompilerGenerated]
		private int RUluTB4sYWs;

		[CompilerGenerated]
		private bool Wj6uTjVR8Ep;

		[CompilerGenerated]
		private bool hpcuTZ9gMn2;

		[CompilerGenerated]
		private Type v3nuT4p89fi
		{
			[CompilerGenerated]
			get
			{
				return typeof(Ambiguous);
			}
		}

		public Ambiguous(int P_0, int P_1, bool P_2, bool P_3 = false)
		{
			kwguTvkRNOZ = P_0;
			RUluTB4sYWs = P_1;
			Wj6uTjVR8Ep = P_2;
			hpcuTZ9gMn2 = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public int vAnuTe8NPLJ()
		{
			return kwguTvkRNOZ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Y84uTiFYx4J(int P_0)
		{
			kwguTvkRNOZ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int VPDuT7MwPq7()
		{
			return RUluTB4sYWs;
		}

		[SpecialName]
		[CompilerGenerated]
		public void BwFuTnTshNa(int P_0)
		{
			RUluTB4sYWs = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool b4duT3bt1hO()
		{
			return Wj6uTjVR8Ep;
		}

		[SpecialName]
		[CompilerGenerated]
		public void aHmuTVfDSvH(bool P_0)
		{
			Wj6uTjVR8Ep = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool Mt2uTI6phhG()
		{
			return hpcuTZ9gMn2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void uXVuTWgGaDd(bool P_0)
		{
			hpcuTZ9gMn2 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Ambiguous");
			stringBuilder.Append(" { ");
			if (PNsuTDMJAXg(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PNsuTDMJAXg(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Min = ");
			P_0.Append(vAnuTe8NPLJ().ToString());
			P_0.Append(", Max = ");
			P_0.Append(VPDuT7MwPq7().ToString());
			P_0.Append(", Hit = ");
			P_0.Append(b4duT3bt1hO().ToString());
			P_0.Append(", AlreadyTicked = ");
			P_0.Append(Mt2uTI6phhG().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Ambiguous? P_0, Ambiguous? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Ambiguous? P_0, Ambiguous? P_1)
		{
			if ((object)P_0 != P_1)
			{
				return P_0?.Equals(P_1) ?? false;
			}
			return true;
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Type>.Default.GetHashCode(v3nuT4p89fi) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(kwguTvkRNOZ)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(RUluTB4sYWs)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Wj6uTjVR8Ep)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(hpcuTZ9gMn2);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Ambiguous);
		}

		[CompilerGenerated]
		public bool Equals(Ambiguous? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && v3nuT4p89fi == P_0.v3nuT4p89fi && EqualityComparer<int>.Default.Equals(kwguTvkRNOZ, P_0.kwguTvkRNOZ) && EqualityComparer<int>.Default.Equals(RUluTB4sYWs, P_0.RUluTB4sYWs) && EqualityComparer<bool>.Default.Equals(Wj6uTjVR8Ep, P_0.Wj6uTjVR8Ep))
				{
					return EqualityComparer<bool>.Default.Equals(hpcuTZ9gMn2, P_0.hpcuTZ9gMn2);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Ambiguous VUNuTJ99rOx()
		{
			return new Ambiguous(this);
		}

		[CompilerGenerated]
		private Ambiguous(Ambiguous P_0)
		{
			kwguTvkRNOZ = P_0.kwguTvkRNOZ;
			RUluTB4sYWs = P_0.RUluTB4sYWs;
			Wj6uTjVR8Ep = P_0.Wj6uTjVR8Ep;
			hpcuTZ9gMn2 = P_0.hpcuTZ9gMn2;
		}

		[CompilerGenerated]
		public void W9RuTdj8qIo(out int P_0, out int P_1, out bool P_2, out bool P_3)
		{
			P_0 = vAnuTe8NPLJ();
			P_1 = VPDuT7MwPq7();
			P_2 = b4duT3bt1hO();
			P_3 = Mt2uTI6phhG();
		}

		static Ambiguous()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope47_0
	{
		public FightResult F3KuTAkQsuB;

		static CallbackScope47_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope49_0
	{
		public AttackResInfo OVIuTztHH4D;

		static CallbackScope49_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope50_0
	{
		public Pet eFAuAyg4QSn;

		static CallbackScope50_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope51_0
	{
		public Pet WlyuAHbD352;

		static CallbackScope51_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope52_0
	{
		public int k6WuAusBXal;

		static CallbackScope52_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope54_0
	{
		public uint xrnuAPBVjHi;

		static CallbackScope54_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint Species = 2900u;

	public const uint Lemon = 3768u;

	public const uint Smash = 3769u;

	public const uint DoubleIce = 3770u;

	public const uint Snow = 3771u;

	public const ushort Talent = 115;

	private readonly CombatModel dpgHeKbM8GZ;

	private readonly Dictionary<Pet, TwinIceCounterState> YBaHePqLdia;

	private readonly Dictionary<uint, byte> aaPHeGqByBc;

	private readonly HashSet<Pet> malHe6u8Dce;

	private readonly Dictionary<Pet, int> YsMHeoe40GW;

	private readonly Dictionary<Pet, byte[]> GrAHeMpCIyO;

	private readonly HashSet<Pet> MZPHeS89jVy;

	private readonly Dictionary<uint, AttackResInfo> VC4Hexonsg5;

	private readonly HashSet<uint> P2jHecd9b9k;

	private readonly HashSet<string> JivHerA8FN3;

	private readonly HashSet<string> xiaHe5RXY5B;

	private readonly HashSet<Pet> WhFHeLNWhta;

	private readonly HashSet<Pet> sorHe89VLY5;

	private readonly Dictionary<Pet, Ambiguous> r8rHeOsZ2fi;

	private readonly HashSet<string> pXSHeD0op5s;

	private readonly Dictionary<Pet, uint> uGaHeJgL6BH;

	private uint RlTHedk7r7W;

	private uint QcbHeYmHd6j;

	public TwinIceMechanics(CombatModel model)
	{
		YBaHePqLdia = new Dictionary<Pet, TwinIceCounterState>();
		aaPHeGqByBc = new Dictionary<uint, byte>();
		malHe6u8Dce = new HashSet<Pet>();
		YsMHeoe40GW = new Dictionary<Pet, int>();
		GrAHeMpCIyO = new Dictionary<Pet, byte[]>();
		MZPHeS89jVy = new HashSet<Pet>();
		VC4Hexonsg5 = new Dictionary<uint, AttackResInfo>();
		P2jHecd9b9k = new HashSet<uint>();
		JivHerA8FN3 = new HashSet<string>(StringComparer.Ordinal);
		xiaHe5RXY5B = new HashSet<string>(StringComparer.Ordinal);
		WhFHeLNWhta = new HashSet<Pet>();
		sorHe89VLY5 = new HashSet<Pet>();
		r8rHeOsZ2fi = new Dictionary<Pet, Ambiguous>();
		pXSHeD0op5s = new HashSet<string>(StringComparer.Ordinal);
		uGaHeJgL6BH = new Dictionary<Pet, uint>();
		dpgHeKbM8GZ = model;
	}

	private bool x48H4QIx2xX(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != dpgHeKbM8GZ.MyUin)
			{
				return P_0 == dpgHeKbM8GZ.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? rKgH4NGZstO(Pet P_0)
	{
		if (P_0.CCQuTETeGKu() != dpgHeKbM8GZ.MyUin)
		{
			if (P_0.CCQuTETeGKu() != dpgHeKbM8GZ.RivalUin)
			{
				return null;
			}
			return BattleState.Find(dpgHeKbM8GZ.RivalSpirits, P_0.oWtuTPiYGeC());
		}
		return BattleState.Find(dpgHeKbM8GZ.MySpirits, P_0.oWtuTPiYGeC());
	}

	private bool AKpH42B3yQE(Pet P_0)
	{
		SpiritState spiritState = rKgH4NGZstO(P_0);
		if (spiritState != null)
		{
			if (spiritState.Id != 2900 && !BloodRules.HasAwakenedTalent(spiritState, 115))
			{
				return spiritState.SkillIds.Any((ushort id) => (uint)id >= 3768u && (uint)id <= 3771u);
			}
			return true;
		}
		return false;
	}

	private static bool yTaH49Vkt2y(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Count > 0;
		}
		return true;
	}

	private static bool WfWH4kaTorm(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect af)
			{
				if (af.HpVar.HitTimes <= 0 && (af.IsPp || af.HpVar.HpV == 0) && af.BuffVars.Count <= 0 && af.ImmunityVars.Count <= 0)
				{
					SpiritProps proVars = af.ProVars;
					return (object)proVars == null || proVars.Pa != 0 || proVars.Pd != 0 || proVars.Ma != 0 || proVars.Md != 0 || proVars.Ve != 0 || proVars.Sp != 0 || proVars.Dp != 0 || proVars.Crit != 0;
				}
				return true;
			});
		}
		return true;
	}

	internal static bool Gp7H4pQCmfo(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 3768 && P_0.SkillType == 1 && P_0.IsHurt && !P_0.IsMiss)
		{
			List<AttackAffect> attackAffects = P_0.AttackAffects;
			if (attackAffects != null && attackAffects.Count == 0)
			{
				return (P_0.MyImbuff & 0x8000) != 0;
			}
		}
		return false;
	}

	private bool vpdH4srJFVj(Pet P_0, uint P_1)
	{
		if (YBaHePqLdia.TryGetValue(P_0, out var value))
		{
			return value.kXkuTrZpCqa >= P_1;
		}
		return false;
	}

	public void Reset()
	{
		foreach (SpiritState item in dpgHeKbM8GZ.MySpirits.Concat(dpgHeKbM8GZ.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("twin/", StringComparison.Ordinal)).ToArray();
			string[] array2 = array;
			foreach (string key in array2)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
		pXSHeD0op5s.Clear();
		uGaHeJgL6BH.Clear();
		YBaHePqLdia.Clear();
		aaPHeGqByBc.Clear();
		malHe6u8Dce.Clear();
		YsMHeoe40GW.Clear();
		GrAHeMpCIyO.Clear();
		MZPHeS89jVy.Clear();
		VC4Hexonsg5.Clear();
		P2jHecd9b9k.Clear();
		JivHerA8FN3.Clear();
		xiaHe5RXY5B.Clear();
		WhFHeLNWhta.Clear();
		sorHe89VLY5.Clear();
		r8rHeOsZ2fi.Clear();
		RlTHedk7r7W = (QcbHeYmHd6j = 0u);
	}

	public void Begin()
	{
		PbGH4TXx1xg();
		WaQH4Aki4Dw(dpgHeKbM8GZ.MyUin, (byte)dpgHeKbM8GZ.MyActiveIndex);
		WaQH4Aki4Dw(dpgHeKbM8GZ.RivalUin, (byte)dpgHeKbM8GZ.RivalActiveIndex);
		M88HeELvVWJ();
	}

	private void PbGH4TXx1xg()
	{
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(dpgHeKbM8GZ.MyUin, dpgHeKbM8GZ.MySpirits),
			(dpgHeKbM8GZ.RivalUin, dpgHeKbM8GZ.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				if (item.PpKnown)
				{
					GrAHeMpCIyO.TryAdd(new Pet(p_, (byte)item.Index), (byte[])item.Pps.Clone());
				}
			}
		}
	}

	private void WaQH4Aki4Dw(uint P_0, byte P_1)
	{
		Pet pet = new Pet(P_0, P_1);
		bool flag = !x48H4QIx2xX(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = rKgH4NGZstO(pet);
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = aaPHeGqByBc.GetValueOrDefault(P_0);
		if (valueOrDefault != P_1)
		{
			if (valueOrDefault > 0 && YBaHePqLdia.TryGetValue(new Pet(P_0, valueOrDefault), out var value))
			{
				value.j8TuTxmNElf = 0;
				value.NK6uT5EOrV7 = 0u;
			}
			aaPHeGqByBc[P_0] = P_1;
			if (AKpH42B3yQE(pet))
			{
				YBaHePqLdia.TryAdd(pet, new TwinIceCounterState());
			}
		}
	}

	private bool ChFH41tGTsC(AttackResInfo P_0)
	{
		if (P_0.SkillType != 2 && uGaHeJgL6BH.ContainsKey(new Pet(P_0.OffenseId, P_0.OffenseIndex)))
		{
			return aaPHeGqByBc.GetValueOrDefault(P_0.OffenseId) != P_0.OffenseIndex;
		}
		return false;
	}

	private void uTFH4fJaJq7(uint P_0, byte P_1, byte P_2)
	{
		bool flag = !x48H4QIx2xX(P_0);
		if (!flag)
		{
			bool flag2 = ((P_2 < 1 || P_2 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = rKgH4NGZstO(new Pet(P_0, P_2));
		if (spiritState != null && spiritState.Id != 0)
		{
			if (P_1 != P_2)
			{
				uGaHeJgL6BH[new Pet(P_0, P_1)] = Math.Max(RlTHedk7r7W, dpgHeKbM8GZ.Round) + 1;
			}
			uGaHeJgL6BH.Remove(new Pet(P_0, P_2));
			WaQH4Aki4Dw(P_0, P_2);
		}
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		if (!aaPHeGqByBc.ContainsKey(cs.Id))
		{
			aaPHeGqByBc[cs.Id] = cs.OldIndex;
		}
		uTFH4fJaJq7(cs.Id, cs.OldIndex, cs.NewIndex);
		M88HeELvVWJ();
	}

	internal byte M4CH4zCHf7O(uint P_0)
	{
		return aaPHeGqByBc.GetValueOrDefault(P_0);
	}

	public bool BeginDecision(uint round)
	{
		QcbHeYmHd6j = Math.Max(QcbHeYmHd6j, round);
		return M88HeELvVWJ();
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		CallbackScope47_0 CS_0024_003C_003E8__locals8 = new CallbackScope47_0();
		CS_0024_003C_003E8__locals8.F3KuTAkQsuB = result;
		if (CS_0024_003C_003E8__locals8.F3KuTAkQsuB.Round < RlTHedk7r7W || CS_0024_003C_003E8__locals8.F3KuTAkQsuB.Round < dpgHeKbM8GZ.Round || (YBaHePqLdia.Count == 0 && malHe6u8Dce.Count == 0 && !dpgHeKbM8GZ.MySpirits.Concat(dpgHeKbM8GZ.RivalSpirits).Any((SpiritState s) => s.TalentId == 115 || s.Id == 2900 || s.SkillIds.Any((ushort id) => (uint)id >= 3768u && (uint)id <= 3771u))))
		{
			return;
		}
		if (aaPHeGqByBc.Count == 0)
		{
			Begin();
		}
		if (CS_0024_003C_003E8__locals8.F3KuTAkQsuB.Round != RlTHedk7r7W)
		{
			foreach (KeyValuePair<Pet, Ambiguous> item in r8rHeOsZ2fi)
			{
				if (YBaHePqLdia.TryGetValue(item.Key, out var value))
				{
					value.kXkuTrZpCqa = Math.Max(value.kXkuTrZpCqa, RlTHedk7r7W + 4);
				}
			}
			pXSHeD0op5s.Clear();
			Pet[] array = uGaHeJgL6BH.Where(delegate(KeyValuePair<Pet, uint> x)
			{
				KeyValuePair<Pet, uint> keyValuePair = x;
				return keyValuePair.Value < CS_0024_003C_003E8__locals8.F3KuTAkQsuB.Round;
			}).Select(delegate(KeyValuePair<Pet, uint> x)
			{
				KeyValuePair<Pet, uint> keyValuePair = x;
				return keyValuePair.Key;
			}).ToArray();
			Pet[] array2 = array;
			foreach (Pet key in array2)
			{
				uGaHeJgL6BH.Remove(key);
			}
			RlTHedk7r7W = CS_0024_003C_003E8__locals8.F3KuTAkQsuB.Round;
			VC4Hexonsg5.Clear();
			P2jHecd9b9k.Clear();
			JivHerA8FN3.Clear();
			xiaHe5RXY5B.Clear();
			WhFHeLNWhta.Clear();
			sorHe89VLY5.Clear();
			r8rHeOsZ2fi.Clear();
			YsMHeoe40GW.Clear();
			PbGH4TXx1xg();
			(uint, List<SpiritState>)[] array3 = new(uint, List<SpiritState>)[2]
			{
				(dpgHeKbM8GZ.MyUin, dpgHeKbM8GZ.MySpirits),
				(dpgHeKbM8GZ.RivalUin, dpgHeKbM8GZ.RivalSpirits)
			};
			for (int num2 = 0; num2 < array3.Length; num2++)
			{
				(uint, List<SpiritState>) tuple = array3[num2];
				var (p_, _) = tuple;
				foreach (SpiritState item2 in tuple.Item2)
				{
					Pet key2 = new Pet(p_, (byte)item2.Index);
					YsMHeoe40GW[key2] = item2.Hp;
				}
			}
		}
		foreach (AttackResInfo item3 in CS_0024_003C_003E8__locals8.F3KuTAkQsuB.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			bool flag = !x48H4QIx2xX(item3.OffenseId) || ChFH41tGTsC(item3);
			if (!flag)
			{
				byte skillType = item3.SkillType;
				bool flag2 = ((skillType < 1 || skillType > 4) ? true : false);
				flag = flag2;
			}
			if (!flag && (item3.SkillType != 1 || item3.SkillId != 3768 || !vpdH4srJFVj(new Pet(item3.OffenseId, item3.OffenseIndex), RlTHedk7r7W)) && !VC4Hexonsg5.TryAdd(item3.OffenseId, item3))
			{
				AttackResInfo attackResInfo = VC4Hexonsg5[item3.OffenseId];
				if (attackResInfo != null && attackResInfo.SkillType == item3.SkillType && attackResInfo.OffenseIndex == item3.OffenseIndex && attackResInfo.SkillId == item3.SkillId && !yTaH49Vkt2y(attackResInfo) && yTaH49Vkt2y(item3))
				{
					VC4Hexonsg5[item3.OffenseId] = item3;
				}
			}
		}
		foreach (FightBlock block in CS_0024_003C_003E8__locals8.F3KuTAkQsuB.Blocks)
		{
			if (block.Value is BuffAffect buffAffect)
			{
				KMXHebciao0(buffAffect.Id, buffAffect.Index, buffAffect.HpVar);
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					KMXHebciao0(other.Id, other.Index, other.HpVar);
				}
				continue;
			}
			if (!(block.Value is AttackResInfo attackResInfo2) || !x48H4QIx2xX(attackResInfo2.OffenseId) || !JivHerA8FN3.Add(JsonSerializer.Serialize(attackResInfo2)))
			{
				continue;
			}
			if (attackResInfo2.SkillType != 5 && pXSHeD0op5s.Add(JsonSerializer.Serialize(new { attackResInfo2.OffenseId, attackResInfo2.OffenseIndex, attackResInfo2.SkillType, attackResInfo2.SkillId, attackResInfo2.DefenseId, attackResInfo2.DefenseIndex })))
			{
				if (attackResInfo2.SkillType != 2)
				{
					if (!uGaHeJgL6BH.ContainsKey(new Pet(attackResInfo2.OffenseId, attackResInfo2.OffenseIndex)))
					{
						WaQH4Aki4Dw(attackResInfo2.OffenseId, attackResInfo2.OffenseIndex);
					}
				}
				else
				{
					uint skillId = attackResInfo2.SkillId;
					if (skillId >= 1 && skillId <= 6)
					{
						uTFH4fJaJq7(attackResInfo2.OffenseId, attackResInfo2.OffenseIndex, (byte)attackResInfo2.SkillId);
					}
				}
				if (!uGaHeJgL6BH.ContainsKey(new Pet(attackResInfo2.DefenseId, attackResInfo2.DefenseIndex)))
				{
					WaQH4Aki4Dw(attackResInfo2.DefenseId, attackResInfo2.DefenseIndex);
				}
			}
			Pet pet = new Pet(attackResInfo2.OffenseId, attackResInfo2.OffenseIndex);
			TwinIceCounterState value2;
			bool flag3 = YBaHePqLdia.TryGetValue(pet, out value2);
			int num3 = ((attackResInfo2.SkillId == 3768 && attackResInfo2.SkillType == 1 && !ChFH41tGTsC(attackResInfo2) && !P2jHecd9b9k.Contains(attackResInfo2.OffenseId)) ? (cXAHegxnavA(attackResInfo2) ? 1 : 0) : 0);
			bool flag4 = (byte)num3 != 0;
			int num4;
			if (Gp7H4pQCmfo(attackResInfo2) && value2?.NK6uT5EOrV7 >= RlTHedk7r7W && YsMHeoe40GW.GetValueOrDefault(pet) > 0 && P2jHecd9b9k.Contains(attackResInfo2.OffenseId))
			{
				AttackResInfo valueOrDefault = VC4Hexonsg5.GetValueOrDefault(attackResInfo2.OffenseId);
				if (valueOrDefault != null && valueOrDefault.SkillType == 1 && valueOrDefault.OffenseIndex == attackResInfo2.OffenseIndex && valueOrDefault.SkillId != 3768)
				{
					num4 = ((attackResInfo2.OffenseId != dpgHeKbM8GZ.MyUin || !dpgHeKbM8GZ.GetActionRequestTracker().HasMatchingAck(RlTHedk7r7W, attackResInfo2.OffenseIndex, 3768u)) ? 1 : 0);
					goto IL_0ef5;
				}
			}
			num4 = 0;
			goto IL_0ef5;
			IL_0ef5:
			bool flag5 = (byte)num4 != 0;
			bool flag6 = attackResInfo2.SkillId == 3768 && flag3 && (flag5 || (attackResInfo2.SkillType == 1 && yTaH49Vkt2y(attackResInfo2)) || (attackResInfo2.SkillType == 5 && vpdH4srJFVj(pet, RlTHedk7r7W) && WfWH4kaTorm(attackResInfo2))) && !ChFH41tGTsC(attackResInfo2) && aaPHeGqByBc.GetValueOrDefault(attackResInfo2.OffenseId) == attackResInfo2.OffenseIndex;
			bool flag7 = attackResInfo2.SkillId == 3768 && flag3 && vpdH4srJFVj(pet, RlTHedk7r7W);
			if (flag7)
			{
				byte skillType2 = attackResInfo2.SkillType;
				bool flag8 = ((skillType2 == 1 || skillType2 == 5) ? true : false);
				flag7 = flag8;
			}
			bool flag9 = flag7 && !flag4;
			if (flag6 && (WhFHeLNWhta.Add(pet) || flag4))
			{
				if (flag9)
				{
					if (attackResInfo2.SkillType == 1 && !P2jHecd9b9k.Contains(attackResInfo2.OffenseId))
					{
						r8rHeOsZ2fi[pet] = new Ambiguous(value2.j8TuTxmNElf, value2.MPEuTc2RqT1, !attackResInfo2.IsMiss);
						value2.j8TuTxmNElf = ((!attackResInfo2.IsMiss) ? 1 : 0);
						value2.MPEuTc2RqT1 = ((!attackResInfo2.IsMiss) ? Math.Min(5, value2.MPEuTc2RqT1 + 1) : 0);
					}
					else
					{
						value2.j8TuTxmNElf = ((!attackResInfo2.IsMiss) ? Math.Min(5, value2.j8TuTxmNElf + 1) : 0);
						value2.MPEuTc2RqT1 = ((!attackResInfo2.IsMiss) ? Math.Min(5, value2.MPEuTc2RqT1 + 1) : 0);
					}
				}
				else if (attackResInfo2.SkillType == 1 && !ChFH41tGTsC(attackResInfo2) && !P2jHecd9b9k.Contains(attackResInfo2.OffenseId))
				{
					r8rHeOsZ2fi.Remove(pet);
					P2jHecd9b9k.Add(attackResInfo2.OffenseId);
					value2.j8TuTxmNElf = (value2.MPEuTc2RqT1 = ((!attackResInfo2.IsMiss) ? 1 : 0));
					value2.kXkuTrZpCqa = (value2.NK6uT5EOrV7 = RlTHedk7r7W + 4);
					orXHeHW3J7V(pet, attackResInfo2);
				}
			}
			else if (flag6 && attackResInfo2.SkillType == 1 && flag9 && !P2jHecd9b9k.Contains(attackResInfo2.OffenseId) && !r8rHeOsZ2fi.ContainsKey(pet))
			{
				r8rHeOsZ2fi[pet] = new Ambiguous(value2.j8TuTxmNElf, value2.MPEuTc2RqT1, !attackResInfo2.IsMiss, P_3: true);
				value2.j8TuTxmNElf = Math.Min(value2.j8TuTxmNElf, (!attackResInfo2.IsMiss) ? 1 : 0);
				value2.MPEuTc2RqT1 = Math.Max(value2.MPEuTc2RqT1, (!attackResInfo2.IsMiss) ? 1 : 0);
			}
			if (!ChFH41tGTsC(attackResInfo2) && VC4Hexonsg5.TryGetValue(attackResInfo2.OffenseId, out var value3) && value3.SkillType == attackResInfo2.SkillType && value3.OffenseIndex == attackResInfo2.OffenseIndex && value3.SkillId == attackResInfo2.SkillId)
			{
				byte skillType3 = attackResInfo2.SkillType;
				if (skillType3 >= 1 && skillType3 <= 4 && (attackResInfo2.SkillType != 1 || yTaH49Vkt2y(attackResInfo2) || (attackResInfo2.SkillId == 1426 && attackResInfo2.AttackAffects.Count == 0)) && P2jHecd9b9k.Add(attackResInfo2.OffenseId))
				{
					if (r8rHeOsZ2fi.Remove(pet, out var value4) && flag3)
					{
						value2.j8TuTxmNElf = (value4.Mt2uTI6phhG() ? value4.vAnuTe8NPLJ() : (value4.b4duT3bt1hO() ? Math.Min(5, value4.vAnuTe8NPLJ() + 1) : 0));
						value2.MPEuTc2RqT1 = (value4.Mt2uTI6phhG() ? value4.VPDuT7MwPq7() : (value4.b4duT3bt1hO() ? Math.Min(5, value4.VPDuT7MwPq7() + 1) : 0));
					}
					if (flag3 && attackResInfo2.SkillId == 3771 && attackResInfo2.SkillType == 1 && !attackResInfo2.IsMiss)
					{
						value2.JTYuTLppx9q = RlTHedk7r7W + 4;
					}
				}
			}
			if (flag6 && !sorHe89VLY5.Contains(pet) && GFVHe0j4Gjt(pet, value2))
			{
				sorHe89VLY5.Add(pet);
			}
			foreach (AttackAffect attackAffect in attackResInfo2.AttackAffects)
			{
				if (attackAffect.IsPp && x48H4QIx2xX(attackAffect.Id))
				{
					Pet pet2 = new Pet(attackAffect.Id, attackAffect.Index);
					GrAHeMpCIyO[pet2] = (byte[])attackAffect.PpVar.Clone();
					MZPHeS89jVy.Remove(pet2);
				}
				if (!xiaHe5RXY5B.Add(JsonSerializer.Serialize(new { attackResInfo2.OffenseId, attackResInfo2.OffenseIndex, attackResInfo2.SkillType, attackResInfo2.SkillId, attackAffect.Id, attackAffect.Index, attackAffect.IsPp, attackAffect.HpVar, attackAffect.HasAllHp, attackAffect.AllSpiritsHp })))
				{
					continue;
				}
				KMXHebciao0(attackAffect.Id, attackAffect.Index, attackAffect.HpVar, attackAffect.IsPp);
				if (attackAffect.HasAllHp)
				{
					for (int num5 = 0; num5 < attackAffect.AllSpiritsHp.Count && num5 < 6; num5++)
					{
						YsMHeoe40GW[new Pet(attackAffect.Id, (byte)(num5 + 1))] = attackAffect.AllSpiritsHp[num5];
					}
				}
			}
		}
		M88HeELvVWJ();
		trace?.Invoke($"twin-ice round={RlTHedk7r7W} sources={YBaHePqLdia.Count} ice={malHe6u8Dce.Count}");
	}

	private void KMXHebciao0(uint P_0, byte P_1, HpVar P_2, bool P_3 = false)
	{
		if (P_2.HitTimes > 0 || (!P_3 && P_2.HpV != 0))
		{
			YsMHeoe40GW[new Pet(P_0, P_1)] = P_2.HpLeft;
		}
	}

	internal static bool M27HeyomTyr(AttackResInfo P_0)
	{
		CallbackScope49_0 CS_0024_003C_003E8__locals4 = new CallbackScope49_0();
		CS_0024_003C_003E8__locals4.OVIuTztHH4D = P_0;
		return CS_0024_003C_003E8__locals4.OVIuTztHH4D.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals4.OVIuTztHH4D.OffenseId && af.Index == CS_0024_003C_003E8__locals4.OVIuTztHH4D.OffenseIndex && (!af.IsPp || af.HpVar.HitTimes > 0) && af.HpVar.HpV > 0);
	}

	private bool cXAHegxnavA(AttackResInfo P_0)
	{
		CallbackScope50_0 CS_0024_003C_003E8__locals6 = new CallbackScope50_0();
		if (P_0.SkillType == 1 && P_0.SkillId == 3768)
		{
			CS_0024_003C_003E8__locals6.eFAuAyg4QSn = new Pet(P_0.OffenseId, P_0.OffenseIndex);
			if (!M27HeyomTyr(P_0))
			{
				if (!MZPHeS89jVy.Contains(CS_0024_003C_003E8__locals6.eFAuAyg4QSn) && GrAHeMpCIyO.TryGetValue(CS_0024_003C_003E8__locals6.eFAuAyg4QSn, out var value))
				{
					SpiritState spiritState = rKgH4NGZstO(CS_0024_003C_003E8__locals6.eFAuAyg4QSn);
					if (spiritState != null)
					{
						int num = Array.IndexOf(spiritState.SkillIds, (ushort)3768);
						byte[] array = P_0.AttackAffects.LastOrDefault((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals6.eFAuAyg4QSn.CCQuTETeGKu() && af.Index == CS_0024_003C_003E8__locals6.eFAuAyg4QSn.oWtuTPiYGeC() && af.IsPp)?.PpVar;
						if (num >= 0 && num < value.Length && array != null && num < array.Length)
						{
							return array[num] < value[num];
						}
						return false;
					}
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void orXHeHW3J7V(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope51_0 CS_0024_003C_003E8__locals4 = new CallbackScope51_0();
		CS_0024_003C_003E8__locals4.WlyuAHbD352 = P_0;
		if (!P_1.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals4.WlyuAHbD352.CCQuTETeGKu() && af.Index == CS_0024_003C_003E8__locals4.WlyuAHbD352.oWtuTPiYGeC() && af.IsPp))
		{
			MZPHeS89jVy.Add(CS_0024_003C_003E8__locals4.WlyuAHbD352);
		}
	}

	private bool GFVHe0j4Gjt(Pet P_0, TwinIceCounterState P_1)
	{
		uint num = ((P_0.CCQuTETeGKu() == dpgHeKbM8GZ.MyUin) ? dpgHeKbM8GZ.RivalUin : dpgHeKbM8GZ.MyUin);
		byte valueOrDefault = aaPHeGqByBc.GetValueOrDefault(num);
		bool flag = !x48H4QIx2xX(num);
		if (!flag)
		{
			bool flag2 = ((valueOrDefault < 1 || valueOrDefault > 6) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			if (valueOrDefault == 6)
			{
				return false;
			}
			List<SpiritState> source = ((num == dpgHeKbM8GZ.MyUin) ? dpgHeKbM8GZ.MySpirits : dpgHeKbM8GZ.RivalSpirits);
			CallbackScope52_0 CS_0024_003C_003E8__locals5 = new CallbackScope52_0();
			CS_0024_003C_003E8__locals5.k6WuAusBXal = valueOrDefault;
			SpiritState spiritState;
			Pet pet;
			while (true)
			{
				if (CS_0024_003C_003E8__locals5.k6WuAusBXal < 6)
				{
					spiritState = source.FirstOrDefault((SpiritState s) => s.Index == CS_0024_003C_003E8__locals5.k6WuAusBXal);
					if (spiritState == null)
					{
						if (source.Any((SpiritState s) => s.Index > CS_0024_003C_003E8__locals5.k6WuAusBXal))
						{
							P_1.VBpuT8qahIQ = true;
						}
						return false;
					}
					pet = new Pet(num, (byte)spiritState.Index);
					if (spiritState.Id == 0 || !YsMHeoe40GW.TryGetValue(pet, out var value) || (value == 0 && spiritState.MaxHp == 0))
					{
						P_1.VBpuT8qahIQ = true;
						return false;
					}
					if (value > 0 && !malHe6u8Dce.Contains(pet))
					{
						break;
					}
					CS_0024_003C_003E8__locals5.k6WuAusBXal++;
					continue;
				}
				return false;
			}
			malHe6u8Dce.Add(pet);
			spiritState.TalentDisplayMarks["twin/ice"] = new TalentDisplayMark("ice_mark", "冰雪", null, HoverOnly: false, "冰雪");
			return true;
		}
		P_1.VBpuT8qahIQ = true;
		return false;
	}

	private bool M88HeELvVWJ()
	{
		bool result = false;
		foreach (KeyValuePair<Pet, TwinIceCounterState> yBaHePqLdium in YBaHePqLdia)
		{
			Pet key = yBaHePqLdium.Key;
			TwinIceCounterState value = yBaHePqLdium.Value;
			SpiritState spiritState = rKgH4NGZstO(key);
			if (spiritState != null)
			{
				string text = PetSlotListFormatter.TmTgCsfTxWl(value.j8TuTxmNElf, value.MPEuTc2RqT1) + "层";
				StringBuilder stringBuilder = new StringBuilder("冰晶 ").Append(text);
				uint num = Math.Max(RlTHedk7r7W, QcbHeYmHd6j);
				int num2 = ((QcbHeYmHd6j > RlTHedk7r7W) ? 1 : 0);
				int num3 = Math.Max(0, (int)(value.kXkuTrZpCqa - num) + num2);
				if (num3 > 0)
				{
					stringBuilder.Append("\n柠檬吹雪 ").Append((value.NK6uT5EOrV7 == value.kXkuTrZpCqa) ? "" : "≤").Append(num3)
						.Append("回合");
				}
				int num4 = Math.Max(0, (int)(value.JTYuTLppx9q - num) - ((QcbHeYmHd6j <= RlTHedk7r7W) ? 1 : 0));
				if (num4 > 0)
				{
					stringBuilder.Append("\n柠檬必中 ").Append(num4).Append("回合");
				}
				TalentDisplayMark talentDisplayMark = new TalentDisplayMark("twin_sonata", stringBuilder.ToString(), null, HoverOnly: true, "冰晶 " + text);
				if (!spiritState.TalentDisplayMarks.TryGetValue("twin/self", out var value2) || value2 != talentDisplayMark)
				{
					spiritState.TalentDisplayMarks["twin/self"] = talentDisplayMark;
					result = true;
				}
			}
		}
		return result;
	}

	internal (int, int, int)? OWxHeuKXdtK(uint P_0, byte P_1)
	{
		CallbackScope54_0 CS_0024_003C_003E8__locals3 = new CallbackScope54_0();
		CS_0024_003C_003E8__locals3.xrnuAPBVjHi = P_0;
		if (!YBaHePqLdia.TryGetValue(new Pet(CS_0024_003C_003E8__locals3.xrnuAPBVjHi, P_1), out var value))
		{
			return null;
		}
		return (value.j8TuTxmNElf, value.MPEuTc2RqT1, malHe6u8Dce.Count((Pet p) => p.CCQuTETeGKu() != CS_0024_003C_003E8__locals3.xrnuAPBVjHi));
	}

	static TwinIceMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
