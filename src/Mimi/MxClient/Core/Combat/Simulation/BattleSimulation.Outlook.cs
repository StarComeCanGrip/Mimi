using System;
using System.Linq;
using System.Threading;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // Estimate the cost of losing our best remaining answer to each enemy.
    // Build once per decision. Forks only read the two tables, including when
    // offline searches explore different opening combinations in parallel.
    private sealed class Outlook
    {
        internal ExposureTable? OwnTable,EnemyTable;
        internal readonly double[,,] Charge=new double[2,7,4];
        internal readonly double[,,] Restart=new double[2,7,4];
        internal readonly int[,] Sustain=new int[2,7];
        internal readonly double[,,] Mine=new double[7,7,16], Rival=new double[7,7,16];
    }
    private Outlook? outlook;

    internal void PrepareOutlook(CancellationToken token=default)
    {
        if(outlook!=null) return;
        var data=new Outlook();
        // The reserve price must not know which random draw will occur.
        var reference=new SimLine("对位基准",[]);
        foreach(var ally in Team(true))
        foreach(var foe in Team(false))
        {
            token.ThrowIfCancellationRequested();
            if(ally.Died || foe.Died) continue;
            var duel=new BattleSimulation(this,reference);
            if(ally.Index!=Mine.Index) duel.Switch(true,ally.Index);
            if(foe.Index!=Rival.Index) duel.Switch(false,foe.Index);
            // Voluntary switching and its cost are handled in the main tree.
            // Here compare available casts on an already established matchup.
            int[] a=duel.LegalActions(true).Where(x=>x>=0).ToArray();
            int[] b=duel.LegalActions(false).Where(x=>x>=0).ToArray();
            if(a.Length==0 || b.Length==0) continue;
            double initial=duel.Score();
            var rows=Enumerable.Repeat(double.PositiveInfinity,a.Length).ToArray();
            var cols=Enumerable.Repeat(double.PositiveInfinity,b.Length).ToArray();
            for(int i=0;i<a.Length;i++)
            for(int j=0;j<b.Length;j++)
            {
                token.ThrowIfCancellationRequested();
                var child=duel.Fork();
                child.WinTie=true;
                child.Advance(a[i],b[j]);
                double score=child.Score();
                if(child.Tied)
                {
                    var alt=duel.Fork();
                    alt.WinTie=false;
                    alt.Advance(a[i],b[j]);
                    score=(score+alt.Score())/2;
                }
                double swing=score-initial;
                rows[i]=Math.Min(rows[i],swing);
                cols[j]=Math.Min(cols[j],-swing);
            }
            Store(data.Mine,ally,foe,a,rows);
            Store(data.Rival,foe,ally,b,cols);
        }
        PriceReserves(data,true);
        PriceReserves(data,false);
        outlook=data;

        static void Store(double[,,] table,SpiritState actor,SpiritState target,int[] moves,double[] floors)
        {
            for(int i=0;i<moves.Length;i++)
            {
                if(moves[i]==0) continue;
                int slot=Array.IndexOf(actor.SkillIds,(ushort)moves[i]);
                if(slot<0) continue;
                double value=Math.Clamp(60+floors[i]/5,0,120);
                for(int mask=1;mask<16;mask++)
                    if((mask&(1<<slot))!=0)
                        table[actor.Index,target.Index,mask]=Math.Max(table[actor.Index,target.Index,mask],value);
            }
        }
    }

    private static int UsableMask(SpiritState p)
    {
        int mask=0;
        for(int i=0;i<4;i++)
            if(p.SkillIds[i]!=0 && p.KnownPpAt(i)>0) mask|=1<<i;
        return mask;
    }

    // Freeze prices within one decision so changing the opponent cannot
    // manufacture PP. A fresh live board rebuilds both sides' matchup tables.
    private void PriceReserves(Outlook data,bool mine)
    {
        var scores=mine?data.Mine:data.Rival;
        int side=mine?0:1;
        var allies=Team(mine).Where(p=>!p.Died).ToArray();
        var enemies=Team(!mine).Where(p=>!p.Died && UsableMask(p)!=0).ToArray();
        foreach(var pet in allies)
        {
            int actor=pet.Index,mask=UsableMask(pet);
            double best=0,total=0,edge=0;
            foreach(var foe in enemies)
            {
                double answer=scores[actor,foe.Index,mask],alternative=0;
                foreach(var other in allies)
                    if(other!=pet) alternative=Math.Max(alternative,scores[other.Index,foe.Index,UsableMask(other)]);
                best=Math.Max(best,answer);
                total+=answer;
                edge+=Math.Max(0,answer-alternative);
            }
            // Team need depends on both coverage and the gap to the next best
            // answer. Cap the premium, so sacrificing a specialist can still win.
            double need=.55+.35*best/120+.45*total/(120*Math.Max(1,enemies.Length))+.45*Math.Min(1,edge/120);
            for(int i=0;i<4;i++)
            {
                if(pet.SkillIds[i]==0 || catalog.Skill(pet.SkillIds[i]) is not {} move || move.PpMax<=0) continue;
                bool guard=move.Id is 3069 or 3070 ||
                    AdviceGuard.For(pet,move,Field) is {Conditional:false,Scope:"AllAbnormal",Turns:>=3};
                string desc=move.Description??"";
                bool heal=AdviceGuard.HealsOnUse(move) || desc.Contains("回复自身精力") ||
                    desc.Contains("恢复自身精力") || desc.Contains("回复精力") || desc.Contains("恢复精力") ||
                    desc.Contains("回复自身生命") || desc.Contains("同时回复自身。") || desc.Contains("回复部分精力");
                bool refill=desc.Contains("回复自身其他技能PP") || desc.Contains("回复自身上回合技能PP") ||
                    desc.Contains("回复自身技能PP") || desc.Contains("回复自身精力值和技能PP") ||
                    (desc.Contains("回复其他") && desc.Contains("PP"));
                if(heal) data.Sustain[side,actor]|=1<<i;
                double useful=0,unique=0;
                foreach(var foe in enemies)
                {
                    double direct=scores[actor,foe.Index,1<<i];
                    useful=Math.Max(useful,direct);
                    unique=Math.Max(unique,direct-scores[actor,foe.Index,mask&~(1<<i)]);
                }
                // HP-equivalent budget for a full slot. Losing one of six
                // heals costs more than one of twelve replaceable attacks.
                double capacity=25+useful*.35+unique*.4+(guard?70:0)+(heal?55:0)+(refill?50:0);
                data.Charge[side,actor,i]=need*capacity/move.PpMax;
                // The next usable cast has option value, even for a slot that
                // could not appear in the opening payoff matrix at zero PP.
                if(move.Id is not (1604 or 1760 or 3748))
                {
                    bool stranded=System.Numerics.BitOperations.PopCount((uint)mask)<=1;
                    data.Restart[side,actor,i]=Math.Clamp(need,.85,1.4)*((stranded?65:20)+(guard?80:0)+
                        (heal || refill?45:0)+(move.DamageType is 1 or 2?35:0));
                }
            }
        }
    }

    // Team protection belongs to the simulated board, including Zero searches
    // that do not build the CUDA reserve-price tables.
    private double ExpelProtection(bool mine)
    {
        var lead=Lead(mine);
        if(!lead.Died && !lead.ImmuneExpel && !Has(lead,2635)) return 0;
        int living=0;
        bool active=false,immune=true;
        foreach(var p in Team(mine))
        {
            if(p.Died) continue;
            living++;
            active|=Has(p,2635);
            immune&=p.ImmuneExpel;
        }
        if(living<2) return 0;
        active|=immune;
        if(!active) return 0;
        foreach(var q in Team(!mine))
        {
            if(q.Died) continue;
            bool veil=BloodRules.HasAwakenedTalent(q,120) && Fx(q).Duel.Exits<VeilRules.MaxExits;
            for(int slot=0;slot<4;slot++)
            {
                ushort move=q.SkillIds[slot];
                if(move==0 || q.KnownPpAt(slot) is not >0) continue;
                if(veil || move is 1457 or 3867 || plans.TryGetValue((q.Id,move),out var plan)
                    && Array.Exists(plan.Ops,op=>op.Kind==Effect.Expel)) return 80;
            }
        }
        return 0;
    }

    // CUDA computes all combinations of active responders and threats,
    // including one responder with any changed PP mask. Multi-pet PP
    // changes still use the full evaluator. No rounded score is cached.
    private sealed record ExposureTable(int[] Actors,int[] Foes,int[] Masks,double[] Scores);
    internal void PrepareExposure(CudaSearch gpu)
    {
        if(outlook==null) throw new InvalidOperationException("尚未计算对位");
        var own=Enumerable.Range(0,Team(true).Count).ToArray();
        var enemy=Enumerable.Range(0,Team(false).Count).ToArray();
        if(own.Length==0 || enemy.Length==0) return;
        ExposureTable? Compile(bool mine,int[] actors,int[] foes,double[,,] table)
        {
            int[] masks=new int[actors.Length];
            double[] data=new double[6+actors.Length*foes.Length*16];
            for(int i=0;i<actors.Length;i++)
            {
                var p=Team(mine)[actors[i]];
                // Preserve the CPU tie and summation order for unsorted rosters.
                if(i>0 && Team(mine)[actors[i-1]].Index>=p.Index) return null;
                data[i]=masks[i]=UsableMask(p);
                for(int j=0;j<foes.Length;j++)
                    for(int m=0;m<16;m++)
                        data[6+(i*foes.Length+j)*16+m]=table[p.Index,Team(!mine)[foes[j]].Index,m];
            }
            return new(actors,foes,masks,gpu.ReserveExposure(data,actors.Length,foes.Length));
        }
        outlook.OwnTable=Compile(true,own,enemy,outlook.Mine);
        outlook.EnemyTable=Compile(false,enemy,own,outlook.Rival);
    }

    private bool TryExposure(bool mine,ExposureTable map,out double cost)
    {
        int alive=0,threats=0,change=0;
        cost=0;
        var team=Team(mine);
        for(int i=0;i<map.Actors.Length;i++)
        {
            var p=team[map.Actors[i]];
            if(p.Died) continue;
            int mask=UsableMask(p);
            if(mask==0) continue;
            alive|=1<<i;
            if(mask==map.Masks[i]) continue;
            if(change!=0) return false;
            change=1+i*16+mask;
        }
        var rivals=Team(!mine);
        for(int j=0;j<map.Foes.Length;j++)
        {
            var p=rivals[map.Foes[j]];
            if(!p.Died && UsableMask(p)!=0) threats|=1<<j;
        }
        cost=map.Scores[(((change<<map.Actors.Length)|alive)<<map.Foes.Length)|threats];
        return true;
    }

    // Penalize exposed matchups rather than rewarding body count. If a
    // replacement covers the same threat, losing the original costs less.
    private double Exposure(bool mine)
    {
        if(outlook==null) return 0;
        if((mine?outlook.OwnTable:outlook.EnemyTable) is {} map && TryExposure(mine,map,out double cached))
            return cached;
        var table=mine?outlook.Mine:outlook.Rival;
        Span<double> best=stackalloc double[7];
        Span<double> backup=stackalloc double[7];
        Span<int> owner=stackalloc int[7];
        Span<double> largestGap=stackalloc double[7];
        best.Clear();
        backup.Clear();
        owner.Clear();
        largestGap.Clear();
        foreach(var p in Team(mine))
        {
            if(p.Died) continue;
            int mask=UsableMask(p);
            if(mask==0) continue;
            foreach(var t in Team(!mine))
            {
                if(t.Died) continue;
                int j=t.Index;
                double value=table[p.Index,j,mask];
                if(value>best[j])
                {
                    backup[j]=best[j];
                    best[j]=value;
                    owner[j]=p.Index;
                }
                else backup[j]=Math.Max(backup[j],value);
            }
        }
        double cost=0;
        foreach(var t in Team(!mine))
        {
            if(t.Died) continue;
            for(int i=0;i<4;i++)
                if(t.SkillIds[i]!=0 && t.KnownPpAt(i)>0)
                {
                    // Give one pet full credit for its hardest-to-replace
                    // matchup and only half its edge over backup elsewhere.
                    int j=t.Index,slot=owner[j];
                    double gap=(best[j]-backup[j])/2;
                    largestGap[slot]=Math.Max(largestGap[slot],gap);
                    cost+=(120-best[j])+gap;
                    break;
                }
        }
        foreach(double gap in largestGap) cost-=gap;
        return cost;
    }
}
