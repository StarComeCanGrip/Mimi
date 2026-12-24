using System.Text.Json.Nodes;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class CombatJson
{

	public static JsonObject ObjInfo(ObjCombatInfo info)
	{
		JsonArray jsonArray = new JsonArray();
		foreach (SpiritInfo spirit in info.Spirits)
		{
			jsonArray.Add(Spirit(spirit));
		}
		JsonArray jsonArray2 = new JsonArray();
		foreach (TalentInfo talent in info.Talents)
		{
			jsonArray2.Add(new JsonObject
			{
				["type"] = talent.Type,
				["level"] = talent.Level
			});
		}
		return new JsonObject
		{
			["type"] = info.Type,
			["id"] = info.Id,
			["nickName"] = info.NickName,
			["cIndex"] = info.CIndex,
			["combatSPType"] = info.CombatSpType,
			["combatEFType"] = info.CombatEfType,
			["spirits"] = jsonArray,
			["talents"] = jsonArray2,
			["guardianPet"] = new JsonObject
			{
				["energy"] = info.Guardian.Energy,
				["attack"] = info.Guardian.Attack,
				["defend"] = info.Guardian.Defend,
				["ma"] = info.Guardian.MagicAttack,
				["md"] = info.Guardian.MagicDefend
			}
		};
	}

	public static JsonObject Spirit(SpiritInfo s)
	{
		JsonArray jsonArray = new JsonArray();
		foreach (SpiritSkillInfo skill in s.Skills)
		{
			jsonArray.Add(skill.PpLeft);
		}
		return new JsonObject
		{
			["index"] = s.Index,
			["id"] = s.Id,
			["level"] = s.Level,
			["hpLeft"] = s.CurHp,
			["maxHp"] = s.MaxHp,
			["pps"] = jsonArray,
			["died"] = s.CurHp == 0
		};
	}

	public static JsonObject Spirit(SpiritState s)
	{
		JsonArray jsonArray = new JsonArray();
		byte[] pps = s.Pps;
		foreach (byte value in pps)
		{
			jsonArray.Add(value);
		}
		return new JsonObject
		{
			["index"] = s.Index,
			["id"] = s.Id,
			["level"] = s.Level,
			["hpLeft"] = s.Hp,
			["maxHp"] = s.MaxHp,
			["pps"] = jsonArray,
			["died"] = s.Died
		};
	}

	public static JsonObject Round(FightResult res, CombatModel model)
	{
		JsonArray jsonArray = new JsonArray();
		foreach (FightBlock block in res.Blocks)
		{
			if (block.Kind != FightBlockKind.Attack || !(block.Value is AttackResInfo attackResInfo))
			{
				continue;
			}
			JsonArray jsonArray2 = new JsonArray();
			foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
			{
				JsonArray jsonArray3 = new JsonArray();
				foreach (BuffInfo buffVar in attackAffect.BuffVars)
				{
					jsonArray3.Add(new JsonObject
					{
						["buffType"] = buffVar.BuffType,
						["cause"] = buffVar.Cause,
						["flag"] = buffVar.Id
					});
				}
				jsonArray2.Add(new JsonObject
				{
					["id"] = attackAffect.Id,
					["type"] = attackAffect.Type,
					["index"] = attackAffect.Index,
					["hpV"] = attackAffect.HpVar.HpV,
					["hpLeft"] = attackAffect.HpVar.HpLeft,
					["buffs"] = jsonArray3,
					["isRemoved"] = false
				});
			}
			jsonArray.Add(new JsonObject
			{
				["offenseID"] = attackResInfo.OffenseId,
				["offenseType"] = attackResInfo.OffenseType,
				["offenseIndex"] = attackResInfo.OffenseIndex,
				["defenseID"] = attackResInfo.DefenseId,
				["defenseType"] = attackResInfo.DefenseType,
				["defenseIndex"] = attackResInfo.DefenseIndex,
				["skillType"] = attackResInfo.SkillType,
				["skillID"] = attackResInfo.SkillId,
				["layer"] = attackResInfo.SuperformType,
				["cIndex"] = 0,
				["superformType"] = attackResInfo.SuperformType,
				["weather"] = attackResInfo.Weather,
				["isShaut"] = (attackResInfo.IsShaut ? 1 : 0),
				["isMiss"] = (attackResInfo.IsMiss ? 1 : 0),
				["imbuff"] = attackResInfo.MyImbuff,
				["usePP"] = attackResInfo.MyUsePp,
				["attackAffects"] = jsonArray2
			});
		}
		JsonArray jsonArray4 = new JsonArray();
		CombatResultInfo combatResInfo = res.CombatResInfo;
		if (combatResInfo != null)
		{
			foreach (ObtainItem obtainItem in combatResInfo.ObtainItems)
			{
				jsonArray4.Add(new JsonObject
				{
					["id"] = obtainItem.Id,
					["count"] = obtainItem.Count
				});
			}
		}
		JsonArray jsonArray5 = new JsonArray();
		foreach (SpiritState mySpirit in model.MySpirits)
		{
			jsonArray5.Add(Spirit(mySpirit));
		}
		JsonArray jsonArray6 = new JsonArray();
		foreach (SpiritState rivalSpirit in model.RivalSpirits)
		{
			jsonArray6.Add(Spirit(rivalSpirit));
		}
		return new JsonObject
		{
			["round"] = res.Round,
			["isFinished"] = res.CombatResInfo?.Finished ?? 0,
			["canCombat"] = ((int?)res.CombatResInfo?.CanCombat) ?? model.CanCombat,
			["resultType"] = model.ResultType,
			["selfInfo"] = new JsonObject
			{
				["id"] = model.MyUin,
				["spirits"] = jsonArray5
			},
			["rivalInfo"] = new JsonObject
			{
				["id"] = model.RivalUin,
				["spirits"] = jsonArray6
			},
			["attackList"] = jsonArray,
			["obtainItems"] = jsonArray4
		};
	}

	static CombatJson()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
