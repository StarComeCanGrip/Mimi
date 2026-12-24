using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Mimi.Deobfuscation;

namespace MxClient.Core.Combat;

public static class BattleDamageCalculator
{
	public readonly struct DamageRange : IEquatable<DamageRange>
	{
		[CompilerGenerated]
		private readonly int LsfEE9Bng9G;

		[CompilerGenerated]
		private readonly int sMTEEk9xNbP;

		public int Min
		{
			[CompilerGenerated]
			get
			{
				return LsfEE9Bng9G;
			}
			[CompilerGenerated]
			init
			{
				LsfEE9Bng9G = value;
			}
		}

		public int Max
		{
			[CompilerGenerated]
			get
			{
				return sMTEEk9xNbP;
			}
			[CompilerGenerated]
			init
			{
				sMTEEk9xNbP = value;
			}
		}

		public DamageRange(int Min, int Max)
		{
			LsfEE9Bng9G = Min;
			sMTEEk9xNbP = Max;
		}

		[CompilerGenerated]
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("DamageRange");
			stringBuilder.Append(" { ");
			if (GujEE2tYKsM(stringBuilder))
			{
				stringBuilder.Append(' ');
			}
			stringBuilder.Append('}');
			return stringBuilder.ToString();
		}

		[CompilerGenerated]
		private bool GujEE2tYKsM(StringBuilder P_0)
		{
			P_0.Append("Min = ");
			P_0.Append(Min.ToString());
			P_0.Append(", Max = ");
			P_0.Append(Max.ToString());
			return true;
		}

		[CompilerGenerated]
		public static bool operator !=(DamageRange left, DamageRange right)
		{
			return !(left == right);
		}

		[CompilerGenerated]
		public static bool operator ==(DamageRange left, DamageRange right)
		{
			return left.Equals(right);
		}

		[CompilerGenerated]
		public override int GetHashCode()
		{
			return EqualityComparer<int>.Default.GetHashCode(LsfEE9Bng9G) * -1521134295 + EqualityComparer<int>.Default.GetHashCode(sMTEEk9xNbP);
		}

		[CompilerGenerated]
		public override bool Equals(object obj)
		{
			if (obj is DamageRange)
			{
				return Equals((DamageRange)obj);
			}
			return false;
		}

		[CompilerGenerated]
		public bool Equals(DamageRange other)
		{
			if (EqualityComparer<int>.Default.Equals(LsfEE9Bng9G, other.LsfEE9Bng9G))
			{
				return EqualityComparer<int>.Default.Equals(sMTEEk9xNbP, other.sMTEEk9xNbP);
			}
			return false;
		}

		[CompilerGenerated]
		public void Deconstruct(out int Min, out int Max)
		{
			Min = this.Min;
			Max = this.Max;
		}

		static DamageRange()
		{
			MainObfuscationRuntime.y9vKDXS2hFZ();
		}
	}

	public static double StageMultiplier(int stage)
	{
		if (stage < 0)
		{
			return 2.0 / (double)(2 - stage);
		}
		return 1.0 + (double)stage / 2.0;
	}

	internal static double tUKgYrAxIab(int P_0, double P_1, double P_2, double P_3)
	{
		return (0.4 * (double)P_0 + 2.0) * P_1 * P_2 / P_3 / 50.0 + 2.0;
	}

	public static DamageRange? Power(int level, double power, double attack, double defense, int attackStage = 0, int defenseStage = 0, double restraint = 1.0, double increase = 0.0, double reduction = 0.0)
	{
		int num = ((level <= 0 || power <= 0.0 || attack <= 0.0 || defense <= 0.0) ? 1 : 0);
		bool flag = (byte)num != 0;
		if (!flag)
		{
			bool flag2 = ((attackStage < -6 || attackStage > 6) ? true : false);
			flag = flag2;
		}
		bool flag3 = flag;
		if (!flag3)
		{
			bool flag2 = ((defenseStage < -6 || defenseStage > 6) ? true : false);
			flag3 = flag2;
		}
		int num2 = ((flag3 || restraint <= 0.0 || increase < -1.0) ? 1 : 0);
		bool flag4 = (byte)num2 != 0;
		if (!flag4)
		{
			bool flag2 = ((reduction < 0.0 || reduction > 1.0) ? true : false);
			flag4 = flag2;
		}
		if (!flag4 && double.IsFinite(power + attack + defense + restraint + increase + reduction))
		{
			double p_ = attack * StageMultiplier(attackStage);
			double p_2 = defense * StageMultiplier(defenseStage);
			double num3 = tUKgYrAxIab(level, power, p_, p_2) * restraint * (1.0 + increase) * (1.0 - reduction);
			if (!double.IsFinite(num3) || num3 > 2147483647.0)
			{
				return null;
			}
			return new DamageRange((int)(num3 * 0.8), (int)num3);
		}
		return null;
	}

	internal static DamageRange aZdgY57yCjt(int P_0, int P_1, int P_2)
	{
		bool flag = P_0 < 0 || P_1 < 0;
		if (!flag)
		{
			flag = ((P_2 <= 0 || P_2 >= 100) ? true : false);
		}
		if (!flag)
		{
			int num = 100 - P_2;
			long num2 = (long)P_0 + (long)P_1;
			int min = (int)Math.Clamp(((long)P_0 - 1L) * P_2 / num, 0L, 2147483647L);
			int max = (int)Math.Min(2147483647L, ((num2 + 1) * P_2 - 1) / num);
			return new DamageRange(min, max);
		}
		throw new ArgumentOutOfRangeException();
	}

	static BattleDamageCalculator()
	{
		MainObfuscationRuntime.y9vKDXS2hFZ();
	}
}
