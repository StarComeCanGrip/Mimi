using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Server;

public sealed class ServerLicenseResult : IEquatable<ServerLicenseResult>
{

	[CompilerGenerated]
	private Type pxuy9OlmkmU
	{
		[CompilerGenerated]
		get
		{
			return typeof(ServerLicenseResult);
		}
	}

	public bool Valid { get; init; }

	public string Reason { get; init; }

	public string Message { get; init; }

	public ServerLicenseState? State { get; init; }

	public bool Terminate { get; init; }

	public bool Blacklisted { get; init; }

	public int KickEpoch { get; init; }

	public bool OfflineGrace
	{
		get
		{
			if (Valid)
			{
				return Reason == "OFFLINE_GRACE";
			}
			return false;
		}
	}

	public ServerLicenseResult(bool Valid, string Reason, string Message, ServerLicenseState? State, bool Terminate = false, bool Blacklisted = false, int KickEpoch = 0)
	{
		this.Valid = Valid;
		this.Reason = Reason;
		this.Message = Message;
		this.State = State;
		this.Terminate = Terminate;
		this.Blacklisted = Blacklisted;
		this.KickEpoch = KickEpoch;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("ServerLicenseResult");
		stringBuilder.Append(" { ");
		if (z3Fy9LLUGEc(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool z3Fy9LLUGEc(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Valid = ");
		P_0.Append(Valid.ToString());
		P_0.Append(", Reason = ");
		P_0.Append((object?)Reason);
		P_0.Append(", Message = ");
		P_0.Append((object?)Message);
		P_0.Append(", State = ");
		P_0.Append(State);
		P_0.Append(", Terminate = ");
		P_0.Append(Terminate.ToString());
		P_0.Append(", Blacklisted = ");
		P_0.Append(Blacklisted.ToString());
		P_0.Append(", KickEpoch = ");
		P_0.Append(KickEpoch.ToString());
		P_0.Append(", OfflineGrace = ");
		P_0.Append(OfflineGrace.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(ServerLicenseResult? left, ServerLicenseResult? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(ServerLicenseResult? left, ServerLicenseResult? right)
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
		return ((((((EqualityComparer<Type>.Default.GetHashCode(pxuy9OlmkmU) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Valid)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Reason)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Message)) * -1521134295 + EqualityComparer<ServerLicenseState>.Default.GetHashCode(this.State)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Terminate)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Blacklisted)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.KickEpoch);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as ServerLicenseResult);
	}

	[CompilerGenerated]
	public bool Equals(ServerLicenseResult? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && pxuy9OlmkmU == other.pxuy9OlmkmU && EqualityComparer<bool>.Default.Equals(this.Valid, other.Valid) && EqualityComparer<string>.Default.Equals(this.Reason, other.Reason) && EqualityComparer<string>.Default.Equals(this.Message, other.Message) && EqualityComparer<ServerLicenseState>.Default.Equals(this.State, other.State) && EqualityComparer<bool>.Default.Equals(this.Terminate, other.Terminate) && EqualityComparer<bool>.Default.Equals(this.Blacklisted, other.Blacklisted))
			{
				return EqualityComparer<int>.Default.Equals(this.KickEpoch, other.KickEpoch);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private ServerLicenseResult(ServerLicenseResult original)
	{
		this.Valid = original.Valid;
		this.Reason = original.Reason;
		this.Message = original.Message;
		this.State = original.State;
		this.Terminate = original.Terminate;
		this.Blacklisted = original.Blacklisted;
		this.KickEpoch = original.KickEpoch;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Valid, out string Reason, out string Message, out ServerLicenseState? State, out bool Terminate, out bool Blacklisted, out int KickEpoch)
	{
		Valid = this.Valid;
		Reason = this.Reason;
		Message = this.Message;
		State = this.State;
		Terminate = this.Terminate;
		Blacklisted = this.Blacklisted;
		KickEpoch = this.KickEpoch;
	}

	static ServerLicenseResult()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
