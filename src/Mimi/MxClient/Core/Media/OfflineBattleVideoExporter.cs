using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Threading;
using MxClient.Core.Combat;
using MxClient.Core.Replay;

namespace MxClient.Core.Media;

public sealed record BattleVideoExportResult(int Frames, int Fps, uint Rounds, int SourceDurationMs, int Scenes);

/// <summary>Render recorded battle states directly; no game window or network connection is used.</summary>
public static class OfflineBattleVideoExporter
{
    private sealed record Scene(int Time, BattleState State, string[] Lines);
    private const int Width = 1280, Height = 720, Fps = 24;

    public static BattleVideoExportResult Export(string recording, string destination, CombatCatalog catalog,
        string iconDirectory, CancellationToken cancellation, Action<int>? progress = null)
    {
        var plan = ReplayPlan.Load(recording);
        int start = plan.FirstStart();
        if (start < 0) throw new InvalidDataException("录像缺少开场数据");
        var replay = new BattleReplay { Catalog = catalog };
        long clock = 0;
        replay.Clock = () => clock;
        var scenes = new List<Scene>();
        int origin = plan.Steps[start].Ts;
        bool finished = false;
        for (int i = start; i < plan.Steps.Count; i++)
        {
            cancellation.ThrowIfCancellationRequested();
            var step = plan.Steps[i];
            if (i > start && step.Cmd == ReplayPlan.CmdStart) break;
            clock = step.Ts - origin;
            replay.Feed(step.Cmd, step.Body);
            if (step.Cmd is not (720897 or 720900 or 720903)) continue;
            var snapshot = replay.Snapshot ?? throw new InvalidDataException("无法恢复战斗状态");
            scenes.Add(new Scene((int)clock, snapshot.State, replay.Broadcast.Lines.TakeLast(6).ToArray()));
            if (!replay.InBattle)
            {
                finished = true;
                break;
            }
        }
        if (!finished) throw new InvalidDataException("录像缺少完整终局，不能导出为完整对战");
        if (scenes.Zip(scenes.Skip(1)).Any(pair => pair.First.Time > pair.Second.Time))
            throw new InvalidDataException("录像时间顺序异常");

        using var painter = new BattleVideoPainter(catalog, iconDirectory, scenes[0].State);
        using var bitmap = new Bitmap(Width, Height, PixelFormat.Format32bppArgb);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
        using var writer = new FfmpegVideoWriter(destination, Fps, Width, Height, Width, Height);
        int duration = scenes[^1].Time + 4000;
        int frames = (int)Math.Ceiling(duration * Fps / 1000.0);
        int sceneIndex = 0, lastProgress = -1;
        for (int frame = 0; frame < frames; frame++)
        {
            cancellation.ThrowIfCancellationRequested();
            int time = frame * 1000 / Fps;
            while (sceneIndex + 1 < scenes.Count && scenes[sceneIndex + 1].Time <= time) sceneIndex++;
            painter.Draw(graphics, scenes[sceneIndex], scenes[Math.Max(0, sceneIndex - 1)], time, duration, scenes[^1].State.Round);
            writer.WriteFrame(bitmap);
            int percent = (frame + 1) * 100 / frames;
            if (percent != lastProgress) { progress?.Invoke(percent); lastProgress = percent; }
        }
        writer.Complete();
        return new BattleVideoExportResult(frames, Fps, scenes[^1].State.Round, scenes[^1].Time, scenes.Count);
    }

