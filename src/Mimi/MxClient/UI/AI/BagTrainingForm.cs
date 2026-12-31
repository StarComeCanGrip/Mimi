using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using MxClient.Core.Combat;

namespace MxClient.UI;

internal sealed class BagTrainingForm : Form
{
    private readonly CombatCatalog catalog;
    private readonly Func<Task<TeamPet[]>> readBag;
    private readonly Func<Task<Bitmap>> readScreen;
    private readonly Func<bool> current;
    private readonly Func<TeamPet[],CancellationToken,Task<BagMember[]>> calibrate;
    private readonly Panel body=new();
    private readonly TextBox types=new(), bans=new(), conflicts=new(), ladder=new();
    private readonly ComboBox model=new(), games=new(), device=new();
    private readonly DataGridView roster=new();
    private readonly Label source=new(), status=new(), hint=new();
    private readonly Button stop=new();
    private CancellationTokenSource? job;
    private DateOnly? period;
    private bool closing;

    internal BagTrainingForm(CombatCatalog catalog,Func<Task<TeamPet[]>> readBag,Func<Task<Bitmap>> readScreen,
        Func<bool> current,Func<TeamPet[],CancellationToken,Task<BagMember[]>> calibrate)
    {
        this.catalog=catalog;
        this.readBag=readBag;
        this.readScreen=readScreen;
        this.current=current;
        this.calibrate=calibrate;
        Text="灿灿号 · 当前背包系别训练";
        StartPosition=FormStartPosition.CenterParent;
        Font=new Font("Microsoft YaHei UI",9F);
        AutoScaleDimensions=new SizeF(96,96);
        AutoScaleMode=AutoScaleMode.Dpi;
        AutoScroll=true;
        BackColor=Color.FromArgb(245,248,252);
        ForeColor=Color.FromArgb(32,50,78);
        ClientSize=new Size(948,688);
        MinimumSize=new Size(660,480);
        var blue=Color.FromArgb(28,91,178);
        SuspendLayout();
        void Place(Control c,int x,int y,int w,int h,Control? parent=null)
        {
            c.SetBounds(x,y,w,h);
            (parent??body).Controls.Add(c);
        }
        void Caption(string text,int x,int y,int w,bool bold=false)
        {
            var label=new Label{Text=text,TextAlign=ContentAlignment.MiddleLeft};
            if(bold)label.Font=new Font(Font,FontStyle.Bold);
            Place(label,x,y,w,25);
        }
        void ActionButton(string text,int x,int y,int w,Func<CancellationToken,Task> action,bool main=false)
        {
            var button=new Button{Text=text,FlatStyle=FlatStyle.Flat,Cursor=Cursors.Hand,
                BackColor=main?blue:Color.White,ForeColor=main?Color.White:blue};
            button.FlatAppearance.BorderColor=main?blue:Color.FromArgb(177,202,234);
            button.Click+=async (_,_)=>await Run(action);
            Place(button,x,y,w,33);
        }
        void Options(ComboBox box,string[] items,string selected,int x,int w)
        {
            box.DropDownStyle=ComboBoxStyle.DropDownList;
            box.Items.AddRange(items);
            box.SelectedItem=selected;
            Place(box,x,518,w,28);
        }
        Place(body,16,10,916,590,this);
        Caption("本期系别规则",0,4,105,true);
        source.TextAlign=ContentAlignment.MiddleLeft;
        Place(source,108,4,462,26);
        ActionButton("同步官网",586,0,99,Sync);
        ActionButton("读游戏名单",694,0,111,ScreenRules);
        ActionButton("刷新背包",814,0,102,Preview);
        Caption("开放主系",0,43,80);
        Place(types,80,43,436,26);
        Caption("禁赛宠物",0,76,80);
        bans.Multiline=true;
        bans.ScrollBars=ScrollBars.Vertical;
        Place(bans,80,76,436,55);
        Caption("互斥宠物    每行一组，组内最多选一只",538,42,378);
        conflicts.Multiline=true;
        conflicts.ScrollBars=ScrollBars.Both;
        conflicts.WordWrap=false;
        conflicts.Text=BagLeague.DefaultGroups.Replace("\n",Environment.NewLine);
        Place(conflicts,538,74,378,98);
        Caption("天梯禁赛",0,145,80);
        ladder.ReadOnly=true;
        Place(ladder,80,145,436,26);
        Caption("背包阵容    1 号位首发，双属性只计主系，每系最多 3 只",0,188,545,true);
        hint.TextAlign=ContentAlignment.MiddleRight;
        Place(hint,548,188,368,26);
        roster.ReadOnly=true;
        roster.AllowUserToAddRows=roster.AllowUserToDeleteRows=roster.AllowUserToResizeRows=false;
        roster.MultiSelect=false;
        roster.RowHeadersVisible=false;
        roster.SelectionMode=DataGridViewSelectionMode.FullRowSelect;
        roster.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        roster.RowTemplate.Height=31;
        roster.ColumnHeadersHeight=32;
        roster.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        roster.BorderStyle=BorderStyle.None;
        roster.BackgroundColor=Color.White;
        roster.CellBorderStyle=DataGridViewCellBorderStyle.SingleHorizontal;
        roster.GridColor=BackColor;
        roster.AlternatingRowsDefaultCellStyle.BackColor=Color.FromArgb(239,245,252);
        foreach(var (name,w) in new (string,int)[]{("位",34),("宠物",101),("主系",51),("精力",50),("物攻",49),
            ("物防",49),("魔攻",49),("魔抗",49),("速度",49),("技能",318),("面板来源",110)})
            roster.Columns.Add(new DataGridViewTextBoxColumn{HeaderText=name,FillWeight=w,SortMode=DataGridViewColumnSortMode.NotSortable});
        Place(roster,0,221,916,226);
        Caption("自动进入压防控战斗，读取装备、守护和血脉后立即逃跑。全程不出招，保留开局精力和 PP。",0,452,916);
        Caption("训练后对弈的原模型",0,488,290,true);
        Caption("训练局数",340,488,116,true);
        Caption("参数更新",480,488,175,true);
        Options(model,[ZeroSearch.BuiltIn,..ZeroSearch.ModelNames(ZeroSearch.ModelDirectory)],ZeroSearch.SelectedName,0,320);
        Options(games,["64","256","512","1024","2048","4096"],"256",340,120);
        Options(device,["CPU","CUDA · PyTorch"],"CPU",480,170);
        ActionButton("校准并从零训练",688,510,228,Train,true);
        Caption("固定我方六只，敌方按本期规则独立组队，可与我方重复。原模型仅参与训练结束后的对测。",0,557,916);
        Place(status,16,605,771,74,this);
        status.ForeColor=blue;
        stop.Text="停止";
        stop.Enabled=false;
        stop.Click+=(_,_)=>CancelJob();
        Place(stop,807,610,125,35,this);
        ResumeLayout();
        Shown+=async (_,_)=>await Run(async token=>{
            string error="";
            try{await Sync(token);}
            catch(Exception e) when(!token.IsCancellationRequested){error=e.Message;}
            token.ThrowIfCancellationRequested();
            await Preview(token);
            if(error.Length>0)status.Text=error+"  请打开游戏内系别名单页，点「读游戏名单」。";
        });
        FormClosing+=(_,e)=>{
            if(job==null || e.CloseReason!=CloseReason.UserClosing)return;
            closing=e.Cancel=true;
            CancelJob();
        };
        FormClosed+=(_,_)=>job?.Cancel();
    }

