using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core.Combat;
using MxClient.UI.Controls;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private BagTrainingForm? _bagTraining;
    private void OpenBagTraining()
    {
        if(_bagTraining is {IsDisposed:false}){_bagTraining.Activate();return;}
        if(_battleWatcher?.Catalog is not {} catalog){SetStatus("请先登录并加载宠物资料");return;}
        var session=_battleWatcher;
        uint owner=session.MyUin;
        var revision=_gameLoadRevision;
        bool Current()=>!IsDisposed && session==_battleWatcher && owner!=0 && session.MyUin==owner &&
            revision==_gameLoadRevision && _replayCancellation==null;
        bool Busy()=>session.InBattle || session.MatchRequestAt!=0 || session.ServerBattleStuck ||
            _autoMatch!=null || _adviceLink.Linked;
        async Task<TeamPet[]> ReadBag()
        {
            var watcher=_battleWatcher;
            if(watcher==null || !Current() || !IsCurrentAccountOnMap() || Busy() || IsRoutineRunning() || _teamOperationCancellation!=null)
                throw new InvalidOperationException("请先进入地图，等对局或例程结束并关闭挂机和联动。");
            var account=watcher.MyUin;
            if(!await RequestPetBagAsync(watcher,63) || !Current() || Busy() ||
               watcher.MlpymVZu67L(account) is not {} team)throw new IOException("背包刷新失败，请退出匹配后重试。");
            return team.Select(p=>p.Clone()).ToArray();
        }
        async Task<Bitmap> ReadScreen()
        {
            if(_gameFlashHost is not {IsHandleCreated:true} host)throw new IOException("请先进入游戏");
            var handle=host.Handle;var size=host.ClientSize;
            if(!host.HasMatchWindow(handle,size))throw new IOException("未找到可读取的游戏窗口");
            var image=await Task.Run(()=>FlashActiveXHost.CaptureMatchWindow(handle,size));
            if(host.HasMatchWindow(handle,size))return image;
            image.Dispose();
            throw new IOException("窗口变化，请重读名单");
        }
        async Task<BagMember[]> Calibrate(TeamPet[] bag,CancellationToken token)
        {
            token.ThrowIfCancellationRequested();
            if(!Current() || Busy() || !IsCurrentAccountOnMap())
                throw new InvalidOperationException("当前角色或对局状态已变化，未开战。");
            bool settled=false;
            BagMember[]? result=null;
            string message=await ExecuteBattleRoutineAsync("背包训练校准",async (fight,stop)=>
            {
                using var linked=CancellationTokenSource.CreateLinkedTokenSource(stop,token);
                linked.Token.ThrowIfCancellationRequested();
                if(!Current() || Busy() || fight.GetRoutineWatcher()!=session || !fight.IsRoutineSessionIdle())
                    throw new InvalidOperationException("对局状态发生变化，已取消校准。");
                var now=session.TeamPetsSnapshot().OrderBy(p=>p.Slot).ToArray();
                if(now.Length!=6 || !now.Select(OneHpPetKey.Of).SequenceEqual(bag.OrderBy(p=>p.Slot).Select(OneHpPetKey.Of)) ||
                   now.Any(p=>p.BagHp==0) || RoutineGuard.CheckTeam(now).Blocked)
                    throw new InvalidOperationException("背包已变化或有宠物阵亡，请刷新。");
                // Same session as control pressure. The routine's finally block immediately
                // escapes its own stamped NPC encounter, even on cancellation or bad data.
                await fight.StartRoutineBattleAsync(ControlPressureNpc,linked.Token);
                var state=fight.GetRoutineBattleState();
                if(!Current() || state.MyUin!=owner || state.RivalUin!=ControlPressureNpc || state.Round!=0)
                    throw new InvalidDataException("未取得本场 NPC 战斗的开局快照。");
                result=BagMember.Calibrate(now,state);
                return ("已读取开局属性并脱战",true);
            },theaterDestination:355,onRoutineFinished:ok=>settled=ok);
            if(!settled || result==null || !Current() || session.InBattle)
                throw new InvalidOperationException(settled?"未确认本场校准结束，已停止训练。":message);
            token.ThrowIfCancellationRequested();
            return result;
        }
        _bagTraining=new BagTrainingForm(catalog,ReadBag,ReadScreen,Current,Calibrate);
        _bagTraining.Show(this);
    }
}
