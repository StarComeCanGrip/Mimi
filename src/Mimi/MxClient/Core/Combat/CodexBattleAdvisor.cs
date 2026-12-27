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

namespace MxClient.Core.Combat;

internal sealed class AdviceFailure(string message) : Exception(message);

internal static class CodexBattleAdvisor
{
	internal const string SkillName = "mimi-battle-turn";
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
	private const string OpeningSchema = """
		{"type":"object","properties":{"slot":{"type":"integer","enum":[1,2,3,4]},"reason":{"type":"string"},"plan":{"type":"string"}},"required":["slot","reason","plan"],"additionalProperties":false}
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
	private static string? Reference(string key)
	{
		using var stream = typeof(CodexBattleAdvisor).Assembly.GetManifestResourceStream($"Mimi.BattleTurnSkill.{key}");
		if (stream == null) return null;
		using var reader = new StreamReader(stream, Encoding.UTF8);
		return reader.ReadToEnd().Trim();
	}

	internal static string Prompt(AdviceBoard board)
	{
		AdvicePet[] pets = board.OpeningPlan == null || board.Mine[0].Hp == 0 || board.Rival[0].Hp == 0
			? board.Mine.Concat(board.Rival).ToArray() : [board.Mine[0], board.Rival[0]];
		var rules = new StringBuilder(TurnSkill.Value);
		var expanded = pets.Select(pet => pet.Species).Distinct().ToArray();
		foreach (uint species in expanded)
			if (Reference(species.ToString()) is { } guide) rules.AppendLine().AppendLine(guide);
		foreach (uint species in board.Mine.Where(pet => pet.Hp > 0 && board.AllowedSwitches.Contains(pet.Index))
			.Select(pet => pet.Species).Except(expanded))
			if (Reference($"reserve-{species}") is { } reserve) rules.AppendLine().AppendLine(reserve);
		var skills = pets.OrderByDescending(pet => pet.Active).SelectMany(pet => pet.Moves()).DistinctBy(move => move.Id).ToArray();
		if (board.Weather == 13 && board.WeatherLeft > 0 || skills.Any(move => move.Effect?.Contains("血月") == true))
			rules.AppendLine().AppendLine(Reference("weather-13"));
		var skillsById = skills.ToDictionary(move => move.Id, move =>
		{
			if (Reference($"move-{move.Id}") is { } detail) return detail;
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
		var context = new
		{
			Battle = board with { Local = null }, SkillRules = skillsById, TalentRules = talents,
			Combos = combos.Length == 0 ? null : combos,
			SwitchLines = switchLines.Length == 0 ? null : switchLines,
			MineVsRival = Matchups(board.Mine, board.Rival), RivalVsMine = Matchups(board.Rival, board.Mine)
		};
		string goal = board.OpeningPlan == null
		? "另给plan，用不超过36字中文写本局目标、后续衔接及遇到什么情况改招，未知信息要用条件句。"
			: "OpeningPlan仅为早先策略，以当前局面为准。场下未展开的技能与血脉不等于没有，换入后按新对位复核。";
		return $"使用随附的 ${SkillName}，无需读取本机文件。\n{rules}\n{goal}\n对位表按面板技能属性计算，实际结算先应用 SkillRules 中的条件效果。\n" + JsonSerializer.Serialize(context, Options);

		object Matchups(AdvicePet[] team, AdvicePet[] opponents) => team.SelectMany(pet => pet.Moves()
			.Where(move => move.Element > 0 && move.DamageType is 1 or 2).Select(move => move.Element!.Value).Distinct()
			.Select(element => new
			{
				Pet = pet.Index, Element = element, Name = AttrChart.Name(element),
				Against = opponents.Select(target => target.Element is > 0
					? (int?)BattleMatchup.Relation(element, target.Element, target.SecondaryElement, board.Weather,
						pet.TalentId == 118 && pet.TalentLevel > 0) : null)
			}));
	}

	internal static BattleAdvice? Parse(string output, int[] allowed, bool opening = false)
	{
		if (output.Length is 0 or > 1024) return null;
		try
		{
			using var json = JsonDocument.Parse(output);
			var root = json.RootElement;
			if (root.ValueKind != JsonValueKind.Object || root.EnumerateObject().Count() != (opening ? 3 : 2) ||
				!root.TryGetProperty("slot", out var slot) || slot.ValueKind != JsonValueKind.Number ||
				!slot.TryGetInt32(out int position) || !allowed.Contains(position) ||
				!root.TryGetProperty("reason", out var reason) || reason.ValueKind != JsonValueKind.String) return null;
			string text = reason.GetString()!.Trim();
			if (!ValidText(text, 24)) return null;
			string? plan = null;
			if (opening && root.TryGetProperty("plan", out var strategy) && strategy.ValueKind == JsonValueKind.String)
			{
				plan = strategy.GetString()!.Trim();
				if (!ValidText(plan, 72)) return null;
			}
			else if (opening) return null;
			return new BattleAdvice(position, text, true, plan);
		}
		catch (JsonException) { return null; }
	}

	private static bool ValidText(string value, int limit) => value.Length > 0 && value.Length <= limit &&
		value.All(character => char.IsLetterOrDigit(character) || "，。、：；%％＋+-→≤≥（）·！？,.:; /".Contains(character));

	internal static async Task<BattleAdvice?> DecideAsync(AdviceBoard board, CancellationToken token)
	{
		if (!File.Exists(Executable)) return null;
		var directory = Directory.CreateTempSubdirectory("MimiAdvice-");
		string schemaPath = Path.Combine(directory.FullName, "answer.json");
		try
		{
			bool opening = board.OpeningPlan == null;
			var actions = board.AllowedSlots.Concat(board.AllowedSwitches.Select(index => -index)).ToArray();
			var schema = (opening ? OpeningSchema : Schema).Replace("[1,2,3,4]", JsonSerializer.Serialize(actions));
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
				"-c", "web_search=\"disabled\"", "-c", "model_reasoning_effort=\"low\"", "--color", "never", "--output-schema", schemaPath, "-" })
				start.ArgumentList.Add(argument);
			token.ThrowIfCancellationRequested();
			using var process = Process.Start(start) ?? throw new InvalidOperationException();
			try
			{
				_ = process.StandardError.BaseStream.CopyToAsync(Stream.Null, token);
				await process.StandardInput.WriteAsync(Prompt(board).AsMemory(), token).ConfigureAwait(false);
				process.StandardInput.Close();
				while (await process.StandardOutput.ReadLineAsync(token).ConfigureAwait(false) is string line)
				{
					var answer = ReadEvent(line, actions, opening);
					if (answer != null) return answer;
				}
				throw new AdviceFailure("进程未返回可用结果，请检查本机模型配置");
			}
			finally
			{
				if (!process.HasExited)
				{
					try { process.Kill(entireProcessTree: true); }
					catch (InvalidOperationException) { }
				}
			}
		}
		finally
		{
			try { File.Delete(schemaPath); directory.Delete(); }
			catch (IOException) { }
		}
	}

	internal static BattleAdvice? ReadEvent(string line, int[] actions, bool opening)
	{
		if (line.Length is 0 or > 32768) return null;
		try
		{
			using var json = JsonDocument.Parse(line);
			var root = json.RootElement;
			if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("type", out var type)) return null;
			if (type.ValueEquals("turn.failed")) throw new AdviceFailure("请求失败，请检查当前模型服务或额度");
			if (type.ValueEquals("turn.completed")) throw new AdviceFailure("回复格式或选项不符合当前局面");
			if (!type.ValueEquals("item.completed") || !root.TryGetProperty("item", out var item) ||
				!item.TryGetProperty("type", out var kind) || !kind.ValueEquals("agent_message") ||
				!item.TryGetProperty("text", out var text) || text.ValueKind != JsonValueKind.String) return null;
			return Parse(text.GetString()!, actions, opening);
		}
		catch (JsonException) { return null; }
	}
}
