using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using MxClient.Core.Net.Recovered;
using System;
using System.Threading;
using System.Threading.Tasks;
using MxClient.Core;
using MxClient.Core.Diag;
using MxClient.Core.Server.Recovered;
using MxClient.Core.Sniff;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private async Task CalibrateOnlineAsync()
    {
        if (_calibratingOnlineTime)
            return;
        if (!IsRoutineRunning() && !C6SUb93R86())
        {
            BattleWatcher watcher = _battleWatcher;
            if (watcher != null && watcher.CanInject && !watcher.InBattle && watcher.MatchRequestAt == 0L)
            {
                LoginTicket login = YxwUjXNJWl;
                if ((object)login != null)
                {
                    _calibratingOnlineTime = true;
                    DateTime previousLoginTime = eR5t3cpcZe;
                    long sceneRevision = watcher.SceneRevision;
                    uint playerId = watcher.MyUin;
                    try
                    {
                        uint? onlineSeconds = await watcher.QueryOnlineSecondsAsync();
                        if (!IsDisposed && watcher == _battleWatcher && (object)login == YxwUjXNJWl
                            && previousLoginTime == eR5t3cpcZe && sceneRevision == watcher.SceneRevision
                            && playerId == watcher.MyUin && !C6SUb93R86() && watcher.SceneReady)
                        {
                            if (onlineSeconds.HasValue)
                            {
                                uint seconds = onlineSeconds.GetValueOrDefault();
                                eR5t3cpcZe = DateTime.Now.AddSeconds(-(long)seconds);
                                Invalidate(WL9ZY35OdR());
                                TimeSpan duration = TimeSpan.FromSeconds(seconds);
                                TheaterTrace.Note($"online-calibrated scene={watcher.Scene} seconds={seconds}");
                                SetStatus($"在线时长已校准：服务端 {(int)duration.TotalHours:D2}:{duration.Minutes:D2}:{duration.Seconds:D2}（场景 {watcher.Scene}）");
                            }
                            else
                            {
                                SetStatus("校准在线：游戏服务器未返回有效时长");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        if (!IsDisposed)
                            SetStatus("校准在线失败：" + ex.Message);
                    }
                    finally
                    {
                        _calibratingOnlineTime = false;
                    }
                    return;
                }
            }
        }
        SetStatus("校准在线：请进入游戏场景并结束当前对战或操作后再试");
    }

    private async Task RevokeHuiyingAsync()
    {
        if (_huiyingChangeInProgress)
            return;
        uint playerId = GetCurrentReplayAccount();
        if (playerId == 0)
            return;
        _huiyingChangeInProgress = true;
        try
        {
            await HuiyingApiClient.QITyA7y4oT8(playerId, GQxCiNQGNm?.Token ?? CancellationToken.None);
            if (playerId == GetCurrentReplayAccount())
            {
                cyRCIyU5o9?.Close();
                YpyCekxsWw?.NB0NJWX5dG("当前账号的手机配对已全部撤销。");
            }
        }
        catch (Exception ex)
        {
            if (playerId == GetCurrentReplayAccount() && !IsDisposed)
                YpyCekxsWw?.NB0NJWX5dG(ex.Message);
        }
        finally
        {
            _huiyingChangeInProgress = false;
        }
    }

    private async Task<string> QueryRoomsAsync(CancellationToken cancellationToken)
    {
        if (C6SUb93R86())
            return "请在对局或回放结束后查询房间。";
        BattleWatcher initialWatcher = _battleWatcher;
        if (initialWatcher != null && initialWatcher.InBattle)
            return "请在对局或回放结束后查询房间。";
        BattleWatcher watcher = _battleWatcher;
        if (watcher == null)
            return "请先登录游戏后再查询房间。";
        LoginTicket login = YxwUjXNJWl;
        if ((object)login == null)
            return "请先登录游戏后再查询房间。";
        uint playerId = GetCurrentReplayAccount();
        if (playerId == 0)
            return "游戏账号还未就绪，请进入房间后再试。";
        byte[] ticket = watcher.GetQueryObservations().VJfyQFbLl1P(playerId);
        if (ticket == null && login.AngelKey.Length == 64 && login.AngelKey.All(char.IsAsciiHexDigit))
            ticket = Encoding.ASCII.GetBytes(login.AngelKey);
        if (ticket == null)
            return "游戏票据还未就绪，请进入房间后再试。";
        IReadOnlyList<LiveProto.DirEntry> rooms;
        try
        {
            rooms = await GameDirectoryClient.OG1yjOeeVUd(playerId, ticket, cancellationToken);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested
            && (ex is SocketException || ex is IOException || ex is InvalidDataException || ex is OperationCanceledException))
        {
            return (object)YxwUjXNJWl != login ? "游戏账号已切换，请重新查询房间。"
                : "官方房间目录暂未返回结果，请稍后再试。";
        }
        finally
        {
            Array.Clear(ticket);
        }
        if ((object)YxwUjXNJWl != login)
            return "游戏账号已切换，请重新查询房间。";
        if (rooms.Count == 0)
            return "房间目录没有返回可用房间。";
        LiveProto.DirEntry busiest = rooms.MaxBy(room => room.Online);
        LiveProto.DirEntry quietest = rooms.MinBy(room => room.Online);
        return $"总在线人数  {rooms.Sum(room => room.Online):N0} 人\r\n人数最多  {busiest.RoomId} 区（{busiest.Online} 人）\r\n人数最少  {quietest.RoomId} 区（{quietest.Online} 人）";
    }
}
