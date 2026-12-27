using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using MxClient.Core.Combat;
using MxClient.UI.Layout;
using MxClient.UI.Theming;

namespace MxClient.UI.Recovered;

internal sealed partial class BanPickForm : ClientSurfaceForm
{
    private sealed record BanPickPetOption(int Id, string Name, bool Header = false)
    {
        public override string ToString() => Header ? Name : $"{Name} ({Id})";
    }

    private static readonly Color Red = Color.FromArgb(192, 57, 43);
    private static readonly Color Blue = Color.FromArgb(44, 111, 175);
    private readonly ToolTip _tip = ThemedToolTips.pIXDsYlKFw(new ToolTip());
    private readonly bool _solo;
    private readonly bool _sideA;
    private readonly IReadOnlyList<(int Id, string Name)> _pool;
    private readonly Dictionary<int, string> _names;
    private readonly Func<int, Action, string?> _iconPath;
    private readonly Dictionary<string, Image?> _images = new();
    private readonly TextBox _search = new() { PlaceholderText = "搜名字或编号" };
    private readonly ListBox _list = new()
    {
        DrawMode = DrawMode.OwnerDrawFixed, ItemHeight = 40, IntegralHeight = false, BorderStyle = BorderStyle.FixedSingle
    };
    private readonly Button _confirm = new() { Height = 34, FlatStyle = FlatStyle.Flat };
    private readonly Button _cancel = new() { Text = "取消 BP", Height = 34, FlatStyle = FlatStyle.Flat };
    private readonly Timer _timer = new() { Interval = 1000 };
    private readonly Font _headerFont;
    private readonly Font _titleFont;
    private readonly Font _sideFont;
    private readonly Font _smallFont;
    private readonly Font _numberFont;
    private readonly Font _magicFont;
    private int _hoverIndex = -1;
    private long _stepStarted;
    private bool _cancelled;
    private string _message = "";

    public RecruitBoard Board { get; }
    public Func<RecruitMsg, int, bool>? SendChoice { get; set; }
    public event Action<string>? Cancelled;
    public event Action<IReadOnlyList<int>>? Completed;

    private bool CanChoose => !_cancelled && !Board.Done && (_solo || Board.TurnIsA == _sideA);
    private int RemainingSeconds => RecruitBoard.StepSeconds - (int)((Environment.TickCount64 - _stepStarted) / 1000);
    private Color TurnColor => Board.Done ? Color.Gray : Board.TurnIsA ? Red : Blue;

    public BanPickForm(IReadOnlyList<(int Id, string Name)> pool, bool solo, bool sideA, string title,
        Func<int, Action, string?> iconPath, bool magicMode = false)
    {
        Board = new RecruitBoard { MagicMode = magicMode };
        _pool = pool;
        _names = pool.GroupBy(pet => pet.Id).ToDictionary(group => group.Key, group => group.First().Name);
        _solo = solo;
        _sideA = sideA;
        _iconPath = iconPath;
        Text = title;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        Font = new Font("Microsoft YaHei UI", 9f);
        _headerFont = new Font(Font, FontStyle.Bold);
        _titleFont = new Font(Font.FontFamily, 12f, FontStyle.Bold);
        _sideFont = new Font(Font.FontFamily, 11f, FontStyle.Bold);
        _smallFont = new Font(Font.FontFamily, 7.5f);
        _numberFont = new Font(Font.FontFamily, 7f);
        _magicFont = new Font(Font.FontFamily, 9.5f, FontStyle.Bold);
        DoubleBuffered = true;
        ClientSize = new Size(724, 552);
        _search.SetBounds(212, 56, 300, 26);
        _list.SetBounds(212, 88, 300, 404);
        _confirm.SetBounds(212, 504, 146, 34);
        _cancel.SetBounds(366, 504, 146, 34);
        Controls.AddRange(new Control[] { _search, _list, _confirm, _cancel });
        _search.TextChanged += (_, _) => FilterPool();
        _list.DrawItem += DrawOption;
        _list.DoubleClick += (_, _) => ConfirmSelection();
        _list.MouseMove += (_, args) => UpdateTip(_list.IndexFromPoint(args.Location));
        _confirm.Click += (_, _) => ConfirmSelection();
        _cancel.Click += (_, _) => CancelDraft("你取消了 BP");
        _timer.Tick += (_, _) =>
        {
            if (RemainingSeconds <= 0) CancelDraft("这一步超过 60 秒，BP 自动取消");
            else Invalidate(new Rectangle(0, 0, ClientSize.Width, 48));
        };
        FormClosing += (_, _) => { if (!Board.Done) CancelDraft("你关闭了 BP 窗口", close: false); };
        UiScaleManager.GSPyFdn57jA(this, UiScaleManager.j2hyFnuv4WA);
        ClientThemeManager.j9Ey0EZQ9HN(this);
        _timer.Start();
        Advance();
    }

