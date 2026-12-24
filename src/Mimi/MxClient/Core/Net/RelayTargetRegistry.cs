using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using Mimi.Deobfuscation;

namespace MxClient.Core.Net;

public static class RelayTargetRegistry
{
	private sealed class Entry : IEquatable<Entry>
	{

		[CompilerGenerated]
		private Type nFs02tAGcg0
		{
			[CompilerGenerated]
			get
			{
				return typeof(Entry);
			}
		}

		public IPEndPoint Target { get; init; }

		[CompilerGenerated]
		private long DCE02NdVyZI;

		public Entry(IPEndPoint P_0, long P_1)
		{
			this.Target = P_0;
			DCE02NdVyZI = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public long vXt02hBxNsE()
		{
			return DCE02NdVyZI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Dce02XsfpFY(long P_0)
		{
			DCE02NdVyZI = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Entry");
			stringBuilder.Append(" { ");
			if (BEG02jQ9HGj(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool BEG02jQ9HGj(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Target = ");
			P_0.Append(Target);
			P_0.Append(", ExpireAt = ");
			P_0.Append(vXt02hBxNsE().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Entry? P_0, Entry? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Entry? P_0, Entry? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(nFs02tAGcg0) * -1521134295 + EqualityComparer<IPEndPoint>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(DCE02NdVyZI);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Entry);
		}

		[CompilerGenerated]
		public bool Equals(Entry? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && nFs02tAGcg0 == P_0.nFs02tAGcg0 && EqualityComparer<IPEndPoint>.Default.Equals(this.Target, P_0.Target))
				{
					return EqualityComparer<long>.Default.Equals(DCE02NdVyZI, P_0.DCE02NdVyZI);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Entry zTd02Zhii8r()
		{
			return new Entry(this);
		}

		[CompilerGenerated]
		private Entry(Entry P_0)
		{
			this.Target = P_0.Target;
			DCE02NdVyZI = P_0.DCE02NdVyZI;
		}

		[CompilerGenerated]
		public void Ah502UZTKaL(out IPEndPoint P_0, out long P_1)
		{
			P_0 = Target;
			P_1 = vXt02hBxNsE();
		}

		static Entry()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly ConcurrentDictionary<int, Entry> n2MgPHEg016;

	private static long KPTgP03Bw2b;

	private static long IKqgPEnYrEG;

	private static long pRggPuUhpb9;

	private static long HAFgPKgr6lA;

	public const int DefaultTtlMs = 10000;

	public static long Registered => Interlocked.Read(in KPTgP03Bw2b);

	public static long Resolved => Interlocked.Read(in IKqgPEnYrEG);

	public static long Missed => Interlocked.Read(in pRggPuUhpb9);

	public static long Expired => Interlocked.Read(in HAFgPKgr6lA);

	public static int Count => n2MgPHEg016.Count;

	public static string Diag => $"reg={Registered} hit={Resolved} miss={Missed} exp={Expired} live={Count}";

	public static void Register(int clientPort, IPEndPoint target, int ttlMs = 10000)
	{
		if (clientPort > 0 && clientPort <= 65535 && target != null)
		{
			n2MgPHEg016[clientPort] = new Entry(target, Environment.TickCount64 + Math.Max(1000, ttlMs));
			Interlocked.Increment(ref KPTgP03Bw2b);
		}
	}

	public static IPEndPoint? Resolve(IPEndPoint client)
	{
		if (client == null)
		{
			return null;
		}
		if (!n2MgPHEg016.TryRemove(client.Port, out var value))
		{
			Interlocked.Increment(ref pRggPuUhpb9);
			return null;
		}
		if (value.vXt02hBxNsE() >= Environment.TickCount64)
		{
			Interlocked.Increment(ref IKqgPEnYrEG);
			return value.Target;
		}
		Interlocked.Increment(ref HAFgPKgr6lA);
		Interlocked.Increment(ref pRggPuUhpb9);
		return null;
	}

	public static void Forget(int clientPort)
	{
		if (clientPort > 0)
		{
			n2MgPHEg016.TryRemove(clientPort, out var _);
		}
	}

	public static void Clear()
	{
		n2MgPHEg016.Clear();
		Interlocked.Exchange(ref KPTgP03Bw2b, 0L);
		Interlocked.Exchange(ref IKqgPEnYrEG, 0L);
		Interlocked.Exchange(ref pRggPuUhpb9, 0L);
		Interlocked.Exchange(ref HAFgPKgr6lA, 0L);
	}

	static RelayTargetRegistry()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		n2MgPHEg016 = new ConcurrentDictionary<int, Entry>();
	}
}
