using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

// Weather and environments share one field slot. Only a field of the same kind can replace it.
internal static class AdviceField
{
    internal static int MistPriority(CombatSkill move, int field) =>
        field == VioletRules.Mist && move.Property == 14 ? 1 : 0;

    internal static bool CanSummon(int current, int requested, CombatCatalog? catalog)
    {
        if (current == 21 || requested is 0 or 21 or 100) return false;
        if (current is 0 or 100) return true;
        if (current == requested) return true;
        if (catalog?.Weather(current) is not { Tooltip.Length: > 0 } ||
            catalog.Weather(requested) is not { Tooltip.Length: > 0 }) return false;
        return BloodRules.IsEnvironment(current, catalog) == BloodRules.IsEnvironment(requested, catalog);
    }


    internal readonly record struct Scenario(int Field, string Note, bool Conditional = false);

    internal static Scenario[] BeforeEffects(BattleState state, CombatCatalog catalog, SpiritState source,
        SpiritState target, CombatSkill skill, bool own)
    {
        int current = state.Weather.ActiveId;
        if (skill.Id == 1112 && source.SkillIds.Contains((ushort)3907) &&
            current is not (0 or 21 or 100) && !BloodRules.IsEnvironment(current,catalog))
            return [new(0,"主动吞月清天气增威30",true),new(current,"若为续段不清天气",true)];
        if (skill.Id == 2796)
            return [new(current == 21 ? current : 0, "幽冥先清场")];
        if (skill.Id == 3452 && current is not (0 or 17 or 21 or 100) && !BloodRules.IsEnvironment(current,catalog))
            return [new(0,"吐羽先清非迷雾天气")];
        int requested = skill.Id switch
        {
            2397 => VioletRules.Mist,
            2357 => CanSummon(current,13,catalog)?13:5,
            1952 or 3817 or 3907 or 3908 => 13,
            2590 or 2344 => 18,
            2591 or 3070 => 16,
            1732 or 2646 or 3069 => 8,
            3208 or 3466 => 13,
            3991 or 2207 or 3463 => 6,
            3997 => 3,
            3455 => 15,
            3453 => 17,
            2346 or 3995 => 1,
            3650 => source.CrystalExcited == true ? 4 : 18,
            3651 => 18,
            3652 => 4,
            3747 when HasEmpty(source) || HasEmpty(target) || BattleAccuracy.EmptiesOnUse(source,3747) => 18,
            _ => 0
        };
        if (requested == 0) return [new(current,"")];
        if (!CanSummon(current,requested,catalog))
            return [new(current,"召唤失败，保留原场地")];
        if (skill.Id == 3908) return [new(13,"巨口命中先开血月，已锁必中",true)];
        bool possible = true, certain = true;
        if (skill.Id is 3995 or 3652)
        {
            var conditions = new List<bool>();
            for (int slot = 0; slot < 4; slot++)
            {
                if (target.KnownPpAt(slot) == 0 || catalog.Skill(target.SkillIds[slot]) is not { } reply) continue;
                if (skill.Id == 3652) conditions.Add(reply.DamageType is 1 or 2);
                else
                {
                    bool? after = After(reply);
                    if (after.HasValue) conditions.Add(after.Value);
                    else conditions.AddRange([false,true]);
                }
            }
            if (conditions.Count == 0) conditions.AddRange([false,true]);
            possible = conditions.Any(x => x);
            certain = conditions.All(x => x);
        }
        if (skill.Id == 2591 && source.Hp >= target.Hp) certain = false;
        if (!possible) return [new(current,skill.Id == 3995 ? "先手浴火不召暴晒" : "非威力招不召雷暴")];
        if (current == requested) return [new(current,"同类场地先刷新")];
        string note = $"先召场地{requested}，本招立即生效";
        return certain ? [new(requested,note)] :
            [new(current,"召唤条件未定，保留原场分支",true),new(requested,note,true)];

        bool? After(CombatSkill reply)
        {
            if (state.ForcedMineFirst is bool forced) return own ? !forced : forced;
            if (reply.Speed != skill.Speed)
                return current == 7 ? reply.Speed < skill.Speed : reply.Speed > skill.Speed;
            if (source.OwnPanelSpeed is ushort a && target.OwnPanelSpeed is ushort b)
            {
                var us = BattlePetSpeeds.Effective(source,a);
                var them = BattlePetSpeeds.Effective(target,b);
                if (us.Low > them.High) return false;
                if (us.High < them.Low) return true;
            }
            return null;
        }
    }

    internal static bool HasEmpty(SpiritState pet) => Enumerable.Range(0,4)
        .Any(slot => pet.SkillIds[slot] != 0 && pet.KnownPpAt(slot) == 0);

    internal static double PowerReduction(int field, CombatSpirit? target, int damageType, int relation = 0) =>
        field == 15 && relation > 0 && damageType is 1 or 2 && target?.Features.Contains(17) == true ? 0.5 :
        field == 5 && damageType is 1 or 2 && target?.Features.Contains(16) == true ? 0.75 :
        field == 9 && damageType is 1 or 2 && target?.Features.Contains(9) == true ? 0.8 :
        field == 11 && damageType is 1 or 2 && target?.Features.Contains(7) == true ? 0.75 :
        field == 14 && damageType == 2 && target?.Features.Contains(12) == true ? 0.5 :
        field == 18 && damageType == 1 && target?.Features.Contains(13) == true ? 0.5 :
        field == 16 && damageType is 1 or 2 && target?.Features.Contains(20) == true ? 0.7 :
        field == 16 && damageType is 1 or 2 && target?.Features.Contains(5) == true ? 0.5 : 1;

    internal static string Describe(BattleState state, CombatCatalog? catalog)
    {
        int field = state.Weather.ActiveId;
        if (field == 21) return "锁场，天气与环境均不能召唤";
        if (field == 4) return "雷暴天气，电系技能威力伤害提升35%，非电系且不免疫麻醉的宠物主动行动前全技能扣1PP";
        if (field == 14) return "迷宫环境，虫系宠物受到的魔法伤害减半，非虫系宠物主动行动时受到80点固伤";
        if (field == 9) return "沃土环境，土系所受威力伤害降低20%，草、水、冰系速度能力值降低30%";
        if (field == 11) return "化境环境，武系受到威力伤害减25%，非必中技能命中率100%，仍受必闪影响";
        if (field == 24) return "乐园环境，萌系回复倍率固定125%，其他系100%，萌系威力伤害不受抵抗";
        if (field == 16) return "芬芳环境，草系受到威力伤害降低50%，主动行动回复15%最大精力。神草系减伤30%，主动行动回复10%最大精力。均不减固伤";
        if (field == 18) return "陨石天气，石系受到物理威力伤害减50%，不减魔法或固伤；只可由天气覆盖";
        if (field is 0 or 100) return "无场地，天气或环境均可召唤";
        return BloodRules.IsEnvironment(field, catalog)
            ? "当前环境可被环境覆盖，天气召唤失败，清环境后才能开天气"
            : "当前天气可被天气覆盖，环境召唤失败，清天气后才能开环境";
    }
}
