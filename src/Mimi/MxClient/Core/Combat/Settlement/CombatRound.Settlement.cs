using System;
using System.Collections.Generic;
using System.Linq;
using MxClient.Core.Behavior;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public static partial class CombatRound
{
	private sealed partial class Settlement(CombatModel model, CombatRules rules, BattleBroadcast broadcast,
		FightResult result, CombatCatalog? cat)
	{
		private readonly HashSet<(int Order, uint Owner, int Slot)> faintedOnField = new();
		private FightSettlementContext context;
		private AttackResInfo[] attacks;

		public bool Run(Action<string>? trace, long? receivedAtMs, bool partialReport)
		{
			if (result.Round < model.Round) return false;
			if (result.Round > model.Round) ClosePreviousRound(model, rules, broadcast, cat);
			bool delayed = rules.Delay.Settle(receivedAtMs ?? Environment.TickCount64);
			int mySlot = model.MyActiveIndex;
			int rivalSlot = model.RivalActiveIndex;
			FlushPreviousEntries();

			var opening = partialReport ? null : DuelReading.Capture(model.State);
            var priorField=model.State.WeatherId;
            var priorExpiry=model.State.WeatherEndRound;
            // Sacrifice and Pandora need the team before the skill spends bench HP.
            if(result.Blocks.Any(block=>block.Value is AttackResInfo {SkillId:3279 or 3913 or 2690 or 3647}))
                skillOpening=model.State.Copy();
            if(result.Blocks.Any(block=>block.Value is AttackResInfo {SkillType:1,SkillId:3008 or 3817 or 3818 or 3819}))
                veilOpening=new(model.State);
            var prepared = broadcast.KUmgDNSIceO(model, result);
			var pending = ObserveRound(prepared, trace, out var timedEffects);
			var events = CombatEventCollector.FromRound(result);
			attacks = result.Blocks.Select(block => block.Value).OfType<AttackResInfo>().ToArray();
			bool escaped = result.CombatResInfo is { Finished: not 0 } &&
				attacks.FirstOrDefault(attack => attack.SkillType is >= 1 and <= 4)?.SkillType == 4;
			ResolveEntries(mySlot, rivalSlot, escaped);
            int field=model.State.Weather.ActiveId;
            int summoned=field is 1 or 23 && (priorField!=field || priorExpiry!=model.State.WeatherEndRound)?field:0;
			if (!escaped) RecordSimulationEvents(mySlot, rivalSlot, opening,summoned);
			if (escaped)
				broadcast.zf2gDRIFr24();
			else
				ProjectCasts(events, partialReport);

			context = prepared.wi2gqyHa9Yj!;
			effects = escaped ? Array.Empty<ContinuationEffectNotice>() : CollectEffects(timedEffects);
			broadcast.mgegDfJBMYa(effects);
			if (!escaped) ObserveBlindness(events, pending);
			blindChanges = pending.GyIua7EXD6L();
            foreach(bool own in new[]{true,false})
            {
                var pet=own?model.State.MyActive:model.State.RivalActive;
                if(pet==null || pet.Died) continue;
                if(BindRules.Active(pet))
                    model.State.SimHistory=SimEvent.ObserveControl(model.State.SimHistory,own,pet.Index,
                        BindRules.Status,result.Round,false);
                if(!HardControl.Active(pet)) continue;
                bool acted=attacks.Any(a=>a.OffenseId==(own?model.MyUin:model.RivalUin) &&
                    (a.SkillType==2 || a.SkillType==1 && a.SkillId>0 && a.OffenseIndex==pet.Index));
                model.State.SimHistory=SimEvent.ObserveControl(model.State.SimHistory,own,pet.Index,
                    pet.Buffs.First(b=>HardControl.IsHard(b.Id)).Id,result.Round,acted);
            }
			PrepareDeaths();
			Render(events, escaped, delayed);
			return true;
		}

		private SkillBlindMechanics.PendingSkillBlindChanges ObserveRound(FightResult prepared, Action<string>? trace,
			out IReadOnlyList<ContinuationEffectNotice> timedEffects)
		{
			broadcast.T6QgJwcZUBE(model.State, result, cat);
			var openingField = SummaryGuardTracker.CaptureOpening(model.State, result.Round);
			rules.Continuations.zIxgwvC2J93(result.Round);
			var owners = new HashSet<uint>();
			if (prepared.wi2gqyHa9Yj!.ghFgUQqgkFF())
			{
				owners.Add(model.MyUin);
				owners.Add(model.RivalUin);
			}
			var interruptedOwners = ControlGuard.InterruptedOwners(model.State, result);
			rules.ObserveGangQiRound(result, cat);
			rules.NightKing.ObserveRound(result, cat, trace);
			rules.A101Guard.ObserveRound(result, cat, trace);
			rules.GuardFormula.ObserveRound(result, cat, trace);
			var evidence = rules.Continuations.BxbgwkQxXTx();
			evidence.u0ngCIIVHX4(prepared);
			broadcast.TqHgD2TEVDa(prepared, model, cat, (AttackResInfo action) => rules.Continuations.nCWgw2FZXrQ(action, result.Round, prepared), rules.NightKing.ty2Hglt0nY4, owners, rules.A101Guard.YQ4gOf2WJhM, rules.GuardFormula, evidence);
			broadcast.SwsgJyCeWJf(model.State, result.Round);
			var pending = rules.Blindness.KyKHrD9BNR8(prepared, cat, trace, evidence);
			ObserveMechanics(prepared, trace);
			timedEffects = ObserveHealingAndTargets(trace);
			ApplyRound(trace, prepared, interruptedOwners, openingField);
			return pending;
		}

		// Classify continuations before ApplyRound consumes the action tracker.
		// Record them only after CombatModel has resolved each replacement.
		private readonly Dictionary<int, bool> simulationCasts = new();

        private BattleState? skillOpening;
        private VeilOpening? veilOpening;

        private ClawTrigger ClawResult(AttackResInfo action,int order,bool own,int target)
        {
            if(skillOpening==null || action.SkillId!=3279 || action.IsMiss) return ClawTrigger.None;
            var team=own?skillOpening.MySpirits:skillOpening.RivalSpirits;
            var after=own?model.MySpirits:model.RivalSpirits;
            var caster=team.Find(q=>q.Index==action.OffenseIndex);
            var foe=(own?skillOpening.RivalSpirits:skillOpening.MySpirits).Find(q=>q.Index==target);
            if(caster==null || foe==null || !team.Any(q=>q!=caster && ClawEffects.Exhausted(q) &&
                after.Any(end=>end.Index==q.Index && end.Died))) return ClawTrigger.None;
            return ClawEffects.Observed(attacks.Take(order),action,caster.Hp,
                own?model.RivalUin:model.MyUin,target,foe.Hp);
        }

        private void RecordSimulationEvents(int mine, int rival, DuelReading? opening,int summoned)
		{
			void Replace(bool own, int next, bool passive = false)
			{
				int previous = own ? mine : rival;
				if (next == previous || next is < 1 or > 6 ||
					CombatModel.Find(own ? model.MySpirits : model.RivalSpirits, next) is not { Id: > 0 }) return;
				bool forced = passive && CombatModel.Find(own ? model.MySpirits : model.RivalSpirits, previous) is { Hp: > 0 };
				SimEvent.Append(model.State, own, previous, -next, target: own ? rival : mine, round: result.Round, forced: forced);
				if (own) mine = next;
				else rival = next;
			}

			for (int i = 0; i < attacks.Length; i++)
			{
				var attack = attacks[i];
				bool own = attack.OffenseId == model.MyUin;
				if (attack.SkillType == 2 && (own || attack.OffenseId == model.RivalUin) &&
					attack.D75gIrxWbTl is { } active)
				{
					int next = own ? active.Item1 : active.Item2;
					if (next == attack.SkillId) Replace(own, next, attack.OffenseIndex == (own ? mine : rival));
				}
				int target = attack.DefenseId == (own ? model.RivalUin : model.MyUin) &&
					attack.DefenseIndex is >= 1 and <= 6 ? attack.DefenseIndex : own ? rival : mine;
                bool restored=SimEvent.DeerRecovery(attack,BattleState.Find(own?model.RivalSpirits:model.MySpirits,target),
                    own?model.RivalUin:model.MyUin,BattleState.Find(own?model.MySpirits:model.RivalSpirits,attack.OffenseIndex));
                var facts=SimEvent.Inspect(attack,BattleState.Find(own?model.RivalSpirits:model.MySpirits,target),own?model.RivalUin:model.MyUin);
                int targetLoss=SimEvent.TargetHpLoss(attack,own?model.RivalUin:model.MyUin,target);
                if(!simulationCasts.TryGetValue(i+1,out bool follow))
                {
                    if(!restored && targetLoss==0 && facts<=SimEvent.HitFacts.Observed || attack.SkillType is not (1 or 5) || attack.SkillId==0)continue;
                    follow=true;
                }
                if(attack.SkillId==3913 && !follow && !attack.IsMiss && skillOpening!=null)
                {
                    var party=own?skillOpening.MySpirits:skillOpening.RivalSpirits;
                    facts|=SimEvent.PandoraFacts(attack.OffenseIndex,
                        party.Exists(q=>q.Index==attack.OffenseIndex && q.TalentId==127 && q.TalentLevel>0),
                        party.Select(q=>((int)q.Index,(int)q.Hp,q.PandoraShadow)));
                }
				bool counter = attack.SkillId == 3008 && !attack.IsMiss && !follow &&
                    DuelReading.TookDamage(attacks.Take(i),attack,own?model.RivalUin:model.MyUin);
                var impact=attack.SkillId==3819 && !follow && veilOpening!=null && model.State.Weather.ActiveId==13
                    ? GuardImpact.Live(veilOpening,own,attack,attacks,i) : null;
                int huntShieldLoss=0;
                if(attack.SkillId==3647 && !follow && skillOpening!=null)
                {
                    int ShieldAt(BattleState board,bool mine,int slot) =>
                        BattleState.Find(mine?board.MySpirits:board.RivalSpirits,slot)?.Shield??0;
                    var hunter=BattleState.Find(own?model.MySpirits:model.RivalSpirits,attack.OffenseIndex);
                    bool incoming=BloodRules.HasAwakenedTalent(hunter,52);
                    int slot=incoming?attack.OffenseIndex:target;
                    bool side=incoming?own:!own;
                    huntShieldLoss=Math.Max(0,ShieldAt(skillOpening,side,slot)-ShieldAt(model.State,side,slot));
                }
                SimEvent.Append(model.State, own, attack.OffenseIndex, (int)attack.SkillId, attack.IsMiss, target,
					follow, result.Round, counter: counter, reading: opening, guardImpact: impact,
					deerRestored:restored,facts:facts,refreshedField:summoned,targetLoss:targetLoss,huntShieldLoss:huntShieldLoss,
                    receipt:follow?null:SimEvent.ReadReceipt(attack,own?model.RivalUin:model.MyUin,target,
                        attack.SkillId==3903?attacks.Take(i):null,
                        openingPp:attack.SkillId==2690 && skillOpening!=null?
                            SimEvent.RuinPpAt(BattleState.Find(own?skillOpening.MySpirits:skillOpening.RivalSpirits,attack.OffenseIndex))??0:0,
                        afterPp:attack.SkillId==2690?SimEvent.RuinPpAt(BattleState.Find(own?model.MySpirits:model.RivalSpirits,attack.OffenseIndex))??-1:-1,
                        maxHp:attack.SkillId==2810?BattleState.Find(own?model.MySpirits:model.RivalSpirits,attack.OffenseIndex)?.MaxHp??0:0),
                    observedWhite:follow?0:SimEvent.WhiteFromHeal(attack,BattleState.Find(own?model.MySpirits:model.RivalSpirits,attack.OffenseIndex)),
                    directHit: DuelReading.CleanHit(attack), critical: attack.IsShaut, claw: ClawResult(attack,i,own,target),
                    veilRefill: !follow && VeilEvidence.Refilled(veilOpening,model.State,own,attack.OffenseIndex,attack.SkillId),
                    groupDrain: attack.SkillId==3818 && !attack.IsMiss && veilOpening!=null
                        ? VeilEvidence.Drain(veilOpening,model.State,own,target,attacks) : null);
			}
			// A result may expose only the final lead. Never infer a switch from a bench hit.
			Replace(true, model.MyActiveIndex);
			Replace(false, model.RivalActiveIndex);
		}

		private void ObserveMechanics(FightResult prepared, Action<string>? trace)
		{
			rules.Photography.ObserveRound(result, cat, trace);
			rules.Computation.ObserveRound(result, cat, trace);
			rules.Sea.ObserveRound(result, cat, trace);
			rules.TwinIce.ObserveRound(result, cat, trace);
			rules.YakRage.ObserveRound(result, cat, trace);
			rules.Morpheus.ObserveRound(result, cat, trace);
			rules.DragonSoul.ObserveRound(result, cat, trace);
			rules.DessertGuard.ObserveRound(result, cat, trace);
			rules.CrownGuard.ObserveRound(result, cat, trace);
			rules.DawnGuard.ObserveRound(result, cat, trace);
			rules.GuardLifecycle.ObserveRound(result, cat, trace);
			rules.TimeRewind.ObserveRound(result, cat, trace);
			rules.ShadowRewind.ObserveRound(result, cat, trace);
			rules.SandGold.ObserveRound(result, cat, trace);
			rules.ThunderAngel.ObserveRound(result, cat, trace);
			rules.MoonFlux.ObserveRound(result, cat, trace);
			rules.FieldResources.ObserveRound(result, cat, trace);
			rules.Panlong.ObserveRound(prepared, cat, trace);
			rules.ExplicitContinuations.ObserveRound(prepared);
			rules.Continuations.ObserveRound(prepared, cat, (AttackResInfo action, int order) => broadcast.MbCgDkBaNy6(result.Round, order, action), (AttackResInfo action, int order) => broadcast.yjwgDpqxGkb(result.Round, order, action), rules.QiYunDuration);
			rules.Refraction.ObserveRound(result, cat, trace, rules.Continuations.IsConfirmedContinuation);
			rules.FlightDance.ObserveRound(result, trace);
			rules.MirrorPhoenix.ObserveRound(result, IsImplicitFollowup, trace);
			rules.Crane.ObserveRound(prepared, cat, trace, HasImplicitUse);
			rules.Youling.ObserveRound(result, cat, trace, IsImplicitFollowup);
			rules.Garuru.ObserveRound(result, cat, trace, (attack, order) =>
				IsContinuation(attack, order) || IsImplicitFollowup(attack, order));
			rules.Diana.ObserveRound(result, cat, trace);
			rules.Satiety.ObserveRound(result, cat, trace);
			rules.SpiritLure.ObserveRound(result, cat, trace);
			rules.PandoraTorrent.ObserveRound(prepared, cat, trace);
			rules.Lies.ObserveRound(result, cat, trace);
			rules.Orpheus.ObserveRound(result, cat, trace, IsFollowupOrDifferentAction);
			int order = 0;
			foreach (var attack in result.Blocks.Select(block => block.Value).OfType<AttackResInfo>())
			{
				order++;
				if (attack.SkillType is not (1 or 2) || attack.OffenseId != model.MyUin && attack.OffenseId != model.RivalUin) continue;
				if (attack.SkillType == 1 && model.MyUin != 0 && attack.OffenseId == model.MyUin &&
					!IsFollowupOrDifferentAction(attack, order))
					model.State.ObserveMineSkill(result.Round, attack.OffenseIndex, attack.SkillId, attack.IsMiss);
				if (attack.SkillType == 1 && model.RivalUin != 0 && attack.OffenseId == model.RivalUin &&
					model.RivalActive is { } rival && !IsFollowupOrDifferentAction(attack, order))
					model.State.RivalHistory = model.State.RivalHistory.Observe(result.Round, rival, attack.OffenseIndex, attack.SkillId,
						VioletRules.Observe(model.State, attack), attack.IsMiss);
				if (attack.SkillType == 1 && attack.SkillId is > 0 and <= ushort.MaxValue)
				{
					bool follow = IsFollowupOrDifferentAction(attack, order);
					if (!follow || attack.SkillId is 614 or 3667 or 3411 or 2314 or 1547 or 2829 or 2830 or 1330) simulationCasts[order] = follow;
				}
				var team = attack.OffenseId == model.MyUin ? model.State.MySpirits : model.State.RivalSpirits;
				if (attack.SkillType == 2)
				{
					foreach (var pet in team) pet.ContractSelfDamage = 0;
				}
				else if (BattleState.Find(team, attack.OffenseIndex) is { Id: 3147 } actor && !IsFollowupOrDifferentAction(attack, order))
					AdviceMatchup.ObserveContract(actor, attack);
			}
			rules.WuSheng.ObserveRound(result, cat);
			rules.Buds.ObserveRound(result, cat);
		}

		private IReadOnlyList<ContinuationEffectNotice> ObserveHealingAndTargets(Action<string>? trace)
		{
			rules.FlatHealing.ObserveRound(result, cat, trace, HasImplicitUse, StartsImplicitCycle, rules.Blindness.EnsHreXbZ6K);
			rules.HealingBlock.ObserveRound(result, cat, trace, (attack, order) =>
				rules.Continuations.IsConfirmedContinuation(attack, order) || IsImplicitFollowup(attack, order));
			var timedEffects = rules.TimedTargets.ObserveRound(result, cat, rules.Continuations.IsConfirmedContinuation);
			rules.Fairytale.xNAg9yjcbYW(result);
			rules.Veil.j3ZHeVXL4RZ(result, cat);
			rules.RedJade.ruIHGVi3H8f(result, IsContinuation);
			rules.Jinyao.dIvgzJiRWEk(result, IsContinuation);
			rules.PercentageHealing.ObserveRound(result, rules.Continuations.IsConfirmedContinuation);
			rules.HealingRateWindow.ObserveRound(result, HasImplicitUse, broadcast.FWpgD9ryl5F);
			rules.SoulChain.ObserveRound(result, cat, trace);
			rules.ImmortalSeals.ObserveRound(result, cat, trace);
			rules.PermanentTargets.ObserveRound(result, cat, trace, HasImplicitUse);
			rules.Xuanwu.hpBHFoZHZvd(result);
			return timedEffects;
		}

		private void ApplyRound(Action<string>? trace, FightResult prepared, HashSet<uint> interruptedOwners,
			SummaryGuardTracker.OpeningField openingField)
		{
			model.NLrgq281RVs(result, cat, rules.Continuations.wUQgwhvFZnv, rules.Continuations.lNSgwNEUCP1,
				rules.Continuations.IsConfirmedContinuation, faintedOnField, IsFollowupOrDifferentAction);
			rules.ContinuationClosures.iVHHx42c4WM(result);
			rules.Veil.Dy8HeW7i5jQ();
			rules.OnRound(result, cat, trace);
			rules.Panlong.Refresh();
			rules.GuardFormula.RefreshPrisonFlame();
			rules.HealingRateWindow.Refresh();
			rules.NightKing.RefreshDisplay(cat);
			rules.UpdateGuards(prepared, cat, trace, interruptedOwners);
			SummaryGuardTracker.Observe(prepared, model, rules, broadcast, openingField);
			rules.Crane.RefreshDisplay();
			rules.Youling.RefreshDisplay();
			rules.Garuru.RefreshDisplay();
			rules.Diana.RefreshDisplay();
		}

		private bool IsContinuation(AttackResInfo attack, int order) =>
			rules.Continuations.IsConfirmedContinuation(attack, order) || broadcast.MbCgDkBaNy6(result.Round, order, attack);

		private bool HasImplicitUse(AttackResInfo attack, int order) => rules.Blindness.HasImplicitUse(result.Round, order, attack);

		private bool StartsImplicitCycle(AttackResInfo attack, int order) => rules.Blindness.StartsImplicitCycle(result.Round, order, attack);

		private bool IsImplicitFollowup(AttackResInfo attack, int order) => HasImplicitUse(attack, order) && !StartsImplicitCycle(attack, order);

		private bool IsFollowupOrDifferentAction(AttackResInfo attack, int order) =>
			IsContinuation(attack, order) ||
			(attack.OffenseId == model.MyUin && model.GetActionRequestTracker().HasDifferentAck(result.Round, attack.OffenseIndex, attack.SkillId)) ||
			IsImplicitFollowup(attack, order);
	}
}
