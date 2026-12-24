using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal sealed class SkillEffectEvidenceTracker
{
	[CompilerGenerated]
	private sealed class CallbackScope12_0
	{
		public AttackResInfo GF5EJfqaEsV;

		static CallbackScope12_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope15_0
	{
		public uint TaIEdbsWdWW;

		static CallbackScope15_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope17_0
	{
		public uint v7WEd0bIlKn;

		public byte aMBEdEwZprJ;

		public AttackResInfo rhNEducDqpK;

		static CallbackScope17_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope19_0
	{
		public AttackResInfo QZXEd683LWl;

		static CallbackScope19_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel GoAgCmVQQ4U;

	private readonly HashSet<(uint, byte, byte)> DiGgCtXtyRV;

	private readonly HashSet<(uint, byte, byte)> ML3gCws6Q2r;

	private readonly HashSet<(uint, byte, byte)> G0bgCC5lg31;

	private readonly HashSet<(uint, byte, byte)> jDrgChvEltQ;

	private readonly HashSet<AttackResInfo> MOxgCXX0j4J;

	private readonly Dictionary<(uint, byte, byte), uint> TcfgCRZ9nE6;

	private readonly Dictionary<(uint, byte), uint> JQpgCQkmFP6;

	private uint wE7gCNXRoMU;

	private bool n87gC2Opq58;

	public SkillEffectEvidenceTracker(CombatModel P_0)
	{
		GoAgCmVQQ4U = P_0;
		DiGgCtXtyRV = new HashSet<(uint, byte, byte)>();
		ML3gCws6Q2r = new HashSet<(uint, byte, byte)>();
		G0bgCC5lg31 = new HashSet<(uint, byte, byte)>();
		jDrgChvEltQ = new HashSet<(uint, byte, byte)>();
		MOxgCXX0j4J = new HashSet<AttackResInfo>();
		TcfgCRZ9nE6 = new Dictionary<(uint, byte, byte), uint>();
		JQpgCQkmFP6 = new Dictionary<(uint, byte), uint>();
	}

	internal void diVgClcaT9f()
	{
		wE7gCNXRoMU = 0u;
		n87gC2Opq58 = false;
		DiGgCtXtyRV.Clear();
		ML3gCws6Q2r.Clear();
		G0bgCC5lg31.Clear();
		jDrgChvEltQ.Clear();
		MOxgCXX0j4J.Clear();
		TcfgCRZ9nE6.Clear();
		JQpgCQkmFP6.Clear();
	}

	internal void u0ngCIIVHX4(FightResult P_0)
	{
		if (P_0.Round == 0 || P_0.Round < wE7gCNXRoMU)
		{
			return;
		}
		if (wE7gCNXRoMU != P_0.Round)
		{
			wE7gCNXRoMU = P_0.Round;
			n87gC2Opq58 = false;
			DiGgCtXtyRV.Clear();
			ML3gCws6Q2r.Clear();
			if (GoAgCmVQQ4U.Round + 1 == wE7gCNXRoMU)
			{
				CombatResultInfo result = GoAgCmVQQ4U.Result;
				if (result != null && result.Finished == 0)
				{
					if (!GoAgCmVQQ4U.Bar.CanAttack && !CombatBar.From(result.CanCombat).CanAttack)
					{
						CoIgCBNLZUU(GoAgCmVQQ4U.MyUin, GoAgCmVQQ4U.MyActive);
					}
					CoIgCBNLZUU(GoAgCmVQQ4U.RivalUin, GoAgCmVQQ4U.RivalActive);
				}
			}
		}
		if (!n87gC2Opq58)
		{
			G0bgCC5lg31.Clear();
			jDrgChvEltQ.Clear();
		}
		else if (G0bgCC5lg31.Count != 0)
		{
			foreach (AttackResInfo item in P_0.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
			{
				foreach (AttackAffect attackAffect in item.AttackAffects)
				{
					foreach (BuffInfo buffVar in attackAffect.BuffVars)
					{
						if (buffVar.BuffType == 1 && G0bgCC5lg31.Remove((attackAffect.Id, attackAffect.Index, buffVar.Id)))
						{
							jDrgChvEltQ.Remove((attackAffect.Id, attackAffect.Index, buffVar.Id));
						}
					}
				}
			}
		}
		n87gC2Opq58 = P_0.CombatResInfo == null;
		MOxgCXX0j4J.Clear();
		foreach (FightBlock block in P_0.Blocks)
		{
			CallbackScope12_0 CS_0024_003C_003E8__locals20 = new CallbackScope12_0();
			if (block.Value is BuffAffect buffAffect)
			{
				(uint, byte, byte) tuple = (buffAffect.Id, buffAffect.Index, buffAffect.BuffId);
				if (buffAffect.IsRemove == 0)
				{
					if (TTygCWZnnwh(buffAffect.BuffId))
					{
						TcfgCRZ9nE6[tuple] = wE7gCNXRoMU;
						ML3gCws6Q2r.Add(tuple);
						if (G0bgCC5lg31.Contains(tuple))
						{
							jDrgChvEltQ.Add(tuple);
						}
					}
				}
				else
				{
					axfgCqovdw6(tuple);
				}
				continue;
			}
			object value = block.Value;
			CS_0024_003C_003E8__locals20.GF5EJfqaEsV = value as AttackResInfo;
			if (CS_0024_003C_003E8__locals20.GF5EJfqaEsV == null)
			{
				continue;
			}
			if (CS_0024_003C_003E8__locals20.GF5EJfqaEsV.SkillType == 2)
			{
				IfPgCvXkXV3(CS_0024_003C_003E8__locals20.GF5EJfqaEsV.OffenseId);
			}
			if (jDrgChvEltQ.Count != 0 && CS_0024_003C_003E8__locals20.GF5EJfqaEsV.SkillType == 1 && (CS_0024_003C_003E8__locals20.GF5EJfqaEsV.OffenseId == GoAgCmVQQ4U.MyUin || (CS_0024_003C_003E8__locals20.GF5EJfqaEsV.OffenseId == GoAgCmVQQ4U.RivalUin && M62gCZ4xVDY(CS_0024_003C_003E8__locals20.GF5EJfqaEsV, P_1: true))) && jDrgChvEltQ.Any<(uint, byte, byte)>(((uint Owner, byte Slot, byte Status) k) => k.Owner == CS_0024_003C_003E8__locals20.GF5EJfqaEsV.OffenseId && k.Slot == CS_0024_003C_003E8__locals20.GF5EJfqaEsV.OffenseIndex))
			{
				MOxgCXX0j4J.Add(CS_0024_003C_003E8__locals20.GF5EJfqaEsV);
			}
			bool flag;
			foreach (AttackAffect attackAffect2 in CS_0024_003C_003E8__locals20.GF5EJfqaEsV.AttackAffects)
			{
				foreach (BuffInfo buffVar2 in attackAffect2.BuffVars)
				{
					if (!TTygCWZnnwh(buffVar2.Id))
					{
						continue;
					}
					(uint, byte, byte) tuple2 = (attackAffect2.Id, attackAffect2.Index, buffVar2.Id);
					if (buffVar2.BuffType != 2)
					{
						if (buffVar2.BuffType == 1)
						{
							TcfgCRZ9nE6[tuple2] = wE7gCNXRoMU;
							flag = attackAffect2.Id == GoAgCmVQQ4U.MyUin && attackAffect2.Id != CS_0024_003C_003E8__locals20.GF5EJfqaEsV.OffenseId;
							if (flag)
							{
								byte id = buffVar2.Id;
								bool flag2 = ((id == 1 || id == 4 || id == 8) ? true : false);
								flag = flag2;
							}
							if (flag || (attackAffect2.Id == GoAgCmVQQ4U.RivalUin && CS_0024_003C_003E8__locals20.GF5EJfqaEsV.OffenseId == GoAgCmVQQ4U.MyUin && buffVar2.Id == 8))
							{
								G0bgCC5lg31.Add(tuple2);
							}
						}
					}
					else
					{
						axfgCqovdw6(tuple2);
					}
				}
			}
			if (CS_0024_003C_003E8__locals20.GF5EJfqaEsV != null && CS_0024_003C_003E8__locals20.GF5EJfqaEsV.SkillType == 1)
			{
				uint skillId = CS_0024_003C_003E8__locals20.GF5EJfqaEsV.SkillId;
				if (skillId == 1757 || skillId == 3228 || skillId == 3350)
				{
					flag = true;
					goto IL_0717;
				}
			}
			flag = false;
			goto IL_0717;
			IL_0717:
			if (flag)
			{
				(uint, byte) key = (CS_0024_003C_003E8__locals20.GF5EJfqaEsV.DefenseId, CS_0024_003C_003E8__locals20.GF5EJfqaEsV.DefenseIndex);
				JQpgCQkmFP6[key] = Math.Max(JQpgCQkmFP6.GetValueOrDefault(key), wE7gCNXRoMU + (uint)((CS_0024_003C_003E8__locals20.GF5EJfqaEsV.SkillId == 3350) ? 1 : 2));
			}
		}
	}

	private static bool TTygCWZnnwh(byte P_0)
	{
		bool result;
		switch (P_0)
		{
		case 1:
		case 2:
		case 4:
		case 8:
		case 11:
			result = true;
			break;
		default:
			result = false;
			break;
		}
		return result;
	}

	private void axfgCqovdw6((uint, byte, byte) P_0)
	{
		DiGgCtXtyRV.Remove(P_0);
		ML3gCws6Q2r.Remove(P_0);
		G0bgCC5lg31.Remove(P_0);
		jDrgChvEltQ.Remove(P_0);
		TcfgCRZ9nE6.Remove(P_0);
	}

	internal void IfPgCvXkXV3(uint P_0)
	{
		CallbackScope15_0 CS_0024_003C_003E8__locals2 = new CallbackScope15_0();
		CS_0024_003C_003E8__locals2.TaIEdbsWdWW = P_0;
		(uint, byte, byte)[] array = TcfgCRZ9nE6.Keys.Where<(uint, byte, byte)>(((uint Owner, byte Slot, byte Status) k) => k.Owner == CS_0024_003C_003E8__locals2.TaIEdbsWdWW).ToArray();
		(uint, byte, byte)[] array2 = array;
		foreach ((uint, byte, byte) p_ in array2)
		{
			axfgCqovdw6(p_);
		}
	}

	private void CoIgCBNLZUU(uint P_0, SpiritState? P_1)
	{
		if (P_1 == null || P_1.Died)
		{
			return;
		}
		foreach (BuffInfo buff in P_1.Buffs)
		{
			(uint, byte, byte) tuple = (P_0, (byte)P_1.Index, buff.Id);
			if (TcfgCRZ9nE6.TryGetValue(tuple, out var value) && value + 1 == wE7gCNXRoMU)
			{
				DiGgCtXtyRV.Add(tuple);
			}
		}
	}

	internal bool tt9gCjyVH0G(AttackResInfo P_0)
	{
		CallbackScope17_0 CS_0024_003C_003E8__locals22 = new CallbackScope17_0();
		CS_0024_003C_003E8__locals22.rhNEducDqpK = P_0;
		if (CS_0024_003C_003E8__locals22.rhNEducDqpK.SkillType != 1)
		{
			return false;
		}
		CS_0024_003C_003E8__locals22.v7WEd0bIlKn = CS_0024_003C_003E8__locals22.rhNEducDqpK.OffenseId;
		CS_0024_003C_003E8__locals22.aMBEdEwZprJ = CS_0024_003C_003E8__locals22.rhNEducDqpK.OffenseIndex;
		if (JQpgCQkmFP6.GetValueOrDefault((CS_0024_003C_003E8__locals22.v7WEd0bIlKn, CS_0024_003C_003E8__locals22.aMBEdEwZprJ)) < wE7gCNXRoMU)
		{
			if (CS_0024_003C_003E8__locals22.v7WEd0bIlKn != GoAgCmVQQ4U.MyUin || !GoAgCmVQQ4U.GetActionRequestTracker().HasMatchingRequestOrAck(wE7gCNXRoMU, CS_0024_003C_003E8__locals22.aMBEdEwZprJ, CS_0024_003C_003E8__locals22.rhNEducDqpK.SkillId))
			{
				if (MOxgCXX0j4J.Contains(CS_0024_003C_003E8__locals22.rhNEducDqpK))
				{
					return true;
				}
				foreach (var item2 in ML3gCws6Q2r)
				{
					if (item2.Item1 == CS_0024_003C_003E8__locals22.v7WEd0bIlKn && item2.Item2 == CS_0024_003C_003E8__locals22.aMBEdEwZprJ && DiGgCtXtyRV.Contains(item2))
					{
						if (CS_0024_003C_003E8__locals22.v7WEd0bIlKn == GoAgCmVQQ4U.MyUin)
						{
							return true;
						}
						bool flag = CS_0024_003C_003E8__locals22.rhNEducDqpK.SkillId == 3496;
						byte item;
						if (flag)
						{
							item = item2.Item3;
							bool flag2 = ((item == 1 || item == 4 || item == 8) ? true : false);
							flag = flag2;
						}
						if (flag && CS_0024_003C_003E8__locals22.rhNEducDqpK.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals22.v7WEd0bIlKn && f.Index == CS_0024_003C_003E8__locals22.aMBEdEwZprJ && f.IsPp) && !CS_0024_003C_003E8__locals22.rhNEducDqpK.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals22.rhNEducDqpK.DefenseId && f.IsPp))
						{
							return true;
						}
						AttackResInfo p_ = CS_0024_003C_003E8__locals22.rhNEducDqpK;
						item = item2.Item3;
						flag = ((item == 1 || item == 4 || item == 8) ? true : false);
						if (M62gCZ4xVDY(p_, flag))
						{
							return true;
						}
					}
				}
				return false;
			}
			return false;
		}
		return false;
	}

	private static bool M62gCZ4xVDY(AttackResInfo P_0, bool P_1)
	{
		if (P_0.SkillId == 3700)
		{
			List<AttackAffect> attackAffects = P_0.AttackAffects;
			if (attackAffects != null && attackAffects.Count == 1)
			{
				AttackAffect attackAffect = attackAffects[0];
				if (attackAffect.Id == P_0.DefenseId && attackAffect.Index == P_0.DefenseIndex && !attackAffect.IsPp && attackAffect.HpVar.HitTimes > 0)
				{
					if (attackAffect.HpVar.HpV >= 0)
					{
						return attackAffect.HpVar.HpV == 0 && P_1;
					}
					return true;
				}
			}
		}
		return false;
	}

	internal bool Uq6gCUa7NrW(AttackResInfo P_0)
	{
		CallbackScope19_0 CS_0024_003C_003E8__locals10 = new CallbackScope19_0();
		CS_0024_003C_003E8__locals10.QZXEd683LWl = P_0;
		if (CS_0024_003C_003E8__locals10.QZXEd683LWl != null && CS_0024_003C_003E8__locals10.QZXEd683LWl.SkillId == 1583 && CS_0024_003C_003E8__locals10.QZXEd683LWl.SkillType == 1 && !CS_0024_003C_003E8__locals10.QZXEd683LWl.IsMiss && CS_0024_003C_003E8__locals10.QZXEd683LWl.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals10.QZXEd683LWl.OffenseId && f.Index == CS_0024_003C_003E8__locals10.QZXEd683LWl.OffenseIndex && f.HpVar.HpV == 150) && CS_0024_003C_003E8__locals10.QZXEd683LWl.AttackAffects.All(delegate(AttackAffect f)
		{
			if (!f.IsPp && f.HpVar.HpV > 0 && f.BuffVars.Count == 0 && f.ImmunityVars.Count == 0)
			{
				SpiritProps proVars = f.ProVars;
				if ((object)proVars != null)
				{
					proVars.Deconstruct(out var Pa, out var Pd, out var Ma, out var Md, out var Ve, out var Sp, out var Dp, out var Crit);
					if (Pa == 0 && Pd == 0 && Ma == 0 && Md == 0 && Ve == 0 && Sp == 0 && Dp == 0)
					{
						return Crit == 0;
					}
				}
				return false;
			}
			return false;
		}))
		{
			return tt9gCjyVH0G(CS_0024_003C_003E8__locals10.QZXEd683LWl);
		}
		return false;
	}

	static SkillEffectEvidenceTracker()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
