using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class DianaMoonEclipseMechanics
{
	private  struct Pet : IEquatable<Pet>
	{
		[CompilerGenerated]
		private  uint n3eElDMtGa9;

		[CompilerGenerated]
		private  byte lHkElJwB06G;

		public Pet(uint P_0, byte P_1)
		{
			n3eElDMtGa9 = P_0;
			lHkElJwB06G = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint MO4ElcOlsSE()
		{
			return n3eElDMtGa9;
		}

		[SpecialName]
		[CompilerGenerated]
		public void V15Elr61Xhv(uint P_0)
		{
			n3eElDMtGa9 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte BHjElLJGAuV()
		{
			return lHkElJwB06G;
		}

		[SpecialName]
		[CompilerGenerated]
		public void yLHEl8awRFp(byte P_0)
		{
			lHkElJwB06G = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (V1HElSi2ooG(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool V1HElSi2ooG(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(MO4ElcOlsSE().ToString());
			P_0.Append(", Index = ");
			P_0.Append(BHjElLJGAuV().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(n3eElDMtGa9) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(lHkElJwB06G);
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
			if (EqualityComparer<uint>.Default.Equals(n3eElDMtGa9, P_0.n3eElDMtGa9))
			{
				return EqualityComparer<byte>.Default.Equals(lHkElJwB06G, P_0.lHkElJwB06G);
			}
			return false;
		}

		[CompilerGenerated]
		public void vRXElx9hU7V(out uint P_0, out byte P_1)
		{
			P_0 = MO4ElcOlsSE();
			P_1 = BHjElLJGAuV();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public readonly struct Readout : IEquatable<Readout>
	{
		[CompilerGenerated]
		private readonly int aqLElYwn1bF;

		[CompilerGenerated]
		private readonly int f62El4qFHqb;

		public int Min
		{
			[CompilerGenerated]
			get
			{
				return aqLElYwn1bF;
			}
			[CompilerGenerated]
			init
			{
				aqLElYwn1bF = value;
			}
		}

		public int Max
		{
			[CompilerGenerated]
			get
			{
				return f62El4qFHqb;
			}
			[CompilerGenerated]
			init
			{
				f62El4qFHqb = value;
			}
		}

		public Readout(int Min, int Max)
		{
			aqLElYwn1bF = Min;
			f62El4qFHqb = Max;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Readout");
			stringBuilder.Append(" { ");
			if (GE4EldgekVd(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool GE4EldgekVd(StringBuilder P_0)
		{
			P_0.Append("Min = ");
			P_0.Append(Min.ToString());
			P_0.Append(", Max = ");
			P_0.Append(Max.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Readout left, Readout right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(Readout left, Readout right)
		{
			return left.Equals(right);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(aqLElYwn1bF) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(f62El4qFHqb);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is Readout)
			{
				return Equals((Readout)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Readout other)
		{
			if (EqualityComparer<int>.Default.Equals(aqLElYwn1bF, other.aqLElYwn1bF))
			{
				return EqualityComparer<int>.Default.Equals(f62El4qFHqb, other.f62El4qFHqb);
			}
			return false;
		}

		[CompilerGenerated]
		public void Deconstruct(out int Min, out int Max)
		{
			Min = this.Min;
			Max = this.Max;
		}

		static Readout()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope29_0
	{
		public uint jdQElW5l4VL;

		public CallbackScope29_0()
		{
		}

		static CallbackScope29_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel pdegQ9Hgeee;

	public const uint Species = 2665u;

	public const uint Jade = 2379u;

	public const uint Clear = 2380u;

	public const uint Emerald = 2381u;

	public const string Key = "diana_eclipse";

	public const string DictionaryKey = "diana/eclipse";

	private readonly Dictionary<Pet, Readout> E0sgQkUw29a;

	private readonly Dictionary<Pet, byte> pIvgQpb53uD;

	private readonly Dictionary<uint, byte> uK0gQsxRYkS;

	private readonly Dictionary<Pet, uint> tRTgQT30wpn;

	private readonly Dictionary<string, int> iMJgQAW9s0j;

	private readonly HashSet<string> KcrgQ1bUMh7;

	private uint pa1gQf2aJlH;

	private bool FE1gQzf59yo;

	private bool W8wgNbNuNFO;

	public DianaMoonEclipseMechanics(CombatModel model)
	{
		pdegQ9Hgeee = model;
		E0sgQkUw29a = new Dictionary<Pet, Readout>();
		pIvgQpb53uD = new Dictionary<Pet, byte>();
		uK0gQsxRYkS = new Dictionary<uint, byte>();
		tRTgQT30wpn = new Dictionary<Pet, uint>();
		iMJgQAW9s0j = new Dictionary<string, int>(StringComparer.Ordinal);
		KcrgQ1bUMh7 = new HashSet<string>(StringComparer.Ordinal);
	}

	private bool ODJgQZNgHIA(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != pdegQ9Hgeee.MyUin)
			{
				return P_0 == pdegQ9Hgeee.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? d7NgQUTZX96(Pet P_0)
	{
		if (ODJgQZNgHIA(P_0.MO4ElcOlsSE()))
		{
			return BattleState.Find((P_0.MO4ElcOlsSE() == pdegQ9Hgeee.MyUin) ? pdegQ9Hgeee.MySpirits : pdegQ9Hgeee.RivalSpirits, P_0.BHjElLJGAuV());
		}
		return null;
	}

	private bool BckgQm8POkS(Pet P_0)
	{
		SpiritState? spiritState = d7NgQUTZX96(P_0);
		if (spiritState == null)
		{
			return false;
		}
		return spiritState.Id == 2665;
	}

	private bool lfYgQtQcFQA()
	{
		if (!pdegQ9Hgeee.MySpirits.Any((SpiritState sp) => sp.Id == 2665))
		{
			return pdegQ9Hgeee.RivalSpirits.Any((SpiritState sp) => sp.Id == 2665);
		}
		return true;
	}

	private Readout BO3gQwgi2L3(Pet P_0)
	{
		if (!E0sgQkUw29a.TryGetValue(P_0, out var value))
		{
			value = (E0sgQkUw29a[P_0] = ((W8wgNbNuNFO && pa1gQf2aJlH == 0) ? new Readout(0, 0) : new Readout(0, 10)));
		}
		return value;
	}

	public void Reset()
	{
		foreach (SpiritState item in pdegQ9Hgeee.MySpirits.Concat(pdegQ9Hgeee.RivalSpirits))
		{
			item.TalentDisplayMarks.Remove("diana/eclipse");
		}
		E0sgQkUw29a.Clear();
		pIvgQpb53uD.Clear();
		uK0gQsxRYkS.Clear();
		tRTgQT30wpn.Clear();
		iMJgQAW9s0j.Clear();
		KcrgQ1bUMh7.Clear();
		pa1gQf2aJlH = 0u;
		FE1gQzf59yo = (W8wgNbNuNFO = false);
	}

	public void Begin()
	{
		if (FE1gQzf59yo)
		{
			return;
		}
		FE1gQzf59yo = true;
		W8wgNbNuNFO = pdegQ9Hgeee.Round == 0 && pdegQ9Hgeee.StartedAt != default(DateTime);
		uK0gQsxRYkS[pdegQ9Hgeee.MyUin] = (byte)pdegQ9Hgeee.MyActiveIndex;
		uK0gQsxRYkS[pdegQ9Hgeee.RivalUin] = (byte)pdegQ9Hgeee.RivalActiveIndex;
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(pdegQ9Hgeee.MyUin, pdegQ9Hgeee.MySpirits),
			(pdegQ9Hgeee.RivalUin, pdegQ9Hgeee.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (num2, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				if (item.Id == 2665)
				{
					BO3gQwgi2L3(new Pet(num2, (byte)item.Index));
				}
			}
		}
		WV5gQhMwGpG(pdegQ9Hgeee.Round);
		VvZgQ2eKBcW();
	}

	private byte uBAgQCHYhCS(Pet P_0)
	{
		int num = 4;
		while (true)
		{
			SpiritState? spiritState = d7NgQUTZX96(P_0);
			if (spiritState == null)
			{
				goto IL_0079;
			}
			object obj = spiritState.GuardEffects.GetValueOrDefault(2379u);
			goto IL_008b;
			IL_008b:
			GuardState guardState = (GuardState)obj;
			while (true)
			{
				IL_005a:
				if (guardState != null)
				{
					while (true)
					{
						IL_004e:
						if (!guardState.Active)
						{
							num = 12;
							while (true)
							{
								switch (num)
								{
								case 993:
									break;
								default:
									goto end_IL_0007;
								case 2:
									goto IL_0040;
								case 12:
									goto end_IL_004e;
								case 1:
									goto IL_004e;
								case 0:
									goto IL_005a;
								case 4:
									goto end_IL_005a;
								case 3:
									goto IL_0079;
								}
								continue;
								end_IL_0007:
								break;
							}
						}
						else if (!guardState.Permanent && guardState.CountdownUnknown && guardState.MinimumTurns <= 0)
						{
							goto IL_0040;
						}
						return 2;
						IL_0040:
						return 3;
						end_IL_004e:
						break;
					}
				}
				return 1;
				end_IL_005a:
				break;
			}
			continue;
			IL_0079:
			obj = null;
			goto IL_008b;
		}
	}

	private void WV5gQhMwGpG(uint P_0)
	{
		CallbackScope29_0 CS_0024_003C_003E8__locals4 = new CallbackScope29_0();
		CS_0024_003C_003E8__locals4.jdQElW5l4VL = P_0;
		bool flag = CS_0024_003C_003E8__locals4.jdQElW5l4VL > pa1gQf2aJlH + 1;
		Pet[] array;
		if (flag)
		{
			W8wgNbNuNFO = false;
			array = E0sgQkUw29a.Keys.ToArray();
			foreach (Pet key in array)
			{
				E0sgQkUw29a[key] = new Readout(0, 10);
			}
		}
		pa1gQf2aJlH = CS_0024_003C_003E8__locals4.jdQElW5l4VL;
		iMJgQAW9s0j.Clear();
		KcrgQ1bUMh7.Clear();
		pIvgQpb53uD.Clear();
		foreach (Pet key3 in E0sgQkUw29a.Keys)
		{
			byte b = uBAgQCHYhCS(key3);
			pIvgQpb53uD[key3] = (byte)((flag && (b & 2) != 0) ? 3 : b);
		}
		array = (from p in tRTgQT30wpn
			where p.Value < CS_0024_003C_003E8__locals4.jdQElW5l4VL
			select p.Key).ToArray();
		int i = 0;
		while (i < array.Length)
		{
			Pet key2 = array[i];
			tRTgQT30wpn.Remove(key2);
			i++;
		}
	}

	private bool yyigQXj67WJ(Pet P_0)
	{
		if (tRTgQT30wpn.TryGetValue(P_0, out var value))
		{
			return value >= pa1gQf2aJlH;
		}
		return false;
	}

	private void ydRgQR69Bwd(uint P_0, byte P_1, bool P_2 = false)
	{
		bool flag = !ODJgQZNgHIA(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = d7NgQUTZX96(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = uK0gQsxRYkS.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		byte[] array = new byte[2] { valueOrDefault, P_1 };
		foreach (byte b in array)
		{
			Pet xcOAM3ElMkXWQnYPdXnr2 = new Pet(P_0, b);
			if (BckgQm8POkS(xcOAM3ElMkXWQnYPdXnr2))
			{
				E0sgQkUw29a[xcOAM3ElMkXWQnYPdXnr2] = new Readout(0, 0);
				pIvgQpb53uD[xcOAM3ElMkXWQnYPdXnr2] = 1;
			}
		}
		if (valueOrDefault > 0)
		{
			tRTgQT30wpn[new Pet(P_0, valueOrDefault)] = Math.Max(pa1gQf2aJlH, pdegQ9Hgeee.Round) + 1;
		}
		if (P_2)
		{
			tRTgQT30wpn.Remove(new Pet(P_0, P_1));
		}
		uK0gQsxRYkS[P_0] = P_1;
	}

	public void OnReplace(ReplaceSpirit change)
	{
		int num = 11;
		bool flag2 = default(bool);
		int num3 = default(int);
		SpiritState spiritState = default(SpiritState);
		byte[] array = default(byte[]);
		byte b = default(byte);
		while (true)
		{
			if (!ODJgQZNgHIA(change.Id))
			{
				goto IL_02ee;
			}
			int num2 = ((change.OldIndex == change.NewIndex) ? 1 : 0);
			goto IL_02ef;
			IL_02ee:
			num2 = 1;
			goto IL_02ef;
			IL_02ef:
			bool flag = (byte)num2 != 0;
			while (true)
			{
				IL_0286:
				if (!flag)
				{
					while (true)
					{
						IL_0114:
						byte newIndex = change.NewIndex;
						while (true)
						{
							IL_01d0:
							if (newIndex < 1)
							{
								num = 6;
								while (true)
								{
									switch (num)
									{
									case 1016:
										break;
									case 20:
										goto end_IL_000b;
									case 25:
										goto IL_00ad;
									case 17:
										goto IL_00e9;
									case 23:
										goto IL_00f0;
									case 7:
										goto IL_0114;
									case 11:
										goto end_IL_0286;
									case 0:
									case 13:
										goto IL_0137;
									case 24:
										goto IL_0153;
									case 2:
										goto IL_0167;
									case 1:
										goto IL_016f;
									case 4:
									case 19:
										goto IL_0189;
									case 12:
										goto IL_018d;
									case 26:
									case 28:
										goto IL_0199;
									case 27:
										goto IL_01a4;
									case 22:
										goto IL_01c0;
									case 15:
										goto IL_01d0;
									case 35:
										goto IL_01f3;
									case 14:
										goto IL_0215;
									case 6:
										goto IL_022b;
									case 5:
										goto IL_0232;
									case 3:
									case 9:
										return;
									default:
										goto IL_0286;
									case 8:
										goto IL_02ac;
									case 18:
									case 21:
										goto IL_02e2;
									case 10:
										goto IL_02ee;
									}
									continue;
									end_IL_000b:
									break;
								}
								break;
							}
							goto IL_0215;
							IL_00e9:
							flag2 = false;
							goto IL_0189;
							IL_0189:
							flag = flag2;
							goto IL_0199;
							IL_0215:
							if (newIndex <= 6)
							{
								goto IL_00e9;
							}
							goto IL_022b;
							IL_022b:
							flag2 = true;
							goto IL_0189;
						}
						break;
					}
					goto IL_009d;
				}
				goto IL_0199;
				IL_0167:
				num3 = 0;
				goto IL_009d;
				IL_0199:
				if (!flag)
				{
					goto IL_02ac;
				}
				return;
				IL_02ac:
				spiritState = d7NgQUTZX96(new Pet(change.Id, change.NewIndex));
				goto IL_018d;
				IL_018d:
				if (spiritState == null || spiritState.Id == 0)
				{
					return;
				}
				int num4;
				if (!FE1gQzf59yo)
				{
					if (change.Id != pdegQ9Hgeee.MyUin)
					{
						goto IL_01c0;
					}
					num4 = pdegQ9Hgeee.MyActiveIndex;
					goto IL_02fd;
				}
				int num5 = uK0gQsxRYkS.GetValueOrDefault(change.Id);
				goto IL_0311;
				IL_009d:
				if (num3 >= array.Length)
				{
					goto IL_00ad;
				}
				num = 18;
				goto IL_02e2;
				IL_02ca:
				ydRgQR69Bwd(change.Id, change.NewIndex, true);
				VvZgQ2eKBcW();
				return;
				IL_02e2:
				b = array[num3];
				goto IL_016f;
				IL_01c0:
				num4 = pdegQ9Hgeee.RivalActiveIndex;
				goto IL_02fd;
				IL_00f0:
				E0sgQkUw29a[new Pet(change.Id, b)] = new Readout(0, 0);
				goto IL_0232;
				IL_02fd:
				num5 = (byte)num4;
				goto IL_0311;
				IL_016f:
				if (BckgQm8POkS(new Pet(change.Id, b)))
				{
					goto IL_00f0;
				}
				goto IL_0137;
				IL_0311:
				byte b2 = (byte)num5;
				if ((b2 != change.OldIndex && b2 != change.NewIndex) || (FE1gQzf59yo && b2 == change.NewIndex))
				{
					return;
				}
				if (!FE1gQzf59yo)
				{
					goto IL_0153;
				}
				goto IL_02ca;
				IL_0137:
				num3++;
				goto IL_009d;
				IL_0232:
				pIvgQpb53uD[new Pet(change.Id, b)] = 1;
				goto IL_0137;
				IL_01f3:
				tRTgQT30wpn.Remove(new Pet(change.Id, change.NewIndex));
				goto IL_02ca;
				IL_00ad:
				tRTgQT30wpn[new Pet(change.Id, change.OldIndex)] = Math.Max(pa1gQf2aJlH, pdegQ9Hgeee.Round) + 1;
				num = 35;
				goto IL_01f3;
				IL_0153:
				Begin();
				goto IL_01a4;
				IL_01a4:
				array = new byte[2] { change.OldIndex, change.NewIndex };
				goto IL_0167;
				end_IL_0286:
				break;
			}
		}
	}

	public bool BeginDecision(uint round)
	{
		return VvZgQ2eKBcW();
	}

	public void RefreshDisplay()
	{
		VvZgQ2eKBcW();
	}

	private static bool j20gQQls0JI(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect af)
			{
				if (af.HpVar.HitTimes <= 0 && (af.IsPp || af.HpVar.HpV == 0) && !af.HasAllHp && af.BuffVars.Count <= 0 && af.ImmunityVars.Count <= 0)
				{
					SpiritProps proVars = af.ProVars;
					int num3;
					if ((object)proVars != null && proVars.Pa == 0 && proVars.Pd == 0 && proVars.Ma == 0 && proVars.Md == 0 && proVars.Ve == 0 && proVars.Sp == 0 && proVars.Dp == 0)
					{
						num3 = ((proVars.Crit == 0) ? 1 : 0);
					}
					else
					{
						num3 = 0;
					}
					return num3 == 0;
				}
				return true;
			});
		}
		return true;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
global::MxClient.Core.Combat.AttackResInfo attackResInfo = default;
		if (result.Round < pa1gQf2aJlH || result.Round < pdegQ9Hgeee.Round)
		{
			return;
		}
		if (!FE1gQzf59yo)
		{
			Begin();
		}
		if (E0sgQkUw29a.Count == 0 && !lfYgQtQcFQA())
		{
			return;
		}
		if (result.Round != pa1gQf2aJlH)
		{
			WV5gQhMwGpG(result.Round);
		}
		Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (FightBlock block in result.Blocks)
		{
			Pet xcOAM3ElMkXWQnYPdXnr2;
			bool flag3;
			if (!(block.Value is BuffAffect buffAffect))
			{
				if (!(((attackResInfo = block.Value as global::MxClient.Core.Combat.AttackResInfo) != null)))
				{
					continue;
				}
				xcOAM3ElMkXWQnYPdXnr2 = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				byte skillType = attackResInfo.SkillType;
				bool flag = ((skillType == 1 || skillType == 5) ? true : false);
				bool flag2 = flag && CombatModel.t4ggvr3bS3v(attackResInfo);
				flag3 = j20gQQls0JI(attackResInfo) && !flag2;
				if (ODJgQZNgHIA(attackResInfo.OffenseId) && !yyigQXj67WJ(xcOAM3ElMkXWQnYPdXnr2))
				{
					skillType = attackResInfo.SkillType;
					if (skillType >= 1 && skillType <= 4)
					{
						if (attackResInfo.SkillType != 1 || flag3)
						{
							if (attackResInfo.SkillType == 2)
							{
								uint skillId = attackResInfo.SkillId;
								if (skillId >= 1)
								{
									if (skillId <= 6)
									{
										ydRgQR69Bwd(attackResInfo.OffenseId, (byte)attackResInfo.SkillId, true);
										goto IL_0371;
									}
								}
							}
							ydRgQR69Bwd(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
							goto IL_0371;
						}
					}
				}
				goto IL_0508;
			}
			rZlgQNkOgLV(buffAffect.Id, buffAffect.Index, buffAffect.HpVar, false, $"buff/{buffAffect.Id}/{buffAffect.Index}/{buffAffect.BuffId}", dictionary);
			BuffAffect other = buffAffect.Other;
			if (other != null)
			{
				rZlgQNkOgLV(other.Id, other.Index, other.HpVar, false, $"buff-other/{buffAffect.Id}/{buffAffect.Index}/{buffAffect.BuffId}", dictionary);
			}
			continue;
			IL_0508:
			if (!yyigQXj67WJ(xcOAM3ElMkXWQnYPdXnr2) && BckgQm8POkS(xcOAM3ElMkXWQnYPdXnr2) && uK0gQsxRYkS.GetValueOrDefault(xcOAM3ElMkXWQnYPdXnr2.MO4ElcOlsSE()) == xcOAM3ElMkXWQnYPdXnr2.BHjElLJGAuV() && attackResInfo.SkillType == 1 && attackResInfo.SkillId == 2379 && !attackResInfo.IsMiss && flag3 && KcrgQ1bUMh7.Add($"jade/{xcOAM3ElMkXWQnYPdXnr2.MO4ElcOlsSE()}/{xcOAM3ElMkXWQnYPdXnr2.BHjElLJGAuV()}"))
			{
				pIvgQpb53uD[xcOAM3ElMkXWQnYPdXnr2] = 2;
			}
			string text = $"attack/{attackResInfo.OffenseId}/{attackResInfo.OffenseIndex}/{attackResInfo.DefenseId}/{attackResInfo.DefenseIndex}/{attackResInfo.SkillId}";
			foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
			{
				rZlgQNkOgLV(attackAffect.Id, attackAffect.Index, attackAffect.HpVar, attackAffect.IsPp, text, dictionary);
			}
			continue;
			IL_0371:
			if (!yyigQXj67WJ(new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex)))
			{
				ydRgQR69Bwd(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
			}
			goto IL_0508;
		}
		VvZgQ2eKBcW();
		trace?.Invoke($"diana-eclipse round={pa1gQf2aJlH} tracked={E0sgQkUw29a.Count}");
	}

	private void rZlgQNkOgLV(uint P_0, byte P_1, HpVar P_2, bool P_3, string P_4, Dictionary<string, int> P_5)
	{
		Pet xcOAM3ElMkXWQnYPdXnr2 = new Pet(P_0, P_1);
		if (!BckgQm8POkS(xcOAM3ElMkXWQnYPdXnr2) || uK0gQsxRYkS.GetValueOrDefault(P_0) != P_1 || P_2.HpV >= 0 || (P_3 && P_2.HitTimes == 0))
		{
			return;
		}
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(5, 6);
		defaultInterpolatedStringHandler.AppendFormatted(P_4);
		defaultInterpolatedStringHandler.AppendLiteral("/");
		defaultInterpolatedStringHandler.AppendFormatted(P_0);
		defaultInterpolatedStringHandler.AppendLiteral("/");
		defaultInterpolatedStringHandler.AppendFormatted(P_1);
		defaultInterpolatedStringHandler.AppendLiteral("/");
		defaultInterpolatedStringHandler.AppendFormatted(P_2.HitTimes);
		defaultInterpolatedStringHandler.AppendLiteral("/");
		defaultInterpolatedStringHandler.AppendFormatted(P_2.HpV);
		defaultInterpolatedStringHandler.AppendLiteral("/");
		defaultInterpolatedStringHandler.AppendFormatted(P_2.HpLeft);
		string key = defaultInterpolatedStringHandler.ToStringAndClear();
		int num2 = (P_5[key] = P_5.GetValueOrDefault(key) + 1);
		if (iMJgQAW9s0j.GetValueOrDefault(key) < num2)
		{
			iMJgQAW9s0j[key] = num2;
			byte valueOrDefault = pIvgQpb53uD.GetValueOrDefault(xcOAM3ElMkXWQnYPdXnr2, uBAgQCHYhCS(xcOAM3ElMkXWQnYPdXnr2));
			if ((valueOrDefault & 2) != 0)
			{
				Readout readout = BO3gQwgi2L3(xcOAM3ElMkXWQnYPdXnr2);
				int num4 = Math.Min(10, Math.Max(1, (int)P_2.HitTimes));
				E0sgQkUw29a[xcOAM3ElMkXWQnYPdXnr2] = new Readout(Math.Min(10, readout.Min + ((valueOrDefault == 2) ? num4 : 0)), Math.Min(10, readout.Max + num4));
			}
		}
	}

	public Readout? Read(uint uid, int index)
	{
		if (index < 1 || index > 6 || !E0sgQkUw29a.TryGetValue(new Pet(uid, (byte)index), out var value))
		{
			return null;
		}
		return value;
	}

	private bool VvZgQ2eKBcW()
	{
		if (E0sgQkUw29a.Count == 0)
		{
			return false;
		}
		bool flag = false;
		using (Dictionary<Pet, Readout>.Enumerator enumerator = E0sgQkUw29a.GetEnumerator())
		{
			int min = default(int);
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = default(DefaultInterpolatedStringHandler);
			string text2 = default(string);
			TalentDisplayMark talentDisplayMark = default(TalentDisplayMark);
			string text3 = default(string);
			while (enumerator.MoveNext())
			{
				while (true)
				{
					IL_010b:
					KeyValuePair<Pet, Readout> current = enumerator.Current;
					while (true)
					{
						IL_015d:
						var (xcOAM3ElMkXWQnYPdXnr3, readout2) = (KeyValuePair<Pet, Readout>)(current);
						while (true)
						{
							IL_01d9:
							Readout readout3 = readout2;
							while (true)
							{
								IL_00f2:
								SpiritState spiritState = d7NgQUTZX96(xcOAM3ElMkXWQnYPdXnr3);
								if (spiritState == null)
								{
									break;
								}
								while (spiritState.Id == 2665)
								{
									if (readout3.Min == readout3.Max)
									{
										min = readout3.Min;
										goto IL_01f5;
									}
									int num2 = 23;
									string text;
									while (true)
									{
										switch (num2)
										{
										case 1003:
											break;
										case 4:
											goto end_IL_0010;
										case 23:
											defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
											goto case 11;
										case 1:
											goto IL_00a4;
										case 6:
											goto IL_00da;
										case 15:
											goto IL_00f2;
										case 3:
											goto IL_010b;
										case 0:
											goto end_IL_0080;
										case 5:
											goto IL_014a;
										case 12:
											goto IL_015d;
										case 11:
											defaultInterpolatedStringHandler.AppendFormatted(readout3.Min);
											defaultInterpolatedStringHandler.AppendLiteral("～");
											defaultInterpolatedStringHandler.AppendFormatted(readout3.Max);
											goto case 7;
										case 7:
											text = defaultInterpolatedStringHandler.ToStringAndClear();
											goto IL_01fc;
										case 14:
											goto IL_01b9;
										case 13:
											goto IL_01d9;
										case 10:
											goto IL_01e2;
										case 9:
											goto IL_01f5;
										case 8:
											goto IL_0203;
										default:
											goto end_IL_0127;
										}
										continue;
										end_IL_0010:
										break;
									}
									continue;
									IL_0203:
									text2 += ((readout3.Max <= 3) ? "\n月蚀≤3：玉凝威力受击后的冰冻未生效或被免疫时，PP吸取额度2。" : ((readout3.Min > 3) ? "\n月蚀>3：玉凝对应分支的PP吸取额度1。" : "\n玉凝对应分支PP吸取额度1或2，取决于当时月蚀是否≤3。"));
									goto IL_01e2;
									IL_01e2:
									text2 += "\n碧华：月蚀≥4必定命中；月蚀≥8且场上有任意天气时必定暴击。\n上述阈值只作说明，不改变真实技能命中、暴击、伤害或PP。";
									goto IL_00a4;
									IL_01b9:
									flag |= spiritState.TalentDisplayMarks.GetValueOrDefault("diana/eclipse") != talentDisplayMark;
									spiritState.TalentDisplayMarks["diana/eclipse"] = talentDisplayMark;
									break;
									IL_00a4:
									talentDisplayMark = new TalentDisplayMark("diana_eclipse", text2, text3, HoverOnly: true, "月蚀 " + text3 + "/10")
									{
										Origin = MarkOrigin.Self
									};
									goto IL_01b9;
									IL_01f5:
									text = min.ToString();
									goto IL_01fc;
									IL_01fc:
									text3 = text;
									goto IL_00da;
									IL_00da:
									text2 = "月蚀印记：" + text3 + " / 10（自身换下清除）\n玉凝防控期间：每段任意伤害获得1层；玉凝来源与其他防控分别判断。";
									if (readout3.Min != readout3.Max)
									{
										goto IL_014a;
									}
									goto IL_0203;
									IL_014a:
									text2 += "\n起点、缺轮或窗口时点未完整确认，保留候选，不当作0层。";
									goto IL_0203;
									end_IL_0080:
									break;
								}
								break;
							}
							break;
						}
						break;
					}
					break;
				}
				continue;
				end_IL_0127:
				break;
			}
		}
		return flag;
	}

	static DianaMoonEclipseMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
