using System;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public static class PrisonFlameEstimate
{
	[CompilerGenerated]
	private sealed class CallbackScope1_0
	{
		public byte GdUucQvh2DT;

		public CallbackScope1_0()
		{
		}

		static CallbackScope1_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const string Key = "prison-flame/self";

	public static int Equipment(SpiritState pet, byte stat)
	{
		CallbackScope1_0 CS_0024_003C_003E8__locals3 = new CallbackScope1_0();
		CS_0024_003C_003E8__locals3.GdUucQvh2DT = stat;
		return pet.Equips.Sum(delegate(EquipInfo e)
		{
			return ((e.BaseAttr == CS_0024_003C_003E8__locals3.GdUucQvh2DT) ? e.BaseValue : 0) + ((e.SpecialAttr == CS_0024_003C_003E8__locals3.GdUucQvh2DT) ? e.SpecialValue : 0);
		});
	}

	internal static int HD0HPmQ1hdX(double P_0, int P_1, int P_2)
	{
		return (int)Math.Floor((2.0 * P_0 + 31.0 + (double)(P_2 / 4)) * (double)P_1 / 100.0 + 5.0);
	}

	public static (bool? Greater, string Basis) Compare(CombatModel model, CombatCatalog? cat, uint uid, SpiritState source, SpiritState target)
	{
		bool flag = uid == model.MyUin;
		GuardianPetStats guardianPetStats = (flag ? model.State.MyGuardianStats : model.State.RivalGuardianStats);
		GuardianPetStats guardianPetStats2 = (flag ? model.State.RivalGuardianStats : model.State.MyGuardianStats);
		if ((object)guardianPetStats == null || (object)guardianPetStats2 == null)
		{
			return (Greater: null, Basis: "守护兽能力未收到");
		}
		int num2;
		string text;
		if (flag)
		{
			OwnBattlePanelEvidence ownPanelEvidence = source.OwnPanelEvidence;
			if ((object)ownPanelEvidence == null)
			{
				return (Greater: null, Basis: "未收到可配对的本人物攻面板");
			}
			num2 = ownPanelEvidence.Attack + guardianPetStats.Attack + Equipment(source, 1);
			text = $"本人面板{ownPanelEvidence.Attack}+守护{guardianPetStats.Attack}+装备{Equipment(source, 1)}={num2}（按用户约定相加）";
		}
		else
		{
			double? num4;
			double? num3;
			if (cat != null)
			{
				CombatSpirit? combatSpirit = cat.Spirit(source.Id);
				if (combatSpirit == null)
				{
					num3 = null;
					num4 = num3;
				}
				else
				{
					num4 = combatSpirit.Stats.Atk;
				}
			}
			else
			{
				num4 = null;
			}
			num3 = num4;
			double valueOrDefault = num3.GetValueOrDefault();
			if (valueOrDefault <= 0.0 || source.Level == 0)
			{
				return (Greater: null, Basis: "对方物攻种族或等级未确认");
			}
			num2 = HD0HPmQ1hdX(valueOrDefault, source.Level, 255) + guardianPetStats.Attack + Equipment(source, 1);
			text = $"对方中性性格、31天赋、满物攻估算{num2}（亲密额外分配未计）";
		}
		int num5 = Equipment(target, 2);
		int num6 = Equipment(target, 4);
		if (num5 <= 0 || target.Affiliation != 1)
		{
			double valueOrDefault2 = (cat?.Spirit(target.Id)?.Stats.Def).GetValueOrDefault();
			if (!(valueOrDefault2 <= 0.0) && target.Level != 0)
			{
				if (num5 > 0 && num6 == 0)
				{
					int num7 = HD0HPmQ1hdX(valueOrDefault2, target.Level, 128) + guardianPetStats2.Defend + num5;
					return (Greater: num2 > num7, Basis: text + $"；对手中性性格、31天赋、128物抗、亲密分配0，物防估算{num7}");
				}
				if (num6 > 0 && num5 == 0)
				{
					int num8 = (int)Math.Floor((double)(HD0HPmQ1hdX(valueOrDefault2, target.Level, 255) * 11) / 10.0) + guardianPetStats2.Defend;
					return (Greater: num2 > num8, Basis: text + $"；魔抗装按极限物防{num8}复核（未计未知亲密额外分配）");
				}
				return (Greater: null, Basis: text + "；无可识别单一防御配装，比较条件未确认");
			}
			return (Greater: null, Basis: text + "；目标物防种族或等级未确认");
		}
		return (Greater: false, Basis: text + "；对手物抗装+亲密，按约定不满足");
	}

	static PrisonFlameEstimate()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