    private void CancelJob()
    {
        stop.Enabled=false;
        status.Text="正在停止，若已进入校准战将先自动脱战…";
        job?.Cancel();
    }

    private async Task Run(Func<CancellationToken,Task> action)
    {
        if(job!=null)return;
        using var cts=new CancellationTokenSource();
        job=cts;
        body.Enabled=false;
        stop.Enabled=true;
        try
        {
            if(!current())throw new InvalidOperationException("游戏角色或连接已变更，请重新打开训练窗口。");
            await action(cts.Token);
        }
        catch(OperationCanceledException) when(cts.IsCancellationRequested){status.Text="已停止，原模型保留。";}
        catch(Exception e){status.Text=e.GetBaseException().Message;}
        finally
        {
            job=null;
            if(!IsDisposed)
            {
                body.Enabled=true;
                stop.Enabled=false;
                if(closing)Close();
            }
        }
    }

    private async Task Sync(CancellationToken token)
    {
        status.Text="正在读取官网更新速递…";
        var today=LeagueBulletin.Today;
        var news=await LeagueBulletin.Fetch(today,token);
        token.ThrowIfCancellationRequested();
        period=news.Start;
        types.Text=news.Allowed;
        bans.Text=news.Banned;
        ladder.Text=news.LadderBanned??"本期公告未识别到天梯名单";
        source.Text=$"官网  {news.Start:MM/dd} 至 {news.Until.AddDays(-1):MM/dd}    天梯名单仅供参考";
        status.Text="已同步本期名单。";
    }

