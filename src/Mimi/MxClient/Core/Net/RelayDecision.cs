using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;


namespace MxClient.Core.Net;

public readonly struct RelayDecision : IEquatable<RelayDecision>
{
	[CompilerGenerated]
	private readonly bool ndSgbhS3chO;

	[CompilerGenerated]
	private readonly IReadOnlyList<Adf.Frame>? KHSgbXxjJsI;

	[CompilerGenerated]
	private readonly IReadOnlyList<Adf.Frame>? JM5gbRAftVf;

	public bool Forward
	{
		[CompilerGenerated]
		get
		{
			return ndSgbhS3chO;
		}
		[CompilerGenerated]
		init
		{
			ndSgbhS3chO = value;
		}
	}

	public IReadOnlyList<Adf.Frame>? ToClient
	{
		[CompilerGenerated]
		get
		{
			return KHSgbXxjJsI;
		}
		[CompilerGenerated]
		init
		{
			KHSgbXxjJsI = value;
		}
	}

	public IReadOnlyList<Adf.Frame>? ToServer
	{
		[CompilerGenerated]
		get
		{
			return JM5gbRAftVf;
		}
		[CompilerGenerated]
		init
		{
			JM5gbRAftVf = value;
		}
	}

	public static RelayDecision Pass => new RelayDecision(Forward: true, null, null);

	public static RelayDecision Drop => new RelayDecision(Forward: false, null, null);

	public RelayDecision(bool Forward, IReadOnlyList<Adf.Frame>? ToClient, IReadOnlyList<Adf.Frame>? ToServer)
	{
		ndSgbhS3chO = Forward;
		KHSgbXxjJsI = ToClient;
		JM5gbRAftVf = ToServer;
	}

	public static RelayDecision Replace(Adf.Frame toClient)
	{
		return new RelayDecision(Forward: false, new Adf.Frame[1] { toClient }, null);
	}

	public static RelayDecision ForwardWith(params Adf.Frame[] toServer)
	{
		return new RelayDecision(Forward: true, null, (toServer.Length == 0) ? null : toServer);
	}

	public static RelayDecision ForwardWithClient(params Adf.Frame[] toClient)
	{
		return new RelayDecision(Forward: true, (toClient.Length == 0) ? null : toClient, null);
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("RelayDecision");
		stringBuilder.Append(" { ");
		if (Q5ogbCbLlur(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Q5ogbCbLlur(StringBuilder P_0)
	{
		P_0.Append("Forward = ");
		P_0.Append(Forward.ToString());
		P_0.Append(", ToClient = ");
		P_0.Append(ToClient);
		P_0.Append(", ToServer = ");
		P_0.Append(ToServer);
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(RelayDecision left, RelayDecision right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(RelayDecision left, RelayDecision right)
	{
		return left.Equals(right);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<bool>.Default.GetHashCode(ndSgbhS3chO) * -1521134295 + EqualityComparer<IReadOnlyList<Adf.Frame>>.Default.GetHashCode(KHSgbXxjJsI)) * -1521134295 + EqualityComparer<IReadOnlyList<Adf.Frame>>.Default.GetHashCode(JM5gbRAftVf);
	}

	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		if (obj is RelayDecision)
		{
			return Equals((RelayDecision)obj);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(RelayDecision other)
	{
		if (EqualityComparer<bool>.Default.Equals(ndSgbhS3chO, other.ndSgbhS3chO) && EqualityComparer<IReadOnlyList<Adf.Frame>>.Default.Equals(KHSgbXxjJsI, other.KHSgbXxjJsI))
		{
			return EqualityComparer<IReadOnlyList<Adf.Frame>>.Default.Equals(JM5gbRAftVf, other.JM5gbRAftVf);
		}
		return false;
	}

	[CompilerGenerated]
	public void Deconstruct(out bool Forward, out IReadOnlyList<Adf.Frame>? ToClient, out IReadOnlyList<Adf.Frame>? ToServer)
	{
		Forward = this.Forward;
		ToClient = this.ToClient;
		ToServer = this.ToServer;
	}

	static RelayDecision()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
