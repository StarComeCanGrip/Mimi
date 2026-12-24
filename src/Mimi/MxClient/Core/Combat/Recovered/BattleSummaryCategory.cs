using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat.Recovered;

internal sealed class BattleSummaryCategory : IEquatable<BattleSummaryCategory>
{
	[CompilerGenerated]
	private  string DWCHIgvpfFu;

	[CompilerGenerated]
	private Type Pr2HlAh9Lia
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.Recovered.BattleSummaryCategory).TypeHandle);
		}
	}

	public string Name { get; init; }

	public BattleSummaryCategory(string P_0, string P_1)
	{
		DWCHIgvpfFu = P_0;
		this.Name = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public string CNyHl1fuFbJ()
	{
		return DWCHIgvpfFu;
	}

	[SpecialName]
	[CompilerGenerated]
	public void dBSHlfP1nXh(string P_0)
	{
		DWCHIgvpfFu = P_0;
	}

	public override string ToString()
	{
		return Name;
	}

	[CompilerGenerated]
	private bool oZmHlkdeO5N(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Key = ");
		P_0.Append((object?)CNyHl1fuFbJ());
		P_0.Append(", Name = ");
		P_0.Append((object?)Name);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BattleSummaryCategory? P_0, BattleSummaryCategory? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(BattleSummaryCategory? P_0, BattleSummaryCategory? P_1)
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
		return (EqualityComparer<Type>.Default.GetHashCode(Pr2HlAh9Lia) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(DWCHIgvpfFu)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Name);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as BattleSummaryCategory);
	}

	[CompilerGenerated]
	public bool Equals(BattleSummaryCategory? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 != null && Pr2HlAh9Lia == P_0.Pr2HlAh9Lia && EqualityComparer<string>.Default.Equals(DWCHIgvpfFu, P_0.DWCHIgvpfFu))
			{
				return EqualityComparer<string>.Default.Equals(this.Name, P_0.Name);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	public BattleSummaryCategory TRcHlpULM8H()
	{
		return new BattleSummaryCategory(this);
	}

	[CompilerGenerated]
	private BattleSummaryCategory(BattleSummaryCategory P_0)
	{
		DWCHIgvpfFu = P_0.DWCHIgvpfFu;
		this.Name = P_0.Name;
	}

	[CompilerGenerated]
	public void NpHHlsLNEiV(out string P_0, out string P_1)
	{
		P_0 = CNyHl1fuFbJ();
		P_1 = Name;
	}

	static BattleSummaryCategory()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
