using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;

namespace MxClient.Core.Combat;

internal sealed record AdviceTerminal(string File, string[]? Args = null, string Format = "json")
{
	internal void Validate()
	{
		if (string.IsNullOrWhiteSpace(File) || !Path.IsPathFullyQualified(File) ||
			!File.EndsWith(".exe", StringComparison.OrdinalIgnoreCase) || !System.IO.File.Exists(File) ||
			Format is not ("json" or "prompt") || Args?.Any(a => a == null || a.Contains('\0')) == true)
			throw new AdviceFailure("终端需指定有效的 .exe 绝对路径、字符串参数和 json 或 prompt 格式。");
	}

	internal async Task<string> RunAsync(string input, string effort, CancellationToken token)
	{
		var start = new ProcessStartInfo(File)
		{
			WorkingDirectory = Path.GetDirectoryName(File)!, UseShellExecute = false, CreateNoWindow = true,
			RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true,
			StandardInputEncoding = new UTF8Encoding(false), StandardOutputEncoding = Encoding.UTF8
		};
		foreach (string arg in Args ?? []) start.ArgumentList.Add(arg);
		start.Environment["MIMI_REASONING_EFFORT"] = effort;
		token.ThrowIfCancellationRequested();
		using var process = Process.Start(start) ?? throw new AdviceFailure("终端启动失败");
		using var stop = StopOnCancellation(process, token);
		try
		{
			_ = process.StandardError.BaseStream.CopyToAsync(Stream.Null, token);
			var output = ReadAnswer(process.StandardOutput, token);
			await process.StandardInput.WriteAsync(input.AsMemory(), token).ConfigureAwait(false);
			process.StandardInput.Close();
			string answer = await output.ConfigureAwait(false);
			await process.WaitForExitAsync(token).ConfigureAwait(false);
			if (process.ExitCode != 0) throw new AdviceFailure($"终端退出码 {process.ExitCode}");
			return answer;
		}
		finally { await StopAsync(process).ConfigureAwait(false); }
	}

	private static async Task<string> ReadAnswer(StreamReader reader, CancellationToken token)
	{
		var buffer = new char[1025];
		int length = await reader.ReadBlockAsync(buffer.AsMemory(), token).ConfigureAwait(false);
		if (length == buffer.Length) throw new AdviceFailure("终端输出过长");
		return new string(buffer, 0, length).Trim();
	}

	internal static CancellationTokenRegistration StopOnCancellation(Process process, CancellationToken token) =>
		token.Register(() => ThreadPool.QueueUserWorkItem(_ => Kill(process)));

	internal static async Task StopAsync(Process process)
	{
		if (!Kill(process)) throw new AdviceFailure("无法终止旧AI终端，已停止本次请求");
		await process.WaitForExitAsync(CancellationToken.None).ConfigureAwait(false);
	}

	private static bool Kill(Process process)
    {
        try
        {
            if (!process.HasExited) process.Kill(entireProcessTree: true);
            return true;
        }
        catch (InvalidOperationException) { return false; }
        catch (System.ComponentModel.Win32Exception) { return false; }
    }
}

internal sealed record AdviceProviders(AdviceTerminal? Turn = null, AdviceTerminal? Strategy = null,
	DeepSeekAdviceProvider? DeepSeek = null)
{
	internal bool LocalCuda { get; init; }
    internal static AdviceProviders CudaOnly => new() { LocalCuda = true };
    internal bool LocalZero { get; init; }
    internal bool LocalSearch => LocalCuda || LocalZero;
    internal static AdviceProviders ZeroOnly => new() { LocalZero = true };
    internal static string ConfigPath => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
		"Mimi", "advice.json");

	internal static bool HasCustomTerminals(string path)
	{
		try
		{
			var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
			var configured = JsonSerializer.Deserialize<AdviceProviders>(File.ReadAllText(path), options);
			return configured?.Turn != null || configured?.Strategy != null;
		}
		catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException) { return false; }
		catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException) { return true; }
	}

	internal static AdviceProviders Load(string path)
	{
		AdviceProviders providers;
		try
		{
			var options = new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true, UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
			};
			providers = JsonSerializer.Deserialize<AdviceProviders>(File.ReadAllText(path), options) ?? throw new JsonException();
		}
		catch (Exception error) when (error is FileNotFoundException or DirectoryNotFoundException) { providers = new(); }
		catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
		{
			throw new AdviceFailure($"无法读取终端配置，请检查 {path}");
		}
		providers.Turn?.Validate();
		providers.Strategy?.Validate();
		if (providers.Turn == null && providers.Strategy == null)
			providers = providers with { DeepSeek = DeepSeekAdviceProvider.LoadConfigured() };
		if (providers.DeepSeek == null && providers.Turn == null && providers.Strategy == null)
			throw new AdviceFailure("请先填写 DeepSeek API key，或配置自定义 turn 与 strategy 终端。");
		if (providers.DeepSeek == null && (providers.Turn == null || providers.Strategy == null) && !File.Exists(CodexBattleAdvisor.Executable))
			throw new AdviceFailure($"未找到 npm 版 Windows x64 Codex CLI。可安装登录，或在 {path} 中配置 turn 和 strategy 两个终端。");
		return providers;
	}

	internal string Description => LocalZero ? ZeroSearch.LiveModelName : LocalCuda ? "本地cuda推理" : DeepSeek != null && Turn == null && Strategy == null
		? $"实时选招：DeepSeek {DeepSeek.TurnModelLabel}\n全局分析：DeepSeek {DeepSeek.StrategyModel}\nAPI 地址：https://api.deepseek.com"
		: $"实时选招：{Label(Turn)}\n全局分析：{Label(Strategy)}";
	private static string Label(AdviceTerminal? terminal) => terminal == null ? $"Codex CLI（{CodexBattleAdvisor.ReasoningEffort(false)}）" :
		terminal.File + (terminal.Args is { Length: > 0 } ? " " + JsonSerializer.Serialize(terminal.Args) : "");

	internal Task<BattleAdvice?> DecideAsync(AdviceBoard board, CancellationToken token) =>
		LocalSearch ? LocalBattleInput.DecideAsync(board,token,LocalZero) :
        DeepSeek != null && Turn == null ? DeepSeek.DecideAsync(board, token) : CodexBattleAdvisor.DecideAsync(board, token, Turn);

	internal Task<string?> PlanAsync(AdviceBoard board, CancellationToken token) =>
		LocalSearch ? Task.FromResult<string?>(null) :
        DeepSeek != null && Strategy == null ? DeepSeek.PlanAsync(board, token) : CodexBattleAdvisor.PlanAsync(board, token, Strategy);
}
