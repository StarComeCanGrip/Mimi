using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using MxClient.Core.Combat;
using MxClient.UI.BattleAssistant;

namespace MxClient.UI.Controls;

internal sealed class BattleSkillEffectOverlay : Form, IThemeExcludedSurface
{
	private const int SkillCount = 4;
	private const int ReferenceWidth = 960;
	private const int ReferenceHeight = 560;
	private const int WmNcHitTest = 0x84;
	private const int HtTransparent = -1;
	private readonly Control _host;
	private readonly Form? _owner;
	private readonly string[] _skillLabels = ["", "", "", ""];
	private readonly record struct BadgeRow(string Text, Color Color);
	private readonly BadgeRow[][] _skillRows = [[], [], [], []];
	private readonly (ushort Skill, byte? Pp, int Gain)[] _longjingPp = new (ushort, byte?, int)[SkillCount];
	private (DateTime Started, uint Owner, int Index, uint Round)? _longjingLast;
	private string _myMarks = "";
	private string _rivalMarks = "";
	private string _switchLabel = "";
	private BadgeRow[] _switchRows = [];
	internal BattleWinEstimate? WinEstimate { get; private set; }

	internal Control Host => _host;

	internal BattleSkillEffectOverlay(Control host)
	{
		_host = host;
		_owner = host.FindForm();
		AutoScaleMode = AutoScaleMode.None;
		FormBorderStyle = FormBorderStyle.None;
		ShowInTaskbar = false;
		StartPosition = FormStartPosition.Manual;
		BackColor = Color.Magenta;
		TransparencyKey = Color.Magenta;
		SetStyle(ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint | ControlStyles.ResizeRedraw, true);
		host.LocationChanged += OnHostGeometryChanged;
		host.SizeChanged += OnHostGeometryChanged;
		host.VisibleChanged += OnHostVisibilityChanged;
		host.Disposed += OnHostDisposed;
		if (_owner != null && _owner != host)
		{
			_owner.LocationChanged += OnHostGeometryChanged;
			_owner.SizeChanged += OnHostGeometryChanged;
			_owner.VisibleChanged += OnHostVisibilityChanged;
		}
	}

	protected override bool ShowWithoutActivation => true;

	protected override CreateParams CreateParams
	{
		get
		{
			CreateParams parameters = base.CreateParams;
			parameters.ExStyle |= 0x20 | 0x80 | 0x08000000;
			return parameters;
		}
	}

	protected override void WndProc(ref Message message)
	{
		if (message.Msg == WmNcHitTest)
		{
			message.Result = (nint)HtTransparent;
			return;
		}
		base.WndProc(ref message);
	}

	internal void UpdateSkills(BattleState? state, bool showXiaoyu = true, bool showEnergy = true, bool showDew = true) =>
		UpdatePresentation(state, showXiaoyu, showEnergy, showDew, true, true, null);

