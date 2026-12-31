using System;
using System.Linq;

namespace MxClient.Core.Combat;

// Only completed turns are evidence. PP changes on a selected slot can
// include the cast cost and a failed reset. Never use that slot as proof.
internal readonly record struct VeilEvidence(int Primary,int Alternate)
{
    // A simultaneous refill of at least two depleted slots is visible even
    // with no replacement available or with both sides immune to expulsion.
    internal static bool Refilled(ExperienceStep step,bool mine,int actor,uint move)
    {
        var before=(mine?step.Before.Mine:step.Before.Rival).FirstOrDefault(p=>p.Index==actor);
        if(before?.TalentId!=120 || before.TalentLevel==0) return false;
        var after=(mine?step.After.Mine:step.After.Rival).FirstOrDefault(p=>p.Index==actor);
        return after!=null && before.Moves().Count(slot=>Restored(slot.Id,move,slot.Pp,
            after.Moves().FirstOrDefault(a=>a.Id==slot.Id)?.Pp))>=2;
    }
    internal static bool Refilled(VeilOpening? before,BattleState after,bool mine,int actor,uint move)
    {
        if(before==null || move is not (3817 or 3818 or 3008)) return false;
        var b=BattleState.Find(mine?after.MySpirits:after.RivalSpirits,actor);
        if(b==null || !BloodRules.HasAwakenedTalent(b,120)) return false;
        int count=0;
        for(int i=0;i<4;i++)
            if(Restored(b.SkillIds[i],move,before.Pp(mine,b,i),b.KnownPpAt(i))) count++;
        return count>=2;
    }
    private static bool Restored(uint id,uint used,byte? before,byte? after) =>
        // Pierce can restore all other slots on fear immunity. That is
        // not evidence of an exit. In that case require an observed swap.
        used is 3817 or 3818 or 3008 && id!=0 && after==1 &&
        (before==0 || id==used && before==1 && used==3817);

    internal static bool? Drain(ExperienceStep step,bool mine,int target)
    {
        var before=(mine?step.Before.Rival:step.Before.Mine).FirstOrDefault(q=>q.Index==target);
        var after=(mine?step.After.Rival:step.After.Mine).FirstOrDefault(q=>q.Index==target);
        if(before==null || after==null || after.Hp==0) return null;
        var reply=step.Actions.FirstOrDefault(a=>a.Side==(mine?"Rival":"Mine") && a.Index==target && a.Kind=="Skill")?.Skill;
        return Compare(before.Moves().Select(q=>((uint)q.Id,q.Pp,after.Moves().FirstOrDefault(a=>a.Id==q.Id)?.Pp)),reply);
    }

    internal static bool? Drain(VeilOpening before,BattleState after,bool mine,int target,AttackResInfo[] attacks)
    {
        var b=BattleState.Find(mine?after.RivalSpirits:after.MySpirits,target);
        if(b==null || b.Died) return null;
        var reply=attacks.FirstOrDefault(x=>x.OffenseId==(mine?after.RivalUin:after.MyUin) &&
            x.SkillType==1 && x.OffenseIndex==target)?.SkillId;
        return Compare(Enumerable.Range(0,4).Select(i=>((uint)b.SkillIds[i],before.Pp(!mine,b,i),b.KnownPpAt(i))),reply);
    }

    private static bool? Compare(System.Collections.Generic.IEnumerable<(uint Id,byte? Before,byte? After)> slots,uint? reply)
    {
        int lost=0,stable=0;
        foreach(var (id,a,b) in slots)
        {
            if(id==0 || id==reply || PpImmunity.Contains(id) || a is not >0 || b==null) continue;
            if(a-b==1) lost++;
            else if(a==b) stable++;
        }
        // A refund can hide a drain. Absence alone cannot establish Blade.
        if(lost>=2 && stable==0) return true;
        if(stable>=2 && lost==0) return false;
        return null;
    }

    internal static VeilEvidence Read(BattleState state,CombatCatalog catalog,bool mine)
    {
        var pet=(mine?state.MyActive:state.RivalActive)!;
        int shown=VeilRules.Marks(pet);
        var unchanged=new VeilEvidence(shown,0);
        if(!BloodRules.HasAwakenedTalent(pet,120)) return unchanged;
        int rolls=0,lateCriticals=0;
        SimEvent? last=null,chain=null,later=null;
        int determined=0,impact=0;
        for(var e=state.SimHistory;e!=null;e=e.Previous)
        {
            if(e.Follow || e.Move==0 || e.Round>state.Round) continue;
            if(e.Mine==mine)
            {
                if(e.Move<0 || e.Actor!=pet.Index) break;
                if(catalog.Skill((uint)e.Move)?.Property==16)
                {
                    if(chain!=null && last==null) break;
                    rolls++;
                    if(last==null)
                    {
                        last=e;
                        var other=e.Previous;
                        if(other!=null && other.Round==e.Round && other.Mine!=mine)
                            determined=FromOrder(e,other,false,catalog);
                        else if(later!=null && later.Round==e.Round && later.Mine!=mine)
                        {
                            determined=FromOrder(e,later,true,catalog);
                            if(e.Move==3817 && later.Move==3819 && later.Target==pet.Index &&
                                later.Actor==(mine?state.RivalActiveIndex:state.MyActiveIndex) &&
                                later.GuardImpact is {} probe)
                                impact=probe.Estimate(state,catalog,mine,e);
                        }
                    }
                }
                if(e.Move==3818 && !e.Missed)
                {
                    chain??=e;
                    if(!e.Critical || e.GroupDrain==true) break;
                    if(e.GroupDrain==false && e.Previous is {} prev && prev.Round==e.Round &&
                        prev.Move!=0 && prev.Mine!=mine) lateCriticals++;
                }
            }
            later=e;
        }
        const int fog=VeilRules.Fog,blade=VeilRules.Blade;
        if(last==null && chain==null) return unchanged;
        bool chainLast=chain!=null && (last==null || chain.Round>last.Round);
        if(chainLast)
        {
            if(chain!.GroupDrain==true) return new(fog,0);
            if(lateCriticals>0) return new(blade,lateCriticals>1 || shown==blade ? 0 : shown);
            if(!chain.Critical && chain.Previous is {} prev && prev.Round==chain.Round &&
                prev.Mine!=mine && prev.Move!=0 && shown!=0) return new(fog,shown==fog?0:shown);
            return unchanged;
        }
        // A single icon + 110% is not sufficient. Require a second demon
        // activation in this stay, and no later chain that consumed Blade.
        if((rolls>=2 || chain!=null) && pet.HealingRate==110 && pet.SkillIds.Contains((ushort)3817))
        {
            int alternate=shown is fog or blade ? shown : lateCriticals>0 ? blade : 0;
            return new(fog|blade,alternate);
        }
        if(chain?.GroupDrain==true)
            return determined==blade ? new(3,0) : shown==3 ? new(3,fog) : new(fog,3);
        if(determined!=0 && rolls==1 && chain==null) return new(determined,0);
        if(determined!=0 && (shown&determined)==0) return new(shown|determined,shown);
        if(impact!=0 && rolls==1 && chain==null && shown!=3)
            return new(impact,impact^3);
        if(shown==0) return new(fog,blade);
        if(shown==3) return unchanged;
        // One undecided draw gives either single mark. With an existing
        // mark, the new draw may instead complete the pair.
        return new(shown,rolls==1 && chain==null ? (shown^3) : 3);
    }

    private static int FromOrder(SimEvent cast,SimEvent other,bool first,CombatCatalog catalog)
    {
        if(cast.Reading is not {} obs || other.Move<=0 || obs.Field==7 ||
            catalog.Skill((uint)cast.Move) is not {} skill ||
            catalog.Skill((uint)other.Move) is not {} reply ||
            reply.Property==16 || other.Move==3818) return 0;
        // Even at the most favorable speed tie one outcome is impossible.
        if(first && skill.Speed-1<reply.Speed && skill.Speed+1>=reply.Speed) return VeilRules.Fog;
        if(!first && skill.Speed+1>reply.Speed && skill.Speed-1<=reply.Speed) return VeilRules.Blade;
        return 0;
    }
}
