using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.UI;

internal sealed record RoutinePreferences
{
	[CompilerGenerated]
	private Type EqualityContract
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.UI.RoutinePreferences).TypeHandle);
		}
	}

	public bool SpecialTab { get; init; }

	public CommonRoutineChoice? Common { get; init; }

	public SpecialRoutineChoice? Special { get; init; }

	public RoutinePreferences(bool SpecialTab = false, CommonRoutineChoice? Common = null, SpecialRoutineChoice? Special = null)
	{
		this.SpecialTab = SpecialTab;
		this.Common = Common;
		this.Special = Special;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RoutinePreferences");
		stringBuilder.Append(" { ");
		if (PrintMembers(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool PrintMembers(StringBuilder builder)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		builder.Append("SpecialTab = ");
		builder.Append(SpecialTab.ToString());
		builder.Append(", Common = ");
		builder.Append(Common);
		builder.Append(", Special = ");
		builder.Append(Special);
		return true;
	}

	[CompilerGenerated]
	private RoutinePreferences(RoutinePreferences original)
	{
		SpecialTab = original.SpecialTab;
		Common = original.Common;
		Special = original.Special;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool SpecialTab, out CommonRoutineChoice? Common, out SpecialRoutineChoice? Special)
	{
		SpecialTab = this.SpecialTab;
		Common = this.Common;
		Special = this.Special;
	}

	static RoutinePreferences()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
