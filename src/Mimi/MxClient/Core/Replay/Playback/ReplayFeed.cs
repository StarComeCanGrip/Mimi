using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.Json;
using System.Threading;

namespace MxClient.Core.Replay;

public sealed class ReplayFeed
{
	public sealed record Item(int Ts, uint Cmd, byte[] Bytes)
	{
	}

	private readonly List<Item> _items;
	internal Dictionary<byte[], List<RecordedPanels>> Panels { get; } = new();
	private int _index;
	private long _startedAt;
	private double _speed = 1.0;

	public string Path { get; }
	public int Count => _items.Count;
	public int Index => _index;
	public bool Finished => _index >= _items.Count;
	public int DurationMs => _items.Count == 0 ? 0 : _items[^1].Ts;
	public int PositionMs => _index == 0 ? 0 : _items[Math.Min(_index, _items.Count - 1)].Ts;
	public double Speed => _speed;

	private ReplayFeed(string path, List<Item> items)
	{
		Path = path;
		_items = items;
	}

	public static ReplayFeed Load(string file) => LoadFile(file, CancellationToken.None);

	internal static ReplayFeed LoadFile(string file, CancellationToken cancellation)
	{
		cancellation.ThrowIfCancellationRequested();
		return LoadLines(file, File.ReadLines(file), cancellation);
	}

	internal static ReplayFeed LoadLines(string file, IEnumerable<string> lines, CancellationToken cancellation)
	{
		cancellation.ThrowIfCancellationRequested();
		var items = new List<Item>();
		var feed = new ReplayFeed(file, items);
		byte[]? opening = null;
		foreach (string line in lines)
		{
			cancellation.ThrowIfCancellationRequested();
			if (string.IsNullOrWhiteSpace(line))
				continue;
			try
			{
				using var document = JsonDocument.Parse(line);
				var entry = document.RootElement;
				if (!entry.TryGetProperty("cmd", out var command))
				{
					if (opening != null && RecordedPanels.Read(entry) is { } panels)
					{
						if (!feed.Panels.TryGetValue(opening, out var list)) feed.Panels[opening] = list = new();
						list.Add(panels);
					}
					continue;
				}
				if (!entry.TryGetProperty("dir", out var direction) || !string.Equals(direction.GetString(), "r", StringComparison.OrdinalIgnoreCase)
					|| !entry.TryGetProperty("hex", out var hex))
					continue;

				string text = hex.GetString() ?? "";
				byte[] body = text.Length == 0 ? Array.Empty<byte>() : Convert.FromHexString(text);
				uint uin = entry.TryGetProperty("uin", out var account) ? account.GetUInt32() : 0u;
				uint serial = entry.TryGetProperty("serial", out var sequence) ? sequence.GetUInt32() : 0u;
				string commandHex = (command.GetString() ?? "").Replace("0x", "");
				uint commandId = commandHex.Length == 0 ? 0u : Convert.ToUInt32(commandHex, 16);
				byte[] bytes = Adf.Create(commandId, uin, serial, body, 0).ToBytes();
				int timestamp = entry.TryGetProperty("ts", out var time) ? time.GetInt32() : 0;
				items.Add(new Item(timestamp, commandId, bytes));
				if (commandId == ReplayPlan.CmdStart) opening = bytes;
			}
			catch
			{
				// A malformed JSONL entry must not discard the other recorded frames.
			}
		}
		cancellation.ThrowIfCancellationRequested();
		// Preserve the recording order when several frames arrived in the same millisecond.
		var ordered = items.OrderBy(item => item.Ts).ToArray();
		items.Clear();
		items.AddRange(ordered);
		return feed;
	}

	public IEnumerable<Item> ItemsForDump() => _items;

	public void Restart()
	{
		_index = 0;
		_startedAt = Environment.TickCount64;
	}

	public void SetSpeed(double speed) => _speed = speed <= 0.0 ? 1.0 : speed;

	public int Fill(nint buffer, int capacity)
	{
		if (buffer == IntPtr.Zero || capacity <= 0)
			return 0;
		if (_index == 0 && _startedAt == 0)
			_startedAt = Environment.TickCount64;
		if (_startedAt == 0)
			_startedAt = Environment.TickCount64;

		long elapsed = (long)((Environment.TickCount64 - _startedAt) * _speed);
		while (_index < _items.Count && _items[_index].Ts <= elapsed)
		{
			var item = _items[_index];
			if (item.Bytes.Length <= capacity)
			{
				Marshal.Copy(item.Bytes, 0, buffer, item.Bytes.Length);
				_index++;
				return item.Bytes.Length;
			}
			// Oversized frames are skipped, matching the socket-feed contract.
			_index++;
		}
		return Finished ? -1 : 0;
	}
}
