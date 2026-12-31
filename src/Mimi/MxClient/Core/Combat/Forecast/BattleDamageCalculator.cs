using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace MxClient.Core.Combat;

public static class BattleDamageCalculator
{
    // Return the combined shield and HP loss. Only the portion reaching HP is capped.
    internal static int CapAfterShield(int incoming,int shield,int limit)
    {
        int absorbed=Math.Min(incoming,shield);
        return absorbed+Math.Min(incoming-absorbed,limit);
    }

    // 仅威力段判暴。按威力伤害派生的固伤读取暴击后的基数，固伤自身不再判暴。
    internal static int ResolvePower(DamageRange range,double roll,bool critical,int powerPercent,double multiplier=2)
    {
        int hit=range.Min+(int)Math.Round((range.Max-range.Min)*roll);
        if(critical)hit=(int)(hit*multiplier);
        return WeakenPower(hit,powerPercent);
    }

    internal static int FixedFromPower(int basis,int percent,int cap=int.MaxValue) =>
        (int)Math.Min(cap,(long)basis*percent/100);

    // Apply after the critical roll, before per-hit damage reduction. Zero
    // represents an unspecified rate on standalone duel actions.
    internal static int WeakenPower(int hit,int percent) =>
        hit>0 && percent is >0 and <100 ? Math.Max(1,hit*percent/100) : hit;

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
	}

	public static double StageMultiplier(int stage)
	{
		if (stage < 0)
		{
			return 2.0 / (double)(2 - stage);
		}
		return 1.0 + (double)stage / 2.0;
	}

    // Apply the random factor to the full expression including the flat +2.
    internal const double MinimumPowerFactor=0.8;
    public static DamageRange? Power(int level,double power,double attack,double defense,
        int attackStage=0,int defenseStage=0,double restraint=1.0,double increase=0.0,double reduction=0.0)
    {
        if(level<=0 || power<=0 || attack<=0 || defense<=0 || restraint<=0 ||
            attackStage is < -6 or > 6 || defenseStage is < -6 or > 6 ||
            increase< -1 || reduction is < 0 or > 1 ||
            !double.IsFinite(power+attack+defense+restraint+increase+reduction))return null;

        double offense=attack*StageMultiplier(attackStage);
        double resistance=defense*StageMultiplier(defenseStage);
        double basis=(level*.4+2)*power*offense/resistance/50+2;
        double damage=basis*restraint*(1+increase)*(1-reduction);
        if(!double.IsFinite(damage) || damage>int.MaxValue)return null;
        return new DamageRange((int)(damage*MinimumPowerFactor),(int)damage);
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
}
