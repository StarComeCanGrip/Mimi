using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;

namespace MxClient.Core.Behavior;

internal sealed record CombatStateObservation
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return typeof(CombatStateObservation);
		}
	}

	public int Version { get; init; }

	public int Available { get; init; }

	public int PluginState { get; init; }

	public int Task { get; init; }

	public int Segment { get; init; }

	public int CombatStageAttached { get; init; }

	public CombatActorObservation Mine { get; init; }

	public CombatActorObservation Rival { get; init; }

	internal const int FieldCount = 50;

	internal const int MaxPayloadChars = 512;

	public CombatStateObservation(int Version, int Available, int PluginState, int Task, int Segment, int CombatStageAttached, CombatActorObservation Mine, CombatActorObservation Rival)
	{
		this.Version = Version;
		this.Available = Available;
		this.PluginState = PluginState;
		this.Task = Task;
		this.Segment = Segment;
		this.CombatStageAttached = CombatStageAttached;
		this.Mine = Mine;
		this.Rival = Rival;
	}

	internal static bool TryParseCallback(string? xml, out CombatStateObservation? observation)
	{
		observation = null;
		if (xml != null)
		{
			int length = xml.Length;
			if (length >= 17 && length <= 529 && xml.StartsWith("<string>", StringComparison.Ordinal) && xml.EndsWith("</string>", StringComparison.Ordinal))
			{
				return TryParse(xml.Substring(8, xml.Length - 9 - 8), out observation);
			}
		}
		return false;
	}

	internal static bool TryParse(string? value, out CombatStateObservation? observation)
	{
		observation = null;
		if (value == null || value.Length > 512)
		{
			return false;
		}
		string[] array = value.Split('|');
		if (array.Length != 50)
		{
			return false;
		}
		int[] array2 = new int[50];
		int num = 0;
		bool flag3;
		while (true)
		{
			if (num >= array2.Length)
			{
				bool flag = array2[0] != 1;
				if (!flag)
				{
					int num2 = array2[1];
					flag = ((num2 < 0 || num2 > 1) ? true : false);
				}
				bool flag2 = flag;
				if (!flag2)
				{
					int num3 = array2[2];
					flag2 = ((num3 < 0 || num3 > 12) ? true : false);
				}
				flag3 = flag2;
				if (!flag3)
				{
					int num4 = array2[3];
					flag3 = ((num4 < 0 || num4 > 12) ? true : false);
				}
				break;
			}
			string text = array[num];
			if (!(text == "-1"))
			{
				int length = text.Length;
				if (length < 1 || length > 5 || false || (text.Length > 1 && text[0] == '0'))
				{
					return false;
				}
				string text2 = text;
				foreach (char c in text2)
				{
					if (c < '0' || c > '9')
					{
						return false;
					}
				}
				if (!int.TryParse(text, NumberStyles.None, CultureInfo.InvariantCulture, out array2[num]))
				{
					return false;
				}
			}
			else
			{
				array2[num] = -1;
			}
			num++;
		}
		bool flag4 = flag3 || array2[4] != -1;
		if (!flag4)
		{
			int num5 = array2[5];
			flag4 = ((num5 < -1 || num5 > 1) ? true : false);
		}
		if (flag4 || (array2[1] == 1 && array2[5] != 1) || !TryActor(array2, 6, out CombatActorObservation actor) || !TryActor(array2, 28, out CombatActorObservation actor2))
		{
			return false;
		}
		observation = new CombatStateObservation(1, array2[1], array2[2], array2[3], -1, array2[5], actor, actor2);
		return true;
	}

	private static bool TryActor(int[] values, int offset, out CombatActorObservation? actor)
	{
		actor = null;
		int num = values[offset];
		int num2 = values[offset + 1];
		int num3 = values[offset + 2];
		int num4 = values[offset + 3];
		int num5 = values[offset + 4];
		int num6 = values[offset + 5];
		int num7 = values[offset + 6];
		bool flag = ((num < -1 || num > 1) ? true : false);
		if (!flag)
		{
			flag = ((num2 < 0 || num2 > 15) ? true : false);
		}
		bool flag2 = flag || !Frames(num3, num4);
		if (!flag2)
		{
			flag2 = ((num5 < -1 || num5 > 1) ? true : false);
		}
		bool flag3 = flag2;
		if (!flag3)
		{
			flag3 = ((num6 < -1 || num6 > 8) ? true : false);
		}
		bool flag4 = flag3;
		if (!flag4)
		{
			flag4 = ((num7 < -1 || num7 > 3) ? true : false);
		}
		if (flag4)
		{
			return false;
		}
		if (num6 == -1 || num7 == -1)
		{
			if (num != -1 || num2 != 0 || num3 != -1 || num4 != -1 || num5 != -1 || num6 != -1 || num7 != -1)
			{
				return false;
			}
		}
		else if (num == -1 || num7 > num6)
		{
			return false;
		}
		List<CombatClipObservation> list = new List<CombatClipObservation>(Math.Max(0, num7));
		int num8 = -1;
		int num9 = 0;
		while (true)
		{
			int num10 = offset + 7 + num9 * 5;
			int num11 = values[num10];
			int num12 = values[num10 + 1];
			int num13 = values[num10 + 2];
			int num14 = values[num10 + 3];
			int num15 = values[num10 + 4];
			if (num9 < num7)
			{
				flag4 = num11 <= num8;
				if (!flag4)
				{
					flag = ((num11 < 0 || num11 > 7) ? true : false);
					flag4 = flag;
				}
				flag3 = flag4 || num11 >= num6;
				if (!flag3)
				{
					flag = ((num12 < 0 || num12 > 15) ? true : false);
					flag3 = flag;
				}
				flag2 = flag3 || !Frames(num13, num14);
				if (!flag2)
				{
					flag = ((num15 < -1 || num15 > 1) ? true : false);
					flag2 = flag;
				}
				if (flag2)
				{
					return false;
				}
				list.Add(new CombatClipObservation(num11, num12, num13, num14, num15));
				num8 = num11;
			}
			else if (num11 != -1 || num12 != 0 || num13 != -1 || num14 != -1 || num15 != -1)
			{
				break;
			}
			num9++;
			if (num9 >= 3)
			{
				actor = new CombatActorObservation(num, num2, num3, num4, num5, num6, num7, list.ToArray());
				return true;
			}
		}
		return false;
	}

	private static bool Frames(int frame, int total)
	{
		if (frame == -1 && total == -1)
		{
			return true;
		}
		if (frame >= 1 && frame <= 65535 && total >= 1 && total <= 65535)
		{
			return frame <= total;
		}
		return false;
	}

	[CompilerGenerated]
	private CombatStateObservation(CombatStateObservation original)
	{
		Version = original.Version;
		Available = original.Available;
		PluginState = original.PluginState;
		Task = original.Task;
		Segment = original.Segment;
		CombatStageAttached = original.CombatStageAttached;
		Mine = original.Mine;
		Rival = original.Rival;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Version, out int Available, out int PluginState, out int Task, out int Segment, out int CombatStageAttached, out CombatActorObservation Mine, out CombatActorObservation Rival)
	{
		Version = this.Version;
		Available = this.Available;
		PluginState = this.PluginState;
		Task = this.Task;
		Segment = this.Segment;
		CombatStageAttached = this.CombatStageAttached;
		Mine = this.Mine;
		Rival = this.Rival;
	}

	static CombatStateObservation()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
