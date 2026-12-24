using System.Linq;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

namespace MxClient.Core.Combat.Recovered;

internal static class EntryImmunityDisplay
{

	internal static TalentDisplayMark? KB4HWoImvt3(SpiritState P_0, bool P_1)
	{
		if (!P_1 || P_0.Died || P_0.Guard.Active || P_0.GuardEffects.Values.Any((GuardState g) => g.Active))
		{
			return null;
		}
		if (P_0.KsEntryUses > 0)
		{
			return new TalentDisplayMark("entry_immunity", "鏖斗登场保护：主动使用两次技能后立即解除；第二次出手后可被本回合后手控制。只按实际主动出招扣次数；空PP挂机、禁锢未出招不扣。", null, HoverOnly: true, "免控剩" + P_0.KsEntryUses + "招");
		}
		string tip = "流光转瞬登场保护：普通换入可用1次技能，队友阵亡后补位可用2次；最后一次出手后仍挡本回合后手控制。空PP挂机、禁锢未出招不扣次数。海市蜃楼仍可使其睡眠。";
		if (P_0.RabbitEntryUses > 0)
		{
			return new TalentDisplayMark("entry_immunity", tip, null, HoverOnly: true, "免控剩" + P_0.RabbitEntryUses + "招");
		}
		if (P_0.RabbitEntryLastUseRound != 0)
		{
			return new TalentDisplayMark("entry_immunity", tip, null, HoverOnly: true, "本回合免控");
		}
		return null;
	}

	static EntryImmunityDisplay()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
