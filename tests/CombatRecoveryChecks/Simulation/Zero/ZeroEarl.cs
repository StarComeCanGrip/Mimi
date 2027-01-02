using System.Diagnostics;
using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private void CheckRecordedExpulsion(string path)
    {
        var log=JsonSerializer.Deserialize<BattleExperience>(File.ReadAllText(path))!;
        var start=BattleLab.RestoreTurn(log,0);
        start.CombatType=log.Mode;
        if(start.MyActive!.Id!=2941 || start.Round!=0)throw new InvalidDataException("需要伯爵首发战报");
        Console.WriteLine($"HP {start.MyActive.Hp} 速度 {start.MyActive.OwnPanelSpeed}");
        void Recommend(BattleState s,string label)
        {
            var forecast=BattleForecast.Build(s,catalog);
            var input=AdviceBoard.Capture(s,catalog,BattleAdvisor.Recommend(s,catalog,forecast),forecast)
                with{Simulation=new(s,catalog)};
            var result=AdviceProviders.ZeroOnly.DecideAsync(input,default).GetAwaiter().GetResult();
            if(result is not {Searched:true,LocalFallback:false} || !input.StillLegal(input,result) ||
                AdviceActionGate.Resolve(s,result.Slot)==null)throw new InvalidDataException(result?.Reason);
            Console.WriteLine($"{label} {result.Reason}");
        }
        foreach(var enemy in start.RivalSpirits)
        {
            var s=start.Copy();
            s.RivalActiveIndex=enemy.Index;
            Recommend(s,catalog.Spirit(enemy.Id)!.Name);
            if(!BloodRules.HasAwakenedTalent(enemy,120))continue;
            var veil=s.RivalActive!;
            veil.SetKnownPp(Array.IndexOf(veil.SkillIds,(ushort)3817),1);
            veil.SetKnownPp(Array.IndexOf(veil.SkillIds,(ushort)3008),0);
            Recommend(s,"恶灵囚界1PP、独妙0PP");
            foreach(int action in new[]{2635,2636})
            {
                var sim=Create(s,new("live",[],ExpelChoice:0));
                var response=sim.Play(action,3817);
                Console.WriteLine(string.Join(" ",response.Actions)+$" 前台 {response.Mine.Active}/{response.Rival.Active}");
            }
        }
        for(int i=1;i<log.Steps.Length;i++)
        {
            var s=BattleLab.RestoreTurn(log,i);
            if(s.MyActive!.ImmuneExpel || !log.Steps[i-1].Actions.Any(a=>a.Side=="Mine" && a.Kind=="Switch"))continue;
            Console.WriteLine($"R{s.Round+1} 换宠后恢复防踢 {Create(s,new("live",[])).State.MyActive!.ImmuneExpel}");
        }
    }

    private void CheckEarl()
    {
        var provider=AdviceProviders.ZeroOnly;
        var reference=Load(Matches[6]).Steps[0].Before;
        var donor=reference.Rival.Single(p=>p.Species==2941);
        var allies=reference.Mine.Where(p=>p.Species!=3443).OrderBy(p=>p.Index).ToArray();
        if(allies.Length!=5 || donor.Slot1?.Id!=2635)throw new InvalidDataException("阵容不符");
        var sourceBoards=Matches.Select(m=>Load(m).Steps[0].Before).ToArray();
        BattleState Opening(int i,AdvicePet earl,int effort,int lead)
        {
            var board=sourceBoards[i];
            ushort speed=(ushort)(FixedDamageForecast.Stat(catalog.Spirit(earl.Species)!.Stats.Spd,earl.Level,effort)*9/10);
            var mine=allies.Select((p,j)=>p with{Index=j+2,Active=false}).Prepend(
                earl with{Index=1,Active=true,Guardian=allies[0].Guardian,PanelSpeed=speed}).ToArray();
            var op=board with{Mine=mine,Rival=board.Rival.Select(p=>p with{Active=p.Index==lead}).ToArray()};
            var state=BattleAdviceChecks.RestorePosition(new(1,op,[],op));
            state.CombatType=21;
            return state;
        }
        AdviceBoard Capture(BattleState s)
        {
            var forecast=BattleForecast.Build(s,catalog);
            return AdviceBoard.Capture(s,catalog,BattleAdvisor.Recommend(s,catalog,forecast),forecast)
                with { Simulation=new(s,catalog) };
        }
        BattleAdvice Query(BattleState state,bool session=false)
        {
            var board=Capture(state);
            if(!state.MyActive!.Died && (board.AllowedSlots.Length!=4||board.AllowedSwitches.Length!=5))
                throw new InvalidDataException("未开放全部行动");
            BattleAdvice? answer;
            if(session)
            {
                using var ready=new ManualResetEventSlim();
                using var live=new AdviceSession(provider.DecideAsync,post=>post(),()=>ready.Set());
                live.UpdateForDisplay(board,false,false);
                if(!ready.Wait(15000))throw new TimeoutException();
                answer=live.UpdateForDisplay(board,false,false);
                if(answer?.FromCodex!=true)throw new InvalidDataException("未展示模型建议");
            }
            else answer=provider.DecideAsync(board,default).GetAwaiter().GetResult();
            if(answer is not {Searched:true,LocalFallback:false}||answer.SearchNodes!=(FastEnabled?FastVisits:DefaultVisits)||
                !board.StillLegal(board,answer)||AdviceActionGate.Resolve(state,answer.Slot)==null)
                throw new InvalidDataException(answer?.Reason??"无可执行动作");
            return answer;
        }
        string Name(uint species)=>catalog.Spirit(species)!.Name;
        var first=Opening(6,donor,0,1);
        var root=Capture(first);
        if(provider.PlanAsync(root,default).Result!=null)throw new InvalidDataException();
        try { provider.DecideAsync(root,new CancellationToken(true)).GetAwaiter().GetResult(); throw new InvalidDataException(); }
        catch(OperationCanceledException){}
        var sample=Query(first,true);
        var replacement=first.Copy();
        replacement.MyActive!.Hp=0;
        replacement.Bar=CombatBar.From(1);
        var sub=Query(replacement,true);
        if(sub.Slot>=0 || Capture(replacement).StillLegal(root,sample))
            throw new InvalidDataException("补位或旧建议校验异常");
        Console.WriteLine($"首发 {sample.Reason} / 补位 {sub.Reason}");
        Directory.CreateDirectory(CurrentLeagueDir);
        // Use each recorded lead's four skills and five switches. Check the guard
        // after settlement, not just the fact that we chose the command.
        var responses=new List<object>();
        foreach(int i in Enumerable.Range(0,Matches.Length))
        {
            var lead=sourceBoards[i].Rival.Single(p=>p.Active);
            var s=Opening(i,donor,0,lead.Index);
            var sim=Create(s,new("live",[]));
            var replies=sim.LegalActions(false);
            int guarded=0;
            foreach(var reply in replies)
            {
                var branch=sim.Fork();
                var result=branch.Play(2635,reply);
                if(branch.Unresolved)throw new InvalidDataException("防控结算不确定");
                bool active=branch.State.MyActive!.Guards.Any(g=>g.SkillId==2635 && g.Active);
                if(active)guarded++;
                responses.Add(new{source=i,opponent=Name(lead.Species),reply=TwoPlyBattleSearch.Name(reply,s,false,catalog),active,result.Actions});
            }
            Console.WriteLine($"对 {i} {Name(lead.Species)} 强制测试厄镜坠月 结算生效 {guarded}/{replies.Length}");
        }
        File.WriteAllText($"{CurrentLeagueDir}/earl-responses.json",JsonSerializer.Serialize(responses,Options));
        var rows=new List<object>();
        foreach(var (label,pet,effort,all) in new[]{
            ("减速零速努力",donor,0,true),("减速满速努力",donor,252,false),
            ("另一套装备",sourceBoards[4].Rival.Single(p=>p.Species==2941),0,false)})
        {
            int total=0,protect=0,actual=0;
            foreach(int i in Enumerable.Range(0,Matches.Length).OrderBy(x=>Matches[x]))
            foreach(var enemy in sourceBoards[i].Rival.Where(p=>all||p.Active))
            {
                var state=Opening(i,pet,effort,enemy.Index);
                var clock=Stopwatch.StartNew();
                var choice=Query(state);
                clock.Stop();
                int move=choice.Slot<0?choice.Slot:state.MyActive!.SkillIds[choice.Slot-1];
                string name=TwoPlyBattleSearch.Name(move,state,true,catalog);
                if(i==6 && enemy.Active && all && choice.Slot!=sample.Slot)
                    throw new InvalidDataException("会话与模型返回不一致");
                if(move==2635){protect++;if(enemy.Active)actual++;}
                total++;
                var panel=BattlePanelEstimate.From(state.MyActive!,catalog.Spirit(2941),state.MyGuardianStats);
                if(enemy.Active)Console.WriteLine($"{label} HP{pet.Hp} 速度{panel.Speed} 对 {i} {Name(enemy.Species)} => {name} {choice.Reason}");
                rows.Add(new{label,source=i,enemy.Index,enemy.Active,opponent=Name(enemy.Species),pet.Hp,panel.Speed,
                    move,name,choice.Slot,choice.Reason,ms=clock.ElapsedMilliseconds});
            }
            Console.WriteLine($"{label} 原首发防控 {actual}/{Matches.Length}，全部 {protect}/{total}");
        }
        File.WriteAllText($"{CurrentLeagueDir}/earl.json",JsonSerializer.Serialize(rows,Options));
    }
}
