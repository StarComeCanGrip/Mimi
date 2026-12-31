using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using MxClient.Core.Diagnostics;

namespace MxClient.Core.Combat;

internal sealed class AdviceFailure(string message) : Exception(message);

internal static class CodexBattleAdvisor
{
	private sealed record DecisionCandidateAudit(int Action, string Kind, string? Name, int? PpBefore,
		int? Speed, string? OrderVsLikelyReply, string? DamageAfterFixedAndMitigation, bool GuaranteedFinisher, string? SkillEffect,
		int? TargetIndex, string? TargetSpecies, int? TargetHp, int? TargetMaxHp, string? TargetProtection,
		string? CurrentProtectionLost, string? EntryOptions, string? Risk);

	internal readonly record struct Usage(long InputTokens, long CachedInputTokens, long OutputTokens,
		long ReasoningOutputTokens, double ElapsedSeconds)
	{
		internal double CachePercent => InputTokens <= 0 ? 0 : 100d * CachedInputTokens / InputTokens;
	}

	internal const string SkillName = "mimi-battle-turn";
	// Real-time turns need a short response window. Keep strategic planning lighter
	// because it can run alongside the turn request during battle previews.
	internal const string TurnReasoningEffort = "high";
	internal const string StrategyReasoningEffort = "low";
	internal static string ReasoningEffort(bool strategy) => strategy ? StrategyReasoningEffort : TurnReasoningEffort;
	private sealed record Combo(uint Species, ushort[] Moves, string Plan, uint Opponent = 0, string? Entry = null)
	{
		internal bool Matches(AdvicePet pet, AdvicePet target, bool entering = false) => pet.Active != entering && pet.Hp > 0 && pet.Species == Species &&
			(Opponent == 0 || target.Active && target.Hp > 0 && target.Species == Opponent) &&
			Moves.All(id => pet.Moves().Any(move => move.Id == id && (!entering || move.Pp > 0)));
	}
	private static readonly Lazy<Combo[]> Combos = new(() => JsonSerializer.Deserialize<Combo[]>(
		Reference("combos") ?? throw new AdviceFailure("连招库未打包")) ?? throw new AdviceFailure("连招库为空"));

	private static readonly Lazy<string> TurnSkill = new(() =>
	{
		using var stream = typeof(CodexBattleAdvisor).Assembly.GetManifestResourceStream("Mimi.BattleTurnSkill")
			?? throw new AdviceFailure("实时选招 Skill 未打包");
		using var reader = new StreamReader(stream, Encoding.UTF8);
		string content = reader.ReadToEnd();
		if (!content.Contains($"name: {SkillName}", StringComparison.Ordinal)) throw new AdviceFailure("实时选招 Skill 标识不符");
		return content;
	});
	private const string PlanSchema = """
		{"type":"object","properties":{"plan":{"type":"string"}},"required":["plan"],"additionalProperties":false}
		""";
	private const string Schema = """
		{"type":"object","properties":{"slot":{"type":"integer","enum":[1,2,3,4]},"reason":{"type":"string"}},"required":["slot","reason"],"additionalProperties":false}
		""";
	private static readonly JsonSerializerOptions Options = new()
	{
		Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
		DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
	};

