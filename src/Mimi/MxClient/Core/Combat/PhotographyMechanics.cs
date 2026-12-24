using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Mimi.Deobfuscation;
using MxClient.Core.Combat.Recovered;

namespace MxClient.Core.Combat;

public sealed class PhotographyMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint x1ZuMS2XDbS = P_0;

		[CompilerGenerated]
		private byte mHKuMxlbe6q = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint gg9uMKYU8bm()
		{
			return x1ZuMS2XDbS;
		}

		[SpecialName]
		[CompilerGenerated]
		public void oBIuMPJ6OIA(uint P_0)
		{
			x1ZuMS2XDbS = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte KR6uM6Eg5cx()
		{
			return mHKuMxlbe6q;
		}

		[SpecialName]
		[CompilerGenerated]
		public void UnjuMoyYiJh(byte P_0)
		{
			mHKuMxlbe6q = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (d96uMEXXylx(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool d96uMEXXylx(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(gg9uMKYU8bm().ToString());
			P_0.Append(", Index = ");
			P_0.Append(KR6uM6Eg5cx().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(x1ZuMS2XDbS) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(mHKuMxlbe6q);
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
			if (EqualityComparer<uint>.Default.Equals(x1ZuMS2XDbS, P_0.x1ZuMS2XDbS))
			{
				return EqualityComparer<byte>.Default.Equals(mHKuMxlbe6q, P_0.mHKuMxlbe6q);
			}
			return false;
		}

		[CompilerGenerated]
		public void PyeuMuM4Sdp(out uint P_0, out byte P_1)
		{
			P_0 = gg9uMKYU8bm();
			P_1 = KR6uM6Eg5cx();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct ActionKey : IEquatable<ActionKey>
	{
		[CompilerGenerated]
		private uint lPLuM7L5cty;

		[CompilerGenerated]
		private byte hlpuMnyZ53a;

		[CompilerGenerated]
		private readonly byte M9kuMak83VK;

		[CompilerGenerated]
		private uint FHYuM33OsgA;

		public byte Type
		{
			[CompilerGenerated]
			get
			{
				return M9kuMak83VK;
			}
			[CompilerGenerated]
			init
			{
				M9kuMak83VK = value;
			}
		}

		public ActionKey(uint P_0, byte P_1, byte P_2, uint P_3)
		{
			lPLuM7L5cty = P_0;
			hlpuMnyZ53a = P_1;
			M9kuMak83VK = P_2;
			FHYuM33OsgA = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint jyHuMLrNpMl()
		{
			return lPLuM7L5cty;
		}

		[SpecialName]
		[CompilerGenerated]
		public void aieuM8h7WEB(uint P_0)
		{
			lPLuM7L5cty = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte JARuMDTLHOp()
		{
			return hlpuMnyZ53a;
		}

		[SpecialName]
		[CompilerGenerated]
		public void cFiuMJOWwjU(byte P_0)
		{
			hlpuMnyZ53a = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint LHjuMecG28X()
		{
			return FHYuM33OsgA;
		}

		[SpecialName]
		[CompilerGenerated]
		public void NVtuMio22gJ(uint P_0)
		{
			FHYuM33OsgA = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("ActionKey");
			stringBuilder.Append(" { ");
			if (oPUuMrUCWp1(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool oPUuMrUCWp1(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(jyHuMLrNpMl().ToString());
			P_0.Append(", Index = ");
			P_0.Append(JARuMDTLHOp().ToString());
			P_0.Append(", Type = ");
			P_0.Append(Type.ToString());
			P_0.Append(", Skill = ");
			P_0.Append(LHjuMecG28X().ToString());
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
			return ((EqualityComparer<uint>.Default.GetHashCode(lPLuM7L5cty) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(hlpuMnyZ53a)) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(M9kuMak83VK)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(FHYuM33OsgA);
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
			if (EqualityComparer<uint>.Default.Equals(lPLuM7L5cty, P_0.lPLuM7L5cty) && EqualityComparer<byte>.Default.Equals(hlpuMnyZ53a, P_0.hlpuMnyZ53a) && EqualityComparer<byte>.Default.Equals(M9kuMak83VK, P_0.M9kuMak83VK))
			{
				return EqualityComparer<uint>.Default.Equals(FHYuM33OsgA, P_0.FHYuM33OsgA);
			}
			return false;
		}

		[CompilerGenerated]
		public void J0ouM50HPb4(out uint P_0, out byte P_1, out byte P_2, out uint P_3)
		{
			P_0 = jyHuMLrNpMl();
			P_1 = JARuMDTLHOp();
			P_2 = Type;
			P_3 = LHjuMecG28X();
		}

		static ActionKey()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class PhotographyCandidate
	{
		public readonly HashSet<uint> eASuMB7fU7g;

		public int EY4uMj1CZBY;

		public int LQauMZejZ7P;

		public bool cCduMUUrNT3;

		[SpecialName]
		public int KSauMIlrio1()
		{
			return eASuMB7fU7g.Count + EY4uMj1CZBY;
		}

		public PhotographyCandidate(IEnumerable<uint>? P_0 = null, int P_1 = 0, int P_2 = 0, bool P_3 = false)
		{
			eASuMB7fU7g = ((P_0 == null) ? new HashSet<uint>() : new HashSet<uint>(P_0));
			EY4uMj1CZBY = P_1;
			LQauMZejZ7P = P_2;
			cCduMUUrNT3 = P_3;
		}

		public PhotographyCandidate MuAuMlnZ48U()
		{
			return new PhotographyCandidate(eASuMB7fU7g, EY4uMj1CZBY, LQauMZejZ7P, cCduMUUrNT3);
		}

		[SpecialName]
		public string IWIuMqXpuNF()
		{
			return string.Join(',', eASuMB7fU7g.Order()) + $"/{EY4uMj1CZBY}/{LQauMZejZ7P}/{cCduMUUrNT3}";
		}

		static PhotographyCandidate()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class PhotographyRoundState
	{
		public int OiNuMtQlnY9;

		public List<PhotographyCandidate> hsbuMw9oGnh;

		public uint qOquMCBorxt;

		public uint GM0uMhjYePt;

		public uint nLquMXrZBhv;

		public PhotographyRoundState()
		{
			OiNuMtQlnY9 = 10;
			hsbuMw9oGnh = new List<PhotographyCandidate>
			{
				new PhotographyCandidate()
			};
		}

		static PhotographyRoundState()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Shot : IEquatable<Shot>
	{

		[CompilerGenerated]
		private Type hGAuMkL6oak
		{
			[CompilerGenerated]
			get
			{
				return typeof(Shot);
			}
		}

		public Pet Target { get; init; }

		[CompilerGenerated]
		private bool vGBuMzqlxWn;

		public Shot(Pet P_0, bool P_1)
		{
			this.Target = P_0;
			vGBuMzqlxWn = P_1;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool KffuMTBJwMj()
		{
			return vGBuMzqlxWn;
		}

		[SpecialName]
		[CompilerGenerated]
		public void ztcuMAtdv6M(bool P_0)
		{
			vGBuMzqlxWn = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Shot");
			stringBuilder.Append(" { ");
			if (raEuMQ8vjmY(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool raEuMQ8vjmY(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", HasPaper = ");
			P_0.Append(KffuMTBJwMj().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Shot? P_0, Shot? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Shot? P_0, Shot? P_1)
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
			return (EqualityComparer<Type>.Default.GetHashCode(hGAuMkL6oak) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(vGBuMzqlxWn);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Shot);
		}

		[CompilerGenerated]
		public bool Equals(Shot? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && hGAuMkL6oak == P_0.hGAuMkL6oak && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target))
				{
					return EqualityComparer<bool>.Default.Equals(vGBuMzqlxWn, P_0.vGBuMzqlxWn);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Shot ruCuMN0N3dH()
		{
			return new Shot(this);
		}

		[CompilerGenerated]
		private Shot(Shot P_0)
		{
			this.Target = P_0.Target;
			vGBuMzqlxWn = P_0.vGBuMzqlxWn;
		}

		[CompilerGenerated]
		public void Ro7uM2RykSk(out Pet P_0, out bool P_1)
		{
			P_0 = Target;
			P_1 = KffuMTBJwMj();
		}

		static Shot()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Debuff : IEquatable<Debuff>
	{

		[CompilerGenerated]
		private Type UUyuSEq4mh1
		{
			[CompilerGenerated]
			get
			{
				return typeof(Debuff);
			}
		}

		public Pet Target { get; init; }

		public uint Until { get; init; }

		[CompilerGenerated]
		private string AuBuScgSVNc;

		public Debuff(Pet P_0, uint P_1, string P_2)
		{
			this.Target = P_0;
			this.Until = P_1;
			AuBuScgSVNc = P_2;
		}

		[SpecialName]
		[CompilerGenerated]
		public string h5XuS61jach()
		{
			return AuBuScgSVNc;
		}

		[SpecialName]
		[CompilerGenerated]
		public void YHeuSoQlmLx(string P_0)
		{
			AuBuScgSVNc = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Debuff");
			stringBuilder.Append(" { ");
			if (wi3uSyoRfds(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool wi3uSyoRfds(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Target = ");
			P_0.Append(Target.ToString());
			P_0.Append(", Until = ");
			P_0.Append(Until.ToString());
			P_0.Append(", Key = ");
			P_0.Append((object?)h5XuS61jach());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Debuff? P_0, Debuff? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Debuff? P_0, Debuff? P_1)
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
			return ((EqualityComparer<Type>.Default.GetHashCode(UUyuSEq4mh1) * -1521134295 + EqualityComparer<Pet>.Default.GetHashCode(this.Target)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(this.Until)) * -1521134295 + EqualityComparer<string>.Default.GetHashCode(AuBuScgSVNc);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Debuff);
		}

		[CompilerGenerated]
		public bool Equals(Debuff? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && UUyuSEq4mh1 == P_0.UUyuSEq4mh1 && EqualityComparer<Pet>.Default.Equals(this.Target, P_0.Target) && EqualityComparer<uint>.Default.Equals(this.Until, P_0.Until))
				{
					return EqualityComparer<string>.Default.Equals(AuBuScgSVNc, P_0.AuBuScgSVNc);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Debuff zqbuSgrf1pc()
		{
			return new Debuff(this);
		}

		[CompilerGenerated]
		private Debuff(Debuff P_0)
		{
			this.Target = P_0.Target;
			this.Until = P_0.Until;
			AuBuScgSVNc = P_0.AuBuScgSVNc;
		}

		[CompilerGenerated]
		public void IFuuSHHeIQn(out Pet P_0, out uint P_1, out string P_2)
		{
			P_0 = Target;
			P_1 = Until;
			P_2 = h5XuS61jach();
		}

		static Debuff()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope38_0
	{
		public Pet PWpuxM50nv2;

		static CallbackScope38_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope44_0
	{
		public uint FXTuxc48t36;

		static CallbackScope44_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope51_0
	{
		public FightResult R90uxLjRtJQ;

		static CallbackScope51_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope58_0
	{
		public HashSet<uint> THIuxDIrlf5;

		static CallbackScope58_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope61_0
	{
		public HashSet<uint> xtXuxdDQors;

		static CallbackScope61_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public const uint Species = 3432u;

	public const uint Compose = 3968u;

	public const uint Focus = 3969u;

	public const uint Snapshot = 3970u;

	public const uint Cheese = 3971u;

	public const ushort Talent = 131;

	private readonly CombatModel I44HKET4XTE;

	private readonly Dictionary<Pet, PhotographyRoundState> rYwHKuo09le;

	private readonly Dictionary<uint, byte> pqaHKKPpqYU;

	private readonly Dictionary<uint, AttackResInfo> ltyHKPK6W7K;

	private readonly HashSet<uint> iC9HKGr2QJT;

	private readonly HashSet<string> tVyHK6yDB6Q;

	private readonly Dictionary<Pet, Shot> YcAHKoRA3iw;

	private readonly HashSet<Pet> oTFHKMeZRUK;

	private readonly Dictionary<(Pet, uint), (uint, uint, int, int)> LLKHKSHhDwU;

	private readonly Dictionary<Pet, (uint, uint)> SfNHKxx4oHc;

	private readonly Dictionary<string, Debuff> fCFHKcngGXZ;

	private readonly HashSet<string> UPiHKrpy0kC;

	private readonly Dictionary<Pet, uint> fl0HK5KMkgL;

	private CombatCatalog? i5QHKLJm47P;

	private uint wiOHK8oxQrd;

	private uint lu0HKOhky6F;

	private int JXFHKDTACAI;

	public PhotographyMechanics(CombatModel model)
	{
		rYwHKuo09le = new Dictionary<Pet, PhotographyRoundState>();
		pqaHKKPpqYU = new Dictionary<uint, byte>();
		ltyHKPK6W7K = new Dictionary<uint, AttackResInfo>();
		iC9HKGr2QJT = new HashSet<uint>();
		tVyHK6yDB6Q = new HashSet<string>(StringComparer.Ordinal);
		YcAHKoRA3iw = new Dictionary<Pet, Shot>();
		oTFHKMeZRUK = new HashSet<Pet>();
		LLKHKSHhDwU = new Dictionary<(Pet, uint), (uint, uint, int, int)>();
		SfNHKxx4oHc = new Dictionary<Pet, (uint, uint)>();
		fCFHKcngGXZ = new Dictionary<string, Debuff>(StringComparer.Ordinal);
		UPiHKrpy0kC = new HashSet<string>(StringComparer.Ordinal);
		fl0HK5KMkgL = new Dictionary<Pet, uint>();
		I44HKET4XTE = model;
	}

	private bool HNxHuj1V474(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != I44HKET4XTE.MyUin)
			{
				return P_0 == I44HKET4XTE.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? Kc5HuZP132v(Pet P_0)
	{
		if (P_0.gg9uMKYU8bm() != I44HKET4XTE.MyUin)
		{
			if (P_0.gg9uMKYU8bm() != I44HKET4XTE.RivalUin)
			{
				return null;
			}
			return BattleState.Find(I44HKET4XTE.RivalSpirits, P_0.KR6uM6Eg5cx());
		}
		return BattleState.Find(I44HKET4XTE.MySpirits, P_0.KR6uM6Eg5cx());
	}

	private bool MhOHuUPnEbj(Pet P_0)
	{
		SpiritState spiritState = Kc5HuZP132v(P_0);
		if (spiritState != null)
		{
			if (BloodRules.HasAwakenedTalent(spiritState, 131))
			{
				return true;
			}
			if (P_0.gg9uMKYU8bm() == I44HKET4XTE.RivalUin && spiritState.Id == 3432)
			{
				return spiritState.TalentId == 0;
			}
			return false;
		}
		return false;
	}

	private bool ASeHumbVNIo(Pet P_0)
	{
		SpiritState spiritState = Kc5HuZP132v(P_0);
		if (spiritState != null && spiritState.TalentId == 0)
		{
			return P_0.gg9uMKYU8bm() == I44HKET4XTE.RivalUin;
		}
		return false;
	}

	public void Reset()
	{
		foreach (SpiritState item in I44HKET4XTE.MySpirits.Concat(I44HKET4XTE.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("photography/", StringComparison.Ordinal)).ToArray();
			string[] array2 = array;
			foreach (string key in array2)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
		UPiHKrpy0kC.Clear();
		fl0HK5KMkgL.Clear();
		rYwHKuo09le.Clear();
		pqaHKKPpqYU.Clear();
		ltyHKPK6W7K.Clear();
		iC9HKGr2QJT.Clear();
		tVyHK6yDB6Q.Clear();
		YcAHKoRA3iw.Clear();
		oTFHKMeZRUK.Clear();
		LLKHKSHhDwU.Clear();
		SfNHKxx4oHc.Clear();
		fCFHKcngGXZ.Clear();
		wiOHK8oxQrd = (lu0HKOhky6F = 0u);
		JXFHKDTACAI = 0;
		i5QHKLJm47P = null;
	}

	public void Begin()
	{
		gchHutKietV(I44HKET4XTE.MyUin, (byte)I44HKET4XTE.MyActiveIndex);
		gchHutKietV(I44HKET4XTE.RivalUin, (byte)I44HKET4XTE.RivalActiveIndex);
		MqtHKggIbgg();
	}

	private void gchHutKietV(uint P_0, byte P_1)
	{
		Pet pet = new Pet(P_0, P_1);
		bool flag = !HNxHuj1V474(P_0);
		if (!flag)
		{
			bool flag2 = ((P_1 < 1 || P_1 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = Kc5HuZP132v(pet);
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = pqaHKKPpqYU.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		if (valueOrDefault > 0)
		{
			CallbackScope38_0 CS_0024_003C_003E8__locals3 = new CallbackScope38_0();
			CS_0024_003C_003E8__locals3.PWpuxM50nv2 = new Pet(P_0, valueOrDefault);
			(Pet, uint)[] array = LLKHKSHhDwU.Keys.Where<(Pet, uint)>(((Pet Pet, uint Skill) k) => k.Pet == CS_0024_003C_003E8__locals3.PWpuxM50nv2).ToArray();
			(Pet, uint)[] array2 = array;
			foreach ((Pet, uint) key in array2)
			{
				LLKHKSHhDwU.Remove(key);
			}
			if (rYwHKuo09le.TryGetValue(CS_0024_003C_003E8__locals3.PWpuxM50nv2, out var value))
			{
				value.GM0uMhjYePt = 0u;
			}
		}
		pqaHKKPpqYU[P_0] = P_1;
		if (MhOHuUPnEbj(pet))
		{
			if (!rYwHKuo09le.TryGetValue(pet, out var value2))
			{
				PhotographyRoundState photographyRoundState = (rYwHKuo09le[pet] = new PhotographyRoundState());
				value2 = photographyRoundState;
			}
			value2.OiNuMtQlnY9 = 10;
		}
	}

	private bool nmbHuwd2KyU(AttackResInfo P_0)
	{
		if (P_0.SkillType != 2 && fl0HK5KMkgL.ContainsKey(new Pet(P_0.OffenseId, P_0.OffenseIndex)))
		{
			return pqaHKKPpqYU.GetValueOrDefault(P_0.OffenseId) != P_0.OffenseIndex;
		}
		return false;
	}

	private void WscHuCURtv8(uint P_0, byte P_1, byte P_2)
	{
		bool flag = !HNxHuj1V474(P_0);
		if (!flag)
		{
			bool flag2 = ((P_2 < 1 || P_2 > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		SpiritState spiritState = Kc5HuZP132v(new Pet(P_0, P_2));
		if (spiritState != null && spiritState.Id != 0)
		{
			if (P_1 != P_2)
			{
				fl0HK5KMkgL[new Pet(P_0, P_1)] = Math.Max(wiOHK8oxQrd, I44HKET4XTE.Round) + 1;
			}
			fl0HK5KMkgL.Remove(new Pet(P_0, P_2));
			gchHutKietV(P_0, P_2);
		}
	}

	public void OnReplace(ReplaceSpirit cs)
	{
		if (!pqaHKKPpqYU.ContainsKey(cs.Id) && cs.OldIndex > 0)
		{
			pqaHKKPpqYU[cs.Id] = cs.OldIndex;
		}
		WscHuCURtv8(cs.Id, cs.OldIndex, cs.NewIndex);
		MqtHKggIbgg();
	}

	internal byte uMwHuhm661t(uint P_0)
	{
		return pqaHKKPpqYU.GetValueOrDefault(P_0);
	}

	public bool BeginDecision(uint round)
	{
		if (round > lu0HKOhky6F)
		{
			lu0HKOhky6F = round;
		}
		bool flag = e42HuXmGnn0(round);
		return MqtHKggIbgg() || flag;
	}

	private bool e42HuXmGnn0(uint P_0)
	{
		CallbackScope44_0 CS_0024_003C_003E8__locals2 = new CallbackScope44_0();
		CS_0024_003C_003E8__locals2.FXTuxc48t36 = P_0;
		bool flag = false;
		KeyValuePair<string, Debuff>[] array = fCFHKcngGXZ.Where((KeyValuePair<string, Debuff> p) => p.Value.Until <= CS_0024_003C_003E8__locals2.FXTuxc48t36).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			KeyValuePair<string, Debuff> keyValuePair = array[num];
			SpiritState spiritState = Kc5HuZP132v(keyValuePair.Value.Target);
			if (spiritState != null)
			{
				flag |= spiritState.TalentDisplayMarks.Remove(keyValuePair.Value.h5XuS61jach());
			}
			fCFHKcngGXZ.Remove(keyValuePair.Key);
		}
		return flag;
	}

	private static bool nLPHuRVDN5l(AttackResInfo P_0)
	{
		if (!P_0.IsMiss)
		{
			return P_0.AttackAffects.Count > 0;
		}
		return true;
	}

	private static ActionKey guSHuQloDmc(AttackResInfo P_0)
	{
		return new ActionKey(P_0.OffenseId, P_0.OffenseIndex, P_0.SkillType, P_0.SkillId);
	}

	private bool Q2jHuNoW0LB(AttackResInfo P_0, uint P_1)
	{
		Pet pet = new Pet(P_0.OffenseId, P_0.OffenseIndex);
		if (P_0.SkillId != 3971 || !SfNHKxx4oHc.TryGetValue(pet, out var value) || value.Item1 >= P_1 || value.Item2 < P_1)
		{
			if (LLKHKSHhDwU.TryGetValue((pet, P_0.SkillId), out var value2) && value2.Item1 < P_1)
			{
				if (value2.Item2 != P_1 || value2.Item3 <= 1)
				{
					if (value2.Item2 + 1 == P_1)
					{
						return value2.Item3 < value2.Item4;
					}
					return false;
				}
				return true;
			}
			return false;
		}
		return true;
	}

	private void TScHu2hdNcw(AttackResInfo P_0, uint P_1)
	{
		uint skillId = P_0.SkillId;
		int num;
		if (skillId > 3268)
		{
			if (skillId != 3491 && skillId != 3911)
			{
				goto IL_00cb;
			}
			num = 3;
		}
		else if (skillId != 2434)
		{
			if (skillId != 3268)
			{
				goto IL_00cb;
			}
			num = Math.Clamp(2 + ((P_0.OffenseId == I44HKET4XTE.MyUin) ? I44HKET4XTE.RivalSpirits : I44HKET4XTE.MySpirits).Sum((SpiritState s) => s.GangB), 2, 5);
		}
		else
		{
			num = 4;
		}
		goto IL_00d0;
		IL_00cb:
		num = 1;
		goto IL_00d0;
		IL_00d0:
		int num2 = num;
		if (num2 == 1)
		{
			string text = i5QHKLJm47P?.Skill(P_0.SkillId)?.Description;
			if (text != null)
			{
				Match match = Regex.Match(text, "连续([2-9二三四五六七八九])回合发动");
				if (match.Success)
				{
					char c = match.Groups[1].Value[0];
					num2 = (char.IsAsciiDigit(c) ? (c - 48) : "〇一二三四五六七八九".IndexOf(c));
				}
			}
		}
		if (num2 > 1)
		{
			LLKHKSHhDwU[(new Pet(P_0.OffenseId, P_0.OffenseIndex), P_0.SkillId)] = (P_1, P_1, 1, num2);
		}
	}

	private void z48Hu9qDhxN(AttackResInfo P_0, uint P_1)
	{
		(Pet, uint) key = (new Pet(P_0.OffenseId, P_0.OffenseIndex), P_0.SkillId);
		if (LLKHKSHhDwU.TryGetValue(key, out var value) && value.Item2 + 1 == P_1)
		{
			LLKHKSHhDwU[key] = (value.Item1, P_1, Math.Min(value.Item4, value.Item3 + 1), value.Item4);
		}
	}

	private void dDJHukk889A()
	{
		foreach (KeyValuePair<Pet, Shot> item in YcAHKoRA3iw)
		{
			if (rYwHKuo09le.TryGetValue(item.Key, out var value))
			{
				value.hsbuMw9oGnh = XfSHu1XyL24(value.hsbuMw9oGnh, null, item.Value.KffuMTBJwMj());
			}
		}
		foreach (Pet item2 in oTFHKMeZRUK)
		{
			if (rYwHKuo09le.TryGetValue(item2, out var value2))
			{
				value2.hsbuMw9oGnh = NiZHuzbaxJ3(value2.hsbuMw9oGnh.Concat(reTHufp49a7(value2.hsbuMw9oGnh)));
				value2.nLquMXrZBhv = Math.Max(value2.nLquMXrZBhv, wiOHK8oxQrd + 2);
				SfNHKxx4oHc[item2] = (value2.qOquMCBorxt, value2.nLquMXrZBhv);
			}
		}
		YcAHKoRA3iw.Clear();
		oTFHKMeZRUK.Clear();
	}

	public void ObserveRound(FightResult result, CombatCatalog? cat, Action<string>? trace = null)
	{
		CallbackScope51_0 CS_0024_003C_003E8__locals9 = new CallbackScope51_0();
		CS_0024_003C_003E8__locals9.R90uxLjRtJQ = result;
		if (CS_0024_003C_003E8__locals9.R90uxLjRtJQ.Round < wiOHK8oxQrd || CS_0024_003C_003E8__locals9.R90uxLjRtJQ.Round < I44HKET4XTE.Round || (rYwHKuo09le.Count == 0 && fCFHKcngGXZ.Count == 0 && !I44HKET4XTE.MySpirits.Concat(I44HKET4XTE.RivalSpirits).Any((SpiritState s) => s.TalentId == 131 || s.Id == 3432 || s.SkillIds.Any((ushort id) => (uint)id >= 3968u && (uint)id <= 3971u))))
		{
			return;
		}
		i5QHKLJm47P = cat;
		if (pqaHKKPpqYU.Count == 0)
		{
			Begin();
		}
		if (wiOHK8oxQrd != CS_0024_003C_003E8__locals9.R90uxLjRtJQ.Round)
		{
			dDJHukk889A();
			UPiHKrpy0kC.Clear();
			Pet[] array = fl0HK5KMkgL.Where(delegate(KeyValuePair<Pet, uint> x)
			{
				KeyValuePair<Pet, uint> keyValuePair2 = x;
				return keyValuePair2.Value < CS_0024_003C_003E8__locals9.R90uxLjRtJQ.Round;
			}).Select(delegate(KeyValuePair<Pet, uint> x)
			{
				KeyValuePair<Pet, uint> keyValuePair2 = x;
				return keyValuePair2.Key;
			}).ToArray();
			Pet[] array2 = array;
			foreach (Pet key in array2)
			{
				fl0HK5KMkgL.Remove(key);
			}
			wiOHK8oxQrd = CS_0024_003C_003E8__locals9.R90uxLjRtJQ.Round;
			ltyHKPK6W7K.Clear();
			iC9HKGr2QJT.Clear();
			tVyHK6yDB6Q.Clear();
			JXFHKDTACAI = ((I44HKET4XTE.State.WeatherEndRound > CS_0024_003C_003E8__locals9.R90uxLjRtJQ.Round) ? I44HKET4XTE.State.WeatherId : 0);
		}
		e42HuXmGnn0(Math.Max(wiOHK8oxQrd, lu0HKOhky6F));
		foreach (AttackResInfo item in CS_0024_003C_003E8__locals9.R90uxLjRtJQ.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			bool flag = !HNxHuj1V474(item.OffenseId) || nmbHuwd2KyU(item);
			if (!flag)
			{
				byte skillType = item.SkillType;
				bool flag2 = ((skillType < 1 || skillType > 4) ? true : false);
				flag = flag2;
			}
			if (!flag && (item.SkillType != 1 || !Q2jHuNoW0LB(item, wiOHK8oxQrd)) && !ltyHKPK6W7K.TryAdd(item.OffenseId, item))
			{
				AttackResInfo p_ = ltyHKPK6W7K[item.OffenseId];
				if (guSHuQloDmc(p_) == guSHuQloDmc(item) && !nLPHuRVDN5l(p_) && nLPHuRVDN5l(item))
				{
					ltyHKPK6W7K[item.OffenseId] = item;
				}
			}
		}
		KeyValuePair<Pet, Shot>[] array3 = YcAHKoRA3iw.ToArray();
		for (int num2 = 0; num2 < array3.Length; num2++)
		{
			KeyValuePair<Pet, Shot> keyValuePair = array3[num2];
			if (jbAHupcDms4(keyValuePair.Value.Target, out var P_))
			{
				if (rYwHKuo09le.TryGetValue(keyValuePair.Key, out var value))
				{
					value.hsbuMw9oGnh = XfSHu1XyL24(value.hsbuMw9oGnh, P_, keyValuePair.Value.KffuMTBJwMj());
				}
				YcAHKoRA3iw.Remove(keyValuePair.Key);
			}
		}
		foreach (FightBlock block in CS_0024_003C_003E8__locals9.R90uxLjRtJQ.Blocks)
		{
			if (!(block.Value is AttackResInfo attackResInfo) || !HNxHuj1V474(attackResInfo.OffenseId) || !tVyHK6yDB6Q.Add(JsonSerializer.Serialize(attackResInfo)))
			{
				continue;
			}
			if (attackResInfo.SkillType != 5 && UPiHKrpy0kC.Add(JsonSerializer.Serialize(new { attackResInfo.OffenseId, attackResInfo.OffenseIndex, attackResInfo.SkillType, attackResInfo.SkillId, attackResInfo.DefenseId, attackResInfo.DefenseIndex })))
			{
				if (attackResInfo.SkillType == 2)
				{
					uint skillId = attackResInfo.SkillId;
					if (skillId >= 1 && skillId <= 6)
					{
						WscHuCURtv8(attackResInfo.OffenseId, attackResInfo.OffenseIndex, (byte)attackResInfo.SkillId);
					}
				}
				else if (!fl0HK5KMkgL.ContainsKey(new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex)))
				{
					gchHutKietV(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
				}
				if (!fl0HK5KMkgL.ContainsKey(new Pet(attackResInfo.DefenseId, attackResInfo.DefenseIndex)))
				{
					gchHutKietV(attackResInfo.DefenseId, attackResInfo.DefenseIndex);
				}
			}
			Pet pet = new Pet(attackResInfo.OffenseId, attackResInfo.OffenseIndex);
			byte skillType2 = attackResInfo.SkillType;
			bool flag = ((skillType2 == 1 || skillType2 == 5) ? true : false);
			int num3 = ((flag && attackResInfo.SkillId != 0 && nLPHuRVDN5l(attackResInfo)) ? (Q2jHuNoW0LB(attackResInfo, wiOHK8oxQrd) ? 1 : 0) : 0);
			bool flag3 = (byte)num3 != 0;
			if (flag3)
			{
				z48Hu9qDhxN(attackResInfo, wiOHK8oxQrd);
				if (!nmbHuwd2KyU(attackResInfo) && attackResInfo.SkillType == 1 && attackResInfo.SkillId == 3971 && !iC9HKGr2QJT.Contains(attackResInfo.OffenseId) && MhOHuUPnEbj(pet))
				{
					oTFHKMeZRUK.Add(pet);
				}
			}
			int num4;
			if (!nmbHuwd2KyU(attackResInfo) && ltyHKPK6W7K.TryGetValue(attackResInfo.OffenseId, out var value2))
			{
				num4 = ((guSHuQloDmc(value2) == guSHuQloDmc(attackResInfo)) ? 1 : 0);
				if (num4 != 0)
				{
					skillType2 = attackResInfo.SkillType;
					if (skillType2 >= 2 && skillType2 <= 4)
					{
						iC9HKGr2QJT.Add(attackResInfo.OffenseId);
						oTFHKMeZRUK.Remove(pet);
					}
				}
			}
			else
			{
				num4 = 0;
			}
			if (num4 != 0 && attackResInfo.SkillType == 1 && attackResInfo.SkillId != 0 && nLPHuRVDN5l(attackResInfo) && !flag3 && iC9HKGr2QJT.Add(attackResInfo.OffenseId))
			{
				oTFHKMeZRUK.Remove(pet);
				TScHu2hdNcw(attackResInfo, wiOHK8oxQrd);
				if (attackResInfo.SkillId == 3971 && JXFHKDTACAI == 0)
				{
					SfNHKxx4oHc[pet] = (wiOHK8oxQrd, wiOHK8oxQrd + 2);
				}
				if (MhOHuUPnEbj(pet) && rYwHKuo09le.TryGetValue(pet, out var value3))
				{
					wHPHusfXbX7(value3, pet, attackResInfo, trace);
				}
			}
			if (attackResInfo.Weather != 0)
			{
				JXFHKDTACAI = attackResInfo.Weather;
			}
		}
		MqtHKggIbgg();
	}

	private bool jbAHupcDms4(Pet P_0, out uint? P_1)
	{
		P_1 = null;
		if (!ltyHKPK6W7K.TryGetValue(P_0.gg9uMKYU8bm(), out var value))
		{
			return false;
		}
		if (value.SkillType == 1 && value.OffenseIndex == P_0.KR6uM6Eg5cx())
		{
			if (!nLPHuRVDN5l(value) || value.SkillId == 0)
			{
				return false;
			}
			P_1 = value.SkillId;
			return true;
		}
		P_1 = 0u;
		return true;
	}

	private void wHPHusfXbX7(PhotographyRoundState P_0, Pet P_1, AttackResInfo P_2, Action<string>? trace)
	{
		uint skillId = P_2.SkillId;
		bool flag = skillId - 3970 <= 1;
		bool flag2 = flag;
		bool flag3;
		if (!flag2)
		{
			CombatSkill combatSkill = i5QHKLJm47P?.Skill(P_2.SkillId);
			if (combatSkill != null)
			{
				int damageType = combatSkill.DamageType;
				if ((uint)(damageType - 1) <= 1u && combatSkill.PowerValue > 0)
				{
					flag3 = true;
					goto IL_008b;
				}
			}
			flag3 = false;
			goto IL_008b;
		}
		goto IL_0090;
		IL_008b:
		flag2 = flag3;
		goto IL_0090;
		IL_0090:
		bool flag4 = flag2;
		skillId = P_2.SkillId;
		int num;
		if (skillId - 3968 > 1)
		{
			CombatCatalog combatCatalog = i5QHKLJm47P;
			num = ((combatCatalog != null && combatCatalog.Skill(P_2.SkillId)?.DamageType == 3) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool flag5 = (byte)num != 0;
		if (flag4 || flag5 || i5QHKLJm47P?.Skill(P_2.SkillId) != null)
		{
			if (P_2.SkillId == 3970 && !P_2.IsMiss && P_0.hsbuMw9oGnh.All((PhotographyCandidate p) => p.LQauMZejZ7P >= 4))
			{
				V0vHKb6J0UL(P_1, P_2);
			}
			if (flag4)
			{
				P_0.hsbuMw9oGnh = reTHufp49a7(P_0.hsbuMw9oGnh);
			}
			if (flag5)
			{
				bool flag6 = P_0.OiNuMtQlnY9 > 0;
				if (P_0.OiNuMtQlnY9 > 0)
				{
					P_0.OiNuMtQlnY9--;
				}
				Pet p_ = new Pet((P_1.gg9uMKYU8bm() == I44HKET4XTE.MyUin) ? I44HKET4XTE.RivalUin : I44HKET4XTE.MyUin, pqaHKKPpqYU.GetValueOrDefault((P_1.gg9uMKYU8bm() == I44HKET4XTE.MyUin) ? I44HKET4XTE.RivalUin : I44HKET4XTE.MyUin));
				if (!jbAHupcDms4(p_, out var P_3))
				{
					if (!flag6 || !P_0.hsbuMw9oGnh.All((PhotographyCandidate p) => p.cCduMUUrNT3))
					{
						YcAHKoRA3iw[P_1] = new Shot(p_, flag6);
					}
					else
					{
						P_0.hsbuMw9oGnh = NiZHuzbaxJ3(P_0.hsbuMw9oGnh.Select((PhotographyCandidate p) => HyVHuTpmURp(p, 2)));
					}
				}
				else
				{
					P_0.hsbuMw9oGnh = XfSHu1XyL24(P_0.hsbuMw9oGnh, P_3, flag6);
				}
			}
			if (P_2.SkillId == 3971 && JXFHKDTACAI == 0)
			{
				P_0.qOquMCBorxt = wiOHK8oxQrd;
				P_0.GM0uMhjYePt = ((!P_2.IsMiss) ? (wiOHK8oxQrd + 2) : 0u);
				P_0.nLquMXrZBhv = wiOHK8oxQrd + 2;
			}
			trace?.Invoke($"photography round={wiOHK8oxQrd} index={P_1.KR6uM6Eg5cx()} skill={P_2.SkillId} paper={P_0.OiNuMtQlnY9} candidates={P_0.hsbuMw9oGnh.Count}");
		}
		else
		{
			P_0.OiNuMtQlnY9 = -1;
			P_0.hsbuMw9oGnh = NiZHuzbaxJ3(P_0.hsbuMw9oGnh.Concat(reTHufp49a7(P_0.hsbuMw9oGnh)).Concat(XfSHu1XyL24(P_0.hsbuMw9oGnh, null, P_2: false)));
			trace?.Invoke($"photography unknown-skill round={wiOHK8oxQrd} index={P_1.KR6uM6Eg5cx()} skill={P_2.SkillId}");
		}
	}

	private static PhotographyCandidate HyVHuTpmURp(PhotographyCandidate P_0, int P_1)
	{
		PhotographyCandidate photographyCandidate = P_0.MuAuMlnZ48U();
		photographyCandidate.LQauMZejZ7P = Math.Min(6, photographyCandidate.LQauMZejZ7P + P_1);
		return photographyCandidate;
	}

	private static PhotographyCandidate lfMHuAQwX3S(PhotographyCandidate P_0, uint? P_1)
	{
		PhotographyCandidate photographyCandidate = P_0.MuAuMlnZ48U();
		if (P_1.HasValue)
		{
			uint valueOrDefault = P_1.GetValueOrDefault();
			if (valueOrDefault != 0)
			{
				photographyCandidate.eASuMB7fU7g.Add(valueOrDefault);
				goto IL_0045;
			}
		}
		photographyCandidate.EY4uMj1CZBY++;
		goto IL_0045;
		IL_0045:
		if (photographyCandidate.KSauMIlrio1() >= 4)
		{
			photographyCandidate.cCduMUUrNT3 = true;
			photographyCandidate.LQauMZejZ7P = Math.Min(6, photographyCandidate.LQauMZejZ7P + 2);
		}
		return photographyCandidate;
	}

	private static List<PhotographyCandidate> XfSHu1XyL24(IEnumerable<PhotographyCandidate> P_0, uint? P_1, bool P_2)
	{
		List<PhotographyCandidate> list = new List<PhotographyCandidate>();
		foreach (PhotographyCandidate item in P_0)
		{
			if (!P_2)
			{
				list.Add(item.MuAuMlnZ48U());
			}
			if (item.cCduMUUrNT3)
			{
				list.Add(HyVHuTpmURp(item, 2));
				continue;
			}
			if (P_1 == 0)
			{
				list.Add(item.MuAuMlnZ48U());
				continue;
			}
			if (!P_1.HasValue)
			{
				list.Add(item.MuAuMlnZ48U());
				if (item.KSauMIlrio1() < 4)
				{
					list.Add(lfMHuAQwX3S(item, null));
				}
				if (item.KSauMIlrio1() > 0)
				{
					list.Add(HyVHuTpmURp(item, 1));
				}
				continue;
			}
			uint valueOrDefault = P_1.GetValueOrDefault();
			if (!item.eASuMB7fU7g.Contains(valueOrDefault))
			{
				list.Add(lfMHuAQwX3S(item, valueOrDefault));
				if (item.EY4uMj1CZBY > 0)
				{
					PhotographyCandidate photographyCandidate = HyVHuTpmURp(item, 1);
					photographyCandidate.EY4uMj1CZBY--;
					photographyCandidate.eASuMB7fU7g.Add(valueOrDefault);
					list.Add(photographyCandidate);
				}
			}
			else
			{
				list.Add(HyVHuTpmURp(item, 1));
			}
		}
		return NiZHuzbaxJ3(list);
	}

	private static List<PhotographyCandidate> reTHufp49a7(IEnumerable<PhotographyCandidate> P_0)
	{
		return NiZHuzbaxJ3(P_0.Select(delegate(PhotographyCandidate p)
		{
			PhotographyCandidate photographyCandidate = p.MuAuMlnZ48U();
			if (photographyCandidate.cCduMUUrNT3 && photographyCandidate.LQauMZejZ7P > 0)
			{
				photographyCandidate.LQauMZejZ7P--;
			}
			return photographyCandidate;
		}));
	}

	private static List<PhotographyCandidate> NiZHuzbaxJ3(IEnumerable<PhotographyCandidate> P_0)
	{
		CallbackScope58_0 CS_0024_003C_003E8__locals4 = new CallbackScope58_0();
		List<PhotographyCandidate> list = (from g in P_0.GroupBy<PhotographyCandidate, string>((PhotographyCandidate p) => p.IWIuMqXpuNF(), StringComparer.Ordinal)
			select g.First()).ToList();
		if (list.Count <= 128)
		{
			return list;
		}
		CS_0024_003C_003E8__locals4.THIuxDIrlf5 = new HashSet<uint>(list[0].eASuMB7fU7g);
		foreach (PhotographyCandidate item in list.Skip(1))
		{
			CS_0024_003C_003E8__locals4.THIuxDIrlf5.IntersectWith(item.eASuMB7fU7g);
		}
		return (from g in list.Select((PhotographyCandidate p) => new PhotographyCandidate(CS_0024_003C_003E8__locals4.THIuxDIrlf5, p.KSauMIlrio1() - CS_0024_003C_003E8__locals4.THIuxDIrlf5.Count, p.LQauMZejZ7P, p.cCduMUUrNT3)).GroupBy<PhotographyCandidate, string>((PhotographyCandidate p) => p.IWIuMqXpuNF(), StringComparer.Ordinal)
			select g.First()).ToList();
	}

	private void V0vHKb6J0UL(Pet P_0, AttackResInfo P_1)
	{
		Debuff value = null;
		uint num = ((P_0.gg9uMKYU8bm() != I44HKET4XTE.MyUin) ? I44HKET4XTE.MyUin : I44HKET4XTE.RivalUin);
		uint num2 = num;
		int num3 = ((!HNxHuj1V474(num2)) ? 1 : ((P_1.DefenseId != num2) ? 1 : 0));
		bool flag = (byte)num3 != 0;
		if (!flag)
		{
			byte defenseIndex = P_1.DefenseIndex;
			bool flag2 = ((defenseIndex < 1 || defenseIndex > 6) ? true : false);
			flag = flag2;
		}
		if (flag)
		{
			return;
		}
		Pet pet = new Pet(P_1.DefenseId, P_1.DefenseIndex);
		if (lu0HKOhky6F > wiOHK8oxQrd)
		{
			return;
		}
		SpiritState spiritState = Kc5HuZP132v(pet);
		if (spiritState != null && spiritState.Id != 0)
		{
			string text = $"photography/healing/{P_0.gg9uMKYU8bm()}/{P_0.KR6uM6Eg5cx()}";
			if (fCFHKcngGXZ.TryGetValue(text, out value) && value.Target != pet)
			{
				Kc5HuZP132v(value.Target)?.TalentDisplayMarks.Remove(value.h5XuS61jach());
			}
			string text2 = "抓拍：回复效果降低40%\n剩余1回合（至本回合结束）\n来源：拍照大师·姝绒（按公开动作推断）";
			if (ASeHumbVNIo(P_0))
			{
				text2 += "\n对方血脉未公开，仅按拍照大师候选推断。";
			}
			spiritState.TalentDisplayMarks[text] = new TalentDisplayMark("healing_down", text2, "1", HoverOnly: false);
			fCFHKcngGXZ[text] = new Debuff(pet, wiOHK8oxQrd + 1, text);
		}
	}

	private static string dbJHKySfrRb(IEnumerable<int> P_0)
	{
		int num = P_0.Min();
		int num2 = P_0.Max();
		if (num != num2)
		{
			return $"{num}～{num2}";
		}
		return num.ToString();
	}

	private bool MqtHKggIbgg()
	{
		bool flag = false;
		using Dictionary<Pet, PhotographyRoundState>.Enumerator enumerator = rYwHKuo09le.GetEnumerator();
		TalentDisplayMark value = null;
		while (enumerator.MoveNext())
		{
			KeyValuePair<Pet, PhotographyRoundState> current = enumerator.Current;
			CallbackScope61_0 CS_0024_003C_003E8__locals5 = new CallbackScope61_0();
			Pet key = current.Key;
			PhotographyRoundState value2 = current.Value;
			SpiritState spiritState = Kc5HuZP132v(key);
			if (spiritState == null)
			{
				continue;
			}
			if (MhOHuUPnEbj(key))
			{
				StringBuilder stringBuilder = new StringBuilder("拍照大师·相机\n");
				if (ASeHumbVNIo(key))
				{
					stringBuilder.Append("对方血脉未公开，以下按拍照大师候选推断。\n");
				}
				stringBuilder.Append("相纸：").Append((value2.OiNuMtQlnY9 < 0) ? "待确认" : value2.OiNuMtQlnY9.ToString()).Append("/10（登场重置）\n");
				bool flag2 = YcAHKoRA3iw.ContainsKey(key);
				stringBuilder.Append("完美照片：").Append(flag2 ? "待确认" : dbJHKySfrRb(value2.hsbuMw9oGnh.Select((PhotographyCandidate p) => p.KSauMIlrio1()))).Append("/4\n");
				stringBuilder.Append("残影照片：").Append((flag2 || oTFHKMeZRUK.Contains(key)) ? "待确认" : dbJHKySfrRb(value2.hsbuMw9oGnh.Select((PhotographyCandidate p) => p.LQauMZejZ7P))).Append("/6\n");
				stringBuilder.Append("满幅：").Append(flag2 ? "待确认" : (value2.hsbuMw9oGnh.All((PhotographyCandidate p) => p.cCduMUUrNT3) ? "已进入" : (value2.hsbuMw9oGnh.Any((PhotographyCandidate p) => p.cCduMUUrNT3) ? "待确认" : "未进入")));
				CS_0024_003C_003E8__locals5.xtXuxdDQors = new HashSet<uint>(value2.hsbuMw9oGnh[0].eASuMB7fU7g);
				foreach (PhotographyCandidate item in value2.hsbuMw9oGnh.Skip(1))
				{
					CS_0024_003C_003E8__locals5.xtXuxdDQors.IntersectWith(item.eASuMB7fU7g);
				}
				if (CS_0024_003C_003E8__locals5.xtXuxdDQors.Count > 0)
				{
					stringBuilder.Append("\n已确认完美照片：").AppendJoin("、", from P_0 in CS_0024_003C_003E8__locals5.xtXuxdDQors.Order()
						select i5QHKLJm47P?.Skill(P_0)?.Name ?? ("#" + P_0));
				}
				if (value2.hsbuMw9oGnh.Any((PhotographyCandidate p) => p.EY4uMj1CZBY > 0) || value2.hsbuMw9oGnh.Any((PhotographyCandidate p) => !p.eASuMB7fU7g.SetEquals(CS_0024_003C_003E8__locals5.xtXuxdDQors)))
				{
					stringBuilder.Append("\n部分照片的技能记录未公开。");
				}
				uint num = Math.Max(wiOHK8oxQrd, lu0HKOhky6F);
				int num2 = ((lu0HKOhky6F > wiOHK8oxQrd) ? 1 : 0);
				int num3 = Math.Max(0, (int)(value2.nLquMXrZBhv - num) + num2);
				int num4 = Math.Max(0, (int)(value2.GM0uMhjYePt - num) + num2);
				if (num3 > 0)
				{
					stringBuilder.Append("\n茄子额外回合：").Append((num4 == num3) ? num3.ToString() : $"{num4}～{num3}");
				}
				if (value2.hsbuMw9oGnh.All((PhotographyCandidate p) => p.cCduMUUrNT3 && p.LQauMZejZ7P > 0))
				{
					stringBuilder.Append("\n下次主动威力技能：消耗1残影，威力+100并回复其他技能1PP。");
				}
				string text = (ASeHumbVNIo(key) ? "携带时·" : "") + "相纸" + ((value2.OiNuMtQlnY9 < 0) ? "未记录" : value2.OiNuMtQlnY9.ToString()) + "/10·完美" + PetSlotListFormatter.tXVgCTWAK91(value2.hsbuMw9oGnh.Select((PhotographyCandidate p) => p.KSauMIlrio1()), 4) + (flag2 ? "（结算前）" : "") + "·残影" + PetSlotListFormatter.tXVgCTWAK91(value2.hsbuMw9oGnh.Select((PhotographyCandidate p) => p.LQauMZejZ7P), 6) + ((flag2 || oTFHKMeZRUK.Contains(key)) ? "（结算前）" : "") + ((num3 > 0) ? ("·茄子额外" + PetSlotListFormatter.TmTgCsfTxWl(num4, num3) + "回合") : "");
				if (!flag2 && value2.hsbuMw9oGnh.All((PhotographyCandidate p) => p.cCduMUUrNT3))
				{
					text += "·满幅";
				}
				TalentDisplayMark talentDisplayMark = new TalentDisplayMark("photography", stringBuilder.ToString(), null, HoverOnly: true, text);
				if (!spiritState.TalentDisplayMarks.TryGetValue("photography/self", out value) || value != talentDisplayMark)
				{
					spiritState.TalentDisplayMarks["photography/self"] = talentDisplayMark;
					flag = true;
				}
			}
			else
			{
				flag |= spiritState.TalentDisplayMarks.Remove("photography/self");
			}
		}
		return flag;
	}

	internal (int, int, int, int, int, bool, bool)? GKVHKHYs3IC(uint P_0, byte P_1)
	{
		Pet key = new Pet(P_0, P_1);
		if (!rYwHKuo09le.TryGetValue(key, out var value))
		{
			return null;
		}
		return (value.OiNuMtQlnY9, value.hsbuMw9oGnh.Min((PhotographyCandidate p) => p.KSauMIlrio1()), value.hsbuMw9oGnh.Max((PhotographyCandidate p) => p.KSauMIlrio1()), value.hsbuMw9oGnh.Min((PhotographyCandidate p) => p.LQauMZejZ7P), value.hsbuMw9oGnh.Max((PhotographyCandidate p) => p.LQauMZejZ7P), value.hsbuMw9oGnh.All((PhotographyCandidate p) => p.cCduMUUrNT3), YcAHKoRA3iw.ContainsKey(key));
	}

	[CompilerGenerated]
	private string x5gHK0GnZAI(uint P_0)
	{
		return i5QHKLJm47P?.Skill(P_0)?.Name ?? ("#" + P_0);
	}

	static PhotographyMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
