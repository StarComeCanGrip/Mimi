using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Combat;

public readonly record struct CombatBar(
    byte Raw)
{

	public bool CanChangeSpirit => (Raw & 1) != 0;

	public bool CanCatch => (Raw & 2) != 0;

	public bool CanUseItem => (Raw & 4) != 0;

	public bool CanEscape => (Raw & 8) != 0;

	public bool CanAttack => (Raw & 0x10) != 0;

	public int EscapeRatio => (Raw >> 5) & 7;

	public bool AllDisabled => Raw == 0;

	public static CombatBar From(int raw)
	{
		return new CombatBar((byte)raw);
	}

	public bool Allows(byte skillType)
	{
		bool result;
		switch (skillType)
		{
		case 4:
			result = CanEscape;
			break;
		case 3:
			result = CanUseItem;
			break;
		default:
			result = true;
			break;
		case 1:
			result = CanAttack;
			break;
		case 2:
			result = CanChangeSpirit;
			break;
		}
		return result;
	}

	public override string ToString()
	{
		DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(47, 7);
		defaultInterpolatedStringHandler.AppendLiteral("0x");
		defaultInterpolatedStringHandler.AppendFormatted(Raw, "X2");
		defaultInterpolatedStringHandler.AppendLiteral("[attack=");
		defaultInterpolatedStringHandler.AppendFormatted(CanAttack);
		defaultInterpolatedStringHandler.AppendLiteral(" item=");
		defaultInterpolatedStringHandler.AppendFormatted(CanUseItem);
		defaultInterpolatedStringHandler.AppendLiteral(" spirit=");
		defaultInterpolatedStringHandler.AppendFormatted(CanChangeSpirit);
		defaultInterpolatedStringHandler.AppendLiteral(" escape=");
		defaultInterpolatedStringHandler.AppendFormatted(CanEscape);
		defaultInterpolatedStringHandler.AppendLiteral(" catch=");
		defaultInterpolatedStringHandler.AppendFormatted(CanCatch);
		defaultInterpolatedStringHandler.AppendLiteral(" ratio=");
		defaultInterpolatedStringHandler.AppendFormatted(EscapeRatio);
		defaultInterpolatedStringHandler.AppendLiteral("]");
		return defaultInterpolatedStringHandler.ToStringAndClear();
	}

	static CombatBar()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

