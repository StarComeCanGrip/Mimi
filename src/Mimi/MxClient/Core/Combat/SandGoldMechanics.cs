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

public sealed class SandGoldMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint SMUu8nYXXBA = P_0;

		[CompilerGenerated]
		private byte huLu8a1icqy = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint UU0u8YvXARd()
		{
			return SMUu8nYXXBA;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HVNu84ZAdKi(uint P_0)
		{
			SMUu8nYXXBA = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte n6Zu8irNWKM()
		{
			return huLu8a1icqy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Copu8FipZYw(byte P_0)
		{
			huLu8a1icqy = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (jeNu8JkghCD(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool jeNu8JkghCD(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(UU0u8YvXARd().ToString());
			P_0.Append(", Index = ");
			P_0.Append(n6Zu8irNWKM().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(SMUu8nYXXBA) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(huLu8a1icqy);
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
			if (EqualityComparer<uint>.Default.Equals(SMUu8nYXXBA, P_0.SMUu8nYXXBA))
			{
				return EqualityComparer<byte>.Default.Equals(huLu8a1icqy, P_0.huLu8a1icqy);
			}
			return false;
		}

		[CompilerGenerated]
		public void T04u8dUJk4C(out uint P_0, out byte P_1)
		{
			P_0 = UU0u8YvXARd();
			P_1 = n6Zu8irNWKM();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class EntryEvent : IEquatable<EntryEvent>
	{
		[CompilerGenerated]
		private uint sl3u8tG4GD4;

		[CompilerGenerated]
		private ReplaceSpirit FT4u8wUBgkU;

		[CompilerGenerated]
		private Type S3mu8qInYv6
		{
			[CompilerGenerated]
			get
			{
				return typeof(EntryEvent);
			}
		}

		public EntryEvent(uint P_0, ReplaceSpirit P_1)
		{
			sl3u8tG4GD4 = P_0;
			FT4u8wUBgkU = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint EgLu8vHwmpS()
		{
			return sl3u8tG4GD4;
		}

		[SpecialName]
		[CompilerGenerated]
		public void syuu8B4AYuP(uint P_0)
		{
			sl3u8tG4GD4 = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public ReplaceSpirit Rriu8ZOPmyu()
		{
			return FT4u8wUBgkU;
		}

		[SpecialName]
		[CompilerGenerated]
		public void Uwcu8UIN95s(ReplaceSpirit P_0)
		{
			FT4u8wUBgkU = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("EntryEvent");
			stringBuilder.Append(" { ");
			if (FFAu8Vo1pb9(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool FFAu8Vo1pb9(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Round = ");
			P_0.Append(EgLu8vHwmpS().ToString());
			P_0.Append(", Change = ");
			P_0.Append(Rriu8ZOPmyu());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(EntryEvent? P_0, EntryEvent? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(EntryEvent? P_0, EntryEvent? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(S3mu8qInYv6) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(sl3u8tG4GD4)) * -1521134295 + EqualityComparer<ReplaceSpirit>.Default.GetHashCode(FT4u8wUBgkU);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as EntryEvent);
		}

		[CompilerGenerated]
		public bool Equals(EntryEvent? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && S3mu8qInYv6 == P_0.S3mu8qInYv6 && EqualityComparer<uint>.Default.Equals(sl3u8tG4GD4, P_0.sl3u8tG4GD4))
				{
					return EqualityComparer<ReplaceSpirit>.Default.Equals(FT4u8wUBgkU, P_0.FT4u8wUBgkU);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public EntryEvent bRJu8lh2RcI()
		{
			return new EntryEvent(this);
		}

		[CompilerGenerated]
		private EntryEvent(EntryEvent P_0)
		{
			sl3u8tG4GD4 = P_0.sl3u8tG4GD4;
			FT4u8wUBgkU = P_0.FT4u8wUBgkU;
		}

		[CompilerGenerated]
		public void ca7u8IRfgqK(out uint P_0, out ReplaceSpirit P_1)
		{
			P_0 = EgLu8vHwmpS();
			P_1 = Rriu8ZOPmyu();
		}

		static EntryEvent()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class SandGoldCandidateState
	{
		public HashSet<int> OL7u8X6QMHb;

		public uint mKlu8R50YF8;

		public uint glpu8QF8TkR;

		public bool TEqu8NHBqLW;

		public bool Osju82ANo6s;

		public int aMBu89tH3jg;

		public string bPXu8k1ie1Q;

		public SandGoldCandidateState ltUu8hYp4Cj()
		{
			return new SandGoldCandidateState
			{
				OL7u8X6QMHb = OL7u8X6QMHb.ToHashSet(),
				mKlu8R50YF8 = mKlu8R50YF8,
				TEqu8NHBqLW = TEqu8NHBqLW,
				glpu8QF8TkR = glpu8QF8TkR,
				Osju82ANo6s = Osju82ANo6s,
				aMBu89tH3jg = aMBu89tH3jg,
				bPXu8k1ie1Q = bPXu8k1ie1Q
			};
		}

		public SandGoldCandidateState()
		{
			OL7u8X6QMHb = new HashSet<int>();
			aMBu89tH3jg = -1;
			bPXu8k1ie1Q = "";
		}

		static SandGoldCandidateState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope50_0
	{
		public bool? rFOuORW4mtG;

		static CallbackScope50_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope52_0
	{
		public bool? g9YuON6C322;

		static CallbackScope52_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope54_0
	{
		public Pet wZZuOkGhQ5o;

		public uint UQhuOpFHfQ0;

		static CallbackScope54_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope55_0
	{
		public Pet DaXuO1huKkS;

		static CallbackScope55_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope56_0
	{
		public Pet CaauDglxEB0;

		public AttackResInfo G5suDHgrxxg;

		public SandGoldMechanics CfruD0I0sXs;

		public SandGoldCandidateState a5duDEi31T1;

		static CallbackScope56_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope56_1
	{
		public bool m4AuDKZTccB;

		public int[] JLyuDP3ylYc;

		public CallbackScope56_0 j89uDGqmopV;

		static CallbackScope56_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope56_2
	{
		public int OfIuDMq91Nm;

		static CallbackScope56_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope56_3
	{
		public SpiritState zBPuDxtQTMv;

		public int QIsuDcA6eOK;

		public int RE3uDrtfXAN;

		public CallbackScope56_0 OK6uD5rMrqV;

		static CallbackScope56_3()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope57_0
	{
		public uint aaIuDObjFbL;

		public SandGoldMechanics V3juDDycVlU;

		public int KUIuDJI9dAT;

		static CallbackScope57_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope58_0
	{
		public Pet KSvuDikrG6X;

		public int fj3uDFau6DP;

		public byte[] OkKuD7jyNA8;

		public SpiritState c5BuDn56dfC;

		static CallbackScope58_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope59_0
	{
		public Pet tw4uD3gk2pM;

		static CallbackScope59_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope59_1
	{
		public bool? BxSuDWRifXq;

		public bool? DThuDqSSdVY;

		public bool? goSuDvGvM2u;

		static CallbackScope59_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class SeaPpHintsIterator : IEnumerable<int>, IEnumerable, IEnumerator<int>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private int _003C_003E2__current;

		private int _003C_003El__initialThreadId;

		private Pet pet;

		public Pet _003C_003E3__pet;

		public SandGoldMechanics _003C_003E4__this;

		private IEnumerable<AttackAffect> affects;

		public IEnumerable<AttackAffect> _003C_003E3__affects;

		private int _003Cslot_003E5__2;

		private bool _003Ccleared_003E5__3;

		private int _003Crestored_003E5__4;

		private IEnumerator<AttackAffect> _003C_003E7__wrap4;

		int IEnumerator<int>.Current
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
		public SeaPpHintsIterator(int _003C_003E1__state)
		{
			this._003C_003E1__state = _003C_003E1__state;
			_003C_003El__initialThreadId = Environment.CurrentManagedThreadId;
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
			int num = _003C_003E1__state;
			if (num != -3 && num != 1)
			{
				return;
			}
			try
			{
			}
			finally
			{
				_003C_003Em__Finally1();
			}
		}

		private bool MoveNext()
		{
			try
			{
				int num = _003C_003E1__state;
				SandGoldMechanics sandGoldMechanics = _003C_003E4__this;
				switch (num)
				{
				case 0:
				{
					_003C_003E1__state = -1;
					CallbackScope55_0 CS_0024_003C_003E8__locals4 = new CallbackScope55_0();
					CS_0024_003C_003E8__locals4.DaXuO1huKkS = pet;
					_003Cslot_003E5__2 = Array.IndexOf(sandGoldMechanics.U97HM2fHFHx(CS_0024_003C_003E8__locals4.DaXuO1huKkS)?.SkillIds ?? Array.Empty<ushort>(), (ushort)3402);
					if (_003Cslot_003E5__2 < 0)
					{
						return false;
					}
					_003Ccleared_003E5__3 = false;
					_003Crestored_003E5__4 = 0;
					_003C_003E7__wrap4 = affects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals4.DaXuO1huKkS.UU0u8YvXARd() && f.Index == CS_0024_003C_003E8__locals4.DaXuO1huKkS.n6Zu8irNWKM()).GetEnumerator();
					_003C_003E1__state = -3;
					break;
				}
				default:
					return false;
				case 1:
					_003C_003E1__state = -3;
					break;
				}
				while (_003C_003E7__wrap4.MoveNext())
				{
					AttackAffect current = _003C_003E7__wrap4.Current;
					if (current.IsPp && current.PpVar.Length > _003Cslot_003E5__2)
					{
						int num2 = current.PpVar[_003Cslot_003E5__2];
						if (num2 == 0)
						{
							_003Ccleared_003E5__3 = true;
						}
						_003Crestored_003E5__4 = ((_003Ccleared_003E5__3 && num2 >= 1 && num2 <= 5) ? num2 : 0);
					}
					if (_003Crestored_003E5__4 > 0 && current.HpVar.HitTimes > 0 && current.HpVar.HpV == _003Crestored_003E5__4)
					{
						_003C_003E2__current = _003Crestored_003E5__4;
						_003C_003E1__state = 1;
						return true;
					}
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap4 = null;
				return false;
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
			if (_003C_003E7__wrap4 != null)
			{
				_003C_003E7__wrap4.Dispose();
			}
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<int> IEnumerable<int>.GetEnumerator()
		{
			SeaPpHintsIterator seaPpHintsIterator;
			if (_003C_003E1__state == -2 && _003C_003El__initialThreadId == Environment.CurrentManagedThreadId)
			{
				_003C_003E1__state = 0;
				seaPpHintsIterator = this;
			}
			else
			{
				seaPpHintsIterator = new SeaPpHintsIterator(0)
				{
					_003C_003E4__this = _003C_003E4__this
				};
			}
			seaPpHintsIterator.pet = _003C_003E3__pet;
			seaPpHintsIterator.affects = _003C_003E3__affects;
			return seaPpHintsIterator;
		}

		[DebuggerHidden]
		IEnumerator IEnumerable.GetEnumerator()
		{
			return ((IEnumerable<int>)this).GetEnumerator();
		}

		static SeaPpHintsIterator()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel O7iHScCedtr;

	public const uint Species = 3226u;

	public const uint Sea = 3402u;

	public const uint Cloud = 3403u;

	public const uint Wind = 3404u;

	public const uint Plain = 3405u;

	public const uint Moon = 3410u;

	public const ushort PoisonTalent = 88;

	public const string SelfKey = "sand_gold/self";

	private Dictionary<Pet, SandGoldCandidateState> S8WHSrdmCln;

	private Dictionary<Pet, SandGoldCandidateState> R93HS5IWchc;

	private Dictionary<Pet, SpiritState> J5iHSLkNOOv;

	private Dictionary<Pet, SpiritState> CEpHS87kfrJ;

	private Dictionary<uint, byte> v3UHSOp9AsH;

	private Dictionary<uint, byte> XRDHSDoZT5X;

	private readonly List<object> BodHSJc1KYY;

	private readonly HashSet<string> aQHHSdVm7cV;

	private readonly HashSet<Pet> O6jHSYZqRoj;

	private readonly HashSet<Pet> lKuHS4aIiEk;

	private uint r72HSe2n8qQ;

	private uint WPhHSix1n8j;

	private uint nLBHSFl8pTF;

	private uint NIxHS7hU8gy;

	private int kP2HSnFUkq8;

	private int mQFHSaVrcCC;

	private bool m0WHS3NhlMI;

	private CombatCatalog? CTCHSVDZ2uO;

	public SandGoldMechanics(CombatModel model)
	{
		O7iHScCedtr = model;
		S8WHSrdmCln = new Dictionary<Pet, SandGoldCandidateState>();
		R93HS5IWchc = new Dictionary<Pet, SandGoldCandidateState>();
		J5iHSLkNOOv = new Dictionary<Pet, SpiritState>();
		CEpHS87kfrJ = new Dictionary<Pet, SpiritState>();
		v3UHSOp9AsH = new Dictionary<uint, byte>();
		XRDHSDoZT5X = new Dictionary<uint, byte>();
		BodHSJc1KYY = new List<object>();
		aQHHSdVm7cV = new HashSet<string>(StringComparer.Ordinal);
		O6jHSYZqRoj = new HashSet<Pet>();
		lKuHS4aIiEk = new HashSet<Pet>();
		kP2HSnFUkq8 = -1;
		mQFHSaVrcCC = -1;
	}

	private bool DljHMQDCKnJ(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != O7iHScCedtr.MyUin)
			{
				return P_0 == O7iHScCedtr.RivalUin;
			}
			return true;
		}
		return false;
	}

	private uint JQpHMNmelfF(uint P_0)
	{
		if (P_0 != O7iHScCedtr.MyUin)
		{
			return O7iHScCedtr.MyUin;
		}
		return O7iHScCedtr.RivalUin;
	}

	private SpiritState? U97HM2fHFHx(Pet P_0)
	{
		if (!DljHMQDCKnJ(P_0.UU0u8YvXARd()))
		{
			return null;
		}
		return BattleState.Find((P_0.UU0u8YvXARd() == O7iHScCedtr.MyUin) ? O7iHScCedtr.MySpirits : O7iHScCedtr.RivalSpirits, P_0.n6Zu8irNWKM());
	}

	private static bool UaHHM9vTHn7(SpiritState P_0)
	{
		if (P_0.Id != 3226)
		{
			return P_0.TalentId == 88;
		}
		return true;
	}

	private static bool DnNHMkjRwYk(int P_0)
	{
		if (P_0 > 0 && P_0 < 100)
		{
			return P_0 != 21;
		}
		return false;
	}

	private static int suJHMpTRQPq(int P_0)
	{
		if (!DnNHMkjRwYk(P_0))
		{
			return 100;
		}
		return P_0;
	}

	private static bool OcEHMsWow99(AttackResInfo P_0)
	{
		if (!P_0.IsMiss && P_0.Weather == 0)
		{
			if (P_0.AttackAffects.Count > 0)
			{
				return !CombatModel.t4ggvr3bS3v(P_0);
			}
			return false;
		}
		return true;
	}

	private static int PrTHMTcQZkX(int P_0)
	{
		return Math.Clamp(P_0, 0, 5);
	}

	private static void GGwHMAoi4Xu(SandGoldCandidateState P_0, Func<int, IEnumerable<int>> P_1)
	{
		P_0.OL7u8X6QMHb = P_0.OL7u8X6QMHb.SelectMany(P_1).Select(PrTHMTcQZkX).ToHashSet();
	}

	private static IEnumerable<int> v1xHM1s7x7M(int P_0, int P_1, bool? P_2)
	{
		if (P_2 != true)
		{
			if (P_2 != false)
			{
				return new int[2] { P_0, P_1 };
			}
			return new int[1] { P_0 };
		}
		return new int[1] { P_1 };
	}

	private bool? S4gHMfpFRt3(Pet P_0)
	{
		SpiritState spiritState = U97HM2fHFHx(P_0);
		if (!O6jHSYZqRoj.Contains(P_0) && (spiritState == null || !((IEnumerable<ushort>)spiritState.SkillIds).Contains((ushort)3402)))
		{
			if (spiritState == null || !spiritState.SkillIds.All((ushort id) => id != 0))
			{
				return null;
			}
			return false;
		}
		return true;
	}

	private bool? c5wHMz46pAR(Pet P_0)
	{
		SpiritState spiritState = U97HM2fHFHx(P_0);
		if (spiritState != null)
		{
			if (spiritState.TalentId == 0)
			{
				if (P_0.UU0u8YvXARd() != O7iHScCedtr.MyUin)
				{
					return null;
				}
				return false;
			}
			return spiritState.TalentId == 88 && spiritState.TalentLevel > 0;
		}
		return null;
	}

	private void UpKHSbVZ0iQ(bool P_0 = false)
	{
		int num = 2;
		int num2 = 0;
		(uint, List<SpiritState>)[] array = null;
		while (true)
		{
			int num3 = num;
			while (true)
			{
				switch (num3)
				{
				case 0:
				case 3:
					if (num2 < array.Length)
					{
						goto default;
					}
					return;
				case 11:
					num2 = 0;
					goto case 0;
				default:
				{
					(uint, List<SpiritState>) tuple = array[num2];
					var (p_, _) = tuple;
					foreach (SpiritState item in tuple.Item2.Where(UaHHM9vTHn7))
					{
						S8WHSrdmCln.TryAdd(new Pet(p_, (byte)item.Index), new SandGoldCandidateState
						{
							OL7u8X6QMHb = (P_0 ? new HashSet<int> { 0 } : Enumerable.Range(0, 6).ToHashSet()),
							TEqu8NHBqLW = !P_0
						});
					}
					num2++;
					goto case 0;
				}
				case 992:
					break;
				case 2:
					goto end_IL_012d;
				}
				continue;
				end_IL_012d:
				break;
			}
			array = new(uint, List<SpiritState>)[2]
			{
				(O7iHScCedtr.MyUin, O7iHScCedtr.MySpirits),
				(O7iHScCedtr.RivalUin, O7iHScCedtr.RivalSpirits)
			};
			num = 11;
		}
	}

	public void Reset()
	{
		foreach (SpiritState item in O7iHScCedtr.MySpirits.Concat(O7iHScCedtr.RivalSpirits))
		{
			item.TalentDisplayMarks.Remove("sand_gold/self");
		}
		S8WHSrdmCln.Clear();
		R93HS5IWchc.Clear();
		J5iHSLkNOOv.Clear();
		CEpHS87kfrJ.Clear();
		v3UHSOp9AsH.Clear();
		XRDHSDoZT5X.Clear();
		BodHSJc1KYY.Clear();
		aQHHSdVm7cV.Clear();
		O6jHSYZqRoj.Clear();
		lKuHS4aIiEk.Clear();
		r72HSe2n8qQ = (WPhHSix1n8j = (nLBHSFl8pTF = (NIxHS7hU8gy = 0u)));
		kP2HSnFUkq8 = (mQFHSaVrcCC = -1);
		m0WHS3NhlMI = false;
	}

	public void Begin()
	{
		if (m0WHS3NhlMI)
		{
			return;
		}
		m0WHS3NhlMI = true;
		UpKHSbVZ0iQ(O7iHScCedtr.Round == 0);
		v3UHSOp9AsH[O7iHScCedtr.MyUin] = (byte)O7iHScCedtr.MyActiveIndex;
		v3UHSOp9AsH[O7iHScCedtr.RivalUin] = (byte)O7iHScCedtr.RivalActiveIndex;
		kP2HSnFUkq8 = ((O7iHScCedtr.State.WeatherId != 0) ? O7iHScCedtr.State.WeatherId : ((O7iHScCedtr.Round == 0) ? 100 : (-1)));
		nLBHSFl8pTF = O7iHScCedtr.State.WeatherEndRound;
		if (O7iHScCedtr.Round == 0)
		{
			foreach (var (p_, p_2) in v3UHSOp9AsH)
			{
				Entry(new Pet(p_, p_2));
			}
		}
		ehNHSMhOgZT();
	}

	private void xhXHSy9CMoD(uint P_0)
	{
		if (!m0WHS3NhlMI)
		{
			Begin();
		}
		if (P_0 == r72HSe2n8qQ && CEpHS87kfrJ.Count > 0)
		{
			return;
		}
		UpKHSbVZ0iQ();
		if (r72HSe2n8qQ != 0 && P_0 > r72HSe2n8qQ + 1)
		{
			foreach (SandGoldCandidateState value in S8WHSrdmCln.Values)
			{
				value.OL7u8X6QMHb = Enumerable.Range(0, 6).ToHashSet();
				value.mKlu8R50YF8 = (value.glpu8QF8TkR = 0u);
				value.TEqu8NHBqLW = true;
				value.bPXu8k1ie1Q = "中间回合缺失，等待新的提示读数。";
			}
		}
		r72HSe2n8qQ = P_0;
		BodHSJc1KYY.Clear();
		aQHHSdVm7cV.Clear();
		lKuHS4aIiEk.Clear();
		R93HS5IWchc = S8WHSrdmCln.ToDictionary((KeyValuePair<Pet, SandGoldCandidateState> p) => p.Key, (KeyValuePair<Pet, SandGoldCandidateState> p) => p.Value.ltUu8hYp4Cj());
		XRDHSDoZT5X = new Dictionary<uint, byte>(v3UHSOp9AsH);
		mQFHSaVrcCC = kP2HSnFUkq8;
		NIxHS7hU8gy = nLBHSFl8pTF;
		CEpHS87kfrJ.Clear();
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(O7iHScCedtr.MyUin, O7iHScCedtr.MySpirits),
			(O7iHScCedtr.RivalUin, O7iHScCedtr.RivalSpirits)
		};
		for (int num = 0; num < array.Length; num++)
		{
			(uint, List<SpiritState>) tuple = array[num];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				CEpHS87kfrJ[new Pet(p_, (byte)item.Index)] = item.Copy();
			}
		}
	}

	public bool BeginDecision(uint round)
	{
		if (round < Math.Max(r72HSe2n8qQ, WPhHSix1n8j))
		{
			return false;
		}
		if (!m0WHS3NhlMI)
		{
			Begin();
		}
		WPhHSix1n8j = round;
		if (CEpHS87kfrJ.Count > 0)
		{
			hQXHS0x2bw8();
		}
		return ehNHSMhOgZT();
	}

	public void OnReplace(ReplaceSpirit change)
	{
		if (DljHMQDCKnJ(change.Id) && change.OldIndex != change.NewIndex)
		{
			if (CEpHS87kfrJ.Count == 0)
			{
				xhXHSy9CMoD(Math.Max(1u, O7iHScCedtr.Round));
			}
			if (aQHHSdVm7cV.Add("swap:" + JsonSerializer.Serialize(change)))
			{
				BodHSJc1KYY.Add(new EntryEvent(O7iHScCedtr.Round + 1, change));
			}
			hQXHS0x2bw8();
			ehNHSMhOgZT();
		}
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		if (result.Round < r72HSe2n8qQ || result.Round < O7iHScCedtr.Round)
		{
			return;
		}
		CTCHSVDZ2uO = cat ?? CTCHSVDZ2uO;
		xhXHSy9CMoD(result.Round);
		foreach (FightBlock block in result.Blocks)
		{
			object value = block.Value;
			if ((value is AttackResInfo || value is BuffAffect) ? true : false)
			{
				if (block.Value is AttackResInfo { SkillId: 3402u } attackResInfo && DljHMQDCKnJ(attackResInfo.OffenseId))
				{
					O6jHSYZqRoj.Add(new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex));
				}
				string item = block.Value.GetType().Name + JsonSerializer.Serialize(block.Value, block.Value.GetType());
				if (aQHHSdVm7cV.Add(item))
				{
					BodHSJc1KYY.Add(block.Value);
				}
			}
		}
		hQXHS0x2bw8();
		ehNHSMhOgZT();
		trace?.Invoke($"sand-gold round={r72HSe2n8qQ} pets={S8WHSrdmCln.Count}");
	}

	private void Entry(Pet p)
	{
		CallbackScope50_0 CS_0024_003C_003E8__locals5 = new CallbackScope50_0();
		if (!S8WHSrdmCln.TryGetValue(p, out var value))
		{
			return;
		}
		CS_0024_003C_003E8__locals5.rFOuORW4mtG = ((kP2HSnFUkq8 < 0) ? ((bool?)null) : new bool?(DnNHMkjRwYk(kP2HSnFUkq8)));
		if (c5wHMz46pAR(p) != false)
		{
			if (!c5wHMz46pAR(p).HasValue && CS_0024_003C_003E8__locals5.rFOuORW4mtG == true)
			{
				CS_0024_003C_003E8__locals5.rFOuORW4mtG = null;
			}
		}
		else
		{
			CS_0024_003C_003E8__locals5.rFOuORW4mtG = false;
		}
		GGwHMAoi4Xu(value, (int n) => v1xHM1s7x7M(n, n + 1, CS_0024_003C_003E8__locals5.rFOuORW4mtG));
	}

	private void cSnHSgMLPRB(uint P_0, byte P_1)
	{
		bool flag = !DljHMQDCKnJ(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag || !J5iHSLkNOOv.TryGetValue(new Pet(P_0, P_1), out var value) || value.Id == 0)
		{
			return;
		}
		byte valueOrDefault = v3UHSOp9AsH.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		if (valueOrDefault != 0)
		{
			Pet pet = new Pet(P_0, valueOrDefault);
			lKuHS4aIiEk.Add(pet);
			if (S8WHSrdmCln.TryGetValue(pet, out var value2))
			{
				value2.mKlu8R50YF8 = (value2.glpu8QF8TkR = 0u);
				value2.TEqu8NHBqLW = (value2.Osju82ANo6s = false);
			}
		}
		Pet pet2 = new Pet(P_0, P_1);
		lKuHS4aIiEk.Remove(pet2);
		v3UHSOp9AsH[P_0] = P_1;
		Entry(pet2);
	}

	private void QP3HSHT9rn1(int P_0, uint P_1)
	{
		if (P_0 == 0)
		{
			return;
		}
		bool? flag = ((kP2HSnFUkq8 >= 0) ? new bool?(DnNHMkjRwYk(kP2HSnFUkq8) && suJHMpTRQPq(P_0) != suJHMpTRQPq(kP2HSnFUkq8)) : ((bool?)null));
		if (flag != false)
		{
			foreach (KeyValuePair<Pet, SandGoldCandidateState> item in S8WHSrdmCln)
			{
				item.Deconstruct(out var key, out var value);
				Pet p_ = key;
				SandGoldCandidateState p_2 = value;
				CallbackScope52_0 CS_0024_003C_003E8__locals4 = new CallbackScope52_0();
				CS_0024_003C_003E8__locals4.g9YuON6C322 = ((S4gHMfpFRt3(p_) == false) ? new bool?(false) : ((S4gHMfpFRt3(p_) == true) ? flag : ((bool?)null)));
				if (v3UHSOp9AsH.GetValueOrDefault(p_.UU0u8YvXARd()) != p_.n6Zu8irNWKM() && CS_0024_003C_003E8__locals4.g9YuON6C322 == true)
				{
					CS_0024_003C_003E8__locals4.g9YuON6C322 = null;
				}
				GGwHMAoi4Xu(p_2, (int n) => v1xHM1s7x7M(n, n + 1, CS_0024_003C_003E8__locals4.g9YuON6C322));
			}
		}
		kP2HSnFUkq8 = P_0;
		nLBHSFl8pTF = P_1;
	}

	private void hQXHS0x2bw8()
	{
		S8WHSrdmCln = R93HS5IWchc.ToDictionary((KeyValuePair<Pet, SandGoldCandidateState> p) => p.Key, (KeyValuePair<Pet, SandGoldCandidateState> p) => p.Value.ltUu8hYp4Cj());
		J5iHSLkNOOv = CEpHS87kfrJ.ToDictionary((KeyValuePair<Pet, SpiritState> p) => p.Key, (KeyValuePair<Pet, SpiritState> p) => p.Value.Copy());
		v3UHSOp9AsH = new Dictionary<uint, byte>(XRDHSDoZT5X);
		kP2HSnFUkq8 = mQFHSaVrcCC;
		nLBHSFl8pTF = NIxHS7hU8gy;
		lKuHS4aIiEk.Clear();
		if (DnNHMkjRwYk(kP2HSnFUkq8) && nLBHSFl8pTF != 0 && nLBHSFl8pTF <= r72HSe2n8qQ)
		{
			QP3HSHT9rn1(100, 0u);
		}
		HashSet<uint> hashSet = new HashSet<uint>();
		HashSet<Pet> hashSet2 = new HashSet<Pet>();
		HashSet<string> hashSet3 = new HashSet<string>(StringComparer.Ordinal);
		Dictionary<Pet, uint> dictionary = new Dictionary<Pet, uint>();
		foreach (object item2 in BodHSJc1KYY.Where((object P_0) => !(P_0 is EntryEvent entryEvent2) || entryEvent2.EgLu8vHwmpS() <= r72HSe2n8qQ).Concat(from P_0 in BodHSJc1KYY.OfType<EntryEvent>()
			where P_0.EgLu8vHwmpS() > r72HSe2n8qQ
			select P_0))
		{
			if (!(item2 is EntryEvent entryEvent))
			{
				if (!(item2 is BuffAffect buffAffect))
				{
					if (!(item2 is AttackResInfo attackResInfo) || !DljHMQDCKnJ(attackResInfo.OffenseId))
					{
						continue;
					}
					Pet pet = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
					if (attackResInfo.SkillType == 2)
					{
						uint skillId = attackResInfo.SkillId;
						if (skillId >= 1 && skillId <= 6)
						{
							cSnHSgMLPRB(attackResInfo.OffenseId, (byte)attackResInfo.SkillId);
						}
						hashSet.Add(attackResInfo.OffenseId);
					}
					else
					{
						byte skillType = attackResInfo.SkillType;
						if (skillType >= 1 && skillType <= 4 && !lKuHS4aIiEk.Contains(pet))
						{
							cSnHSgMLPRB(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
						}
					}
					if (lKuHS4aIiEk.Contains(pet) && attackResInfo.SkillType != 2)
					{
						continue;
					}
					if (DljHMQDCKnJ(attackResInfo.DefenseId) && !lKuHS4aIiEk.Contains(new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex)))
					{
						cSnHSgMLPRB(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
					}
					SandGoldCandidateState value;
					bool flag = attackResInfo.SkillId == 3403 && S8WHSrdmCln.TryGetValue(pet, out value) && value.glpu8QF8TkR != 0 && r72HSe2n8qQ > value.glpu8QF8TkR && r72HSe2n8qQ <= value.glpu8QF8TkR + 2 && sSCHSPqJB9W(pet, attackResInfo) != true;
					if (flag && attackResInfo.SkillType == 1 && !sSCHSPqJB9W(pet, attackResInfo).HasValue)
					{
						S8WHSrdmCln[pet].Osju82ANo6s = true;
					}
					int num = ((attackResInfo.SkillType == 1 && !flag && OcEHMsWow99(attackResInfo)) ? (hashSet.Add(attackResInfo.OffenseId) ? 1 : 0) : 0);
					bool flag2 = (byte)num != 0;
					if (flag2)
					{
						dictionary[pet] = attackResInfo.SkillId;
					}
					bool flag3 = false;
					bool flag4 = flag2;
					if (flag4)
					{
						uint skillId2 = attackResInfo.SkillId;
						bool flag5 = skillId2 - 3404 <= 1;
						flag4 = flag5;
					}
					if (flag4 && attackResInfo.Weather != 0)
					{
						QP3HSHT9rn1(attackResInfo.Weather, r72HSe2n8qQ + attackResInfo.SkillBgFlag);
						flag3 = true;
					}
					if (S8WHSrdmCln.TryGetValue(pet, out var value2))
					{
						if (flag2)
						{
							Use(pet, value2, attackResInfo);
						}
						if (attackResInfo.SkillId == 3403 && OcEHMsWow99(attackResInfo) && hashSet2.Add(pet))
						{
							eorHSGa0Wms(pet, value2, attackResInfo, flag2, dictionary.GetValueOrDefault(pet));
						}
						if (flag2 && attackResInfo.SkillId == 3410 && attackResInfo.Weather != 0)
						{
							QP3HSHT9rn1(attackResInfo.Weather, r72HSe2n8qQ + attackResInfo.SkillBgFlag);
							flag3 = true;
						}
						if (flag2)
						{
							HashSet<int> hashSet4 = ijvHSEIHqCT(pet, attackResInfo.SkillId);
							if (hashSet4 != null && hashSet4.Count > 0)
							{
								value2.OL7u8X6QMHb = hashSet4;
								value2.bPXu8k1ie1Q = ((attackResInfo.SkillId == 3402) ? "已按瀚海独立提示回复校准（召唤前）。" : "已按专属清PP/回PP及同额提示回复校准。");
								if (attackResInfo.Weather != 0 && !flag3 && attackResInfo.SkillId != 3402)
								{
									QP3HSHT9rn1(attackResInfo.Weather, r72HSe2n8qQ + attackResInfo.SkillBgFlag);
									value2.OL7u8X6QMHb.UnionWith(hashSet4);
									flag3 = true;
								}
							}
						}
						if (attackResInfo != null && attackResInfo.SkillId == 3402 && attackResInfo.SkillType == 5 && attackResInfo.Weather == 0 && !attackResInfo.IsMiss && dictionary.TryGetValue(pet, out var value3) && value3 != 3402 && S4gHMfpFRt3(pet) == true)
						{
							int[] array = LKtHSuHxIRm(pet, attackResInfo.AttackAffects).Distinct().ToArray();
							if (array.Length == 1)
							{
								value2.OL7u8X6QMHb = new HashSet<int> { array[0] };
								value2.bPXu8k1ie1Q = "已按本轮瀚海尾段清PP、回PP和同额回复校准。";
							}
						}
					}
					foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
					{
						string item = JsonSerializer.Serialize(new
						{
							attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillType, attackResInfo.SkillId, attackAffect.Id, attackAffect.Index, attackAffect.IsPp, attackAffect.HpVar, attackAffect.ProVars, attackAffect.PpVar,
							attackAffect.HasAllHp, attackAffect.AllSpiritsHp
						});
						if (hashSet3.Add(item))
						{
							egOHSodT79Z(attackAffect);
						}
					}
					if (attackResInfo.Weather != 0 && !flag3)
					{
						QP3HSHT9rn1(attackResInfo.Weather, r72HSe2n8qQ + attackResInfo.SkillBgFlag);
					}
				}
				else
				{
					jUrHS61Xd0l(buffAffect);
					BuffAffect other = buffAffect.Other;
					if (other != null)
					{
						jUrHS61Xd0l(other);
					}
				}
			}
			else
			{
				if (DnNHMkjRwYk(kP2HSnFUkq8) && nLBHSFl8pTF != 0 && nLBHSFl8pTF <= entryEvent.EgLu8vHwmpS())
				{
					QP3HSHT9rn1(100, 0u);
				}
				cSnHSgMLPRB(entryEvent.Rriu8ZOPmyu().Id, entryEvent.Rriu8ZOPmyu().NewIndex);
			}
		}
		if (DnNHMkjRwYk(kP2HSnFUkq8) && nLBHSFl8pTF != 0 && nLBHSFl8pTF <= WPhHSix1n8j)
		{
			QP3HSHT9rn1(100, 0u);
		}
	}

	private HashSet<int>? ijvHSEIHqCT(Pet P_0, uint P_1)
	{
		CallbackScope54_0 CS_0024_003C_003E8__locals10 = new CallbackScope54_0();
		CS_0024_003C_003E8__locals10.wZZuOkGhQ5o = P_0;
		CS_0024_003C_003E8__locals10.UQhuOpFHfQ0 = P_1;
		if (CS_0024_003C_003E8__locals10.UQhuOpFHfQ0 != 3402 && S4gHMfpFRt3(CS_0024_003C_003E8__locals10.wZZuOkGhQ5o) != true)
		{
			return null;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (AttackResInfo item in from a in BodHSJc1KYY.OfType<AttackResInfo>()
			where a.OffenseId == CS_0024_003C_003E8__locals10.wZZuOkGhQ5o.UU0u8YvXARd() && a.OffenseIndex == CS_0024_003C_003E8__locals10.wZZuOkGhQ5o.n6Zu8irNWKM() && a.SkillType == 1 && a.SkillId == CS_0024_003C_003E8__locals10.UQhuOpFHfQ0
			select a)
		{
			AttackAffect[] array = item.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals10.wZZuOkGhQ5o.UU0u8YvXARd() && f.Index == CS_0024_003C_003E8__locals10.wZZuOkGhQ5o.n6Zu8irNWKM()).ToArray();
			HashSet<int> other = array.Where(delegate(AttackAffect f)
			{
				if (f.HpVar.HitTimes > 0)
				{
					short hpV = f.HpVar.HpV;
					if (hpV >= 1)
					{
						return hpV <= 5;
					}
					return false;
				}
				return false;
			}).Select((Func<AttackAffect, int>)((AttackAffect f) => f.HpVar.HpV)).ToHashSet();
			if (item.SkillId != 3402 || item.SkillType != 1)
			{
				hashSet.UnionWith(LKtHSuHxIRm(CS_0024_003C_003E8__locals10.wZZuOkGhQ5o, array));
			}
			else if (array.Count((AttackAffect f) => f.HpVar.HitTimes > 0 && f.HpVar.HpV > 0) >= 2)
			{
				hashSet.UnionWith(other);
			}
		}
		if (hashSet.Count <= 0)
		{
			return null;
		}
		return hashSet;
	}

	[IteratorStateMachine(typeof(SeaPpHintsIterator))]
	private IEnumerable<int> LKtHSuHxIRm(Pet P_0, IEnumerable<AttackAffect> P_1)
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new SeaPpHintsIterator(-2)
		{
			_003C_003E4__this = this,
			_003C_003E3__pet = P_0,
			_003C_003E3__affects = P_1
		};
	}

	private void Use(Pet pet, SandGoldCandidateState state, AttackResInfo a)
	{
		CallbackScope56_0 callbackScope56_ = new CallbackScope56_0();
		callbackScope56_.CaauDglxEB0 = pet;
		callbackScope56_.G5suDHgrxxg = a;
		callbackScope56_.CfruD0I0sXs = this;
		callbackScope56_.a5duDEi31T1 = state;
		if (callbackScope56_.G5suDHgrxxg.SkillId == 3402)
		{
			callbackScope56_.a5duDEi31T1.mKlu8R50YF8 = r72HSe2n8qQ + 6;
			callbackScope56_.a5duDEi31T1.TEqu8NHBqLW = false;
		}
		if (callbackScope56_.G5suDHgrxxg.SkillId == 3410 && !callbackScope56_.G5suDHgrxxg.IsMiss)
		{
			CallbackScope56_1 CS_0024_003C_003E8__locals30 = new CallbackScope56_1();
			CS_0024_003C_003E8__locals30.j89uDGqmopV = callbackScope56_;
			CS_0024_003C_003E8__locals30.JLyuDP3ylYc = ROZHSKWl86q(JQpHMNmelfF(CS_0024_003C_003E8__locals30.j89uDGqmopV.CaauDglxEB0.UU0u8YvXARd()));
			CS_0024_003C_003E8__locals30.m4AuDKZTccB = CS_0024_003C_003E8__locals30.j89uDGqmopV.G5suDHgrxxg.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals30.j89uDGqmopV.CaauDglxEB0.UU0u8YvXARd() && f.Index != CS_0024_003C_003E8__locals30.j89uDGqmopV.CaauDglxEB0.n6Zu8irNWKM() && f.BuffVars.Any(delegate(BuffInfo b)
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
			}));
			GGwHMAoi4Xu(CS_0024_003C_003E8__locals30.j89uDGqmopV.a5duDEi31T1, delegate(int n)
			{
				CallbackScope56_2 CS_0024_003C_003E8__locals41 = new CallbackScope56_2();
				CS_0024_003C_003E8__locals41.OfIuDMq91Nm = ((n >= 3) ? (n / 2) : n);
				bool? flag3 = ((CS_0024_003C_003E8__locals30.j89uDGqmopV.G5suDHgrxxg.Weather == 0) ? (((n >= 3) | CS_0024_003C_003E8__locals30.m4AuDKZTccB) ? new bool?(true) : ((CS_0024_003C_003E8__locals30.j89uDGqmopV.CfruD0I0sXs.kP2HSnFUkq8 >= 0) ? new bool?(!DnNHMkjRwYk(CS_0024_003C_003E8__locals30.j89uDGqmopV.CfruD0I0sXs.kP2HSnFUkq8)) : ((bool?)null))) : new bool?(!DnNHMkjRwYk(CS_0024_003C_003E8__locals30.j89uDGqmopV.G5suDHgrxxg.Weather)));
				bool? flag4 = flag3;
				if (flag4 == false)
				{
					return new int[1] { CS_0024_003C_003E8__locals41.OfIuDMq91Nm };
				}
				return (flag4 != true) ? CS_0024_003C_003E8__locals30.JLyuDP3ylYc.Select((int g) => CS_0024_003C_003E8__locals41.OfIuDMq91Nm + g).Append(CS_0024_003C_003E8__locals41.OfIuDMq91Nm) : CS_0024_003C_003E8__locals30.JLyuDP3ylYc.Select((int g) => CS_0024_003C_003E8__locals41.OfIuDMq91Nm + g);
			});
		}
		bool flag = callbackScope56_.a5duDEi31T1.mKlu8R50YF8 > r72HSe2n8qQ || callbackScope56_.a5duDEi31T1.TEqu8NHBqLW;
		if (!flag)
		{
			goto IL_01d8;
		}
		CombatSkill combatSkill = CTCHSVDZ2uO?.Skill(callbackScope56_.G5suDHgrxxg.SkillId);
		bool flag2;
		if (combatSkill != null && combatSkill.Property == 9 && combatSkill.PowerValue > 0)
		{
			int damageType = combatSkill.DamageType;
			if ((uint)(damageType - 1) <= 1u)
			{
				flag2 = true;
				goto IL_03b3;
			}
		}
		flag2 = false;
		goto IL_03b3;
		IL_03b3:
		flag = flag2;
		goto IL_01d8;
		IL_01d8:
		if (!flag || callbackScope56_.G5suDHgrxxg.IsMiss)
		{
			return;
		}
		CallbackScope56_3 CS_0024_003C_003E8__locals39 = new CallbackScope56_3();
		CS_0024_003C_003E8__locals39.OK6uD5rMrqV = callbackScope56_;
		CS_0024_003C_003E8__locals39.zBPuDxtQTMv = J5iHSLkNOOv.GetValueOrDefault(CS_0024_003C_003E8__locals39.OK6uD5rMrqV.CaauDglxEB0);
		SpiritState spiritState = CS_0024_003C_003E8__locals39.zBPuDxtQTMv;
		int num = ((spiritState != null) ? spiritState.Stages[0] : 0);
		int[] array = CS_0024_003C_003E8__locals39.OK6uD5rMrqV.G5suDHgrxxg.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals39.OK6uD5rMrqV.CaauDglxEB0.UU0u8YvXARd() && f.Index == CS_0024_003C_003E8__locals39.OK6uD5rMrqV.CaauDglxEB0.n6Zu8irNWKM()).Select((Func<AttackAffect, int>)((AttackAffect f) => f.ProVars.Pa)).ToArray();
		int[] array2 = array;
		foreach (int num3 in array2)
		{
			num = Math.Clamp(num + num3, -6, 6);
		}
		CS_0024_003C_003E8__locals39.QIsuDcA6eOK = PrTHMTcQZkX((int)Math.Ceiling(1.0 + (double)num * 0.5));
		CS_0024_003C_003E8__locals39.RE3uDrtfXAN = PrTHMTcQZkX((int)Math.Ceiling(1.0 + (double)Math.Min(6, num + 1) * 0.5));
		if (CS_0024_003C_003E8__locals39.OK6uD5rMrqV.G5suDHgrxxg.SkillId != 3404)
		{
			GGwHMAoi4Xu(CS_0024_003C_003E8__locals39.OK6uD5rMrqV.a5duDEi31T1, delegate(int n)
			{
				if (n != 5)
				{
					return new int[1] { n };
				}
				object obj = ((CS_0024_003C_003E8__locals39.zBPuDxtQTMv != null && (CS_0024_003C_003E8__locals39.zBPuDxtQTMv.IntensifyLock & 1) != 0) ? new int[1] { CS_0024_003C_003E8__locals39.QIsuDcA6eOK } : new int[2] { CS_0024_003C_003E8__locals39.QIsuDcA6eOK, CS_0024_003C_003E8__locals39.RE3uDrtfXAN });
				IEnumerable<int> first = (IEnumerable<int>)obj;
				IEnumerable<int> second;
				if (CS_0024_003C_003E8__locals39.OK6uD5rMrqV.a5duDEi31T1.TEqu8NHBqLW)
				{
					IEnumerable<int> enumerable = new int[1] { n };
					second = enumerable;
				}
				else
				{
					IEnumerable<int> enumerable = Array.Empty<int>();
					second = enumerable;
				}
				return first.Concat(second);
			});
			return;
		}
		GGwHMAoi4Xu(CS_0024_003C_003E8__locals39.OK6uD5rMrqV.a5duDEi31T1, delegate(int n)
		{
			IEnumerable<int> result;
			if (n == 5)
			{
				result = Enumerable.Range(0, CS_0024_003C_003E8__locals39.OK6uD5rMrqV.a5duDEi31T1.TEqu8NHBqLW ? 6 : 5);
			}
			else
			{
				IEnumerable<int> enumerable = new int[1] { n };
				result = enumerable;
			}
			return result;
		});
	}

	private int[] ROZHSKWl86q(uint P_0)
	{
		CallbackScope57_0 CS_0024_003C_003E8__locals7 = new CallbackScope57_0();
		CS_0024_003C_003E8__locals7.aaIuDObjFbL = P_0;
		CS_0024_003C_003E8__locals7.V3juDDycVlU = this;
		SpiritState[] source = J5iHSLkNOOv.Where(delegate(KeyValuePair<Pet, SpiritState> p)
		{
			KeyValuePair<Pet, SpiritState> keyValuePair = p;
			int result;
			if (keyValuePair.Key.UU0u8YvXARd() == CS_0024_003C_003E8__locals7.aaIuDObjFbL)
			{
				keyValuePair = p;
				result = ((keyValuePair.Key.n6Zu8irNWKM() != CS_0024_003C_003E8__locals7.V3juDDycVlU.v3UHSOp9AsH.GetValueOrDefault(CS_0024_003C_003E8__locals7.aaIuDObjFbL)) ? 1 : 0);
			}
			else
			{
				result = 0;
			}
			return (byte)result != 0;
		}).Select(delegate(KeyValuePair<Pet, SpiritState> p)
		{
			KeyValuePair<Pet, SpiritState> keyValuePair = p;
			return keyValuePair.Value;
		}).ToArray();
		if (source.Any((SpiritState p) => p.Id == 0 || p.MaxHp == 0))
		{
			return new int[3] { 0, 1, 2 };
		}
		SpiritState[] array = source.Where((SpiritState p) => p.Hp == 0).ToArray();
		if (array.Length == 0)
		{
			return new int[1];
		}
		if (array.Any((SpiritState p) => !p.PpKnown))
		{
			return new int[3] { 0, 1, 2 };
		}
		CS_0024_003C_003E8__locals7.KUIuDJI9dAT = array.Max((SpiritState p) => p.Pps.Sum((byte pp) => pp));
		List<(int, int)> list = new List<(int, int)>();
		foreach (SpiritState item in array.Where((SpiritState p) => p.Pps.Sum((byte pp) => pp) == CS_0024_003C_003E8__locals7.KUIuDJI9dAT))
		{
			if (item.SkillIds.Any((ushort id) => id == 0))
			{
				return new int[3] { 0, 1, 2 };
			}
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			do
			{
				if (!PpImmunity.Contains(item.SkillIds[num3]))
				{
					int? num4 = CTCHSVDZ2uO?.Skill(item.SkillIds[num3])?.PpMax;
					int? num5 = num4;
					int valueOrDefault = num5.GetValueOrDefault();
					if (valueOrDefault <= 0)
					{
						return new int[3] { 0, 1, 2 };
					}
					num += item.Pps[num3];
					num2 += valueOrDefault;
				}
				num3++;
			}
			while (num3 < 4);
			list.Add((num, num2));
		}
		if (list.Count == 0)
		{
			return new int[1];
		}
		return list.Select<(int, int), int>(((int Left, int Max) p) => (p.Max != 0) ? ((p.Left * 2 >= p.Max) ? 2 : ((p.Left * 5 >= p.Max) ? 1 : 0)) : 0).Distinct().ToArray();
	}

	private bool? sSCHSPqJB9W(Pet P_0, AttackResInfo P_1)
	{
		CallbackScope58_0 CS_0024_003C_003E8__locals20 = new CallbackScope58_0();
		CS_0024_003C_003E8__locals20.KSvuDikrG6X = P_0;
		CS_0024_003C_003E8__locals20.c5BuDn56dfC = J5iHSLkNOOv.GetValueOrDefault(CS_0024_003C_003E8__locals20.KSvuDikrG6X);
		CS_0024_003C_003E8__locals20.fj3uDFau6DP = ((CS_0024_003C_003E8__locals20.c5BuDn56dfC == null) ? (-1) : Array.IndexOf(CS_0024_003C_003E8__locals20.c5BuDn56dfC.SkillIds, (ushort)3403));
		if (CS_0024_003C_003E8__locals20.c5BuDn56dfC == null || !CS_0024_003C_003E8__locals20.c5BuDn56dfC.PpKnown || CS_0024_003C_003E8__locals20.fj3uDFau6DP < 0)
		{
			return null;
		}
		CS_0024_003C_003E8__locals20.OkKuD7jyNA8 = P_1.AttackAffects.FirstOrDefault((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals20.KSvuDikrG6X.UU0u8YvXARd() && f.Index == CS_0024_003C_003E8__locals20.KSvuDikrG6X.n6Zu8irNWKM() && f.IsPp && f.PpVar.Length >= 4)?.PpVar;
		if (CS_0024_003C_003E8__locals20.OkKuD7jyNA8 == null)
		{
			return null;
		}
		if (CS_0024_003C_003E8__locals20.OkKuD7jyNA8[CS_0024_003C_003E8__locals20.fj3uDFau6DP] >= CS_0024_003C_003E8__locals20.c5BuDn56dfC.Pps[CS_0024_003C_003E8__locals20.fj3uDFau6DP])
		{
			return false;
		}
		if ((from i in Enumerable.Range(0, 4)
			where i != CS_0024_003C_003E8__locals20.fj3uDFau6DP
			select i).All((int i) => CS_0024_003C_003E8__locals20.OkKuD7jyNA8[i] >= CS_0024_003C_003E8__locals20.c5BuDn56dfC.Pps[i]))
		{
			return true;
		}
		return null;
	}

	private void eorHSGa0Wms(Pet P_0, SandGoldCandidateState P_1, AttackResInfo P_2, bool P_3, uint P_4)
	{
		CallbackScope59_0 CS_0024_003C_003E8__locals11 = new CallbackScope59_0();
		CS_0024_003C_003E8__locals11.tw4uD3gk2pM = P_0;
		bool flag = P_3 && sSCHSPqJB9W(CS_0024_003C_003E8__locals11.tw4uD3gk2pM, P_2) == true;
		if (P_1.glpu8QF8TkR == 0 || r72HSe2n8qQ > P_1.glpu8QF8TkR + 2 || flag)
		{
			if (!P_3)
			{
				P_1.OL7u8X6QMHb = Enumerable.Range(0, 6).ToHashSet();
				P_1.Osju82ANo6s = true;
				P_1.bPXu8k1ie1Q = "浊云起始段缺失，保留砂金候选。";
				return;
			}
			P_1.glpu8QF8TkR = r72HSe2n8qQ;
			P_1.aMBu89tH3jg = kP2HSnFUkq8;
			P_1.Osju82ANo6s = false;
			GGwHMAoi4Xu(P_1, (int n) => (n < 3) ? new int[1] { n } : new int[2]
			{
				n,
				n - 1
			});
			return;
		}
		if (P_1.Osju82ANo6s)
		{
			P_1.OL7u8X6QMHb = Enumerable.Range(0, 6).ToHashSet();
			P_1.bPXu8k1ie1Q = "浊云主动/续段身份未定，保留候选。";
			return;
		}
		if (r72HSe2n8qQ != P_1.glpu8QF8TkR + 2)
		{
			goto IL_0361;
		}
		CallbackScope59_1 CS_0024_003C_003E8__locals13 = new CallbackScope59_1();
		CS_0024_003C_003E8__locals13.BxSuDWRifXq = ((P_1.aMBu89tH3jg < 0 || kP2HSnFUkq8 < 0) ? ((bool?)null) : new bool?(DnNHMkjRwYk(P_1.aMBu89tH3jg) && suJHMpTRQPq(P_1.aMBu89tH3jg) != suJHMpTRQPq(kP2HSnFUkq8)));
		GGwHMAoi4Xu(P_1, (int n) => v1xHM1s7x7M(n, n + 1, CS_0024_003C_003E8__locals13.BxSuDWRifXq));
		SpiritState valueOrDefault = J5iHSLkNOOv.GetValueOrDefault(CS_0024_003C_003E8__locals11.tw4uD3gk2pM);
		int[] source = P_2.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals11.tw4uD3gk2pM.UU0u8YvXARd() && f.Index == CS_0024_003C_003E8__locals11.tw4uD3gk2pM.n6Zu8irNWKM() && f.HpVar.HitTimes > 0).Select((Func<AttackAffect, int>)((AttackAffect f) => f.HpVar.HpLeft)).Prepend(valueOrDefault?.Hp ?? 0)
			.ToArray();
		CS_0024_003C_003E8__locals13.DThuDqSSdVY = ((valueOrDefault == null || valueOrDefault.MaxHp <= 0) ? ((bool?)null) : (source.All((int h) => h <= 200) ? new bool?(true) : (source.All((int h) => h > 200) ? new bool?(false) : ((bool?)null))));
		GGwHMAoi4Xu(P_1, delegate(int n)
		{
			IEnumerable<int> result;
			if (n > 1)
			{
				result = v1xHM1s7x7M(n, n - 1, CS_0024_003C_003E8__locals13.DThuDqSSdVY);
			}
			else
			{
				IEnumerable<int> enumerable = new int[1] { n };
				result = enumerable;
			}
			return result;
		});
		CS_0024_003C_003E8__locals13.goSuDvGvM2u = false;
		bool flag2 = ((P_4 == 0 || P_4 - 204 <= 1 || P_4 == 3403) ? true : false);
		bool flag3 = !flag2;
		CombatSkill combatSkill = null;
		bool flag4;
		if (flag3)
		{
			combatSkill = CTCHSVDZ2uO?.Skill(P_4);
			if (combatSkill != null && combatSkill.PowerValue > 0)
			{
				int damageType = combatSkill.DamageType;
				if ((uint)(damageType - 1) <= 1u)
				{
					flag4 = true;
					goto IL_0410;
				}
			}
			flag4 = false;
			goto IL_0410;
		}
		goto IL_0373;
		IL_0410:
		flag3 = flag4;
		goto IL_0373;
		IL_0361:
		P_1.aMBu89tH3jg = kP2HSnFUkq8;
		return;
		IL_0373:
		if (flag3)
		{
			int num = ((valueOrDefault == null) ? (-1) : Array.IndexOf(valueOrDefault.SkillIds, (ushort)P_4));
			CS_0024_003C_003E8__locals13.goSuDvGvM2u = ((valueOrDefault != null && valueOrDefault.PpKnown && num >= 0 && combatSkill.PpMax > 0) ? new bool?(valueOrDefault.Pps[num] <= combatSkill.PpMax / 2) : ((bool?)null));
		}
		GGwHMAoi4Xu(P_1, delegate(int n)
		{
			IEnumerable<int> result;
			if (n > 1)
			{
				result = v1xHM1s7x7M(n, n - 1, CS_0024_003C_003E8__locals13.goSuDvGvM2u);
			}
			else
			{
				IEnumerable<int> enumerable = new int[1] { n };
				result = enumerable;
			}
			return result;
		});
		P_1.glpu8QF8TkR = 0u;
		goto IL_0361;
	}

	private void jUrHS61Xd0l(BuffAffect P_0)
	{
		if (J5iHSLkNOOv.TryGetValue(new Pet(P_0.Id, P_0.Index), out var value) && (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpV != 0))
		{
			value.Hp = P_0.HpVar.HpLeft;
		}
	}

	private void egOHSodT79Z(AttackAffect P_0)
	{
		if (J5iHSLkNOOv.TryGetValue(new Pet(P_0.Id, P_0.Index), out var value))
		{
			if (P_0.HpVar.HitTimes > 0 || (!P_0.IsPp && P_0.HpVar.HpV != 0))
			{
				value.Hp = P_0.HpVar.HpLeft;
			}
			if (P_0.IsPp && P_0.PpVar.Length >= 4)
			{
				P_0.PpVar.CopyTo(value.Pps, 0);
				value.PpKnown |= P_0.PpVar.Any((byte pp) => pp > 0);
			}
			int[] array = new int[8]
			{
				P_0.ProVars.Pa,
				P_0.ProVars.Pd,
				P_0.ProVars.Ma,
				P_0.ProVars.Md,
				P_0.ProVars.Ve,
				P_0.ProVars.Sp,
				P_0.ProVars.Dp,
				P_0.ProVars.Crit
			};
			for (int num = 0; num < 8; num++)
			{
				value.Stages[num] = Math.Clamp(value.Stages[num] + array[num], (num == 5) ? (-12) : (-6), 6);
			}
		}
		if (!P_0.HasAllHp)
		{
			return;
		}
		for (int num2 = 0; num2 < P_0.AllSpiritsHp.Count && num2 < 6; num2++)
		{
			if (J5iHSLkNOOv.TryGetValue(new Pet(P_0.Id, (byte)(num2 + 1)), out var value2))
			{
				value2.Hp = P_0.AllSpiritsHp[num2];
			}
		}
	}

	private bool ehNHSMhOgZT()
	{
		bool flag = false;
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(O7iHScCedtr.MyUin, O7iHScCedtr.MySpirits),
			(O7iHScCedtr.RivalUin, O7iHScCedtr.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				if (UaHHM9vTHn7(item) && S8WHSrdmCln.TryGetValue(new Pet(p_, (byte)item.Index), out var value))
				{
					string text = ((value.OL7u8X6QMHb.Count == 1) ? value.OL7u8X6QMHb.Single().ToString() : (string.Join('/', value.OL7u8X6QMHb.Order()) + "（候选）"));
					int num = value.OL7u8X6QMHb.Min();
					int num2 = value.OL7u8X6QMHb.Max();
					string text2 = ((num == num2) ? num.ToString() : ((value.OL7u8X6QMHb.Count != num2 - num + 1) ? string.Join("或", value.OL7u8X6QMHb.Order()) : $"{num}–{num2}"));
					string text3 = text2;
					TalentDisplayMark talentDisplayMark = new TalentDisplayMark("sand_gold", "砂金：" + text + " / 5\n自身全局资源，换下保留，本局结束清空。\n毒绞有天气入场、瀚海天气变更及专属技能可获得/消耗；未知PP不当0层。" + ((value.bPXu8k1ie1Q.Length > 0) ? ("\n" + value.bPXu8k1ie1Q) : ""), null, HoverOnly: true, "砂金 " + text3 + "/5");
					flag |= item.TalentDisplayMarks.GetValueOrDefault("sand_gold/self") != talentDisplayMark;
					item.TalentDisplayMarks["sand_gold/self"] = talentDisplayMark;
				}
				else
				{
					flag |= item.TalentDisplayMarks.Remove("sand_gold/self");
				}
			}
		}
		return flag;
	}

	[CompilerGenerated]
	private bool xdiHSSyJJpZ(object P_0)
	{
		if (P_0 is EntryEvent entryEvent)
		{
			return entryEvent.EgLu8vHwmpS() <= r72HSe2n8qQ;
		}
		return true;
	}

	[CompilerGenerated]
	private bool tgHHSxHcjr0(EntryEvent P_0)
	{
		return P_0.EgLu8vHwmpS() > r72HSe2n8qQ;
	}

	static SandGoldMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
