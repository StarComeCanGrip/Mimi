using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using Mimi.Deobfuscation;
using Mimi.Huiying;
using MxClient.Core.Behavior;
using MxClient.Core.Combat;

namespace MxClient.Core.Replay.Recovered;

internal static class BattleRecordingReader
{
	internal sealed record Match
	{
		public string Path { get; set; }
		public int OpeningLine { get; set; }
		public DateTimeOffset? OpenedAt { get; set; }
		public uint Account { get; set; }
		public uint Opponent { get; set; }
		public string OpponentName { get; set; }
		public byte Mode { get; set; }

		public Match(string path, int openingLine, DateTimeOffset? openedAt, uint account, uint opponent, string opponentName, byte mode = 17)
			=> (Path, OpeningLine, OpenedAt, Account, Opponent, OpponentName, Mode) = (path, openingLine, openedAt, account, opponent, opponentName, mode);

		public void Deconstruct(out string path, out int openingLine, out DateTimeOffset? openedAt, out uint account, out uint opponent, out string opponentName, out byte mode)
			=> (path, openingLine, openedAt, account, opponent, opponentName, mode) = (Path, OpeningLine, OpenedAt, Account, Opponent, OpponentName, Mode);

		static Match() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	internal sealed record Detail
	{
		public StartResponse Opening { get; set; }
		public byte? Result { get; set; }
		public uint? LastRound { get; set; }
		public IReadOnlyList<Move> Moves { get; set; }
		public BattleTimelineRecorder? Timeline { get; init; }
		public ArchiveFlashReplay? FlashReplay { get; init; }

		public Detail(StartResponse opening, byte? result, uint? lastRound, IReadOnlyList<Move> moves, BattleTimelineRecorder? timeline = null, ArchiveFlashReplay? flashReplay = null)
			=> (Opening, Result, LastRound, Moves, Timeline, FlashReplay) = (opening, result, lastRound, moves, timeline, flashReplay);

		public void Deconstruct(out StartResponse opening, out byte? result, out uint? lastRound, out IReadOnlyList<Move> moves, out BattleTimelineRecorder? timeline, out ArchiveFlashReplay? flashReplay)
			=> (opening, result, lastRound, moves, timeline, flashReplay) = (Opening, Result, LastRound, Moves, Timeline, FlashReplay);

		static Detail() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	internal sealed record Move
	{
		public uint Round { get; set; }
		public uint Player { get; set; }
		public byte Slot { get; init; }
		public byte Kind { get; init; }
		public uint Value { get; set; }
		public bool Miss { get; set; }
		public bool Critical { get; set; }
		public int? StateSequence { get; set; }

		public Move(uint round, uint player, byte slot, byte kind, uint value, bool miss, bool critical, int? stateSequence = null)
			=> (Round, Player, Slot, Kind, Value, Miss, Critical, StateSequence) = (round, player, slot, kind, value, miss, critical, stateSequence);

		public void Deconstruct(out uint round, out uint player, out byte slot, out byte kind, out uint value, out bool miss, out bool critical, out int? stateSequence)
			=> (round, player, slot, kind, value, miss, critical, stateSequence) = (Round, Player, Slot, Kind, Value, Miss, Critical, StateSequence);

		static Move() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	private record struct Frame
	{
		public uint Account { get; set; }
		public int? OffsetMs { get; set; }
		public string Hex { get; set; }

		public Frame(uint account, int? offsetMs, string hex)
			=> (Account, OffsetMs, Hex) = (account, offsetMs, hex);

		public void Deconstruct(out uint account, out int? offsetMs, out string hex)
			=> (account, offsetMs, hex) = (Account, OffsetMs, Hex);

		static Frame() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	internal sealed record FileIndex
	{
		public uint Account { get; set; }
		public long Length { get; set; }
		public DateTime Written { get; set; }
		public IReadOnlyList<Match> Matches { get; set; }
		public bool AllModes { get; set; }

		public FileIndex(uint account, long length, DateTime written, IReadOnlyList<Match> matches, bool allModes)
			=> (Account, Length, Written, Matches, AllModes) = (account, length, written, matches, allModes);

		public void Deconstruct(out uint account, out long length, out DateTime written, out IReadOnlyList<Match> matches, out bool allModes)
			=> (account, length, written, matches, allModes) = (Account, Length, Written, Matches, AllModes);

		static FileIndex() => MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	internal static IReadOnlyList<Match> ReadMatches(string root, string? activePath, uint account, CancellationToken token, Dictionary<string, FileIndex>? cache = null, bool allModes = false)
	{
		List<Match> matches = new();
		if (account == 0 || !Directory.Exists(root))
			return matches;

		EnumerationOptions enumeration = new() { AttributesToSkip = FileAttributes.ReparsePoint };
		var today = DateTime.Today;
		var folders = ReplayAccountStorage.DateFolders(ReplayAccountStorage.AccountFolder(root, account)).Concat(ReplayAccountStorage.DateFolders(root));
		foreach (string folder in folders.Where(path => ReplayAccountStorage.IsDayFolder(path, today)))
		{
			token.ThrowIfCancellationRequested();
			foreach (string path in Directory.EnumerateFiles(folder, "*.jsonl", enumeration))
			{
				token.ThrowIfCancellationRequested();
				if (string.Equals(path, activePath, StringComparison.OrdinalIgnoreCase))
					continue;

				try
				{
					FileInfo file = new(path);
					long length = file.Length;
					DateTime written = file.LastWriteTimeUtc;
					FileIndex? index = cache?.GetValueOrDefault(path);
					if (index != null && index.Account == account && index.Length == length && index.Written == written && index.AllModes == allModes)
					{
						matches.AddRange(index.Matches);
						continue;
					}

					List<Match> fileMatches = new();
					using StreamReader reader = OpenReader(path);
					string? line = reader.ReadLine();
					DateTimeOffset? started = ReadStartedAt(line);
					int lineNumber = 1;
					while (line != null)
					{
						token.ThrowIfCancellationRequested();
						if (ReadFrame(line, "0x0B0001") is Frame frame && DecodeOpening(frame) is StartResponse opening && IsEligibleMatch(opening, frame, account, allModes))
							fileMatches.Add(new Match(path, lineNumber, OpenedAt(started, frame.OffsetMs), account, opening.RivalInfo.Id, opening.RivalInfo.NickName, opening.CombatType));
						line = reader.ReadLine();
						lineNumber++;
					}
					matches.AddRange(fileMatches);
					if (cache != null)
						cache[path] = new FileIndex(account, length, written, fileMatches, allModes);
				}
				catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
				{
				}
			}
		}
		return matches.OrderByDescending(match => match.OpenedAt)
			.ThenByDescending(match => match.Path, StringComparer.OrdinalIgnoreCase)
			.ThenByDescending(match => match.OpeningLine).ToArray();
	}

	internal static Detail? ReadDetail(Match match, CancellationToken token, bool includeFlashReplay = false)
	{
		using StreamReader reader = OpenReader(match.Path);
		int lineNumber = 0;
		StartResponse? opening = null;
		BattleTimelineRecorder? timeline = null;
		List<Move> moves = new();
		List<ArchiveFlashFrame> flashFrames = new();
		int flashBytes = 0;
		bool flashValid = includeFlashReplay;
		HashSet<string> seenResults = new(StringComparer.OrdinalIgnoreCase);
		uint? lastRound = null;

		void AddFlashFrame(uint command, string hex, uint round)
		{
			if (!flashValid)
				return;
			if (flashFrames.Count >= 1024 || hex.Length / 2 > 262144 || flashBytes + hex.Length / 2 > 1048576)
			{
				flashValid = false;
				flashFrames.Clear();
				return;
			}
			flashFrames.Add(new ArchiveFlashFrame(command, hex, round));
			flashBytes += hex.Length / 2;
		}

		while (reader.ReadLine() is string line)
		{
			token.ThrowIfCancellationRequested();
			if (++lineNumber < match.OpeningLine)
				continue;

			if (lineNumber == match.OpeningLine)
			{
				if (ReadFrame(line, "0x0B0001") is not Frame first || DecodeOpening(first) is not StartResponse start ||
					!IsEligibleMatch(start, first, match.Account, true) || start.CombatType != match.Mode || start.RivalInfo.Id != match.Opponent)
					return null;
				opening = start;
				timeline = new BattleTimelineRecorder(start);
				AddFlashFrame(720897, first.Hex, 0);
				continue;
			}

			if (ReadFrame(line, "0x0B0001") is Frame nextOpening && DecodeOpening(nextOpening) != null)
				break;

			if (ReadFrame(line, "0x0B0007") is Frame replacement && (replacement.Account == 0 || replacement.Account == match.Account))
			{
				try
				{
					ReplaceSpirit change = CombatCodec.DecodeReplaceSpirit(Convert.FromHexString(replacement.Hex));
					timeline?.zx2ysHp0bbZ(change);
					if (change.Trailing != 0)
						flashValid = false;
					else
						AddFlashFrame(720903, replacement.Hex, lastRound.GetValueOrDefault());
				}
				catch (Exception ex) when (ex is CombatDecodeException or FormatException)
				{
					timeline?.nu6ys0xvjCt();
					flashValid = false;
				}
				continue;
			}

			if (ReadFrame(line, "0x0B0004") is not Frame resultFrame ||
				(resultFrame.Account != 0 && resultFrame.Account != match.Account) || !seenResults.Add(resultFrame.Hex))
				continue;

			FightResult result;
			try
			{
				result = CombatCodec.DecodeFightResult(Convert.FromHexString(resultFrame.Hex));
			}
			catch (Exception ex) when (ex is CombatDecodeException or FormatException)
			{
				timeline?.nu6ys0xvjCt();
				flashValid = false;
				continue;
			}
			if (lastRound.HasValue && result.Round < lastRound.Value)
				continue;
			if (result.Trailing != 0)
			{
				timeline?.nu6ys0xvjCt();
				flashValid = false;
			}
			lastRound = Math.Max(lastRound.GetValueOrDefault(), result.Round);
			int? sequence = timeline?.zU2ysEVl2vx(result);
			AddFlashFrame(720900, resultFrame.Hex, result.Round);
			foreach (FightBlock block in result.Blocks)
				if (block.Value is AttackResInfo attack && (attack.OffenseId == match.Account || attack.OffenseId == match.Opponent))
					moves.Add(new Move(result.Round, attack.OffenseId, attack.OffenseIndex, attack.SkillType, attack.SkillId, attack.IsMiss, attack.IsShaut, sequence));

			if (result.CombatResInfo is not CombatResultInfo end || end.Finished == 0 || opening == null)
				continue;
			ArchiveFlashReplay? flashReplay = flashValid ? new ArchiveFlashReplay(1, flashFrames.ToArray(),
				opening.MyInfo.Spirits.Concat(opening.RivalInfo.Spirits).Select(pet => pet.Id).Distinct().ToArray(),
				opening.MyInfo.Spirits.Concat(opening.RivalInfo.Spirits).SelectMany(pet => pet.Skills).Select(skill => (uint)skill.Id)
					.Concat(moves.Where(move => move.Kind is 1 or 5).Select(move => move.Value))
					.Where(id => id != 0 && id <= 65535).Distinct().ToArray()) : null;
			return new Detail(opening, end.Finished, lastRound, moves, timeline, ArchiveFlashReplay.IsValid(flashReplay) ? flashReplay : null);
		}
		return opening != null ? new Detail(opening, null, lastRound, moves, timeline) : null;
	}

	private static StreamReader OpenReader(string path)
		=> new(new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete, 4096, FileOptions.SequentialScan));

	internal static ReplayAccount ReadAccountFile(string path)
	{
		using StreamReader reader = OpenReader(path);
		return ReadAccount(reader);
	}

	internal static ReplayAccount ReadAccount(TextReader reader, CancellationToken token = default)
	{
		uint account = 0;
		string? nickname = null;
		while (reader.ReadLine() is string line)
		{
			token.ThrowIfCancellationRequested();
			if (ReadFrame(line, "0x0B0001") is not Frame frame)
				continue;
			StartResponse? opening = DecodeOpening(frame);
			if (opening == null)
				return default;
			uint id = opening.MyInfo.Id;
			if (id == 0 || (account != 0 && account != id) || (frame.Account != 0 && frame.Account != id))
				return default;
			account = id;
			string name = opening.MyInfo.NickName.Trim();
			if (name.Length > 0 && !name.Any(char.IsControl))
				nickname = name;
		}
		return new ReplayAccount(account, nickname);
	}

	private static bool IsEligibleMatch(StartResponse opening, Frame frame, uint account, bool allModes)
		=> account != 0 && opening.MyInfo.Id == account && (frame.Account == 0 || frame.Account == account)
			&& (allModes ? opening.CombatType is 3 or 17 or 21 or 23 : opening.CombatType == 17)
			&& opening.RivalInfo.Id != account && RecordPolicy.IsPlayer(opening.CombatType, opening.RivalInfo.Id);

	private static StartResponse? DecodeOpening(Frame frame)
	{
		try
		{
			StartResponse opening = CombatCodec.DecodeStartResponse(Convert.FromHexString(frame.Hex));
			return opening.Code.Code != 0 || opening.IsEmptySuccess ? null : opening;
		}
		catch (Exception ex) when (ex is CombatDecodeException or FormatException)
		{
			return null;
		}
	}

	private static Frame? ReadFrame(string line, string command)
	{
		if (!line.Contains(command, StringComparison.OrdinalIgnoreCase))
			return null;
		try
		{
			using JsonDocument document = JsonDocument.Parse(line);
			JsonElement root = document.RootElement;
			if (root.ValueKind != JsonValueKind.Object || !HasStringValue(root, "dir", "r") || !HasStringValue(root, "cmd", command) ||
				!root.TryGetProperty("hex", out JsonElement hex) || hex.ValueKind != JsonValueKind.String)
				return null;
			uint account = 0;
			if (root.TryGetProperty("uin", out JsonElement uin) && (uin.ValueKind != JsonValueKind.Number || !uin.TryGetUInt32(out account)))
				return null;
			int? offset = root.TryGetProperty("ts", out JsonElement ts) && ts.ValueKind == JsonValueKind.Number && ts.TryGetInt32(out int milliseconds) ? milliseconds : null;
			return new Frame(account, offset, hex.GetString()!);
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static DateTimeOffset? ReadStartedAt(string? line)
	{
		if (line == null)
			return null;
		try
		{
			using JsonDocument document = JsonDocument.Parse(line);
			JsonElement root = document.RootElement;
			return root.ValueKind == JsonValueKind.Object && HasStringValue(root, "t", "meta") && root.TryGetProperty("at", out JsonElement at)
				&& at.ValueKind == JsonValueKind.String && at.TryGetDateTimeOffset(out DateTimeOffset started) ? started : null;
		}
		catch (JsonException)
		{
			return null;
		}
	}

	private static DateTimeOffset? OpenedAt(DateTimeOffset? started, int? offset)
	{
		if (!started.HasValue || !offset.HasValue)
			return null;
		try
		{
			return started.Value.AddMilliseconds(offset.Value);
		}
		catch (ArgumentOutOfRangeException)
		{
			return null;
		}
	}

	private static bool HasStringValue(JsonElement root, string property, string expected)
		=> root.TryGetProperty(property, out JsonElement value) && value.ValueKind == JsonValueKind.String
			&& string.Equals(value.GetString(), expected, StringComparison.OrdinalIgnoreCase);

	static BattleRecordingReader() => MainObfuscationRuntime.y9vKDXS2hFZ();
}
