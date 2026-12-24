using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed partial class CombatModel
{
	private struct ActionHead : IEquatable<ActionHead>
	{
		[CompilerGenerated]
		private uint F6fEPJmoNyy;

		[CompilerGenerated]
		private byte ACREPd5ODEs;

		[CompilerGenerated]
		private readonly byte gawEPY2urN6;

		[CompilerGenerated]
		private uint penEP4sZ5nY;

		[CompilerGenerated]
		private uint Lm1EPen1fmk;

		[CompilerGenerated]
		private readonly byte OMZEPiJaFb2;

		public byte Type
		{
			[CompilerGenerated]
			get
			{
				return gawEPY2urN6;
			}
			[CompilerGenerated]
			init
			{
				gawEPY2urN6 = value;
			}
		}

		public byte Target
		{
			[CompilerGenerated]
			get
			{
				return OMZEPiJaFb2;
			}
			[CompilerGenerated]
			init
			{
				OMZEPiJaFb2 = value;
			}
		}

		public ActionHead(uint P_0, byte P_1, byte P_2, uint P_3, uint P_4, byte P_5)
		{
			F6fEPJmoNyy = P_0;
			ACREPd5ODEs = P_1;
			gawEPY2urN6 = P_2;
			penEP4sZ5nY = P_3;
			Lm1EPen1fmk = P_4;
			OMZEPiJaFb2 = P_5;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint mUDEPuN4NH4()
		{
			return F6fEPJmoNyy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void m5eEPKdjvoI(uint P_0)
		{
			F6fEPJmoNyy = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte M24EPG56gQl()
		{
			return ACREPd5ODEs;
		}

		[SpecialName]
		[CompilerGenerated]
		public void um8EP6x70dF(byte P_0)
		{
			ACREPd5ODEs = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint bTREPxFdKrh()
		{
			return penEP4sZ5nY;
		}

		[SpecialName]
		[CompilerGenerated]
		public void C5TEPc74527(uint P_0)
		{
			penEP4sZ5nY = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint bNpEP5DPM2P()
		{
			return Lm1EPen1fmk;
		}

		[SpecialName]
		[CompilerGenerated]
		public void COZEPLFxQHi(uint P_0)
		{
			Lm1EPen1fmk = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ActionHead");
			stringBuilder.Append(" { ");
			if (bfmEP0KGac0(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool bfmEP0KGac0(StringBuilder P_0)
		{
			P_0.Append("Offense = ");
			P_0.Append(mUDEPuN4NH4().ToString());
			P_0.Append(", Index = ");
			P_0.Append(M24EPG56gQl().ToString());
			P_0.Append(", Type = ");
			P_0.Append(Type.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(bTREPxFdKrh().ToString());
			P_0.Append(", Defense = ");
			P_0.Append(bNpEP5DPM2P().ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(ActionHead P_0, ActionHead P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(ActionHead P_0, ActionHead P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return ((((EqualityComparer<uint>.Default.GetHashCode(F6fEPJmoNyy) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(ACREPd5ODEs)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(gawEPY2urN6)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(penEP4sZ5nY)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(Lm1EPen1fmk)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(OMZEPiJaFb2);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is ActionHead)
			{
				return Equals((ActionHead)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(ActionHead P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(F6fEPJmoNyy, P_0.F6fEPJmoNyy) && EqualityComparer<byte>.Default.Equals(ACREPd5ODEs, P_0.ACREPd5ODEs) && EqualityComparer<byte>.Default.Equals(gawEPY2urN6, P_0.gawEPY2urN6) && EqualityComparer<uint>.Default.Equals(penEP4sZ5nY, P_0.penEP4sZ5nY) && EqualityComparer<uint>.Default.Equals(Lm1EPen1fmk, P_0.Lm1EPen1fmk))
			{
				return EqualityComparer<byte>.Default.Equals(OMZEPiJaFb2, P_0.OMZEPiJaFb2);
			}
			return false;
		}

		[CompilerGenerated]
		public void oRREPEonSy2(out uint P_0, out byte P_1, out byte P_2, out uint P_3, out uint P_4, out byte P_5)
		{
			P_0 = mUDEPuN4NH4();
			P_1 = M24EPG56gQl();
			P_2 = Type;
			P_3 = bTREPxFdKrh();
			P_4 = bNpEP5DPM2P();
			P_5 = Target;
		}

		static ActionHead()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class CharmPresence : IEquatable<CharmPresence>
	{
		[CompilerGenerated]
		private int TpEEPwM6fij;

		[CompilerGenerated]
		private Type K2DEPVvOwZY
		{
			[CompilerGenerated]
			get
			{
				return typeof(CharmPresence);
			}
		}

		public int Target { get; init; }

		[CompilerGenerated]
		private uint cfVEPhMwbiD;

		[CompilerGenerated]
		private bool QrXEPXeLxPx;

		public CharmPresence(int P_0, int P_1, uint P_2, bool P_3 = false)
		{
			TpEEPwM6fij = P_0;
			this.Target = P_1;
			cfVEPhMwbiD = P_2;
			QrXEPXeLxPx = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public int Nf2EPl35sHf()
		{
			return TpEEPwM6fij;
		}

		[SpecialName]
		[CompilerGenerated]
		public void yeIEPIWSPvI(int P_0)
		{
			TpEEPwM6fij = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint K0jEPBGx3D6()
		{
			return cfVEPhMwbiD;
		}

		[SpecialName]
		[CompilerGenerated]
		public void eNWEPjWUiaJ(uint P_0)
		{
			cfVEPhMwbiD = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool ACCEPUOI1JL()
		{
			return QrXEPXeLxPx;
		}

		[SpecialName]
		[CompilerGenerated]
		public void XSwEPmQhnNa(bool P_0)
		{
			QrXEPXeLxPx = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("CharmPresence");
			stringBuilder.Append(" { ");
			if (a6IEP7RPKNw(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool a6IEP7RPKNw(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Caster = ");
			P_0.Append(Nf2EPl35sHf().ToString());
			P_0.Append(", Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", EntryRound = ");
			P_0.Append(K0jEPBGx3D6().ToString());
			P_0.Append(", Applied = ");
			P_0.Append(ACCEPUOI1JL().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(CharmPresence? P_0, CharmPresence? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(CharmPresence? P_0, CharmPresence? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(K2DEPVvOwZY) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(TpEEPwM6fij)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(cfVEPhMwbiD)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(QrXEPXeLxPx);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as CharmPresence);
		}

		[CompilerGenerated]
		public bool Equals(CharmPresence? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && K2DEPVvOwZY == P_0.K2DEPVvOwZY && EqualityComparer<int>.Default.Equals(TpEEPwM6fij, P_0.TpEEPwM6fij) && EqualityComparer<int>.Default.Equals(this.Target, P_0.Target) && EqualityComparer<uint>.Default.Equals(cfVEPhMwbiD, P_0.cfVEPhMwbiD))
				{
					return EqualityComparer<bool>.Default.Equals(QrXEPXeLxPx, P_0.QrXEPXeLxPx);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public CharmPresence BDyEPnGAwRQ()
		{
			return new CharmPresence(this);
		}

		[CompilerGenerated]
		private CharmPresence(CharmPresence P_0)
		{
			TpEEPwM6fij = P_0.TpEEPwM6fij;
			this.Target = P_0.Target;
			cfVEPhMwbiD = P_0.cfVEPhMwbiD;
			QrXEPXeLxPx = P_0.QrXEPXeLxPx;
		}

		[CompilerGenerated]
		public void UVIEPaVy82o(out int P_0, out int P_1, out uint P_2, out bool P_3)
		{
			P_0 = Nf2EPl35sHf();
			P_1 = Target;
			P_2 = K0jEPBGx3D6();
			P_3 = ACCEPUOI1JL();
		}

		static CharmPresence()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class ActiveCombatPairSnapshot
	{
		[CompilerGenerated]
		private readonly SpiritState YJoEPTrEnN5;

		[CompilerGenerated]
		private readonly SpiritState MubEPAhsCRG;

		private readonly int[] iSsEP1DXBMX;

		private int pcbEPfoPbdk;

		private int DLIEPzk6yen;

		public ActiveCombatPairSnapshot(SpiritState P_0, SpiritState P_1)
		{
			YJoEPTrEnN5 = P_0;
			MubEPAhsCRG = P_1;
			iSsEP1DXBMX = P_0.Stages.Select((int n) => Math.Max(n, 0)).ToArray();
		}

		[SpecialName]
		[CompilerGenerated]
		public SpiritState pANEP93pWM1()
		{
			return YJoEPTrEnN5;
		}

		[SpecialName]
		[CompilerGenerated]
		public SpiritState p20EPpVCZLb()
		{
			return MubEPAhsCRG;
		}

		public static ActiveCombatPairSnapshot? QBhEPQ62tOZ(SpiritState? P_0, SpiritState? P_1)
		{
			if (P_0 != null && P_0.Hp > 0 && BloodRules.HasAwakenedTalent(P_0, 109) && P_1 != null && P_1.Id != 0 && P_0 != P_1 && P_0.Stages.Any((int n) => n > 0))
			{
				return new ActiveCombatPairSnapshot(P_0, P_1);
			}
			return null;
		}

		public void os1EPNNN7Ai(bool P_0)
		{
			for (int i = 0; i < iSsEP1DXBMX.Length; i++)
			{
				if (iSsEP1DXBMX[i] != 0)
				{
					pANEP93pWM1().Stages[i] = Math.Min(pANEP93pWM1().Stages[i], 0);
					if (!P_0 && (pcbEPfoPbdk & (1 << i)) == 0 && p20EPpVCZLb().Stages[i] < 6)
					{
						XLGgvbwYTK6(p20EPpVCZLb(), i, 1);
						DLIEPzk6yen |= 1 << i;
					}
				}
			}
		}

		public short IYgEP22rbhJ(SpiritState P_0, int P_1, short P_2, bool P_3)
		{
			int num = 1 << P_1;
			if (P_0 == p20EPpVCZLb() && P_2 > 0)
			{
				pcbEPfoPbdk |= num;
				if (P_3 && (DLIEPzk6yen & num) != 0)
				{
					DLIEPzk6yen &= ~num;
					return (short)(P_2 - 1);
				}
			}
			if (!P_3 || P_0 != pANEP93pWM1() || P_2 >= 0)
			{
				return P_2;
			}
			int num2 = Math.Min(iSsEP1DXBMX[P_1], -P_2);
			iSsEP1DXBMX[P_1] -= num2;
			return (short)(P_2 + num2);
		}

		static ActiveCombatPairSnapshot()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope169_0
	{
		public int rxEEG13W1Ks;

		static CallbackScope169_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope172_0
	{
		public FightResult XsSE6g407k1;

		public Dictionary<(uint, int), int> XwTE6HMLK3R;

		public HashSet<(uint, int)> Ms6E60fS0Ds;

		public CombatModel TLiE6E9ODq1;

		internal void x8CEGzorsWA(uint uid, int index, HpVar hp, bool isPp = false)
		{
			if (hp.HitTimes > 0 || (!isPp && hp.HpV != 0))
			{
				(uint, int) tuple = (uid, index);
				if (hp.HpV < 0 || (XwTE6HMLK3R.TryGetValue(tuple, out var value) && hp.HpLeft < value))
				{
					Ms6E60fS0Ds.Add(tuple);
				}
				XwTE6HMLK3R[tuple] = hp.HpLeft;
			}
		}

		static CallbackScope172_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope193_0
	{
		public AttackResInfo W2nE63mAyeM;

		static CallbackScope193_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope196_0
	{
		public AttackResInfo wxSE6ImOvOA;

		public ActiveCombatPairSnapshot K0aE6WgVq1i;

		public bool O1GE6q92fIq;

		internal void QCJE6lkUVjy(int index, short delta, ref CallbackScope196_1 P_2)
		{
			XLGgvbwYTK6(P_2.c7BE6vyj7dy, index, K0aE6WgVq1i?.IYgEP22rbhJ(P_2.c7BE6vyj7dy, index, delta, O1GE6q92fIq) ?? delta);
		}

		static CallbackScope196_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct CallbackScope196_1
	{
		public SpiritState c7BE6vyj7dy;
	}

	[CompilerGenerated]
	private sealed class CallbackScope196_2
	{
		public BuffInfo MLRE6jphlCP;

		static CallbackScope196_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope199_0
	{
		public uint E32E6UqYCmq;

		public int vKTE6mVtLjN;

		public int DDcE6tHj7D1;

		public CombatModel derE6wRCMyv;

		static CallbackScope199_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope206_0
	{
		public uint GdlE6h7Xi5h;

		public int Dw4E6XMt0F5;

		static CallbackScope206_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope211_0
	{
		public BuffAffect eiCE6QfHjE8;

		static CallbackScope211_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope223_0
	{
		public SpiritState NfpE62VRKAj;

		public uint Ru3E69N8Hrs;

		static CallbackScope223_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope231_0
	{
		public BuffInfo WA4E6saS5b6;

		static CallbackScope231_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class AdjacentIterator : IEnumerable<SpiritState>, IEnumerable, IEnumerator<SpiritState>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private SpiritState _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private List<SpiritState> side;

		public List<SpiritState> _003C_003E3__side;

		private SpiritState self;

		public SpiritState _003C_003E3__self;

		private SpiritState _003Cright_003E5__2;

		SpiritState IEnumerator<SpiritState>.Current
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
		public AdjacentIterator(int _003C_003E1__state)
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
			default:
				return false;
			case 0:
			{
				_003C_003E1__state = -1;
				SpiritState spiritState = Find(side, self.Index - 1);
				_003Cright_003E5__2 = Find(side, self.Index + 1);
				if (spiritState != null)
				{
					_003C_003E2__current = spiritState;
					_003C_003E1__state = 1;
					return true;
				}
				goto IL_00a0;
			}
			case 1:
				_003C_003E1__state = -1;
				goto IL_00a0;
			case 2:
				{
					_003C_003E1__state = -1;
					break;
				}
				IL_00a0:
				if (_003Cright_003E5__2 != null)
				{
					_003C_003E2__current = _003Cright_003E5__2;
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
		IEnumerator<SpiritState> IEnumerable<SpiritState>.GetEnumerator()
		{
			AdjacentIterator adjacentIterator;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				adjacentIterator = this;
			}
			else
			{
				adjacentIterator = new AdjacentIterator(0);
			}
			adjacentIterator.side = _003C_003E3__side;
			adjacentIterator.self = _003C_003E3__self;
			return adjacentIterator;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<SpiritState>)this).GetEnumerator();
		}

		static AdjacentIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const ushort RuinTalent = 33;

	public const ushort PhoenixTalent = 40;

	private readonly PandoraMechanics _pandoraMechanics;

	private readonly PurpleDustMechanics EQIgBxMGXVt;

	[CompilerGenerated]
	private readonly BattleActionRequestTracker _actionRequests;

	private readonly Dictionary<(uint, int, int), uint> ljmgBrhHfVe;

	private readonly Dictionary<uint, (uint, ActiveCombatPairSnapshot)> QUygB5AfA8x;

	private readonly HashSet<ActionHead> aF1gBLClbPu;

	private readonly HashSet<ActionHead> oBogB8KOsrI;

	private readonly Dictionary<ActionHead, HolyLockReadout> EpQgBOEXKXJ;

	private readonly HashSet<ActionHead> aEcgBDXc1kA;

	private readonly HashSet<(uint, byte, uint)> PxigBJeTO05;

	private readonly HashSet<(uint, byte, uint)> KIrgBdULQyP;

	private readonly Dictionary<(uint, byte, uint), bool> lmDgBYbGIHC;

	private uint r5cgB40chcD;

	private readonly HashSet<(uint, byte)> drvgBet0ITB;

	public BattleState State { get; }

	public bool DedupDeath { get; set; }

	public static Action<string>? PpTrace;

	public static Action<string>? StageTrace;

	public static Action<string>? HpTrace;

	public uint MyUin
	{
		get
		{
			return State.MyUin;
		}
		private set
		{
			State.MyUin = value;
		}
	}

	public uint RivalUin
	{
		get
		{
			return State.RivalUin;
		}
		private set
		{
			State.RivalUin = value;
		}
	}

	public byte CombatType
	{
		get
		{
			return State.CombatType;
		}
		private set
		{
			State.CombatType = value;
		}
	}

	public int CanCombat
	{
		get
		{
			return State.CanCombat;
		}
		private set
		{
			State.CanCombat = value;
		}
	}

	public CombatBar Bar
	{
		get
		{
			return State.Bar;
		}
		private set
		{
			State.Bar = value;
		}
	}

	public ReplaceSpirit? LastSpiritChange
	{
		get
		{
			return State.LastSpiritChange;
		}
		private set
		{
			State.LastSpiritChange = value;
		}
	}

	public uint Round
	{
		get
		{
			return State.Round;
		}
		private set
		{
			State.Round = value;
		}
	}

	public byte Finished
	{
		get
		{
			return State.Finished;
		}
		private set
		{
			State.Finished = value;
		}
	}

	public int ResultType
	{
		get
		{
			return State.ResultType;
		}
		private set
		{
			State.ResultType = value;
		}
	}

	public CombatResultInfo? Result
	{
		get
		{
			return State.Result;
		}
		private set
		{
			State.Result = value;
		}
	}

	public string MyName
	{
		get
		{
			return State.MyName;
		}
		private set
		{
			State.MyName = value;
		}
	}

	public string RivalName
	{
		get
		{
			return State.RivalName;
		}
		private set
		{
			State.RivalName = value;
		}
	}

	public int MyGuardian
	{
		get
		{
			return State.MyGuardian;
		}
		set
		{
			State.MyGuardian = value;
		}
	}

	public int RivalGuardian
	{
		get
		{
			return State.RivalGuardian;
		}
		set
		{
			State.RivalGuardian = value;
		}
	}

	public DateTime StartedAt
	{
		get
		{
			return State.StartedAt;
		}
		set
		{
			State.StartedAt = value;
		}
	}

	public bool MyLingYa
	{
		get
		{
			return State.MyLingYa;
		}
		private set
		{
			State.MyLingYa = value;
		}
	}

	public bool RivalLingYa
	{
		get
		{
			return State.RivalLingYa;
		}
		private set
		{
			State.RivalLingYa = value;
		}
	}

	public bool MyLingYaGiven
	{
		get
		{
			return State.MyLingYaGiven;
		}
		private set
		{
			State.MyLingYaGiven = value;
		}
	}

	public bool RivalLingYaGiven
	{
		get
		{
			return State.RivalLingYaGiven;
		}
		private set
		{
			State.RivalLingYaGiven = value;
		}
	}

	public uint FirstActorUin
	{
		get
		{
			return State.FirstActorUin;
		}
		private set
		{
			State.FirstActorUin = value;
		}
	}

	public uint FirstActorSkillId
	{
		get
		{
			return State.FirstActorSkillId;
		}
		private set
		{
			State.FirstActorSkillId = value;
		}
	}

	public uint SecondActorUin
	{
		get
		{
			return State.SecondActorUin;
		}
		private set
		{
			State.SecondActorUin = value;
		}
	}

	public uint SecondActorSkillId
	{
		get
		{
			return State.SecondActorSkillId;
		}
		private set
		{
			State.SecondActorSkillId = value;
		}
	}

	public int MyPartnerIndex => State.MyPartnerIndex;

	public int RivalPartnerIndex => State.RivalPartnerIndex;

	public uint HighlightUin
	{
		get
		{
			return State.HighlightUin;
		}
		set
		{
			State.HighlightUin = value;
		}
	}

	public int HighlightIndex
	{
		get
		{
			return State.HighlightIndex;
		}
		set
		{
			State.HighlightIndex = value;
		}
	}

	public int MyCrits
	{
		get
		{
			return State.MyCrits;
		}
		private set
		{
			State.MyCrits = value;
		}
	}

	public int RivalCrits
	{
		get
		{
			return State.RivalCrits;
		}
		private set
		{
			State.RivalCrits = value;
		}
	}

	public Func<uint, bool>? IsChangeSkill { get; set; }

	public Func<uint, bool>? IsPowerSkill { get; set; }

	public Func<uint, bool>? HasEnemyBenchDamage { get; set; }

	private int SINgB3KrsDL;

	private readonly Dictionary<bool, CharmPresence> MUkgBV59ErZ;

	private uint _decisionRound;

	private uint lkBgBIUAbCr;

	private readonly Dictionary<(byte, int), uint> _lastAckRoundBySlot;

	private (SpiritState Pet, int Slot, uint Round)? _pendingPpUse;

	private readonly uint[,,] _lastPpReportRound;

	private readonly HashSet<uint> OiFgBBglWpH;

	private readonly Dictionary<uint, (AttackResInfo, int)> t1rgBjH1dof;

	private readonly Dictionary<(uint, int), (uint, uint)> gIMgBZRUE4B;

	private readonly Dictionary<uint, (byte, uint, byte)> cPUgBUWp31w;

	private readonly HashSet<(uint, byte)> O4BgBmPL5DE;

	private readonly HashSet<(uint, byte)> xZlgBtfb9r7;

	private uint owogBwsmGEY;

	private readonly Dictionary<uint, string> rODgBCMeVm8;

	private readonly HashSet<(string, uint, int, ushort)> u5cgBhFUDAv;

	public List<SpiritState> MySpirits => State.MySpirits;

	public List<SpiritState> RivalSpirits => State.RivalSpirits;

	public int MyActiveIndex
	{
		get
		{
			return State.MyActiveIndex;
		}
		private set
		{
			State.MyActiveIndex = value;
		}
	}

	public int RivalActiveIndex
	{
		get
		{
			return State.RivalActiveIndex;
		}
		private set
		{
			State.RivalActiveIndex = value;
		}
	}

	public SpiritState? MyActive => State.MyActive;

	public SpiritState? RivalActive => State.RivalActive;

	public IEnumerable<SpiritState> AliveMine => MySpirits.Where((SpiritState s) => !s.Died);

	public bool HasAlive => MySpirits.Any((SpiritState s) => !s.Died);

	internal BattleActionRequestTracker GetActionRequestTracker() => _actionRequests;

	private static ActionHead vK4gqQKe0N0(AttackResInfo P_0)
	{
		uint offenseId = P_0.OffenseId;
		byte offenseIndex = P_0.OffenseIndex;
		byte skillType = P_0.SkillType;
		bool flag = ((skillType == 1 || skillType == 5) ? true : false);
		return new ActionHead(offenseId, offenseIndex, (byte)(flag ? 1 : P_0.SkillType), P_0.SkillId, P_0.DefenseId, P_0.DefenseIndex);
	}

	public static SpiritState? Find(List<SpiritState> list, int oneBased)
	{
		return BattleState.Find(list, oneBased);
	}

	public void ApplyStart(StartResponse start)
	{
		GetActionRequestTracker().Reset();
		_lastAckRoundBySlot.Clear();
		_frostThornPpEstimates.Clear();
		_pendingPpUse = null;
		StartedAt = DateTime.Now;
		Round = 0u;
		Finished = 0;
		ResultType = 0;
		Result = null;
		LastSpiritChange = null;
		uint num = (SecondActorSkillId = 0u);
		uint num3 = num;
		num = (SecondActorUin = num3);
		uint num5 = num;
		num = (FirstActorSkillId = num5);
		uint firstActorUin = num;
		FirstActorUin = firstActorUin;
		MyGuardian = start.MyInfo.Guardian?.Energy ?? 0;
		RivalGuardian = start.RivalInfo.Guardian?.Energy ?? 0;
		State.MyGuardianStats = start.MyInfo.Guardian;
		State.RivalGuardianStats = start.RivalInfo.Guardian;
		MyUin = start.MyInfo.Id;
		RivalUin = start.RivalInfo.Id;
		CombatType = start.CombatType;
		CanCombat = start.CanCombat;
		MyName = start.MyInfo.NickName;
		RivalName = start.RivalInfo.NickName;
		MyActiveIndex = start.MyInfo.CIndex;
		RivalActiveIndex = start.RivalInfo.CIndex;
		MyCrits = 0;
		RivalCrits = 0;
		State.LastRivalSkillId = 0u;
		State.RivalTurnAction = new RivalTurnAction(1u, RivalActionKind.None);
		State.WeatherId = 0;
		State.HolyBlessingLock = false;
		State.WeatherEndRound = 0u;
		bool flag = (RivalLingYa = false);
		bool myLingYa = flag;
		MyLingYa = myLingYa;
		flag = (RivalLingYaGiven = false);
		myLingYa = flag;
		MyLingYaGiven = myLingYa;
		MUkgBV59ErZ.Clear();
		_decisionRound = 0u;
		lkBgBIUAbCr = 0u;
		Array.Clear(_lastPpReportRound);
		OiFgBBglWpH.Clear();
		t1rgBjH1dof.Clear();
		gIMgBZRUE4B.Clear();
		cPUgBUWp31w.Clear();
		O4BgBmPL5DE.Clear();
		xZlgBtfb9r7.Clear();
		owogBwsmGEY = 0u;
		rODgBCMeVm8.Clear();
		u5cgBhFUDAv.Clear();
		_pandoraMechanics.Reset();
		ljmgBrhHfVe.Clear();
		QUygB5AfA8x.Clear();
		aF1gBLClbPu.Clear();
		oBogB8KOsrI.Clear();
		EpQgBOEXKXJ.Clear();
		aEcgBDXc1kA.Clear();
		PxigBJeTO05.Clear();
		r5cgB40chcD = 0u;
		KIrgBdULQyP.Clear();
		lmDgBYbGIHC.Clear();
		drvgBet0ITB.Clear();
		BattleState state = State;
		int num7 = (State.CharmTargetIndex = 0);
		int charmTurns = num7;
		state.CharmTurns = charmTurns;
		BattleState state2 = State;
		DancePartners dancePartners = (State.RivalDancePartners = default(DancePartners));
		DancePartners myDancePartners = dancePartners;
		state2.MyDancePartners = myDancePartners;
		State.MyDanceHits.Clear();
		State.RivalDanceHits.Clear();
		Bar = CombatBar.From(start.CanCombat);
		NVogqNrymQ9(MySpirits, start.MyInfo);
		NVogqNrymQ9(RivalSpirits, start.RivalInfo);
		EQIgBxMGXVt.uuvHPCZDlcA(MyActive, RivalActive);
		SpiritState myActive = MyActive;
		if (myActive != null)
		{
			myActive.IsOpeningEntry = true;
		}
		SpiritState rivalActive = RivalActive;
		if (rivalActive != null)
		{
			rivalActive.IsOpeningEntry = true;
		}
		SpiritState myActive2 = MyActive;
		if (myActive2 != null && BloodRules.HasAwakenedTalent(myActive2, 33))
		{
			myActive2.RuinQi = 6;
		}
		SpiritState rivalActive2 = RivalActive;
		if (rivalActive2 != null && BloodRules.HasAwakenedTalent(rivalActive2, 33))
		{
			rivalActive2.RuinQi = 6;
		}
		K5dgvq5iltH(Find(MySpirits, MyActiveIndex));
		K5dgvq5iltH(Find(RivalSpirits, RivalActiveIndex));
		BeginDecision(1u);
	}

	private static void NVogqNrymQ9(List<SpiritState> P_0, ObjCombatInfo P_1)
	{
		P_0.Clear();
		foreach (SpiritInfo spirit in P_1.Spirits)
		{
			SpiritState spiritState = new SpiritState
			{
				Index = spirit.Index,
				Id = spirit.Id,
				SkinNumber = P_1.Skins.ElementAtOrDefault(spirit.Index - 1),
				Level = spirit.Level,
				Sex = spirit.Sex,
				Affiliation = spirit.Affiliation,
				Closeness = spirit.Closeness,
				TalentId = (ushort)((P_1.Talents.Count > spirit.Index - 1) ? P_1.Talents[spirit.Index - 1].Type : 0),
				TalentLevel = (ushort)((P_1.Talents.Count > spirit.Index - 1) ? P_1.Talents[spirit.Index - 1].Level : 0),
				Hp = spirit.CurHp,
				MaxHp = spirit.MaxHp
			};
			int num = 0;
			while (num < spirit.Skills.Count)
			{
				spiritState.SkillIds[num] = spirit.Skills[num].Id;
				spiritState.Pps[num] = spirit.Skills[num].PpLeft;
				if (spirit.Skills[num].Id == 2891)
				{
					spiritState.LastFireFeatherSkillPp = spirit.Skills[num].PpLeft;
				}
				if (spirit.Skills[num].PpLeft > 0)
				{
					spiritState.PpKnown = true;
				}
				num++;
				if (num >= 4)
				{
					break;
				}
			}
			foreach (EquipInfo equip in spirit.Equips)
			{
				spiritState.Equips.Add(equip);
			}
			P_0.Add(spiritState);
		}
	}

	public bool NotePetHealed(int species, int index)
	{
		CallbackScope169_0 CS_0024_003C_003E8__locals3 = new CallbackScope169_0();
		CS_0024_003C_003E8__locals3.rxEEG13W1Ks = species;
		SpiritState spiritState = ((index > 0) ? Find(MySpirits, index) : null);
		if (spiritState == null && CS_0024_003C_003E8__locals3.rxEEG13W1Ks > 0)
		{
			spiritState = MySpirits.FirstOrDefault((SpiritState s) => s.Id == CS_0024_003C_003E8__locals3.rxEEG13W1Ks);
		}
		if (spiritState != null && spiritState.MaxHp != 0)
		{
			spiritState.Hp = spiritState.MaxHp;
			HpTrace?.Invoke($"heal id=0x{spiritState.Id:X} idx={spiritState.Index} -> {spiritState.Hp}/{spiritState.MaxHp}");
			return true;
		}
		return false;
	}

	public int NoteAllHealed()
	{
		int num = 0;
		foreach (SpiritState mySpirit in MySpirits)
		{
			if (mySpirit.MaxHp != 0)
			{
				mySpirit.Hp = mySpirit.MaxHp;
				num++;
			}
		}
		if (num > 0)
		{
			HpTrace?.Invoke($"heal-all mine={num}");
		}
		return num;
	}

	public void ApplyRound(FightResult result, CombatCatalog? catalog = null)
	{
		NLrgq281RVs(result, catalog, null);
	}

	internal void NLrgq281RVs(FightResult result, CombatCatalog? P_1, Func<int, bool>? P_2, Func<AttackResInfo, int, bool>? ppNeutralContinuation = null, Func<AttackResInfo, int, bool>? confirmedContinuation = null, HashSet<(int, uint, int)>? faintedOnField = null, Func<AttackResInfo, int, bool>? isPandoraFollowup = null)
	{
		CallbackScope172_0 CS_0024_003C_003E8__locals40 = new CallbackScope172_0();
		CS_0024_003C_003E8__locals40.XsSE6g407k1 = result;
		CS_0024_003C_003E8__locals40.TLiE6E9ODq1 = this;
		_pandoraMechanics.BeginFrame(CS_0024_003C_003E8__locals40.XsSE6g407k1.Round);
		EQIgBxMGXVt.voMHPh4OEoL(CS_0024_003C_003E8__locals40.XsSE6g407k1.Round);
		RivalTurnDisplay.ObserveRound(State, CS_0024_003C_003E8__locals40.XsSE6g407k1);
		bool flag = CS_0024_003C_003E8__locals40.XsSE6g407k1.Round > Round;
		bool flag2 = CS_0024_003C_003E8__locals40.XsSE6g407k1.Round > lkBgBIUAbCr;
		if (flag2)
		{
			uint[] array = QUygB5AfA8x.Where(delegate(KeyValuePair<uint, (uint, ActiveCombatPairSnapshot)> p)
			{
				KeyValuePair<uint, (uint, ActiveCombatPairSnapshot)> keyValuePair = p;
				return keyValuePair.Value.Item1 < CS_0024_003C_003E8__locals40.XsSE6g407k1.Round;
			}).Select(delegate(KeyValuePair<uint, (uint, ActiveCombatPairSnapshot)> p)
			{
				KeyValuePair<uint, (uint, ActiveCombatPairSnapshot)> keyValuePair = p;
				return keyValuePair.Key;
			}).ToArray();
			foreach (uint key in array)
			{
				QUygB5AfA8x.Remove(key);
			}
			aF1gBLClbPu.Clear();
			oBogB8KOsrI.Clear();
			EpQgBOEXKXJ.Clear();
			aEcgBDXc1kA.Clear();
			PxigBJeTO05.Clear();
			r5cgB40chcD = 0u;
			KIrgBdULQyP.Clear();
			lmDgBYbGIHC.Clear();
			drvgBet0ITB.Clear();
			lkBgBIUAbCr = CS_0024_003C_003E8__locals40.XsSE6g407k1.Round;
			t1rgBjH1dof.Clear();
			cPUgBUWp31w.Clear();
			OiFgBBglWpH.Clear();
			O4BgBmPL5DE.Clear();
			xZlgBtfb9r7.Clear();
			foreach (SpiritState item3 in MySpirits.Where((SpiritState p) => p.SealTurns > 0))
			{
				xZlgBtfb9r7.Add((MyUin, (byte)item3.Index));
			}
			foreach (SpiritState item4 in RivalSpirits.Where((SpiritState p) => p.SealTurns > 0))
			{
				xZlgBtfb9r7.Add((RivalUin, (byte)item4.Index));
			}
		}
		if (flag)
		{
			BeginDecision(CS_0024_003C_003E8__locals40.XsSE6g407k1.Round);
		}
		int myActiveIndex = MyActiveIndex;
		int rivalActiveIndex = RivalActiveIndex;
		SpiritState rivalActive = RivalActive;
		int num2 = ((rivalActive != null) ? (rivalActive.ExtraPp ? 1 : 0) : 0);
		bool flag3 = (byte)num2 != 0;
		Round = CS_0024_003C_003E8__locals40.XsSE6g407k1.Round;
		TrackFrostSwordCombo(result, P_1, MyActive, MyUin, RivalUin);
		TrackFrostSwordCombo(result, P_1, RivalActive, RivalUin, MyUin);
		TrackFrostDragonCombo(result, MyActive, MyUin);
		TrackFrostDragonCombo(result, RivalActive, RivalUin);
		int num3;
		if (!flag && !CS_0024_003C_003E8__locals40.XsSE6g407k1.Blocks.Any(delegate(FightBlock block)
		{
			FightBlockKind kind = block.Kind;
			return (uint)kind <= 1u;
		}))
		{
			num3 = 0;
		}
		else
		{
			foreach (SpiritState mySpirit in MySpirits)
			{
				mySpirit.Healed = 0;
			}
			foreach (SpiritState rivalSpirit in RivalSpirits)
			{
				rivalSpirit.Healed = 0;
			}
			FirstActorUin = 0u;
			FirstActorSkillId = 0u;
			SecondActorUin = 0u;
			SecondActorSkillId = 0u;
			num3 = 0;
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		CS_0024_003C_003E8__locals40.Ms6E60fS0Ds = new HashSet<(uint, int)>();
		CS_0024_003C_003E8__locals40.XwTE6HMLK3R = new Dictionary<(uint, int), int>();
		foreach (SpiritState mySpirit2 in MySpirits)
		{
			CS_0024_003C_003E8__locals40.XwTE6HMLK3R[(MyUin, mySpirit2.Index)] = mySpirit2.Hp;
		}
		foreach (SpiritState rivalSpirit2 in RivalSpirits)
		{
			CS_0024_003C_003E8__locals40.XwTE6HMLK3R[(RivalUin, rivalSpirit2.Index)] = rivalSpirit2.Hp;
		}
		List<SkillTraits.Act> list = new List<SkillTraits.Act>();
		foreach (FightBlock block in CS_0024_003C_003E8__locals40.XsSE6g407k1.Blocks)
		{
			object value = block.Value;
			if (value is AttackResInfo attackResInfo)
			{
				num3++;
				if (faintedOnField != null)
				{
					SpiritState myActive = MyActive;
					if (myActive != null && myActive.Died)
					{
						faintedOnField.Add((num3, MyUin, myActive.Index));
					}
					SpiritState rivalActive2 = RivalActive;
					if (rivalActive2 != null && rivalActive2.Died)
					{
						faintedOnField.Add((num3, RivalUin, rivalActive2.Index));
					}
				}
				int num4;
				if (attackResInfo.OffenseId == MyUin || attackResInfo.OffenseId == RivalUin)
				{
					byte skillType = attackResInfo.SkillType;
					if (skillType >= 1)
					{
						num4 = ((skillType <= 4) ? 1 : 0);
						if (num4 != 0)
						{
							t1rgBjH1dof.TryAdd(attackResInfo.OffenseId, (attackResInfo, t1rgBjH1dof.Count));
							bool flag4 = attackResInfo.SkillType == 1;
							if ((!flag4 || attackResInfo.OffenseId != MyUin || attackResInfo.IsMiss || (attackResInfo.AttackAffects.Count != 0 && !t4ggvr3bS3v(attackResInfo))) && (!flag4 || ppNeutralContinuation == null || !ppNeutralContinuation(attackResInfo, num3)) && OiFgBBglWpH.Add(attackResInfo.OffenseId) && flag4)
							{
								ReconcileSkillPp(attackResInfo, CS_0024_003C_003E8__locals40.XsSE6g407k1, flag && num3 == 1, (flag && attackResInfo.OffenseId == RivalUin && (confirmedContinuation == null || !confirmedContinuation(attackResInfo, num3))) ? new bool?(attackResInfo.OffenseIndex == rivalActiveIndex && flag3) : ((bool?)null));
							}
						}
					}
					else
					{
						num4 = 0;
					}
				}
				else
				{
					num4 = 0;
				}
				if (attackResInfo.OffenseId == MyUin || attackResInfo.OffenseId == RivalUin)
				{
					byte skillType = attackResInfo.SkillType;
					if ((skillType >= 2 && skillType <= 4) || bHCgvPCja4V(attackResInfo))
					{
						cPUgBUWp31w.TryAdd(attackResInfo.OffenseId, (attackResInfo.OffenseIndex, attackResInfo.SkillId, attackResInfo.SkillType));
					}
				}
				if (attackResInfo.OffenseId == MyUin || attackResInfo.OffenseId == RivalUin)
				{
					list.Add(new SkillTraits.Act(attackResInfo.OffenseId == MyUin, attackResInfo.OffenseIndex, attackResInfo.SkillId));
				}
				int num5 = ((num4 != 0 && hashSet.Add(attackResInfo.OffenseId) && attackResInfo.SkillType == 1) ? ((attackResInfo.SkillId != 0) ? 1 : 0) : 0);
				bool flag5 = (byte)num5 != 0;
				PandoraMechanics pandoraMechanics = _pandoraMechanics;
				BattleState state = State;
				uint round = CS_0024_003C_003E8__locals40.XsSE6g407k1.Round;
				int num6;
				if (!cPUgBUWp31w.TryGetValue(attackResInfo.OffenseId, out var value2))
				{
					num6 = (flag5 ? 1 : 0);
				}
				else
				{
					(byte, uint, byte) tuple = value2;
					byte skillType = tuple.Item1;
					uint item = tuple.Item2;
					byte item2 = tuple.Item3;
					byte offenseIndex = attackResInfo.OffenseIndex;
					uint skillId = attackResInfo.SkillId;
					byte skillType2 = attackResInfo.SkillType;
					num6 = ((skillType == offenseIndex && item == skillId && item2 == skillType2) ? 1 : 0);
				}
				pandoraMechanics.BeforeAttack(state, attackResInfo, round, (byte)num6 != 0, IsPowerSkill, pgCgvcQMYPb(attackResInfo, MyUin, MyActiveIndex), pgCgvcQMYPb(attackResInfo, RivalUin, RivalActiveIndex), isPandoraFollowup, num3);
				bool completed = false;
				try
				{
					ApplyAttackResult(attackResInfo, num3 == 1, flag, flag2 && flag5, CS_0024_003C_003E8__locals40.Ms6E60fS0Ds.Contains((attackResInfo.OffenseId, attackResInfo.OffenseIndex)), flag2, P_1, P_2?.Invoke(num3) ?? false);
					completed = true;
				}
				finally
				{
					_pandoraMechanics.AfterAttack(State, completed);
				}
				foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
				{
					CS_0024_003C_003E8__locals40.x8CEGzorsWA(attackAffect.Id, attackAffect.Index, attackAffect.HpVar, attackAffect.IsPp);
					if (!attackAffect.HasAllHp)
					{
						continue;
					}
					for (int num7 = 0; num7 < attackAffect.AllSpiritsHp.Count; num7++)
					{
						(uint, int) tuple2 = (attackAffect.Id, num7 + 1);
						if (CS_0024_003C_003E8__locals40.XwTE6HMLK3R.TryGetValue(tuple2, out var value3) && attackAffect.AllSpiritsHp[num7] < value3)
						{
							CS_0024_003C_003E8__locals40.Ms6E60fS0Ds.Add(tuple2);
						}
						CS_0024_003C_003E8__locals40.XwTE6HMLK3R[tuple2] = attackAffect.AllSpiritsHp[num7];
					}
				}
			}
			else if (!(value is BuffAffect buffAffect))
			{
				if (value is CombatResultInfo combatResultInfo)
				{
					Result = combatResultInfo;
					Finished = combatResultInfo.Finished;
					ResultType = combatResultInfo.Finished;
					CanCombat = combatResultInfo.CanCombat;
					Bar = CombatBar.From(combatResultInfo.CanCombat);
				}
			}
			else
			{
				CS_0024_003C_003E8__locals40.x8CEGzorsWA(buffAffect.Id, buffAffect.Index, buffAffect.HpVar);
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					CS_0024_003C_003E8__locals40.x8CEGzorsWA(other.Id, other.Index, other.HpVar);
				}
				_pandoraMechanics.BeforeBuff(State, buffAffect, CS_0024_003C_003E8__locals40.XsSE6g407k1.Round);
				bool completed2 = false;
				try
				{
					KKKgviPj5B2(buffAffect, P_1: true);
					completed2 = true;
				}
				finally
				{
					_pandoraMechanics.AfterAttack(State, completed2);
				}
			}
		}
		if (CS_0024_003C_003E8__locals40.XsSE6g407k1.CombatResInfo != null && CS_0024_003C_003E8__locals40.XsSE6g407k1.Spirit0Uid != CS_0024_003C_003E8__locals40.XsSE6g407k1.Spirit1Uid && (num3 > 0 || CS_0024_003C_003E8__locals40.XsSE6g407k1.Blocks.Any((FightBlock block) => block.Kind == FightBlockKind.Buff)))
		{
			WQvgvyEcJBu(CS_0024_003C_003E8__locals40.XsSE6g407k1.Spirit0Uid, CS_0024_003C_003E8__locals40.XsSE6g407k1.Spirit0Base);
			WQvgvyEcJBu(CS_0024_003C_003E8__locals40.XsSE6g407k1.Spirit1Uid, CS_0024_003C_003E8__locals40.XsSE6g407k1.Spirit1Base);
		}
		if (flag && num3 > 0)
		{
			bMDgv4hbo5m(MySpirits, MyActiveIndex, myActiveIndex);
			bMDgv4hbo5m(RivalSpirits, RivalActiveIndex, rivalActiveIndex);
		}
		if (flag2)
		{
			Sf0gv0hnKXw(Round);
		}
		if (flag)
		{
			ag8gvBmVrsr(Round);
		}
		if (_pendingPpUse is { } pending && pending.Round <= result.Round)
		{
			if (!OiFgBBglWpH.Contains(MyUin))
			{
				CombatResultInfo combatResInfo = CS_0024_003C_003E8__locals40.XsSE6g407k1.CombatResInfo;
				if (combatResInfo == null || combatResInfo.Finished <= 0)
				{
					goto IL_0c24;
				}
			}
			ClearPendingPpUse();
		}
		goto IL_0c24;
		IL_0c24:
		SkillTraits.ApplyRound(list, (bool mine, int idx) => Find(mine ? CS_0024_003C_003E8__locals40.TLiE6E9ODq1.MySpirits : CS_0024_003C_003E8__locals40.TLiE6E9ODq1.RivalSpirits, idx), (uint id) => CS_0024_003C_003E8__locals40.TLiE6E9ODq1.IsPowerSkill?.Invoke(id) ?? false);
	}

	private static void XLGgvbwYTK6(SpiritState P_0, int P_1, short P_2)
	{
		if (P_2 != 0)
		{
			P_0.Stages[P_1] = Math.Clamp(P_0.Stages[P_1] + P_2, (P_1 == 5) ? (-12) : (-6), 6);
		}
	}

	private void WQvgvyEcJBu(uint P_0, SpiritProps8 P_1)
	{
		if (P_0 == 0)
		{
			return;
		}
		SpiritState spiritState = ((P_0 == MyUin) ? MyActive : ((P_0 != RivalUin) ? null : RivalActive));
		if (spiritState != null)
		{
			Span<int> span = stackalloc int[8]
			{
				Math.Clamp((int)P_1.Pa, -6, 6),
				Math.Clamp((int)P_1.Pd, -6, 6),
				Math.Clamp((int)P_1.Ma, -6, 6),
				Math.Clamp((int)P_1.Md, -6, 6),
				Math.Clamp((int)P_1.Ve, -6, 6),
				Math.Clamp((int)P_1.Sp, -12, 6),
				Math.Clamp((int)P_1.Dp, -6, 6),
				(P_1.Crit > 1) ? 2 : 0
			};
			if (!span.SequenceEqual(spiritState.Stages))
			{
				span.CopyTo(spiritState.Stages);
				StageTrace?.Invoke($"round={Round} id=0x{spiritState.Id:X} idx={spiritState.Index} settled=[{string.Join(",", spiritState.Stages)}]");
			}
		}
	}

	private void c39gvgPlshp(SpiritState P_0, int P_1, bool P_2)
	{
		PassiveRule passiveRule = RuleBook.PassiveFor(P_0);
		int num = passiveRule?.P("noWeatherTalent", 119) ?? 119;
		int num2 = passiveRule?.P("talentA", 118) ?? 118;
		int num3 = ((P_0.TalentId == num2) ? (passiveRule?.P("thresholdA", 3) ?? 3) : (passiveRule?.P("thresholdB", 5) ?? 5));
		int val = passiveRule?.P("maxMelody", 6) ?? 6;
		int val2 = passiveRule?.P("maxChorus", 3) ?? 3;
		if (P_1 != SINgB3KrsDL)
		{
			if (P_1 != 0)
			{
				P_0.Melody = Math.Min(val, P_0.Melody + 1);
			}
			else
			{
				P_0.Chorus = Math.Min(val2, P_0.Chorus + 1);
			}
			SINgB3KrsDL = P_1;
		}
		if (P_2 && P_0.TalentId == num && P_1 == 0)
		{
			P_0.Melody = Math.Min(val, P_0.Melody + 1);
		}
		while (P_0.Melody >= num3)
		{
			P_0.Melody -= num3;
			P_0.Chorus = Math.Min(val2, P_0.Chorus + 1);
		}
	}

	public bool BeginDecision(uint decisionRound)
	{
		int num = 13;
		(SpiritState, int, uint)? tuple = null;
		bool flag = false;
		int num2 = 0;
		(int, bool, int, int, int) tuple2 = default((int, bool, int, int, int));
		(int, bool, int, int, int) tuple3 = default((int, bool, int, int, int));
		int num3 = 0;
		int num4 = 0;
		(SpiritState, int, uint) tuple4 = default((SpiritState, int, uint));
		bool flag2 = false;
		int num5 = 0;
		while (true)
		{
			int num6 = num;
			while (true)
			{
				switch (num6)
				{
				case 12:
					tuple = _pendingPpUse;
					goto case 3;
				case 0:
					flag = State.CharmTargetMine;
					num2 = State.CharmTargetIndex;
					goto case 10;
				case 7:
					tuple2 = tuple3;
					goto case 5;
				case 2:
					if (tuple2.Item4 == num3)
					{
						return tuple2.Item5 != num4;
					}
					goto IL_03a9;
				case 17:
					if (tuple4.Item3 < decisionRound)
					{
						goto end_IL_03b8;
					}
					goto IL_032d;
				case 3:
					if (!tuple.HasValue)
					{
						goto IL_032d;
					}
					goto case 6;
				default:
					_decisionRound = decisionRound;
					mQrgvEdUjnu();
					Pewgvugdac4(decisionRound);
					if (flag2)
					{
						return true;
					}
					goto case 7;
				case 4:
					if (tuple2.Item3 == num2)
					{
						goto case 2;
					}
					goto IL_03a9;
				case 13:
					flag2 = false;
					goto case 12;
				case 5:
					num5 = State.CharmTurns;
					goto case 0;
				case 24:
					flag2 = true;
					goto IL_032d;
				case 14:
					if (tuple2.Item1 == num5)
					{
						goto case 16;
					}
					goto IL_03a9;
				case 15:
					if (decisionRound <= _decisionRound)
					{
						break;
					}
					tuple3 = (State.CharmTurns, State.CharmTargetMine, State.CharmTargetIndex, MySpirits.Count((SpiritState s) => s.Charmed), RivalSpirits.Count((SpiritState s) => s.Charmed));
					Sf0gv0hnKXw(decisionRound);
					goto default;
				case 16:
					if (tuple2.Item2 == flag)
					{
						goto case 4;
					}
					goto IL_03a9;
				case 6:
					tuple4 = tuple.GetValueOrDefault();
					goto case 17;
				case 10:
					num3 = MySpirits.Count((SpiritState s) => s.Charmed);
					goto case 1;
				case 1:
					num4 = RivalSpirits.Count((SpiritState s) => s.Charmed);
					goto case 14;
				case 8:
					break;
				case 1005:
					continue;
				case 9:
					goto end_IL_03b8;
					IL_032d:
					foreach (SpiritState item in MySpirits.Concat(RivalSpirits))
					{
						if (item.RabbitEntryLastUseRound != 0 && item.RabbitEntryLastUseRound < decisionRound)
						{
							item.RabbitEntryLastUseRound = 0u;
							flag2 = true;
						}
					}
					goto case 15;
					IL_03a9:
					return true;
				}
				return flag2;
				end_IL_03b8:
				break;
			}
			ClearPendingPpUse();
			num = 24;
		}
	}

	private static bool KcvgvHeOdBo(SpiritState? P_0, bool P_1)
	{
		if (!BloodRules.HasAwakenedTalent(P_0, 118) && !BloodRules.HasAwakenedTalent(P_0, 119))
		{
			if (!P_1 && P_0 != null && P_0.TalentId == 0)
			{
				return IsSalem(P_0);
			}
			return false;
		}
		return true;
	}

	private void Sf0gv0hnKXw(uint P_0, int? P_1 = null, int? P_2 = null)
	{
		bool[] array = new bool[2] { true, false };
		bool[] array2 = array;
		foreach (bool flag in array2)
		{
			int num = P_1 ?? MyActiveIndex;
			int num2 = P_2 ?? RivalActiveIndex;
			SpiritState spiritState = Find(flag ? MySpirits : RivalSpirits, flag ? num : num2);
			SpiritState spiritState2 = Find(flag ? RivalSpirits : MySpirits, flag ? num2 : num);
			if (KcvgvHeOdBo(spiritState, flag) && !spiritState.Died && spiritState2 != null && !spiritState2.Died)
			{
				if (!MUkgBV59ErZ.TryGetValue(flag, out var value) || value.Nf2EPl35sHf() != spiritState.Index || value.Target != spiritState2.Index)
				{
					MUkgBV59ErZ[flag] = new CharmPresence(spiritState.Index, spiritState2.Index, P_0);
				}
			}
			else
			{
				MUkgBV59ErZ.Remove(flag);
			}
		}
		mQrgvEdUjnu();
	}

	private void mQrgvEdUjnu()
	{
		CharmPresence value = null;
		State.CharmTurns = 0;
		State.CharmTargetIndex = 0;
		bool[] array = new bool[2] { true, false };
		foreach (bool flag in array)
		{
			if (!MUkgBV59ErZ.TryGetValue(flag, out value) || _decisionRound < value.K0jEPBGx3D6())
			{
				continue;
			}
			List<SpiritState> list = (flag ? MySpirits : RivalSpirits);
			SpiritState sp = Find(list, value.Nf2EPl35sHf());
			SpiritState spiritState = Find(flag ? RivalSpirits : MySpirits, value.Target);
			if (spiritState != null && (!value.ACCEPUOI1JL() || spiritState.Charmed))
			{
				int val = GetPassiveParameter(sp, "charmedRounds", 3);
				int charmTurns = (int)Math.Min(_decisionRound - value.K0jEPBGx3D6() + 1, (uint)val);
				if (State.CharmTurns == 0)
				{
					State.CharmTurns = charmTurns;
					State.CharmTargetMine = !flag;
					State.CharmTargetIndex = value.Target;
				}
			}
		}
	}

	private void Pewgvugdac4(uint P_0)
	{
		int num = 13;
		int num2 = 0;
		bool flag = false;
		bool[] array = null;
		CharmPresence value = null;
		SpiritState spiritState = null;
		SpiritState spiritState2 = null;
		while (true)
		{
			int num3 = num;
			while (true)
			{
				List<SpiritState> list;
				switch (num3)
				{
				default:
					num2++;
					goto case 8;
				case 9:
					flag = array[num2];
					goto case 14;
				case 1:
					if (P_0 - value.K0jEPBGx3D6() + 1 < GetPassiveParameter(spiritState, "charmedRounds", 3))
					{
						goto default;
					}
					goto case 16;
				case 12:
					num2 = 0;
					goto case 8;
				case 14:
					if (!MUkgBV59ErZ.TryGetValue(flag, out value))
					{
						goto default;
					}
					goto case 6;
				case 7:
				{
					spiritState2.Charmed = true;
					Dictionary<bool, CharmPresence> mUkgBV59ErZ = MUkgBV59ErZ;
					bool key = flag;
					CharmPresence charmPresence = value.BDyEPnGAwRQ();
					charmPresence.XSwEPmQhnNa(P_0: true);
					mUkgBV59ErZ[key] = charmPresence;
					goto default;
				}
				case 4:
					if (spiritState2.Died)
					{
						goto default;
					}
					goto case 7;
				case 15:
					if (!flag)
					{
						goto case 11;
					}
					list = MySpirits;
					goto IL_021a;
				case 16:
					spiritState2 = Find(flag ? RivalSpirits : MySpirits, value.Target);
					if (spiritState2 == null)
					{
						goto default;
					}
					goto case 4;
				case 5:
					if (P_0 < value.K0jEPBGx3D6())
					{
						goto default;
					}
					goto case 15;
				case 11:
					list = RivalSpirits;
					goto IL_021a;
				case 6:
					if (value.ACCEPUOI1JL())
					{
						goto default;
					}
					goto case 5;
				case 8:
				case 23:
					if (num2 >= array.Length)
					{
						return;
					}
					goto case 9;
				case 2:
					if (!KcvgvHeOdBo(spiritState, flag) || spiritState.Died)
					{
						goto default;
					}
					goto case 1;
				case 1004:
					break;
				case 13:
					goto end_IL_0235;
					IL_021a:
					spiritState = Find(list, value.Nf2EPl35sHf());
					goto case 2;
				}
				continue;
				end_IL_0235:
				break;
			}
			array = new bool[2] { true, false };
			num = 12;
		}
	}

	internal void tvqgvKGpnpa(bool P_0, int P_1, SpiritState P_2, uint P_3)
	{
		P_2.Charmed = false;
		if (MUkgBV59ErZ.TryGetValue(P_0, out var value) && value.Nf2EPl35sHf() == P_1 && value.Target == P_2.Index)
		{
			Dictionary<bool, CharmPresence> mUkgBV59ErZ = MUkgBV59ErZ;
			CharmPresence charmPresence = value.BDyEPnGAwRQ();
			charmPresence.eNWEPjWUiaJ(Math.Max(P_3, _decisionRound) + 1);
			charmPresence.XSwEPmQhnNa(P_0: false);
			mUkgBV59ErZ[P_0] = charmPresence;
		}
		mQrgvEdUjnu();
	}

	public static bool IsSalem(SpiritState? sp)
	{
		if (sp != null)
		{
			if (!RuleBook.Is(sp, PassiveKind.Salem))
			{
				if (sp.TalentId == 0)
				{
					ushort[] array = TalentCatalog.Candidates(sp.Id);
					if (array != null && array.Length != 0)
					{
						return ((IEnumerable<ushort>)array).Contains((ushort)118);
					}
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private static bool bHCgvPCja4V(AttackResInfo P_0)
	{
		if (P_0.SkillType == 1 && P_0.SkillId != 0 && (P_0.IsMiss || P_0.AttackAffects.Any((AttackAffect af) => !af.IsPp || af.HpVar.HitTimes > 0)))
		{
			return !F0XgvGovDqe(P_0);
		}
		return false;
	}

	private static bool F0XgvGovDqe(AttackResInfo P_0)
	{
		CallbackScope193_0 CS_0024_003C_003E8__locals9 = new CallbackScope193_0();
		CS_0024_003C_003E8__locals9.W2nE63mAyeM = P_0;
		if (CS_0024_003C_003E8__locals9.W2nE63mAyeM.SkillId == 3225 && !CS_0024_003C_003E8__locals9.W2nE63mAyeM.IsMiss && CS_0024_003C_003E8__locals9.W2nE63mAyeM.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals9.W2nE63mAyeM.OffenseId && af.Index == CS_0024_003C_003E8__locals9.W2nE63mAyeM.OffenseIndex && af.HasAllHp && af.AllSpiritsHp.Count >= 6))
		{
			return !CS_0024_003C_003E8__locals9.W2nE63mAyeM.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals9.W2nE63mAyeM.DefenseId && af.Index == CS_0024_003C_003E8__locals9.W2nE63mAyeM.DefenseIndex && (af.HpVar.HitTimes > 0 || (!af.IsPp && af.HpVar.HpV != 0)));
		}
		return false;
	}

	internal static bool YWsgv6ovj3f(AttackResInfo P_0)
	{
		if (P_0.SkillId == 1750 && P_0.SkillType == 1 && !P_0.IsMiss && (P_0.MyIntensify == byte.MaxValue || P_0.OtherIntensify == byte.MaxValue))
		{
			return P_0.AttackAffects.Any((AttackAffect af) => af.ProVars.Crit == 2);
		}
		return false;
	}

	internal static bool RRygvoGfYoa(AttackResInfo P_0)
	{
		bool flag;
		if (P_0 != null && P_0.SkillId == 1097)
		{
			byte skillType = P_0.SkillType;
			if ((skillType == 1 || skillType == 5) && P_0.MyImbuff == 640 && !P_0.IsMiss && !P_0.IsHurt)
			{
				flag = true;
				goto IL_006c;
			}
		}
		flag = false;
		goto IL_006c;
		IL_006c:
		if (flag)
		{
			return P_0.AttackAffects.Count == 0;
		}
		return false;
	}

	private void ApplyAttackResult(AttackResInfo attack, bool P_1, bool P_2, bool applyActiveSkillEffects, bool wasDamagedBeforeActing, bool P_5, CombatCatalog? catalog, bool P_7)
	{
		CallbackScope196_0 CS_0024_003C_003E8__locals207 = new CallbackScope196_0();
		CS_0024_003C_003E8__locals207.wxSE6ImOvOA = attack;
		AttackResInfo attackResInfo = CS_0024_003C_003E8__locals207.wxSE6ImOvOA;
		attackResInfo.B70gILX4n1M(null);
		if (RivalUin != 0 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId == RivalUin && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId != MyUin && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType == 1 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId != 0)
		{
			State.LastRivalSkillId = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId;
		}
		if (P_1)
		{
			FirstActorUin = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId;
			FirstActorSkillId = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId;
		}
		else if (SecondActorUin == 0)
		{
			SecondActorUin = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId;
			SecondActorSkillId = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId;
		}
		if (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.IsShaut)
		{
			if (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId == MyUin)
			{
				MyCrits++;
			}
			else if (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId == RivalUin)
			{
				RivalCrits++;
			}
		}
		if (HighlightUin != 0 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId == HighlightUin && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex == HighlightIndex)
		{
			HighlightUin = 0u;
			HighlightIndex = 0;
		}
		List<SpiritState> list = jn9gvaKq6ka(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId);
		object obj = ((list == null) ? null : Find(list, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex));
		SpiritState attacker = (SpiritState)obj;
		List<SpiritState> list2 = jn9gvaKq6ka(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId);
		object obj2 = ((list2 == null) ? null : Find(list2, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseIndex));
		SpiritState defender = (SpiritState)obj2;
		int num = pgCgvcQMYPb(CS_0024_003C_003E8__locals207.wxSE6ImOvOA, MyUin, MyActiveIndex);
		int num2 = pgCgvcQMYPb(CS_0024_003C_003E8__locals207.wxSE6ImOvOA, RivalUin, RivalActiveIndex);
		CS_0024_003C_003E8__locals207.wxSE6ImOvOA.GvdgIJFTjRo = ((num != MyActiveIndex) ? Jnygv7rNp0f(Find(MySpirits, num)) : null, (num2 != RivalActiveIndex) ? Jnygv7rNp0f(Find(RivalSpirits, num2)) : null);
		byte skillType = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType;
		bool flag = ((skillType == 1 || skillType == 5) ? true : false);
		int num3 = (flag ? (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.IsMiss ? 1 : (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.AttackAffects.Any((AttackAffect af) => !af.IsPp || af.HpVar.HitTimes > 0) ? 1 : 0)) : 0);
		bool flag2 = (byte)num3 != 0;
		if (r5cgB40chcD == 0 && (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId == MyUin || CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId == RivalUin))
		{
			skillType = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType;
			int num4 = ((skillType >= 2 && skillType <= 4) ? 1 : 0);
			if ((num4 | (flag2 ? 1 : 0)) != 0)
			{
				goto IL_2de1;
			}
			if (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType == 1 && !t4ggvr3bS3v(CS_0024_003C_003E8__locals207.wxSE6ImOvOA))
			{
				Func<uint, bool> isChangeSkill = IsChangeSkill;
				if (isChangeSkill != null && isChangeSkill(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId))
				{
					goto IL_2de1;
				}
			}
		}
		goto IL_05e8;
		IL_3c00:
		bool flag3;
		ActiveCombatPairSnapshot activeCombatPairSnapshot;
		if (flag3)
		{
			activeCombatPairSnapshot?.os1EPNNN7Ai(State.HolyLocked(MyUin));
		}
		bool flag4;
		ActiveCombatPairSnapshot activeCombatPairSnapshot2;
		if (flag4)
		{
			activeCombatPairSnapshot2?.os1EPNNN7Ai(State.HolyLocked(RivalUin));
		}
		bool flag5;
		bool isMyAttack;
		MyActiveIndex = pvNgvFVUjgQ(MySpirits, MyActiveIndex, num, P_3: false, flag5 && isMyAttack && num == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId);
		bool isRivalAttack;
		RivalActiveIndex = pvNgvFVUjgQ(RivalSpirits, RivalActiveIndex, num2, P_3: true, flag5 && isRivalAttack && num2 == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId);
		CS_0024_003C_003E8__locals207.wxSE6ImOvOA.D75gIrxWbTl = (MyActiveIndex, RivalActiveIndex);
		uint opponentUin;
		if (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId == 1527 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType == 1 && opponentUin != 0 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId == opponentUin && attacker != null && attacker.Id != 0 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex == (isMyAttack ? MyActiveIndex : RivalActiveIndex))
		{
			EQIgBxMGXVt.O0hHPRY9BZ0(Round, isMyAttack, defender, CS_0024_003C_003E8__locals207.wxSE6ImOvOA);
		}
		if (attacker != null && attacker.SealTurns > 0)
		{
			xZlgBtfb9r7.Add((CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex));
		}
		bool flag8;
		if (attacker != null && attacker.SealTurns == 0 && 0 == 0 && bHCgvPCja4V(CS_0024_003C_003E8__locals207.wxSE6ImOvOA) && !xZlgBtfb9r7.Contains((CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex)))
		{
			int num6 = ((!isMyAttack) ? RivalActiveIndex : MyActiveIndex);
			if (num6 == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex)
			{
				(byte, uint, byte) value = default((byte, uint, byte));
				if (cPUgBUWp31w.TryGetValue(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId, out value))
				{
					(byte, uint, byte) tuple = value;
					skillType = tuple.Item1;
					uint item = tuple.Item2;
					byte item2 = tuple.Item3;
					byte offenseIndex = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex;
					uint skillId = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId;
					byte skillType2 = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType;
					if (skillType == offenseIndex && item == skillId && item2 == skillType2 && O4BgBmPL5DE.Add((CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex)))
					{
						if (flag8 && attacker.KsEntryUses > 0)
						{
							attacker.KsEntryUses--;
						}
						if (attacker.RabbitEntryUses > 0 && --attacker.RabbitEntryUses == 0)
						{
							attacker.RabbitEntryLastUseRound = Round;
						}
					}
				}
			}
		}
		bool flag9;
		if (flag9)
		{
			int num7 = ((!isMyAttack) ? RivalActiveIndex : MyActiveIndex);
			if (num7 == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId)
			{
				ljmgBrhHfVe[(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex, (int)CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId)] = Round + 1;
				SpiritState incoming = (isMyAttack ? MyActive : RivalActive);
				UsOgvU8yJEj(incoming, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.NccgISR4gRZ());
			}
		}
		DJCgvesKySg(CS_0024_003C_003E8__locals207.wxSE6ImOvOA, flag9);
		uint p_;
		if (P_5)
		{
			Sf0gv0hnKXw(p_);
		}
		if (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.Weather != 0)
		{
			State.WeatherId = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.Weather;
			State.WeatherEndRound = Round + CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillBgFlag;
		}
		aF1gBLClbPu.Add(vK4gqQKe0N0(CS_0024_003C_003E8__locals207.wxSE6ImOvOA));
		return;
		IL_0922:
		int num8;
		if (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType != 2)
		{
			num8 = 0;
		}
		else
		{
			uint skillId = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId;
			num8 = ((skillId >= 1 && skillId <= 6) ? 1 : 0);
		}
		flag5 = (byte)num8 != 0;
		int num9;
		if (!flag5 || list == null)
		{
			num9 = 0;
		}
		else
		{
			SpiritState spiritState3 = Find(list, (int)CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId);
			num9 = ((spiritState3 != null) ? ((spiritState3.Id != 0) ? 1 : 0) : 0);
		}
		flag9 = (byte)num9 != 0;
		activeCombatPairSnapshot = ActiveCombatPairSnapshot.QBhEPQ62tOZ(MyActive, Find(MySpirits, num));
		activeCombatPairSnapshot2 = ActiveCombatPairSnapshot.QBhEPQ62tOZ(RivalActive, Find(RivalSpirits, num2));
		CS_0024_003C_003E8__locals207.K0aE6WgVq1i = ((!flag9) ? null : (isMyAttack ? activeCombatPairSnapshot : activeCombatPairSnapshot2));
		CS_0024_003C_003E8__locals207.O1GE6q92fIq = flag9 && CS_0024_003C_003E8__locals207.K0aE6WgVq1i == null && QUygB5AfA8x.TryGetValue(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId, out var value2) && value2.Item1 == Round && value2.Item2.p20EPpVCZLb().Index == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId && (value2.Item2.pANEP93pWM1().Index == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex || CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId) && (isMyAttack ? MyActiveIndex : RivalActiveIndex) == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId;
		if (CS_0024_003C_003E8__locals207.O1GE6q92fIq)
		{
			CS_0024_003C_003E8__locals207.K0aE6WgVq1i = QUygB5AfA8x[CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId].Item2;
		}
		flag3 = flag9 && isMyAttack;
		flag4 = flag9 && isRivalAttack;
		if (!flag3)
		{
			activeCombatPairSnapshot?.os1EPNNN7Ai(State.HolyLocked(MyUin));
		}
		if (!flag4)
		{
			activeCombatPairSnapshot2?.os1EPNNN7Ai(State.HolyLocked(RivalUin));
		}
		p_ = ((CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType == 2) ? (Round + 1) : Round);
		if (P_5)
		{
			Sf0gv0hnKXw(p_, num, num2);
		}
		if (num != MyActiveIndex)
		{
			VScgv5xhdwL(MyActive);
		}
		if (num2 != RivalActiveIndex)
		{
			VScgv5xhdwL(RivalActive);
		}
		if (P_2 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType == 1)
		{
			rAegvYVvo35(attacker, (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId == opponentUin) ? defender : null, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId);
		}
		UsfgvOO9ult(CS_0024_003C_003E8__locals207.wxSE6ImOvOA);
		if (applyActiveSkillEffects && FtugvmAngBl(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId) && attacker != null && attacker.Hp > 0 && defender != null && defender.Hp > 0 && RuleBook.Is(attacker, PassiveKind.Dance) && attacker.SkillIds.Contains((ushort)GetPassiveParameter(attacker, "danceSkill", 3615)) && opponentUin != 0 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId == opponentUin && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseIndex > 0)
		{
			int num10 = ((!isMyAttack) ? num2 : num);
			if (num10 == attacker.Index)
			{
				int num11 = ((!isMyAttack) ? num : num2);
				if (num11 == defender.Index && State.PartnersOf(isMyAttack).Enemy != defender.Index)
				{
					Dictionary<int, int> dictionary = ((!isMyAttack) ? State.RivalDanceHits : State.MyDanceHits);
					Dictionary<int, int> dictionary2 = dictionary;
					int value3 = 0;
					dictionary2.TryGetValue(defender.Index, out value3);
					value3++;
					if (value3 < GetPassiveParameter(attacker, "hits", 3))
					{
						dictionary2[defender.Index] = value3;
					}
					else
					{
						WLTgvtxdjk3(isMyAttack, defender.Index, P_2: false);
						dictionary2.Remove(defender.Index);
					}
				}
			}
		}
		if (attacker != null && attacker.DanceGift == 2)
		{
			Func<uint, bool> isPowerSkill = IsPowerSkill;
			if (isPowerSkill != null && isPowerSkill(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId))
			{
				attacker.DanceGift = 0;
			}
		}
		if (defender != null && defender.DanceGift == 1 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.IsHurt)
		{
			defender.DanceGift = 0;
		}
		List<(SpiritState, ushort)> source;
		if (defender != null && ypXgvI0NJ0Y(defender) && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.IsHurt)
		{
			Func<uint, bool> isPowerSkill2 = IsPowerSkill;
			if (isPowerSkill2 != null && isPowerSkill2(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId))
			{
				source = (from m in abdgvWgag9O(list2, defender)
					select (m: m, Hp: m.Hp)).ToList();
				source.Count<(SpiritState, ushort)>(((SpiritState Mate, ushort Hp) x) => x.Hp > 0);
			}
		}
		SkillRule skillRule = RuleBook.Skill(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId);
		flag = attacker != null && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId == 3226;
		if (flag)
		{
			bool flag10 = attacker.LianYunLastRound + 1 == Round;
			if (flag10)
			{
				int lianYunUses = attacker.LianYunUses;
				bool flag11 = (uint)(lianYunUses - 1) <= 1u;
				flag10 = flag11;
			}
			bool flag12 = flag10;
			if (!flag12)
			{
				bool flag11 = attacker.LianYunLastRound == Round;
				if (flag11)
				{
					int lianYunUses = attacker.LianYunUses;
					bool flag13 = (uint)(lianYunUses - 2) <= 1u;
					flag11 = flag13;
				}
				flag12 = flag11;
			}
			flag = flag12;
		}
		bool flag14 = flag;
		(uint, byte, uint) tuple2 = (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId);
		int num12 = ((flag8 && attacker != null && attacker.Hp > 0 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex == (isMyAttack ? num : num2) && bHCgvPCja4V(CS_0024_003C_003E8__locals207.wxSE6ImOvOA) && !flag14) ? 1 : 0);
		bool flag15 = (byte)num12 != 0;
		bool flag16 = flag15 && PxigBJeTO05.Add(tuple2);
		if (flag16 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId == 3229)
		{
			lmDgBYbGIHC[tuple2] = attacker.NextPiJiaUnconditional;
			attacker.NextPiJiaUnconditional = false;
		}
		if (flag15)
		{
			lmDgBYbGIHC.GetValueOrDefault(tuple2);
		}
		if (flag15 && skillRule != null && skillRule.Has(SkillEffectKind.KuangShiAdjacent))
		{
			(from m in abdgvWgag9O(list, attacker)
				select (m: m, Hp: m.Hp)).ToList();
		}
		_ = defender?.Hp;
		bool hasLingYaTalent = attacker != null && (BloodRules.HasAwakenedTalent(attacker, 123) || (isRivalAttack && attacker.TalentId == 0 && HasLingYaPassive(attacker)));
		// 以出招前是否持有灵能为准，第四次强化释放后不能在同一次技能中重新吸收。
		bool canAbsorbLingLu = applyActiveSkillEffects && hasLingYaTalent && attacker.LingNeng == 0;
		bool attackerTeamHasLingYa;
		if (applyActiveSkillEffects && attacker != null)
		{
			ApplyFrostSwordResources(attack, attacker, isMyAttack, catalog);
			ApplyFrostDragonResources(attack, attacker, isMyAttack, catalog);
			if (attacker.Id == 3431 && attack.SkillType == 1 && attack.OffenseIndex == (isMyAttack ? MyActiveIndex : RivalActiveIndex))
			{
				if (attack.SkillId != 3984) attacker.XiaoyuHatThroughRound = 0;
				if (defender != null && opponentUin != 0 && attack.DefenseId == opponentUin && !attack.IsMiss)
				{
					switch (attack.SkillId)
					{
						case 3984 when P_1 && Round > attacker.XiaoyuHatThroughRound:
							defender.XiaoyuHat = true;
							attacker.XiaoyuHatThroughRound = Round + 2;
							break;
						case 3985:
							defender.XiaoyuClothes = true;
							break;
						case 3986 when FirstActorUin == opponentUin:
							defender.XiaoyuShoes = true;
							break;
					}
				}
			}
			ObserveFrostSwordConversion(attack, attacker, defender, isMyAttack);
			if (attack.SkillId == 3847 && !attack.IsMiss && !attacker.DaiShanExpelUsed && attacker.LingNeng == 0 && opponentUin != 0 && attack.DefenseId == opponentUin && defender != null && defender.Id != 0 && defender.LingLu > 0)
			{
				defender.LingLu = 0;
				attacker.DaiShanExpelUsed = true;
			}
			if (hasLingYaTalent && IsChangeSkill?.Invoke(attack.SkillId) == true)
			{
				if (isMyAttack && !MyLingYaGiven)
				{
					MyLingYaGiven = true;
					RivalLingYa = true;
					attacker.LingYaGiven = true;
				}
				else if (isRivalAttack && !RivalLingYaGiven)
				{
					RivalLingYaGiven = true;
					MyLingYa = true;
					attacker.LingYaGiven = true;
				}
			}
			if (attackerTeamHasLingYa && attacker.LingLu < 3)
			{
				attacker.LingLu++;
			}
			if (hasLingYaTalent && attacker.LingNeng > 0 && (attack.SkillId != 3847 || wasDamagedBeforeActing))
			{
				attacker.LingNengCount = Math.Min(4, attacker.LingNengCount + 1);
			}
			if (RuleBook.Is(attacker, PassiveKind.YinYang))
			{
				for (int skillSlot = 0; skillSlot < attacker.SkillIds.Length; skillSlot++)
				{
					if (attacker.SkillIds[skillSlot] != (ushort)attack.SkillId)
					{
						continue;
					}
					// 消耗上次留下的平衡印记；本次新形成的平衡保留到下一次主动技能。
					if (attacker.Yang > 0 && attacker.Yang == attacker.Yin)
					{
						attacker.Yang = 0;
						attacker.Yin = 0;
					}
					if (skillSlot % 2 == 0)
					{
						attacker.Yang = Math.Min(GetPassiveParameter(attacker, "maxYang", 2), attacker.Yang + 1);
					}
					else
					{
						attacker.Yin = Math.Min(GetPassiveParameter(attacker, "maxYin", 2), attacker.Yin + 1);
					}
					break;
				}
			}
		}
		if (attacker != null)
		{
			attacker.Proxy = ((CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId == MyUin) ? CS_0024_003C_003E8__locals207.wxSE6ImOvOA.MyProxy : CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OtherProxy);
		}
		if (flag8)
		{
			SpiritState spiritState4 = attacker;
			if (flag16)
			{
				Func<uint, bool> isChangeSkill3 = IsChangeSkill;
				if (isChangeSkill3 != null && isChangeSkill3(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId) && spiritState4.BaiDuo <= 1)
				{
					spiritState4.BaiDuo = Math.Min(GetPassiveParameter(spiritState4, "maxBaiDuo", 5), spiritState4.BaiDuo + 1);
				}
			}
			if (flag15 && opponentUin != 0 && defender != null && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId == opponentUin && KIrgBdULQyP.Add(tuple2) && spiritState4.BaiDuoTargets.Add((defender.Index, defender.Id)))
			{
				spiritState4.BaiDuo = Math.Min(GetPassiveParameter(spiritState4, "maxBaiDuo", 5), spiritState4.BaiDuo + 1);
			}
			if (flag16 && skillRule != null && skillRule.Has(SkillEffectKind.KuangShiBaiDuoHalf))
			{
				spiritState4.BaiDuo -= spiritState4.BaiDuo / 2;
			}
			object obj3 = skillRule?.Effect(SkillEffectKind.KuangShiSeal);
			SkillEffect skillEffect = (SkillEffect)obj3;
			int num14 = GetPassiveParameter(spiritState4, "maxBaiDuo", 5);
			if ((object)skillEffect != null && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType == 1 && !CS_0024_003C_003E8__locals207.wxSE6ImOvOA.IsMiss && defender != null && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId == opponentUin && bHCgvPCja4V(CS_0024_003C_003E8__locals207.wxSE6ImOvOA) && aEcgBDXc1kA.Add(vK4gqQKe0N0(CS_0024_003C_003E8__locals207.wxSE6ImOvOA)))
			{
				CS_0024_003C_003E8__locals207.wxSE6ImOvOA.B70gILX4n1M(spiritState4.BaiDuo == num14);
				if (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.ymmgI5f0ZHu() == true)
				{
					spiritState4.BaiDuo = Math.Max(0, num14 - skillEffect.Value);
					defender.SealTurns = skillEffect.Value;
					defender.SealStartRound = Round;
					defender.SealSourceUin = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId;
					defender.SealSourceIndex = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex;
					defender.SealSourceSkill = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId;
				}
				else if (defender.SealSourceUin == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId && defender.SealSourceIndex == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex && defender.SealSourceSkill == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId)
				{
					buUgvZWdxD3(defender);
				}
			}
			int num15 = ((skillRule != null) ? (skillRule.Has(SkillEffectKind.KuangShiLianYun) ? 1 : 0) : 0);
			if ((num15 & (flag2 ? 1 : 0)) != 0 && spiritState4.LianYunLastRound != Round)
			{
				flag = spiritState4.LianYunLastRound + 1 == Round;
				if (flag)
				{
					int lianYunUses = spiritState4.LianYunUses;
					bool flag12 = (uint)(lianYunUses - 1) <= 1u;
					flag = flag12;
				}
				bool flag19 = flag;
				if (flag19 || CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType == 1)
				{
					spiritState4.LianYunUses = ((!flag19) ? 1 : (spiritState4.LianYunUses + 1));
					spiritState4.LianYunLastRound = Round;
				}
				if (spiritState4.LianYunLastRound == Round && spiritState4.LianYunUses == 3)
				{
					if (r5cgB40chcD != CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId)
					{
						spiritState4.DouQi = Math.Min(GetPassiveParameter(spiritState4, "maxDouQi", 100), spiritState4.DouQi + 20);
					}
					else
					{
						spiritState4.BaiDuo = Math.Min(num14, spiritState4.BaiDuo + (num14 - spiritState4.BaiDuo + 1) / 2);
						spiritState4.NextPiJiaUnconditional = true;
					}
				}
			}
		}
		if (defender != null)
		{
			defender.Proxy = ((CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId == MyUin) ? CS_0024_003C_003E8__locals207.wxSE6ImOvOA.MyProxy : CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OtherProxy);
		}
		skillType = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType;
		flag = ((skillType == 1 || skillType == 5) ? true : false);
		if (flag && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId != 0 && !CS_0024_003C_003E8__locals207.wxSE6ImOvOA.IsMiss && RuleBook.Is(attacker, PassiveKind.WuSheng) && opponentUin != 0)
		{
			(AttackResInfo, int) value4 = default((AttackResInfo, int));
			if (t1rgBjH1dof.TryGetValue(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId, out value4) && value4.Item1.SkillType == 1 && value4.Item1.OffenseIndex == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex && value4.Item1.SkillId == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId)
			{
				Func<uint, bool> isPowerSkill3 = IsPowerSkill;
				if (isPowerSkill3 != null && isPowerSkill3(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId) && ((CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType == 1 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.IsHurt) || CS_0024_003C_003E8__locals207.wxSE6ImOvOA.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId && af.Index == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseIndex && !af.IsPp && af.HpVar.HpV < 0)))
				{
					object obj4 = ((CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId == opponentUin) ? defender : null);
					SpiritState spiritState5 = (SpiritState)obj4;
					if (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId)
					{
						opponentUin = 0u;
						isMyAttack = false;
						if (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseIndex && nhSgvS8E09D(CS_0024_003C_003E8__locals207.wxSE6ImOvOA, attacker, opponentUin, isMyAttack ? num2 : num))
						{
							List<SpiritState> list3 = ((!isMyAttack) ? MySpirits : RivalSpirits);
							spiritState5 = Find(list3, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex);
						}
					}
					if (spiritState5 != null && spiritState5.WuShengMarked && spiritState5.WuShengGlowRound != Round)
					{
						if (spiritState5.Index == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex)
						{
							(uint, uint) value5 = default((uint, uint));
							if (gIMgBZRUE4B.TryGetValue((CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex), out value5))
							{
								(uint, uint) tuple3 = value5;
								uint skillId = Round;
								uint item = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId;
								if (tuple3.Item1 == skillId && tuple3.Item2 == item)
								{
									goto IL_0b32;
								}
							}
						}
						spiritState5.WuShengMarked = false;
						spiritState5.WuShengSurvivalSourceIndex = 0;
						spiritState5.WuShengGlowRound = 0u;
					}
				}
			}
		}
		goto IL_0b32;
		IL_0b32:
		bool awardedFireFeather = false;
		int P_8 = 0;
		int P_9 = 0;
		foreach (AttackAffect attackAffect in CS_0024_003C_003E8__locals207.wxSE6ImOvOA.AttackAffects)
		{
			List<SpiritState> list4 = jn9gvaKq6ka(attackAffect.Id);
			if (list4 == null)
			{
				continue;
			}
			CallbackScope196_1 P_10 = new CallbackScope196_1
			{
				c7BE6vyj7dy = Find(list4, attackAffect.Index)
			};
			if (P_10.c7BE6vyj7dy == null)
			{
				continue;
			}
			if (attackAffect.HpVar.HitTimes > 0 || (!attackAffect.IsPp && attackAffect.HpVar.HpV != 0))
			{
				int hp = P_10.c7BE6vyj7dy.Hp;
				if (!DedupDeath || hp != 0 || attackAffect.HpVar.HitTimes <= 0 || attackAffect.HpVar.HpV > 0)
				{
					if (BloodRules.HasAwakenedTalent(P_10.c7BE6vyj7dy, 33))
					{
						int num16 = ((attackAffect.Id != MyUin) ? num2 : num);
						int p_2 = num16;
						UpdateRuinQiFromBenchHp(CS_0024_003C_003E8__locals207.wxSE6ImOvOA, attackAffect.Id, P_10.c7BE6vyj7dy, p_2, hp, attackAffect.HpVar.HpLeft);
						if (P_2 && P_10.c7BE6vyj7dy == defender && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId != CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.IsHurt)
						{
							TOogvdLJrX8(P_10.c7BE6vyj7dy, hp, attackAffect.HpVar, ref P_8, ref P_9);
						}
					}
					P_10.c7BE6vyj7dy.Hp = attackAffect.HpVar.HpLeft;
					_pandoraMechanics.HpChanged(State, attackAffect.Id, P_10.c7BE6vyj7dy, hp, P_10.c7BE6vyj7dy.Hp);
					if (P_10.c7BE6vyj7dy.Hp == 0 && hp > 0)
					{
						HpTrace?.Invoke($"died id=0x{P_10.c7BE6vyj7dy.Id:X} idx={P_10.c7BE6vyj7dy.Index} round={Round} via=affect hit={attackAffect.HpVar.HitTimes} hpV={attackAffect.HpVar.HpV}");
					}
					if (P_10.c7BE6vyj7dy.Hp > hp)
					{
						P_10.c7BE6vyj7dy.Healed = P_10.c7BE6vyj7dy.Hp - hp;
					}
					if (P_10.c7BE6vyj7dy.Hp == 0 && hp > 0)
					{
						OnSpiritFaint(list4 == MySpirits, P_10.c7BE6vyj7dy);
					}
					if (P_10.c7BE6vyj7dy.Hp == 1 && hp > 1 && attackAffect.HpVar.HpV < 0 && !attackAffect.IsPp && attackAffect.Index == ((attackAffect.Id == MyUin) ? num : num2) && RuleBook.Is(P_10.c7BE6vyj7dy, PassiveKind.WuSheng))
					{
						int num17 = ((attackAffect.Id == opponentUin && attackAffect.Id == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId) ? ((attackAffect.Index == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseIndex) ? 1 : 0) : 0);
						flag = (byte)num17 != 0;
						if (flag)
						{
							skillType = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType;
							bool flag12 = ((skillType == 1 || skillType == 5) ? true : false);
							flag = flag12;
						}
						bool flag21 = flag && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId != 0 && !CS_0024_003C_003E8__locals207.wxSE6ImOvOA.IsMiss;
						int num18 = ((attackAffect.Id == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId && opponentUin != 0 && (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId == opponentUin || CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType == 2) && BloodRules.HasAwakenedTalent(P_10.c7BE6vyj7dy, 108)) ? (oFVgvxQmPL1(CS_0024_003C_003E8__locals207.wxSE6ImOvOA, attackAffect, hp) ? 1 : 0) : 0);
						bool flag22 = (byte)num18 != 0;
						if ((flag22 || (flag21 && attacker != null && attacker.Id != 0)) && gIMgBZRUE4B.TryAdd((attackAffect.Id, P_10.c7BE6vyj7dy.Index), (Round, (flag22 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillType == 1) ? CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId : 0u)))
						{
							SpiritState spiritState6;
							if (flag22)
							{
								List<SpiritState> list5 = (isMyAttack ? RivalSpirits : MySpirits);
								spiritState6 = Find(list5, P_10.c7BE6vyj7dy.Index);
							}
							else
							{
								spiritState6 = attacker;
							}
							SpiritState spiritState7 = spiritState6;
							if (spiritState7 != null && spiritState7.Id != 0 && !spiritState7.WuShengMarked)
							{
								spiritState7.WuShengMarked = true;
								spiritState7.WuShengSurvivalSourceIndex = P_10.c7BE6vyj7dy.Index;
								spiritState7.WuShengGlowRound = 0u;
							}
						}
					}
				}
			}
			if (attackAffect.HasAllHp && attackAffect.AllSpiritsHp.Count >= 6)
			{
				bool repeatedFirstCastHp = _pandoraMechanics.ObserveTeamHpSnapshot(attackAffect.Id, attackAffect.AllSpiritsHp);
				int activeIndex = attackAffect.Id == MyUin ? num : num2;
				for (int slot = 1; slot <= 6; slot++)
				{
					SpiritState pet = Find(list4, slot);
					if (pet == null) continue;

					ushort previousHp = pet.Hp;
					ushort currentHp = attackAffect.AllSpiritsHp[slot - 1];
					if (BloodRules.HasAwakenedTalent(pet, 33))
					{
						UpdateRuinQiFromBenchHp(CS_0024_003C_003E8__locals207.wxSE6ImOvOA, attackAffect.Id, pet, activeIndex, previousHp, currentHp);
					}
					pet.Hp = currentHp;
					_pandoraMechanics.HpChanged(State, attackAffect.Id, pet, previousHp, currentHp, repeatedFirstCastHp);
					if (pet.Hp == 0 && previousHp > 0)
					{
						HpTrace?.Invoke($"died id=0x{pet.Id:X} idx={pet.Index} round={Round} via=allHp");
						OnSpiritFaint(list4 == MySpirits, pet);
					}
					if (pet.Hp > previousHp)
					{
						pet.Healed = pet.Hp - previousHp;
					}
				}
			}
			if (attackAffect.IsPp)
				ApplyReportedPp(attackAffect, P_10.c7BE6vyj7dy, attacker, attack, P_2, ref awardedFireFeather);
			if (attackAffect.ProVars.Pa != 0 || attackAffect.ProVars.Pd != 0 || attackAffect.ProVars.Ma != 0 || attackAffect.ProVars.Md != 0 || attackAffect.ProVars.Ve != 0 || attackAffect.ProVars.Sp != 0 || attackAffect.ProVars.Dp != 0 || attackAffect.ProVars.Crit != 0)
			{
				StageTrace?.Invoke($"round={Round} id=0x{P_10.c7BE6vyj7dy.Id:X} idx={P_10.c7BE6vyj7dy.Index} d=[{attackAffect.ProVars.Pa},{attackAffect.ProVars.Pd},{attackAffect.ProVars.Ma},{attackAffect.ProVars.Md},{attackAffect.ProVars.Ve},{attackAffect.ProVars.Sp},{attackAffect.ProVars.Dp},{attackAffect.ProVars.Crit}] now=[{string.Join(",", P_10.c7BE6vyj7dy.Stages)}]");
			}
			if (!State.HolyLocked(attackAffect.Id))
			{
				CS_0024_003C_003E8__locals207.QCJE6lkUVjy(0, attackAffect.ProVars.Pa, ref P_10);
				CS_0024_003C_003E8__locals207.QCJE6lkUVjy(1, attackAffect.ProVars.Pd, ref P_10);
				CS_0024_003C_003E8__locals207.QCJE6lkUVjy(2, attackAffect.ProVars.Ma, ref P_10);
				CS_0024_003C_003E8__locals207.QCJE6lkUVjy(3, attackAffect.ProVars.Md, ref P_10);
				if (!P_7 || attackAffect.Id != CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId || attackAffect.Index != CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex)
				{
					CS_0024_003C_003E8__locals207.QCJE6lkUVjy(4, attackAffect.ProVars.Ve, ref P_10);
				}
				CS_0024_003C_003E8__locals207.QCJE6lkUVjy(5, attackAffect.ProVars.Sp, ref P_10);
				CS_0024_003C_003E8__locals207.QCJE6lkUVjy(6, attackAffect.ProVars.Dp, ref P_10);
				if (!YWsgv6ovj3f(CS_0024_003C_003E8__locals207.wxSE6ImOvOA) || attackAffect.ProVars.Crit != 2)
				{
					CS_0024_003C_003E8__locals207.QCJE6lkUVjy(7, attackAffect.ProVars.Crit, ref P_10);
				}
			}
			using List<BuffInfo>.Enumerator enumerator2 = attackAffect.BuffVars.GetEnumerator();
			while (enumerator2.MoveNext())
			{
				CallbackScope196_2 CS_0024_003C_003E8__locals208 = new CallbackScope196_2();
				CS_0024_003C_003E8__locals208.MLRE6jphlCP = enumerator2.Current;
				if (CS_0024_003C_003E8__locals208.MLRE6jphlCP.BuffType != 1)
				{
					if (CS_0024_003C_003E8__locals208.MLRE6jphlCP.BuffType == 2)
					{
						P_10.c7BE6vyj7dy.Buffs.RemoveAll((BuffInfo x) => x.Id == CS_0024_003C_003E8__locals208.MLRE6jphlCP.Id);
					}
				}
				else
				{
					P_10.c7BE6vyj7dy.Buffs.Add(CS_0024_003C_003E8__locals208.MLRE6jphlCP);
				}
			}
		}
		source = null;
		if (source != null && defender != null && defender.Hp > 0)
		{
			int num25 = 0;
			defender.DouQi = Math.Min(GetPassiveParameter(defender, "maxDouQi", 100), defender.DouQi + GetPassiveParameter(defender, "douQiPerAdjacent", 10) * num25);
			foreach (var item3 in source)
			{
				var (spiritState9, _) = item3;
				if (item3.Item2 > 0 && spiritState9.Hp == 0)
				{
					defender.BaiDuo = Math.Min(GetPassiveParameter(defender, "maxBaiDuo", 5), defender.BaiDuo + 2);
					spiritState9.YouHun = true;
				}
			}
		}
		List<(SpiritState, ushort)> list6 = null;
		if (list6 != null && attacker != null)
		{
			foreach (var item4 in list6)
			{
				var (spiritState10, _) = item4;
				if (item4.Item2 > 0 && spiritState10.Hp == 0)
				{
					attacker.BaiDuo = Math.Min(GetPassiveParameter(attacker, "maxBaiDuo", 5), attacker.BaiDuo + 2);
					spiritState10.YouHun = true;
				}
			}
			if ((false || (list6.Count == 2 && list6.All<(SpiritState, ushort)>(((SpiritState Mate, ushort Hp) x) => x.Mate.Hp == 0))) && defender != null && defender.Hp > 0 && opponentUin != 0 && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId == opponentUin && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseIndex == (isMyAttack ? num2 : num) && !CS_0024_003C_003E8__locals207.wxSE6ImOvOA.IsMiss)
			{
				defender.StageLockTurns = 3;
				defender.StageLockStartRound = Round;
				defender.StageLockSourceUin = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId;
				defender.StageLockSourceIndex = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex;
				defender.StageLockUntilTargetLeaves = false;
			}
		}
		if (flag8 && defender != null && opponentUin != 0)
		{
			int num26 = 0;
			if (CS_0024_003C_003E8__locals207.wxSE6ImOvOA.DefenseId == opponentUin && num26 > 0 && defender.Hp == 0)
			{
				attacker.BaiDuo = Math.Min(GetPassiveParameter(attacker, "maxBaiDuo", 5), attacker.BaiDuo + 2);
				object obj5 = ((SkillRule)null)?.Effect(SkillEffectKind.KuangShiBonus);
				_ = (SkillEffect)obj5;
				SkillEffect skillEffect2 = null;
				if ((object)skillEffect2 != null)
				{
					attacker.DouQi = Math.Min(GetPassiveParameter(attacker, "maxDouQi", 100), attacker.DouQi + skillEffect2.Value);
					attacker.BaiDuo = Math.Min(GetPassiveParameter(attacker, "maxBaiDuo", 5), attacker.BaiDuo + 2);
				}
			}
		}
		if (applyActiveSkillEffects && hasLingYaTalent)
		{
			if (attacker.LingNengCount >= 4)
			{
				attacker.LingNeng = 0;
				attacker.LingNengCount = 0;
			}
			uint targetTeamUin = isMyAttack ? RivalUin : (isRivalAttack ? MyUin : 0u);
			if (canAbsorbLingLu && targetTeamUin != 0 && attack.DefenseId == targetTeamUin && attack.DefenseIndex > 0)
			{
				SpiritState target = Find(isMyAttack ? RivalSpirits : MySpirits, attack.DefenseIndex);
				if (target != null && target.LingLu > 0 && attacker.LingNeng == 0)
				{
					int absorbedLingLu = target.LingLu;
					target.LingLu = 0;
					attacker.LingNeng = Math.Clamp(4 - absorbedLingLu, 0, 3);
				}
			}
		}
		goto IL_3c00;
		IL_05e8:
		ActionHead actionHead = new ActionHead(CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex, 1, 1750u, 0u, 0);
		if (list != null && YWsgv6ovj3f(CS_0024_003C_003E8__locals207.wxSE6ImOvOA) && oBogB8KOsrI.Add(actionHead))
		{
			byte resetSides = 0;
			byte b = 0;
			bool[] array = new bool[2] { true, false };
			for (int lianYunUses = 0; lianYunUses < array.Length; lianYunUses++)
			{
				bool flag23 = array[lianYunUses];
				if (flag23)
				{
					_ = MyUin;
				}
				else
				{
					_ = RivalUin;
				}
				uint num31 = 0u;
				byte b2 = ((num31 == CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId) ? CS_0024_003C_003E8__locals207.wxSE6ImOvOA.MyIntensify : CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OtherIntensify);
				if (num31 == 0 || b2 != byte.MaxValue)
				{
					continue;
				}
				byte b3 = (byte)(flag23 ? 1 : 2);
				b |= b3;
				bool flag24 = State.HolyLocked(num31);
				SpiritState spiritState12 = ((!flag23) ? RivalActive : MyActive);
				SpiritState spiritState13 = spiritState12;
				if (true)
				{
					if (flag24)
					{
						goto IL_0664;
					}
					if (spiritState13 != null && spiritState13.StageLockTurns == 0)
					{
						spiritState13 = null;
						if (spiritState13.IntensifyLock == 0)
						{
							goto IL_0664;
						}
					}
				}
				goto IL_2d8e;
				IL_0664:
				resetSides = 0;
				b3 = 0;
				resetSides |= b3;
				goto IL_2d8e;
				IL_2d8e:
				(flag23 ? MySpirits : RivalSpirits).Where((SpiritState p) => p.Id != 0).GetEnumerator();
				IEnumerator<SpiritState> enumerator5 = null;
				flag24 = false;
				bool flag25 = false;
				try
				{
					while (enumerator5.MoveNext())
					{
						SpiritState current4 = enumerator5.Current;
						int num32 = ((!flag24) ? ((current4.StageLockTurns <= 0) ? current4.IntensifyLock : byte.MaxValue) : 0);
						if (flag25)
						{
							for (int num33 = 0; num33 < current4.Stages.Length; num33++)
							{
								if ((num32 & (1 << num33)) == 0)
								{
									current4.Stages[num33] = 0;
								}
							}
						}
						current4.IntensifyLock = byte.MaxValue;
						MJpgvjT8gF2(current4);
					}
				}
				finally
				{
					enumerator5?.Dispose();
				}
				if (!flag23)
				{
					State.RivalHolyBlessingLock = true;
				}
				else
				{
					State.MyHolyBlessingLock = true;
				}
			}
			EpQgBOEXKXJ[actionHead] = new HolyLockReadout(resetSides, b);
		}
		if (applyActiveSkillEffects && CS_0024_003C_003E8__locals207.wxSE6ImOvOA.SkillId == 2891 && !CS_0024_003C_003E8__locals207.wxSE6ImOvOA.IsMiss && attacker != null && attacker.Hp > 0 && list != null)
		{
			foreach (SpiritState item5 in list)
			{
				item5.Buffs.RemoveAll((BuffInfo buff) => BuffNames.Status(buff.Id).Length > 0);
			}
		}
		int num34 = MedeaMechanics.ConfirmedDrainGain(attacker, list, CS_0024_003C_003E8__locals207.wxSE6ImOvOA, catalog);
		if (num34 > 0 && drvgBet0ITB.Add((CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId, CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseIndex)))
		{
			attacker.MedeaMarks += num34;
		}
		isMyAttack = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId == MyUin;
		isRivalAttack = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId == RivalUin;
		attackerTeamHasLingYa = isMyAttack ? MyLingYa : isRivalAttack && RivalLingYa;
		flag8 = attacker != null && ypXgvI0NJ0Y(attacker);
		opponentUin = isMyAttack ? RivalUin : (isRivalAttack ? MyUin : 0u);
		goto IL_0922;
		IL_2de1:
		r5cgB40chcD = CS_0024_003C_003E8__locals207.wxSE6ImOvOA.OffenseId;
		goto IL_05e8;
	}

	private bool nhSgvS8E09D(AttackResInfo P_0, SpiritState P_1, uint P_2, int P_3)
	{
		if (P_0.OffenseIndex == P_3 || !t1rgBjH1dof.TryGetValue(P_2, out var value) || value.Item2 != 0)
		{
			return false;
		}
		var (attackResInfo, _) = value;
		if (attackResInfo.OffenseIndex != P_3 || attackResInfo.SkillType != 1 || attackResInfo.DefenseId != P_0.OffenseId || attackResInfo.DefenseIndex != P_0.OffenseIndex)
		{
			return false;
		}
		bool flag = attackResInfo.SkillId == 1565;
		if (flag)
		{
			goto IL_0185;
		}
		bool flag2 = !attackResInfo.IsMiss && P_1.Buffs.All((BuffInfo b) => b.Id != 7);
		bool flag3;
		if (flag2)
		{
			uint skillId = attackResInfo.SkillId;
			if (skillId <= 1412)
			{
				if (skillId == 1268 || skillId == 1324 || skillId == 1412)
				{
					goto IL_017a;
				}
			}
			else if (skillId > 1668)
			{
				if (skillId == 1989 || skillId == 2733)
				{
					goto IL_017a;
				}
			}
			else if (skillId == 1445 || skillId == 1668)
			{
				goto IL_017a;
			}
			flag3 = false;
			goto IL_0191;
		}
		goto IL_0197;
		IL_0197:
		flag = flag2;
		goto IL_0185;
		IL_017a:
		flag3 = true;
		goto IL_0191;
		IL_0191:
		flag2 = flag3;
		goto IL_0197;
		IL_0185:
		return flag;
	}

	private bool oFVgvxQmPL1(AttackResInfo P_0, AttackAffect P_1, int P_2)
	{
		bool flag;
		bool flag2;
		if (P_1.HpVar.HitTimes == 1 && P_1.HpVar.HpV == 1 - P_2)
		{
			if (P_0.AttackAffects.FindLast((AttackAffect a) => a.HpVar.HpV != 0 && (!a.IsPp || a.HpVar.HitTimes > 0)) != P_1)
			{
				return false;
			}
			flag = P_0.SkillType == 1 && P_0.OffenseIndex == P_1.Index;
			if (flag)
			{
				uint skillId = P_0.SkillId;
				if (skillId < 3694)
				{
					if (skillId > 559)
					{
						if (skillId <= 1433)
						{
							if (skillId == 1266 || skillId == 1433)
							{
								goto IL_016c;
							}
						}
						else if (skillId == 1660 || skillId == 3194)
						{
							goto IL_016c;
						}
					}
					else if (skillId == 156 || skillId == 167 || skillId == 559)
					{
						goto IL_016c;
					}
				}
				else if (skillId <= 3698)
				{
					goto IL_016c;
				}
				flag2 = false;
				goto IL_017a;
			}
			goto IL_017e;
		}
		return false;
		IL_016c:
		flag2 = true;
		goto IL_017a;
		IL_017a:
		flag = flag2;
		goto IL_017e;
		IL_017e:
		bool flag3 = flag;
		bool flag4 = P_0.SkillType == 2 && P_0.SkillId == P_1.Index;
		if (!flag3 && !flag4)
		{
			return false;
		}
		return ((P_0.Weather == 0) ? ((State.WeatherLeft > 0) ? State.WeatherId : 0) : ((P_0.SkillBgFlag > 0) ? P_0.Weather : 0)) switch
		{
			19 => P_2 <= 50, 
			14 => P_2 <= 80, 
			_ => false, 
		};
	}

	internal int pgCgvcQMYPb(AttackResInfo P_0, uint P_1, int P_2)
	{
		CallbackScope199_0 CS_0024_003C_003E8__locals28 = new CallbackScope199_0();
		CS_0024_003C_003E8__locals28.E32E6UqYCmq = P_1;
		CS_0024_003C_003E8__locals28.DDcE6tHj7D1 = P_2;
		CS_0024_003C_003E8__locals28.derE6wRCMyv = this;
		if (P_0.OffenseId == CS_0024_003C_003E8__locals28.E32E6UqYCmq && P_0.SkillType == 2)
		{
			uint skillId = P_0.SkillId;
			if (skillId >= 1 && skillId <= 6)
			{
				List<SpiritState> list = jn9gvaKq6ka(CS_0024_003C_003E8__locals28.E32E6UqYCmq);
				if (list != null)
				{
					SpiritState spiritState = Find(list, (int)P_0.SkillId);
					if (spiritState != null && spiritState.Id != 0)
					{
						if (P_0.OffenseIndex != P_0.SkillId && CS_0024_003C_003E8__locals28.DDcE6tHj7D1 != P_0.OffenseIndex && CS_0024_003C_003E8__locals28.DDcE6tHj7D1 != P_0.SkillId && ljmgBrhHfVe.ContainsKey((CS_0024_003C_003E8__locals28.E32E6UqYCmq, P_0.OffenseIndex, (int)P_0.SkillId)))
						{
							return CS_0024_003C_003E8__locals28.DDcE6tHj7D1;
						}
						return (int)P_0.SkillId;
					}
				}
			}
		}
		int num;
		if (CS_0024_003C_003E8__locals28.DDcE6tHj7D1 >= 1 && CS_0024_003C_003E8__locals28.DDcE6tHj7D1 <= 6)
		{
			List<SpiritState> list2 = jn9gvaKq6ka(CS_0024_003C_003E8__locals28.E32E6UqYCmq);
			if (list2 != null)
			{
				SpiritState spiritState2 = Find(list2, CS_0024_003C_003E8__locals28.DDcE6tHj7D1);
				num = ((spiritState2 != null && spiritState2.Id != 0) ? 1 : 0);
				goto IL_035b;
			}
		}
		num = 0;
		goto IL_035b;
		IL_035b:
		bool flag = (byte)num != 0;
		if (flag)
		{
			byte skillType = P_0.SkillType;
			bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
			flag = flag2;
		}
		if (!flag || !t4ggvr3bS3v(P_0))
		{
			CS_0024_003C_003E8__locals28.vKTE6mVtLjN = ((P_0.OffenseId == CS_0024_003C_003E8__locals28.E32E6UqYCmq) ? P_0.OffenseIndex : ((P_0.DefenseId == CS_0024_003C_003E8__locals28.E32E6UqYCmq) ? P_0.DefenseIndex : 0));
			byte skillType2 = P_0.SkillType;
			if ((skillType2 == 1 || skillType2 == 5) && CS_0024_003C_003E8__locals28.vKTE6mVtLjN > 0 && CS_0024_003C_003E8__locals28.vKTE6mVtLjN != CS_0024_003C_003E8__locals28.DDcE6tHj7D1 && aF1gBLClbPu.Contains(vK4gqQKe0N0(P_0)) && ljmgBrhHfVe.Any<KeyValuePair<(uint, int, int), uint>>((KeyValuePair<(uint Uin, int Old, int Next), uint> p) => p.Key.Uin == CS_0024_003C_003E8__locals28.E32E6UqYCmq && p.Key.Old == CS_0024_003C_003E8__locals28.vKTE6mVtLjN && p.Key.Next == CS_0024_003C_003E8__locals28.DDcE6tHj7D1 && CS_0024_003C_003E8__locals28.derE6wRCMyv.Round <= p.Value))
			{
				return CS_0024_003C_003E8__locals28.DDcE6tHj7D1;
			}
			if (P_0.OffenseId != CS_0024_003C_003E8__locals28.E32E6UqYCmq || P_0.OffenseIndex <= 0)
			{
				if (P_0.DefenseId == CS_0024_003C_003E8__locals28.E32E6UqYCmq && P_0.DefenseIndex > 0)
				{
					return P_0.DefenseIndex;
				}
				return CS_0024_003C_003E8__locals28.DDcE6tHj7D1;
			}
			return P_0.OffenseIndex;
		}
		return CS_0024_003C_003E8__locals28.DDcE6tHj7D1;
	}

	internal static bool t4ggvr3bS3v(AttackResInfo P_0)
	{
		if (P_0.AttackAffects.Count > 0)
		{
			return P_0.AttackAffects.All(delegate(AttackAffect a)
			{
				if (a.IsPp && a.HpVar.HitTimes == 0 && !a.HasAllHp && a.BuffNum == 0 && a.BuffVars.Count == 0 && a.ImmunityNum == 0 && a.ImmunityVars.Count == 0)
				{
					SpiritProps proVars = a.ProVars;
					if ((object)proVars != null && proVars.Pa == 0 && proVars.Pd == 0 && proVars.Ma == 0 && proVars.Md == 0 && proVars.Ve == 0 && proVars.Sp == 0 && proVars.Dp == 0)
					{
						return proVars.Crit == 0;
					}
					return false;
				}
				return false;
			});
		}
		return false;
	}

	private void VScgv5xhdwL(SpiritState? P_0)
	{
		if (P_0 != null)
		{
			P_0.HbvgFHPgCui(0);
			P_0.RuinQi = ((!P_0.Died && BloodRules.HasAwakenedTalent(P_0, 33)) ? 1 : 0);
		}
	}

	private static void HrLgvLv1wiZ(SpiritState P_0, int P_1)
	{
		int num = Math.Min(P_1, Math.Min(4 - P_0.M4YgFgohWMw(), 10 - P_0.RuinQi));
		if (num > 0)
		{
			P_0.HbvgFHPgCui(P_0.M4YgFgohWMw() + num);
			P_0.RuinQi += num;
		}
	}

	private static string Sqjgv8ERWn5(AttackResInfo P_0)
	{
		return $"{P_0.OffenseId}/{P_0.OffenseIndex}/{P_0.DefenseId}/{P_0.DefenseIndex}/{P_0.SkillType}/{P_0.SkillId}";
	}

	private void UsfgvOO9ult(AttackResInfo P_0)
	{
		if (Round != owogBwsmGEY)
		{
			owogBwsmGEY = Round;
			rODgBCMeVm8.Clear();
			u5cgBhFUDAv.Clear();
		}
		if (P_0.OffenseId == MyUin || P_0.OffenseId == RivalUin)
		{
			byte skillType = P_0.SkillType;
			if (skillType >= 1 && skillType <= 4 && (P_0.SkillType != 1 || P_0.IsMiss || P_0.AttackAffects.Any(delegate(AttackAffect af)
			{
				if (af.HpVar.HitTimes > 0 || (!af.IsPp && af.HpVar.HpV != 0) || af.HasAllHp || af.BuffVars.Count > 0 || af.ImmunityVars.Count > 0)
				{
					return true;
				}
				SpiritProps proVars = af.ProVars;
				int num = (((object)proVars != null && proVars.Pa == 0 && proVars.Pd == 0 && proVars.Ma == 0 && proVars.Md == 0 && proVars.Ve == 0 && proVars.Sp == 0 && proVars.Dp == 0 && proVars.Crit == 0) ? 1 : 0);
				return num == 0;
			})))
			{
				rODgBCMeVm8.TryAdd(P_0.OffenseId, Sqjgv8ERWn5(P_0));
			}
		}
	}

	private bool YTWgvDxqqhZ(SpiritState? P_0, uint P_1)
	{
		if (P_0 != null && P_0.Id == 3407 && P_0.Hp > 0)
		{
			if (!BloodRules.HasAwakenedTalent(P_0, 127))
			{
				if (P_1 == RivalUin)
				{
					return P_0.TalentId == 0;
				}
				return false;
			}
			return true;
		}
		return false;
	}

	private void UpdateRuinQiFromBenchHp(AttackResInfo attack, uint ownerId, SpiritState pet, int activeIndex, int previousHp, ushort currentHp)
	{
		CallbackScope206_0 CS_0024_003C_003E8__locals15 = new CallbackScope206_0();
		CS_0024_003C_003E8__locals15.GdlE6h7Xi5h = ownerId;
		CS_0024_003C_003E8__locals15.Dw4E6XMt0F5 = activeIndex;
		string text = Sqjgv8ERWn5(attack);
		bool flag = !u5cgBhFUDAv.Add((text, CS_0024_003C_003E8__locals15.GdlE6h7Xi5h, pet.Index, currentHp)) || pet.Index == CS_0024_003C_003E8__locals15.Dw4E6XMt0F5 || previousHp <= 0 || previousHp == currentHp;
		if (!flag)
		{
			byte skillType = attack.SkillType;
			bool flag2 = ((skillType == 1 || skillType == 5) ? true : false);
			flag = !flag2;
		}
		if (flag || attack.IsMiss)
		{
			return;
		}
		List<SpiritState> list = jn9gvaKq6ka(CS_0024_003C_003E8__locals15.GdlE6h7Xi5h);
		SpiritState p_ = ((list == null) ? null : Find(list, CS_0024_003C_003E8__locals15.Dw4E6XMt0F5));
		bool flag3 = YTWgvDxqqhZ(p_, CS_0024_003C_003E8__locals15.GdlE6h7Xi5h);
		bool flag4 = flag3 && Math.Abs(pet.Index - CS_0024_003C_003E8__locals15.Dw4E6XMt0F5) == 1;
		bool flag5 = CS_0024_003C_003E8__locals15.GdlE6h7Xi5h == attack.OffenseId;
		if (currentHp >= previousHp)
		{
			flag = !flag5 && flag3;
			if (flag)
			{
				bool flag6 = HasEnemyBenchDamage?.Invoke(attack.SkillId) ?? false;
				if (!flag6)
				{
					uint skillId = attack.SkillId;
					bool flag7 = ((skillId == 2713 || skillId == 2857 || skillId == 3674) ? true : false);
					flag6 = flag7;
				}
				flag = flag6;
			}
			if (flag)
			{
				HrLgvLv1wiZ(pet, 1);
			}
			return;
		}
		bool flag8 = flag5 && flag4 && currentHp > 0 && previousHp - currentHp <= 40 && attack.OffenseIndex == CS_0024_003C_003E8__locals15.Dw4E6XMt0F5 && attack.SkillType == 1 && rODgBCMeVm8.GetValueOrDefault(CS_0024_003C_003E8__locals15.GdlE6h7Xi5h) == text && (attack.SkillId == 3911 || (IsPowerSkill?.Invoke(attack.SkillId) ?? false));
		int num;
		if (!flag5 && flag4 && currentHp > 0 && attack.DefenseId == CS_0024_003C_003E8__locals15.GdlE6h7Xi5h && attack.DefenseIndex == CS_0024_003C_003E8__locals15.Dw4E6XMt0F5 && attack.IsHurt)
		{
			Func<uint, bool> isPowerSkill = IsPowerSkill;
			if (isPowerSkill != null && isPowerSkill(attack.SkillId))
			{
				num = (attack.AttackAffects.Any((AttackAffect a) => a.Id == CS_0024_003C_003E8__locals15.GdlE6h7Xi5h && a.Index == CS_0024_003C_003E8__locals15.Dw4E6XMt0F5 && (a.HpVar.HitTimes > 0 || (!a.IsPp && a.HpVar.HpV != 0)) && a.HpVar.HpV < 0) ? 1 : 0);
				goto IL_02e9;
			}
		}
		num = 0;
		goto IL_02e9;
		IL_02e9:
		bool flag9 = (byte)num != 0;
		if (!(flag8 || flag9))
		{
			if (!flag5)
			{
				HrLgvLv1wiZ(pet, 1);
			}
		}
		else
		{
			HrLgvLv1wiZ(pet, 2);
		}
	}

	private void TOogvdLJrX8(SpiritState P_0, int P_1, HpVar P_2, ref int P_3, ref int P_4)
	{
		if (P_0.owbgFEvvb43() == Round || P_0.RuinQi <= 0)
		{
			return;
		}
		if (P_2.HpV <= 0)
		{
			if (P_2.HpV < 0)
			{
				int num = Math.Max(110, ((P_3 > 0) ? P_4 : P_1) / 4);
				if (P_2.HitTimes == 1 && -P_2.HpV == num && (P_3 > 0 || P_0.RuinQi <= 2))
				{
					P_0.RuinQi = P_3;
					P_0.R37gFuBfUO3(Round);
				}
				P_3 = 0;
			}
		}
		else
		{
			P_3 = ((P_2.HpV <= 8) ? P_2.HpV : 0);
			P_4 = P_1;
		}
	}

	private void rAegvYVvo35(SpiritState? P_0, SpiritState? P_1, uint P_2)
	{
		if (P_0 == null || !BloodRules.HasAwakenedTalent(P_0, 40))
		{
			return;
		}
		if (P_2 != 2891)
		{
			if (P_2 == 2892 && P_1 != null)
			{
				P_1.HeavenFire = Math.Min(5, P_1.HeavenFire + P_0.FireFeathers);
				P_0.FireFeathers = 0;
			}
			else if (P_2 == 2893 && P_1 != null)
			{
				P_1.HeavenFire = 0;
			}
		}
		else
		{
			P_0.HasUsedFireFeatherSkill = true;
		}
	}

	private void bMDgv4hbo5m(List<SpiritState> P_0, int P_1, int P_2)
	{
		foreach (SpiritState item in P_0)
		{
			if (!item.Died && item.Index != P_1 && item.Index != P_2 && BloodRules.HasAwakenedTalent(item, 33))
			{
				item.RuinQi = Math.Min(10, item.RuinQi + 1);
			}
		}
	}

	private void DJCgvesKySg(AttackResInfo P_0, bool P_1 = false)
	{
		bool flag = P_0.OffenseId == MyUin;
		if (flag || P_0.OffenseId == RivalUin)
		{
			SpiritState spiritState = (flag ? Find(MySpirits, MyActiveIndex) : Find(RivalSpirits, RivalActiveIndex));
			SpiritState spiritState2 = (flag ? Find(RivalSpirits, RivalActiveIndex) : Find(MySpirits, MyActiveIndex));
			if (!P_1)
			{
				xwEgvXyM0Is(spiritState, P_0.OffenseId, P_0.MyIntensify, P_0.MyImbuff, P_0.MyImdebuff, P_0.MyUsePp, P_0.MyImexpel, P_0.MyProxy);
			}
			xwEgvXyM0Is(spiritState2, flag ? RivalUin : MyUin, P_0.prJgId3AQo6(), P_0.OtherImbuff, P_0.OtherImdebuff, P_0.OtherUsePp, P_0.OtherImexpel, P_0.OtherProxy);
			if (!P_1 && spiritState != null && (P_0.OffenseIndex == 0 || P_0.OffenseIndex == spiritState.Index))
			{
				spiritState.HealingRate = P_0.MyDetreat;
			}
			uint num = (flag ? RivalUin : MyUin);
			if (spiritState2 != null && (P_0.DefenseId != num || P_0.DefenseIndex == 0 || P_0.DefenseIndex == spiritState2.Index))
			{
				spiritState2.HealingRate = P_0.OtherDetreat;
			}
		}
	}

	private void KKKgviPj5B2(BuffAffect P_0, bool P_1)
	{
		CallbackScope211_0 CS_0024_003C_003E8__locals11 = new CallbackScope211_0();
		CS_0024_003C_003E8__locals11.eiCE6QfHjE8 = P_0;
		List<SpiritState> list = jn9gvaKq6ka(CS_0024_003C_003E8__locals11.eiCE6QfHjE8.Id);
		if (list != null)
		{
			SpiritState spiritState = Find(list, CS_0024_003C_003E8__locals11.eiCE6QfHjE8.Index);
			if (spiritState != null)
			{
				if (CS_0024_003C_003E8__locals11.eiCE6QfHjE8.HpVar.HitTimes > 0 || CS_0024_003C_003E8__locals11.eiCE6QfHjE8.HpVar.HpLeft > 0)
				{
					int hp = spiritState.Hp;
					spiritState.Hp = CS_0024_003C_003E8__locals11.eiCE6QfHjE8.HpVar.HpLeft;
					if (P_1)
					{
						_pandoraMechanics.HpChanged(State, CS_0024_003C_003E8__locals11.eiCE6QfHjE8.Id, spiritState, hp, spiritState.Hp);
					}
					if (spiritState.Hp == 0 && hp > 0)
					{
						HpTrace?.Invoke($"died id=0x{spiritState.Id:X} idx={spiritState.Index} round={Round} via=buff");
						OnSpiritFaint(list == MySpirits, spiritState);
					}
				}
				if (CS_0024_003C_003E8__locals11.eiCE6QfHjE8.IsRemove != 0)
				{
					spiritState.Buffs.RemoveAll((BuffInfo x) => x.Id == CS_0024_003C_003E8__locals11.eiCE6QfHjE8.BuffId);
				}
				else
				{
					spiritState.Buffs.Add(new BuffInfo(CS_0024_003C_003E8__locals11.eiCE6QfHjE8.BuffId, 1, 0));
				}
			}
		}
		BuffAffect other = CS_0024_003C_003E8__locals11.eiCE6QfHjE8.Other;
		if (other == null)
		{
			return;
		}
		List<SpiritState> list2 = jn9gvaKq6ka(other.Id);
		SpiritState spiritState2 = ((list2 == null) ? null : Find(list2, other.Index));
		if (spiritState2 != null && (other.HpVar.HitTimes > 0 || other.HpVar.HpLeft > 0))
		{
			int hp2 = spiritState2.Hp;
			spiritState2.Hp = other.HpVar.HpLeft;
			if (P_1)
			{
				_pandoraMechanics.HpChanged(State, other.Id, spiritState2, hp2, spiritState2.Hp);
			}
			if (spiritState2.Hp == 0 && hp2 > 0)
			{
				OnSpiritFaint(list2 == MySpirits, spiritState2);
				HpTrace?.Invoke($"died id=0x{spiritState2.Id:X} idx={spiritState2.Index} round={Round} via=buff-other");
			}
		}
	}

	private int pvNgvFVUjgQ(List<SpiritState> P_0, int P_1, int P_2, bool P_3, bool P_4)
	{
		if (P_2 != P_1 && P_2 > 0)
		{
			SpiritState spiritState = Find(P_0, P_1);
			if (spiritState != null)
			{
				spiritState.ZhanYe = 0;
				VImgvvsRJMB(spiritState);
				SpiritState spiritState2 = (P_3 ? MyActive : RivalActive);
				if (spiritState2 != null && spiritState2.Hp > 0 && RuleBook.Is(spiritState2, PassiveKind.WuSheng))
				{
					o4mgvnZ8nm3(spiritState);
				}
			}
			HighlightUin = (P_3 ? RivalUin : MyUin);
			HighlightIndex = P_2;
			SpiritState spiritState3 = Find(P_0, P_2);
			EQIgBxMGXVt.Es6HPXRrcYh(!P_3, spiritState3, P_4);
			SpiritState p_ = (P_4 ? spiritState : null);
			SpiritState p_2 = spiritState;
			K5dgvq5iltH(spiritState3, P_1: true, null, p_, p_2);
			T4agvCJqAch(!P_3, spiritState, spiritState3);
			return P_2;
		}
		return P_1;
	}

	internal static BuffInfo[]? Jnygv7rNp0f(SpiritState? P_0)
	{
		if (P_0 != null)
		{
			List<BuffInfo> buffs = P_0.Buffs;
			if (buffs != null && buffs.Count > 0)
			{
				return P_0.Buffs.Where((BuffInfo b) => b.BuffType == 1 && BuffNames.Status(b.Id).Length > 0).ToArray();
			}
		}
		return null;
	}

	private static void o4mgvnZ8nm3(SpiritState P_0)
	{
		if (P_0.Hp > 0)
		{
			P_0.WuShengMarked = true;
			P_0.WuShengSurvivalSourceIndex = 0;
			P_0.WuShengGlowRound = 0u;
		}
	}

	private List<SpiritState>? jn9gvaKq6ka(uint P_0)
	{
		return State.SideOf(P_0);
	}

	private static int GetPassiveParameter(SpiritState? pet, string parameterName, int defaultValue)
	{
		return RuleBook.PassiveFor(pet)?.P(parameterName, defaultValue) ?? defaultValue;
	}

	private static bool HasLingYaPassive(SpiritState pet)
	{
		return RuleBook.Is(pet, PassiveKind.LingYa);
	}

	private static bool ypXgvI0NJ0Y(SpiritState P_0)
	{
		return RuleBook.Is(P_0, PassiveKind.KuangShi);
	}

	[IteratorStateMachine(typeof(AdjacentIterator))]
	private static IEnumerable<SpiritState> abdgvWgag9O(List<SpiritState> P_0, SpiritState P_1)
	{
		//yield-return decompiler failed: Unable to find new state assignment for yield return
		return new AdjacentIterator(-2)
		{
			_003C_003E3__side = P_0,
			_003C_003E3__self = P_1
		};
	}

	private void K5dgvq5iltH(SpiritState? P_0, bool P_1 = true, uint? P_2 = null, SpiritState? P_3 = null, SpiritState? P_4 = null)
	{
		if (P_1 && P_0 != null && RuleBook.Is(P_0, PassiveKind.FrostSword))
		{
			P_0.FrostSwordIntent = 0;
			P_0.FrostSwordEntrySkillId = 0;
			P_0.FrostSwordComboStart = 0;
			P_0.FrostSwordComboRewardRound = 0;
		}
		if (P_1 && P_0 != null && RuleBook.Is(P_0, PassiveKind.FrostDragon))
			ApplyFrostDragonEntry(P_0);
		if (P_1 && P_3 != null && P_3.Id != 0 && P_3.Hp > 0 && !P_3.Died && BloodRules.HasAwakenedTalent(P_0, 114))
		{
			P_0.Rq8gFbwagFs(P_3.Index);
		}
		if (P_1 && P_0 != null && ypXgvI0NJ0Y(P_0))
		{
			P_0.KsEntryUses = 2;
		}
		SpiritState spiritState = P_4 ?? P_3;
		if (P_1 && spiritState != null && P_0 != null && (BloodRules.HasAwakenedTalent(P_0, 109) || (RivalSpirits.Contains(P_0) && P_0.Id == 3317 && P_0.TalentId == 0)))
		{
			P_0.RabbitEntryUses = ((!spiritState.Died) ? 1 : 2);
			P_0.RabbitEntryLastUseRound = 0u;
		}
	}

	private void VImgvvsRJMB(SpiritState P_0, bool P_1 = true)
	{
		CallbackScope223_0 CS_0024_003C_003E8__locals36 = new CallbackScope223_0();
		CS_0024_003C_003E8__locals36.NfpE62VRKAj = P_0;
		if (P_1)
		{
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.IsOpeningEntry = false;
			P_0.XiaoyuHatThroughRound = 0;
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.FrostSwordIntent = 0;
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.FrostSwordEntrySkillId = 0;
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.FrostSwordComboStart = 0;
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.FrostSwordComboRewardRound = 0;
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.FrostDragonComboStart = 0;
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.FrostDragonComboLength = 0;
		}
		if (P_1)
		{
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.RabbitEntryUses = 0;
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.RabbitEntryLastUseRound = 0u;
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.KsEntryUses = 0;
		}
		CS_0024_003C_003E8__locals36.NfpE62VRKAj.LingLu = 0;
		if (P_1)
		{
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.DaiShanExpelUsed = false;
		}
		buUgvZWdxD3(CS_0024_003C_003E8__locals36.NfpE62VRKAj);
		if (P_1)
		{
			CS_0024_003C_003E8__locals36.Ru3E69N8Hrs = (MySpirits.Contains(CS_0024_003C_003E8__locals36.NfpE62VRKAj) ? MyUin : RivalUin);
			foreach (SpiritState item in from p in MySpirits.Concat(RivalSpirits)
				where p.StageLockTurns > 0 && p.StageLockSourceUin == CS_0024_003C_003E8__locals36.Ru3E69N8Hrs && p.StageLockSourceIndex == CS_0024_003C_003E8__locals36.NfpE62VRKAj.Index
				select p)
			{
				item.StageLockUntilTargetLeaves = true;
			}
		}
		MJpgvjT8gF2(CS_0024_003C_003E8__locals36.NfpE62VRKAj);
		CS_0024_003C_003E8__locals36.NfpE62VRKAj.IntensifyLock = (byte)(State.HolyLocked(MySpirits.Contains(CS_0024_003C_003E8__locals36.NfpE62VRKAj) ? MyUin : RivalUin) ? 255u : 0u);
		CS_0024_003C_003E8__locals36.NfpE62VRKAj.ImmuneStatus = 0;
		CS_0024_003C_003E8__locals36.NfpE62VRKAj.qADgi9r8rml(Array.Empty<SummaryGuardReceipt>());
		if (P_1)
		{
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.HealingRate = null;
		}
		bool flag2;
		bool flag;
		if (P_1)
		{
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.r8GgiCgmaD6();
			GuardState[] array = CS_0024_003C_003E8__locals36.NfpE62VRKAj.GuardEffects.Values.ToArray();
			foreach (GuardState guardState in array)
			{
				if (guardState.SkillId == 2622 && guardState.Active)
				{
					guardState.CountdownUnknown = true;
				}
				flag = !guardState.Permanent;
				if (flag)
				{
					flag2 = guardState.CountdownUnknown;
					if (flag2)
					{
						uint skillId = guardState.SkillId;
						bool flag3 = ((skillId == 2104 || skillId == 2509) ? true : false);
						flag2 = flag3;
					}
					flag = !flag2;
				}
				if (flag && !ControlGuard.KeepsGuardOnLeave(guardState.SkillId))
				{
					guardState.Clear();
				}
			}
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.urqgiRjMxhD();
		}
		SpiritState spiritState = CS_0024_003C_003E8__locals36.NfpE62VRKAj;
		SpiritState spiritState2 = CS_0024_003C_003E8__locals36.NfpE62VRKAj;
		bool flag4 = (CS_0024_003C_003E8__locals36.NfpE62VRKAj.ImmuneExpel = false);
		flag2 = flag4;
		flag4 = (spiritState2.ExtraPp = flag2);
		flag = flag4;
		spiritState.ImmuneDebuff = flag;
		CS_0024_003C_003E8__locals36.NfpE62VRKAj.FieldStatusKnown = false;
		CS_0024_003C_003E8__locals36.NfpE62VRKAj.Shield = 0;
		CS_0024_003C_003E8__locals36.NfpE62VRKAj.Buffs.RemoveAll((BuffInfo x) => x.Id == 10);
		if (HasLingYaPassive(CS_0024_003C_003E8__locals36.NfpE62VRKAj))
		{
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.LingNeng = 0;
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.LingNengCount = 0;
		}
		if (ypXgvI0NJ0Y(CS_0024_003C_003E8__locals36.NfpE62VRKAj))
		{
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.DouQi -= CS_0024_003C_003E8__locals36.NfpE62VRKAj.DouQi / 2;
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.LianYunUses = 0;
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.LianYunLastRound = 0u;
			CS_0024_003C_003E8__locals36.NfpE62VRKAj.NextPiJiaUnconditional = false;
		}
	}

	private void ag8gvBmVrsr(uint P_0)
	{
		foreach (SpiritState item in MySpirits.Concat(RivalSpirits))
		{
			if (!item.gnkgiAfpKVC() && item.SealTurns > 0 && P_0 > item.SealStartRound)
			{
				item.SealTurns--;
			}
		}
		foreach (SpiritState item2 in MySpirits.Concat(RivalSpirits))
		{
			if (item2.SealTurns == 0)
			{
				buUgvZWdxD3(item2);
			}
		}
		foreach (SpiritState item3 in MySpirits.Concat(RivalSpirits))
		{
			if (item3.StageLockTurns > 0 && !item3.StageLockUntilTargetLeaves && P_0 > item3.StageLockStartRound)
			{
				item3.StageLockTurns--;
			}
			if (item3.StageLockTurns == 0)
			{
				MJpgvjT8gF2(item3);
			}
		}
	}

	private static void MJpgvjT8gF2(SpiritState P_0)
	{
		P_0.StageLockTurns = 0;
		uint num = (P_0.StageLockSourceUin = 0u);
		uint stageLockStartRound = num;
		P_0.StageLockStartRound = stageLockStartRound;
		P_0.StageLockSourceIndex = 0;
		P_0.StageLockUntilTargetLeaves = false;
	}

	public SkillCastEvent WithLianYunReadout(SkillCastEvent cast)
	{
		if (cast.SkillId != 3226)
		{
			return cast;
		}
		List<SpiritState> list = jn9gvaKq6ka(cast.CasterUin);
		SpiritState spiritState = ((list != null) ? Find(list, cast.CasterIndex) : null);
		if (spiritState == null || spiritState.LianYunLastRound != cast.Round || spiritState.LianYunUses <= 0)
		{
			if (cast.SkillType == 5 && !cast.HasAffects && !cast.IsMiss)
			{
				return cast with
				{
					IsImplicitExpiry = true
				};
			}
			return cast;
		}
		return cast with
		{
			ImplicitPhase = spiritState.LianYunUses,
			ImplicitContinuation = (spiritState.LianYunUses > 1 || cast.SkillType == 5)
		};
	}

	public SkillCastEvent WithHolyReadout(SkillCastEvent cast)
	{
		ActionHead key = new ActionHead(cast.CasterUin, cast.CasterIndex, 1, 1750u, 0u, 0);
		if (!cast.HolyFieldLock || !EpQgBOEXKXJ.TryGetValue(key, out var value))
		{
			return cast;
		}
		return cast with
		{
			HolyLock = value
		};
	}

	internal static void buUgvZWdxD3(SpiritState P_0)
	{
		P_0.SealTurns = 0;
		P_0.SealStartRound = 0u;
		P_0.TcSgi1d3FT3(P_0: false);
		uint num = (P_0.SealSourceSkill = 0u);
		uint sealSourceUin = num;
		P_0.SealSourceUin = sealSourceUin;
		P_0.SealSourceIndex = 0;
	}

	public bool IsMine(uint uin)
	{
		return uin == MyUin;
	}

	public void ApplyReplaceSpirit(ReplaceSpirit cs)
	{
		if ((cs.Id == MyUin || cs.Id == RivalUin) && cs.OldIndex != cs.NewIndex)
		{
			List<SpiritState> list = jn9gvaKq6ka(cs.Id);
			if (list != null)
			{
				SpiritState spiritState = Find(list, cs.NewIndex);
				if (spiritState != null && spiritState.Id != 0)
				{
					ljmgBrhHfVe[(cs.Id, cs.OldIndex, cs.NewIndex)] = Round + 1;
				}
			}
		}
		List<SpiritState> list2 = jn9gvaKq6ka(cs.Id);
		if (list2 != null)
		{
			int num = (IsMine(cs.Id) ? MyActiveIndex : RivalActiveIndex);
			if (num == cs.OldIndex)
			{
				ActiveCombatPairSnapshot activeCombatPairSnapshot = ActiveCombatPairSnapshot.QBhEPQ62tOZ(Find(list2, cs.OldIndex), Find(list2, cs.NewIndex));
				if (activeCombatPairSnapshot != null)
				{
					activeCombatPairSnapshot.os1EPNNN7Ai(State.HolyLocked(cs.Id));
					QUygB5AfA8x[cs.Id] = (Round + 1, activeCombatPairSnapshot);
				}
			}
		}
		RivalTurnDisplay.Replaced(State, cs);
		LastSpiritChange = cs;
		if (!IsMine(cs.Id))
		{
			bool flag = cs.NewIndex != RivalActiveIndex;
			if (cs.Id == RivalUin)
			{
				_pandoraMechanics.Switched(State, RivalUin, RivalActiveIndex, cs.NewIndex, explicitChange: true);
			}
			SpiritState spiritState2 = Find(RivalSpirits, RivalActiveIndex);
			if (cs.NewIndex != RivalActiveIndex)
			{
				VScgv5xhdwL(spiritState2);
			}
			SpiritState spiritState3 = Find(MySpirits, MyActiveIndex);
			if (spiritState2 != null)
			{
				spiritState2.ZhanYe = 0;
				VImgvvsRJMB(spiritState2, flag);
			}
			if (flag && cs.Id == RivalUin && spiritState2 != null && spiritState3 != null && spiritState3.Hp > 0 && RuleBook.Is(spiritState3, PassiveKind.WuSheng))
			{
				o4mgvnZ8nm3(spiritState2);
			}
			RivalActiveIndex = cs.NewIndex;
			if (cs.Id == RivalUin)
			{
				EQIgBxMGXVt.Es6HPXRrcYh(P_0: false, RivalActive, P_2: true);
			}
			K5dgvq5iltH(Find(RivalSpirits, RivalActiveIndex), flag, Round + 1, (cs.Id == RivalUin) ? spiritState2 : null);
			T4agvCJqAch(P_0: false, spiritState2, Find(RivalSpirits, RivalActiveIndex));
		}
		else
		{
			bool flag2 = cs.NewIndex != MyActiveIndex;
			_pandoraMechanics.Switched(State, MyUin, MyActiveIndex, cs.NewIndex, explicitChange: true);
			SpiritState spiritState4 = Find(MySpirits, MyActiveIndex);
			if (cs.NewIndex != MyActiveIndex)
			{
				VScgv5xhdwL(spiritState4);
			}
			SpiritState spiritState5 = Find(RivalSpirits, RivalActiveIndex);
			if (spiritState4 != null)
			{
				spiritState4.ZhanYe = 0;
				VImgvvsRJMB(spiritState4, flag2);
			}
			if (flag2 && spiritState4 != null && spiritState5 != null && spiritState5.Hp > 0 && RuleBook.Is(spiritState5, PassiveKind.WuSheng))
			{
				o4mgvnZ8nm3(spiritState4);
			}
			MyActiveIndex = cs.NewIndex;
			EQIgBxMGXVt.Es6HPXRrcYh(P_0: true, MyActive, P_2: true);
			K5dgvq5iltH(Find(MySpirits, MyActiveIndex), flag2, Round + 1, spiritState4);
			T4agvCJqAch(P_0: true, spiritState4, Find(MySpirits, MyActiveIndex));
			CanCombat = cs.CanCombat;
			Bar = CombatBar.From(cs.CanCombat);
		}
		List<SpiritState> list3 = jn9gvaKq6ka(cs.Id);
		if (list3 != null)
		{
			UsOgvU8yJEj(Find(list3, cs.NewIndex), cs.BuffVars);
		}
		Sf0gv0hnKXw(Round + 1);
	}

	private static void UsOgvU8yJEj(SpiritState? incoming, IEnumerable<BuffInfo> P_1)
	{
		if (incoming == null || incoming.Id == 0)
		{
			return;
		}
		using IEnumerator<BuffInfo> enumerator = P_1.GetEnumerator();
		while (enumerator.MoveNext())
		{
			CallbackScope231_0 CS_0024_003C_003E8__locals5 = new CallbackScope231_0();
			CS_0024_003C_003E8__locals5.WA4E6saS5b6 = enumerator.Current;
			if (CS_0024_003C_003E8__locals5.WA4E6saS5b6.BuffType == 1 && BuffNames.Status(CS_0024_003C_003E8__locals5.WA4E6saS5b6.Id).Length > 0 && !incoming.Buffs.Any((BuffInfo previous) => previous.Id == CS_0024_003C_003E8__locals5.WA4E6saS5b6.Id))
			{
				incoming.Buffs.Add(CS_0024_003C_003E8__locals5.WA4E6saS5b6);
			}
		}
	}

	private static bool FtugvmAngBl(uint P_0)
	{
		if (P_0 > 429)
		{
			if (P_0 == 1834 || P_0 == 2295 || P_0 - 3616 <= 3)
			{
				goto IL_006a;
			}
		}
		else if (P_0 == 405 || P_0 == 420 || P_0 == 429)
		{
			goto IL_006a;
		}
		return false;
		IL_006a:
		return true;
	}

	private void WLTgvtxdjk3(bool P_0, int P_1, bool P_2)
	{
		if (!P_0)
		{
			State.RivalDancePartners = State.RivalDancePartners.Bind(P_1, P_2);
		}
		else
		{
			State.MyDancePartners = State.MyDancePartners.Bind(P_1, P_2);
		}
		HpTrace?.Invoke($"dance: {(P_0 ? "my" : "rival")} partner -> idx={P_1} ownSide={P_2} round={Round}");
	}

	private static int Kojgvwgrk7l(SpiritState P_0)
	{
		int num = Array.IndexOf(P_0.SkillIds, (ushort)GetPassiveParameter(P_0, "danceSkill", 3615));
		if (num < 0 || num >= P_0.Pps.Length)
		{
			return -1;
		}
		return P_0.Pps[num];
	}

	private void T4agvCJqAch(bool P_0, SpiritState? P_1, SpiritState? P_2)
	{
		if (P_1 == null || P_1 == P_2)
		{
			return;
		}
		(P_0 ? State.RivalDanceHits : State.MyDanceHits).Remove(P_1.Index);
		if (!RuleBook.Is(P_1, PassiveKind.Dance))
		{
			return;
		}
		(P_0 ? State.MyDanceHits : State.RivalDanceHits).Clear();
		if (P_2 != null && P_1.Hp != 0)
		{
			WLTgvtxdjk3(P_0, P_2.Index, P_2: true);
			ushort talentId = P_1.TalentId;
			if (talentId == 0 || talentId == 102)
			{
				P_2.DanceGift = Kojgvwgrk7l(P_1) switch
				{
					2 => 2, 
					1 => 1, 
					_ => 0, 
				};
			}
		}
	}

	private void OnSpiritFaint(bool mine, SpiritState pet)
	{
		OnFrostSwordFaint(mine, pet);
		(mine ? State.RivalDanceHits : State.MyDanceHits).Remove(pet.Index);
		State.MyDancePartners = State.MyDancePartners.OnDeath(pet.Index, mine);
		State.RivalDancePartners = State.RivalDancePartners.OnDeath(pet.Index, !mine);
		if (RuleBook.Is(pet, PassiveKind.Dance))
		{
			if (mine)
			{
				State.MyDancePartners = default(DancePartners);
				State.MyDanceHits.Clear();
			}
			else
			{
				State.RivalDancePartners = default(DancePartners);
				State.RivalDanceHits.Clear();
			}
		}
		pet.DanceGift = 0;
	}

	public static int GuardTurnsOf(string? desc)
	{
		bool flag = false;
		string[] array = null;
		int num = 0;
		Match match = null;
		string value = null;
		while (true)
		{
			IL_02a1:
			int num2;
			if (string.IsNullOrEmpty(desc))
			{
				num2 = 9;
				goto IL_009b;
			}
			string[] array2 = new string[4] { "免疫控制", "防控", "不会被控制", "免疫异常" };
			flag = false;
			array = array2;
			num = 0;
			goto IL_0216;
			IL_009b:
			int num3 = num2;
			while (true)
			{
				switch (num3)
				{
				case 0:
				case 13:
					break;
				case 3:
				case 7:
					return 3;
				case 9:
					return 0;
				default:
					return 0;
				case 5:
				{
					if (int.TryParse(match.Groups[1].Value, out var result) && result > 0 && result <= 9)
					{
						return result;
					}
					goto case 3;
				}
				case 6:
					match = Regex.Match(desc, "(\\d+)\\s*回合");
					if (!match.Success)
					{
						goto case 3;
					}
					goto case 5;
				case 25:
					num = 0;
					goto case 1;
				case 1:
				case 12:
					if (num >= array.Length)
					{
						goto case 6;
					}
					goto case 4;
				case 4:
				case 15:
				{
					string value2 = array[num];
					if (!desc.Contains(value2, StringComparison.Ordinal))
					{
						num++;
						goto case 1;
					}
					goto default;
				}
				case 1006:
					continue;
				case 14:
					goto IL_0216;
				case 2:
					goto IL_0231;
				case 18:
					goto IL_0237;
				case 16:
					goto IL_023f;
				case 17:
					goto IL_025d;
				case 10:
					goto IL_02a1;
				case 8:
					goto end_IL_02a1;
				}
				break;
			}
			goto IL_005d;
			IL_0231:
			return 0;
			IL_0216:
			if (num >= array.Length)
			{
				goto IL_005d;
			}
			goto IL_0237;
			IL_0237:
			value = array[num];
			goto IL_023f;
			IL_023f:
			if (desc.Contains(value, StringComparison.Ordinal))
			{
				flag = true;
				goto IL_005d;
			}
			num++;
			goto IL_0216;
			IL_025d:
			array = new string[6] { "若", "如果", "则", "几率", "时，", "时," };
			num2 = 25;
			goto IL_009b;
			IL_005d:
			if (flag)
			{
				if (desc.Contains("暂时免疫", StringComparison.Ordinal) && !Regex.IsMatch(desc, "[0-9一二三四五六七八九]\\s*回合"))
				{
					break;
				}
				goto IL_025d;
			}
			goto IL_0231;
			end_IL_02a1:
			break;
		}
		return 0;
	}

	public CombatModel()
	{
		_pandoraMechanics = new PandoraMechanics();
		EQIgBxMGXVt = new PurpleDustMechanics();
		_actionRequests = new BattleActionRequestTracker();
		ljmgBrhHfVe = new Dictionary<(uint, int, int), uint>();
		QUygB5AfA8x = new Dictionary<uint, (uint, ActiveCombatPairSnapshot)>();
		aF1gBLClbPu = new HashSet<ActionHead>();
		oBogB8KOsrI = new HashSet<ActionHead>();
		EpQgBOEXKXJ = new Dictionary<ActionHead, HolyLockReadout>();
		aEcgBDXc1kA = new HashSet<ActionHead>();
		PxigBJeTO05 = new HashSet<(uint, byte, uint)>();
		KIrgBdULQyP = new HashSet<(uint, byte, uint)>();
		lmDgBYbGIHC = new Dictionary<(uint, byte, uint), bool>();
		drvgBet0ITB = new HashSet<(uint, byte)>();
		this.State = new BattleState();
		this.HasEnemyBenchDamage = BenchDamageSourceCatalog.fSPgagldZUx;
		MUkgBV59ErZ = new Dictionary<bool, CharmPresence>();
		_lastAckRoundBySlot = new Dictionary<(byte, int), uint>();
		_lastPpReportRound = new uint[2, 7, 4];
		OiFgBBglWpH = new HashSet<uint>();
		t1rgBjH1dof = new Dictionary<uint, (AttackResInfo, int)>();
		gIMgBZRUE4B = new Dictionary<(uint, int), (uint, uint)>();
		cPUgBUWp31w = new Dictionary<uint, (byte, uint, byte)>();
		O4BgBmPL5DE = new HashSet<(uint, byte)>();
		xZlgBtfb9r7 = new HashSet<(uint, byte)>();
		rODgBCMeVm8 = new Dictionary<uint, string>();
		u5cgBhFUDAv = new HashSet<(string, uint, int, ushort)>();
	}

	[CompilerGenerated]
	private void xwEgvXyM0Is(SpiritState? P_0, uint P_1, byte? P_2, ushort P_3, byte P_4, byte P_5, byte P_6, ushort P_7)
	{
		if (P_0 == null)
		{
			return;
		}
		if (State.HolyLocked(P_1))
		{
			P_2 = byte.MaxValue;
		}
		if (P_2.HasValue)
		{
			byte valueOrDefault = P_2.GetValueOrDefault();
			if (P_0.IntensifyLock != 0 || valueOrDefault != 0)
			{
				MJpgvjT8gF2(P_0);
			}
			P_0.IntensifyLock = valueOrDefault;
		}
		P_0.ImmuneStatus = P_3;
		P_0.ImmuneDebuff = P_4 != 0;
		P_0.ExtraPp = P_5 != 0;
		P_0.ImmuneExpel = P_6 != 0;
		P_0.FieldStatusKnown = true;
		P_0.Shield = P_7;
	}

	static CombatModel()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}

