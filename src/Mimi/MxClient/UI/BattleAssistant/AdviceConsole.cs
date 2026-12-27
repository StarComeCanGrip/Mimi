using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;

namespace MxClient.UI.BattleAssistant;

internal sealed class AdviceConsole : IDisposable
{
	internal const string ViewerArgument = "--advice-console";
	private readonly Channel<string> _lines = Channel.CreateBounded<string>(new BoundedChannelOptions(64)
	{
		SingleReader = true, FullMode = BoundedChannelFullMode.DropOldest
	});
	private readonly CancellationTokenSource _stop = new();

	internal AdviceConsole(Action unavailable)
	{
		Write("AI推荐已开启，默认仅建议。实战中点击「执行推荐」点选一次，或另行确认「AI联动」接管本局。关闭此窗口不影响推荐或联动。\n估伤按单段威力和假设面板计算，不含暴击、固伤、追击或未确认倍率，不能保证击倒。");
		_ = Task.Run(() => PumpAsync(unavailable));
	}

	internal void Write(string message) => _lines.Writer.TryWrite($"[{DateTime.Now:HH:mm:ss}] {message}");

	private async Task PumpAsync(Action unavailable)
	{
		try
		{
			if (_stop.IsCancellationRequested) return;
			var start = new ProcessStartInfo(Environment.ProcessPath!)
			{
				UseShellExecute = false, RedirectStandardInput = true, StandardInputEncoding = new UTF8Encoding(false)
			};
			if (string.Equals(Path.GetFileName(start.FileName), "dotnet.exe", StringComparison.OrdinalIgnoreCase))
				start.ArgumentList.Add(typeof(AdviceConsole).Assembly.Location);
			start.ArgumentList.Add(ViewerArgument);
			using var viewer = Process.Start(start) ?? throw new InvalidOperationException();
			using var input = viewer.StandardInput;
			viewer.Exited += (_, _) => _lines.Writer.TryComplete();
			viewer.EnableRaisingEvents = true;
			using var registration = _stop.Token.Register(() =>
			{
				try { if (!viewer.HasExited) viewer.Kill(); }
				catch (Exception error) when (error is InvalidOperationException or Win32Exception) { }
			});
			await foreach (string message in _lines.Reader.ReadAllAsync())
				await input.WriteLineAsync(message).ConfigureAwait(false);
			if (!_stop.IsCancellationRequested && viewer.HasExited && viewer.ExitCode == 1) unavailable();
		}
		catch (Exception error) when (error is IOException or Win32Exception or InvalidOperationException)
		{
			if (!_stop.IsCancellationRequested && error is not IOException) unavailable();
		}
		finally { _lines.Writer.TryComplete(); }
	}

	public void Dispose()
	{
		_ = _stop.CancelAsync();
		_lines.Writer.TryComplete();
	}

	internal static int RunViewer()
	{
		try
		{
			if (!Console.IsInputRedirected) return 1;
			using var input = new StreamReader(Console.OpenStandardInput(), Encoding.UTF8);
			if (!AllocConsole()) return 1;
			DisableQuickEdit();
			Console.Title = "Mimi · Codex 实时选招";
			using var output = File.OpenHandle(@"\\.\CONOUT$", FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
			while (input.ReadLine() is string line)
			{
				string text = line + Environment.NewLine;
				while (text.Length > 0)
				{
					if (!WriteConsoleW(output, text, text.Length, out int written, IntPtr.Zero) || written <= 0) return 1;
					text = text[written..];
				}
			}
			return 0;
		}
		catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidOperationException) { return 1; }
	}

	private static void DisableQuickEdit()
	{
		const uint quickEdit = 0x0040, extendedFlags = 0x0080;
		try
		{
			using var keyboard = File.OpenHandle(@"\\.\CONIN$", FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
			if (GetConsoleMode(keyboard, out uint mode))
				SetConsoleMode(keyboard, (mode | extendedFlags) & ~quickEdit);
		}
		catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
	}

	[DllImport("kernel32.dll")]
	private static extern bool GetConsoleMode(SafeFileHandle input, out uint mode);

	[DllImport("kernel32.dll")]
	private static extern bool SetConsoleMode(SafeFileHandle input, uint mode);

	[DllImport("kernel32.dll")]
	private static extern bool AllocConsole();

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern bool WriteConsoleW(SafeFileHandle output, string text, int length, out int written, IntPtr reserved);
}
