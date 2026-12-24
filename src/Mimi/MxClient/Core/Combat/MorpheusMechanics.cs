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

public sealed class MorpheusMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint ySnuyPrkwVE = P_0;

		[CompilerGenerated]
		private byte iRruyGeKRQZ = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint VoluygJnKqN()
		{
			return ySnuyPrkwVE;
		}

		[SpecialName]
		[CompilerGenerated]
		public void kt3uyHJQNCh(uint P_0)
		{
			ySnuyPrkwVE = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte In2uyEHXB7m()
		{
			return iRruyGeKRQZ;
		}

		[SpecialName]
		[CompilerGenerated]
		public void n2tuyuhGJLK(byte P_0)
		{
			iRruyGeKRQZ = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (iyNuybYsi7p(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool iyNuybYsi7p(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(VoluygJnKqN().ToString());
			P_0.Append(", Index = ");
			P_0.Append(In2uyEHXB7m().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(ySnuyPrkwVE) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(iRruyGeKRQZ);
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
			if (EqualityComparer<uint>.Default.Equals(ySnuyPrkwVE, P_0.ySnuyPrkwVE))
			{
				return EqualityComparer<byte>.Default.Equals(iRruyGeKRQZ, P_0.iRruyGeKRQZ);
			}
			return false;
		}

		[CompilerGenerated]
		public void LqeuyyUDcMn(out uint P_0, out byte P_1)
		{
			P_0 = VoluygJnKqN();
			P_1 = In2uyEHXB7m();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Color : IEquatable<Color>
	{
		[CompilerGenerated]
		private uint bp6uyJbq1sv;

		[CompilerGenerated]
		private int[] P9iuydfX5rk;

		[CompilerGenerated]
		private Type BA7uycoo1Gi
		{
			[CompilerGenerated]
			get
			{
				return typeof(Color);
			}
		}

		public Color(uint P_0, int[] P_1)
		{
			bp6uyJbq1sv = P_0;
			P9iuydfX5rk = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint A3Cuyrwi9D6()
		{
			return bp6uyJbq1sv;
		}

		[SpecialName]
		[CompilerGenerated]
		public void QWiuy5iBAYe(uint P_0)
		{
			bp6uyJbq1sv = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int[] tmUuy8xW1rk()
		{
			return P9iuydfX5rk;
		}

		[SpecialName]
		[CompilerGenerated]
		public void B8xuyOCbSKT(int[] P_0)
		{
			P9iuydfX5rk = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Color");
			stringBuilder.Append(" { ");
			if (KLHuyoYIiDG(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool KLHuyoYIiDG(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Species = ");
			P_0.Append(A3Cuyrwi9D6().ToString());
			P_0.Append(", Attributes = ");
			P_0.Append(tmUuy8xW1rk());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Color? P_0, Color? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Color? P_0, Color? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(BA7uycoo1Gi) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(bp6uyJbq1sv)) * -1521134295 + EqualityComparer<int[]>.Default.GetHashCode(P9iuydfX5rk);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Color);
		}

		[CompilerGenerated]
		public bool Equals(Color? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && BA7uycoo1Gi == P_0.BA7uycoo1Gi && EqualityComparer<uint>.Default.Equals(bp6uyJbq1sv, P_0.bp6uyJbq1sv))
				{
					return EqualityComparer<int[]>.Default.Equals(P9iuydfX5rk, P_0.P9iuydfX5rk);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Color c5fuyMnhfKm()
		{
			return new Color(this);
		}

		[CompilerGenerated]
		private Color(Color P_0)
		{
			bp6uyJbq1sv = P_0.bp6uyJbq1sv;
			P9iuydfX5rk = P_0.P9iuydfX5rk;
		}

		[CompilerGenerated]
		public void Ck4uySS37Gl(out uint P_0, out int[] P_1)
		{
			P_0 = A3Cuyrwi9D6();
			P_1 = tmUuy8xW1rk();
		}

		static Color()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct EnergyRequest : IEquatable<EnergyRequest>
	{
		[CompilerGenerated]
		private readonly Pet pP6uyjqbEAQ;

		[CompilerGenerated]
		private uint IQQuyZiRj8R;

		[CompilerGenerated]
		private uint nOxuyU5t4hB;

		[CompilerGenerated]
		private readonly byte tapuymCOWjn;

		[CompilerGenerated]
		private long suduytnYmy6;

		public Pet Pet
		{
			[CompilerGenerated]
			get
			{
				return pP6uyjqbEAQ;
			}
			[CompilerGenerated]
			init
			{
				pP6uyjqbEAQ = value;
			}
		}

		public byte Slot
		{
			[CompilerGenerated]
			get
			{
				return tapuymCOWjn;
			}
			[CompilerGenerated]
			init
			{
				tapuymCOWjn = value;
			}
		}

		public EnergyRequest(Pet P_0, uint P_1, uint P_2, byte P_3, long P_4)
		{
			pP6uyjqbEAQ = P_0;
			IQQuyZiRj8R = P_1;
			nOxuyU5t4hB = P_2;
			tapuymCOWjn = P_3;
			suduytnYmy6 = P_4;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint Fd7uy7sn1v4()
		{
			return IQQuyZiRj8R;
		}

		[SpecialName]
		[CompilerGenerated]
		public void rCIuynFOKSu(uint P_0)
		{
			IQQuyZiRj8R = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint EDuuy3h5xHs()
		{
			return nOxuyU5t4hB;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HoPuyV269Fn(uint P_0)
		{
			nOxuyU5t4hB = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public long Xqbuyq1jlSV()
		{
			return suduytnYmy6;
		}

		[SpecialName]
		[CompilerGenerated]
		public void p2puyvLMfG2(long P_0)
		{
			suduytnYmy6 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("EnergyRequest");
			stringBuilder.Append(" { ");
			if (roDuy4JIZQK(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool roDuy4JIZQK(StringBuilder P_0)
		{
			P_0.Append("Pet = ");
			P_0.Append(Pet.ToString());
			P_0.Append(", Species = ");
			P_0.Append(Fd7uy7sn1v4().ToString());
			P_0.Append(", Round = ");
			P_0.Append(EDuuy3h5xHs().ToString());
			P_0.Append(", Slot = ");
			P_0.Append(Slot.ToString());
			P_0.Append(", Sequence = ");
			P_0.Append(Xqbuyq1jlSV().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(EnergyRequest P_0, EnergyRequest P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(EnergyRequest P_0, EnergyRequest P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return (((EqualityComparer<Pet>.Default.GetHashCode(pP6uyjqbEAQ) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(IQQuyZiRj8R)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(nOxuyU5t4hB)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(tapuymCOWjn)) * -1521134295 + EqualityComparer<long>.Default.GetHashCode(suduytnYmy6);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is EnergyRequest)
			{
				return Equals((EnergyRequest)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(EnergyRequest P_0)
		{
			if (EqualityComparer<Pet>.Default.Equals(pP6uyjqbEAQ, P_0.pP6uyjqbEAQ) && EqualityComparer<uint>.Default.Equals(IQQuyZiRj8R, P_0.IQQuyZiRj8R) && EqualityComparer<uint>.Default.Equals(nOxuyU5t4hB, P_0.nOxuyU5t4hB) && EqualityComparer<byte>.Default.Equals(tapuymCOWjn, P_0.tapuymCOWjn))
			{
				return EqualityComparer<long>.Default.Equals(suduytnYmy6, P_0.suduytnYmy6);
			}
			return false;
		}

		[CompilerGenerated]
		public void KPPuye5OOwf(out Pet P_0, out uint P_1, out uint P_2, out byte P_3, out long P_4)
		{
			P_0 = Pet;
			P_1 = Fd7uy7sn1v4();
			P_2 = EDuuy3h5xHs();
			P_3 = Slot;
			P_4 = Xqbuyq1jlSV();
		}

		static EnergyRequest()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope41_0
	{
		public Pet fpUugiiXWBF;

		public byte OnqugFtA5SH;

		public MorpheusMechanics ytWug7vQTS8;

		static CallbackScope41_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope48_0
	{
		public FightResult amUugah4TZe;

		static CallbackScope48_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope50_0
	{
		public MorpheusMechanics d6HugISrMV4;

		public Pet aabugWqqmty;

		public Pet QIdugqqv3GE;

		public List<Dictionary<Pet, Color>> g9qugvm27se;

		internal void qCkuglXiw30(Dictionary<Pet, Color> before, Pet? remove)
		{
			Dictionary<Pet, Color> dictionary = new Dictionary<Pet, Color>(before);
			if (remove.HasValue)
			{
				dictionary.Remove(remove.Value);
			}
			if (!dictionary.ContainsKey(QIdugqqv3GE) && dictionary.Count < 3)
			{
				dictionary[QIdugqqv3GE] = d6HugISrMV4.VJdHgbbwYsl(QIdugqqv3GE);
			}
			g9qugvm27se.Add(dictionary);
		}

		static CallbackScope50_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope56_0
	{
		public Dictionary<Pet, Dictionary<string, TalentDisplayMark>> EAougUdlQJP;

		public MorpheusMechanics SdxugmfOIpl;

		internal void xJkugjB3vYB(Pet pet, string key, TalentDisplayMark mark)
		{
			if (!EAougUdlQJP.TryGetValue(pet, out var value))
			{
				Dictionary<string, TalentDisplayMark> dictionary = (EAougUdlQJP[pet] = new Dictionary<string, TalentDisplayMark>(StringComparer.Ordinal));
				value = dictionary;
			}
			value[key] = mark;
		}

		static CallbackScope56_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope56_1
	{
		public Pet apGughHAOcg;

		static CallbackScope56_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope56_2
	{
		public Dictionary<string, TalentDisplayMark> y5ougR8RsZd;

		static CallbackScope56_2()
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

		public MorpheusMechanics _003C_003E4__this;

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
			case -2:
			case -1:
			case 0:
				break;
			}
		}

		private bool MoveNext()
		{
			bool result;
			try
			{
				int num = _003C_003E1__state;
				MorpheusMechanics morpheusMechanics = _003C_003E4__this;
				SpiritState current;
				switch (num)
				{
				case 1:
					_003C_003E1__state = -3;
					goto IL_0070;
				case 0:
					_003C_003E1__state = -1;
					_003C_003E7__wrap1 = morpheusMechanics.ffxHguX5J9R.MySpirits.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_0070;
				case 2:
					_003C_003E1__state = -4;
					break;
				default:
					{
						result = false;
						goto end_IL_0001;
					}
					IL_0070:
					if (!_003C_003E7__wrap1.MoveNext())
					{
						_003C_003Em__Finally1();
						_003C_003E7__wrap1 = default(List<SpiritState>.Enumerator);
						_003C_003E7__wrap1 = morpheusMechanics.ffxHguX5J9R.RivalSpirits.GetEnumerator();
						_003C_003E1__state = -4;
						break;
					}
					current = _003C_003E7__wrap1.Current;
					_003C_003E2__current = (Pet: new Pet(morpheusMechanics.ffxHguX5J9R.MyUin, (byte)current.Index), Spirit: current);
					_003C_003E1__state = 1;
					result = true;
					goto end_IL_0001;
				}
				if (!_003C_003E7__wrap1.MoveNext())
				{
					_003C_003Em__Finally2();
					_003C_003E7__wrap1 = default(List<SpiritState>.Enumerator);
					result = false;
				}
				else
				{
					SpiritState current2 = _003C_003E7__wrap1.Current;
					_003C_003E2__current = (Pet: new Pet(morpheusMechanics.ffxHguX5J9R.RivalUin, (byte)current2.Index), Spirit: current2);
					_003C_003E1__state = 2;
					result = true;
				}
				end_IL_0001:;
			}
			catch
			{
				((IDisposable)this).Dispose();
				throw;
			}
			return result;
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
			if (_003C_003E1__state != -2 || _003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
			{
				result = new PetsIterator(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			else
			{
				_003C_003E1__state = 0;
				result = this;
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

	public const uint Species = 3338u;

	public const uint Guard = 3744u;

	public const uint Ink = 3745u;

	public const uint Sea = 3746u;

	public const uint Wind = 3747u;

	public const uint EnergySkill = 3748u;

	public const ushort Talent = 114;

	private readonly CombatModel ffxHguX5J9R;

	private readonly Dictionary<Pet, List<Dictionary<Pet, Color>>> ESpHgKGPxNu;

	private readonly Dictionary<Pet, byte[]> hiJHgPo9iVM;

	private readonly HashSet<EnergyRequest> DGZHgGgwSmI;

	private readonly HashSet<EnergyRequest> DK6Hg6L4RqU;

	private bool JbTHgoZaZ9F;

	private long dAXHgMTBaG6;

	private readonly Dictionary<Pet, int> Vc6HgSPH4JR;

	private readonly Dictionary<uint, byte> UGjHgx8DDZ5;

	private readonly Dictionary<Pet, uint> NqqHgcdi63l;

	private readonly Dictionary<uint, AttackResInfo> BwaHgrb1b6t;

	private readonly HashSet<uint> dhsHg5PblOi;

	private readonly HashSet<string> u6fHgL7RA9R;

	private readonly HashSet<string> Sa8Hg83pCp9;

	private readonly HashSet<string> f39HgO8IEVp;

	private CombatCatalog? quQHgDRskpF;

	private uint G5KHgJ6J2UJ;

	public MorpheusMechanics(CombatModel model)
	{
		ESpHgKGPxNu = new Dictionary<Pet, List<Dictionary<Pet, Color>>>();
		hiJHgPo9iVM = new Dictionary<Pet, byte[]>();
		DGZHgGgwSmI = new HashSet<EnergyRequest>();
		DK6Hg6L4RqU = new HashSet<EnergyRequest>();
		Vc6HgSPH4JR = new Dictionary<Pet, int>();
		UGjHgx8DDZ5 = new Dictionary<uint, byte>();
		NqqHgcdi63l = new Dictionary<Pet, uint>();
		BwaHgrb1b6t = new Dictionary<uint, AttackResInfo>();
		dhsHg5PblOi = new HashSet<uint>();
		u6fHgL7RA9R = new HashSet<string>(StringComparer.Ordinal);
		Sa8Hg83pCp9 = new HashSet<string>(StringComparer.Ordinal);
		f39HgO8IEVp = new HashSet<string>(StringComparer.Ordinal);
		ffxHguX5J9R = model;
	}

	private bool I94HyRveuaA(uint P_0)
	{
		if (P_0 == 0)
		{
			return false;
		}
		if (P_0 != ffxHguX5J9R.MyUin)
		{
			return P_0 == ffxHguX5J9R.RivalUin;
		}
		return true;
	}

	private uint tAMHyQxCZ7J(uint P_0)
	{
		if (P_0 != ffxHguX5J9R.MyUin)
		{
			if (P_0 != ffxHguX5J9R.RivalUin)
			{
				return 0u;
			}
			return ffxHguX5J9R.MyUin;
		}
		return ffxHguX5J9R.RivalUin;
	}

	private SpiritState? MdFHyNmj7Zx(Pet P_0)
	{
		if (P_0.VoluygJnKqN() != ffxHguX5J9R.MyUin)
		{
			if (P_0.VoluygJnKqN() != ffxHguX5J9R.RivalUin)
			{
				return null;
			}
			return BattleState.Find(ffxHguX5J9R.RivalSpirits, P_0.In2uyEHXB7m());
		}
		return BattleState.Find(ffxHguX5J9R.MySpirits, P_0.In2uyEHXB7m());
	}

	private bool HltHy2TIrtY(Pet P_0)
	{
		SpiritState spiritState = MdFHyNmj7Zx(P_0);
		if (spiritState == null)
		{
			return false;
		}
		if (BloodRules.HasAwakenedTalent(spiritState, 114))
		{
			return true;
		}
		if (P_0.VoluygJnKqN() == ffxHguX5J9R.RivalUin && spiritState.Id == 3338)
		{
			return spiritState.TalentId == 0;
		}
		return false;
	}

	[IteratorStateMachine(typeof(PetsIterator))]
	private IEnumerable<(Pet, SpiritState)> GZsHy9NGGFW()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new PetsIterator(-2)
		{
			_003C_003E4__this = this
		};
	}

	private List<Dictionary<Pet, Color>>? p6bHykVyN8V(Pet P_0)
	{
		if (!HltHy2TIrtY(P_0))
		{
			return null;
		}
		if (!ESpHgKGPxNu.TryGetValue(P_0, out var value))
		{
			Dictionary<Pet, List<Dictionary<Pet, Color>>> eSpHgKGPxNu = ESpHgKGPxNu;
			value = (eSpHgKGPxNu[P_0] = new List<Dictionary<Pet, Color>>
			{
				new Dictionary<Pet, Color>()
			});
		}
		return value;
	}

	public void Reset()
	{
		foreach (var item2 in GZsHy9NGGFW())
		{
			SpiritState item = item2.Item2;
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("morpheus/", StringComparison.Ordinal)).ToArray();
			string[] array2 = array;
			foreach (string key in array2)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
		ESpHgKGPxNu.Clear();
		hiJHgPo9iVM.Clear();
		Vc6HgSPH4JR.Clear();
		UGjHgx8DDZ5.Clear();
		NqqHgcdi63l.Clear();
		DGZHgGgwSmI.Clear();
		DK6Hg6L4RqU.Clear();
		JbTHgoZaZ9F = false;
		dAXHgMTBaG6 = 0L;
		BwaHgrb1b6t.Clear();
		dhsHg5PblOi.Clear();
		u6fHgL7RA9R.Clear();
		Sa8Hg83pCp9.Clear();
		f39HgO8IEVp.Clear();
		G5KHgJ6J2UJ = 0u;
		quQHgDRskpF = null;
	}

	public void Begin()
	{
		foreach (var (pet, spiritState) in GZsHy9NGGFW())
		{
			if (spiritState.PpKnown)
			{
				hiJHgPo9iVM[pet] = (byte[])spiritState.Pps.Clone();
			}
			Vc6HgSPH4JR[pet] = spiritState.Hp;
			p6bHykVyN8V(pet);
		}
		tYgHyp8Pptx(ffxHguX5J9R.MyUin, (byte)ffxHguX5J9R.MyActiveIndex);
		tYgHyp8Pptx(ffxHguX5J9R.RivalUin, (byte)ffxHguX5J9R.RivalActiveIndex);
		Refresh(null);
	}

	private void tYgHyp8Pptx(uint P_0, byte P_1)
	{
		bool flag = !I94HyRveuaA(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (!flag)
		{
			SpiritState spiritState = MdFHyNmj7Zx(new Pet(P_0, P_1));
			if (spiritState != null && spiritState.Id != 0)
			{
				UGjHgx8DDZ5[P_0] = P_1;
				p6bHykVyN8V(new Pet(P_0, P_1));
			}
		}
	}

	private void vCoHysqT600(uint P_0, byte P_1, byte P_2)
	{
		bool flag = !I94HyRveuaA(P_0);
		if (!flag)
		{
			bool flag2 = ((P_2 < 1 || P_2 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = MdFHyNmj7Zx(new Pet(P_0, P_2));
		if (spiritState != null && spiritState.Id != 0)
		{
			if (P_1 != P_2)
			{
				NqqHgcdi63l[new Pet(P_0, P_1)] = Math.Max(G5KHgJ6J2UJ, ffxHguX5J9R.Round) + 1;
			}
			NqqHgcdi63l.Remove(new Pet(P_0, P_2));
			tYgHyp8Pptx(P_0, P_2);
		}
	}

	public void OnReplace(ReplaceSpirit change)
	{
		if (I94HyRveuaA(change.Id))
		{
			if (!UGjHgx8DDZ5.ContainsKey(change.Id))
			{
				UGjHgx8DDZ5[change.Id] = change.OldIndex;
			}
			vCoHysqT600(change.Id, change.OldIndex, change.NewIndex);
			Refresh(null);
		}
	}

	public bool NoteConfirmedUse(byte spiritIndex, byte skillIndex, byte ppLeft)
	{
		bool flag = false;
		bool flag2 = false;
		SpiritState spiritState = null;
		EnergyRequest item = default(EnergyRequest);
		while (true)
		{
			CallbackScope41_0 CS_0024_003C_003E8__locals14 = new CallbackScope41_0();
			while (true)
			{
				CS_0024_003C_003E8__locals14.OnqugFtA5SH = skillIndex;
				while (true)
				{
					CS_0024_003C_003E8__locals14.ytWug7vQTS8 = this;
					while (true)
					{
						IL_005a:
						CS_0024_003C_003E8__locals14.fpUugiiXWBF = new Pet(ffxHguX5J9R.MyUin, spiritIndex);
						int num;
						if (spiritIndex < 1)
						{
							num = 23;
							goto IL_02cb;
						}
						goto IL_00ac;
						IL_03e2:
						return false;
						IL_00ac:
						if (spiritIndex <= 6)
						{
							goto IL_00c2;
						}
						goto IL_03e8;
						IL_03e8:
						bool flag3 = true;
						goto IL_00c8;
						IL_00c8:
						flag = flag3;
						goto IL_00ce;
						IL_00ce:
						if (!flag)
						{
							if (CS_0024_003C_003E8__locals14.OnqugFtA5SH < 1)
							{
								goto IL_00f8;
							}
							goto IL_008e;
						}
						goto IL_0102;
						IL_02c2:
						return false;
						IL_0102:
						if (!flag && HltHy2TIrtY(CS_0024_003C_003E8__locals14.fpUugiiXWBF))
						{
							spiritState = MdFHyNmj7Zx(CS_0024_003C_003E8__locals14.fpUugiiXWBF);
							goto IL_014a;
						}
						goto IL_03dc;
						IL_0197:
						byte[] array = (hiJHgPo9iVM[CS_0024_003C_003E8__locals14.fpUugiiXWBF] = new byte[4]);
						byte[] value = array;
						goto IL_0218;
						IL_0218:
						value[CS_0024_003C_003E8__locals14.OnqugFtA5SH - 1] = ppLeft;
						return Refresh(null);
						IL_014a:
						if (spiritState == null)
						{
							goto IL_03dc;
						}
						goto IL_015d;
						IL_015d:
						if (spiritState.SkillIds[CS_0024_003C_003E8__locals14.OnqugFtA5SH - 1] == 3748)
						{
							if (JbTHgoZaZ9F)
							{
								goto IL_0141;
							}
							goto IL_01bf;
						}
						goto IL_03dc;
						IL_0141:
						return false;
						IL_01bf:
						EnergyRequest[] array3 = DGZHgGgwSmI.Where((EnergyRequest r) => r.Pet == CS_0024_003C_003E8__locals14.fpUugiiXWBF && r.Slot == CS_0024_003C_003E8__locals14.OnqugFtA5SH && !CS_0024_003C_003E8__locals14.ytWug7vQTS8.DK6Hg6L4RqU.Contains(r)).ToArray();
						if (array3.Length != 1)
						{
							goto IL_03e2;
						}
						item = array3[0];
						goto IL_0239;
						IL_008e:
						if (CS_0024_003C_003E8__locals14.OnqugFtA5SH <= 4)
						{
							goto IL_00fd;
						}
						goto IL_00f8;
						IL_00c2:
						flag3 = false;
						goto IL_00c8;
						IL_00fd:
						flag2 = false;
						goto IL_013c;
						IL_0239:
						DK6Hg6L4RqU.Add(item);
						goto IL_024a;
						IL_024a:
						if (item.Fd7uy7sn1v4() != spiritState.Id)
						{
							goto IL_02c2;
						}
						goto IL_0268;
						IL_0268:
						if (item.EDuuy3h5xHs() > Math.Max(G5KHgJ6J2UJ, ffxHguX5J9R.Round))
						{
							if (!hiJHgPo9iVM.TryGetValue(CS_0024_003C_003E8__locals14.fpUugiiXWBF, out value))
							{
								goto IL_0197;
							}
							goto IL_0218;
						}
						num = 30;
						goto IL_02cb;
						IL_00f8:
						flag2 = true;
						goto IL_013c;
						IL_013c:
						flag = flag2;
						goto IL_0102;
						IL_02cb:
						int num2 = num;
						while (true)
						{
							switch (num2)
							{
							case 16:
								break;
							case 3:
								goto IL_005a;
							case 4:
								goto IL_008e;
							case 5:
								goto IL_00ac;
							case 20:
								goto IL_00c2;
							case 15:
								goto IL_00ce;
							case 1:
								goto IL_00fd;
							case 19:
								goto IL_013c;
							case 12:
								goto IL_0141;
							case 6:
								goto IL_014a;
							case 0:
								goto IL_015d;
							case 10:
								goto IL_0197;
							case 14:
								goto IL_01bf;
							case 17:
								goto IL_0239;
							default:
								goto IL_024a;
							case 13:
								goto IL_0268;
							case 30:
								goto IL_02c2;
							case 1011:
								continue;
							case 2:
							case 7:
							case 9:
								goto IL_03dc;
							case 11:
								goto IL_03e2;
							case 8:
							case 23:
								goto IL_03e8;
							case 21:
								goto end_IL_0044;
							case 22:
								goto end_IL_0408;
							}
							break;
						}
						break;
						IL_03dc:
						return false;
					}
					continue;
					end_IL_0044:
					break;
				}
				continue;
				end_IL_0408:
				break;
			}
		}
	}

	public void NoteRequestedUse(byte index, uint skill)
	{
		Pet p_ = new Pet(ffxHguX5J9R.MyUin, index);
		if (JbTHgoZaZ9F || ffxHguX5J9R.StartedAt == default(DateTime) || skill != 3748 || !HltHy2TIrtY(p_))
		{
			return;
		}
		SpiritState spiritState = MdFHyNmj7Zx(p_);
		if (spiritState == null)
		{
			return;
		}
		int num = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == 3748);
		if (num >= 0)
		{
			if (DGZHgGgwSmI.Count < 128)
			{
				DGZHgGgwSmI.Add(new EnergyRequest(p_, spiritState.Id, ffxHguX5J9R.Round + 1, (byte)(num + 1), ++dAXHgMTBaG6));
			}
			else
			{
				JbTHgoZaZ9F = true;
			}
		}
	}

	internal byte C3dHyTLfdn5(uint P_0)
	{
		return UGjHgx8DDZ5.GetValueOrDefault(P_0);
	}

	private bool oO6HyAi0TcI(AttackResInfo P_0)
	{
		if (P_0.SkillType != 2 && NqqHgcdi63l.ContainsKey(new Pet(P_0.OffenseId, P_0.OffenseIndex)))
		{
			return UGjHgx8DDZ5.GetValueOrDefault(P_0.OffenseId) != P_0.OffenseIndex;
		}
		return false;
	}

	private static bool LK8Hy1VyJjo(SpiritProps P_0)
	{
		if (P_0.Pa == 0 && P_0.Pd == 0 && P_0.Ma == 0 && P_0.Md == 0 && P_0.Ve == 0 && P_0.Sp == 0 && P_0.Dp == 0)
		{
			return P_0.Crit != 0;
		}
		return true;
	}

	private static bool jXdHyfZMY8p(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect af)
			{
				while (true)
				{
					IL_010e:
					if (af.HpVar.HitTimes <= 0)
					{
						goto IL_0063;
					}
					int num = 4;
					goto IL_00aa;
					IL_0025:
					if (LK8Hy1VyJjo(af.ProVars) || af.BuffVars.Count > 0)
					{
						break;
					}
					return af.ImmunityVars.Count > 0;
					IL_0063:
					if (!af.IsPp)
					{
						goto IL_0078;
					}
					goto IL_0095;
					IL_0078:
					if (af.HpVar.HpV == 0)
					{
						goto IL_0095;
					}
					num = 12;
					goto IL_00aa;
					IL_0095:
					if (af.HasAllHp)
					{
						break;
					}
					goto IL_0025;
					IL_00aa:
					int num2 = num;
					while (true)
					{
						switch (num2)
						{
						case 1:
							goto IL_0063;
						case 0:
							goto IL_0078;
						case 2:
							goto IL_0095;
						case 993:
							continue;
						case 5:
							goto IL_010e;
						case 4:
						case 12:
							goto end_IL_010e;
						}
						break;
					}
					goto IL_0025;
					end_IL_010e:
					break;
				}
				return true;
			});
		}
		return true;
	}

	private bool z6MHyz1YqIg(uint P_0)
	{
		bool flag;
		switch (P_0)
		{
		case 586u:
		case 587u:
		case 713u:
		case 3360u:
		case 3745u:
		case 3746u:
		case 3747u:
			flag = true;
			break;
		default:
			flag = false;
			break;
		}
		bool flag2 = flag;
		bool flag3;
		if (!flag2)
		{
			if (P_0 > 226)
			{
				if (P_0 != 712 && P_0 != 3744 && P_0 != 3748)
				{
					goto IL_00b1;
				}
			}
			else if (P_0 != 189 && P_0 != 226)
			{
				goto IL_00b1;
			}
			flag3 = true;
			goto IL_00c3;
		}
		goto IL_00bd;
		IL_00b7:
		bool flag4;
		flag2 = flag4;
		goto IL_00bd;
		IL_00bd:
		return flag2;
		IL_011e:
		bool flag5;
		flag4 = flag5;
		goto IL_00b7;
		IL_00c3:
		flag4 = !flag3;
		if (!flag4)
		{
			goto IL_00b7;
		}
		CombatSkill combatSkill = quQHgDRskpF?.Skill(P_0);
		if (combatSkill != null)
		{
			int damageType = combatSkill.DamageType;
			if ((uint)(damageType - 1) <= 1u)
			{
				flag5 = true;
				goto IL_011e;
			}
		}
		flag5 = false;
		goto IL_011e;
		IL_00b1:
		flag3 = false;
		goto IL_00c3;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		CallbackScope48_0 CS_0024_003C_003E8__locals8 = new CallbackScope48_0();
		CS_0024_003C_003E8__locals8.amUugah4TZe = result;
		if (CS_0024_003C_003E8__locals8.amUugah4TZe.Round < G5KHgJ6J2UJ || CS_0024_003C_003E8__locals8.amUugah4TZe.Round < ffxHguX5J9R.Round)
		{
			return;
		}
		if (cat != null)
		{
			quQHgDRskpF = cat;
		}
		if (UGjHgx8DDZ5.Count == 0)
		{
			Begin();
		}
		if (G5KHgJ6J2UJ != CS_0024_003C_003E8__locals8.amUugah4TZe.Round)
		{
			G5KHgJ6J2UJ = CS_0024_003C_003E8__locals8.amUugah4TZe.Round;
			BwaHgrb1b6t.Clear();
			dhsHg5PblOi.Clear();
			u6fHgL7RA9R.Clear();
			Sa8Hg83pCp9.Clear();
			f39HgO8IEVp.Clear();
			Pet[] array = NqqHgcdi63l.Where(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Value < CS_0024_003C_003E8__locals8.amUugah4TZe.Round;
			}).Select(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Key;
			}).ToArray();
			Pet[] array2 = array;
			foreach (Pet key in array2)
			{
				NqqHgcdi63l.Remove(key);
			}
			foreach (var (key2, spiritState) in GZsHy9NGGFW())
			{
				Vc6HgSPH4JR[key2] = spiritState.Hp;
			}
		}
		foreach (AttackResInfo item in CS_0024_003C_003E8__locals8.amUugah4TZe.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			if (I94HyRveuaA(item.OffenseId) && !oO6HyAi0TcI(item))
			{
				byte skillType = item.SkillType;
				if (skillType >= 1 && skillType <= 4 && (item.SkillType != 1 || jXdHyfZMY8p(item)))
				{
					BwaHgrb1b6t.TryAdd(item.OffenseId, item);
				}
			}
		}
		foreach (FightBlock block in CS_0024_003C_003E8__locals8.amUugah4TZe.Blocks)
		{
			if (block.Value is BuffAffect buffAffect)
			{
				ErSHgg3wrpk(new Pet(buffAffect.Id, buffAffect.Index), buffAffect.HpVar);
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					ErSHgg3wrpk(new Pet(other.Id, other.Index), other.HpVar);
				}
				continue;
			}
			if (!(block.Value is AttackResInfo attackResInfo) || !I94HyRveuaA(attackResInfo.OffenseId) || !u6fHgL7RA9R.Add(JsonSerializer.Serialize(attackResInfo)))
			{
				continue;
			}
			if (attackResInfo.SkillType != 5 && f39HgO8IEVp.Add(JsonSerializer.Serialize(new { attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillType, attackResInfo.SkillId, attackResInfo.DefenseId, attackResInfo.DefenseIndex })))
			{
				if (attackResInfo.SkillType == 2)
				{
					uint skillId = attackResInfo.SkillId;
					if (skillId >= 1 && skillId <= 6)
					{
						vCoHysqT600(attackResInfo.OffenseId, attackResInfo.OffenseIndex, (byte)attackResInfo.SkillId);
						goto IL_0641;
					}
				}
				if (!NqqHgcdi63l.ContainsKey(new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex)))
				{
					tYgHyp8Pptx(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				}
				goto IL_0641;
			}
			goto IL_04b0;
			IL_04b0:
			if (!oO6HyAi0TcI(attackResInfo) && BwaHgrb1b6t.TryGetValue(attackResInfo.OffenseId, out var value) && value.OffenseIndex == attackResInfo.OffenseIndex && value.SkillType == attackResInfo.SkillType && value.SkillId == attackResInfo.SkillId)
			{
				byte skillType2 = attackResInfo.SkillType;
				if (skillType2 >= 1 && skillType2 <= 4 && (attackResInfo.SkillType != 1 || jXdHyfZMY8p(attackResInfo)) && dhsHg5PblOi.Add(attackResInfo.OffenseId))
				{
					Pet pet = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
					Pet pet2 = new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
					if (attackResInfo.SkillType == 1 && z6MHyz1YqIg(attackResInfo.SkillId) && attackResInfo.DefenseId == tAMHyQxCZ7J(attackResInfo.OffenseId))
					{
						skillType2 = pet2.In2uyEHXB7m();
						if (skillType2 >= 1 && skillType2 <= 6)
						{
							SpiritState spiritState2 = MdFHyNmj7Zx(pet2);
							if (spiritState2 != null && spiritState2.Id != 0 && p6bHykVyN8V(pet) != null)
							{
								Use(pet, pet2, attackResInfo.SkillId);
							}
						}
					}
				}
			}
			YoNHgHGKbqJ(attackResInfo);
			continue;
			IL_0641:
			if (!NqqHgcdi63l.ContainsKey(new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex)))
			{
				tYgHyp8Pptx(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
			}
			goto IL_04b0;
		}
		Refresh(cat);
		trace?.Invoke($"morpheus round={G5KHgJ6J2UJ} sources={ESpHgKGPxNu.Count}");
	}

	private Color VJdHgbbwYsl(Pet P_0)
	{
		uint num = MdFHyNmj7Zx(P_0)?.Id ?? 0;
		int[] array = quQHgDRskpF?.Spirit(num)?.Features;
		uint p_ = num;
		bool flag;
		if (array != null)
		{
			int num2 = array.Length;
			if ((uint)(num2 - 1) <= 1u)
			{
				flag = true;
				goto IL_0068;
			}
		}
		flag = false;
		goto IL_0068;
		IL_0068:
		return new Color(p_, (flag && array.All((int x) => x >= 1 && x <= 21)) ? ((int[])array.Clone()) : Array.Empty<int>());
	}

	private void Use(Pet owner, Pet target, uint skill)
	{
		CallbackScope50_0 CS_0024_003C_003E8__locals13 = new CallbackScope50_0();
		CS_0024_003C_003E8__locals13.d6HugISrMV4 = this;
		CS_0024_003C_003E8__locals13.aabugWqqmty = owner;
		CS_0024_003C_003E8__locals13.QIdugqqv3GE = target;
		List<Dictionary<Pet, Color>> list = ESpHgKGPxNu[CS_0024_003C_003E8__locals13.aabugWqqmty];
		CS_0024_003C_003E8__locals13.g9qugvm27se = new List<Dictionary<Pet, Color>>();
		foreach (Dictionary<Pet, Color> item in list)
		{
			Pet[] array = ((skill == 3746) ? item.Keys.Where((Pet p) => p.VoluygJnKqN() == CS_0024_003C_003E8__locals13.d6HugISrMV4.tAMHyQxCZ7J(CS_0024_003C_003E8__locals13.aabugWqqmty.VoluygJnKqN()) && p.In2uyEHXB7m() != CS_0024_003C_003E8__locals13.d6HugISrMV4.UGjHgx8DDZ5.GetValueOrDefault(p.VoluygJnKqN()) && CS_0024_003C_003E8__locals13.d6HugISrMV4.Vc6HgSPH4JR.TryGetValue(p, out var value2) && value2 == 0).ToArray() : Array.Empty<Pet>());
			if (array.Length != 0)
			{
				Pet[] array2 = array;
				foreach (Pet value in array2)
				{
					CS_0024_003C_003E8__locals13.qCkuglXiw30(item, value);
				}
			}
			else
			{
				CS_0024_003C_003E8__locals13.qCkuglXiw30(item, null);
			}
		}
		ESpHgKGPxNu[CS_0024_003C_003E8__locals13.aabugWqqmty] = (from g in CS_0024_003C_003E8__locals13.g9qugvm27se.GroupBy<Dictionary<Pet, Color>, string>(KC2HgycrKEj, StringComparer.Ordinal)
			select g.First()).ToList();
	}

	private static string KC2HgycrKEj(Dictionary<Pet, Color> P_0)
	{
		return string.Join(';', from p in P_0.OrderBy(delegate(KeyValuePair<Pet, Color> p)
			{
				KeyValuePair<Pet, Color> keyValuePair = p;
				return keyValuePair.Key.VoluygJnKqN();
			}).ThenBy(delegate(KeyValuePair<Pet, Color> p)
			{
				KeyValuePair<Pet, Color> keyValuePair = p;
				return keyValuePair.Key.In2uyEHXB7m();
			})
			select $"{p.Key.VoluygJnKqN()}/{p.Key.In2uyEHXB7m()}/{p.Value.A3Cuyrwi9D6()}/{string.Join(',', p.Value.tmUuy8xW1rk())}");
	}

	private void ErSHgg3wrpk(Pet P_0, HpVar P_1, bool P_2 = false)
	{
		if (I94HyRveuaA(P_0.VoluygJnKqN()) && MdFHyNmj7Zx(P_0) != null && (P_1.HitTimes > 0 || (!P_2 && P_1.HpV != 0)))
		{
			Vc6HgSPH4JR[P_0] = P_1.HpLeft;
		}
	}

	private void YoNHgHGKbqJ(AttackResInfo P_0)
	{
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (!Sa8Hg83pCp9.Add(JsonSerializer.Serialize(new { attackAffect.Id, attackAffect.Index, attackAffect.IsPp, attackAffect.PpVar, attackAffect.HpVar, attackAffect.HasAllHp, attackAffect.AllSpiritsHp })))
			{
				continue;
			}
			Pet pet = new Pet(attackAffect.Id, attackAffect.Index);
			ErSHgg3wrpk(pet, attackAffect.HpVar, attackAffect.IsPp);
			if (attackAffect.IsPp && I94HyRveuaA(pet.VoluygJnKqN()) && MdFHyNmj7Zx(pet) != null && attackAffect.PpVar.Length >= 4)
			{
				hiJHgPo9iVM[pet] = (byte[])attackAffect.PpVar.Clone();
			}
			if (!attackAffect.HasAllHp || !I94HyRveuaA(attackAffect.Id))
			{
				continue;
			}
			byte b = 1;
			while (b <= attackAffect.AllSpiritsHp.Count && b <= 6)
			{
				if (MdFHyNmj7Zx(new Pet(attackAffect.Id, b)) != null)
				{
					Vc6HgSPH4JR[new Pet(attackAffect.Id, b)] = attackAffect.AllSpiritsHp[b - 1];
				}
				b++;
			}
		}
	}

	private int? zuqHg0yTTpP(Pet P_0)
	{
		SpiritState spiritState = MdFHyNmj7Zx(P_0);
		if (spiritState == null)
		{
			return null;
		}
		int num = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == 3748);
		if (num >= 0)
		{
			if (!hiJHgPo9iVM.TryGetValue(P_0, out var value) || num >= value.Length)
			{
				return null;
			}
			return value[num];
		}
		if (!spiritState.SkillIds.Any((ushort id) => id != 0))
		{
			return null;
		}
		return 0;
	}

	internal (int, int, int?)? RU1HgEFvVeu(uint P_0, byte P_1)
	{
		Pet pet = new Pet(P_0, P_1);
		if (!ESpHgKGPxNu.TryGetValue(pet, out var value))
		{
			return null;
		}
		return (value.Min((Dictionary<Pet, Color> s) => s.Count), value.Max((Dictionary<Pet, Color> s) => s.Count), zuqHg0yTTpP(pet));
	}

	public bool Refresh(CombatCatalog? cat)
	{
		CallbackScope56_0 CS_0024_003C_003E8__locals17 = new CallbackScope56_0();
		CS_0024_003C_003E8__locals17.SdxugmfOIpl = this;
		if (cat != null)
		{
			quQHgDRskpF = cat;
		}
		CS_0024_003C_003E8__locals17.EAougUdlQJP = new Dictionary<Pet, Dictionary<string, TalentDisplayMark>>();
		foreach (var item5 in GZsHy9NGGFW())
		{
			Pet item = item5.Item1;
			SpiritState item2 = item5.Item2;
			List<Dictionary<Pet, Color>> list = p6bHykVyN8V(item);
			if (list == null)
			{
				continue;
			}
			int? num = zuqHg0yTTpP(item);
			string text = ((!num.HasValue) ? "未知" : (num.GetValueOrDefault() + "层"));
			string value = ((list.Min((Dictionary<Pet, Color> s) => s.Count) == list.Max((Dictionary<Pet, Color> s) => s.Count)) ? list[0].Count.ToString() : (list.Min((Dictionary<Pet, Color> s) => s.Count) + "～" + list.Max((Dictionary<Pet, Color> s) => s.Count)));
			CS_0024_003C_003E8__locals17.xJkugjB3vYB(item, "morpheus/self", new TalentDisplayMark("morpheus_energy", $"储能：{text}\n着色目标：{value}/3\n储能只取雕龙入画魂的服务器PP；未携带该技能时为0层。", null, HoverOnly: true, "储能 " + text));
			using (IEnumerator<Pet> enumerator2 = list.SelectMany((Dictionary<Pet, Color> s) => s.Keys).Distinct().GetEnumerator())
			{
				while (enumerator2.MoveNext())
				{
					CallbackScope56_1 CS_0024_003C_003E8__locals18 = new CallbackScope56_1();
					CS_0024_003C_003E8__locals18.apGughHAOcg = enumerator2.Current;
					bool flag = list.All((Dictionary<Pet, Color> s) => s.ContainsKey(CS_0024_003C_003E8__locals18.apGughHAOcg));
					string[] value2 = (from s in list
						where s.ContainsKey(CS_0024_003C_003E8__locals18.apGughHAOcg)
						select s[CS_0024_003C_003E8__locals18.apGughHAOcg]).ToArray().Select(delegate(Color color)
					{
						int[] array3 = null;
						int[] array4 = color.tmUuy8xW1rk();
						bool flag3 = array4.Length == 0;
						if (!flag3)
						{
							goto IL_007d;
						}
						array3 = CS_0024_003C_003E8__locals17.SdxugmfOIpl.quQHgDRskpF?.Spirit(color.A3Cuyrwi9D6())?.Features;
						bool flag4;
						if (array3 != null)
						{
							int num4 = array3.Length;
							if ((uint)(num4 - 1) <= 1u)
							{
								flag4 = true;
								goto IL_00f7;
							}
						}
						flag4 = false;
						goto IL_00f7;
						IL_007d:
						if (flag3 && array3.All((int x) => x >= 1 && x <= 21))
						{
							array4 = array3;
						}
						if (array4.Length != 0)
						{
							return string.Join("/", array4.Select(AttrChart.Name));
						}
						return "未知";
						IL_00f7:
						flag3 = flag4;
						goto IL_007d;
					}).Distinct<string>(StringComparer.Ordinal)
						.ToArray();
					string text2 = string.Join(" 或 ", value2);
					string text3 = (flag ? "着色" : "着色可能仍在（回收目标未唯一确定）");
					CS_0024_003C_003E8__locals17.xJkugjB3vYB(CS_0024_003C_003E8__locals18.apGughHAOcg, "morpheus/" + $"color/{item.VoluygJnKqN()}/{item.In2uyEHXB7m()}", new TalentDisplayMark("morpheus_color", text3 + "\n记录属性：" + text2 + "\n全局有效；换下或阵亡不自动清除。", flag ? null : "?", HoverOnly: false, flag ? "着色" : "着色 可能"));
				}
			}
			int num2 = item2.snwgizw4o2L();
			if (num2 >= 1 && num2 <= 6)
			{
				Pet pet = new Pet(item.VoluygJnKqN(), (byte)item2.snwgizw4o2L());
				SpiritState spiritState = MdFHyNmj7Zx(pet);
				if (spiritState != null && spiritState.Id != 0 && spiritState.Hp > 0 && !spiritState.Died && pet != item)
				{
					CS_0024_003C_003E8__locals17.xJkugjB3vYB(pet, "morpheus/" + $"sketch/{item.VoluygJnKqN()}/{item.In2uyEHXB7m()}", new TalentDisplayMark("morpheus_sketch", "写生\n攻击被着色的对手时威力伤害提升20%。\n仅最新退场且存活队友有效，全局保留。", null, HoverOnly: false, "写生"));
				}
			}
		}
		bool flag2 = false;
		foreach (var item6 in GZsHy9NGGFW())
		{
			Pet item3 = item6.Item1;
			SpiritState item4 = item6.Item2;
			CallbackScope56_2 CS_0024_003C_003E8__locals19 = new CallbackScope56_2();
			CS_0024_003C_003E8__locals17.EAougUdlQJP.TryGetValue(item3, out CS_0024_003C_003E8__locals19.y5ougR8RsZd);
			string[] array = item4.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("morpheus/", StringComparison.Ordinal) && (CS_0024_003C_003E8__locals19.y5ougR8RsZd == null || !CS_0024_003C_003E8__locals19.y5ougR8RsZd.ContainsKey(k))).ToArray();
			string[] array2 = array;
			foreach (string key in array2)
			{
				flag2 |= item4.TalentDisplayMarks.Remove(key);
			}
			if (CS_0024_003C_003E8__locals19.y5ougR8RsZd == null)
			{
				continue;
			}
			foreach (var (key2, talentDisplayMark2) in CS_0024_003C_003E8__locals19.y5ougR8RsZd)
			{
				if (!item4.TalentDisplayMarks.TryGetValue(key2, out var value3) || value3 != talentDisplayMark2)
				{
					item4.TalentDisplayMarks[key2] = talentDisplayMark2;
					flag2 = true;
				}
			}
		}
		return flag2;
	}

	static MorpheusMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
