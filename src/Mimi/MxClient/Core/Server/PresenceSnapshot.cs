using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Server;

public struct PresenceSnapshot : IEquatable<PresenceSnapshot>
{
	[CompilerGenerated]
	private readonly int cEmy2L5sMYL;

	[CompilerGenerated]
	private readonly string tGRy281l6wB;

	[CompilerGenerated]
	private readonly bool bdNy2Ok1euJ;

	[CompilerGenerated]
	private readonly bool aV5y2DStwje;

	[CompilerGenerated]
	private int sJiy2J3kd70;

	public int Scene
	{
		[CompilerGenerated]
		get
		{
			return cEmy2L5sMYL;
		}
		[CompilerGenerated]
		init
		{
			cEmy2L5sMYL = value;
		}
	}

	public string SceneName
	{
		[CompilerGenerated]
		get
		{
			return tGRy281l6wB;
		}
		[CompilerGenerated]
		init
		{
			tGRy281l6wB = value;
		}
	}

	public bool InGame
	{
		[CompilerGenerated]
		get
		{
			return bdNy2Ok1euJ;
		}
		[CompilerGenerated]
		init
		{
			bdNy2Ok1euJ = value;
		}
	}

	public bool InBattle
	{
		[CompilerGenerated]
		get
		{
			return aV5y2DStwje;
		}
		[CompilerGenerated]
		init
		{
			aV5y2DStwje = value;
		}
	}

	public int UptimeSec
	{
		[CompilerGenerated]
		get
		{
			return sJiy2J3kd70;
		}
		[CompilerGenerated]
		set
		{
			sJiy2J3kd70 = value;
		}
	}

	public PresenceSnapshot(int Scene, string SceneName, bool InGame, bool InBattle, int UptimeSec = 0)
	{
		cEmy2L5sMYL = Scene;
		tGRy281l6wB = SceneName;
		bdNy2Ok1euJ = InGame;
		aV5y2DStwje = InBattle;
		sJiy2J3kd70 = UptimeSec;
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("PresenceSnapshot");
		stringBuilder.Append(" { ");
		if (r8Gy25HQ8gw(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool r8Gy25HQ8gw(StringBuilder P_0)
	{
		P_0.Append("Scene = ");
		P_0.Append(Scene.ToString());
		P_0.Append(", SceneName = ");
		P_0.Append((object?)SceneName);
		P_0.Append(", InGame = ");
		P_0.Append(InGame.ToString());
		P_0.Append(", InBattle = ");
		P_0.Append(InBattle.ToString());
		P_0.Append(", UptimeSec = ");
		P_0.Append(UptimeSec.ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(PresenceSnapshot left, PresenceSnapshot right)
	{
		return !(left == right);
	}

	[CompilerGenerated]
	public static bool operator ==(PresenceSnapshot left, PresenceSnapshot right)
	{
		return left.Equals(right);
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (((EqualityComparer<int>.Default.GetHashCode(cEmy2L5sMYL) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(tGRy281l6wB)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(bdNy2Ok1euJ)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(aV5y2DStwje)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(sJiy2J3kd70);
	}

	[CompilerGenerated]
	public override bool Equals(object obj)
	{
		if (obj is PresenceSnapshot)
		{
			return Equals((PresenceSnapshot)obj);
		}
		return false;
	}

	[CompilerGenerated]
	public bool Equals(PresenceSnapshot other)
	{
		if (EqualityComparer<int>.Default.Equals(cEmy2L5sMYL, other.cEmy2L5sMYL) && EqualityComparer<string>.Default.Equals(tGRy281l6wB, other.tGRy281l6wB) && EqualityComparer<bool>.Default.Equals(bdNy2Ok1euJ, other.bdNy2Ok1euJ) && EqualityComparer<bool>.Default.Equals(aV5y2DStwje, other.aV5y2DStwje))
		{
			return EqualityComparer<int>.Default.Equals(sJiy2J3kd70, other.sJiy2J3kd70);
		}
		return false;
	}

	[CompilerGenerated]
	public void Deconstruct(out int Scene, out string SceneName, out bool InGame, out bool InBattle, out int UptimeSec)
	{
		Scene = this.Scene;
		SceneName = this.SceneName;
		InGame = this.InGame;
		InBattle = this.InBattle;
		UptimeSec = this.UptimeSec;
	}

	static PresenceSnapshot()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
