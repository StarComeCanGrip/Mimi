using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text.Json;
using System.Windows.Forms;
using MxClient.Core.Combat;
using MxClient.Core.Resources;
using MxClient.UI.Controls;

internal sealed partial class ZeroTrial
{
    private partial Window NewWindow() => new(this);

    private sealed partial class Window : Form
    {
        private static readonly Color Navy=Color.FromArgb(42,53,96);
        private static readonly Color Gold=Color.FromArgb(248,192,48);
        private static readonly Color Paper=Color.FromArgb(252,248,240);
        private static readonly Color Card=Color.FromArgb(247,241,231);
        private ZeroTrial app;
        private sealed record PlayerModel(string Id,string Label,ZeroTrial Engine,Network Net)
        {
            public override string ToString()=>Label;
        }
        private readonly List<PlayerModel> models=[];
        private int modelIndex;
        private readonly ToolTip hints=new(){InitialDelay=250,AutoPopDelay=15000};
        private Random environment=Random.Shared;
        private readonly ComboBox source=new(){DropDownStyle=ComboBoxStyle.DropDownList,Width=320};
        private readonly NumericUpDown visits=new(){Minimum=256,Maximum=16384,Increment=256,Value=4096,Width=95};
        private static readonly Color PlayerColor=Color.FromArgb(34,105,159);
        private static readonly Color OpponentColor=Color.FromArgb(173,75,60);
        private readonly Label matchTitle=CardLine(Color.FromArgb(222,232,255));
        private readonly Button playerTab=TeamTab();
        private readonly Button opponentTab=TeamTab();
        private readonly TableLayoutPanel opponentRoster=new(){Dock=DockStyle.Fill,ColumnCount=2,RowCount=3,Visible=false};
        private readonly Label latestTitle=CardLine(Navy);
        private readonly Label latestPlayer=CardLine(PlayerColor);
        private readonly Label latestOpponent=CardLine(OpponentColor);
        private readonly CheckBox showCandidates=new(){Text="AI 评估",AutoSize=true,Anchor=AnchorStyles.Right,ForeColor=Navy};
        private readonly RichTextBox evaluations=new(){Dock=DockStyle.Fill,ReadOnly=true,BackColor=Card,
            BorderStyle=BorderStyle.None,Visible=false};
        private readonly Arena arena;
        private readonly TableLayoutPanel skillGrid=new(){ColumnCount=2,RowCount=2,Dock=DockStyle.Fill,Padding=new Padding(4)};
        private readonly TableLayoutPanel roster=new(){Dock=DockStyle.Fill,ColumnCount=2,RowCount=3};
        private readonly RichTextBox log=new(){Dock=DockStyle.Fill,ReadOnly=true,BackColor=Card,BorderStyle=BorderStyle.None,Font=new Font("Microsoft YaHei UI",9)};
        private readonly Label turnLabel=new(){AutoSize=true,ForeColor=Navy,Font=new Font("Microsoft YaHei UI",11,FontStyle.Bold)};
        private readonly Label selectedLabel=new(){AutoSize=true,ForeColor=Navy,Font=new Font("Microsoft YaHei UI",10,FontStyle.Bold)};
        private readonly Label status=new(){AutoSize=true,ForeColor=Color.FromArgb(105,82,54),MaximumSize=new Size(520,0)};
        private readonly Button confirm=new(){Text="锁定出招",Dock=DockStyle.Fill,Font=new Font("Microsoft YaHei UI",10,FontStyle.Bold),
            BackColor=Gold,FlatStyle=FlatStyle.Flat,Margin=new Padding(0)};
        private Frame? actual;
        private BattleSimulation? sim=>actual?.Sim;
        private string transcriptDir=Path.GetFullPath(Path.Combine(Dir,"human-games"));
        private Button? selectedButton;
        private int naturalTurn;
        private Network? network;
        private int aiAction,step;
        private int? chosenAction;
        private string candidateBreakdown="",currentPrefix="",savedPath="";
        private readonly List<object> savedTurns=[];
        private object? opening;
        private string recap="";
        private int humanSwitches,aiSwitches;
        private (int swing,string text) best,worst;
        private bool finished;

        internal Window(ZeroTrial owner)
        {
            app=owner;
            arena=new Arena(()=>sim?.State,owner.Catalog);
            Text="灿灿号 · 本地人机对弈";
            MinimumSize=new Size(1024,640);
            Size=new Size(1280,720);
            StartPosition=FormStartPosition.CenterScreen;
            Font=new Font("Microsoft YaHei UI",9);
            BackColor=Paper;
            BuildUi();
            models.Add(new("gen2","原版",owner,owner.LoadModel(Dir,"gen2")));
            foreach(string version in new[]{"league29","league30","league30plus","league35plus","league36","league37","league38"})
            {
                string folder=$"{Dir}/{version}";
                if(!File.Exists($"{folder}/gen2.net") || !File.Exists($"{folder}/schema.json"))continue;
                var league=new ZeroTrial(owner.Catalog);
                try
                {
                    var net=league.LoadModel(folder,"gen2");
                    models.Add(new(version+"/gen2",version switch {
                        "league38"=>"毒翼恶魔 · 38 宠版",
                        "league37"=>"毒翼恶魔 · 37 宠版",
                        "league36"=>"毒翼恶魔 · 36 宠版",
                        "league35plus"=>"毒翼恶魔 · 35 宠随机配点版",
                        "league30plus"=>"毒翼恶魔 · 30 宠版",
                        "league30"=>"12 月 30 日系别版",_=>"12 月 29 日系别版"},league,net));
                }
                catch(Exception e) when(e is IOException or InvalidDataException or JsonException or UnauthorizedAccessException)
                {
                    Console.Error.WriteLine($"系别模型无法加载，保留原版。{e.Message}");
                }
            }
            int preferred=models.Count-1;
            string directory=Environment.GetEnvironmentVariable("MIMI_ZERO_DIRECTORY")??ModelDirectory;
            string? selected=Environment.GetEnvironmentVariable("MIMI_ZERO_SELECTED");
            foreach(string name in ModelNames(directory))
            {
                try
                {
                    var (keys,net,panels)=ReadExternal(directory,name);
                    var engine=new ZeroTrial(owner.Catalog);
                    engine.Vocabulary(keys,panels);
                    if(name==selected)preferred=models.Count;
                    models.Add(new("local/"+name,name,engine,net));
                }
                catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException)
                {
                    Console.Error.WriteLine($"跳过模型 {name}。{e.Message}");
                }
            }
            SelectModel(preferred);
            source.SelectedIndexChanged+=(_,_)=>ResetGame();
            confirm.Click+=(_,_)=>PlayTurn();
            if(owner.demo)
            {
                foreach(var opening in owner.DemoOpenings())
                    source.Items.Add(new MatchItem(opening.id,opening.label,opening.state));
            }
            else foreach(string prefix in Matches.Order())
            {
                if(MatchFile(prefix)==null)continue;
                var match=ZeroTrial.Load(prefix);
                if(match.Steps.Length==0)continue;
                var start=app.Restore(Array.IndexOf(Matches,prefix),match,0);
                if(Done(start.State,out _))continue;
                string label=$"{PetName(start.State.RivalActive!)}   对   {PetName(start.State.MyActive!)}    ·    {match.EndedUtc.ToLocalTime():MM-dd HH:mm}";
                source.Items.Add(new MatchItem(prefix,label,start.State));
            }
            if(source.Items.Count==0)throw new FileNotFoundException($"没有可用的对弈战报。请检查 {BattleExperienceStore.Root}");
            source.SelectedIndex=source.Items.Count-1;
        }

