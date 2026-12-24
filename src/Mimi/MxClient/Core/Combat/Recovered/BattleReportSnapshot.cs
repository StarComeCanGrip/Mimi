using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat.Recovered;

internal sealed class BattleReportSnapshot : IEquatable<BattleReportSnapshot>
{

	[CompilerGenerated]
	private Type e1rgeaYPKTw
	{
		[CompilerGenerated]
		get
		{
			return typeof(BattleReportSnapshot);
		}
	}

	public IReadOnlyList<(int, string)> kJDgelUZM5Q { get; init; }

	[CompilerGenerated]
	private bool a0cgeBqZ8Ia;

	public BattleReportSnapshot(IReadOnlyList<(int, string)> Lines, bool P_1)
	{
		this.kJDgelUZM5Q = Lines;
		a0cgeBqZ8Ia = P_1;
	}

	[SpecialName]
	[CompilerGenerated]
	public bool JJpgeI9tyuP()
	{
		return a0cgeBqZ8Ia;
	}

	[SpecialName]
	[CompilerGenerated]
	public void yuTgeWR4CxB(bool P_0)
	{
		a0cgeBqZ8Ia = P_0;
	}

	internal static BattleReportSnapshot? UAwgeeFQk8r(BattleBroadcast P_0, int? P_1 = null)
	{
		BattleBroadcast.ExportSnapshot exportSnapshot = P_0.guigDw1kyHU(P_1);
		if ((object)exportSnapshot == null)
		{
			return null;
		}
		List<(int, string)> list = new List<(int, string)>(exportSnapshot.hItEbOCDInV.Length);
		(int, string)[] hItEbOCDInV = exportSnapshot.hItEbOCDInV;
		for (int i = 0; i < hItEbOCDInV.Length; i++)
		{
			var (num, text) = hItEbOCDInV[i];
			if (num <= 0 || !(text == $"===Round:{num}==="))
			{
				string text2 = $"[Round-{num}] ";
				string text4;
				if (num > 0 && text.StartsWith(text2, StringComparison.Ordinal))
				{
					string text3 = text;
					int length = text2.Length;
					text4 = text3.Substring(length, text3.Length - length);
				}
				else
				{
					text4 = text;
				}
				string item = text4;
				list.Add((num, item));
			}
		}
		return new BattleReportSnapshot(list, exportSnapshot.dIxEbDUMerR());
	}

	[CompilerGenerated]
	public override string ToString()
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("BattleReportSnapshot");
		stringBuilder.Append(" { ");
		if (Oexgei6SNqV(stringBuilder))
		{
			stringBuilder.Append(' ');
		}
		stringBuilder.Append('}');
		return stringBuilder.ToString();
	}

	[CompilerGenerated]
	private bool Oexgei6SNqV(StringBuilder P_0)
	{
		RuntimeHelpers.EnsureSufficientExecutionStack();
		P_0.Append("Lines = ");
		P_0.Append(kJDgelUZM5Q);
		P_0.Append(", Finished = ");
		P_0.Append(JJpgeI9tyuP().ToString());
		return true;
	}

	[CompilerGenerated]
	public static bool operator !=(BattleReportSnapshot? P_0, BattleReportSnapshot? P_1)
	{
		return !(P_0 == P_1);
	}

	[CompilerGenerated]
	public static bool operator ==(BattleReportSnapshot? P_0, BattleReportSnapshot? P_1)
	{
		if ((object)P_0 != P_1)
		{
			return P_0?.Equals(P_1) ?? false;
		}
		return true;
	}

	[CompilerGenerated]
	public override int GetHashCode()
	{
		return (EqualityComparer<Type>.Default.GetHashCode(e1rgeaYPKTw) * -1521134295 + EqualityComparer<IReadOnlyList<(int, string)>>.Default.GetHashCode(this.kJDgelUZM5Q)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(a0cgeBqZ8Ia);
	}

	[CompilerGenerated]
	public override bool Equals(object? P_0)
	{
		return Equals(P_0 as BattleReportSnapshot);
	}

	[CompilerGenerated]
	public bool Equals(BattleReportSnapshot? P_0)
	{
		if ((object)this != P_0)
		{
			if ((object)P_0 == null || !(e1rgeaYPKTw == P_0.e1rgeaYPKTw) || !EqualityComparer<IReadOnlyList<(int, string)>>.Default.Equals(this.kJDgelUZM5Q, P_0.kJDgelUZM5Q))
			{
				return false;
			}
			return EqualityComparer<bool>.Default.Equals(a0cgeBqZ8Ia, P_0.a0cgeBqZ8Ia);
		}
		return true;
	}

	[CompilerGenerated]
	public BattleReportSnapshot FHCgeFNW3Y6()
	{
		return new BattleReportSnapshot(this);
	}

	[CompilerGenerated]
	private BattleReportSnapshot(BattleReportSnapshot P_0)
	{
		this.kJDgelUZM5Q = P_0.kJDgelUZM5Q;
		a0cgeBqZ8Ia = P_0.a0cgeBqZ8Ia;
	}

	[CompilerGenerated]
	public void QRAge7b4smt(out IReadOnlyList<(int, string)> Lines, out bool P_1)
	{
		Lines = kJDgelUZM5Q;
		P_1 = JJpgeI9tyuP();
	}

	static BattleReportSnapshot()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
