using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

using MxClient.Core.Combat;






namespace MxClient.Core.Combat.Recovered;

internal static class ImplicitContinuationCatalog
{
	internal enum ActivationCondition
	{
		Hit,
		Always,
		FreezeImmune,
		NegativeTarget,
		MagicAboveTwo,
		Lightning,
		BloodMoon,
		Rose,
		PreviousPower,
		SuperEffectiveHit,
		ResistedPower,
		Unresolved,
		Rate70,
		NegativeImmune,
		AfterTargetAction,
		GodTarget,
		OwnGuard,
		OwnNegativeGuard,
		CharmedTargetReduction,
		NoPriorDamageReduction,
		ExtraPp,
		HealingDrops25,
		PotionHealingReduction,
		FirePowerBoost,
		FirePpPair,
		FireWeakening,
		DemonShieldDefense,
		LowerAfterRecovery,
		LowerCurrentHp,
		DragonHorseOpening,
		PuppetMaskOpening,
		ArmorShieldOpening,
		DawnFlowOpening,
		RhythmExtraPp,
		A101Overdrive,
		ShirleyFogReduction,
		ShirleyFogWeakness,
		KaliArgumentOpening,
		PurpleBarrierExtraPp,
		FearImmuneRefund,
		LionStageLock,
		OwnStageLock
	}

	internal sealed class Window : IEquatable<Window>
	{

