using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Security.Deobfuscation;



namespace Mimi.Security.Licensing;

public sealed class LicenseDecision : IEquatable<LicenseDecision>
{

	[CompilerGenerated]
	private Type r0JGl7nHfM
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::Mimi.Security.Licensing.LicenseDecision).TypeHandle);
		}
	}

	public LicenseStatus Status { get; init; }

	public string Reason { get; init; }

	public bool AllowLaunch { get; init; }

	public bool AllowOnlineRecovery { get; init; }

	public bool RequiresRevalidation { get; init; }

	public int DaysLeft { get; init; }

	public long EffectiveNowUnix { get; init; }

	public IReadOnlyList<string> Notes { get; init; }

	public bool IsHealthy
	{
		get
		{
			LicenseStatus status = Status;
			if ((uint)status <= 1u)
			{
				int num = 9;
				bool result = default(bool);
				while (true)
				{
					switch (num)
					{
					case 989:
						break;
					default:
						return result;
					case 9:
						return true;
					}
				}
			}
			return false;
		}
	}

	public LicenseDecision(LicenseStatus Status, string Reason, bool AllowLaunch, bool AllowOnlineRecovery, bool RequiresRevalidation, int DaysLeft, long EffectiveNowUnix, IReadOnlyList<string> Notes)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = Status;
		this.Reason = Reason;
		this.AllowLaunch = AllowLaunch;
		this.AllowOnlineRecovery = AllowOnlineRecovery;
		this.RequiresRevalidation = RequiresRevalidation;
		this.DaysLeft = DaysLeft;
		this.EffectiveNowUnix = EffectiveNowUnix;
		this.Notes = Notes;
	}

	public string Describe()
	{
		return Status.ToString() + (string.IsNullOrEmpty(Reason) ? "" : (" (" + Reason + ")"));
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("LicenseDecision");
		stringBuilder.Append(" { ");
		if (Eb4GRfrEhE(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Eb4GRfrEhE(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Status = ");
		P_0.Append(Status.ToString());
		P_0.Append(", Reason = ");
		P_0.Append((object?)Reason);
		P_0.Append(", AllowLaunch = ");
		P_0.Append(AllowLaunch.ToString());
		P_0.Append(", AllowOnlineRecovery = ");
		P_0.Append(AllowOnlineRecovery.ToString());
		P_0.Append(", RequiresRevalidation = ");
		P_0.Append(RequiresRevalidation.ToString());
		P_0.Append(", DaysLeft = ");
		P_0.Append(DaysLeft.ToString());
		P_0.Append(", EffectiveNowUnix = ");
		P_0.Append(EffectiveNowUnix.ToString());
		P_0.Append(", Notes = ");
		P_0.Append(Notes);
		P_0.Append(", IsHealthy = ");
		P_0.Append(IsHealthy.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(LicenseDecision? left, LicenseDecision? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(LicenseDecision? left, LicenseDecision? right)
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
		return (((((((EqualityComparer<Type>.Default.GetHashCode(r0JGl7nHfM) * -1521134295 + EqualityComparer<LicenseStatus>.Default.GetHashCode(this.Status)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Reason)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.AllowLaunch)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.AllowOnlineRecovery)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.RequiresRevalidation)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.DaysLeft)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.EffectiveNowUnix)) * -1521134295 + EqualityComparer<IReadOnlyList<string>>.Default.GetHashCode(this.Notes);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as LicenseDecision);
	}

	[CompilerGenerated]
	public bool Equals(LicenseDecision? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && r0JGl7nHfM == other.r0JGl7nHfM && EqualityComparer<LicenseStatus>.Default.Equals(this.Status, other.Status) && EqualityComparer<string>.Default.Equals(this.Reason, other.Reason) && EqualityComparer<bool>.Default.Equals(this.AllowLaunch, other.AllowLaunch) && EqualityComparer<bool>.Default.Equals(this.AllowOnlineRecovery, other.AllowOnlineRecovery) && EqualityComparer<bool>.Default.Equals(this.RequiresRevalidation, other.RequiresRevalidation) && EqualityComparer<int>.Default.Equals(this.DaysLeft, other.DaysLeft) && EqualityComparer<long>.Default.Equals(this.EffectiveNowUnix, other.EffectiveNowUnix))
			{
				return EqualityComparer<IReadOnlyList<string>>.Default.Equals(this.Notes, other.Notes);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private LicenseDecision(LicenseDecision original)
	{
		SecurityRuntimeInitializationStub.meGW3LfG2Y();
		this.Status = original.Status;
		this.Reason = original.Reason;
		this.AllowLaunch = original.AllowLaunch;
		this.AllowOnlineRecovery = original.AllowOnlineRecovery;
		this.RequiresRevalidation = original.RequiresRevalidation;
		this.DaysLeft = original.DaysLeft;
		this.EffectiveNowUnix = original.EffectiveNowUnix;
		this.Notes = original.Notes;
	}

	[CompilerGenerated]
	public void Deconstruct(out LicenseStatus Status, out string Reason, out bool AllowLaunch, out bool AllowOnlineRecovery, out bool RequiresRevalidation, out int DaysLeft, out long EffectiveNowUnix, out IReadOnlyList<string> Notes)
	{
		Status = this.Status;
		Reason = this.Reason;
		AllowLaunch = this.AllowLaunch;
		AllowOnlineRecovery = this.AllowOnlineRecovery;
		RequiresRevalidation = this.RequiresRevalidation;
		DaysLeft = this.DaysLeft;
		EffectiveNowUnix = this.EffectiveNowUnix;
		Notes = this.Notes;
	}

	static LicenseDecision()
	{
		SecurityObfuscationRuntime.PYHwOQkJ5s();
	}
}
