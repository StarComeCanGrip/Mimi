using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using MxClient.Core.Combat;
using MxClient.Core.Replay.Recovered;

namespace MxClient.Core.Replay;

internal static class ReplayRecording
{
	internal sealed record Battle(string Path, int Number, DateTimeOffset? OpenedAt, byte Mode, uint Opponent, string OpponentName,
		int OpeningLine, int EndLine, string Opening, string? Header, long Length, DateTime Written)
	{
		internal IEnumerable<string> ReadLines(CancellationToken cancellation)
		{
			using FileStream stream = File.OpenRead(Path);
			using var reader = new StreamReader(stream);
			if (stream.Length != Length || File.GetLastWriteTimeUtc(Path) != Written)
				throw new IOException("录像已变化，请重新选择对局");

			for (int line = 1; line < OpeningLine; line++)
			{
				cancellation.ThrowIfCancellationRequested();
				reader.ReadLine();
			}
			if (reader.ReadLine() != Opening)
				throw new IOException("所选对局已变化，请重新选择");

			if (Header != null)
				yield return Header;
			yield return Opening;
			for (int line = OpeningLine + 1; line < EndLine && reader.ReadLine() is string entry; line++)
			{
				cancellation.ThrowIfCancellationRequested();
				yield return entry;
				if (IsSettlement(entry))
					yield break;
			}
		}
	}

	private static bool IsSettlement(string entry)
	{
		if (BattleRecordingReader.ReadFrame(entry, "0x0B0004") is not { } result)
			return false;
		try { return CombatCodec.DecodeSettlement(Convert.FromHexString(result.Hex)) != 0; }
		catch (Exception error) when (error is CombatDecodeException or FormatException) { return false; }
	}

	internal static IReadOnlyList<Battle> ReadBattles(string path)
	{
		using FileStream stream = File.OpenRead(path);
		using var reader = new StreamReader(stream);
		long length = stream.Length;
		DateTime written = File.GetLastWriteTimeUtc(path);
		var battles = new List<Battle>();
		DateTimeOffset? started = null;
		string? header = null;
		int line = 0;
		while (reader.ReadLine() is string entry)
		{
			line++;
			if (entry.Contains("\"meta\"", StringComparison.OrdinalIgnoreCase) && BattleRecordingReader.ReadStartedAt(entry) is { } time)
			{
				CloseBattle(line);
				started = time;
				header = entry;
			}
			if (BattleRecordingReader.ReadFrame(entry, "0x0B0001") is not { } frame || BattleRecordingReader.DecodeOpening(frame) is not { } opening)
				continue;

			CloseBattle(line);
			battles.Add(new Battle(path, battles.Count + 1, BattleRecordingReader.OpenedAt(started, frame.OffsetMs), opening.CombatType,
				opening.RivalInfo.Id, opening.RivalInfo.NickName, line, int.MaxValue, entry, header, length, written));
		}
		CloseBattle(line + 1);
		return battles;

		void CloseBattle(int end)
		{
			if (battles.Count > 0 && battles[^1].EndLine == int.MaxValue)
				battles[^1] = battles[^1] with { EndLine = end };
		}
	}

	internal static void ExportBattle(Battle battle, string destination)
	{
		if (StringComparer.OrdinalIgnoreCase.Equals(Path.GetFullPath(battle.Path), Path.GetFullPath(destination)))
			throw new IOException("请选择与原录像不同的文件名或位置");
		string temporary = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(destination))!,
			".mimi-replay-" + Guid.NewGuid().ToString("N") + ".part");
		try
		{
			File.WriteAllLines(temporary, battle.ReadLines(CancellationToken.None));
			File.Move(temporary, destination, overwrite: true);
		}
		finally
		{
			File.Delete(temporary);
		}
	}
}