		[CompilerGenerated]
		private Type Mq3uZCNJ6mk
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.Recovered.ImplicitContinuationCatalog.Window).TypeHandle);
			}
		}

		public string Effect { get; init; }

		[CompilerGenerated]
		private  int G0fuU4wXuFi;

		[CompilerGenerated]
		private  ActivationCondition OQDuUeGoRy6;

		[CompilerGenerated]
		private  bool S2auUixQ4P7;

		[CompilerGenerated]
		private  bool Au6uUF5NGaI;

		[CompilerGenerated]
		private  bool aCMuU74LN9P;

		[CompilerGenerated]
		private  bool m7yuUnPVuE4;

		[CompilerGenerated]
		private  bool nWiuUaZXyc5;

		[CompilerGenerated]
		private  int SoPuU32FdIH;

		public BroadcastContinuationKind Kind { get; init; }

		[CompilerGenerated]
		private  bool CfEuUlvQTj5;

		[CompilerGenerated]
		private  bool kPouUIhmOlT;

		[CompilerGenerated]
		private  bool okpuUWecdZx;

		public Window(string P_0, int P_1, ActivationCondition P_2 = ActivationCondition.Hit, bool P_3 = true, bool P_4 = false, bool P_5 = false, bool P_6 = false, bool P_7 = false, int P_8 = 0, BroadcastContinuationKind P_9 = BroadcastContinuationKind.ImplicitSettlement, bool P_10 = false, bool P_11 = false, bool P_12 = false)
		{
			this.Effect = P_0;
			G0fuU4wXuFi = P_1;
			OQDuUeGoRy6 = P_2;
			S2auUixQ4P7 = P_3;
			Au6uUF5NGaI = P_4;
			aCMuU74LN9P = P_5;
			m7yuUnPVuE4 = P_6;
			nWiuUaZXyc5 = P_7;
			SoPuU32FdIH = P_8;
			this.Kind = P_9;
			CfEuUlvQTj5 = P_10;
			kPouUIhmOlT = P_11;
			okpuUWecdZx = P_12;
		}

		[SpecialName]
		[CompilerGenerated]
		public int BjduZR6jWPa()
		{
			return G0fuU4wXuFi;
		}

		[SpecialName]
		[CompilerGenerated]
		public void jLFuZQU9aQV(int P_0)
		{
			G0fuU4wXuFi = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ActivationCondition K6buZ2HK8y7()
		{
			return OQDuUeGoRy6;
		}

		[SpecialName]
		[CompilerGenerated]
		public void fQluZ97cFLw(ActivationCondition P_0)
		{
			OQDuUeGoRy6 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool MEUuZpasecd()
		{
			return S2auUixQ4P7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void JR8uZs2cZ2x(bool P_0)
		{
			S2auUixQ4P7 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool jm1uZAAbV8u()
		{
			return Au6uUF5NGaI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void By8uZ1U7WmC(bool P_0)
		{
			Au6uUF5NGaI = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool T2HuZzXT2U6()
		{
			return aCMuU74LN9P;
		}

		[SpecialName]
		[CompilerGenerated]
		public void esiuUbbMVjx(bool P_0)
		{
			aCMuU74LN9P = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool owLuUgstFs4()
		{
			return m7yuUnPVuE4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HonuUHj1K3G(bool P_0)
		{
			m7yuUnPVuE4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool acAuUEp9k0n()
		{
			return nWiuUaZXyc5;
		}

		[SpecialName]
		[CompilerGenerated]
		public void miPuUu7y1O0(bool P_0)
		{
			nWiuUaZXyc5 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int iW8uUPHH6ek()
		{
			return SoPuU32FdIH;
		}

		[SpecialName]
		[CompilerGenerated]
		public void iX1uUGwev8x(int P_0)
		{
			SoPuU32FdIH = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool TouuUSQ3Rsl()
		{
			return CfEuUlvQTj5;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ASruUx2Xwft(bool P_0)
		{
			CfEuUlvQTj5 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool BoXuUrt98D5()
		{
			return kPouUIhmOlT;
		}

		[SpecialName]
		[CompilerGenerated]
		public void LJPuU52t7Sc(bool P_0)
		{
			kPouUIhmOlT = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool HGfuU8a0beG()
		{
			return okpuUWecdZx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void QA4uUOZLZns(bool P_0)
		{
			okpuUWecdZx = P_0;
		}

		[SpecialName]
		internal bool nItuUJrU9hc()
		{
			int num = 3;
			char c = default(char);
			bool flag2 = default(bool);
			while (true)
			{
				bool flag = Kind == BroadcastContinuationKind.ImplicitSettlement;
				num = 2;
				while (true)
				{
					IL_018c:
					if (!flag)
					{
						goto IL_019b;
					}
					string text = Effect;
					if (text != null)
					{
						while (true)
						{
							IL_0243:
							int num2;
							switch (text.Length)
							{
							case 28:
								if (!(text == "damage-reduction-or-immunity"))
								{
									num2 = 44;
									goto IL_0009;
								}
								goto IL_0250;
							case 26:
								if (!(text == "resisted-healing-reduction"))
								{
									break;
								}
								goto IL_0250;
							case 22:
								goto IL_010f;
							case 24:
								goto IL_019d;
							case 8:
								goto IL_01c4;
							case 14:
								goto IL_01d8;
							case 11:
								goto IL_01e8;
							case 15:
								goto IL_0220;
							case 20:
								if (!(text == "weakness-and-healing"))
								{
									break;
								}
								goto IL_0250;
							case 10:
								if (!(text == "damage-cap"))
								{
									break;
								}
								goto IL_0250;
							case 18:
								if (!(text == "power-damage-boost"))
								{
									break;
								}
								goto IL_0250;
							case 13:
								goto IL_02d4;
								IL_0218:
								if (c != 'w')
								{
									break;
								}
								goto IL_022c;
								IL_0009:
								num = num2;
								while (true)
								{
									switch (num)
									{
									case 1025:
										break;
									case 3:
										goto end_IL_000a;
									case 6:
										goto IL_010f;
									case 2:
										goto IL_018c;
									case 28:
										goto IL_019b;
									case 36:
										goto IL_019d;
									case 11:
										goto IL_01b1;
									case 26:
										goto IL_01c4;
									default:
										goto end_IL_0128;
									case 34:
										goto IL_01d8;
									case 30:
										goto IL_01e8;
									case 23:
										goto IL_01f8;
									case 25:
										goto IL_0208;
									case 31:
										goto IL_0218;
									case 18:
										goto IL_0220;
									case 16:
										goto IL_022c;
									case 0:
									case 15:
										goto IL_023c;
									case 12:
										goto IL_0243;
									case 5:
									case 9:
									case 10:
									case 13:
									case 17:
									case 29:
										goto IL_0250;
									case 35:
										goto IL_0254;
									case 22:
										goto IL_0272;
									case 1:
										goto IL_028d;
									case 19:
										goto IL_029b;
									case 14:
										goto IL_02d4;
									}
									continue;
									end_IL_000a:
									break;
								}
								goto end_IL_018c;
								IL_022c:
								if (!(text == "weakness-and-switch-lock"))
								{
									break;
								}
								goto IL_0250;
								IL_02d4:
								c = text[5];
								goto IL_028d;
								IL_028d:
								if (c == 'r')
								{
									goto IL_01b1;
								}
								if (c != 'w')
								{
									num2 = 24;
									goto IL_0009;
								}
								if (!(text == "self-weakness"))
								{
									break;
								}
								goto IL_0250;
								IL_0208:
								if (!(text == "potion-healing-reduction"))
								{
									break;
								}
								goto IL_0250;
								IL_010f:
								if (!(text == "power-damage-reduction"))
								{
									break;
								}
								goto IL_0250;
								IL_0250:
								flag2 = true;
								goto IL_023c;
								IL_0220:
								c = text[0];
								goto IL_0272;
								IL_0272:
								if (c != 'l')
								{
									goto IL_0254;
								}
								goto IL_029b;
								IL_0254:
								if (c != 's')
								{
									break;
								}
								goto IL_01f8;
								IL_029b:
								if (!(text == "lion-stage-lock"))
								{
									break;
								}
								goto IL_0250;
								IL_01f8:
								if (!(text == "self-stage-lock"))
								{
									break;
								}
								goto IL_0250;
								IL_01e8:
								if (!(text == "soul-prison"))
								{
									break;
								}
								goto IL_0250;
								IL_01d8:
								if (!(text == "lemon-accuracy"))
								{
									break;
								}
								goto IL_0250;
								IL_01c4:
								if (!(text == "weakness"))
								{
									break;
								}
								goto IL_0250;
								IL_01b1:
								if (!(text == "self-recovery"))
								{
									break;
								}
								goto IL_0250;
								IL_019d:
								c = text[0];
								if (c == 'p')
								{
									goto IL_0208;
								}
								goto IL_0218;
								end_IL_0128:
								break;
							}
							break;
						}
					}
					flag2 = false;
					goto IL_023c;
					IL_023c:
					flag = flag2;
					goto IL_019b;
					IL_019b:
					return flag;
					end_IL_018c:
					break;
				}
			}
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Window");
			stringBuilder.Append(" { ");
			if (G8kuZUeT9ho(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool G8kuZUeT9ho(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Effect = ");
			P_0.Append((object?)Effect);
			P_0.Append(", Turns = ");
			P_0.Append(BjduZR6jWPa().ToString());
			P_0.Append(", Trigger = ");
			P_0.Append(K6buZ2HK8y7().ToString());
			P_0.Append(", TargetBound = ");
			P_0.Append(MEUuZpasecd().ToString());
			P_0.Append(", HealingReceipt = ");
			P_0.Append(jm1uZAAbV8u().ToString());
			P_0.Append(", MissApplies = ");
			P_0.Append(T2HuZzXT2U6().ToString());
			P_0.Append(", EmptyStart = ");
			P_0.Append(owLuUgstFs4().ToString());
			P_0.Append(", GuardReceipt = ");
			P_0.Append(acAuUEp9k0n().ToString());
			P_0.Append(", MinimumTurns = ");
			P_0.Append(iW8uUPHH6ek().ToString());
			P_0.Append(", Kind = ");
			P_0.Append(Kind.ToString());
			P_0.Append(", TargetActionReceipt = ");
			P_0.Append(TouuUSQ3Rsl().ToString());
			P_0.Append(", IncomingDamageReceipt = ");
			P_0.Append(BoXuUrt98D5().ToString());
			P_0.Append(", UseGuardDuration = ");
			P_0.Append(HGfuU8a0beG().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Window? P_0, Window? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Window? P_0, Window? P_1)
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
			return ((((((((((((EqualityComparer<Type>.Default.GetHashCode(Mq3uZCNJ6mk) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Effect)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(G0fuU4wXuFi)) * -1521134295 + EqualityComparer<ActivationCondition>.Default.GetHashCode(OQDuUeGoRy6)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(S2auUixQ4P7)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(Au6uUF5NGaI)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(aCMuU74LN9P)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(m7yuUnPVuE4)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(nWiuUaZXyc5)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(SoPuU32FdIH)) * -1521134295 + EqualityComparer<BroadcastContinuationKind>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(CfEuUlvQTj5)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(kPouUIhmOlT)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(okpuUWecdZx);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Window);
		}

		[CompilerGenerated]
		public bool Equals(Window? P_0)
		{
			int num = 2;
			while ((object)this != P_0)
			{
				while (true)
				{
					IL_0178:
					if ((object)P_0 != null)
					{
						while (Mq3uZCNJ6mk == P_0.Mq3uZCNJ6mk)
						{
							while (EqualityComparer<string>.Default.Equals(this.Effect, P_0.Effect) && EqualityComparer<int>.Default.Equals(G0fuU4wXuFi, P_0.G0fuU4wXuFi))
							{
								if (EqualityComparer<ActivationCondition>.Default.Equals(OQDuUeGoRy6, P_0.OQDuUeGoRy6))
								{
									if (!EqualityComparer<bool>.Default.Equals(S2auUixQ4P7, P_0.S2auUixQ4P7))
									{
										break;
									}
									goto IL_00b2;
								}
								num = 19;
								while (true)
								{
									switch (num)
									{
									case 1000:
										break;
									case 12:
										goto end_IL_000a;
									case 5:
										goto IL_00b2;
									case 0:
										goto IL_00cf;
									case 10:
										goto IL_00ef;
									case 3:
										goto IL_0149;
									case 11:
										goto IL_015e;
									case 1:
										goto IL_0178;
									case 2:
										goto end_IL_0178;
									case 6:
										goto IL_0183;
									default:
										goto end_IL_01d5;
									case 4:
										goto IL_01d5;
									}
									continue;
									end_IL_000a:
									break;
								}
								goto IL_0059;
								IL_00cf:
								if (!EqualityComparer<bool>.Default.Equals(aCMuU74LN9P, P_0.aCMuU74LN9P))
								{
									break;
								}
								goto IL_0183;
								IL_0183:
								if (!EqualityComparer<bool>.Default.Equals(m7yuUnPVuE4, P_0.m7yuUnPVuE4))
								{
									break;
								}
								goto IL_0059;
								IL_0059:
								if (!EqualityComparer<bool>.Default.Equals(nWiuUaZXyc5, P_0.nWiuUaZXyc5))
								{
									break;
								}
								goto IL_00ef;
								IL_015e:
								if (!EqualityComparer<bool>.Default.Equals(CfEuUlvQTj5, P_0.CfEuUlvQTj5) || !EqualityComparer<bool>.Default.Equals(kPouUIhmOlT, P_0.kPouUIhmOlT))
								{
									break;
								}
								return EqualityComparer<bool>.Default.Equals(okpuUWecdZx, P_0.okpuUWecdZx);
								IL_00ef:
								if (!EqualityComparer<int>.Default.Equals(SoPuU32FdIH, P_0.SoPuU32FdIH) || !EqualityComparer<BroadcastContinuationKind>.Default.Equals(this.Kind, P_0.Kind))
								{
									break;
								}
								goto IL_015e;
								IL_00b2:
								if (!EqualityComparer<bool>.Default.Equals(Au6uUF5NGaI, P_0.Au6uUF5NGaI))
								{
									break;
								}
								goto IL_00cf;
								end_IL_01d5:
								break;
								IL_01d5:;
							}
							break;
							IL_0149:;
						}
					}
					return false;
					end_IL_0178:
					break;
				}
			}
			return true;
		}

		[CompilerGenerated]
		public Window hliuZmvU53A()
		{
			return new Window(this);
		}

		[CompilerGenerated]
		private Window(Window P_0)
		{
			this.Effect = P_0.Effect;
			G0fuU4wXuFi = P_0.G0fuU4wXuFi;
			OQDuUeGoRy6 = P_0.OQDuUeGoRy6;
			S2auUixQ4P7 = P_0.S2auUixQ4P7;
			Au6uUF5NGaI = P_0.Au6uUF5NGaI;
			aCMuU74LN9P = P_0.aCMuU74LN9P;
			m7yuUnPVuE4 = P_0.m7yuUnPVuE4;
			nWiuUaZXyc5 = P_0.nWiuUaZXyc5;
			SoPuU32FdIH = P_0.SoPuU32FdIH;
			this.Kind = P_0.Kind;
			CfEuUlvQTj5 = P_0.CfEuUlvQTj5;
			kPouUIhmOlT = P_0.kPouUIhmOlT;
			okpuUWecdZx = P_0.okpuUWecdZx;
		}

		[CompilerGenerated]
		public void dE6uZtl4ANH(out string P_0, out int P_1, out ActivationCondition P_2, out bool P_3, out bool P_4, out bool P_5, out bool P_6, out bool P_7, out int P_8, out BroadcastContinuationKind P_9, out bool P_10, out bool P_11, out bool P_12)
		{
			P_0 = Effect;
			P_1 = BjduZR6jWPa();
			P_2 = K6buZ2HK8y7();
			P_3 = MEUuZpasecd();
			P_4 = jm1uZAAbV8u();
			P_5 = T2HuZzXT2U6();
			P_6 = owLuUgstFs4();
			P_7 = acAuUEp9k0n();
			P_8 = iW8uUPHH6ek();
			P_9 = Kind;
			P_10 = TouuUSQ3Rsl();
			P_11 = BoXuUrt98D5();
			P_12 = HGfuU8a0beG();
		}

		static Window()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_0
	{
		public AttackResInfo bdwuUtyUP04;

		public CallbackScope15_0()
		{
		}

		static CallbackScope15_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope33_0
	{
		public AttackResInfo qiauUXhA1WV;

		public int K0luURqL3Pr;

		public CallbackScope33_0()
		{
		}

		static CallbackScope33_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope63_0
	{
		public AttackResInfo zqIuU9PrU26;

		public CallbackScope63_0()
		{
		}

		static CallbackScope63_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope64_0
	{
		public AttackResInfo NSPuUsNcoSD;

		public CallbackScope64_0()
		{
		}

		static CallbackScope64_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly IReadOnlyDictionary<uint, int> h3nHDAfMQs7;

	internal static bool pDuHDVWXI2a(uint P_0)
	{
		if (P_0 <= 3398)
		{
			if (P_0 != 3296 && P_0 != 3398)
			{
				goto IL_0002;
			}
		}
		else if (P_0 != 3448)
		{
			if (P_0 != 3874)
			{
				goto IL_0002;
			}
		}
		return true;
		IL_0002:
		return false;
	}

	internal static bool jPcHDlID8rx(uint P_0)
	{
		if (!pDuHDVWXI2a(P_0))
		{
			if (!ContinuationDefinitionCatalog.ApTgtvAYRix.ContainsKey(P_0))
			{
				return P_0 == 1750;
			}
			return true;
		}
		return false;
	}

	internal static bool W8JHDIracP0(GuardState P_0)
	{
		if (P_0.CountdownUnknown)
		{
			return P_0.MinimumTurns > 0;
		}
		return true;
	}

	internal static bool hGdHDWq3X9R(uint P_0)
	{
		bool flag;
		if (P_0 != 3268)
		{
			if (P_0 != 3909)
			{
				flag = false;
				goto IL_0006;
			}
		}
		flag = true;
		goto IL_0006;
		IL_0006:
		if (!flag)
		{
			return jPcHDlID8rx(P_0);
		}
		return false;
	}

	internal static int OTFHDqtTUMT(GuardState P_0)
	{
		if (!W8JHDIracP0(P_0))
		{
			return 0;
		}
		return Math.Max(0, P_0.ElapsedTurns - ((!hGdHDWq3X9R(P_0.SkillId)) ? 1 : 0));
	}

	internal static bool s9pHDv3JnwA(uint P_0)
	{
		int num = 8;
		bool result = default(bool);
		while (true)
		{
			if (P_0 <= 2591)
			{
				goto IL_0094;
			}
			goto IL_00ac;
			IL_0094:
			if (P_0 <= 1438)
			{
				goto IL_0080;
			}
			if (P_0 == 2398)
			{
				goto IL_005e;
			}
			goto IL_00e9;
			IL_006c:
			int num2;
			if (P_0 != 3909)
			{
				if (P_0 != 3911)
				{
					break;
				}
				num2 = 4;
				goto IL_0006;
			}
			goto IL_005e;
			IL_00e9:
			if (P_0 == 2437)
			{
				goto IL_005e;
			}
			goto IL_00b6;
			IL_00b6:
			if (P_0 != 2591)
			{
				num2 = 20;
				goto IL_0006;
			}
			goto IL_005e;
			IL_0080:
			if (P_0 != 1400 && P_0 != 1438)
			{
				break;
			}
			goto IL_005e;
			IL_0006:
			num = num2;
			while (true)
			{
				switch (num)
				{
				case 1001:
					break;
				case 8:
					goto end_IL_0007;
				case 4:
					goto IL_005e;
				case 13:
					goto IL_0062;
				case 5:
					goto IL_006c;
				case 12:
					goto IL_0080;
				case 1:
					goto IL_0094;
				case 6:
				case 11:
				case 20:
					goto end_IL_0054;
				case 9:
					goto IL_00a2;
				default:
					goto IL_00ac;
				case 2:
					goto IL_00b6;
				case 3:
				case 10:
					return result;
				case 0:
					goto IL_00e9;
				}
				continue;
				end_IL_0007:
				break;
			}
			continue;
			IL_005e:
			return true;
			IL_00ac:
			if (P_0 > 3229)
			{
				goto IL_0062;
			}
			if (P_0 == 2623)
			{
				goto IL_005e;
			}
			goto IL_00a2;
			IL_0062:
			if (P_0 == 3791)
			{
				goto IL_005e;
			}
			goto IL_006c;
			IL_00a2:
			if (P_0 != 3198 && P_0 != 3229)
			{
				break;
			}
			goto IL_005e;
			end_IL_0054:
			break;
		}
		return false;
	}

	internal static BroadcastContinuationKind DSBHDB3wfpK(SkillCastEvent P_0)
	{
		if (P_0.ContinuationKind != BroadcastContinuationKind.Unspecified)
		{
			return P_0.ContinuationKind;
		}
		bool flag = pDuHDVWXI2a(P_0.SkillId);
		if (!flag)
		{
			uint skillId = P_0.SkillId;
			bool flag2;
			if (skillId == 1750 || skillId == 3309)
			{
				flag2 = true;
			}
			else
			{
				flag2 = false;
			}
			flag = flag2;
		}
		if (flag)
		{
			return BroadcastContinuationKind.ImplicitSettlement;
		}
		if (P_0.SkillId == 2331)
		{
			return BroadcastContinuationKind.Unspecified;
		}
		if (jPcHDlID8rx(P_0.SkillId))
		{
			return BroadcastContinuationKind.ContinuousSkill;
		}
		if ((SkillEffectClassificationTable.GetFlags(P_0.SkillId) & SkillEffectFlags.ImplicitSettlementMask) != 0)
		{
			return BroadcastContinuationKind.ImplicitSettlement;
		}
		if (!P_0.ImplicitPhase.HasValue)
		{
			return BroadcastContinuationKind.Unspecified;
		}
		return BroadcastContinuationKind.ContinuousSkill;
	}

	// weakness 效果窗口的默认持续回合数；未登记的技能返回 0。
	internal static int GetWeaknessDuration(uint skillId)
	{
		return skillId switch
		{
			1148u => 2, // 牺牲
			1247u => 3, // 压迫
			1252u => 2, // 干扰
			1388u => 3, // 摄魂之拥
			1400u => 3, // 忏悔
			1405u => 3, // 篡改数据
			1409u => 3, // 神罚
			1415u => 4, // 灵缚
			1426u => 3, // 瞬间萌化
			1437u => 2, // Vs23天花
			1438u => 3, // 虚弱无力
			1453u => 2, // 捧杀
			1455u => 3, // 寒冰裁决
			1490u => 1, // 青木脉轮
			1513u => 4, // 一骑讨
			1640u => 1, // 因与果
			1646u => 3, // 灵魂爆裂
			1674u => 3, // 新月乱舞
			1725u => 3, // 爆裂碎击
			1744u => 3, // 繁星之轮
			1762u => 1, // 幻魅之瞳
			1791u => 3, // 君临天下
			1933u => 3, // 电能效应
			2008u => 3, // 安魂终曲
			2302u => 3, // 以退为进
			2600u => 3, // 银心
			2625u => 3, // 翳月沉雾
			2675u => 1, // 折锐摧矜
			2903u => 2, // 虚构天机
			2963u => 2, // 奔逸绝尘
			3308u => 3, // 敲锣放炮
			3437u => 3, // 迷滞毒尾
			3457u => 3, // 怪力乱神
			3484u => 1, // 萌态可掬
			3723u => 3, // 无光突袭
			3886u => 3, // 寒芒星点
			_ => 0,
		};
	}

	internal static int WGBHDZiuZxy(uint P_0)
	{
		return h3nHDAfMQs7.GetValueOrDefault(P_0);
	}

	internal static ushort? cDjHDUv3Zhx(uint P_0)
	{
		switch (P_0)
		{
		case 3694u:
			return (ushort)128;
		case 3807u:
			return (ushort)264;
		default:
		{
			ushort? result = null;
			return result;
		}
		case 2710u:
		case 3240u:
			return 0;
		case 3790u:
			return (ushort)1600;
		case 3673u:
			return (ushort)5323;
		case 3489u:
		case 3490u:
			return (ushort)385;
		case 3810u:
			return (ushort)4747;
		case 3598u:
			return (ushort)48;
		case 3044u:
		case 3495u:
		case 3497u:
			return (ushort)515;
		}
	}

	internal static bool R9nHDm9Mgi4(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 2684 && P_0.Weather == 1)
		{
			return P_0.SkillBgFlag == 6;
		}
		return false;
	}

	internal static bool O6gHDthHPC4(AttackResInfo P_0)
	{
		bool result;
		if (P_0 != null)
		{
			if (P_0.SkillId == 1805 && P_0.SkillType == 1 && P_0.IsHurt && !P_0.IsMiss)
			{
				byte weather = P_0.Weather;
				if ((weather == 1 || weather == 11) && P_0.SkillBgFlag == 6)
				{
					result = true;
					goto IL_003b;
				}
			}
		}
		result = false;
		goto IL_003b;
		IL_003b:
		return result;
	}

	internal static bool aj1HDwRww10(uint P_0)
	{
		if (P_0 - 3695 > 1)
		{
			if (P_0 != 3698)
			{
				return false;
			}
			int num = 9;
			bool result = default(bool);
			while (true)
			{
				switch (num)
				{
				case 989:
					continue;
				default:
					return result;
				case 9:
					break;
				}
				break;
			}
		}
		return true;
	}

	internal static bool sudHDCQYNIJ(AttackResInfo P_0)
	{
		int num = 1;
		while (true)
		{
			CallbackScope15_0 CS_0024_003C_003E8__locals7 = new CallbackScope15_0();
			while (true)
			{
				IL_0054:
				CS_0024_003C_003E8__locals7.bdwuUtyUP04 = P_0;
				if (CS_0024_003C_003E8__locals7.bdwuUtyUP04 == null)
				{
					num = 10;
					while (true)
					{
						switch (num)
						{
						case 991:
							break;
						case 1:
							goto end_IL_0007;
						case 3:
							goto IL_0040;
						case 0:
							goto IL_0054;
						default:
							goto IL_006c;
						case 10:
							goto IL_0089;
						}
						continue;
						end_IL_0007:
						break;
					}
					break;
				}
				goto IL_0040;
				IL_0089:
				return false;
				IL_006c:
				return CS_0024_003C_003E8__locals7.bdwuUtyUP04.AttackAffects.Any(delegate(AttackAffect affect)
				{
					return affect.Id == CS_0024_003C_003E8__locals7.bdwuUtyUP04.OffenseId && affect.Index == CS_0024_003C_003E8__locals7.bdwuUtyUP04.OffenseIndex && affect.HpVar.HitTimes > 0 && affect.HpVar.HpV > 0;
				});
				IL_0040:
				if (CS_0024_003C_003E8__locals7.bdwuUtyUP04.SkillId == 2134 && !CS_0024_003C_003E8__locals7.bdwuUtyUP04.IsMiss)
				{
					goto IL_006c;
				}
				goto IL_0089;
			}
		}
	}

	internal static bool iw1HDh6SkMv(AttackResInfo P_0, int P_1)
	{
		CallbackScope33_0 CS_0024_003C_003E8__locals7 = new CallbackScope33_0();
		CS_0024_003C_003E8__locals7.qiauUXhA1WV = P_0;
		CS_0024_003C_003E8__locals7.K0luURqL3Pr = P_1;
		IEnumerable<AttackAffect> source = CS_0024_003C_003E8__locals7.qiauUXhA1WV.AttackAffects.Where(delegate(AttackAffect f)
		{
			return f.Id == CS_0024_003C_003E8__locals7.qiauUXhA1WV.OffenseId && f.Index == CS_0024_003C_003E8__locals7.qiauUXhA1WV.OffenseIndex && !f.IsPp && f.HpVar.HpV == 0;
		});
		if (source.Any((AttackAffect f) => f.ProVars.Pd == CS_0024_003C_003E8__locals7.K0luURqL3Pr))
		{
			return source.Any((AttackAffect f) => f.ProVars.Md == CS_0024_003C_003E8__locals7.K0luURqL3Pr);
		}
		return false;
	}

	internal static bool Gu5HDXOEXsO(ushort P_0)
	{
		return (P_0 & 0x14CB) == 5323;
	}

	internal static bool bS9HDRgDG7c(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 3915 && P_0.SkillType == 1 && !P_0.IsMiss && P_0.Weather == 4)
		{
			byte skillBgFlag = P_0.SkillBgFlag;
			if (skillBgFlag >= 2 && skillBgFlag <= 6)
			{
				return (P_0.MyImbuff & 0x8000) != 0;
			}
		}
		return false;
	}

	internal static bool HLyHDQhpaKY(uint P_0)
	{
		if (P_0 - 3146 <= 1)
		{
			return true;
		}
		return false;
	}

	internal static bool mGSHDNBe1WG(uint P_0)
	{
		return P_0 == 3228;
	}

	internal static bool LZqHD2L9Lr4(uint P_0)
	{
		if (P_0 == 2437 || P_0 == 2623)
		{
			return true;
		}
		return false;
	}

	internal static bool uJeHD9qdSCR(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 2105)
		{
			if (P_0.SkillType == 1 && P_0.Weather == 100 && P_0.SkillBgFlag == 0 && P_0.IsHurt && P_0.IsShaut)
			{
				return !P_0.IsMiss;
			}
		}
		return false;
	}

	internal static bool z8BHDkR6kBM(AttackResInfo P_0, bool P_1)
	{
		CallbackScope63_0 CS_0024_003C_003E8__locals22 = new CallbackScope63_0();
		CS_0024_003C_003E8__locals22.zqIuU9PrU26 = P_0;
		if (CS_0024_003C_003E8__locals22.zqIuU9PrU26 != null && CS_0024_003C_003E8__locals22.zqIuU9PrU26.SkillId == 2997 && CS_0024_003C_003E8__locals22.zqIuU9PrU26.SkillType == 1 && !CS_0024_003C_003E8__locals22.zqIuU9PrU26.IsMiss)
		{
			if (!Gu5HDXOEXsO(CS_0024_003C_003E8__locals22.zqIuU9PrU26.MyImbuff))
			{
				goto IL_011d;
			}
			if (!P_1)
			{
				if (CS_0024_003C_003E8__locals22.zqIuU9PrU26 != null && CS_0024_003C_003E8__locals22.zqIuU9PrU26.Weather == 4)
				{
					if (CS_0024_003C_003E8__locals22.zqIuU9PrU26.SkillBgFlag == 3)
					{
						goto IL_00db;
					}
				}
				if (!CS_0024_003C_003E8__locals22.zqIuU9PrU26.AttackAffects.Any((AttackAffect affect) => affect.Id == CS_0024_003C_003E8__locals22.zqIuU9PrU26.OffenseId && affect.Index == CS_0024_003C_003E8__locals22.zqIuU9PrU26.OffenseIndex && affect.HpVar.HitTimes > 0 && affect.HpVar.HpV >= 50))
				{
					goto IL_011d;
				}
			}
			goto IL_00db;
		}
		return false;
		IL_00db:
		return true;
		IL_011d:
		if (CS_0024_003C_003E8__locals22.zqIuU9PrU26 != null && CS_0024_003C_003E8__locals22.zqIuU9PrU26.IsHurt && CS_0024_003C_003E8__locals22.zqIuU9PrU26.Weather == 4 && CS_0024_003C_003E8__locals22.zqIuU9PrU26.SkillBgFlag == 3 && CS_0024_003C_003E8__locals22.zqIuU9PrU26.AttackAffects.Any(delegate(AttackAffect e)
		{
			if (e.Id == CS_0024_003C_003E8__locals22.zqIuU9PrU26.DefenseId && e.Index == CS_0024_003C_003E8__locals22.zqIuU9PrU26.DefenseIndex)
			{
				HpVar hpVar = e.HpVar;
				if ((object)hpVar != null && hpVar.HitTimes > 0)
				{
					return hpVar.HpV <= 0;
				}
				return false;
			}
			return false;
		}))
		{
			return CS_0024_003C_003E8__locals22.zqIuU9PrU26.AttackAffects.Any(delegate(AttackAffect e)
			{
				if (e.Id == CS_0024_003C_003E8__locals22.zqIuU9PrU26.OffenseId)
				{
					if (e.Index == CS_0024_003C_003E8__locals22.zqIuU9PrU26.OffenseIndex)
					{
						HpVar hpVar = e.HpVar;
						if ((object)hpVar != null && hpVar.HitTimes > 0)
						{
							return hpVar.HpV >= 50;
						}
						return false;
					}
				}
				return false;
			});
		}
		return false;
	}

	internal static bool IKCHDpgPRS6(AttackResInfo P_0)
	{
		CallbackScope64_0 CS_0024_003C_003E8__locals14 = new CallbackScope64_0();
		CS_0024_003C_003E8__locals14.NSPuUsNcoSD = P_0;
		if (CS_0024_003C_003E8__locals14.NSPuUsNcoSD != null && CS_0024_003C_003E8__locals14.NSPuUsNcoSD.SkillId == 3673 && CS_0024_003C_003E8__locals14.NSPuUsNcoSD.SkillType == 1 && CS_0024_003C_003E8__locals14.NSPuUsNcoSD.IsHurt && !CS_0024_003C_003E8__locals14.NSPuUsNcoSD.IsMiss && CS_0024_003C_003E8__locals14.NSPuUsNcoSD.AttackAffects.Any((AttackAffect e) => e.Id == CS_0024_003C_003E8__locals14.NSPuUsNcoSD.OffenseId && e.HasAllHp))
		{
			return CS_0024_003C_003E8__locals14.NSPuUsNcoSD.AttackAffects.Any(delegate(AttackAffect e)
			{
				if (e.Id != CS_0024_003C_003E8__locals14.NSPuUsNcoSD.OffenseId || e.Index != CS_0024_003C_003E8__locals14.NSPuUsNcoSD.OffenseIndex || e.HpVar.HitTimes <= 0)
				{
					goto IL_00a9;
				}
				if (e.HpVar.HpV >= 260)
				{
					int num2 = 12;
					while (true)
					{
						switch (num2)
						{
						case 992:
							break;
						case 4:
							goto end_IL_0003;
						case 2:
							goto IL_0055;
						case 1:
							goto IL_00a5;
						case 12:
							return true;
						default:
							goto IL_00a9;
						case 3:
							goto IL_00bb;
						}
						continue;
						end_IL_0003:
						break;
					}
				}
				if (e.HpVar.HpV <= 50)
				{
					goto IL_00a5;
				}
				goto IL_00bb;
				IL_00a3:
				return false;
				IL_00bb:
				if (CS_0024_003C_003E8__locals14.NSPuUsNcoSD != null)
				{
					goto IL_0055;
				}
				goto IL_00a3;
				IL_0055:
				if (CS_0024_003C_003E8__locals14.NSPuUsNcoSD.Weather == 22)
				{
					return CS_0024_003C_003E8__locals14.NSPuUsNcoSD.SkillBgFlag == 6;
				}
				goto IL_00a3;
				IL_00a9:
				return false;
				IL_00a5:
				return false;
			});
		}
		return false;
	}

	internal static bool aa1HDsuIWdC(int? P_0, int? P_1)
	{
		if (P_0.HasValue)
		{
			switch (P_0.GetValueOrDefault())
			{
			case 1:
			case 2:
			case 3:
				return P_0 == P_1;
			}
		}
		return false;
	}

	internal static bool JGaHDTjZE9m(SkillCastEvent P_0)
	{
		int num = 6;
		bool result = default(bool);
		while ((object)P_0 != null)
		{
			while (P_0.SkillType == 5 && !P_0.HasAffects)
			{
				while (!P_0.IsMiss)
				{
					while (true)
					{
						IL_01ab:
						int? implicitPhase = P_0.ImplicitPhase;
						while (true)
						{
							IL_01c3:
							if (!implicitPhase.HasValue)
							{
								goto IL_01e7;
							}
							goto IL_020c;
							IL_01e7:
							while (true)
							{
								IL_01e7_2:
								uint skillId = P_0.SkillId;
								while (true)
								{
									IL_0184:
									if (skillId <= 2997)
									{
										if (skillId > 1636)
										{
											goto IL_019e;
										}
										goto IL_01f5;
									}
									goto IL_0228;
									IL_0110:
									if (skillId != 1771)
									{
										goto IL_00de;
									}
									goto IL_0205;
									IL_0228:
									if (skillId <= 3666)
									{
										goto IL_00b1;
									}
									goto IL_0159;
									IL_0159:
									if (skillId <= 3677)
									{
										if (skillId != 3675)
										{
											goto IL_01b4;
										}
										goto IL_0205;
									}
									goto IL_016d;
									IL_00ee:
									if (skillId != 3915 && skillId != 3940)
									{
										goto end_IL_01f0;
									}
									goto IL_0205;
									IL_01b4:
									int num2;
									if (skillId != 3677)
									{
										num2 = 17;
										goto IL_0009;
									}
									goto IL_0205;
									IL_0205:
									return true;
									IL_0009:
									num = num2;
									while (true)
									{
										switch (num)
										{
										case 1018:
											break;
										case 25:
											goto end_IL_000a;
										case 29:
											goto IL_00de;
										case 37:
											goto IL_00ee;
										case 15:
											goto IL_00fe;
										case 23:
											goto IL_0110;
										case 18:
											goto IL_012d;
										case 7:
										case 8:
											return result;
										case 19:
											goto IL_013c;
										case 9:
											goto IL_0149;
										case 10:
											goto IL_0159;
										case 24:
											goto end_IL_0184;
										case 1:
											goto IL_016d;
										default:
											goto end_IL_01f0;
										case 12:
											goto IL_0184;
										case 11:
											goto IL_0194;
										case 22:
											goto IL_019e;
										case 13:
											goto IL_01ab;
										case 4:
											goto IL_01b4;
										case 2:
											goto IL_01c3;
										case 27:
											goto IL_01ce;
										case 28:
											goto IL_01e7_2;
										case 6:
											goto IL_01f0;
										case 0:
											goto IL_01f5;
										case 14:
										case 30:
											goto IL_0205;
										case 16:
											goto IL_020c;
										case 21:
											goto IL_021b;
										case 3:
											goto IL_0228;
										case 5:
											goto IL_0245;
										}
										continue;
										end_IL_000a:
										break;
									}
									goto IL_00b1;
									IL_00de:
									if (skillId != 2105)
									{
										goto end_IL_01f0;
									}
									goto IL_0205;
									IL_01f5:
									if (skillId > 464)
									{
										goto IL_013c;
									}
									if (skillId != 300)
									{
										goto IL_01ce;
									}
									goto IL_0205;
									IL_00b1:
									if (skillId <= 3482)
									{
										goto IL_00fe;
									}
									if (skillId != 3498)
									{
										goto IL_012d;
									}
									goto IL_0205;
									IL_01ce:
									if (skillId != 464)
									{
										num2 = 20;
										goto IL_0009;
									}
									goto IL_0205;
									IL_012d:
									if (skillId != 3666)
									{
										goto end_IL_01f0;
									}
									goto IL_0205;
									IL_019e:
									if (skillId <= 2105)
									{
										goto IL_0110;
									}
									goto IL_0149;
									IL_016d:
									if (skillId != 3746)
									{
										num = 37;
										goto IL_00ee;
									}
									goto IL_0205;
									IL_00fe:
									if (skillId - 3069 <= 1)
									{
										goto IL_0205;
									}
									goto IL_021b;
									IL_0149:
									if (skillId != 2857 && skillId != 2997)
									{
										goto end_IL_01f0;
									}
									goto IL_0205;
									IL_021b:
									if (skillId != 3482)
									{
										goto end_IL_01f0;
									}
									goto IL_0205;
									IL_013c:
									if (skillId != 1569)
									{
										goto IL_0194;
									}
									goto IL_0205;
									IL_0194:
									if (skillId != 1636)
									{
										goto end_IL_01f0;
									}
									goto IL_0205;
									end_IL_0184:
									break;
								}
								break;
							}
							break;
							IL_020c:
							if (implicitPhase.GetValueOrDefault() > 0)
							{
								goto end_IL_01f0;
							}
							goto IL_01e7;
						}
						break;
					}
				}
				break;
				IL_0245:;
			}
			break;
			end_IL_01f0:
			break;
			IL_01f0:;
		}
		return false;
	}

	internal static Window[] Windows(uint skill)
	{
		Window[] result;
		if (skill <= 2437)
		{
			if (skill > 1650)
			{
				switch (skill)
				{
				case 1674u:
					break;
				case 1842u:
					goto IL_0088;
				case 1933u:
					goto IL_013e;
				default:
					goto IL_0278;
				case 1758u:
					goto IL_02f2;
				case 2134u:
					goto IL_04a7;
				case 1762u:
					goto IL_04ef;
				case 2008u:
					goto IL_056d;
				case 2437u:
					goto IL_060a;
				case 2152u:
					goto IL_0882;
				case 1749u:
					goto IL_08cc;
				case 2136u:
					goto IL_09a2;
				case 2436u:
					goto IL_0ae5;
				case 2269u:
					goto IL_0c22;
				case 1791u:
					goto IL_0cad;
				case 2137u:
					goto IL_0d31;
				case 2035u:
					goto IL_0e8e;
				case 2398u:
					goto IL_0ed0;
				case 2302u:
					goto IL_0f5b;
				case 1880u:
					goto IL_0fc5;
				case 1734u:
					goto IL_10d7;
				case 2105u:
					goto IL_121a;
				case 1661u:
					goto IL_1346;
				case 1757u:
					goto IL_1391;
				}
				result = new Window[1]
				{
					new Window("weakness", 3, ActivationCondition.BloodMoon)
				};
			}
			else if (skill <= 1426)
			{
				if (skill <= 1252)
				{
					if (skill <= 1097)
					{
						if (skill == 500)
						{
							result = new Window[1]
							{
								new Window("temporary-dual-defense", 5, ActivationCondition.DemonShieldDefense, false, false, true, true)
							};
						}
						else
						{
							if (skill != 1097)
							{
								goto IL_0278;
							}
							result = new Window[1]
							{
								new Window("guard", 5, ActivationCondition.Hit, false, false, false, true, true)
							};
						}
					}
					else
					{
						if (skill == 1148)
						{
							goto IL_056d;
						}
						if (skill == 1247)
						{
							goto IL_023d;
						}
						if (skill != 1252)
						{
							goto IL_0278;
						}
						result = new Window[1]
						{
							new Window("weakness", 2, ActivationCondition.Hit, true, false, false, false, false, 0, BroadcastContinuationKind.ImplicitSettlement, true)
						};
					}
				}
				else if (skill > 1405)
				{
					if (skill != 1409)
					{
						if (skill == 1415)
						{
							goto IL_023d;
						}
						if (skill != 1426)
						{
							goto IL_0278;
						}
						result = new Window[2]
						{
							new Window("weakness", 3, ActivationCondition.Hit, true, false, false, true, false, 0, BroadcastContinuationKind.ImplicitSettlement, true),
							new Window("self-weakness", 3, ActivationCondition.Hit, false, false, false, true)
						};
					}
					else
					{
						result = new Window[1]
						{
							new Window("weakness", 3, ActivationCondition.GodTarget)
						};
					}
				}
				else
				{
					if (skill != 1400)
					{
						if (skill == 1405)
						{
							goto IL_023d;
						}
						goto IL_0278;
					}
					result = new Window[1]
					{
						new Window("weakness", GetWeaknessDuration(skill), ActivationCondition.Hit, true, false, false, true)
					};
				}
			}
			else if (skill <= 1565)
			{
				if (skill <= 1438)
				{
					if (skill != 1437)
					{
						if (skill != 1438)
						{
							goto IL_0278;
						}
						result = new Window[1]
						{
							new Window("weakness", 3, ActivationCondition.Hit, true, false, false, false, false, 0, BroadcastContinuationKind.ImplicitSettlement, true)
						};
					}
					else
					{
						result = new Window[2]
						{
							new Window("weakness", 2),
							new Window("shield-and-guard", 2, ActivationCondition.Hit, false)
						};
					}
				}
				else if (skill != 1455)
				{
					if (skill != 1513)
					{
						if (skill != 1565)
						{
							goto IL_0278;
						}
						result = new Window[1]
						{
							new Window("feather-dust", 1, ActivationCondition.Hit, false, false, false, true)
						};
					}
					else
					{
						result = new Window[1]
						{
							new Window("weakness-and-switch-lock", 4, ActivationCondition.Hit, true, false, false, true)
						};
					}
				}
				else
				{
					result = new Window[1]
					{
						new Window("weakness", GetWeaknessDuration(skill), ActivationCondition.Hit, true, false, false, false, false, 0, BroadcastContinuationKind.ImplicitSettlement, true)
					};
				}
			}
			else
			{
				if (skill > 1596)
				{
					if (skill != 1640)
					{
						if (skill != 1646)
						{
							if (skill == 1650)
							{
								result = new Window[1]
								{
									new Window("flame-shadow", 2, ActivationCondition.Hit, false)
								};
								goto IL_0a1a;
							}
							goto IL_0278;
						}
					}
					goto IL_023d;
				}
				if (skill != 1593)
				{
					if (skill != 1596)
					{
						goto IL_0278;
					}
					result = new Window[1]
					{
						new Window("tsunami-guard", 1, ActivationCondition.Always, false, false, true)
					};
				}
				else
				{
					result = new Window[1]
					{
						new Window("guard", 4, ActivationCondition.OwnGuard, false, false, false, true, true)
					};
				}
			}
		}
		else if (skill <= 3229)
		{
			switch (skill)
			{
			case 3044u:
				break;
			case 2625u:
				goto IL_00fe;
			case 2622u:
				goto IL_0163;
			default:
				goto IL_0278;
			case 2675u:
				goto IL_02bc;
			case 2647u:
				goto IL_033c;
			case 3198u:
				goto IL_0392;
			case 2904u:
			case 2905u:
			case 2906u:
			case 2907u:
			case 2908u:
			case 2909u:
			case 2910u:
			case 2911u:
			case 2912u:
			case 2913u:
			case 2914u:
			case 2915u:
			case 2916u:
			case 2917u:
			case 2918u:
			case 2919u:
			case 2920u:
			case 2921u:
			case 2922u:
			case 2923u:
			case 2924u:
			case 2925u:
			case 2926u:
			case 2927u:
			case 2928u:
			case 2929u:
			case 2930u:
			case 2931u:
			case 2932u:
			case 2933u:
			case 2934u:
			case 2935u:
			case 2936u:
			case 2937u:
			case 2938u:
			case 2940u:
			case 2941u:
			case 2942u:
			case 2943u:
			case 2944u:
			case 2945u:
			case 2946u:
			case 2947u:
			case 2948u:
			case 2949u:
			case 2950u:
			case 2951u:
			case 2952u:
			case 2953u:
			case 2954u:
			case 2955u:
			case 2956u:
			case 2957u:
			case 2958u:
			case 2959u:
			case 2960u:
			case 2961u:
			case 2962u:
			case 2963u:
				goto IL_0544;
			case 2674u:
				goto IL_09f7;
			case 2673u:
				goto IL_0a79;
			case 2528u:
				goto IL_0b0d;
			case 2939u:
				goto IL_0b92;
			case 2623u:
				goto IL_0bfc;
			case 2591u:
				goto IL_0c87;
			case 3229u:
				goto IL_0cfb;
			case 2600u:
				goto IL_0e1f;
			case 2711u:
				goto IL_0f1f;
			case 3228u:
				goto IL_0fa0;
			case 2502u:
				goto IL_110d;
			case 2903u:
				goto IL_1153;
			case 2682u:
				goto IL_1178;
			case 2565u:
				goto IL_1296;
			case 2970u:
				goto IL_12d5;
			case 3047u:
				goto IL_1453;
			case 2684u:
				goto IL_14c0;
			}
			result = new Window[1]
			{
				new Window("guard", 6, ActivationCondition.OwnGuard, false, false, false, false, true)
			};
		}
		else if (skill <= 3666)
		{
			if (skill <= 3457)
			{
				if (skill > 3309)
				{
					if (skill != 3350)
					{
						if (skill != 3370)
						{
							if (skill != 3457)
							{
								goto IL_0278;
							}
							result = new Window[1]
							{
								new Window("weakness-and-healing", 3, ActivationCondition.FreezeImmune)
							};
						}
						else
						{
							result = new Window[1]
							{
								new Window("healing-increase", 5, ActivationCondition.Always, false)
							};
						}
					}
					else
					{
						result = new Window[1]
						{
							new Window("induced-action", 1, ActivationCondition.KaliArgumentOpening, true, false, false, true)
						};
					}
				}
				else if (skill != 3308)
				{
					if (skill != 3309)
					{
						goto IL_0278;
					}
					result = new Window[1]
					{
						new Window("negative-immunity", 6, ActivationCondition.OwnNegativeGuard, false, false, false, false, true, 6)
					};
				}
				else
				{
					result = new Window[1]
					{
						new Window("weakness", 3, ActivationCondition.PreviousPower)
					};
				}
			}
			else if (skill > 3484)
			{
				if (skill == 3494)
				{
					result = new Window[1]
					{
						new Window("negative-immunity", 4, ActivationCondition.OwnNegativeGuard, false, false, false, false, true, 5)
					};
				}
				else if (skill == 3665)
				{
					result = new Window[1]
					{
						new Window("puppet-mask", 4, ActivationCondition.PuppetMaskOpening, false, false, true, false, false, 0, BroadcastContinuationKind.ConditionalSettlement)
					};
				}
				else
				{
					if (skill != 3666)
					{
						goto IL_0278;
					}
					result = new Window[1]
					{
						new Window("power-bonus", 2, ActivationCondition.LowerAfterRecovery, false, false, true)
					};
				}
			}
			else if (skill == 3466)
			{
				result = new Window[1]
				{
					new Window("healing-reduction", 4)
				};
			}
			else
			{
				if (skill != 3484)
				{
					goto IL_0278;
				}
				result = new Window[1]
				{
					new Window("damage-reduction-or-immunity", 1)
				};
			}
		}
		else if (skill <= 3771)
		{
			if (skill > 3723)
			{
				if (skill == 3736)
				{
					result = new Window[1]
					{
						new Window("evasion", 1, ActivationCondition.LowerCurrentHp, false)
					};
				}
				else if (skill == 3746)
				{
					result = new Window[1]
					{
						new Window("power-defense", 1, ActivationCondition.Hit, false)
					};
				}
				else
				{
					if (skill != 3771)
					{
						goto IL_0278;
					}
					result = new Window[2]
					{
						new Window("negative-immunity", 1, ActivationCondition.Hit, false),
						new Window("lemon-accuracy", 4, ActivationCondition.Hit, false)
					};
				}
			}
			else if (skill != 3697)
			{
				if (skill != 3723)
				{
					goto IL_0278;
				}
				result = new Window[1]
				{
					new Window("weakness", 3, ActivationCondition.SuperEffectiveHit)
				};
			}
			else
			{
				result = new Window[1]
				{
					new Window("power-drain", 2, ActivationCondition.Always, false)
				};
			}
		}
		else if (skill <= 3886)
		{
			if (skill != 3791)
			{
				if (skill == 3814)
				{
					result = new Window[1]
					{
						new Window("healing-reduction", 3, ActivationCondition.CharmedTargetReduction, true, true)
					};
				}
				else
				{
					if (skill != 3886)
					{
						goto IL_0278;
					}
					result = new Window[1]
					{
						new Window("weakness", 3, ActivationCondition.NegativeTarget)
					};
				}
			}
			else
			{
				result = new Window[1]
				{
					new Window("soul-prison", 3, ActivationCondition.Hit, true, false, false, true)
				};
			}
		}
		else if (skill == 3915)
		{
			result = new Window[1]
			{
				new Window("guard", 8, ActivationCondition.OwnGuard, false, false, false, false, true, 2)
			};
		}
		else
		{
			if (skill != 3955)
			{
				if (skill != 3965)
				{
					goto IL_0278;
				}
				result = new Window[1]
				{
					new Window("negative-stage-reversal", 5, ActivationCondition.DragonHorseOpening, false, false, false, false, false, 0, BroadcastContinuationKind.ConditionalSettlement)
				};
			}
			else
			{
				result = new Window[1]
				{
					new Window("healing-reduction", 5, ActivationCondition.AfterTargetAction)
				};
			}
		}
		goto IL_0a1a;
		IL_00fe:
		result = new Window[2]
		{
			new Window("healing-reduction", 3, ActivationCondition.ShirleyFogReduction),
			new Window("weakness", 3, ActivationCondition.ShirleyFogWeakness)
		};
		goto IL_0a1a;
		IL_0cad:
		result = new Window[2]
		{
			new Window("weakness", 3),
			new Window("shield", 3, ActivationCondition.Hit, false)
		};
		goto IL_0a1a;
		IL_1391:
		result = new Window[1]
		{
			new Window("induce-repeat", 2)
		};
		goto IL_0a1a;
		IL_1153:
		result = new Window[1]
		{
			new Window("weakness", 2, ActivationCondition.MagicAboveTwo)
		};
		goto IL_0a1a;
		IL_02f2:
		result = new Window[1]
		{
			new Window("evasion", 1, ActivationCondition.Hit, false)
		};
		goto IL_0a1a;
		IL_0b92:
		result = new Window[1]
		{
			new Window("power-damage-boost", 6, ActivationCondition.Always, false)
		};
		goto IL_0a1a;
		IL_0544:
		;
		if (skill == 2941)
		{
			result = new Window[1]
			{
				new Window("resisted-healing-reduction", 3, ActivationCondition.ResistedPower)
			};
		}
		else
		{
			if (skill != 2963)
			{
				goto IL_0278;
			}
			result = new Window[1]
			{
				new Window("weakness", GetWeaknessDuration(skill), ActivationCondition.FreezeImmune)
			};
		}
		goto IL_0a1a;
		IL_0278:
		result = ((GetWeaknessDuration(skill) > 0) ? new Window[1]
		{
			new Window("weakness", GetWeaknessDuration(skill))
		} : ((WGBHDZiuZxy(skill) <= 0 || jPcHDlID8rx(skill)) ? Array.Empty<Window>() : new Window[1]
		{
			new Window("guard", WGBHDZiuZxy(skill), ActivationCondition.Hit, false, false, false, true, true, 0, BroadcastContinuationKind.ImplicitSettlement, false, false, true)
		}));
		goto IL_0a1a;
		IL_023d:
		result = new Window[1]
		{
			new Window("weakness", GetWeaknessDuration(skill), ActivationCondition.Unresolved)
		};
		goto IL_0a1a;
		IL_0a1a:
		return result;
		IL_0fc5:
		result = new Window[1]
		{
			new Window("grass-spirit-dodge", 1, ActivationCondition.Hit, false, false, false, true)
		};
		goto IL_0a1a;
		IL_04ef:
		result = new Window[1]
		{
			new Window("weakness", 1, ActivationCondition.Rose, true, false, true, false, false, 0, BroadcastContinuationKind.ImplicitSettlement, true)
		};
		goto IL_0a1a;
		IL_10d7:
		result = new Window[1]
		{
			new Window("armor-shield", 3, ActivationCondition.ArmorShieldOpening, false)
		};
		goto IL_0a1a;
		IL_0088:
		result = new Window[1]
		{
			new Window("extra-pp", 3, ActivationCondition.ExtraPp)
		};
		goto IL_0a1a;
		IL_12d5:
		result = new Window[2]
		{
			new Window("guard", WGBHDZiuZxy(skill), ActivationCondition.Hit, false, false, false, true, true),
			new Window("extra-pp", 4, ActivationCondition.RhythmExtraPp)
		};
		goto IL_0a1a;
		IL_1178:
		result = new Window[1]
		{
			new Window("guard", 6, ActivationCondition.OwnGuard, false, false, false, false, true)
		};
		goto IL_0a1a;
		IL_0a79:
		result = new Window[1]
		{
			new Window("fire-power-boost", 5, ActivationCondition.FirePowerBoost, false)
		};
		goto IL_0a1a;
		IL_09f7:
		result = new Window[1]
		{
			new Window("fire-double-pp", 4, ActivationCondition.FirePpPair)
		};
		goto IL_0a1a;
		IL_0cfb:
		result = new Window[1]
		{
			new Window("lion-stage-lock", 3, ActivationCondition.LionStageLock)
		};
		goto IL_0a1a;
		IL_02bc:
		result = new Window[1]
		{
			new Window("weakness", 1, ActivationCondition.FireWeakening, true, false, true)
		};
		goto IL_0a1a;
		IL_1453:
		result = new Window[1]
		{
			new Window("extra-pp", 4, ActivationCondition.ExtraPp)
		};
		goto IL_0a1a;
		IL_056d:
		result = new Window[1]
		{
			new Window("weakness", GetWeaknessDuration(skill), ActivationCondition.Always)
		};
		goto IL_0a1a;
		IL_0163:
		result = new Window[1]
		{
			new Window("a101-overdrive", 4, ActivationCondition.A101Overdrive, false)
		};
		goto IL_0a1a;
		IL_14c0:
		result = new Window[1]
		{
			new Window("healing-reduction", 3, ActivationCondition.HealingDrops25, true, true)
		};
		goto IL_0a1a;
		IL_0f1f:
		result = new Window[1]
		{
			new Window("healing-reduction", 3, ActivationCondition.NoPriorDamageReduction, true, true)
		};
		goto IL_0a1a;
		IL_08cc:
		result = new Window[1]
		{
			new Window("damage-cap", 4, ActivationCondition.Hit, false, false, false, false, false, 0, BroadcastContinuationKind.ImplicitSettlement, false, true)
		};
		goto IL_0a1a;
		IL_0d31:
		result = new Window[1]
		{
			new Window("survival-expiry", 1, ActivationCondition.Always, false)
		};
		goto IL_0a1a;
		IL_0bfc:
		result = new Window[1]
		{
			new Window("extra-pp", 4, ActivationCondition.ExtraPp)
		};
		goto IL_0a1a;
		IL_0b0d:
		result = new Window[1]
		{
			new Window("same-type-trigger", 6, ActivationCondition.OwnGuard, false, false, false, false, false, 0, BroadcastContinuationKind.ConditionalSettlement)
		};
		goto IL_0a1a;
		IL_0c87:
		result = new Window[1]
		{
			new Window("self-stage-lock", 3, ActivationCondition.OwnStageLock, false)
		};
		goto IL_0a1a;
		IL_0ed0:
		result = new Window[2]
		{
			new Window("evasion", 1, ActivationCondition.Hit, false),
			new Window("extra-pp", 3, ActivationCondition.ExtraPp, true, false, true)
		};
		goto IL_0a1a;
		IL_110d:
		result = new Window[1]
		{
			new Window("healing-reduction", 3, ActivationCondition.NegativeImmune)
		};
		goto IL_0a1a;
		IL_0392:
		result = new Window[2]
		{
			new Window("potion-healing-reduction", 3, ActivationCondition.PotionHealingReduction, true, false, false, true),
			new Window("potion-healing-reduction", 3, ActivationCondition.PotionHealingReduction, false, false, false, true)
		};
		goto IL_0a1a;
		IL_0e8e:
		result = new Window[2]
		{
			new Window("power-damage-immunity", 2, ActivationCondition.Always, false),
			new Window("extra-pp", 3, ActivationCondition.PurpleBarrierExtraPp, true, false, true)
		};
		goto IL_0a1a;
		IL_0882:
		result = new Window[1]
		{
			new Window("healing-reduction", 5, ActivationCondition.Always, true, true, true)
		};
		goto IL_0a1a;
		IL_1296:
		result = new Window[2]
		{
			new Window("target-defense", 5, ActivationCondition.Hit, true, false, true),
			new Window("fear-refund", 1, ActivationCondition.FearImmuneRefund, false)
		};
		goto IL_0a1a;
		IL_0c22:
		result = new Window[1]
		{
			new Window("delayed-mark-detonation", 4, ActivationCondition.Always, false, false, false, false, false, 0, BroadcastContinuationKind.DelayedSettlement)
		};
		goto IL_0a1a;
		IL_013e:
		result = new Window[1]
		{
			new Window("weakness", 3, ActivationCondition.Lightning)
		};
		goto IL_0a1a;
		IL_0e1f:
		result = new Window[1]
		{
			new Window("weakness", GetWeaknessDuration(skill), ActivationCondition.FreezeImmune, true, false, false, false, false, 0, BroadcastContinuationKind.ImplicitSettlement, true)
		};
		goto IL_0a1a;
		IL_033c:
		result = new Window[1]
		{
			new Window("guard", 3, ActivationCondition.OwnGuard, false, false, false, false, true, 4)
		};
		goto IL_0a1a;
		IL_1346:
		result = new Window[1]
		{
			new Window("evasion", 1, ActivationCondition.Always, false, false, false, true)
		};
		goto IL_0a1a;
		IL_0fa0:
		result = new Window[1]
		{
			new Window("coercion-window", 2, ActivationCondition.Hit, false)
		};
		goto IL_0a1a;
		IL_09a2:
		result = new Window[1]
		{
			new Window("healing-reduction", 2, ActivationCondition.Rate70, true, true)
		};
		goto IL_0a1a;
		IL_04a7:
		result = new Window[1]
		{
			new Window("self-recovery", 4, ActivationCondition.Hit, false)
		};
		goto IL_0a1a;
		IL_060a:
		result = new Window[1]
		{
			new Window("extra-pp", 3, ActivationCondition.ExtraPp)
		};
		goto IL_0a1a;
		IL_0f5b:
		result = new Window[1]
		{
			new Window("weakness", 3, ActivationCondition.Hit, true, false, false, true)
		};
		goto IL_0a1a;
		IL_0ae5:
		result = new Window[1]
		{
			new Window("healing-reduction", 4, ActivationCondition.Hit, true, true)
		};
		goto IL_0a1a;
		IL_121a:
		result = new Window[1]
		{
			new Window("power-damage-reduction", 1, ActivationCondition.DawnFlowOpening, false)
		};
		goto IL_0a1a;
	}

	static ImplicitContinuationCatalog()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		h3nHDAfMQs7 = (from g in GuardKnowledgeCatalog.NS4gA5VsMbk
			group g by g.Id).ToDictionary((IGrouping<uint, GuardKnowledgeDefinition> g) => g.Key, (IGrouping<uint, GuardKnowledgeDefinition> g) => g.Max((GuardKnowledgeDefinition v) => v.PFHgThvmiJA()));
	}
}
