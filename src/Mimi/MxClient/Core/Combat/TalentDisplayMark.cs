using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Combat;

public sealed class TalentDisplayMark : IEquatable<TalentDisplayMark>
{

	[CompilerGenerated]
	private Type CMxHOKTEZQO
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Combat.TalentDisplayMark).TypeHandle);
		}
	}

	public string Key { get; set; }

	public string Tip { get; set; }

	public string? Count { get; set; }

	public bool HoverOnly { get; init; }

	public string? Summary { get; set; }

	public MarkOrigin Origin { get; init; }

	public bool FlatHealingReduction { get; init; }

	public TimeWheelProgress? TimeWheel { get; init; }

	public PanlongMechanics.Readout? Panlong { get; init; }

	public uint HealingSourceUin { get; init; }

	public byte HealingSourceIndex { get; init; }

	public uint HealingExpiresAfterSourceAction { get; init; }

	public bool HealingPreviewHidden { get; init; }

	public string? HealingPreviewCount { get; set; }

	public string? HealingPreviewName { get; init; }

	public bool ExclusiveDaylightRate { get; init; }

	public TalentDisplayMark(string Key, string Tip, string? Count = null, bool HoverOnly = true, string? Summary = null)
	{
		this.Key = Key;
		this.Tip = Tip;
		this.Count = Count;
		this.HoverOnly = HoverOnly;
		this.Summary = Summary;
	}

	public bool HiddenByHealingRate(bool rateKnown)
	{
		if (Key == "healing_down" && rateKnown)
		{
			return !FlatHealingReduction;
		}
		return false;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("TalentDisplayMark");
		stringBuilder.Append(" { ");
		if (zgqHOEpGXnc(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool zgqHOEpGXnc(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Key = ");
		P_0.Append((object?)Key);
		P_0.Append(", Tip = ");
		P_0.Append((object?)Tip);
		P_0.Append(", Count = ");
		P_0.Append((object?)Count);
		P_0.Append(", HoverOnly = ");
		P_0.Append(HoverOnly.ToString());
		P_0.Append(", Summary = ");
		P_0.Append((object?)Summary);
		P_0.Append(", Origin = ");
		P_0.Append(Origin.ToString());
		P_0.Append(", FlatHealingReduction = ");
		P_0.Append(FlatHealingReduction.ToString());
		P_0.Append(", TimeWheel = ");
		P_0.Append(TimeWheel);
		P_0.Append(", Panlong = ");
		P_0.Append(Panlong);
		P_0.Append(", HealingSourceUin = ");
		P_0.Append(HealingSourceUin.ToString());
		P_0.Append(", HealingSourceIndex = ");
		P_0.Append(HealingSourceIndex.ToString());
		P_0.Append(", HealingExpiresAfterSourceAction = ");
		P_0.Append(HealingExpiresAfterSourceAction.ToString());
		P_0.Append(", HealingPreviewHidden = ");
		P_0.Append(HealingPreviewHidden.ToString());
		P_0.Append(", HealingPreviewCount = ");
		P_0.Append((object?)HealingPreviewCount);
		P_0.Append(", HealingPreviewName = ");
		P_0.Append((object?)HealingPreviewName);
		P_0.Append(", ExclusiveDaylightRate = ");
		P_0.Append(ExclusiveDaylightRate.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(TalentDisplayMark? left, TalentDisplayMark? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(TalentDisplayMark? left, TalentDisplayMark? right)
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
		return (((((((((((((((EqualityComparer<Type>.Default.GetHashCode(CMxHOKTEZQO) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Key)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Tip)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Count)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.HoverOnly)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Summary)) * -1521134295 + EqualityComparer<MarkOrigin>.Default.GetHashCode(this.Origin)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.FlatHealingReduction)) * -1521134295 + EqualityComparer<TimeWheelProgress>.Default.GetHashCode(this.TimeWheel)) * -1521134295 + EqualityComparer<PanlongMechanics.Readout>.Default.GetHashCode(this.Panlong)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.HealingSourceUin)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(this.HealingSourceIndex)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.HealingExpiresAfterSourceAction)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.HealingPreviewHidden)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.HealingPreviewCount)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.HealingPreviewName)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.ExclusiveDaylightRate);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as TalentDisplayMark);
	}

	[CompilerGenerated]
	public bool Equals(TalentDisplayMark? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && CMxHOKTEZQO == other.CMxHOKTEZQO && EqualityComparer<string>.Default.Equals(this.Key, other.Key) && EqualityComparer<string>.Default.Equals(this.Tip, other.Tip) && EqualityComparer<string>.Default.Equals(this.Count, other.Count) && EqualityComparer<bool>.Default.Equals(this.HoverOnly, other.HoverOnly) && EqualityComparer<string>.Default.Equals(this.Summary, other.Summary) && EqualityComparer<MarkOrigin>.Default.Equals(this.Origin, other.Origin))
			{
				if (EqualityComparer<bool>.Default.Equals(this.FlatHealingReduction, other.FlatHealingReduction) && EqualityComparer<TimeWheelProgress>.Default.Equals(this.TimeWheel, other.TimeWheel) && EqualityComparer<PanlongMechanics.Readout>.Default.Equals(this.Panlong, other.Panlong) && EqualityComparer<uint>.Default.Equals(this.HealingSourceUin, other.HealingSourceUin) && EqualityComparer<byte>.Default.Equals(this.HealingSourceIndex, other.HealingSourceIndex) && EqualityComparer<uint>.Default.Equals(this.HealingExpiresAfterSourceAction, other.HealingExpiresAfterSourceAction) && EqualityComparer<bool>.Default.Equals(this.HealingPreviewHidden, other.HealingPreviewHidden) && EqualityComparer<string>.Default.Equals(this.HealingPreviewCount, other.HealingPreviewCount) && EqualityComparer<string>.Default.Equals(this.HealingPreviewName, other.HealingPreviewName))
				{
					return EqualityComparer<bool>.Default.Equals(this.ExclusiveDaylightRate, other.ExclusiveDaylightRate);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private TalentDisplayMark(TalentDisplayMark original)
	{
		this.Key = original.Key;
		this.Tip = original.Tip;
		this.Count = original.Count;
		this.HoverOnly = original.HoverOnly;
		this.Summary = original.Summary;
		this.Origin = original.Origin;
		this.FlatHealingReduction = original.FlatHealingReduction;
		this.TimeWheel = original.TimeWheel;
		this.Panlong = original.Panlong;
		this.HealingSourceUin = original.HealingSourceUin;
		this.HealingSourceIndex = original.HealingSourceIndex;
		this.HealingExpiresAfterSourceAction = original.HealingExpiresAfterSourceAction;
		this.HealingPreviewHidden = original.HealingPreviewHidden;
		this.HealingPreviewCount = original.HealingPreviewCount;
		this.HealingPreviewName = original.HealingPreviewName;
		this.ExclusiveDaylightRate = original.ExclusiveDaylightRate;
	}

	[CompilerGenerated]
	public void Deconstruct(out string Key, out string Tip, out string? Count, out bool HoverOnly, out string? Summary)
	{
		Key = this.Key;
		Tip = this.Tip;
		Count = this.Count;
		HoverOnly = this.HoverOnly;
		Summary = this.Summary;
	}

	static TalentDisplayMark()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}

	public TalentDisplayMark Clone() => new TalentDisplayMark(this);
}
