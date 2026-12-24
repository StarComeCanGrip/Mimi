using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class CraneResonanceMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint xEpEdORw4Wg = P_0;

		[CompilerGenerated]
		private byte U00EdD9Ln6u = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint jJpEdxkWoTF()
		{
			return xEpEdORw4Wg;
		}

		[SpecialName]
		[CompilerGenerated]
		public void phJEdcVLv9V(uint P_0)
		{
			xEpEdORw4Wg = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte f6PEd5qkyQt()
		{
			return U00EdD9Ln6u;
		}

		[SpecialName]
		[CompilerGenerated]
		public void XnGEdLbukrA(byte P_0)
		{
			U00EdD9Ln6u = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (gOQEdMpBlgh(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool gOQEdMpBlgh(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(jJpEdxkWoTF().ToString());
			P_0.Append(", Index = ");
			P_0.Append(f6PEd5qkyQt().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(xEpEdORw4Wg) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(U00EdD9Ln6u);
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
			if (EqualityComparer<uint>.Default.Equals(xEpEdORw4Wg, P_0.xEpEdORw4Wg))
			{
				return EqualityComparer<byte>.Default.Equals(U00EdD9Ln6u, P_0.U00EdD9Ln6u);
			}
			return false;
		}

		[CompilerGenerated]
		public void aT8EdSCrkIk(out uint P_0, out byte P_1)
		{
			P_0 = jJpEdxkWoTF();
			P_1 = f6PEd5qkyQt();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ResonanceCandidateState
	{
		public HashSet<int> LwAEddpvnDY;

		public HashSet<int> WCZEdY3ZqGi;

		public HashSet<int> Op4Ed4wCO2q;

		public byte sKgEderiZUb;

		public byte ixxEdimlcDh;

		public byte RioEdF5D6kQ;

		public byte RsBEd73whL8;

		public uint Sj1EdniCJkG;

		public uint UUaEdab8osQ;

		public bool IgKEd3QaVH8;

		public int nKkEdVjGfZ1;

		public ResonanceCandidateState()
		{
			LwAEddpvnDY = new HashSet<int> { 0 };
			WCZEdY3ZqGi = new HashSet<int> { 0 };
			Op4Ed4wCO2q = new HashSet<int> { 0 };
			RioEdF5D6kQ = 1;
			RsBEd73whL8 = 2;
		}

		static ResonanceCandidateState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ResonanceCountRange
	{
		public int bx9EdjZWyoS;

		public readonly int[] vJqEdZlbEfo;

		public ResonanceCountRange(SpiritState P_0)
		{
			bx9EdjZWyoS = P_0.Hp;
			vJqEdZlbEfo = (int[])P_0.Stages.Clone();
		}

		[SpecialName]
		public int T35EdWfcbR5()
		{
			return vJqEdZlbEfo[0];
		}

		[SpecialName]
		public int HbUEdvxr961()
		{
			return vJqEdZlbEfo[4];
		}

		public void pUEEdISR8aN(SpiritProps P_0)
		{
			Span<short> span = stackalloc short[8] { P_0.Pa, P_0.Pd, P_0.Ma, P_0.Md, P_0.Ve, P_0.Sp, P_0.Dp, P_0.Crit };
			ReadOnlySpan<short> readOnlySpan = span;
			for (int i = 0; i < readOnlySpan.Length; i++)
			{
				vJqEdZlbEfo[i] = Math.Clamp(vJqEdZlbEfo[i] + readOnlySpan[i], (i == 5) ? (-12) : (-6), 6);
			}
		}

		static ResonanceCountRange()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Reduction : IEquatable<Reduction>
	{

		[CompilerGenerated]
		private Type zqHEdhUV6jM
		{
			[CompilerGenerated]
			get
			{
				return typeof(Reduction);
			}
		}

		public Pet Source { get; init; }

		public Pet Target { get; init; }

		[CompilerGenerated]
		private uint a8JEY0uvibr;

		[CompilerGenerated]
		private int fIqEYEMaVa1;

		[CompilerGenerated]
		private bool NCWEYumdg83;

		[CompilerGenerated]
		private bool FRIEYK5xmbw;

		public Reduction(Pet P_0, Pet P_1, uint P_2, int P_3, bool P_4, bool P_5 = false)
		{
			this.Source = P_0;
			this.Target = P_1;
			a8JEY0uvibr = P_2;
			fIqEYEMaVa1 = P_3;
			NCWEYumdg83 = P_4;
			FRIEYK5xmbw = P_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint maNEd2UMmsJ()
		{
			return a8JEY0uvibr;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HKmEd9PjdRB(uint P_0)
		{
			a8JEY0uvibr = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int sFFEdppiiT7()
		{
			return fIqEYEMaVa1;
		}

		[SpecialName]
		[CompilerGenerated]
		public void l2aEdsUtbRc(int P_0)
		{
			fIqEYEMaVa1 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool bRIEdAFtnxk()
		{
			return NCWEYumdg83;
		}

		[SpecialName]
		[CompilerGenerated]
		public void vfNEd19tA6q(bool P_0)
		{
			NCWEYumdg83 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool EYuEdzKvKmN()
		{
			return FRIEYK5xmbw;
		}

		[SpecialName]
		[CompilerGenerated]
		public void hYKEYbfgJXy(bool P_0)
		{
			FRIEYK5xmbw = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Reduction");
			stringBuilder.Append(" { ");
			if (WqOEdm5joR7(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool WqOEdm5joR7(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Source = ");
			P_0.Append(Source.ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", End = ");
			P_0.Append(maNEd2UMmsJ().ToString());
			P_0.Append(", Settlement = ");
			P_0.Append(sFFEdppiiT7().ToString());
			P_0.Append(", Certain = ");
			P_0.Append(bRIEdAFtnxk().ToString());
			P_0.Append(", PreviewHidden = ");
			P_0.Append(EYuEdzKvKmN().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Reduction? P_0, Reduction? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Reduction? P_0, Reduction? P_1)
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
			return (((((EqualityComparer<Type>.Default.GetHashCode(zqHEdhUV6jM) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Source)) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(a8JEY0uvibr)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(fIqEYEMaVa1)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(NCWEYumdg83)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(FRIEYK5xmbw);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Reduction);
		}

		[CompilerGenerated]
		public bool Equals(Reduction? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && zqHEdhUV6jM == P_0.zqHEdhUV6jM && EqualityComparer<Pet>.Default.Equals(this.Source, P_0.Source) && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target) && EqualityComparer<uint>.Default.Equals(a8JEY0uvibr, P_0.a8JEY0uvibr) && EqualityComparer<int>.Default.Equals(fIqEYEMaVa1, P_0.fIqEYEMaVa1) && EqualityComparer<bool>.Default.Equals(NCWEYumdg83, P_0.NCWEYumdg83))
				{
					return EqualityComparer<bool>.Default.Equals(FRIEYK5xmbw, P_0.FRIEYK5xmbw);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Reduction ppvEdt0DYFV()
		{
			return new Reduction(this);
		}

		[CompilerGenerated]
		private Reduction(Reduction P_0)
		{
			this.Source = P_0.Source;
			this.Target = P_0.Target;
			a8JEY0uvibr = P_0.a8JEY0uvibr;
			fIqEYEMaVa1 = P_0.fIqEYEMaVa1;
			NCWEYumdg83 = P_0.NCWEYumdg83;
			FRIEYK5xmbw = P_0.FRIEYK5xmbw;
		}

		[CompilerGenerated]
		public void vh0EdwkWn7v(out Pet P_0, out Pet P_1, out uint P_2, out int P_3, out bool P_4, out bool P_5)
		{
			P_0 = Source;
			P_1 = Target;
			P_2 = maNEd2UMmsJ();
			P_3 = sFFEdppiiT7();
			P_4 = bRIEdAFtnxk();
			P_5 = EYuEdzKvKmN();
		}

		static Reduction()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_0
	{
		public Pet a99E4Eco6rF;

		public ResonanceCandidateState lAeE4uaghJ7;

		static CallbackScope55_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_1
	{
		public int EGnE46mQX3H;

		static CallbackScope55_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope56_0
	{
		public bool yIZE4xqMAdQ;

		public CraneResonanceMechanics YloE4c14UBo;

		public uint EnYE4rxG4gS;

		internal ResonanceCountRange? PGkE4oOmrhi(SpiritState pet)
		{
			if (!yIZE4xqMAdQ)
			{
				return null;
			}
			return YloE4c14UBo.h90ghIdeaE9.GetValueOrDefault(new Pet(EnYE4rxG4gS, (byte)pet.Index));
		}

		static CallbackScope56_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope58_0
	{
		public int[] cP1E4LaCE9S;

		static CallbackScope58_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope58_1
	{
		public int i7fE4OPnTjf;

		static CallbackScope58_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope59_0
	{
		public CraneResonanceMechanics yIQE4J46AJe;

		public uint zIpE4d7ZCoh;

		static CallbackScope59_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope63_0
	{
		public uint eYXE4efPjJI;

		public CraneResonanceMechanics X04E4ip8uYB;

		static CallbackScope63_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}





	[CompilerGenerated]
	private sealed class CallbackScope66_0
	{
		public Pet LVsE4kQPbZK;

		static CallbackScope66_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope67_0
	{
		public Pet ANXE4AZ1etc;

		public Pet mywE41ISWKO;

		static CallbackScope67_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope72_0
	{
		public CraneResonanceMechanics z7yE4zEkT7X;

		public uint TVOEeb8EIKv;

		static CallbackScope72_0()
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
			while (true)
			{
				int num = _003C_003E1__state;
				while (true)
				{
					IL_012b:
					int num2;
					int num3;
					switch (num)
					{
					default:
						num2 = 13;
						goto IL_005a;
					case 0:
						_003C_003E1__state = -1;
						goto IL_00d9;
					case 1:
						_003C_003E1__state = -1;
						goto IL_0109;
					case 2:
						{
							_003C_003E1__state = -1;
							goto IL_0120;
						}
						IL_005a:
						num3 = num2;
						while (true)
						{
							switch (num3)
							{
							case 13:
								return false;
							case 5:
								return true;
							case 994:
								break;
							case 3:
								goto end_IL_00c1;
							default:
								goto IL_00d9;
							case 4:
								goto IL_0103;
							case 0:
								goto IL_0120;
							case 1:
								goto IL_012b;
							case 2:
								goto end_IL_001d;
							}
							continue;
							end_IL_00c1:
							break;
						}
						goto IL_00c8;
						IL_00c8:
						_003C_003E2__current = true;
						_003C_003E1__state = 2;
						goto IL_0103;
						IL_00d9:
						if ((mask & 1) != 0)
						{
							_003C_003E2__current = false;
							_003C_003E1__state = 1;
							num2 = 5;
							goto IL_005a;
						}
						goto IL_0109;
						IL_0103:
						return true;
						IL_0109:
						if ((mask & 2) != 0)
						{
							goto IL_00c8;
						}
						goto IL_0120;
						IL_0120:
						return false;
						end_IL_001d:
						break;
					}
					break;
				}
			}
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
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				optionsIterator = this;
			}
			else
			{
				optionsIterator = new OptionsIterator(0);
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
	private CombatModel oHggh7P4cHb;

	public const uint Species = 3266u;

	public const uint Wave = 3496u;

	public const uint Float = 3497u;

	public const uint Lift = 3494u;

	public const uint Oar = 3498u;

	public const uint Dragon = 3495u;

	public const ushort Talent = 98;

	private readonly Dictionary<Pet, ResonanceCandidateState> KVhghnxEanx;

	private readonly Dictionary<Pet, HashSet<int>> JxMghaUDZgH;

	private readonly Dictionary<Pet, HashSet<Pet>> Xx5gh3QFRXo;

	private readonly Dictionary<Pet, uint> uMWghVYFHlO;

	private readonly Dictionary<(Pet, Pet), Reduction> OCMghlJWbc7;

	private readonly Dictionary<Pet, ResonanceCountRange> h90ghIdeaE9;

	private readonly Dictionary<uint, byte> mRgghWWKU9r;

	private readonly Dictionary<Pet, uint> LQBghqQiYUC;

	private readonly Dictionary<uint, AttackResInfo> iPZghvBDt6B;

	private readonly HashSet<uint> XuqghB2nh8u;

	private readonly HashSet<uint> O9cghjC4PEJ;

	private readonly HashSet<(Pet, uint)> EmwghZvvbP9;

	private readonly HashSet<(uint, byte, byte, uint)> HY9ghUwQqQs;

	private readonly HashSet<string> Y0Tghm2gHaE;

	private readonly HashSet<string> fJrghtkLMt8;

	private readonly HashSet<Pet> F3sghw3onHa;

	private readonly Dictionary<Pet, List<HpVar>> lcoghCdiYh8;

	private readonly List<ContinuationEffectNotice> zf6ghhgfRYp;

	private uint a55ghXYyB5P;

	private uint sWLghR15kB4;

	private bool zOfghQ5kaUw;

	private bool TpXghN3WGKS;

	private bool XsBgh2yBY37;

	private bool bXhgh9x95cS;

	public CraneResonanceMechanics(CombatModel model)
	{
		oHggh7P4cHb = model;
		KVhghnxEanx = new Dictionary<Pet, ResonanceCandidateState>();
		JxMghaUDZgH = new Dictionary<Pet, HashSet<int>>();
		Xx5gh3QFRXo = new Dictionary<Pet, HashSet<Pet>>();
		uMWghVYFHlO = new Dictionary<Pet, uint>();
		OCMghlJWbc7 = new Dictionary<(Pet, Pet), Reduction>();
		h90ghIdeaE9 = new Dictionary<Pet, ResonanceCountRange>();
		mRgghWWKU9r = new Dictionary<uint, byte>();
		LQBghqQiYUC = new Dictionary<Pet, uint>();
		iPZghvBDt6B = new Dictionary<uint, AttackResInfo>();
		XuqghB2nh8u = new HashSet<uint>();
		O9cghjC4PEJ = new HashSet<uint>();
		EmwghZvvbP9 = new HashSet<(Pet, uint)>();
		HY9ghUwQqQs = new HashSet<(uint, byte, byte, uint)>();
		Y0Tghm2gHaE = new HashSet<string>(StringComparer.Ordinal);
		fJrghtkLMt8 = new HashSet<string>(StringComparer.Ordinal);
		F3sghw3onHa = new HashSet<Pet>();
		lcoghCdiYh8 = new Dictionary<Pet, List<HpVar>>();
		zf6ghhgfRYp = new List<ContinuationEffectNotice>();
	}

	private bool NVmgCA509Qa(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != oHggh7P4cHb.MyUin)
			{
				return P_0 == oHggh7P4cHb.RivalUin;
			}
			return true;
		}
		return false;
	}

	private uint Ol4gC1BEJFc(uint P_0)
	{
		if (P_0 != oHggh7P4cHb.MyUin)
		{
			return oHggh7P4cHb.MyUin;
		}
		return oHggh7P4cHb.RivalUin;
	}

	private List<SpiritState> lXTgCfiBisg(uint P_0)
	{
		if (P_0 != oHggh7P4cHb.MyUin)
		{
			return oHggh7P4cHb.RivalSpirits;
		}
		return oHggh7P4cHb.MySpirits;
	}

	private SpiritState? ilGgCzbeN35(Pet P_0)
	{
		if (!NVmgCA509Qa(P_0.jJpEdxkWoTF()))
		{
			return null;
		}
		return BattleState.Find(lXTgCfiBisg(P_0.jJpEdxkWoTF()), P_0.f6PEd5qkyQt());
	}

	private static bool jrYghbvpTSD(SpiritState? P_0)
	{
		if (P_0 == null || P_0.Id != 3266)
		{
			return P_0?.TalentId == 98;
		}
		return true;
	}

	private bool EuXghydKISZ(SpiritState P_0, uint P_1)
	{
		if (P_1 == oHggh7P4cHb.RivalUin && P_0.TalentId == 0)
		{
			return ((IEnumerable<ushort>)TalentCatalog.Candidates(P_0.Id)).Contains((ushort)57);
		}
		return false;
	}

	[IteratorStateMachine(typeof(OptionsIterator))]
	private static IEnumerable<bool> Qu6ghgk0A3q(byte P_0)
	{
		//yield-return decompiler failed: Unable to find 'return true' for yield return
		return new OptionsIterator(-2)
		{
			_003C_003E3__mask = P_0
		};
	}

	private byte RflghHvG4eh(SpiritState P_0, uint P_1)
	{
		if (P_0.TalentId == 0)
		{
			if (P_1 != oHggh7P4cHb.MyUin)
			{
				return 3;
			}
			return 1;
		}
		if (!BloodRules.HasAwakenedTalent(P_0, 98))
		{
			return 1;
		}
		return 2;
	}

	private byte mL8gh0uba2K(SpiritState P_0, uint P_1)
	{
		if (((IEnumerable<ushort>)P_0.SkillIds).Contains((ushort)3497))
		{
			return 2;
		}
		if (!P_0.SkillIds.All((ushort id) => id != 0) && (P_1 != oHggh7P4cHb.MyUin || !P_0.PpKnown))
		{
			return 3;
		}
		return 1;
	}

	private ResonanceCandidateState? DA3ghEY895S(Pet P_0)
	{
		SpiritState p_ = ilGgCzbeN35(P_0);
		if (!jrYghbvpTSD(p_))
		{
			return null;
		}
		if (!KVhghnxEanx.TryGetValue(P_0, out var value))
		{
			value = new ResonanceCandidateState
			{
				sKgEderiZUb = RflghHvG4eh(p_, P_0.jJpEdxkWoTF()),
				ixxEdimlcDh = mL8gh0uba2K(p_, P_0.jJpEdxkWoTF())
			};
			if (!XsBgh2yBY37)
			{
				value.LwAEddpvnDY = Enumerable.Range(0, 5).ToHashSet();
				value.RsBEd73whL8 = 3;
			}
			KVhghnxEanx.Add(P_0, value);
		}
		else
		{
			value.sKgEderiZUb = RflghHvG4eh(p_, P_0.jJpEdxkWoTF());
			value.ixxEdimlcDh = mL8gh0uba2K(p_, P_0.jJpEdxkWoTF());
		}
		return value;
	}

	public void Reset()
	{
		KVhghnxEanx.Clear();
		JxMghaUDZgH.Clear();
		Xx5gh3QFRXo.Clear();
		uMWghVYFHlO.Clear();
		OCMghlJWbc7.Clear();
		h90ghIdeaE9.Clear();
		mRgghWWKU9r.Clear();
		LQBghqQiYUC.Clear();
		iPZghvBDt6B.Clear();
		XuqghB2nh8u.Clear();
		O9cghjC4PEJ.Clear();
		EmwghZvvbP9.Clear();
		HY9ghUwQqQs.Clear();
		Y0Tghm2gHaE.Clear();
		fJrghtkLMt8.Clear();
		F3sghw3onHa.Clear();
		lcoghCdiYh8.Clear();
		a55ghXYyB5P = (sWLghR15kB4 = 0u);
		TpXghN3WGKS = (XsBgh2yBY37 = false);
		bXhgh9x95cS = false;
		zf6ghhgfRYp.Clear();
		c7sghYCAPAc();
	}

	public void Begin()
	{
		TpXghN3WGKS = true;
		XsBgh2yBY37 = oHggh7P4cHb.Round == 0;
		mRgghWWKU9r[oHggh7P4cHb.MyUin] = (byte)oHggh7P4cHb.MyActiveIndex;
		mRgghWWKU9r[oHggh7P4cHb.RivalUin] = (byte)oHggh7P4cHb.RivalActiveIndex;
		bXhgh9x95cS = oHggh7P4cHb.MySpirits.Any((SpiritState sp) => BloodRules.HasAwakenedTalent(sp, 57)) || oHggh7P4cHb.RivalSpirits.Any((SpiritState P_0) => BloodRules.HasAwakenedTalent(P_0, 57) || EuXghydKISZ(P_0, oHggh7P4cHb.RivalUin));
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(oHggh7P4cHb.MyUin, oHggh7P4cHb.MySpirits),
			(oHggh7P4cHb.RivalUin, oHggh7P4cHb.RivalSpirits)
		};
		for (int num = 0; num < array.Length; num++)
		{
			(uint, List<SpiritState>) tuple = array[num];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				DA3ghEY895S(new Pet(p_, (byte)item.Index));
			}
		}
		o4pgh4t3euT();
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		if (!TpXghN3WGKS)
		{
			Begin();
		}
		if (!mRgghWWKU9r.ContainsKey(cs.Id))
		{
			mRgghWWKU9r[cs.Id] = cs.OldIndex;
		}
		if (mRgghWWKU9r.GetValueOrDefault(cs.Id) == cs.OldIndex)
		{
			YiBghK2HQNp(cs.Id, cs.NewIndex, P_2: true, P_3: false);
		}
		o4pgh4t3euT();
	}

	private bool gP6ghuZJ9fe(uint P_0, byte P_1)
	{
		if (LQBghqQiYUC.TryGetValue(new Pet(P_0, P_1), out var value))
		{
			return a55ghXYyB5P <= value;
		}
		return false;
	}

	private void YiBghK2HQNp(uint P_0, byte P_1, bool P_2 = false, bool P_3 = true)
	{
		CallbackScope55_0 CS_0024_003C_003E8__locals21 = new CallbackScope55_0();
		bool flag = !NVmgCA509Qa(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = ilGgCzbeN35(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = mRgghWWKU9r.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		if (P_2)
		{
			LQBghqQiYUC.Remove(new Pet(P_0, P_1));
			if (valueOrDefault > 0)
			{
				LQBghqQiYUC[new Pet(P_0, valueOrDefault)] = Math.Max(a55ghXYyB5P, oHggh7P4cHb.Round) + 1;
			}
		}
		CS_0024_003C_003E8__locals21.a99E4Eco6rF = new Pet(P_0, valueOrDefault);
		lcoghCdiYh8.Remove(CS_0024_003C_003E8__locals21.a99E4Eco6rF);
		uMWghVYFHlO.Remove(CS_0024_003C_003E8__locals21.a99E4Eco6rF);
		JxMghaUDZgH.Remove(CS_0024_003C_003E8__locals21.a99E4Eco6rF);
		Xx5gh3QFRXo.Remove(CS_0024_003C_003E8__locals21.a99E4Eco6rF);
		(Pet, Pet)[] array = OCMghlJWbc7.Keys.Where<(Pet, Pet)>(((Pet Source, Pet Target) k) => k.Source == CS_0024_003C_003E8__locals21.a99E4Eco6rF).ToArray();
		foreach ((Pet, Pet) key in array)
		{
			OCMghlJWbc7.Remove(key);
		}
		array = OCMghlJWbc7.Keys.Where<(Pet, Pet)>(((Pet Source, Pet Target) k) => k.Target == CS_0024_003C_003E8__locals21.a99E4Eco6rF).ToArray();
		(Pet, Pet)[] array2 = array;
		foreach ((Pet, Pet) key2 in array2)
		{
			Dictionary<(Pet, Pet), Reduction> oCMghlJWbc = OCMghlJWbc7;
			Reduction reduction = OCMghlJWbc7[key2].ppvEdt0DYFV();
			reduction.vfNEd19tA6q(P_0: false);
			oCMghlJWbc[key2] = reduction;
		}
		if (KVhghnxEanx.TryGetValue(CS_0024_003C_003E8__locals21.a99E4Eco6rF, out CS_0024_003C_003E8__locals21.lAeE4uaghJ7))
		{
			Pet p_ = new Pet(Ol4gC1BEJFc(P_0), mRgghWWKU9r.GetValueOrDefault(Ol4gC1BEJFc(P_0)));
			IEnumerable<int> p_2 = CS_0024_003C_003E8__locals21.lAeE4uaghJ7.LwAEddpvnDY.SelectMany(delegate(int n)
			{
				CallbackScope55_1 CS_0024_003C_003E8__locals22 = new CallbackScope55_1();
				CS_0024_003C_003E8__locals22.EGnE46mQX3H = n;
				return from @on in Qu6ghgk0A3q(CS_0024_003C_003E8__locals21.lAeE4uaghJ7.ixxEdimlcDh)
					select @on ? CS_0024_003C_003E8__locals22.EGnE46mQX3H : 0;
			});
			spiritState = ilGgCzbeN35(CS_0024_003C_003E8__locals21.a99E4Eco6rF);
			if (spiritState != null && !spiritState.Died)
			{
				ResonanceCountRange valueOrDefault2 = h90ghIdeaE9.GetValueOrDefault(CS_0024_003C_003E8__locals21.a99E4Eco6rF);
				if (valueOrDefault2 == null || valueOrDefault2.bx9EdjZWyoS != 0)
				{
					P2Sgh66ihpL(p_, p_2, CS_0024_003C_003E8__locals21.a99E4Eco6rF);
				}
			}
			CS_0024_003C_003E8__locals21.lAeE4uaghJ7.WCZEdY3ZqGi = new HashSet<int> { 0 };
			CS_0024_003C_003E8__locals21.lAeE4uaghJ7.Sj1EdniCJkG = 0u;
			CS_0024_003C_003E8__locals21.lAeE4uaghJ7.RsBEd73whL8 = 1;
			if ((CS_0024_003C_003E8__locals21.lAeE4uaghJ7.RioEdF5D6kQ & 2) != 0)
			{
				CS_0024_003C_003E8__locals21.lAeE4uaghJ7.RioEdF5D6kQ = 3;
			}
		}
		mRgghWWKU9r[P_0] = P_1;
		Pet p_3 = new Pet(P_0, P_1);
		ResonanceCandidateState resonanceCandidateState = DA3ghEY895S(p_3);
		if (resonanceCandidateState != null)
		{
			resonanceCandidateState.RsBEd73whL8 = 2;
			resonanceCandidateState.WCZEdY3ZqGi = new HashSet<int> { 0 };
			resonanceCandidateState.nKkEdVjGfZ1 = 0;
		}
		if (P_2 && valueOrDefault != 0 && bXhgh9x95cS)
		{
			MPRghPH594k(p_3, P_3);
		}
	}

	private void MPRghPH594k(Pet P_0, bool P_1)
	{
		CallbackScope56_0 CS_0024_003C_003E8__locals12 = new CallbackScope56_0();
		CS_0024_003C_003E8__locals12.yIZE4xqMAdQ = P_1;
		CS_0024_003C_003E8__locals12.YloE4c14UBo = this;
		CS_0024_003C_003E8__locals12.EnYE4rxG4gS = P_0.jJpEdxkWoTF();
		SpiritState spiritState = ilGgCzbeN35(P_0);
		if (spiritState == null)
		{
			return;
		}
		bool flag = BloodRules.HasAwakenedTalent(spiritState, 57);
		if ((flag || EuXghydKISZ(spiritState, CS_0024_003C_003E8__locals12.EnYE4rxG4gS)) && (CS_0024_003C_003E8__locals12.PGkE4oOmrhi(spiritState)?.bx9EdjZWyoS ?? spiritState.Hp) > 0)
		{
			SpiritState[] source = (from spiritState3 in lXTgCfiBisg(CS_0024_003C_003E8__locals12.EnYE4rxG4gS)
				where spiritState3.Id != 0 && (CS_0024_003C_003E8__locals12.PGkE4oOmrhi(spiritState3)?.bx9EdjZWyoS ?? spiritState3.Hp) > 0
				select spiritState3).ToArray();
			int num = source.Count((SpiritState sp) => BloodRules.HasAwakenedTalent(sp, 57));
			int num2 = source.Count((SpiritState p_) => CS_0024_003C_003E8__locals12.YloE4c14UBo.EuXghydKISZ(p_, CS_0024_003C_003E8__locals12.EnYE4rxG4gS));
			int[] array = CS_0024_003C_003E8__locals12.PGkE4oOmrhi(spiritState)?.vJqEdZlbEfo ?? spiritState.Stages;
			int val = 1 + array.Take(7).Sum((int stage) => Math.Abs(stage)) + ((array[7] > 0) ? 1 : 0);
			int num3 = (flag ? Math.Min(num, val) : 0);
			int num4 = Math.Min(num + num2, val);
			uint num5 = Ol4gC1BEJFc(CS_0024_003C_003E8__locals12.EnYE4rxG4gS);
			Pet pet = new Pet(num5, mRgghWWKU9r.GetValueOrDefault(num5));
			SpiritState spiritState2 = ilGgCzbeN35(pet);
			if (spiritState2 != null && ((!CS_0024_003C_003E8__locals12.yIZE4xqMAdQ) ? spiritState2.Hp : (h90ghIdeaE9.GetValueOrDefault(pet)?.bx9EdjZWyoS ?? spiritState2.Hp)) > 0)
			{
				P2Sgh66ihpL(pet, Enumerable.Range(num3, num4 - num3 + 1), P_0);
			}
		}
	}

	private HashSet<int> dhRghGBKlbo(Pet P_0)
	{
		if (!JxMghaUDZgH.TryGetValue(P_0, out var value))
		{
			return new HashSet<int> { 0 };
		}
		return value;
	}

	private void P2Sgh66ihpL(Pet P_0, IEnumerable<int> P_1, Pet P_2)
	{
		CallbackScope58_0 CS_0024_003C_003E8__locals4 = new CallbackScope58_0();
		SpiritState spiritState = ilGgCzbeN35(P_0);
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals4.cP1E4LaCE9S = P_1.Distinct().ToArray();
		HashSet<int> hashSet = dhRghGBKlbo(P_0).SelectMany(delegate(int n)
		{
			CallbackScope58_1 CS_0024_003C_003E8__locals5 = new CallbackScope58_1();
			CS_0024_003C_003E8__locals5.i7fE4OPnTjf = n;
			return CS_0024_003C_003E8__locals4.cP1E4LaCE9S.Select((int add) => Math.Clamp(CS_0024_003C_003E8__locals5.i7fE4OPnTjf + add, 0, 8));
		}).ToHashSet();
		if (hashSet.Any((int n) => n > 0))
		{
			JxMghaUDZgH[P_0] = hashSet;
			if (!Xx5gh3QFRXo.TryGetValue(P_0, out var value))
			{
				HashSet<Pet> hashSet2 = (Xx5gh3QFRXo[P_0] = new HashSet<Pet>());
				value = hashSet2;
			}
			value.Add(P_2);
		}
	}

	private void Knvgho8r3VG(uint P_0)
	{
		CallbackScope59_0 CS_0024_003C_003E8__locals6 = new CallbackScope59_0();
		CS_0024_003C_003E8__locals6.yIQE4J46AJe = this;
		CS_0024_003C_003E8__locals6.zIpE4d7ZCoh = P_0;
		a55ghXYyB5P = CS_0024_003C_003E8__locals6.zIpE4d7ZCoh;
		sWLghR15kB4 = Math.Max(sWLghR15kB4, CS_0024_003C_003E8__locals6.zIpE4d7ZCoh);
		Pet[] array = LQBghqQiYUC.Keys.Where((Pet p) => CS_0024_003C_003E8__locals6.yIQE4J46AJe.LQBghqQiYUC[p] < CS_0024_003C_003E8__locals6.zIpE4d7ZCoh).ToArray();
		Pet[] array2 = array;
		foreach (Pet key in array2)
		{
			LQBghqQiYUC.Remove(key);
		}
		iPZghvBDt6B.Clear();
		XuqghB2nh8u.Clear();
		O9cghjC4PEJ.Clear();
		EmwghZvvbP9.Clear();
		HY9ghUwQqQs.Clear();
		Y0Tghm2gHaE.Clear();
		fJrghtkLMt8.Clear();
		F3sghw3onHa.Clear();
		lcoghCdiYh8.Clear();
		zf6ghhgfRYp.Clear();
		h90ghIdeaE9.Clear();
		(uint, List<SpiritState>)[] array3 = new(uint, List<SpiritState>)[2]
		{
			(oHggh7P4cHb.MyUin, oHggh7P4cHb.MySpirits),
			(oHggh7P4cHb.RivalUin, oHggh7P4cHb.RivalSpirits)
		};
		for (int num2 = 0; num2 < array3.Length; num2++)
		{
			(uint, List<SpiritState>) tuple = array3[num2];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				h90ghIdeaE9[new Pet(p_, (byte)item.Index)] = new ResonanceCountRange(item);
			}
		}
	}

	internal static bool GJbghMV18fA(AttackResInfo P_0)
	{
		if (P_0 != null && P_0.SkillId == 3496 && P_0.SkillType == 5 && !P_0.IsMiss && P_0.Weather == 0)
		{
			List<AttackAffect> attackAffects = P_0.AttackAffects;
			if (attackAffects != null && attackAffects.Count == 1)
			{
				AttackAffect attackAffect = P_0.AttackAffects[0];
				if (attackAffect != null && !attackAffect.IsPp && !attackAffect.HasAllHp)
				{
					HpVar hpVar = attackAffect.HpVar;
					if ((object)hpVar != null && hpVar.HitTimes == 0 && hpVar.HpV == 0 && attackAffect.Id == P_0.OffenseId && attackAffect.Index == P_0.OffenseIndex && attackAffect.ProVars.Pa < 0 && attackAffect.ProVars == new SpiritProps(attackAffect.ProVars.Pa, 0, 0, 0, 0, 0, 0, 0) && attackAffect.BuffVars.Count == 0)
					{
						return attackAffect.ImmunityVars.Count == 0;
					}
				}
			}
		}
		return false;
	}

	private static bool SihghS0Z4Tu(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			if (!GJbghMV18fA(P_0))
			{
				return P_0.AttackAffects.Any((AttackAffect af) => !af.IsPp || af.HpVar.HitTimes > 0);
			}
			return false;
		}
		return true;
	}

	private static bool M3ughxlldwB(AttackResInfo P_0, AttackResInfo P_1)
	{
		if (P_0.OffenseId == P_1.OffenseId && P_0.OffenseIndex == P_1.OffenseIndex && P_0.SkillType == P_1.SkillType)
		{
			return P_0.SkillId == P_1.SkillId;
		}
		return false;
	}

	internal IEnumerable<ContinuationEffectNotice> x19ghcnBNIW(uint P_0)
	{
		CallbackScope63_0 CS_0024_003C_003E8__locals4 = new CallbackScope63_0();
		CS_0024_003C_003E8__locals4.eYXE4efPjJI = P_0;
		CS_0024_003C_003E8__locals4.X04E4ip8uYB = this;
		return zf6ghhgfRYp.Where((ContinuationEffectNotice n) => n.Round == CS_0024_003C_003E8__locals4.eYXE4efPjJI && !CS_0024_003C_003E8__locals4.X04E4ip8uYB.EmwghZvvbP9.Contains((new Pet(n.OwnerUin, n.SourceIndex), 3496u)));
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null, Func<AttackResInfo, int, bool>? observedImplicit = null)
	{
		if (!bXhgh9x95cS && KVhghnxEanx.Count == 0 && !oHggh7P4cHb.MySpirits.Any(jrYghbvpTSD)
			&& !oHggh7P4cHb.RivalSpirits.Any(jrYghbvpTSD)
			&& !result.Blocks.Any(block => block.Value is AttackResInfo attack && attack.SkillId - 3494 <= 4))
			return;
		if (!TpXghN3WGKS)
			Begin();
		if (result.Round < a55ghXYyB5P || result.Round < oHggh7P4cHb.Round)
			return;
		if (zOfghQ5kaUw && result.Round == a55ghXYyB5P + 1)
		{
			foreach (ResonanceCandidateState state in KVhghnxEanx.Values)
			{
				if (state.UUaEdab8osQ != 0 && state.UUaEdab8osQ + 1 == a55ghXYyB5P && state.WCZEdY3ZqGi.Any(n => n > 0))
					state.UUaEdab8osQ = a55ghXYyB5P;
			}
		}
		if (result.Round != a55ghXYyB5P || h90ghIdeaE9.Count == 0)
			Knvgho8r3VG(result.Round);
		zOfghQ5kaUw = result.wi2gqyHa9Yj?.ghFgUQqgkFF() ?? false;
		HashSet<(uint, byte)>? incomingPets = bXhgh9x95cS
			? result.Blocks.Select(block => block.Value).OfType<AttackResInfo>()
				.Where(attack => attack.SkillType == 2 && attack.SkillId >= 1 && attack.SkillId <= 6)
				.Select(attack => (attack.OffenseId, (byte)attack.SkillId)).ToHashSet()
			: null;
		foreach (AttackResInfo attack in result.Blocks.Select(block => block.Value).OfType<AttackResInfo>())
		{
			if (NVmgCA509Qa(attack.OffenseId) && attack.SkillType >= 1 && attack.SkillType <= 4
				&& (attack.SkillType == 2 || !gP6ghuZJ9fe(attack.OffenseId, attack.OffenseIndex))
				&& !iPZghvBDt6B.TryAdd(attack.OffenseId, attack)
				&& M3ughxlldwB(iPZghvBDt6B[attack.OffenseId], attack)
				&& !SihghS0Z4Tu(iPZghvBDt6B[attack.OffenseId]) && SihghS0Z4Tu(attack))
				iPZghvBDt6B[attack.OffenseId] = attack;
		}
		int attackOrder = 0;
		foreach (FightBlock block in result.Blocks)
		{
			if (block.Value is BuffAffect buff)
			{
				KUjghOMafrL(buff);
				if (buff.Other != null)
					KUjghOMafrL(buff.Other);
				continue;
			}
			if (block.Value is AttackResInfo)
				attackOrder++;
			if (block.Value is not AttackResInfo attack || !NVmgCA509Qa(attack.OffenseId)
				|| !Y0Tghm2gHaE.Add(JsonSerializer.Serialize(attack)))
				continue;
			Pet actor = new Pet(attack.OffenseId, attack.OffenseIndex);
			bool primaryAction = iPZghvBDt6B.TryGetValue(attack.OffenseId, out AttackResInfo? primary) && M3ughxlldwB(primary, attack);
			bool inactiveActor = attack.SkillType != 2 && gP6ghuZJ9fe(attack.OffenseId, attack.OffenseIndex);
			if ((primaryAction || attack.SkillType == 2) && !inactiveActor
				&& HY9ghUwQqQs.Add((attack.OffenseId, attack.OffenseIndex, attack.SkillType, attack.SkillId)))
			{
				if (NVmgCA509Qa(attack.DefenseId) && !gP6ghuZJ9fe(attack.DefenseId, attack.DefenseIndex)
					&& (incomingPets == null || !incomingPets.Contains((attack.DefenseId, attack.DefenseIndex))))
					YiBghK2HQNp(attack.DefenseId, attack.DefenseIndex);
				if (attack.SkillType == 2)
				{
					if (attack.SkillId >= 1 && attack.SkillId <= 6)
						YiBghK2HQNp(attack.OffenseId, (byte)attack.SkillId, P_2: true);
				}
				else if (attack.SkillType >= 1 && attack.SkillType <= 4)
					YiBghK2HQNp(attack.OffenseId, attack.OffenseIndex);
			}
			if (inactiveActor)
				continue;
			bool targetHasNotActed = !O9cghjC4PEJ.Contains(Ol4gC1BEJFc(attack.OffenseId));
			bool actionObserved = primaryAction && (attack.SkillType != 1 || SihghS0Z4Tu(attack));
			bool actionSettled = primaryAction && !CombatModel.t4ggvr3bS3v(attack);
			bool waveObserved = attack.SkillId == 3496 && (attack.SkillType == 1 || attack.SkillType == 5)
				&& SihghS0Z4Tu(attack) && EmwghZvvbP9.Add((actor, 3496u));
			bool continuationObserved = waveObserved || (attack.SkillType == 5 && (attack.SkillId == 2436 || attack.SkillId == 3351)
				&& observedImplicit != null && observedImplicit(attack, attackOrder));
			if (actionSettled || continuationObserved)
			{
				foreach (var key in OCMghlJWbc7.Where(pair => pair.Value.Target == actor
					&& pair.Value.maNEd2UMmsJ() <= a55ghXYyB5P && !O9cghjC4PEJ.Contains(pair.Value.Source.jJpEdxkWoTF()))
					.Select(pair => pair.Key).ToArray())
				{
					Reduction reduction = OCMghlJWbc7[key].ppvEdt0DYFV();
					reduction.hYKEYbfgJXy(P_0: true);
					OCMghlJWbc7[key] = reduction;
				}
				O9cghjC4PEJ.Add(attack.OffenseId);
				foreach (var key in OCMghlJWbc7.Where(pair => pair.Value.Source == actor && pair.Value.maNEd2UMmsJ() <= a55ghXYyB5P)
					.Select(pair => pair.Key).ToArray())
				{
					Reduction reduction = OCMghlJWbc7[key];
					if (reduction.bRIEdAFtnxk() && reduction.maNEd2UMmsJ() == a55ghXYyB5P && attack.SkillType != 4)
					{
						ResonanceCountRange? source = h90ghIdeaE9.GetValueOrDefault(actor);
						if (source != null && source.bx9EdjZWyoS > 0)
						{
							ResonanceCountRange? target = h90ghIdeaE9.GetValueOrDefault(key.Item2);
							if (target != null && target.bx9EdjZWyoS > 0)
								zf6ghhgfRYp.Add(new ContinuationEffectNotice(a55ghXYyB5P, attackOrder, actor.jJpEdxkWoTF(), actor.f6PEd5qkyQt(), 3496u, reduction.sFFEdppiiT7()));
						}
					}
					OCMghlJWbc7.Remove(key);
				}
			}
			bool firstSkill = actionObserved && attack.SkillType == 1 && attack.SkillId != 0 && XuqghB2nh8u.Add(attack.OffenseId);
			ResonanceCandidateState? state = DA3ghEY895S(actor);
			if (state != null && ((firstSkill && SihghS0Z4Tu(attack)) | waveObserved))
			{
				if (attack.SkillId == 3497)
					state.ixxEdimlcDh = 2;
				byte actionMask = (byte)(firstSkill ? 2 : 1);
				byte waveMask = 1;
				if (waveObserved)
				{
					bool previousRound = state.UUaEdab8osQ + 1 == result.Round;
					bool attackRaised = firstSkill && attack.AttackAffects.Any(affect => affect.Id == actor.jJpEdxkWoTF()
						&& affect.Index == actor.f6PEd5qkyQt() && affect.ProVars.Pa > 0);
					bool repeatPossible = !attackRaised && previousRound && state.WCZEdY3ZqGi.Any(n => n > 0);
					bool freshPossible = firstSkill && (attackRaised || !previousRound || state.WCZEdY3ZqGi.Contains(0));
					if (!repeatPossible && freshPossible)
						state.nKkEdVjGfZ1 = 0;
					actionMask = (byte)(((repeatPossible || !firstSkill) ? 1 : 0) | (freshPossible ? 2 : 0));
					if (actionMask == 0)
						actionMask = 1;
					waveMask = (byte)((repeatPossible && freshPossible) ? 3 : ((!repeatPossible && firstSkill) ? 1 : 2));
				}
				UpdateResonanceFromAttack(actor, state, attack, actionMask, waveMask, waveObserved, targetHasNotActed, cat);
				trace?.Invoke($"crane round={result.Round} index={actor.f6PEd5qkyQt()} skill={attack.SkillId} resonance={string.Join('/', state.LwAEddpvnDY.Order())}");
			}
			if (primaryAction && attack.SkillType == 1 && (attack.SkillId == 3495 || attack.SkillId == 3497) && !attack.IsMiss)
			{
				ResonanceCandidateState? current = DA3ghEY895S(actor);
				if (current != null && current.ixxEdimlcDh == 2)
					M5Hgh5rpuHa(actor, attack);
			}
			if (bXhgh9x95cS && !attack.IsMiss)
				dChghLjT0WB(actor, attack, firstSkill);
			rYVghDN9Bo5(attack);
		}
		foreach (var key in OCMghlJWbc7.Keys.Where(pair => h90ghIdeaE9.GetValueOrDefault(pair.Item1)?.bx9EdjZWyoS == 0
			|| h90ghIdeaE9.GetValueOrDefault(pair.Item2)?.bx9EdjZWyoS == 0).ToArray())
			OCMghlJWbc7.Remove(key);
		o4pgh4t3euT();
	}

	private void UpdateResonanceFromAttack(Pet actor, ResonanceCandidateState state, AttackResInfo attack, byte actionMask, byte waveMask, bool waveObserved, bool targetHasNotActed, CombatCatalog? cat)
	{
		Pet target = new Pet(Ol4gC1BEJFc(actor.jJpEdxkWoTF()), mRgghWWKU9r.GetValueOrDefault(Ol4gC1BEJFc(actor.jJpEdxkWoTF())));
		CombatSkill? skill = cat?.Skill(attack.SkillId);
		byte damagingMask = skill == null ? (byte)3 : (byte)((skill.PowerValue > 0 && (uint)(skill.DamageType - 1) <= 1u) ? 2 : 1);
		if (attack.SkillId == 3494 || attack.SkillId == 3496 || attack.SkillId == 3498)
			damagingMask = 2;
		if (attack.SkillId == 3495 || attack.SkillId == 3497)
			damagingMask = 1;
		if (attack.SkillId == 3495 && actionMask == 2 && !attack.IsMiss)
		{
			P2Sgh66ihpL(target, state.LwAEddpvnDY.Select(n => 2 * Math.Clamp(n, 0, 4)), actor);
			state.LwAEddpvnDY = new HashSet<int> { 0 };
		}
		AttackAffect[] damageHits = attack.AttackAffects.Where(affect => affect.Id == target.jJpEdxkWoTF()
			&& affect.Index == target.f6PEd5qkyQt() && affect.HpVar.HitTimes > 0 && (affect.HpVar.HpV < 0 || attack.IsHurt)).ToArray();
		bool firstHitSkill = attack.SkillId == 3494 || attack.SkillId == 3496;
		AttackAffect[] nonHealingHits = attack.AttackAffects.Where(affect => affect.Id == target.jJpEdxkWoTF()
			&& affect.Index == target.f6PEd5qkyQt() && affect.HpVar.HitTimes > 0 && affect.HpVar.HpV <= 0).ToArray();
		AttackAffect[] selectedHits = firstHitSkill ? nonHealingHits.Take(1).ToArray()
			: (attack.SkillId == 3498 ? nonHealingHits.Skip(1).Take(1).ToArray() : damageHits);
		bool specialHitSelection = firstHitSkill || attack.SkillId == 3498;
		bool resistedDamage = !attack.IsMiss && selectedHits.Any(affect => affect.HpVar.HpV < 0 && (uint)(affect.RestrainType + 3) <= 1u);
		bool effectiveDamage = !attack.IsMiss && selectedHits.Any(affect => affect.HpVar.HpV < 0
			&& (specialHitSelection || (uint)(affect.RestrainType + 3) <= 1u || (uint)(affect.RestrainType - 1) <= 2u));
		bool blockedHit = specialHitSelection && selectedHits.Length != 0 && selectedHits[0].HpVar.HpV == 0;
		bool targetDefeatedBeforeSecondHit = attack.SkillId == 3498 && nonHealingHits.Length == 1 && nonHealingHits[0].HpVar.HpLeft == 0;
		byte damageMask = (byte)((attack.IsMiss || damagingMask == 1 || blockedHit || targetDefeatedBeforeSecondHit) ? 1 : (effectiveDamage ? 2 : 3));
		HashSet<int> gainedCounts = new HashSet<int> { 0 };
		foreach (AttackAffect affect in selectedHits.Where(affect => !attack.IsMiss && affect.HpVar.HpV < 0 && (uint)(affect.RestrainType + 3) <= 1u))
		{
			int[] possibleHits = affect.HpVar.HitTimes > 1 ? new[] { 1, (int)affect.HpVar.HitTimes } : new[] { 1 };
			gainedCounts = gainedCounts.SelectMany(count => possibleHits.Select(hits => Math.Min(4, count + hits))).ToHashSet();
		}
		if (!attack.IsMiss && damagingMask != 1 && selectedHits.Length == 0 && !targetDefeatedBeforeSecondHit)
			gainedCounts = Enumerable.Range(0, specialHitSelection ? 2 : 5).ToHashSet();
		int attackStage = h90ghIdeaE9.GetValueOrDefault(actor)?.T35EdWfcbR5() ?? 0;
		HashSet<int> attackStages = new HashSet<int> { Math.Max(0, attackStage) };
		if (specialHitSelection && selectedHits.Length != 0)
		{
			int stageAtHit = attackStage;
			foreach (AttackAffect affect in attack.AttackAffects.TakeWhile(affect => affect != selectedHits[0]))
			{
				if (affect.Id == actor.jJpEdxkWoTF() && affect.Index == actor.f6PEd5qkyQt())
					stageAtHit = Math.Clamp(stageAtHit + affect.ProVars.Pa, -6, 6);
			}
			attackStages = new HashSet<int> { Math.Max(0, stageAtHit) };
		}
		else
		{
			int change = attack.AttackAffects.Where(affect => affect.Id == actor.jJpEdxkWoTF() && affect.Index == actor.f6PEd5qkyQt()).Sum(affect => affect.ProVars.Pa);
			if (change != 0)
				attackStages.Add(Math.Max(0, Math.Clamp(attackStage + change, -6, 6)));
		}
		int[] oldCounts = state.LwAEddpvnDY.ToArray();
		int[] transferredCounts = dhRghGBKlbo(target).ToArray();
		HashSet<int> nextCounts = new HashSet<int>();
		HashSet<int> overflowPowers = new HashSet<int>();
		foreach (int oldCount in oldCounts)
		foreach (bool action in Qu6ghgk0A3q(actionMask))
		foreach (bool damaging in Qu6ghgk0A3q(damagingMask))
		foreach (bool floating in Qu6ghgk0A3q(state.ixxEdimlcDh))
		foreach (bool talent in Qu6ghgk0A3q(state.sKgEderiZUb))
		foreach (bool damage in Qu6ghgk0A3q(damageMask))
		foreach (int transferred in transferredCounts)
		foreach (int gained in gainedCounts)
		{
			int count = oldCount + ((action && damaging && floating) ? transferred : 0);
			overflowPowers.Add((action && damaging && floating) ? Math.Min(60, Math.Max(0, count - 4) * 15) : 0);
			int nextCount = Math.Min(4, count + (waveObserved ? 1 : 0) + ((damaging && talent) ? gained : 0));
			if (count >= 4 && action && damaging && talent && targetHasNotActed && damage)
			{
				foreach (int stageAtHit in attackStages)
					nextCounts.Add(Math.Min(4, Math.Max(1, 3 - stageAtHit) + (waveObserved ? 1 : 0)));
			}
			else
				nextCounts.Add(nextCount);
		}
		state.LwAEddpvnDY = nextCounts;
		if ((actionMask & 2) != 0 && (damagingMask & 2) != 0)
		{
			state.Op4Ed4wCO2q = overflowPowers;
			if ((state.ixxEdimlcDh & 2) != 0 && JxMghaUDZgH.ContainsKey(target))
			{
				if (actionMask != 2 || damagingMask != 2 || state.ixxEdimlcDh != 2)
					JxMghaUDZgH[target].Add(0);
				else
				{
					JxMghaUDZgH.Remove(target);
					Xx5gh3QFRXo.Remove(target);
				}
			}
			state.RioEdF5D6kQ = (byte)((actionMask == 2 && damagingMask == 2) ? 1 : (state.RioEdF5D6kQ | 1));
		}
		if (attack.SkillId == 3494 && (actionMask & 2) != 0 && resistedDamage)
			state.RioEdF5D6kQ = (byte)(actionMask == 2 ? 2 : 3);
		else if (attack.SkillId == 3494 && (actionMask & 2) != 0 && damageMask == 3)
			state.RioEdF5D6kQ = 3;
		if ((actionMask & 2) != 0 && (state.RsBEd73whL8 & 2) != 0)
		{
			if ((state.sKgEderiZUb & 2) != 0)
			{
				state.Sj1EdniCJkG = a55ghXYyB5P;
				state.IgKEd3QaVH8 = actionMask == 2 && state.RsBEd73whL8 == 2 && state.sKgEderiZUb == 2;
			}
			state.RsBEd73whL8 = (byte)(actionMask == 2 ? 1 : 3);
		}
		if (!waveObserved)
			return;
		if (targetHasNotActed && !attack.IsMiss && mRgghWWKU9r.GetValueOrDefault(actor.jJpEdxkWoTF()) == actor.f6PEd5qkyQt())
		{
			SpiritState? targetState = ilGgCzbeN35(target);
			if (targetState != null && targetState.Id != 0)
				OCMghlJWbc7[(actor, target)] = new Reduction(actor, target, a55ghXYyB5P + 1, state.nKkEdVjGfZ1 + 1, P_4: true);
		}
		HashSet<int> remainingRounds = new HashSet<int>();
		if ((actionMask & 1) != 0)
		{
			foreach (int remaining in state.WCZEdY3ZqGi)
				remainingRounds.Add(Math.Max(0, remaining - 1));
		}
		if ((actionMask & 2) != 0)
		{
			if (F3sghw3onHa.Contains(actor))
				remainingRounds.Add(1);
			else if (XsBgh2yBY37 && h90ghIdeaE9.TryGetValue(actor, out ResonanceCountRange? before))
			{
				int[] speedChanges = attack.AttackAffects.Where(affect => affect.Id == actor.jJpEdxkWoTF() && affect.Index == actor.f6PEd5qkyQt())
					.Select(affect => (int)affect.ProVars.Ve).Where(change => change != 0).ToArray();
				if ((speedChanges.Length == 2 && speedChanges[0] == 1 && speedChanges[1] <= -2)
					|| (before.HbUEdvxr961() > 0 && speedChanges.Any(change => change < 0) && speedChanges.Sum() == -before.HbUEdvxr961()))
					remainingRounds.Add(2);
				else if ((speedChanges.Length != 0 && speedChanges.All(change => change > 0) && before.HbUEdvxr961() + speedChanges.Sum() < 2)
					|| ((attack.MyIntensify & 0x10) != 0 && before.HbUEdvxr961() < 2 && speedChanges.Length == 0))
					remainingRounds.Add(1);
				else
				{
					remainingRounds.Add(1);
					remainingRounds.Add(2);
				}
			}
			else
			{
				remainingRounds.Add(1);
				remainingRounds.Add(2);
			}
		}
		if (remainingRounds.Count == 0)
			remainingRounds.Add(0);
		state.WCZEdY3ZqGi = remainingRounds;
		state.UUaEdab8osQ = a55ghXYyB5P;
		state.nKkEdVjGfZ1++;
	}

	private void M5Hgh5rpuHa(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope66_0 CS_0024_003C_003E8__locals6 = new CallbackScope66_0();
		CS_0024_003C_003E8__locals6.LVsE4kQPbZK = P_0;
		if (!lcoghCdiYh8.TryGetValue(CS_0024_003C_003E8__locals6.LVsE4kQPbZK, out var value))
		{
			List<HpVar> list = (lcoghCdiYh8[CS_0024_003C_003E8__locals6.LVsE4kQPbZK] = new List<HpVar>());
			value = list;
		}
		foreach (AttackAffect item in P_1.AttackAffects.Where((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals6.LVsE4kQPbZK.jJpEdxkWoTF() && af.Index == CS_0024_003C_003E8__locals6.LVsE4kQPbZK.f6PEd5qkyQt() && !af.IsPp && af.HpVar.HitTimes > 0 && af.HpVar.HpV > 0))
		{
			if (!value.Contains(item.HpVar))
			{
				value.Add(item.HpVar);
			}
		}
		bool flag = value.Count != 2 || value[0].HpV <= 8;
		if (!flag)
		{
			short hpV = value[1].HpV;
			bool flag2 = ((hpV < 1 || hpV > 8) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			Ivkgh8P3Shq(CS_0024_003C_003E8__locals6.LVsE4kQPbZK, new Pet(P_1.DefenseId, P_1.DefenseIndex), value[1].HpV);
		}
	}

	private void dChghLjT0WB(Pet P_0, AttackResInfo P_1, bool P_2)
	{
		CallbackScope67_0 CS_0024_003C_003E8__locals24 = new CallbackScope67_0();
		CS_0024_003C_003E8__locals24.ANXE4AZ1etc = P_0;
		uint skillId = P_1.SkillId;
		if ((skillId - 3249 > 1 && skillId - 3711 > 3) || 1 == 0)
		{
			return;
		}
		CS_0024_003C_003E8__locals24.mywE41ISWKO = new Pet(P_1.DefenseId, P_1.DefenseIndex);
		if (CS_0024_003C_003E8__locals24.mywE41ISWKO.jJpEdxkWoTF() != Ol4gC1BEJFc(CS_0024_003C_003E8__locals24.ANXE4AZ1etc.jJpEdxkWoTF()) || mRgghWWKU9r.GetValueOrDefault(CS_0024_003C_003E8__locals24.mywE41ISWKO.jJpEdxkWoTF()) != CS_0024_003C_003E8__locals24.mywE41ISWKO.f6PEd5qkyQt())
		{
			return;
		}
		int num = P_1.AttackAffects.FindLastIndex(delegate(AttackAffect af)
		{
			if (af.Id == CS_0024_003C_003E8__locals24.ANXE4AZ1etc.jJpEdxkWoTF() && af.Index == CS_0024_003C_003E8__locals24.ANXE4AZ1etc.f6PEd5qkyQt() && !af.IsPp)
			{
				HpVar hpVar2 = af.HpVar;
				if ((object)hpVar2 != null && hpVar2.HitTimes == 1)
				{
					return hpVar2.HpV > 0;
				}
				return false;
			}
			return false;
		});
		bool flag = P_2;
		if (flag)
		{
			skillId = P_1.SkillId;
			bool flag2 = ((skillId - 3249 <= 1 || skillId - 3712 <= 1) ? true : false);
			flag = flag2;
		}
		bool flag3 = flag && num >= 0 && P_1.AttackAffects[num].HpVar.HpV <= 8 && P_1.AttackAffects.Any(delegate(AttackAffect af)
		{
			if (af.Id == CS_0024_003C_003E8__locals24.mywE41ISWKO.jJpEdxkWoTF() && af.Index == CS_0024_003C_003E8__locals24.mywE41ISWKO.f6PEd5qkyQt())
			{
				HpVar hpVar2 = af.HpVar;
				if ((object)hpVar2 != null && hpVar2.HitTimes > 0)
				{
					return hpVar2.HpV <= 0;
				}
				return false;
			}
			return false;
		});
		if (!flag3)
		{
			flag = P_2;
			if (flag)
			{
				skillId = P_1.SkillId;
				bool flag4 = ((skillId == 3249 || skillId == 3712) ? true : false);
				flag = flag4;
			}
			if (flag && P_1.AttackAffects.Any(delegate(AttackAffect af)
			{
				if (af.Id == CS_0024_003C_003E8__locals24.mywE41ISWKO.jJpEdxkWoTF() && af.Index == CS_0024_003C_003E8__locals24.mywE41ISWKO.f6PEd5qkyQt())
				{
					HpVar hpVar2 = af.HpVar;
					if ((object)hpVar2 != null && hpVar2.HitTimes > 0)
					{
						return hpVar2.HpV <= 0;
					}
					return false;
				}
				return false;
			}))
			{
				P2Sgh66ihpL(CS_0024_003C_003E8__locals24.mywE41ISWKO, new int[1] { 1 }, CS_0024_003C_003E8__locals24.ANXE4AZ1etc);
			}
		}
		else
		{
			Ivkgh8P3Shq(CS_0024_003C_003E8__locals24.ANXE4AZ1etc, CS_0024_003C_003E8__locals24.mywE41ISWKO, P_1.AttackAffects[num].HpVar.HpV);
		}
		if (P_2 && P_1.SkillId == 3711 && num >= 0 && (P_1.MyImbuff & 0x8000) != 0)
		{
			uMWghVYFHlO[CS_0024_003C_003E8__locals24.ANXE4AZ1etc] = a55ghXYyB5P + 4;
		}
		skillId = P_1.SkillId;
		if ((skillId - 3711 > 1 && skillId != 3714 && 0 == 0) || !uMWghVYFHlO.TryGetValue(CS_0024_003C_003E8__locals24.ANXE4AZ1etc, out var value) || value < a55ghXYyB5P || mRgghWWKU9r.GetValueOrDefault(CS_0024_003C_003E8__locals24.ANXE4AZ1etc.jJpEdxkWoTF()) != CS_0024_003C_003E8__locals24.ANXE4AZ1etc.f6PEd5qkyQt() || (P_1.MyImbuff & 0x8000) == 0)
		{
			return;
		}
		AttackAffect attackAffect = P_1.AttackAffects.Skip(flag3 ? (num + 1) : 0).LastOrDefault(delegate(AttackAffect af)
		{
			if (af.Id == CS_0024_003C_003E8__locals24.mywE41ISWKO.jJpEdxkWoTF() && af.Index == CS_0024_003C_003E8__locals24.mywE41ISWKO.f6PEd5qkyQt())
			{
				HpVar hpVar2 = af.HpVar;
				if ((object)hpVar2 != null && hpVar2.HitTimes > 0)
				{
					return hpVar2.HpV <= 0;
				}
				return false;
			}
			return false;
		});
		if (attackAffect != null)
		{
			sbyte restrainType = attackAffect.RestrainType;
			if ((uint)(restrainType - 2) <= 1u)
			{
				HpVar hpVar = attackAffect.HpVar;
				if ((object)hpVar != null && hpVar.HpV < 0)
				{
					flag = true;
					goto IL_03a0;
				}
			}
		}
		flag = false;
		goto IL_03a0;
		IL_03a0:
		if (flag)
		{
			P2Sgh66ihpL(CS_0024_003C_003E8__locals24.mywE41ISWKO, new int[1] { 1 }, CS_0024_003C_003E8__locals24.ANXE4AZ1etc);
		}
	}

	private void Ivkgh8P3Shq(Pet P_0, Pet P_1, int P_2)
	{
		if (P_1.jJpEdxkWoTF() == Ol4gC1BEJFc(P_0.jJpEdxkWoTF()) && mRgghWWKU9r.GetValueOrDefault(P_1.jJpEdxkWoTF()) == P_1.f6PEd5qkyQt())
		{
			JxMghaUDZgH[P_1] = new HashSet<int> { P_2 };
			if (!Xx5gh3QFRXo.TryGetValue(P_1, out var value))
			{
				HashSet<Pet> hashSet = (Xx5gh3QFRXo[P_1] = new HashSet<Pet>());
				value = hashSet;
			}
			value.Add(P_0);
		}
	}

	private void KUjghOMafrL(BuffAffect P_0)
	{
		if (fJrghtkLMt8.Add(JsonSerializer.Serialize(new
		{
			Kind = "buff",
			Id = P_0.Id,
			Index = P_0.Index,
			HpVar = P_0.HpVar,
			ProVars = P_0.ProVars
		})))
		{
			HN2ghJTk4iG(new Pet(P_0.Id, P_0.Index), P_0.HpVar, P_0.ProVars);
		}
	}

	private void rYVghDN9Bo5(AttackResInfo P_0)
	{
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (!fJrghtkLMt8.Add(JsonSerializer.Serialize(new
			{
				P_0.OffenseId, P_0.OffenseIndex, P_0.SkillId, P_0.SkillType, attackAffect.Id, attackAffect.Index, attackAffect.IsPp, attackAffect.HpVar, attackAffect.ProVars, attackAffect.HasAllHp,
				attackAffect.AllSpiritsHp
			})))
			{
				continue;
			}
			HN2ghJTk4iG(new Pet(attackAffect.Id, attackAffect.Index), attackAffect.HpVar, attackAffect.ProVars, attackAffect.IsPp);
			if (!attackAffect.HasAllHp)
			{
				continue;
			}
			for (int i = 0; i < attackAffect.AllSpiritsHp.Count && i < 6; i++)
			{
				Pet pet = new Pet(attackAffect.Id, (byte)(i + 1));
				if (h90ghIdeaE9.TryGetValue(pet, out var value))
				{
					if (attackAffect.AllSpiritsHp[i] < value.bx9EdjZWyoS)
					{
						F3sghw3onHa.Add(pet);
					}
					value.bx9EdjZWyoS = attackAffect.AllSpiritsHp[i];
				}
			}
		}
	}

	private void HN2ghJTk4iG(Pet P_0, HpVar P_1, SpiritProps P_2, bool P_3 = false)
	{
		if (!h90ghIdeaE9.TryGetValue(P_0, out var value))
		{
			return;
		}
		if (P_1.HitTimes > 0 || (!P_3 && P_1.HpV != 0))
		{
			if (P_1.HpV < 0 || P_1.HpLeft < value.bx9EdjZWyoS)
			{
				F3sghw3onHa.Add(P_0);
			}
			value.bx9EdjZWyoS = P_1.HpLeft;
		}
		value.pUEEdISR8aN(P_2);
	}

	public bool BeginDecision(uint round)
	{
		CallbackScope72_0 CS_0024_003C_003E8__locals7 = new CallbackScope72_0();
		CS_0024_003C_003E8__locals7.z7yE4zEkT7X = this;
		CS_0024_003C_003E8__locals7.TVOEeb8EIKv = round;
		if (CS_0024_003C_003E8__locals7.TVOEeb8EIKv <= sWLghR15kB4)
		{
			return false;
		}
		sWLghR15kB4 = CS_0024_003C_003E8__locals7.TVOEeb8EIKv;
		bool flag = OCMghlJWbc7.Count > 0;
		(Pet, Pet)[] array = OCMghlJWbc7.Keys.Where<(Pet, Pet)>(((Pet Source, Pet Target) k) => CS_0024_003C_003E8__locals7.z7yE4zEkT7X.OCMghlJWbc7[k].maNEd2UMmsJ() < CS_0024_003C_003E8__locals7.TVOEeb8EIKv).ToArray();
		foreach ((Pet, Pet) key in array)
		{
			OCMghlJWbc7.Remove(key);
			flag = true;
		}
		foreach (ResonanceCandidateState value in KVhghnxEanx.Values)
		{
			if (value.Sj1EdniCJkG != 0 && value.Sj1EdniCJkG < CS_0024_003C_003E8__locals7.TVOEeb8EIKv)
			{
				value.Sj1EdniCJkG = 0u;
				flag = true;
			}
		}
		if (flag)
		{
			o4pgh4t3euT();
		}
		return flag;
	}

	private static string QlkghddOcfr(IEnumerable<int> P_0)
	{
		int[] array = P_0.Distinct().Order().ToArray();
		if (array.Length != 1)
		{
			return string.Join("/", array) + "（候选）";
		}
		return array[0].ToString();
	}

	private void c7sghYCAPAc()
	{
		foreach (SpiritState item in oHggh7P4cHb.MySpirits.Concat(oHggh7P4cHb.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("crane/", StringComparison.Ordinal)).ToArray();
			string[] array2 = array;
			foreach (string key in array2)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
	}

	public void RefreshDisplay()
	{
		o4pgh4t3euT();
	}

	private void o4pgh4t3euT()
	{
		c7sghYCAPAc();
		Pet key;
		foreach (KeyValuePair<Pet, ResonanceCandidateState> item in KVhghnxEanx)
		{
			item.Deconstruct(out key, out var value);
			Pet p_ = key;
			ResonanceCandidateState resonanceCandidateState = value;
			SpiritState spiritState = ilGgCzbeN35(p_);
			if (spiritState == null)
			{
				continue;
			}
			string text = "共鸣之势：" + QlkghddOcfr(resonanceCandidateState.LwAEddpvnDY) + " / 4（全局保留，按已观察动作推断）";
			text += ((resonanceCandidateState.sKgEderiZUb == 2) ? "\n鹤鸣九皋：已确认觉醒" : ((resonanceCandidateState.sKgEderiZUb == 1) ? "\n本局不是已觉醒鹤鸣九皋；不套用98血脉消耗/增层。" : "\n血脉未公开：保留鹤鸣九皋/其他血脉候选。"));
			text = text + "\n浮影撷秀携带被动：" + ((resonanceCandidateState.ixxEdimlcDh == 2) ? "已确认" : ((resonanceCandidateState.ixxEdimlcDh == 1) ? "未携带" : "待确认"));
			if ((resonanceCandidateState.ixxEdimlcDh & 2) != 0)
			{
				text += "\n浮影：每层共鸣使回复效果+5%；速度有正强化时先手+1。\n主动威力后将对手狩猎转为共鸣，溢出每层+15点本次威力，上限60点。";
			}
			text = text + "\n本次登场首次技能：" + ((resonanceCandidateState.RsBEd73whL8 == 2) ? "尚未使用" : ((resonanceCandidateState.RsBEd73whL8 == 1) ? "已使用" : "待确认"));
			if (resonanceCandidateState.Sj1EdniCJkG != 0)
			{
				text = text + "\n首次技能保护：本回合" + (resonanceCandidateState.IgKEd3QaVH8 ? "" : "可能生效") + "；转移异常、对手后手任意伤害-50%，首技为威力时视对手物防为-1级。";
			}
			text = text + "\n扬灵下次威力技能克制伤害+25%：" + ((resonanceCandidateState.RioEdF5D6kQ == 2) ? "已准备" : ((resonanceCandidateState.RioEdF5D6kQ == 1) ? "无" : "待确认"));
			if (resonanceCandidateState.UUaEdab8osQ != 0)
			{
				text += $"\n连续平波：已观察第{resonanceCandidateState.nKkEdVjGfZ1}段，后续{QlkghddOcfr(resonanceCandidateState.WCZEdY3ZqGi)}回合；续段不直接当成新的主动使用。";
			}
			if (resonanceCandidateState.Op4Ed4wCO2q.Any((int n) => n > 0))
			{
				text = text + "\n最近主动威力技能溢出加成：+" + QlkghddOcfr(resonanceCandidateState.Op4Ed4wCO2q) + "点威力（非百分比）。";
			}
			if ((resonanceCandidateState.sKgEderiZUb & 2) != 0)
			{
				text = text + "\n" + ((resonanceCandidateState.sKgEderiZUb == 2) ? "鹤鸣九皋专属：" : "若已觉醒鹤鸣九皋：") + "回收狩猎后满4层且先手主动造成威力伤害，本次物攻视为原等级+1且最多3级；随后共鸣置为max(1,3-自身物攻正强化等级)。";
			}
			string text2 = "共鸣 " + string.Join('/', resonanceCandidateState.LwAEddpvnDY.Order()) + "/4";
			if (!spiritState.Died && mRgghWWKU9r.GetValueOrDefault(p_.jJpEdxkWoTF()) == p_.f6PEd5qkyQt())
			{
				GuardState valueOrDefault = spiritState.GuardEffects.GetValueOrDefault(3497u);
				if (valueOrDefault != null && valueOrDefault.Active)
				{
					int num = spiritState.Stages.Count((int n) => n > 0);
					int num2 = 25 + 5 * num;
					string value2 = ControlGuard.DurationLabel(valueOrDefault);
					if (spiritState.MaxHp > 0)
					{
						int value3 = Math.Max(150, spiritState.MaxHp * num2 / 100);
						text += $"\n浮影保护：剩{value2}回合；每次任意伤害上限{value3}点。";
						text2 += $" · 限伤：{value3}";
					}
				}
			}
			spiritState.TalentDisplayMarks["crane/self"] = new TalentDisplayMark("crane_resonance", text, null, HoverOnly: true, text2);
		}
		foreach (KeyValuePair<Pet, HashSet<int>> item2 in JxMghaUDZgH.Where((KeyValuePair<Pet, HashSet<int>> p) => !p.Value.Contains(0)))
		{
			item2.Deconstruct(out key, out var value4);
			Pet p_2 = key;
			HashSet<int> hashSet = value4;
			SpiritState spiritState2 = ilGgCzbeN35(p_2);
			if (spiritState2 != null)
			{
				string text3 = ((hashSet.Count == 1) ? hashSet.Single().ToString() : null);
				spiritState2.TalentDisplayMarks["crane/hunt"] = new TalentDisplayMark("crane_hunt", ((text3 == null) ? "狩猎印记" : ("狩猎印记：" + text3 + " / 8")) + "\n受术宠物换下时清除。", text3, HoverOnly: false, (text3 == null) ? "狩猎" : ("狩猎" + text3 + "/8"));
			}
		}
		foreach (Reduction item3 in OCMghlJWbc7.Values.Where((Reduction P_0) => P_0.maNEd2UMmsJ() >= Math.Max(a55ghXYyB5P, sWLghR15kB4)))
		{
			SpiritState spiritState3 = ilGgCzbeN35(item3.Target);
			if (spiritState3 != null)
			{
				int num3 = Math.Max(1, (int)(item3.maNEd2UMmsJ() - Math.Max(a55ghXYyB5P, sWLghR15kB4)));
				spiritState3.TalentDisplayMarks[$"crane/healing/{item3.Source.jJpEdxkWoTF()}/{item3.Source.f6PEd5qkyQt()}"] = new TalentDisplayMark("healing_down", "精力回复量降低50点（琴澜鸣鹤·平波鹤唳）\n先手当场生效，1回合；下回合施放方行动后解除，之前对方先手回血仍受影响；施放方换下立即失效。" + (item3.bRIEdAFtnxk() ? "" : "\n目标换下后存续未确认。"), item3.bRIEdAFtnxk() ? num3.ToString() : "?", HoverOnly: false, "回复-50点·" + (item3.bRIEdAFtnxk() ? num3.ToString() : "?") + "回合")
				{
					FlatHealingReduction = true,
					HealingSourceUin = item3.Source.jJpEdxkWoTF(),
					HealingSourceIndex = item3.Source.f6PEd5qkyQt(),
					HealingExpiresAfterSourceAction = item3.maNEd2UMmsJ(),
					HealingPreviewHidden = item3.EYuEdzKvKmN(),
					HealingPreviewName = "平波鹤唳",
					HealingPreviewCount = (KVhghnxEanx.TryGetValue(item3.Source, out var value5) ? QlkghddOcfr(value5.WCZEdY3ZqGi.Select((int n) => n + 1)) : "?")
				};
			}
		}
	}

	[CompilerGenerated]
	private bool QP9ghejXXsF(SpiritState P_0)
	{
		if (!BloodRules.HasAwakenedTalent(P_0, 57))
		{
			return EuXghydKISZ(P_0, oHggh7P4cHb.RivalUin);
		}
		return true;
	}

	[CompilerGenerated]
	private bool HCLghi72vNf((Pet, Pet) P_0)
	{
		ResonanceCountRange valueOrDefault = h90ghIdeaE9.GetValueOrDefault(P_0.Item1);
		if (valueOrDefault == null || valueOrDefault.bx9EdjZWyoS != 0)
		{
			ResonanceCountRange valueOrDefault2 = h90ghIdeaE9.GetValueOrDefault(P_0.Item2);
			if (valueOrDefault2 == null)
			{
				return false;
			}
			return valueOrDefault2.bx9EdjZWyoS == 0;
		}
		return true;
	}

	[CompilerGenerated]
	private bool uepghFhj33G(Reduction P_0)
	{
		return P_0.maNEd2UMmsJ() >= Math.Max(a55ghXYyB5P, sWLghR15kB4);
	}

	static CraneResonanceMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
