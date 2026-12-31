using System.Collections.Concurrent;
using MxClient.Core.Behavior.Recovered;
using MxClient.Core.Combat;
using MxClient.Core.Replay;

internal sealed partial class ZeroTrial
{
    // Exercise the display refresh after a real search, without a game window or input.
    private void CheckLinkedReplay(string path)
    {
        var provider=new MxClient.Core.AppConfig().AdviceProviders;
        if(provider?.LocalZero!=true)throw new InvalidDataException("需要灿灿号");
        var (plan,start)=ReplayPlan.LoadFirstBattle(path);
        var replay=plan.CreateReplay(start,catalog);
        var seen=new HashSet<(uint,int,bool,int)>();
        var gate=new AdviceActionGate();
        int published=0;
        foreach(var step in plan.Steps.Skip(start))
        {
            if(!BattleReplay.IsBattleFrame(step.Cmd))continue;
            long version=replay.SnapshotVersion;
            replay.Feed(step.Cmd,step.Body);
            if(step.Cmd==ReplayPlan.CmdRound && !replay.InBattle)break;
            if(version==replay.SnapshotVersion || replay.Snapshot is not {} snapshot ||
                !BattleAdvisor.CanChoose(snapshot))continue;
            var state=snapshot.State;
            bool replacement=state.MyActive!.Died;
            AdviceBoard Capture()=>AdviceBoard.Capture(state,catalog,null) with {Simulation=new(state.Copy(),catalog)};
            var first=Capture();
            if(!first.HasActions || !seen.Add((state.Round,state.MyActiveIndex,replacement,state.RivalActiveIndex)))continue;
            // Drain callbacks on the replay thread just as the form's UI thread would.
            var queue=new BlockingCollection<Action>();
            int requests=0;
            bool refresh=false;
            using var session=new AdviceSession((board,token)=>{
                Interlocked.Increment(ref requests);
                return provider.DecideAsync(board,token);
            },queue.Add,()=>refresh=true);
            session.UpdateForDisplay(first,false,true);
            if(!queue.TryTake(out var complete,30000))throw new TimeoutException();
            complete();
            var refreshed=Capture();
            var displayed=session.UpdateForDisplay(refreshed,false,true);
            int clicks=0;
            AdviceAction? recorded=null;
            for(int paint=0;paint<2;paint++)
                gate.TryClick(snapshot,displayed,session.WaitingForModel,snapshot.DecisionRevision,action=>{
                    clicks++;
                    recorded=action;
                    return CombatBarClickResult.Clicked;
                });
            bool ok=refresh && displayed is {FromCodex:true,Searched:true,LocalFallback:false} &&
                refreshed.StillLegal(first,displayed) && AdviceActionGate.Resolve(state,displayed.Slot) is {} action &&
                action.Replacement==replacement && !session.WaitingForModel && requests==1 && clicks==1 && recorded==action;
            if(ok)published++;
            Console.WriteLine($"R{state.Round+1} {(replacement?"补位":"行动")} same={first.SamePosition(refreshed)} slot={displayed?.Slot} clicks={clicks} ok={ok}");
        }
        Console.WriteLine($"{SelectedName} {published}/{seen.Count}");
        if(published==0 || published!=seen.Count)throw new InvalidDataException("联动建议丢失");
    }
}
