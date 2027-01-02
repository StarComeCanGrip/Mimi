namespace MxClient.Core.Combat;

internal static class HardControl
{
    // 恐惧、催眠和沉睡最多停四次。冰冻没有此上限，1 表示本次行动被拦截。
    internal const int Duration=4;
    internal static int Window(byte status)=>status==4?1:Duration;
    internal static bool DeepSleepMove(CombatSkill? move)=>move!=null &&
        (move.Id is 1948 or 3423 or 3424 or 3493 || move.Description.Contains("沉睡对手") ||
         move.Description.Contains("使对手进入沉睡"));
    internal static bool IsHard(byte id) => id is 1 or 4 or 8;
    // Under Mirage a sleep icon is pending until the opponent acts. A faster
    // cleanse is legal. Freeze and fear still deny the command immediately.
    internal static bool PendingSleep(BattleState state,SpiritState pet) =>
        state.Weather.ActiveId==19 && pet.Buffs.Exists(b=>b.Id==1) && !pet.Buffs.Exists(b=>b.Id is 4 or 8);
    internal static bool StopsCommand(BattleState state,SpiritState pet) => Active(pet) && !PendingSleep(state,pet);
    internal static bool Active(SpiritState pet) => pet.Buffs.Exists(b=>IsHard(b.Id));
}

internal sealed partial class BattleSimulation
{
    // Kind 1 fear, 2 sleep, 3 deep sleep, 4 freeze. The counter is an upper
    // bound on missed actions, never a future random draw. Freeze is uncapped.
    internal (int Kind,int Left,bool Pending) ControlReading(SpiritState p)
    {
        ref var fx=ref Fx(p);
        foreach(var b in p.Buffs)
        {
            if(b.Id==4)return (4,0,false);
            if(b.Id is not (1 or 8))continue;
            return (b.Id==8?1:fx.DeepSleep?3:2,System.Math.Clamp(fx.ControlLeft,0,HardControl.Duration),
                b.Id==1 && !fx.DeepSleep && fx.ControlLeft==0 && HardControl.PendingSleep(State,p));
        }
        return default;
    }

    // Offline paired ablation only. Keep wake-on-hit and immunity unchanged.
    internal bool AuditFourStops {get;set;}
    private void ReleaseControl(SpiritState pet,byte status,string reason)
    {
        if(pet.Buffs.RemoveAll(b=>b.Id==status)==0)return;
        ref var fx=ref Fx(pet);
        fx.ControlLeft=0;
        fx.DeepSleep=false;
        log?.Add((pet==Mine?"我":"敌")+reason);
    }

    private void WakeOnPower(SpiritState target,SpiritState source)
    {
        if(target.Buffs.Count==0)return;
        if(!Fx(target).DeepSleep && target.Buffs.Exists(b=>b.Id==1))
            ReleaseControl(target,1,"受威力伤害解除催眠");
        if(target.Buffs.Exists(b=>b.Id==4) && (Element(source,2) || Element(source,19)))
            ReleaseControl(target,4,"受火系或神火系宠物威力伤害解冻");
    }

    // 首次冰冻可以放行已提交的后手指令。其余判定在下一次选招前预先结算，
    // 让搜索和自博弈看到正确的合法动作，补位、重复查询和复制棋盘均不重抽。
    private void TryThaw(SpiritState pet,bool immediate)
    {
        if(AuditFourStops || pet.Died || Fx(pet).ControlLeft==0 || !pet.Buffs.Exists(b=>b.Id==4))return;
        bool thaw=line.RecordedAccuracy ? immediate && turn==1 && line.AuditInstantThaw :
            ArenaRoll(pet,10,RollKind.Thaw);
        if(thaw)ReleaseControl(pet,4,immediate?"冰冻秒解":"下回合解冻");
    }

    private void PrepareControl(SpiritState pet)
    {
        ref var fx=ref Fx(pet);
        if(AuditFourStops || pet.Died || fx.ControlLeft==0)return;
        if(pet.Buffs.Exists(b=>b.Id==4))TryThaw(pet,false);
        else if(fx.ControlLeft<HardControl.Duration && !line.RecordedAccuracy &&
            ArenaRoll(pet,50,RollKind.Recover))
        {
            bool fear=pet.Buffs.Exists(b=>b.Id==8);
            ReleaseControl(pet,fear?(byte)8:(byte)1,fear?"下回合解除恐惧":fx.DeepSleep?"下回合解除沉睡":"下回合解除催眠");
        }
    }
}