    private sealed class BattleVideoPainter : IDisposable
    {
        private readonly CombatCatalog catalog;
        private readonly Dictionary<uint, Image> icons = new();
        private readonly Font title = new("Microsoft YaHei UI", 22, FontStyle.Bold, GraphicsUnit.Pixel);
        private readonly Font body = new("Microsoft YaHei UI", 18, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font small = new("Microsoft YaHei UI", 14, FontStyle.Regular, GraphicsUnit.Pixel);
        private readonly Font big = new("Microsoft YaHei UI", 32, FontStyle.Bold, GraphicsUnit.Pixel);
        private readonly Color blue = Color.FromArgb(103, 199, 255), coral = Color.FromArgb(255, 152, 137);

        internal BattleVideoPainter(CombatCatalog catalog, string directory, BattleState opening)
        {
            this.catalog = catalog;
            foreach (uint id in opening.MySpirits.Concat(opening.RivalSpirits).Select(p => p.Id).Distinct())
            {
                string filename = Path.GetFileName(catalog.Spirit(id)?.IconSrc ?? "");
                string path = Path.Combine(directory, filename);
                if (filename.Length > 0 && File.Exists(path)) icons[id] = Image.FromFile(path);
            }
        }

        internal void Draw(Graphics g, Scene scene, Scene previous, int time, int duration, uint rounds)
        {
            using var background = new LinearGradientBrush(new Rectangle(0, 0, Width, Height),
                Color.FromArgb(17, 27, 46), Color.FromArgb(7, 12, 24), 50f);
            g.FillRectangle(background, 0, 0, Width, Height);
            Text(g, "MIMI  /  对战回顾", title, Color.White, 32, 22, 560, 32);
            Text(g, "离线战报动画 · 完整对局", small, Color.LightSlateGray, 935, 30, 310, 25);
            Text(g, scene.State.Finished != 0 ? "对战结束" : scene.State.Round == 0 ? "双方登场" : $"第 {scene.State.Round} / {rounds} 回合",
                title, Color.White, 480, 23, 320, 36, true);
            DrawSide(g, scene.State, previous.State, true, 32, scene.Time, time);
            DrawSide(g, scene.State, previous.State, false, 664, scene.Time, time);
            Text(g, "VS", big, Color.FromArgb(100, 119, 144), 587, 192, 106, 50, true);
            Fill(g, Color.FromArgb(24, 36, 55), 32, 382, 1216, 244);
            Text(g, scene.State.Round == 0 ? "开场信息" : $"回合 {scene.State.Round} · 结算记录", small, blue, 52, 397, 1120, 24);
            for (int i = 0; i < scene.Lines.Length; i++)
                Text(g, scene.Lines[i], body, i == scene.Lines.Length - 1 ? Color.White : Color.FromArgb(181, 194, 212),
                    52, 427 + i * 30, 1170, 28);
            Text(g, $@"{TimeSpan.FromMilliseconds(time):mm\:ss} / {TimeSpan.FromMilliseconds(duration):mm\:ss}",
                small, Color.LightSlateGray, 32, 652, 220, 25);
            Text(g, "血量与技能按录像中的回合结算展示", small, Color.LightSlateGray, 780, 652, 470, 25);
            Fill(g, Color.FromArgb(42, 56, 77), 32, 691, 1216, 4);
            Fill(g, blue, 32, 691, 1216f * time / duration, 4);
        }

        private void DrawSide(Graphics g, BattleState state, BattleState previous, bool mine, int x, int changedAt, int time)
        {
            Color accent = mine ? blue : coral;
            var team = mine ? state.MySpirits : state.RivalSpirits;
            var active = mine ? state.MyActive : state.RivalActive;
            Text(g, (mine ? "我方 · " : "对方 · ") + (mine ? state.MyName : state.RivalName), body, accent, x, 78, 560, 30);
            Fill(g, Color.FromArgb(24, 36, 55), x, 120, 584, 177);
            Fill(g, accent, x, 120, 4, 177);
            if (active != null)
            {
                if (icons.TryGetValue(active.Id, out var image)) g.DrawImage(image, x + 20, 140, 104, 104);
                Text(g, catalog.Spirit(active.Id)?.Name ?? $"宠物 {active.Id}", title, Color.White, x + 142, 140, 418, 32);
                var before = (mine ? previous.MySpirits : previous.RivalSpirits).FirstOrDefault(p => p.Index == active.Index);
                double mix = Math.Clamp((time - changedAt) / 650.0, 0, 1);
                double hp = before == null ? active.Hp : before.Hp + (active.Hp - before.Hp) * mix;
                Fill(g, Color.FromArgb(45, 58, 77), x + 142, 187, 414, 13);
                Fill(g, accent, x + 142, 187, active.MaxHp == 0 ? 0 : (float)Math.Clamp(hp / active.MaxHp, 0, 1) * 414, 13);
                Text(g, $"HP  {active.Hp} / {active.MaxHp}     Lv.{active.Level}", body, Color.White, x + 142, 211, 410, 28);
                string skills = string.Join("  /  ", active.SkillIds.Where(id => id != 0).Select(id => catalog.Skill(id)?.Name ?? id.ToString()));
                Text(g, skills, small, Color.FromArgb(177, 194, 214), x + 20, 259, 544, 24);
            }
            for (int i = 0; i < team.Count && i < 6; i++)
            {
                var pet = team[i];
                int left = x + i * 98;
                Color tile = pet.Index == active?.Index ? Color.FromArgb(48, 67, 90) : Color.FromArgb(23, 33, 48);
                Fill(g, tile, left, 310, 94, 60);
                if (icons.TryGetValue(pet.Id, out var image)) g.DrawImage(image, left + 4, 314, 37, 37);
                Text(g, pet.Hp == 0 ? "倒下" : pet.Hp.ToString(), small, pet.Hp == 0 ? Color.Gray : Color.White, left + 42, 323, 50, 22);
                Fill(g, Color.FromArgb(50, 62, 76), left + 5, 357, 84, 4);
                Fill(g, accent, left + 5, 357, pet.MaxHp == 0 ? 0 : Math.Clamp((float)pet.Hp / pet.MaxHp, 0, 1) * 84, 4);
            }
        }

        private static void Fill(Graphics g, Color color, float x, float y, float width, float height)
        {
            using var brush = new SolidBrush(color);
            g.FillRectangle(brush, x, y, width, height);
        }

        private static void Text(Graphics g, string text, Font font, Color color, float x, float y, float width, float height, bool center = false)
        {
            using var brush = new SolidBrush(color);
            using var format = new StringFormat { Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap,
                Alignment = center ? StringAlignment.Center : StringAlignment.Near };
            g.DrawString(text, font, brush, new RectangleF(x, y, width, height), format);
        }

        public void Dispose()
        {
            foreach (var icon in icons.Values) icon.Dispose();
            title.Dispose(); body.Dispose(); small.Dispose(); big.Dispose();
        }
    }

}
