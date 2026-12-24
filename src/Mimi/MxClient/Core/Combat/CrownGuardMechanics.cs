using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class CrownGuardMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint efHEeo1x6Eg = P_0;

		[CompilerGenerated]
		private byte iugEeMgsV82 = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint VXyEeEQI3pj()
		{
			return efHEeo1x6Eg;
		}

		[SpecialName]
		[CompilerGenerated]
		public void qW9Eeuvpfa8(uint P_0)
		{
			efHEeo1x6Eg = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte kHSEePlO2Tn()
		{
			return iugEeMgsV82;
		}

		[SpecialName]
		[CompilerGenerated]
		public void hneEeGDhbD1(byte P_0)
		{
			iugEeMgsV82 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (uVjEeHhcKf4(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool uVjEeHhcKf4(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(VXyEeEQI3pj().ToString());
			P_0.Append(", Index = ");
			P_0.Append(kHSEePlO2Tn().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Pet P_0, Pet P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Pet P_0, Pet P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<uint>.Default.GetHashCode(efHEeo1x6Eg) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(iugEeMgsV82);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Pet)
			{
				return Equals((Pet)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Pet P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(efHEeo1x6Eg, P_0.efHEeo1x6Eg))
			{
				return EqualityComparer<byte>.Default.Equals(iugEeMgsV82, P_0.iugEeMgsV82);
			}
			return false;
		}

		[CompilerGenerated]
		public void PFeEe01AFSB(out uint P_0, out byte P_1)
		{
			P_0 = VXyEeEQI3pj();
			P_1 = kHSEePlO2Tn();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Plan : IEquatable<Plan>
	{
		[CompilerGenerated]
		private byte RM6EeY4xr6o;

		[CompilerGenerated]
		private uint GNTEe4vq2vl;

		[CompilerGenerated]
		private readonly bool MIXEee9ekHA;

		public bool Permanent
		{
			[CompilerGenerated]
			get
			{
				return MIXEee9ekHA;
			}
			[CompilerGenerated]
			init
			{
				MIXEee9ekHA = value;
			}
		}

		public Plan(byte P_0, uint P_1, bool P_2)
		{
			RM6EeY4xr6o = P_0;
			GNTEe4vq2vl = P_1;
			MIXEee9ekHA = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte qMGEerEOPd9()
		{
			return RM6EeY4xr6o;
		}

		[SpecialName]
		[CompilerGenerated]
		public void DXcEe5PsYxH(byte P_0)
		{
			RM6EeY4xr6o = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint y3bEe8MdCZr()
		{
			return GNTEe4vq2vl;
		}

		[SpecialName]
		[CompilerGenerated]
		public void AMoEeOYhywn(uint P_0)
		{
			GNTEe4vq2vl = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Plan");
			stringBuilder.Append(" { ");
			if (HxTEexFeDsA(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool HxTEexFeDsA(StringBuilder P_0)
		{
			P_0.Append("Marks = ");
			P_0.Append(qMGEerEOPd9().ToString());
			P_0.Append(", WindowEnd = ");
			P_0.Append(y3bEe8MdCZr().ToString());
			P_0.Append(", Permanent = ");
			P_0.Append(Permanent.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Plan P_0, Plan P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Plan P_0, Plan P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<byte>.Default.GetHashCode(RM6EeY4xr6o) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(GNTEe4vq2vl)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(MIXEee9ekHA);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Plan)
			{
				return Equals((Plan)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Plan P_0)
		{
			if (EqualityComparer<byte>.Default.Equals(RM6EeY4xr6o, P_0.RM6EeY4xr6o) && EqualityComparer<uint>.Default.Equals(GNTEe4vq2vl, P_0.GNTEe4vq2vl))
			{
				return EqualityComparer<bool>.Default.Equals(MIXEee9ekHA, P_0.MIXEee9ekHA);
			}
			return false;
		}

		[CompilerGenerated]
		public void P5MEecKYugW(out byte P_0, out uint P_1, out bool P_2)
		{
			P_0 = qMGEerEOPd9();
			P_1 = y3bEe8MdCZr();
			P_2 = Permanent;
		}

		static Plan()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ConfirmedSwitch : IEquatable<ConfirmedSwitch>
	{
		[CompilerGenerated]
		private uint SElEewwt6Ea;

		[CompilerGenerated]
		private byte xu7EeCJKWDr;

		[CompilerGenerated]
		private byte D4NEehgKsAc;

		[CompilerGenerated]
		private uint A18EeXTvBJU;

		[CompilerGenerated]
		private Type SC8Ee3fpM38
		{
			[CompilerGenerated]
			get
			{
				return typeof(ConfirmedSwitch);
			}
		}

		public ConfirmedSwitch(uint P_0, byte P_1, byte P_2, uint P_3)
		{
			SElEewwt6Ea = P_0;
			xu7EeCJKWDr = P_1;
			D4NEehgKsAc = P_2;
			A18EeXTvBJU = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint ztiEeVaMXka()
		{
			return SElEewwt6Ea;
		}

		[SpecialName]
		[CompilerGenerated]
		public void NSBEelR8GOi(uint P_0)
		{
			SElEewwt6Ea = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte eLxEeWN5IRE()
		{
			return xu7EeCJKWDr;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bLWEeq4VjoT(byte P_0)
		{
			xu7EeCJKWDr = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte F9gEeBqvqyY()
		{
			return D4NEehgKsAc;
		}

		[SpecialName]
		[CompilerGenerated]
		public void fwtEej19c4Q(byte P_0)
		{
			D4NEehgKsAc = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint yEIEeUnwk4i()
		{
			return A18EeXTvBJU;
		}

		[SpecialName]
		[CompilerGenerated]
		public void O4tEem6tFQy(uint P_0)
		{
			A18EeXTvBJU = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ConfirmedSwitch");
			stringBuilder.Append(" { ");
			if (CqGEeFUAXSE(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool CqGEeFUAXSE(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Uin = ");
			P_0.Append(ztiEeVaMXka().ToString());
			P_0.Append(", From = ");
			P_0.Append(eLxEeWN5IRE().ToString());
			P_0.Append(", To = ");
			P_0.Append(F9gEeBqvqyY().ToString());
			P_0.Append(", RetiredUntil = ");
			P_0.Append(yEIEeUnwk4i().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(ConfirmedSwitch? P_0, ConfirmedSwitch? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(ConfirmedSwitch? P_0, ConfirmedSwitch? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(SC8Ee3fpM38) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(SElEewwt6Ea)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(xu7EeCJKWDr)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(D4NEehgKsAc)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(A18EeXTvBJU);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as ConfirmedSwitch);
		}

		[CompilerGenerated]
		public bool Equals(ConfirmedSwitch? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && SC8Ee3fpM38 == P_0.SC8Ee3fpM38 && EqualityComparer<uint>.Default.Equals(SElEewwt6Ea, P_0.SElEewwt6Ea) && EqualityComparer<byte>.Default.Equals(xu7EeCJKWDr, P_0.xu7EeCJKWDr) && EqualityComparer<byte>.Default.Equals(D4NEehgKsAc, P_0.D4NEehgKsAc))
				{
					return EqualityComparer<uint>.Default.Equals(A18EeXTvBJU, P_0.A18EeXTvBJU);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public ConfirmedSwitch mNuEe7suqNn()
		{
			return new ConfirmedSwitch(this);
		}

		[CompilerGenerated]
		private ConfirmedSwitch(ConfirmedSwitch P_0)
		{
			SElEewwt6Ea = P_0.SElEewwt6Ea;
			xu7EeCJKWDr = P_0.xu7EeCJKWDr;
			D4NEehgKsAc = P_0.D4NEehgKsAc;
			A18EeXTvBJU = P_0.A18EeXTvBJU;
		}

		[CompilerGenerated]
		public void lHuEenIu5Za(out uint P_0, out byte P_1, out byte P_2, out uint P_3)
		{
			P_0 = ztiEeVaMXka();
			P_1 = eLxEeWN5IRE();
			P_2 = F9gEeBqvqyY();
			P_3 = yEIEeUnwk4i();
		}

		static ConfirmedSwitch()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope32_0
	{
		public uint vM9EidVlZrS;

		static CallbackScope32_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope42_0
	{
		public List<SpiritState> deKEiee80rE;

		static CallbackScope42_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope42_1
	{
		public int xEkEiFZhDYO;

		static CallbackScope42_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope46_0
	{
		public uint CEREinyvLx9;

		static CallbackScope46_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel sC7gXo0gcGZ;

	public const uint Species = 2829u;

	public const uint Crown = 2509u;

	private readonly Dictionary<Pet, HashSet<Plan>> RbWgXMfb97k;

	private readonly Dictionary<Pet, HashSet<Plan>> xecgXSt38LD;

	private readonly Dictionary<uint, byte> TNWgXxoX9b2;

	private readonly Dictionary<uint, byte> xH9gXcJBPTT;

	private readonly Dictionary<Pet, uint> DPMgXrFghqG;

	private readonly Dictionary<Pet, uint> XJLgX5cqDBn;

	private readonly Dictionary<Pet, int?> Fw3gXLTuySc;

	private readonly Dictionary<Pet, (int, int)> SDMgX8Z8MAg;

	private readonly List<object> UCugXOorJ2c;

	private readonly HashSet<string> d5JgXDZtMlF;

	private uint jF0gXJenJBL;

	private uint XRtgXdbupdw;

	private bool ekMgXYLpbPb;

	private bool wbqgX4ACrOY;

	private bool nxVgXehV6MJ;

	private CombatCatalog? t1EgXiArHnd;

	public CrownGuardMechanics(CombatModel model)
	{
		sC7gXo0gcGZ = model;
		RbWgXMfb97k = new Dictionary<Pet, HashSet<Plan>>();
		xecgXSt38LD = new Dictionary<Pet, HashSet<Plan>>();
		TNWgXxoX9b2 = new Dictionary<uint, byte>();
		xH9gXcJBPTT = new Dictionary<uint, byte>();
		DPMgXrFghqG = new Dictionary<Pet, uint>();
		XJLgX5cqDBn = new Dictionary<Pet, uint>();
		Fw3gXLTuySc = new Dictionary<Pet, int?>();
		SDMgX8Z8MAg = new Dictionary<Pet, (int, int)>();
		UCugXOorJ2c = new List<object>();
		d5JgXDZtMlF = new HashSet<string>(StringComparer.Ordinal);
	}

	private bool W5sghkcaCVT(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != sC7gXo0gcGZ.MyUin)
			{
				return P_0 == sC7gXo0gcGZ.RivalUin;
			}
			return true;
		}
		return false;
	}

	private List<SpiritState> MlDghpGagDf(uint P_0)
	{
		if (P_0 != sC7gXo0gcGZ.MyUin)
		{
			return sC7gXo0gcGZ.RivalSpirits;
		}
		return sC7gXo0gcGZ.MySpirits;
	}

	private SpiritState? qKYghsJhCTK(Pet P_0)
	{
		if (!W5sghkcaCVT(P_0.VXyEeEQI3pj()))
		{
			return null;
		}
		return BattleState.Find(MlDghpGagDf(P_0.VXyEeEQI3pj()), P_0.kHSEePlO2Tn());
	}

	private static bool nOoghTH9IW4(SpiritState P_0)
	{
		if (P_0.Id != 2829)
		{
			return ((IEnumerable<ushort>)P_0.SkillIds).Contains((ushort)2509);
		}
		return true;
	}

	private static HashSet<Plan> H78ghA2Cq6P(uint P_0)
	{
		HashSet<Plan> hashSet = new HashSet<Plan>();
		for (byte b = 0; b <= 5; b++)
		{
			uint num = 0u;
			do
			{
				hashSet.Add(new Plan(b, (num != 0) ? (P_0 + num) : 0u, P_2: false));
				num++;
			}
			while (num <= 6);
		}
		hashSet.Add(new Plan(5, 0u, P_2: true));
		return hashSet;
	}

	private HashSet<Plan> NMagh1GJbh2(Pet P_0)
	{
		if (!RbWgXMfb97k.TryGetValue(P_0, out var value))
		{
			object obj = ((!wbqgX4ACrOY || nxVgXehV6MJ) ? H78ghA2Cq6P(jF0gXJenJBL) : new HashSet<Plan>
			{
				new Plan(0, 0u, P_2: false)
			});
			value = (HashSet<Plan>)obj;
			RbWgXMfb97k[P_0] = value;
		}
		return value;
	}

	public void Reset()
	{
		RbWgXMfb97k.Clear();
		xecgXSt38LD.Clear();
		TNWgXxoX9b2.Clear();
		xH9gXcJBPTT.Clear();
		DPMgXrFghqG.Clear();
		XJLgX5cqDBn.Clear();
		Fw3gXLTuySc.Clear();
		SDMgX8Z8MAg.Clear();
		UCugXOorJ2c.Clear();
		d5JgXDZtMlF.Clear();
		jF0gXJenJBL = (XRtgXdbupdw = 0u);
		ekMgXYLpbPb = (wbqgX4ACrOY = (nxVgXehV6MJ = false));
		t1EgXiArHnd = null;
	}

	public void Begin()
	{
		if (ekMgXYLpbPb)
		{
			return;
		}
		ekMgXYLpbPb = true;
		wbqgX4ACrOY = sC7gXo0gcGZ.Round == 0 && sC7gXo0gcGZ.StartedAt != default(DateTime);
		jF0gXJenJBL = sC7gXo0gcGZ.Round;
		TNWgXxoX9b2[sC7gXo0gcGZ.MyUin] = (byte)sC7gXo0gcGZ.MyActiveIndex;
		TNWgXxoX9b2[sC7gXo0gcGZ.RivalUin] = (byte)sC7gXo0gcGZ.RivalActiveIndex;
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(sC7gXo0gcGZ.MyUin, sC7gXo0gcGZ.MySpirits),
			(sC7gXo0gcGZ.RivalUin, sC7gXo0gcGZ.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				if (nOoghTH9IW4(item))
				{
					NMagh1GJbh2(new Pet(p_, (byte)item.Index));
				}
			}
		}
		dsqghztWOMw(jF0gXJenJBL);
	}

	private static HashSet<Plan> w80ghf0w8KG(IEnumerable<Plan> P_0, uint P_1)
	{
		HashSet<Plan> hashSet = new HashSet<Plan>();
		foreach (Plan item2 in P_0)
		{
			if (!item2.Permanent && item2.y3bEe8MdCZr() != 0 && P_1 >= item2.y3bEe8MdCZr())
			{
				Plan item = item2;
				item.AMoEeOYhywn(0u);
				hashSet.Add(item);
				hashSet.Add(new Plan(0, 0u, P_2: false));
			}
			else
			{
				hashSet.Add(item2);
			}
		}
		return hashSet;
	}

	private void dsqghztWOMw(uint P_0)
	{
		CallbackScope32_0 CS_0024_003C_003E8__locals5 = new CallbackScope32_0();
		CS_0024_003C_003E8__locals5.vM9EidVlZrS = P_0;
		jF0gXJenJBL = CS_0024_003C_003E8__locals5.vM9EidVlZrS;
		XRtgXdbupdw = Math.Max(XRtgXdbupdw, CS_0024_003C_003E8__locals5.vM9EidVlZrS);
		UCugXOorJ2c.Clear();
		d5JgXDZtMlF.Clear();
		Fw3gXLTuySc.Clear();
		SDMgX8Z8MAg.Clear();
		xecgXSt38LD.Clear();
		foreach (var (key, p_) in RbWgXMfb97k)
		{
			xecgXSt38LD[key] = w80ghf0w8KG(p_, CS_0024_003C_003E8__locals5.vM9EidVlZrS);
		}
		xH9gXcJBPTT.Clear();
		foreach (KeyValuePair<uint, byte> item in TNWgXxoX9b2)
		{
			xH9gXcJBPTT[item.Key] = item.Value;
		}
		Pet[] array = DPMgXrFghqG.Where(delegate(KeyValuePair<Pet, uint> p)
		{
			KeyValuePair<Pet, uint> keyValuePair2 = p;
			return keyValuePair2.Value < CS_0024_003C_003E8__locals5.vM9EidVlZrS;
		}).Select(delegate(KeyValuePair<Pet, uint> p)
		{
			KeyValuePair<Pet, uint> keyValuePair2 = p;
			return keyValuePair2.Key;
		}).ToArray();
		foreach (Pet key2 in array)
		{
			DPMgXrFghqG.Remove(key2);
		}
		XJLgX5cqDBn.Clear();
		foreach (KeyValuePair<Pet, uint> item2 in DPMgXrFghqG)
		{
			XJLgX5cqDBn[item2.Key] = item2.Value;
		}
	}

	private bool BXsgXbEXEW2(Pet P_0)
	{
		if (DPMgXrFghqG.TryGetValue(P_0, out var value))
		{
			return value >= jF0gXJenJBL;
		}
		return false;
	}

	private void YcZgXyQbxZr(Pet P_0)
	{
		if (!RbWgXMfb97k.TryGetValue(P_0, out var value))
		{
			return;
		}
		RbWgXMfb97k[P_0] = value.SelectMany(delegate(Plan p)
		{
			if (p.Permanent)
			{
				return new Plan[1] { p };
			}
			Plan[] array = new Plan[2];
			Plan plan = p;
			plan.AMoEeOYhywn(0u);
			array[0] = plan;
			array[1] = new Plan(0, 0u, P_2: false);
			return array;
		}).ToHashSet();
	}

	private void AfegXgu0ag3(uint P_0, byte P_1, bool P_2 = false)
	{
		bool flag = !W5sghkcaCVT(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = qKYghsJhCTK(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = TNWgXxoX9b2.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		if (valueOrDefault > 0)
		{
			YcZgXyQbxZr(new Pet(P_0, valueOrDefault));
		}
		if (P_2)
		{
			if (valueOrDefault > 0)
			{
				DPMgXrFghqG[new Pet(P_0, valueOrDefault)] = jF0gXJenJBL + 1;
			}
			DPMgXrFghqG.Remove(new Pet(P_0, P_1));
		}
		TNWgXxoX9b2[P_0] = P_1;
	}

	public void OnReplace(ReplaceSpirit change)
	{
		bool flag = !W5sghkcaCVT(change.Id);
		if (!flag)
		{
			byte newIndex = change.NewIndex;
			bool flag2 = ((newIndex < 1 || newIndex > 6) ? true : false);
			flag = flag2;
		}
		if (flag || change.OldIndex == change.NewIndex)
		{
			return;
		}
		SpiritState spiritState = qKYghsJhCTK(new Pet(change.Id, change.NewIndex));
		if (spiritState != null && spiritState.Id != 0)
		{
			if (!ekMgXYLpbPb)
			{
				Begin();
			}
			byte valueOrDefault = TNWgXxoX9b2.GetValueOrDefault(change.Id, change.OldIndex);
			if (valueOrDefault != change.NewIndex)
			{
				UCugXOorJ2c.Add(new ConfirmedSwitch(change.Id, valueOrDefault, change.NewIndex, Math.Max(jF0gXJenJBL, sC7gXo0gcGZ.Round) + 1));
				B2IgX0L5LVg();
			}
		}
	}

	public bool BeginDecision(uint round)
	{
		if (round < jF0gXJenJBL || round <= XRtgXdbupdw)
		{
			return false;
		}
		bool result = RbWgXMfb97k.Values.SelectMany((HashSet<Plan> x) => x).Any((Plan P_0) => !P_0.Permanent && P_0.y3bEe8MdCZr() > XRtgXdbupdw);
		XRtgXdbupdw = round;
		return result;
	}

	private static string Head(AttackResInfo a)
	{
		return $"{a.OffenseId}/{a.OffenseIndex}/{a.SkillType}/{a.SkillId}";
	}

	private static bool iqPgXHSj9rH(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect af)
			{
				if (af.HpVar.HitTimes <= 0 && (af.IsPp || af.HpVar.HpV == 0) && !af.HasAllHp && af.BuffVars.Count <= 0 && af.ImmunityVars.Count <= 0)
				{
					SpiritProps proVars = af.ProVars;
					return (object)proVars == null || proVars.Pa != 0 || proVars.Pd != 0 || proVars.Ma != 0 || proVars.Md != 0 || proVars.Ve != 0 || proVars.Sp != 0 || proVars.Dp != 0 || proVars.Crit != 0;
				}
				return true;
			});
		}
		return true;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		if (result.Round < jF0gXJenJBL || result.Round < sC7gXo0gcGZ.Round)
		{
			return;
		}
		if (!ekMgXYLpbPb)
		{
			Begin();
		}
		t1EgXiArHnd = cat ?? t1EgXiArHnd;
		if (result.Round > jF0gXJenJBL && result.Round - jF0gXJenJBL > 1)
		{
			nxVgXehV6MJ = true;
			Pet[] array = RbWgXMfb97k.Keys.ToArray();
			Pet[] array2 = array;
			foreach (Pet key in array2)
			{
				if (!RbWgXMfb97k[key].All((Plan p) => p.Permanent))
				{
					RbWgXMfb97k[key] = H78ghA2Cq6P(result.Round);
				}
			}
		}
		if (result.Round != jF0gXJenJBL)
		{
			dsqghztWOMw(result.Round);
		}
		bool flag = false;
		foreach (AttackResInfo item in result.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			if (W5sghkcaCVT(item.OffenseId) && d5JgXDZtMlF.Add(JsonSerializer.Serialize(item)))
			{
				UCugXOorJ2c.Add(item);
				flag = true;
			}
		}
		if (flag)
		{
			B2IgX0L5LVg();
		}
		trace?.Invoke($"crown-guard round={jF0gXJenJBL} tracked={RbWgXMfb97k.Count}");
	}

	private void B2IgX0L5LVg()
	{
		RbWgXMfb97k.Clear();
		foreach (var (key, collection) in xecgXSt38LD)
		{
			RbWgXMfb97k[key] = new HashSet<Plan>(collection);
		}
		TNWgXxoX9b2.Clear();
		foreach (KeyValuePair<uint, byte> item2 in xH9gXcJBPTT)
		{
			TNWgXxoX9b2[item2.Key] = item2.Value;
		}
		DPMgXrFghqG.Clear();
		foreach (KeyValuePair<Pet, uint> item3 in XJLgX5cqDBn)
		{
			DPMgXrFghqG[item3.Key] = item3.Value;
		}
		Fw3gXLTuySc.Clear();
		SDMgX8Z8MAg.Clear();
		Dictionary<uint, string> dictionary = new Dictionary<uint, string>();
		Dictionary<Pet, uint> dictionary2 = new Dictionary<Pet, uint>(XJLgX5cqDBn);
		foreach (object item4 in UCugXOorJ2c)
		{
			if (!(item4 is ConfirmedSwitch confirmedSwitch))
			{
				AttackResInfo attackResInfo = (AttackResInfo)item4;
				Pet key2 = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				byte skillType = attackResInfo.SkillType;
				if (skillType >= 1 && skillType <= 4 && 0 == 0 && (attackResInfo.SkillType != 1 || iqPgXHSj9rH(attackResInfo)) && (!dictionary2.TryGetValue(key2, out var value) || value < jF0gXJenJBL))
				{
					dictionary.TryAdd(attackResInfo.OffenseId, Head(attackResInfo));
				}
			}
			else
			{
				dictionary2[new Pet(confirmedSwitch.ztiEeVaMXka(), confirmedSwitch.eLxEeWN5IRE())] = confirmedSwitch.yEIEeUnwk4i();
				dictionary2.Remove(new Pet(confirmedSwitch.ztiEeVaMXka(), confirmedSwitch.F9gEeBqvqyY()));
			}
		}
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.Ordinal);
		HashSet<uint> hashSet3 = new HashSet<uint>();
		HashSet<string> hashSet4 = new HashSet<string>(StringComparer.Ordinal);
		foreach (object item5 in UCugXOorJ2c)
		{
			if (item5 is ConfirmedSwitch confirmedSwitch2)
			{
				AfegXgu0ag3(confirmedSwitch2.ztiEeVaMXka(), confirmedSwitch2.F9gEeBqvqyY(), P_2: true);
				YcZgXyQbxZr(new Pet(confirmedSwitch2.ztiEeVaMXka(), confirmedSwitch2.eLxEeWN5IRE()));
				DPMgXrFghqG[new Pet(confirmedSwitch2.ztiEeVaMXka(), confirmedSwitch2.eLxEeWN5IRE())] = confirmedSwitch2.yEIEeUnwk4i();
				DPMgXrFghqG.Remove(new Pet(confirmedSwitch2.ztiEeVaMXka(), confirmedSwitch2.F9gEeBqvqyY()));
				continue;
			}
			AttackResInfo attackResInfo2 = (AttackResInfo)item5;
			Pet pet2 = new Pet(attackResInfo2.OffenseId, attackResInfo2.OffenseIndex);
			string text = Head(attackResInfo2);
			byte skillType2 = attackResInfo2.SkillType;
			if (skillType2 < 1 || skillType2 > 4 || BXsgXbEXEW2(pet2) || (attackResInfo2.SkillType == 1 && !iqPgXHSj9rH(attackResInfo2)) || !hashSet2.Add(text))
			{
				goto IL_0992;
			}
			int offenseId = (int)attackResInfo2.OffenseId;
			int num;
			if (attackResInfo2.SkillType == 2)
			{
				uint skillId = attackResInfo2.SkillId;
				if (skillId >= 1 && skillId <= 6)
				{
					num = (byte)attackResInfo2.SkillId;
					goto IL_09f4;
				}
			}
			num = attackResInfo2.OffenseIndex;
			goto IL_09f4;
			IL_09f4:
			AfegXgu0ag3((uint)offenseId, (byte)num, attackResInfo2.SkillType == 2);
			if (!BXsgXbEXEW2(new Pet(attackResInfo2.DefenseId, attackResInfo2.DefenseIndex)))
			{
				AfegXgu0ag3(attackResInfo2.DefenseId, attackResInfo2.DefenseIndex);
			}
			goto IL_0992;
			IL_0722:
			bool? flag2;
			bool? flag = flag2;
			goto IL_0740;
			IL_0740:
			bool? flag3 = flag;
			bool? flag4 = kmxgXEF66Ba(pet2.VXyEeEQI3pj());
			HashSet<Plan> hashSet5 = new HashSet<Plan>();
			HashSet<Plan> hashSet6;
			bool flag5;
			foreach (Plan item6 in hashSet6)
			{
				if (!item6.Permanent && item6.y3bEe8MdCZr() != 0 && jF0gXJenJBL < item6.y3bEe8MdCZr() && flag3 != false && flag4 != false)
				{
					HashSet<Plan> hashSet7 = hashSet5;
					Plan item = item6;
					item.DXcEe5PsYxH((byte)Math.Min(5, item6.qMGEerEOPd9() + 1));
					hashSet7.Add(item);
					if (!flag5 || !flag3.HasValue || !flag4.HasValue)
					{
						hashSet5.Add(item6);
					}
				}
				else
				{
					hashSet5.Add(item6);
				}
			}
			RbWgXMfb97k[pet2] = hashSet5;
			continue;
			IL_0992:
			skillType2 = attackResInfo2.SkillType;
			bool flag6 = ((skillType2 == 1 || skillType2 == 5) ? true : false);
			if (!flag6 || BXsgXbEXEW2(pet2) || !iqPgXHSj9rH(attackResInfo2))
			{
				continue;
			}
			SpiritState spiritState = qKYghsJhCTK(pet2);
			if (spiritState == null || spiritState.Id == 0 || TNWgXxoX9b2.GetValueOrDefault(pet2.VXyEeEQI3pj()) != pet2.kHSEePlO2Tn())
			{
				continue;
			}
			flag5 = attackResInfo2.SkillType == 1 && dictionary.GetValueOrDefault(attackResInfo2.OffenseId) == text && hashSet3.Add(attackResInfo2.OffenseId);
			if (!nOoghTH9IW4(spiritState) && !RbWgXMfb97k.ContainsKey(pet2) && attackResInfo2.SkillId != 2509)
			{
				continue;
			}
			if (attackResInfo2.SkillId != 2509)
			{
				if (!hashSet4.Add(text))
				{
					continue;
				}
				hashSet6 = NMagh1GJbh2(pet2);
				SDMgX8Z8MAg[pet2] = (((IEnumerable<Plan>)hashSet6).Min((Func<Plan, int>)((Plan p) => p.qMGEerEOPd9())), ((IEnumerable<Plan>)hashSet6).Max((Func<Plan, int>)((Plan p) => p.qMGEerEOPd9())));
				object obj = t1EgXiArHnd?.Skill(attackResInfo2.SkillId);
				CombatSkill combatSkill = (CombatSkill)obj;
				if (combatSkill != null)
				{
					int damageType = combatSkill.DamageType;
					flag6 = (uint)(damageType - 1) <= 1u;
					int num2 = ((flag6 && combatSkill.PowerValue > 0) ? 1 : 0);
					flag = (byte)num2 != 0;
					goto IL_0740;
				}
				uint skillId = attackResInfo2.SkillId;
				if ((skillId != 419 && skillId != 512 && skillId - 2510 > 1) || 1 == 0)
				{
					Func<uint, bool> isPowerSkill = sC7gXo0gcGZ.IsPowerSkill;
					if (isPowerSkill == null || !isPowerSkill(attackResInfo2.SkillId))
					{
						Func<uint, bool> isChangeSkill = sC7gXo0gcGZ.IsChangeSkill;
						flag2 = ((isChangeSkill == null || !isChangeSkill(attackResInfo2.SkillId)) ? ((bool?)null) : new bool?(false));
						goto IL_0722;
					}
				}
				flag2 = true;
				goto IL_0722;
			}
			if (!flag5)
			{
				continue;
			}
			HashSet<Plan> source = NMagh1GJbh2(pet2);
			SDMgX8Z8MAg[pet2] = (((IEnumerable<Plan>)source).Min((Func<Plan, int>)((Plan p) => p.qMGEerEOPd9())), ((IEnumerable<Plan>)source).Max((Func<Plan, int>)((Plan p) => p.qMGEerEOPd9())));
			Fw3gXLTuySc[pet2] = (source.All((Plan p) => !p.Permanent && p.qMGEerEOPd9() < 5) ? new int?(6) : ((int?)null));
			RbWgXMfb97k[pet2] = source.Select(delegate(Plan P_0)
			{
				if (!P_0.Permanent && P_0.qMGEerEOPd9() != 5)
				{
					Plan result = P_0;
					result.AMoEeOYhywn(jF0gXJenJBL + 6);
					return result;
				}
				return new Plan(5, 0u, P_2: true);
			}).ToHashSet();
		}
	}

	private bool? kmxgXEF66Ba(uint P_0)
	{
		CallbackScope42_0 CS_0024_003C_003E8__locals7 = new CallbackScope42_0();
		uint p_;
		uint num;
		if (P_0 != sC7gXo0gcGZ.MyUin)
		{
			if (P_0 != sC7gXo0gcGZ.RivalUin)
			{
				p_ = 0u;
				goto IL_006a;
			}
			num = sC7gXo0gcGZ.MyUin;
		}
		else
		{
			num = sC7gXo0gcGZ.RivalUin;
		}
		p_ = num;
		goto IL_006a;
		IL_006a:
		if (W5sghkcaCVT(p_) && t1EgXiArHnd != null && !(sC7gXo0gcGZ.StartedAt == default(DateTime)))
		{
			CS_0024_003C_003E8__locals7.deKEiee80rE = MlDghpGagDf(p_);
			int count = CS_0024_003C_003E8__locals7.deKEiee80rE.Count;
			if (count < 1 || count > 6 || false || Enumerable.Range(1, CS_0024_003C_003E8__locals7.deKEiee80rE.Count).Any(delegate(int i)
			{
				CallbackScope42_1 CS_0024_003C_003E8__locals8 = new CallbackScope42_1();
				CS_0024_003C_003E8__locals8.xEkEiFZhDYO = i;
				return CS_0024_003C_003E8__locals7.deKEiee80rE.Count((SpiritState sp) => sp.Index == CS_0024_003C_003E8__locals8.xEkEiFZhDYO && sp.Id != 0) != 1;
			}))
			{
				return null;
			}
			List<int> list = new List<int>();
			foreach (SpiritState item in CS_0024_003C_003E8__locals7.deKEiee80rE)
			{
				int[] array = t1EgXiArHnd.Spirit(item.Id)?.Features;
				bool flag = array == null;
				if (!flag)
				{
					count = array.Length;
					bool flag2 = ((count < 1 || count > 2) ? true : false);
					flag = flag2;
				}
				if (flag || array.Any((int f) => (f < 1 || f > 21) ? true : false))
				{
					return null;
				}
				list.AddRange(array.Distinct().Where(delegate(int f)
				{
					bool flag3 = (uint)(f - 10) <= 1u;
					return !flag3;
				}));
			}
			int num2 = list.Distinct().Count();
			int count2 = list.Count;
			if (num2 < 5)
			{
				if (count2 >= 5)
				{
					return null;
				}
				return false;
			}
			return true;
		}
		return null;
	}

	public bool? KnownPermanent(uint uid, int index)
	{
		if (index >= 1 && index <= 6 && RbWgXMfb97k.TryGetValue(new Pet(uid, (byte)index), out var value))
		{
			bool flag = value.Any((Plan p) => p.Permanent);
			bool flag2 = value.Any((Plan p) => !p.Permanent);
			if (!(flag && flag2))
			{
				return flag;
			}
			return null;
		}
		return null;
	}

	public bool IsConfirmedPrimary(uint uid, int index, uint skill = 2509u)
	{
		if (skill == 2509 && index >= 1 && index <= 6)
		{
			return Fw3gXLTuySc.ContainsKey(new Pet(uid, (byte)index));
		}
		return false;
	}

	public int? ResolveDuration(uint uid, int index, uint skill = 2509u)
	{
		if (skill == 2509 && index >= 1 && index <= 6 && Fw3gXLTuySc.TryGetValue(new Pet(uid, (byte)index), out var value))
		{
			return value;
		}
		return null;
	}

	internal (int, int, int, int)? P08gXuErnBx(uint P_0, byte P_1)
	{
		CallbackScope46_0 CS_0024_003C_003E8__locals6 = new CallbackScope46_0();
		if (!RbWgXMfb97k.TryGetValue(new Pet(P_0, P_1), out var value))
		{
			return null;
		}
		CS_0024_003C_003E8__locals6.CEREinyvLx9 = Math.Max(jF0gXJenJBL, XRtgXdbupdw);
		HashSet<Plan> source = w80ghf0w8KG(value, CS_0024_003C_003E8__locals6.CEREinyvLx9);
		return (((IEnumerable<Plan>)source).Min((Func<Plan, int>)((Plan p) => p.qMGEerEOPd9())), ((IEnumerable<Plan>)source).Max((Func<Plan, int>)((Plan p) => p.qMGEerEOPd9())), source.Min((Plan p) => (int)((p.y3bEe8MdCZr() > CS_0024_003C_003E8__locals6.CEREinyvLx9) ? Math.Min(6u, p.y3bEe8MdCZr() - CS_0024_003C_003E8__locals6.CEREinyvLx9) : 0)), source.Max((Plan p) => (int)((p.y3bEe8MdCZr() > CS_0024_003C_003E8__locals6.CEREinyvLx9) ? Math.Min(6u, p.y3bEe8MdCZr() - CS_0024_003C_003E8__locals6.CEREinyvLx9) : 0)));
	}

	internal (int, int)? zvigXK62v1B(uint P_0, byte P_1)
	{
		if (!SDMgX8Z8MAg.TryGetValue(new Pet(P_0, P_1), out var value))
		{
			return null;
		}
		return value;
	}

	internal int wacgXPtBs35(uint P_0, byte P_1)
	{
		return RbWgXMfb97k.GetValueOrDefault(new Pet(P_0, P_1))?.Count ?? 0;
	}

	[CompilerGenerated]
	private bool qD1gXG31U1R(Plan P_0)
	{
		if (!P_0.Permanent)
		{
			return P_0.y3bEe8MdCZr() > XRtgXdbupdw;
		}
		return false;
	}

	[CompilerGenerated]
	private Plan QsWgX6V1AIZ(Plan P_0)
	{
		if (!P_0.Permanent && P_0.qMGEerEOPd9() != 5)
		{
			Plan result = P_0;
			result.AMoEeOYhywn(jF0gXJenJBL + 6);
			return result;
		}
		return new Plan(5, 0u, P_2: true);
	}

	static CrownGuardMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
