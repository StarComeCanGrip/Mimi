using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public sealed class RoutineNeeds
{

	public string Name { get; init; }

	[CompilerGenerated]
	private readonly List<(int, int)> vhEHMbqoLnn;

	[CompilerGenerated]
	private readonly List<(int, uint)> Hd7HMyeR0sU;

	[CompilerGenerated]
	private readonly List<(int, uint)> P5cHMguVfOK;

	public List<(int From, int To)> Swaps
	{
		[CompilerGenerated]
		get
		{
			return vhEHMbqoLnn;
		}
	}

	public List<(int Slot, uint Skill)> Skills
	{
		[CompilerGenerated]
		get
		{
			return Hd7HMyeR0sU;
		}
	}

	public List<(int Slot, uint Item)> Items
	{
		[CompilerGenerated]
		get
		{
			return P5cHMguVfOK;
		}
	}

	public List<int> FleeSlots { get; }

	public IEnumerable<int> Slots => from s in Swaps.SelectMany(((int From, int To) s) => new int[2] { s.From, s.To }).Concat(Skills.Select(((int Slot, uint Skill) s) => s.Slot)).Concat(Items.Select(((int Slot, uint Item) s) => s.Slot))
			.Where(delegate(int s)
			{
				return s >= 1 && s <= 6;
			})
			.Distinct()
		orderby s
		select s;

	public static RoutineNeeds Of(string name, IEnumerable<WpeStep>? frames)
	{
		RoutineNeeds routineNeeds = new RoutineNeeds
		{
			Name = name
		};
		if (frames == null)
		{
			return routineNeeds;
		}
		using IEnumerator<WpeStep> enumerator = frames.GetEnumerator();
		while (enumerator.MoveNext())
		{
			WpeStep current = enumerator.Current;
			if (current.Kind != WpeStepKind.Frame || current.Cmd != 720899)
			{
				continue;
			}
			byte[] body = current.Body;
			if (body != null && body.Length >= 6)
			{
				switch (body[0])
				{
				case 1:
					routineNeeds.Skills.Add((body[1], dSQHof4Y0se(body, 2)));
					break;
				case 2:
					routineNeeds.Swaps.Add((body[1], body[5]));
					break;
				case 3:
					routineNeeds.Items.Add((body[1], dSQHof4Y0se(body, 2)));
					break;
				case 4:
					routineNeeds.FleeSlots.Add(body[1]);
					break;
				}
			}
		}
		return routineNeeds;
	}

	private static uint dSQHof4Y0se(byte[] P_0, int P_1)
	{
		return (uint)((P_0[P_1] << 24) | (P_0[P_1 + 1] << 16) | (P_0[P_1 + 2] << 8) | P_0[P_1 + 3]);
	}

	public RoutineNeeds()
	{
		this.Name = "";
		vhEHMbqoLnn = new List<(int, int)>();
		Hd7HMyeR0sU = new List<(int, uint)>();
		P5cHMguVfOK = new List<(int, uint)>();
		this.FleeSlots = new List<int>();
	}

	static RoutineNeeds()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
