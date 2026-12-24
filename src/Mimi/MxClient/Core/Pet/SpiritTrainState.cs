using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;



namespace MxClient.Core.Pet;

public sealed class SpiritTrainState : IEquatable<SpiritTrainState>
{

	[CompilerGenerated]
	private Type E34yfoFnpn4
	{
		[CompilerGenerated]
		get
		{
			return System.Type.GetTypeFromHandle(typeof(global::MxClient.Core.Pet.SpiritTrainState).TypeHandle);
		}
	}

	public bool Ok { get; init; }

	public string Message { get; init; }

	public int Times { get; init; }

	public int Limit { get; init; }

	public int PetId { get; init; }

	public int Level { get; init; }

	public long CatchTime { get; init; }

	public int Intimacy { get; init; }

	public int Type { get; init; }

	public IReadOnlyList<int> Attrs { get; init; }

	public string Raw { get; init; }

	public SpiritTrainState(bool Ok, string Message, int Times, int Limit, int PetId, int Level, long CatchTime, int Intimacy, int Type, IReadOnlyList<int> Attrs, string Raw = "")
	{
		this.Ok = Ok;
		this.Message = Message;
		this.Times = Times;
		this.Limit = Limit;
		this.PetId = PetId;
		this.Level = Level;
		this.CatchTime = CatchTime;
		this.Intimacy = Intimacy;
		this.Type = Type;
		this.Attrs = Attrs;
		this.Raw = Raw;
	}

	public string Describe()
	{
		return "ok=" + Ok + " times=" + Times + "/" + Limit + " pet=" + PetId + " lv=" + Level + " catch=" + CatchTime + " intimacy=" + Intimacy + " type=" + Type + " attrs=" + string.Join(",", Attrs);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("SpiritTrainState");
		stringBuilder.Append(" { ");
		if (WiDyfG3h1MS(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool WiDyfG3h1MS(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Ok = ");
		P_0.Append(Ok.ToString());
		P_0.Append(", Message = ");
		P_0.Append((object?)Message);
		P_0.Append(", Times = ");
		P_0.Append(Times.ToString());
		P_0.Append(", Limit = ");
		P_0.Append(Limit.ToString());
		P_0.Append(", PetId = ");
		P_0.Append(PetId.ToString());
		P_0.Append(", Level = ");
		P_0.Append(Level.ToString());
		P_0.Append(", CatchTime = ");
		P_0.Append(CatchTime.ToString());
		P_0.Append(", Intimacy = ");
		P_0.Append(Intimacy.ToString());
		P_0.Append(", Type = ");
		P_0.Append(Type.ToString());
		P_0.Append(", Attrs = ");
		P_0.Append(Attrs);
		P_0.Append(", Raw = ");
		P_0.Append((object?)Raw);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(SpiritTrainState? left, SpiritTrainState? right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(SpiritTrainState? left, SpiritTrainState? right)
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
		return ((((((((((EqualityComparer<System.Type>.Default.GetHashCode(E34yfoFnpn4) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(this.Ok)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Message)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Times)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Limit)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.PetId)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Level)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(this.CatchTime)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Intimacy)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Type)) * -1521134295 + EqualityComparer<IReadOnlyList<int>>.Default.GetHashCode(this.Attrs)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Raw);
	}

	[CompilerGenerated]
	public override bool Equals(object? obj)
	{
		return Equals(obj as SpiritTrainState);
	}

	[CompilerGenerated]
	public bool Equals(SpiritTrainState? other)
	{
		if ((object)this != other)
		{
			if ((object)other != null && E34yfoFnpn4 == other.E34yfoFnpn4 && EqualityComparer<bool>.Default.Equals(this.Ok, other.Ok) && EqualityComparer<string>.Default.Equals(this.Message, other.Message) && EqualityComparer<int>.Default.Equals(this.Times, other.Times) && EqualityComparer<int>.Default.Equals(this.Limit, other.Limit) && EqualityComparer<int>.Default.Equals(this.PetId, other.PetId) && EqualityComparer<int>.Default.Equals(this.Level, other.Level) && EqualityComparer<long>.Default.Equals(this.CatchTime, other.CatchTime) && EqualityComparer<int>.Default.Equals(this.Intimacy, other.Intimacy) && EqualityComparer<int>.Default.Equals(this.Type, other.Type) && EqualityComparer<IReadOnlyList<int>>.Default.Equals(this.Attrs, other.Attrs))
			{
				return EqualityComparer<string>.Default.Equals(this.Raw, other.Raw);
			}
			return false;
		}
		return true;
	}

	[CompilerGenerated]
	private SpiritTrainState(SpiritTrainState original)
	{
		this.Ok = original.Ok;
		this.Message = original.Message;
		this.Times = original.Times;
		this.Limit = original.Limit;
		this.PetId = original.PetId;
		this.Level = original.Level;
		this.CatchTime = original.CatchTime;
		this.Intimacy = original.Intimacy;
		this.Type = original.Type;
		this.Attrs = original.Attrs;
		this.Raw = original.Raw;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Ok, out string Message, out int Times, out int Limit, out int PetId, out int Level, out long CatchTime, out int Intimacy, out int Type, out IReadOnlyList<int> Attrs, out string Raw)
	{
		Ok = this.Ok;
		Message = this.Message;
		Times = this.Times;
		Limit = this.Limit;
		PetId = this.PetId;
		Level = this.Level;
		CatchTime = this.CatchTime;
		Intimacy = this.Intimacy;
		Type = this.Type;
		Attrs = this.Attrs;
		Raw = this.Raw;
	}

	static SpiritTrainState()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