    private async Task ScreenRules(CancellationToken token)
    {
        status.Text="正在读取游戏内的系别禁赛名单页…";
        var today=LeagueBulletin.Today;
        using var image=await readScreen();
        var page=await Task.Run(()=>LeaguePageReader.Read(image,catalog),token);
        token.ThrowIfCancellationRequested();
        period=LeagueBulletin.Period(today);
        types.Text=page.Allowed;
        bans.Text=page.Banned;
        ladder.Clear();
        source.Text=$"游戏画面  {today:MM/dd}    请核对识别结果";
        status.Text="已读取画面，本次只更新系别规则。";
    }

    private BagLeague Rules()
    {
        if(period!=LeagueBulletin.Period(LeagueBulletin.Today))
            throw new InvalidDataException("没有有效的本期名单，请先同步官网或读游戏名单。");
        if(string.IsNullOrWhiteSpace(bans.Text))throw new InvalidDataException("禁宠名单为空，请核对本期规则。");
        return new BagLeague(catalog,types.Text,bans.Text,conflicts.Text);
    }

    private void Display(BagMember[] team)
    {
        roster.Rows.Clear();
        foreach(var m in team)
        {
            var p=catalog.Spirit(m.Pet.Id);
            int row=roster.Rows.Add(roster.Rows.Count+1,p?.Name??m.Pet.Id.ToString(),AttrChart.Name(p?.Element??0),
                m.Hp,m.Stats.Attack,m.Stats.Defense,m.Stats.MagicAttack,m.Stats.MagicDefense,m.Speed,
                string.Join(" / ",m.Pet.Moves.Select(id=>catalog.Skill(id)?.Name??id.ToString())),m.Source);
            if(m.OpeningPp!=null)
            {
                roster.Rows[row].Cells[3].ToolTipText=$"开局精力 {m.OpeningHp} / {m.Hp}";
                roster.Rows[row].Cells[9].ToolTipText="开局 PP  "+string.Join(" / ",m.OpeningPp);
            }
        }
        roster.ClearSelection();
        hint.Text=team.All(m=>m.Source=="实战开局")?"已校准 · 计入装备与守护":"预览 · 开始训练时以开局数据为准";
    }

    private async Task Preview(CancellationToken token)
    {
        status.Text="正在读取背包和本地对局记录…";
        var bag=await readBag();
        var data=await Task.Run(()=>BagMember.Snapshot(bag),token);
        token.ThrowIfCancellationRequested();
        Display(data.Team);
        status.Text=Rules().Check(data.Team.Select(m=>m.Pet).ToArray())??"背包符合本期系别规则，可以开始训练。";
    }

    private async Task Train(CancellationToken token)
    {
        var league=Rules();
        int count=int.Parse(games.Text);
        var settings=new BagTrainer.Settings(model.Text,count,48,count<=64?16:32,Random.Shared.Next(1,100000000),device.SelectedIndex==1);
        status.Text="正在核对当前背包、配招和参赛资格…";
        var bag=await readBag();
        var data=await Task.Run(()=>BagMember.Snapshot(bag),token);
        token.ThrowIfCancellationRequested();
        Display(data.Team);
        var pets=data.Team.Select(m=>m.Pet).ToArray();
        if(league.Check(pets) is string reason)throw new InvalidDataException(reason);
        if(!current())throw new InvalidOperationException("当前登录已变化。");
        Rules();
        status.Text="正在进入压防控战斗，取得开局快照后立即逃跑…";
        var mine=await calibrate(bag,token);
        token.ThrowIfCancellationRequested();
        Display(mine);
        Rules();
        status.Text="已脱战，正在准备对手阵容…";
        var active=job;
        IProgress<string> progress=new Progress<string>(s=>{
            if(!IsDisposed && job==active && !token.IsCancellationRequested)status.Text=s;
        });
        var result=await Task.Run(()=>new BagTrainer(catalog).Run(mine,league,data.Foes,settings,
            ZeroSearch.ModelDirectory,progress.Report,token),token);
        static string Score(int[] a)=>$"{a[0]}胜 {a[1]}负 {a[2]}平 {a[3]}未决";
        status.Text=$"{result.Name}    {result.Rows} 个决策 · {result.Backend}\r\n原版内战 {Score(result.Baseline)}    新版对原版 {Score(result.Candidate)}\r\n"+
            (result.Passed?"已通过，可在 AI 助手的灿灿号模型列表中选择。":"未通过，候选已单独保存在「模型 / 未通过」。");
        if(result.Passed)model.Items.Add(result.Name);
    }
}