    public string? ApplyRemote(RecruitMsg kind, int id)
    {
        if (_cancelled || IsDisposed || Disposing) return "BP 已经结束";
        string? error = Board.Apply(!_sideA, kind, id);
        if (error == null) Advance();
        return error;
    }

    public void CloseFromPeer(string reason)
    {
        if (_cancelled || IsDisposed || Disposing) return;
        _timer.Stop();
        _cancelled = true;
        _message = reason;
        Close();
    }

    private void ConfirmSelection()
    {
        if (!CanChoose || _list.SelectedItem is not BanPickPetOption { Header: false } pet) return;
        var kind = Board.IsBanPhase ? RecruitMsg.Ban : RecruitMsg.Pick;
        string? error = Board.Apply(_solo ? Board.TurnIsA : _sideA, kind, pet.Id);
        if (error != null)
        {
            _message = error;
            Invalidate();
            return;
        }
        if (!_solo && SendChoice?.Invoke(kind, pet.Id) == false)
        {
            CancelDraft("暗号没发出去（不在场景里或正在对战），BP 已取消");
            return;
        }
        if (!_cancelled && !IsDisposed && !Disposing) Advance();
    }

    private void Advance()
    {
        _stepStarted = Environment.TickCount64;
        _message = "";
        _confirm.Enabled = CanChoose;
        _confirm.Text = Board.Done ? "已完成" : Board.IsBanPhase ? "禁用" : "选择";
        _confirm.BackColor = CanChoose ? TurnColor : SystemColors.Control;
        _confirm.ForeColor = CanChoose ? Color.White : SystemColors.GrayText;
        FilterPool();
        Invalidate();
        if (!Board.Done) return;
        _timer.Stop();
        Completed?.Invoke((_solo || _sideA ? Board.PickA : Board.PickB).ToList());
    }

    private void CancelDraft(string reason, bool close = true)
    {
        if (_cancelled || IsDisposed || Disposing) return;
        _timer.Stop();
        _cancelled = true;
        Cancelled?.Invoke(reason);
        if (close && !IsDisposed && !Disposing) Close();
    }

    private void UpdateTip(int index)
    {
        if (index == _hoverIndex) return;
        _hoverIndex = index;
        string? error = index >= 0 && index < _list.Items.Count && _list.Items[index] is BanPickPetOption { Header: false } pet
            ? Board.Check(Board.TurnIsA, pet.Id) : null;
        _tip.SetToolTip(_list, error ?? "");
    }

    private void FilterPool()
    {
        string query = _search.Text.Trim();
        bool Matches(int id, string name) => !Board.Used(id) && (query.Length == 0 ||
            name.Contains(query, StringComparison.OrdinalIgnoreCase) || id.ToString().Contains(query));
        int? previous = (_list.SelectedItem as BanPickPetOption)?.Id;
        var common = RecruitBoard.Common.Where(id => _names.TryGetValue(id, out var name) && Matches(id, name)).ToArray();
        var commonSet = common.ToHashSet();
        var others = _pool.Where(pet => !commonSet.Contains(pet.Id) && Matches(pet.Id, pet.Name)).ToList();
        _list.BeginUpdate();
        try
        {
            UpdateTip(-1);
            _list.Items.Clear();
            if (common.Length > 0)
            {
                string suffix = Board.MagicMode ? "　· 色块数字 = 魔力" : "";
                _list.Items.Add(new BanPickPetOption(0, $"常用（天梯常见 {common.Length} 只）" + suffix, true));
                foreach (int id in common) _list.Items.Add(new BanPickPetOption(id, _names[id]));
            }
            if (others.Count > 0)
            {
                _list.Items.Add(new BanPickPetOption(0, $"全部（编号 {RecruitBoard.MinId}~{RecruitBoard.MaxId}）", true));
                foreach (var pet in others) _list.Items.Add(new BanPickPetOption(pet.Id, pet.Name));
            }
            if (previous.HasValue)
                _list.SelectedItem = _list.Items.Cast<BanPickPetOption>().FirstOrDefault(pet => !pet.Header && pet.Id == previous);
        }
        finally { _list.EndUpdate(); }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _timer.Dispose();
            _tip.Dispose();
            _headerFont.Dispose();
            _titleFont.Dispose();
            _sideFont.Dispose();
            _smallFont.Dispose();
            _numberFont.Dispose();
            _magicFont.Dispose();
            foreach (var image in _images.Values) image?.Dispose();
            _images.Clear();
        }
        base.Dispose(disposing);
    }
}