	internal static string Executable => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
		@"npm\node_modules\@openai\codex\node_modules\@openai\codex-win32-x64\vendor\x86_64-pc-windows-msvc\bin\codex.exe");
	private static readonly System.Collections.Concurrent.ConcurrentDictionary<string, string?> References = new();
	private static string? Reference(string key) => References.GetOrAdd(key, ReadReference);
	private static string? ReadReference(string key)
	{
		using var stream = typeof(CodexBattleAdvisor).Assembly.GetManifestResourceStream($"Mimi.BattleTurnSkill.{key}");
		if (stream == null) return null;
		using var reader = new StreamReader(stream, Encoding.UTF8);
		return reader.ReadToEnd().Trim();
	}

	// A prompt hint only. The model still checks incoming damage and the opponent's switch.
	private static string? Opportunity(AdviceBoard board)
	{
		var front = board.Mine[0];
		var rival = board.Rival[0];
		if (!front.Active || !rival.Active || front.Hp == 0 || rival.Hp == 0 ||
			front.Species != 2378 || rival.Species != 2941 || board.AllowedSwitches.Length == 0)
			return null;
		var moves = rival.Moves().ToArray();
		bool noDrain = moves.Length == 4 && moves.All(m => m.Id == 2635 || m.Pp == 0);
		var train = board.Mine.FirstOrDefault(p => !p.Active && p.Species == 3366 && p.Hp > 0 &&
			board.AllowedSwitches.Contains(p.Index) && p.Moves().Any(m => m.Id == 3817 && m.Pp is > 0));
		string entry = train == null ? "比较可换队友。" : $"先检查换{train.Index}号恶灵总长（slot={-train.Index}）能否站稳。";
		string cost = noDrain ? "伯爵没有可删PP，防对方同步换人。" : "厄镜坠月免删。先查同速档轮尾的承伤。";
		if (moves.Any(m => m.Id == 2636 && m.Pp != 0))
		{
			var last = front.Moves().FirstOrDefault(m => m.Id == board.LastMineSkill?.Id);
			cost += "双龙命中后必闪后手非必中招，9虚弱落空既不删招也不挂虚弱。免恐会被删最近招，勿主动送出幻魅、娑罗。";
			if (last?.Name != null) cost += $"我方最近施放{last.Name}，双龙先于换宠或慢招时会追删它。";
		}
		return cost + entry + "能安全换且无急救或立即击杀时，直接撤毒后。";
	}

	internal static string Prompt(AdviceBoard board, bool strategy = false, bool envelope = false)
	{
		AdvicePet[] pets = strategy || board.Mine[0].Hp == 0 || board.Rival[0].Hp == 0
			? board.Mine.Concat(board.Rival).ToArray() : [board.Mine[0], board.Rival[0]];
		var matchupRules = new StringBuilder();
		matchupRules.AppendLine("每只宠物都附带状态免疫快照。StatusImmunityKnown=false 表示微端尚未确认，不能当成不免疫；true 且 ImmuneStatusIds='' 表示已确认没有逐项状态免疫；ImmuneAllAbnormal=true 表示全异常免疫。ImmuneStatusIds 是逗号分隔的免疫状态编号，ImmuneDebuff 与 ImmuneExpel 分别表示免负面和免驱逐。控制状态编号为 1睡眠、2麻醉、4冰冻、7混乱、8恐惧、11迷惑、13束缚。换宠后读取新上场宠物自己的免疫快照，防控持续效果则按换下清除规则处理。");
		if (board.Mine.Any(p => p.PanelSpeed != null || p.Panel != null))
			matchupRules.AppendLine("Panel 和 PanelSpeed 来自我方背包，MaxSpeedEstimate 是100级满速估值。按实际先手值相同才比速度，SpeedOrder 已计速度等级和水晶激发态加成，勿再加150。CrystalExcited 仅表示自身持有电子，血脉觉醒才加速，按(面板速度+150)×速度等级倍率计算。满速阿努要算先控和后手镰刀回补，水晶要算同先手抢杀或先开电荷。敌方可能同满速，修正未明时保留后手分支。面板已用于估伤，勿重复加算。");
		if (board.Forecast?.Intent != null)
			matchupRules.AppendLine("Forecast.Intent 按该宠连续回合首个疑似主动招推测，LastRivalSkill 可能是追加段。用当前血线、防控、PP和对方目标复核主猜，比较最危险改招和换宠。猜错会丢核心就优先选兼顾多招的解。全局计划不沿用单轮猜招。");
		if (board.Forecast?.Orpheus != null)
			matchupRules.AppendLine("我方俄尔先验本轮击杀和接下来能否用刻角起续段连续强杀，计入对方先回、减伤、反控、清强。可快速强杀就抢攻，史小韵有负强化时尤其先算刻角。难杀且值得留场才看 Forecast.Orpheus，比较猜中与错速到协奏还差几动、首次有效删回前承伤和换下损失。保命、断招和留七层收头可优先。层数表按双方留场且主动成立，流徵括号内仅限未先受伤且命中。");
		if (board.Mine[0].Species == 3366 && board.Rival[0].Species == 2378)
			matchupRules.AppendLine("硬对位：敌方蔓羽毒后仍能施加虚弱时，不再让恶灵总长留场对耗。若 AllowedSwitches 有安全替补且本轮没有必需击杀或救命动作，立即换走总长。即使命中能逼换，也不给总长对毒后算突破收益。优先检查娑儿接场，并重排其他威胁的接手。");
		if (board.Mine[0].Species == 3366 && board.Rival[0].Species == 3174 &&
			board.Mine.Any(pet => pet.Hp > 0 && pet.Species == 2378 && board.AllowedSwitches.Contains(pet.Index) &&
				pet.Moves().Any(move => move.Id == 1438 && move.Pp is > 0)))
			matchupRules.AppendLine("硬拦截：敌恶豹已站场且我方存活毒后有虚弱无力可用时，列车长不在恶豹面前空耗囚界PP。先按恶豹最快有效攻击核实毒后能否接入，能则优先换毒后拦截，留总长对其他目标。本轮必须击杀或换入不安全时才例外。");
		var rules = new StringBuilder(matchupRules.ToString());
		if (strategy) rules.AppendLine().AppendLine(Reference("strategy") ?? throw new AdviceFailure("未打包全局规则"));
		var expanded = pets.Select(pet => pet.Species).Distinct().ToArray();
		foreach (uint species in expanded)
			if (Reference(species.ToString()) is { } guide) rules.AppendLine().AppendLine(guide);
		foreach (uint species in board.Mine.Where(pet => pet.Hp > 0 && board.AllowedSwitches.Contains(pet.Index))
			.Select(pet => pet.Species).Except(expanded))
			if (Reference($"reserve-{species}") is { } reserve) rules.AppendLine().AppendLine(reserve);
		var skills = pets.OrderByDescending(pet => pet.Active).SelectMany(pet => pet.Moves()).DistinctBy(move => move.Id).ToArray();
		var forum = ForumBattleRules.Select(pets, id => Reference($"move-{id}") != null);
		if (board.Weather == 13 && board.WeatherLeft > 0 || skills.Any(move => move.Effect?.Contains("血月") == true)
			|| forum?.Values.Any(page => page.Moves.Values.Any(text => text.Contains("血月"))) == true)
			rules.AppendLine().AppendLine(Reference("weather-13"));
		var skillsById = skills.ToDictionary(move => move.Id, move =>
		{
			if (Reference($"move-{move.Id}") is { } detail) return detail;
			if (move.Id is 1952 or 1953 or 1955 && expanded.Contains(2542u))
				return $"按赛施尔专精中 {move.Id} 的分段规则结算";
			if (move.Id is 3907 or 3908 && expanded.Contains(3406u))
				return $"按迪斯佩尔专精中 {move.Id} 的分段规则结算";
			if (move.Id is >= 3817 and <= 3819 && expanded.Contains(3366u))
				return $"按恶灵总长专精中 {move.Id} 的分段规则结算";
			if (move.Id is >= 3463 and <= 3466 && expanded.Contains(3250u))
				return $"按食猴鹰专精中 {move.Id} 的分段规则结算";
			var info = Codex.SkillDesc(move.Id);
			string? description = string.IsNullOrWhiteSpace(info?.Desc) ? move.Effect : info.Desc;
			return string.Join("\n", new[] { description, info?.Desc2 }.Where(text => !string.IsNullOrWhiteSpace(text)));
		});
		var talents = board.Mine.Concat(board.Rival).Where(pet => pet.Hp > 0 && pet.TalentId != 0 && pet.TalentLevel > 0).Select(pet => pet.TalentId)
			.Distinct().ToDictionary(id => id, id => Codex.TalentDesc(id));
		// Compact future matchups in both directions. Do not turn reserve
		// pairings into immediate actions or treat unknown PP as available.
		var future = (from own in new[] { true, false }
			from actor in own ? board.Mine : board.Rival
			where actor.Hp > 0
			from target in own ? board.Rival : board.Mine
			where target.Hp > 0 && (!actor.Active || !target.Active)
			from combo in Combos.Value
			where combo.Opponent == target.Species && combo.Opponent != 0 && combo.Species == actor.Species
			let needed = combo.Moves.Select(id => actor.Moves().FirstOrDefault(m => m.Id == id)).ToArray()
			where needed.All(m => m != null && m.Pp != 0)
			select new { Side = own ? "Mine" : "Rival", Actor = actor.Index, Target = target.Index,
				Moves = needed.Select(m => new { m.Id, m.Name, m.Pp, m.EstimatedPp }) }).ToArray();
		var combos = Combos.Value.Select(combo => new
			{
				Combo = combo, Mine = combo.Matches(board.Mine[0], board.Rival[0]), Rival = combo.Matches(board.Rival[0], board.Mine[0])
			})
			.Where(match => match.Mine || match.Rival)
			.Select(match => new { Side = match.Mine && match.Rival ? "Both" : match.Mine ? "Mine" : "Rival", match.Combo.Plan }).ToArray();
		var switchLines = (from combo in Combos.Value
			where combo.Entry != null && combo.Opponent != 0
			from pet in board.Mine
			where board.AllowedSwitches.Contains(pet.Index) && combo.Matches(pet, board.Rival[0], entering: true)
			select new { Mine = pet.Index, Rival = board.Rival[0].Index, combo.Entry }).ToArray();
		// Keep future matchups visible even when neither pet is active or has a guide.
		var mirrorPairs = (from mine in board.Mine
			where mine.Hp > 0 && mine.Species != 0
			from rival in board.Rival
			where rival.Hp > 0 && rival.Species == mine.Species
			select new { mine.Species, Mine = mine.Index, Rival = rival.Index }).ToArray();
		// Keep reusable match knowledge ahead of changing HP, PP, weather and battle history.
		// Responses prompt caching is prefix based, so place the live board last.
		var context = new
		{
			// Keep the exact same large prefix for every request, then append matchup knowledge
			// and finally the turn snapshot. Small state updates now leave cacheable tokens intact.
			TurnRules = TurnSkill.Value,
			MatchupRules = rules.ToString(),
			SkillRules = skillsById, TalentRules = talents, ForumRules = forum,
			Combos = combos.Length == 0 ? null : combos,
			SwitchLines = switchLines.Length == 0 ? null : switchLines,
			MirrorPairs = mirrorPairs.Length == 0 ? null : mirrorPairs,
			FutureMatchups = future.Length == 0 ? null : future,
			MineVsRival = Matchups(board.Mine, board.Rival), RivalVsMine = Matchups(board.Rival, board.Mine),
			SwitchOpportunity = strategy ? null : Opportunity(board),
			Battle = board with { Local = null },
			DecisionAudit = BuildDecisionAudit(board)
		};
		string goal = strategy ? "本次是全局模式。只输出 plan。指出谁要留给哪只威胁、谁可先站场。若要耗招，说明断哪一槽就转场。"
			: "本次是实时模式。只输出 slot 和 reason。先看双方存活全队、后续对位和关键PP，再比较直接换人和多留一轮。能安全转场且留场无额外收益就立即换，slot 为负的原阵位。出招前复核追删目标和闪避。SwitchOpportunity 仅供复核。";
		string instructions = $"使用随附的 ${SkillName}，无需读取本机文件。\n{goal}\n优先用 DecisionAudit 中已筛选的候选比较资源和后续分支。伤害、先手、PP、防控和入场风险使用现成估算，不重新计算。候选表只作评估输入，若发现表外合法动作能避免明确败局，可说明原因后选择。\n对位表按面板技能属性计算，实际结算先应用 SkillRules 中的条件效果。";
		if (envelope)
			return JsonSerializer.Serialize(new { version = 1, role = strategy ? "strategy" : "turn", reasoningEffort = ReasoningEffort(strategy),
				instructions, context, schema = JsonSerializer.Deserialize<JsonElement>(OutputSchema(board, strategy)) }, Options);
		return instructions + "\nReusable matchup knowledge and rules:\n" + JsonSerializer.Serialize(context, Options);

		object Matchups(AdvicePet[] team, AdvicePet[] opponents) => team.SelectMany(pet => pet.Moves()
			.Where(move => move.Element > 0 && move.DamageType is 1 or 2).Select(move => move.Element!.Value).Distinct()
			.Select(element => new
			{
				Pet = pet.Index, Element = element, Name = AttrChart.Name(element),
				Against = opponents.Select(target => target.Element == 0 ? 0 : target.Element is > 0
					? (int?)BattleMatchup.Relation(element, target.Element, target.SecondaryElement, board.Weather,
						pet.TalentId == 118 && pet.TalentLevel > 0) : null)
			}));
	}

	internal static BattleAdvice? Parse(string output, int[] allowed)
	{
		if (output.Length is 0 or > 1024) return null;
		try
		{
			using var json = JsonDocument.Parse(output);
			var root = json.RootElement;
			if (root.ValueKind != JsonValueKind.Object || root.EnumerateObject().Count() != 2 ||
				!root.TryGetProperty("slot", out var slot) || slot.ValueKind != JsonValueKind.Number ||
				!slot.TryGetInt32(out int position) || !allowed.Contains(position) ||
				!root.TryGetProperty("reason", out var reason) || reason.ValueKind != JsonValueKind.String) return null;
			string text = reason.GetString()!.Trim();
			if (!ValidText(text, 24)) return null;
			return new BattleAdvice(position, text, true);
		}
		catch (JsonException) { return null; }
	}

	private static bool ValidText(string value, int limit) => value.Length > 0 && value.Length <= limit &&
		value.All(character => char.IsLetterOrDigit(character) || "，。、：；%％＋+-→≤≥（）·！？,.:; /".Contains(character));

	internal static string? ParsePlan(string output)
	{
		if (output.Length is 0 or > 1024) return null;
		try
		{
			using var json = JsonDocument.Parse(output);
			var root = json.RootElement;
			if (root.ValueKind != JsonValueKind.Object || root.EnumerateObject().Count() != 1 ||
				!root.TryGetProperty("plan", out var plan) || plan.ValueKind != JsonValueKind.String) return null;
			string value = plan.GetString()!.Trim();
			return ValidText(value, 120) ? value : null;
		}
		catch (JsonException) { return null; }
	}

	private static object BuildDecisionAudit(AdviceBoard board)
	{
		var own = board.Mine[0];
		var rival = board.Rival[0];
		var forecast = board.Forecast;
		var shortlist = new List<int>(4);
		void Add(int? action)
		{
			if (action is int value && board.Allows(value) &&
				(value > 0 ? MoveAt(own, value) != null : board.Mine.Any(pet => pet.Index == -value)) &&
				!shortlist.Contains(value) && shortlist.Count < 4)
				shortlist.Add(value);
		}
		Add(forecast?.Finisher?.Slot);
		Add(forecast?.SafeRecovery > 0 ? forecast.SafeRecovery : null);
		Add(forecast?.Switch?.Slot);
		foreach (int slot in board.AllowedSlots.OrderByDescending(slot => MoveAt(own, slot)?.Power ?? 0)) Add(slot);
		foreach (int index in board.AllowedSwitches) Add(-index);

		string Damage(AdviceMove move)
		{
			if (string.IsNullOrWhiteSpace(forecast?.Outgoing) || string.IsNullOrWhiteSpace(move.Name)) return "未估算";
			return forecast.Outgoing.Split('；').FirstOrDefault(line => line.StartsWith(move.Name + "(", StringComparison.Ordinal)) ?? "未估算";
		}
		var candidates = shortlist.Select(action =>
		{
			if (action > 0)
			{
				var move = MoveAt(own, action)!;
				return new DecisionCandidateAudit(action, "skill", move.Name, move.Pp, move.Speed,
					null, Damage(move), forecast?.Finisher?.Slot == action, move.Effect,
					null, null, null, null, null, null, null, forecast?.ControlRisk);
			}
			var target = board.Mine.First(pet => pet.Index == -action);
			string entries = string.Join("; ", target.Moves().Where(move => move.Pp is > 0)
				.Select(move => $"{move.Name} PP{move.Pp} {move.Speed}速").Take(3));
			return new DecisionCandidateAudit(action, "switch", target.SpeciesName, null, 8, null, null, false, null,
				target.Index, target.SpeciesName, target.Hp, target.MaxHp, target.Guards, own.Guards, entries, forecast?.SwitchRisk);
		}).ToArray();
		var likely = forecast?.Intent?.Likely is uint likelyId
			? rival.Moves().FirstOrDefault(move => move.Id == likelyId) : null;
		string Order(int? ownSpeed)
		{
			if (ownSpeed is not int || likely?.Speed is not int rivalSpeed) return "先后未知";
			if (ownSpeed != rivalSpeed) return ownSpeed > rivalSpeed ? "我方技能档先" : "对手技能档先";
			return forecast?.SpeedOrder ?? "同档速度未确认";
		}
		candidates = candidates.Select(candidate => candidate.Kind == "skill"
			? candidate with { OrderVsLikelyReply = Order(candidate.Speed) }
			: candidate with { OrderVsLikelyReply = Order(8) }).ToArray();
		return new
		{
			Rule = "候选已由本地规则筛选。每个候选使用同一字段接口。DamageAfterFixedAndMitigation 是当前公式能核实的结算估伤，含固伤、已知目标减伤和限伤，行尾含命中估计；未知保持未知。SkillEffect 给出技能原始效果，仍需按当前状态核对触发与结算。比较候选对整局胜率的差异，不要重算已给出的伤害。只有 GuaranteedFinisher=true 才能称为确定击杀；否则不得写秒杀或稳杀。换宠需计算 CurrentProtectionLost、入场宠技能与 PP、Risk。",
			Current = new { OwnHp = own.Hp, OwnMaxHp = own.MaxHp, OwnShield = own.Shield, OwnGuards = own.Guards,
				RivalHp = rival.Hp, RivalMaxHp = rival.MaxHp, RivalShield = rival.Shield, RivalGuards = rival.Guards,
				RivalEffectiveHp = rival.Hp + rival.Shield, GuaranteedFinisherSlot = forecast?.Finisher?.Slot,
				RivalLikely = likely == null ? null : new { likely.Name, likely.Pp, likely.Speed },
				Intent = forecast?.Intent?.Recent, IntentBasis = forecast?.Intent?.Basis },
			Candidates = candidates,
			SharedRisks = new { forecast?.Incoming, forecast?.Race, forecast?.ControlRisk,
				forecast?.Survival, forecast?.SpeedOrder, forecast?.NextTurn }
		};

		static AdviceMove? MoveAt(AdvicePet pet, int slot) => slot switch
		{
			1 => pet.Slot1, 2 => pet.Slot2, 3 => pet.Slot3, 4 => pet.Slot4, _ => null
		};
	}

	private static int[] Actions(AdviceBoard board) =>
		board.AllowedSlots.Concat(board.AllowedSwitches.Select(index => -index)).ToArray();

	private static string OutputSchema(AdviceBoard board, bool strategy) => strategy ? PlanSchema :
		Schema.Replace("[1,2,3,4]", JsonSerializer.Serialize(Actions(board)));

	internal static async Task<BattleAdvice?> DecideAsync(AdviceBoard board, CancellationToken token, AdviceTerminal? terminal = null)
	{
		string output = await RequestAsync(board, false, terminal, token).ConfigureAwait(false);
		return Parse(output, Actions(board));
	}

	internal static async Task<string?> PlanAsync(AdviceBoard board, CancellationToken token, AdviceTerminal? terminal = null)
	{
		string output = await RequestAsync(board with { OpeningPlan = null }, true, terminal, token).ConfigureAwait(false);
		return ParsePlan(output);
	}

	// A cancelled caller can stop waiting before its terminal has finished exiting.
	// Keep the two process lifetimes independent, even when the UI replaces a session.
	private static readonly SemaphoreSlim TurnProcess = new(1, 1);
	private static readonly SemaphoreSlim StrategyProcess = new(1, 1);

	private static async Task<string> RequestAsync(AdviceBoard board, bool strategy, AdviceTerminal? terminal, CancellationToken token)
	{
		var lane = strategy ? StrategyProcess : TurnProcess;
		await lane.WaitAsync(token).ConfigureAwait(false);
		try { return await RunProcessAsync(board, strategy, terminal, token).ConfigureAwait(false); }
		finally { lane.Release(); }
	}

	private static async Task<string> RunProcessAsync(AdviceBoard board, bool strategy, AdviceTerminal? terminal, CancellationToken token)
	{
		token.ThrowIfCancellationRequested();
		string prompt = Prompt(board, strategy, terminal?.Format == "json");
		if (terminal != null) return await terminal.RunAsync(prompt, ReasoningEffort(strategy), token).ConfigureAwait(false);
		if (!File.Exists(Executable)) throw new AdviceFailure("未找到 Codex CLI");
		var directory = Directory.CreateTempSubdirectory("MimiAdvice-");
		string schemaPath = Path.Combine(directory.FullName, "answer.json");
		try
		{
			string schema = OutputSchema(board, strategy);
			await File.WriteAllTextAsync(schemaPath, schema, token).ConfigureAwait(false);
			var start = new ProcessStartInfo(Executable)
			{
				WorkingDirectory = directory.FullName, UseShellExecute = false, CreateNoWindow = true,
				RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
				StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = Encoding.UTF8
			};
			foreach (string argument in new[] { "exec", "--skip-git-repo-check", "--sandbox", "read-only", "--ephemeral",
				"--json", "-c", "mcp_servers={}", "--disable", "shell_tool", "--disable", "unified_exec", "--disable", "apps",
				"--disable", "plugins", "--disable", "hooks", "--disable", "multi_agent", "--enable", "skip_host_skill_discovery",
				"-c", "web_search=\"disabled\"", "-c", $"model_reasoning_effort=\"{ReasoningEffort(strategy)}\"", "--color", "never", "--output-schema", schemaPath, "-" })
				start.ArgumentList.Add(argument);
			token.ThrowIfCancellationRequested();
			using var process = Process.Start(start) ?? throw new InvalidOperationException();
			using var stop = AdviceTerminal.StopOnCancellation(process, token);
			try
			{
				_ = process.StandardError.BaseStream.CopyToAsync(Stream.Null, token);
				await process.StandardInput.WriteAsync(prompt.AsMemory(), token).ConfigureAwait(false);
				process.StandardInput.Close();
				string? answer = null;
				var elapsed = Stopwatch.StartNew();
				while (await process.StandardOutput.ReadLineAsync(token).ConfigureAwait(false) is string line)
				{
					var candidate = ReadEvent(line);
					if (candidate != null && (strategy ? ParsePlan(candidate) != null : Parse(candidate, Actions(board)) != null))
						answer = candidate;
					if (TryReadUsage(line, elapsed.Elapsed.TotalSeconds, out var usage))
					{
						ObserveUsage(usage);
						if (answer != null) return answer;
					}
				}
				if (answer != null) return answer;
				throw new AdviceFailure("进程未返回可用结果，请检查本机模型配置");
			}
			finally { await AdviceTerminal.StopAsync(process).ConfigureAwait(false); }
		}
		finally
		{
			try { File.Delete(schemaPath); directory.Delete(); }
			catch (IOException) { }
		}
	}

	internal static string? ReadEvent(string line)
	{
		if (line.Length is 0 or > 32768) return null;
		try
		{
			using var json = JsonDocument.Parse(line);
			var root = json.RootElement;
			if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("type", out var type)) return null;
			if (type.ValueEquals("turn.failed")) throw new AdviceFailure("请求失败，请检查当前模型服务或额度");
			if (type.ValueEquals("turn.completed")) return null;
			if (!type.ValueEquals("item.completed") || !root.TryGetProperty("item", out var item) ||
				!item.TryGetProperty("type", out var kind) || !kind.ValueEquals("agent_message") ||
				!item.TryGetProperty("text", out var text) || text.ValueKind != JsonValueKind.String) return null;
			return text.GetString();
		}
		catch (JsonException) { return null; }
	}

	internal static bool TryReadUsage(string line, double elapsedSeconds, out Usage usage)
	{
		usage = default;
		try
		{
			using var json = JsonDocument.Parse(line);
			var root = json.RootElement;
			if (!root.TryGetProperty("type", out var type) || !type.ValueEquals("turn.completed") ||
				!root.TryGetProperty("usage", out var data) || data.ValueKind != JsonValueKind.Object) return false;
			long Read(string name) => data.TryGetProperty(name, out var value) && value.TryGetInt64(out long count) ? count : 0;
			long ReadNested(string parent, string name) => data.TryGetProperty(parent, out var detail) &&
				detail.ValueKind == JsonValueKind.Object && detail.TryGetProperty(name, out var value) &&
				value.TryGetInt64(out long count) ? count : 0;
			long input = Read("input_tokens");
			if (input <= 0) return false;
			usage = new(input, Math.Max(Read("cached_input_tokens"), ReadNested("input_tokens_details", "cached_tokens")),
				Read("output_tokens"), Math.Max(Read("reasoning_output_tokens"),
					ReadNested("output_tokens_details", "reasoning_tokens")), elapsedSeconds);
			return true;
		}
		catch (JsonException) { return false; }
	}

	private static void ObserveUsage(Usage usage)
	{
		try
		{
			ExceptionDiagnostics.neggxWHy6IB("battle_ai_usage", ExceptionDiagnostics.SFPgxqJyY4E(
				("inputTokens", usage.InputTokens), ("cachedInputTokens", usage.CachedInputTokens),
				("outputTokens", usage.OutputTokens), ("reasoningOutputTokens", usage.ReasoningOutputTokens),
				("cachePercent", Math.Round(usage.CachePercent, 1)),
				("elapsedMs", (long)Math.Round(usage.ElapsedSeconds * 1000))));
		}
		catch (Exception) { }
	}
}
