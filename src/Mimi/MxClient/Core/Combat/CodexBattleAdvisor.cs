using System;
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
	internal readonly record struct Usage(long InputTokens, long CachedInputTokens, long OutputTokens,
		long ReasoningOutputTokens, double ElapsedSeconds)
	{
		internal double CachePercent => InputTokens <= 0 ? 0 : 100d * CachedInputTokens / InputTokens;
	}

	internal const string SkillName = "mimi-battle-turn";
	// Real-time turns need a short response window. Keep strategic planning lighter
	// because it can run alongside the turn request during battle previews.
	internal const string TurnReasoningEffort = "medium";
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

	internal static string Prompt(AdviceBoard board, bool strategy = false, bool envelope = false)
	{
		AdvicePet[] pets = strategy || board.Mine[0].Hp == 0 || board.Rival[0].Hp == 0
			? board.Mine.Concat(board.Rival).ToArray() : [board.Mine[0], board.Rival[0]];
		var matchupRules = new StringBuilder();
		if (board.Mine.Any(p => p.PanelSpeed != null || p.Panel != null))
			matchupRules.AppendLine("Panel 和 PanelSpeed 来自我方背包，MaxSpeedEstimate 是100级满速估值。按实际先手值相同才比速度，SpeedOrder 已计速度等级和水晶激发态加成，勿再加150。CrystalExcited 仅表示自身持有电子，血脉觉醒才加速，按(面板速度+150)×速度等级倍率计算。满速阿努要算先控和后手镰刀回补，水晶要算同先手抢杀或先开电荷。敌方可能同满速，修正未明时保留后手分支。面板已用于估伤，勿重复加算。");
		if (board.Forecast?.Intent != null)
			matchupRules.AppendLine("Forecast.Intent 按该宠连续回合首个疑似主动招推测，LastRivalSkill 可能是追加段。用当前血线、防控、PP和对方目标复核主猜，比较最危险改招和换宠。猜错会丢核心就优先选兼顾多招的解。全局计划不沿用单轮猜招。");
		if (board.Forecast?.Orpheus != null)
			matchupRules.AppendLine("我方俄尔先验本轮击杀和接下来能否用刻角起续段连续强杀，计入对方先回、减伤、反控、清强。可快速强杀就抢攻，史小韵有负强化时尤其先算刻角。难杀且值得留场才看 Forecast.Orpheus，比较猜中与错速到协奏还差几动、首次有效删回前承伤和换下损失。保命、断招和留七层收头可优先。层数表按双方留场且主动成立，流徵括号内仅限未先受伤且命中。");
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
		var talents = pets.Where(pet => pet.TalentId != 0 && pet.TalentLevel > 0).Select(pet => pet.TalentId)
			.Distinct().ToDictionary(id => id, id => Codex.TalentDesc(id));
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
			MineVsRival = Matchups(board.Mine, board.Rival), RivalVsMine = Matchups(board.Rival, board.Mine),
			Battle = board with { Local = null }
		};
		string goal = strategy ? "本次是全局模式。只输出 plan。"
			: "本次是实时模式。只输出 slot 和 reason。场下未展开的技能与血脉不等于没有，换入后按新对位复核。";
		string instructions = $"使用随附的 ${SkillName}，无需读取本机文件。\n{goal}\n对位表按面板技能属性计算，实际结算先应用 SkillRules 中的条件效果。";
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
