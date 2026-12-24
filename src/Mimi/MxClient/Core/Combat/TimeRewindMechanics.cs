using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class TimeRewindMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint oGZuk35moYd = P_0;

		[CompilerGenerated]
		private byte NH9ukVikjdV = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint TxxukeUt7iC()
		{
			return oGZuk35moYd;
		}

		[SpecialName]
		[CompilerGenerated]
		public void G5muki0hiDS(uint P_0)
		{
			oGZuk35moYd = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte ky0uk7hl8SH()
		{
			return NH9ukVikjdV;
		}

		[SpecialName]
		[CompilerGenerated]
		public void gL6uknUaLkl(byte P_0)
		{
			NH9ukVikjdV = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (ynkukYAmpPc(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool ynkukYAmpPc(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(TxxukeUt7iC().ToString());
			P_0.Append(", Index = ");
			P_0.Append(ky0uk7hl8SH().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(oGZuk35moYd) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(NH9ukVikjdV);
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
			if (EqualityComparer<uint>.Default.Equals(oGZuk35moYd, P_0.oGZuk35moYd))
			{
				return EqualityComparer<byte>.Default.Equals(NH9ukVikjdV, P_0.NH9ukVikjdV);
			}
			return false;
		}

		[CompilerGenerated]
		public void vbguk40KxCA(out uint P_0, out byte P_1)
		{
			P_0 = TxxukeUt7iC();
			P_1 = ky0uk7hl8SH();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Plan(bool P_0, byte P_1, byte P_2, bool P_3, bool P_4, bool P_5) : IEquatable<Plan>
	{
		[CompilerGenerated]
		private bool mNlukpWdcGc = P_0;

		[CompilerGenerated]
		private byte vMruksDQ45c = P_1;

		[CompilerGenerated]
		private byte IdcukT59yHK = P_2;

		[CompilerGenerated]
		private bool ya3ukAV4l7b = P_3;

		[CompilerGenerated]
		private bool O4juk1kwMci = P_4;

		[CompilerGenerated]
		private bool hJ6ukftyVTj = P_5;

		[SpecialName]
		[CompilerGenerated]
		public bool CqQukqfpgSX()
		{
			return mNlukpWdcGc;
		}

		[SpecialName]
		[CompilerGenerated]
		public void fEBukvfqmRJ(bool P_0)
		{
			mNlukpWdcGc = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte bRiukjSP2WD()
		{
			return vMruksDQ45c;
		}

		[SpecialName]
		[CompilerGenerated]
		public void t5GukZk3fE1(byte P_0)
		{
			vMruksDQ45c = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte Onbukm2CAbK()
		{
			return IdcukT59yHK;
		}

		[SpecialName]
		[CompilerGenerated]
		public void vaLuktukP8l(byte P_0)
		{
			IdcukT59yHK = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool PBZukCBf5Zo()
		{
			return ya3ukAV4l7b;
		}

		[SpecialName]
		[CompilerGenerated]
		public void qFfukhOVSHc(bool P_0)
		{
			ya3ukAV4l7b = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool gxSukRH1EUA()
		{
			return O4juk1kwMci;
		}

		[SpecialName]
		[CompilerGenerated]
		public void wkRukQuJMTD(bool P_0)
		{
			O4juk1kwMci = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool dtNuk212DZO()
		{
			return hJ6ukftyVTj;
		}

		[SpecialName]
		[CompilerGenerated]
		public void z99uk9GMdGd(bool P_0)
		{
			hJ6ukftyVTj = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Plan");
			stringBuilder.Append(" { ");
			if (dSZukItwhr3(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool dSZukItwhr3(StringBuilder P_0)
		{
			P_0.Append("Enabled = ");
			P_0.Append(CqQukqfpgSX().ToString());
			P_0.Append(", Left = ");
			P_0.Append(bRiukjSP2WD().ToString());
			P_0.Append(", Harmony = ");
			P_0.Append(Onbukm2CAbK().ToString());
			P_0.Append(", Used = ");
			P_0.Append(PBZukCBf5Zo().ToString());
			P_0.Append(", PowerReady = ");
			P_0.Append(gxSukRH1EUA().ToString());
			P_0.Append(", DamageReady = ");
			P_0.Append(dtNuk212DZO().ToString());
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
			return ((((EqualityComparer<bool>.Default.GetHashCode(mNlukpWdcGc) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(vMruksDQ45c)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(IdcukT59yHK)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ya3ukAV4l7b)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(O4juk1kwMci)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(hJ6ukftyVTj);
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
			if (EqualityComparer<bool>.Default.Equals(mNlukpWdcGc, P_0.mNlukpWdcGc) && EqualityComparer<byte>.Default.Equals(vMruksDQ45c, P_0.vMruksDQ45c) && EqualityComparer<byte>.Default.Equals(IdcukT59yHK, P_0.IdcukT59yHK) && EqualityComparer<bool>.Default.Equals(ya3ukAV4l7b, P_0.ya3ukAV4l7b) && EqualityComparer<bool>.Default.Equals(O4juk1kwMci, P_0.O4juk1kwMci))
			{
				return EqualityComparer<bool>.Default.Equals(hJ6ukftyVTj, P_0.hJ6ukftyVTj);
			}
			return false;
		}

		[CompilerGenerated]
		public void IGYukWkx62K(out bool P_0, out byte P_1, out byte P_2, out bool P_3, out bool P_4, out bool P_5)
		{
			P_0 = CqQukqfpgSX();
			P_1 = bRiukjSP2WD();
			P_2 = Onbukm2CAbK();
			P_3 = PBZukCBf5Zo();
			P_4 = gxSukRH1EUA();
			P_5 = dtNuk212DZO();
		}

		static Plan()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private enum RewindEventKind
	{

	}

	private sealed class RewindRoundFlags
	{
		public uint x76upyspXwV;

		public uint GNBupg2gm2c;

		public bool h14upHuO5Gq;

		public bool oZKup0ATr6e;

		public bool uKbupECcXvX;

		public bool y6XupuqvRkt;

		public byte dtyupKS9KYK;

		public int? AkHupPVFmII;

		public int fnlupG6BXmZ;

		public int zfwup6d4JcT;

		public HashSet<Plan> Ep5upowFbu6;

		public RewindRoundFlags()
		{
			Ep5upowFbu6 = new HashSet<Plan>();
		}

		static RewindRoundFlags()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class RewindCounterState
	{
		public int eZvupSNhrwr;

		public bool ougupxcx0Qo;

		public int[] UrnupccvqEV;

		public HashSet<byte> S2JuprArsqu;

		public RewindCounterState()
		{
			UrnupccvqEV = new int[8];
			S2JuprArsqu = new HashSet<byte>();
		}

		static RewindCounterState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class RewindCandidateState
	{
		public int wTEupLQbnDy;

		public int SJ1up8nmGtD;

		public readonly HashSet<Pet> ouIupObrWNd;

		public readonly HashSet<Pet> kBoupDZEcKN;

		public readonly Dictionary<Pet, HashSet<int>> QOhupJY7WGc;

		public RewindCandidateState()
		{
			ouIupObrWNd = new HashSet<Pet>();
			kBoupDZEcKN = new HashSet<Pet>();
			QOhupJY7WGc = new Dictionary<Pet, HashSet<int>>();
		}

		static RewindCandidateState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope43_0
	{
		public bool QW2usWVphKw;

		static CallbackScope43_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope51_0
	{
		public FightResult v8PusvhPoIu;

		static CallbackScope51_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope51_1
	{
		public Plan RknusZ9tqnB;

		static CallbackScope51_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope51_2
	{
		public int Unxusm7Reg0;

		public CallbackScope51_1 AjOusteOhsg;

		static CallbackScope51_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope51_3
	{
		public Pet Ud7usCxNt83;

		public RewindCounterState AZiushXe4aW;

		static CallbackScope51_3()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope54_0
	{
		public bool? ltXusRx9Bk7;

		static CallbackScope54_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_0
	{
		public Pet ATUus2wYOA2;

		public RewindCounterState R4Hus9jBwIY;

		static CallbackScope55_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope64_0
	{
		public SpiritState XMpussroVp0;

		static CallbackScope64_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope67_0
	{
		public RewindRoundFlags QalusASsmqG;

		static CallbackScope67_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint Species = 3308u;

	public const ushort Talent = 107;

	public const ushort PassiveSkill = 3673;

	private static readonly string[] WPkH4J32H1c;

	private readonly CombatModel hZUH4dXCv66;

	private readonly Dictionary<Pet, RewindRoundFlags> vlNH4Y5ge0l;

	private readonly Dictionary<Pet, RewindCandidateState> qZZH44JNXo1;

	private readonly Dictionary<Pet, RewindCounterState> eJ4H4eUB1eQ;

	private readonly Dictionary<uint, byte> f29H4iIk5VM;

	private readonly Dictionary<uint, AttackResInfo> nYqH4FrALa2;

	private readonly HashSet<Pet> tuhH47V5fDn;

	private readonly HashSet<uint> maLH4nX3UBr;

	private readonly HashSet<string> IcIH4a14Xe8;

	private readonly HashSet<string> FP3H43EPeEN;

	private readonly Dictionary<uint, (byte, byte, uint)> mP1H4VKLHqu;

	private readonly HashSet<(uint, byte, uint, byte, byte, uint)> XcPH4lfSff7;

	private readonly Dictionary<Pet, uint> LLtH4IXmJmg;

	private readonly Dictionary<Pet, (uint, uint, int, int, int)> o5UH4WDaH85;

	private uint iY0H4qZ358R;

	private uint bZiH4vkK61r;

	private int e60H4BkH9hj;

	private int OMWH4jenvUj;

	private bool HAjH4ZV5u06;

	private CombatCatalog? vdtH4U2Bpfg;

	public TimeRewindMechanics(CombatModel model)
	{
		vlNH4Y5ge0l = new Dictionary<Pet, RewindRoundFlags>();
		qZZH44JNXo1 = new Dictionary<Pet, RewindCandidateState>();
		eJ4H4eUB1eQ = new Dictionary<Pet, RewindCounterState>();
		f29H4iIk5VM = new Dictionary<uint, byte>();
		nYqH4FrALa2 = new Dictionary<uint, AttackResInfo>();
		tuhH47V5fDn = new HashSet<Pet>();
		maLH4nX3UBr = new HashSet<uint>();
		IcIH4a14Xe8 = new HashSet<string>(StringComparer.Ordinal);
		FP3H43EPeEN = new HashSet<string>(StringComparer.Ordinal);
		mP1H4VKLHqu = new Dictionary<uint, (byte, byte, uint)>();
		XcPH4lfSff7 = new HashSet<(uint, byte, uint, byte, byte, uint)>();
		LLtH4IXmJmg = new Dictionary<Pet, uint>();
		o5UH4WDaH85 = new Dictionary<Pet, (uint, uint, int, int, int)>();
		hZUH4dXCv66 = model;
	}

	public void Reset()
	{
		foreach (SpiritState item in hZUH4dXCv66.MySpirits.Concat(hZUH4dXCv66.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("time_rewind/", StringComparison.Ordinal)).ToArray();
			string[] array2 = array;
			foreach (string key in array2)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
		vlNH4Y5ge0l.Clear();
		qZZH44JNXo1.Clear();
		eJ4H4eUB1eQ.Clear();
		f29H4iIk5VM.Clear();
		nYqH4FrALa2.Clear();
		tuhH47V5fDn.Clear();
		maLH4nX3UBr.Clear();
		IcIH4a14Xe8.Clear();
		FP3H43EPeEN.Clear();
		mP1H4VKLHqu.Clear();
		o5UH4WDaH85.Clear();
		XcPH4lfSff7.Clear();
		LLtH4IXmJmg.Clear();
		iY0H4qZ358R = (bZiH4vkK61r = 0u);
		e60H4BkH9hj = (OMWH4jenvUj = 0);
		HAjH4ZV5u06 = false;
		vdtH4U2Bpfg = null;
	}

	public void Begin()
	{
		HAjH4ZV5u06 = true;
		f29H4iIk5VM[hZUH4dXCv66.MyUin] = (byte)hZUH4dXCv66.MyActiveIndex;
		f29H4iIk5VM[hZUH4dXCv66.RivalUin] = (byte)hZUH4dXCv66.RivalActiveIndex;
		e60H4BkH9hj = hZUH4dXCv66.State.WeatherId;
		OMWH4jenvUj = hZUH4dXCv66.State.WeatherLeft;
		pneH4c7NjE8();
	}

	private bool JMnHYs9OD5n(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != hZUH4dXCv66.MyUin)
			{
				return P_0 == hZUH4dXCv66.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? yFWHYTAwv7O(Pet P_0)
	{
		if (P_0.TxxukeUt7iC() != hZUH4dXCv66.MyUin)
		{
			if (P_0.TxxukeUt7iC() != hZUH4dXCv66.RivalUin)
			{
				return null;
			}
			return BattleState.Find(hZUH4dXCv66.RivalSpirits, P_0.ky0uk7hl8SH());
		}
		return BattleState.Find(hZUH4dXCv66.MySpirits, P_0.ky0uk7hl8SH());
	}

	private static bool KKeHYAK2dsn(SpiritState P_0)
	{
		if (P_0.Id != 3308)
		{
			return P_0.TalentId == 107;
		}
		return true;
	}

	private bool? Qi4HY1ihkk2(Pet P_0, SpiritState P_1)
	{
		bool? flag = ((P_1.TalentId != 0) ? new bool?(P_1.TalentId == 107 && P_1.TalentLevel > 0) : ((P_0.TxxukeUt7iC() == hZUH4dXCv66.MyUin) ? new bool?(false) : ((bool?)null)));
		bool? flag2 = ((tuhH47V5fDn.Contains(P_0) || ((IEnumerable<ushort>)P_1.SkillIds).Contains((ushort)3673)) ? new bool?(true) : (P_1.SkillIds.Any((ushort id) => id == 0) ? ((bool?)null) : new bool?(false)));
		if (flag != false && flag2 != false)
		{
			if (flag != true || flag2 != true)
			{
				return null;
			}
			return true;
		}
		return false;
	}

	private RewindRoundFlags sDAHYffXdg5(Pet P_0, SpiritState P_1)
	{
		if (!vlNH4Y5ge0l.TryGetValue(P_0, out var value) || value.x76upyspXwV != P_1.Id)
		{
			value = new RewindRoundFlags
			{
				x76upyspXwV = P_1.Id,
				oZKup0ATr6e = !HAjH4ZV5u06
			};
			bool? flag = Qi4HY1ihkk2(P_0, P_1);
			object obj;
			if (!flag.HasValue)
			{
				obj = new bool[2] { false, true };
			}
			else
			{
				bool valueOrDefault = flag == true;
				obj = new bool[1] { valueOrDefault };
			}
			bool[] array = (bool[])obj;
			bool[] array2 = array;
			foreach (bool p_ in array2)
			{
				byte[] array3 = (HAjH4ZV5u06 ? new byte[1] { 3 } : new byte[4] { 0, 1, 2, 3 });
				byte[] array4 = array3;
				foreach (byte p_2 in array4)
				{
					value.Ep5upowFbu6.Add(new Plan(p_, p_2, 0, P_3: false, P_4: false, P_5: false));
				}
			}
			vlNH4Y5ge0l[P_0] = value;
		}
		else
		{
			CallbackScope43_0 CS_0024_003C_003E8__locals2 = new CallbackScope43_0();
			bool? flag2 = Qi4HY1ihkk2(P_0, P_1);
			if (flag2.HasValue)
			{
				CS_0024_003C_003E8__locals2.QW2usWVphKw = flag2 == true;
				HashSet<Plan> hashSet = value.Ep5upowFbu6.Where((Plan p) => p.CqQukqfpgSX() == CS_0024_003C_003E8__locals2.QW2usWVphKw).ToHashSet();
				if (hashSet.Count > 0)
				{
					value.Ep5upowFbu6 = hashSet;
				}
			}
		}
		return value;
	}

	private RewindCandidateState Target(Pet pet)
	{
		if (!qZZH44JNXo1.TryGetValue(pet, out var value))
		{
			return qZZH44JNXo1[pet] = new RewindCandidateState();
		}
		return value;
	}

	private void PoYHYz3QI18(uint P_0, byte P_1, uint P_2, bool P_3, bool P_4)
	{
		bool flag = !JMnHYs9OD5n(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = yFWHYTAwv7O(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = f29H4iIk5VM.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		if (valueOrDefault > 0)
		{
			LLtH4IXmJmg[new Pet(P_0, valueOrDefault)] = P_2;
		}
		LLtH4IXmJmg.Remove(new Pet(P_0, P_1));
		if (valueOrDefault > 0)
		{
			if (vlNH4Y5ge0l.TryGetValue(new Pet(P_0, valueOrDefault), out var value))
			{
				value.h14upHuO5Gq = false;
			}
			o5UH4WDaH85.Remove(new Pet(P_0, valueOrDefault));
			if (KKeHYAK2dsn(spiritState))
			{
				Pet p_ = new Pet(P_0, P_1);
				RewindRoundFlags rewindRoundFlags = sDAHYffXdg5(p_, spiritState);
				rewindRoundFlags.h14upHuO5Gq = true;
				rewindRoundFlags.GNBupg2gm2c = (P_3 ? P_2 : (P_2 + 1));
				rewindRoundFlags.dtyupKS9KYK = 0;
				rewindRoundFlags.AkHupPVFmII = null;
				rewindRoundFlags.uKbupECcXvX = (rewindRoundFlags.y6XupuqvRkt = false);
				rewindRoundFlags.Ep5upowFbu6 = rewindRoundFlags.Ep5upowFbu6.Select(delegate(Plan p)
				{
					Plan result = p;
					result.qFfukhOVSHc(P_0: false);
					return result;
				}).ToHashSet();
				if (P_3)
				{
					bHdH4bUglxk(p_, rewindRoundFlags, P_2, P_4);
				}
			}
		}
		f29H4iIk5VM[P_0] = P_1;
	}

	private void bHdH4bUglxk(Pet P_0, RewindRoundFlags P_1, uint P_2, bool P_3)
	{
		uint num = ((P_0.TxxukeUt7iC() == hZUH4dXCv66.MyUin) ? hZUH4dXCv66.RivalUin : hZUH4dXCv66.MyUin);
		Pet pet = new Pet(num, f29H4iIk5VM.GetValueOrDefault(num));
		SpiritState spiritState = yFWHYTAwv7O(pet);
		if (spiritState != null && spiritState.Id != 0)
		{
			P_1.dtyupKS9KYK = pet.ky0uk7hl8SH();
			P_1.AkHupPVFmII = ((P_3 && eJ4H4eUB1eQ.TryGetValue(pet, out var value) && value.ougupxcx0Qo) ? new int?(value.eZvupSNhrwr) : ((spiritState.MaxHp > 0) ? new int?(spiritState.Hp) : ((int?)null)));
			P_1.fnlupG6BXmZ = (P_3 ? e60H4BkH9hj : ((hZUH4dXCv66.State.WeatherEndRound > P_2) ? hZUH4dXCv66.State.WeatherId : 0));
			P_1.zfwup6d4JcT = ((P_1.fnlupG6BXmZ != 0) ? (P_3 ? OMWH4jenvUj : ((int)(hZUH4dXCv66.State.WeatherEndRound - P_2))) : 0);
		}
	}

	private void EmLH4yMDnTT(uint P_0, bool P_1)
	{
		foreach (var (p_, rewindRoundFlags2) in vlNH4Y5ge0l)
		{
			if (rewindRoundFlags2.h14upHuO5Gq && rewindRoundFlags2.dtyupKS9KYK == 0 && rewindRoundFlags2.GNBupg2gm2c == P_0 && f29H4iIk5VM.GetValueOrDefault(p_.TxxukeUt7iC()) == p_.ky0uk7hl8SH())
			{
				bHdH4bUglxk(p_, rewindRoundFlags2, P_0, P_1);
			}
		}
	}

	public void OnReplace(ReplaceSpirit change)
	{
		if (JMnHYs9OD5n(change.Id) && change.OldIndex != change.NewIndex)
		{
			if (!f29H4iIk5VM.ContainsKey(change.Id))
			{
				f29H4iIk5VM[change.Id] = change.OldIndex;
			}
			uint num = hZUH4dXCv66.Round + 1;
			bool p_ = yFWHYTAwv7O(new Pet(change.Id, change.OldIndex))?.Died ?? false;
			PoYHYz3QI18(change.Id, change.NewIndex, num, p_, P_4: false);
			mP1H4VKLHqu[change.Id] = (change.OldIndex, change.NewIndex, num);
			pneH4c7NjE8();
		}
	}

	private void d26H4gi8FxC(uint P_0, byte P_1, uint P_2)
	{
		if ((mP1H4VKLHqu.TryGetValue(P_0, out var value) && value.Item3 >= P_2 && f29H4iIk5VM.GetValueOrDefault(P_0) == value.Item2 && P_1 == value.Item1) || (f29H4iIk5VM.GetValueOrDefault(P_0) != P_1 && LLtH4IXmJmg.GetValueOrDefault(new Pet(P_0, P_1)) >= P_2))
		{
			return;
		}
		Pet pet = new Pet(P_0, f29H4iIk5VM.GetValueOrDefault(P_0));
		bool p_;
		bool flag;
		if (!eJ4H4eUB1eQ.TryGetValue(pet, out var value2) || !value2.ougupxcx0Qo)
		{
			SpiritState spiritState = yFWHYTAwv7O(pet);
			if (spiritState == null)
			{
				p_ = false;
				goto IL_010b;
			}
			flag = spiritState.Died;
		}
		else
		{
			flag = value2.eZvupSNhrwr == 0;
		}
		p_ = flag;
		goto IL_010b;
		IL_010b:
		PoYHYz3QI18(P_0, P_1, P_2, p_, P_4: true);
	}

	public bool BeginDecision(uint round)
	{
		if (round < iY0H4qZ358R)
		{
			return false;
		}
		bZiH4vkK61r = Math.Max(bZiH4vkK61r, round);
		EmLH4yMDnTT(round, P_1: false);
		return pneH4c7NjE8();
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		CallbackScope51_0 CS_0024_003C_003E8__locals41 = new CallbackScope51_0();
		CS_0024_003C_003E8__locals41.v8PusvhPoIu = result;
		if ((vlNH4Y5ge0l.Count == 0 && qZZH44JNXo1.Count == 0 && !hZUH4dXCv66.MySpirits.Any(KKeHYAK2dsn) && !hZUH4dXCv66.RivalSpirits.Any(KKeHYAK2dsn)) || CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round < hZUH4dXCv66.Round || CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round < iY0H4qZ358R)
		{
			return;
		}
		vdtH4U2Bpfg = cat ?? vdtH4U2Bpfg;
		if (CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round != iY0H4qZ358R || eJ4H4eUB1eQ.Count == 0)
		{
			if (iY0H4qZ358R != 0 && CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round > iY0H4qZ358R + 1)
			{
				foreach (RewindRoundFlags value3 in vlNH4Y5ge0l.Values)
				{
					value3.oZKup0ATr6e = true;
					value3.Ep5upowFbu6 = value3.Ep5upowFbu6.SelectMany(delegate(Plan p)
					{
						CallbackScope51_1 CS_0024_003C_003E8__locals47 = new CallbackScope51_1();
						CS_0024_003C_003E8__locals47.RknusZ9tqnB = p;
						return Enumerable.Range(0, (!CS_0024_003C_003E8__locals47.RknusZ9tqnB.CqQukqfpgSX()) ? 1 : (CS_0024_003C_003E8__locals47.RknusZ9tqnB.bRiukjSP2WD() + 1)).SelectMany(delegate(int n)
						{
							CallbackScope51_2 CS_0024_003C_003E8__locals52 = new CallbackScope51_2();
							CS_0024_003C_003E8__locals52.AjOusteOhsg = CS_0024_003C_003E8__locals47;
							CS_0024_003C_003E8__locals52.Unxusm7Reg0 = n;
							return Enumerable.Range(0, 4).Select(delegate(int h)
							{
								Plan result2 = CS_0024_003C_003E8__locals52.AjOusteOhsg.RknusZ9tqnB;
								result2.t5GukZk3fE1(CS_0024_003C_003E8__locals52.AjOusteOhsg.RknusZ9tqnB.CqQukqfpgSX() ? ((byte)CS_0024_003C_003E8__locals52.Unxusm7Reg0) : CS_0024_003C_003E8__locals52.AjOusteOhsg.RknusZ9tqnB.bRiukjSP2WD());
								result2.vaLuktukP8l((byte)h);
								return result2;
							});
						});
					}).ToHashSet();
				}
			}
			iY0H4qZ358R = CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round;
			nYqH4FrALa2.Clear();
			maLH4nX3UBr.Clear();
			IcIH4a14Xe8.Clear();
			FP3H43EPeEN.Clear();
			eJ4H4eUB1eQ.Clear();
			XcPH4lfSff7.Clear();
			Pet[] array = LLtH4IXmJmg.Where(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Value < CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round;
			}).Select(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Key;
			}).ToArray();
			foreach (Pet key in array)
			{
				LLtH4IXmJmg.Remove(key);
			}
			e60H4BkH9hj = ((hZUH4dXCv66.State.WeatherEndRound > CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round) ? hZUH4dXCv66.State.WeatherId : 0);
			OMWH4jenvUj = (int)((e60H4BkH9hj != 0) ? (hZUH4dXCv66.State.WeatherEndRound - CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round) : 0);
			(uint, List<SpiritState>)[] array2 = new(uint, List<SpiritState>)[2]
			{
				(hZUH4dXCv66.MyUin, hZUH4dXCv66.MySpirits),
				(hZUH4dXCv66.RivalUin, hZUH4dXCv66.RivalSpirits)
			};
			for (int num = 0; num < array2.Length; num++)
			{
				(uint, List<SpiritState>) tuple = array2[num];
				var (p_, _) = tuple;
				foreach (SpiritState item in tuple.Item2)
				{
					eJ4H4eUB1eQ[new Pet(p_, (byte)item.Index)] = new RewindCounterState
					{
						eZvupSNhrwr = item.Hp,
						ougupxcx0Qo = (item.MaxHp > 0),
						UrnupccvqEV = (int[])item.Stages.Clone(),
						S2JuprArsqu = item.Buffs.Select((BuffInfo b) => b.Id).ToHashSet()
					};
				}
			}
			EmLH4yMDnTT(CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round, P_1: true);
		}
		foreach (AttackResInfo item2 in CS_0024_003C_003E8__locals41.v8PusvhPoIu.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			if (!JMnHYs9OD5n(item2.OffenseId))
			{
				continue;
			}
			byte skillType = item2.SkillType;
			if (skillType >= 1 && skillType <= 4 && !nYqH4FrALa2.TryAdd(item2.OffenseId, item2))
			{
				AttackResInfo p_2 = nYqH4FrALa2[item2.OffenseId];
				if (KBcH4GNLCY5(p_2, item2) && !vGoH4Pqo8R6(p_2) && vGoH4Pqo8R6(item2))
				{
					nYqH4FrALa2[item2.OffenseId] = item2;
				}
			}
		}
		foreach (FightBlock block in CS_0024_003C_003E8__locals41.v8PusvhPoIu.Blocks)
		{
			CallbackScope51_3 CS_0024_003C_003E8__locals44 = new CallbackScope51_3();
			if (block.Value is BuffAffect buffAffect)
			{
				GNpH4Milas5(buffAffect);
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					GNpH4Milas5(other);
				}
			}
			else
			{
				if (!(block.Value is AttackResInfo attackResInfo) || !JMnHYs9OD5n(attackResInfo.OffenseId) || !IcIH4a14Xe8.Add(JsonSerializer.Serialize(attackResInfo)))
				{
					continue;
				}
				byte skillType2 = attackResInfo.SkillType;
				if (skillType2 >= 1 && skillType2 <= 4 && XcPH4lfSff7.Add((attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.DefenseId, attackResInfo.DefenseIndex, attackResInfo.SkillType, attackResInfo.SkillId)))
				{
					if (attackResInfo.SkillType == 2)
					{
						uint skillId = attackResInfo.SkillId;
						if (skillId >= 1 && skillId <= 6)
						{
							PoYHYz3QI18(attackResInfo.OffenseId, (byte)attackResInfo.SkillId, CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round, P_3: false, P_4: true);
							if (vlNH4Y5ge0l.TryGetValue(new Pet(attackResInfo.OffenseId, (byte)attackResInfo.SkillId), out var value) && value.h14upHuO5Gq && value.GNBupg2gm2c == CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round)
							{
								value.GNBupg2gm2c = CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round + 1;
								value.dtyupKS9KYK = 0;
								value.AkHupPVFmII = null;
							}
							mP1H4VKLHqu.Remove(attackResInfo.OffenseId);
						}
					}
					else
					{
						d26H4gi8FxC(attackResInfo.OffenseId, attackResInfo.OffenseIndex, CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round);
					}
					if (JMnHYs9OD5n(attackResInfo.DefenseId) && (attackResInfo.SkillType == 2 || f29H4iIk5VM.GetValueOrDefault(attackResInfo.OffenseId) == attackResInfo.OffenseIndex))
					{
						d26H4gi8FxC(attackResInfo.DefenseId, attackResInfo.DefenseIndex, CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round);
					}
				}
				CS_0024_003C_003E8__locals44.Ud7usCxNt83 = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				SpiritState spiritState = yFWHYTAwv7O(CS_0024_003C_003E8__locals44.Ud7usCxNt83);
				bool flag = spiritState != null && KKeHYAK2dsn(spiritState) && attackResInfo.SkillId == 3673;
				if (flag)
				{
					skillType2 = attackResInfo.SkillType;
					bool flag2 = ((skillType2 == 1 || skillType2 == 5) ? true : false);
					flag = flag2;
				}
				if (flag && vGoH4Pqo8R6(attackResInfo))
				{
					tuhH47V5fDn.Add(CS_0024_003C_003E8__locals44.Ud7usCxNt83);
				}
				AttackResInfo value2;
				bool flag3 = attackResInfo.SkillType == 1 && vGoH4Pqo8R6(attackResInfo) && nYqH4FrALa2.TryGetValue(attackResInfo.OffenseId, out value2) && KBcH4GNLCY5(value2, attackResInfo) && maLH4nX3UBr.Add(attackResInfo.OffenseId);
				bool? flag4 = ((spiritState != null && KKeHYAK2dsn(spiritState) && flag3) ? ByRH4K3LSIN(CS_0024_003C_003E8__locals44.Ud7usCxNt83, attackResInfo, CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round) : new bool?(false));
				int num2 = ((spiritState != null) ? (KKeHYAK2dsn(spiritState) ? 1 : 0) : 0);
				if ((num2 & (flag3 ? 1 : 0)) != 0 && (flag4 ?? true))
				{
					RewindRoundFlags rewindRoundFlags = sDAHYffXdg5(CS_0024_003C_003E8__locals44.Ud7usCxNt83, spiritState);
					HashSet<Plan> hashSet = ((!flag4.HasValue) ? rewindRoundFlags.Ep5upowFbu6.ToHashSet() : null);
					uint num3 = ((CS_0024_003C_003E8__locals44.Ud7usCxNt83.TxxukeUt7iC() == hZUH4dXCv66.MyUin) ? hZUH4dXCv66.RivalUin : hZUH4dXCv66.MyUin);
					Pet pet = new Pet(num3, f29H4iIk5VM.GetValueOrDefault(num3));
					uint num4 = ((rewindRoundFlags.h14upHuO5Gq && CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round >= rewindRoundFlags.GNBupg2gm2c) ? (CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round - rewindRoundFlags.GNBupg2gm2c + 1) : 0u);
					RewindCandidateState valueOrDefault = qZZH44JNXo1.GetValueOrDefault(pet);
					if (num4 == 4 && attackResInfo.SkillId == 3673 && eJ4H4eUB1eQ.TryGetValue(CS_0024_003C_003E8__locals44.Ud7usCxNt83, out CS_0024_003C_003E8__locals44.AZiushXe4aW) && rewindRoundFlags.Ep5upowFbu6.Any((Plan p) => p.CqQukqfpgSX()) && attackResInfo.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals44.Ud7usCxNt83.TxxukeUt7iC() && af.Index == CS_0024_003C_003E8__locals44.Ud7usCxNt83.ky0uk7hl8SH() && af.ProVars.Dp < 0 && Math.Clamp(CS_0024_003C_003E8__locals44.AZiushXe4aW.UrnupccvqEV[6] + af.ProVars.Dp, -6, 6) == -3))
					{
						rewindRoundFlags.Ep5upowFbu6.RemoveWhere((Plan p) => !p.CqQukqfpgSX());
					}
					if (num4 == 4 && rewindRoundFlags.dtyupKS9KYK == pet.ky0uk7hl8SH() && (valueOrDefault == null || valueOrDefault.wTEupLQbnDy == 0))
					{
						rewindRoundFlags.uKbupECcXvX = rewindRoundFlags.Ep5upowFbu6.Any((Plan p) => p.CqQukqfpgSX());
						rewindRoundFlags.y6XupuqvRkt = flag4 == true && rewindRoundFlags.Ep5upowFbu6.All((Plan p) => p.CqQukqfpgSX()) && (valueOrDefault?.SJ1up8nmGtD ?? 0) == 0;
					}
					if (num4 >= 5 && rewindRoundFlags.dtyupKS9KYK != 0 && rewindRoundFlags.dtyupKS9KYK == pet.ky0uk7hl8SH())
					{
						AluH4Hiu3fQ(CS_0024_003C_003E8__locals44.Ud7usCxNt83, rewindRoundFlags, pet, (!flag4.HasValue) ? ((RewindEventKind)2) : LBBH40ZQBYe(attackResInfo.SkillId));
					}
					nuBH4ET98sb(CS_0024_003C_003E8__locals44.Ud7usCxNt83, rewindRoundFlags, attackResInfo, pet);
					if (hashSet != null)
					{
						rewindRoundFlags.Ep5upowFbu6.UnionWith(hashSet);
						rewindRoundFlags.oZKup0ATr6e = true;
					}
					if (attackResInfo.SkillId == 3676 && !attackResInfo.IsMiss && !o5UH4WDaH85.ContainsKey(CS_0024_003C_003E8__locals44.Ud7usCxNt83))
					{
						int[] source = ((IEnumerable<Plan>)rewindRoundFlags.Ep5upowFbu6).Select((Func<Plan, int>)((Plan p) => p.bRiukjSP2WD())).Distinct().ToArray();
						if (source.Max() > 0)
						{
							o5UH4WDaH85[CS_0024_003C_003E8__locals44.Ud7usCxNt83] = (attackResInfo.SkillId, CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round, 1, 1 + source.Min(), 1 + source.Max());
						}
					}
					trace?.Invoke($"time-rewind round={CS_0024_003C_003E8__locals41.v8PusvhPoIu.Round} side={((CS_0024_003C_003E8__locals44.Ud7usCxNt83.TxxukeUt7iC() == hZUH4dXCv66.MyUin) ? "my" : "rival")} index={CS_0024_003C_003E8__locals44.Ud7usCxNt83.ky0uk7hl8SH()} skill={attackResInfo.SkillId} candidates={rewindRoundFlags.Ep5upowFbu6.Count}");
				}
				yGPH4oXkiUe(attackResInfo);
				if (attackResInfo.Weather != 0)
				{
					e60H4BkH9hj = attackResInfo.Weather;
					OMWH4jenvUj = attackResInfo.SkillBgFlag;
				}
			}
		}
		pneH4c7NjE8();
	}

	private void AluH4Hiu3fQ(Pet P_0, RewindRoundFlags P_1, Pet P_2, RewindEventKind P_3)
	{
		if (P_3 == (RewindEventKind)0)
		{
			return;
		}
		SpiritState spiritState = yFWHYTAwv7O(P_2);
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		HashSet<Plan> ep5upowFbu = P_1.Ep5upowFbu6;
		HashSet<Plan> hashSet = new HashSet<Plan>();
		int num = 0;
		foreach (Plan item2 in ep5upowFbu)
		{
			int num2;
			if (item2.CqQukqfpgSX() && !item2.PBZukCBf5Zo())
			{
				num2 = ((item2.bRiukjSP2WD() > 0) ? 1 : 0);
				if (num2 != 0)
				{
					num++;
					Plan item = item2;
					item.t5GukZk3fE1((byte)(item2.bRiukjSP2WD() - 1));
					item.vaLuktukP8l(3);
					item.qFfukhOVSHc(P_0: true);
					hashSet.Add(item);
				}
			}
			else
			{
				num2 = 0;
			}
			if (num2 == 0 || P_3 == (RewindEventKind)2)
			{
				hashSet.Add(item2);
			}
		}
		P_1.Ep5upowFbu6 = hashSet;
		if (num == 0)
		{
			return;
		}
		RewindCandidateState rewindCandidateState = Target(P_2);
		rewindCandidateState.ouIupObrWNd.Add(P_0);
		rewindCandidateState.SJ1up8nmGtD = Math.Min(3 * rewindCandidateState.ouIupObrWNd.Count, rewindCandidateState.SJ1up8nmGtD + 1);
		if (P_3 == (RewindEventKind)1 && num == ep5upowFbu.Count)
		{
			rewindCandidateState.wTEupLQbnDy++;
		}
		foreach (HashSet<int> value in rewindCandidateState.QOhupJY7WGc.Values)
		{
			if (value.Contains(3))
			{
				value.Add(5);
			}
		}
	}

	private static RewindEventKind LBBH40ZQBYe(uint P_0)
	{
		switch (P_0)
		{
		default:
			return (RewindEventKind)2;
		case 3675u:
		case 3676u:
		case 3677u:
			return (RewindEventKind)1;
		case 3673u:
		case 3674u:
			return (RewindEventKind)0;
		}
	}

	private void nuBH4ET98sb(Pet P_0, RewindRoundFlags P_1, AttackResInfo P_2, Pet P_3)
	{
		CombatSkill combatSkill = vdtH4U2Bpfg?.Skill(P_2.SkillId);
		bool flag2;
		if (combatSkill == null)
		{
			uint skillId = P_2.SkillId;
			bool flag = skillId - 3675 <= 2;
			flag2 = flag;
		}
		else
		{
			flag2 = combatSkill.PowerValue > 0;
		}
		if (flag2)
		{
			P_1.Ep5upowFbu6 = P_1.Ep5upowFbu6.Select(delegate(Plan p)
			{
				Plan result = p;
				result.wkRukQuJMTD(P_0: false);
				result.z99uk9GMdGd(P_0: false);
				return result;
			}).ToHashSet();
		}
		if (P_2.IsMiss)
		{
			return;
		}
		if (P_2.SkillId != 3674)
		{
			if (P_2.SkillId == 3677)
			{
				CallbackScope54_0 CS_0024_003C_003E8__locals3 = new CallbackScope54_0();
				CS_0024_003C_003E8__locals3.ltXusRx9Bk7 = k3jH4ulFhCc(P_0, P_2);
				P_1.Ep5upowFbu6 = P_1.Ep5upowFbu6.SelectMany(delegate(Plan p)
				{
					if (CS_0024_003C_003E8__locals3.ltXusRx9Bk7 == true)
					{
						Plan[] array = new Plan[1];
						Plan plan = p;
						plan.vaLuktukP8l((byte)Math.Min(3, p.Onbukm2CAbK() + 1));
						array[0] = plan;
						return array;
					}
					if (CS_0024_003C_003E8__locals3.ltXusRx9Bk7 != false)
					{
						Plan[] array2 = new Plan[2]
						{
							p,
							default(Plan)
						};
						Plan plan2 = p;
						plan2.vaLuktukP8l((byte)Math.Min(3, p.Onbukm2CAbK() + 1));
						array2[1] = plan2;
						return array2;
					}
					return new Plan[1] { p };
				}).ToHashSet();
			}
			else
			{
				if (P_2.SkillId != 3675 || ((P_2.Weather != 0) ? P_2.SkillBgFlag : OMWH4jenvUj) < 6)
				{
					return;
				}
				P_1.Ep5upowFbu6 = P_1.Ep5upowFbu6.Select(delegate(Plan p)
				{
					Plan result = p;
					result.vaLuktukP8l((byte)Math.Min(3, p.Onbukm2CAbK() + 1));
					return result;
				}).ToHashSet();
				RewindCandidateState rewindCandidateState = Target(P_3);
				HashSet<int> hashSet = new HashSet<int>();
				if (rewindCandidateState.wTEupLQbnDy <= 0)
				{
					hashSet.Add(3);
					if (rewindCandidateState.SJ1up8nmGtD > 0)
					{
						hashSet.Add(5);
					}
				}
				else
				{
					hashSet.Add(5);
				}
				rewindCandidateState.QOhupJY7WGc[P_0] = hashSet;
			}
		}
		else
		{
			P_1.Ep5upowFbu6 = P_1.Ep5upowFbu6.Select(delegate(Plan p)
			{
				Plan result = p;
				result.wkRukQuJMTD(p.gxSukRH1EUA() || p.Onbukm2CAbK() >= 1);
				result.z99uk9GMdGd(p.dtNuk212DZO() || p.Onbukm2CAbK() == 3);
				result.vaLuktukP8l((byte)((p.Onbukm2CAbK() == 3) ? 1 : p.Onbukm2CAbK()));
				return result;
			}).ToHashSet();
		}
	}

	private bool? k3jH4ulFhCc(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope55_0 CS_0024_003C_003E8__locals8 = new CallbackScope55_0();
		CS_0024_003C_003E8__locals8.ATUus2wYOA2 = P_0;
		if (eJ4H4eUB1eQ.TryGetValue(CS_0024_003C_003E8__locals8.ATUus2wYOA2, out CS_0024_003C_003E8__locals8.R4Hus9jBwIY))
		{
			AttackAffect[] array = P_1.AttackAffects.Where((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals8.ATUus2wYOA2.TxxukeUt7iC() && af.Index == CS_0024_003C_003E8__locals8.ATUus2wYOA2.ky0uk7hl8SH()).ToArray();
			if (!array.SelectMany((AttackAffect af) => af.BuffVars).Any(delegate(BuffInfo b)
			{
				if (b.BuffType == 2)
				{
					byte id = b.Id;
					if (id >= 1)
					{
						return id <= 13;
					}
					return false;
				}
				return false;
			}))
			{
				AttackAffect[] array2 = array;
				foreach (AttackAffect attackAffect in array2)
				{
					if (new int[8]
					{
						attackAffect.ProVars.Pa,
						attackAffect.ProVars.Pd,
						attackAffect.ProVars.Ma,
						attackAffect.ProVars.Md,
						attackAffect.ProVars.Ve,
						attackAffect.ProVars.Sp,
						attackAffect.ProVars.Dp,
						attackAffect.ProVars.Crit
					}.Where((int n, int i) => n > 0 && CS_0024_003C_003E8__locals8.R4Hus9jBwIY.UrnupccvqEV[i] < 0).Any())
					{
						return true;
					}
				}
				if (CS_0024_003C_003E8__locals8.R4Hus9jBwIY.UrnupccvqEV.Any((int n) => n < 0) || CS_0024_003C_003E8__locals8.R4Hus9jBwIY.S2JuprArsqu.Any((byte id) => id >= 1 && id <= 13))
				{
					return null;
				}
				return false;
			}
			return true;
		}
		return null;
	}

	private bool? ByRH4K3LSIN(Pet P_0, AttackResInfo P_1, uint P_2)
	{
		if (o5UH4WDaH85.TryGetValue(P_0, out var value) && value.Item1 == P_1.SkillId && value.Item2 + 1 == P_2 && value.Item3 < value.Item5)
		{
			o5UH4WDaH85[P_0] = (value.Item1, P_2, value.Item3 + 1, value.Item4, value.Item5);
			return null;
		}
		o5UH4WDaH85.Remove(P_0);
		return true;
	}

	private static bool vGoH4Pqo8R6(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Count > 0;
		}
		return true;
	}

	private static bool KBcH4GNLCY5(AttackResInfo P_0, AttackResInfo P_1)
	{
		if (P_0.OffenseId == P_1.OffenseId && P_0.OffenseIndex == P_1.OffenseIndex && P_0.SkillType == P_1.SkillType)
		{
			return P_0.SkillId == P_1.SkillId;
		}
		return false;
	}

	private bool fZTH46vJqZd(AttackResInfo P_0, AttackAffect P_1)
	{
		if (P_0.SkillType == 1 && !P_0.IsMiss && P_0.SkillId != 3599)
		{
			if (P_0.DefenseId != P_1.Id || P_0.DefenseIndex != P_1.Index)
			{
				return false;
			}
			uint num = ((P_1.Id == hZUH4dXCv66.MyUin) ? hZUH4dXCv66.RivalUin : ((P_1.Id == hZUH4dXCv66.RivalUin) ? hZUH4dXCv66.MyUin : 0u));
			if (num != 0 && P_0.OffenseId == num && P_1.HpVar.HitTimes > 0 && P_1.HpVar.HpV < 0)
			{
				return P_1.HpVar.HpLeft == 0;
			}
			return false;
		}
		return false;
	}

	private void yGPH4oXkiUe(AttackResInfo P_0)
	{
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (!FP3H43EPeEN.Add(JsonSerializer.Serialize(new
			{
				P_0.OffenseId, P_0.OffenseIndex, P_0.SkillType, P_0.SkillId, attackAffect.Id, attackAffect.Index, attackAffect.IsPp, attackAffect.HpVar, attackAffect.ProVars, attackAffect.HasAllHp,
				attackAffect.AllSpiritsHp, attackAffect.BuffVars
			})))
			{
				continue;
			}
			w6tH4SF9kIp(new Pet(attackAffect.Id, attackAffect.Index), attackAffect.HpVar, attackAffect.ProVars, attackAffect.BuffVars, attackAffect.IsPp, fZTH46vJqZd(P_0, attackAffect));
			if (attackAffect.HasAllHp)
			{
				for (int i = 0; i < attackAffect.AllSpiritsHp.Count && i < 6; i++)
				{
					u8PH4xkAhtu(new Pet(attackAffect.Id, (byte)(i + 1)), attackAffect.AllSpiritsHp[i], P_2: false);
				}
			}
		}
	}

	private void GNpH4Milas5(BuffAffect P_0)
	{
		if (FP3H43EPeEN.Add(JsonSerializer.Serialize(new
		{
			Kind = "buff",
			Id = P_0.Id,
			Index = P_0.Index,
			BuffId = P_0.BuffId,
			IsRemove = P_0.IsRemove,
			HpVar = P_0.HpVar,
			ProVars = P_0.ProVars
		})))
		{
			w6tH4SF9kIp(new Pet(P_0.Id, P_0.Index), P_0.HpVar, P_0.ProVars, new BuffInfo[1]
			{
				new BuffInfo(P_0.BuffId, (byte)((P_0.IsRemove == 0) ? 1u : 2u), 0)
			});
		}
	}

	private void w6tH4SF9kIp(Pet P_0, HpVar P_1, SpiritProps P_2, IEnumerable<BuffInfo> P_3, bool P_4 = false, bool P_5 = false)
	{
		if (!eJ4H4eUB1eQ.TryGetValue(P_0, out var value))
		{
			return;
		}
		if (P_1.HitTimes > 0 || (!P_4 && (P_1.HpV != 0 || P_1.HpLeft > 0)))
		{
			u8PH4xkAhtu(P_0, P_1.HpLeft, P_5 && P_1.HpV < 0);
		}
		int[] array = new int[8] { P_2.Pa, P_2.Pd, P_2.Ma, P_2.Md, P_2.Ve, P_2.Sp, P_2.Dp, P_2.Crit };
		int num = 0;
		do
		{
			value.UrnupccvqEV[num] = Math.Clamp(value.UrnupccvqEV[num] + array[num], (num == 5) ? (-12) : (-6), 6);
			num++;
		}
		while (num < 8);
		foreach (BuffInfo item in P_3)
		{
			if (item.BuffType != 2)
			{
				if (item.BuffType == 1)
				{
					value.S2JuprArsqu.Add(item.Id);
				}
			}
			else
			{
				value.S2JuprArsqu.Remove(item.Id);
			}
		}
	}

	private void u8PH4xkAhtu(Pet P_0, int P_1, bool P_2)
	{
		if (!eJ4H4eUB1eQ.TryGetValue(P_0, out var value))
		{
			return;
		}
		bool flag = value.ougupxcx0Qo && value.eZvupSNhrwr > 0 && P_1 == 0;
		value.eZvupSNhrwr = P_1;
		value.ougupxcx0Qo = true;
		SpiritState spiritState = yFWHYTAwv7O(P_0);
		if (flag && P_2 && spiritState != null && KKeHYAK2dsn(spiritState) && (tuhH47V5fDn.Contains(P_0) || ((IEnumerable<ushort>)spiritState.SkillIds).Contains((ushort)3673)))
		{
			uint num = ((P_0.TxxukeUt7iC() == hZUH4dXCv66.MyUin) ? hZUH4dXCv66.RivalUin : hZUH4dXCv66.MyUin);
			Pet pet = new Pet(num, f29H4iIk5VM.GetValueOrDefault(num));
			SpiritState spiritState2 = yFWHYTAwv7O(pet);
			if (spiritState2 != null && spiritState2.Id != 0)
			{
				Target(pet).kBoupDZEcKN.Add(P_0);
			}
		}
	}

	private bool pneH4c7NjE8()
	{
		(SpiritState, string, TalentDisplayMark)[] source = hZUH4dXCv66.MySpirits.Concat(hZUH4dXCv66.RivalSpirits).SelectMany(delegate(SpiritState sp)
		{
			CallbackScope64_0 CS_0024_003C_003E8__locals3 = new CallbackScope64_0();
			CS_0024_003C_003E8__locals3.XMpussroVp0 = sp;
			return WPkH4J32H1c.Select((string key) => (XMpussroVp0: CS_0024_003C_003E8__locals3.XMpussroVp0, key: key, CS_0024_003C_003E8__locals3.XMpussroVp0.TalentDisplayMarks.GetValueOrDefault(key)));
		}).ToArray();
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(hZUH4dXCv66.MyUin, hZUH4dXCv66.MySpirits),
			(hZUH4dXCv66.RivalUin, hZUH4dXCv66.RivalSpirits)
		};
		for (int num = 0; num < array.Length; num++)
		{
			(uint, List<SpiritState>) tuple = array[num];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				item.TalentDisplayMarks.Remove("time_rewind/pending");
				Pet pet = new Pet(p_, (byte)item.Index);
				if (!KKeHYAK2dsn(item))
				{
					item.TalentDisplayMarks.Remove("time_rewind/self");
				}
				else
				{
					RewindRoundFlags rewindRoundFlags = sDAHYffXdg5(pet, item);
					item.TalentDisplayMarks["time_rewind/self"] = new TalentDisplayMark("time_rewind", q6SH45lvgKq(rewindRoundFlags), null, HoverOnly: true, "回溯" + PetSlotListFormatter.tXVgCTWAK91(((IEnumerable<Plan>)rewindRoundFlags.Ep5upowFbu6).Select((Func<Plan, int>)((Plan p) => p.bRiukjSP2WD())), 3) + "·协律" + PetSlotListFormatter.tXVgCTWAK91(((IEnumerable<Plan>)rewindRoundFlags.Ep5upowFbu6).Select((Func<Plan, int>)((Plan p) => p.Onbukm2CAbK())), 3) + (rewindRoundFlags.Ep5upowFbu6.Any((Plan p) => !p.CqQukqfpgSX()) ? "（启用候选）" : ""));
				}
				if (!qZZH44JNXo1.TryGetValue(pet, out var value))
				{
					continue;
				}
				bool flag = value.wTEupLQbnDy > 0;
				bool flag2 = value.kBoupDZEcKN.Count > 0;
				bool flag3 = flag && flag2;
				string text = (flag3 ? "易伤56.25%" : "易伤25%");
				string text2 = (flag3 ? "\n回溯与亡语易伤同时生效，承伤系数为1.25×1.25。" : "");
				if (value.SJ1up8nmGtD > 0)
				{
					string count = (flag ? null : "?");
					object obj = ((value.wTEupLQbnDy != value.SJ1up8nmGtD) ? $"可能已回溯：确认{value.wTEupLQbnDy}次，至多{value.SJ1up8nmGtD}次；血脉或技能目标方向未完全公开。" : $"已观察到{value.wTEupLQbnDy}次回溯。");
					string text3 = (string)obj;
					string text4 = (flag ? "时光回溯标记（本场永久）" : "时光回溯标记（待确认）");
					object obj2 = ((value.wTEupLQbnDy == value.SJ1up8nmGtD) ? $"被回溯{value.wTEupLQbnDy}次" : "被回溯");
					string text5 = (string)obj2;
					item.TalentDisplayMarks["time_rewind/rewound"] = new TalentDisplayMark("rewound", text4 + "\n" + text3 + (flag ? "\n回溯使" : "\n若回溯生效，") + "目标受到的任意伤害增加25%，获得的正面强化减半并向下取整。对方艾莉丝贝斯在场时，自身主动用技后闪避置-1。\n首次回溯重置正面强化；再次回溯强化双攻后倒置正面强化。" + text2, count, HoverOnly: false, flag ? (text5 + (flag2 ? "·亡语" : "") + "·" + text) : "回溯印记 待确认");
				}
				if (value.QOhupJY7WGc.Count > 0)
				{
					int[] array2 = value.QOhupJY7WGc.Values.SelectMany((HashSet<int> x) => x).Distinct().Order()
						.ToArray();
					string text6 = ((value.QOhupJY7WGc.Count == 1) ? PetSlotListFormatter.gKtgCpeKWUS(array2) : null);
					string summary = ((value.QOhupJY7WGc.Count == 1) ? ("天气压缩 " + text6 + "回合") : ("天气压缩分来源 " + string.Join("、", value.QOhupJY7WGc.OrderBy(delegate(KeyValuePair<Pet, HashSet<int>> P_0)
					{
						KeyValuePair<Pet, HashSet<int>> keyValuePair = P_0;
						return keyValuePair.Key.ky0uk7hl8SH();
					}).Select(delegate(KeyValuePair<Pet, HashSet<int>> P_0)
					{
						string[] array3 = new string[5];
						KeyValuePair<Pet, HashSet<int>> keyValuePair = P_0;
						array3[0] = ((keyValuePair.Key.TxxukeUt7iC() == hZUH4dXCv66.MyUin) ? "我#" : "敌#");
						keyValuePair = P_0;
						array3[1] = keyValuePair.Key.ky0uk7hl8SH().ToString();
						array3[2] = ":";
						keyValuePair = P_0;
						array3[3] = PetSlotListFormatter.gKtgCpeKWUS(keyValuePair.Value);
						array3[4] = "回合";
						return string.Concat(array3);
					}))));
					item.TalentDisplayMarks["time_rewind/weather"] = new TalentDisplayMark("time_weather", "羲轮悬斡 · 天气压缩（本场持续）\n召唤天气环境时减少回合：" + string.Join('或', array2) + "。不同来源是否相加不作推断；原先压缩后才被回溯时保留3/5候选。", text6, HoverOnly: false, summary);
				}
				if (flag2)
				{
					item.TalentDisplayMarks["time_rewind/departure"] = new TalentDisplayMark("time_departure", "振晷缓时 · 亡语易伤（本场持续）\n确认携带振晷缓时的艾莉丝贝斯阵亡时，对当前对手施加任意伤害+25%。" + text2, null, HoverOnly: false, flag ? "" : ("亡语·" + text));
				}
			}
		}
		WNDH4r6shlS();
		foreach (Pet key in qZZH44JNXo1.Keys)
		{
			object obj3 = yFWHYTAwv7O(key)?.TalentDisplayMarks;
			Dictionary<string, TalentDisplayMark> dictionary = (Dictionary<string, TalentDisplayMark>)obj3;
			if (dictionary != null && dictionary.TryGetValue("time_rewind/rewound", out var value2) && dictionary.Remove("time_rewind/pending", out var value3))
			{
				string count2 = value3.Count;
				bool flag4 = ((count2 == "?" || count2 == "0") ? true : false);
				object obj4 = (flag4 ? "待回溯" : ("待回溯" + value3.Count + "回合"));
				string text7 = (string)obj4;
				TalentDisplayMark talentDisplayMark = value2.Clone();
				talentDisplayMark.Count = value3.Count;
				talentDisplayMark.Tip = value2.Tip + "\n" + value3.Tip;
				talentDisplayMark.Summary = value2.Summary + "·" + text7;
				dictionary["time_rewind/rewound"] = talentDisplayMark;
			}
		}
		return source.Any(((SpiritState Spirit, string Key, TalentDisplayMark Mark) old) => old.Mark != old.Spirit.TalentDisplayMarks.GetValueOrDefault(old.Key));
	}

	private void WNDH4r6shlS()
	{
		foreach (KeyValuePair<Pet, RewindRoundFlags> item in vlNH4Y5ge0l)
		{
			KeyValuePair<Pet, RewindRoundFlags> keyValuePair = item;
			keyValuePair.Deconstruct(out var key, out var value);
			Pet pet = key;
			RewindRoundFlags rewindRoundFlags = value;
			RewindRoundFlags rewindRoundFlags2 = rewindRoundFlags;
			if (!rewindRoundFlags2.h14upHuO5Gq || rewindRoundFlags2.dtyupKS9KYK == 0 || f29H4iIk5VM.GetValueOrDefault(pet.TxxukeUt7iC()) != pet.ky0uk7hl8SH())
			{
				continue;
			}
			SpiritState spiritState = yFWHYTAwv7O(pet);
			if (spiritState == null)
			{
				continue;
			}
			RewindCounterState value2;
			bool flag = ((eJ4H4eUB1eQ.TryGetValue(pet, out value2) && value2.ougupxcx0Qo) ? (value2.eZvupSNhrwr == 0) : spiritState.Died);
			if (flag || !rewindRoundFlags2.Ep5upowFbu6.Any((Plan p) => p.CqQukqfpgSX() && p.bRiukjSP2WD() > 0 && !p.PBZukCBf5Zo()))
			{
				continue;
			}
			uint num = ((pet.TxxukeUt7iC() == hZUH4dXCv66.MyUin) ? hZUH4dXCv66.RivalUin : hZUH4dXCv66.MyUin);
			uint num2 = num;
			Pet pet2 = new Pet(num2, rewindRoundFlags2.dtyupKS9KYK);
			SpiritState spiritState2 = yFWHYTAwv7O(pet2);
			if (spiritState2 == null || spiritState2.Id == 0)
			{
				continue;
			}
			RewindCandidateState valueOrDefault = qZZH44JNXo1.GetValueOrDefault(pet2);
			if (valueOrDefault != null && valueOrDefault.wTEupLQbnDy == 0 && valueOrDefault.SJ1up8nmGtD > 0)
			{
				continue;
			}
			long num3 = Math.Max(Math.Max(iY0H4qZ358R, bZiH4vkK61r), rewindRoundFlags2.GNBupg2gm2c);
			long num4 = (long)rewindRoundFlags2.GNBupg2gm2c + 4L;
			bool flag2 = f29H4iIk5VM.GetValueOrDefault(num2) == rewindRoundFlags2.dtyupKS9KYK;
			RewindCounterState value3;
			bool flag3 = ((eJ4H4eUB1eQ.TryGetValue(pet2, out value3) && value3.ougupxcx0Qo) ? (value3.eZvupSNhrwr == 0) : spiritState2.Died);
			bool flag4 = flag3;
			if (!(!flag2 && flag4))
			{
				int num5 = ((!rewindRoundFlags2.oZKup0ATr6e) ? (rewindRoundFlags2.Ep5upowFbu6.All((Plan p) => p.CqQukqfpgSX() && p.bRiukjSP2WD() > 0 && !p.PBZukCBf5Zo()) ? 1 : 0) : 0);
				bool flag5 = (byte)num5 != 0;
				object obj = (flag5 ? Math.Max(0L, num4 - num3).ToString() : "?");
				string text = (string)obj;
				object obj2 = ((num3 >= num4) ? "计时已完成，等待主动使用对手目标技能；自用技能不会取消本次回溯。" : $"距第5回合窗口还差{num4 - num3}回合。");
				string text2 = (string)obj2;
				string[] array = new string[6]
				{
					"回溯待触发\n来源：",
					(pet.TxxukeUt7iC() == hZUH4dXCv66.MyUin) ? "我方" : "对方",
					null,
					null,
					null,
					null
				};
				array[2] = $"第{pet.ky0uk7hl8SH()}位。\n";
				array[3] = text2;
				array[4] = (flag2 ? "" : "\n记录目标当前未在场，返场后才可触发。");
				array[5] = (flag5 ? "" : (rewindRoundFlags2.oZKup0ATr6e ? "\n缺少回合记录，倒计时待确认。" : "\n血脉、被动或剩余次数待确认。"));
				string text3 = string.Concat(array);
				if (spiritState2.TalentDisplayMarks.TryGetValue("time_rewind/pending", out var value4))
				{
					text = ((value4.Count == text) ? text : "?");
					text3 = value4.Tip + "\n\n" + text3;
				}
				Dictionary<string, TalentDisplayMark> talentDisplayMarks = spiritState2.TalentDisplayMarks;
				string tip = text3;
				string count = text;
				bool flag6 = ((text == "?" || text == "0") ? true : false);
				talentDisplayMarks["time_rewind/pending"] = new TalentDisplayMark("rewound", tip, count, HoverOnly: false, flag6 ? "待回溯" : ("待回溯" + text + "回合"));
			}
		}
	}

	private string q6SH45lvgKq(RewindRoundFlags P_0)
	{
		StringBuilder stringBuilder = new StringBuilder("时光回溯（按已观察动作推断）\n回溯次数：").Append(yX9H486vlEG(((IEnumerable<Plan>)P_0.Ep5upowFbu6).Select((Func<Plan, int>)((Plan p) => p.bRiukjSP2WD())), 3)).Append("\n协律：").Append(yX9H486vlEG(((IEnumerable<Plan>)P_0.Ep5upowFbu6).Select((Func<Plan, int>)((Plan p) => p.Onbukm2CAbK())), 3))
			.Append("\n回溯次数与协律全局有效，换下保留；每次非首发入场至多回溯一次。");
		if (P_0.Ep5upowFbu6.All((Plan p) => !p.CqQukqfpgSX()))
		{
			stringBuilder.Append("\n血脉未启用或未携带振晷缓时，不触发回溯。");
		}
		else if (P_0.Ep5upowFbu6.Any((Plan p) => !p.CqQukqfpgSX()))
		{
			stringBuilder.Append("\n血脉或振晷缓时未公开，保留未启用候选。");
		}
		if (!P_0.h14upHuO5Gq)
		{
			stringBuilder.Append("\n本次未建立非首发入场计划（首发或已换下）。");
		}
		else
		{
			uint value = ((iY0H4qZ358R >= P_0.GNBupg2gm2c) ? (iY0H4qZ358R - P_0.GNBupg2gm2c + 1) : 0u);
			StringBuilder stringBuilder2 = stringBuilder;
			StringBuilder stringBuilder3 = stringBuilder2;
			StringBuilder.AppendInterpolatedStringHandler handler = new StringBuilder.AppendInterpolatedStringHandler(31, 2, stringBuilder2);
			handler.AppendLiteral("\n本次入场：第");
			handler.AppendFormatted(P_0.GNBupg2gm2c);
			handler.AppendLiteral("自然回合；当前已观察");
			handler.AppendFormatted(value);
			handler.AppendLiteral("回合（入场回合作第1回合）。");
			stringBuilder3.Append(ref handler);
			if (P_0.dtyupKS9KYK == 0)
			{
				stringBuilder.Append("\n等待绑定回溯目标。");
			}
			else
			{
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder4 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(17, 2, stringBuilder2);
				handler.AppendLiteral("\n记录目标：对方第");
				handler.AppendFormatted(P_0.dtyupKS9KYK);
				handler.AppendLiteral("位；记录精力：");
				handler.AppendFormatted(P_0.AkHupPVFmII?.ToString() ?? "未知");
				handler.AppendLiteral("。");
				stringBuilder4.Append(ref handler);
				stringBuilder2 = stringBuilder;
				StringBuilder stringBuilder5 = stringBuilder2;
				handler = new StringBuilder.AppendInterpolatedStringHandler(24, 2, stringBuilder2);
				handler.AppendLiteral("\n记录天气：");
				handler.AppendFormatted(P_0.fnlupG6BXmZ);
				handler.AppendLiteral("，剩余");
				handler.AppendFormatted(P_0.zfwup6d4JcT);
				handler.AppendLiteral("回合。对手中途换下不重置年龄。");
				stringBuilder5.Append(ref handler);
				stringBuilder.Append("\n当前对手与记录：").Append((f29H4iIk5VM.GetValueOrDefault((hZUH4dXCv66.MyUin == QM5H4LBsKsr(P_0)) ? hZUH4dXCv66.RivalUin : hZUH4dXCv66.MyUin) == P_0.dtyupKS9KYK) ? "一致" : "不一致");
			}
			if (P_0.uKbupECcXvX)
			{
				stringBuilder.Append(P_0.y6XupuqvRkt ? "\n第4回合主动用技后闪避置负条件：已触发。" : "\n第4回合置负条件：是否触发待确认。");
			}
			stringBuilder.Append("\n本次回溯：").Append(P_0.Ep5upowFbu6.All((Plan p) => p.PBZukCBf5Zo()) ? "已使用" : (P_0.Ep5upowFbu6.Any((Plan p) => p.PBZukCBf5Zo()) ? "是否触发待确认" : "尚未观察到触发"));
		}
		VJ4H4OTpfYs(stringBuilder, "下次威力技能威力提升", P_0.Ep5upowFbu6.Select((Plan p) => p.gxSukRH1EUA()));
		VJ4H4OTpfYs(stringBuilder, "下次主动威力技能追加固伤", P_0.Ep5upowFbu6.Select((Plan p) => p.dtNuk212DZO()));
		if (P_0.oZKup0ATr6e)
		{
			stringBuilder.Append("\n缺少开局或中间回合，保留候选值。");
		}
		stringBuilder.Append("\n入场后第5回合开始可回溯；千露绘影等自身目标技能不触发、不取消等待。");
		return stringBuilder.ToString();
	}

	private uint QM5H4LBsKsr(RewindRoundFlags P_0)
	{
		CallbackScope67_0 CS_0024_003C_003E8__locals2 = new CallbackScope67_0();
		CS_0024_003C_003E8__locals2.QalusASsmqG = P_0;
		return vlNH4Y5ge0l.First((KeyValuePair<Pet, RewindRoundFlags> p) => p.Value == CS_0024_003C_003E8__locals2.QalusASsmqG).Key.TxxukeUt7iC();
	}

	private static string yX9H486vlEG(IEnumerable<int> P_0, int P_1)
	{
		int[] array = P_0.Distinct().Order().ToArray();
		return ((array.Length == 1) ? array[0].ToString() : ("可能为" + string.Join('、', array))) + "/" + P_1;
	}

	private static void VJ4H4OTpfYs(StringBuilder P_0, string P_1, IEnumerable<bool> P_2)
	{
		bool[] array = P_2.Distinct().ToArray();
		if (array.Contains(value: true))
		{
			P_0.Append('\n').Append(P_1).Append((array.Length == 1) ? "：已准备" : "：待确认");
		}
	}

	static TimeRewindMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
		WPkH4J32H1c = new string[5] { "time_rewind/self", "time_rewind/pending", "time_rewind/rewound", "time_rewind/weather", "time_rewind/departure" };
	}

	[CompilerGenerated]
	private string hI0H4DXi7qG(KeyValuePair<Pet, HashSet<int>> P_0)
	{
		return ((P_0.Key.TxxukeUt7iC() == hZUH4dXCv66.MyUin) ? "我#" : "敌#") + P_0.Key.ky0uk7hl8SH() + ":" + PetSlotListFormatter.gKtgCpeKWUS(P_0.Value) + "回合";
	}
}
