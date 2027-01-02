using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;
using MxClient.Core.Combat.Recovered;
using MxClient.Core.Data;
using MxClient.Core.Diagnostics;
using MxClient.Core.Pet;
using MxClient.Core.Pet.Recovered;
using MxClient.Core.Resources;
using MxClient.Core.Sniff;
using MxClient.Startup;
using MxClient.UI.Recovered;
using MxClient.UI.Rendering;

namespace MxClient.UI;

public sealed partial class GameForm
{
	private sealed partial class BattlePetCardBuilder(GameForm owner, BattleSnapshot snapshot, CombatCatalog? catalog)
	{
		private readonly BattleState state = snapshot.State;

		internal BattlePetCardViewModel[] BuildCards(List<SpiritState> team, bool mine, bool activeOnly)
		{
			int activeIndex = mine ? state.MyActiveIndex : state.RivalActiveIndex;
			var config = ApplicationStartup.GetConfig();
			int conversionSlot = config.MarkMedea ? MedeaMechanics.PickConversionCorpse(state, catalog, mine) : -1;
			var cards = new List<BattlePetCardViewModel>(Math.Min(6, team.Count));
			for (int slot = 0; slot < Math.Min(6, team.Count); slot++)
			{
				if (!activeOnly || team[slot].Index == activeIndex)
					cards.Add(BuildCard(team, slot, conversionSlot, activeIndex, mine, activeOnly, config));
			}
			if (!activeOnly && config.MarkNaiWei && cards.Count > 0)
				BattleCardProjection.MarkHealingTargets(team, cards, activeIndex);
			return cards.ToArray();
		}

		private BattlePetCardViewModel BuildCard(List<SpiritState> team, int slot, int conversionSlot, int activeIndex, bool mine, bool activeOnly, AppConfig config)
		{
			var pet = team[slot];
			var species = catalog?.Spirit(pet.Id);
			string name = species?.Name ?? pet.Id.ToString();
			string sex = pet.Sex switch { 1 => "♂  ", 2 => "♀  ", _ => "" };
			string affiliation = GetAffiliationName(pet.Affiliation);
			bool hasTalent = TalentPolicy.Ch5HOYAwHnn(pet.TalentId);
			if (hasTalent)
			{
				PetTalentCache.H5CyYKK2U2A(pet.Id, pet.TalentId);
			}
			var talentCandidates = TalentPolicy.ResolveCandidates(pet.TalentId, (pet.TalentId == 0) ? PetTalentCache.zb7yYG2I6WR(pet.Id) : null);
			bool knownNoTalent = TalentCatalog.KnownNone(pet.Id) && talentCandidates.Length == 0;
			var disclosure = BloodlineDisclosurePolicy.BS2HILN0lNG(mine, pet.TalentId, pet.TalentLevel, knownNoTalent);
			ushort displayTalent = BloodlineDisclosurePolicy.tAXHI8S4i4v(disclosure, pet.TalentId, talentCandidates);
			if (owner._loggedPetAffiliations.Add((pet.Id, mine)))
			{
				qtOILAAUid($"blood id=0x{pet.Id:X} aff={pet.Affiliation} name='{affiliation}' talent={pet.TalentId} mine={mine} idx={pet.Index}");
			}
			bool showGuard = config.MarkGuardReadouts ?? config.MarkGuard;
			var card = new BattlePetCardViewModel
			{
				IsConversionTarget = (slot == conversionSlot),
				TeamIndex = pet.Index,
				PetName = name,
				GuardTurns = ((!pet.Died && showGuard) ? pet.Guard.Turns : 0),
				GuardSummary = (showGuard ? ControlGuard.ActiveSummary(pet) : ""),
				DisplayName = sex + ((affiliation.Length > 0) ? ("[" + affiliation + "] ") : "") + name,
				HealthText = pet.Hp + "/" + pet.MaxHp,
				IsDefeated = pet.Died,
				HealthPercent = pet.DisplayPercent,
				KnownTalentId = (ushort)(hasTalent ? pet.TalentId : 0),
				TalentCandidates = talentCandidates,
				SpeciesId = pet.Id,
				KnownNoTalent = knownNoTalent,
				TalentDisclosure = disclosure,
				ShowTalentPlaceholder = BloodlineDisclosurePolicy.bLrHIOHg69R(disclosure),
				BaseIconKey = (activeOnly ? null : PetIconCache.Shared.RequestBaseIcon((int)pet.Id, species?.IconSrc, owner.r2xaEwDaOt)),
				SkinIconKey = (activeOnly ? null : PetIconCache.Shared.RequestSkinIcon(pet.Id, pet.SkinNumber, owner.r2xaEwDaOt)),
				IsHighlighted = (!pet.Died && (pet.Index == activeIndex || (state.HighlightUin != 0 && pet.Index == state.HighlightIndex && (mine ? state.MyUin : state.RivalUin) == state.HighlightUin)))
			};
			for (int equipSlot = 0; equipSlot < 3 && equipSlot < pet.Equips.Count; equipSlot++)
			{
				var equipInfo = pet.Equips[equipSlot];
				card.EquipmentIcons[equipSlot] = EquipmentIconCache.VGOYscHjhT(equipInfo.ServerId, equipSlot, owner.rjDaKCheOG);
				card.EquipmentTips[equipSlot] = EquipText.Describe(equipInfo);
			}
			var readout = snapshot.ReadoutOf(mine, pet.Index);
			bool showPandora = PandoraMechanics.rrNHH7Kgl8D(pet, mine);
			AddSpeciesMarks(card, pet, team, config, readout, activeIndex, mine, disclosure, talentCandidates, showPandora);
			ApplyTalentIcon(card, pet, displayTalent);
			AddFireAndMedeaMarks(card, pet, config, displayTalent);
			if (talentCandidates.Length == 0 && owner._loggedMissingTalents.Add(pet.Id))
				qtOILAAUid($"talent-missing id=0x{pet.Id:X} blood={pet.Affiliation} mine={mine} idx={pet.Index}");
			AddStatusMarks(card, pet, config);
			BattleCardProjection.FillSkills(card, pet, config, mine ? state.RivalActive : state.MyActive, catalog);
			if (pet.Died && config.MarkMedea)
				card.CorpseDrainLabel = MedeaMechanics.CorpseDrainPercent(pet, catalog) is int percent ? $"{percent}%" : "—";
			AddObservedMarks(card, pet, team, config, showPandora);
			BattleCardProjection.FinalizeCardSummary(card, pet, config, readout.Bud);
			card.TalentTooltip = BuildTalentTooltip(card);
            if(!mine && snapshot.InBattle)
                card.TalentTooltip += "\n"+RivalPanelEvidence.Describe(pet,state.RivalEvidence,state.MyActive?.OwnStats==null);
			return card;
		}

		private void ApplyTalentIcon(BattlePetCardViewModel card, SpiritState pet, ushort displayTalent)
		{
			card.HasReceivedHealing = pet.Healed > 0;
			if (displayTalent == 0) return;
			card.TalentIcon = PetTalentCache.nfEyYoQn068(displayTalent, owner.rjDaKCheOG);
			if (card.TalentIcon == null)
				card.TalentFallbackText = TalentPolicy.FallbackChar(Codex.TalentDesc(displayTalent)?.Name);
		}
	}
}