	internal void UpdatePresentation(BattleState? state, bool showXiaoyu, bool showEnergy, bool showDew,
		bool showSword, bool showDragon, BattleAdvice? advice, CombatCatalog? adviceCatalog = null,
		BattleWinEstimate? winEstimate = null)
	{
		if (IsDisposed || Disposing) return;
		SpiritState? active = state?.MyActive;
		SpiritState? rival = state?.RivalActive;
		bool longjing = showEnergy && LongjingSkillDisplay.IsLongjing(active);
		ObserveLongjingPp(longjing ? state : null);
		bool dragon = showDragon && active != null && RuleBook.Is(active, PassiveKind.FrostDragon);
		bool sword = showSword && active != null && RuleBook.Is(active, PassiveKind.FrostSword);
		bool showSkills = active is { Died: false } && rival is { Died: false } &&
			(sword || dragon || longjing || (showXiaoyu && active.Id == 3431));
		bool changed = WinEstimate != winEstimate;
		WinEstimate = winEstimate;
		string switchLabel = "";
		if (advice is { Slot: < 0 } && state != null && state.MySpirits.Exists(pet => pet.Index == -advice.Slot && BattleAdvisor.CanEnter(state, pet)))
			switchLabel = $"★ {(advice.FromCodex ? "AI" : "本地")}{(active?.Died == true ? "阵亡补位" : "推荐换宠")} → {-advice.Slot}号 {advice.SwitchName}\n✓ {advice.Reason}";
		if (_switchLabel != switchLabel)
		{
			_switchLabel = switchLabel;
			_switchRows = switchLabel.Length == 0 ? [] : WrapRows(switchLabel, 352);
			changed = true;
		}
		for (int slot = 0; slot < SkillCount; slot++)
		{
			string label = "";
			if (showSkills && longjing)
			{
				label = LongjingSkillDisplay.GetEffectLabel(active!.SkillIds[slot], active, rival!, state!.MyLingYaGiven);
				if (_longjingPp[slot].Gain > 0)
					label = $"★ 实回+{_longjingPp[slot].Gain}PP" + (label.Length > 0 ? "\n" + label : "");
			}
			else if (showSkills)
			{
				label = dragon
					? FrostDragonSkillDisplay.GetEffectLabel(active.SkillIds[slot], active, rival!, state!.MySpirits, state.Round)
					: sword
						? FrostSwordSkillDisplay.GetEffectLabel(active.SkillIds[slot], active, rival!, state!.RivalSpirits)
						: XiaoyuSkillDisplay.GetEffectLabel(active.SkillIds[slot], active, rival!, state!.RivalSpirits);
			}
			if (active is { Died: false } && rival is { Died: false } && adviceCatalog?.Skill(active.SkillIds[slot]) is { } move &&
				AdviceGuard.For(active, move, state!.Weather.ActiveId) is { } guard)
			{
				string hint = guard.Label + (active.KnownPpAt(slot) == 0 ? "·PP耗尽" : "");
				label = hint + (label.Length == 0 ? "" : "\n" + label);
			}
			if (advice?.Slot == slot + 1 && active != null && BattleAdvisor.Available(active, slot))
			{
				string title = advice.FromCodex ? "★ AI推荐" : "★ 本地推荐";
				if (!active.KnownPpAt(slot).HasValue) title += "·PP估算";
				label = title + "\n✓ " + advice.Reason + (label.Length == 0 ? "" : "\n" + label);
			}
			if (label == _skillLabels[slot]) continue;
			_skillLabels[slot] = label;
			_skillRows[slot] = label.Length == 0 ? [] : WrapRows(label, 136);
			changed = true;
		}
		string myMarks = OverlayMarks(active, "我方", showXiaoyu, state?.MyLingYa == true, LongjingSkillDisplay.IsLongjing(rival), showEnergy, showDew, showSword, showDragon);
		string rivalMarks = OverlayMarks(rival, "对方", showXiaoyu, state?.RivalLingYa == true, longjing, showEnergy, showDew, showSword, showDragon);
		if (adviceCatalog != null && active is { Died: false } && rival is { Died: false })
		{
			myMarks += (myMarks.Length == 0 ? "我方 " : "\n") + AdviceGuard.Status(active).Replace('、', '\n');
			rivalMarks += (rivalMarks.Length == 0 ? "对方 " : "\n") + AdviceGuard.Status(rival).Replace('、', '\n');
		}
		if (!changed && _myMarks == myMarks && _rivalMarks == rivalMarks) return;
		_myMarks = myMarks;
		_rivalMarks = rivalMarks;
		SyncWindow();
		if (Visible) Invalidate();
	}

	private void ObserveLongjingPp(BattleState? state)
	{
		if (state?.MyActive is not { } pet)
		{
			_longjingLast = null;
			return;
		}
		var previous = _longjingLast;
		bool samePet = previous is { } last && last.Started == state.StartedAt && last.Owner == state.MyUin &&
			last.Index == pet.Index && state.Round >= last.Round && state.Round - last.Round <= 1;
		for (int slot = 0; slot < SkillCount; slot++)
		{
			var old = _longjingPp[slot];
			ushort skill = pet.SkillIds[slot];
			byte? pp = pet.KnownPpAt(slot);
			int gain = 0;
			if (samePet && skill != 0 && old.Skill == skill)
			{
				if (previous?.Round == state.Round) gain = old.Gain;
				if (pp > old.Pp) gain += pp.Value - old.Pp.Value;
			}
			_longjingPp[slot] = (skill, pp, gain);
		}
		_longjingLast = (state.StartedAt, state.MyUin, pet.Index, state.Round);
	}

