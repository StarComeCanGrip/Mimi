using System;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // Only models whose vocabulary requests this observation pay for the probes.
    // Use a detached frame and a separate random stream, never the arena's next draws.
    internal const int EffectsPerMove=24;
    private const int EffectSide=4*EffectsPerMove;
    internal const int OutcomesPerMove=36;
    private const int OutcomeSide=4*OutcomesPerMove;
    private float[]? skillEffects;
    private bool effectsReady;
    private BattleSimulation? effectFrame;
    private static readonly SimLine EffectLine=new("skill effects",[]);
    private sealed class Measurement
    {
        internal int Move,Power,PowerHit,OtherHit;
        internal readonly int[] Deleted=new int[4],Recovered=new int[4];
        internal readonly int[] AllyCost=new int[6];
        internal void Reset(int move)
        {
            Move=move;
            Power=PowerHit=OtherHit=0;
            Array.Clear(Deleted);
            Array.Clear(Recovered);
            Array.Clear(AllyCost);
        }
    }
    private Measurement[]? measuring;
    private Measurement ReadingFor(SpiritState p)=>measuring![p.SimulationSlot<State.MySpirits.Count?0:1];

    internal ReadOnlySpan<float> SkillEffects(bool mine,bool teamOutcomes=false)
    {
        int size=2*EffectSide+(teamOutcomes?2*OutcomeSide:0);
        if(!effectsReady || skillEffects!.Length<size)
        {
            if(skillEffects==null || skillEffects.Length<size)skillEffects=new float[size];
            Array.Clear(skillEffects);
            // 录像或开局资料尚未到齐，缺等级时无法推算攻防和同先手速度。
            // 保留其余局面输入，暂不生成逐招结算。
            if(!Mine.Died && !Rival.Died && !Unresolved && Mine.Level>0 && Rival.Level>0)
                MeasureSkills(skillEffects);
            effectsReady=true;
        }
        return teamOutcomes?skillEffects.AsSpan(2*EffectSide+(mine?0:OutcomeSide),OutcomeSide)
            :skillEffects.AsSpan(mine?0:EffectSide,EffectSide);
    }

    // Team-wide rates only. Personal guards are already reflected in the damage probe.
    private (float attack,float cover) TeamRates(SpiritState member)
    {
        ref var a=ref Fx(member).Ladder;
        int farewell=Fx(member).Medea.TeamPower;
        float attack=a.BlessThrough>State.Round?a.Bless*.002f:farewell>0?.12f:0;
        int retained=TeamPowerRetained(member);
        float cover=retained!=10000?(10000-retained)/10000f:farewell<0?.12f:0;
        return (attack,cover);
    }

    // Separate finite timers, permanent sources and who can still extend them.
    internal void TeamWindow(SpiritState lead,Span<float> x)
    {
        ref var a=ref Fx(lead).Ladder;
        var (attack,cover)=TeamRates(lead);
        bool blessing=a.BlessThrough>State.Round,grass=a.CoverThrough>State.Round;
        int farewell=Fx(lead).Medea.TeamPower;
        x[0]=attack;x[1]=cover;
        x[2]=blessing && a.BlessThrough!=uint.MaxValue?(a.BlessThrough-State.Round)/5f:0;
        x[3]=grass && a.CoverThrough!=uint.MaxValue?(a.CoverThrough-State.Round)/5f:0;
        x[4]=Math.Max(a.IceCover,0)/6f;
        x[5]=a.BlessThrough==uint.MaxValue || farewell>0?1:0;
        x[6]=a.CoverThrough==uint.MaxValue || a.IceCover<0 || farewell<0?1:0;
        x[7]=!lead.Died && x[2]>0 && Carries(lead,1750)?1:0;
        x[8]=!lead.Died && x[3]>0 && a.CoverSourceThrough>State.Round?1:0;
        x[9]=!lead.Died && x[4]>0 && Carries(lead,1604)?1:0;
        x[10]=farewell>0 && blessing?1:0;
        x[11]=farewell<0 && (grass || a.IceCover!=0)?1:0;
    }

    private void AddTeamOutcome(BattleSimulation probe,bool own,SpiritState actor,Span<float> result,float weight)
    {
        Span<float> next=stackalloc float[12];
        probe.TeamWindow(probe.Lead(own),next);
        for(int i=0;i<next.Length;i++)result[i]+=weight*next[i];
        var before=TeamRates(actor);
        result[12]+=weight*(next[0]-before.attack);
        result[13]+=weight*(next[1]-before.cover);
        // Use original roster positions. A sacrifice and a revival can cancel in the HP total.
        var team=Team(own);
        var updated=probe.Team(own);
        var spent=probe.measuring![own?0:1].AllyCost;
        for(int i=0;i<team.Count;i++)
        {
            var q=updated[i];
            if(q.Index is <1 or >6)continue;
            // Keep direct ally costs separate from healing and opposing splash.
            result[24+q.Index-1]+=weight*spent[q.Index-1]/100f;
            result[30+q.Index-1]+=weight*(q.Hp-team[i].Hp)/800f;
            if(!team[i].Died || q.Died)continue;
            result[14+q.Index-1]+=weight;
            result[20]+=weight*q.Hp/800f;
            result[21]+=weight*q.Hp/q.MaxHp;
            int pp=0;
            for(int j=0;j<4;j++)if(q.SkillIds[j]!=0)pp+=q.KnownPpAt(j)??0;
            result[22]+=weight*pp/40f;
            result[23]+=weight*probe.Stat(q,4)/500f;
        }
    }

    private void MeasureSkills(float[] output)
    {
        // Each legal skill faces the same set of possible opposing skills.
        // A forced pass has one reply. Voluntary switches have no skill slot.
        var left=LegalActions(true).Where(x=>x>=0).ToArray();
        var right=LegalActions(false).Where(x=>x>=0).ToArray();
        if(left.Length==0)left=[0];
        if(right.Length==0)right=[0];
        var probe=effectFrame??=new BattleSimulation(this,EffectLine){measuring=[new(),new()]};
        foreach(int a in left)
        foreach(int b in right)
        {
            if(a==0 && b==0)continue;
            probe.ResetSearchFrame(this);
            probe.measuring![0].Reset(a);
            probe.measuring[1].Reset(b);
            probe.PowerDraw=new(.5,.5);
            probe.SkillRoll=null;
            probe.ExpelRoll=null;
            probe.RefundCase=0;
            probe.WinTie=(State.Round&1)==0;
            probe.Advance(a,b);
            if(probe.Unresolved || probe.AppliedPartial)continue;
            Add(true,a,right.Length);
            Add(false,b,left.Length);
        }
        void Add(bool own,int move,int count)
        {
            if(move<=0)return;
            var actor=Lead(own);
            int slot=Array.IndexOf(actor.SkillIds,(ushort)move);
            if(slot is <0 or >=4)return;
            int offset=(own?0:EffectSide)+slot*EffectsPerMove;
            var m=probe.measuring![own?0:1];
            var other=probe.measuring[own?1:0];
            var after=probe.Team(own)[actor.SimulationSlot-(own?0:State.MySpirits.Count)];
            var target=Lead(!own);
            var enemy=probe.Team(!own)[target.SimulationSlot-(own?State.MySpirits.Count:0)];
            float w=1f/count;
            output[offset]+=w;
            output[offset+1]+=w*m.Power/300f;
            output[offset+2]+=w*other.PowerHit/800f;
            output[offset+3]+=w*other.OtherHit/800f;
            output[offset+4]+=w*(after.Hp-actor.Hp)/800f;
            output[offset+5]+=w*(after.Shield-actor.Shield)/400f;
            output[offset+6]+=w*(target.Hp-enemy.Hp)/800f;
            output[offset+7]+=w*(target.Shield-enemy.Shield)/400f;
            for(int j=0;j<4;j++)
            {
                output[offset+8+j]+=w*other.Deleted[j]/5f;
                output[offset+12+j]+=w*m.Recovered[j]/5f;
            }
            output[offset+16]+=w*(probe.Health(own)-Health(own))/1600f;
            output[offset+17]+=w*(Health(!own)-probe.Health(!own))/1600f;
            output[offset+18]+=w*(probe.FirstSide==(own?"Mine":"Rival")?1:0);
            output[offset+19]+=w*(after.Died?1:0);
            output[offset+20]+=w*(enemy.Died?1:0);
            output[offset+21]+=w*(HardControl.StopsCommand(probe.State,enemy)?1:0);
            output[offset+22]+=w*(after.ImmuneExpel?1:0);
            output[offset+23]+=w*(probe.Lead(!own)!=enemy?1:0);
            if(output.Length>2*EffectSide)
                AddTeamOutcome(probe,own,actor,output.AsSpan(2*EffectSide+(own?0:OutcomeSide)+slot*OutcomesPerMove,OutcomesPerMove),w);
        }
    }
}
