using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Data.Update;

public sealed class UpdateCheck : IEquatable<UpdateCheck>
{

	[CompilerGenerated]
	private Type LdPgLj2NdAc
	{
		[CompilerGenerated]
		get
		{
			return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Data.Update.UpdateCheck).TypeHandle);
		}
	}

	public CheckOutcome Outcome { get; init; }

	public RemoteValidators Validators { get; init; }

	public byte[]? Body { get; init; }

	public int StatusCode { get; init; }

	public UpdateCheck(CheckOutcome Outcome, RemoteValidators Validators, byte[]? Body, int StatusCode)
	{
		this.Outcome = Outcome;
		this.Validators = Validators;
		this.Body = Body;
		this.StatusCode = StatusCode;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("UpdateCheck");
		stringBuilder.Append(" { ");
		if (cxZgLvkOt9K(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool cxZgLvkOt9K(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Outcome = ");
		P_0.Append(Outcome.ToString());
		P_0.Append(", Validators = ");
		P_0.Append(Validators);
		P_0.Append(", Body = ");
		P_0.Append(Body);
		P_0.Append(", StatusCode = ");
		P_0.Append(StatusCode.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(UpdateCheck? left, UpdateCheck? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(UpdateCheck? left, UpdateCheck? right)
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
		return (((EqualityComparer<Type>.Default.GetHashCode(LdPgLj2NdAc) * -1521134295 + EqualityComparer<CheckOutcome>.Default.GetHashCode(this.Outcome)) * -1521134295 + EqualityComparer<RemoteValidators>.Default.GetHashCode(this.Validators)) * -1521134295 + EqualityComparer<byte[]>.Default.GetHashCode(this.Body)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.StatusCode);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as UpdateCheck);
	}

	[CompilerGenerated]
	public bool Equals(UpdateCheck? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && LdPgLj2NdAc == other.LdPgLj2NdAc)
			{
				if (EqualityComparer<CheckOutcome>.Default.Equals(this.Outcome, other.Outcome) && EqualityComparer<RemoteValidators>.Default.Equals(this.Validators, other.Validators) && EqualityComparer<byte[]>.Default.Equals(this.Body, other.Body))
				{
					return EqualityComparer<int>.Default.Equals(this.StatusCode, other.StatusCode);
				}
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private UpdateCheck(UpdateCheck original)
	{
		this.Outcome = original.Outcome;
		this.Validators = original.Validators;
		this.Body = original.Body;
		this.StatusCode = original.StatusCode;
	}

	[CompilerGenerated]
	public void Deconstruct(out CheckOutcome Outcome, out RemoteValidators Validators, out byte[]? Body, out int StatusCode)
	{
		Outcome = this.Outcome;
		Validators = this.Validators;
		Body = this.Body;
		StatusCode = this.StatusCode;
	}

	static UpdateCheck()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