	private static string OverlayMarks(SpiritState? pet, string side, bool showXiaoyu, bool hasBud, bool facingLongjing, bool showEnergy, bool showDew, bool showSword, bool showDragon)
	{
		if (pet is not { Died: false }) return "";
		string marks = "";
		if (showDragon && RuleBook.Is(pet, PassiveKind.FrostDragon))
		{
			marks = $"霜契{pet.FrostPact}/15 冰霜{(pet.FrostDragonIceFrost ? "有" : "无")}";
			string loop = FrostDragonSkillDisplay.LoopHint(pet, true);
			if (loop.Length > 0) marks += "\n" + loop;
		}
		else if (showSword && (RuleBook.Is(pet, PassiveKind.FrostSword) || pet.FrostSwordQi > 0 || pet.FrostSwordIntent > 0))
			marks = $"剑气{pet.FrostSwordQi}/6  剑意{pet.FrostSwordIntent}/6";
		if (showXiaoyu && XiaoyuSkillDisplay.Clothing(pet) is { Length: > 0 } clothes)
			marks += (marks.Length > 0 ? "\n" : "") + clothes;
		string resources = LongjingSkillDisplay.Marks(pet, hasBud, facingLongjing, showEnergy, showDew);
		if (resources.Length > 0) marks += (marks.Length > 0 ? "\n" : "") + resources;
		return marks.Length > 0 ? $"{side}  {marks}" : "";
	}

	private static string Marks(SpiritState? pet, string side) => pet is { Died: false }
		? $"{side}  剑气{pet.FrostSwordQi}/6  剑意{pet.FrostSwordIntent}/6" : "";

	private bool HasContent() => WinEstimate.HasValue || _myMarks.Length != 0 || _rivalMarks.Length != 0 ||
		_switchRows.Length != 0 || Array.Exists(_skillLabels, static label => label.Length > 0);

	private void SyncWindow()
	{
		if (IsDisposed || Disposing) return;
		if (_host.IsDisposed || _host.Disposing || _owner == null || _owner.IsDisposed || _owner.Disposing ||
			!_host.Visible || !_owner.Visible || _owner.WindowState == FormWindowState.Minimized ||
			_host.FindForm() != _owner || !HasContent())
		{
			if (Visible) Hide();
			return;
		}
		Rectangle bounds = _host.RectangleToScreen(_host.ClientRectangle);
		if (bounds.Width <= 0 || bounds.Height <= 0)
		{
			if (Visible) Hide();
			return;
		}
		if (bounds != Bounds) Bounds = bounds;
		if (!Visible) Show(_owner);
	}

	private void OnHostGeometryChanged(object? sender, EventArgs args) => SyncWindow();
	private void OnHostVisibilityChanged(object? sender, EventArgs args) => SyncWindow();
	private void OnHostDisposed(object? sender, EventArgs args) => Dispose();

	protected override void OnPaint(PaintEventArgs args)
	{
		base.OnPaint(args);
		if (!HasContent()) return;
		float sx = ClientSize.Width / (float)ReferenceWidth;
		float sy = ClientSize.Height / (float)ReferenceHeight;
		if (WinEstimate is { } estimate)
			BattleWinBar.Draw(args.Graphics, estimate, ClientSize.Width / 2f, 8 * sy, 1.15f * Math.Min(sx, sy), false);
		if (_switchRows.Length > 0)
			DrawBadge(args.Graphics, ScaleRect(296, 82, 664, 90 + 16 * _switchRows.Length, sx, sy), _switchRows, Color.Gold, sx);
		for (int slot = 0; slot < SkillCount; slot++)
		{
			BadgeRow[] rows = _skillRows[slot];
			if (rows.Length == 0) continue;
			int center = 272 + slot * 148;
			int height = 8 + rows.Length * 15;
			int top = Math.Max(8, 460 - height);
			var bounds = Rectangle.FromLTRB((int)((center - 71) * sx), (int)(top * sy), (int)((center + 71) * sx), (int)(460 * sy));
			DrawBadge(args.Graphics, bounds, rows, Color.FromArgb(102, 210, 255), sx);
		}
		DrawMarks(_myMarks, 20, 195, Color.Aquamarine);
		DrawMarks(_rivalMarks, 791, 958, Color.LightSalmon);

		void DrawMarks(string text, int left, int right, Color accent)
		{
			if (text.Length == 0) return;
			var rows = Array.ConvertAll(text.Split('\n'), line => new BadgeRow(line, SkillCondition.TextColor(line)));
			DrawBadge(args.Graphics, ScaleRect(left, 376, right, 384 + 16 * rows.Length, sx, sy), rows, accent, sx);
		}
	}

