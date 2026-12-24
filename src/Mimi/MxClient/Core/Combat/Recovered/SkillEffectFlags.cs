using System;

namespace MxClient.Core.Combat.Recovered;

[Flags]
internal enum SkillEffectFlags
{
    None = 0,

    // BattleBroadcast 用这个位判断是否是持续广播候选技能。
    ContinuousBroadcastCandidate = 0x01,

    // ImplicitContinuationCatalog 将命中 0x02 或 0x10 的技能视作隐式结算候选。
    ImplicitSettlementMask = 0x12,

    // 其他位的原始业务含义尚未确认，分类表保留原数值，避免猜测名称误导开发者。
}
