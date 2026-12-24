using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Pet.Recovered;

internal sealed class SpecialRoutineOption : IEquatable<SpecialRoutineOption>
{

	[CompilerGenerated]
	private Type gb5yDpuTw3Y
	{
		[CompilerGenerated]
		get
		{
			return typeof(SpecialRoutineOption);
		}
	}

	public SpecialRoutineKind Kind { get; init; }

	public string Name { get; init; }

	[CompilerGenerated]
	private int aVoyJGHZJqw;

	[CompilerGenerated]
	private ushort ohQyJ65894x;

	[CompilerGenerated]
	private string DlKyJosFo0R;

	internal static readonly SpecialRoutineOption[] XRwyJMmivqw;

	public SpecialRoutineOption(SpecialRoutineKind P_0, string P_1, int P_2, ushort P_3, string P_4)
	{
		this.Kind = P_0;
		this.Name = P_1;
		aVoyJGHZJqw = P_2;
		ohQyJ65894x = P_3;
		DlKyJosFo0R = P_4;
	}

	[SpecialName]
	[CompilerGenerated]
	public int U2byDf9MiDm()
	{
		return aVoyJGHZJqw;
	}

	[SpecialName]
	[CompilerGenerated]
	public void RvUyDz9exqT(int P_0)
	{
		aVoyJGHZJqw = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public ushort YCvyJyVVekx()
	{
		return ohQyJ65894x;
	}

	[SpecialName]
	[CompilerGenerated]
	public void hgTyJg5TwHU(ushort P_0)
	{
		ohQyJ65894x = P_0;
	}

	[SpecialName]
	[CompilerGenerated]
	public string JrLyJ0PpuPv()
	{
		return DlKyJosFo0R;
	}

	[SpecialName]
	[CompilerGenerated]
	public void SgWyJEUXuy3(string P_0)
	{
		DlKyJosFo0R = P_0;
	}

	public override string ToString()
	{
		return Name;
	}

	internal bool s8VyDXngGbG(MicroOperationPet P_0)
	{
		return P_0.i0AyOfaZefv() == U2byDf9MiDm();
	}

	internal string? dAfyDRLiWjf(MicroOperationPet P_0)
	{
		if (!s8VyDXngGbG(P_0))
		{
			return "请选择对应宠物。";
		}
		if (P_0.ra7yDyceQux() == 0)
		{
			return "请刷新队伍，确认当前宠物。";
		}
		MicroOperationSkill microOperationSkill = P_0.dapyOTMDEZD().FirstOrDefault((MicroOperationSkill bRaerryDG6Dt4FGRPT97) => bRaerryDG6Dt4FGRPT97.Id == YCvyJyVVekx());
		if ((object)microOperationSkill == null)
		{
			return "所选宠物未携带需要的防控技能，请更换技能后刷新。";
		}
		if (microOperationSkill.fXNyDOtkdRp() >= 0)
		{
			if (Kind == SpecialRoutineKind.NogeOne)
			{
				if (microOperationSkill.fXNyDOtkdRp() == 1)
				{
					return "乾明四至已是 1 PP，无需再压。";
				}
				if (microOperationSkill.fXNyDOtkdRp() != 4)
				{
					return "请先将乾明四至恢复到 4 PP，再执行压 1。";
				}
				if (!P_0.dapyOTMDEZD().Any((MicroOperationSkill s) => s.Id == 2684))
				{
					return "压 1 需要携带若木凰仪，请更换技能后刷新。";
				}
				if (P_0.dapyOTMDEZD().Any((MicroOperationSkill s) => s.Id == 2670))
				{
					return "已携带萤光业焰，请恢复原技能配置后再执行压 1。";
				}
			}
			if (microOperationSkill.fXNyDOtkdRp() != 0)
			{
				return null;
			}
			return "当前防控技能已是 0 PP，无需再压。";
		}
		return "当前 PP 未知，请刷新队伍。";
	}

	[CompilerGenerated]
	private bool xpfyDQ8rNeL(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Kind = ");
		P_0.Append(Kind.ToString());
		P_0.Append(", Name = ");
		P_0.Append((object?)Name);
		P_0.Append(", Species = ");
		P_0.Append(U2byDf9MiDm().ToString());
		P_0.Append(", Skill = ");
		P_0.Append(YCvyJyVVekx().ToString());
		P_0.Append(", Description = ");
		P_0.Append((object?)JrLyJ0PpuPv());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SpecialRoutineOption? P_0, SpecialRoutineOption? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(SpecialRoutineOption? P_0, SpecialRoutineOption? P_1)
	{
		if ((object)P_0 == P_1)
		{
			return true;
		}
		return P_0?.Equals(P_1) ?? false;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return ((((EqualityComparer<Type>.Default.GetHashCode(gb5yDpuTw3Y) * -1521134295 + EqualityComparer<SpecialRoutineKind>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(aVoyJGHZJqw)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(ohQyJ65894x)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DlKyJosFo0R);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as SpecialRoutineOption);
	}

	[CompilerGenerated]
	public bool Equals(SpecialRoutineOption? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && gb5yDpuTw3Y == P_0.gb5yDpuTw3Y && EqualityComparer<SpecialRoutineKind>.Default.Equals(this.Kind, P_0.Kind) && EqualityComparer<string>.Default.Equals(this.Name, P_0.Name) && EqualityComparer<int>.Default.Equals(aVoyJGHZJqw, P_0.aVoyJGHZJqw) && EqualityComparer<ushort>.Default.Equals(ohQyJ65894x, P_0.ohQyJ65894x))
			{
				return EqualityComparer<string>.Default.Equals(DlKyJosFo0R, P_0.DlKyJosFo0R);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public SpecialRoutineOption xgxyDNTFA76()
	{
		return new SpecialRoutineOption(this);
	}

	[CompilerGenerated]
	private SpecialRoutineOption(SpecialRoutineOption P_0)
	{
		this.Kind = P_0.Kind;
		this.Name = P_0.Name;
		aVoyJGHZJqw = P_0.aVoyJGHZJqw;
		ohQyJ65894x = P_0.ohQyJ65894x;
		DlKyJosFo0R = P_0.DlKyJosFo0R;
	}

	[CompilerGenerated]
	public void CJCyD2ymqaD(out SpecialRoutineKind P_0, out string P_1, out int P_2, out ushort P_3, out string P_4)
	{
		P_0 = Kind;
		P_1 = Name;
		P_2 = U2byDf9MiDm();
		P_3 = YCvyJyVVekx();
		P_4 = JrLyJ0PpuPv();
	}

	static SpecialRoutineOption()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		XRwyJMmivqw = new SpecialRoutineOption[4]
		{
			new SpecialRoutineOption(SpecialRoutineKind.NogeOne, "诺格佩勒 · 压 1 PP", 2962, 2682, "暂换萤光业焰，执行后还原技能，并核对乾明四至为 1 PP。需要时自动调整首位，结束后还原队伍。"),
			new SpecialRoutineOption(SpecialRoutineKind.NogeZero, "诺格佩勒 · 压 0 PP", 2962, 2682, "执行原来的乾明四至压 PP 流程，每次施放 3 次；若仍有剩余 PP，结束时会提示。"),
			new SpecialRoutineOption(SpecialRoutineKind.Aodenuo, "钧霆奥德诺 · 防控 PP", 3220, 3383, "执行原来的震引明光专用流程，临时隔离队友，完成后恢复队伍。"),
			new SpecialRoutineOption(SpecialRoutineKind.Elena, "圣湮伊莱娜 · 防控 PP", 2810, 2433, "执行原来的壁立长云三场流程，只操作这里选择的伊莱娜。")
		};
	}

	[CompilerGenerated]
	private bool jCoyD9d6f85(MicroOperationSkill P_0)
	{
		return P_0.Id == YCvyJyVVekx();
	}
}
