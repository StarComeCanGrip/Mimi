using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class PressurePlan : IEquatable<PressurePlan>
{

	[CompilerGenerated]
	private Type HFQHPD8ngmV
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.PressurePlan).TypeHandle);
		}
	}

	public int TargetHp { get; init; }

	public int[]? Slots { get; init; }

	public int MaxBattles { get; init; }

	public int CastsPerBattle { get; init; }

	public uint ItemId { get; init; }

	public string? Script { get; init; }

	public string? TargetText { get; init; }

	public PressureMode Mode { get; init; }

	public string Target
	{
		get
		{
			return TargetText ?? TargetHp.ToString(CultureInfo.InvariantCulture);
		}
	}

	public PressurePlan(int TargetHp = 30, int[]? Slots = null, int MaxBattles = 6, int CastsPerBattle = 1, uint ItemId = 16842754u, string? Script = null, string? TargetText = null, PressureMode Mode = PressureMode.Potions)
	{
		this.TargetHp = TargetHp;
		this.Slots = Slots;
		this.MaxBattles = MaxBattles;
		this.CastsPerBattle = CastsPerBattle;
		this.ItemId = ItemId;
		this.Script = Script;
		this.TargetText = TargetText;
		this.Mode = Mode;
	}

	public int TargetFor(int maxHp)
	{
		return TargetSpec.Parse(Target, maxHp);
	}

	public int[] NormalizedSlots()
	{
		if (Slots != null)
		{
			if (Slots.Length != 0)
			{
				bool[] array = new bool[7];
				List<int> list = new List<int>(Slots.Length);
				int[] slots = Slots;
				foreach (int num2 in slots)
				{
					if (num2 >= 1 && num2 <= 6 && !array[num2])
					{
						array[num2] = true;
						list.Add(num2);
					}
				}
				list.Sort();
				return list.ToArray();
			}
		}
		return Array.Empty<int>();
	}

	public override string ToString()
	{
		int[] array = NormalizedSlots();
		return "压血｜" + ((array.Length == 0) ? "未选" : (string.Join("/", array) + " 号位")) + " → " + Target;
	}

	[CompilerGenerated]
	private bool JY2HP8OJcUh(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("TargetHp = ");
		P_0.Append(TargetHp.ToString());
		P_0.Append(", Slots = ");
		P_0.Append(Slots);
		P_0.Append(", MaxBattles = ");
		P_0.Append(MaxBattles.ToString());
		P_0.Append(", CastsPerBattle = ");
		P_0.Append(CastsPerBattle.ToString());
		P_0.Append(", ItemId = ");
		P_0.Append(ItemId.ToString());
		P_0.Append(", Script = ");
		P_0.Append((object?)Script);
		P_0.Append(", TargetText = ");
		P_0.Append((object?)TargetText);
		P_0.Append(", Mode = ");
		P_0.Append(Mode.ToString());
		P_0.Append(", Target = ");
		P_0.Append((object?)Target);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PressurePlan? left, PressurePlan? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PressurePlan? left, PressurePlan? right)
	{
		if ((object)left != right)
		{
			return left?.Equals(right) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((((((EqualityComparer<Type>.Default.GetHashCode(HFQHPD8ngmV) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.TargetHp)) * -1521134295 + EqualityComparer<int[]>.Default.GetHashCode(this.Slots)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.MaxBattles)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.CastsPerBattle)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.ItemId)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Script)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.TargetText)) * -1521134295 + EqualityComparer<PressureMode>.Default.GetHashCode(this.Mode);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as PressurePlan);
	}

	[CompilerGenerated]
	public bool Equals(PressurePlan? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && HFQHPD8ngmV == other.HFQHPD8ngmV && EqualityComparer<int>.Default.Equals(this.TargetHp, other.TargetHp) && EqualityComparer<int[]>.Default.Equals(this.Slots, other.Slots) && EqualityComparer<int>.Default.Equals(this.MaxBattles, other.MaxBattles))
			{
				if (EqualityComparer<int>.Default.Equals(this.CastsPerBattle, other.CastsPerBattle) && EqualityComparer<uint>.Default.Equals(this.ItemId, other.ItemId) && EqualityComparer<string>.Default.Equals(this.Script, other.Script) && EqualityComparer<string>.Default.Equals(this.TargetText, other.TargetText))
				{
					return EqualityComparer<PressureMode>.Default.Equals(this.Mode, other.Mode);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private PressurePlan(PressurePlan original)
	{
		this.TargetHp = original.TargetHp;
		this.Slots = original.Slots;
		this.MaxBattles = original.MaxBattles;
		this.CastsPerBattle = original.CastsPerBattle;
		this.ItemId = original.ItemId;
		this.Script = original.Script;
		this.TargetText = original.TargetText;
		this.Mode = original.Mode;
	}

	[CompilerGenerated]
	public void Deconstruct(out int TargetHp, out int[]? Slots, out int MaxBattles, out int CastsPerBattle, out uint ItemId, out string? Script, out string? TargetText, out PressureMode Mode)
	{
		TargetHp = this.TargetHp;
		Slots = this.Slots;
		MaxBattles = this.MaxBattles;
		CastsPerBattle = this.CastsPerBattle;
		ItemId = this.ItemId;
		Script = this.Script;
		TargetText = this.TargetText;
		Mode = this.Mode;
	}

	static PressurePlan()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
