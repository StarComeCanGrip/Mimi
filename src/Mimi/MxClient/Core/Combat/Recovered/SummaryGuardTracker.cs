using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal static class SummaryGuardTracker
{
	internal struct OpeningField(int P_0, int P_1, ushort? P_2, int P_3, ushort? P_4) : IEquatable<OpeningField>
	{
		[CompilerGenerated]
		private int EeqEQGfAFRP = P_0;

		[CompilerGenerated]
		private int gk7EQ6H7iHQ = P_1;

		[CompilerGenerated]
		private ushort? AiHEQoSEWQs = P_2;

		[CompilerGenerated]
		private int OE5EQMKf2ah = P_3;

		[CompilerGenerated]
		private ushort? LxpEQSLIWkw = P_4;

		[SpecialName]
		[CompilerGenerated]
		public int xGEERsQUaU2()
		{
			return EeqEQGfAFRP;
		}

		[SpecialName]
		[CompilerGenerated]
		public void B6xERTC5DuP(int P_0)
		{
			EeqEQGfAFRP = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int s3rER14mklK()
		{
			return gk7EQ6H7iHQ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void wQDERfjnWxP(int P_0)
		{
			gk7EQ6H7iHQ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ushort? HVHEQbP4CsV()
		{
			return AiHEQoSEWQs;
		}

		[SpecialName]
		[CompilerGenerated]
		public void GBrEQy3fEeP(ushort? P_0)
		{
			AiHEQoSEWQs = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int f9nEQHRA3rI()
		{
			return OE5EQMKf2ah;
		}

		[SpecialName]
		[CompilerGenerated]
		public void SAsEQ0IeG10(int P_0)
		{
			OE5EQMKf2ah = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ushort? BLmEQucqDdD()
		{
			return LxpEQSLIWkw;
		}

		[SpecialName]
		[CompilerGenerated]
		public void IjREQKv0c90(ushort? P_0)
		{
			LxpEQSLIWkw = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("OpeningField");
			stringBuilder.Append(" { ");
			if (khdERkKZgAd(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool khdERkKZgAd(StringBuilder P_0)
		{
			P_0.Append("Weather = ");
			P_0.Append(xGEERsQUaU2().ToString());
			P_0.Append(", MySlot = ");
			P_0.Append(s3rER14mklK().ToString());
			P_0.Append(", MyMask = ");
			P_0.Append(HVHEQbP4CsV().ToString());
			P_0.Append(", RivalSlot = ");
			P_0.Append(f9nEQHRA3rI().ToString());
			P_0.Append(", RivalMask = ");
			P_0.Append(BLmEQucqDdD().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(OpeningField P_0, OpeningField P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(OpeningField P_0, OpeningField P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<int>.Default.GetHashCode(EeqEQGfAFRP) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(gk7EQ6H7iHQ)) * -1521134295 + EqualityComparer<ushort?>.Default.GetHashCode(AiHEQoSEWQs)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(OE5EQMKf2ah)) * -1521134295 + EqualityComparer<ushort?>.Default.GetHashCode(LxpEQSLIWkw);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is OpeningField)
			{
				return Equals((OpeningField)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(OpeningField P_0)
		{
			if (EqualityComparer<int>.Default.Equals(EeqEQGfAFRP, P_0.EeqEQGfAFRP) && EqualityComparer<int>.Default.Equals(gk7EQ6H7iHQ, P_0.gk7EQ6H7iHQ) && EqualityComparer<ushort?>.Default.Equals(AiHEQoSEWQs, P_0.AiHEQoSEWQs) && EqualityComparer<int>.Default.Equals(OE5EQMKf2ah, P_0.OE5EQMKf2ah))
			{
				return EqualityComparer<ushort?>.Default.Equals(LxpEQSLIWkw, P_0.LxpEQSLIWkw);
			}
			return false;
		}

		[CompilerGenerated]
		public void GelERp5IJqv(out int P_0, out int P_1, out ushort? P_2, out int P_3, out ushort? P_4)
		{
			P_0 = xGEERsQUaU2();
			P_1 = s3rER14mklK();
			P_2 = HVHEQbP4CsV();
			P_3 = f9nEQHRA3rI();
			P_4 = BLmEQucqDdD();
		}

		static OpeningField()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope4_0
	{
		public FightResult Q7xEQn9qdYP;

		public CombatRules kkNEQa0mDIL;

		internal bool P6JEQ434a2y(SpiritState? pet)
		{
			if (pet != null && pet.yPegipCkSp2() + 1 == Q7xEQn9qdYP.Round)
			{
				return pet.gNZgi2753Ta().Any((SummaryGuardReceipt r) => r.TDJg1gX68NJ() == 3915 && !r.VSZg1onJOEg() && r.IZug1EfYBgq() >= Q7xEQn9qdYP.Round);
			}
			return false;
		}

		internal void OViEQi2yUWa(SpiritState? pet, uint owner)
		{
			if (pet == null || pet.yPegipCkSp2() > Q7xEQn9qdYP.Round)
			{
				return;
			}
			if (!pet.Died && pet.FieldStatusKnown && nVjg1OGrE8A(pet.ImmuneStatus) && Q7xEQn9qdYP.Round - pet.yPegipCkSp2() <= 1)
			{
				FightSettlementContext wi2gqyHa9Yj = Q7xEQn9qdYP.wi2gqyHa9Yj;
				if (wi2gqyHa9Yj == null || !wi2gqyHa9Yj.ghFgUQqgkFF())
				{
					if (pet.gNZgi2753Ta().Any((SummaryGuardReceipt r) => r.IZug1EfYBgq() <= Q7xEQn9qdYP.Round))
					{
						pet.qADgi9r8rml(pet.gNZgi2753Ta().Where(delegate(SummaryGuardReceipt r)
						{
							SummaryGuardReceipt summaryGuardReceipt = r;
							return summaryGuardReceipt.IZug1EfYBgq() > Q7xEQn9qdYP.Round;
						}).ToArray());
					}
					goto IL_00d8;
				}
			}
			pet.qADgi9r8rml(Array.Empty<SummaryGuardReceipt>());
			goto IL_00d8;
			IL_00d8:
			pet.KIVgisfoR8g(Q7xEQn9qdYP.Round);
			if (!pet.Died && nVjg1OGrE8A(pet.ImmuneStatus) && kkNEQa0mDIL.Computation.Q9ogRESXq8X(owner, (byte)pet.Index))
			{
				int? num = kkNEQa0mDIL.Computation.yc5gR0U1Obw(owner, (byte)pet.Index);
				DsVg1Yr3ovj(pet, 3915u, Q7xEQn9qdYP.Round + (uint)(num ?? 1), num.HasValue, P_4: true);
			}
			else if (pet.gNZgi2753Ta().Any((SummaryGuardReceipt r) => r.VSZg1onJOEg()))
			{
				pet.qADgi9r8rml(pet.gNZgi2753Ta().Where(delegate(SummaryGuardReceipt r)
				{
					SummaryGuardReceipt summaryGuardReceipt = r;
					return !summaryGuardReceipt.VSZg1onJOEg();
				}).ToArray());
			}
		}

		static CallbackScope4_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope4_1
	{
		public AttackResInfo ITqEQZjy0Fq;

		public SpiritState lNDEQUvxYPs;

		static CallbackScope4_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope5_0
	{
		public uint lqOEQt67GoO;

		static CallbackScope5_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static bool nVjg1OGrE8A(ushort P_0)
	{
		if (P_0 != 8191)
		{
			return (P_0 & 0x8000) != 0;
		}
		return true;
	}

	internal static OpeningField MEog1D3gbJU(BattleState P_0, uint P_1)
	{
		SpiritState spiritState = P_0.ActiveOf(mine: true);
		SpiritState spiritState2 = P_0.ActiveOf(mine: false);
		int p_ = ((P_0.WeatherEndRound > P_1) ? P_0.WeatherId : 0);
		return new OpeningField(p_, P_0.MyActiveIndex, (P_0.Round < P_1 && spiritState != null && spiritState.FieldStatusKnown) ? new ushort?(spiritState.ImmuneStatus) : ((ushort?)null), P_0.RivalActiveIndex, (P_0.Round < P_1 && spiritState2 != null && spiritState2.FieldStatusKnown) ? new ushort?(spiritState2.ImmuneStatus) : ((ushort?)null));
	}

	internal static string? lC7g1JfLv8W(SpiritState P_0)
	{
		if (!P_0.Died && P_0.FieldStatusKnown && nVjg1OGrE8A(P_0.ImmuneStatus) && P_0.gNZgi2753Ta().Length != 0)
		{
			SummaryGuardReceipt[] source = P_0.gNZgi2753Ta();
			if (!source.Any((SummaryGuardReceipt r) => !r.kPkg1PUdlSp()))
			{
				return $"防控{source.Max((SummaryGuardReceipt r) => r.IZug1EfYBgq()) - P_0.yPegipCkSp2()}回合";
			}
			return "防控";
		}
		return null;
	}

	internal static void Y3Cg1dqHkBu(FightResult P_0, CombatModel P_1, CombatRules P_2, BattleBroadcast P_3, OpeningField P_4)
	{
		CallbackScope4_0 callbackScope4_ = new CallbackScope4_0();
		callbackScope4_.Q7xEQn9qdYP = P_0;
		callbackScope4_.kkNEQa0mDIL = P_2;
		if (callbackScope4_.Q7xEQn9qdYP.Round == 0)
		{
			return;
		}
		SpiritState spiritState = P_1.State.ActiveOf(mine: true);
		SpiritState spiritState2 = P_1.State.ActiveOf(mine: false);
		bool flag = callbackScope4_.P6JEQ434a2y(spiritState);
		bool flag2 = callbackScope4_.P6JEQ434a2y(spiritState2);
		callbackScope4_.OViEQi2yUWa(spiritState, P_1.MyUin);
		callbackScope4_.OViEQi2yUWa(spiritState2, P_1.RivalUin);
		int num = 0;
		int num2 = P_4.xGEERsQUaU2();
		ushort? num3 = ((P_4.s3rER14mklK() == spiritState?.Index) ? P_4.HVHEQbP4CsV() : ((ushort?)null));
		ushort? num4 = num3;
		ushort? num5 = ((P_4.f9nEQHRA3rI() == spiritState2?.Index) ? P_4.BLmEQucqDdD() : ((ushort?)null));
		ushort? num6 = num5;
		foreach (FightBlock block in callbackScope4_.Q7xEQn9qdYP.Blocks)
		{
			CallbackScope4_1 CS_0024_003C_003E8__locals96 = new CallbackScope4_1();
			object value = block.Value;
			CS_0024_003C_003E8__locals96.ITqEQZjy0Fq = value as AttackResInfo;
			if (CS_0024_003C_003E8__locals96.ITqEQZjy0Fq == null)
			{
				continue;
			}
			num++;
			bool flag3 = CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseId == P_1.MyUin;
			if (!flag3 && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseId != P_1.RivalUin)
			{
				continue;
			}
			CS_0024_003C_003E8__locals96.lNDEQUvxYPs = (flag3 ? spiritState : spiritState2);
			SpiritState spiritState3 = ((!flag3) ? spiritState : spiritState2);
			ushort? num7 = (flag3 ? num4 : num6);
			int num8 = num2;
			if (CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.Weather != 0)
			{
				num2 = CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.Weather;
			}
			if (spiritState3?.Index == CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.DefenseIndex)
			{
				if (!flag3)
				{
					num4 = CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OtherImbuff;
				}
				else
				{
					num6 = CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OtherImbuff;
				}
			}
			if (CS_0024_003C_003E8__locals96.lNDEQUvxYPs == null || CS_0024_003C_003E8__locals96.lNDEQUvxYPs.Index != CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseIndex)
			{
				continue;
			}
			uint skillId;
			if (CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillType == 2)
			{
				skillId = CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillId;
				if (skillId >= 1 && skillId <= 6 && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillId != CS_0024_003C_003E8__locals96.lNDEQUvxYPs.Index)
				{
					CS_0024_003C_003E8__locals96.lNDEQUvxYPs.qADgi9r8rml(Array.Empty<SummaryGuardReceipt>());
				}
			}
			if (flag3)
			{
				num4 = CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.MyImbuff;
			}
			else
			{
				num6 = CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.MyImbuff;
			}
			if (CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillType != 1 || CS_0024_003C_003E8__locals96.lNDEQUvxYPs.Died || !nVjg1OGrE8A(CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.MyImbuff) || !nVjg1OGrE8A(CS_0024_003C_003E8__locals96.lNDEQUvxYPs.ImmuneStatus))
			{
				continue;
			}
			FightSettlementContext wi2gqyHa9Yj = callbackScope4_.Q7xEQn9qdYP.wi2gqyHa9Yj;
			if (wi2gqyHa9Yj != null && wi2gqyHa9Yj.B8VgUVEvgv7(num))
			{
				continue;
			}
			bool flag4 = CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.AttackAffects.Any(delegate(AttackAffect f)
			{
				if (f.Id == CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseId && f.Index == CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseIndex)
				{
					HpVar hpVar = f.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes > 0)
					{
						return hpVar.HpV > 0;
					}
					return false;
				}
				return false;
			});
			int num9 = (flag3 ? (P_1.GetActionRequestTracker().HasMatchingAck(callbackScope4_.Q7xEQn9qdYP.Round, CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseIndex, CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillId) ? 1 : 0) : 0);
			bool flag5 = (byte)num9 != 0;
			bool flag6 = callbackScope4_.kkNEQa0mDIL.Continuations.KX8gwRO20Jt(CS_0024_003C_003E8__locals96.ITqEQZjy0Fq, num);
			int num10;
			if (!num7.HasValue)
			{
				num10 = 0;
			}
			else
			{
				ushort valueOrDefault = num7.GetValueOrDefault();
				num10 = ((!nVjg1OGrE8A(valueOrDefault)) ? 1 : 0);
			}
			bool flag7 = (byte)num10 != 0;
			int num11 = (((flag3 ? flag : flag2) && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillId == 3915) ? 1 : 0);
			bool flag8 = (byte)num11 != 0;
			int num12 = ((CS_0024_003C_003E8__locals96.ITqEQZjy0Fq != null && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillId == 3962 && !CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.IsMiss) ? 1 : 0);
			bool flag9 = (num12 & (flag4 ? 1 : 0)) != 0 && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseId && f.Index == CS_0024_003C_003E8__locals96.lNDEQUvxYPs.Index && f.ProVars.Ve > 0);
			skillId = CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillId;
			int num13;
			int num14;
			int num15;
			bool flag10;
			if (skillId > 2432)
			{
				if (skillId > 3044)
				{
					if (skillId == 3746)
					{
						if (flag4 && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseId && f.HasAllHp))
						{
							if (!CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.IsMiss && num7.HasValue)
							{
								ushort valueOrDefault2 = num7.GetValueOrDefault();
								if (!nVjg1OGrE8A(valueOrDefault2))
								{
									num13 = 3;
									goto IL_0adf;
								}
							}
							num13 = callbackScope4_.kkNEQa0mDIL.GuardFormula.NUlgsZZl9ct(CS_0024_003C_003E8__locals96.ITqEQZjy0Fq);
							goto IL_0adf;
						}
					}
					else if (skillId != 3915)
					{
						if (skillId == 3962)
						{
							if (CS_0024_003C_003E8__locals96.ITqEQZjy0Fq != null && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.Weather == 1)
							{
								byte skillBgFlag = CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillBgFlag;
								if (skillBgFlag == 6 || skillBgFlag == 8)
								{
									flag10 = true;
									goto IL_097a;
								}
							}
							flag10 = false;
							goto IL_097a;
						}
					}
					else if (flag8 && !CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.IsMiss && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseId && f.Index == CS_0024_003C_003E8__locals96.lNDEQUvxYPs.Index && f.ProVars.Pa == 1) && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseId && f.Index == CS_0024_003C_003E8__locals96.lNDEQUvxYPs.Index && f.ProVars.Ma == 1) && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseId && f.Index == CS_0024_003C_003E8__locals96.lNDEQUvxYPs.Index && f.IsPp))
					{
						num14 = 2;
						goto IL_104c;
					}
					goto IL_1042;
				}
				if (skillId != 2479)
				{
					if (skillId != 2797)
					{
						if (skillId != 3044)
						{
							num15 = 0;
							goto IL_1052;
						}
						if (!flag4 || (!flag5 && !P_3.yjwgDpqxGkb(callbackScope4_.Q7xEQn9qdYP.Round, num, CS_0024_003C_003E8__locals96.ITqEQZjy0Fq) && (CS_0024_003C_003E8__locals96.ITqEQZjy0Fq == null || CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.Weather != 19 || CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillBgFlag != 6)))
						{
							goto IL_1042;
						}
						num14 = 6;
					}
					else
					{
						if (!(flag5 || flag6))
						{
							goto IL_1042;
						}
						num14 = callbackScope4_.kkNEQa0mDIL.GuardFormula.NUlgsZZl9ct(CS_0024_003C_003E8__locals96.ITqEQZjy0Fq);
					}
				}
				else
				{
					if (num8 <= 0 || num8 == 21 || num8 == 100 || CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.Weather != 100 || !CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseId && f.Index == CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseIndex && f.ProVars.Ma > 0))
					{
						goto IL_1042;
					}
					num14 = 3;
				}
			}
			else
			{
				if (skillId > 2041)
				{
					if (skillId != 2103)
					{
						if (skillId == 2228)
						{
							if (flag4)
							{
								if (flag5 || callbackScope4_.kkNEQa0mDIL.GuardFormula.IsConfirmedPrimaryAttempt(CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseId, CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseIndex, CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillId))
								{
									goto IL_0eea;
								}
								if (num7.HasValue)
								{
									ushort valueOrDefault3 = num7.GetValueOrDefault();
									if (!nVjg1OGrE8A(valueOrDefault3))
									{
										goto IL_0eea;
									}
								}
							}
						}
						else if (skillId == 2432 && num7.HasValue)
						{
							ushort valueOrDefault4 = num7.GetValueOrDefault();
							if (!nVjg1OGrE8A(valueOrDefault4) && num8 > 0 && num8 != 17 && num8 != 100 && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.Weather == 0 && !CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.IsMiss)
							{
								num14 = 1;
								goto IL_104c;
							}
						}
					}
					else if ((flag6 || flag5 || flag7 || (CS_0024_003C_003E8__locals96.ITqEQZjy0Fq != null && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.Weather == 22 && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillBgFlag == 6)) && (flag4 || CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseId && f.Index == CS_0024_003C_003E8__locals96.lNDEQUvxYPs.Index && f.BuffVars.Any(delegate(BuffInfo buffInfo)
					{
						if (buffInfo.BuffType == 2)
						{
							byte id = buffInfo.Id;
							if (id >= 1)
							{
								return id <= 13;
							}
							return false;
						}
						return false;
					}))))
					{
						num14 = 5;
						goto IL_104c;
					}
					goto IL_1042;
				}
				if (skillId != 2024)
				{
					if (skillId != 2041 || !((flag6 || flag5 || flag7) && flag4))
					{
						goto IL_1042;
					}
					num14 = 3;
				}
				else
				{
					if (num8 <= 0 || num8 == 21 || num8 == 100 || CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.IsMiss || !CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.DefenseId && f.IsPp))
					{
						goto IL_1042;
					}
					num14 = 2;
				}
			}
			goto IL_104c;
			IL_1042:
			num14 = 0;
			goto IL_104c;
			IL_104c:
			num15 = num14;
			goto IL_1052;
			IL_097a:
			if (!(flag10 && flag4))
			{
				if (!flag9)
				{
					goto IL_1042;
				}
				num14 = callbackScope4_.kkNEQa0mDIL.GuardFormula.NUlgsZZl9ct(CS_0024_003C_003E8__locals96.ITqEQZjy0Fq);
			}
			else
			{
				num14 = CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillBgFlag;
			}
			goto IL_104c;
			IL_0eea:
			num14 = 6;
			goto IL_104c;
			IL_0adf:
			num14 = num13;
			goto IL_104c;
			IL_1052:
			if (num15 <= 0)
			{
				if (flag9)
				{
					DsVg1Yr3ovj(CS_0024_003C_003E8__locals96.lNDEQUvxYPs, CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillId, callbackScope4_.Q7xEQn9qdYP.Round + 6, P_3: false);
					continue;
				}
				if (CS_0024_003C_003E8__locals96.ITqEQZjy0Fq != null && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillId == 2622)
				{
					byte skillBgFlag = CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SuperformType;
					if ((skillBgFlag == 1 || skillBgFlag == 3) && CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.MyImdebuff > 0)
					{
						flag10 = true;
						goto IL_0da1;
					}
				}
				flag10 = false;
				goto IL_0da1;
			}
			DsVg1Yr3ovj(CS_0024_003C_003E8__locals96.lNDEQUvxYPs, CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillId, callbackScope4_.Q7xEQn9qdYP.Round + (uint)num15, P_3: true);
			continue;
			IL_0da1:
			int num16 = ((flag10 && CS_0024_003C_003E8__locals96.lNDEQUvxYPs.Id == 2930) ? 1 : 0);
			if ((num16 & (flag7 ? 1 : 0) & (flag4 ? 1 : 0)) != 0)
			{
				DsVg1Yr3ovj(CS_0024_003C_003E8__locals96.lNDEQUvxYPs, CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillId, callbackScope4_.Q7xEQn9qdYP.Round + 3, P_3: false);
			}
			else if (CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillId == 3915 && flag4 && (flag7 || flag8) && !callbackScope4_.kkNEQa0mDIL.Computation.Q9ogRESXq8X(CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseId, CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.OffenseIndex))
			{
				DsVg1Yr3ovj(CS_0024_003C_003E8__locals96.lNDEQUvxYPs, CS_0024_003C_003E8__locals96.ITqEQZjy0Fq.SkillId, callbackScope4_.Q7xEQn9qdYP.Round + (uint)((!flag7) ? 1 : 2), P_3: false);
			}
		}
	}

	private static void DsVg1Yr3ovj(SpiritState P_0, uint P_1, uint P_2, bool P_3, bool P_4 = false)
	{
		CallbackScope5_0 CS_0024_003C_003E8__locals3 = new CallbackScope5_0();
		CS_0024_003C_003E8__locals3.lqOEQt67GoO = P_1;
		SummaryGuardReceipt summaryGuardReceipt = new SummaryGuardReceipt(CS_0024_003C_003E8__locals3.lqOEQt67GoO, P_2, P_3, P_4);
		if (!P_0.gNZgi2753Ta().Contains(summaryGuardReceipt))
		{
			List<SummaryGuardReceipt> list = new List<SummaryGuardReceipt>();
			list.AddRange(P_0.gNZgi2753Ta().Where(delegate(SummaryGuardReceipt r)
			{
				SummaryGuardReceipt summaryGuardReceipt2 = r;
				return summaryGuardReceipt2.TDJg1gX68NJ() != CS_0024_003C_003E8__locals3.lqOEQt67GoO;
			}));
			list.Add(summaryGuardReceipt);
			P_0.qADgi9r8rml(list.ToArray());
		}
	}

	static SummaryGuardTracker()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
