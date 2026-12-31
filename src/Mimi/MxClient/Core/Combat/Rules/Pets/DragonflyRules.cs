namespace MxClient.Core.Combat;

internal static class DragonflyRules
{
    internal const int FixedReduction = 40;
    internal static int ShieldHit(int shield) => System.Math.Min(120,shield*6/10);
    internal static int TrickHit(int lost) => System.Math.Min(120,lost*3/10);
    internal static int RevealOutcome(int draw) => draw switch { <9=>1, <18=>2, _=>3 };

    internal static bool EmptyChange(SpiritState pet,CombatCatalog catalog)
    {
        for(int i=0;i<pet.SkillIds.Length;i++)
            if(pet.SkillIds[i]!=0 && pet.KnownPpAt(i)==0 && catalog.Skill(pet.SkillIds[i])?.DamageType==3)
                return true;
        return false;
    }

    internal static bool SameTarget(BattleState state,bool mine,SpiritState pet,SpiritState target)
    {
        for(var e=state.SimHistory;e!=null;e=e.Previous)
            if(e.Mine==mine && e.Actor==pet.Index && e.Move==3655 && !e.Follow && !e.Missed)
                return e.Target==target.Index;
        return false;
    }
}
