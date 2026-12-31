using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.ExceptionServices;
using System.Windows.Forms;

internal sealed partial class ZeroTrial
{
    private sealed partial class Window
    {
        internal static void CheckWindow(ZeroTrial app)
        {
            if (Thread.CurrentThread.GetApartmentState() == ApartmentState.STA)
            {
                CheckWindowOnSta(app);
                return;
            }

            ExceptionDispatchInfo? failure = null;
            var thread = new Thread(() =>
            {
                try { CheckWindowOnSta(app); }
                catch (Exception ex) { failure = ExceptionDispatchInfo.Capture(ex); }
            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
            thread.Join();
            failure?.Throw();
        }

        private static void CheckWindowOnSta(ZeroTrial app)
        {
            string root = Path.GetFullPath(ZeroTrial.Dir);
            string output = Path.Combine(root, "window-check");
            Directory.CreateDirectory(output);
            // PerformClick requires visible ancestors. Create a transparent off-screen
            // window so the normal layout and click handlers run without a visible UI.
            using var window = new Window(app)
            {
                transcriptDir = output,
                ShowInTaskbar = false,
                Opacity = 0,
                StartPosition = FormStartPosition.Manual,
                Location = new Point(-32000, -32000)
            };
            window.visits.Value = window.visits.Minimum;
            window.environment = new Random(413);
            window.Show();
            if(Environment.GetEnvironmentVariable("MIMI_ZERO_SELECTED") is {Length:>0} requestedModel &&
                window.models.Any(m=>m.Id=="local/"+requestedModel))
                Check(window.models[window.modelIndex].Id=="local/"+requestedModel,"未沿用微端选中的模型");
            CheckWinEstimate();
            using(var host=new PictureBox())
            using(var overlay=new MxClient.UI.Controls.BattleSkillEffectOverlay(host){ClientSize=new Size(960,560)})
            using(var bitmap=new Bitmap(960,560))
            {
                var position=window.sim!.State;
                var mine=window.arena.PlayerEstimate!.Value.Opposite;
                overlay.UpdatePresentation(position,false,false,false,false,false,null,winEstimate:mine);
                overlay.DrawToBitmap(bitmap,overlay.ClientRectangle);
                using var strip=bitmap.Clone(new Rectangle(340,8,280,44),PixelFormat.Format32bppArgb);
                strip.MakeTransparent(Color.Magenta);
                strip.Save(Path.Combine(output,"live-estimate.png"),ImageFormat.Png);
                Check(strip.GetPixel(20,30).A>0 && strip.GetPixel(260,30).A>0,"无建议时胜率条未绘制");
            }
            Capture(new Size(1280, 720), "window-1280.png");
            Capture(window.MinimumSize, "window-min.png");

            var skill = EnabledButtons(window.skillGrid).FirstOrDefault()
                ?? throw new InvalidOperationException("开局没有可用技能");
            var msg=new Message();
            var pos=window.skillGrid.GetPositionFromControl(skill);
            Keys number=Keys.D1+pos.Row*2+pos.Column;
            Check(window.ProcessCmdKey(ref msg,number)&&window.chosenAction==(int)skill.Tag!,"数字键未选中对应技能");
            Check(window.chosenAction is > 0 && window.confirm.Enabled, "选择技能后不能锁定");
            int? selected=window.chosenAction;
            window.opponentTab.PerformClick();
            Check(window.opponentRoster.Visible&&!window.roster.Visible&&
                !EnabledButtons(window.opponentRoster).Any(),"AI 队伍应只读");
            window.showCandidates.Checked=true;
            Check(window.evaluations.Visible&&!window.evaluations.Text.Contains(window.candidateBreakdown),
                "提前展示本回合 AI 选择");
            Capture(window.MinimumSize,"window-opponent.png");
            window.showCandidates.Checked=false;
            window.playerTab.PerformClick();
            Check(window.roster.Visible&&window.chosenAction==selected,"查看队伍导致选招丢失");
            window.transcriptDir=Path.Combine(output,"keyboard");
            Check(window.ProcessCmdKey(ref msg,number)&&window.ProcessCmdKey(ref msg,Keys.Enter)
                &&window.step==1,"数字选招后回车未能提交");
            window.ResetGame();
            window.opponentTab.PerformClick();
            CheckReplacement("player", humanDown: true, aiDown: false);
            CheckReplacement("ai", humanDown: false, aiDown: true);
            CheckReplacement("both", humanDown: true, aiDown: true);
            window.transcriptDir=Path.Combine(output,"openings");
            for(int i=0;i<window.source.Items.Count;i++)
            {
                if(window.source.SelectedIndex==i)window.ResetGame();
                else window.source.SelectedIndex=i;
                var battle=window.sim!;
                uint initial=battle.State.Round;
                for(int j=0;j<3&&!window.finished;j++)
                {
                    if(window.chosenAction==null)
                        EnabledButtons(window.skillGrid).Concat(EnabledButtons(window.roster)).First().PerformClick();
                    Check(window.confirm.Enabled,"合法行动无法提交");
                    string locked=window.candidateBreakdown;
                    window.confirm.PerformClick();
                    Check(window.evaluations.Text.Contains(locked),"结算后候选未公开");
                    Check(!battle.Unresolved && battle.State.Round==initial+window.naturalTurn,
                        $"阵容 {i} 结算或自然回合异常");
                }
                Check(window.naturalTurn>=2,"未完成连续两回合");
            }
            Capture(new Size(1280,720),"window-battle.png");
            // Synthetic statuses are for layout only. ResetGame discards this board.
            var state=window.sim!.State;
            state.RivalActive!.Buffs.Clear();
            state.MyActive!.Buffs.Clear();
            for(byte id=1;id<=13;id++)
                (id<=7?state.RivalActive:state.MyActive).Buffs.Add(new MxClient.Core.Combat.BuffInfo(id,1,0));
            Capture(window.MinimumSize,"window-conditions.png");
            // End an episode through the same buttons with only one low-HP combatant left.
            window.transcriptDir=Path.Combine(output,"terminal");
            window.environment=new Random(413);
            window.ResetGame();
            foreach(var p in window.sim!.State.RivalSpirits)p.Hp=0;
            window.sim.State.RivalActive!.Hp=1;
            window.RefreshPosition();
            for(int i=0;i<18&&!window.finished;i++)
            {
                if(window.chosenAction==null)
                    EnabledButtons(window.skillGrid).Concat(EnabledButtons(window.roster)).First().PerformClick();
                window.confirm.PerformClick();
            }
            Check(window.finished&&!window.sim.Unresolved&&!window.confirm.Enabled&&window.arena.PlayerEstimate==null,
                "终局没有正确停止或残留了胜率");
            foreach(string version in new[]{"league29","league30","league30plus","league35plus","league36","league37","league38"})
                if(File.Exists($"{Dir}/{version}/gen2.net")&&File.Exists($"{Dir}/{version}/schema.json"))
                    Check(window.models.Any(m=>m.Id==version+"/gen2"),version+" 系别模型加载失败");
            window.transcriptDir=Path.Combine(output,"models");
            for(int i=0;i<window.models.Count;i++)
            {
                window.SelectModel(i);
                window.ResetGame();
                CheckWinEstimate();
                Check(window.matchTitle.Text.Contains(window.models[i].Label)&&
                    window.sim!.LegalActions(true).Contains(window.aiAction),"切换模型后标题或选招异常");
                EnabledButtons(window.skillGrid).First().PerformClick();
                window.confirm.PerformClick();
                using var log=System.Text.Json.JsonDocument.Parse(File.ReadAllText(window.savedPath));
                Check(log.RootElement.GetProperty("model").GetString()==window.models[i].Id,"存档模型不符");
            }
            Console.WriteLine($"灿灿号窗口检查通过，已验证 {window.source.Items.Count} 组开局、{window.models.Count} 个模型、技能选择、单方及双方补位、等待动作、终局。");

            void CheckWinEstimate()
            {
                var ai=window.app.EstimatePosition(window.sim!.State,window.network!,window.sim);
                Check(ai is { Probability:>=0 and <=1 } && window.arena.PlayerEstimate==ai.Value.Opposite,
                    "胜率未按玩家视角显示");
            }

            void Capture(Size size, string name)
            {
                window.Size = size;
                window.PerformLayout();
                Application.DoEvents();
                Check(window.confirm.Visible && window.skillGrid.Visible && (window.roster.Visible ^ window.opponentRoster.Visible),
                    $"窗口 {size} 缺少必要操作区");
                using var image = new Bitmap(window.Width, window.Height);
                window.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
                string path = Path.Combine(root, name);
                image.Save(path, ImageFormat.Png);
                Console.WriteLine($"{image.Width}x{image.Height} {path}");
            }

            void CheckReplacement(string name, bool humanDown, bool aiDown)
            {
                window.transcriptDir = Path.Combine(output, name);
                if (name != "player") window.ResetGame();
                var battle = window.sim ?? throw new InvalidOperationException("未载入对战阵容");
                var state = battle.State;
                var human = state.RivalActive!;
                var ai = state.MyActive!;
                uint round = state.Round;
                if (humanDown) human.Hp = 0;
                if (aiDown) ai.Hp = 0;
                Check(human.Died == humanDown && ai.Died == aiDown, $"{name} 阵亡状态构造失败");
                window.RefreshPosition();
                CheckWinEstimate();

                Check(!humanDown||window.roster.Visible,"补位时应切回我的队伍");
                int[] legal = battle.LegalActions(false);
                var replacements = EnabledButtons(window.roster).ToArray();
                Check(!EnabledButtons(window.skillGrid).Any(), $"{name} 补位期间仍可出招");
                if (humanDown)
                {
                    Check(window.chosenAction == null && !window.confirm.Enabled, "补位前残留上一轮选择");
                    Check(legal.Length > 0 && legal.All(move => move < 0) && replacements.Length == legal.Length,
                        $"{name} 可选替补与模拟器不一致");
                    replacements[0].PerformClick();
                    Check(window.chosenAction is int move && legal.Contains(move), "未选中合法替补");
                }
                else
                {
                    Check(legal is [0] && replacements.Length == 0 && window.chosenAction == 0,
                        "AI 阵亡后玩家应只能等待");
                }
                Check(window.confirm.Enabled, $"{name} 无法确认动作");
                int action = window.chosenAction??throw new InvalidOperationException("没有锁定的补位动作");
                window.confirm.PerformClick();
                CheckWinEstimate();
                Check(state.Round == round, $"{name} 补位错误消耗了自然回合");
                Check(state.RivalActive is { Died: false } player &&
                    player.Index == (humanDown ? -action : human.Index), $"{name} 玩家补位错误");
                Check(state.MyActive is { Died: false } opponent &&
                    (opponent.Index != ai.Index) == aiDown, $"{name} AI 补位错误");
                Check(Directory.Exists(window.transcriptDir) &&
                    Directory.EnumerateFiles(window.transcriptDir, "*.json").Any(), $"{name} 未保存测试记录");
            }

            static IEnumerable<Button> EnabledButtons(Control parent) =>
                parent.Controls.OfType<Button>().Where(button => button.Enabled && button.Visible);

            static void Check(bool success, string message)
            {
                if (!success) throw new InvalidOperationException(message);
            }
        }
    }
}
