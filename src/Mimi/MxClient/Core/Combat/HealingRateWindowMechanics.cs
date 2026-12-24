using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public sealed class HealingRateWindowMechanics
{
	private struct Pet(uint P_0, byte P_1) : IEquatable<Pet>
	{
		[CompilerGenerated]
		private uint W4AE9YkhImX = P_0;

		[CompilerGenerated]
		private byte Kk7E948dO8o = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint o6HE9LREmJH()
		{
			return W4AE9YkhImX;
		}

		[SpecialName]
		[CompilerGenerated]
		public void uNgE98MsFTT(uint P_0)
		{
			W4AE9YkhImX = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public byte Q3LE9DL7qqc()
		{
			return Kk7E948dO8o;
		}

		[SpecialName]
		[CompilerGenerated]
		public void AxnE9JlnMpG(byte P_0)
		{
			Kk7E948dO8o = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Pet");
			stringBuilder.Append(" { ");
			if (qKDE9rY7yr2(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool qKDE9rY7yr2(StringBuilder P_0)
		{
			P_0.Append("Uin = ");
			P_0.Append(o6HE9LREmJH().ToString());
			P_0.Append(", Index = ");
			P_0.Append(Q3LE9DL7qqc().ToString());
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
			return EqualityComparer<uint>.Default.GetHashCode(W4AE9YkhImX) * -1521134295 + EqualityComparer<byte>.Default.GetHashCode(Kk7E948dO8o);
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
			if (EqualityComparer<uint>.Default.Equals(W4AE9YkhImX, P_0.W4AE9YkhImX))
			{
				return EqualityComparer<byte>.Default.Equals(Kk7E948dO8o, P_0.Kk7E948dO8o);
			}
			return false;
		}

		[CompilerGenerated]
		public void iGoE95jydaJ(out uint P_0, out byte P_1)
		{
			P_0 = o6HE9LREmJH();
			P_1 = Q3LE9DL7qqc();
		}

		static Pet()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private struct Reduction(uint P_0, int P_1 = 0) : IEquatable<Reduction>
	{
		[CompilerGenerated]
		private uint Bs9E9I6Q9XP = P_0;

		[CompilerGenerated]
		private int XXhE9WGhFp0 = P_1;

		[SpecialName]
		[CompilerGenerated]
		public uint N2bE97Vd5NO()
		{
			return Bs9E9I6Q9XP;
		}

		[SpecialName]
		[CompilerGenerated]
		public void cNaE9nfj1WS(uint P_0)
		{
			Bs9E9I6Q9XP = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public int GeeE93aYBcQ()
		{
			return XXhE9WGhFp0;
		}

		[SpecialName]
		[CompilerGenerated]
		public void UmPE9V7QnUP(int P_0)
		{
			XXhE9WGhFp0 = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Reduction");
			stringBuilder.Append(" { ");
			if (W0PE9iwKjUO(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool W0PE9iwKjUO(StringBuilder P_0)
		{
			P_0.Append("End = ");
			P_0.Append(N2bE97Vd5NO().ToString());
			P_0.Append(", Percent = ");
			P_0.Append(GeeE93aYBcQ().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Reduction P_0, Reduction P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Reduction P_0, Reduction P_1)
		{
			return P_0.Equals(P_1);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<uint>.Default.GetHashCode(Bs9E9I6Q9XP) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(XXhE9WGhFp0);
		}

		[CompilerGenerated]
		public override bool Equals(object P_0)
		{
			if (P_0 is Reduction)
			{
				return Equals((Reduction)P_0);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(Reduction P_0)
		{
			if (EqualityComparer<uint>.Default.Equals(Bs9E9I6Q9XP, P_0.Bs9E9I6Q9XP))
			{
				return EqualityComparer<int>.Default.Equals(XXhE9WGhFp0, P_0.XXhE9WGhFp0);
			}
			return false;
		}

		[CompilerGenerated]
		public void r1LE9F19C0v(out uint P_0, out int P_1)
		{
			P_0 = N2bE97Vd5NO();
			P_1 = GeeE93aYBcQ();
		}

		static Reduction()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	private sealed class Preview : IEquatable<Preview>
	{
		[CompilerGenerated]
		private uint OG9E9pBIbVa;

		[CompilerGenerated]
		private uint zWOE9sAXcmf;

		[CompilerGenerated]
		private bool rTAE9TIP6no;

		[CompilerGenerated]
		private bool WfdE9AHvhbG;

		[CompilerGenerated]
		private Type GreE9UNopgy
		{
			[CompilerGenerated]
			get
			{
				return typeof(Preview);
			}
		}

		public Preview(uint P_0, uint P_1, bool P_2, bool P_3)
		{
			OG9E9pBIbVa = P_0;
			zWOE9sAXcmf = P_1;
			rTAE9TIP6no = P_2;
			WfdE9AHvhbG = P_3;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint VxPE9mgHqHY()
		{
			return OG9E9pBIbVa;
		}

		[SpecialName]
		[CompilerGenerated]
		public void lZfE9t9CSGv(uint P_0)
		{
			OG9E9pBIbVa = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public uint s0BE9CTNhSv()
		{
			return zWOE9sAXcmf;
		}

		[SpecialName]
		[CompilerGenerated]
		public void AYFE9hIbJ9f(uint P_0)
		{
			zWOE9sAXcmf = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool oXEE9RqOIRY()
		{
			return rTAE9TIP6no;
		}

		[SpecialName]
		[CompilerGenerated]
		public void YQUE9Q6468O(bool P_0)
		{
			rTAE9TIP6no = P_0;
		}

		[SpecialName]
		[CompilerGenerated]
		public bool z0DE92fq4R8()
		{
			return WfdE9AHvhbG;
		}

		[SpecialName]
		[CompilerGenerated]
		public void VB4E99VUAS8(bool P_0)
		{
			WfdE9AHvhbG = P_0;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("Preview");
			stringBuilder.Append(" { ");
			if (BcBE9vHK7se(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool BcBE9vHK7se(StringBuilder P_0)
		{
			RuntimeHelpers.EnsureSufficientExecutionStack();
			P_0.Append("Applied = ");
			P_0.Append(VxPE9mgHqHY().ToString());
			P_0.Append(", Remaining = ");
			P_0.Append(s0BE9CTNhSv().ToString());
			P_0.Append(", Hidden = ");
			P_0.Append(oXEE9RqOIRY().ToString());
			P_0.Append(", Exclusive = ");
			P_0.Append(z0DE92fq4R8().ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(Preview? P_0, Preview? P_1)
		{
			return !(P_0 == P_1);
		}

		[CompilerGenerated]
		public static bool operator ==(Preview? P_0, Preview? P_1)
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
			return (((EqualityComparer<Type>.Default.GetHashCode(GreE9UNopgy) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(OG9E9pBIbVa)) * -1521134295 + EqualityComparer<uint>.Default.GetHashCode(zWOE9sAXcmf)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(rTAE9TIP6no)) * -1521134295 + EqualityComparer<bool>.Default.GetHashCode(WfdE9AHvhbG);
		}

		[CompilerGenerated]
		public override bool Equals(object? P_0)
		{
			return Equals(P_0 as Preview);
		}

		[CompilerGenerated]
		public bool Equals(Preview? P_0)
		{
			if ((object)this != P_0)
			{
				if ((object)P_0 != null && GreE9UNopgy == P_0.GreE9UNopgy && EqualityComparer<uint>.Default.Equals(OG9E9pBIbVa, P_0.OG9E9pBIbVa) && EqualityComparer<uint>.Default.Equals(zWOE9sAXcmf, P_0.zWOE9sAXcmf) && EqualityComparer<bool>.Default.Equals(rTAE9TIP6no, P_0.rTAE9TIP6no))
				{
					return EqualityComparer<bool>.Default.Equals(WfdE9AHvhbG, P_0.WfdE9AHvhbG);
				}
				return false;
			}
			return true;
		}

		[CompilerGenerated]
		public Preview fo8E9B4of9j()
		{
			return new Preview(this);
		}

		[CompilerGenerated]
		private Preview(Preview P_0)
		{
			OG9E9pBIbVa = P_0.OG9E9pBIbVa;
			zWOE9sAXcmf = P_0.zWOE9sAXcmf;
			rTAE9TIP6no = P_0.rTAE9TIP6no;
			WfdE9AHvhbG = P_0.WfdE9AHvhbG;
		}

		[CompilerGenerated]
		public void jspE9jyJE8O(out uint P_0, out uint P_1, out bool P_2, out bool P_3)
		{
			P_0 = VxPE9mgHqHY();
			P_1 = s0BE9CTNhSv();
			P_2 = oXEE9RqOIRY();
			P_3 = z0DE92fq4R8();
		}

		static Preview()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope22_0
	{
		public Pet dmSEk64c4wg;

		static CallbackScope22_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope28_0
	{
		public Pet i2REkcTeZxX;

		public bool gn8EkruUE9u;

		public Pet IOaEk5ELl0Y;

		public HealingRateWindowMechanics TGdEkLluqZc;

		static CallbackScope28_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope29_0
	{
		public Pet MWEEkDaKDUA;

		static CallbackScope29_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope31_0
	{
		public HealingRateWindowMechanics VbQEkeOHWCy;

		public uint SdTEkimnFLW;

		static CallbackScope31_0()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private sealed class CallbackScope31_1
	{
		public Pet y30EkVSf3Yj;

		static CallbackScope31_1()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	[CompilerGenerated]
	private CombatModel GmwgfZnygxv;

	public const string Key = "healing_rate_window";

	public const string StorageKey = "healing-rate/window";

	private readonly Dictionary<(Pet, Pet, uint), Reduction> TOFgfUeS0Yl;

	private readonly Dictionary<Pet, uint> eFIgfmXMXgb;

	private readonly Dictionary<(Pet, Pet), Preview> U6ygftbotSC;

	private readonly Dictionary<Pet, byte?> QivgfwEO1eU;

	private readonly Dictionary<uint, byte> sEogfCwOUAW;

	private readonly Dictionary<Pet, uint> qhtgfhxAb9b;

	private readonly HashSet<string> ntMgfXR4m58;

	private readonly HashSet<Pet> OFIgfRytqfh;

	private uint JPQgfQggd3M;

	private uint LsegfN421M6;

	private uint VbBgf2ah4s3;

	private uint x8Egf9JPZ7b;

	public HealingRateWindowMechanics(CombatModel model)
	{
		GmwgfZnygxv = model;
		TOFgfUeS0Yl = new Dictionary<(Pet, Pet, uint), Reduction>();
		eFIgfmXMXgb = new Dictionary<Pet, uint>();
		U6ygftbotSC = new Dictionary<(Pet, Pet), Preview>();
		QivgfwEO1eU = new Dictionary<Pet, byte?>();
		sEogfCwOUAW = new Dictionary<uint, byte>();
		qhtgfhxAb9b = new Dictionary<Pet, uint>();
		ntMgfXR4m58 = new HashSet<string>(StringComparer.Ordinal);
		OFIgfRytqfh = new HashSet<Pet>();
	}

	private bool YqUgfVk85AZ(uint P_0)
	{
		if (P_0 != 0)
		{
			if (P_0 != GmwgfZnygxv.MyUin)
			{
				return P_0 == GmwgfZnygxv.RivalUin;
			}
			return true;
		}
		return false;
	}

	private SpiritState? qtZgflfsjHx(Pet P_0)
	{
		if (YqUgfVk85AZ(P_0.o6HE9LREmJH()))
		{
			return BattleState.Find((P_0.o6HE9LREmJH() == GmwgfZnygxv.MyUin) ? GmwgfZnygxv.MySpirits : GmwgfZnygxv.RivalSpirits, P_0.Q3LE9DL7qqc());
		}
		return null;
	}

	private bool odEgfIViRpT(Pet P_0)
	{
		if (qhtgfhxAb9b.TryGetValue(P_0, out var value) && value >= JPQgfQggd3M)
		{
			return sEogfCwOUAW.GetValueOrDefault(P_0.o6HE9LREmJH()) != P_0.Q3LE9DL7qqc();
		}
		return false;
	}

	private void hVYgfWgBaEU(uint P_0, byte P_1)
	{
		SpiritState spiritState = qtZgflfsjHx(new Pet(P_0, P_1));
		if (spiritState == null || spiritState.Id == 0)
		{
			return;
		}
		byte valueOrDefault = sEogfCwOUAW.GetValueOrDefault(P_0);
		if (valueOrDefault == P_1)
		{
			return;
		}
		if (valueOrDefault > 0)
		{
			CallbackScope22_0 CS_0024_003C_003E8__locals7 = new CallbackScope22_0();
			CS_0024_003C_003E8__locals7.dmSEk64c4wg = new Pet(P_0, valueOrDefault);
			eFIgfmXMXgb.Remove(CS_0024_003C_003E8__locals7.dmSEk64c4wg);
			(Pet, Pet)[] array = U6ygftbotSC.Keys.Where<(Pet, Pet)>(((Pet Source, Pet Target) k) => k.Source == CS_0024_003C_003E8__locals7.dmSEk64c4wg || k.Target == CS_0024_003C_003E8__locals7.dmSEk64c4wg).ToArray();
			foreach ((Pet, Pet) key in array)
			{
				U6ygftbotSC.Remove(key);
			}
			(Pet, Pet, uint)[] array2 = TOFgfUeS0Yl.Keys.Where<(Pet, Pet, uint)>(delegate((Pet Source, Pet Target, uint Skill) k)
			{
				bool flag = k.Target == CS_0024_003C_003E8__locals7.dmSEk64c4wg;
				if (!flag)
				{
					uint item = k.Skill;
					flag = (item == 2711 || item == 2855) && k.Source == CS_0024_003C_003E8__locals7.dmSEk64c4wg;
				}
				return flag;
			}).ToArray();
			(Pet, Pet, uint)[] array3 = array2;
			foreach ((Pet, Pet, uint) key2 in array3)
			{
				TOFgfUeS0Yl.Remove(key2);
			}
			qhtgfhxAb9b[CS_0024_003C_003E8__locals7.dmSEk64c4wg] = Math.Max(JPQgfQggd3M, GmwgfZnygxv.Round) + 1;
		}
		sEogfCwOUAW[P_0] = P_1;
		qhtgfhxAb9b.Remove(new Pet(P_0, P_1));
	}

	public void Reset()
	{
		TOFgfUeS0Yl.Clear();
		eFIgfmXMXgb.Clear();
		U6ygftbotSC.Clear();
		QivgfwEO1eU.Clear();
		sEogfCwOUAW.Clear();
		qhtgfhxAb9b.Clear();
		ntMgfXR4m58.Clear();
		OFIgfRytqfh.Clear();
		JPQgfQggd3M = (LsegfN421M6 = (VbBgf2ah4s3 = (x8Egf9JPZ7b = 0u)));
		foreach (SpiritState item in GmwgfZnygxv.MySpirits.Concat(GmwgfZnygxv.RivalSpirits))
		{
			string[] array = item.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("healing-rate/", StringComparison.Ordinal)).ToArray();
			string[] array2 = array;
			foreach (string key in array2)
			{
				item.TalentDisplayMarks.Remove(key);
			}
		}
	}

	public void Begin()
	{
		sEogfCwOUAW[GmwgfZnygxv.MyUin] = (byte)GmwgfZnygxv.MyActiveIndex;
		sEogfCwOUAW[GmwgfZnygxv.RivalUin] = (byte)GmwgfZnygxv.RivalActiveIndex;
		VbBgf2ah4s3 = ((GmwgfZnygxv.State.WeatherId == 8) ? GmwgfZnygxv.State.WeatherEndRound : 0u);
		(uint, List<SpiritState>)[] array = new(uint, List<SpiritState>)[2]
		{
			(GmwgfZnygxv.MyUin, GmwgfZnygxv.MySpirits),
			(GmwgfZnygxv.RivalUin, GmwgfZnygxv.RivalSpirits)
		};
		for (int i = 0; i < array.Length; i++)
		{
			(uint, List<SpiritState>) tuple = array[i];
			var (p_, _) = tuple;
			foreach (SpiritState item in tuple.Item2)
			{
				QivgfwEO1eU[new Pet(p_, (byte)item.Index)] = item.HealingRate;
			}
		}
		VP5gfBsqrUc();
	}

	public void OnReplace(ReplaceSpirit change)
	{
		hVYgfWgBaEU(change.Id, change.NewIndex);
		VP5gfBsqrUc();
	}

	public bool BeginDecision(uint round)
	{
		LsegfN421M6 = Math.Max(LsegfN421M6, round);
		return VP5gfBsqrUc();
	}

	private static bool LVxgfqpWBy3(AttackResInfo P_0)
	{
		return P_0.AttackAffects.Any((AttackAffect f) => f.HpVar.HitTimes > 0 || (!f.IsPp && f.HpVar.HpV != 0) || f.HasAllHp || f.BuffVars.Count > 0 || f.ImmunityVars.Count > 0 || f.ProVars != new SpiritProps(0, 0, 0, 0, 0, 0, 0, 0));
	}

	public void ObserveRound(FightResult frame, Func<AttackResInfo, int, bool>? implicitUse = null, Func<AttackResInfo, (int Percent, uint Start)?>? flameReductionAt = null)
	{
		if (frame.Round < JPQgfQggd3M || frame.Round < GmwgfZnygxv.Round)
		{
			return;
		}
		if (sEogfCwOUAW.Count == 0)
		{
			Begin();
		}
		if (frame.Round > JPQgfQggd3M)
		{
			JPQgfQggd3M = frame.Round;
			ntMgfXR4m58.Clear();
			OFIgfRytqfh.Clear();
			x8Egf9JPZ7b = 0u;
		}
		int num = 0;
		SpiritState spiritState = null;
		foreach (AttackResInfo item2 in frame.Blocks.Select((FightBlock b) => b.Value).OfType<AttackResInfo>())
		{
			CallbackScope28_0 CS_0024_003C_003E8__locals62 = new CallbackScope28_0();
			CS_0024_003C_003E8__locals62.TGdEkLluqZc = this;
			num++;
			if (!YqUgfVk85AZ(item2.OffenseId) || !ntMgfXR4m58.Add(JsonSerializer.Serialize(item2)))
			{
				continue;
			}
			CS_0024_003C_003E8__locals62.i2REkcTeZxX = new Pet(item2.OffenseId, item2.OffenseIndex);
			CS_0024_003C_003E8__locals62.IOaEk5ELl0Y = new Pet(item2.DefenseId, item2.DefenseIndex);
			if (item2.SkillType != 2 && odEgfIViRpT(CS_0024_003C_003E8__locals62.i2REkcTeZxX))
			{
				continue;
			}
			byte? valueOrDefault = QivgfwEO1eU.GetValueOrDefault(CS_0024_003C_003E8__locals62.IOaEk5ELl0Y);
			if (!CombatModel.t4ggvr3bS3v(item2))
			{
				KmbgfvNKMbp(CS_0024_003C_003E8__locals62.i2REkcTeZxX, item2.MyDetreat);
				KmbgfvNKMbp(CS_0024_003C_003E8__locals62.IOaEk5ELl0Y, item2.OtherDetreat);
			}
			byte skillType = item2.SkillType;
			bool flag = skillType >= 1 && skillType <= 4 && !CombatModel.t4ggvr3bS3v(item2) && !odEgfIViRpT(CS_0024_003C_003E8__locals62.i2REkcTeZxX);
			int num2;
			if (!flag)
			{
				if (item2.SkillType == 5)
				{
					if (item2.SkillId == 3496 && LVxgfqpWBy3(item2))
					{
						num2 = 1;
						goto IL_0a81;
					}
					if (item2.SkillId == 3351)
					{
						if (implicitUse == null)
						{
							num2 = 0;
						}
						else
						{
							num2 = (implicitUse(item2, num) ? 1 : 0);
							if (num2 != 0)
							{
								goto IL_0a81;
							}
						}
					}
					else
					{
						num2 = 0;
					}
				}
				else
				{
					num2 = 0;
				}
				goto IL_09ad;
			}
			num2 = 1;
			goto IL_0a81;
			IL_02ea:
			if (item2.SkillType != 5 && LVxgfqpWBy3(item2) && !odEgfIViRpT(CS_0024_003C_003E8__locals62.IOaEk5ELl0Y))
			{
				hVYgfWgBaEU(CS_0024_003C_003E8__locals62.IOaEk5ELl0Y.o6HE9LREmJH(), CS_0024_003C_003E8__locals62.IOaEk5ELl0Y.Q3LE9DL7qqc());
			}
			bool flag2 = flag && OFIgfRytqfh.Add(CS_0024_003C_003E8__locals62.i2REkcTeZxX);
			if (num2 != 0)
			{
				(Pet, Pet)[] array = U6ygftbotSC.Keys.Where<(Pet, Pet)>(((Pet Source, Pet Target) k) => CS_0024_003C_003E8__locals62.TGdEkLluqZc.U6ygftbotSC[k].VxPE9mgHqHY() < CS_0024_003C_003E8__locals62.TGdEkLluqZc.JPQgfQggd3M && (((k.Target == CS_0024_003C_003E8__locals62.i2REkcTeZxX) & CS_0024_003C_003E8__locals62.gn8EkruUE9u) || k.Source == CS_0024_003C_003E8__locals62.i2REkcTeZxX)).ToArray();
				(Pet, Pet)[] array2 = array;
				foreach ((Pet, Pet) key in array2)
				{
					Dictionary<(Pet, Pet), Preview> u6ygftbotSC = U6ygftbotSC;
					Preview preview = U6ygftbotSC[key].fo8E9B4of9j();
					preview.YQUE9Q6468O(P_0: true);
					u6ygftbotSC[key] = preview;
				}
			}
			(Pet, Pet, uint)[] array3 = TOFgfUeS0Yl.Keys.Where(((Pet, Pet, uint) P_0) => TOFgfUeS0Yl[P_0].N2bE97Vd5NO() <= JPQgfQggd3M).ToArray();
			bool flag5;
			bool flag3;
			for (int num4 = 0; num4 < array3.Length; num4++)
			{
				(Pet, Pet, uint) key2 = array3[num4];
				flag3 = key2.Item3 == 2855 && key2.Item1 == CS_0024_003C_003E8__locals62.i2REkcTeZxX && flag2;
				if (!flag3)
				{
					uint item = key2.Item3;
					bool flag4 = ((item == 2136 || item == 3814) ? true : false);
					flag5 = flag4;
					if (flag5)
					{
						bool flag6 = key2.Item1 == CS_0024_003C_003E8__locals62.i2REkcTeZxX && (key2.Item3 == 2136 || key2.Item2 == CS_0024_003C_003E8__locals62.IOaEk5ELl0Y) && item2.SkillId == key2.Item3 && item2.SkillType == 5;
						if (!flag6)
						{
							bool flag7 = flag2 || LVxgfqpWBy3(item2);
							if (flag7)
							{
								bool flag8 = key2.Item2 == CS_0024_003C_003E8__locals62.i2REkcTeZxX;
								if (flag8)
								{
									skillType = item2.MyDetreat;
									bool flag9 = ((skillType == 0 || skillType == 100) ? true : false);
									flag8 = flag9;
								}
								bool flag10 = flag8;
								if (!flag10)
								{
									bool flag11 = key2.Item2 == CS_0024_003C_003E8__locals62.IOaEk5ELl0Y;
									if (flag11)
									{
										skillType = item2.OtherDetreat;
										bool flag12 = ((skillType == 0 || skillType == 100) ? true : false);
										flag11 = flag12;
									}
									flag10 = flag11;
								}
								flag7 = flag10;
							}
							flag6 = flag7;
						}
						flag5 = flag6;
					}
					flag3 = flag5;
				}
				if (flag3 || (key2.Item3 == 2711 && key2.Item1 == CS_0024_003C_003E8__locals62.i2REkcTeZxX && key2.Item2 == CS_0024_003C_003E8__locals62.IOaEk5ELl0Y && item2.SkillId == key2.Item3 && item2.SkillType == 5 && (item2.OtherDetreat == 0 || item2.OtherDetreat > valueOrDefault)))
				{
					TOFgfUeS0Yl.Remove(key2);
				}
			}
			if (item2.SkillId == 2136 && flag2 && item2.SkillType == 1 && !item2.IsMiss && LVxgfqpWBy3(item2) && item2.OtherDetreat > 0 && !odEgfIViRpT(CS_0024_003C_003E8__locals62.i2REkcTeZxX) && !odEgfIViRpT(CS_0024_003C_003E8__locals62.IOaEk5ELl0Y) && CS_0024_003C_003E8__locals62.i2REkcTeZxX.o6HE9LREmJH() != CS_0024_003C_003E8__locals62.IOaEk5ELl0Y.o6HE9LREmJH())
			{
				SpiritState spiritState2 = qtZgflfsjHx(CS_0024_003C_003E8__locals62.IOaEk5ELl0Y);
				if (spiritState2 != null && spiritState2.Hp > 0)
				{
					(Pet, Pet, uint) key3 = (CS_0024_003C_003E8__locals62.i2REkcTeZxX, CS_0024_003C_003E8__locals62.IOaEk5ELl0Y, item2.SkillId);
					int num5 = ((valueOrDefault.HasValue && valueOrDefault.GetValueOrDefault() > 0) ? valueOrDefault.GetValueOrDefault() : 100);
					Reduction value;
					bool flag13 = item2.OtherDetreat == valueOrDefault && TOFgfUeS0Yl.TryGetValue(key3, out value) && value.N2bE97Vd5NO() >= JPQgfQggd3M;
					if (!item2.AttackAffects.Any((AttackAffect f) => f.Id == CS_0024_003C_003E8__locals62.IOaEk5ELl0Y.o6HE9LREmJH() && f.Index == CS_0024_003C_003E8__locals62.IOaEk5ELl0Y.Q3LE9DL7qqc() && f.BuffVars.Any((BuffInfo b) => (object)b != null && b.Id == 8 && b.BuffType == 1)) && (item2.OtherDetreat == num5 * 70 / 100 || flag13))
					{
						TOFgfUeS0Yl[key3] = new Reduction(JPQgfQggd3M + 2);
					}
				}
			}
			int num6;
			if (item2.SkillId == 3814 && flag2 && item2.SkillType == 1 && !item2.IsMiss && LVxgfqpWBy3(item2) && !odEgfIViRpT(CS_0024_003C_003E8__locals62.IOaEk5ELl0Y) && CS_0024_003C_003E8__locals62.i2REkcTeZxX.o6HE9LREmJH() != CS_0024_003C_003E8__locals62.IOaEk5ELl0Y.o6HE9LREmJH())
			{
				spiritState = qtZgflfsjHx(CS_0024_003C_003E8__locals62.IOaEk5ELl0Y);
				num6 = ((spiritState != null && spiritState.Hp > 0) ? 1 : 0);
			}
			else
			{
				num6 = 0;
			}
			flag3 = (byte)num6 != 0;
			if (!flag3)
			{
				goto IL_0b90;
			}
			if (valueOrDefault.HasValue)
			{
				skillType = valueOrDefault.GetValueOrDefault();
				if (skillType == 0 || skillType == 100)
				{
					flag5 = true;
					goto IL_0e24;
				}
			}
			flag5 = false;
			goto IL_0e24;
			IL_0aaf:
			if (item2.Weather != 0)
			{
				VbBgf2ah4s3 = ((item2.Weather == 8) ? (JPQgfQggd3M + item2.SkillBgFlag) : 0u);
			}
			continue;
			IL_09ad:
			CS_0024_003C_003E8__locals62.gn8EkruUE9u = x8Egf9JPZ7b == CS_0024_003C_003E8__locals62.i2REkcTeZxX.o6HE9LREmJH();
			if (item2.SkillType == 2)
			{
				uint skillId = item2.SkillId;
				if (skillId >= 1 && skillId <= 6)
				{
					hVYgfWgBaEU(item2.OffenseId, (byte)item2.SkillId);
					goto IL_02ea;
				}
			}
			if (item2.SkillType == 1 && LVxgfqpWBy3(item2) && !odEgfIViRpT(CS_0024_003C_003E8__locals62.i2REkcTeZxX))
			{
				hVYgfWgBaEU(CS_0024_003C_003E8__locals62.i2REkcTeZxX.o6HE9LREmJH(), CS_0024_003C_003E8__locals62.i2REkcTeZxX.Q3LE9DL7qqc());
			}
			goto IL_02ea;
			IL_0e24:
			int num7;
			if (!flag5 || item2.OtherDetreat != 75)
			{
				if (spiritState.Charmed && valueOrDefault.HasValue)
				{
					byte valueOrDefault2 = valueOrDefault.GetValueOrDefault();
					if (item2.OtherDetreat > 0)
					{
						num7 = ((Math.Abs(4 * item2.OtherDetreat - 3 * valueOrDefault2) <= 3 || (item2.OtherDetreat == valueOrDefault2 && TOFgfUeS0Yl.ContainsKey((CS_0024_003C_003E8__locals62.i2REkcTeZxX, CS_0024_003C_003E8__locals62.IOaEk5ELl0Y, 3814u)))) ? 1 : 0);
						goto IL_0ae8;
					}
				}
				num7 = 0;
			}
			else
			{
				num7 = 1;
			}
			goto IL_0ae8;
			IL_0a81:
			if (x8Egf9JPZ7b == 0)
			{
				x8Egf9JPZ7b = CS_0024_003C_003E8__locals62.i2REkcTeZxX.o6HE9LREmJH();
			}
			goto IL_09ad;
			IL_0ae8:
			flag3 = (byte)num7 != 0;
			goto IL_0b90;
			IL_0af6:
			Preview value2;
			bool p_ = flag3 || (U6ygftbotSC.TryGetValue((CS_0024_003C_003E8__locals62.i2REkcTeZxX, CS_0024_003C_003E8__locals62.IOaEk5ELl0Y), out value2) && value2.z0DE92fq4R8());
			U6ygftbotSC[(CS_0024_003C_003E8__locals62.i2REkcTeZxX, CS_0024_003C_003E8__locals62.IOaEk5ELl0Y)] = new Preview(JPQgfQggd3M, eFIgfmXMXgb[CS_0024_003C_003E8__locals62.i2REkcTeZxX] - JPQgfQggd3M, P_2: false, p_);
			goto IL_0aaf;
			IL_0b90:
			if (flag3)
			{
				TOFgfUeS0Yl[(CS_0024_003C_003E8__locals62.i2REkcTeZxX, CS_0024_003C_003E8__locals62.IOaEk5ELl0Y, 3814u)] = new Reduction(JPQgfQggd3M + 3);
			}
			if (item2.SkillId == 2711 && !odEgfIViRpT(CS_0024_003C_003E8__locals62.IOaEk5ELl0Y))
			{
				(int, uint)? tuple = flameReductionAt?.Invoke(item2);
				if (tuple.HasValue)
				{
					(int, uint) valueOrDefault3 = tuple.GetValueOrDefault();
					(Pet, Pet, uint) key4 = (CS_0024_003C_003E8__locals62.i2REkcTeZxX, CS_0024_003C_003E8__locals62.IOaEk5ELl0Y, 2711u);
					if (valueOrDefault3.Item1 == 0)
					{
						TOFgfUeS0Yl.Remove(key4);
					}
					else
					{
						TOFgfUeS0Yl[key4] = new Reduction(valueOrDefault3.Item2 + 3, valueOrDefault3.Item1);
					}
				}
			}
			if (flag2 && item2.SkillType == 1 && item2.SkillId == 2855 && !item2.IsMiss && (LVxgfqpWBy3(item2) || item2.OtherDetreat == 70))
			{
				eFIgfmXMXgb[CS_0024_003C_003E8__locals62.i2REkcTeZxX] = JPQgfQggd3M + 6;
			}
			if (((flag2 && item2.SkillType == 1 && eFIgfmXMXgb.GetValueOrDefault(CS_0024_003C_003E8__locals62.i2REkcTeZxX) > JPQgfQggd3M) & CS_0024_003C_003E8__locals62.gn8EkruUE9u) && !odEgfIViRpT(CS_0024_003C_003E8__locals62.IOaEk5ELl0Y))
			{
				SpiritState spiritState3 = qtZgflfsjHx(CS_0024_003C_003E8__locals62.IOaEk5ELl0Y);
				if (spiritState3 != null && spiritState3.Hp > 0 && item2.OtherDetreat == 70)
				{
					TOFgfUeS0Yl[(CS_0024_003C_003E8__locals62.i2REkcTeZxX, CS_0024_003C_003E8__locals62.IOaEk5ELl0Y, 2855u)] = new Reduction(JPQgfQggd3M + 1);
					if (valueOrDefault.HasValue)
					{
						skillType = valueOrDefault.GetValueOrDefault();
						if (skillType == 0 || skillType == 100)
						{
							flag3 = true;
							goto IL_0af6;
						}
					}
					flag3 = false;
					goto IL_0af6;
				}
			}
			goto IL_0aaf;
		}
		VP5gfBsqrUc();
	}

	private void KmbgfvNKMbp(Pet P_0, byte P_1)
	{
		CallbackScope29_0 CS_0024_003C_003E8__locals4 = new CallbackScope29_0();
		CS_0024_003C_003E8__locals4.MWEEkDaKDUA = P_0;
		if (!YqUgfVk85AZ(CS_0024_003C_003E8__locals4.MWEEkDaKDUA.o6HE9LREmJH()))
		{
			return;
		}
		QivgfwEO1eU[CS_0024_003C_003E8__locals4.MWEEkDaKDUA] = P_1;
		(Pet, Pet)[] array = U6ygftbotSC.Keys.Where<(Pet, Pet)>(((Pet Source, Pet Target) k) => k.Target == CS_0024_003C_003E8__locals4.MWEEkDaKDUA).ToArray();
		for (int num = 0; num < array.Length; num++)
		{
			(Pet, Pet) tuple = array[num];
			if (P_1 == 70)
			{
				if (eFIgfmXMXgb.GetValueOrDefault(tuple.Item1) <= JPQgfQggd3M)
				{
					Dictionary<(Pet, Pet), Preview> u6ygftbotSC = U6ygftbotSC;
					(Pet, Pet) key = tuple;
					Preview preview = U6ygftbotSC[tuple].fo8E9B4of9j();
					preview.VB4E99VUAS8(P_0: false);
					u6ygftbotSC[key] = preview;
				}
			}
			else
			{
				U6ygftbotSC.Remove(tuple);
			}
		}
	}

	public bool Refresh()
	{
		return VP5gfBsqrUc();
	}

	private bool VP5gfBsqrUc()
	{
		CallbackScope31_0 CS_0024_003C_003E8__locals14 = new CallbackScope31_0();
		CS_0024_003C_003E8__locals14.VbQEkeOHWCy = this;
		CS_0024_003C_003E8__locals14.SdTEkimnFLW = Math.Max(JPQgfQggd3M, LsegfN421M6);
		bool flag = false;
		uint num = ((GmwgfZnygxv.Finished != 0) ? GmwgfZnygxv.Round : CS_0024_003C_003E8__locals14.SdTEkimnFLW);
		uint num2 = num;
		Pet[] array = eFIgfmXMXgb.Keys.Where(delegate(Pet p)
		{
			SpiritState spiritState = CS_0024_003C_003E8__locals14.VbQEkeOHWCy.qtZgflfsjHx(p);
			return spiritState == null || spiritState.Hp <= 0;
		}).ToArray();
		foreach (Pet key in array)
		{
			eFIgfmXMXgb.Remove(key);
		}
		(Pet, Pet, uint)[] array2 = TOFgfUeS0Yl.Keys.Where<(Pet, Pet, uint)>(delegate((Pet Source, Pet Target, uint Skill) k)
		{
			SpiritState spiritState = CS_0024_003C_003E8__locals14.VbQEkeOHWCy.qtZgflfsjHx(k.Target);
			bool flag3 = spiritState == null || spiritState.Hp <= 0;
			if (!flag3)
			{
				uint item2 = k.Skill;
				int num6;
				if ((item2 == 2711 || item2 == 2855) ? true : false)
				{
					spiritState = CS_0024_003C_003E8__locals14.VbQEkeOHWCy.qtZgflfsjHx(k.Source);
					num6 = ((spiritState == null || spiritState.Hp <= 0) ? 1 : 0);
				}
				else
				{
					num6 = 0;
				}
				flag3 = (byte)num6 != 0;
			}
			return flag3 || (k.Skill == 2711 && CS_0024_003C_003E8__locals14.VbQEkeOHWCy.TOFgfUeS0Yl[k].N2bE97Vd5NO() < CS_0024_003C_003E8__locals14.SdTEkimnFLW);
		}).ToArray();
		foreach ((Pet, Pet, uint) key2 in array2)
		{
			TOFgfUeS0Yl.Remove(key2);
		}
		(Pet, Pet)[] array3 = U6ygftbotSC.Keys.Where<(Pet, Pet)>(delegate((Pet Source, Pet Target) k)
		{
			SpiritState spiritState = CS_0024_003C_003E8__locals14.VbQEkeOHWCy.qtZgflfsjHx(k.Target);
			if (spiritState != null && spiritState.Hp > 0)
			{
				spiritState = CS_0024_003C_003E8__locals14.VbQEkeOHWCy.qtZgflfsjHx(k.Source);
				return spiritState == null || spiritState.Hp <= 0;
			}
			return true;
		}).ToArray();
		foreach ((Pet, Pet) key3 in array3)
		{
			U6ygftbotSC.Remove(key3);
		}
		(uint, List<SpiritState>)[] array4 = new(uint, List<SpiritState>)[2]
		{
			(GmwgfZnygxv.MyUin, GmwgfZnygxv.MySpirits),
			(GmwgfZnygxv.RivalUin, GmwgfZnygxv.RivalSpirits)
		};
		for (int num3 = 0; num3 < array4.Length; num3++)
		{
			(uint, List<SpiritState>) tuple = array4[num3];
			var (num4, _) = tuple;
			foreach (SpiritState item3 in tuple.Item2)
			{
				CallbackScope31_1 CS_0024_003C_003E8__locals16 = new CallbackScope31_1();
				List<string> list = new List<string>();
				CS_0024_003C_003E8__locals16.y30EkVSf3Yj = new Pet(num4, (byte)item3.Index);
				bool flag2 = sEogfCwOUAW.GetValueOrDefault(num4) == item3.Index;
				if (item3.Hp > 0 && flag2)
				{
					foreach (KeyValuePair<(Pet, Pet, uint), Reduction> item4 in TOFgfUeS0Yl.Where<KeyValuePair<(Pet, Pet, uint), Reduction>>((KeyValuePair<(Pet Source, Pet Target, uint Skill), Reduction> k) => k.Key.Target == CS_0024_003C_003E8__locals16.y30EkVSf3Yj))
					{
						item4.Deconstruct(out var key4, out var value);
						(Pet, Pet, uint) tuple3 = key4;
						Reduction reduction = value;
						uint item = tuple3.Item3;
						if (item == 2136 || item == 2711 || item == 3814)
						{
							string text = tuple3.Item3 switch
							{
								3814u => "宣叙凝华：回复降低25%", 
								2711u => $"堕魂冥焰：回复降低{reduction.GeeE93aYBcQ()}%", 
								_ => "法天象地", 
							};
							list.Add((reduction.N2bE97Vd5NO() > CS_0024_003C_003E8__locals14.SdTEkimnFLW) ? $"{text}：剩余{reduction.N2bE97Vd5NO() - CS_0024_003C_003E8__locals14.SdTEkimnFLW}回合" : (text + "：剩余1回合（施放方本回合行动结算后解除）"));
						}
					}
				}
				if (flag2 && VbBgf2ah4s3 > num2)
				{
					if (item3.Hp > 0)
					{
						goto IL_06dd;
					}
					if (GmwgfZnygxv.Finished != 0)
					{
						byte? healingRate = item3.HealingRate;
						if (healingRate.HasValue)
						{
							byte valueOrDefault = healingRate.GetValueOrDefault();
							if (valueOrDefault > 0 && valueOrDefault != 100)
							{
								goto IL_06dd;
							}
						}
					}
				}
				goto IL_0467;
				IL_0467:
				string[] array5 = item3.TalentDisplayMarks.Keys.Where((string k) => k.StartsWith("healing-rate/daylight/", StringComparison.Ordinal)).ToArray();
				string[] array6 = array5;
				foreach (string key5 in array6)
				{
					flag |= item3.TalentDisplayMarks.Remove(key5);
				}
				foreach (KeyValuePair<(Pet, Pet), Preview> item5 in U6ygftbotSC.Where<KeyValuePair<(Pet, Pet), Preview>>((KeyValuePair<(Pet Source, Pet Target), Preview> k) => k.Key.Target == CS_0024_003C_003E8__locals16.y30EkVSf3Yj))
				{
					item5.Deconstruct(out var key6, out var value2);
					(Pet, Pet) tuple4 = key6;
					Preview preview = value2;
					string key7 = $"healing-rate/daylight/{tuple4.Item1.o6HE9LREmJH()}/{tuple4.Item1.Q3LE9DL7qqc()}";
					item3.TalentDisplayMarks[key7] = new TalentDisplayMark("healing_rate_window", $"日月齐光：减疗预告{preview.s0BE9CTNhSv()}回合\n实际减疗为一次行动窗口，包含对手本轮后手及下轮先手；预告隐藏不改变回复系数。")
					{
						HealingPreviewName = "日月齐光",
						HealingPreviewCount = preview.s0BE9CTNhSv().ToString(),
						HealingPreviewHidden = preview.oXEE9RqOIRY(),
						ExclusiveDaylightRate = preview.z0DE92fq4R8(),
						HealingSourceUin = tuple4.Item1.o6HE9LREmJH(),
						HealingSourceIndex = tuple4.Item1.Q3LE9DL7qqc(),
						HealingExpiresAfterSourceAction = preview.VxPE9mgHqHY() + 1
					};
					flag = true;
				}
				if (list.Count != 0)
				{
					TalentDisplayMark talentDisplayMark = new TalentDisplayMark("healing_rate_window", string.Join("\n", list));
					if (!item3.TalentDisplayMarks.TryGetValue("healing-rate/window", out var value3) || value3 != talentDisplayMark)
					{
						item3.TalentDisplayMarks["healing-rate/window"] = talentDisplayMark;
						flag = true;
					}
				}
				else
				{
					flag |= item3.TalentDisplayMarks.Remove("healing-rate/window");
				}
				continue;
				IL_06dd:
				list.Add($"瘴气环境：剩余{VbBgf2ah4s3 - num2}回合");
				goto IL_0467;
			}
		}
		return flag;
	}

	[CompilerGenerated]
	private bool VtbgfjYGPQ4((Pet, Pet, uint) P_0)
	{
		return TOFgfUeS0Yl[P_0].N2bE97Vd5NO() <= JPQgfQggd3M;
	}

	static HealingRateWindowMechanics()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
