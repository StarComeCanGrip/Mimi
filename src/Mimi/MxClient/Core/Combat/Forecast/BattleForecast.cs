using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;
using MxClient.Core.Combat.Rules;

namespace MxClient.Core.Combat;

internal sealed record BattleForecast(string Outgoing, string Incoming, string Race, string SwitchRisk,
	bool InDanger, [property: JsonIgnore] BattleAdvice? Finisher, [property: JsonIgnore] BattleAdvice? Switch)
{
	[JsonIgnore] internal AdviceControl? Control { get; init; }
	public AdviceStrategy? Strategy { get; init; }
	public string Survival { get; init; } = "";
	public string? Matchup { get; init; }
	public string? NextTurn { get; init; }
	public string? FieldRules { get; init; }
	[JsonIgnore] internal int UnsafeControlActions { get; init; }
	public string? SpeedOrder { get; init; }
	public RivalIntent? Intent { get; init; }
	public OrpheusPlan? Orpheus { get; init; }
	[JsonIgnore] internal int UnsafeSwitches { get; init; }
	[JsonIgnore] internal int SafeRecovery { get; init; }
	[JsonIgnore] internal int LethalBeforeMove { get; init; }
	[JsonIgnore] internal bool CanContestTome { get; init; }
	[JsonIgnore] internal bool PreferRelay { get; init; }
	public string? ControlRisk => Control?.Summary;
	private sealed record Hit(int Slot, int Priority, int Min, int Max, string Text, bool Uncertain, bool MissingDamage);

	internal static BattleForecast Build(BattleState state, CombatCatalog? catalog)
	{
        // Forecast the primary reading on a copy. The local search also
        // examines the competing reading before committing to a move.
        if(catalog!=null && state.SimHistory!=null && state.MyActive!=null && state.RivalActive!=null)
        {
            var left=VeilEvidence.Read(state,catalog,true);
            var right=VeilEvidence.Read(state,catalog,false);
            if(left.Primary!=VeilRules.Marks(state.MyActive) || right.Primary!=VeilRules.Marks(state.RivalActive))
            {
                state=state.Copy();
                VeilRules.SetMarks(state.MyActive!,left.Primary);
                VeilRules.SetMarks(state.RivalActive!,right.Primary);
            }
        }
        var mine = state.MyActive!;
        var rival = state.RivalActive!;
		int field = state.Weather.ActiveId;
		var control = AdviceControl.Evaluate(state, catalog);
		int health = mine.Hp + Math.Max(0, mine.AbsorbingShield);
		int enemyHealth = rival.Hp + Math.Max(0, rival.AbsorbingShield);
		var outgoing = mine.Died || !state.Bar.CanAttack ? [] : Hits(mine, rival, true);
		var incoming = mine.Died ? [] : Hits(rival, mine, false);
		var danger = incoming.Where(hit => hit.Max >= health && !(mine.ContractSelfDamage > 0 && rival.SkillIds[hit.Slot - 1] == 2798))
			.OrderByDescending(hit => field == 7 ? -hit.Priority : hit.Priority).FirstOrDefault();
		bool? forcedFirst = state.ForcedMineFirst;
		bool speedEdge = BattlePetSpeeds.HasSpeedEdge(state, catalog);
		bool MineFirst(int own, int enemy) => forcedFirst ?? (field == 7 ? own < enemy : own > enemy || own == enemy && speedEdge);
		bool EnemyFirst(int enemy, int own) => !forcedFirst ?? (field == 7 ? enemy < own : enemy > own);
		bool canRestore = rival.Id == 3004 && Array.IndexOf(rival.SkillIds, (ushort)2796) is >= 0 and var finale &&
			rival.KnownPpAt(finale) != 0;
		string race = "";
		BattleAdvice? finisher = null;
		foreach (var hit in outgoing.Where(hit => hit.Max > 0 && hit.Max >= enemyHealth).OrderByDescending(hit => hit.Min >= enemyHealth).ThenByDescending(hit => field == 7 ? -hit.Priority : hit.Priority))
		{
			bool lowRoll = hit.Min >= enemyHealth;
			string order = danger == null ? "" : hit.Priority > danger.Priority ? "我方基础先手高" :
				hit.Priority < danger.Priority ? "对方基础先手高" : "同先手，速度未定";
			if (danger?.Priority == hit.Priority && BattlePetSpeeds.Compare(state, catalog) is { } speedOrder)
				order = speedOrder;
			if (field == 7 && danger != null) order = "梦境反序，需复核";
			if (forcedFirst.HasValue) order = forcedFirst.Value ? "我方先动" : "对方先动";
			string verdict = lowRoll ? "低值也够" : "需高伤";
			race = $"第{hit.Slot}格{verdict}" + (danger != null ? $"；双方有击倒机会，{order}" : "");
			if (control?.AtRisk.Contains(hit.Slot) == true) { race += "，可能先被控制"; continue; }
			if (VioletRules.Available(rival, 2397) && !MineFirst(hit.Priority, BindRules.Priority(15,BindRules.Active(rival))) &&
				hit.Min < enemyHealth + Math.Min(rival.MaxHp - rival.Hp, (rival.MaxHp + 1) / 2))
			{
				race += "，15铠甲能先回半血减固伤，非稳杀";
				continue;
			}
			if (VioletRules.Available(rival,3907) && !MineFirst(hit.Priority,BindRules.Priority(12,BindRules.Active(rival))) ||
				VioletRules.Available(rival,3817) && catalog?.Skill(3817) is {} prison &&
				!MineFirst(hit.Priority,VeilRules.Priority(rival,prison,true,field)))
			{
				race += "，对手能先回并限伤或减伤，非稳杀";
				continue;
			}
			if (canRestore && !MineFirst(hit.Priority, BindRules.Priority(13,BindRules.Active(rival))))
			{
				race += "，13幽冥可先回满并减伤，当前血线不能判稳杀";
				continue;
			}
			if (rival.Id == 3250 && rival.Eagle?.Continuing(state.Round) != true && !MineFirst(hit.Priority, BindRules.Priority(14,BindRules.Active(rival))) &&
				Array.IndexOf(rival.SkillIds, (ushort)3463) is >= 0 and var eagleGuard && rival.KnownPpAt(eagleGuard) != 0)
			{
				race += "，14蔽日可先回并强化减伤，非稳杀";
				continue;
			}
			if (rival.Hp < rival.MaxHp && !MineFirst(hit.Priority, BindRules.Priority(15,BindRules.Active(rival))) &&
				Array.IndexOf(rival.SkillIds, (ushort)3744) is >= 0 and var paint && rival.KnownPpAt(paint) != 0 &&
				hit.Min < enemyHealth + Math.Min(rival.MaxHp - rival.Hp, (rival.MaxHp + 1) / 2) + 60)
			{
				race += "，15丹青可先回半血并逐段减伤，非稳杀";
				continue;
			}
			if (rival.Id == 3300 && rival.Hp < rival.MaxHp && !MineFirst(hit.Priority, BindRules.Priority(14,BindRules.Active(rival))) &&
				Array.IndexOf(rival.SkillIds, (ushort)3650) is >= 0 and var charge && rival.KnownPpAt(charge) != 0 &&
				hit.Min < enemyHealth + Math.Min(rival.MaxHp - rival.Hp, (rival.MaxHp + 1) / 2))
			{
				race += "，14电荷可先回，非稳杀";
				continue;
			}
			if (!hit.Uncertain && lowRoll && (danger == null || MineFirst(hit.Priority, danger.Priority)))
			{
				finisher = new BattleAdvice(hit.Slot, danger == null ? "估伤低值够，尝试收尾" :
					hit.Priority == danger.Priority && speedEdge ? "同先手估速占优，尝试抢收尾" : $"先手较高，{verdict}，抢收尾");
				break;
			}
		}
		int controlUnsafe = 0;
		if (control is { NeedsProtection: true, GuardSlot: > 0 } && forcedFirst != false &&
			!incoming.Any(hit => EnemyFirst(hit.Priority, VeilRules.Priority(mine,catalog!.Skill(mine.SkillIds[control.GuardSlot - 1])!,false,field)) && hit.Min >= health))
		{
			for (int slot = 0; slot < 4; slot++)
			{
				if (!BattleAdvisor.Available(mine, slot) || control.GuardSlot == slot + 1 ||
					control.CounterSlot == slot + 1 || finisher?.Slot == slot + 1) continue;
				if (catalog?.Skill(mine.SkillIds[slot]) is { } candidate &&
					AdviceGuard.For(mine, candidate, field) is { Conditional: false } guard &&
					Enumerable.Range(0, 4).Where(i => rival.KnownPpAt(i) != 0)
						.All(i => catalog.Skill(rival.SkillIds[i]) is not { } enemy || AdviceControl.Controls(enemy)
							.Where(threat => !AdviceControl.Immune(mine, threat.Status, field))
							.All(threat => MineFirst(VeilRules.Priority(mine,candidate,false,field), VeilRules.Priority(rival,enemy,true,field)) && AdviceControl.Covers(guard.Scope, threat.Status)))) continue;
				controlUnsafe |= 1 << (slot + 1);
			}
		}
		if (danger != null && race.Length == 0) race = "对方有击倒机会，优先检查防控或换宠";
		if (forcedFirst.HasValue) race = (forcedFirst.Value ? "对方带控阵亡，我方本次强制先手" : "我方带控阵亡，补位后本次强制后手") +
			(race.Length == 0 ? "" : "；" + race);
		var strategy = AdviceStrategy.Evaluate(state, catalog, control, danger != null,
			danger != null && catalog?.Skill(1429) is { } trade && EnemyFirst(danger.Priority, VeilRules.Priority(mine,trade,false,field)), finisher != null);
		int unsafeSwitches = 0, late = 0, recovery = 0;
		int worstHit = incoming.Max(hit => (int?)hit.Max) ?? 0;
		if (danger != null && state.Bar.CanAttack)
		{
			for (int slot = 0; slot < 4; slot++)
			{
				if (!BattleAdvisor.Available(mine, slot) || catalog?.Skill(mine.SkillIds[slot]) is not { } move) continue;
				if (!MineFirst(VeilRules.Priority(mine,move,false,field), danger.Priority) || control?.AtRisk.Contains(slot + 1) == true)
				{
					late |= 1 << (slot + 1);
					continue;
				}
				if (move.Id is 2397 or 3463 or 3997 or 4002 or 3983 && mine.KnownPpAt(slot) > 0 && mine.HealingRate is null or 0 or 100 &&
					!incoming.Any(hit => hit.Uncertain || hit.MissingDamage) && !mine.TalentDisplayMarks.Values.Any(mark => mark.FlatHealingReduction) &&
					Math.Min(mine.MaxHp, mine.Hp + (move.Id == 3463 ? HarpyEagleRules.Heal(mine) : mine.MaxHp / 2)) + mine.AbsorbingShield > worstHit &&
					(control == null || control.AtRisk.Length == 0 || control.GuardSlot == slot + 1)) recovery = slot + 1;
			}
		}
		string survival = mine.Died ? "阵亡补位" : worstHit == 0 ? "无可量化伤害，不代表安全" :
			$"留场含盾{health}，单招已计最高约{worstHit}，" + (danger != null ? "有击倒风险" :
				incoming.Any(hit => hit.Uncertain || hit.MissingDamage) ? "仍有未定因素" : $"预计余{health - worstHit}");
		if (recovery > 0) survival += $"；第{recovery}格先手回复有望保住";
		if (mine.FrostSwordIntent > 0) survival += "；换下另查剑意规则";
		if (mine.Stages.Any(stage => stage != 0)) survival += "；换下不默认清强化，按实际快照保留并另查特定效果";
		var risks = new List<string>();
		int swapSpeed=BindRules.Priority(8,BindRules.Active(mine));
		bool hitBeforeSwitch = !mine.Died && incoming.Any(hit => EnemyFirst(hit.Priority, swapSpeed) && hit.Max >= health);
		if (hitBeforeSwitch) risks.Add($"{swapSpeed}速换宠前原宠可能先被击倒");
		if (control?.RiskBeforeSwitch == true && state.Bar.CanChangeSpirit) risks.Add($"{swapSpeed}速换宠前原宠可能被控");
		BattleAdvice? change = null;
		double best = double.NegativeInfinity;
		bool forced = mine.Died || !state.Bar.CanAttack || (mine.SkillIds.Any(id => id != 0) &&
			Enumerable.Range(0, 4).All(slot => mine.SkillIds[slot] == 0 || mine.KnownPpAt(slot) == 0));
		bool preferRelay = false;
		bool canLeave = !forced && danger == null && control?.RiskBeforeSwitch != true && field != 7 && forcedFirst == null &&
			!outgoing.Any(hit => hit.Max >= enemyHealth || hit.MissingDamage && mine.OrpheusEchoEndRound > state.Round);
		string? nextTurn = null;
		bool crystalSetup = !mine.Died && rival.Id == 3300 && rival.CrystalExcited == true &&
			BloodRules.HasAwakenedTalent(rival, 105) &&
			!mine.TalentDisplayMarks.Values.Any(mark => mark.Key == "crystal_electron") &&
			Array.IndexOf(rival.SkillIds, (ushort)3651) is >= 0 and var matrix && rival.KnownPpAt(matrix) > 0 &&
			Array.IndexOf(rival.SkillIds, (ushort)1768) is >= 0 and var mountain && rival.KnownPpAt(mountain) > 0;
		bool leaveSetup = false;
		if (crystalSetup)
		{
			var boosted = rival.Copy();
			boosted.Stages[0] = Math.Max(1, boosted.Stages[0]);
			boosted.Stages[1] = Math.Min(6, boosted.Stages[1] + 1);
			boosted.Stages[3] = Math.Min(6, boosted.Stages[3] + 1);
			var marked = mine.Copy();
			marked.TalentDisplayMarks["timed-target/crystal_electron"] =
				new TalentDisplayMark("crystal_electron", "电子", "1", false, "电子1层");
			int nextWorst = Hits(boosted, marked, false).Where(hit => rival.SkillIds[hit.Slot - 1] == 1768).Max(hit => (int?)hit.Max) ?? 0;
			nextTurn = $"若本轮极矩成功挂电子，下轮强化泰山对当前宠最高约{nextWorst}，另有场下波及。比较本轮换入免控、清强或有及时减伤的接手；8速前仍防极矩与麻醉。" +
				(mine.Id == 3446 ? "招魂对非幽鬼恶魔的大段仅减40，浴火不清单项+1，健康史妹是条件接手之一。" : "");
			leaveSetup = !forced && danger == null && field != 7 && forcedFirst == null &&
				!incoming.Any(hit => EnemyFirst(hit.Priority, swapSpeed) && hit.Max >= health) &&
				!Enumerable.Range(0, 4).Any(slot => rival.KnownPpAt(slot) != 0 && catalog?.Skill(rival.SkillIds[slot]) is {} move && VeilRules.Priority(rival,move,true,field)>=swapSpeed &&
					AdviceControl.Controls(move).Any(threat => threat.Status is 1 or 4 or 8 && !AdviceControl.Immune(mine, threat.Status, field))) &&
				!outgoing.Any(hit => !hit.Uncertain && hit.Min >= enemyHealth) && nextWorst >= mine.MaxHp * 4 / 5;
		}
		bool preserveMirror = canLeave && mine.Id == 3244 && rival.Id == 3300 && strategy.Preserve(mine.Index) &&
			incoming.Any(hit => rival.SkillIds[hit.Slot - 1] == 1768 && hit.Max > 0);
		bool cloudRelay = !mine.Died && !hitBeforeSwitch && control?.RiskBeforeSwitch != true &&
			field != 7 && forcedFirst == null && AdviceCloud.Relay(state);
		bool compareMirror = mine.Id == 3300 && rival.Id == 3004 && !rival.Died && finisher == null &&
			(canRestore || FixedDamageForecast.Protected(rival, 2796)) &&
			Enumerable.Range(0, 4).Any(i => rival.SkillIds[i] is 2797 or 2798 && rival.KnownPpAt(i) != 0);
		bool leaveConcert = canLeave && mine.Id == 3004 && rival.Id == 3244 && FixedDamageForecast.Concert(rival, mine) &&
			incoming.Any(hit => rival.SkillIds[hit.Slot - 1] is 3454 or 3455);
		foreach (var pet in state.MySpirits.Where(pet => BattleAdvisor.CanEnter(state, pet)))
		{
			var nextHits = Hits(rival, pet, false);
			var threats = mine.Died ? nextHits : nextHits.Where(hit => !EnemyFirst(hit.Priority, swapSpeed)).ToList();
			int worst = threats.Max(hit => (int?)hit.Max) ?? 0;
			int hp = pet.Hp + Math.Max(0, pet.AbsorbingShield);
			bool unknown = nextHits.Count == 0 || threats.Any(hit => hit.Uncertain || hit.MissingDamage || hit.Max == 0);
			bool exposed = ((control?.ExposedOnEntry ?? 0) & (1 << pet.Index)) != 0;
			bool vulnerable = control != null && !control.ImmuneSwitches.Contains(pet.Index);
			bool avoidsControl = control is { GuardSlot: 0, AtRisk.Length: > 0, RiskBeforeSwitch: false } && !exposed;
			bool unsafeEntry = exposed || (vulnerable && control?.RiskBeforeSwitch == true) || worst >= hp || unknown || worst * 2 >= hp;
			if (unsafeEntry) unsafeSwitches |= 1 << pet.Index;
			risks.Add($"{pet.Index}号" + (mine.Died ? "补位后下轮" : "换入后") + (worst == 0 ? unknown ? "承伤未知" : "对手估算攻击先动" : $"最高约{worst}/{hp}" + (unknown ? "另有未知" : "")) +
				(exposed ? "可能被控" : vulnerable ? "，下轮需防控" : "") + (worst >= hp ? "可能阵亡" : !unsafeEntry && !vulnerable ? "可考虑接招" : "") +
				(strategy.Preserve(pet.Index) ? "需保留" : ""));
			bool poemReady = (preserveMirror || leaveConcert || leaveSetup) && pet.Id == 2908 &&
				Array.IndexOf(pet.SkillIds, (ushort)2590) is >= 0 and var poem && pet.KnownPpAt(poem) > 0;
			bool canRelieve = poemReady && (preserveMirror || leaveSetup) &&
				(leaveSetup ? !exposed && worst < hp && !unknown : !unsafeEntry) && pet.Hp * 2 > pet.MaxHp &&
				nextHits.All(hit => hit.Priority < 13 && hit.Max < hp && !hit.MissingDamage);
			bool breakLoop = poemReady && leaveConcert && !exposed && pet.OrpheusStates is 0 or 1 &&
				pet.Index < mine.Index && worst < hp && threats.All(hit => !hit.MissingDamage) &&
				!incoming.Any(hit => hit.MissingDamage) &&
				nextHits.All(hit => hit.Priority < 13 || !hit.MissingDamage && worst + hit.Max < hp);
			bool takeMirror = false;
			if (compareMirror && pet.Id == 3004)
			{
				bool Has(ushort id) => Array.IndexOf(pet.SkillIds, id) is >= 0 and var slot && pet.KnownPpAt(slot) > 0;
				bool ready = Has(2796) && Has(2798) && Has(2799);
				bool fullSpeed = pet.OwnPanelSpeed is > 0 and var panel &&
					BattlePetSpeeds.Maximum(pet, catalog) is int maximum && panel >= maximum &&
					BattlePetSpeeds.Maximum(rival, catalog) is int enemyMax &&
					BattlePetSpeeds.Effective(pet, panel).Low >= BattlePetSpeeds.Effective(rival, enemyMax).High;
				bool canExit = mine.Died || !hitBeforeSwitch && control?.RiskBeforeSwitch != true &&
					incoming.Count > 0 && incoming.All(hit => !hit.MissingDamage);
				takeMirror = canExit && ready && fullSpeed && field != 7 && forcedFirst == null &&
					!strategy.Preserve(pet.Index) && !pet.ExtraPp && pet.Hp * 2 > pet.MaxHp &&
					(mine.Died || !unsafeEntry) && nextHits.All(hit => hit.Priority < 13 && !hit.MissingDamage);
				string speed = fullSpeed ? "满速，同10仍可能拼速" : "核实速度，不预设先手";
				nextTurn = $"水晶对阿努，13幽冥可回满或已有减伤，10典籍能取抗清强，12续曲压后排。比较{pet.Index}号阿努内战（{speed}）。" +
					(!canExit ? "8速前原宠有风险，先保行动。" : !ready ? "幽冥、典籍或镰刀余量不足或未知。" :
					takeMirror ? "优先接内战保水晶，进场再判13防控与10抢控。" : "核对场地、波及、保留价值和回补窗口。");
			}
			bool takeCloud = cloudRelay && pet.Id == 3446 && !exposed && worst < hp &&
                threats.All(hit => !hit.MissingDamage) &&
                Array.IndexOf(pet.SkillIds, (ushort)3993) is >= 0 and var soul && pet.KnownPpAt(soul) > 0 &&
                nextHits.All(hit => hit.Priority < 13);
            if (!forced && !canRelieve && !breakLoop && !takeCloud && !takeMirror &&
                (unsafeEntry || danger == null && (!avoidsControl || mine.FrostSwordIntent > 0))) continue;
			var reply = rival.Died ? [] : Hits(pet, rival, true);
			if (!forced && !Enumerable.Range(0, 4).Any(slot => pet.SkillIds[slot] != 0 && pet.KnownPpAt(slot) > 0)) continue;
			int nextWorst = nextHits.Max(hit => (int?)hit.Max) ?? 0;
			bool rescue = mine.Died && AdviceMatchup.RescueBeforeMountain(state, pet) > 0 &&
				nextHits.All(hit => hit.Priority < 11);
			bool empty = pet.SkillIds.Any(id => id != 0) && Enumerable.Range(0, 4).All(slot => pet.SkillIds[slot] == 0 || pet.KnownPpAt(slot) == 0);
			bool echo = mine.Died && rival.OrpheusEchoEndRound > state.Round;
			int counterDamage = reply.Max(hit => (int?)(hit.Uncertain || hit.MissingDamage ? hit.Min : hit.Max)) ?? 0;
			double score = (hp - (rescue ? 0 : worst)) / (double)Math.Max(1, (int)pet.MaxHp) - (unknown ? 0.35 : 0) +
				Math.Min(1, counterDamage / (double)Math.Max(1, enemyHealth)) * 0.4 -
				(exposed ? echo ? 0.15 : 0.5 : 0) - (strategy.Preserve(pet.Index) ? 0.2 : 0) - (empty ? 2 : 0) -
				(nextWorst >= hp ? 0.5 : 0) - (strategy.ReserveSupport(pet.Index) ? 0.65 : 0);
			if (echo)
			{
				// Extra damage is unknown, preserve more room to survive before comparing counterattacks.
				score -= Math.Min(1, (double)nextWorst / Math.Max(1, hp));
				risks.Add($"{pet.Index}号另防刻角续段跟14抢杀，未量化续段不作稳接");
			}
			if (canRelieve || breakLoop || takeCloud || takeMirror) score += 2;
			if (score <= best) continue;
			best = score;
			preferRelay = canRelieve || breakLoop || takeCloud || takeMirror;
			string reason = takeMirror ? "满速阿努接内战，防同速典籍与后手镰刀回补" :
				takeCloud ? "留水晶物攻双防，转威力防控巨魔" : rescue ? "11绝境抢在泰山前群删救队" :
				forced ? "比较剩余精力和反打能力" :
				canRelieve ? leaveSetup ? "极矩成型前尝试转史妹，仍防麻醉阻换" : "趁能扛泰山转史妹，留俄尔内战" :
				breakLoop ? "转未协奏史妹，仍防流徵抓换" :
				hitBeforeSwitch ? "换宠有风险，原宠可能先倒" :
				avoidsControl ? "换入免控，预估承伤较低" : "规避击倒，换入承伤较低";
			change = new BattleAdvice(-pet.Index, reason, SwitchName: catalog?.Spirit(pet.Id)?.Name ?? $"宠物#{pet.Id}");
		}
		var intent = RivalIntent.Predict(state, catalog, danger == null ? null : rival.SkillIds[danger.Slot - 1]);
		var orpheus = OrpheusPlan.Build(state, catalog, intent, control, danger != null || preferRelay,
			finisher != null || outgoing.Any(hit => hit.Max >= enemyHealth && hit.Min > 0),
			outgoing.Any(hit => mine.SkillIds[hit.Slot - 1] == 3455 && hit.Min * 2 >= enemyHealth));
		return new BattleForecast(Describe(outgoing), Describe(incoming), race, string.Join("，", risks), danger != null, finisher, change)
		{
			Control = control, Strategy = strategy, Survival = survival, SafeRecovery = recovery,
			Matchup = AdviceMatchup.Describe(state, catalog), FieldRules = AdviceField.Describe(state, catalog), NextTurn = nextTurn, UnsafeControlActions = controlUnsafe,
			Intent = intent, Orpheus = orpheus, SpeedOrder = BattlePetSpeeds.Compare(state, catalog),
			CanContestTome = forcedFirst != false && danger is { Priority: 10 } && field != 7 &&
				!incoming.Any(hit => hit.Priority >= 10 && hit.Min >= health),
			UnsafeSwitches = unsafeSwitches, LethalBeforeMove = late, PreferRelay = preferRelay
		};

		List<Hit> Hits(SpiritState source, SpiritState target, bool own)
		{
			var hits = new List<Hit>();
			if (catalog == null || source.Died) return hits;
			var attacker = catalog.Spirit(source.Id);
			var defender = catalog.Spirit(target.Id);
			var offense = own ? state.MyGuardianStats : state.RivalGuardianStats;
			var defense = own ? state.RivalGuardianStats : state.MyGuardianStats;
            var sourceStats = BattlePanelEstimate.From(source,attacker,offense);
            var targetStats = BattlePanelEstimate.From(target,defender,defense);
            if(state.RivalEvidence is {} evidence)
            {
                if(own)targetStats=evidence.Apply(target,targetStats);
                else sourceStats=evidence.Apply(source,sourceStats);
            }
			var team = own ? state.RivalSpirits : state.MySpirits;
			int chargeReduction=0;
			if(target.Id==3300 && Protected(target,3650))
			{
				int attributes=team.Where(p=>p.Index!=target.Index)
					.Sum(p=>catalog.Spirit(p.Id)?.Features.Count(type=>type is 4 or 17)??0);
				chargeReduction=BattleMatchup.ChargeReduction(attributes);
			}
			for (int index = 0; index < 4; index++)
			{
				bool follow = source.Eagle?.Continuing(state.Round) == true;
				if (follow ? source.SkillIds[index] != 3464 : own ? !BattleAdvisor.Available(source, index) : source.KnownPpAt(index) == 0) continue;
				var skill = catalog.Skill(source.SkillIds[index]);
				if (skill == null) continue;
				foreach (var scenario in AdviceField.BeforeEffects(state, catalog, source, target, skill, own))
				{
					int hitField = scenario.Field;
					int priority = VeilRules.Priority(source,skill,!own,field);
					bool randomPriority = VeilRules.RandomPriority(source,skill);
					string speed = VeilRules.PriorityText(source,skill,field);
					string label = $"{skill.Name}({speed}速)" + (scenario.Note.Length == 0 ? "" : $"[{scenario.Note}]");
					if (!own) label += AdviceStrategy.Pp(source, index);
					var guard = AdviceGuard.For(source, skill, hitField);
					void Add(BattleDamageCalculator.DamageRange power, string effects, bool uncertain)
					{
						var estimate = FixedDamageForecast.Estimate(state, catalog, source, target, skill, power, own, hitField);
						var total = estimate.Total;
						bool sealedTarget=skill.Id==1761 && state.CombatType!=2 && BindRules.Active(target);
						if(sealedTarget)
						{
							// A faster cleanse can remove the execution condition.
							bool rivalCanActFirst=state.ForcedMineFirst is bool forced ? forced!=own :
								target.SkillIds.Where((id,i)=>id!=0 && target.KnownPpAt(i)!=0)
									.Any(id=>catalog.Skill(id) is not {} response ||
										(field==7 ? VeilRules.Priority(target,response,true,field)<=priority :
											VeilRules.Priority(target,response,true,field)>=priority));
							if(rivalCanActFirst) { uncertain=true; effects+="·若先解缚则不斩杀"; }
						}
						else effects += BattleAccuracy.Rule(skill, source, target, hitField, state, catalog, follow) switch
						{
							HitRule.Guaranteed => "·必中穿闪",
							HitRule.Conditional => "·必中条件待核",
							HitRule.Normal => "·需命中",
							HitRule.GuaranteedEffects => "·仅指定附效必中",
							_ => ""
						};
						if (!sealedTarget && own && AdviceMatchup.HitRisk(state, skill, catalog, hitField) is { } dodgeRisk)
						{
                            int floor=skill.Id==1954
                                ? FixedDamageForecast.Estimate(state,catalog,source,target,skill,default,own,hitField).Total.Min
                                : 0;
                            total = new(Math.Min(floor,total.Min), total.Max);
							effects += "·" + dodgeRisk;
							uncertain = true;
						}
						if (total.Max == 0 && !uncertain && !estimate.Uncertain && !estimate.MissingDamage) return;
						string text = total.Max > 0 ? $"{total.Min}～{total.Max}" : "";
						hits.Add(new(index + 1, priority, total.Min, total.Max, label + text + effects + estimate.Details,
							scenario.Conditional || uncertain || estimate.Uncertain, estimate.MissingDamage));
					}
					if(skill.Id==1761 && state.CombatType!=2 && BindRules.Active(target))
					{
						Add(default,"",randomPriority);
						continue;
					}
					if (follow)
					{
						Add(default, "续段独立判命中", true);
						continue;
					}
					if (skill.DamageType is not (1 or 2))
					{
						bool pending = guard is { Damage.Length: > 0 } && skill.Id != 2797 &&
							(guard.Direct || AdviceGuard.CanTriggerCounter(source, target, catalog, skill, hitField));
						Add(default, pending ? guard!.Label + "数值未定" : "", pending);
						continue;
					}
					if (guard != null) label += guard.Label + "·";
					bool physical = skill.DamageType == 1;
					int stat = physical ? 0 : 2;
					double attackBase = (physical ? attacker?.Stats.Atk : attacker?.Stats.Ma) ?? 0;
					double defenseBase = (physical ? defender?.Stats.Def : defender?.Stats.Md) ?? 0;
					if (attackBase <= 0 || defenseBase <= 0 || source.Level == 0 || target.Level == 0 || skill.PowerValue <= 0)
					{
						bool missing = skill.Id is not (619 or 622 or 654 or 1069 or 1076 or 1086);
						Add(default, missing ? "威力未定" : "", missing);
						continue;
					}
					int attack = sourceStats[stat];
                    int defend = targetStats[stat+1];
                    bool aria = BloodRules.HasAwakenedTalent(source, 118);
					bool recitative = BloodRules.HasAwakenedTalent(source, 119);
					int relation = AdviceCloud.NoElements(target) ? 0 : BattleMatchup.Relation(skill.Property, defender, hitField, aria);
					if (relation > 0 && source.Charmed && BloodRules.HasAwakenedTalent(target, 119)) relation = 0;
					if (relation < 0 && ((aria || recitative) && source.Chorus >= 3 && source.SkillIds.Contains((ushort)3810) ||
						source.SkillIds.Contains((ushort)3915) && source.TalentDisplayMarks.TryGetValue("computation/self", out var mark) &&
						mark.Summary is "演算 1/3" or "演算 2/3" or "演算 3/3")) relation = 0;
					bool prisonActive = Protected(source,3817);
					int marks = VeilRules.Marks(source);
					relation=VeilRules.PrisonRelation(relation,marks,prisonActive);
					string effects = relation > 0 ? "克制" : relation < 0 ? "抵抗" : "";
					double power = skill.Id switch
					{
						3072 => skill.PowerValue + SuoRules.VineBonus(source),
                        3655 => skill.PowerValue + Math.Min(80,(source.MaxHp-source.Hp)/5),
                        1401 => skill.PowerValue + (source.Hp * 4 <= source.MaxHp ? 100 : source.Hp * 2 < source.MaxHp ? 50 : 0),
						1768 => Math.Min(420, 120 + 50 * source.Stages.Sum(stage => Math.Max(0, (int)stage))),
						2346 => Math.Min(360, 120 + 18 * target.Stages.Sum(stage => Math.Abs((int)stage)) +
							30 * Enumerable.Range(0, 4).Count(slot => target.SkillIds[slot] != 0 && target.KnownPpAt(slot) == 0)),
						2592 => Math.Min(200, 105 + Math.Abs(targetStats.Defense-targetStats.Resist) * 0.2),
						3819 => skill.PowerValue + VeilRules.PierceBonus(source.Stages.Sum(s=>Math.Max(0,-s)),target.Stages.Sum(s=>Math.Max(0,s))),
						1112 when hitField==0 && field is not (0 or 100) => skill.PowerValue + 30,
						3995 => skill.PowerValue + Math.Min(80, 20 * target.Stages.Sum(stage => Math.Max(0, (int)stage))),
						_ => skill.PowerValue
					};
                    if(relation>0 && Protected(target,3653))power=Math.Max(1,power-40);
                    if(prisonActive && VeilRules.MechanicalPower(skill))
                    {
                        power+=VeilRules.MechanicalBonus;
                        effects+="囚界威力+30，额外消耗1PP";
                    }
					if (skill.Property==16 && BloodRules.HasAwakenedTalent(source,75))
					{ power*=1.25; effects+="诡诈威力+25%"; }
					if (skill.Id==3008 && source.Hp>=target.Hp) power+=20;
                    power += source.PowerBonus + source.ContractPower;
                    if(skill.Id==2483)
                    {
                        for(var e=state.SimHistory;e!=null;e=e.Previous)
                            if(e.Mine==own && e.Move==2483 && e.Target==target.Index && !e.Follow)
                            { power+=15;effects+="·层岚增威15";break; }
                    }
					if (source.CrystalExcited == true && BloodRules.HasAwakenedTalent(source, 105) && skill.Property is 4 or 17)
					{
						power += 50;
						effects += "激发增威+50";
					}
					if (source.Eagle is { Bonus: > 0 } eagle)
					{
						power += eagle.Bonus;
						effects += $"困兽增威+{eagle.Bonus}";
					}
					if (source.ContractPower > 0) effects += $"契约增威+{source.ContractPower:0.#}";
					if (aria || recitative) power *= BloodRules.SalemSongMultiplier(source.Chorus);
					if(chargeReduction>0)
					{
						power=Math.Max(1,power-chargeReduction);
						effects+=$"·电荷减{chargeReduction}威力";
					}
					double multiplier = BattleMatchup.DamageMultiplier(relation);
                    double chainRate=VeilRules.ChainPowerRate((int)skill.Id,prisonActive);
                    if(chainRate!=1)
                    {
                        multiplier*=chainRate;
                        effects+=$"·烙轨链回放估算×{chainRate:0.##}";
                    }
					bool concert = FixedDamageForecast.Concert(source, target);
					if (concert) { multiplier *= 1.5; effects += "协奏×1.5"; }
					if (skill.Property == 10 && BloodRules.HasAwakenedTalent(source, 90)) { multiplier *= 1.25; effects += "翼系血脉×1.25"; }
					if (recitative && BloodRules.IsEnvironment(hitField, catalog)) { multiplier *= 1.25; effects += "环境+25%"; }
					if (relation > 0 && (aria || BloodRules.HasAwakenedTalent(target, 118))) { multiplier *= 0.75; effects += "咏叹-25%"; }
					if (AdviceMatchup.HasSketchBoost(source, target))
					{ multiplier *= 1.2; effects += "墨菲斯写生×1.2"; }
					if (relation > 0 && Protected(target, 3997))
					{
						int ice = team.Count(other => other.Index != target.Index && other.Hp > 0 && catalog.Spirit(other.Id)?.Features.Contains(6) == true);
						int penalty = Math.Min(40, ice * 10);
						power = Math.Max(1, power - penalty);
						if (penalty > 0) effects += $"冰霜映魄威力-{penalty}";
					}
					if (target.Id == 3448 && target.FrostSwordEntrySkillId > 0 && Protected(target, target.FrostSwordEntrySkillId))
					{
						int reduction = FrostSwordRules.DamageReduction(target.FrostSwordIntent);
						multiplier *= 1 - reduction / 100d;
						effects += $"剑意-{reduction}%";
					}
					bool uncertain = scenario.Conditional || randomPriority || marks!=0 && prisonActive;
					if (marks==3 && prisonActive) effects+="囚界双标按无抵抗估";
					if (randomPriority) effects+="避匿本轮倍率与新标待定";
					if (own && (control?.TomeMissRisk & (1 << (index + 1))) is > 0)
					{ effects += "若典籍先命中免恐目标则可能落空"; uncertain = true; }
					if (target.ContractSelfDamage > 0 && skill.Id == 2798)
					{ effects += "若典籍先于目标下次出招则闪避"; uncertain = true; }
					if (Protected(target, 3208) && target.MaxHp > 0)
					{
						multiplier *= Math.Clamp((double)target.Hp / target.MaxHp, 0.5, 1);
						effects += "焚血按现血减伤";
						uncertain = true;
					}
					if (Protected(target, 3993)) effects += "招魂逐段减伤";
					if (Protected(target, 3846) || Protected(target, 3983))
					{ effects += "防控减伤未定"; uncertain = true; }
					if (Protected(target, 2208)) { effects += "青天是否限伤180看施放时血线"; uncertain = true; }
					if (skill.Id is 2207 or 2209 or 3022 or 3991 or 3992) { effects += "动态威力未定"; uncertain = true; }
					if (source.SkillIds.Contains((ushort)3810)) { effects += "瑶阶增伤未计"; uncertain = true; }
					if (target.SkillIds.Contains((ushort)3810) || Protected(target, 3915)) { effects += "减伤未定"; uncertain = true; }
					if (BloodRules.HasAwakenedTalent(source, 128)) { effects += "演算攻型及先手待定"; uncertain = true; }
					if (BloodRules.HasAwakenedTalent(target, 128)) { effects += "演算减威待定"; uncertain = true; }
					int boost = BattleMatchup.WeatherFactor(hitField, skill.Property);
					if (hitField == 13 && boost > 0)
					{
						multiplier *= 1.3;
						effects += "血月×1.3";
					}
					else if (hitField is 1 or 2 && boost!=0)
					{
						double factor=BattleMatchup.WeatherMultiplier(hitField,skill.Property);
						multiplier *= factor;
						effects += (hitField==1?"暴晒":"阴雨")+$"×{factor}";
					}
					else if (boost != 0)
					{
						effects += boost > 0 ? "天气增伤未计" : "天气减伤未计";
						uncertain = true;
					}
					int attackStage = skill.Id switch
					{
						1540 or 3455 or 3277 => Math.Min(6, source.Stages[stat] + 1),
						3454 when concert => Math.Min(6, source.Stages[stat] + 1),
						3651 or 3908 => Math.Max(1, (int)source.Stages[stat]),
						3072 => SuoRules.VineStage(target),
                        3655 when source.StageLockTurns==0 && source.Stages[2]<2 &&
                            DragonflyRules.SameTarget(state,own,source,target) => source.Stages[2]+1,
                        2483 when source.StageLockTurns==0 => Math.Clamp(source.Stages[stat]+1,1,4),
                        3008 => VeilRules.BranchAttack(source.Stages[stat]),
						1112 when hitField==0 && field is not (0 or 100) => Math.Min(6,source.Stages[stat]+1),
						_ => source.Stages[stat]
					};
					int defenseStage=target.Stages[stat+1];
                    if(stat==2 && defenseStage>=0 && (skill.Id==3653 || Protected(source,3653))
                       && DragonflyRules.EmptyChange(source,catalog))defenseStage=-1;
					if(skill.Id==3818 && target.StageLockTurns==0 && !target.ImmuneDebuff)
                        defenseStage=Math.Min(0,defenseStage);
                    if(skill.Id==3072 && target.StageLockTurns==0 && source.Buffs.Any(b=>BuffNames.Status(b.Id).Length>0))
                        defenseStage=Math.Min(0,defenseStage);
                    if(skill.Id==3277 && target.StageLockTurns==0 && (!target.ImmuneDebuff || target.Stages.Sum()>0))
						defenseStage=0;
					var range = BattleDamageCalculator.Power(source.Level, power, attack, defend, attackStage, defenseStage, multiplier);
					if (range is not { } damage) { Add(default, "威力未定", true); continue; }
					if (skill.Id==1953)
					{
						int items=LunaRules.Negative(source);
						for(int k=0;k<7;k++) if(target.Stages[k]>0 && source.Stages[k]==0) items++;
						if(items>=3 && BattleDamageCalculator.Power(source.Level,LunaRules.Strength(items),attack,defend,
							Math.Min(6,Math.Max(0,attackStage)+1),Math.Min(0,target.Stages[1]),multiplier) is {} boostedMoon)
							damage=new(damage.Min,Math.Max(damage.Max,boostedMoon.Max));
						effects+="免恐先强清，满三负面改定删增威，否则群删2并波及每只后排50+25×负面项数";
						uncertain=true;
					}
					if (skill.Id is 3908 or 3008 or 1112 or 3818 || skill.Id==3819 && randomPriority)
					{
						double highPower=power;
						int highStage=attackStage, lowDefense=defenseStage;
						double highFactor=multiplier;
						if (skill.Id==3908)
						{
							highPower+=BloodRules.HasAwakenedTalent(source,75)?62.5:50;
							effects+="饱食0～10范围，按Growth收窄，未锁需命中";
						}
						if (skill.Id==3008 && source.Hp>=target.Hp) { highPower+=15; effects+="高血增威20～35"; }
						if (skill.Id==1112) { highStage=Math.Min(6,source.Stages[stat]+1); effects+="首段加攻减威力伤害，续段不减"; }
						if (skill.Id==3818 && (marks&VeilRules.Blade)!=0)
                        {
                            damage=new(damage.Min,damage.Max*2);
                            effects+="后手暴击按两倍上界试算";
                        }
						if (skill.Id==3819)
						{
							highFactor*=1.15;
							if (marks!=0 && prisonActive && relation<0) highFactor/=BattleMatchup.DamageMultiplier(relation);
						}
						if (BattleDamageCalculator.Power(source.Level,highPower,attack,defend,highStage,lowDefense,highFactor) is {} upper)
							damage=new(damage.Min,Math.Max(damage.Max,upper.Max));
						uncertain=true;
					}
					if (skill.Id == 2399)
					{
						if (BattleDamageCalculator.Power(source.Level, power + 30, attack, defend, attackStage,
							target.Stages[stat + 1], multiplier) is { } stronger)
							damage = new(damage.Min, stronger.Max);
						effects += VioletRules.Howl(source, target, catalog, hitField);
						uncertain = true;
					}
					if (skill.Id == OrpheusMechanics.FlowSkill && source.SkillIds.Contains((ushort)OrpheusMechanics.ChordSkill) &&
						BattleDamageCalculator.Power(source.Level, power + 80, attack, defend, attackStage, target.Stages[stat + 1], multiplier) is { } boosted)
					{
						damage = new(damage.Min, boosted.Max);
						effects += "引商记录未定，增威0～80";
						uncertain = true;
					}
					if (skill.Id == 2593)
					{
						int limit = FixedDamageForecast.Stat(attackBase, source.Level, 255) * 4 / 10;
						damage = new(Math.Min(limit, damage.Min), Math.Min(limit, damage.Max));
					}
					if (BattleMatchup.PerHitCap(target) is int cap) effects += $"单段上限{cap}";
					Add(damage, effects, uncertain);
				}
			}
			return hits;
		}
	}

	private static bool Protected(SpiritState pet, uint skill) => pet.Guards.Any(guard => guard.Active && !guard.CountdownUnknown && guard.SkillId == skill);
	private static string Describe(List<Hit> hits) => string.Join("；", hits.Select(hit => hit.Text));
}
