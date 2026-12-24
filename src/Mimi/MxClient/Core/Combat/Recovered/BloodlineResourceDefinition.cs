using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Mimi.Deobfuscation;
using MxClient.Core.Combat;


namespace MxClient.Core.Combat.Recovered;

internal sealed class BloodlineResourceDefinition
{
	private static readonly Dictionary<string, BloodlineResourceDefinition> VubHunPWQ4x;

	internal static readonly BloodlineResourceDefinition nhnHuaetvGU;

	internal static readonly BloodlineResourceDefinition wQLHu3WNZbR;

	internal static readonly BloodlineResourceDefinition zr3HuVC7tb8;

	internal static readonly BloodlineResourceDefinition y2MHulPaEpt;

	internal static readonly BloodlineResourceDefinition CllHuILeIBo;

	[CompilerGenerated]
	private readonly string WyJHuWSTlqr;

	internal string Name { get; }

	[CompilerGenerated]
	private readonly string k6pHuvFZs7X;

	[CompilerGenerated]
	private readonly bool cfIHuBc94Gn;

	[SpecialName]
	internal static IEnumerable<BloodlineResourceDefinition> Hx9HuDf9LLZ()
	{
		return VubHunPWQ4x.Values;
	}

	internal static bool kOXHuLBd9Cf(string? P_0)
	{
		if (P_0 != null && VubHunPWQ4x.TryGetValue(P_0, out BloodlineResourceDefinition value))
		{
			return value.nsPHuFAjXck();
		}
		return false;
	}

	[SpecialName]
	[CompilerGenerated]
	internal string SXJHudiFyaj()
	{
		return WyJHuWSTlqr;
	}

	[SpecialName]
	[CompilerGenerated]
	internal string PDHHueyuR23()
	{
		return k6pHuvFZs7X;
	}

	[SpecialName]
	[CompilerGenerated]
	internal bool nsPHuFAjXck()
	{
		return cfIHuBc94Gn;
	}

	private BloodlineResourceDefinition(string P_0, string P_1, string P_2, bool P_3)
	{
		WyJHuWSTlqr = P_0;
		this.Name = P_1;
		k6pHuvFZs7X = P_2;
		cfIHuBc94Gn = P_3;
		VubHunPWQ4x.Add(P_0, this);
	}

	private static BloodlineResourceDefinition FlFHu8G8Sls(string P_0, string P_1, string P_2)
	{
		return new BloodlineResourceDefinition(P_0, P_1, P_2, true);
	}

	private static BloodlineResourceDefinition Target(string key, string name, string description)
	{
		return new BloodlineResourceDefinition(key, name, description, false);
	}

	internal TalentDisplayMark eKjHuOQIt5J(string P_0, string P_1, string? count = null, MarkOrigin P_3 = MarkOrigin.Unspecified)
	{
		return new TalentDisplayMark(SXJHudiFyaj(), P_0, count, nsPHuFAjXck(), P_1)
		{
			Origin = P_3
		};
	}

	static BloodlineResourceDefinition()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		VubHunPWQ4x = new Dictionary<string, BloodlineResourceDefinition>(StringComparer.Ordinal);
		nhnHuaetvGU = FlFHu8G8Sls("sly_layers", "狡黠", "已觉醒狡黠血脉的宠物持有的印记。");
		wQLHu3WNZbR = FlFHu8G8Sls("gold_spirit", "灵力", "独脚金颀（独角金颀）的灵曜血脉所积累的灵力。");
		zr3HuVC7tb8 = FlFHu8G8Sls("sun_layers", "炎阳", "骁勇炎阳自身持有的炎阳层数。");
		y2MHulPaEpt = FlFHu8G8Sls("jinyao_sleep", "寐与寤", "锦瑶血脉的寐和寤计数。");
		CllHuILeIBo = Target("xuanwu_reversal", "逆转", "逆天玄武的断彖施加给对手，每只宠物最多8层。");
	}
}
