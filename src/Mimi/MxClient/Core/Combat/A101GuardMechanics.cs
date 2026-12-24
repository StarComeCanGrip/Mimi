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

public sealed class A101GuardMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint Lr10fpdYC9M = P_0;

		[CompilerGenerated]
		private byte k890fsehqFg = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint H5C0fReycmT()
		{
			return Lr10fpdYC9M;
		}

		[SpecialName]
		[CompilerGenerated]
		public void FnF0fQ5xW13(uint P_0)
		{
			Lr10fpdYC9M = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte Mp50f2LVNkq()
		{
			return k890fsehqFg;
		}

		[SpecialName]
		[CompilerGenerated]
		public void u0h0f9HZQnf(byte P_0)
		{
			k890fsehqFg = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (fnb0fhxmTWJ(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool fnb0fhxmTWJ(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(H5C0fReycmT().ToString());
			P_0.Append(", Index = ");
			P_0.Append(Mp50f2LVNkq().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(Lr10fpdYC9M) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(k890fsehqFg);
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
			if (EqualityComparer<uint>.Default.Equals(Lr10fpdYC9M, P_0.Lr10fpdYC9M))
			{
				return EqualityComparer<byte>.Default.Equals(k890fsehqFg, P_0.k890fsehqFg);
			}
			return false;
		}

		[CompilerGenerated]
		public void Et80fXQMhnr(out uint P_0, out byte P_1)
		{
			P_0 = H5C0fReycmT();
			P_1 = Mp50f2LVNkq();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct ActionKey : IEquatable<ActionKey>
	{
		[CompilerGenerated]
		private readonly Pet E9o0zEBRAyw;

		[CompilerGenerated]
		private readonly byte JWb0zuaJagm;

		[CompilerGenerated]
		private uint eRK0zKrKsSY;

		public Pet Pet
		{
			[CompilerGenerated]
			get
			{
				return E9o0zEBRAyw;
			}
			[CompilerGenerated]
			init
			{
				E9o0zEBRAyw = value;
			}
		}

		public byte Type
		{
			[CompilerGenerated]
			get
			{
				return JWb0zuaJagm;
			}
			[CompilerGenerated]
			init
			{
				JWb0zuaJagm = value;
			}
		}

		public ActionKey(Pet P_0, byte P_1, uint P_2)
		{
			E9o0zEBRAyw = P_0;
			JWb0zuaJagm = P_1;
			eRK0zKrKsSY = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint UL90zgao64E()
		{
			return eRK0zKrKsSY;
		}

		[SpecialName]
		[CompilerGenerated]
		public void gIE0zHmRcxD(uint P_0)
		{
			eRK0zKrKsSY = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ActionKey");
			stringBuilder.Append(" { ");
			if (KFZ0fA1N1w2(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool KFZ0fA1N1w2(StringBuilder P_0)
		{
			P_0.Append("Pet = ");
			P_0.Append(Pet.ToString());
			P_0.Append(", Type = ");
			P_0.Append(Type.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(UL90zgao64E().ToString());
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
			return (EqualityComparer<Pet>.Default.GetHashCode(E9o0zEBRAyw) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(JWb0zuaJagm)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(eRK0zKrKsSY);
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
			if (EqualityComparer<Pet>.Default.Equals(E9o0zEBRAyw, P_0.E9o0zEBRAyw) && EqualityComparer<byte>.Default.Equals(JWb0zuaJagm, P_0.JWb0zuaJagm))
			{
				return EqualityComparer<uint>.Default.Equals(eRK0zKrKsSY, P_0.eRK0zKrKsSY);
			}
			return false;
		}

		[CompilerGenerated]
		public void oex0f1MwAwF(out Pet P_0, out byte P_1, out uint P_2)
		{
			P_0 = Pet;
			P_1 = Type;
			P_2 = UL90zgao64E();
		}

		static ActionKey()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Cast : IEquatable<Cast>
	{
		[CompilerGenerated]
		private AttackResInfo ugu0zOFyvrF;

		[CompilerGenerated]
		private int? YhM0zDHmiEj;

		[CompilerGenerated]
		private Type No40zSk4bRw
		{
			[CompilerGenerated]
			get
			{
				return typeof(Cast);
			}
		}

		public Cast(AttackResInfo P_0, int? P_1)
		{
			ugu0zOFyvrF = P_0;
			YhM0zDHmiEj = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public AttackResInfo Qwk0zxfFNpw()
		{
			return ugu0zOFyvrF;
		}

		[SpecialName]
		[CompilerGenerated]
		public void KTJ0zcPI4uV(AttackResInfo P_0)
		{
			ugu0zOFyvrF = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int? lGe0z5YBeQH()
		{
			return YhM0zDHmiEj;
		}

		[SpecialName]
		[CompilerGenerated]
		public void dln0zL1Apbc(int? P_0)
		{
			YhM0zDHmiEj = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Cast");
			stringBuilder.Append(" { ");
			if (s4Z0zGevboq(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool s4Z0zGevboq(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Action = ");
			P_0.Append(Qwk0zxfFNpw());
			P_0.Append(", Turns = ");
			P_0.Append(lGe0z5YBeQH().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Cast? P_0, Cast? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Cast? P_0, Cast? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(No40zSk4bRw) * -1521134295 + EqualityComparer<AttackResInfo>.Default.GetHashCode(ugu0zOFyvrF)) * -1521134295 + EqualityComparer<int?>.Default.GetHashCode(YhM0zDHmiEj);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Cast);
		}

		[CompilerGenerated]
		public bool Equals(Cast? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && No40zSk4bRw == P_0.No40zSk4bRw && EqualityComparer<AttackResInfo>.Default.Equals(ugu0zOFyvrF, P_0.ugu0zOFyvrF))
				{
					return EqualityComparer<int?>.Default.Equals(YhM0zDHmiEj, P_0.YhM0zDHmiEj);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Cast TY80z6nJCio()
		{
			return new Cast(this);
		}

		[CompilerGenerated]
		private Cast(Cast P_0)
		{
			ugu0zOFyvrF = P_0.ugu0zOFyvrF;
			YhM0zDHmiEj = P_0.YhM0zDHmiEj;
		}

		[CompilerGenerated]
		public void Kah0zoIclPy(out AttackResInfo P_0, out int? P_1)
		{
			P_0 = Qwk0zxfFNpw();
			P_1 = lGe0z5YBeQH();
		}

		static Cast()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope33_0
	{
		public Pet Gyt0zn7tKg1;

		static CallbackScope33_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope36_0
	{
		public FightResult jwT0z3HG8BX;

		static CallbackScope36_0()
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

		public A101GuardMechanics _003C_003E4__this;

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
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				A101GuardMechanics a101GuardMechanics = _003C_003E4__this;
				switch (num)
				{
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = a101GuardMechanics.DHNgOzHFlEk.MySpirits.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0076;
				case 1:
					_003C_003E1__state = -3;
					goto IL_0076;
				case 2:
					_003C_003E1__state = -4;
					goto IL_016d;
				default:
					{
						return false;
					}
					IL_0076:
					if (_003C_003E7__wrap1.MoveNext())
					{
						SpiritState current = _003C_003E7__wrap1.Current;
						_003C_003E2__current = (Pet: new Pet(a101GuardMechanics.DHNgOzHFlEk.MyUin, (byte)current.Index), Spirit: current);
						_003C_003E1__state = 1;
						return true;
					}
					_003C_003Em__Finally1();
					_003C_003E7__wrap1 = default(List<SpiritState>.Enumerator);
					_003C_003E7__wrap1 = a101GuardMechanics.DHNgOzHFlEk.RivalSpirits.GetEnumerator();
					_003C_003E1__state = -4;
					goto IL_016d;
					IL_016d:
					if (_003C_003E7__wrap1.MoveNext())
					{
						SpiritState current2 = _003C_003E7__wrap1.Current;
						_003C_003E2__current = (Pet: new Pet(a101GuardMechanics.DHNgOzHFlEk.RivalUin, (byte)current2.Index), Spirit: current2);
						_003C_003E1__state = 2;
						return true;
					}
					_003C_003Em__Finally2();
					_003C_003E7__wrap1 = default(List<SpiritState>.Enumerator);
					return false;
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
			if (_003C_003E1__state != -2 || _003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
			{
				return new PetsIterator(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			_003C_003E1__state = 0;
			return this;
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

	public const uint Skill = 2622u;

	public const uint Species = 2930u;

	private readonly CombatModel DHNgOzHFlEk;

	private readonly Dictionary<Pet, int?> BxGgDbJQ5vQ;

	private readonly Dictionary<Pet, bool?> ATmgDynB0fk;

	private readonly Dictionary<uint, byte> PdNgDg5wOVI;

	private readonly Dictionary<Pet, uint> tx8gDHxHPjA;

	private readonly HashSet<Pet> ewbgD03s259;

	private readonly Dictionary<uint, ActionKey> smRgDEl8Khy;

	private readonly Dictionary<Pet, Cast> ys3gDu1mgKf;

	private readonly HashSet<string> KVGgDKLcUee;

	private readonly HashSet<string> VsfgDPeQoB9;

	private readonly HashSet<ActionKey> l7SgDGOokZF;

	private uint Ct1gD6WItHb;

	private bool Q7GgDo4ODAX;

	private bool bGggDMYprhl;

	public A101GuardMechanics(CombatModel model)
	{
		BxGgDbJQ5vQ = new Dictionary<Pet, int?>();
		ATmgDynB0fk = new Dictionary<Pet, bool?>();
		PdNgDg5wOVI = new Dictionary<uint, byte>();
		tx8gDHxHPjA = new Dictionary<Pet, uint>();
		ewbgD03s259 = new HashSet<Pet>();
		smRgDEl8Khy = new Dictionary<uint, ActionKey>();
		ys3gDu1mgKf = new Dictionary<Pet, Cast>();
		KVGgDKLcUee = new HashSet<string>(StringComparer.Ordinal);
		VsfgDPeQoB9 = new HashSet<string>(StringComparer.Ordinal);
		l7SgDGOokZF = new HashSet<ActionKey>();
		DHNgOzHFlEk = model;
	}

	private bool Rs9gOCs1SMw(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != DHNgOzHFlEk.MyUin)
			{
				return P_0 == DHNgOzHFlEk.RivalUin;
			}
			return true;
		}
		return false;
	}

	private List<SpiritState>? cp0gOh9wLVq(uint P_0)
	{
		if (P_0 != DHNgOzHFlEk.MyUin)
		{
			if (P_0 != DHNgOzHFlEk.RivalUin)
			{
				return null;
			}
			return DHNgOzHFlEk.RivalSpirits;
		}
		return DHNgOzHFlEk.MySpirits;
	}

	private SpiritState? KpbgOXSyoqu(Pet P_0)
	{
		List<SpiritState> list = cp0gOh9wLVq(P_0.H5C0fReycmT());
		if (list == null)
		{
			return null;
		}
		return BattleState.Find(list, P_0.Mp50f2LVNkq());
	}

	[IteratorStateMachine(typeof(PetsIterator))]
	private IEnumerable<(Pet, SpiritState)> CVDgORMFmeI()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new PetsIterator(-2)
		{
			_003C_003E4__this = this
		};
	}

	private int Slot(Pet pet)
	{
		SpiritState spiritState = KpbgOXSyoqu(pet);
		if (spiritState == null)
		{
			return -1;
		}
		return Array.FindIndex(spiritState.SkillIds, (ushort id) => id == 2622);
	}

	private bool HPigOQoLPiK(Pet P_0)
	{
		SpiritState spiritState = KpbgOXSyoqu(P_0);
		if (spiritState != null)
		{
			if (spiritState.Id != 2930)
			{
				return Slot(P_0) >= 0;
			}
			return true;
		}
		return false;
	}

	public void Reset()
	{
		BxGgDbJQ5vQ.Clear();
		ATmgDynB0fk.Clear();
		PdNgDg5wOVI.Clear();
		tx8gDHxHPjA.Clear();
		ewbgD03s259.Clear();
		smRgDEl8Khy.Clear();
		ys3gDu1mgKf.Clear();
		KVGgDKLcUee.Clear();
		VsfgDPeQoB9.Clear();
		l7SgDGOokZF.Clear();
		Ct1gD6WItHb = 0u;
		Q7GgDo4ODAX = true;
		bGggDMYprhl = DHNgOzHFlEk.StartedAt != default(DateTime) && DHNgOzHFlEk.Round == 0;
		foreach (var (pet, spiritState) in CVDgORMFmeI())
		{
			if (HPigOQoLPiK(pet))
			{
				int num = Slot(pet);
				BxGgDbJQ5vQ[pet] = ((bGggDMYprhl && spiritState.PpKnown && num >= 0) ? new int?(spiritState.Pps[num]) : ((int?)null));
				ATmgDynB0fk[pet] = (spiritState.ExtraPp ? new bool?(true) : ((bool?)null));
			}
		}
		PdNgDg5wOVI[DHNgOzHFlEk.MyUin] = (byte)DHNgOzHFlEk.MyActiveIndex;
		PdNgDg5wOVI[DHNgOzHFlEk.RivalUin] = (byte)DHNgOzHFlEk.RivalActiveIndex;
	}

	public void OnReplace(ReplaceSpirit change)
	{
		if (!Q7GgDo4ODAX)
		{
			Reset();
		}
		if (Rs9gOCs1SMw(change.Id) && change.OldIndex != change.NewIndex)
		{
			e53gONixhI8(change.Id, change.OldIndex, change.NewIndex);
			Pet[] array = BxGgDbJQ5vQ.Keys.ToArray();
			Pet[] array2 = array;
			foreach (Pet key in array2)
			{
				BxGgDbJQ5vQ[key] = null;
			}
		}
	}

	private void e53gONixhI8(uint P_0, byte P_1, byte P_2)
	{
		bool flag = !Rs9gOCs1SMw(P_0);
		if (!flag)
		{
			bool flag2 = ((P_2 < 1 || P_2 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = KpbgOXSyoqu(new Pet(P_0, P_2));
		if (spiritState != null && spiritState.Id != 0)
		{
			if (P_1 != P_2)
			{
				tx8gDHxHPjA[new Pet(P_0, P_1)] = Math.Max(Ct1gD6WItHb, DHNgOzHFlEk.Round) + 1;
			}
			tx8gDHxHPjA.Remove(new Pet(P_0, P_2));
			PdNgDg5wOVI[P_0] = P_2;
			ATmgDynB0fk[new Pet(P_0, P_2)] = null;
		}
	}

	private bool NADgO2xHNY2(Pet P_0)
	{
		if (tx8gDHxHPjA.ContainsKey(P_0))
		{
			return PdNgDg5wOVI.GetValueOrDefault(P_0.H5C0fReycmT()) != P_0.Mp50f2LVNkq();
		}
		return false;
	}

	private static bool aY5gO9sAqMD(SpiritProps P_0)
	{
		if (P_0.Pa == 0 && P_0.Pd == 0 && P_0.Ma == 0 && P_0.Md == 0 && P_0.Ve == 0 && P_0.Sp == 0 && P_0.Dp == 0)
		{
			return P_0.Crit != 0;
		}
		return true;
	}

	private static bool YkxgOkqqDRg(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any((AttackAffect af) => af.HpVar.HitTimes > 0 || (!af.IsPp && af.HpVar.HpV != 0) || aY5gO9sAqMD(af.ProVars) || af.BuffVars.Count > 0 || af.ImmunityVars.Count > 0);
		}
		return true;
	}

	private static bool uFwgOpi0w4J(uint P_0, CombatCatalog? P_1)
	{
		if (P_0 <= 3268)
		{
			if (P_0 == 2434 || P_0 == 2624 || P_0 == 3268)
			{
				goto IL_005d;
			}
		}
		else if (P_0 > 3768)
		{
			if (P_0 == 3911 || P_0 == 3971)
			{
				goto IL_005d;
			}
		}
		else if (P_0 == 3491 || P_0 == 3768)
		{
			goto IL_005d;
		}
		bool flag = false;
		goto IL_0107;
		IL_0107:
		if (!flag)
		{
			string text = P_1?.Skill(P_0)?.Description;
			if (text == null)
			{
				return false;
			}
			if (text.Contains("连续", StringComparison.Ordinal))
			{
				return true;
			}
			return text.Contains("额外发动", StringComparison.Ordinal);
		}
		return true;
		IL_005d:
		flag = true;
		goto IL_0107;
	}

	private byte[]? EyXgOsunYZJ(AttackResInfo P_0, Pet P_1)
	{
		CallbackScope33_0 CS_0024_003C_003E8__locals3 = new CallbackScope33_0();
		CS_0024_003C_003E8__locals3.Gyt0zn7tKg1 = P_1;
		return P_0.AttackAffects.LastOrDefault((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals3.Gyt0zn7tKg1.H5C0fReycmT() && af.Index == CS_0024_003C_003E8__locals3.Gyt0zn7tKg1.Mp50f2LVNkq() && af.IsPp && af.PpVar.Length >= 4)?.PpVar;
	}

	private bool o8PgOTQsG4G(AttackResInfo P_0, Pet P_1, int? P_2)
	{
		bool flag = P_0.SkillId == 2622;
		if (flag)
		{
			byte superformType = P_0.SuperformType;
			bool flag2 = ((superformType == 1 || superformType == 3) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return true;
		}
		int num = Slot(P_1);
		if (P_2.HasValue && P_2.GetValueOrDefault() > 0 && num >= 0)
		{
			byte[] array = EyXgOsunYZJ(P_0, P_1);
			if (array != null)
			{
				return array[num] < P_2.Value;
			}
		}
		return false;
	}

	internal static int? CW8gOAyeoGe(int? P_0, bool? P_1)
	{
		if (!P_0.HasValue || P_0.GetValueOrDefault() > 0)
		{
			if (P_0 == 1 || P_1 == true)
			{
				return 3;
			}
			if (P_0 != 2 || P_1 != false)
			{
				return null;
			}
			return 4;
		}
		return null;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		CallbackScope36_0 CS_0024_003C_003E8__locals7 = new CallbackScope36_0();
		CS_0024_003C_003E8__locals7.jwT0z3HG8BX = result;
		if (CS_0024_003C_003E8__locals7.jwT0z3HG8BX.Round < Ct1gD6WItHb || CS_0024_003C_003E8__locals7.jwT0z3HG8BX.Round < DHNgOzHFlEk.Round)
		{
			return;
		}
		if (!Q7GgDo4ODAX)
		{
			Reset();
		}
		Pet[] array = null;
		int num = 0;
		if (Ct1gD6WItHb != CS_0024_003C_003E8__locals7.jwT0z3HG8BX.Round)
		{
			Ct1gD6WItHb = CS_0024_003C_003E8__locals7.jwT0z3HG8BX.Round;
			smRgDEl8Khy.Clear();
			ys3gDu1mgKf.Clear();
			KVGgDKLcUee.Clear();
			VsfgDPeQoB9.Clear();
			l7SgDGOokZF.Clear();
			array = tx8gDHxHPjA.Where(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Value < CS_0024_003C_003E8__locals7.jwT0z3HG8BX.Round;
			}).Select(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Key;
			}).ToArray();
			for (num = 0; num < array.Length; num++)
			{
				Pet key = array[num];
				tx8gDHxHPjA.Remove(key);
			}
		}
		using (List<FightBlock>.Enumerator enumerator = CS_0024_003C_003E8__locals7.jwT0z3HG8BX.Blocks.GetEnumerator())
		{
			bool flag = false;
			Pet key2 = default(Pet);
			bool flag2 = false;
			SpiritState spiritState = null;
			Pet pet = default(Pet);
			uint num2 = 0u;
			bool flag3 = false;
			Pet key3 = default(Pet);
			while (enumerator.MoveNext())
			{
				while (true)
				{
					IL_01bd:
					FightBlock current = enumerator.Current;
					while (true)
					{
						IL_01cd:
						if (current.Value is BuffAffect)
						{
							goto IL_0b77;
						}
						while (true)
						{
							IL_01ef:
							AttackResInfo attackResInfo = current.Value as AttackResInfo;
							while (attackResInfo != null && Rs9gOCs1SMw(attackResInfo.OffenseId))
							{
								while (KVGgDKLcUee.Add(JsonSerializer.Serialize(attackResInfo)))
								{
									Pet pet2 = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
									while (true)
									{
										IL_0225:
										ActionKey actionKey = new ActionKey(pet2, attackResInfo.SkillType, attackResInfo.SkillId);
										bool flag4 = YkxgOkqqDRg(attackResInfo);
										while (true)
										{
											IL_024c:
											if (!flag4)
											{
												goto IL_0aa2;
											}
											goto IL_0267;
											IL_0267:
											byte b;
											while (true)
											{
												IL_0267_2:
												bool flag5 = flag4;
												int? valueOrDefault = BxGgDbJQ5vQ.GetValueOrDefault(pet2);
												while (true)
												{
													IL_0281:
													bool? valueOrDefault2 = ATmgDynB0fk.GetValueOrDefault(pet2);
													while (true)
													{
														IL_0297:
														bool flag6 = o8PgOTQsG4G(attackResInfo, pet2, valueOrDefault);
														flag4 = attackResInfo.SkillId == 2622;
														if (flag4)
														{
															b = attackResInfo.SuperformType;
															if (b != 2)
															{
																goto IL_0637;
															}
															goto IL_02f9;
														}
														goto IL_06e4;
														IL_0a5f:
														if (!l7SgDGOokZF.Add(actionKey))
														{
															goto IL_06b4;
														}
														goto IL_02e3;
														IL_02f9:
														flag = true;
														goto IL_02ff;
														IL_02ff:
														int num3;
														if (flag)
														{
															num3 = 19;
															goto IL_032f;
														}
														goto IL_0673;
														IL_02e3:
														array = BxGgDbJQ5vQ.Keys.ToArray();
														num = 0;
														goto IL_0314;
														IL_032f:
														int num4 = num3;
														while (true)
														{
															switch (num4)
															{
															case 12:
																break;
															case 47:
																goto IL_01cd;
															case 15:
																goto IL_01ef;
															case 65:
																goto IL_0225;
															case 70:
																goto IL_024c;
															case 69:
																goto IL_0267_2;
															case 43:
																goto IL_0281;
															case 9:
																goto IL_0297;
															case 48:
																goto IL_02e3;
															case 40:
																goto IL_02f9;
															case 45:
																goto IL_02ff;
															case 75:
																goto IL_0314;
															case 1065:
																continue;
															case 26:
																goto IL_061e;
															case 19:
																goto IL_062e;
															case 71:
																goto IL_0637;
															case 18:
																goto IL_064f;
															case 39:
																goto IL_066a;
															case 67:
																goto IL_0673;
															case 54:
																goto IL_069d;
															default:
																goto IL_06a7;
															case 25:
																goto IL_06b4;
															case 31:
																goto IL_06e4;
															case 13:
																goto IL_06eb;
															case 68:
																goto IL_070b;
															case 77:
																goto IL_0725;
															case 64:
																goto IL_0749;
															case 30:
																goto IL_0756;
															case 7:
																goto IL_0776;
															case 62:
																goto IL_0796;
															case 60:
																goto IL_07d0;
															case 10:
																goto IL_07fd;
															case 1:
																goto IL_081d;
															case 36:
																goto IL_0835;
															case 57:
																goto IL_085c;
															case 23:
																goto IL_0877;
															case 28:
																goto IL_0891;
															case 35:
																goto IL_08b6;
															case 29:
															case 50:
															case 56:
																goto IL_08ca;
															case 34:
																goto IL_08d6;
															case 33:
																goto IL_08ea;
															case 20:
																goto IL_08fe;
															case 76:
																goto IL_0912;
															case 11:
																goto IL_091f;
															case 2:
																goto IL_0930;
															case 72:
																goto IL_094a;
															case 32:
																goto IL_0976;
															case 0:
															case 49:
															case 53:
															case 55:
																goto IL_098e;
															case 59:
																goto IL_09a4;
															case 51:
																goto IL_09b0;
															case 73:
																goto IL_09c4;
															case 16:
																goto IL_09f4;
															case 66:
																goto IL_0a17;
															case 14:
																goto IL_0a25;
															case 63:
																goto IL_0a31;
															case 74:
																goto IL_0a48;
															case 61:
																goto IL_0aa2;
															case 3:
															case 17:
																goto IL_0ac9;
															case 42:
																goto IL_0ad0;
															case 6:
																goto IL_0ae4;
															case 5:
																goto IL_0afe;
															case 52:
																goto IL_0b22;
															case 58:
																goto IL_0b43;
															case 44:
																goto IL_0b6c;
															case 8:
																goto IL_0b77;
															case 24:
																goto IL_0b8b;
															case 85:
																goto IL_0b90;
															case 21:
																goto IL_0ba5;
															case 41:
																goto IL_0bb1;
															case 4:
															case 22:
															case 27:
															case 38:
																goto end_IL_0b22;
															}
															break;
														}
														break;
														IL_0314:
														if (num >= array.Length)
														{
															goto IL_06b4;
														}
														goto IL_061e;
														IL_0637:
														if (b == 4)
														{
															num3 = 40;
															goto IL_032f;
														}
														goto IL_066a;
														IL_061e:
														key2 = array[num];
														goto IL_064f;
														IL_066a:
														flag = false;
														goto IL_02ff;
														IL_062e:
														int num5 = 1;
														goto IL_06d9;
														IL_0673:
														if (bGggDMYprhl && !ewbgD03s259.Contains(pet2))
														{
															num5 = 0;
															goto IL_06d9;
														}
														goto IL_06a7;
														IL_064f:
														BxGgDbJQ5vQ[key2] = null;
														goto IL_069d;
														IL_069d:
														num++;
														goto IL_0314;
														IL_06a7:
														num5 = ((!flag6) ? 1 : 0);
														goto IL_06d9;
														IL_070b:
														if (!NADgO2xHNY2(pet2))
														{
															goto IL_0749;
														}
														goto IL_085c;
														IL_0749:
														spiritState = KpbgOXSyoqu(pet2);
														goto IL_0776;
														IL_06b4:
														JjGgO1hQWZl(attackResInfo);
														if (attackResInfo.SkillType != 2)
														{
															goto IL_070b;
														}
														goto IL_085c;
														IL_06d9:
														flag4 = (byte)num5 != 0;
														goto IL_06e4;
														IL_06e4:
														flag2 = flag4;
														goto IL_06eb;
														IL_06eb:
														if (attackResInfo.SkillType == 1 && flag5)
														{
															goto IL_0725;
														}
														goto IL_08ca;
														IL_0725:
														if (!NADgO2xHNY2(pet2))
														{
															spiritState = KpbgOXSyoqu(pet2);
															goto IL_0756;
														}
														goto IL_08ca;
														IL_0776:
														if (spiritState == null || spiritState.Id == 0)
														{
															goto IL_085c;
														}
														goto IL_07fd;
														IL_0756:
														if (spiritState != null && spiritState.Id != 0)
														{
															goto IL_0796;
														}
														goto IL_08ca;
														IL_07d0:
														spiritState = KpbgOXSyoqu(pet);
														if (spiritState == null || spiritState.Id == 0)
														{
															goto end_IL_0b22;
														}
														goto IL_09f4;
														IL_0796:
														if (!uFwgOpi0w4J(attackResInfo.SkillId, cat) && !flag2 && !smRgDEl8Khy.ContainsKey(attackResInfo.OffenseId))
														{
															goto IL_081d;
														}
														goto IL_08ca;
														IL_07fd:
														ATmgDynB0fk[pet2] = attackResInfo.MyUsePp != 0;
														goto IL_085c;
														IL_085c:
														pet = new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
														goto IL_094a;
														IL_081d:
														smRgDEl8Khy[attackResInfo.OffenseId] = actionKey;
														goto IL_0835;
														IL_0835:
														if (attackResInfo.SkillId != 2622 || attackResInfo.IsMiss)
														{
															goto IL_098e;
														}
														goto IL_0877;
														IL_094a:
														if (!Rs9gOCs1SMw(pet.H5C0fReycmT()) || NADgO2xHNY2(pet))
														{
															goto end_IL_0b22;
														}
														goto IL_07d0;
														IL_0877:
														if (!HPigOQoLPiK(pet2))
														{
															goto IL_098e;
														}
														goto IL_0891;
														IL_0891:
														ys3gDu1mgKf[pet2] = new Cast(attackResInfo, CW8gOAyeoGe(valueOrDefault, valueOrDefault2));
														goto IL_08b6;
														IL_08b6:
														ewbgD03s259.Add(pet2);
														goto IL_098e;
														IL_08ca:
														b = attackResInfo.SkillType;
														goto IL_08d6;
														IL_08d6:
														if (b < 2)
														{
															goto IL_098e;
														}
														goto IL_08ea;
														IL_08ea:
														if (b > 4)
														{
															goto IL_098e;
														}
														goto IL_08fe;
														IL_08fe:
														if (NADgO2xHNY2(pet2))
														{
															goto IL_098e;
														}
														goto IL_0912;
														IL_0912:
														spiritState = KpbgOXSyoqu(pet2);
														goto IL_091f;
														IL_091f:
														if (spiritState == null)
														{
															goto IL_098e;
														}
														goto IL_0930;
														IL_0930:
														if (spiritState.Id == 0)
														{
															goto IL_098e;
														}
														goto IL_0976;
														IL_0976:
														smRgDEl8Khy.TryAdd(attackResInfo.OffenseId, actionKey);
														goto IL_098e;
														IL_098e:
														if (attackResInfo.SkillType == 2)
														{
															goto IL_09a4;
														}
														goto IL_0a17;
														IL_09a4:
														num2 = attackResInfo.SkillId;
														goto IL_09b0;
														IL_09b0:
														if (num2 >= 1)
														{
															goto IL_09c4;
														}
														goto IL_0a17;
														IL_09c4:
														if (num2 <= 6)
														{
															e53gONixhI8(attackResInfo.OffenseId, attackResInfo.OffenseIndex, (byte)attackResInfo.SkillId);
														}
														goto IL_0a17;
														IL_09f4:
														ATmgDynB0fk[pet] = attackResInfo.OtherUsePp != 0;
														goto end_IL_0b22;
														IL_0a17:
														if (flag5)
														{
															goto IL_0a5f;
														}
														goto IL_0a25;
														IL_0a25:
														b = attackResInfo.SkillType;
														goto IL_0a31;
														IL_0a31:
														if (b >= 2)
														{
															goto IL_0a48;
														}
														goto IL_06b4;
														IL_0a48:
														if (b <= 4)
														{
															goto IL_0a5f;
														}
														goto IL_06b4;
													}
													break;
												}
												break;
											}
											break;
											IL_0aa2:
											flag = attackResInfo.SkillId == 2622;
											if (flag)
											{
												b = attackResInfo.SuperformType;
												goto IL_0ad0;
											}
											goto IL_0afe;
											IL_0ac9:
											flag = flag3;
											goto IL_0afe;
											IL_0ad0:
											if (b != 1)
											{
												goto IL_0ae4;
											}
											goto IL_0af8;
											IL_0ae4:
											if (b == 3)
											{
												goto IL_0af8;
											}
											flag3 = false;
											goto IL_0ac9;
											IL_0afe:
											flag4 = flag;
											goto IL_0267;
											IL_0af8:
											flag3 = true;
											goto IL_0ac9;
										}
										break;
									}
									goto IL_01bd;
									end_IL_0b22:
									break;
									IL_0b22:;
								}
								break;
								IL_0b43:;
							}
							break;
						}
						break;
						IL_0bb1:
						BxGgDbJQ5vQ[key3] = null;
						goto IL_0b6c;
						IL_0b77:
						array = BxGgDbJQ5vQ.Keys.ToArray();
						goto IL_0b8b;
						IL_0b8b:
						num = 0;
						goto IL_0b90;
						IL_0b6c:
						num++;
						goto IL_0b90;
						IL_0b90:
						if (num >= array.Length)
						{
							break;
						}
						goto IL_0ba5;
						IL_0ba5:
						key3 = array[num];
						goto IL_0bb1;
					}
					break;
				}
			}
		}
		trace?.Invoke($"a101-guard round={Ct1gD6WItHb} confirmed={ys3gDu1mgKf.Count}");
	}

	private void JjGgO1hQWZl(AttackResInfo P_0)
	{
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (attackAffect.IsPp && attackAffect.PpVar.Length >= 4 && Rs9gOCs1SMw(attackAffect.Id))
			{
				Pet pet = new Pet(attackAffect.Id, attackAffect.Index);
				int num = Slot(pet);
				if (num >= 0 && VsfgDPeQoB9.Add(JsonSerializer.Serialize(new { P_0.OffenseId, P_0.OffenseIndex, P_0.SkillType, P_0.SkillId, attackAffect.Id, attackAffect.Index, attackAffect.PpVar })))
				{
					BxGgDbJQ5vQ[pet] = attackAffect.PpVar[num];
				}
			}
		}
	}

	public bool IsConfirmedPrimary(uint uid, int index, uint skill = 2622u)
	{
		if (skill == 2622 && index >= 1 && index <= 6)
		{
			return ys3gDu1mgKf.ContainsKey(new Pet(uid, (byte)index));
		}
		return false;
	}

	internal bool YQ4gOf2WJhM(AttackResInfo P_0)
	{
		return ys3gDu1mgKf.GetValueOrDefault(new Pet(P_0.OffenseId, P_0.OffenseIndex))?.Qwk0zxfFNpw() == P_0;
	}

	public int? Resolve(uint uid, int index, uint skill = 2622u)
	{
		if (IsConfirmedPrimary(uid, index, skill))
		{
			return ys3gDu1mgKf[new Pet(uid, (byte)index)].lGe0z5YBeQH();
		}
		return null;
	}

	static A101GuardMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
