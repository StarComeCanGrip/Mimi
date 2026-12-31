using System.Text;
using System.Text.Json;
using MxClient.Core.Combat;

// Independent survival objective. Follow one pet rather than crediting a
// replacement's HP to it. Do not use replay actions to choose either side's move.
internal static class EntrySurvival
{
    private sealed record Result(int Floor,int Worst,long Lines,long Dead,string Path,string Example);
    internal static void Run(DateOnly day,CombatCatalog catalog)
    {
        var report=new List<string>{"# 进场后能否站住四回合","",
            "取毒后对伯爵的首发快照，按实际配招，换入占第一回合。另列双方一开始就在场的对照。任一前台死亡或被驱逐时结束这次对位。只衡量我方目标的剩余血量，不计护盾、PP 或队友收益。保底按我方每轮最大化最坏剩余血量，对手每轮最小化该值，同速取对我方不利顺序。默认伤害取中值，高伤对照取双方威力上限，随机效果按默认情景。零血路径数不代表概率。",""};
        foreach(var file in new[]{day.AddDays(-1),day}.SelectMany(x=>Directory.GetFiles(BattleExperienceStore.Root,$"{x:yyyyMMdd}-*.json")).Order())
        {
            var match=JsonSerializer.Deserialize<BattleExperience>(File.ReadAllText(file))!;
            var time=match.EndedUtc.AddHours(8);
            if(DateOnly.FromDateTime(time)!=day || match.Steps.Length==0) continue;
            var state=BattleAdviceChecks.RestorePosition(match.Steps[0]);
            if(state.RivalActive!.Id!=2941 || state.MyActive!.Id!=2378) continue;
            var root=new BattleSimulation(catalog,state,new("survival",[]));
            string Name(int action,bool mine)=>TwoPlyBattleSearch.Name(action,state,mine,catalog);
            report.Add($"## {time:HH:mm:ss}\n");
            report.Add("|我方|对方范围|初始血量|保底|最差|零血路径 / 总路径|保底路径示例（我 / 敌）|死亡反例|");
            report.Add("|---|---|---:|---:|---:|---:|---|---|");
            foreach(var pet in state.MySpirits.Where(p=>p.Id==3229))
            {
                foreach(var (onField,allowSwitch,guardOnly,high,title) in new[]{
                    (false,false,true,false,"伯爵首轮开防，后续留场"),
                    (false,false,true,true,"高伤，伯爵首轮开防后留场"),
                    (false,false,false,true,"高伤，伯爵全程留场"),
                    (false,false,false,false,"伯爵全程留场"),
                    (true,false,false,false,"双方同时在场，均留场"),
                    (false,true,true,false,"伯爵首轮开防，之后可换"),
                    (false,true,false,false,"敌方全程可换")})
                {
                    var start=high?new BattleSimulation(catalog,state,new("high",[],Roll:1)):root;
                    if(onField)
                    {
                        var board=state.Copy();
                        board.MyActiveIndex=pet.Index;
                        start=new BattleSimulation(catalog,board,new("standing",[]));
                    }
                    Result Search(BattleSimulation sim,int left)
                    {
                        var actor=sim.State.MySpirits.Single(p=>p.Index==pet.Index);
                        if(left==0 || actor.Died || sim.State.RivalActive!.Died ||
                            left<4 && sim.State.MyActiveIndex!=pet.Index)
                            return new(actor.Hp,actor.Hp,1,actor.Died?1:0,"","");
                        int[] ours=left==4 && !onField?[-pet.Index]:sim.LegalActions(true).Where(m=>m>=0).ToArray();
                        if(ours.Length==0) return new(actor.Hp,actor.Hp,1,0,"无留场动作","");
                        var theirs=sim.LegalActions(false).Where(m=>(m>=0 || allowSwitch) &&
                            (left!=4 || !guardOnly || BattleSearch.OpeningGuard(sim.State,catalog,m))).ToArray();
                        if(theirs.Length==0) throw new InvalidOperationException("无敌方候选");
                        int best=-1,minimum=int.MaxValue;
                        long lines=0,dead=0;
                        string path="",example="";
                        foreach(int a in ours)
                        {
                            int worst=int.MaxValue;
                            string response="";
                            foreach(int b in theirs)
                            {
                                for(int i=0;i<2;i++)
                                {
                                    var child=sim.Fork();
                                    child.WinTie=i==0;
                                    child.Advance(a,b);
                                    var tail=Search(child,left-1);
                                    lines+=tail.Lines;
                                    dead+=tail.Dead;
                                    minimum=Math.Min(minimum,tail.Worst);
                                    string Prefix(string next)=>Name(a,true)+" / "+Name(b,false)+
                                        (child.Tied?(i==0?"（我先）":"（敌先）"):"")+(next.Length==0?"":" → "+next);
                                    if(tail.Floor<worst){worst=tail.Floor;response=Prefix(tail.Path);}
                                    if(tail.Dead>0 && example.Length==0) example=Prefix(tail.Example);
                                    if(!child.Tied) break;
                                }
                            }
                            if(worst>best){best=worst;path=response;}
                        }
                        return new(best,minimum,lines,dead,path,example);
                    }
                    var value=Search(start,4);
                    var text=$"|{catalog.Spirit(pet.Id)!.Name}|{title}|{pet.Hp}|{value.Floor}|{value.Worst}|{value.Dead} / {value.Lines}|{value.Path}|{value.Example}|";
                    report.Add(text);
                    Console.WriteLine($"{time:HH:mm} {title} 保底 {value.Floor} 最差 {value.Worst} 零血 {value.Dead}/{value.Lines}");
                }
            }
            report.Add("");
        }
        Directory.CreateDirectory("artifacts/BattleLab");
        File.WriteAllLines($"artifacts/BattleLab/survival-{day:yyyyMMdd}.md",report,new UTF8Encoding(true));
    }
}
