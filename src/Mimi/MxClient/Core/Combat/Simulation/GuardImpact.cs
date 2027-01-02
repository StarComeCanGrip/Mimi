using System;
using System.Linq;

namespace MxClient.Core.Combat;

// A guard followed by an isolated Pierce is a probe of the guard caster's
// hidden 15% suppression. Keep both rolls: panel estimates and damage vary.
internal readonly record struct GuardImpact(int Damage,int Attack,int Defense,int Negatives,int Positives,int Bonus)
{
    internal static GuardImpact? Live(VeilOpening before,bool mine,AttackResInfo hit,AttackResInfo[] attacks,int index)
    {
        if((mine?before.Mine:before.Rival) is not {} p || (mine?before.Rival:before.Mine) is not {} t) return null;
        int damage=DuelReading.CleanHit(hit);
        if(damage<=0 || p.Index!=hit.OffenseIndex || t.Index!=hit.DefenseIndex || t.Shield!=0 ||
            !attacks.Take(index).Any(a=>a.SkillType==1 &&
                a.SkillId==3817 && a.OffenseId==hit.DefenseId && a.OffenseIndex==t.Index && !a.IsMiss)) return null;
        return FromStages(damage,p.Stages,t.Stages,p.Bonus);
    }

    internal static GuardImpact? Recorded(ExperienceStep step,bool mine,ExperienceAction hit)
    {
        if(hit.Miss || hit.Critical || step.After.Weather!=13 || step.After.WeatherLeft<=0) return null;
        var p=(mine?step.Before.Mine:step.Before.Rival).FirstOrDefault(x=>x.Active);
        var team=mine?step.Before.Rival:step.Before.Mine;
        var end=mine?step.After.Rival:step.After.Mine;
        var t=team.FirstOrDefault(x=>x.Active);
        if(p?.Species!=3366 || t?.Species!=3366 || p.Index!=hit.Index || t.Shield!=0 ||
            p.TalentId!=120 || t.TalentId!=120 || p.TalentLevel==0 || t.TalentLevel==0 ||
            !step.Actions.TakeWhile(a=>a!=hit).Any(a=>a.Kind=="Skill" && a.Side!=hit.Side &&
                a.Index==t.Index && a.Skill==3817 && !a.Miss)) return null;
        int damage=hit.DirectHit;
        if(damage<=0)
        {
            // Legacy boards lack per-hit HP. Require a full-health guard,
            // exactly these two skills and independent, matching splash.
            var after=end.FirstOrDefault(q=>q.Active && q.Index==t.Index);
            if(t.Hp!=t.MaxHp || after==null || after.Hp==0 || step.Actions.Count(a=>a.Kind=="Skill")!=2 ||
                step.Actions.Any(a=>a.Kind is "Switch" or "Continuation")) return null;
            damage=t.Hp-after.Hp;
            int wave=VeilRules.Splash(damage,true);
            var bench=team.Where(x=>!x.Active && x.Hp>0).OrderByDescending(x=>x.Hp).ThenBy(x=>x.Index).FirstOrDefault();
            if(wave is <=0 or >=200 || bench==null || !end.Any(q=>q.Index==bench.Index && q.Hp>0 &&
                bench.Hp-q.Hp==wave)) return null;
        }
        static int[] Stages(AdvicePet actor)=>actor.Stages.Split(',').Select(s=>int.TryParse(s,out int n)?n:99).ToArray();
        return FromStages(damage,Stages(p),Stages(t),p.PowerBonus);
    }

    private static GuardImpact? FromStages(int damage,int[] source,int[] target,int bonus)
    {
        if(source.Length<7 || target.Length<7 || source.Any(n=>Math.Abs((long)n)>6) ||
            target.Any(n=>Math.Abs((long)n)>6)) return null;
        return new(damage,source[0],Math.Max(0,target[1]),source.Take(7).Sum(n=>Math.Max(0,-n)),
            target.Take(7).Sum(n=>Math.Max(n,0)),bonus);
    }

    internal int Estimate(BattleState state,CombatCatalog catalog,bool mine,SimEvent guard)
    {
        var source=mine?state.RivalActive:state.MyActive;
        var target=mine?state.MyActive:state.RivalActive;
        if(source?.Id!=3366 || target?.Id!=3366 || catalog.Skill(3819) is not {} skill) return 0;
        var attacker=BattlePanelEstimate.From(source,catalog.Spirit(source.Id),mine?state.RivalGuardianStats:state.MyGuardianStats);
        var defender=BattlePanelEstimate.From(target,catalog.Spirit(target.Id),mine?state.MyGuardianStats:state.RivalGuardianStats);
        if(state.RivalEvidence is {} evidence)
        {
            if(mine)attacker=evidence.Apply(source,attacker);
            else defender=evidence.Apply(target,defender);
        }
        int power=skill.PowerValue+Bonus+VeilRules.PierceBonus(Negatives,Positives);
        double relation=BattleMatchup.DamageMultiplier(BattleMatchup.Relation(skill.Property,catalog.Spirit(target.Id),13,false));
        int uses=SimEvent.CurrentUses(guard,mine,target.Index,3817);
        if(BattleDamageCalculator.Power(source.Level,power,attacker.Attack,defender.Defense,Attack,Defense,
            relation*1.3) is not {} range) return 0;
        double mid=(range.Min+range.Max)*.5*(100-VeilRules.Reduction(uses))/100;
        if(mid<=0) return 0;
        // The chart can give two resistances. For this observation only,
        // compare full, single and double resistance when the measured hit
        // lies outside both rolls of the listed relation. Do not change
        // the type chart, or promote a damage estimate to a proven mark.
        double ratio=Damage/mid;
        while(ratio>1.35 && relation<1) { relation*=2; ratio/=2; }
        if(ratio is <.70 or >1.35) return 0;
        double fog=Math.Min(Math.Abs(ratio-.85),Math.Abs(ratio-.85*1.15));
        double blade=Math.Min(Math.Abs(ratio-1),Math.Abs(ratio-1.15));
        if(Math.Abs(fog-blade)<.02) return 0;
        return fog<blade ? VeilRules.Fog : VeilRules.Blade;
    }
}
