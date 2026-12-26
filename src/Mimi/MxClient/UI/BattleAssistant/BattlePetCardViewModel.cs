using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;

using MxClient.UI.Recovered;

using MxClient.UI.Rendering;
using MxClient.Core.Resources;
using MxClient.Core.Combat.Recovered;

namespace MxClient.UI.Recovered;

internal sealed class BattlePetCardViewModel
{
	public string DisplayName = "";

	public int TeamIndex;

	public string PetName = "";

	public string MarkSummary = "";

	public List<(string?, string)> SummaryEntries = new List<(string, string)>();

	public TimeWheelProgress? TimeWheel;

	public int GuardTurns;

	public string GuardSummary = "";

	public string StatusTooltip = "";

	public string[] SkillNames = new string[4];

	public string[] SkillPpLabels = new string[4];

	public bool[] HighlightPp = new bool[4];

	public string HealthText = "";

	public string? CorpseDrainLabel;

	public int HealthPercent;

	public string? BaseIconKey;

	public string? SkinIconKey;

	private string? _fallbackPortrait;

	public string?[] EquipmentIcons = new string[3];

	public string[] EquipmentTips = new string[3];

	public ushort[] TalentCandidates = Array.Empty<ushort>();

	public uint SpeciesId;

	public bool KnownNoTalent;

	public string TalentTooltip = "";

	public SharedNumericEnum TalentDisclosure = (SharedNumericEnum)4;

	public bool ShowTalentPlaceholder;

	public string SelfMarkDetails = "";

	public List<BattleBadgeViewModel> Badges = new List<BattleBadgeViewModel>();

	public bool IsHighlighted;

	public bool IsDefeated;

	public bool IsHealingTarget;

	public bool HasReceivedHealing;

	public ushort KnownTalentId;

	public string TalentFallbackText = "";

	public Image? TalentIcon;

	public string? TalentIconPath;

	public BattleBadgeViewModel? BloodlineBadge;

	public BattleBadgeViewModel? MedeaBadge;

	public bool[] IsDamagingSkill = new bool[4];

	public int[] SkillPower = new int[4];

	public string[] SkillTips = new string[4];

	public int[] BlindUses = new int[4];

	public int[] BlindRounds = new int[4];

	public bool[] IsControlSkill = new bool[4];

	public bool IsConversionTarget;

	public List<BattleBadgeViewModel> PortraitBadges = new List<BattleBadgeViewModel>();

	public bool IsPlaceholder;

	public static readonly BattlePetCardViewModel Placeholder = new()
	{
		DisplayName = "♂  [关系] 宠物名称",
		SkillNames = ["技能名称", "技能名称", "技能名称", "技能名称"],
		SkillPpLabels = ["0/0", "0/0", "0/0", "0/0"],
		HealthText = "0", HealthPercent = 100, IsPlaceholder = true
	};

	public string? PortraitPath
	{
		get => (SkinIconKey == null ? null : PetIconCache.Shared.GetCachedPath(SkinIconKey))
			?? (BaseIconKey == null ? _fallbackPortrait : PetIconCache.Shared.GetCachedPath(BaseIconKey));
		set => _fallbackPortrait = value;
	}

	public IEnumerable<BattleBadgeViewModel> EnumerateBadges()
	{
		foreach (var badge in Badges) yield return badge;
		if (BloodlineBadge != null) yield return BloodlineBadge;
		if (MedeaBadge != null) yield return MedeaBadge;
	}

	public bool HasHoverDetails() => SelfMarkDetails.Length > 0 || EnumerateBadges().Any(badge => badge.HoverOnly);

	public bool ShowTalentIcon()
	{
		return TalentMarkDisplayPolicy.voKHvBR8bGW(KnownNoTalent, TalentIcon != null || TalentIconPath != null || TalentFallbackText.Length > 0, HasHoverDetails());
	}

	public string GetTalentTooltip()
	{
		if (TalentTooltip.Length <= 0)
		{
			return TalentMarkDisplayPolicy.U4RHvjv4RVQ("", (from b in EnumerateBadges()
				orderby b.Priority
				select b).Select(BattleBadgeRenderer.PnAoXVWQUW).Append(SelfMarkDetails));
		}
		return TalentTooltip;
	}

	public int GetBlindCount(int slot, out SkillBlindKind kind)
	{
		kind = ((slot >= 0 && slot < BlindRounds.Length && BlindRounds[slot] > 0) ? SkillBlindKind.Rounds : SkillBlindKind.Uses);
		if (kind != SkillBlindKind.Rounds)
		{
			return BlindUses[slot];
		}
		return BlindRounds[slot];
	}

}
