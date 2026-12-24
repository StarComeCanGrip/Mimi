using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class PlanOp : IEquatable<PlanOp>
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	internal struct CallbackScope58_0
	{
		public int pxIuxIIL0Tq;

		public TeamPet[] qseuxWEGpTB;

		public CustomPlan rgwuxqJGlf3;

		public TeamPet[] gSquxv5ij7j;

		public PlanOp[] TWJuxBy4H8H;

		public bool[] zOQuxjkxOEo;

		public TeamPet[] F08uxZsOVkQ;
	}

	[CompilerGenerated]
	private sealed class CallbackScope59_0
	{
		public PlanOp HHOuxwPcVF0;

		static CallbackScope59_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private Type VRcHKeKgKme
	{
		[CompilerGenerated]
		get
		{
			return typeof(PlanOp);
		}
	}

	public PlanAction Action { get; init; }

	public int Slot { get; init; }

	public int Species { get; init; }

	public uint Value { get; set; }

	public uint Extra { get; set; }

	public uint CatchTime { get; init; }

	public ushort Count { get; init; }

	public uint OtherCatchTime { get; init; }

	public byte SkillSlot { get; init; }

	public ushort ExpectedSkill { get; init; }

	public int ExpectedPp { get; set; }

	public const uint SmallHpPotion = 16842754u;

	public bool IsBag
	{
		get
		{
			PlanAction action = Action;
			if ((uint)(action - 8) > 5u)
			{
				return false;
			}
			return true;
		}
	}

	public string Kind => Action switch
	{
		PlanAction.Blood => (Value == 4) ? "卸血脉" : "携带血脉", 
		PlanAction.Hp => "判血", 
		PlanAction.Skill => "技能", 
		PlanAction.Swap => "换宠", 
		PlanAction.BagSwap => "背包换位", 
		PlanAction.Escape => "逃跑", 
		PlanAction.Item => "回合用药", 
		PlanAction.BagItem => "背包用药", 
		PlanAction.Equip => "穿装备", 
		PlanAction.Unequip => "卸装备", 
		PlanAction.Finish => "战斗结算", 
		PlanAction.Start => "开战", 
		PlanAction.BagSkill => "背包换技能", 
		_ => "未知", 
	};

	public PlanOp(PlanAction Action, int Slot = 0, int Species = 0, uint Value = 0u, uint Extra = 0u, uint CatchTime = 0u, ushort Count = 1, uint OtherCatchTime = 0u, byte SkillSlot = 0, ushort ExpectedSkill = 0, int ExpectedPp = -1)
	{
		this.Action = Action;
		this.Slot = Slot;
		this.Species = Species;
		this.Value = Value;
		this.Extra = Extra;
		this.CatchTime = CatchTime;
		this.Count = Count;
		this.OtherCatchTime = OtherCatchTime;
		this.SkillSlot = SkillSlot;
		this.ExpectedSkill = ExpectedSkill;
		this.ExpectedPp = ExpectedPp;
	}

	public PlanStep ToStep(string detail)
	{
		return new PlanStep(Kind, detail, this);
	}

	public static bool IsMedicine(uint id)
	{
		if (id < 16908290)
		{
			if (id < 16842773)
			{
				if (id >= 16842754 && (id <= 16842763 || id == 16842765))
				{
					goto IL_0093;
				}
			}
			else if (id <= 16842775)
			{
				goto IL_0093;
			}
		}
		else if (id >= 16908294)
		{
			if (id <= 16908296)
			{
				goto IL_0093;
			}
		}
		else if (id <= 16908292)
		{
			goto IL_0093;
		}
		return false;
		IL_0093:
		return true;
	}

	public static PlanOp? Read(PlanStep step, uint boss)
	{
		if ((object)step.Operation != null)
		{
			return step.Operation;
		}
		string text = step.Detail ?? "";
		string kind = step.Kind;
		if (kind == "开战")
		{
			goto IL_00e9;
		}
		switch (kind)
		{
		case "判血":
			break;
		default:
			goto IL_00e3;
		case "开始战斗":
			goto IL_00e9;
		case "逃跑":
			goto IL_0142;
		case "技能":
			goto IL_0161;
		case "换宠":
			goto IL_01a1;
		}
		uint num = y5dHKJvmmG2(text, "^判血：≤\\s*(\\d+)\\s*就停$");
		if (num == uint.MaxValue)
		{
			goto IL_00e3;
		}
		PlanOp result = new PlanOp(PlanAction.Hp, 1, 0, num, 0u, 0u, 1, 0u, 0, 0);
		goto IL_015a;
		IL_0161:
		uint num2 = y5dHKJvmmG2(text, "^技能 0x[0-9a-fA-F]+（([1-6])\\s*号位）$");
		if (num2 > 6)
		{
			goto IL_00e3;
		}
		result = new PlanOp(PlanAction.Skill, (int)num2, 0, y5dHKJvmmG2(text, "^技能 0x([0-9a-fA-F]+)（", P_2: true), 0u, 0u, 1, 0u, 0, 0);
		goto IL_015a;
		IL_01a1:
		uint num3 = y5dHKJvmmG2(text, "^换宠\\s*→\\s*([1-6])\\s*号位$");
		if (num3 > 6)
		{
			goto IL_00e3;
		}
		result = new PlanOp(PlanAction.Swap, (int)num3, 0, 0u, 0u, 0u, 1, 0u, 0, 0);
		goto IL_015a;
		IL_0142:
		result = new PlanOp(PlanAction.Escape, 0, 0, 0u, 0u, 0u, 1, 0u, 0, 0);
		goto IL_015a;
		IL_00e3:
		result = null;
		goto IL_015a;
		IL_00e9:
		uint num4 = y5dHKJvmmG2(text, "^开战：BOSS\\s+(\\d+)$");
		if (num4 == 0)
		{
			if (text.Length != 0)
			{
				goto IL_00e3;
			}
			result = new PlanOp(PlanAction.Start, 0, 0, boss, 0u, 0u, 1, 0u, 0, 0);
		}
		else
		{
			result = new PlanOp(PlanAction.Start, 0, 0, num4, 0u, 0u, 1, 0u, 0, 0);
		}
		goto IL_015a;
		IL_015a:
		return result;
	}

	private static uint y5dHKJvmmG2(string P_0, string P_1, bool P_2 = false)
	{
		Match match = Regex.Match(P_0, P_1);
		if (!match.Success || !uint.TryParse(match.Groups[1].Value, P_2 ? NumberStyles.HexNumber : NumberStyles.None, CultureInfo.InvariantCulture, out var result))
		{
			return uint.MaxValue;
		}
		return result;
	}

	public static int[] RequiredSpecies(IEnumerable<PlanStep> steps, uint boss)
	{
		int[] array = new int[6];
		int[] array2 = Enumerable.Range(0, 6).ToArray();
		foreach (PlanStep step in steps)
		{
			if ((object)step == null)
			{
				continue;
			}
			PlanOp planOp = Read(step, boss);
			if ((object)planOp == null)
			{
				continue;
			}
			int slot = planOp.Slot;
			if (slot < 1 || slot > 6)
			{
				continue;
			}
			int num = planOp.Slot - 1;
			if (planOp.Species > 0 && array[array2[num]] == 0)
			{
				array[array2[num]] = planOp.Species;
			}
			bool flag = planOp.Action != PlanAction.BagSwap;
			if (!flag)
			{
				uint value = planOp.Value;
				bool flag2 = ((value < 1 || value > 6) ? true : false);
				flag = flag2;
			}
			if (!flag)
			{
				int num2 = (int)(planOp.Value - 1);
				uint extra = planOp.Extra;
				if (extra != 0 && extra <= int.MaxValue && array[array2[num2]] == 0)
				{
					array[array2[num2]] = (int)planOp.Extra;
				}
				ref int reference = ref array2[num];
				ref int reference2 = ref array2[num2];
				slot = array2[num2];
				int num3 = array2[num];
				reference = slot;
				reference2 = num3;
			}
		}
		return array;
	}

	public static bool HasCompleteBattles(IEnumerable<PlanStep> steps, uint boss)
	{
		bool flag = false;
		foreach (PlanStep step in steps)
		{
			PlanAction? planAction = Read(step, boss)?.Action;
			bool flag2;
			if (planAction != PlanAction.Start)
			{
				if (planAction.HasValue)
				{
					PlanAction valueOrDefault = planAction.GetValueOrDefault();
					if ((uint)(valueOrDefault - 6) <= 1u)
					{
						flag2 = true;
						goto IL_00a5;
					}
				}
				flag2 = false;
				goto IL_00a5;
			}
			if (flag)
			{
				return false;
			}
			flag = true;
			continue;
			IL_00a5:
			if (flag2)
			{
				if (!flag)
				{
					return false;
				}
				flag = false;
			}
		}
		return !flag;
	}

	public static string AlignTeam(CustomPlan plan, IReadOnlyList<TeamPet> team, out TeamPet[] arranged, out PlanOp[] operations)
	{
		CallbackScope58_0 P_ = new CallbackScope58_0
		{
			rgwuxqJGlf3 = plan
		};
		arranged = team.OrderBy((TeamPet p) => p.Slot).ToArray();
		string text = Validate(P_.rgwuxqJGlf3, arranged, out operations);
		bool flag = text.Length == 0;
		if (!flag)
		{
			int num = arranged.Length;
			bool flag2 = ((num < 2 || num > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return text;
		}
		P_.F08uxZsOVkQ = arranged;
		if (P_.F08uxZsOVkQ.Any((TeamPet p) => p.CatchTime == 0) || P_.F08uxZsOVkQ.Select((TeamPet p) => (Species: p.Species, CatchTime: p.CatchTime)).Distinct().Count() != P_.F08uxZsOVkQ.Length)
		{
			return text + "。无法确认换位所需的宠物实例";
		}
		P_.qseuxWEGpTB = new TeamPet[P_.F08uxZsOVkQ.Length];
		P_.zOQuxjkxOEo = new bool[P_.F08uxZsOVkQ.Length];
		P_.gSquxv5ij7j = null;
		P_.TWJuxBy4H8H = null;
		P_.pxIuxIIL0Tq = P_.F08uxZsOVkQ.Length + 1;
		b99HKY3jl6U(0, 0, ref P_);
		if (P_.gSquxv5ij7j == null)
		{
			return text;
		}
		arranged = P_.gSquxv5ij7j;
		operations = P_.TWJuxBy4H8H;
		return "";
	}

	public static string Validate(CustomPlan plan, IReadOnlyList<TeamPet> team, out PlanOp[] operations)
	{
		operations = Array.Empty<PlanOp>();
		PlanStep[] steps = plan.Steps;
		if (steps == null || steps.Length == 0)
		{
			return "先录一段游戏操作";
		}
		string text = plan.Verify(team.Select((TeamPet p) => (uint)p.Species));
		if (text.Length > 0)
		{
			return text;
		}
		List<PlanOp> list = new List<PlanOp>(steps.Length);
		Dictionary<int, TeamPet> dictionary = team.ToDictionary((TeamPet p) => p.Slot);
		bool flag = false;
		int num = 0;
		string text2;
		while (true)
		{
			if (num >= steps.Length)
			{
				if (flag)
				{
					return "请录到本场战斗结算后再保存";
				}
				operations = list.ToArray();
				return "";
			}
			CallbackScope59_0 CS_0024_003C_003E8__locals54 = new CallbackScope59_0();
			text2 = $"第 {num + 1} 步 ";
			PlanStep planStep = steps[num];
			CS_0024_003C_003E8__locals54.HHOuxwPcVF0 = (((object)planStep != null) ? Read(planStep, plan.BossId) : null);
			if ((object)CS_0024_003C_003E8__locals54.HHOuxwPcVF0 == null || !Enum.IsDefined(CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Action))
			{
				return text2 + "旧操作无法识别，请用游戏内操作重录";
			}
			if (CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Action == PlanAction.Start)
			{
				bool flag2 = flag;
				if (!flag2)
				{
					uint value = CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Value;
					bool flag3 = ((value == 0 || value == uint.MaxValue) ? true : false);
					flag2 = flag3;
				}
				if (flag2)
				{
					return text2 + "开战顺序或 BOSS 编号有误";
				}
				flag = true;
			}
			else
			{
				PlanAction action = CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Action;
				if ((uint)(action - 6) > 1u)
				{
					if (CS_0024_003C_003E8__locals54.HHOuxwPcVF0.IsBag == flag)
					{
						break;
					}
					if (!dictionary.TryGetValue(CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Slot, out var value2) || (CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Species != 0 && CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Species != value2.Species))
					{
						return text2 + $"请检查 {CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Slot} 号位的宠物";
					}
					if (CS_0024_003C_003E8__locals54.HHOuxwPcVF0.CatchTime != 0 && CS_0024_003C_003E8__locals54.HHOuxwPcVF0.CatchTime != value2.CatchTime)
					{
						return text2 + $"{CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Slot} 号位需要录制时的宠物实例";
					}
					if (CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Action == PlanAction.Skill && (CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Value == 0 || !value2.Skills.Any((TeamSkill s) => s.Id == CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Value)))
					{
						return text2 + $"{CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Slot} 号位没有装备所需技能";
					}
					if (CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Action == PlanAction.BagSkill)
					{
						bool flag2 = !BagSkillWire.MatchesBefore(CS_0024_003C_003E8__locals54.HHOuxwPcVF0, value2);
						if (!flag2)
						{
							bool flag4;
							if (CS_0024_003C_003E8__locals54.HHOuxwPcVF0.ExpectedSkill == 0)
							{
								flag4 = CS_0024_003C_003E8__locals54.HHOuxwPcVF0.ExpectedPp != -1;
							}
							else
							{
								int expectedPp = CS_0024_003C_003E8__locals54.HHOuxwPcVF0.ExpectedPp;
								flag4 = expectedPp < 0 || expectedPp > 255 || !value2.Skills.Any((TeamSkill s) => s.Id == CS_0024_003C_003E8__locals54.HHOuxwPcVF0.ExpectedSkill);
							}
							flag2 = flag4;
						}
						if (flag2)
						{
							return text2 + "换技能需要原宠物实例、技能位置及原技能一致";
						}
						int slot = CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Slot;
						TeamPet teamPet = value2.Clone();
						teamPet.Skills = value2.Skills.Select((TeamSkill s, int n) => (n + 1 != CS_0024_003C_003E8__locals54.HHOuxwPcVF0.SkillSlot) ? s : new TeamSkill((ushort)CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Value, -1)).ToArray();
						dictionary[slot] = teamPet;
					}
					action = CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Action;
					if ((action == PlanAction.Item || action == PlanAction.BagItem) && (!IsMedicine(CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Value) || CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Count == 0))
					{
						return text2 + "药剂或数量有误";
					}
					if (CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Action == PlanAction.Hp && CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Value > 65535)
					{
						return text2 + "血量阈值有误";
					}
					if (CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Action == PlanAction.Blood && (!BloodGiftWire.ValidIndex(CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Value) || CS_0024_003C_003E8__locals54.HHOuxwPcVF0.CatchTime == 0 || CS_0024_003C_003E8__locals54.HHOuxwPcVF0.CatchTime != value2.CatchTime))
					{
						return text2 + "血脉步骤需要录制时的那只宠物";
					}
					action = CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Action;
					if ((uint)(action - 10) <= 1u && (CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Value == 0 || CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Extra == 0 || CS_0024_003C_003E8__locals54.HHOuxwPcVF0.CatchTime == 0 || CS_0024_003C_003E8__locals54.HHOuxwPcVF0.CatchTime != value2.CatchTime))
					{
						return text2 + "装备操作需要录制时的那只宠物和装备实例";
					}
					if (CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Action == PlanAction.BagSwap)
					{
						uint value3 = CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Value;
						if (value3 < 1 || value3 > 6 || false || CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Value == CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Slot || !dictionary.TryGetValue((int)CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Value, out var value4) || CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Extra != value4.Species || (CS_0024_003C_003E8__locals54.HHOuxwPcVF0.OtherCatchTime != 0 && CS_0024_003C_003E8__locals54.HHOuxwPcVF0.OtherCatchTime != value4.CatchTime))
						{
							return text2 + "背包换位的目标宠物不符";
						}
						int slot2 = CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Slot;
						TeamPet teamPet2 = value4.Clone();
						teamPet2.Slot = CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Slot;
						dictionary[slot2] = teamPet2;
						uint value5 = CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Value;
						TeamPet teamPet3 = value2.Clone();
						teamPet3.Slot = (int)CS_0024_003C_003E8__locals54.HHOuxwPcVF0.Value;
						dictionary[(int)value5] = teamPet3;
					}
				}
				else
				{
					if (!flag)
					{
						return text2 + "缺少对应的开战";
					}
					flag = false;
				}
			}
			list.Add(CS_0024_003C_003E8__locals54.HHOuxwPcVF0);
			num++;
		}
		return text2 + (flag ? "背包操作需在脱战后进行" : "缺少对应的开战");
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PlanOp");
		stringBuilder.Append(" { ");
		if (OLGHKdhrwr1(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool OLGHKdhrwr1(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Action = ");
		P_0.Append(Action.ToString());
		P_0.Append(", Slot = ");
		P_0.Append(Slot.ToString());
		P_0.Append(", Species = ");
		P_0.Append(Species.ToString());
		P_0.Append(", Value = ");
		P_0.Append(Value.ToString());
		P_0.Append(", Extra = ");
		P_0.Append(Extra.ToString());
		P_0.Append(", CatchTime = ");
		P_0.Append(CatchTime.ToString());
		P_0.Append(", Count = ");
		P_0.Append(Count.ToString());
		P_0.Append(", OtherCatchTime = ");
		P_0.Append(OtherCatchTime.ToString());
		P_0.Append(", SkillSlot = ");
		P_0.Append(SkillSlot.ToString());
		P_0.Append(", ExpectedSkill = ");
		P_0.Append(ExpectedSkill.ToString());
		P_0.Append(", ExpectedPp = ");
		P_0.Append(ExpectedPp.ToString());
		P_0.Append(", IsBag = ");
		P_0.Append(IsBag.ToString());
		P_0.Append(", Kind = ");
		P_0.Append((object?)Kind);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PlanOp? left, PlanOp? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PlanOp? left, PlanOp? right)
	{
		if ((object)left == right)
		{
			return true;
		}
		return left?.Equals(right) ?? false;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((((((((EqualityComparer<Type>.Default.GetHashCode(VRcHKeKgKme) * -1521134295 + EqualityComparer<PlanAction>.Default.GetHashCode(this.Action)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Slot)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Species)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Value)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Extra)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.CatchTime)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(this.Count)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.OtherCatchTime)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(this.SkillSlot)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(this.ExpectedSkill)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.ExpectedPp);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PlanOp);
	}

	[CompilerGenerated]
	public bool Equals(PlanOp? other)
	{
		if ((object)this == other)
		{
			return true;
		}
		if ((object)other == null || !(VRcHKeKgKme == other.VRcHKeKgKme) || !EqualityComparer<PlanAction>.Default.Equals(this.Action, other.Action) || !EqualityComparer<int>.Default.Equals(this.Slot, other.Slot) || !EqualityComparer<int>.Default.Equals(this.Species, other.Species) || !EqualityComparer<uint>.Default.Equals(this.Value, other.Value) || !EqualityComparer<uint>.Default.Equals(this.Extra, other.Extra) || !EqualityComparer<uint>.Default.Equals(this.CatchTime, other.CatchTime) || !EqualityComparer<ushort>.Default.Equals(this.Count, other.Count) || !EqualityComparer<uint>.Default.Equals(this.OtherCatchTime, other.OtherCatchTime) || !EqualityComparer<byte>.Default.Equals(this.SkillSlot, other.SkillSlot) || !EqualityComparer<ushort>.Default.Equals(this.ExpectedSkill, other.ExpectedSkill))
		{
			return false;
		}
		return EqualityComparer<int>.Default.Equals(this.ExpectedPp, other.ExpectedPp);
	}

	[CompilerGenerated]
	private PlanOp(PlanOp original)
	{
		this.Action = original.Action;
		this.Slot = original.Slot;
		this.Species = original.Species;
		this.Value = original.Value;
		this.Extra = original.Extra;
		this.CatchTime = original.CatchTime;
		this.Count = original.Count;
		this.OtherCatchTime = original.OtherCatchTime;
		this.SkillSlot = original.SkillSlot;
		this.ExpectedSkill = original.ExpectedSkill;
		this.ExpectedPp = original.ExpectedPp;
	}

	[CompilerGenerated]
	public void Deconstruct(out PlanAction Action, out int Slot, out int Species, out uint Value, out uint Extra, out uint CatchTime, out ushort Count, out uint OtherCatchTime, out byte SkillSlot, out ushort ExpectedSkill, out int ExpectedPp)
	{
		Action = this.Action;
		Slot = this.Slot;
		Species = this.Species;
		Value = this.Value;
		Extra = this.Extra;
		CatchTime = this.CatchTime;
		Count = this.Count;
		OtherCatchTime = this.OtherCatchTime;
		SkillSlot = this.SkillSlot;
		ExpectedSkill = this.ExpectedSkill;
		ExpectedPp = this.ExpectedPp;
	}

	[CompilerGenerated]
	internal static void b99HKY3jl6U(int P_0, int P_1, ref CallbackScope58_0 P_2)
	{
		if (P_1 >= P_2.pxIuxIIL0Tq)
		{
			return;
		}
		if (P_0 == P_2.qseuxWEGpTB.Length)
		{
			if (Validate(P_2.rgwuxqJGlf3, P_2.qseuxWEGpTB, out var operations).Length == 0)
			{
				P_2.gSquxv5ij7j = (TeamPet[])P_2.qseuxWEGpTB.Clone();
				P_2.TWJuxBy4H8H = operations;
				P_2.pxIuxIIL0Tq = P_1;
			}
			return;
		}
		for (int i = 0; i < P_2.F08uxZsOVkQ.Length; i++)
		{
			if (!P_2.zOQuxjkxOEo[i])
			{
				P_2.zOQuxjkxOEo[i] = true;
				TeamPet[] array = P_2.qseuxWEGpTB;
				TeamPet teamPet = P_2.F08uxZsOVkQ[i].Clone();
				teamPet.Slot = P_0 + 1;
				array[P_0] = teamPet;
				b99HKY3jl6U(P_0 + 1, P_1 + ((P_2.F08uxZsOVkQ[i].Slot != P_0 + 1) ? 1 : 0), ref P_2);
				P_2.zOQuxjkxOEo[i] = false;
			}
		}
	}

	static PlanOp()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	public PlanOp Clone()
	{
		return new PlanOp(this);
	}
}
