namespace MxClient.Core.Combat;

// A settlement can change both the active slots and PP of reserves. Keep
// pre-cast PP by side, original slot and move, never a mutable live object.
internal sealed class VeilOpening
{
    private readonly (ushort Move,byte? Pp)[] moves=new (ushort,byte?)[48];
    internal readonly record struct Lead(int Index,int Shield,int Bonus,int[] Stages);
    internal Lead? Mine {get;}
    internal Lead? Rival {get;}

    internal VeilOpening(BattleState state)
    {
        foreach(var p in state.MySpirits) Save(true,p);
        foreach(var p in state.RivalSpirits) Save(false,p);
        static Lead? Snapshot(SpiritState? p)=>p?.Id==3366 && BloodRules.HasAwakenedTalent(p,120)
            ? new(p.Index,p.Shield,p.PowerBonus,(int[])p.Stages.Clone()) : null;
        Mine=Snapshot(state.MyActive);
        Rival=Snapshot(state.RivalActive);
    }

    private static int Offset(bool mine,int index)=>(mine?0:24)+(index-1)*4;
    private void Save(bool mine,SpiritState p)
    {
        if(p.Index is <1 or >6) return;
        int offset=Offset(mine,p.Index);
        for(int i=0;i<4;i++) moves[offset+i]=(p.SkillIds[i],p.KnownPpAt(i));
    }

    internal byte? Pp(bool mine,SpiritState p,int i)
    {
        if(p.Index is <1 or >6) return null;
        var slot=moves[Offset(mine,p.Index)+i];
        return slot.Move==p.SkillIds[i]?slot.Pp:null;
    }
}
