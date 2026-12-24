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

public sealed class GuardFormulaObserver
{
	private  struct Pet : IEquatable<Pet>
	{
		[CompilerGenerated]
		private  uint PZgEwp3uAit;

		[CompilerGenerated]
		private  byte yfnEwsZQV3S;

		public Pet(uint P_0, byte P_1)
		{
			PZgEwp3uAit = P_0;
			yfnEwsZQV3S = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint SKCEwRcYFrg()
		{
			return PZgEwp3uAit;
		}

		[SpecialName]
		[CompilerGenerated]
		public void HAPEwQTMPAD(uint P_0)
		{
			PZgEwp3uAit = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte pvFEw23HRKM()
		{
			return yfnEwsZQV3S;
		}

		[SpecialName]
		[CompilerGenerated]
		public void CK1Ew9j80GP(byte P_0)
		{
			yfnEwsZQV3S = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (PPREwhjtXer(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			else
			{
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool PPREwhjtXer(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(SKCEwRcYFrg().ToString());
			P_0.Append(", Index = ");
			P_0.Append(pvFEw23HRKM().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(PZgEwp3uAit) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(yfnEwsZQV3S);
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
			if (EqualityComparer<uint>.Default.Equals(PZgEwp3uAit, P_0.PZgEwp3uAit))
			{
				return EqualityComparer<byte>.Default.Equals(yfnEwsZQV3S, P_0.yfnEwsZQV3S);
			}
			return false;
		}

		[CompilerGenerated]
		public void mvAEwXTUuY3(out uint P_0, out byte P_1)
		{
			P_0 = SKCEwRcYFrg();
			P_1 = pvFEw23HRKM();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private  struct ActionKey : IEquatable<ActionKey>
	{
		[CompilerGenerated]
		private readonly Pet F5UECEjrFKI;

		[CompilerGenerated]
		private readonly byte jKhECuTHHAZ;

		[CompilerGenerated]
		private  uint AyIECKyMDCP;

		public Pet Pet
		{
			[CompilerGenerated]
			get
			{
				return F5UECEjrFKI;
			}
			[CompilerGenerated]
			init
			{
				F5UECEjrFKI = value;
			}
		}

		public byte Type
		{
			[CompilerGenerated]
			get
			{
				return jKhECuTHHAZ;
			}
			[CompilerGenerated]
			init
			{
				jKhECuTHHAZ = value;
			}
		}

		public ActionKey(Pet P_0, byte P_1, uint P_2)
		{
			F5UECEjrFKI = P_0;
			jKhECuTHHAZ = P_1;
			AyIECKyMDCP = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint OmuECg7QdLo()
		{
			return AyIECKyMDCP;
		}

		[SpecialName]
		[CompilerGenerated]
		public void x7oECHPdSZe(uint P_0)
		{
			AyIECKyMDCP = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ActionKey");
			stringBuilder.Append(" { ");
			if (lXnEwA0IFXu(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool lXnEwA0IFXu(StringBuilder P_0)
		{
			P_0.Append("Pet = ");
			P_0.Append(Pet.ToString());
			P_0.Append(", Type = ");
			P_0.Append(Type.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(OmuECg7QdLo().ToString());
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
			return (EqualityComparer<Pet>.Default.GetHashCode(F5UECEjrFKI) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(jKhECuTHHAZ)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(AyIECKyMDCP);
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
			if (EqualityComparer<Pet>.Default.Equals(F5UECEjrFKI, P_0.F5UECEjrFKI) && EqualityComparer<byte>.Default.Equals(jKhECuTHHAZ, P_0.jKhECuTHHAZ))
			{
				return EqualityComparer<uint>.Default.Equals(AyIECKyMDCP, P_0.AyIECKyMDCP);
			}
			return false;
		}

		[CompilerGenerated]
		public void hLpEw1oqaZl(out Pet P_0, out byte P_1, out uint P_2)
		{
			P_0 = Pet;
			P_1 = Type;
			P_2 = OmuECg7QdLo();
		}

		static ActionKey()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class FormulaObservationState
	{
		public required ActionKey sEZECGr55Fw;

		public int MfBEC6i1D9f;

		public int NwFECos23M2;

		public int? zVqECMUFV9F;

		public int? kHoECSGsC4M;

		public int? msrECx00mKG;

		public bool? WF4ECcmqJVv;

		public bool? sqJECrpCMBF;

		public bool? LA4EC5Hna67;

		public ushort? rHRECLPaPRG;

		public ushort? ckqEC8O7mlj;

		public bool itXECO5TbbS;

		public bool WPtECDkK8nA;

		public bool qDPECJIeDuT;

		public bool UH4ECdk8nUw;

		public bool q8pECYQow0k;

		public int? IymEC45NB82;

		public int? TtoECeCGHb8;

		public bool ECgECiSUm4U;

		public (int, int)? U5mECFARVut;

		public readonly HashSet<bool> xTNEC7CTvX9;

		public readonly HashSet<byte> twUECnACo2G;

		public bool jDrECaA5ECl;

		public bool fgEEC3UcP4N;

		public bool KuxECVon4fV;

		public bool p2ZEClikpDJ;

		public bool Os6ECI4NAEW;

		public bool qw2ECWGbB1O;

		public bool d8IECqAJfRv;

		public bool cLqECvT1lou;

		public int? Jy6ECBhPCvb;

		public readonly HashSet<byte> uGwECjxTOXC;

		public FormulaObservationState()
		{
			xTNEC7CTvX9 = new HashSet<bool>();
			twUECnACo2G = new HashSet<byte>();
			uGwECjxTOXC = new HashSet<byte>();
		}

		static FormulaObservationState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope51_0
	{
		public uint epOEhcj9DD1;

		public byte uuBEhrLK6YF;

		public byte PukEh5G9hIF;

		public CallbackScope51_0()
		{
		}

		static CallbackScope51_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope62_0
	{
		public Pet mNZEhdGWZX0;

		public AttackResInfo H9QEhYTG4eb;

		public int JDnEh4O4rGf;

		public CallbackScope62_0()
		{
		}

		static CallbackScope62_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope64_0
	{
		public int EIREhip4GXp;

		public CallbackScope64_0()
		{
		}

		static CallbackScope64_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope65_0
	{
		public Pet iU3Eh7rYDiH;

		public CallbackScope65_0()
		{
		}

		static CallbackScope65_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope66_0
	{
		public AttackResInfo SEaEharDGoN;

		public CallbackScope66_0()
		{
		}

		static CallbackScope66_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope68_0
	{
		public FightResult DUcEhVWGW2W;

		public CallbackScope68_0()
		{
		}

		static CallbackScope68_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope68_1
	{
		public AttackResInfo JHuEhvLvXpL;

		public CallbackScope68_1()
		{
		}

		static CallbackScope68_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope68_2
	{
		public uint brmEhjIYNgs;

		public CallbackScope68_2()
		{
		}

		static CallbackScope68_2()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope68_3
	{
		public int[] xIWEhmp28BR;

		public CallbackScope68_3()
		{
		}

		static CallbackScope68_3()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope69_0
	{
		public Pet CAWEhCfbkV3;

		public int fkVEhhusoGh;

		public CallbackScope69_0()
		{
		}

		static CallbackScope69_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope72_0
	{
		public uint kPfEhNvuSNP;

		public FormulaObservationState e0dEh2mPNnX;

		public CallbackScope72_0()
		{
		}

		static CallbackScope72_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope73_0
	{
		public uint G1QEhpITXji;

		public FormulaObservationState GFJEhs5qu56;

		public CallbackScope73_0()
		{
		}

		static CallbackScope73_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope85_0
	{
		public Pet vC9EhAbGaPm;

		public GuardFormulaObserver CkiEh1O69t0;

		public CallbackScope85_0()
		{
		}

		static CallbackScope85_0()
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

		public GuardFormulaObserver _003C_003E4__this;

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
				GuardFormulaObserver guardFormulaObserver = _003C_003E4__this;
				SpiritState current2;
				switch (num)
				{
				case 0:
					_003C_003E1__state = -1;
					goto IL_010d;
				case 2:
					_003C_003E1__state = -4;
					goto IL_01c2;
				case 1:
					{
						_003C_003E1__state = -3;
						goto IL_019b;
					}
					IL_010d:
					_003C_003E7__wrap1 = guardFormulaObserver.RkAgsXVMjwH.MySpirits.GetEnumerator();
					_003C_003E1__state = -3;
					goto IL_019b;
					IL_019b:
					if (!_003C_003E7__wrap1.MoveNext())
					{
						_003C_003Em__Finally1();
						goto IL_01b4;
					}
					goto IL_0088;
					IL_0152:
					_003C_003E1__state = 1;
					return true;
					IL_01b4:
					_003C_003E7__wrap1 = default(List<SpiritState>.Enumerator);
					_003C_003E7__wrap1 = guardFormulaObserver.RkAgsXVMjwH.RivalSpirits.GetEnumerator();
					goto IL_013e;
					IL_013e:
					_003C_003E1__state = -4;
					goto IL_01c2;
					IL_01c2:
					while (true)
					{
						IL_01c2_2:
						if (_003C_003E7__wrap1.MoveNext())
						{
							SpiritState current = _003C_003E7__wrap1.Current;
							while (true)
							{
								IL_01d4:
								_003C_003E2__current = (Pet: new Pet(guardFormulaObserver.RkAgsXVMjwH.RivalUin, (byte)current.Index), Spirit: current);
								while (true)
								{
									IL_00b1:
									_003C_003E1__state = 2;
									int num2 = 27;
									while (true)
									{
										switch (num2)
										{
										case 1007:
											break;
										case 15:
											goto end_IL_0014;
										case 6:
										case 7:
											goto IL_0088;
										case 27:
											return true;
										case 12:
											goto IL_009d;
										default:
											goto IL_00b1;
										case 11:
											goto IL_00c4;
										case 5:
											goto IL_00ff;
										case 16:
											goto IL_010d;
										case 14:
											goto IL_013e;
										case 0:
											goto IL_0152;
										case 2:
											goto end_IL_0126;
										case 1:
										case 3:
											goto IL_019b;
										case 8:
											goto IL_01b4;
										case 10:
										case 19:
											goto IL_01c2_2;
										case 9:
											goto IL_01d4;
										case 4:
										case 13:
										case 17:
											goto end_IL_0006;
										}
										continue;
										end_IL_0014:
										break;
									}
									break;
								}
								break;
							}
							break;
						}
						goto IL_00c4;
						IL_00ff:
						_003C_003E7__wrap1 = default(List<SpiritState>.Enumerator);
						goto IL_009d;
						IL_009d:
						return false;
						IL_00c4:
						_003C_003Em__Finally2();
						goto IL_00ff;
					}
					goto case 0;
					IL_0088:
					current2 = _003C_003E7__wrap1.Current;
					_003C_003E2__current = (Pet: new Pet(guardFormulaObserver.RkAgsXVMjwH.MyUin, (byte)current2.Index), Spirit: current2);
					goto IL_0152;
					end_IL_0126:
					break;
				}
				return false;
				end_IL_0006:;
			}
			catch
			{
				//try-fault
				((IDisposable)this).Dispose();
				throw;
			}
			bool result = default(bool);
			return result;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		private void _003C_003Em__Finally1()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
		}

		private void _003C_003Em__Finally2()
		{
			_003C_003E1__state = -1;
			((IDisposable)_003C_003E7__wrap1/*cast due to constrained. prefix*/).Dispose();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
			throw new NotSupportedException();
		}

		[DebuggerHidden]
		IEnumerator<(Pet Pet, SpiritState Spirit)> IEnumerable<(Pet Pet, SpiritState Spirit)>.GetEnumerator()
		{
			PetsIterator _003CPets_003Ed__48;
			if (_003C_003E1__state != -2 || _003C_003El__initialThreadId != Environment.CurrentManagedThreadId)
			{
				_003CPets_003Ed__48 = new PetsIterator(0);
				_003CPets_003Ed__48._003C_003E4__this = _003C_003E4__this;
			}
			else
			{
				_003C_003E1__state = 0;
				_003CPets_003Ed__48 = this;
			}
			return _003CPets_003Ed__48;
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

	private readonly CombatModel RkAgsXVMjwH;

	private readonly Dictionary<Pet, int> UWtgsRJLC5u;

	private readonly Dictionary<Pet, byte[]> P0EgsQD3VoZ;

	private readonly Dictionary<uint, byte> eaLgsN7BADr;

	private readonly Dictionary<Pet, uint> epSgs2MPpZT;

	private readonly Dictionary<(Pet, uint), uint> BWWgs9Hu6Pt;

	private readonly Dictionary<ActionKey, FormulaObservationState> hddgskGX8Hu;

	private readonly Dictionary<uint, FormulaObservationState> Jxqgsp6r9Ii;

	private readonly Dictionary<Pet, int> VEWgss70Lxc;

	private readonly HashSet<Pet> rPvgsTogcEV;

	private readonly HashSet<Pet> pElgsAVlR07;

	private readonly Dictionary<(Pet, uint), HashSet<byte>> QMjgs1WC2CT;

	private readonly Dictionary<Pet, (bool, bool)> C4OgsfE9KBL;

	private readonly Dictionary<Pet, (int, int)> LcYgszkdj56;

	private readonly Dictionary<Pet, string> bwigTbK9TX2;

	private readonly Dictionary<Pet, uint> HHMgTyh14Ce;

	private readonly Dictionary<Pet, int> XFTgTgWrSwJ;

	private readonly Dictionary<Pet, ushort> cHngTHZU37m;

	private readonly Dictionary<Pet, int[]> ivegT0o8Kmt;

	private readonly Dictionary<Pet, bool?> CVhgTE3e2fP;

	private readonly Dictionary<Pet, uint> UA9gTuPRkXq;

	private readonly Dictionary<(Pet, uint), int?> sIWgTK65lso;

	private bool G5VgTPgFjNm;

	private readonly HashSet<string> pk6gTG1nEH7;

	private readonly HashSet<string> s6rgT66u8rd;

	private uint AAogToQbk2P;

	private int zJ3gTMu7vUo;

	private bool c78gTS6eLTn;

	private bool FlhgTxAE47F;

	private uint? PcWgTcrEYNZ;

	private int qsqgTrI3EmF;

	private bool kGlgT52v7lM;

	private uint WyVgTLOKIsP;

	private CombatCatalog? r7mgT8K7M2j;

	public GuardFormulaObserver(CombatModel model)
	{
		UWtgsRJLC5u = new Dictionary<Pet, int>();
		P0EgsQD3VoZ = new Dictionary<Pet, byte[]>();
		eaLgsN7BADr = new Dictionary<uint, byte>();
		epSgs2MPpZT = new Dictionary<Pet, uint>();
		BWWgs9Hu6Pt = new Dictionary<(Pet, uint), uint>();
		hddgskGX8Hu = new Dictionary<ActionKey, FormulaObservationState>();
		Jxqgsp6r9Ii = new Dictionary<uint, FormulaObservationState>();
		VEWgss70Lxc = new Dictionary<Pet, int>();
		rPvgsTogcEV = new HashSet<Pet>();
		pElgsAVlR07 = new HashSet<Pet>();
		QMjgs1WC2CT = new Dictionary<(Pet, uint), HashSet<byte>>();
		C4OgsfE9KBL = new Dictionary<Pet, (bool, bool)>();
		LcYgszkdj56 = new Dictionary<Pet, (int, int)>();
		bwigTbK9TX2 = new Dictionary<Pet, string>();
		HHMgTyh14Ce = new Dictionary<Pet, uint>();
		XFTgTgWrSwJ = new Dictionary<Pet, int>();
		cHngTHZU37m = new Dictionary<Pet, ushort>();
		ivegT0o8Kmt = new Dictionary<Pet, int[]>();
		CVhgTE3e2fP = new Dictionary<Pet, bool?>();
		UA9gTuPRkXq = new Dictionary<Pet, uint>();
		sIWgTK65lso = new Dictionary<(Pet, uint), int?>();
		pk6gTG1nEH7 = new HashSet<string>(StringComparer.Ordinal);
		s6rgT66u8rd = new HashSet<string>(StringComparer.Ordinal);
		RkAgsXVMjwH = model;
	}

	public static bool Supports(uint skill)
	{
		return GuardSkillPolicy.Wq7HoPIJbaZ(skill).HasValue || skill is
			900 or 1317 or 1330 or 1335 or 1356 or 1618 or 1619 or 1621 or
			1623 or 1907 or 2035 or 2154 or 2168 or 2170 or 2188 or 2208 or
			2254 or 2256 or 2265 or 2291 or 2373 or 2393 or 2413 or 2521 or
			2590 or 2604 or 2620 or 2656 or 2678 or 2682 or 2683 or 2711 or
			2733 or 2797 or 2858 or 2884 or 2895 or 2897 or 2899 or 2986 or
			2997 or 3099 or 3133 or 3189 or 3207 or 3214 or 3221 or 3227 or
			3271 or 3294 or 3339 or 3341 or 3356 or 3383 or 3403 or 3405 or
			3419 or 3424 or 3457 or 3461 or 3555 or 3564 or 3616 or 3620 or
			3659 or 3704 or 3732 or 3746 or 3749 or 3760 or 3795 or 3817 or
			3821 or 3864 or 3869 or 3887 or 3962 or 3969;
	}

	public static string Scope(uint skill)
	{
		if (skill != 2997)
		{
			return GuardSkillPolicy.nVoHoGHQWQo(skill);
		}
		return "ControlOnly";
	}

	private static bool CanActivateOnMiss(uint skill)
	{
		return GuardSkillPolicy.mA1Ho6SMeU3(skill) || skill is 2035 or 2208 or 2256 or 2291 or 2858 or 2899 or 3969;
	}

	private static uint pX1gsx688Vn(uint P_0)
	{
		if (P_0 <= 2797)
		{
			switch (P_0)
			{
			case 2256u:
				return 2254u;
			case 2733u:
				return 2732u;
			case 2797u:
				return 2796u;
			}
		}
		else if (P_0 <= 3405)
		{
			if (P_0 == 2899)
			{
				return 2897u;
			}
			if (P_0 == 3405)
			{
				return 3402u;
			}
		}
		else
		{
			switch (P_0)
			{
			case 3461u:
				return 3460u;
			case 3869u:
				return 3867u;
			}
		}
		return 0u;
	}

	private static bool Q50gscoyNTp(ushort P_0)
	{
		if ((P_0 & 0x8000) == 0)
		{
			return (P_0 & 0x1FFF) == 8191;
		}
		return true;
	}

	private bool v5Kgsriu8q3(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != RkAgsXVMjwH.MyUin)
			{
				return P_0 == RkAgsXVMjwH.RivalUin;
			}
			return true;
		}
		return false;
	}

	private uint kdBgs5YwnM7(uint P_0)
	{
		if (P_0 != RkAgsXVMjwH.MyUin)
		{
			if (P_0 != RkAgsXVMjwH.RivalUin)
			{
				return 0u;
			}
			return RkAgsXVMjwH.MyUin;
		}
		return RkAgsXVMjwH.RivalUin;
	}

	private List<SpiritState>? J8YgsL9L56p(uint P_0)
	{
		if (P_0 != RkAgsXVMjwH.MyUin)
		{
			if (P_0 != RkAgsXVMjwH.RivalUin)
			{
				return null;
			}
			return RkAgsXVMjwH.RivalSpirits;
		}
		return RkAgsXVMjwH.MySpirits;
	}

	private SpiritState? O9Xgs84R5Ux(Pet P_0)
	{
		List<SpiritState> list = J8YgsL9L56p(P_0.SKCEwRcYFrg());
		if (list == null)
		{
			return null;
		}
		return BattleState.Find(list, P_0.pvFEw23HRKM());
	}

	[IteratorStateMachine(typeof(PetsIterator))]
	private IEnumerable<(Pet, SpiritState)> yEGgsONRhAr()
	{
		//yield-return decompiler failed: Unable to find new state assignment for yield return
		return new PetsIterator(-2)
		{
			_003C_003E4__this = this
		};
	}

	public void Reset()
	{
		NH9gsDVAo3k();
		PcWgTcrEYNZ = null;
		G5VgTPgFjNm = RkAgsXVMjwH.StartedAt != default(DateTime) && RkAgsXVMjwH.Round == 0;
		kGlgT52v7lM = G5VgTPgFjNm;
		if (RkAgsXVMjwH.Round == 0)
		{
			IEnumerator<(Pet, SpiritState)> enumerator = yEGgsONRhAr().GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					var (pet, spiritState) = enumerator.Current;
					if (spiritState.PpKnown)
					{
						P0EgsQD3VoZ[pet] = (byte[])spiritState.Pps.Clone();
					}
					if (RkAgsXVMjwH.StartedAt != default(DateTime))
					{
						pElgsAVlR07.Add(pet);
					}
				}
			}
			finally
			{
				enumerator?.Dispose();
			}
		}
		rKEgsJ34h0y();
		foreach (var (key, spiritState2) in yEGgsONRhAr())
		{
			if (spiritState2.FieldStatusKnown)
			{
				C4OgsfE9KBL[key] = (spiritState2.ImmuneDebuff, spiritState2.ImmuneExpel);
			}
			if (spiritState2.FieldStatusKnown)
			{
				cHngTHZU37m[key] = spiritState2.ImmuneStatus;
			}
			if (G5VgTPgFjNm)
			{
				ivegT0o8Kmt[key] = (int[])spiritState2.Stages.Clone();
			}
			CVhgTE3e2fP[key] = (G5VgTPgFjNm ? new bool?(false) : ((bool?)null));
			if (spiritState2.Id == 2791)
			{
				LcYgszkdj56[key] = ((spiritState2.IsOpeningEntry || !BloodRules.HasAwakenedTalent(spiritState2, 22)) ? (0, 0) : (0, 3));
				bwigTbK9TX2[key] = (spiritState2.IsOpeningEntry ? "首发不获得原焰" : "本次入场条件未完整观察");
			}
		}
	}

	private void NH9gsDVAo3k()
	{
		UWtgsRJLC5u.Clear();
		P0EgsQD3VoZ.Clear();
		eaLgsN7BADr.Clear();
		epSgs2MPpZT.Clear();
		BWWgs9Hu6Pt.Clear();
		hddgskGX8Hu.Clear();
		Jxqgsp6r9Ii.Clear();
		VEWgss70Lxc.Clear();
		pk6gTG1nEH7.Clear();
		s6rgT66u8rd.Clear();
		rPvgsTogcEV.Clear();
		pElgsAVlR07.Clear();
		QMjgs1WC2CT.Clear();
		qsqgTrI3EmF = RkAgsXVMjwH.State.WeatherId;
		WyVgTLOKIsP = RkAgsXVMjwH.State.WeatherEndRound;
		C4OgsfE9KBL.Clear();
		LcYgszkdj56.Clear();
		bwigTbK9TX2.Clear();
		HHMgTyh14Ce.Clear();
		XFTgTgWrSwJ.Clear();
		cHngTHZU37m.Clear();
		ivegT0o8Kmt.Clear();
		CVhgTE3e2fP.Clear();
		UA9gTuPRkXq.Clear();
		sIWgTK65lso.Clear();
		G5VgTPgFjNm = (kGlgT52v7lM = (FlhgTxAE47F = false));
		AAogToQbk2P = 0u;
		zJ3gTMu7vUo = 0;
		r7mgT8K7M2j = null;
		c78gTS6eLTn = true;
	}

	private void rKEgsJ34h0y()
	{
		foreach (var (key, spiritState) in yEGgsONRhAr())
		{
			UWtgsRJLC5u[key] = spiritState.Hp;
		}
		eaLgsN7BADr[RkAgsXVMjwH.MyUin] = (byte)RkAgsXVMjwH.MyActiveIndex;
		eaLgsN7BADr[RkAgsXVMjwH.RivalUin] = (byte)RkAgsXVMjwH.RivalActiveIndex;
	}

	private void Lscgsd9rxHq(uint P_0, byte P_1, byte P_2, bool P_3 = false)
	{
		int num2 = 0;
		(Pet, uint) tuple = default((Pet, uint));
		Pet pet = default(Pet);
		(bool?, string) tuple2 = default((bool?, string));
		bool flag = false;
		(bool, bool) value = default((bool, bool));
		Pet pet2 = default(Pet);
		SpiritState spiritState = null;
		(int, int) tuple3 = default((int, int));
		SpiritState spiritState2 = null;
		Pet pet3 = default(Pet);
		SpiritState spiritState3 = null;
		CallbackScope51_0 CS_0024_003C_003E8__locals64 = new CallbackScope51_0();
		CS_0024_003C_003E8__locals64.epOEhcj9DD1 = P_0;
		CS_0024_003C_003E8__locals64.uuBEhrLK6YF = P_1;
		CS_0024_003C_003E8__locals64.PukEh5G9hIF = P_2;
		bool flag7 = !v5Kgsriu8q3(CS_0024_003C_003E8__locals64.epOEhcj9DD1);
		if (flag7)
		{
			if (flag7)
			{
				return;
			}
		}
		else
		{
			if (CS_0024_003C_003E8__locals64.PukEh5G9hIF < 1 || CS_0024_003C_003E8__locals64.PukEh5G9hIF > 6)
			{
				flag7 = true;
				return;
			}
			flag7 = false;
		}
		SpiritState spiritState4 = O9Xgs84R5Ux(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.PukEh5G9hIF));
		if (spiritState4 == null || spiritState4.Id == 0 || eaLgsN7BADr.GetValueOrDefault(CS_0024_003C_003E8__locals64.epOEhcj9DD1) == CS_0024_003C_003E8__locals64.PukEh5G9hIF)
		{
			return;
		}
		if (!P_3)
		{
			if (eaLgsN7BADr.GetValueOrDefault(CS_0024_003C_003E8__locals64.epOEhcj9DD1) != CS_0024_003C_003E8__locals64.uuBEhrLK6YF)
			{
				if (epSgs2MPpZT.ContainsKey(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.uuBEhrLK6YF)))
				{
					return;
				}
			}
		}
		Pet key = new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, eaLgsN7BADr.GetValueOrDefault(CS_0024_003C_003E8__locals64.epOEhcj9DD1));
		VEWgss70Lxc.Remove(key);
		VEWgss70Lxc.Remove(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.PukEh5G9hIF));
		HHMgTyh14Ce.Remove(key);
		XFTgTgWrSwJ.Remove(key);
		HHMgTyh14Ce.Remove(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.PukEh5G9hIF));
		XFTgTgWrSwJ.Remove(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.PukEh5G9hIF));
		if (CS_0024_003C_003E8__locals64.uuBEhrLK6YF != CS_0024_003C_003E8__locals64.PukEh5G9hIF)
		{
			LcYgszkdj56.Remove(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.uuBEhrLK6YF));
			bwigTbK9TX2.Remove(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.uuBEhrLK6YF));
			O9Xgs84R5Ux(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.uuBEhrLK6YF))?.TalentDisplayMarks.Remove("prison-flame/self");
			epSgs2MPpZT[new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.uuBEhrLK6YF)] = Math.Max(AAogToQbk2P, RkAgsXVMjwH.Round) + 1;
			(Pet, uint)[] array = QMjgs1WC2CT.Keys.Where<(Pet, uint)>(((Pet Pet, uint Skill) k) => k.Pet == new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.uuBEhrLK6YF) || k.Pet == new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.PukEh5G9hIF)).ToArray();
			for (num2 = 0; num2 < array.Length; num2++)
			{
				tuple = array[num2];
				QMjgs1WC2CT.Remove(tuple);
			}
			pElgsAVlR07.Add(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.uuBEhrLK6YF));
			pElgsAVlR07.Add(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.PukEh5G9hIF));
			cHngTHZU37m.Remove(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.uuBEhrLK6YF));
			cHngTHZU37m.Remove(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.PukEh5G9hIF));
			C4OgsfE9KBL.Remove(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.uuBEhrLK6YF));
			C4OgsfE9KBL.Remove(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.PukEh5G9hIF));
			CVhgTE3e2fP[new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.uuBEhrLK6YF)] = false;
			CVhgTE3e2fP[new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.PukEh5G9hIF)] = false;
		}
		epSgs2MPpZT.Remove(new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.PukEh5G9hIF));
		eaLgsN7BADr[CS_0024_003C_003E8__locals64.epOEhcj9DD1] = CS_0024_003C_003E8__locals64.PukEh5G9hIF;
		pet = new Pet(CS_0024_003C_003E8__locals64.epOEhcj9DD1, CS_0024_003C_003E8__locals64.PukEh5G9hIF);
		pet2 = new Pet(kdBgs5YwnM7(CS_0024_003C_003E8__locals64.epOEhcj9DD1), eaLgsN7BADr.GetValueOrDefault(kdBgs5YwnM7(CS_0024_003C_003E8__locals64.epOEhcj9DD1)));
		spiritState = O9Xgs84R5Ux(pet);
		if (spiritState != null)
		{
			if (!BloodRules.HasAwakenedTalent(spiritState, 57))
			{
				if (CS_0024_003C_003E8__locals64.epOEhcj9DD1 == RkAgsXVMjwH.RivalUin && spiritState.TalentId == 0)
				{
					CVhgTE3e2fP[pet2] = null;
				}
			}
			else
			{
				CVhgTE3e2fP[pet2] = true;
			}
		}
		spiritState2 = O9Xgs84R5Ux(pet);
		if (spiritState2 != null && spiritState2.Id == 2791)
		{
			if (BloodRules.HasAwakenedTalent(spiritState2, 22))
			{
				pet3 = new Pet(kdBgs5YwnM7(CS_0024_003C_003E8__locals64.epOEhcj9DD1), eaLgsN7BADr.GetValueOrDefault(kdBgs5YwnM7(CS_0024_003C_003E8__locals64.epOEhcj9DD1)));
				flag = C4OgsfE9KBL.TryGetValue(pet3, out value);
				spiritState3 = O9Xgs84R5Ux(pet3);
				(bool?, string) tuple4 = ((spiritState3 == null) ? (null, "对手位置未确认") : PrisonFlameEstimate.Compare(RkAgsXVMjwH, r7mgT8K7M2j, CS_0024_003C_003E8__locals64.epOEhcj9DD1, spiritState2, spiritState3));
				tuple2 = tuple4;
				tuple3 = XYNgsYnfByl(tuple2.Item1, flag ? new bool?(!value.Item1) : ((bool?)null), flag ? new bool?(value.Item2) : ((bool?)null));
				LcYgszkdj56[pet] = tuple3;
				bwigTbK9TX2[pet] = tuple2.Item2 + "\n免负面/免驱逐：" + (flag ? $"{value.Item1}/{value.Item2}" : "入场时未确认");
			}
			else
			{
				LcYgszkdj56[pet] = (0, 0);
			}
		}
	}

	internal static (int, int) XYNgsYnfByl(bool? P_0, bool? P_1, bool? P_2)
	{
		bool?[] source = new bool?[3] { P_0, P_1, P_2 };
		return (source.Count((bool? f) => f == true), source.Count(delegate(bool? f)
		{
			return f != false;
		}));
	}

	public void OnReplace(ReplaceSpirit change)
	{
		if (!c78gTS6eLTn)
		{
			Reset();
		}
		Lscgsd9rxHq(change.Id, change.OldIndex, change.NewIndex, true);
		RefreshPrisonFlame();
	}

	public (int Min, int Max)? ReadPrisonFlame(uint uid, int index)
	{
		if (index >= 1 && index <= 6)
		{
			SpiritState spiritState = O9Xgs84R5Ux(new Pet(uid, (byte)index));
			if (spiritState != null && BloodRules.HasAwakenedTalent(spiritState, 22) && eaLgsN7BADr.GetValueOrDefault(uid) == index && UWtgsRJLC5u.GetValueOrDefault(new Pet(uid, (byte)index)) > 0)
			{
				if (LcYgszkdj56.TryGetValue(new Pet(uid, (byte)index), out var value))
				{
					return value;
				}
			}
		}
		(int, int)? result = null;
		return result;
	}

	public void RefreshPrisonFlame()
	{
		foreach (var item3 in yEGgsONRhAr())
		{
			Pet item = item3.Item1;
			SpiritState item2 = item3.Item2;
			if (item2.Id != 2791)
			{
				continue;
			}
			(int, int)? tuple = ReadPrisonFlame(item.SKCEwRcYFrg(), item.pvFEw23HRKM());
			if (tuple.HasValue)
			{
				(int, int) valueOrDefault = tuple.GetValueOrDefault();
				if (item2.Hp != 0)
				{
					string text;
					if (valueOrDefault.Item1 != valueOrDefault.Item2)
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(1, 2);
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item1);
						defaultInterpolatedStringHandler.AppendLiteral("～");
						defaultInterpolatedStringHandler.AppendFormatted(valueOrDefault.Item2);
						text = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					else
					{
						text = valueOrDefault.Item1.ToString();
					}
					string text2 = text;
					SpiritState spiritState = O9Xgs84R5Ux(new Pet(kdBgs5YwnM7(item.SKCEwRcYFrg()), eaLgsN7BADr.GetValueOrDefault(kdBgs5YwnM7(item.SKCEwRcYFrg()))));
					byte combatType = RkAgsXVMjwH.CombatType;
					bool flag = (uint)(combatType - 1) <= 1u;
					bool flag2 = flag;
					object obj;
					if (!flag2)
					{
						if (spiritState == null)
						{
							obj = "未确认";
						}
						else
						{
							SpiritState spiritState2 = spiritState;
							obj = $"{0.02 * (double)valueOrDefault.Item1 * (double)(int)spiritState2.Hp:0.##}" + ((valueOrDefault.Item1 == valueOrDefault.Item2) ? "" : $"～{0.02 * (double)valueOrDefault.Item2 * (double)(int)spiritState2.Hp:0.##}");
						}
					}
					else
					{
						obj = "20";
					}
					string text3 = (string)obj;
					object obj2;
					if (!XFTgTgWrSwJ.TryGetValue(item, out var value))
					{
						obj2 = "入场条件估算";
					}
					else
					{
						DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(8, 1);
						defaultInterpolatedStringHandler.AppendLiteral("镇狱实际");
						defaultInterpolatedStringHandler.AppendFormatted(value);
						defaultInterpolatedStringHandler.AppendLiteral("回合反校");
						obj2 = defaultInterpolatedStringHandler.ToStringAndClear();
					}
					string value2 = (string)obj2;
					string value3 = (flag2 ? "对Boss/野怪：血脉增威固定+20。" : ("增威=0.02×原焰数×对方当前精力；当前+" + text3 + "。"));
					item2.TalentDisplayMarks["prison-flame/self"] = new TalentDisplayMark("prison-flame/self", $"原焰标记{text2}（{value2}）\n{value3}\n镇狱之力持续2+原焰数回合。\n" + bwigTbK9TX2.GetValueOrDefault(item, "入场条件未确认") + "\n换下失效，重新上场重新判定。" + (flag2 ? "" : "转盾回血后的实际威力以当时精力为准。"), null, HoverOnly: true, "原焰" + text2 + "·威力+" + text3);
					continue;
				}
			}
			item2.TalentDisplayMarks.Remove("prison-flame/self");
		}
	}

	private void yMqgs4WJD5w(AttackResInfo P_0)
	{
		Pet yUWunREwCNgbXK35uHho2 = new Pet(P_0.OffenseId, P_0.OffenseIndex);
		if (P_0.SkillId != 2393 || P_0.SkillType != 5)
		{
			return;
		}
		if (P_0.AttackAffects.Count != 0 || Q50gscoyNTp(P_0.MyImbuff) || !cHngTHZU37m.TryGetValue(yUWunREwCNgbXK35uHho2, out var value) || !Q50gscoyNTp(value) || eaLgsN7BADr.GetValueOrDefault(yUWunREwCNgbXK35uHho2.SKCEwRcYFrg()) != yUWunREwCNgbXK35uHho2.pvFEw23HRKM())
		{
			return;
		}
		SpiritState spiritState = O9Xgs84R5Ux(yUWunREwCNgbXK35uHho2);
		if (spiritState != null && BloodRules.HasAwakenedTalent(spiritState, 22) && HHMgTyh14Ce.TryGetValue(yUWunREwCNgbXK35uHho2, out var value2) && AAogToQbk2P > value2)
		{
			uint num2 = AAogToQbk2P - value2;
			if ((num2 >= 2 && num2 <= 5) || 1 == 0)
			{
				int num3 = (int)(num2 - 2);
				LcYgszkdj56[yUWunREwCNgbXK35uHho2] = (num3, num3);
				XFTgTgWrSwJ[yUWunREwCNgbXK35uHho2] = (int)num2;
				bwigTbK9TX2[yUWunREwCNgbXK35uHho2] = $"镇狱R{value2}施放，R{AAogToQbk2P}明确结束；{num2}−2={num3}原焰。";
				HHMgTyh14Ce.Remove(yUWunREwCNgbXK35uHho2);
			}
		}
	}

	private void GJcgsePFFoN(AttackResInfo P_0)
	{
		Pet yUWunREwCNgbXK35uHho2 = new Pet(P_0.DefenseId, P_0.DefenseIndex);
		byte skillType = P_0.SkillType;
		if ((skillType != 1 && skillType != 5) || 1 == 0)
		{
			return;
		}
		if (X70gs7eKm0x(P_0))
		{
			if (!Q50gscoyNTp(P_0.OtherImbuff) || !HHMgTyh14Ce.TryGetValue(yUWunREwCNgbXK35uHho2, out var value) || AAogToQbk2P < value || P_0.OffenseId != kdBgs5YwnM7(yUWunREwCNgbXK35uHho2.SKCEwRcYFrg()) || eaLgsN7BADr.GetValueOrDefault(P_0.OffenseId) != P_0.OffenseIndex)
			{
				return;
			}
			if (!VEWgss70Lxc.TryGetValue(yUWunREwCNgbXK35uHho2, out var value2) || value2 >= zJ3gTMu7vUo)
			{
				return;
			}
			if (eaLgsN7BADr.GetValueOrDefault(yUWunREwCNgbXK35uHho2.SKCEwRcYFrg()) != yUWunREwCNgbXK35uHho2.pvFEw23HRKM())
			{
				return;
			}
			SpiritState spiritState = O9Xgs84R5Ux(yUWunREwCNgbXK35uHho2);
			if (spiritState != null && UWtgsRJLC5u.GetValueOrDefault(yUWunREwCNgbXK35uHho2) > 0 && !spiritState.Guards.Any(delegate(GuardState g)
			{
				return g.Active && g.Scope == "AllAbnormal" && g.SkillId != 2393;
			}))
			{
				int num2 = (int)(AAogToQbk2P - value + 1 - 2);
				bool flag = ((num2 < 0 || num2 > 3) ? true : false);
				if (!flag && LcYgszkdj56.TryGetValue(yUWunREwCNgbXK35uHho2, out var value3) && num2 > value3.Item1)
				{
					LcYgszkdj56[yUWunREwCNgbXK35uHho2] = (num2, (num2 > value3.Item2) ? 3 : value3.Item2);
					bwigTbK9TX2[yUWunREwCNgbXK35uHho2] = $"镇狱R{value}施放，R{AAogToQbk2P}行动后仍有完整免疫：原焰至少{num2}枚；结合本次入场条件收窄。";
				}
			}
		}
		else
		{
		}
	}

	public void ApplyPrisonRemaining(uint round, bool endedWithoutCombat = false)
	{
		if (endedWithoutCombat)
		{
			return;
		}
		using Dictionary<Pet, uint>.Enumerator enumerator = HHMgTyh14Ce.GetEnumerator();
		while (enumerator.MoveNext())
		{
			KeyValuePair<Pet, uint> current = enumerator.Current;
			var (yUWunREwCNgbXK35uHho3, num4) = (KeyValuePair<Pet, uint>)(current);
			if (round < num4 || eaLgsN7BADr.GetValueOrDefault(yUWunREwCNgbXK35uHho3.SKCEwRcYFrg()) != yUWunREwCNgbXK35uHho3.pvFEw23HRKM())
			{
				continue;
			}
			SpiritState spiritState = O9Xgs84R5Ux(yUWunREwCNgbXK35uHho3);
			if (spiritState != null && !spiritState.Died && LcYgszkdj56.TryGetValue(yUWunREwCNgbXK35uHho3, out var value))
			{
				int num5 = Math.Max(0, 2 + value.Item1 - (int)(round - num4));
				int num6 = Math.Max(0, 2 + value.Item2 - (int)(round - num4));
				if (num6 != 0)
				{
					GuardState guardState = spiritState.DhhgihspGPI(2393u);
					guardState.SkillId = 2393u;
					guardState.Skill = "镇狱之力";
					guardState.Scope = "AllAbnormal";
					guardState.Source = GuardSource.Inferred;
					guardState.Permanent = false;
					guardState.CountdownUnknown = num5 != num6;
					guardState.Turns = ((num5 == num6) ? num5 : 0);
					guardState.MinimumTurns = ((num5 != num6) ? num5 : 0);
					guardState.MaximumTurns = ((num5 != num6) ? num6 : 0);
					guardState.StartedAtRound = num4;
					guardState.LastSettledRound = round;
					guardState.ElapsedTurns = (int)(round - num4 + 1);
				}
			}
		}
	}

	private bool OttgsiXVkFf(Pet P_0)
	{
		if (epSgs2MPpZT.ContainsKey(P_0))
		{
			return eaLgsN7BADr.GetValueOrDefault(P_0.SKCEwRcYFrg()) != P_0.pvFEw23HRKM();
		}
		return false;
	}

	private static bool mUGgsFLbDMJ(SpiritProps P_0)
	{
		if (P_0.Pa == 0 && P_0.Pd == 0 && P_0.Ma == 0)
		{
			if (P_0.Md == 0 && P_0.Ve == 0 && P_0.Sp == 0 && P_0.Dp == 0)
			{
				return P_0.Crit != 0;
			}
		}
		return true;
	}

	internal static bool X70gs7eKm0x(AttackResInfo P_0)
	{
		if (!P_0.IsMiss && P_0.SuperformType == 0)
		{
			return P_0.AttackAffects.Any(delegate(AttackAffect af)
			{
				if (af.HpVar.HitTimes <= 0)
				{
					if ((af.IsPp || af.HpVar.HpV == 0) && !mUGgsFLbDMJ(af.ProVars) && af.BuffVars.Count <= 0)
					{
						return af.ImmunityVars.Count > 0;
					}
				}
				return true;
			});
		}
		return true;
	}

	private bool Balgsnn54Io(AttackResInfo P_0, Pet P_1)
	{
		CallbackScope62_0 CS_0024_003C_003E8__locals53 = new CallbackScope62_0();
		CS_0024_003C_003E8__locals53.mNZEhdGWZX0 = P_1;
		CS_0024_003C_003E8__locals53.H9QEhYTG4eb = P_0;
		if (CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillId == 2590)
		{
			if (CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillType == 1)
			{
				if (CS_0024_003C_003E8__locals53.mNZEhdGWZX0.SKCEwRcYFrg() != RkAgsXVMjwH.MyUin || !RkAgsXVMjwH.GetActionRequestTracker().HasMatchingAck(AAogToQbk2P, CS_0024_003C_003E8__locals53.mNZEhdGWZX0.pvFEw23HRKM(), CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillId))
				{
					if (CS_0024_003C_003E8__locals53.H9QEhYTG4eb != null && !CS_0024_003C_003E8__locals53.H9QEhYTG4eb.IsMiss && CS_0024_003C_003E8__locals53.H9QEhYTG4eb.Weather == 18)
					{
						return CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillBgFlag == 5;
					}
					return false;
				}
				return true;
			}
			return false;
		}
		if (CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillId == 2397)
		{
			if (CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillType == 1)
			{
				if (CS_0024_003C_003E8__locals53.mNZEhdGWZX0.SKCEwRcYFrg() != RkAgsXVMjwH.MyUin || !RkAgsXVMjwH.GetActionRequestTracker().HasMatchingAck(AAogToQbk2P, CS_0024_003C_003E8__locals53.mNZEhdGWZX0.pvFEw23HRKM(), CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillId))
				{
					if (CS_0024_003C_003E8__locals53.H9QEhYTG4eb != null && !CS_0024_003C_003E8__locals53.H9QEhYTG4eb.IsMiss && CS_0024_003C_003E8__locals53.H9QEhYTG4eb.Weather == 17 && CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillBgFlag == 5)
					{
						return CS_0024_003C_003E8__locals53.H9QEhYTG4eb.AttackAffects.Any(delegate(AttackAffect f)
						{
							if (f.Id == CS_0024_003C_003E8__locals53.mNZEhdGWZX0.SKCEwRcYFrg() && f.Index == CS_0024_003C_003E8__locals53.mNZEhdGWZX0.pvFEw23HRKM())
							{
								HpVar hpVar = f.HpVar;
								if ((object)hpVar != null && hpVar.HitTimes > 0)
								{
									return hpVar.HpV > 0;
								}
								return false;
							}
							return false;
						});
					}
					return false;
				}
				return true;
			}
			return false;
		}
		if (CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillId == 2035)
		{
			if (CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillType == 1)
			{
				if (!CS_0024_003C_003E8__locals53.H9QEhYTG4eb.IsMiss && !CS_0024_003C_003E8__locals53.H9QEhYTG4eb.AttackAffects.Any(delegate(AttackAffect f)
				{
					if (f.Id == CS_0024_003C_003E8__locals53.mNZEhdGWZX0.SKCEwRcYFrg())
					{
						if (f.Index == CS_0024_003C_003E8__locals53.mNZEhdGWZX0.pvFEw23HRKM() && f.ProVars.Pa == 1)
						{
							return true;
						}
					}
					return f.Id == CS_0024_003C_003E8__locals53.H9QEhYTG4eb.DefenseId && f.Index == CS_0024_003C_003E8__locals53.H9QEhYTG4eb.DefenseIndex && !f.IsPp && f.HpVar.HpV < 0;
				}))
				{
					if (CS_0024_003C_003E8__locals53.mNZEhdGWZX0.SKCEwRcYFrg() == RkAgsXVMjwH.MyUin)
					{
						return RkAgsXVMjwH.GetActionRequestTracker().HasMatchingAck(AAogToQbk2P, CS_0024_003C_003E8__locals53.mNZEhdGWZX0.pvFEw23HRKM(), CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillId);
					}
					return false;
				}
				return true;
			}
			return false;
		}
		if (CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillId == 2997)
		{
			return ImplicitContinuationCatalog.z8BHDkR6kBM(CS_0024_003C_003E8__locals53.H9QEhYTG4eb, CS_0024_003C_003E8__locals53.mNZEhdGWZX0.SKCEwRcYFrg() == RkAgsXVMjwH.MyUin && RkAgsXVMjwH.GetActionRequestTracker().HasMatchingAck(AAogToQbk2P, CS_0024_003C_003E8__locals53.mNZEhdGWZX0.pvFEw23HRKM(), CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillId));
		}
		if (CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillType == 1 && CS_0024_003C_003E8__locals53.H9QEhYTG4eb.SkillId == 2682 && !CS_0024_003C_003E8__locals53.H9QEhYTG4eb.IsMiss)
		{
			SpiritState spiritState = O9Xgs84R5Ux(CS_0024_003C_003E8__locals53.mNZEhdGWZX0);
			if (spiritState != null)
			{
				CS_0024_003C_003E8__locals53.JDnEh4O4rGf = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == 2682);
				if (CS_0024_003C_003E8__locals53.JDnEh4O4rGf >= 0 && CS_0024_003C_003E8__locals53.H9QEhYTG4eb.AttackAffects.Any((AttackAffect af) => af.Id == CS_0024_003C_003E8__locals53.mNZEhdGWZX0.SKCEwRcYFrg() && af.Index == CS_0024_003C_003E8__locals53.mNZEhdGWZX0.pvFEw23HRKM() && !af.IsPp && af.HpVar.HitTimes > 0 && af.HpVar.HpV > 0))
				{
					return CS_0024_003C_003E8__locals53.H9QEhYTG4eb.AttackAffects.Any(delegate(AttackAffect af)
					{
						if (af.Id == CS_0024_003C_003E8__locals53.mNZEhdGWZX0.SKCEwRcYFrg() && af.Index == CS_0024_003C_003E8__locals53.mNZEhdGWZX0.pvFEw23HRKM())
						{
							if (af.IsPp && CS_0024_003C_003E8__locals53.JDnEh4O4rGf < af.PpVar.Length)
							{
								return af.PpVar[CS_0024_003C_003E8__locals53.JDnEh4O4rGf] == 4;
							}
						}
						return false;
					});
				}
				return false;
			}
		}
		return false;
	}

	private bool MecgsaWOjC8(Pet P_0, uint P_1)
	{
		if (BWWgs9Hu6Pt.TryGetValue((P_0, P_1), out var value) && AAogToQbk2P <= value)
		{
			return true;
		}
		if (P_1 <= 3491)
		{
			if (P_1 == 2434 || P_1 == 3268 || P_1 == 3491)
			{
				goto IL_006c;
			}
		}
		else if (P_1 == 3768 || P_1 == 3911 || P_1 == 3971)
		{
			goto IL_006c;
		}
		bool flag = false;
		goto IL_0041;
		IL_0041:
		if (flag)
		{
			return true;
		}
		if (GuardSkillPolicy.wrXHooM6msM(P_1) > 0)
		{
			if (!G5VgTPgFjNm)
			{
				return AAogToQbk2P > 1;
			}
			return false;
		}
		string text = r7mgT8K7M2j?.Skill(P_1)?.Description;
		if (text != null)
		{
			if (!text.Contains("连续", StringComparison.Ordinal))
			{
				return text.Contains("额外发动", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
		IL_006c:
		flag = true;
		goto IL_0041;
	}

	private int? HPegs3alttH(uint P_0)
	{
		List<SpiritState> list = J8YgsL9L56p(kdBgs5YwnM7(P_0));
		bool flag = RkAgsXVMjwH.StartedAt == default(DateTime) || list == null;
		if (!flag)
		{
			int count = list.Count;
			bool flag2 = ((count < 1 || count > 6) ? true : false);
			flag = flag2;
		}
		if (flag || list.Any((SpiritState s) => s.Id == 0 || s.MaxHp == 0))
		{
			return null;
		}
		CallbackScope64_0 CS_0024_003C_003E8__locals4 = new CallbackScope64_0();
		CS_0024_003C_003E8__locals4.EIREhip4GXp = 1;
		while (CS_0024_003C_003E8__locals4.EIREhip4GXp <= list.Count)
		{
			if (list.Count((SpiritState s) => s.Index == CS_0024_003C_003E8__locals4.EIREhip4GXp) != 1)
			{
				return null;
			}
			CS_0024_003C_003E8__locals4.EIREhip4GXp++;
		}
		int num2 = 0;
		using (List<SpiritState>.Enumerator enumerator = list.GetEnumerator())
		{
			while (enumerator.MoveNext())
			{
				SpiritState current = enumerator.Current;
				if (!UWtgsRJLC5u.TryGetValue(new Pet(kdBgs5YwnM7(P_0), (byte)current.Index), out var value))
				{
					return null;
				}
				if (value == 0)
				{
					num2++;
				}
			}
		}
		return num2;
	}

	private byte[]? bbtgsVkY6sa(AttackResInfo P_0, Pet P_1)
	{
		CallbackScope65_0 CS_0024_003C_003E8__locals3 = new CallbackScope65_0();
		CS_0024_003C_003E8__locals3.iU3Eh7rYDiH = P_1;
		return P_0.AttackAffects.LastOrDefault(delegate(AttackAffect af)
		{
			return af.Id == CS_0024_003C_003E8__locals3.iU3Eh7rYDiH.SKCEwRcYFrg() && af.Index == CS_0024_003C_003E8__locals3.iU3Eh7rYDiH.pvFEw23HRKM() && af.IsPp && af.PpVar.Length >= 4;
		})?.PpVar;
	}

	private bool HnIgslJofZc(AttackResInfo P_0, Pet P_1)
	{
		CallbackScope66_0 CS_0024_003C_003E8__locals3 = new CallbackScope66_0();
		CS_0024_003C_003E8__locals3.SEaEharDGoN = P_0;
		SpiritState spiritState = O9Xgs84R5Ux(P_1);
		if (spiritState != null && P0EgsQD3VoZ.TryGetValue(P_1, out byte[] value))
		{
			byte[] array = bbtgsVkY6sa(CS_0024_003C_003E8__locals3.SEaEharDGoN, P_1);
			if (array != null)
			{
				int num2 = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == CS_0024_003C_003E8__locals3.SEaEharDGoN.SkillId);
				if (num2 >= 0 && num2 < value.Length)
				{
					if (num2 >= array.Length)
					{
						return false;
					}
					return array[num2] < value[num2];
				}
				return false;
			}
		}
		return false;
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		if (result.Round < AAogToQbk2P)
		{
			return;
		}
		if (result.Round >= RkAgsXVMjwH.Round)
		{
			uint? pcWgTcrEYNZ = PcWgTcrEYNZ;
			if (pcWgTcrEYNZ.HasValue)
			{
				uint valueOrDefault = pcWgTcrEYNZ.GetValueOrDefault();
				if (result.Round <= valueOrDefault)
				{
					return;
				}
			}
			try
			{
				mUlgsIK6FqG(result, cat);
			}
			catch (NullReferenceException value)
			{
				NH9gsDVAo3k();
				PcWgTcrEYNZ = result.Round;
				trace?.Invoke($"guard-formula failed round={result.Round} {value}");
				return;
			}
			trace?.Invoke($"guard-formula round={AAogToQbk2P} actors={Jxqgsp6r9Ii.Count}");
		}
		else
		{
		}
	}

	private void mUlgsIK6FqG(FightResult P_0, CombatCatalog? cat)
	{
		bool flag = false;
		Pet pet = default(Pet);
		(Pet, uint)[] array = null;
		(Pet, uint) tuple = default((Pet, uint));
		CallbackScope68_0 CS_0024_003C_003E8__locals131 = new CallbackScope68_0();
		CS_0024_003C_003E8__locals131.DUcEhVWGW2W = P_0;
		if (!c78gTS6eLTn)
		{
			Reset();
		}
		if (cat != null)
		{
			r7mgT8K7M2j = cat;
		}
		if (AAogToQbk2P != CS_0024_003C_003E8__locals131.DUcEhVWGW2W.Round)
		{
			FlhgTxAE47F = CS_0024_003C_003E8__locals131.DUcEhVWGW2W.Round == AAogToQbk2P + 1 && RkAgsXVMjwH.StartedAt != default(DateTime);
			Pet[] array2;
			if (!FlhgTxAE47F)
			{
				kGlgT52v7lM = false;
				G5VgTPgFjNm = false;
				cHngTHZU37m.Clear();
				ivegT0o8Kmt.Clear();
				pElgsAVlR07.Clear();
				P0EgsQD3VoZ.Clear();
				C4OgsfE9KBL.Clear();
				HHMgTyh14Ce.Clear();
				XFTgTgWrSwJ.Clear();
				array2 = LcYgszkdj56.Keys.ToArray();
				int i = 0;
				Pet pet2;
				Dictionary<Pet, (int, int)> lcYgszkdj;
				(int, int) value;
				for (; i < array2.Length; lcYgszkdj[pet2] = value, bwigTbK9TX2[pet2] = (flag ? "首发不获得原焰" : "历史缺轮，本次入场条件未确认"), i++)
				{
					pet2 = array2[i];
					SpiritState spiritState = O9Xgs84R5Ux(pet2);
					if (spiritState == null)
					{
						flag = false;
					}
					else
					{
						flag = spiritState.IsOpeningEntry;
					}
					lcYgszkdj = LcYgszkdj56;
					if (!flag)
					{
						SpiritState spiritState2 = O9Xgs84R5Ux(pet2);
						if (spiritState2 != null && BloodRules.HasAwakenedTalent(spiritState2, 22))
						{
							value = (0, 3);
							continue;
						}
					}
					value = (0, 0);
				}
				array2 = CVhgTE3e2fP.Keys.ToArray();
				i = 0;
				while (i < array2.Length)
				{
					pet = array2[i];
					CVhgTE3e2fP[pet] = null;
					i++;
				}
				array = sIWgTK65lso.Keys.ToArray();
				for (i = 0; i < array.Length; i++)
				{
					tuple = array[i];
					sIWgTK65lso[tuple] = null;
				}
			}
			rPvgsTogcEV.Clear();
			qsqgTrI3EmF = RkAgsXVMjwH.State.WeatherId;
			WyVgTLOKIsP = RkAgsXVMjwH.State.WeatherEndRound;
			AAogToQbk2P = CS_0024_003C_003E8__locals131.DUcEhVWGW2W.Round;
			zJ3gTMu7vUo = 0;
			hddgskGX8Hu.Clear();
			Jxqgsp6r9Ii.Clear();
			VEWgss70Lxc.Clear();
			pk6gTG1nEH7.Clear();
			s6rgT66u8rd.Clear();
			array2 = epSgs2MPpZT.Where(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Value < CS_0024_003C_003E8__locals131.DUcEhVWGW2W.Round;
			}).Select(delegate(KeyValuePair<Pet, uint> p)
			{
				KeyValuePair<Pet, uint> keyValuePair = p;
				return keyValuePair.Key;
			}).ToArray();
			foreach (Pet key in array2)
			{
				epSgs2MPpZT.Remove(key);
			}
			rKEgsJ34h0y();
		}
		foreach (FightBlock block in CS_0024_003C_003E8__locals131.DUcEhVWGW2W.Blocks)
		{
			CallbackScope68_1 CS_0024_003C_003E8__locals138 = new CallbackScope68_1();
			if (block.Value is BuffAffect buffAffect)
			{
				xHngstnosrk(new Pet(buffAffect.Id, buffAffect.Index), buffAffect.HpVar);
				BuffAffect other = buffAffect.Other;
				if (other != null)
				{
					xHngstnosrk(new Pet(other.Id, other.Index), other.HpVar);
				}
				continue;
			}
			object value2 = block.Value;
			CS_0024_003C_003E8__locals138.JHuEhvLvXpL = value2 as AttackResInfo;
			if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL == null || !v5Kgsriu8q3(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseId) || !pk6gTG1nEH7.Add(JsonSerializer.Serialize(CS_0024_003C_003E8__locals138.JHuEhvLvXpL)))
			{
				continue;
			}
			zJ3gTMu7vUo++;
			Pet pet3 = new Pet(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseId, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseIndex);
			yMqgs4WJD5w(CS_0024_003C_003E8__locals138.JHuEhvLvXpL);
			if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType == 1 && X70gs7eKm0x(CS_0024_003C_003E8__locals138.JHuEhvLvXpL))
			{
				if (!OttgsiXVkFf(pet3) && eaLgsN7BADr.GetValueOrDefault(pet3.SKCEwRcYFrg()) != pet3.pvFEw23HRKM())
				{
					Lscgsd9rxHq(pet3.SKCEwRcYFrg(), eaLgsN7BADr.GetValueOrDefault(pet3.SKCEwRcYFrg()), pet3.pvFEw23HRKM());
				}
				Pet p_ = new Pet(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseId, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseIndex);
				if (v5Kgsriu8q3(p_.SKCEwRcYFrg()) && !OttgsiXVkFf(p_) && eaLgsN7BADr.GetValueOrDefault(p_.SKCEwRcYFrg()) != p_.pvFEw23HRKM())
				{
					Lscgsd9rxHq(p_.SKCEwRcYFrg(), eaLgsN7BADr.GetValueOrDefault(p_.SKCEwRcYFrg()), p_.pvFEw23HRKM());
				}
			}
			ActionKey actionKey = new ActionKey(pet3, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId);
			if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId == 3383 && CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType == 1 && Jxqgsp6r9Ii.TryGetValue(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseId, out FormulaObservationState value3) && value3.sEZECGr55Fw == actionKey)
			{
				bGvgsWcjSMo(value3, CS_0024_003C_003E8__locals138.JHuEhvLvXpL);
			}
			if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType == 2)
			{
				uint skillId = CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId;
				if (skillId >= 1 && skillId <= 6)
				{
					Lscgsd9rxHq(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseId, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseIndex, (byte)CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId);
				}
			}
			int num4;
			if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType == 2)
			{
				uint skillId = CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId;
				if (skillId >= 1 && skillId <= 6)
				{
					SpiritState spiritState3 = O9Xgs84R5Ux(new Pet(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseId, (byte)CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId));
					num4 = ((spiritState3 != null && spiritState3.Id != 0) ? 1 : 0);
				}
				else
				{
					num4 = 0;
				}
			}
			else
			{
				num4 = 1;
			}
			bool flag7 = (byte)num4 != 0;
			byte skillType = CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType;
			if (skillType >= 1 && skillType <= 4 && flag7 && (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType == 2 || !OttgsiXVkFf(pet3)))
			{
				SpiritState spiritState4 = O9Xgs84R5Ux(pet3);
				if (spiritState4 != null && spiritState4.Id != 0)
				{
					bool flag8 = CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType == 1 && HnIgslJofZc(CS_0024_003C_003E8__locals138.JHuEhvLvXpL, pet3);
					bool flag9 = Balgsnn54Io(CS_0024_003C_003E8__locals138.JHuEhvLvXpL, pet3);
					bool flag10 = CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType != 1 || X70gs7eKm0x(CS_0024_003C_003E8__locals138.JHuEhvLvXpL);
					if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId == 2035 && (flag8 || flag9))
					{
						flag10 = true;
					}
					if (!hddgskGX8Hu.TryGetValue(actionKey, out FormulaObservationState value4))
					{
						CallbackScope68_2 CS_0024_003C_003E8__locals139 = new CallbackScope68_2();
						value4 = new FormulaObservationState
						{
							sEZECGr55Fw = actionKey,
							NwFECos23M2 = zJ3gTMu7vUo,
							Os6ECI4NAEW = (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType == 1 && MecgsaWOjC8(pet3, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId)),
							p2ZEClikpDJ = (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType == 1 && !Supports(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId) && r7mgT8K7M2j?.Skill(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId) == null)
						};
						CS_0024_003C_003E8__locals139.brmEhjIYNgs = pX1gsx688Vn(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId);
						if (CS_0024_003C_003E8__locals139.brmEhjIYNgs != 0)
						{
							SpiritState spiritState5 = O9Xgs84R5Ux(pet3);
							if (spiritState5 != null)
							{
								int num5 = Array.FindIndex(spiritState5.SkillIds, (ushort id) => id == CS_0024_003C_003E8__locals139.brmEhjIYNgs);
								value4.msrECx00mKG = ((num5 >= 0 && P0EgsQD3VoZ.TryGetValue(pet3, out byte[] value5) && num5 < value5.Length) ? new int?(value5[num5]) : ((CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId == 2733 && num5 < 0 && spiritState5.SkillIds.All((ushort id) => id != 0)) ? new int?(0) : ((int?)null)));
							}
						}
						if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId == 3962)
						{
							SpiritState spiritState6 = O9Xgs84R5Ux(pet3);
							if (spiritState6 != null && P0EgsQD3VoZ.TryGetValue(pet3, out byte[] value6))
							{
								int num6 = Array.FindIndex(spiritState6.SkillIds, (ushort id) => id == 3962);
								if (num6 >= 0)
								{
									value4.IymEC45NB82 = value6[num6];
								}
							}
						}
						hddgskGX8Hu[actionKey] = value4;
					}
					int num7 = ((value4.Os6ECI4NAEW && !value4.fgEEC3UcP4N && !value4.KuxECVon4fV) ? 1 : 0);
					bool flag11 = (num7 & (flag10 ? 1 : 0)) != 0 && (flag8 || flag9);
					if (flag10 && (!value4.jDrECaA5ECl || flag11))
					{
						value4.MfBEC6i1D9f = zJ3gTMu7vUo;
						value4.zVqECMUFV9F = HPegs3alttH(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseId);
						bool flag12 = ((CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId == 2035) ? kGlgT52v7lM : FlhgTxAE47F);
						value4.kHoECSGsC4M = (flag12 ? new int?((WyVgTLOKIsP > AAogToQbk2P) ? qsqgTrI3EmF : 0) : ((int?)null));
						value4.WF4ECcmqJVv = (rPvgsTogcEV.Contains(pet3) ? new bool?(true) : (FlhgTxAE47F ? new bool?(false) : ((bool?)null)));
						value4.rHRECLPaPRG = (cHngTHZU37m.TryGetValue(pet3, out var value7) ? new ushort?(value7) : ((ushort?)null));
						Pet key2 = new Pet(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseId, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseIndex);
						value4.LA4EC5Hna67 = CVhgTE3e2fP.GetValueOrDefault(key2);
						value4.ckqEC8O7mlj = (cHngTHZU37m.TryGetValue(key2, out var value8) ? new ushort?(value8) : ((ushort?)null));
						value4.TtoECeCGHb8 = (ivegT0o8Kmt.TryGetValue(key2, out int[] value9) ? new int?(value9.Sum((int v) => Math.Max(0, v))) : ((int?)null));
						if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId == 2393)
						{
							FormulaObservationState formulaObservationState = value4;
							SpiritState spiritState7 = O9Xgs84R5Ux(pet3);
							formulaObservationState.U5mECFARVut = ((spiritState7 != null && spiritState7.IsOpeningEntry) ? (0, 0) : LcYgszkdj56.GetValueOrDefault(pet3, (0, 3)));
						}
						uint skillId = CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId;
						if (skillId == 2683 || skillId == 3746)
						{
							value4.sqJECrpCMBF = (pElgsAVlR07.Contains(pet3) ? new bool?(!QMjgs1WC2CT.GetValueOrDefault((pet3, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId), new HashSet<byte>()).Contains(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseIndex)) : ((bool?)null));
						}
					}
					value4.jDrECaA5ECl |= flag10;
					if (flag10 && value4.p2ZEClikpDJ)
					{
						CVhgTE3e2fP[new Pet(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseId, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseIndex)] = null;
					}
					if (flag10)
					{
						value4.fgEEC3UcP4N |= flag8;
						value4.KuxECVon4fV |= flag9;
					}
					value4.qw2ECWGbB1O |= CS_0024_003C_003E8__locals138.JHuEhvLvXpL.IsMiss && !CanActivateOnMiss(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId);
					value4.d8IECqAJfRv |= CS_0024_003C_003E8__locals138.JHuEhvLvXpL.IsMiss;
					int? kHoECSGsC4M;
					if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId == 2590)
					{
						kHoECSGsC4M = value4.kHoECSGsC4M;
						if (kHoECSGsC4M.HasValue)
						{
							int valueOrDefault = kHoECSGsC4M.GetValueOrDefault();
							if (valueOrDefault != 18 && CS_0024_003C_003E8__locals138.JHuEhvLvXpL.Weather == 18 && CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillBgFlag == 5)
							{
								value4.cLqECvT1lou = true;
							}
						}
					}
					kHoECSGsC4M = value4.kHoECSGsC4M;
					if (kHoECSGsC4M.HasValue)
					{
						int valueOrDefault2 = kHoECSGsC4M.GetValueOrDefault();
						value4.UH4ECdk8nUw |= xqmgsUw7pDq(valueOrDefault2) == 1 && CS_0024_003C_003E8__locals138.JHuEhvLvXpL.Weather == 100;
						value4.q8pECYQow0k |= valueOrDefault2 != 16 && CS_0024_003C_003E8__locals138.JHuEhvLvXpL.Weather == 16 && CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillBgFlag == 4;
					}
					if (value4.jDrECaA5ECl && (!value4.Os6ECI4NAEW || value4.fgEEC3UcP4N || value4.KuxECVon4fV) && !value4.p2ZEClikpDJ && !Jxqgsp6r9Ii.ContainsKey(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseId))
					{
						Jxqgsp6r9Ii[CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseId] = value4;
						if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId == 2394 && CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType == 1 && !value4.qw2ECWGbB1O)
						{
							HHMgTyh14Ce.Remove(pet3);
						}
						if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId == 2393 && CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType == 1 && !value4.qw2ECWGbB1O && Q50gscoyNTp(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.MyImbuff))
						{
							SpiritState spiritState8 = O9Xgs84R5Ux(pet3);
							if (spiritState8 != null && BloodRules.HasAwakenedTalent(spiritState8, 22))
							{
								HHMgTyh14Ce[pet3] = AAogToQbk2P;
							}
						}
						uint skillId = CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId;
						if (skillId != 2254 && skillId != 2897)
						{
						}
						else
						{
							int? value10;
							int? obj = (sIWgTK65lso.TryGetValue((pet3, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId), out value10) ? value10 : (G5VgTPgFjNm ? new int?(0) : ((int?)null)));
							value4.Jy6ECBhPCvb = obj + 1;
							sIWgTK65lso[(pet3, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId)] = value4.Jy6ECBhPCvb;
						}
						if (!value4.qw2ECWGbB1O && Supports(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId))
						{
							BWWgs9Hu6Pt[(pet3, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId)] = AAogToQbk2P + (uint)(MlbgsqLspxC(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId, GetDefaultDuration(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId)) - 1);
						}
						skillId = CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId;
						if ((skillId == 2683 || skillId == 3746) && !value4.qw2ECWGbB1O)
						{
							if (!QMjgs1WC2CT.TryGetValue((pet3, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId), out HashSet<byte> value11))
							{
								HashSet<byte> hashSet = (QMjgs1WC2CT[(pet3, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId)] = new HashSet<byte>());
								value11 = hashSet;
							}
							value11.Add(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseIndex);
						}
						igSgshiNgSm(CS_0024_003C_003E8__locals138.JHuEhvLvXpL, value4);
					}
					if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId == 3383 && Jxqgsp6r9Ii.TryGetValue(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseId, out FormulaObservationState value12) && value12.sEZECGr55Fw == actionKey)
					{
						bGvgsWcjSMo(value12, CS_0024_003C_003E8__locals138.JHuEhvLvXpL);
					}
					if (Jxqgsp6r9Ii.TryGetValue(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseId, out FormulaObservationState value13) && value13.sEZECGr55Fw == actionKey)
					{
						CallbackScope68_3 CS_0024_003C_003E8__locals140 = new CallbackScope68_3();
						DDDgsBw7S5G(value13, CS_0024_003C_003E8__locals138.JHuEhvLvXpL);
						if (flag10)
						{
							ushort? rHRECLPaPRG = value13.rHRECLPaPRG;
							if (rHRECLPaPRG.HasValue)
							{
								ushort valueOrDefault3 = rHRECLPaPRG.GetValueOrDefault();
								if (!Q50gscoyNTp(valueOrDefault3) && Q50gscoyNTp(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.MyImbuff))
								{
									value13.itXECO5TbbS = true;
								}
							}
						}
						value13.WPtECDkK8nA |= CS_0024_003C_003E8__locals138.JHuEhvLvXpL.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseId && f.Index == CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseIndex && f.ImmunityVars.Any((ImmunityInfo im) => im.TypeId == 2));
						value13.qDPECJIeDuT |= CS_0024_003C_003E8__locals138.JHuEhvLvXpL.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseId && f.Index == CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseIndex && f.ImmunityVars.Any((ImmunityInfo im) => im.TypeId == 8));
						if (ivegT0o8Kmt.TryGetValue(new Pet(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseId, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseIndex), out CS_0024_003C_003E8__locals140.xIWEhmp28BR))
						{
							value13.ECgECiSUm4U |= CS_0024_003C_003E8__locals138.JHuEhvLvXpL.AttackAffects.Where((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseId && f.Index == CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseIndex).Any((AttackAffect f) => EEVgsCPYW51(f.ProVars).Where((int v, int num9) => v < 0 && CS_0024_003C_003E8__locals140.xIWEhmp28BR[num9] > 0).Any());
						}
						if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillId == 3659 && value13.ECgECiSUm4U)
						{
							CVhgTE3e2fP[new Pet(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseId, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseIndex)] = true;
						}
					}
				}
			}
			if (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.Weather != 0)
			{
				kGlgT52v7lM = true;
				qsqgTrI3EmF = CS_0024_003C_003E8__locals138.JHuEhvLvXpL.Weather;
				WyVgTLOKIsP = AAogToQbk2P + CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillBgFlag;
			}
			bool flag15 = CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType == 2 || X70gs7eKm0x(CS_0024_003C_003E8__locals138.JHuEhvLvXpL);
			skillType = CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType;
			if ((skillType == 1 || skillType == 5) && X70gs7eKm0x(CS_0024_003C_003E8__locals138.JHuEhvLvXpL) && eaLgsN7BADr.GetValueOrDefault(pet3.SKCEwRcYFrg()) == pet3.pvFEw23HRKM() && !OttgsiXVkFf(pet3))
			{
				VEWgss70Lxc.TryAdd(pet3, zJ3gTMu7vUo);
			}
			if (flag15)
			{
				GJcgsePFFoN(CS_0024_003C_003E8__locals138.JHuEhvLvXpL);
			}
			if (flag15 && CS_0024_003C_003E8__locals138.JHuEhvLvXpL.SkillType != 2 && eaLgsN7BADr.GetValueOrDefault(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseId) == CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OffenseIndex)
			{
				C4OgsfE9KBL[pet3] = (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.MyImdebuff != 0, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.MyImexpel != 0);
				cHngTHZU37m[pet3] = CS_0024_003C_003E8__locals138.JHuEhvLvXpL.MyImbuff;
			}
			if (flag15 && v5Kgsriu8q3(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseId) && eaLgsN7BADr.GetValueOrDefault(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseId) == CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseIndex)
			{
				C4OgsfE9KBL[new Pet(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseId, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseIndex)] = (CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OtherImdebuff != 0, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OtherImexpel != 0);
				cHngTHZU37m[new Pet(CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseId, CS_0024_003C_003E8__locals138.JHuEhvLvXpL.DefenseIndex)] = CS_0024_003C_003E8__locals138.JHuEhvLvXpL.OtherImbuff;
			}
			zDugsw3GmKl(CS_0024_003C_003E8__locals138.JHuEhvLvXpL);
		}
		foreach (FormulaObservationState value14 in Jxqgsp6r9Ii.Values)
		{
			if (value14.qw2ECWGbB1O || !Supports(value14.sEZECGr55Fw.OmuECg7QdLo()))
			{
				continue;
			}
			int? num8 = srOgsmcgcXS(value14);
			if (num8.HasValue)
			{
				int valueOrDefault4 = num8.GetValueOrDefault();
				if (valueOrDefault4 > 0)
				{
					BWWgs9Hu6Pt[(value14.sEZECGr55Fw.Pet, value14.sEZECGr55Fw.OmuECg7QdLo())] = AAogToQbk2P + (uint)(MlbgsqLspxC(value14.sEZECGr55Fw.OmuECg7QdLo(), valueOrDefault4) - 1);
				}
			}
		}
	}

	private void bGvgsWcjSMo(FormulaObservationState P_0, AttackResInfo P_1)
	{
		CallbackScope69_0 CS_0024_003C_003E8__locals8 = new CallbackScope69_0();
		CS_0024_003C_003E8__locals8.CAWEhCfbkV3 = P_0.sEZECGr55Fw.Pet;
		SpiritState spiritState = O9Xgs84R5Ux(CS_0024_003C_003E8__locals8.CAWEhCfbkV3);
		if (spiritState == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals8.fkVEhhusoGh = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == 3383);
		if (CS_0024_003C_003E8__locals8.fkVEhhusoGh < 0)
		{
			return;
		}
		foreach (AttackAffect item in P_1.AttackAffects.Where(delegate(AttackAffect af)
		{
			return af.Id == CS_0024_003C_003E8__locals8.CAWEhCfbkV3.SKCEwRcYFrg() && af.Index == CS_0024_003C_003E8__locals8.CAWEhCfbkV3.pvFEw23HRKM() && af.IsPp && CS_0024_003C_003E8__locals8.fkVEhhusoGh < af.PpVar.Length;
		}))
		{
			P_0.uGwECjxTOXC.Add(item.PpVar[CS_0024_003C_003E8__locals8.fkVEhhusoGh]);
		}
	}

	private static int MlbgsqLspxC(uint P_0, int P_1)
	{
		return Math.Max(1, Math.Max(P_1, Math.Max(GuardSkillPolicy.wrXHooM6msM(P_0), P_0 switch
		{
			3732u => 4, 
			3424u => 5, 
			_ => 0, 
		})));
	}

	private static int GetDefaultDuration(uint skill)
	{
		return GuardSkillPolicy.Wq7HoPIJbaZ(skill) ?? (skill switch
		{
			1618 or 1619 or 1621 or 1623 => 0,
			1330 or 1907 or 2208 or 2256 or 2291 or 2678 or 2683 or 2884 or
			2895 or 2899 or 3207 or 3214 or 3356 or 3461 or 3616 or 3795 or
			3969 => 2,
			2604 or 2711 or 2733 or 2858 or 2997 or 3221 or 3457 or 3746 => 3,
			2154 or 2521 or 2620 or 3133 or 3227 or 3555 or 3564 or 3749 => 4,
			1317 or 1335 or 1356 or 2254 or 2265 or 2373 or 2393 or 2897 or
			3620 => 5,
			900 or 2590 or 2682 or 2986 => 6,
			2656 or 3887 => 7,
			3341 or 3817 or 3962 => 8,
			2168 or 3383 => 9,
			_ => 1
		});
	}

	private void DDDgsBw7S5G(FormulaObservationState P_0, AttackResInfo P_1)
	{
		CallbackScope72_0 CS_0024_003C_003E8__locals10 = new CallbackScope72_0();
		CS_0024_003C_003E8__locals10.e0dEh2mPNnX = P_0;
		SpiritState spiritState = O9Xgs84R5Ux(CS_0024_003C_003E8__locals10.e0dEh2mPNnX.sEZECGr55Fw.Pet);
		if (spiritState == null)
		{
			return;
		}
		CS_0024_003C_003E8__locals10.kPfEhNvuSNP = pX1gsx688Vn(P_1.SkillId);
		int num2 = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == CS_0024_003C_003E8__locals10.kPfEhNvuSNP);
		foreach (AttackAffect item in P_1.AttackAffects.Where(delegate(AttackAffect f)
		{
			return f.Id == CS_0024_003C_003E8__locals10.e0dEh2mPNnX.sEZECGr55Fw.Pet.SKCEwRcYFrg() && f.Index == CS_0024_003C_003E8__locals10.e0dEh2mPNnX.sEZECGr55Fw.Pet.pvFEw23HRKM() && f.IsPp && f.PpVar.Length >= 4;
		}))
		{
			if (P_1.SkillId == 3457 && spiritState.SkillIds.All((ushort id) => id != 0))
			{
				CS_0024_003C_003E8__locals10.e0dEh2mPNnX.xTNEC7CTvX9.Add(item.PpVar.Take(4).Any((byte n) => n == 0));
			}
			if (CS_0024_003C_003E8__locals10.kPfEhNvuSNP != 0 && num2 >= 0)
			{
				CS_0024_003C_003E8__locals10.e0dEh2mPNnX.twUECnACo2G.Add(item.PpVar[num2]);
			}
			if (P_1.SkillId == 3962)
			{
				int num4 = Array.FindIndex(spiritState.SkillIds, (ushort id) => id == 3962);
				if (num4 >= 0)
				{
					CS_0024_003C_003E8__locals10.e0dEh2mPNnX.uGwECjxTOXC.Add(item.PpVar[num4]);
				}
			}
		}
	}

	private bool? dgdgsjwEtAF(FormulaObservationState P_0)
	{
		CallbackScope73_0 CS_0024_003C_003E8__locals7 = new CallbackScope73_0();
		CS_0024_003C_003E8__locals7.GFJEhs5qu56 = P_0;
		CS_0024_003C_003E8__locals7.G1QEhpITXji = kdBgs5YwnM7(CS_0024_003C_003E8__locals7.GFJEhs5qu56.sEZECGr55Fw.Pet.SKCEwRcYFrg());
		if (!Jxqgsp6r9Ii.TryGetValue(CS_0024_003C_003E8__locals7.G1QEhpITXji, out FormulaObservationState value))
		{
			if (!FlhgTxAE47F || hddgskGX8Hu.Values.Any((FormulaObservationState o) => o.sEZECGr55Fw.Pet.SKCEwRcYFrg() == CS_0024_003C_003E8__locals7.G1QEhpITXji && o.NwFECos23M2 < CS_0024_003C_003E8__locals7.GFJEhs5qu56.MfBEC6i1D9f))
			{
				return null;
			}
			return true;
		}
		return value.MfBEC6i1D9f >= CS_0024_003C_003E8__locals7.GFJEhs5qu56.MfBEC6i1D9f;
	}

	public bool IsConfirmedPrimary(uint uid, int index, uint skill)
	{
		if (Supports(skill) && index >= 1 && index <= 6 && v5Kgsriu8q3(uid))
		{
			if (Jxqgsp6r9Ii.TryGetValue(uid, out FormulaObservationState value) && value.sEZECGr55Fw.Pet.pvFEw23HRKM() == index && value.sEZECGr55Fw.OmuECg7QdLo() == skill && value.sEZECGr55Fw.Type == 1)
			{
				return !value.qw2ECWGbB1O;
			}
		}
		return false;
	}

	public bool IsConfirmedPrimaryAttempt(uint uid, int index, uint skill)
	{
		if (index >= 1 && index <= 6 && v5Kgsriu8q3(uid))
		{
			if (Jxqgsp6r9Ii.TryGetValue(uid, out FormulaObservationState value) && value.sEZECGr55Fw.Pet.pvFEw23HRKM() == index && value.sEZECGr55Fw.OmuECg7QdLo() == skill && value.sEZECGr55Fw.Type == 1)
			{
				return value.jDrECaA5ECl;
			}
		}
		return false;
	}

	public int? Resolve(uint uid, int index, uint skill)
	{
		if (IsConfirmedPrimary(uid, index, skill))
		{
			return srOgsmcgcXS(Jxqgsp6r9Ii[uid]);
		}
		return null;
	}

	public bool? IsFirstActor(uint uid)
	{
		if (!Jxqgsp6r9Ii.TryGetValue(uid, out FormulaObservationState value))
		{
			return null;
		}
		return dgdgsjwEtAF(value);
	}

	internal int NUlgsZZl9ct(AttackResInfo P_0)
	{
		if (hddgskGX8Hu.TryGetValue(new ActionKey(new Pet(P_0.OffenseId, P_0.OffenseIndex), P_0.SkillType, P_0.SkillId), out FormulaObservationState value) && value.jDrECaA5ECl && !value.qw2ECWGbB1O && !value.p2ZEClikpDJ)
		{
			uint skillId = P_0.SkillId;
			switch (skillId)
			{
			case 3746u:
				if (value.sqJECrpCMBF != true)
				{
					break;
				}
				return 3;
			default:
			{
				return 0;
			}
			case 3962u:
				return srOgsmcgcXS(value).GetValueOrDefault();
			case 2797u:
				if (value.msrECx00mKG == 0)
				{
					return 1;
				}
				break;
			}
			return 0;
		}
		return 0;
	}

	public (int Min, int Max)? ResolveRange(uint uid, int index, uint skill)
	{
		int num2 = 0;
		(int, int) tuple = default((int, int));
		(int, int)? tuple2 = null;
		(int, int) tuple3 = default((int, int));
		if (IsConfirmedPrimary(uid, index, skill))
		{
			int? num3 = srOgsmcgcXS(Jxqgsp6r9Ii[uid]);
			if (num3.HasValue)
			{
				num2 = num3.GetValueOrDefault();
				return (num2, num2);
			}
			if (skill == 2393)
			{
				tuple2 = Jxqgsp6r9Ii[uid].U5mECFARVut;
				if (tuple2.HasValue)
				{
					tuple3 = tuple2.GetValueOrDefault();
					return (2 + tuple3.Item1, 2 + tuple3.Item2);
				}
			}
			if (skill <= 2656)
			{
				if (skill > 2168)
				{
					if (skill == 2254)
					{
						goto IL_0183;
					}
					if (skill == 2590)
					{
						tuple = (5, 6);
					}
					else
					{
						if (skill != 2656)
						{
							goto IL_028d;
						}
						tuple = (5, 7);
					}
				}
				else if (skill == 900)
				{
					tuple = (3, 6);
				}
				else
				{
					if (skill != 2168)
					{
						goto IL_028d;
					}
					tuple = (3, 9);
				}
			}
			else if (skill <= 2986)
			{
				if (skill == 2897)
				{
					goto IL_0183;
				}
				if (skill != 2986)
				{
					goto IL_028d;
				}
				tuple = (5, 6);
			}
			else if (skill != 3383)
			{
				if (skill != 3817)
				{
					if (skill != 3962)
					{
						goto IL_028d;
					}
					tuple = (6, 8);
				}
				else
				{
					tuple = (5, 8);
				}
			}
			else
			{
				tuple = (5, 9);
			}
			goto IL_02a5;
		}
		return null;
		IL_0183:
		tuple = (3, 5);
		goto IL_02a5;
		IL_02a5:
		return tuple;
		IL_028d:
		tuple = (0, GetDefaultDuration(skill));
		goto IL_02a5;
	}

	private int? xqmgsUw7pDq(int P_0)
	{
		if ((P_0 != 0 && P_0 != 21 && P_0 != 100) || 1 == 0)
		{
			string text = r7mgT8K7M2j?.Weather(P_0)?.Tooltip;
			if (string.IsNullOrWhiteSpace(text))
			{
				int? result = null;
				return result;
			}
			string text2 = text.Split('：')[0];
			if (!text2.EndsWith("天气", StringComparison.Ordinal))
			{
				if (!text2.EndsWith("环境", StringComparison.Ordinal))
				{
					return null;
				}
				return 2;
			}
			return 1;
		}
		return 0;
	}

	private int? srOgsmcgcXS(FormulaObservationState P_0)
	{
		int? num = GuardSkillPolicy.Wq7HoPIJbaZ(P_0.sEZECGr55Fw.OmuECg7QdLo());
		bool? flag3;
		if (!num.HasValue)
		{
			uint num2 = P_0.sEZECGr55Fw.OmuECg7QdLo();
			if (num2 <= 2997)
			{
				if (num2 > 2373)
				{
					if (num2 <= 2682)
					{
						if (num2 <= 2590)
						{
							if (num2 > 2413)
							{
								if (num2 == 2521)
								{
									goto IL_145d;
								}
								if (num2 == 2590)
								{
									if (!P_0.cLqECvT1lou)
									{
										return null;
									}
									return 5;
								}
							}
							else
							{
								switch (num2)
								{
								case 2393u:
								{
									(int, int)? u5mECFARVut = P_0.U5mECFARVut;
									if (u5mECFARVut.HasValue)
									{
										(int, int) valueOrDefault2 = u5mECFARVut.GetValueOrDefault();
										if (valueOrDefault2.Item1 == valueOrDefault2.Item2)
										{
											return 2 + valueOrDefault2.Item1;
										}
									}
									return null;
								}
								case 2413u:
									if (!P_0.UH4ECdk8nUw)
									{
										int? kHoECSGsC4M = P_0.kHoECSGsC4M;
										int valueOrDefault = default(int);
										int num4;
										if (kHoECSGsC4M.HasValue)
										{
											valueOrDefault = kHoECSGsC4M.GetValueOrDefault();
											num4 = 1;
										}
										else
										{
											num4 = 0;
										}
										bool flag = (byte)num4 != 0;
										if (flag)
										{
											bool flag2;
											switch (xqmgsUw7pDq(valueOrDefault))
											{
											default:
												flag2 = false;
												break;
											case 0:
											case 2:
												flag2 = true;
												break;
											}
											flag = flag2;
										}
										num = (flag ? new int?(0) : ((int?)null));
									}
									else
									{
										num = 1;
									}
									return num;
								}
							}
						}
						else if (num2 > 2620)
						{
							if (num2 == 2656)
							{
								flag3 = dgdgsjwEtAF(P_0);
								if (!flag3.HasValue)
								{
									return null;
								}
								return (flag3 == true) ? 5 : 7;
							}
							if (num2 == 2678)
							{
								goto IL_0fa5;
							}
							if (num2 == 2682)
							{
								return 6;
							}
						}
						else
						{
							if (num2 == 2604)
							{
								goto IL_15a4;
							}
							if (num2 == 2620)
							{
								goto IL_145d;
							}
						}
						goto IL_1686;
					}
					switch (num2)
					{
					case 2897u:
						break;
					case 2711u:
						goto IL_04d8;
					case 2858u:
						goto IL_07d5;
					case 2712u:
					case 2713u:
					case 2714u:
					case 2715u:
					case 2716u:
					case 2717u:
					case 2718u:
					case 2719u:
					case 2720u:
					case 2721u:
					case 2722u:
					case 2723u:
					case 2724u:
					case 2725u:
					case 2726u:
					case 2727u:
					case 2728u:
					case 2729u:
					case 2730u:
					case 2731u:
					case 2732u:
					case 2734u:
					case 2735u:
					case 2736u:
					case 2737u:
					case 2738u:
					case 2739u:
					case 2740u:
					case 2741u:
					case 2742u:
					case 2743u:
					case 2744u:
					case 2745u:
					case 2746u:
					case 2747u:
					case 2748u:
					case 2749u:
					case 2750u:
					case 2751u:
					case 2752u:
					case 2753u:
					case 2754u:
					case 2755u:
					case 2756u:
					case 2757u:
					case 2758u:
					case 2759u:
					case 2760u:
					case 2761u:
					case 2762u:
					case 2763u:
					case 2764u:
					case 2765u:
					case 2766u:
					case 2767u:
					case 2768u:
					case 2769u:
					case 2770u:
					case 2771u:
					case 2772u:
					case 2773u:
					case 2774u:
					case 2775u:
					case 2776u:
					case 2777u:
					case 2778u:
					case 2779u:
					case 2780u:
					case 2781u:
					case 2782u:
					case 2783u:
					case 2784u:
					case 2785u:
					case 2786u:
					case 2787u:
					case 2788u:
					case 2789u:
					case 2790u:
					case 2791u:
					case 2792u:
					case 2793u:
					case 2794u:
					case 2795u:
					case 2796u:
					case 2797u:
						if (num2 == 2797)
						{
							goto case 2733u;
						}
						goto IL_1686;
					case 2683u:
						goto IL_1079;
					case 2895u:
						goto IL_1248;
					case 2733u:
						num = P_0.msrECx00mKG;
						if (num.HasValue)
						{
							int valueOrDefault3 = num.GetValueOrDefault();
							return (valueOrDefault3 == 0) ? ((P_0.sEZECGr55Fw.OmuECg7QdLo() != 2733) ? 1 : 3) : 0;
						}
						return null;
					case 2884u:
						goto IL_145d;
					case 2986u:
						goto IL_157c;
					case 2997u:
						return 3;
					case 2899u:
						goto IL_1610;
					default:
						goto IL_1686;
					}
				}
				else
				{
					switch (num2)
					{
					case 2254u:
						break;
					case 900u:
					case 1618u:
					case 1619u:
					case 1621u:
					case 1623u:
						goto IL_090b;
					case 1318u:
					case 1319u:
					case 1320u:
					case 1321u:
					case 1322u:
					case 1323u:
					case 1324u:
					case 1325u:
					case 1326u:
					case 1327u:
					case 1328u:
					case 1329u:
					case 1331u:
					case 1332u:
					case 1333u:
					case 1334u:
					case 1335u:
						if (num2 == 1335)
						{
							goto IL_14f4;
						}
						goto IL_1686;
					case 2035u:
					{
						int? kHoECSGsC4M2 = P_0.kHoECSGsC4M;
						if (!kHoECSGsC4M2.HasValue)
						{
							num = null;
						}
						else
						{
							int valueOrDefault4 = kHoECSGsC4M2.GetValueOrDefault();
							switch (xqmgsUw7pDq(valueOrDefault4))
							{
							case 1:
							case 2:
								kHoECSGsC4M2 = 0;
								break;
							default:
								kHoECSGsC4M2 = null;
								break;
							case 0:
								kHoECSGsC4M2 = 2;
								break;
							}
							num = kHoECSGsC4M2;
						}
						return num;
					}
					case 1907u:
					case 2291u:
						goto IL_0fa5;
					case 2170u:
						goto IL_1209;
					case 2188u:
						goto IL_1449;
					case 2154u:
						goto IL_14ed;
					case 1317u:
					case 1356u:
					case 2265u:
						goto IL_14f4;
					case 1330u:
						return 2;
					case 2373u:
						return 5;
					case 2208u:
						goto IL_1591;
					case 2256u:
						goto IL_1610;
					case 2168u:
						goto IL_1654;
					default:
						goto IL_1686;
					}
				}
				num = P_0.Jy6ECBhPCvb;
				if (!num.HasValue)
				{
					return null;
				}
				int valueOrDefault5 = num.GetValueOrDefault();
				return (valueOrDefault5 % 2 == 1) ? 3 : 5;
			}
			if (num2 <= 3457)
			{
				if (num2 <= 3294)
				{
					if (num2 > 3207)
					{
						if (num2 <= 3221)
						{
							switch (num2)
							{
							case 3214u:
							{
								if (dgdgsjwEtAF(P_0) == true)
								{
									return 0;
								}
								if (dgdgsjwEtAF(P_0) == false && Jxqgsp6r9Ii.TryGetValue(kdBgs5YwnM7(P_0.sEZECGr55Fw.Pet.SKCEwRcYFrg()), out FormulaObservationState value))
								{
									CombatSkill combatSkill = r7mgT8K7M2j?.Skill(value.sEZECGr55Fw.OmuECg7QdLo());
									if (combatSkill != null)
									{
										return (combatSkill.DamageType == 3) ? 2 : 0;
									}
								}
								return null;
							}
							case 3221u:
								return 3;
							}
						}
						else
						{
							if (num2 == 3227)
							{
								return 4;
							}
							if (num2 == 3271)
							{
								goto IL_0a24;
							}
							if (num2 == 3294)
							{
								flag3 = dgdgsjwEtAF(P_0);
								if (!flag3.HasValue)
								{
									return null;
								}
								bool valueOrDefault6 = flag3 == true;
								return valueOrDefault6 ? 1 : 0;
							}
						}
					}
					else if (num2 <= 3133)
					{
						if (num2 == 3099)
						{
							goto IL_0a24;
						}
						if (num2 == 3133)
						{
							return 4;
						}
					}
					else
					{
						if (num2 == 3189)
						{
							if (!BWWgs9Hu6Pt.TryGetValue((P_0.sEZECGr55Fw.Pet, 3188u), out var value2) || AAogToQbk2P > value2)
							{
								if (!G5VgTPgFjNm)
								{
									num = null;
									return num;
								}
								return 0;
							}
							goto IL_0a24;
						}
						if (num2 == 3207)
						{
							goto IL_15a4;
						}
					}
				}
				else if (num2 > 3383)
				{
					if (num2 > 3405)
					{
						switch (num2)
						{
						case 3419u:
						{
							if (P_0.WPtECDkK8nA || P_0.itXECO5TbbS)
							{
								return 1;
							}
							ushort? ckqEC8O7mlj = P_0.ckqEC8O7mlj;
							if (ckqEC8O7mlj.HasValue)
							{
								ushort valueOrDefault8 = ckqEC8O7mlj.GetValueOrDefault();
								if ((valueOrDefault8 & 0x8000) != 0 || (valueOrDefault8 & 2) != 0)
								{
									return 1;
								}
							}
							return null;
						}
						case 3424u:
						{
							flag3 = dgdgsjwEtAF(P_0);
							if (!flag3.HasValue)
							{
								return null;
							}
							bool valueOrDefault7 = flag3 == true;
							return valueOrDefault7 ? 1 : 0;
						}
						case 3457u:
							if (P_0.xTNEC7CTvX9.Count != 1)
							{
								return null;
							}
							return P_0.xTNEC7CTvX9.Single() ? 3 : 0;
						}
					}
					else
					{
						if (num2 == 3403)
						{
							goto IL_0a24;
						}
						if (num2 == 3405)
						{
							if (P_0.itXECO5TbbS || P_0.twUECnACo2G.Any((byte pp) => pp > 0))
							{
								return 1;
							}
							return null;
						}
					}
				}
				else if (num2 <= 3341)
				{
					if (num2 == 3339)
					{
						goto IL_0a24;
					}
					if (num2 == 3341)
					{
						goto IL_090b;
					}
				}
				else
				{
					if (num2 == 3356)
					{
						goto IL_0fa5;
					}
					if (num2 == 3383)
					{
						if (P_0.uGwECjxTOXC.Count != 1)
						{
							return null;
						}
						return (P_0.uGwECjxTOXC.Single() == 0) ? 9 : 5;
					}
				}
			}
			else if (num2 > 3746)
			{
				if (num2 <= 3821)
				{
					if (num2 > 3760)
					{
						if (num2 == 3795)
						{
							goto IL_15de;
						}
						if (num2 == 3817)
						{
							flag3 = dgdgsjwEtAF(P_0);
							if (!flag3.HasValue)
							{
								return null;
							}
							return (flag3 == true) ? 5 : 8;
						}
						if (num2 == 3821)
						{
							goto IL_0a24;
						}
					}
					else
					{
						if (num2 == 3749)
						{
							goto IL_14ed;
						}
						if (num2 == 3760)
						{
							return 1;
						}
					}
				}
				else if (num2 <= 3869)
				{
					if (num2 == 3864)
					{
						goto IL_0a24;
					}
					if (num2 == 3869)
					{
						num = P_0.msrECx00mKG;
						if (num.HasValue)
						{
							int valueOrDefault9 = num.GetValueOrDefault();
							return (valueOrDefault9 > 0) ? 1 : 0;
						}
						if (!P_0.itXECO5TbbS)
						{
							return null;
						}
						return 1;
					}
				}
				else
				{
					switch (num2)
					{
					case 3962u:
					{
						int valueOrDefault10 = (r7mgT8K7M2j?.Skill(3962u)?.PpMax).GetValueOrDefault();
						if (valueOrDefault10 > 0)
						{
							num = P_0.IymEC45NB82;
							if (num.HasValue)
							{
								int valueOrDefault11 = num.GetValueOrDefault();
								if (P_0.uGwECjxTOXC.Count == 1)
								{
									bool flag4 = valueOrDefault11 * 2 < valueOrDefault10;
									bool flag5 = P_0.uGwECjxTOXC.Single() * 2 < valueOrDefault10;
									if (flag4 != flag5)
									{
										return null;
									}
									return flag4 ? 8 : 6;
								}
							}
						}
						return null;
					}
					case 3969u:
						return P_0.d8IECqAJfRv ? 1 : 2;
					case 3887u:
						return 7;
					}
				}
			}
			else if (num2 <= 3616)
			{
				if (num2 > 3555)
				{
					if (num2 == 3564)
					{
						goto IL_14ed;
					}
					if (num2 == 3616)
					{
						goto IL_15de;
					}
				}
				else
				{
					if (num2 == 3461)
					{
						num = P_0.msrECx00mKG;
						if (!num.HasValue)
						{
							return null;
						}
						int valueOrDefault12 = num.GetValueOrDefault();
						return (valueOrDefault12 > 0) ? 2 : 0;
					}
					if (num2 == 3555)
					{
						goto IL_14ed;
					}
				}
			}
			else if (num2 > 3659)
			{
				switch (num2)
				{
				case 3732u:
					return 0;
				case 3704u:
					return (AAogToQbk2P % 2 == 1) ? 1 : 0;
				}
				if (num2 == 3746)
				{
					flag3 = P_0.sqJECrpCMBF;
					if (!flag3.HasValue)
					{
						return null;
					}
					return (flag3 == true) ? 3 : 0;
				}
			}
			else
			{
				if (num2 == 3620)
				{
					goto IL_14f4;
				}
				if (num2 == 3659)
				{
					flag3 = P_0.LA4EC5Hna67;
					if (!flag3.HasValue)
					{
						if (!P_0.itXECO5TbbS)
						{
							return null;
						}
						return 1;
					}
					bool valueOrDefault13 = flag3 == true;
					return valueOrDefault13 ? 1 : 0;
				}
			}
			goto IL_1686;
		}
		return num.GetValueOrDefault();
		IL_14f4:
		return 5;
		IL_098f:
		return (P_0.sEZECGr55Fw.OmuECg7QdLo() == 2884) ? 2 : 4;
		IL_1610:
		if (P_0.twUECnACo2G.Count != 1)
		{
			return null;
		}
		return (P_0.twUECnACo2G.Single() == 0) ? 2 : 0;
		IL_04d8:
		flag3 = P_0.WF4ECcmqJVv;
		if (!flag3.HasValue)
		{
			return null;
		}
		return (flag3 == true) ? 3 : 0;
		IL_1654:
		num = P_0.zVqECMUFV9F;
		if (num.HasValue)
		{
			int valueOrDefault14 = num.GetValueOrDefault();
			return 3 + valueOrDefault14;
		}
		return null;
		IL_1079:
		if (P_0.sqJECrpCMBF == true)
		{
			return 2;
		}
		goto IL_0a24;
		IL_0a24:
		flag3 = dgdgsjwEtAF(P_0);
		if (!flag3.HasValue)
		{
			return null;
		}
		bool valueOrDefault15 = flag3 == true;
		return valueOrDefault15 ? 1 : 0;
		IL_15a4:
		flag3 = P_0.WF4ECcmqJVv;
		if (!flag3.HasValue)
		{
			return null;
		}
		return (flag3 != true) ? ((P_0.sEZECGr55Fw.OmuECg7QdLo() == 2604) ? 3 : 2) : 0;
		IL_1686:
		return null;
		IL_1591:
		num = P_0.kHoECSGsC4M;
		if (num.HasValue)
		{
			int valueOrDefault16 = num.GetValueOrDefault();
			num = xqmgsUw7pDq(valueOrDefault16);
			if (num.HasValue)
			{
				return (num.GetValueOrDefault() != 0) ? 2 : 0;
			}
		}
		return null;
		IL_0fa5:
		flag3 = dgdgsjwEtAF(P_0);
		if (!flag3.HasValue)
		{
			return null;
		}
		return (flag3 == true) ? 2 : 0;
		IL_14ed:
		return 4;
		IL_1209:
		if (!P_0.q8pECYQow0k)
		{
			return null;
		}
		return 1;
		IL_07d5:
		if (!P_0.itXECO5TbbS)
		{
			ushort? ckqEC8O7mlj = P_0.ckqEC8O7mlj;
			if (!ckqEC8O7mlj.HasValue)
			{
				return null;
			}
			ushort valueOrDefault17 = ckqEC8O7mlj.GetValueOrDefault();
			if ((valueOrDefault17 & 0x8000) != 0)
			{
				return 0;
			}
			if ((valueOrDefault17 & 0x89) == 137)
			{
				return null;
			}
			return 3;
		}
		return 3;
		IL_1248:
		if (P_0.ECgECiSUm4U)
		{
			return 0;
		}
		if (P_0.TtoECeCGHb8 == 0 || P_0.itXECO5TbbS)
		{
			return 2;
		}
		return null;
		IL_1449:
		flag3 = P_0.WF4ECcmqJVv;
		if (!flag3.HasValue)
		{
			return null;
		}
		bool valueOrDefault18 = flag3 == true;
		return (!valueOrDefault18) ? 1 : 0;
		IL_145d:
		if (!P_0.qDPECJIeDuT && !P_0.itXECO5TbbS)
		{
			ushort? ckqEC8O7mlj = P_0.ckqEC8O7mlj;
			if (ckqEC8O7mlj.HasValue)
			{
				ushort valueOrDefault19 = ckqEC8O7mlj.GetValueOrDefault();
				if ((valueOrDefault19 & 0x8000) != 0 || (valueOrDefault19 & 0x80) != 0)
				{
					goto IL_098f;
				}
			}
			return null;
		}
		goto IL_098f;
		IL_090b:
		return null;
		IL_15de:
		return 2;
		IL_157c:
		flag3 = dgdgsjwEtAF(P_0);
		if (!flag3.HasValue)
		{
			return null;
		}
		return (flag3 == true) ? 5 : 6;
	}

	private void xHngstnosrk(Pet P_0, HpVar P_1, bool P_2 = false)
	{
		if (v5Kgsriu8q3(P_0.SKCEwRcYFrg()) && O9Xgs84R5Ux(P_0) != null && (P_1.HitTimes > 0 || (!P_2 && P_1.HpV != 0)))
		{
			if (UWtgsRJLC5u.TryGetValue(P_0, out var value) && P_1.HpLeft < value)
			{
				rPvgsTogcEV.Add(P_0);
			}
			UWtgsRJLC5u[P_0] = P_1.HpLeft;
			if (P_1.HpLeft == 0)
			{
				O9Xgs84R5Ux(P_0)?.TalentDisplayMarks.Remove("prison-flame/self");
			}
		}
	}

	private void zDugsw3GmKl(AttackResInfo P_0)
	{
		foreach (AttackAffect attackAffect in P_0.AttackAffects)
		{
			if (!s6rgT66u8rd.Add(JsonSerializer.Serialize(new
			{
				P_0.OffenseId, P_0.OffenseIndex, P_0.SkillType, P_0.SkillId, attackAffect.Id, attackAffect.Index, attackAffect.IsPp, attackAffect.PpVar, attackAffect.HpVar, attackAffect.ProVars,
				attackAffect.HasAllHp, attackAffect.AllSpiritsHp
			})))
			{
				continue;
			}
			Pet yUWunREwCNgbXK35uHho2 = new Pet(attackAffect.Id, attackAffect.Index);
			xHngstnosrk(yUWunREwCNgbXK35uHho2, attackAffect.HpVar, attackAffect.IsPp);
			if (ivegT0o8Kmt.TryGetValue(yUWunREwCNgbXK35uHho2, out int[] value))
			{
				int[] array = EEVgsCPYW51(attackAffect.ProVars);
				int num = 0;
				while (num < Math.Min(value.Length, array.Length))
				{
					value[num] = Math.Clamp(value[num] + array[num], -6, 6);
					num++;
				}
			}
			if (attackAffect.IsPp && v5Kgsriu8q3(yUWunREwCNgbXK35uHho2.SKCEwRcYFrg()) && O9Xgs84R5Ux(yUWunREwCNgbXK35uHho2) != null && attackAffect.PpVar.Length >= 4)
			{
				P0EgsQD3VoZ[yUWunREwCNgbXK35uHho2] = (byte[])attackAffect.PpVar.Clone();
			}
			if (!attackAffect.HasAllHp || !v5Kgsriu8q3(attackAffect.Id))
			{
				continue;
			}
			byte b = 1;
			while (b <= attackAffect.AllSpiritsHp.Count && b <= 6)
			{
				if (O9Xgs84R5Ux(new Pet(attackAffect.Id, b)) != null)
				{
					Pet yUWunREwCNgbXK35uHho3 = new Pet(attackAffect.Id, b);
					int num3 = attackAffect.AllSpiritsHp[b - 1];
					if (UWtgsRJLC5u.TryGetValue(yUWunREwCNgbXK35uHho3, out var value2) && num3 < value2)
					{
						rPvgsTogcEV.Add(yUWunREwCNgbXK35uHho3);
					}
					UWtgsRJLC5u[yUWunREwCNgbXK35uHho3] = num3;
					if (num3 == 0)
					{
						O9Xgs84R5Ux(yUWunREwCNgbXK35uHho3)?.TalentDisplayMarks.Remove("prison-flame/self");
					}
				}
				b++;
			}
		}
	}

	private static int[] EEVgsCPYW51(SpiritProps P_0)
	{
		return new int[8] { P_0.Pa, P_0.Pd, P_0.Ma, P_0.Md, P_0.Ve, P_0.Sp, P_0.Dp, P_0.Crit };
	}

	private void igSgshiNgSm(AttackResInfo P_0, FormulaObservationState P_1)
	{
		bool? flag = null;
		bool? flag2 = null;
		uint value = 0u;
		int? num2 = null;
		int num3 = 0;
		CallbackScope85_0 CS_0024_003C_003E8__locals10 = new CallbackScope85_0();
		CS_0024_003C_003E8__locals10.CkiEh1O69t0 = this;
		CS_0024_003C_003E8__locals10.vC9EhAbGaPm = P_1.sEZECGr55Fw.Pet;
		Pet key = new Pet(P_0.DefenseId, P_0.DefenseIndex);
		if (P_1.qw2ECWGbB1O)
		{
			return;
		}
		if (P_0.SkillId == 3656)
		{
			UA9gTuPRkXq[CS_0024_003C_003E8__locals10.vC9EhAbGaPm] = AAogToQbk2P + 4;
		}
		if (P_0.SkillId == 3658)
		{
			CVhgTE3e2fP[key] = true;
		}
		bool flag10;
		if (P_0.SkillId == 3657)
		{
			num2 = P_1.kHoECSGsC4M;
			bool? flag9;
			if (num2.HasValue)
			{
				num3 = num2.GetValueOrDefault();
				bool? flag8 = r7mgT8K7M2j?.Weather(num3)?.Tooltip.Contains("冰雹", StringComparison.Ordinal);
				flag = flag8;
				flag9 = flag == true;
			}
			else
			{
				flag9 = null;
			}
			flag2 = flag9;
			flag = flag2;
			flag10 = false;
			if (flag != flag10)
			{
				if (!flag2.HasValue)
				{
					bool? flag11 = (CVhgTE3e2fP[key] = null);
					flag = flag11;
				}
			}
			else
			{
				CVhgTE3e2fP[key] = true;
			}
		}
		SpiritState spiritState = O9Xgs84R5Ux(CS_0024_003C_003E8__locals10.vC9EhAbGaPm);
		flag10 = spiritState != null && spiritState.Id == 3302;
		uint skillId;
		if (!flag10)
		{
			if (!flag10)
			{
				goto IL_0396;
			}
		}
		else
		{
			skillId = P_0.SkillId;
			if (skillId - 3657 > 2)
			{
				flag10 = false;
				goto IL_0189;
			}
			flag10 = true;
		}
		if (UA9gTuPRkXq.TryGetValue(CS_0024_003C_003E8__locals10.vC9EhAbGaPm, out value) && AAogToQbk2P <= value && J8YgsL9L56p(CS_0024_003C_003E8__locals10.vC9EhAbGaPm.SKCEwRcYFrg()).Any((SpiritState s) => s.Index != CS_0024_003C_003E8__locals10.vC9EhAbGaPm.pvFEw23HRKM() && CS_0024_003C_003E8__locals10.CkiEh1O69t0.UWtgsRJLC5u.GetValueOrDefault(new Pet(CS_0024_003C_003E8__locals10.vC9EhAbGaPm.SKCEwRcYFrg(), (byte)s.Index)) > 0 && BloodRules.HasAwakenedTalent(s, 57)))
		{
			CVhgTE3e2fP[key] = true;
		}
		goto IL_0396;
		IL_0396:
		;
		goto IL_0189;
		IL_02f0:
		CVhgTE3e2fP[key] = null;
		return;
		IL_0189:
		spiritState = O9Xgs84R5Ux(CS_0024_003C_003E8__locals10.vC9EhAbGaPm);
		int num4 = ((spiritState != null && spiritState.Id == 3266) ? 1 : 0);
		flag10 = (byte)num4 != 0;
		if (flag10)
		{
			object obj = r7mgT8K7M2j?.Skill(P_0.SkillId);
			CombatSkill combatSkill = (CombatSkill)obj;
			if (combatSkill == null)
			{
				flag10 = false;
			}
			else
			{
				int damageType = combatSkill.DamageType;
				if ((uint)(damageType - 1) <= 1u && combatSkill.PowerValue > 0)
				{
					flag10 = true;
					goto IL_02f0;
				}
				flag10 = false;
			}
		}
		else if (flag10)
		{
			goto IL_02f0;
		}
		skillId = P_0.SkillId;
		if (skillId - 3656 > 3)
		{
			flag10 = false;
			CombatCatalog combatCatalog = r7mgT8K7M2j;
			if (combatCatalog != null)
			{
				bool? flag23 = combatCatalog.Skill(P_0.SkillId)?.Description?.Contains("狩猎", StringComparison.Ordinal);
				flag = flag23;
				if (flag == true)
				{
					CVhgTE3e2fP[key] = null;
				}
			}
		}
		else
		{
			flag10 = true;
		}
	}

	static GuardFormulaObserver()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
