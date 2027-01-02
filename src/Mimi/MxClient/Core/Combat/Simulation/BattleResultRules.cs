using System;
using System.Collections.Generic;
using System.Numerics;

namespace MxClient.Core.Combat;

internal enum BattleEndReason { Playing, Knockout, EmptyPp, Survivors, AverageHp }

internal static class BattleResultRules
{
    internal const int RoundLimit=180;
    internal const string Protocol="pp-180-mean-ratio-v1";

    // Resolve at a settled decision boundary, never between PP payment and refunds.
    internal static bool Resolve(BattleState state,out int score,out BattleEndReason reason)
    {
        var mine=state.MySpirits;
        var rival=state.RivalSpirits;
        bool HasPp(List<SpiritState> team,out bool alive)
        {
            alive=false;
            foreach(var pet in team)
            {
                if(pet.Died)continue;
                alive=true;
                bool revealed=false;
                for(int slot=0;slot<pet.SkillIds.Length;slot++)
                {
                    if(pet.SkillIds[slot]==0)continue;
                    revealed=true;
                    // Unknown is not proof of exhaustion in a live snapshot.
                    if(pet.KnownPpAt(slot)!=0)return true;
                }
                if(!revealed)return true;
            }
            return false;
        }
        bool a=HasPp(mine,out bool mineAlive),b=HasPp(rival,out bool rivalAlive);
        if(!mineAlive || !rivalAlive)
        {
            reason=BattleEndReason.Knockout;
            score=mineAlive.CompareTo(rivalAlive);
            return true;
        }
        if(!a || !b)
        {
            reason=BattleEndReason.EmptyPp;
            score=a.CompareTo(b);
            return true;
        }
        score=0;
        reason=BattleEndReason.Playing;
        if(state.Round<RoundLimit)return false;
        int left=0,right=0;
        foreach(var p in mine)if(!p.Died)left++;
        foreach(var p in rival)if(!p.Died)right++;
        if(left!=right)
        {
            reason=BattleEndReason.Survivors;
            score=left.CompareTo(right);
            return true;
        }
        // Equal survivor counts cancel the common divisor. Compare exact
        // fractions so 1/3 + 2/3 and 1/2 + 1/2 really tie.
        BigInteger numerator=0,denominator=1;
        foreach(var team in new[]{mine,rival})
        foreach(var p in team)
        {
            if(p.Died)continue;
            if(p.MaxHp==0)return false;
            numerator=numerator*p.MaxHp+(team==mine?1:-1)*p.Hp*denominator;
            denominator*=p.MaxHp;
        }
        reason=BattleEndReason.AverageHp;
        score=numerator.Sign;
        return true;
    }
}
