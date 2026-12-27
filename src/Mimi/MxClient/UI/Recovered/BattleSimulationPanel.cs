using System;
using System.Drawing;
using System.Windows.Forms;
using MxClient.UI.Controls;

namespace MxClient.UI.Recovered;

internal sealed class BattleSimulationPanel : ScalableFeaturePanel
{
    private readonly ThemedCheckBox _vip;
    private readonly ThemedCheckBox _flight;
    private readonly ThemedCheckBox _simulation;
    private readonly ThemedCheckBox _movement;
    private readonly NumericUpDown _boss;
    private int _animationMask;
    private bool _synchronizing;

    public event Action? SkyCityRequested;
    public event Action<uint>? BossChanged;
    public event Action? ReturnToSceneRequested;
    public event Action? OnlineTimeCalibrationRequested;
    public event Action? DisconnectRequested;
    public event Action<bool>? VipImitationChanged;
    public event Action<bool>? FlightChanged;
    public event Action<bool>? VirtualMovementChanged;
    public event Action<int>? AnimationMaskChanged;
    public event Action<bool>? AutoContinueMatchChanged;

    public BattleSimulationPanel(Action<string>? status, bool vip, int animationMask = 0, bool continueMatch = false, bool movement = false)
        : base(status)
    {
        gmvyHqreSFH(6, 78, "模拟对战");
        _simulation = NkMyHBaHgte("勾选启用", 12, 30, 68, false, _ => PublishBoss(),
            "启用后前往天空城，手动点击小火龙发起所填 BOSS 的对战。");
        _boss = new NumericUpDown
        {
            Minimum = 1, Maximum = 999999, Value = 117000,
            Font = q3SyHR9l8vm, AccessibleName = "BOSS 编号"
        };
        _boss.SetBounds(12, 65, 66, 22);
        oX4yHQyw1ki.SetToolTip(_boss, "BOSS 编号，可直接输入");
        _boss.ValueChanged += (_, _) => { if (_simulation.Checked) PublishBoss(); };
        Controls.Add(_boss);
        qx8yHZetLKV("天空城Go", 12, 100, 66, () => SkyCityRequested?.Invoke(), "跳到天空城（场景 20）");

        _animationMask = animationMask;
        AddAnimationOptions();
        gmvyHqreSFH(366, 170, "游戏选项");
        _movement = NkMyHBaHgte("虚空位移", 374, 30, 78, movement,
            enabled => { if (!_synchronizing) VirtualMovementChanged?.Invoke(enabled); }, "停止同步自己的普通走动，取消后恢复同步。");
        NkMyHBaHgte("定格状态", 454, 30, 78, false, null, "尚未核实定格对象和安全解除方法，暂不可用。");
        _vip = NkMyHBaHgte("模仿会员", 374, 65, 78, vip,
            enabled => { if (!_synchronizing) VipImitationChanged?.Invoke(enabled); },
            "和「基础设置 → 模仿会员」是同一个开关：本地显示 VIP（只改下行包，服务器无感）");
        NkMyHBaHgte("自续匹配", 454, 65, 78, continueMatch, enabled => AutoContinueMatchChanged?.Invoke(enabled),
            "手动开始天梯、巅峰或系别匹配后，遇到匹配超时或匹配不到时继续排同一模式，取消匹配即停止。");
        _flight = NkMyHBaHgte("仿真飞行", 374, 100, 78, false, enabled => { if (!_synchronizing) FlightChanged?.Invoke(enabled); },
            "勾选飞行，取消落地；按当前角色实际状态显示。需模仿会员且处于空闲场景。");
        _flight.Enabled = false;
        NkMyHBaHgte("体验改进", 454, 100, 78, true, null, "默认启用");
        AddCommonActions();
    }

    private void AddAnimationOptions()
    {
        gmvyHqreSFH(90, 270, "动画屏蔽");
        AddAnimation("经验增加", 98, 30, 1, "屏蔽经验升级通知（保留计数助手的原始数据）");
        NkMyHBaHgte("好友申请", 184, 30, 82, false, null);
        AddAnimation("暴击特效", 270, 30, 8, "隐藏游戏内暴击特效，伤害与播报仍按实际结算");
        AddAnimation("天赋改造", 98, 65, 2, "不弹天赋改造的动画（只改交给游戏的下行包）");
        AddAnimation("强化升降", 184, 65, 16, "隐藏游戏内出招造成的强化升降表现，计数助手仍按实际结算");
        NkMyHBaHgte("阻止定格", 270, 65, 82, false, null);
        AddAnimation("人物交互", 98, 100, 4, "场景里看不到别的玩家（进出、走动都不显示），只剩自己；不影响对战邀请");
        NkMyHBaHgte("天梯奖励", 184, 100, 82, false, null);
        NkMyHBaHgte("敬请期待", 270, 100, 82, false, null, "敬请期待");
    }

    private void AddAnimation(string label, int left, int top, int mask, string hint)
    {
        NkMyHBaHgte(label, left, top, 82, (_animationMask & mask) != 0, enabled =>
        {
            _animationMask = enabled ? _animationMask | mask : _animationMask & ~mask;
            AnimationMaskChanged?.Invoke(_animationMask);
        }, hint);
    }

    private void AddCommonActions()
    {
        const int left = 542;
        gmvyHqreSFH(left, 307, "常用功能");
        qx8yHZetLKV("校准在线", left + 10, 30, 90, () => OnlineTimeCalibrationRequested?.Invoke(), "从游戏服务器读取在线时长，校准标题栏。");
        qx8yHZetLKV("返回场景", left + 10, 65, 90, () => ReturnToSceneRequested?.Invoke(), "回到进剧院 / 跳图之前的那张地图（战斗中不跳）");
        uc1yHUavaqV(left + 10, 100, 90);
        qx8yHZetLKV("断开连接", left + 108, 100, 90, () => DisconnectRequested?.Invoke(), "断开当前游戏房间连接，保留登录状态。");
        BnCyHvJeOAn("灰色的项悬停看原因", left + 206, 30, 96, Color.FromArgb(160, 160, 160), q3SyHR9l8vm);
    }

    private void PublishBoss()
    {
        if (!_synchronizing) BossChanged?.Invoke(_simulation.Checked ? (uint)_boss.Value : 0u);
    }

    private void Synchronize(ThemedCheckBox option, bool value)
    {
        if (option.Checked == value) return;
        bool previous = _synchronizing;
        _synchronizing = true;
        try { option.Checked = value; }
        finally { _synchronizing = previous; }
    }

    public void SetVipImitation(bool enabled) => Synchronize(_vip, enabled);
    public void SetVirtualMovement(bool enabled) => Synchronize(_movement, enabled);
    internal void ResetSimulation() => Synchronize(_simulation, false);

    public void SetFlightState(bool? flying, bool available)
    {
        Synchronize(_flight, flying == true);
        _flight.Enabled = flying.HasValue && available;
        string hint = !flying.HasValue ? "未读取到当前角色的飞行状态，请进入场景并使用新桥后重新打开。"
            : available ? "勾选飞行，取消落地；只改变自己的本地显示。" : "当前飞行状态已同步；请等对战、匹配或操作结束后再切换。需开启模仿会员。";
        oX4yHQyw1ki.SetToolTip(_flight, hint);
    }
}
