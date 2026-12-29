using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace MxClient.Core.Combat;

// Only the generated "特性" and "技能 <id> <name>" sections are battle data.
// Keep source links and unselected moves out of both terminal protocols.
internal static class ForumBattleRules
{
	internal sealed record Entry(string? Traits, Dictionary<uint, string> Moves);
	private static readonly ConcurrentDictionary<uint, Entry> Cache = new();

	internal static Entry For(uint species) => Cache.GetOrAdd(species, Read);

	private static Entry Read(uint species)
	{
		using var stream = typeof(ForumBattleRules).Assembly.GetManifestResourceStream($"Mimi.BattleTurnSkill.forum-{species}");
		if (stream == null) return new(null, []);
		using var reader = new StreamReader(stream, Encoding.UTF8);
		string? traits = null;
		var moves = new Dictionary<uint, string>();
		foreach (string section in reader.ReadToEnd().ReplaceLineEndings("\n").Split("\n## ").Skip(1))
		{
			int end = section.IndexOf('\n');
			if (end < 0) continue;
			string heading = section[..end], text = section[(end + 1)..].Trim();
			if (heading == "特性") traits = text;
			else if (heading.Split(' ', 3) is ["技能", var number, var name] && ushort.TryParse(number, out ushort id))
				moves.Add(id, name + "\n" + text);
		}
		return new(traits, moves);
	}

	internal static Dictionary<uint, Entry>? Select(AdvicePet[] pets, Func<ushort, bool> hasGuide)
	{
		var result = new Dictionary<uint, Entry>();
		foreach (var group in pets.GroupBy(p => p.Species))
		{
			var page = For(group.Key);
			string? traits = page.Traits;
			if (traits != null && !group.Any(p => p.TalentId != 0 && p.TalentLevel > 0))
			{
				// Keep independent passives before the first bloodline heading.
				traits = string.Join("\n", traits.Split('\n').TakeWhile(line =>
					!line.StartsWith("血脉") && !line.StartsWith("双血脉"))).Trim();
				if (traits.Length == 0) traits = null;
			}
			var moves = new Dictionary<uint, string>();
			foreach (var move in group.SelectMany(p => p.Moves()))
				if (page.Moves.TryGetValue(move.Id, out var text) && !hasGuide(move.Id))
					moves.TryAdd(move.Id, text);
			if (traits != null || moves.Count > 0) result.Add(group.Key, new(traits, moves));
		}
		return result.Count == 0 ? null : result;
	}
}
