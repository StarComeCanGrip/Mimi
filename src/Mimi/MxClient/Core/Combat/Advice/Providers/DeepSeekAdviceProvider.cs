using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using MxClient.Core.Diagnostics;

namespace MxClient.Core.Combat;

internal sealed class DeepSeekAdviceProvider(string apiKey, string baseUrl, string turnModel, string strategyModel,
	string turnModelLabel)
{
	private const string BaseUrl = "https://api.deepseek.com";
	private static readonly HttpClient Client = new() { Timeout = Timeout.InfiniteTimeSpan };
	internal string TurnModel => turnModel;
	internal string TurnModelLabel => turnModelLabel;
	internal string StrategyModel => strategyModel;

	internal static DeepSeekAdviceProvider? LoadConfigured()
	{
		string? key;
		try
		{
			key = DeepSeekApiKeyStore.Load();
		}
		catch (Exception error) when (error is CryptographicException or IOException or UnauthorizedAccessException)
		{
			throw new AdviceFailure("无法读取本机加密保存的 DeepSeek key，请重新填写");
		}
		if (string.IsNullOrWhiteSpace(key)) return null;
		const string model = "deepseek-v4-flash";
		return new DeepSeekAdviceProvider(key, BaseUrl, model, model, model + " [1M/fast]");
	}

	internal async Task<BattleAdvice?> DecideAsync(AdviceBoard board, CancellationToken token)
	{
		int[] safeSlots = board.AllowedSlots.Where(slot => board.StillLegal(board, slot)).ToArray();
		int[] safeSwitches = board.AllowedSwitches.Where(index => board.StillLegal(board, -index)).ToArray();
		var safeBoard = board with { AllowedSlots = safeSlots, AllowedSwitches = safeSwitches };
		int[] allowed = safeSlots.Concat(safeSwitches.Select(index => -index)).ToArray();
        if (allowed.Length == 0) throw new AdviceFailure("No action passed safety validation");
		string prompt = CodexBattleAdvisor.Prompt(safeBoard);
		string schema = "{\"type\":\"object\",\"properties\":{\"slot\":{\"type\":\"integer\",\"enum\":" +
			JsonSerializer.Serialize(allowed) + "},\"reason\":{\"type\":\"string\"}},\"required\":[\"slot\",\"reason\"]}";
		bool deepReasoning = RequiresDeepReasoning(safeBoard);
		string output = await RequestAsync(prompt, turnModel, schema, token, deepReasoning).ConfigureAwait(false);
		if (ParseTurn(output, allowed) is { } answer) return answer;
		string repair = prompt + "\n\nOutput correction. Return only a JSON object with exactly the keys slot and reason. " +
			"slot must be one of these integers: [" + string.Join(',', allowed) + "]. reason must be short Chinese text.";
		output = await RequestAsync(repair, turnModel, schema, token, deepReasoning).ConfigureAwait(false);
		return ParseTurn(output, allowed) ?? throw new AdviceFailure("DeepSeek 两次都未返回允许的合法招式");
	}

	internal async Task<string?> PlanAsync(AdviceBoard board, CancellationToken token)
	{
		string schema = "{\"type\":\"object\",\"properties\":{\"plan\":{\"type\":\"string\"}},\"required\":[\"plan\"]}";
		string prompt = CodexBattleAdvisor.Prompt(board with { OpeningPlan = null }, strategy: true);
		string output = await RequestAsync(prompt, strategyModel, schema, token).ConfigureAwait(false);
		string? plan = ParsePlan(output);
		if (plan != null) return plan;
		output = await RequestAsync(prompt + "\n\nOutput correction. Return exactly one JSON object with a single string key named plan.",
			strategyModel, schema, token).ConfigureAwait(false);
		return ParsePlan(output);
	}

	private async Task<string> RequestAsync(string prompt, string model, string schema, CancellationToken token,
		bool deepReasoning = false)
	{
		token.ThrowIfCancellationRequested();
		var timer = Stopwatch.StartNew();
		string system = "按随附规则和当前实况选整局胜率最高的路线。先核实快照，不能把满血说成重伤、把0 PP说成保护已消失，或遗漏防控余回合。" +
			"比较本轮及后两轮，纳入连续出招、改招、换宠和回补，计算关键PP与宠物存活。面对高威胁重复招，比较同速反制、先手断招、减伤后重复受击和直接换位。" +
			"先核对双方全队实带技能、PP、血盾、状态、发育和血脉，给后排威胁分配接手。硬对位：恶灵总长3366不要主动站到仍能挂中虚弱的蔓羽毒后2378面前。对手恶豹3174站场且我方毒后能安全挂虚弱时，优先让毒后截豹。" +
			"先比较直接换人。面对辅助，能安全换且留场一轮无必要收益就立即换，保留关键拦截手。逐轮复核选招是否让出可兑现的攻击、控制或转场窗口。" +
			"先比先手值再比速度，依序算控制、命中、闪避、伤害、治疗和PP。追删最近招要区分新旧槽，未中不计依赖命中的效果。不得虚构动作或事实。只返回符合以下 schema 的 JSON 对象。" + schema;
		var body = JsonSerializer.Serialize(new
		{
			model,
			// DeepSeek 的 max_tokens 包含 reasoning 和最终 JSON。关键回合才开启长思考。
			max_tokens = deepReasoning ? 16384 : 2048,
			thinking = new { type = deepReasoning ? "enabled" : "disabled" },
			response_format = new { type = "json_object" },
			messages = new[]
			{
				new { role = "system", content = system },
				new { role = "user", content = prompt }
			}
		});
		using var request = new HttpRequestMessage(HttpMethod.Post, baseUrl + "/chat/completions");
		request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
		request.Content = new StringContent(body, Encoding.UTF8, "application/json");
		using var response = await Client.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, token).ConfigureAwait(false);
		string responseText = await response.Content.ReadAsStringAsync(token).ConfigureAwait(false);
		if (!response.IsSuccessStatusCode)
			throw new AdviceFailure($"DeepSeek HTTP {(int)response.StatusCode}");
		using var json = JsonDocument.Parse(responseText);
		var root = json.RootElement;
		JsonElement message = default, content = default;
		bool hasMessage = root.TryGetProperty("choices", out var choices) && choices.ValueKind == JsonValueKind.Array &&
			choices.GetArrayLength() > 0 && choices[0].TryGetProperty("message", out message);
		bool hasContent = hasMessage && message.TryGetProperty("content", out content) &&
			content.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(content.GetString());
		if (!hasContent)
		{
			string finish = choices.ValueKind == JsonValueKind.Array && choices.GetArrayLength() > 0 &&
				choices[0].TryGetProperty("finish_reason", out var finishReason) ? finishReason.ToString() : "unknown";
			bool hasReasoning = hasMessage && message.TryGetProperty("reasoning_content", out _);
			throw new AdviceFailure($"DeepSeek 返回格式不完整（finish_reason={finish}, reasoning_content={hasReasoning}）");
		}
		string answer = content.GetString()!.Trim();
		if (answer.Length > 2048) throw new AdviceFailure("DeepSeek 返回内容过长");
		ObserveUsage(root, timer.Elapsed.TotalSeconds);
		return answer;
	}

	private static bool RequiresDeepReasoning(AdviceBoard board) =>
		board.Forecast is { } forecast && (forecast.InDanger || forecast.Finisher != null ||
			board.Mine[0].Species == board.Rival[0].Species || forecast.LethalBeforeMove > 0);

	private static BattleAdvice? ParseTurn(string output, int[] allowed)
	{
		if (CodexBattleAdvisor.Parse(output, allowed) is { } exact) return exact;
		string json = JsonObjectSlice(output);
		if (json.Length == 0) return null;
		try
		{
			using var document = JsonDocument.Parse(json);
			var root = document.RootElement;
			if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty("slot", out var slot) ||
				!slot.TryGetInt32(out int value) || !allowed.Contains(value)) return null;
			string reason = root.TryGetProperty("reason", out var item) && item.ValueKind == JsonValueKind.String
				? item.GetString()?.Trim() ?? "" : "";
			if (string.IsNullOrWhiteSpace(reason) || reason.Length > 24 ||
				!reason.All(character => char.IsLetterOrDigit(character) || "锛屻€傘€侊細锛?锛咃紜+-鈫掆墹鈮ワ紙锛壜凤紒锛?.:; /".Contains(character)))
				reason = "按局面优先级执行";
			return new BattleAdvice(value, reason, true);
		}
		catch (JsonException) { return null; }
	}

	private static string? ParsePlan(string output)
	{
		string json = JsonObjectSlice(output);
		return json.Length == 0 ? null : CodexBattleAdvisor.ParsePlan(json);
	}

	private static string JsonObjectSlice(string output)
	{
		string text = output.Trim();
		if (text.StartsWith("```", StringComparison.Ordinal))
		{
			int newline = text.IndexOf('\n');
			if (newline >= 0) text = text[(newline + 1)..];
			if (text.EndsWith("```", StringComparison.Ordinal)) text = text[..^3].Trim();
		}
		int start = text.IndexOf('{');
		int end = text.LastIndexOf('}');
		return start >= 0 && end > start ? text[start..(end + 1)] : "";
	}

	private static void ObserveUsage(JsonElement root, double elapsedSeconds)
	{
		if (!root.TryGetProperty("usage", out var usage) || usage.ValueKind != JsonValueKind.Object) return;
		long Read(string name) => usage.TryGetProperty(name, out var value) && value.TryGetInt64(out long count) ? count : 0;
		long ReadNested(string parent, string name) => usage.TryGetProperty(parent, out var details) && details.ValueKind == JsonValueKind.Object &&
			details.TryGetProperty(name, out var value) && value.TryGetInt64(out long count) ? count : 0;
		long input = Read("prompt_tokens");
		if (input <= 0) return;
		long cached = Math.Max(Read("prompt_cache_hit_tokens"), ReadNested("prompt_tokens_details", "cached_tokens"));
		try
		{
			ExceptionDiagnostics.neggxWHy6IB("battle_ai_usage", ExceptionDiagnostics.SFPgxqJyY4E(
				("provider", "DeepSeek"), ("inputTokens", input), ("cachedInputTokens", cached),
				("outputTokens", Read("completion_tokens")),
				("elapsedMs", (long)Math.Round(elapsedSeconds * 1000))));
		}
		catch (Exception) { }
	}

}
