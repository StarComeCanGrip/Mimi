using System;
using System.Collections.Generic;
using System.Linq;

namespace MxClient.Core.Combat;

internal sealed partial class BattleSimulation
{
    // Restore only hidden state. HP, PP, shields already observed and guard
    // durations in a live snapshot must never be applied a second time.
    private void InitializeLucifer()
    {
        bool needed=false;
        foreach(var pet in State.MySpirits.Concat(State.RivalSpirits))
        {
            ref var f=ref Fx(pet).Lucifer;
            f=new() { Star=pet.SkillIds.Contains((ushort)3669), Sly=BloodRules.HasAwakenedTalent(pet,70) };
            needed|=f.Star || f.Sly || pet.SkillIds.Contains((ushort)3670);
        }
        if(!needed)return;
        var events=new Stack<SimEvent>();
        for(var e=State.SimHistory;e!=null;e=e.Previous)
            if(e.Move!=0 && !e.Follow)events.Push(e);
        // A replacement may be recorded before the first shield packet arrives.
        var untouched=new HashSet<SpiritState>();
        var protectedThrough=new Dictionary<SpiritState,uint>();
        while(events.TryPop(out var e))
        {
            var p=BattleState.Find(Team(e.Mine),e.Actor);
            var t=BattleState.Find(Team(!e.Mine),e.Target);
            if(p==null || t==null)continue;
            ref var f=ref Fx(p).Lucifer;
            ref var b=ref Fx(t).Lucifer;
            if(!f.Seen)EnterLucifer(p,true);
            if(e.Move<0)
            {
                LeaveLucifer(p,t);
                protectedThrough.Remove(p);
                if(BattleState.Find(Team(e.Mine),-e.Move) is {} next)
                {
                    if(!Fx(next).Lucifer.Seen && Fx(next).Lucifer.Star)untouched.Add(next);
                    EnterLucifer(next,true);
                }
                untouched.Remove(p);
                continue;
            }
            if(!b.Seen)EnterLucifer(t,true);
            untouched.Remove(p);
            untouched.Remove(t);
            if(f.Delay && e.Round>f.DelayRound) f.Delay=false;
            int reply=0;
            if(e.Move==3670 || f.LureLeft>0)
            {
                var other=e.Previous;
                while(other!=null && other.Round==e.Round && (other.Mine==e.Mine || other.Follow || other.Move==0))
                    other=other.Previous;
                if(other!=null && other.Round==e.Round && other.Actor==t.Index) reply=other.Move;
                else if(events.TryPeek(out var later) && later.Round==e.Round && later.Mine!=e.Mine && later.Actor==t.Index)
                    reply=later.Move;
            }
            if(e.Move!=3670 && f.LureLeft>0 && f.LureTarget==t.Index)
            {
                f.LureLeft--;
                if(reply>0 && reply==f.LureMove){b.Lured=true;f.LureLeft=0;}
            }
            if(e.Missed)continue;
            if(e.Move==3669)protectedThrough[p]=e.Round+5;
            if(e.Move==3670){f.LureMove=reply;f.LureTarget=t.Index;f.LureLeft=3;}
            if(e.Move==3671)
            {
                if(e.FieldBefore==22)GainSly(p,true);
                if(f.Fallen){b.Delay=true;b.DelayRound=e.Round;}
            }
            if(e.Move==3672 && f.Fallen)
            {
                if(e.DefeatedTarget)f.NoDecay=true;
                if(e.FieldBefore==5)b.HealCut=Math.Max(0,2-(int)Math.Max(0L,(long)State.Round-e.Round));
            }
            if((f.Sly || b.Sly) && catalog.Skill((uint)e.Move) is {DamageType:1 or 2} move)
            {
                int relation=BattleMatchup.Relation(e.Move==3672 && f.Fallen && e.FieldBefore==5?16:move.Property,
                    catalog.Spirit(t.Id),e.FieldBefore,false);
                if(f.Star && !f.Fallen && protectedThrough.TryGetValue(p,out var ownEnd) && ownEnd>=e.Round && Element(t,16)
                    || b.Star && !b.Fallen && protectedThrough.TryGetValue(t,out var rivalEnd) && rivalEnd>=e.Round && Element(p,16))
                    relation=1;
                else if(f.Lured)relation=Math.Min(-1,relation);
                else if(f.Fallen && protectedThrough.TryGetValue(p,out var end) && end>=e.Round && Element(t,18))
                    relation=1;
                if(relation<0){GainSly(t,true);GainSly(p,true);}
                else if(relation>0 && b.Marks>0 && e.DirectHit>=100)b.Marks--;
            }
        }
        foreach(var p in State.MySpirits.Concat(State.RivalSpirits))
        {
            ref var f=ref Fx(p).Lucifer;
            if(!f.Star && !f.Sly)continue;
            int? observed=LuciferRules.Marks(p);
            if(p==Mine || p==Rival)
            {
                bool fresh=!f.Seen && State.Round==0 || untouched.Contains(p);
                if(!f.Seen)EnterLucifer(p,true);
                if(fresh && f.Star && p.Shield==0 && !p.Died && observed is not >0 && !Has(p,3669))
                    p.Shield=p.MaxHp;
            }
            if(f.Star && LuciferRules.Fallen(p)){f.Seen=true;f.Fallen=true;}
            if(observed is int marks)
            {
                f.Marks=marks;
                if(marks>0){f.Fallen=f.Star;f.Seen=true;}
            }
        }
    }
}
