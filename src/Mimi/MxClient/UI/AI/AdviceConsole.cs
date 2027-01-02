using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.Win32.SafeHandles;
using MxClient.Core.Combat;

namespace MxClient.UI.BattleAssistant;

internal sealed class AdviceConsole : IDisposable
{
	internal const string ViewerArgument = "--advice-console";
	private readonly Channel<AdviceNotice> _lines = Channel.CreateBounded<AdviceNotice>(new BoundedChannelOptions(64)
	{
		SingleReader = true, FullMode = BoundedChannelFullMode.DropOldest
	});
	private readonly CancellationTokenSource _stop = new();

	internal AdviceConsole(Action unavailable)
	{
		Write("默认仅推荐  ·  执行推荐点一次  ·  AI联动跨局保持  ·  AI挂机连续匹配\n关闭控制台不会停止联动或挂机。");
		_ = Task.Run(() => PumpAsync(unavailable));
	}

	internal void Write(string message, AdviceKind kind = AdviceKind.Info) => Write(new AdviceNotice(kind, message));
	internal void Write(AdviceNotice notice) => _lines.Writer.TryWrite(notice);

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
			await foreach (var notice in _lines.Reader.ReadAllAsync())
				await input.WriteLineAsync(JsonSerializer.Serialize(notice)).ConfigureAwait(false);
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
			using var output = File.OpenHandle(@"\\.\CONOUT$", FileMode.Open, FileAccess.Write, FileShare.ReadWrite);
			const uint virtualTerminal = 0x0004;
			bool color = GetConsoleMode(output, out uint mode) && SetConsoleMode(output, mode | virtualTerminal);
			var view = new AdviceConsoleView(color);
			object sync = new();
			void Print(string text)
			{
				while (text.Length > 0)
				{
					if (!WriteConsoleW(output, text, text.Length, out int written, IntPtr.Zero) || written <= 0)
						throw new IOException("控制台输出失败");
					text = text[written..];
				}
			}
			void UpdateTitle() => Console.Title = $"Mimi · AI 实时选招   |   {(view.Expanded ? "详细" : "精简")}   |   F2 切换";
			UpdateTitle();
			Print("  F2  切换精简 / 详细" + (color ? "    青色为 AI 建议，绿色为已点选，黄色请留意。" : "") + "\r\n");
			// 只监听独立控制台内的 F2。标准输入仍由微端的消息管道占用。
			_ = Task.Run(() => ListenForDetails(() =>
			{
				lock (sync)
				{
					Print(view.Toggle());
					UpdateTitle();
				}
			}));
			while (input.ReadLine() is string line)
			{
				if (JsonSerializer.Deserialize<AdviceNotice>(line) is not { } notice) continue;
				lock (sync) Print(view.Render(notice));
			}
			return 0;
		}
		catch (Exception error) when (error is IOException or UnauthorizedAccessException or InvalidOperationException or JsonException) { return 1; }
	}

	private static void ListenForDetails(Action toggle)
	{
		const uint quickEdit = 0x0040, extendedFlags = 0x0080;
		try
		{
			using var keyboard = File.OpenHandle(@"\\.\CONIN$", FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
			if (GetConsoleMode(keyboard, out uint mode))
				SetConsoleMode(keyboard, (mode | extendedFlags) & ~quickEdit);
			const ushort keyEvent = 1, f2 = 0x71;
			while (ReadConsoleInputW(keyboard, out var input, 1, out uint count) && count == 1)
				if (input.Type == keyEvent && input.KeyDown == 0 && input.VirtualKey == f2) toggle();
		}
		catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
	}

	[StructLayout(LayoutKind.Explicit, Size = 20)]
	private struct ConsoleInput
	{
		[FieldOffset(0)] internal ushort Type;
		[FieldOffset(4)] internal int KeyDown;
		[FieldOffset(10)] internal ushort VirtualKey;
	}

	[DllImport("kernel32.dll", ExactSpelling = true)]
	private static extern bool ReadConsoleInputW(SafeFileHandle input, out ConsoleInput record, uint length, out uint read);

	[DllImport("kernel32.dll")]
	private static extern bool GetConsoleMode(SafeFileHandle input, out uint mode);

	[DllImport("kernel32.dll")]
	private static extern bool SetConsoleMode(SafeFileHandle input, uint mode);

	[DllImport("kernel32.dll")]
	private static extern bool AllocConsole();

	[DllImport("kernel32.dll", CharSet = CharSet.Unicode, ExactSpelling = true)]
	private static extern bool WriteConsoleW(SafeFileHandle output, string text, int length, out int written, IntPtr reserved);
}
