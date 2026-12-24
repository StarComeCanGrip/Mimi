using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal sealed class FairytalePetalMechanics
{
	private sealed class PetalObservationState
	{
		[CompilerGenerated]
		private readonly SpiritState vAEEqCSAIiT;

		public int rapEqhLkowH;

		public int fdBEqXsusty;

		public int qViEqR3fZhx;

		public bool cbyEqQrJsy2;

		public PetalObservationState(SpiritState P_0)
		{
			vAEEqCSAIiT = P_0;
			rapEqhLkowH = P_0.Hp;
			fdBEqXsusty = P_0.Shield;
			cbyEqQrJsy2 = true;
		}

		[SpecialName]
		[CompilerGenerated]
		public SpiritState RSTEqtGs8y8()
		{
			return vAEEqCSAIiT;
		}

		public void nLNEqmoSsX6(HpVar P_0, bool P_1 = false)
		{
			if (P_0.HitTimes == 0 && P_0.HpV == 0)
			{
				return;
			}
			if (rapEqhLkowH > 0 && (P_0.HpV < 0 || P_1))
			{
				qViEqR3fZhx = Math.Min(20, qViEqR3fZhx + 1);
				if (P_0.HitTimes != 1)
				{
					cbyEqQrJsy2 = false;
				}
			}
			rapEqhLkowH = P_0.HpLeft;
		}

		public void Snapshot(int hp)
		{
			if (hp < rapEqhLkowH)
			{
				cbyEqQrJsy2 = false;
			}
			rapEqhLkowH = hp;
		}

		static PetalObservationState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope19_0
	{
		public uint A9MEqpsS2vB;

		public PetalObservationState GgKEqsQp0K6;

		public byte yB3EqTPjKo2;

		static CallbackScope19_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel GgCg9u6b71w;

	private readonly FightBlockOccurrenceTracker FbPg9Kyn3aB;

	private readonly Dictionary<uint, byte> XlEg9Pv4kfQ;

	private readonly Dictionary<uint, PetalObservationState> cM6g9G5yJTh;

	private bool uUFg96AMDNV;

	public FairytalePetalMechanics(CombatModel P_0)
	{
		GgCg9u6b71w = P_0;
		FbPg9Kyn3aB = new FightBlockOccurrenceTracker();
		XlEg9Pv4kfQ = new Dictionary<uint, byte>();
		cM6g9G5yJTh = new Dictionary<uint, PetalObservationState>();
	}

	private static bool Ytrg2AqJJtO(SpiritState? P_0)
	{
		if (P_0 != null && P_0.Id == 3425)
		{
			return BloodRules.HasAwakenedTalent(P_0, 133);
		}
		return false;
	}

	public void YUig21W6yLr()
	{
		foreach (PetalObservationState value in cM6g9G5yJTh.Values)
		{
			value.RSTEqtGs8y8().TalentDisplayMarks.Remove("fairytale_petals");
		}
		XlEg9Pv4kfQ.Clear();
		cM6g9G5yJTh.Clear();
		FbPg9Kyn3aB.EjiHbK1rPca();
		uUFg96AMDNV = false;
	}

	public void MEwg2fwa6kV()
	{
		uUFg96AMDNV = GgCg9u6b71w.MySpirits.Any(Ytrg2AqJJtO) || GgCg9u6b71w.RivalSpirits.Any(Ytrg2AqJJtO);
		if (uUFg96AMDNV)
		{
			oySg2zCBtb7(GgCg9u6b71w.MyUin, (byte)GgCg9u6b71w.MyActiveIndex);
			oySg2zCBtb7(GgCg9u6b71w.RivalUin, (byte)GgCg9u6b71w.RivalActiveIndex);
			chtg9EDlxUC();
		}
	}

	private void oySg2zCBtb7(uint P_0, byte P_1)
	{
		if (XlEg9Pv4kfQ.GetValueOrDefault(P_0) == P_1)
		{
			return;
		}
		List<SpiritState> list = GgCg9u6b71w.State.SideOf(P_0);
		if (list == null)
		{
			return;
		}
		SpiritState spiritState = BattleState.Find(list, P_1);
		if (spiritState != null && spiritState.Id != 0)
		{
			XlEg9Pv4kfQ[P_0] = P_1;
			if (cM6g9G5yJTh.Remove(P_0, out var value))
			{
				value.RSTEqtGs8y8().TalentDisplayMarks.Remove("fairytale_petals");
			}
			if (Ytrg2AqJJtO(spiritState))
			{
				cM6g9G5yJTh[P_0] = new PetalObservationState(spiritState);
			}
		}
	}

	public void dVIg9bQs116(ReplaceSpirit P_0)
	{
		if (uUFg96AMDNV)
		{
			oySg2zCBtb7(P_0.Id, P_0.NewIndex);
			chtg9EDlxUC();
		}
	}

	public void xNAg9yjcbYW(FightResult P_0)
	{
		if (!uUFg96AMDNV)
		{
			return;
		}
		foreach (var (fightBlock, _) in FbPg9Kyn3aB.jhIHbPSdaYp(P_0))
		{
			if (fightBlock.Value is BuffAffect buffAffect)
			{
				gKRg9gD1Xxb(buffAffect);
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					gKRg9gD1Xxb(other);
				}
			}
			else if (fightBlock.Value is AttackResInfo p_)
			{
				kJmg9Hxhnm4(p_);
			}
		}
		chtg9EDlxUC();
	}

	private void gKRg9gD1Xxb(BuffAffect P_0)
	{
		if (cM6g9G5yJTh.TryGetValue(P_0.Id, out var value) && value.RSTEqtGs8y8().Index == P_0.Index)
		{
			value.nLNEqmoSsX6(P_0.HpVar);
		}
	}

	private void kJmg9Hxhnm4(AttackResInfo P_0)
	{
		if (CombatModel.t4ggvr3bS3v(P_0))
		{
			return;
		}
		bool flag = P_0.SkillType == 2;
		if (!flag)
		{
			b3Rg90y2mmW(P_0, P_0.OffenseId, P_0.OffenseIndex, P_0.MyProxy, P_4: false);
		}
		b3Rg90y2mmW(P_0, P_0.DefenseId, P_0.DefenseIndex, P_0.OtherProxy, P_4: true);
		if (flag)
		{
			uint skillId = P_0.SkillId;
			if (skillId >= 1 && skillId <= 6)
			{
				oySg2zCBtb7(P_0.OffenseId, (byte)P_0.SkillId);
			}
		}
	}

	private void b3Rg90y2mmW(AttackResInfo P_0, uint P_1, byte P_2, ushort P_3, bool P_4)
	{
		CallbackScope19_0 CS_0024_003C_003E8__locals17 = new CallbackScope19_0();
		CS_0024_003C_003E8__locals17.A9MEqpsS2vB = P_1;
		CS_0024_003C_003E8__locals17.yB3EqTPjKo2 = P_2;
		if (!cM6g9G5yJTh.TryGetValue(CS_0024_003C_003E8__locals17.A9MEqpsS2vB, out CS_0024_003C_003E8__locals17.GgKEqsQp0K6))
		{
			return;
		}
		bool flag = CS_0024_003C_003E8__locals17.GgKEqsQp0K6.RSTEqtGs8y8().Index == CS_0024_003C_003E8__locals17.yB3EqTPjKo2 && P_0.AttackAffects.Count != 0;
		bool flag2 = flag && P_4 && P_0.IsHurt && !P_0.IsMiss && P_3 < CS_0024_003C_003E8__locals17.GgKEqsQp0K6.fdBEqXsusty;
		IEnumerable<AttackAffect> enumerable = P_0.AttackAffects.Where((AttackAffect affect) => affect.Id == CS_0024_003C_003E8__locals17.A9MEqpsS2vB);
		int num = (flag2 ? enumerable.Count(delegate(AttackAffect a)
		{
			if (a.Index == CS_0024_003C_003E8__locals17.GgKEqsQp0K6.RSTEqtGs8y8().Index)
			{
				HpVar hpVar3 = a.HpVar;
				if ((object)hpVar3 != null && hpVar3.HitTimes == 1)
				{
					return hpVar3.HpV == 0;
				}
				return false;
			}
			return false;
		}) : 0);
		foreach (AttackAffect item in enumerable)
		{
			if (item.Index == CS_0024_003C_003E8__locals17.GgKEqsQp0K6.RSTEqtGs8y8().Index && (item.HpVar.HitTimes > 0 || (!item.IsPp && item.HpVar.HpV != 0)))
			{
				PetalObservationState petalObservationState = CS_0024_003C_003E8__locals17.GgKEqsQp0K6;
				HpVar hpVar = item.HpVar;
				int num2;
				if (num == 1)
				{
					HpVar hpVar2 = item.HpVar;
					num2 = (((object)hpVar2 != null && hpVar2.HitTimes == 1 && hpVar2.HpV == 0) ? 1 : 0);
				}
				else
				{
					num2 = 0;
				}
				petalObservationState.nLNEqmoSsX6(hpVar, (byte)num2 != 0);
			}
			if (item.HasAllHp && item.AllSpiritsHp.Count >= CS_0024_003C_003E8__locals17.GgKEqsQp0K6.RSTEqtGs8y8().Index)
			{
				CS_0024_003C_003E8__locals17.GgKEqsQp0K6.Snapshot(item.AllSpiritsHp[CS_0024_003C_003E8__locals17.GgKEqsQp0K6.RSTEqtGs8y8().Index - 1]);
			}
		}
		if (flag2 && (num > 1 || (num == 0 && !enumerable.Any((AttackAffect a) => a.Index == CS_0024_003C_003E8__locals17.yB3EqTPjKo2 && a.HpVar.HpV < 0 && (a.HpVar.HitTimes > 0 || !a.IsPp)))))
		{
			CS_0024_003C_003E8__locals17.GgKEqsQp0K6.cbyEqQrJsy2 = false;
		}
		if (flag)
		{
			CS_0024_003C_003E8__locals17.GgKEqsQp0K6.fdBEqXsusty = P_3;
		}
	}

	private void chtg9EDlxUC()
	{
		foreach (PetalObservationState value in cM6g9G5yJTh.Values)
		{
			if (value.rapEqhLkowH <= 0)
			{
				value.RSTEqtGs8y8().TalentDisplayMarks.Remove("fairytale_petals");
				continue;
			}
			int num;
			object obj;
			if (!value.cbyEqQrJsy2)
			{
				num = ((value.qViEqR3fZhx == 20) ? 1 : 0);
				if (num == 0)
				{
					obj = "花瓣";
					goto IL_00d0;
				}
			}
			else
			{
				num = 1;
			}
			obj = $"花瓣{value.qViEqR3fZhx}/{20}";
			goto IL_00d0;
			IL_00d0:
			string summary = (string)obj;
			object obj2 = ((num != 0) ? $"花瓣：已收藏 {value.qViEqR3fZhx} / {20}" : "花瓣");
			string tip = (string)obj2;
			value.RSTEqtGs8y8().TalentDisplayMarks["fairytale_petals"] = new TalentDisplayMark("fairytale_petals", tip, null, HoverOnly: true, summary)
			{
				Origin = MarkOrigin.Self
			};
		}
	}

	static FairytalePetalMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
