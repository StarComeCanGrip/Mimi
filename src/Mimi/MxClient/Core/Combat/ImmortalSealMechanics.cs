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

public sealed class ImmortalSealMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint ES6EkwuGfkv = P_0;

		[CompilerGenerated]
		private byte aJKEkCswYX2 = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint Q1TEkBhnXNv()
		{
			return ES6EkwuGfkv;
		}

		[SpecialName]
		[CompilerGenerated]
		public void JcCEkj8nfuA(uint P_0)
		{
			ES6EkwuGfkv = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte JZyEkUsaPto()
		{
			return aJKEkCswYX2;
		}

		[SpecialName]
		[CompilerGenerated]
		public void vuGEkmPQZxG(byte P_0)
		{
			aJKEkCswYX2 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (nJTEkqvJ07p(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool nJTEkqvJ07p(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(Q1TEkBhnXNv().ToString());
			P_0.Append(", Index = ");
			P_0.Append(JZyEkUsaPto().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(ES6EkwuGfkv) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(aJKEkCswYX2);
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
			if (EqualityComparer<uint>.Default.Equals(ES6EkwuGfkv, P_0.ES6EkwuGfkv))
			{
				return EqualityComparer<byte>.Default.Equals(aJKEkCswYX2, P_0.aJKEkCswYX2);
			}
			return false;
		}

		[CompilerGenerated]
		public void DNcEkvO8cj4(out uint P_0, out byte P_1)
		{
			P_0 = Q1TEkBhnXNv();
			P_1 = JZyEkUsaPto();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Plan(int P_0, bool P_1, uint P_2) : IEquatable<Plan>
	{
		[CompilerGenerated]
		private int XupEk1VH6qy = P_0;

		[CompilerGenerated]
		private bool PRdEkfL75hC = P_1;

		[CompilerGenerated]
		private uint XiBEkzhpiiw = P_2;

		[SpecialName]
		[CompilerGenerated]
		public int ksZEkQAOs88()
		{
			return XupEk1VH6qy;
		}

		[SpecialName]
		[CompilerGenerated]
		public void MRdEkNf3fGC(int P_0)
		{
			XupEk1VH6qy = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool A4vEk98JhbQ()
		{
			return PRdEkfL75hC;
		}

		[SpecialName]
		[CompilerGenerated]
		public void xb5Ekk4pnfP(bool P_0)
		{
			PRdEkfL75hC = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint jYREksHXbDH()
		{
			return XiBEkzhpiiw;
		}

		[SpecialName]
		[CompilerGenerated]
		public void jFYEkTdZTrQ(uint P_0)
		{
			XiBEkzhpiiw = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Plan");
			stringBuilder.Append(" { ");
			if (YVyEkX4HYhl(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool YVyEkX4HYhl(StringBuilder P_0)
		{
			P_0.Append("Remaining = ");
			P_0.Append(ksZEkQAOs88().ToString());
			P_0.Append(", Reborn = ");
			P_0.Append(A4vEk98JhbQ().ToString());
			P_0.Append(", BoostRound = ");
			P_0.Append(jYREksHXbDH().ToString());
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
			return (EqualityComparer<int>.Default.GetHashCode(XupEk1VH6qy) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(PRdEkfL75hC)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(XiBEkzhpiiw);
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
			if (EqualityComparer<int>.Default.Equals(XupEk1VH6qy, P_0.XupEk1VH6qy) && EqualityComparer<bool>.Default.Equals(PRdEkfL75hC, P_0.PRdEkfL75hC))
			{
				return EqualityComparer<uint>.Default.Equals(XiBEkzhpiiw, P_0.XiBEkzhpiiw);
			}
			return false;
		}

		[CompilerGenerated]
		public void o8MEkRpKawT(out int P_0, out bool P_1, out uint P_2)
		{
			P_0 = ksZEkQAOs88();
			P_1 = A4vEk98JhbQ();
			P_2 = jYREksHXbDH();
		}

		static Plan()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Fatal : IEquatable<Fatal>
	{
		[CompilerGenerated]
		private bool ItcEpc1NmxE;

		[CompilerGenerated]
		private HashSet<Plan> S16EprB0SRI;

		[CompilerGenerated]
		private string tkpEp5RTqmq;

		[CompilerGenerated]
		private Type fOCEpE994aH
		{
			[CompilerGenerated]
			get
			{
				return typeof(Fatal);
			}
		}

		public Fatal(bool P_0, HashSet<Plan> P_1, string P_2)
		{
			ItcEpc1NmxE = P_0;
			S16EprB0SRI = P_1;
			tkpEp5RTqmq = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool sEwEpu4FEye()
		{
			return ItcEpc1NmxE;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bGmEpK89WRW(bool P_0)
		{
			ItcEpc1NmxE = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public HashSet<Plan> VOgEpGNYA2q()
		{
			return S16EprB0SRI;
		}

		[SpecialName]
		[CompilerGenerated]
		public void bN4Ep65ab8I(HashSet<Plan> P_0)
		{
			S16EprB0SRI = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public string dkTEpMMi25v()
		{
			return tkpEp5RTqmq;
		}

		[SpecialName]
		[CompilerGenerated]
		public void aoZEpSjGXqy(string P_0)
		{
			tkpEp5RTqmq = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Fatal");
			stringBuilder.Append(" { ");
			if (H9FEpym8T9i(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool H9FEpym8T9i(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Certain = ");
			P_0.Append(sEwEpu4FEye().ToString());
			P_0.Append(", Before = ");
			P_0.Append(VOgEpGNYA2q());
			P_0.Append(", Origin = ");
			P_0.Append((object?)dkTEpMMi25v());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Fatal? P_0, Fatal? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Fatal? P_0, Fatal? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(fOCEpE994aH) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(ItcEpc1NmxE)) * -1521134295 + EqualityComparer<HashSet<Plan>>.Default.GetHashCode(S16EprB0SRI)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(tkpEp5RTqmq);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Fatal);
		}

		[CompilerGenerated]
		public bool Equals(Fatal? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && fOCEpE994aH == P_0.fOCEpE994aH && EqualityComparer<bool>.Default.Equals(ItcEpc1NmxE, P_0.ItcEpc1NmxE) && EqualityComparer<HashSet<Plan>>.Default.Equals(S16EprB0SRI, P_0.S16EprB0SRI))
				{
					return EqualityComparer<string>.Default.Equals(tkpEp5RTqmq, P_0.tkpEp5RTqmq);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Fatal vF2EpgApMyH()
		{
			return new Fatal(this);
		}

		[CompilerGenerated]
		private Fatal(Fatal P_0)
		{
			ItcEpc1NmxE = P_0.ItcEpc1NmxE;
			S16EprB0SRI = P_0.S16EprB0SRI;
			tkpEp5RTqmq = P_0.tkpEp5RTqmq;
		}

		[CompilerGenerated]
		public void AqPEpHCNJib(out bool P_0, out HashSet<Plan> P_1, out string P_2)
		{
			P_0 = sEwEpu4FEye();
			P_1 = VOgEpGNYA2q();
			P_2 = dkTEpMMi25v();
		}

		static Fatal()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class SealCandidateState
	{
		public HashSet<Plan> jDjEp8MrhHQ;

		public uint GGFEpOVB6I4;

		public bool IKkEpDPEKPU;

		public bool A29EpJ64S4v;

		public SealCandidateState()
		{
			jDjEp8MrhHQ = new HashSet<Plan>
			{
				new Plan(2, P_1: false, 0u)
			};
		}

		static SealCandidateState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope33_0
	{
		public Plan gq9Epq5gDo9;

		static CallbackScope33_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope35_0
	{
		public ImmortalSealMechanics buDEpjtwFIG;

		public uint L6kEpZlJtxq;

		internal string lpPEpvlEHkS()
		{
			return string.Join('|', from p in buDEpjtwFIG.Cdrgfs2WBw0()
				select p.Item2.TalentDisplayMarks.GetValueOrDefault("immortal-seals/self")?.ToString());
		}

		static CallbackScope35_0()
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

		public ImmortalSealMechanics _003C_003E4__this;

		private (uint, List<SpiritState>)[] _003C_003E7__wrap1;

		private int _003C_003E7__wrap2;

		private uint _003Cu_003E5__4;

		private List<SpiritState>.Enumerator _003C_003E7__wrap4;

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
				ImmortalSealMechanics immortalSealMechanics = _003C_003E4__this;
				if (num != 0)
				{
					if (num == 1)
					{
						_003C_003E1__state = -3;
						goto IL_0100;
					}
					return false;
				}
				_003C_003E1__state = -1;
				_003C_003E7__wrap1 = new(uint, List<SpiritState>)[2]
				{
					(immortalSealMechanics.GXRgz0rlPLI.MyUin, immortalSealMechanics.GXRgz0rlPLI.MySpirits),
					(immortalSealMechanics.GXRgz0rlPLI.RivalUin, immortalSealMechanics.GXRgz0rlPLI.RivalSpirits)
				};
				_003C_003E7__wrap2 = 0;
				goto IL_009b;
				IL_0100:
				if (_003C_003E7__wrap4.MoveNext())
				{
					SpiritState current = _003C_003E7__wrap4.Current;
					_003C_003E2__current = (Pet: new Pet(_003Cu_003E5__4, (byte)current.Index), Spirit: current);
					_003C_003E1__state = 1;
					return true;
				}
				_003C_003Em__Finally1();
				_003C_003E7__wrap4 = default(List<SpiritState>.Enumerator);
				_003C_003E7__wrap2++;
				goto IL_009b;
				IL_009b:
				if (_003C_003E7__wrap2 >= _003C_003E7__wrap1.Length)
				{
					_003C_003E7__wrap1 = null;
					return false;
				}
				(uint, List<SpiritState>) tuple = _003C_003E7__wrap1[_003C_003E7__wrap2];
				_003Cu_003E5__4 = tuple.Item1;
				List<SpiritState> item = tuple.Item2;
				_003C_003E7__wrap4 = item.GetEnumerator();
				_003C_003E1__state = -3;
				goto IL_0100;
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
			((IDisposable)_003C_003E7__wrap4).Dispose();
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

	[CompilerGenerated]
	private CombatModel GXRgz0rlPLI;

	public const uint Skill = 2358u;

	public const string Key = "immortal-seals/self";

	public const string Resource = "immortal_seals";

	private readonly Dictionary<Pet, SealCandidateState> bAmgzEbqkXH;

	private readonly Dictionary<Pet, int> Lpdgzu66q3B;

	private readonly Dictionary<Pet, Fatal> VS0gzKMSuiD;

	private readonly Dictionary<uint, byte> SMHgzPxkdOX;

	private readonly Dictionary<Pet, uint> MrWgzGuqlAa;

	private readonly HashSet<string> vYogz6Upp71;

	private readonly HashSet<string> rs1gzoKPhAB;

	private readonly HashSet<uint> XBFgzMaVnrk;

	private readonly HashSet<Pet> HtLgzSv7YVD;

	private uint HXRgzxWGirH;

	private uint R30gzcUootm;

	public ImmortalSealMechanics(CombatModel model)
	{
		GXRgz0rlPLI = model;
		bAmgzEbqkXH = new Dictionary<Pet, SealCandidateState>();
		Lpdgzu66q3B = new Dictionary<Pet, int>();
		VS0gzKMSuiD = new Dictionary<Pet, Fatal>();
		SMHgzPxkdOX = new Dictionary<uint, byte>();
		MrWgzGuqlAa = new Dictionary<Pet, uint>();
		vYogz6Upp71 = new HashSet<string>(StringComparer.Ordinal);
		rs1gzoKPhAB = new HashSet<string>(StringComparer.Ordinal);
		XBFgzMaVnrk = new HashSet<uint>();
		HtLgzSv7YVD = new HashSet<Pet>();
	}

	private bool Erhgfkuy6EA(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != GXRgz0rlPLI.MyUin)
			{
				return P_0 == GXRgz0rlPLI.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? pqEgfpk02U2(Pet P_0)
	{
		if (Erhgfkuy6EA(P_0.Q1TEkBhnXNv()))
		{
			return BattleState.Find((P_0.Q1TEkBhnXNv() == GXRgz0rlPLI.MyUin) ? GXRgz0rlPLI.MySpirits : GXRgz0rlPLI.RivalSpirits, P_0.JZyEkUsaPto());
		}
		return null;
	}

	[IteratorStateMachine(typeof(PetsIterator))]
	private IEnumerable<(Pet, SpiritState)> Cdrgfs2WBw0()
	{
		//yield-return decompiler failed: Unexpected instruction in Iterator.Dispose()
		return new PetsIterator(-2)
		{
			_003C_003E4__this = this
		};
	}

	public void Reset()
	{
		foreach (var item in Cdrgfs2WBw0())
		{
			item.Item2.TalentDisplayMarks.Remove("immortal-seals/self");
		}
		bAmgzEbqkXH.Clear();
		Lpdgzu66q3B.Clear();
		VS0gzKMSuiD.Clear();
		SMHgzPxkdOX.Clear();
		MrWgzGuqlAa.Clear();
		vYogz6Upp71.Clear();
		rs1gzoKPhAB.Clear();
		XBFgzMaVnrk.Clear();
		HtLgzSv7YVD.Clear();
		HXRgzxWGirH = (R30gzcUootm = 0u);
	}

	public void Begin()
	{
		SMHgzPxkdOX[GXRgz0rlPLI.MyUin] = (byte)GXRgz0rlPLI.MyActiveIndex;
		SMHgzPxkdOX[GXRgz0rlPLI.RivalUin] = (byte)GXRgz0rlPLI.RivalActiveIndex;
		foreach (var (key, spiritState) in Cdrgfs2WBw0())
		{
			Lpdgzu66q3B[key] = spiritState.Hp;
		}
	}

	private bool HWpgfTLAdHn(Pet P_0)
	{
		if (MrWgzGuqlAa.TryGetValue(P_0, out var value) && value >= HXRgzxWGirH)
		{
			return SMHgzPxkdOX.GetValueOrDefault(P_0.Q1TEkBhnXNv()) != P_0.JZyEkUsaPto();
		}
		return false;
	}

	private void hwdgfAEGSdB(uint P_0, byte P_1, bool P_2 = false)
	{
		SpiritState spiritState = pqEgfpk02U2(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = SMHgzPxkdOX.GetValueOrDefault(P_0);
		if (valueOrDefault != P_1)
		{
			Pet key = new Pet(P_0, valueOrDefault);
			bAmgzEbqkXH.Remove(key);
			VS0gzKMSuiD.Remove(key);
			MrWgzGuqlAa[key] = Math.Max(HXRgzxWGirH, GXRgz0rlPLI.Round) + 1;
			if (P_2)
			{
				MrWgzGuqlAa.Remove(new Pet(P_0, P_1));
			}
			SMHgzPxkdOX[P_0] = P_1;
		}
	}

	public void OnReplace(ReplaceSpirit c)
	{
		if (SMHgzPxkdOX.Count == 0)
		{
			Begin();
		}
		hwdgfAEGSdB(c.Id, c.NewIndex, P_2: true);
		vuCgzgpEx4u();
	}

	public bool BeginDecision(uint round)
	{
		R30gzcUootm = Math.Max(R30gzcUootm, round);
		return vuCgzgpEx4u();
	}

	private static bool AQ6gf1ZIiaI(AttackAffect P_0)
	{
		if (P_0.HpVar.HitTimes <= 0)
		{
			if (!P_0.IsPp)
			{
				return P_0.HpVar.HpV != 0;
			}
			return false;
		}
		return true;
	}

	private static bool P4sgff20CQJ(AttackResInfo P_0)
	{
		if (!P_0.IsMiss && P_0.MyImbuff == 0)
		{
			return P_0.AttackAffects.Any((AttackAffect f) => AQ6gf1ZIiaI(f) || f.HasAllHp || f.BuffVars.Count > 0 || f.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0));
		}
		return true;
	}

	private void VmMgfzpW1OG(Pet P_0, bool P_1)
	{
		if (!bAmgzEbqkXH.TryGetValue(P_0, out var value))
		{
			return;
		}
		HashSet<Plan> hashSet = (P_1 ? new HashSet<Plan>(value.jDjEp8MrhHQ) : new HashSet<Plan>());
		foreach (Plan item in value.jDjEp8MrhHQ)
		{
			hashSet.Add((item.ksZEkQAOs88() <= 0) ? item : new Plan(item.ksZEkQAOs88() - 1, P_1: true, item.A4vEk98JhbQ() ? item.jYREksHXbDH() : (HXRgzxWGirH + 1)));
		}
		value.jDjEp8MrhHQ = hashSet;
		value.A29EpJ64S4v |= P_1;
	}

	private void WXMgzbER96I(Pet P_0, int P_1, int? P_2, string P_3, bool P_4 = false)
	{
		SpiritState spiritState = pqEgfpk02U2(P_0);
		if (spiritState == null)
		{
			return;
		}
		int valueOrDefault = Lpdgzu66q3B.GetValueOrDefault(P_0);
		Lpdgzu66q3B[P_0] = P_1;
		if (!bAmgzEbqkXH.TryGetValue(P_0, out var value))
		{
			return;
		}
		if (P_2.HasValue && P_2.GetValueOrDefault() < 0 && P_1 > 0)
		{
			VS0gzKMSuiD.Remove(P_0);
		}
		if (P_1 != 0 || valueOrDefault <= 0)
		{
			if (P_1 > 0 && VS0gzKMSuiD.TryGetValue(P_0, out var value2))
			{
				if (!(P_3 != value2.dkTEpMMi25v()) || P_4)
				{
					value.jDjEp8MrhHQ = new HashSet<Plan>(value2.VOgEpGNYA2q());
					bool p_ = !value2.sEwEpu4FEye() || !P_2.HasValue || P_2.GetValueOrDefault() <= 0 || spiritState.MaxHp == 0 || P_1 != spiritState.MaxHp;
					VmMgfzpW1OG(P_0, p_);
					if (P_2.HasValue && P_2.GetValueOrDefault() > 0)
					{
						VS0gzKMSuiD.Remove(P_0);
					}
				}
				else
				{
					VS0gzKMSuiD.Remove(P_0);
					if (valueOrDefault == 0)
					{
						VmMgfzpW1OG(P_0, P_1: true);
					}
				}
			}
			else if (valueOrDefault > 0 && P_2.HasValue && P_2.GetValueOrDefault() < 0 && -P_2.Value >= valueOrDefault && spiritState.MaxHp > 0 && P_1 == spiritState.MaxHp)
			{
				VmMgfzpW1OG(P_0, P_1: true);
			}
		}
		else
		{
			VS0gzKMSuiD[P_0] = new Fatal(P_2.HasValue && P_2.GetValueOrDefault() < 0, new HashSet<Plan>(value.jDjEp8MrhHQ), P_3);
		}
	}

	public void ObserveRound(FightResult frame, CombatCatalog? catalog = null, Action<string>? trace = null)
	{
		if (frame.Round < HXRgzxWGirH || frame.Round < GXRgz0rlPLI.Round)
		{
			return;
		}
		if (SMHgzPxkdOX.Count == 0)
		{
			Begin();
		}
		if (frame.Round != HXRgzxWGirH)
		{
			if (HXRgzxWGirH != 0 && frame.Round > HXRgzxWGirH + 1)
			{
				foreach (SealCandidateState value in bAmgzEbqkXH.Values)
				{
					value.jDjEp8MrhHQ = value.jDjEp8MrhHQ.SelectMany(delegate(Plan p)
					{
						CallbackScope33_0 CS_0024_003C_003E8__locals4 = new CallbackScope33_0();
						CS_0024_003C_003E8__locals4.gq9Epq5gDo9 = p;
						return from n in Enumerable.Range(0, CS_0024_003C_003E8__locals4.gq9Epq5gDo9.ksZEkQAOs88() + 1)
							select (n != CS_0024_003C_003E8__locals4.gq9Epq5gDo9.ksZEkQAOs88()) ? new Plan(n, P_1: true, 0u) : CS_0024_003C_003E8__locals4.gq9Epq5gDo9;
					}).ToHashSet();
					value.IKkEpDPEKPU = true;
				}
			}
			HXRgzxWGirH = frame.Round;
			vYogz6Upp71.Clear();
			rs1gzoKPhAB.Clear();
			XBFgzMaVnrk.Clear();
			HtLgzSv7YVD.Clear();
			VS0gzKMSuiD.Clear();
			foreach (var (key, spiritState) in Cdrgfs2WBw0())
			{
				Lpdgzu66q3B[key] = spiritState.Hp;
			}
			foreach (SealCandidateState value2 in bAmgzEbqkXH.Values)
			{
				value2.jDjEp8MrhHQ = value2.jDjEp8MrhHQ.Select(delegate(Plan P_0)
				{
					if (P_0.jYREksHXbDH() >= HXRgzxWGirH)
					{
						return P_0;
					}
					Plan result = P_0;
					result.jFYEkTdZTrQ(0u);
					return result;
				}).ToHashSet();
			}
		}
		foreach (FightBlock block in frame.Blocks)
		{
			Pet pet;
			int num;
			AttackResInfo? attackResInfo;
			if (!(block.Value is BuffAffect p_))
			{
				if ((attackResInfo = block.Value as AttackResInfo) is null || !Erhgfkuy6EA(attackResInfo.OffenseId) || !vYogz6Upp71.Add(JsonSerializer.Serialize(attackResInfo)))
				{
					continue;
				}
				pet = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				if (attackResInfo.SkillType == 2)
				{
					uint skillId = attackResInfo.SkillId;
					if (skillId >= 1 && skillId <= 6)
					{
						XBFgzMaVnrk.Add(pet.Q1TEkBhnXNv());
						hwdgfAEGSdB(pet.Q1TEkBhnXNv(), (byte)attackResInfo.SkillId, P_2: true);
						goto IL_0317;
					}
				}
				if (HWpgfTLAdHn(pet))
				{
					continue;
				}
				byte skillType = attackResInfo.SkillType;
				if (skillType >= 1 && skillType <= 4)
				{
					if (attackResInfo.SkillType == 1)
					{
						num = (P4sgff20CQJ(attackResInfo) ? 1 : 0);
						if (num == 0)
						{
							goto IL_022e;
						}
					}
					else
					{
						num = 1;
					}
					hwdgfAEGSdB(pet.Q1TEkBhnXNv(), pet.JZyEkUsaPto());
				}
				else
				{
					num = 0;
				}
				goto IL_022e;
			}
			kq5gzymVPT1(p_);
			continue;
			IL_0317:
			Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.Ordinal);
			string p_2 = JsonSerializer.Serialize(new { attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillId, attackResInfo.DefenseId, attackResInfo.DefenseIndex });
			foreach (AttackAffect attackAffect in attackResInfo.AttackAffects)
			{
				string text = JsonSerializer.Serialize(new { attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillId, attackResInfo.DefenseId, attackResInfo.DefenseIndex, attackAffect.Id, attackAffect.Index, attackAffect.HpVar });
				int valueOrDefault = dictionary.GetValueOrDefault(text);
				dictionary[text] = valueOrDefault + 1;
				bool flag = rs1gzoKPhAB.Add("hp/" + text + "/" + valueOrDefault);
				if (AQ6gf1ZIiaI(attackAffect) && flag)
				{
					WXMgzbER96I(new Pet(attackAffect.Id, attackAffect.Index), attackAffect.HpVar.HpLeft, attackAffect.HpVar.HpV, p_2, attackResInfo.SkillId == 2358 && attackResInfo.SkillType == 5 && attackResInfo.OffenseId == attackAffect.Id && attackResInfo.OffenseIndex == attackAffect.Index);
				}
				string text2 = JsonSerializer.Serialize(new { attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillId, attackAffect.Id, attackAffect.Index, attackAffect.AllSpiritsHp });
				if (!attackAffect.HasAllHp || !rs1gzoKPhAB.Add("all/" + text2))
				{
					continue;
				}
				for (int num2 = 0; num2 < Math.Min(6, attackAffect.AllSpiritsHp.Count); num2++)
				{
					if (flag || !AQ6gf1ZIiaI(attackAffect) || num2 + 1 != attackAffect.Index || attackAffect.AllSpiritsHp[num2] != attackAffect.HpVar.HpLeft)
					{
						WXMgzbER96I(new Pet(attackAffect.Id, (byte)(num2 + 1)), attackAffect.AllSpiritsHp[num2], null, p_2);
					}
				}
			}
			continue;
			IL_022e:
			Pet p_3 = new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
			if (num != 0 && p_3.Q1TEkBhnXNv() != pet.Q1TEkBhnXNv() && !HWpgfTLAdHn(p_3))
			{
				hwdgfAEGSdB(p_3.Q1TEkBhnXNv(), p_3.JZyEkUsaPto());
			}
			if (num != 0 && XBFgzMaVnrk.Add(pet.Q1TEkBhnXNv()) && attackResInfo.SkillType == 1 && attackResInfo.SkillId == 2358 && !attackResInfo.IsMiss && Lpdgzu66q3B.GetValueOrDefault(pet) > 0 && HtLgzSv7YVD.Add(pet))
			{
				bAmgzEbqkXH[pet] = new SealCandidateState
				{
					GGFEpOVB6I4 = HXRgzxWGirH + 7
				};
				VS0gzKMSuiD.Remove(pet);
			}
			goto IL_0317;
		}
		vuCgzgpEx4u();
		trace?.Invoke($"immortal-seals round={HXRgzxWGirH} owners={bAmgzEbqkXH.Count}");
	}

	private void kq5gzymVPT1(BuffAffect P_0)
	{
		if (rs1gzoKPhAB.Add("buff/" + JsonSerializer.Serialize(new { P_0.Id, P_0.Index, P_0.BuffId, P_0.IsRemove, P_0.HpVar })) && (P_0.HpVar.HitTimes > 0 || P_0.HpVar.HpV != 0))
		{
			WXMgzbER96I(new Pet(P_0.Id, P_0.Index), P_0.HpVar.HpLeft, P_0.HpVar.HpV, $"buff/{P_0.Id}/{P_0.Index}/{P_0.BuffId}/{P_0.IsRemove}");
		}
		BuffAffect other = P_0.Other;
		if (other != null)
		{
			kq5gzymVPT1(other);
		}
	}

	private bool vuCgzgpEx4u()
	{
		CallbackScope35_0 CS_0024_003C_003E8__locals9 = new CallbackScope35_0();
		CS_0024_003C_003E8__locals9.buDEpjtwFIG = this;
		string text = CS_0024_003C_003E8__locals9.lpPEpvlEHkS();
		foreach (var item in Cdrgfs2WBw0())
		{
			item.Item2.TalentDisplayMarks.Remove("immortal-seals/self");
		}
		CS_0024_003C_003E8__locals9.L6kEpZlJtxq = Math.Max(HXRgzxWGirH, R30gzcUootm);
		foreach (KeyValuePair<Pet, SealCandidateState> item2 in bAmgzEbqkXH)
		{
			item2.Deconstruct(out var key, out var value);
			Pet pet = key;
			SealCandidateState sealCandidateState = value;
			SpiritState spiritState = pqEgfpk02U2(pet);
			if (spiritState != null && Lpdgzu66q3B.GetValueOrDefault(pet) > 0 && SMHgzPxkdOX.GetValueOrDefault(pet.Q1TEkBhnXNv()) == pet.JZyEkUsaPto())
			{
				int num = sealCandidateState.jDjEp8MrhHQ.Min((Plan s) => s.ksZEkQAOs88());
				int num2 = sealCandidateState.jDjEp8MrhHQ.Max((Plan s) => s.ksZEkQAOs88());
				string text2 = ((num == num2) ? num.ToString() : (num + "–" + num2));
				string text3 = "不灭之印 " + text2 + "/2\n神龙现首实际施放后获得，不要求觉醒血脉；换下失效，防控结束不清印。\n受到致命伤后消耗1枚并回满重生；首次耗印重生仅令下回合技能先手+1。";
				string text4 = "";
				uint[] array = sealCandidateState.jDjEp8MrhHQ.Select((Plan s) => (s.jYREksHXbDH() != 0 && (s.jYREksHXbDH() == CS_0024_003C_003E8__locals9.L6kEpZlJtxq || s.jYREksHXbDH() == CS_0024_003C_003E8__locals9.L6kEpZlJtxq + 1)) ? s.jYREksHXbDH() : 0u).Distinct().ToArray();
				if (array.Length == 1 && array[0] != 0)
				{
					text4 = ((array[0] == CS_0024_003C_003E8__locals9.L6kEpZlJtxq) ? "·本回合先手+1" : "·下回合先手+1");
				}
				else if (array.Any((uint n) => n != 0))
				{
					text3 += "\n首次耗印及先手加成时点尚未唯一确认。";
				}
				if (sealCandidateState.GGFEpOVB6I4 > CS_0024_003C_003E8__locals9.L6kEpZlJtxq)
				{
					text3 += $"\n神龙防控余{sealCandidateState.GGFEpOVB6I4 - CS_0024_003C_003E8__locals9.L6kEpZlJtxq}回合：自身技能提供的正面强化减半；对手给的强化不受影响。";
				}
				if (sealCandidateState.A29EpJ64S4v && num != num2)
				{
					text3 += "\n合并或非满精力复起不能唯一确认印记消费，保留范围。";
				}
				if (sealCandidateState.IKkEpDPEKPU)
				{
					text3 += "\n缺少历史回合，印记数保留范围。";
				}
				Dictionary<string, TalentDisplayMark> talentDisplayMarks = spiritState.TalentDisplayMarks;
				string text5 = text3;
				object obj;
				if (text4.Length <= 0)
				{
					obj = "";
				}
				else
				{
					string text6 = text4;
					obj = "\n" + text6.Substring(1, text6.Length - 1);
				}
				talentDisplayMarks["immortal-seals/self"] = new TalentDisplayMark("immortal_seals", text5 + (string)obj, text2, HoverOnly: true, "不灭" + text2 + "/2" + text4);
			}
		}
		return text != CS_0024_003C_003E8__locals9.lpPEpvlEHkS();
	}

	[CompilerGenerated]
	private Plan WxNgzHsIVAa(Plan P_0)
	{
		if (P_0.jYREksHXbDH() >= HXRgzxWGirH)
		{
			return P_0;
		}
		Plan result = P_0;
		result.jFYEkTdZTrQ(0u);
		return result;
	}

	static ImmortalSealMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
