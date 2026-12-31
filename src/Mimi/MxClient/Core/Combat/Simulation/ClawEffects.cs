using System.Linq;

namespace MxClient.Core.Combat;

internal enum ClawTrigger { None, Ward, Shield }

// Each caster can lock recovery until its own target leaves. The power
// reduction is independent and always ends at the first replacement.
internal readonly record struct ClawEffects(int Targets,int Wards)
{
    private static int Bit(bool mine) => mine ? 1 : 2;
    internal bool BlocksHealing => Targets!=0;
    internal bool Protects(bool mine) => (Wards & Bit(mine))!=0;
    internal ClawEffects Exit(bool mine) => new(Targets & ~Bit(mine),0);
    internal ClawEffects Trigger(bool mine,ClawTrigger result,bool boss) => result==ClawTrigger.None ? this :
        new(boss ? Targets : Targets | Bit(!mine), result==ClawTrigger.Ward ? Wards | Bit(mine) : Wards);

    internal static bool Exhausted(SpiritState pet) => !pet.Died && pet.SkillIds.Any(id=>id!=0) &&
        Enumerable.Range(0,4).All(i=>pet.SkillIds[i]==0 || pet.KnownPpAt(i)==0);

    internal static ClawTrigger Compare(int casterHp,int foeHp) =>
        foeHp<=0 || casterHp<=0 ? ClawTrigger.None :
        casterHp>foeHp ? ClawTrigger.Shield : ClawTrigger.Ward;

    // Read through the foe's last hit or revival, excluding the caster's own HP adjustment.
    private static int FinalTargetHp(AttackResInfo action,uint owner,int target,int fallback) =>
        action.AttackAffects.LastOrDefault(h=>!h.IsPp && h.Id==owner && h.Index==target &&
            h.HpVar is {HpV:not 0})?.HpVar.HpLeft ?? fallback;

    internal static ClawTrigger Observed(System.Collections.Generic.IEnumerable<AttackResInfo> earlier,
        AttackResInfo action,int casterHp,uint owner,int target,int foeHp)
    {
        foreach(var prior in earlier)
        {
            casterHp=FinalTargetHp(prior,action.OffenseId,action.OffenseIndex,casterHp);
            foeHp=FinalTargetHp(prior,owner,target,foeHp);
        }
        return Compare(casterHp,FinalTargetHp(action,owner,target,foeHp));
    }

    internal static ClawTrigger Recorded(ExperienceStep step,bool mine,int slot,int target)
    {
        var team=mine?step.Before.Mine:step.Before.Rival;
        var end=mine?step.After.Mine:step.After.Rival;
        if(!team.Any(q=>q.Index!=slot && q.Hp>0 && q.Moves().Any() && q.Moves().All(m=>m.Pp==0)
            && end.Any(x=>x.Index==q.Index && x.Hp==0))) return ClawTrigger.None;
        var caster=team.FirstOrDefault(p=>p.Index==slot);
        var foe=(mine?step.After.Rival:step.After.Mine).FirstOrDefault(p=>p.Index==target);
        var result=end.FirstOrDefault(p=>p.Index==slot);
        if(caster==null || foe==null || result==null) return ClawTrigger.None;
        var cast=step.Actions.FirstOrDefault(x=>x.Skill==3279 && x.Index==slot && x.Side==(mine?"Mine":"Rival"));
        if(cast?.Claw is {} observed)return observed;
        if(result.Shield>caster.Shield)return ClawTrigger.Shield;
        return Compare(caster.Hp,foe.Hp);
    }
}