        private void SelectModel(int index)
        {
            modelIndex=index;
            app=models[index].Engine;
            network=models[index].Net;
        }

        private bool CanRestart()=>step==0||finished||MessageBox.Show(this,
            "当前对局还没结束，已结算的回合将保留在战报中。确定重新开始吗？",
            "重新对战",MessageBoxButtons.YesNo,MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2)==DialogResult.Yes;

        private void ConfigureMatch()
        {
            using var dialog=new Form{Text="对局设置",ClientSize=new Size(456,254),Font=Font,
                BackColor=Paper,ForeColor=Navy,FormBorderStyle=FormBorderStyle.FixedDialog,
                StartPosition=FormStartPosition.CenterParent,MaximizeBox=false,MinimizeBox=false,ShowInTaskbar=false};
            var choice=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Left=122,Top=22,Width=314};
            choice.Items.AddRange(source.Items.Cast<object>().ToArray());
            choice.SelectedIndex=source.SelectedIndex;
            var budget=new NumericUpDown{Left=122,Top=70,Width=120,Minimum=visits.Minimum,
                Maximum=visits.Maximum,Increment=visits.Increment,Value=visits.Value,ThousandsSeparator=true};
            var model=new ComboBox{DropDownStyle=ComboBoxStyle.DropDownList,Left=122,Top=114,Width=314};
            model.Items.AddRange(models.ToArray());
            model.SelectedIndex=modelIndex;
            var cancel=new Button{Text="取消",Left=228,Top=200,Size=new Size(96,34),DialogResult=DialogResult.Cancel};
            var apply=new Button{Text="应用设置",Left=338,Top=200,Size=new Size(98,34),BackColor=Gold,
                FlatStyle=FlatStyle.Flat,DialogResult=DialogResult.OK};
            dialog.Controls.AddRange([choice,budget,model,cancel,apply,
                new Label{Text="对战阵容",Left=20,Top=25,AutoSize=true},
                new Label{Text="每步搜索次数",Left=20,Top=73,AutoSize=true},
                new Label{Text="对战模型",Left=20,Top=117,AutoSize=true},
                new Label{Text="切换阵容或模型会重开对局。搜索次数从下次决策生效。",Left=20,Top=161,AutoSize=true}]);
            dialog.AcceptButton=apply;
            dialog.CancelButton=cancel;
            if(dialog.ShowDialog(this)!=DialogResult.OK)return;
            bool changeModel=model.SelectedIndex!=modelIndex;
            if((changeModel||choice.SelectedIndex!=source.SelectedIndex)&&!CanRestart())return;
            visits.Value=budget.Value;
            SelectModel(model.SelectedIndex);
            if(source.SelectedIndex!=choice.SelectedIndex)source.SelectedIndex=choice.SelectedIndex;
            else if(changeModel)ResetGame();
        }

        private void BuildUi()
        {
            var header=new TableLayoutPanel{Dock=DockStyle.Top,Height=50,ColumnCount=4,RowCount=1,
                Padding=new Padding(14,5,12,5),BackColor=Navy};
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,100));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,110));
            header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,105));
            header.Controls.Add(new Label{Text="灿灿号",AutoSize=true,Anchor=AnchorStyles.Left,
                Font=new Font("Microsoft YaHei UI",16,FontStyle.Bold),ForeColor=Gold},0,0);
            header.Controls.Add(matchTitle,1,0);
            var settings=TeamTab();
            settings.Text="对局设置";
            settings.BackColor=Color.FromArgb(65,80,132);
            settings.ForeColor=Color.White;
            settings.Click+=(_,_)=>ConfigureMatch();
            header.Controls.Add(settings,2,0);
            var restart=TeamTab();
            restart.Text="重新对战";
            restart.BackColor=Gold;
            restart.Click+=(_,_)=>{if(CanRestart())ResetGame();};
            header.Controls.Add(restart,3,0);
            confirm.FlatAppearance.BorderSize=0;
            var main=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1};
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,71));
            main.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,29));
            var left=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=2,Padding=new Padding(8)};
            left.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            left.RowStyles.Add(new RowStyle(SizeType.Absolute,202));
            arena.Dock=DockStyle.Fill;
            arena.Margin=new Padding(0,0,0,8);
            left.Controls.Add(arena,0,0);
            var commands=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,BackColor=Paper,Padding=new Padding(0,4,0,0)};
            commands.RowStyles.Add(new RowStyle(SizeType.Absolute,42));
            commands.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            commands.RowStyles.Add(new RowStyle(SizeType.Absolute,28));
            var commandHead=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=3,RowCount=1};
            commandHead.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,124));
            commandHead.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            commandHead.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,122));
            turnLabel.Anchor=selectedLabel.Anchor=AnchorStyles.Left;
            commandHead.Controls.Add(turnLabel,0,0);
            commandHead.Controls.Add(selectedLabel,1,0);
            commandHead.Controls.Add(confirm,2,0);
            commands.Controls.Add(commandHead,0,0);
            skillGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
            skillGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
            skillGrid.RowStyles.Add(new RowStyle(SizeType.Percent,50));
            skillGrid.RowStyles.Add(new RowStyle(SizeType.Percent,50));
            commands.Controls.Add(skillGrid,0,1);
            status.Dock=DockStyle.Fill;
            status.Padding=new Padding(8,4,4,0);
            commands.Controls.Add(status,0,2);
            left.Controls.Add(commands,0,1);
            main.Controls.Add(left,0,0);

            var side=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=5,Padding=new Padding(2,8,8,8)};
            side.RowStyles.Add(new RowStyle(SizeType.Absolute,98));
            side.RowStyles.Add(new RowStyle(SizeType.Absolute,32));
            side.RowStyles.Add(new RowStyle(SizeType.Percent,100));
            side.RowStyles.Add(new RowStyle(SizeType.Absolute,40));
            side.RowStyles.Add(new RowStyle(SizeType.Absolute,216));
            var recent=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=1,RowCount=3,BackColor=Color.White,
                Padding=new Padding(10,4,6,4),Margin=new Padding(0,0,0,4)};
            recent.RowStyles.Add(new RowStyle(SizeType.Percent,36));
            recent.RowStyles.Add(new RowStyle(SizeType.Percent,32));
            recent.RowStyles.Add(new RowStyle(SizeType.Percent,32));
            latestTitle.Font=selectedLabel.Font;
            recent.Controls.Add(latestTitle,0,0);
            recent.Controls.Add(latestPlayer,0,1);
            recent.Controls.Add(latestOpponent,0,2);
            side.Controls.Add(recent,0,0);

            var logHead=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Margin=Padding.Empty,
                BackColor=Card,Padding=new Padding(6,0,6,0)};
            logHead.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
            logHead.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            logHead.Controls.Add(new Label{Text="对战记录",Anchor=AnchorStyles.Left,AutoSize=true,
                Font=selectedLabel.Font,ForeColor=Navy},0,0);
            logHead.Controls.Add(showCandidates,1,0);
            side.Controls.Add(logHead,0,1);
            var history=new Panel{Dock=DockStyle.Fill,Margin=Padding.Empty,BackColor=Card,Padding=new Padding(9,3,5,6)};
            history.Controls.Add(log);
            history.Controls.Add(evaluations);
            showCandidates.CheckedChanged+=(_,_)=>
            {
                log.Visible=!showCandidates.Checked;
                evaluations.Visible=showCandidates.Checked;
                var activeLog=showCandidates.Checked?evaluations:log;
                activeLog.ScrollToCaret();
            };
            side.Controls.Add(history,0,2);

            var tabs=new TableLayoutPanel{Dock=DockStyle.Fill,ColumnCount=2,RowCount=1,Margin=Padding.Empty};
            tabs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
            tabs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
            tabs.Controls.Add(playerTab,0,0);
            tabs.Controls.Add(opponentTab,1,0);
            playerTab.Click+=(_,_)=>ShowTeam(true);
            opponentTab.Click+=(_,_)=>ShowTeam(false);
            side.Controls.Add(tabs,0,3);
            var teams=new Panel{Dock=DockStyle.Fill,Margin=Padding.Empty};
            foreach(var grid in new[]{roster,opponentRoster})
            {
                for(int i=0;i<2;i++)grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,50));
                for(int i=0;i<3;i++)grid.RowStyles.Add(new RowStyle(SizeType.Percent,100f/3));
                teams.Controls.Add(grid);
            }
            side.Controls.Add(teams,0,4);
            main.Controls.Add(side,1,0);
            Controls.Add(main);
            Controls.Add(header);
        }

        private static Label CardLine(Color color)=>new()
        {
            Dock=DockStyle.Fill,AutoEllipsis=true,TextAlign=ContentAlignment.MiddleLeft,ForeColor=color,Margin=Padding.Empty
        };

        private static Button TeamTab()
        {
            var button=new Button{Dock=DockStyle.Fill,FlatStyle=FlatStyle.Flat,Margin=new Padding(2,4,2,4),
                ForeColor=Navy,Cursor=Cursors.Hand};
            button.FlatAppearance.BorderSize=0;
            return button;
        }

        private void ShowTeam(bool player)
        {
            roster.Visible=player;
            opponentRoster.Visible=!player;
            playerTab.BackColor=player?PlayerColor:Card;
            playerTab.ForeColor=player?Color.White:PlayerColor;
            opponentTab.BackColor=player?Card:OpponentColor;
            opponentTab.ForeColor=player?OpponentColor:Color.White;
        }

        private string PetName(SpiritState pet)=>app.Catalog.Spirit(pet.Id)?.Name??pet.Id.ToString();
        private sealed record MatchItem(string Prefix,string Label,BattleState State)
        {
            public override string ToString()=>Label;
        }

        protected override void Dispose(bool disposing)
        {
            if(disposing){hints.Dispose();source.Dispose();visits.Dispose();}
            base.Dispose(disposing);
        }

        private void ResetGame()
        {
            if(source.SelectedItem is not MatchItem item)return;
            matchTitle.Text=$"{models[modelIndex].Label}     /     {item.Label}";
            actual=new Frame(app,item.State);
            var state=actual.Sim.State;
            opening=ExperienceBoard.Capture(state);
            best=worst=(0,"");
            humanSwitches=aiSwitches=0;
            recap="";
            currentPrefix=item.Prefix;
            savedTurns.Clear();savedPath="";step=0;naturalTurn=0;finished=false;chosenAction=null;
            ShowTeam(true);
            showCandidates.Checked=false;
            latestTitle.Text="首发对阵";
            arena.FinalRound=false;
            latestPlayer.Text=$"你    {PetName(state.RivalActive!)}";
            latestOpponent.Text=$"AI    {PetName(state.MyActive!)}";
            log.ForeColor=Navy;
            log.Text="选择技能或队员，再锁定行动。\r\n\r\n可用数字键 1–4 选招，回车确认。\r\n点击「AI 队伍」查看对方后备。";
            evaluations.Text="回合结束后可查看 AI 评估。\r\n\r\n";
            RefreshPosition();
        }

        private void RefreshPosition()
        {
            if(sim==null)return;
            arena.FinalRound=finished;
            // The human is the historical rival, including during forced replacements.
            arena.PlayerEstimate=finished||network==null?null:app.EstimatePosition(sim.State,network,sim)?.Opposite;
            arena.Invalidate();
            var state=sim.State;
            turnLabel.Text=finished?"对弈结束":$"第 {state.Round+1} 回合";
            var human=state.RivalActive!;
            var legal=sim.LegalActions(false).ToHashSet();
            hints.RemoveAll();
            BuildSkills(human,legal);
            BuildRoster(roster,state.RivalSpirits,human,legal);
            BuildRoster(opponentRoster,state.MySpirits,state.MyActive!,null);
            playerTab.Text=$"我的队伍   {state.RivalSpirits.Count(p=>!p.Died)}/{state.RivalSpirits.Count}";
            opponentTab.Text=$"AI 队伍   {state.MySpirits.Count(p=>!p.Died)}/{state.MySpirits.Count}";
            if(human.Died&&!finished)ShowTeam(true);
            selectedButton=null;
            chosenAction=null;
            selectedLabel.Text=finished?"本局结束":human.Died?"请选择替补上场":"选择技能或替补";
            confirm.Text=human.Died?"确认补位":"锁定出招";
            confirm.Enabled=false;
            if(!finished)
            {
                Think();
                status.Text="AI 已锁定，双方动作将在结算后揭晓。";
                if(legal.SetEquals([3464]) && human.Eagle?.Continuing(state.Round)==true)
                {
                    chosenAction=3464;
                    selectedLabel.Text="困兽犹斗自动续段";
                    confirm.Text="继续结算";
                    confirm.Enabled=true;
                }
                if(legal.SetEquals([0]))
                {
                    chosenAction=0;
                    selectedLabel.Text=state.MyActive!.Died?"等待 AI 补位":"本回合无法行动";
                    confirm.Text="继续结算";
                    confirm.Enabled=true;
                }
            }
        }

        protected override bool ProcessCmdKey(ref Message msg,Keys keyData)
        {
            if(!finished&&!log.Focused&&!evaluations.Focused)
            {
                int n=(int)keyData-(int)Keys.D1;
                if(n is >=0 and <4)
                {
                    if(skillGrid.GetControlFromPosition(n%2,n/2) is Button {Enabled:true} skill)
                    {
                        skill.Focus();
                        skill.PerformClick();
                    }
                    return true;
                }
                if(keyData==Keys.Enter&&confirm.Enabled&&
                   (ActiveControl==confirm||ActiveControl==selectedButton||chosenAction==0&&ActiveControl==null))
                {
                    confirm.PerformClick();
                    return true;
                }
            }
            return base.ProcessCmdKey(ref msg,keyData);
        }

        private void BuildSkills(SpiritState human,HashSet<int> legal)
        {
            skillGrid.SuspendLayout();
            foreach(Control control in skillGrid.Controls.Cast<Control>().ToArray())
            {skillGrid.Controls.Remove(control);control.Dispose();}
            for(int slot=0;slot<4;slot++)
            {
                int move=human.SkillIds[slot];
                if(move==0)continue;
                int pp=human.KnownPpAt(slot)??0;
                var skill=app.Catalog.Skill((uint)move);
                string name=skill?.Name??move.ToString();
                var button=new Button
                {
                    Text=$"{name}      PP {pp}/{skill?.PpMax}\r\n先手 {skill?.Speed??0}     威力 {skill?.Power}",
                    Enabled=legal.Contains(move)&&!finished,
                    Tag=move,
                    Dock=DockStyle.Fill,
                    Margin=new Padding(4),
                    FlatStyle=FlatStyle.Flat,
                    BackColor=Color.White,
                    ForeColor=Navy,
                    TextAlign=ContentAlignment.MiddleLeft,
                    Font=selectedLabel.Font
                };
                int number=slot+1;
                string power=skill?.DamageType==3?"变化":$"威力 {skill?.Power??"--"}";
                button.Cursor=Cursors.Hand;
                button.FlatAppearance.BorderSize=0;
                button.Paint+=(_,e)=>
                {
                    var box=button.ClientRectangle;
                    int w=box.Width,h=box.Height;
                    if(w<160||h<20)return;
                    bool active=button.Enabled,chosen=button==selectedButton;
                    bool hover=active&&box.Contains(button.PointToClient(Cursor.Position));
                    var ink=active?Navy:Color.DimGray;
                    var accent=!active?Color.Gray:chosen?Navy:PlayerColor;
                    var g=e.Graphics;
                    g.Clear(!active?Color.FromArgb(235,233,228):chosen?Color.FromArgb(255,237,181):
                        hover?Color.FromArgb(230,244,255):Color.White);
                    using var badge=new SolidBrush(accent);
                    using var frame=new Pen(chosen?Color.Goldenrod:hover?accent:Color.FromArgb(198,209,222),chosen?3:1);
                    g.FillRectangle(badge,0,0,36,h);
                    g.DrawRectangle(frame,0,0,w-1,h-1);
                    void Write(string value,Font font,Color color,Rectangle rect,TextFormatFlags align)=>
                        TextRenderer.DrawText(g,value,font,rect,color,TextFormatFlags.VerticalCenter|
                            TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.NoPadding|align);
                    Write(number.ToString(),turnLabel.Font,Color.White,new(0,0,36,h),TextFormatFlags.HorizontalCenter);
                    Write(name,selectedLabel.Font,ink,new(47,0,w-236,h),TextFormatFlags.Left);
                    Write($"先手 {skill?.Speed??0}",Font,ink,new(w-182,0,55,h),TextFormatFlags.Left);
                    Write(power,Font,ink,new(w-125,0,61,h),TextFormatFlags.Left);
                    Write($"PP {pp}/{skill?.PpMax}",Font,accent,new(w-70,0,61,h),TextFormatFlags.Right);
                    if(button.Focused&&ShowFocusCues)ControlPaint.DrawFocusRectangle(g,new Rectangle(3,3,w-6,h-6));
                };
                string kind=skill?.DamageType switch {1=>"物攻",2=>"魔攻",3=>"变化",_=>"技能"};
                hints.SetToolTip(button,$"{name} · {kind}\r\n{skill?.Description}");
                button.Click+=(_,_)=>SelectAction((int)button.Tag!,button);
                skillGrid.Controls.Add(button,(slot%2),(slot/2));
            }
            skillGrid.ResumeLayout();
        }

        private void BuildRoster(TableLayoutPanel grid,IReadOnlyList<SpiritState> team,SpiritState active,HashSet<int>? legal)
        {
            grid.SuspendLayout();
            foreach(Control control in grid.Controls.Cast<Control>().ToArray())
            {grid.Controls.Remove(control);control.Dispose();}
            int i=0;
            foreach(var pet in team.OrderBy(p=>p.Index))
            {
                int action=-pet.Index;
                string name=PetName(pet);
                var slots=Enumerable.Range(0,4).Where(slot=>pet.SkillIds[slot]!=0).ToArray();
                string pp=string.Join("/",slots.Select(slot=>pet.KnownPpAt(slot)?.ToString()??"?"));
                string marker=pet.Died?"阵亡":pet==active?"在场":"";
                var row=new Button
                {
                    Dock=DockStyle.Fill,Margin=new Padding(2),FlatStyle=FlatStyle.Flat,
                    BackColor=pet.Died?Color.FromArgb(233,226,215):pet==active?
                        (legal!=null?Color.FromArgb(224,240,251):Color.FromArgb(252,231,222)):Color.White,
                    ForeColor=Navy,Font=Font,Tag=action,
                    Text=$"#{pet.Index} {name} {marker}\r\nHP {pet.Hp}/{pet.MaxHp}\r\nPP {pp}",
                    Enabled=!finished&&legal?.Contains(action)==true
                };
                row.FlatAppearance.BorderSize=0;
                // Read-only AI and active cards need full text contrast even when disabled.
                row.Paint+=(_,e)=>
                {
                    var g=e.Graphics;
                    var box=row.ClientRectangle;
                    int width=box.Width-12,height=(box.Height-8)/3;
                    if(width<=0||height<=0)return;
                    var accent=pet.Died?Color.DimGray:legal!=null?PlayerColor:OpponentColor;
                    var flags=TextFormatFlags.SingleLine|TextFormatFlags.EndEllipsis|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPadding;
                    g.Clear(row.Enabled&&row!=selectedButton&&row.ClientRectangle.Contains(row.PointToClient(System.Windows.Forms.Cursor.Position))
                        ?Color.FromArgb(237,245,252):row.BackColor);
                    int badge=marker.Length>0?TextRenderer.MeasureText(g,marker,Font,new Size(width,height),flags).Width+4:0;
                    TextRenderer.DrawText(g,$"#{pet.Index} {name}",Font,new Rectangle(6,2,Math.Max(1,width-badge),height),accent,flags);
                    if(badge>0)TextRenderer.DrawText(g,marker,Font,new Rectangle(6,2,width,height),accent,flags|TextFormatFlags.Right);
                    TextRenderer.DrawText(g,$"HP {pet.Hp}/{pet.MaxHp}",Font,new Rectangle(6,2+height,width,height),Navy,flags);
                    TextRenderer.DrawText(g,$"PP {pp}",Font,new Rectangle(6,2+2*height,width,height),Color.DimGray,flags);
                    float hp=pet.MaxHp==0?0:Math.Clamp((float)pet.Hp/pet.MaxHp,0,1);
                    g.FillRectangle(Brushes.Gainsboro,6,box.Height-6,width,3);
                    g.FillRectangle(hp>.5f?Brushes.SeaGreen:hp>.25f?Brushes.Goldenrod:Brushes.IndianRed,6,box.Height-6,width*hp,3);
                    if(row.Focused)ControlPaint.DrawFocusRectangle(g,box);
                };
                hints.SetToolTip(row,string.Join("\r\n",slots.Select(slot=>
                    $"{app.Catalog.Skill(pet.SkillIds[slot])?.Name}    PP {pet.KnownPpAt(slot)}")));
                if(legal!=null)row.Click+=(_,_)=>SelectAction(action,row);
                grid.Controls.Add(row,i%2,i/2);
                i++;
            }
            grid.ResumeLayout();
        }

        private void SelectAction(int move,Button sourceButton)
        {
            chosenAction=move;
            if(selectedButton!=null)selectedButton.BackColor=Color.White;
            selectedButton=sourceButton;
            selectedButton.BackColor=Color.FromArgb(255,225,145);
            selectedLabel.Text=ActionName(move,false);
            confirm.Enabled=!finished;
        }

        private void Think()
        {
            var frame=new Frame(app,sim!.State);
            int count=(int)visits.Value;
            var node=app.Search(frame,sim,naturalTurn,null,network,count,
                new Random(unchecked((int)(sim.State.Round*7919+step*137))));
            aiAction=Choose(node.A);
            candidateBreakdown=$"{ActionName(aiAction,true)} ({node.Visits}) · "+
                string.Join(" / ",node.A.OrderByDescending(a=>a.Visits).Take(5)
                    .Select(a=>$"{ActionName(a.Move,true)} {a.Visits}次"));
        }

        private string ActionName(int move,bool mine)=>TwoPlyBattleSearch.Name(move,sim!.State,mine,app.Catalog);

        private void PlayTurn()
        {
            if(sim==null||finished||chosenAction is not int humanAction)return;
            string aiName=ActionName(aiAction,true),humanName=ActionName(humanAction,false);
            bool replacement=sim.State.MyActive!.Died||sim.State.RivalActive!.Died;
            var state=sim.State;
            int playerHp=state.RivalSpirits.Sum(p=>(int)p.Hp),aiHp=state.MySpirits.Sum(p=>(int)p.Hp);
            if(!replacement)actual!.Roll(naturalTurn,environment);
            var randomTurn=replacement?null:actual!.LastRandom;
            var result=sim.Play(aiAction,humanAction);
            if(!replacement)naturalTurn++;
            step++;
            int playerDelta=state.RivalSpirits.Sum(p=>(int)p.Hp)-playerHp;
            int aiDelta=state.MySpirits.Sum(p=>(int)p.Hp)-aiHp;
            if(!replacement)
            {
                if(humanAction<0)humanSwitches++;
                if(aiAction<0)aiSwitches++;
                int swing=playerDelta-aiDelta;
                string line=$"第 {result.Round} 回合，你用{humanName}，AI 用{aiName}，双方全队精力净变化差 {swing:+#;-#;0}";
                if(swing>best.swing)best=(swing,line);
                if(swing<worst.swing)worst=(swing,line);
            }
            savedTurns.Add(new{step,round=result.Round,replacement,ai=aiName,human=humanName,aiAction,humanAction,
                playerEstimateBefore=arena.PlayerEstimate,aiCandidates=candidateBreakdown,playerDelta,aiDelta,randomTurn,result});
            latestTitle.Text=$"第 {result.Round} 回合  ·  {(replacement?"补位":"全队精力变化")}";
            latestPlayer.Text=$"你    {humanName}    {playerDelta:+#;-#;0}";
            latestOpponent.Text=$"AI    {aiName}    {aiDelta:+#;-#;0}";
            if(step==1)log.Clear();
            void AddLine(string line,Color color)
            {
                log.SelectionStart=log.TextLength;
                log.SelectionColor=color;
                log.SelectedText=line+"\r\n";
            }
            AddLine($"第 {result.Round} 回合{(replacement?" · 补位":"")}",Navy);
            AddLine(latestPlayer.Text,PlayerColor);
            AddLine(latestOpponent.Text,OpponentColor);
            AddLine("",Navy);
            if(step==1)evaluations.Clear();
            evaluations.AppendText($"第 {result.Round} 回合{(replacement?" · 补位":"")}\r\n{candidateBreakdown}\r\n\r\n");
            evaluations.SelectionStart=evaluations.TextLength;
            if(showCandidates.Checked)evaluations.ScrollToCaret();
            if(sim.Unresolved)
            {
                finished=true;
                log.AppendText("模拟器遇到未定效果，已停止并保留状态。\r\n");
            }
            if(!sim.Unresolved && BattleResultRules.Resolve(sim.State,out int outcome,out var reason))
            {
                finished=true;
                string why=reason switch
                {
                    BattleEndReason.EmptyPp=>"存活宠物全队 PP 耗尽",
                    BattleEndReason.Survivors=>"180 回合比较存活数量",
                    BattleEndReason.AverageHp=>"180 回合比较存活宠物平均剩余精力比例",
                    _=>"全队阵亡"
                };
                log.AppendText(why+"，"+(outcome==0?"平局。":outcome<0?"你赢了。":"AI 赢了。")+"\r\n");
            }
            if(finished)
            {
                showCandidates.Checked=false;
                recap=$"共 {naturalTurn} 回合，主动换宠次数为你 {humanSwitches} 次，AI {aiSwitches} 次。";
                if(best.swing>0)recap+="\r\n精力差改善最多的是"+best.text+"。";
                if(worst.swing<0)recap+="\r\n精力差损失最多的是"+worst.text+"。";
                log.AppendText("\r\n本局复盘\r\n"+recap+"\r\n");
            }
            log.SelectionStart=log.TextLength;
            log.ScrollToCaret();
            RefreshPosition();
            try
            {
                SaveTranscript();
                if(finished)status.Text="已保存对局记录，右侧可查看本局复盘。";
            }
            catch(Exception e) when(e is IOException or UnauthorizedAccessException)
            {
                showCandidates.Checked=false;
                status.Text="战报未保存，记录仍在本窗口中。";
                log.AppendText($"战报保存失败    {e.Message}\r\n");
            }
        }

        private void SaveTranscript()
        {
            if(savedTurns.Count==0)return;
            string folder=transcriptDir;
            Directory.CreateDirectory(folder);
            if(string.IsNullOrEmpty(savedPath))savedPath=Path.Combine(folder,$"{DateTime.Now:yyyyMMdd-HHmmss-fff}-{currentPrefix}-{Guid.NewGuid():N}.json");
            File.WriteAllText(savedPath,JsonSerializer.Serialize(new
            {
                app="灿灿号本地人机对弈",
                source=currentPrefix,model=models[modelIndex].Id,opening,recap,
                savedAt=DateTimeOffset.Now,
                outcome=sim!.Unresolved?"simulation stopped":finished?
                    (!sim.State.MySpirits.Any(p=>!p.Died)&&!sim.State.RivalSpirits.Any(p=>!p.Died)?"draw":
                    sim.State.MySpirits.Any(p=>!p.Died)?"AI win":"human win"):"in progress",
                turns=savedTurns
            },new JsonSerializerOptions(Options){WriteIndented=true}));
        }

    }

    private sealed class Arena : Panel
    {
        private readonly Dictionary<uint,Bitmap> icons=[];
        private readonly Dictionary<string,Bitmap?> statusIcons=[];
        private static readonly Color Navy=Color.FromArgb(42,53,96);
        private static readonly Color Gold=Color.FromArgb(255,215,105);
        private static readonly Color Blue=Color.FromArgb(34,105,159);
        private static readonly Color Red=Color.FromArgb(173,75,60);
        private readonly Font details=new("Microsoft YaHei UI",15,FontStyle.Regular,GraphicsUnit.Pixel);
        private readonly Font strong=new("Microsoft YaHei UI",16,FontStyle.Bold,GraphicsUnit.Pixel);
        private readonly Font title=new("Microsoft YaHei UI",21,FontStyle.Bold,GraphicsUnit.Pixel);
        private readonly Font glyph=new("Microsoft YaHei UI",68,FontStyle.Bold,GraphicsUnit.Pixel);
        private readonly Func<BattleState?> getState;
        private readonly CombatCatalog catalog;

        internal bool FinalRound {get;set;}
        internal BattleWinEstimate? PlayerEstimate {get;set;}

        internal Arena(Func<BattleState?> getState,CombatCatalog catalog)
        {
            this.getState=getState;
            this.catalog=catalog;
            DoubleBuffered=true;
            ResizeRedraw=true;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if(ClientSize.Width<10 || ClientSize.Height<10)return;
            var g=e.Graphics;
            g.SmoothingMode=SmoothingMode.AntiAlias;
            g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            // Keep the entire HUD in one coordinate system even at high DPI.
            float scale=Math.Min(ClientSize.Width/920f,ClientSize.Height/360f);
            float w=ClientSize.Width/scale,h=ClientSize.Height/scale;
            g.ScaleTransform(scale,scale);
            Landscape(g,w,h);
            var state=getState();
            if(state==null)return;
            DrawRound(g,state,w);
            // The player controls the historical opponent.
            if(state.RivalActive is {} player)DrawSide(g,player,true,w,h);
            if(state.MyActive is {} ai)DrawSide(g,ai,false,w,h);
        }

        private static void Landscape(Graphics g,float w,float h)
        {
            using var sky=new LinearGradientBrush(new RectangleF(0,0,w,h*.65f),
                Color.FromArgb(109,186,224),Color.FromArgb(255,246,202),90);
            g.FillRectangle(sky,0,0,w,h*.64f);
            using var cloud=new SolidBrush(Color.FromArgb(150,255,255,244));
            foreach(var (x,y) in new[]{(.06f,.34f),(.35f,.4f),(.65f,.29f),(.91f,.37f)})
            {
                using var path=new GraphicsPath(FillMode.Winding);
                path.AddEllipse(w*x-65,h*y,130,16);
                path.AddEllipse(w*x-32,h*y-16,50,30);
                path.AddEllipse(w*x+5,h*y-8,34,21);
                g.FillPath(cloud,path);
            }

            // Two overlapping ridgelines and a sunlit valley.
            void Hills(Color color,params PointF[] ridge)
            {
                using var brush=new SolidBrush(color);
                using var path=new GraphicsPath();
                path.AddCurve(ridge,.32f);
                path.AddLine(w,h*.8f,0,h*.8f);
                path.CloseFigure();
                g.FillPath(brush,path);
            }
            Hills(Color.FromArgb(133,186,180),new(0,.5f*h),new(.12f*w,.39f*h),new(.27f*w,.57f*h),
                new(.4f*w,.45f*h),new(.52f*w,.56f*h),new(.67f*w,.38f*h),new(.81f*w,.5f*h),
                new(.95f*w,.42f*h),new(w,.48f*h));
            Hills(Color.FromArgb(92,161,139),new(0,.48f*h),new(.2f*w,.6f*h),new(.3f*w,.5f*h),
                new(.53f*w,.62f*h),new(.79f*w,.47f*h),new(w,.57f*h));
            Hills(Color.FromArgb(147,193,118),new(0,.56f*h),new(.28f*w,.58f*h),
                new(.68f*w,.67f*h),new(w,.54f*h));
            using var turf=new LinearGradientBrush(new RectangleF(0,.62f*h,w,.38f*h+1),
                Color.FromArgb(207,227,132),Color.FromArgb(77,154,100),90);
            g.FillEllipse(turf,-.24f*w,.62f*h,1.48f*w,.96f*h);
            using var light=new SolidBrush(Color.FromArgb(75,255,248,172));
            using var leaf=new Pen(Color.FromArgb(90,47,122,82),2);
            for(int i=1;i<=86;i++)
            {
                float x=(i*83%109)/109f*w,y=(.71f+.29f*(i*31%97)/97f)*h;
                g.FillEllipse(light,x,y,4+i%14,2+i%3);
                if(i%3==0)g.DrawLines(leaf,new PointF[]{new(x-4,y-5),new(x,y),new(x+6,y-8)});
            }
        }

        private static void PanelBox(Graphics g,RectangleF box,Color color,float radius=12)
        {
            float d=2*radius;
            using var path=new GraphicsPath();
            path.AddArc(box.Left,box.Top,d,d,180,90);
            path.AddArc(box.Right-d,box.Top,d,d,270,90);
            path.AddArc(box.Right-d,box.Bottom-d,d,d,0,90);
            path.AddArc(box.Left,box.Bottom-d,d,d,90,90);
            path.CloseFigure();
            using var brush=new SolidBrush(color);
            g.FillPath(brush,path);
        }

        private static void Caption(Graphics g,string value,Font font,Color color,RectangleF box,
            StringAlignment alignment=StringAlignment.Center)
        {
            using var brush=new SolidBrush(color);
            using var format=new StringFormat(StringFormatFlags.NoWrap)
            {
                Alignment=alignment,LineAlignment=StringAlignment.Center,Trimming=StringTrimming.EllipsisCharacter
            };
            g.DrawString(value,font,brush,box,format);
        }

        private void DrawRound(Graphics g,BattleState state,float w)
        {
            float x=w/2-85;
            PanelBox(g,new(x,14,170,68),Gold);
            PanelBox(g,new(x+2,16,166,64),Navy,10);
            Caption(g,FinalRound?"对弈结束":$"第 {state.Round+1} 回合",title,Gold,new(x,18,170,30));
            int id=state.Weather.DisplayId;
            string field="平静天气";
            if(id!=0)
            {
                var name=catalog.Weather(id)?.Tooltip.Split('：',':')[0].Trim();
                if(string.IsNullOrEmpty(name))name=$"场地 {id}";
                field=$"{name} · 余 {state.WeatherLeft} 回合";
            }
            Caption(g,field,details,Color.White,new(x+6,48,158,24));
            if(PlayerEstimate is {} estimate)BattleWinBar.Draw(g,estimate,w/2,86,1,true);
        }

        private void DrawSide(Graphics g,SpiritState pet,bool player,float w,float h)
        {
            string name=catalog.Spirit(pet.Id)?.Name??pet.Id.ToString();
            Color accent=pet.Died?Color.DimGray:player?Blue:Red;
            float x=player?w*.25f:w*.75f;
            float y=h*.82f;
            float size=Math.Min(232,(y-132)*.89f);
            float radius=size/2;
            float center=y-radius-9;
            float platform=Math.Min(w*.38f,size*1.78f);
            using var shade=new SolidBrush(Color.FromArgb(78,34,65,56));
            g.FillEllipse(shade,x-platform*.53f,y-19,platform*1.06f,73);
            using var rim=new SolidBrush(accent);
            g.FillEllipse(rim,x-platform/2,y-22,platform,64);
            using var top=new LinearGradientBrush(new RectangleF(x-platform/2,y-32,platform,65),
                Color.FromArgb(249,250,221),Color.FromArgb(193,209,171),90);
            g.FillEllipse(top,x-platform/2,y-32,platform,64);
            using var line=new Pen(accent,2);
            g.DrawEllipse(line,x-platform/2+12,y-27,platform-24,54);
            g.FillEllipse(shade,x-radius*.82f,y-10,size*.82f,20);

            using var disc=new LinearGradientBrush(new RectangleF(x-radius,center-radius,size,size),
                Color.White,Color.FromArgb(184,accent),90);
            g.FillEllipse(disc,x-radius,center-radius,size,size);
            using var ring=new Pen(Color.FromArgb(251,249,230),7);
            g.DrawEllipse(ring,x-radius,center-radius,size,size);
            g.DrawEllipse(line,x-radius,center-radius,size,size);
            var icon=GetIcon(pet);
            if(icon==null)
            {
                Caption(g,name.Length>0?name[..1]:"?",glyph,accent,new(x-radius,center-radius,size,size));
            }
            else
            {
                var saved=g.Save();
                using var clip=new GraphicsPath();
                clip.AddEllipse(x-radius+2,center-radius+2,size-4,size-4);
                g.SetClip(clip,CombineMode.Intersect);
                float factor=size/Math.Min(icon.Width,icon.Height);
                float iw=icon.Width*factor,ih=icon.Height*factor;
                g.InterpolationMode=InterpolationMode.HighQualityBicubic;
                g.DrawImage(icon,x-iw/2,center-ih/2,iw,ih);
                g.Restore(saved);
            }
            if(pet.Died)
            {
                g.FillEllipse(shade,x-radius,center-radius,size,size);
                PanelBox(g,new(x-46,center-19,92,38),Navy);
                Caption(g,"已阵亡",title,Color.White,new(x-46,center-19,92,38));
            }
            DrawStatus(g,pet,name,player,accent,player?14:w-358);
            if(!pet.Died)DrawConditions(g,pet,player?14:w-94);
        }

        // Match the status IDs used by the battle assistant. Immunities live separately.
        private static (string Key,string Label) Condition(byte id)=>id switch
        {
            1 => ("sleep", "睡眠"),
            2 => ("paralysis", "麻醉"),
            3 => ("burn", "烧伤"),
            4 => ("freeze", "冰冻"),
            5 => ("poison", "中毒"),
            6 => ("toxic", "剧毒"),
            7 => ("confusion", "混乱"),
            8 => ("fear", "恐惧"),
            9 => ("parasite", "寄生"),
            10 => ("curse", "诅咒"),
            11 => ("charm", "迷惑"),
            12 => ("nightmare", "恶梦"),
            13 => ("bind", "束缚"),
            _ => ("","")
        };

        private void DrawConditions(Graphics g,SpiritState pet,float x)
        {
            if(pet.Buffs.Count==0)return;
            var conditions=pet.Buffs.Select(b=>Condition(b.Id)).Where(s=>s.Key.Length!=0).Distinct().ToArray();
            // The scaled battlefield is at least 360 units tall. Reserve a row for overflow.
            for(int i=0;i<Math.Min(7,conditions.Length);i++)
            {
                float y=130+30*i;
                var row=new RectangleF(x,y,80,26);
                PanelBox(g,row,Navy,7);
                if(i==6 && conditions.Length>7)
                {
                    Caption(g,$"+{conditions.Length-i} 项",details,Gold,row);
                    break;
                }
                var (key,label)=conditions[i];
                if(GetStatusIcon(key) is {} image)
                {
                    g.DrawImage(image,x+4,y+3,20,20);
                    row.X+=24;
                    row.Width-=24;
                }
                Caption(g,label,details,Color.White,row);
            }
        }

        private Bitmap? GetStatusIcon(string key)
        {
            if(statusIcons.TryGetValue(key,out var image))return image;
            // The host loads Mimi.dll from the selected battle data build.
            var directory=Path.GetDirectoryName(typeof(SpiritState).Assembly.Location);
            if(!string.IsNullOrEmpty(directory))
            {
                var path=Path.Combine(directory,"assets","combat","status",key+".png");
                image=ReadBitmap(path);
            }
            return statusIcons[key]=image;
        }

        private void DrawStatus(Graphics g,SpiritState pet,string name,bool player,Color accent,float x)
        {
            PanelBox(g,new(x,14,344,108),accent);
            PanelBox(g,new(x+2,16,340,104),Color.FromArgb(253,251,242),10);
            PanelBox(g,new(x+12,24,66,26),accent,7);
            Caption(g,$"{(player?"你":"AI")} #{pet.Index}",strong,Color.White,new(x+12,24,66,26));
            Caption(g,name,title,Navy,new(x+84,20,147,32),StringAlignment.Near);
            Caption(g,$"{pet.Hp}/{pet.MaxHp}",strong,Navy,new(x+230,22,101,28),StringAlignment.Far);
            float rate=pet.MaxHp>0?Math.Clamp((float)pet.Hp/pet.MaxHp,0,1):0;
            PanelBox(g,new(x+13,56,318,11),Color.FromArgb(220,221,214),5);
            if(rate>0)
            {
                Color hp=rate>.5f?Color.FromArgb(57,167,109):rate>.25f?Color.Goldenrod:Color.IndianRed;
                float filled=Math.Max(1,318*rate);
                PanelBox(g,new(x+13,56,filled,11),hp,Math.Min(5,filled/2));
            }
            int positive=pet.Stages.Sum(v=>Math.Max(0,v)),negative=pet.Stages.Sum(v=>Math.Max(0,-v));
            string pp=string.Join("/",Enumerable.Range(0,4).Select(i=>pet.KnownPpAt(i)?.ToString()??"?"));
            Caption(g,$"PP  {pp}",details,Navy,new(x+12,70,162,22),StringAlignment.Near);
            Caption(g,$"强化 +{positive} / −{negative}",details,Navy,new(x+174,70,157,22),StringAlignment.Far);
            var guard=pet.Guards.Where(e=>e.Active&&e.Scope!="NonControl").OrderByDescending(e=>e.Permanent)
                .ThenByDescending(e=>e.Turns).FirstOrDefault();
            string protection=guard==null?"无防控":guard.Permanent?"持续防控":
                guard.CountdownUnknown?"防控 ?":$"防控 {guard.Turns} 回合";
            string condition=pet.Died?"阵亡":HardControl.Active(pet)?"受控":BindRules.Active(pet)?"束缚":"";
            Caption(g,$"{protection}    护盾 {pet.Shield}    {condition}",details,accent,
                new(x+12,92,320,22),StringAlignment.Near);
        }

        private Bitmap? GetIcon(SpiritState pet)
        {
            if(icons.TryGetValue(pet.Id,out var cached))return cached;
            var path=PetIconCache.Shared.GetOrRequestPath((int)pet.Id,catalog.Spirit(pet.Id)?.IconSrc,
                Invalidate,allowDownload:false);
            if(path==null || ReadBitmap(path) is not {} image)return null;
            return icons[pet.Id]=image;
        }

        private static Bitmap? ReadBitmap(string path)
        {
            try
            {
                using var source=Image.FromFile(path);
                return new Bitmap(source);
            }
            catch(Exception ex) when(ex is IOException or UnauthorizedAccessException or ArgumentException
                or OutOfMemoryException or System.Runtime.InteropServices.ExternalException)
            {
                return null;
            }
        }

        protected override void Dispose(bool disposing)
        {
            if(disposing)
            {
                foreach(var icon in icons.Values)icon.Dispose();
                icons.Clear();
                foreach(var image in statusIcons.Values)image?.Dispose();
                statusIcons.Clear();
                details.Dispose();
                strong.Dispose();
                title.Dispose();
                glyph.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