	private static BadgeRow[] WrapRows(string text, int maxWidth)
	{
		using var font = new Font("Microsoft YaHei UI", 12f, FontStyle.Bold, GraphicsUnit.Pixel);
		List<BadgeRow> rows = [];
		foreach (string line in text.Split('\n'))
		{
			Color color = SkillCondition.TextColor(line);
			if (line.Length == 0)
			{
				rows.Add(new BadgeRow("", color));
				continue;
			}
			string current = "";
			foreach (char character in line)
			{
				string candidate = current + character;
				if (current.Length > 0 && TextRenderer.MeasureText(candidate, font, new Size(1000, 1000), TextFormatFlags.NoPadding).Width > maxWidth)
				{
					rows.Add(new BadgeRow(current, color));
					current = character.ToString();
				}
				else
				{
					current = candidate;
				}
			}
			if (current.Length > 0) rows.Add(new BadgeRow(current, color));
		}
		return rows.ToArray();
	}

	private static Rectangle ScaleRect(int left, int top, int right, int bottom, float sx, float sy) =>
		Rectangle.FromLTRB((int)(left * sx), (int)(top * sy), (int)(right * sx), (int)(bottom * sy));

	private static void DrawBadge(Graphics graphics, Rectangle bounds, BadgeRow[] rows, Color accent, float scale)
	{
		using var background = new SolidBrush(Color.FromArgb(13, 39, 72));
		using var border = new Pen(accent, Math.Max(1f, scale));
		using var font = new Font("Microsoft YaHei UI", Math.Max(9f, scale * 12f), FontStyle.Bold, GraphicsUnit.Pixel);
		graphics.FillRectangle(background, bounds);
		graphics.DrawRectangle(border, bounds.X, bounds.Y, Math.Max(1, bounds.Width - 1), Math.Max(1, bounds.Height - 1));
		int padding = Math.Max(2, (int)Math.Round(2 * scale));
		for (int row = 0; row < rows.Length; row++)
		{
			int top = bounds.Top + padding + (int)Math.Round((bounds.Height - 2 * padding) * row / (double)rows.Length);
			int bottom = bounds.Top + padding + (int)Math.Round((bounds.Height - 2 * padding) * (row + 1) / (double)rows.Length);
			var rowBounds = Rectangle.FromLTRB(bounds.Left + 1, top, bounds.Right - 1, bottom);
			Color color = rows[row].Color;
			if (color.IsEmpty) color = rows.Length == 1 ? accent : row == 0 ? Color.FromArgb(255, 222, 115) : Color.White;
			TextRenderer.DrawText(graphics, rows[row].Text, font, rowBounds, color,
				TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPadding);
		}
	}
	protected override void Dispose(bool disposing)
	{
		if (disposing)
		{
			_host.LocationChanged -= OnHostGeometryChanged;
			_host.SizeChanged -= OnHostGeometryChanged;
			_host.VisibleChanged -= OnHostVisibilityChanged;
			_host.Disposed -= OnHostDisposed;
			if (_owner != null && _owner != _host)
			{
				_owner.LocationChanged -= OnHostGeometryChanged;
				_owner.SizeChanged -= OnHostGeometryChanged;
				_owner.VisibleChanged -= OnHostVisibilityChanged;
			}
		}
		base.Dispose(disposing);
	}
}
