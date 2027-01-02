using System;
using System.Buffers.Binary;
using System.Collections.Generic;
using System.Threading;
using MxClient.Core.Combat;
using MxClient.Core.Replay.Recovered;

namespace MxClient.Core.Replay;

public sealed class ReplayPlan
{
	public record struct Step
	{
		public int Ts { get; init; }
		public uint Cmd { get; init; }
		public byte[] Body { get; set; }
		public uint Uin { get; init; }

		public Step(int Ts, uint Cmd, byte[] Body, uint Uin = 0u)
		{
			this.Ts = Ts;
			this.Cmd = Cmd;
			this.Body = Body;
			this.Uin = Uin;
		}

		public void Deconstruct(out int Ts, out uint Cmd, out byte[] Body, out uint Uin)
		{
			Ts = this.Ts;
			Cmd = this.Cmd;
			Body = this.Body;
			Uin = this.Uin;
		}
	}

	public const uint CmdStart = 720897u;
	public const uint CmdRound = 720900u;

	public IReadOnlyList<Step> Steps { get; }
	internal Dictionary<int, List<RecordedPanels>> Panels { get; init; } = new();

	internal BattleReplay CreateReplay(int start, CombatCatalog? catalog) =>
		new() { Catalog = catalog, OpeningPanels = Panels.GetValueOrDefault(start) };

	public ReplayPlan(IReadOnlyList<Step> steps) => Steps = steps;

	public static ReplayPlan Load(string file) => LoadFile(file, CancellationToken.None);

	internal static ReplayPlan LoadFile(string file, CancellationToken cancellation) =>
		LoadFeed(ReplayFeed.LoadFile(file, cancellation), cancellation);

	internal static ReplayPlan LoadBattle(ReplayRecording.Battle battle, CancellationToken cancellation)
	{
		var plan = LoadFeed(ReplayFeed.LoadLines(battle.Path, battle.ReadLines(cancellation), cancellation), cancellation);
		if (plan.FirstStart() != 0)
			throw new System.IO.InvalidDataException("所选对局缺少开场数据");
		return plan;
	}

	private static ReplayPlan LoadFeed(ReplayFeed feed, CancellationToken cancellation)
	{
		var steps = new List<Step>(feed.Count);
		var plan = new ReplayPlan(steps);
		foreach (var item in feed.ItemsForDump())
		{
			cancellation.ThrowIfCancellationRequested();
			byte[] body = item.Bytes.Length <= 20 ? Array.Empty<byte>() : item.Bytes[20..];
			if (item.Cmd == CmdStart && (body.Length < 4 || BinaryPrimitives.ReadInt32BigEndian(body) != 0))
				continue;
			uint uin = item.Bytes.Length >= 12 ? BinaryPrimitives.ReadUInt32BigEndian(item.Bytes.AsSpan(8)) : 0u;
			if (item.Cmd == CmdStart && feed.Panels.TryGetValue(item.Bytes, out var panels))
				plan.Panels[steps.Count] = panels;
			steps.Add(new Step(item.Ts, item.Cmd, body, uin));
		}
		return plan;
	}

	internal static (ReplayPlan Plan, int Start) LoadFirstBattle(string file)
	{
		var plan = Load(file);
		return (plan, plan.FirstStart());
	}

	internal ReplayPlan WithPerspective(int start, bool mirror) =>
		mirror ? ReplayPerspectiveTransformer.MirrorBattle(this, start) : this;

	public int FirstStart() => FindCommand(CmdStart, 0);

	public int NextRound(int from) => FindCommand(CmdRound, Math.Max(0, from));

	public static bool IsFinish(Step step, Func<byte[], bool> finished) => step.Cmd == CmdRound && finished(step.Body);

	internal ReplayPlan SliceBattle(int startIndex)
	{
		var frames = new List<Step>();
		if ((uint)startIndex >= (uint)Steps.Count || Steps[startIndex].Cmd != CmdStart)
			return new ReplayPlan(frames);

		for (int index = startIndex; index < Steps.Count; index++)
		{
			var step = Steps[index];
			if (index > startIndex && step.Cmd == CmdStart)
				break;
			if (step.Cmd is >= 720897u and <= 720900u or >= 720903u and <= 720904u)
				frames.Add(step);
			if (step.Cmd != CmdRound)
				continue;
			try
			{
				var result = CombatCodec.DecodeFightResult(step.Body).CombatResInfo;
				if (result != null && result.Finished != 0)
					break;
			}
			catch (CombatDecodeException)
			{
				// Keep later frames available when a recorded round is incomplete.
			}
		}
		var slice = new ReplayPlan(frames);
		if (Panels.TryGetValue(startIndex, out var panels)) slice.Panels[0] = panels;
		return slice;
	}

	internal int ResumeAfter(Step? lastResult)
	{
		if (!lastResult.HasValue)
			return 0;
		for (int index = 0; index < Steps.Count; index++)
			if (Steps[index].Cmd == CmdRound && Steps[index] == lastResult.Value)
				return index + 1;
		return -1;
	}

	private int FindCommand(uint command, int from)
	{
		for (int index = from; index < Steps.Count; index++)
			if (Steps[index].Cmd == command)
				return index;
		return -1;
	}

	public int DelayBefore(int index) => index <= 0 || index >= Steps.Count
		? 0 : Math.Clamp(Steps[index].Ts - Steps[index - 1].Ts, 0, 3000);
}
