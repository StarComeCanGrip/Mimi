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

public sealed class DawnGuardMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint BD2En3amVhj = P_0;

		[CompilerGenerated]
		private byte PnDEnV6A8lu = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint tUMEneqAWQR()
		{
			return BD2En3amVhj;
		}

		[SpecialName]
		[CompilerGenerated]
		public void amXEnintqMN(uint P_0)
		{
			BD2En3amVhj = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte T4xEn7DZ1Ix()
		{
			return PnDEnV6A8lu;
		}

		[SpecialName]
		[CompilerGenerated]
		public void IUaEnncE1xj(byte P_0)
		{
			PnDEnV6A8lu = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (cwmEnYetyAS(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool cwmEnYetyAS(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(tUMEneqAWQR().ToString());
			P_0.Append(", Index = ");
			P_0.Append(T4xEn7DZ1Ix().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(BD2En3amVhj) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(PnDEnV6A8lu);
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
			if (EqualityComparer<uint>.Default.Equals(BD2En3amVhj, P_0.BD2En3amVhj))
			{
				return EqualityComparer<byte>.Default.Equals(PnDEnV6A8lu, P_0.PnDEnV6A8lu);
			}
			return false;
		}

		[CompilerGenerated]
		public void fXgEn4rVNMH(out uint P_0, out byte P_1)
		{
			P_0 = tUMEneqAWQR();
			P_1 = T4xEn7DZ1Ix();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct ActionKey : IEquatable<ActionKey>
	{
		[CompilerGenerated]
		private readonly Pet oI8EntolDRB;

		[CompilerGenerated]
		private readonly byte tdMEnwOQIIW;

		[CompilerGenerated]
		private uint LEUEnCBZJDw;

		public Pet Pet
		{
			[CompilerGenerated]
			get
			{
				return oI8EntolDRB;
			}
			[CompilerGenerated]
			init
			{
				oI8EntolDRB = value;
			}
		}

		public byte Type
		{
			[CompilerGenerated]
			get
			{
				return tdMEnwOQIIW;
			}
			[CompilerGenerated]
			init
			{
				tdMEnwOQIIW = value;
			}
		}

		public ActionKey(Pet P_0, byte P_1, uint P_2)
		{
			oI8EntolDRB = P_0;
			tdMEnwOQIIW = P_1;
			LEUEnCBZJDw = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint C2UEnZgT3qb()
		{
			return LEUEnCBZJDw;
		}

		[SpecialName]
		[CompilerGenerated]
		public void GgYEnURYK7r(uint P_0)
		{
			LEUEnCBZJDw = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ActionKey");
			stringBuilder.Append(" { ");
			if (j2vEnIIyvtG(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool j2vEnIIyvtG(StringBuilder P_0)
		{
			P_0.Append("Pet = ");
			P_0.Append(Pet.ToString());
			P_0.Append(", Type = ");
			P_0.Append(Type.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(C2UEnZgT3qb().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(ActionKey P_0, ActionKey P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(ActionKey P_0, ActionKey P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (EqualityComparer<Pet>.Default.GetHashCode(oI8EntolDRB) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(tdMEnwOQIIW)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(LEUEnCBZJDw);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is ActionKey)
			{
				return Equals((ActionKey)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(ActionKey P_0)
		{
			if (EqualityComparer<Pet>.Default.Equals(oI8EntolDRB, P_0.oI8EntolDRB) && EqualityComparer<byte>.Default.Equals(tdMEnwOQIIW, P_0.tdMEnwOQIIW))
			{
				return EqualityComparer<uint>.Default.Equals(LEUEnCBZJDw, P_0.LEUEnCBZJDw);
			}
			return false;
		}

		[CompilerGenerated]
		public void MMZEnWHhD8t(out Pet P_0, out byte P_1, out uint P_2)
		{
			P_0 = Pet;
			P_1 = Type;
			P_2 = C2UEnZgT3qb();
		}

		static ActionKey()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class GuardSlotState
	{
		public byte EknEnXW6ipr;

		public byte KUdEnRrp1Op;

		public bool dDwEnQtFbst;

		public bool ugYEnNqe3Xw;

		static GuardSlotState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class GuardCountObservation
	{
		public int? OKTEn9J6Y22;

		public int? TIYEnkwbHWf;

		public uint Fh0EnpSD4RM;

		static GuardCountObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class GuardActionObservation
	{
		public required ActionKey XG0EnTuGhpV;

		public int oMaEnAYfi4E;

		public bool Y3jEn1MVHsT;

		public bool gdREnfMI9Dy;

		public bool twHEnzvy0ht;

		public bool WKvEab6cnr2;

		public int? A0nEaytHvu0;

		public uint LQlEagEHUMD;

		static GuardActionObservation()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Transition : IEquatable<Transition>
	{

		[CompilerGenerated]
		private Type vnAEaPqM1Fa
		{
			[CompilerGenerated]
			get
			{
				return typeof(Transition);
			}
		}

		public Pet Pet { get; init; }

		[CompilerGenerated]
		private GuardActionObservation Sg7EaYDSG1V;

		[CompilerGenerated]
		private int bwBEa4koQLj;

		[CompilerGenerated]
		private bool SAREaeGmb3X;

		[CompilerGenerated]
		private bool WF1EaiBt8RU;

		public Transition(Pet P_0, GuardActionObservation P_1, int P_2, bool P_3, bool P_4)
		{
			this.Pet = P_0;
			Sg7EaYDSG1V = P_1;
			bwBEa4koQLj = P_2;
			SAREaeGmb3X = P_3;
			WF1EaiBt8RU = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public GuardActionObservation xoKEaoVZ4NF()
		{
			return Sg7EaYDSG1V;
		}

		[SpecialName]
		[CompilerGenerated]
		public void rLmEaMm4aey(GuardActionObservation P_0)
		{
			Sg7EaYDSG1V = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int gOmEaxFNKOs()
		{
			return bwBEa4koQLj;
		}

		[SpecialName]
		[CompilerGenerated]
		public void SRHEacNbD2N(int P_0)
		{
			bwBEa4koQLj = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool HRhEa5gP3mK()
		{
			return SAREaeGmb3X;
		}

		[SpecialName]
		[CompilerGenerated]
		public void sNREaLOkvQc(bool P_0)
		{
			SAREaeGmb3X = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool WhfEaOxSQVL()
		{
			return WF1EaiBt8RU;
		}

		[SpecialName]
		[CompilerGenerated]
		public void j7LEaDUcsb4(bool P_0)
		{
			WF1EaiBt8RU = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Transition");
			stringBuilder.Append(" { ");
			if (oaJEa05FDTf(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool oaJEa05FDTf(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Pet = ");
			P_0.Append(Pet.ToString());
			P_0.Append(", Action = ");
			P_0.Append(xoKEaoVZ4NF());
			P_0.Append(", Order = ");
			P_0.Append(gOmEaxFNKOs().ToString());
			P_0.Append(", Enter = ");
			P_0.Append(HRhEa5gP3mK().ToString());
			P_0.Append(", Exit = ");
			P_0.Append(WhfEaOxSQVL().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Transition? P_0, Transition? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Transition? P_0, Transition? P_1)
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
			return ((((EqualityComparer<Type>.Default.GetHashCode(vnAEaPqM1Fa) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Pet)) * -1521134295 + EqualityComparer<GuardActionObservation>.Default.GetHashCode(Sg7EaYDSG1V)) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(bwBEa4koQLj)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(SAREaeGmb3X)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(WF1EaiBt8RU);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Transition);
		}

		[CompilerGenerated]
		public bool Equals(Transition? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && vnAEaPqM1Fa == P_0.vnAEaPqM1Fa && EqualityComparer<Pet>.Default.Equals(this.Pet, P_0.Pet) && EqualityComparer<GuardActionObservation>.Default.Equals(Sg7EaYDSG1V, P_0.Sg7EaYDSG1V) && EqualityComparer<int>.Default.Equals(bwBEa4koQLj, P_0.bwBEa4koQLj) && EqualityComparer<bool>.Default.Equals(SAREaeGmb3X, P_0.SAREaeGmb3X))
				{
					return EqualityComparer<bool>.Default.Equals(WF1EaiBt8RU, P_0.WF1EaiBt8RU);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Transition xGjEaE6VkQR()
		{
			return new Transition(this);
		}

		[CompilerGenerated]
		private Transition(Transition P_0)
		{
			this.Pet = P_0.Pet;
			Sg7EaYDSG1V = P_0.Sg7EaYDSG1V;
			bwBEa4koQLj = P_0.bwBEa4koQLj;
			SAREaeGmb3X = P_0.SAREaeGmb3X;
			WF1EaiBt8RU = P_0.WF1EaiBt8RU;
		}

		[CompilerGenerated]
		public void ItnEauKISYs(out Pet P_0, out GuardActionObservation P_1, out int P_2, out bool P_3, out bool P_4)
		{
			P_0 = Pet;
			P_1 = xoKEaoVZ4NF();
			P_2 = gOmEaxFNKOs();
			P_3 = HRhEa5gP3mK();
			P_4 = WhfEaOxSQVL();
		}

		static Transition()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope45_0
	{
		public AttackResInfo w97EaXInf1n;

		public Pet PqEEaRmrc9h;

		public int KleEaQV2198;

		static CallbackScope45_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope47_0
	{
		public FightResult OXCEa2yLJkg;

		static CallbackScope47_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class PetsIterator : IEnumerable<(Pet Pet, SpiritState Spirit)>, IEnumerable, IEnumerator<(Pet Pet, SpiritState Spirit)>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private (Pet Pet, SpiritState Spirit) _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		public DawnGuardMechanics _003C_003E4__this;

		private List<SpiritState>.Enumerator _003C_003E7__wrap1;

		(Pet Pet, SpiritState Spirit) IEnumerator<(Pet Pet, SpiritState Spirit)>.Current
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
		public PetsIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			switch (_003C_003E1__state)
			{
			case -2:
			case -1:
			case 0:
				break;
			case -3:
			case 1:
				try
				{
					break;
				}
				finally
				{
					_003C_003Em__Finally1();
				}
			case -4:
			case 2:
				try
				{
					break;
				}
				finally
				{
					_003C_003Em__Finally2();
				}
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				DawnGuardMechanics dawnGuardMechanics = _003C_003E4__this;
				SpiritState current2;
				switch (num)
				{
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = dawnGuardMechanics.CIigRQnB1Om.MySpirits.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0127;
				case 2:
					_003C_003E1__state = -4;
					goto IL_013c;
				case 1:
					_003C_003E1__state = -3;
					goto IL_0127;
				default:
					{
						return false;
					}
					IL_0127:
					if (_003C_003E7__wrap1.MoveNext())
					{
						SpiritState current = _003C_003E7__wrap1.Current;
						_003C_003E2__current = (Pet: new Pet(dawnGuardMechanics.CIigRQnB1Om.MyUin, (byte)current.Index), Spirit: current);
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = default(List<SpiritState>.Enumerator);
					_003C_003E7__wrap1 = dawnGuardMechanics.CIigRQnB1Om.RivalSpirits.GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_013c;
					IL_013c:
					if (!_003C_003E7__wrap1.MoveNext())
					{
						_003C_003Em__Finally2();
						_003C_003E7__wrap1 = default(List<SpiritState>.Enumerator);
						return false;
					}
					current2 = _003C_003E7__wrap1.Current;
					_003C_003E2__current = (Pet: new Pet(dawnGuardMechanics.CIigRQnB1Om.RivalUin, (byte)current2.Index), Spirit: current2);
					_003C_003E1__state = 2;
					return true;
				}
			}
			catch
			{
				((IDisposable)this).Dispose();
				throw;
			}
		}

		bool IEnumerator.MoveNext()
		{
			return MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1).Dispose();
		}

		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<(Pet Pet, SpiritState Spirit)> IEnumerable<(Pet Pet, SpiritState Spirit)>.GetEnumerator()
		{
			PetsIterator result;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				result = this;
			}
			else
			{
				result = new PetsIterator(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			return result;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<(Pet, SpiritState)>)this).GetEnumerator();
		}

		static PetsIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint Species = 2585u;

	public const uint Cloud = 2103u;

	public const uint Dawn = 2104u;

	public const int Form = 12091;

	private readonly CombatModel CIigRQnB1Om;

	private readonly Dictionary<Pet, GuardSlotState> cMngRNtN5v5;

	private readonly Dictionary<Pet, GuardCountObservation> yA6gR2MuoyH;

	private readonly Dictionary<uint, byte> SfmgR9boxxj;

	private readonly Dictionary<Pet, uint> ImfgRkvySQ6;

	private readonly Dictionary<ActionKey, GuardActionObservation> GhugRpYnuxy;

	private readonly Dictionary<uint, ActionKey> FFVgRsoCyRf;

	private readonly List<Transition> sSqgRTE86pA;

	private readonly HashSet<string> jHOgRASTyEc;

	private readonly HashSet<string> XIJgR1LJji3;

	private uint A42gRfEZop7;

	private int nLZgRzpb0Qx;

	private bool GGwgQbPYuey;

	private bool O8ZgQy16IYZ;

	public DawnGuardMechanics(CombatModel model)
	{
		cMngRNtN5v5 = new Dictionary<Pet, GuardSlotState>();
		yA6gR2MuoyH = new Dictionary<Pet, GuardCountObservation>();
		SfmgR9boxxj = new Dictionary<uint, byte>();
		ImfgRkvySQ6 = new Dictionary<Pet, uint>();
		GhugRpYnuxy = new Dictionary<ActionKey, GuardActionObservation>();
		FFVgRsoCyRf = new Dictionary<uint, ActionKey>();
		sSqgRTE86pA = new List<Transition>();
		jHOgRASTyEc = new HashSet<string>(StringComparer.Ordinal);
		XIJgR1LJji3 = new HashSet<string>(StringComparer.Ordinal);
		CIigRQnB1Om = model;
	}

	private bool OgOgRnRZ6NX(uint P_0)
	{
		if (P_0 == 0)
		{
			return false;
		}
		if (P_0 != CIigRQnB1Om.MyUin)
		{
			return P_0 == CIigRQnB1Om.RivalUin;
		}
		return true;
	}

	private List<SpiritState>? WSsgRa1nSbm(uint P_0)
	{
		if (P_0 != CIigRQnB1Om.MyUin)
		{
			if (P_0 != CIigRQnB1Om.RivalUin)
			{
				return null;
			}
			return CIigRQnB1Om.RivalSpirits;
		}
		return CIigRQnB1Om.MySpirits;
	}

	private SpiritState? ujNgR30PwRM(Pet P_0)
	{
		List<SpiritState> list = WSsgRa1nSbm(P_0.tUMEneqAWQR());
		if (list == null)
		{
			return null;
		}
		return BattleState.Find(list, P_0.T4xEn7DZ1Ix());
	}

	private bool yiggRVn8PDD(Pet P_0)
	{
		SpiritState spiritState = ujNgR30PwRM(P_0);
		if (spiritState != null && spiritState.Id != 0)
		{
			if (spiritState.Id != 2585)
			{
				return spiritState.SkillIds.Any((ushort id) => (uint)(id - 2103) <= 1u);
			}
			return true;
		}
		return false;
	}

	[IteratorStateMachine(typeof(PetsIterator))]
	private IEnumerable<(Pet, SpiritState)> cSqgRly65Ft()
	{
		//yield-return decompiler failed: Unknown state transition in _003C_003Em__Finally2 at IL_0005
		return new PetsIterator(-2)
		{
			_003C_003E4__this = this
		};
	}

	private GuardSlotState? xPKgRIEsF4B(Pet P_0)
	{
		if (yiggRVn8PDD(P_0))
		{
			if (!cMngRNtN5v5.TryGetValue(P_0, out var value))
			{
				Dictionary<Pet, GuardSlotState> dictionary = cMngRNtN5v5;
				value = (dictionary[P_0] = new GuardSlotState
				{
					EknEnXW6ipr = (byte)(O8ZgQy16IYZ ? 1u : 3u),
					KUdEnRrp1Op = (byte)(O8ZgQy16IYZ ? 1u : 3u),
					dDwEnQtFbst = !O8ZgQy16IYZ,
					ugYEnNqe3Xw = !O8ZgQy16IYZ
				});
			}
			yA6gR2MuoyH.TryAdd(P_0, new GuardCountObservation());
			return value;
		}
		return null;
	}

	public void Reset()
	{
		cMngRNtN5v5.Clear();
		yA6gR2MuoyH.Clear();
		SfmgR9boxxj.Clear();
		ImfgRkvySQ6.Clear();
		GhugRpYnuxy.Clear();
		FFVgRsoCyRf.Clear();
		sSqgRTE86pA.Clear();
		jHOgRASTyEc.Clear();
		XIJgR1LJji3.Clear();
		A42gRfEZop7 = 0u;
		nLZgRzpb0Qx = 0;
		GGwgQbPYuey = true;
		O8ZgQy16IYZ = CIigRQnB1Om.StartedAt != default(DateTime) && CIigRQnB1Om.Round == 0;
		foreach (var (pet, spiritState) in cSqgRly65Ft())
		{
			if (xPKgRIEsF4B(pet) != null && O8ZgQy16IYZ && spiritState.PpKnown)
			{
				int num = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == 2104);
				int num2 = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == 2103);
				if (num >= 0)
				{
					yA6gR2MuoyH[pet].OKTEn9J6Y22 = spiritState.Pps[num];
				}
				if (num2 >= 0)
				{
					yA6gR2MuoyH[pet].TIYEnkwbHWf = spiritState.Pps[num2];
				}
			}
		}
		SfmgR9boxxj[CIigRQnB1Om.MyUin] = (byte)CIigRQnB1Om.MyActiveIndex;
		SfmgR9boxxj[CIigRQnB1Om.RivalUin] = (byte)CIigRQnB1Om.RivalActiveIndex;
	}

	private void S7DgRW2tJT6(uint P_0, byte P_1, byte P_2)
	{
		bool flag = !OgOgRnRZ6NX(P_0);
		if (!flag)
		{
			bool flag2 = ((P_2 < 1 || P_2 > 6) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			SpiritState spiritState = ujNgR30PwRM(new Pet(P_0, P_2));
			if (spiritState != null && spiritState.Id != 0 && P_1 != P_2)
			{
				ImfgRkvySQ6[new Pet(P_0, P_1)] = Math.Max(A42gRfEZop7, CIigRQnB1Om.Round) + 1;
				ImfgRkvySQ6.Remove(new Pet(P_0, P_2));
				SfmgR9boxxj[P_0] = P_2;
				xPKgRIEsF4B(new Pet(P_0, P_2));
				R0ngRConnnD();
			}
		}
	}

	public void OnReplace(ReplaceSpirit change)
	{
		if (!GGwgQbPYuey)
		{
			Reset();
		}
		S7DgRW2tJT6(change.Id, change.OldIndex, change.NewIndex);
		CxtgRRLKWOK();
	}

	private bool qopgRq4yYdw(Pet P_0)
	{
		if (ImfgRkvySQ6.ContainsKey(P_0))
		{
			return SfmgR9boxxj.GetValueOrDefault(P_0.tUMEneqAWQR()) != P_0.T4xEn7DZ1Ix();
		}
		return false;
	}

	internal byte aR1gRv7kGm5(uint P_0)
	{
		return SfmgR9boxxj.GetValueOrDefault(P_0);
	}

	private static bool opSgRB8lNtM(SpiritProps P_0)
	{
		if (P_0.Pa == 0 && P_0.Pd == 0 && P_0.Ma == 0 && P_0.Md == 0 && P_0.Ve == 0 && P_0.Sp == 0 && P_0.Dp == 0)
		{
			return P_0.Crit != 0;
		}
		return true;
	}

	private static bool b74gRjlqP7a(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any((AttackAffect af) => af.HpVar.HitTimes > 0 || (!af.IsPp && af.HpVar.HpV != 0) || opSgRB8lNtM(af.ProVars) || af.BuffVars.Count > 0 || af.ImmunityVars.Count > 0);
		}
		return true;
	}

	private static bool Wi1gRZ3quQ9(uint P_0, CombatCatalog? P_1)
	{
		if (P_0 > 2624)
		{
			if (P_0 > 3491)
			{
				if (P_0 == 3768 || P_0 == 3911 || P_0 == 3971)
				{
					goto IL_00da;
				}
			}
			else if (P_0 == 3268 || P_0 == 3491)
			{
				goto IL_00da;
			}
		}
		else if (P_0 <= 2106)
		{
			if (P_0 == 2103 || P_0 == 2106)
			{
				goto IL_00da;
			}
		}
		else if (P_0 == 2434 || P_0 == 2624)
		{
			goto IL_00da;
		}
		bool flag = false;
		goto IL_00de;
		IL_00de:
		if (flag)
		{
			return true;
		}
		string text = P_1?.Skill(P_0)?.Description;
		if (text == null)
		{
			return false;
		}
		if (!text.Contains("连续", StringComparison.Ordinal))
		{
			return text.Contains("额外发动", StringComparison.Ordinal);
		}
		return true;
		IL_00da:
		flag = true;
		goto IL_00de;
	}

	private static bool enigRUYyhcA(uint P_0, CombatCatalog? P_1)
	{
		CombatSkill combatSkill = P_1?.Skill(P_0);
		if (combatSkill != null)
		{
			return combatSkill.SuperFormId == 12091;
		}
		return true;
	}

	internal static bool? McDgRmMJH3j(AttackResInfo P_0, CombatCatalog? cat)
	{
		if (P_0 != null)
		{
			byte skillType = P_0.SkillType;
			if (skillType == 1 || skillType == 5)
			{
				switch (P_0.SkillId)
				{
				case 2104u:
				{
					byte superformType = P_0.SuperformType;
					if ((superformType == 1 || superformType == 3) && enigRUYyhcA(2104u, cat))
					{
						return true;
					}
					break;
				}
				case 2103u:
				{
					byte superformType = P_0.SuperformType;
					if ((superformType != 2 && superformType != 4) || !enigRUYyhcA(2103u, cat))
					{
						break;
					}
					return false;
				}
				}
			}
		}
		return null;
	}

	private int? gA7gRtFfvcm(Pet P_0, uint P_1)
	{
		if (!yA6gR2MuoyH.TryGetValue(P_0, out var value))
		{
			return null;
		}
		if (P_1 != 2104)
		{
			return value.TIYEnkwbHWf;
		}
		return value.OKTEn9J6Y22;
	}

	private int? mNfgRwNpjVF(AttackResInfo P_0, Pet P_1)
	{
		CallbackScope45_0 CS_0024_003C_003E8__locals11 = new CallbackScope45_0();
		CS_0024_003C_003E8__locals11.w97EaXInf1n = P_0;
		CS_0024_003C_003E8__locals11.PqEEaRmrc9h = P_1;
		SpiritState spiritState = ujNgR30PwRM(CS_0024_003C_003E8__locals11.PqEEaRmrc9h);
		if (spiritState == null)
		{
			return null;
		}
		CS_0024_003C_003E8__locals11.KleEaQV2198 = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == CS_0024_003C_003E8__locals11.w97EaXInf1n.SkillId);
		if (CS_0024_003C_003E8__locals11.KleEaQV2198 < 0)
		{
			return null;
		}
		byte[] array = (from af in CS_0024_003C_003E8__locals11.w97EaXInf1n.AttackAffects
			where af.Id == CS_0024_003C_003E8__locals11.PqEEaRmrc9h.tUMEneqAWQR() && af.Index == CS_0024_003C_003E8__locals11.PqEEaRmrc9h.T4xEn7DZ1Ix() && af.IsPp && CS_0024_003C_003E8__locals11.KleEaQV2198 < af.PpVar.Length
			select af.PpVar[CS_0024_003C_003E8__locals11.KleEaQV2198]).Distinct().ToArray();
		if (array.Length != 1)
		{
			return null;
		}
		return array[0];
	}

	private void R0ngRConnnD()
	{
		foreach (GuardCountObservation value in yA6gR2MuoyH.Values)
		{
			value.TIYEnkwbHWf = null;
			value.Fh0EnpSD4RM++;
		}
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		CallbackScope47_0 CS_0024_003C_003E8__locals8 = new CallbackScope47_0();
		CS_0024_003C_003E8__locals8.OXCEa2yLJkg = result;
		if (CS_0024_003C_003E8__locals8.OXCEa2yLJkg.Round < A42gRfEZop7 || CS_0024_003C_003E8__locals8.OXCEa2yLJkg.Round < CIigRQnB1Om.Round)
		{
			return;
		}
		if (!GGwgQbPYuey)
		{
			Reset();
		}
		if (A42gRfEZop7 != CS_0024_003C_003E8__locals8.OXCEa2yLJkg.Round)
		{
			if (CS_0024_003C_003E8__locals8.OXCEa2yLJkg.Round > A42gRfEZop7 + 1)
			{
				O8ZgQy16IYZ = false;
				foreach (GuardSlotState value3 in cMngRNtN5v5.Values)
				{
					value3.EknEnXW6ipr = 3;
					value3.dDwEnQtFbst = (value3.ugYEnNqe3Xw = true);
				}
				foreach (GuardCountObservation value4 in yA6gR2MuoyH.Values)
				{
					value4.OKTEn9J6Y22 = null;
				}
				R0ngRConnnD();
			}
			A42gRfEZop7 = CS_0024_003C_003E8__locals8.OXCEa2yLJkg.Round;
			nLZgRzpb0Qx = 0;
			GhugRpYnuxy.Clear();
			FFVgRsoCyRf.Clear();
			sSqgRTE86pA.Clear();
			jHOgRASTyEc.Clear();
			XIJgR1LJji3.Clear();
			foreach (GuardSlotState value5 in cMngRNtN5v5.Values)
			{
				value5.KUdEnRrp1Op = value5.EknEnXW6ipr;
			}
			Pet[] array = ImfgRkvySQ6.Where(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Value < CS_0024_003C_003E8__locals8.OXCEa2yLJkg.Round;
			}).Select(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Key;
			}).ToArray();
			foreach (Pet key in array)
			{
				ImfgRkvySQ6.Remove(key);
			}
		}
		foreach (FightBlock block in CS_0024_003C_003E8__locals8.OXCEa2yLJkg.Blocks)
		{
			if (block.Value is BuffAffect)
			{
				R0ngRConnnD();
				continue;
			}
			if (!(block.Value is AttackResInfo attackResInfo) || !OgOgRnRZ6NX(attackResInfo.OffenseId) || !jHOgRASTyEc.Add(JsonSerializer.Serialize(attackResInfo)))
			{
				continue;
			}
			nLZgRzpb0Qx++;
			Pet pet = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
			bool flag = qopgRq4yYdw(pet);
			bool? flag2 = (flag ? ((bool?)null) : McDgRmMJH3j(attackResInfo, cat));
			bool? flag3 = flag2;
			bool valueOrDefault = flag3 == true;
			bool flag4 = flag3 == false;
			bool flag5 = b74gRjlqP7a(attackResInfo) || valueOrDefault || flag4;
			ActionKey actionKey = new ActionKey(pet, attackResInfo.SkillType, attackResInfo.SkillId);
			GuardActionObservation value = null;
			bool flag6 = !flag;
			byte skillType;
			if (flag6)
			{
				skillType = attackResInfo.SkillType;
				bool flag7 = ((skillType == 1 || skillType == 5) ? true : false);
				flag6 = flag7;
			}
			bool flag8 = flag6;
			if (flag8)
			{
				uint skillId = attackResInfo.SkillId;
				bool flag7 = skillId - 2103 <= 1;
				flag8 = flag7;
			}
			GuardSlotState guardSlotState;
			bool flag9;
			bool flag10;
			if (flag8)
			{
				guardSlotState = xPKgRIEsF4B(pet);
				if (guardSlotState != null)
				{
					if (!GhugRpYnuxy.TryGetValue(actionKey, out value))
					{
						Dictionary<ActionKey, GuardActionObservation> ghugRpYnuxy = GhugRpYnuxy;
						value = (ghugRpYnuxy[actionKey] = new GuardActionObservation
						{
							XG0EnTuGhpV = actionKey
						});
					}
					int num2 = ((flag5 && !value.Y3jEn1MVHsT) ? 1 : 0);
					int? a0nEaytHvu = gA7gRtFfvcm(pet, attackResInfo.SkillId);
					int? num3 = mNfgRwNpjVF(attackResInfo, pet);
					if (num2 != 0)
					{
						value.oMaEnAYfi4E = nLZgRzpb0Qx;
						value.A0nEaytHvu0 = a0nEaytHvu;
						value.LQlEagEHUMD = yA6gR2MuoyH[pet].Fh0EnpSD4RM;
						value.twHEnzvy0ht = O8ZgQy16IYZ && ((attackResInfo.SkillId == 2104) ? (!guardSlotState.dDwEnQtFbst) : (!guardSlotState.ugYEnNqe3Xw));
					}
					flag9 = flag5 && a0nEaytHvu.HasValue && a0nEaytHvu.GetValueOrDefault() > 0 && num3.HasValue && num3.Value < a0nEaytHvu.Value;
					if (value.Y3jEn1MVHsT && !flag5)
					{
						int? a0nEaytHvu2 = value.A0nEaytHvu0;
						if (a0nEaytHvu2.HasValue && a0nEaytHvu2.GetValueOrDefault() > 0 && num3.HasValue && num3.Value < value.A0nEaytHvu0.Value)
						{
							flag10 = attackResInfo.SkillId == 2104 || value.LQlEagEHUMD + 1 == yA6gR2MuoyH[pet].Fh0EnpSD4RM;
							goto IL_0771;
						}
					}
					flag10 = false;
					goto IL_0771;
				}
			}
			int num4 = ((!flag && attackResInfo.SkillType == 1) ? 1 : 0);
			if ((num4 & (flag5 ? 1 : 0)) != 0 && !Wi1gRZ3quQ9(attackResInfo.SkillId, cat))
			{
				object obj = cat?.Skill(attackResInfo.SkillId);
				if (obj != null)
				{
					FFVgRsoCyRf.TryAdd(attackResInfo.OffenseId, actionKey);
					goto IL_0908;
				}
			}
			skillType = attackResInfo.SkillType;
			if (skillType >= 2 && skillType <= 4)
			{
				SpiritState spiritState = ujNgR30PwRM(pet);
				if (spiritState != null && spiritState.Id != 0)
				{
					FFVgRsoCyRf.TryAdd(attackResInfo.OffenseId, actionKey);
				}
			}
			goto IL_0908;
			IL_0771:
			value.WKvEab6cnr2 |= flag9 || flag10;
			value.Y3jEn1MVHsT |= flag5;
			value.gdREnfMI9Dy |= attackResInfo.IsMiss;
			int num5 = ((valueOrDefault || flag4 || value.WKvEab6cnr2) ? 1 : (value.twHEnzvy0ht ? 1 : 0));
			bool flag11 = (byte)num5 != 0;
			int num6 = ((attackResInfo.SkillType == 1 && value.Y3jEn1MVHsT && !value.gdREnfMI9Dy) ? 1 : 0);
			if ((num6 & (flag11 ? 1 : 0)) != 0)
			{
				FFVgRsoCyRf.TryAdd(attackResInfo.OffenseId, actionKey);
			}
			if (flag5)
			{
				if (attackResInfo.SkillId == 2104)
				{
					guardSlotState.dDwEnQtFbst = true;
				}
				else
				{
					guardSlotState.ugYEnNqe3Xw = true;
				}
				if (flag4)
				{
					guardSlotState.dDwEnQtFbst = true;
				}
				sSqgRTE86pA.Add(new Transition(pet, value, nLZgRzpb0Qx, valueOrDefault, flag4));
			}
			goto IL_0908;
			IL_0908:
			if (attackResInfo.SkillType == 2)
			{
				uint skillId = attackResInfo.SkillId;
				if (skillId >= 1 && skillId <= 6)
				{
					S7DgRW2tJT6(attackResInfo.OffenseId, attackResInfo.OffenseIndex, (byte)attackResInfo.SkillId);
				}
			}
			if (flag5)
			{
				R0ngRConnnD();
				if (attackResInfo.SkillId == 2104 && yA6gR2MuoyH.TryGetValue(pet, out var value2))
				{
					value2.OKTEn9J6Y22 = null;
				}
			}
			CDhgRhuNkOk(attackResInfo);
		}
		CxtgRRLKWOK();
		trace?.Invoke($"dawn-guard round={A42gRfEZop7} tracked={cMngRNtN5v5.Count}");
	}

	private void CDhgRhuNkOk(AttackResInfo P_0)
	{
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (!attackAffect.IsPp || attackAffect.PpVar.Length < 4 || !OgOgRnRZ6NX(attackAffect.Id))
			{
				continue;
			}
			Pet pet = new Pet(attackAffect.Id, attackAffect.Index);
			if (xPKgRIEsF4B(pet) == null)
			{
				continue;
			}
			SpiritState spiritState = ujNgR30PwRM(pet);
			if (spiritState != null && XIJgR1LJji3.Add(JsonSerializer.Serialize(new { P_0.OffenseId, P_0.OffenseIndex, P_0.SkillType, P_0.SkillId, attackAffect.Id, attackAffect.Index, attackAffect.PpVar })))
			{
				int num = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == 2104);
				int num2 = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == 2103);
				if (num >= 0)
				{
					yA6gR2MuoyH[pet].OKTEn9J6Y22 = attackAffect.PpVar[num];
				}
				if (num2 >= 0)
				{
					yA6gR2MuoyH[pet].TIYEnkwbHWf = attackAffect.PpVar[num2];
				}
			}
		}
	}

	private bool cY3gRX4sBjG(GuardActionObservation P_0)
	{
		if (P_0.XG0EnTuGhpV.Type == 1 && P_0.Y3jEn1MVHsT && !P_0.gdREnfMI9Dy && FFVgRsoCyRf.TryGetValue(P_0.XG0EnTuGhpV.Pet.tUMEneqAWQR(), out var value))
		{
			return value == P_0.XG0EnTuGhpV;
		}
		return false;
	}

	private void CxtgRRLKWOK()
	{
		foreach (GuardSlotState value in cMngRNtN5v5.Values)
		{
			value.EknEnXW6ipr = value.KUdEnRrp1Op;
		}
		foreach (Transition item in sSqgRTE86pA.OrderBy((Transition t) => t.gOmEaxFNKOs()))
		{
			GuardActionObservation guardActionObservation = item.xoKEaoVZ4NF();
			GuardSlotState guardSlotState = cMngRNtN5v5[item.Pet];
			if (item.HRhEa5gP3mK())
			{
				guardSlotState.EknEnXW6ipr = 2;
			}
			else if (item.WhfEaOxSQVL())
			{
				guardSlotState.EknEnXW6ipr = 1;
			}
			else
			{
				if (guardActionObservation.gdREnfMI9Dy)
				{
					continue;
				}
				if (guardActionObservation.XG0EnTuGhpV.C2UEnZgT3qb() == 2104)
				{
					if (cY3gRX4sBjG(guardActionObservation))
					{
						guardSlotState.EknEnXW6ipr = 2;
					}
				}
				else if (!cY3gRX4sBjG(guardActionObservation))
				{
					if (guardActionObservation.XG0EnTuGhpV.Type == 1 && !FFVgRsoCyRf.ContainsKey(guardActionObservation.XG0EnTuGhpV.Pet.tUMEneqAWQR()))
					{
						guardSlotState.EknEnXW6ipr |= 1;
					}
				}
				else
				{
					guardSlotState.EknEnXW6ipr = 1;
				}
			}
		}
	}

	public bool? KnownPermanent(uint uid, int index)
	{
		if (index >= 1 && index <= 6 && yiggRVn8PDD(new Pet(uid, (byte)index)) && cMngRNtN5v5.TryGetValue(new Pet(uid, (byte)index), out var value))
		{
			if (value.EknEnXW6ipr != 2)
			{
				if (value.EknEnXW6ipr != 1)
				{
					return null;
				}
				return false;
			}
			return true;
		}
		return null;
	}

	public bool IsConfirmedPrimary(uint uid, int index, uint skill)
	{
		bool flag = index >= 1 && index <= 6;
		if (flag)
		{
			bool flag2 = skill - 2103 <= 1;
			flag = flag2;
		}
		if (flag && GhugRpYnuxy.TryGetValue(new ActionKey(new Pet(uid, (byte)index), 1, skill), out var value))
		{
			return cY3gRX4sBjG(value);
		}
		return false;
	}

	public int? ResolveDuration(uint uid, int index, uint skill)
	{
		if (skill != 2103 || !IsConfirmedPrimary(uid, index, skill))
		{
			return null;
		}
		return 5;
	}

	static DawnGuardMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
