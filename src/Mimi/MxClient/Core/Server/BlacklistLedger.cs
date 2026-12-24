using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;



namespace MxClient.Core.Server;

public static class BlacklistLedger
{
	private sealed class Row : IEquatable<Row>
	{
		[CompilerGenerated]
		private  string UP90BHLhYda;

		[CompilerGenerated]
		private  ushort qmt0B08IBjx;

		[CompilerGenerated]
		private  uint ksE0BEljUS8;

		[CompilerGenerated]
		private Type F5J0vhPm405
		{
			[CompilerGenerated]
			get
			{
				return Type.GetTypeFromHandle(typeof(global::MxClient.Core.Server.BlacklistLedger.Row).TypeHandle);
			}
		}

		public string Kind { get; init; }

		[CompilerGenerated]
		private  int vB70BKOi5FH;

		[CompilerGenerated]
		private  long tr20BPrBlOK;

		public Row(string P_0, ushort P_1, uint P_2, string P_3, int P_4, long P_5)
		{
			UP90BHLhYda = P_0;
			qmt0B08IBjx = P_1;
			ksE0BEljUS8 = P_2;
			this.Kind = P_3;
			vB70BKOi5FH = P_4;
			tr20BPrBlOK = P_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public string ECi0vXjbHXA()
		{
			return UP90BHLhYda;
		}

		[SpecialName]
		[CompilerGenerated]
		public void SA40vRreTSJ(string P_0)
		{
			UP90BHLhYda = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ushort rDo0vNWFxSa()
		{
			return qmt0B08IBjx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void tP20v2aQoM8(ushort P_0)
		{
			qmt0B08IBjx = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint bpO0vkIUpgY()
		{
			return ksE0BEljUS8;
		}

		[SpecialName]
		[CompilerGenerated]
		public void yNG0vpOVZUN(uint P_0)
		{
			ksE0BEljUS8 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int rLN0v1DVatc()
		{
			return vB70BKOi5FH;
		}

		[SpecialName]
		[CompilerGenerated]
		public void LE70vf2bLWN(int P_0)
		{
			vB70BKOi5FH = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long tOi0BbuegnI()
		{
			return tr20BPrBlOK;
		}

		[SpecialName]
		[CompilerGenerated]
		public void UB00BygcJja(long P_0)
		{
			tr20BPrBlOK = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Row");
			stringBuilder.Append(" { ");
			if (vEO0vmt9pjr(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool vEO0vmt9pjr(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Date = ");
			P_0.Append((object?)ECi0vXjbHXA());
			P_0.Append(", Scene = ");
			P_0.Append(rDo0vNWFxSa().ToString());
			P_0.Append(", Uin = ");
			P_0.Append(bpO0vkIUpgY().ToString());
			P_0.Append(", Kind = ");
			P_0.Append((object?)Kind);
			P_0.Append(", Reports = ");
			P_0.Append(rLN0v1DVatc().ToString());
			P_0.Append(", At = ");
			P_0.Append(tOi0BbuegnI().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Row? P_0, Row? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Row? P_0, Row? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(F5J0vhPm405) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(UP90BHLhYda)) * -1521134295 + EqualityComparer<ushort>.Default.GetHashCode(qmt0B08IBjx)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(ksE0BEljUS8)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(this.Kind)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(vB70BKOi5FH)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(tr20BPrBlOK);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Row);
		}

		[CompilerGenerated]
		public bool Equals(Row? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && F5J0vhPm405 == P_0.F5J0vhPm405 && EqualityComparer<string>.Default.Equals(UP90BHLhYda, P_0.UP90BHLhYda) && EqualityComparer<ushort>.Default.Equals(qmt0B08IBjx, P_0.qmt0B08IBjx) && EqualityComparer<uint>.Default.Equals(ksE0BEljUS8, P_0.ksE0BEljUS8) && EqualityComparer<string>.Default.Equals(this.Kind, P_0.Kind))
				{
					if (EqualityComparer<int>.Default.Equals(vB70BKOi5FH, P_0.vB70BKOi5FH))
					{
						return EqualityComparer<long>.Default.Equals(tr20BPrBlOK, P_0.tr20BPrBlOK);
					}
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Row bVV0vtm3CcN()
		{
			return new Row(this);
		}

		[CompilerGenerated]
		private Row(Row P_0)
		{
			UP90BHLhYda = P_0.UP90BHLhYda;
			qmt0B08IBjx = P_0.qmt0B08IBjx;
			ksE0BEljUS8 = P_0.ksE0BEljUS8;
			this.Kind = P_0.Kind;
			vB70BKOi5FH = P_0.vB70BKOi5FH;
			tr20BPrBlOK = P_0.tr20BPrBlOK;
		}

		[CompilerGenerated]
		public void VrP0vw042tw(out string P_0, out ushort P_1, out uint P_2, out string P_3, out int P_4, out long P_5)
		{
			P_0 = ECi0vXjbHXA();
			P_1 = rDo0vNWFxSa();
			P_2 = bpO0vkIUpgY();
			P_3 = Kind;
			P_4 = rLN0v1DVatc();
			P_5 = tOi0BbuegnI();
		}

		static Row()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope5_0
	{
		public string vcA0B88ODlq;

		public CallbackScope5_0()
		{
		}

		static CallbackScope5_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope6_0
	{
		public ushort zgh0BDhULns;

		public uint n6y0BJkDJdN;

		public string Lq60BdROKQ6;

		public CallbackScope6_0()
		{
		}

		static CallbackScope6_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope7_0
	{
		public string oUG0B4YYkKu;

		public CallbackScope7_0()
		{
		}

		static CallbackScope7_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private static readonly object B9NyQ8rGDr6;

	public static string FilePath
	{
		get
		{
			string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Tianji");
			try
			{
				Directory.CreateDirectory(text);
			}
			catch
			{
			}
			return Path.Combine(text, "blacklist_ledger.json");
		}
	}

	private static List<Row> gClyQ56ppZx()
	{
		try
		{
			if (!File.Exists(FilePath))
			{
				return new List<Row>();
			}
			return JsonSerializer.Deserialize<List<Row>>(File.ReadAllText(FilePath)) ?? new List<Row>();
		}
		catch
		{
			return new List<Row>();
		}
	}

	private static void jXsyQL17Dko(List<Row> P_0)
	{
		try
		{
			CallbackScope5_0 CS_0024_003C_003E8__locals2 = new CallbackScope5_0();
			CS_0024_003C_003E8__locals2.vcA0B88ODlq = DateTime.Now.AddDays(-7.0).ToString("yyyy-MM-dd");
			P_0.RemoveAll((Row r) => string.CompareOrdinal(r.ECi0vXjbHXA(), CS_0024_003C_003E8__locals2.vcA0B88ODlq) < 0);
			File.WriteAllText(FilePath, JsonSerializer.Serialize(P_0));
		}
		catch
		{
		}
	}

	public static void Record(ushort scene, uint uin, string kind, int reports)
	{
		CallbackScope6_0 CS_0024_003C_003E8__locals11 = new CallbackScope6_0();
		CS_0024_003C_003E8__locals11.zgh0BDhULns = scene;
		CS_0024_003C_003E8__locals11.n6y0BJkDJdN = uin;
		if (CS_0024_003C_003E8__locals11.zgh0BDhULns == 0)
		{
			return;
		}
		if (CS_0024_003C_003E8__locals11.n6y0BJkDJdN == 0)
		{
			return;
		}
		lock (B9NyQ8rGDr6)
		{
			List<Row> list = gClyQ56ppZx();
			CS_0024_003C_003E8__locals11.Lq60BdROKQ6 = DateTime.Now.ToString("yyyy-MM-dd");
			if (!list.Any(delegate(Row r)
			{
				return r.ECi0vXjbHXA() == CS_0024_003C_003E8__locals11.Lq60BdROKQ6 && r.rDo0vNWFxSa() == CS_0024_003C_003E8__locals11.zgh0BDhULns && r.bpO0vkIUpgY() == CS_0024_003C_003E8__locals11.n6y0BJkDJdN;
			}))
			{
				list.Add(new Row(CS_0024_003C_003E8__locals11.Lq60BdROKQ6, CS_0024_003C_003E8__locals11.zgh0BDhULns, CS_0024_003C_003E8__locals11.n6y0BJkDJdN, kind, reports, DateTimeOffset.Now.ToUnixTimeSeconds()));
				jXsyQL17Dko(list);
			}
		}
	}

	public static IReadOnlyList<(ushort Scene, int Count)> Today()
	{
		lock (B9NyQ8rGDr6)
		{
			CallbackScope7_0 CS_0024_003C_003E8__locals2 = new CallbackScope7_0();
			CS_0024_003C_003E8__locals2.oUG0B4YYkKu = DateTime.Now.ToString("yyyy-MM-dd");
			return (from r in gClyQ56ppZx()
				where r.ECi0vXjbHXA() == CS_0024_003C_003E8__locals2.oUG0B4YYkKu
				group r by r.rDo0vNWFxSa() into g
				select (g.Key, g.Select((Row x) => x.bpO0vkIUpgY()).Distinct().Count()) into x
				orderby x.Item2 descending
				select x).ToList();
		}
	}

	static BlacklistLedger()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		B9NyQ8rGDr6 = new object();
	}
}
