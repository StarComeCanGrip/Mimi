using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class ThunderAngelMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint hVvuB4Wfqj7 = P_0;

		[CompilerGenerated]
		private byte cyyuBeyxsHd = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint TFEuB8lsMMA()
		{
			return hVvuB4Wfqj7;
		}

		[SpecialName]
		[CompilerGenerated]
		public void kPyuBORuQ8d(uint P_0)
		{
			hVvuB4Wfqj7 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte eqxuBJtSvAT()
		{
			return cyyuBeyxsHd;
		}

		[SpecialName]
		[CompilerGenerated]
		public void AlmuBdjW4VO(byte P_0)
		{
			cyyuBeyxsHd = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (U2WuB5wGFfX(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool U2WuB5wGFfX(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(TFEuB8lsMMA().ToString());
			P_0.Append(", Index = ");
			P_0.Append(eqxuBJtSvAT().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(hVvuB4Wfqj7) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(cyyuBeyxsHd);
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
			if (EqualityComparer<uint>.Default.Equals(hVvuB4Wfqj7, P_0.hVvuB4Wfqj7))
			{
				return EqualityComparer<byte>.Default.Equals(cyyuBeyxsHd, P_0.cyyuBeyxsHd);
			}
			return false;
		}

		[CompilerGenerated]
		public void PrRuBL1PcJK(out uint P_0, out byte P_1)
		{
			P_0 = TFEuB8lsMMA();
			P_1 = eqxuBJtSvAT();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Candidate(bool P_0, int P_1, int P_2, bool P_3, int P_4, bool P_5) : IEquatable<Candidate>
	{
		[CompilerGenerated]
		private bool QQruBXVyTNm = P_0;

		[CompilerGenerated]
		private int qbluBRjLRQN = P_1;

		[CompilerGenerated]
		private int cqkuBQbxHhy = P_2;

		[CompilerGenerated]
		private bool cjOuBN1GvUJ = P_3;

		[CompilerGenerated]
		private int x5euB27DVro = P_4;

		[CompilerGenerated]
		private bool RhluB9XXaFa = P_5;

		[SpecialName]
		[CompilerGenerated]
		public bool zBUuBnqTIwc()
		{
			return QQruBXVyTNm;
		}

		[SpecialName]
		[CompilerGenerated]
		public void uUJuBagFgoa(bool P_0)
		{
			QQruBXVyTNm = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int cy5uBVM5oDM()
		{
			return qbluBRjLRQN;
		}

		[SpecialName]
		[CompilerGenerated]
		public void O44uBlN2uTK(int P_0)
		{
			qbluBRjLRQN = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int b33uBWr2IpW()
		{
			return cqkuBQbxHhy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void pASuBqKsybo(int P_0)
		{
			cqkuBQbxHhy = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool BaruBBPll8O()
		{
			return cjOuBN1GvUJ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void XScuBj0p1HQ(bool P_0)
		{
			cjOuBN1GvUJ = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int YIFuBUyBgxh()
		{
			return x5euB27DVro;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Q0xuBmVbpJh(int P_0)
		{
			x5euB27DVro = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool dpwuBwMbHI4()
		{
			return RhluB9XXaFa;
		}

		[SpecialName]
		[CompilerGenerated]
		public void thVuBCMqgQw(bool P_0)
		{
			RhluB9XXaFa = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Candidate");
			stringBuilder.Append(" { ");
			if (QypuBFoehkg(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool QypuBFoehkg(StringBuilder P_0)
		{
			P_0.Append("Blood = ");
			P_0.Append(zBUuBnqTIwc().ToString());
			P_0.Append(", Bright = ");
			P_0.Append(cy5uBVM5oDM().ToString());
			P_0.Append(", Yuhua = ");
			P_0.Append(b33uBWr2IpW().ToString());
			P_0.Append(", Transfer = ");
			P_0.Append(BaruBBPll8O().ToString());
			P_0.Append(", ChainLeft = ");
			P_0.Append(YIFuBUyBgxh().ToString());
			P_0.Append(", GodKill = ");
			P_0.Append(dpwuBwMbHI4().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Candidate P_0, Candidate P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Candidate P_0, Candidate P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<bool>.Default.GetHashCode(QQruBXVyTNm) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(qbluBRjLRQN)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(cqkuBQbxHhy)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(cjOuBN1GvUJ)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(x5euB27DVro)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(RhluB9XXaFa);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Candidate)
			{
				return Equals((Candidate)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Candidate P_0)
		{
			if (EqualityComparer<bool>.Default.Equals(QQruBXVyTNm, P_0.QQruBXVyTNm) && EqualityComparer<int>.Default.Equals(qbluBRjLRQN, P_0.qbluBRjLRQN) && EqualityComparer<int>.Default.Equals(cqkuBQbxHhy, P_0.cqkuBQbxHhy) && EqualityComparer<bool>.Default.Equals(cjOuBN1GvUJ, P_0.cjOuBN1GvUJ) && EqualityComparer<int>.Default.Equals(x5euB27DVro, P_0.x5euB27DVro))
			{
				return EqualityComparer<bool>.Default.Equals(RhluB9XXaFa, P_0.RhluB9XXaFa);
			}
			return false;
		}

		[CompilerGenerated]
		public void bRyuB7XvK0s(out bool P_0, out int P_1, out int P_2, out bool P_3, out int P_4, out bool P_5)
		{
			P_0 = zBUuBnqTIwc();
			P_1 = cy5uBVM5oDM();
			P_2 = b33uBWr2IpW();
			P_3 = BaruBBPll8O();
			P_4 = YIFuBUyBgxh();
			P_5 = dpwuBwMbHI4();
		}

		static Candidate()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ThunderCandidateState
	{
		public HashSet<Candidate> zfJuBp5u8KP;

		public Pet? rATuBsyaIr2;

		public uint aaHuBTDhRwv;

		public uint j93uBABxjjP;

		public uint JZiuB1hjJVX;

		public uint UAbuBf959nt;

		public uint PXguBz9RyQA;

		public byte YS5ujbGfXrP;

		public byte qlvujyF4JnU;

		public byte wshujg2kfct;

		public bool C5VujHJwCnJ;

		public bool ASxuj0WrWoY;

		public string MfyujE0TFX9;

		public string DIUuju7w34C;

		public readonly HashSet<Pet> ktSujKkrTAl;

		public ThunderCandidateState()
		{
			zfJuBp5u8KP = new HashSet<Candidate>();
			YS5ujbGfXrP = 1;
			qlvujyF4JnU = 1;
			MfyujE0TFX9 = "";
			DIUuju7w34C = "";
			ktSujKkrTAl = new HashSet<Pet>();
		}

		static ThunderCandidateState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ThunderCounterObservation
	{
		public int cM5ujGbGYGr;

		public int zlsuj6PtP9T;

		public int K8DujofseE9;

		public byte[]? zdDujMB7Nax;

		public int[] QsXujSuU7GU;

		public readonly HashSet<byte> bZ0ujxVEPOK;

		public ThunderCounterObservation()
		{
			QsXujSuU7GU = new int[8];
			bZ0ujxVEPOK = new HashSet<byte>();
		}

		static ThunderCounterObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope39_0
	{
		public byte qmluZd1xLVQ;

		static CallbackScope39_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope39_1
	{
		public Candidate fWuuZ4AvdKc;

		static CallbackScope39_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope45_0
	{
		public ThunderAngelMechanics Im2uZFXZxr3;

		public uint Lq9uZ7RxmcS;

		static CallbackScope45_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope45_1
	{
		public int jrjuZV1xK9n;

		static CallbackScope45_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope49_0
	{
		public Pet DkFuZIQ8ICh;

		static CallbackScope49_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope51_0
	{
		public AttackResInfo c1WuZqpFSg1;

		static CallbackScope51_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope53_0
	{
		public byte zrJuZBVerEb;

		static CallbackScope53_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class OptionsIterator : IEnumerable<bool>, IEnumerable, IEnumerator<bool>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private bool _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private byte mask;

		public byte _003C_003E3__mask;

		bool IEnumerator<bool>.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _003C_003E2__current;
			}
		}

		[DebuggerHidden]
		public OptionsIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			switch (_003C_003E1__state)
			{
			case 1:
				_003C_003E1__state = -1;
				goto IL_006e;
			case 2:
				_003C_003E1__state = -1;
				break;
			case 0:
				_003C_003E1__state = -1;
				if ((mask & 1) == 0)
				{
					goto IL_006e;
				}
				_003C_003E2__current = false;
				_003C_003E1__state = 1;
				return true;
			default:
				{
					return false;
				}
				IL_006e:
				if ((mask & 2) != 0)
				{
					_003C_003E2__current = true;
					_003C_003E1__state = 2;
					return true;
				}
				break;
			}
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			return MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<bool> IEnumerable<bool>.GetEnumerator()
		{
			OptionsIterator optionsIterator;
			if (_003C_003E1__state != -2 || _003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
			{
				optionsIterator = new OptionsIterator(0);
			}
			else
			{
				_003C_003E1__state = 0;
				optionsIterator = this;
			}
			optionsIterator.mask = _003C_003E3__mask;
			return optionsIterator;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<bool>)this).GetEnumerator();
		}

		static OptionsIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel G0VHDcvlDyp;

	public const uint Species = 3220u;

	public const uint Guardian = 3383u;

	public const uint Lance = 3384u;

	public const uint Sun = 3385u;

	public const uint Thunder = 3386u;

	public const uint Galaxy = 3387u;

	public const ushort Talent = 92;

	private readonly Dictionary<Pet, ThunderCandidateState> iQlHDrPK4wj;

	private readonly Dictionary<Pet, ThunderCounterObservation> z9OHD5tHPyJ;

	private readonly Dictionary<uint, byte> k5wHDL4745J;

	private readonly Dictionary<Pet, uint> Y9wHD8kRCBb;

	private readonly Dictionary<uint, AttackResInfo> Xy8HDO1xFoK;

	private readonly HashSet<uint> MpyHDD0wA57;

	private readonly HashSet<(uint, byte, byte, uint)> mMPHDJJtuXc;

	private readonly HashSet<Pet> s5QHDdOoRON;

	private readonly HashSet<string> XtjHDYGJvLs;

	private readonly HashSet<string> RgOHD4jnjS7;

	private uint UYUHDe55l9l;

	private uint fCmHDi1kVsw;

	private bool XYPHDFVyoXk;

	private bool WvsHD7D08v2;

	private CombatCatalog? waZHDnlLhSj;

	public ThunderAngelMechanics(CombatModel model)
	{
		G0VHDcvlDyp = model;
		iQlHDrPK4wj = new Dictionary<Pet, ThunderCandidateState>();
		z9OHD5tHPyJ = new Dictionary<Pet, ThunderCounterObservation>();
		k5wHDL4745J = new Dictionary<uint, byte>();
		Y9wHD8kRCBb = new Dictionary<Pet, uint>();
		Xy8HDO1xFoK = new Dictionary<uint, AttackResInfo>();
		MpyHDD0wA57 = new HashSet<uint>();
		mMPHDJJtuXc = new HashSet<(uint, byte, byte, uint)>();
		s5QHDdOoRON = new HashSet<Pet>();
		XtjHDYGJvLs = new HashSet<string>(StringComparer.Ordinal);
		RgOHD4jnjS7 = new HashSet<string>(StringComparer.Ordinal);
	}

	private bool NciHO2ESTOU(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != G0VHDcvlDyp.MyUin)
			{
				return P_0 == G0VHDcvlDyp.RivalUin;
			}
			return true;
		}
		return false;
	}

	private uint nSOHO9vNSun(uint P_0)
	{
		if (P_0 != G0VHDcvlDyp.MyUin)
		{
			return G0VHDcvlDyp.MyUin;
		}
		return G0VHDcvlDyp.RivalUin;
	}

	private List<SpiritState> gMvHOkm8aka(uint P_0)
	{
		if (P_0 != G0VHDcvlDyp.MyUin)
		{
			return G0VHDcvlDyp.RivalSpirits;
		}
		return G0VHDcvlDyp.MySpirits;
	}

	private SpiritState? c7PHOp2Cd9b(Pet P_0)
	{
		if (!NciHO2ESTOU(P_0.TFEuB8lsMMA()))
		{
			return null;
		}
		return BattleState.Find(gMvHOkm8aka(P_0.TFEuB8lsMMA()), P_0.eqxuBJtSvAT());
	}

	private static bool xnFHOsmsfeU(SpiritState? P_0)
	{
		if (P_0 == null || P_0.Id != 3220)
		{
			return P_0?.TalentId == 92;
		}
		return true;
	}

	[IteratorStateMachine(typeof(OptionsIterator))]
	private static IEnumerable<bool> jG6HOT0PXrI(byte P_0)
	{
		//yield-return decompiler failed: Unable to find 'return true' for yield return
		return new OptionsIterator(-2)
		{
			_003C_003E3__mask = P_0
		};
	}

	private byte dyyHOAZtqYu(SpiritState P_0, uint P_1)
	{
		if (P_0.TalentId != 0)
		{
			if (!BloodRules.HasAwakenedTalent(P_0, 92))
			{
				return 1;
			}
			return 2;
		}
		if (P_1 != G0VHDcvlDyp.MyUin)
		{
			return 3;
		}
		return 1;
	}

	private byte C5vHO1lKkuH(SpiritState P_0, uint P_1)
	{
		if (((IEnumerable<ushort>)P_0.SkillIds).Contains((ushort)3383))
		{
			return 2;
		}
		if (!P_0.SkillIds.All((ushort id) => id != 0) && (P_1 != G0VHDcvlDyp.MyUin || !P_0.PpKnown))
		{
			return 3;
		}
		return 1;
	}

	private ThunderCandidateState? gR8HOfh0dwt(Pet P_0)
	{
		CallbackScope39_0 CS_0024_003C_003E8__locals6 = new CallbackScope39_0();
		SpiritState p_ = c7PHOp2Cd9b(P_0);
		if (!xnFHOsmsfeU(p_))
		{
			return null;
		}
		CS_0024_003C_003E8__locals6.qmluZd1xLVQ = dyyHOAZtqYu(p_, P_0.TFEuB8lsMMA());
		if (iQlHDrPK4wj.TryGetValue(P_0, out var value))
		{
			HashSet<Candidate> hashSet = value.zfJuBp5u8KP.Where((Candidate v) => (CS_0024_003C_003E8__locals6.qmluZd1xLVQ & ((!v.zBUuBnqTIwc()) ? 1 : 2)) != 0).ToHashSet();
			if (hashSet.Count <= 0)
			{
				value.zfJuBp5u8KP = value.zfJuBp5u8KP.SelectMany(delegate(Candidate v)
				{
					CallbackScope39_1 CS_0024_003C_003E8__locals8 = new CallbackScope39_1();
					CS_0024_003C_003E8__locals8.fWuuZ4AvdKc = v;
					return jG6HOT0PXrI(CS_0024_003C_003E8__locals6.qmluZd1xLVQ).Select(delegate(bool flag2)
					{
						Candidate result = CS_0024_003C_003E8__locals8.fWuuZ4AvdKc;
						result.uUJuBagFgoa(flag2);
						result.thVuBCMqgQw(flag2 && CS_0024_003C_003E8__locals8.fWuuZ4AvdKc.dpwuBwMbHI4());
						return result;
					});
				}).ToHashSet();
			}
			else
			{
				value.zfJuBp5u8KP = hashSet;
			}
			byte b = C5vHO1lKkuH(p_, P_0.TFEuB8lsMMA());
			if (b != 3)
			{
				value.wshujg2kfct = b;
			}
		}
		else
		{
			value = new ThunderCandidateState
			{
				wshujg2kfct = C5vHO1lKkuH(p_, P_0.TFEuB8lsMMA())
			};
			foreach (bool item in jG6HOT0PXrI(CS_0024_003C_003E8__locals6.qmluZd1xLVQ))
			{
				IEnumerable<int> enumerable2;
				if (WvsHD7D08v2)
				{
					IEnumerable<int> enumerable = new int[1];
					enumerable2 = enumerable;
				}
				else
				{
					enumerable2 = Enumerable.Range(0, 4);
				}
				foreach (int item2 in enumerable2)
				{
					IEnumerable<int> enumerable4;
					if (WvsHD7D08v2)
					{
						IEnumerable<int> enumerable3 = new int[1];
						enumerable4 = enumerable3;
					}
					else
					{
						enumerable4 = Enumerable.Range(0, 4);
					}
					foreach (int item3 in enumerable4)
					{
						bool[] array = ((WvsHD7D08v2 || !item) ? new bool[1] : new bool[2] { false, true });
						bool[] array2 = array;
						foreach (bool p_2 in array2)
						{
							value.zfJuBp5u8KP.Add(new Candidate(item, item2, item3, item3 > 0, 0, p_2));
						}
					}
				}
			}
			if (!WvsHD7D08v2)
			{
				value.YS5ujbGfXrP = 3;
			}
			iQlHDrPK4wj[P_0] = value;
		}
		return value;
	}

	public void Reset()
	{
		iQlHDrPK4wj.Clear();
		z9OHD5tHPyJ.Clear();
		k5wHDL4745J.Clear();
		Y9wHD8kRCBb.Clear();
		Xy8HDO1xFoK.Clear();
		MpyHDD0wA57.Clear();
		mMPHDJJtuXc.Clear();
		s5QHDdOoRON.Clear();
		XtjHDYGJvLs.Clear();
		RgOHD4jnjS7.Clear();
		UYUHDe55l9l = (fCmHDi1kVsw = 0u);
		XYPHDFVyoXk = (WvsHD7D08v2 = false);
		d64HDSWH6S2();
	}

	public void Begin()
	{
		XYPHDFVyoXk = true;
		WvsHD7D08v2 = G0VHDcvlDyp.Round == 0;
		k5wHDL4745J[G0VHDcvlDyp.MyUin] = (byte)G0VHDcvlDyp.MyActiveIndex;
		k5wHDL4745J[G0VHDcvlDyp.RivalUin] = (byte)G0VHDcvlDyp.RivalActiveIndex;
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(G0VHDcvlDyp.MyUin, G0VHDcvlDyp.MySpirits),
			(G0VHDcvlDyp.RivalUin, G0VHDcvlDyp.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				gR8HOfh0dwt(new Pet(p_, (byte)item.Index));
			}
		}
		DHeHDx5OQlu();
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		if (!XYPHDFVyoXk)
		{
			Begin();
		}
		if (!k5wHDL4745J.ContainsKey(cs.Id))
		{
			k5wHDL4745J[cs.Id] = cs.OldIndex;
		}
		tIAHDb2xus5(cs.Id, cs.NewIndex, P_2: true);
		DHeHDx5OQlu();
	}

	private bool EpUHOzOApV8(uint P_0, byte P_1)
	{
		if (Y9wHD8kRCBb.TryGetValue(new Pet(P_0, P_1), out var value))
		{
			return UYUHDe55l9l <= value;
		}
		return false;
	}

	private void tIAHDb2xus5(uint P_0, byte P_1, bool P_2 = false)
	{
		bool flag = !NciHO2ESTOU(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = c7PHOp2Cd9b(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = k5wHDL4745J.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		if (P_2)
		{
			Y9wHD8kRCBb.Remove(new Pet(P_0, P_1));
			if (valueOrDefault > 0)
			{
				Y9wHD8kRCBb[new Pet(P_0, valueOrDefault)] = Math.Max(UYUHDe55l9l, G0VHDcvlDyp.Round) + 1;
			}
		}
		Pet pet = new Pet(P_0, valueOrDefault);
		foreach (KeyValuePair<Pet, ThunderCandidateState> item in iQlHDrPK4wj)
		{
			item.Deconstruct(out var key, out var value);
			Pet pet2 = key;
			ThunderCandidateState thunderCandidateState = value;
			thunderCandidateState.zfJuBp5u8KP = thunderCandidateState.zfJuBp5u8KP.Select(delegate(Candidate v)
			{
				Candidate result = v;
				result.O44uBlN2uTK(0);
				return result;
			}).ToHashSet();
			if (!(pet2 != pet))
			{
				thunderCandidateState.zfJuBp5u8KP = thunderCandidateState.zfJuBp5u8KP.Select(delegate(Candidate v)
				{
					Candidate result = v;
					result.pASuBqKsybo(0);
					result.XScuBj0p1HQ(P_0: false);
					result.Q0xuBmVbpJh(0);
					return result;
				}).ToHashSet();
				thunderCandidateState.aaHuBTDhRwv = (thunderCandidateState.PXguBz9RyQA = 0u);
				thunderCandidateState.YS5ujbGfXrP = 1;
				thunderCandidateState.qlvujyF4JnU = 1;
				thunderCandidateState.DIUuju7w34C = "自身换下：瑜华及待转移清除。";
				if (thunderCandidateState.UAbuBf959nt > Math.Max(UYUHDe55l9l, fCmHDi1kVsw))
				{
					thunderCandidateState.C5VujHJwCnJ = true;
				}
			}
		}
		if (z9OHD5tHPyJ.TryGetValue(pet, out var value2))
		{
			value2.K8DujofseE9 = 0;
		}
		k5wHDL4745J[P_0] = P_1;
		ThunderCandidateState thunderCandidateState2 = gR8HOfh0dwt(new Pet(P_0, P_1));
		if (thunderCandidateState2 != null)
		{
			thunderCandidateState2.YS5ujbGfXrP = 1;
			thunderCandidateState2.PXguBz9RyQA = 0u;
		}
	}

	private void pIdHDyk6CI5(uint P_0)
	{
		(uint, List<SpiritState>)[] array = null;
		List<SpiritState>.Enumerator enumerator = default(List<SpiritState>.Enumerator);
		uint p_ = 0u;
		Pet key = default(Pet);
		while (true)
		{
			CallbackScope45_0 CS_0024_003C_003E8__locals11 = new CallbackScope45_0();
			while (true)
			{
				CS_0024_003C_003E8__locals11.Im2uZFXZxr3 = this;
				while (true)
				{
					IL_004a:
					CS_0024_003C_003E8__locals11.Lq9uZ7RxmcS = P_0;
					UYUHDe55l9l = CS_0024_003C_003E8__locals11.Lq9uZ7RxmcS;
					while (true)
					{
						IL_0070:
						fCmHDi1kVsw = Math.Max(fCmHDi1kVsw, CS_0024_003C_003E8__locals11.Lq9uZ7RxmcS);
						Xy8HDO1xFoK.Clear();
						MpyHDD0wA57.Clear();
						mMPHDJJtuXc.Clear();
						while (true)
						{
							IL_00b8:
							Pet[] array2 = Y9wHD8kRCBb.Keys.Where((Pet p) => CS_0024_003C_003E8__locals11.Im2uZFXZxr3.Y9wHD8kRCBb[p] < CS_0024_003C_003E8__locals11.Lq9uZ7RxmcS).ToArray();
							while (true)
							{
								IL_00fa:
								int num = 0;
								while (true)
								{
									IL_0104:
									if (num >= array2.Length)
									{
										while (true)
										{
											IL_0120:
											s5QHDdOoRON.Clear();
											XtjHDYGJvLs.Clear();
											RgOHD4jnjS7.Clear();
											while (true)
											{
												IL_014b:
												z9OHD5tHPyJ.Clear();
												int num2 = 3;
												while (true)
												{
													int num3 = num2;
													while (true)
													{
														switch (num3)
														{
														case 6:
															break;
														default:
															goto IL_004a;
														case 14:
															goto IL_0070;
														case 5:
															goto IL_00b8;
														case 17:
															goto IL_00fa;
														case 4:
														case 9:
															goto IL_0104;
														case 8:
															goto IL_0120;
														case 0:
															goto IL_014b;
														case 16:
															num = 0;
															goto case 2;
														case 3:
															array = new(uint, List<SpiritState>)[2]
															{
																(G0VHDcvlDyp.MyUin, G0VHDcvlDyp.MySpirits),
																(G0VHDcvlDyp.RivalUin, G0VHDcvlDyp.RivalSpirits)
															};
															goto case 16;
														case 11:
															try
															{
																while (enumerator.MoveNext())
																{
																	SpiritState current = enumerator.Current;
																	ThunderCounterObservation thunderCounterObservation = new ThunderCounterObservation
																	{
																		cM5ujGbGYGr = current.Hp,
																		zlsuj6PtP9T = current.MaxHp,
																		K8DujofseE9 = current.Shield,
																		zdDujMB7Nax = (current.PpKnown ? ((byte[])current.Pps.Clone()) : null),
																		QsXujSuU7GU = (int[])current.Stages.Clone()
																	};
																	foreach (BuffInfo item in current.Buffs.Where((BuffInfo b) => b.BuffType == 1))
																	{
																		thunderCounterObservation.bZ0ujxVEPOK.Add(item.Id);
																	}
																	z9OHD5tHPyJ[new Pet(p_, (byte)current.Index)] = thunderCounterObservation;
																}
															}
															finally
															{
																((IDisposable)enumerator).Dispose();
															}
															num++;
															goto case 2;
														case 2:
															if (num < array.Length)
															{
																goto IL_04c5;
															}
															goto case 10;
														case 10:
														{
															foreach (ThunderCandidateState item2 in iQlHDrPK4wj.Values.Where((ThunderCandidateState s) => s.aaHuBTDhRwv != 0 && CS_0024_003C_003E8__locals11.Lq9uZ7RxmcS > s.aaHuBTDhRwv + 1))
															{
																CallbackScope45_1 CS_0024_003C_003E8__locals13 = new CallbackScope45_1();
																CS_0024_003C_003E8__locals13.jrjuZV1xK9n = (int)Math.Min(4u, CS_0024_003C_003E8__locals11.Lq9uZ7RxmcS - item2.aaHuBTDhRwv - 1);
																item2.zfJuBp5u8KP = item2.zfJuBp5u8KP.SelectMany(delegate(Candidate v)
																{
																	Candidate candidate;
																	if (v.YIFuBUyBgxh() > 0 && v.YIFuBUyBgxh() <= CS_0024_003C_003E8__locals13.jrjuZV1xK9n)
																	{
																		Candidate[] array3 = new Candidate[2];
																		candidate = v;
																		candidate.Q0xuBmVbpJh(0);
																		array3[0] = candidate;
																		candidate = v;
																		candidate.Q0xuBmVbpJh(0);
																		candidate.O44uBlN2uTK(Math.Min(3, v.cy5uBVM5oDM() + 1));
																		array3[1] = candidate;
																		return array3;
																	}
																	Candidate[] array4 = new Candidate[1];
																	candidate = v;
																	candidate.Q0xuBmVbpJh(Math.Max(0, v.YIFuBUyBgxh() - CS_0024_003C_003E8__locals13.jrjuZV1xK9n));
																	array4[0] = candidate;
																	return array4;
																}).ToHashSet();
																item2.aaHuBTDhRwv = CS_0024_003C_003E8__locals11.Lq9uZ7RxmcS - 1;
															}
															return;
														}
														case 1006:
															continue;
														case 1:
														case 13:
															goto IL_04c5;
														case 25:
															goto IL_050a;
														case 15:
															goto IL_0513;
														case 18:
															goto IL_0521;
														case 7:
															goto end_IL_0036;
														}
														break;
													}
													break;
													IL_04c5:
													(uint, List<SpiritState>) tuple = array[num];
													p_ = tuple.Item1;
													enumerator = tuple.Item2.GetEnumerator();
													num2 = 11;
												}
												break;
											}
											break;
										}
										break;
									}
									goto IL_0513;
									IL_050a:
									num++;
									continue;
									IL_0513:
									key = array2[num];
									goto IL_0521;
									IL_0521:
									Y9wHD8kRCBb.Remove(key);
									goto IL_050a;
								}
								break;
							}
							break;
						}
						break;
					}
					break;
				}
				continue;
				end_IL_0036:
				break;
			}
		}
	}

	private static bool R5gHDgmdIvF(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Count > 0;
		}
		return true;
	}

	private static bool lm6HDHmMoC9(AttackResInfo P_0, AttackResInfo P_1)
	{
		if (P_0.OffenseId == P_1.OffenseId && P_0.OffenseIndex == P_1.OffenseIndex && P_0.SkillId == P_1.SkillId)
		{
			return P_0.SkillType == P_1.SkillType;
		}
		return false;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		if (iQlHDrPK4wj.Count == 0 && !G0VHDcvlDyp.MySpirits.Any(xnFHOsmsfeU) && !G0VHDcvlDyp.RivalSpirits.Any(xnFHOsmsfeU) && !result.Blocks.Any((FightBlock b) => (b.Value is AttackResInfo { SkillId: var skillId2 } && skillId2 - 3383 <= 4) ? true : false))
		{
			return;
		}
		if (!XYPHDFVyoXk)
		{
			Begin();
		}
		waZHDnlLhSj = cat ?? waZHDnlLhSj;
		if (result.Round < UYUHDe55l9l || result.Round < G0VHDcvlDyp.Round)
		{
			return;
		}
		if (result.Round != UYUHDe55l9l || z9OHD5tHPyJ.Count == 0)
		{
			pIdHDyk6CI5(result.Round);
		}
		foreach (AttackResInfo item in result.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			if (NciHO2ESTOU(item.OffenseId))
			{
				byte skillType = item.SkillType;
				if (skillType >= 1 && skillType <= 4 && (item.SkillType == 2 || !EpUHOzOApV8(item.OffenseId, item.OffenseIndex)) && !Xy8HDO1xFoK.TryAdd(item.OffenseId, item) && lm6HDHmMoC9(Xy8HDO1xFoK[item.OffenseId], item) && !R5gHDgmdIvF(Xy8HDO1xFoK[item.OffenseId]) && R5gHDgmdIvF(item))
				{
					Xy8HDO1xFoK[item.OffenseId] = item;
				}
			}
		}
		using (List<FightBlock>.Enumerator enumerator2 = result.Blocks.GetEnumerator())
		{
			ThunderCounterObservation value = null;
			ThunderCounterObservation value2 = null;
			while (enumerator2.MoveNext())
			{
				FightBlock current2 = enumerator2.Current;
				AttackResInfo? attackResInfo;
				if (!(current2.Value is BuffAffect buffAffect))
				{
					if ((attackResInfo = current2.Value as AttackResInfo) is null || !NciHO2ESTOU(attackResInfo.OffenseId) || !XtjHDYGJvLs.Add(JsonSerializer.Serialize(attackResInfo)))
					{
						continue;
					}
					AttackResInfo value3;
					int num = (Xy8HDO1xFoK.TryGetValue(attackResInfo.OffenseId, out value3) ? (lm6HDHmMoC9(value3, attackResInfo) ? 1 : 0) : 0);
					bool flag = (byte)num != 0;
					bool flag2 = attackResInfo.SkillType != 2 && EpUHOzOApV8(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
					if ((flag || attackResInfo.SkillType == 2) && !flag2 && mMPHDJJtuXc.Add((attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillType, attackResInfo.SkillId)))
					{
						if (NciHO2ESTOU(attackResInfo.DefenseId) && !EpUHOzOApV8(attackResInfo.DefenseId, attackResInfo.DefenseIndex))
						{
							tIAHDb2xus5(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
						}
						if (attackResInfo.SkillType == 2)
						{
							uint skillId = attackResInfo.SkillId;
							if (skillId >= 1 && skillId <= 6)
							{
								tIAHDb2xus5(attackResInfo.OffenseId, (byte)attackResInfo.SkillId, P_2: true);
							}
						}
						else
						{
							byte skillType = attackResInfo.SkillType;
							if (skillType >= 1 && skillType <= 4)
							{
								tIAHDb2xus5(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
							}
						}
					}
					if (flag2)
					{
						continue;
					}
					Pet pet = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
					int num2 = ((flag && !flag2 && attackResInfo.SkillType == 1 && attackResInfo.SkillId != 0 && R5gHDgmdIvF(attackResInfo)) ? (MpyHDD0wA57.Add(attackResInfo.OffenseId) ? 1 : 0) : 0);
					bool flag3 = (byte)num2 != 0;
					int num3 = ((!flag2 && attackResInfo.SkillId == 3386) ? 1 : 0);
					bool flag4 = (byte)num3 != 0;
					if (flag4)
					{
						byte skillType = attackResInfo.SkillType;
						bool flag5 = ((skillType == 1 || skillType == 5) ? true : false);
						flag4 = flag5;
					}
					bool flag6 = flag4 && R5gHDgmdIvF(attackResInfo) && s5QHDdOoRON.Add(pet);
					ThunderCandidateState thunderCandidateState = gR8HOfh0dwt(pet);
					if (thunderCandidateState != null && (flag3 || flag6))
					{
						if (attackResInfo.SkillId == 3383)
						{
							thunderCandidateState.wshujg2kfct = 2;
						}
						Use(pet, thunderCandidateState, attackResInfo, flag3, flag6, cat);
						trace?.Invoke($"thunder round={result.Round} index={pet.eqxuBJtSvAT()} skill={attackResInfo.SkillId} states={thunderCandidateState.zfJuBp5u8KP.Count}");
					}
					VDcHDKgYZen(attackResInfo, cat);
					if (attackResInfo.SkillType == 2)
					{
						uint skillId = attackResInfo.SkillId;
						if (skillId >= 1 && skillId <= 6)
						{
							goto IL_0343;
						}
					}
					if (z9OHD5tHPyJ.TryGetValue(pet, out value2))
					{
						value2.K8DujofseE9 = attackResInfo.MyProxy;
					}
					goto IL_0343;
				}
				euOHD68YfYg(buffAffect);
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					euOHD68YfYg(other);
				}
				continue;
				IL_0343:
				if (z9OHD5tHPyJ.TryGetValue(new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex), out value))
				{
					value.K8DujofseE9 = attackResInfo.OtherProxy;
				}
			}
		}
		DHeHDx5OQlu();
	}

	private byte PMsHD0mKi2J(Pet P_0, ThunderCandidateState P_1, AttackResInfo? a = null)
	{
		CallbackScope49_0 CS_0024_003C_003E8__locals5 = new CallbackScope49_0();
		CS_0024_003C_003E8__locals5.DkFuZIQ8ICh = P_0;
		SpiritState spiritState = c7PHOp2Cd9b(CS_0024_003C_003E8__locals5.DkFuZIQ8ICh);
		if (spiritState != null && P_1.wshujg2kfct != 1)
		{
			int num = Array.IndexOf(spiritState.SkillIds, (ushort)3383);
			if (num < 0)
			{
				if (P_1.wshujg2kfct == 2)
				{
					return 3;
				}
				return P_1.wshujg2kfct;
			}
			object obj = a?.AttackAffects.LastOrDefault((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals5.DkFuZIQ8ICh.TFEuB8lsMMA() && af.Index == CS_0024_003C_003E8__locals5.DkFuZIQ8ICh.eqxuBJtSvAT() && af.IsPp)?.PpVar;
			if (obj == null)
			{
				obj = z9OHD5tHPyJ.GetValueOrDefault(CS_0024_003C_003E8__locals5.DkFuZIQ8ICh)?.zdDujMB7Nax;
				if (obj == null)
				{
					obj = (spiritState.PpKnown ? spiritState.Pps : null);
				}
			}
			byte[] array = (byte[])obj;
			if (array != null && array.Length >= 4)
			{
				if (array[num] == 0)
				{
					return 2;
				}
				return 1;
			}
			return 3;
		}
		return 1;
	}

	private byte LfbHDEa5sDL(Pet P_0, CombatCatalog? P_1)
	{
		SpiritState spiritState = c7PHOp2Cd9b(P_0);
		object obj = ((spiritState == null) ? null : P_1?.Spirit(spiritState.Id)?.Features);
		int[] array = (int[])obj;
		if (array == null || array.Length == 0)
		{
			return 3;
		}
		if (!array.Any((int p) => (uint)(p - 19) <= 2u))
		{
			return 1;
		}
		return 2;
	}

	private static bool q9tHDu9QVMI(AttackResInfo P_0)
	{
		CallbackScope51_0 CS_0024_003C_003E8__locals5 = new CallbackScope51_0();
		CS_0024_003C_003E8__locals5.c1WuZqpFSg1 = P_0;
		uint skillId = CS_0024_003C_003E8__locals5.c1WuZqpFSg1.SkillId;
		if (skillId - 3384 > 3)
		{
			return CS_0024_003C_003E8__locals5.c1WuZqpFSg1.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals5.c1WuZqpFSg1.DefenseId && af.Index == CS_0024_003C_003E8__locals5.c1WuZqpFSg1.DefenseIndex && (af.HpVar.HpV < 0 || af.BuffVars.Any((BuffInfo b) => b.BuffType == 1)));
		}
		return true;
	}

	private void Use(Pet pet, ThunderCandidateState s, AttackResInfo a, bool primary, bool thunder, CombatCatalog? cat)
	{
		Pet pet2 = new Pet(nSOHO9vNSun(pet.TFEuB8lsMMA()), k5wHDL4745J.GetValueOrDefault(nSOHO9vNSun(pet.TFEuB8lsMMA())));
		if (s.rATuBsyaIr2 != pet2)
		{
			s.rATuBsyaIr2 = pet2;
			s.zfJuBp5u8KP = s.zfJuBp5u8KP.Select(delegate(Candidate v)
			{
				Candidate result = v;
				result.O44uBlN2uTK(0);
				return result;
			}).ToHashSet();
		}
		ThunderCounterObservation valueOrDefault = z9OHD5tHPyJ.GetValueOrDefault(pet);
		CombatSkill combatSkill = cat?.Skill(a.SkillId);
		byte b;
		if (combatSkill != null)
		{
			bool flag = combatSkill.PowerValue > 0;
			if (flag)
			{
				int damageType = combatSkill.DamageType;
				bool flag2 = (uint)(damageType - 1) <= 1u;
				flag = flag2;
			}
			b = (byte)((!flag) ? 1u : 2u);
		}
		else
		{
			b = 3;
		}
		byte b2 = b;
		uint skillId = a.SkillId;
		if (skillId - 3384 <= 2)
		{
			b2 = 2;
		}
		skillId = a.SkillId;
		if (skillId == 3383 || skillId == 3387)
		{
			b2 = 1;
		}
		byte b3 = PMsHD0mKi2J(pet, s, a);
		bool flag3 = thunder && s.aaHuBTDhRwv + 1 == UYUHDe55l9l;
		bool flag4 = valueOrDefault != null && (valueOrDefault.bZ0ujxVEPOK.Count > 0 || valueOrDefault.QsXujSuU7GU.Any((int n) => n < 0));
		bool flag5 = valueOrDefault != null;
		HashSet<Candidate> hashSet = new HashSet<Candidate>();
		HashSet<int> hashSet2 = new HashSet<int>();
		HashSet<bool> hashSet3 = new HashSet<bool>();
		bool flag6 = false;
		foreach (Candidate item3 in s.zfJuBp5u8KP)
		{
			bool flag7 = thunder && flag3 && item3.YIFuBUyBgxh() > 0;
			bool flag8 = primary && !flag7;
			List<Candidate> list = new List<Candidate> { item3 };
			if (flag8)
			{
				if (a.SkillId == 3387)
				{
					int p_ = Math.Min(3, item3.cy5uBVM5oDM() + 1);
					List<Candidate> list2 = new List<Candidate>();
					Candidate item = item3;
					item.O44uBlN2uTK(p_);
					item.pASuBqKsybo(p_);
					item.XScuBj0p1HQ(P_0: true);
					list2.Add(item);
					list = list2;
					if (item3.BaruBBPll8O() && item3.b33uBWr2IpW() > 0)
					{
						int p_2 = Math.Min(3, item3.cy5uBVM5oDM() + item3.b33uBWr2IpW() + 1);
						List<Candidate> list3 = list;
						item = item3;
						item.O44uBlN2uTK(p_2);
						item.pASuBqKsybo(p_2);
						item.XScuBj0p1HQ(P_0: true);
						list3.Add(item);
					}
				}
				else if (item3.BaruBBPll8O())
				{
					hashSet2.Add(item3.b33uBWr2IpW());
					List<Candidate> list4 = new List<Candidate>();
					Candidate item2 = item3;
					item2.O44uBlN2uTK(Math.Min(3, item3.cy5uBVM5oDM() + item3.b33uBWr2IpW()));
					item2.pASuBqKsybo(0);
					item2.XScuBj0p1HQ(P_0: false);
					list4.Add(item2);
					list = list4;
				}
			}
			foreach (Candidate item4 in list)
			{
				foreach (bool item5 in jG6HOT0PXrI(b2))
				{
					foreach (bool item6 in jG6HOT0PXrI(b3))
					{
						Candidate candidate = item4;
						if (flag8 && item5)
						{
							flag6 = true;
							bool flag9 = candidate.zBUuBnqTIwc() && candidate.cy5uBVM5oDM() == 3;
							hashSet3.Add(flag9);
							if (flag9)
							{
								Candidate candidate2 = candidate;
								candidate2.O44uBlN2uTK(0);
								candidate = candidate2;
							}
						}
						if (flag8 && a.SkillId == 3385 && item6 && !a.IsMiss)
						{
							Candidate candidate3 = candidate;
							candidate3.O44uBlN2uTK(Math.Min(3, candidate.cy5uBVM5oDM() + 1));
							candidate = candidate3;
						}
						if (thunder)
						{
							if (!flag7)
							{
								if (!flag8)
								{
									continue;
								}
								int p_3 = 1 + (int)Math.Ceiling((double)candidate.cy5uBVM5oDM() * 0.5);
								Candidate candidate4 = candidate;
								candidate4.Q0xuBmVbpJh(1 + (int)Math.Ceiling((double)item4.cy5uBVM5oDM() * 0.5));
								candidate = candidate4;
								if (!a.IsMiss && flag4)
								{
									candidate4 = candidate;
									candidate4.O44uBlN2uTK(Math.Min(3, candidate.cy5uBVM5oDM() + 1));
									candidate = candidate4;
								}
								else if (!a.IsMiss && !flag5)
								{
									candidate4 = candidate;
									candidate4.O44uBlN2uTK(Math.Min(3, candidate.cy5uBVM5oDM() + 1));
									hashSet.Add(candidate4);
									candidate4 = candidate;
									candidate4.O44uBlN2uTK(Math.Min(3, candidate.cy5uBVM5oDM() + 1));
									candidate4.Q0xuBmVbpJh(p_3);
									hashSet.Add(candidate4);
								}
								candidate4 = candidate;
								candidate4.Q0xuBmVbpJh(p_3);
								hashSet.Add(candidate4);
							}
							else
							{
								int num = Math.Max(0, candidate.YIFuBUyBgxh() - 1);
								Candidate candidate5 = candidate;
								candidate5.Q0xuBmVbpJh(num);
								candidate5.O44uBlN2uTK((num == 0 && !a.IsMiss) ? Math.Min(3, candidate.cy5uBVM5oDM() + 1) : candidate.cy5uBVM5oDM());
								candidate = candidate5;
							}
						}
						hashSet.Add(candidate);
					}
				}
			}
		}
		if (hashSet.Count > 0)
		{
			s.zfJuBp5u8KP = hashSet;
		}
		if (hashSet2.Count > 0)
		{
			s.DIUuju7w34C = "下一次主动技能已转换瑜华：" + k0OHDoPABH7(hashSet2) + "层；瑜华清除，明光仍以上限3层结算。";
		}
		if (thunder)
		{
			s.aaHuBTDhRwv = UYUHDe55l9l;
		}
		if (primary && a.SkillId == 3383)
		{
			s.j93uBABxjjP = UYUHDe55l9l + (uint)((b3 == 2) ? 9 : 5);
			s.JZiuB1hjJVX = UYUHDe55l9l + (uint)((b3 == 1) ? 5 : 9);
		}
		if (primary && a.SkillId == 3387 && s.zfJuBp5u8KP.Any((Candidate v) => v.b33uBWr2IpW() >= 2))
		{
			s.UAbuBf959nt = UYUHDe55l9l + 4;
			s.C5VujHJwCnJ = s.zfJuBp5u8KP.Any((Candidate v) => v.b33uBWr2IpW() < 2);
		}
		if (flag6)
		{
			s.MfyujE0TFX9 = ((valueOrDefault != null && valueOrDefault.K8DujofseE9 > 0 && s.zfJuBp5u8KP.Any((Candidate v) => v.zBUuBnqTIwc())) ? "出手前有已见护盾：本次可消耗40点护盾、增加40点威力（血脉生效时，推断）。" : "出手前未见可用血脉护盾，不推算原始溢出治疗。");
			if (hashSet3.Contains(item: true))
			{
				s.MfyujE0TFX9 += ((hashSet3.Count == 1) ? " 满3层明光已触发清除（推断）；追加固伤和护盾以服务端读数为准。" : " 满3层明光可能触发清除；追加固伤和护盾以服务端读数为准。");
			}
		}
		if (!primary || !q9tHDu9QVMI(a))
		{
			return;
		}
		byte b4 = LfbHDEa5sDL(pet2, cat);
		if (b4 != 1 && s.zfJuBp5u8KP.Any((Candidate v) => v.zBUuBnqTIwc()))
		{
			s.qlvujyF4JnU = (byte)((b4 == 2 && s.zfJuBp5u8KP.All((Candidate v) => v.zBUuBnqTIwc())) ? 2u : 3u);
		}
		bool flag10 = !s.ktSujKkrTAl.Add(pet2);
		if (b2 != 1 && b3 != 1)
		{
			s.MfyujE0TFX9 += (flag10 ? " 力天使再次攻击已见目标：伤害前可召雷暴3回合。" : " 本次是首次已见敌方目标，不据此强推重复目标雷暴。");
		}
	}

	private void VDcHDKgYZen(AttackResInfo P_0, CombatCatalog? cat)
	{
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			ThunderCounterObservation value;
			if (RgOHD4jnjS7.Add(JsonSerializer.Serialize(new
			{
				P_0.OffenseId, P_0.OffenseIndex, P_0.SkillType, P_0.SkillId, attackAffect.Id, attackAffect.Index, attackAffect.IsPp, attackAffect.HpVar, attackAffect.ProVars, attackAffect.BuffVars,
				attackAffect.HasAllHp, attackAffect.AllSpiritsHp
			})))
			{
				Pet pet = new Pet(attackAffect.Id, attackAffect.Index);
				ThunderCounterObservation valueOrDefault = z9OHD5tHPyJ.GetValueOrDefault(pet);
				if (valueOrDefault != null && attackAffect.HpVar.HitTimes > 0 && attackAffect.HpVar.HpV < 0 && !P_0.IsMiss)
				{
					b49HDPYprCg(pet, attackAffect.HpVar);
					Pet p_ = new Pet(P_0.OffenseId, P_0.OffenseIndex);
					bool flag = p_.TFEuB8lsMMA() != pet.TFEuB8lsMMA();
					if (flag)
					{
						byte skillType = P_0.SkillType;
						bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
						flag = flag2;
					}
					if (flag && P_0.SkillId != 0 && valueOrDefault.cM5ujGbGYGr > 0 && attackAffect.HpVar.HpLeft == 0)
					{
						ThunderCandidateState thunderCandidateState = gR8HOfh0dwt(p_);
						if (thunderCandidateState != null && LfbHDEa5sDL(pet, cat) != 1)
						{
							CallbackScope53_0 CS_0024_003C_003E8__locals2 = new CallbackScope53_0();
							CS_0024_003C_003E8__locals2.zrJuZBVerEb = LfbHDEa5sDL(pet, cat);
							thunderCandidateState.zfJuBp5u8KP = thunderCandidateState.zfJuBp5u8KP.SelectMany(delegate(Candidate v)
							{
								if (!v.zBUuBnqTIwc())
								{
									return new Candidate[1] { v };
								}
								Candidate candidate;
								if (CS_0024_003C_003E8__locals2.zrJuZBVerEb == 2)
								{
									Candidate[] array = new Candidate[1];
									candidate = v;
									candidate.thVuBCMqgQw(P_0: true);
									array[0] = candidate;
									return array;
								}
								Candidate[] array2 = new Candidate[2]
								{
									v,
									default(Candidate)
								};
								candidate = v;
								candidate.thVuBCMqgQw(P_0: true);
								array2[1] = candidate;
								return array2;
							}).ToHashSet();
						}
					}
				}
				lSkHDG29TSL(attackAffect);
			}
			else if (attackAffect.IsPp && z9OHD5tHPyJ.TryGetValue(new Pet(attackAffect.Id, attackAffect.Index), out value))
			{
				value.zdDujMB7Nax = (byte[])attackAffect.PpVar.Clone();
			}
		}
	}

	private void b49HDPYprCg(Pet P_0, HpVar P_1)
	{
		ThunderCounterObservation valueOrDefault = z9OHD5tHPyJ.GetValueOrDefault(P_0);
		if (P_1.HpV >= 0 || valueOrDefault == null || valueOrDefault.zlsuj6PtP9T <= 0 || P_1.HpLeft == 0 || P_1.HpLeft * 2 >= valueOrDefault.zlsuj6PtP9T)
		{
			return;
		}
		ThunderCandidateState thunderCandidateState = gR8HOfh0dwt(P_0);
		if (thunderCandidateState != null && thunderCandidateState.zfJuBp5u8KP.Any((Candidate v) => v.zBUuBnqTIwc()) && thunderCandidateState.YS5ujbGfXrP != 2)
		{
			thunderCandidateState.PXguBz9RyQA = UYUHDe55l9l;
			thunderCandidateState.ASxuj0WrWoY = thunderCandidateState.YS5ujbGfXrP == 1 && thunderCandidateState.zfJuBp5u8KP.All((Candidate v) => v.zBUuBnqTIwc());
			thunderCandidateState.YS5ujbGfXrP = (byte)(thunderCandidateState.zfJuBp5u8KP.All((Candidate v) => v.zBUuBnqTIwc()) ? 2u : 3u);
		}
	}

	private void lSkHDG29TSL(AttackAffect P_0)
	{
		if (!z9OHD5tHPyJ.TryGetValue(new Pet(P_0.Id, P_0.Index), out var value))
		{
			return;
		}
		if (P_0.IsPp)
		{
			value.zdDujMB7Nax = (byte[])P_0.PpVar.Clone();
		}
		if (P_0.HpVar.HitTimes > 0 || (!P_0.IsPp && P_0.HpVar.HpV != 0))
		{
			value.cM5ujGbGYGr = P_0.HpVar.HpLeft;
		}
		SpiritProps proVars = P_0.ProVars;
		int[] array = new int[8] { proVars.Pa, proVars.Pd, proVars.Ma, proVars.Md, proVars.Ve, proVars.Sp, proVars.Dp, proVars.Crit };
		for (int i = 0; i < array.Length; i++)
		{
			value.QsXujSuU7GU[i] = Math.Clamp(value.QsXujSuU7GU[i] + array[i], -6, 6);
		}
		foreach (BuffInfo buffVar in P_0.BuffVars)
		{
			if (buffVar.BuffType != 1)
			{
				if (buffVar.BuffType == 2)
				{
					value.bZ0ujxVEPOK.Remove(buffVar.Id);
				}
			}
			else
			{
				value.bZ0ujxVEPOK.Add(buffVar.Id);
			}
		}
		if (!P_0.HasAllHp)
		{
			return;
		}
		for (int j = 0; j < P_0.AllSpiritsHp.Count && j < 6; j++)
		{
			if (z9OHD5tHPyJ.TryGetValue(new Pet(P_0.Id, (byte)(j + 1)), out var value2))
			{
				value2.cM5ujGbGYGr = P_0.AllSpiritsHp[j];
			}
		}
	}

	private void euOHD68YfYg(BuffAffect P_0)
	{
		if (RgOHD4jnjS7.Add(JsonSerializer.Serialize(new
		{
			Kind = "buff",
			Id = P_0.Id,
			Index = P_0.Index,
			HpVar = P_0.HpVar,
			ProVars = P_0.ProVars,
			BuffId = P_0.BuffId,
			IsRemove = P_0.IsRemove
		})))
		{
			b49HDPYprCg(new Pet(P_0.Id, P_0.Index), P_0.HpVar);
			AttackAffect attackAffect = new AttackAffect
			{
				Id = P_0.Id,
				Index = P_0.Index,
				HpVar = P_0.HpVar,
				ProVars = P_0.ProVars
			};
			if (P_0.BuffId != 0)
			{
				attackAffect.BuffVars.Add(new BuffInfo(P_0.BuffId, (byte)((P_0.IsRemove != 1) ? 1u : 2u), 0));
			}
			lSkHDG29TSL(attackAffect);
		}
	}

	public bool BeginDecision(uint round)
	{
		if (round <= fCmHDi1kVsw)
		{
			return false;
		}
		fCmHDi1kVsw = round;
		if (iQlHDrPK4wj.Count == 0)
		{
			return false;
		}
		DHeHDx5OQlu();
		return true;
	}

	private static string k0OHDoPABH7(IEnumerable<int> P_0)
	{
		int[] array = P_0.Distinct().Order().ToArray();
		if (array.Length != 1)
		{
			return string.Join('/', array) + "（候选）";
		}
		return array[0].ToString();
	}

	private static string ancHDM33ekP(byte P_0, string P_1 = "已生效", string P_2 = "未生效")
	{
		return P_0 switch
		{
			1 => P_2, 
			2 => P_1, 
			_ => "待确认", 
		};
	}

	private void d64HDSWH6S2()
	{
		foreach (SpiritState item in G0VHDcvlDyp.MySpirits.Concat(G0VHDcvlDyp.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("thunder/", StringComparison.Ordinal)).ToArray();
			string[] array2 = array;
			foreach (string key in array2)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
	}

	private void DHeHDx5OQlu()
	{
		d64HDSWH6S2();
		uint num = Math.Max(UYUHDe55l9l, fCmHDi1kVsw);
		foreach (KeyValuePair<Pet, ThunderCandidateState> item in iQlHDrPK4wj)
		{
			item.Deconstruct(out var key, out var value);
			Pet pet = key;
			ThunderCandidateState thunderCandidateState = value;
			SpiritState spiritState = c7PHOp2Cd9b(pet);
			if (spiritState == null || thunderCandidateState.zfJuBp5u8KP.Count == 0)
			{
				continue;
			}
			byte b = (byte)(thunderCandidateState.zfJuBp5u8KP.All((Candidate v) => v.zBUuBnqTIwc()) ? 2 : ((!thunderCandidateState.zfJuBp5u8KP.Any((Candidate v) => v.zBUuBnqTIwc())) ? 1 : 3));
			byte b2 = PMsHD0mKi2J(pet, thunderCandidateState);
			string text = "神霄苍雷：" + ancHDM33ekP(b) + "（推断；基础奥德诺不套用）";
			text = text + "\n瑜华：" + k0OHDoPABH7(thunderCandidateState.zfJuBp5u8KP.Select((Candidate v) => v.b33uBWr2IpW())) + " / 3（自身换下清除）";
			byte p_ = (byte)(thunderCandidateState.zfJuBp5u8KP.All((Candidate v) => v.BaruBBPll8O()) ? 2 : ((!thunderCandidateState.zfJuBp5u8KP.Any((Candidate v) => v.BaruBBPll8O())) ? 1 : 3));
			text = text + "\n下一次主动技能转移瑜华：" + ancHDM33ekP(p_, "已准备", "无") + "；未主动出招不转移。";
			text = text + "\n力天使：" + ancHDM33ekP(b2) + "；仅携带【震引明光】且该槽真实PP为0时成立。";
			int num2 = z9OHD5tHPyJ.GetValueOrDefault(pet)?.K8DujofseE9 ?? spiritState.Shield;
			int value2 = num2;
			text += $"\n已见护盾：{value2}；本血脉转化护盾总上限200。原始溢出治疗未公开，不倒推精确转化量。";
			text = text + "\n对当前对手的明光：" + k0OHDoPABH7(thunderCandidateState.zfJuBp5u8KP.Select((Candidate v) => v.cy5uBVM5oDM())) + " / 3；明光3层在主动威力技能时清除。";
			text = text + "\n精力回复提升：+" + k0OHDoPABH7(thunderCandidateState.zfJuBp5u8KP.Where(delegate(Candidate v)
			{
				Candidate candidate = v;
				return candidate.zBUuBnqTIwc();
			}).Select(delegate(Candidate v)
			{
				Candidate candidate = v;
				return 5 * candidate.cy5uBVM5oDM();
			}).DefaultIfEmpty(0)) + "%（血脉生效时）";
			text = text + "\n本次登场半血保护：" + ancHDM33ekP(thunderCandidateState.YS5ujbGfXrP, "已触发", "尚未触发");
			if (thunderCandidateState.PXguBz9RyQA == num && thunderCandidateState.PXguBz9RyQA != 0)
			{
				text += (thunderCandidateState.ASxuj0WrWoY ? "，本回合免疫后续伤害（推断）。" : "，本回合保护待确认。");
			}
			text += "\n精力已低于50%时：每次任意伤害上限max(最大精力10%,60)，先扣护盾；回复不超过50%，溢出才转盾。";
			text = text + "\n对神系目标伤害+15%；对神系使用敌方目标技能后免异常至退场：" + ancHDM33ekP(thunderCandidateState.qlvujyF4JnU);
			text = text + "\n击败神系后的全局增伤：+" + k0OHDoPABH7(thunderCandidateState.zfJuBp5u8KP.Select((Candidate v) => v.dpwuBwMbHI4() ? 20 : 0)) + "%（全局仅触发一次，换下保留）。";
			if (thunderCandidateState.JZiuB1hjJVX > num)
			{
				uint num3 = ((thunderCandidateState.j93uBABxjjP > num) ? (thunderCandidateState.j93uBABxjjP - num) : 0u);
				uint num4 = thunderCandidateState.JZiuB1hjJVX - num;
				text = text + "\n震引明光状态：还剩" + ((num3 == num4) ? num3.ToString() : (num3 + "–" + num4 + "（范围）")) + "回合；主动威力+30点、固伤-30点，换下计时继续。";
			}
			if (thunderCandidateState.UAbuBf959nt > num)
			{
				text = text + $"\n星河负面强化减半：还剩{thunderCandidateState.UAbuBf959nt - num}回合" + (thunderCandidateState.C5VujHJwCnJ ? "（是否生效/退场存续待确认）。" : "。");
			}
			if (thunderCandidateState.zfJuBp5u8KP.Any((Candidate v) => v.YIFuBUyBgxh() > 0))
			{
				text = text + "\n列缺后续已知待结算：" + k0OHDoPABH7(thunderCandidateState.zfJuBp5u8KP.Select((Candidate v) => v.YIFuBUyBgxh())) + "段；每段独立命中，末段命中才增加明光。";
			}
			if (thunderCandidateState.DIUuju7w34C.Length > 0)
			{
				text = text + "\n" + thunderCandidateState.DIUuju7w34C;
			}
			if (thunderCandidateState.MfyujE0TFX9.Length > 0)
			{
				text = text + "\n" + thunderCandidateState.MfyujE0TFX9;
			}
			string text2 = PetSlotListFormatter.tXVgCTWAK91(thunderCandidateState.zfJuBp5u8KP.Select((Candidate v) => v.b33uBWr2IpW()), 3);
			string summary = "瑜华" + text2 + b switch
			{
				3 => "（血脉候选）", 
				2 => "", 
				_ => "（未携带）", 
			} + ((b2 == 1) ? "" : ("·力天使" + ((b2 == 2) ? "" : "（携带且PP0时）")));
			spiritState.TalentDisplayMarks["thunder/self"] = new TalentDisplayMark("thunder_angel", text, null, HoverOnly: true, summary);
			Pet? rATuBsyaIr = thunderCandidateState.rATuBsyaIr2;
			if (!rATuBsyaIr.HasValue)
			{
				continue;
			}
			Pet valueOrDefault = rATuBsyaIr.GetValueOrDefault();
			SpiritState spiritState2 = c7PHOp2Cd9b(valueOrDefault);
			if (spiritState2 != null && thunderCandidateState.zfJuBp5u8KP.Any((Candidate v) => v.cy5uBVM5oDM() > 0))
			{
				int[] p_2 = thunderCandidateState.zfJuBp5u8KP.Select((Candidate v) => v.cy5uBVM5oDM()).Distinct().Order()
					.ToArray();
				spiritState2.TalentDisplayMarks[$"thunder/bright/{pet.TFEuB8lsMMA()}/{pet.eqxuBJtSvAT()}"] = new TalentDisplayMark("bright_light", "明光：" + k0OHDoPABH7(p_2) + " / 3（钧霆奥德诺，推断）\n场上任一方换下即失效；满3层会被来源的主动威力技能清除。", PetSlotListFormatter.gKtgCpeKWUS(p_2), HoverOnly: false, "明光" + PetSlotListFormatter.tXVgCTWAK91(p_2, 3));
			}
		}
	}

	static ThunderAngelMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
