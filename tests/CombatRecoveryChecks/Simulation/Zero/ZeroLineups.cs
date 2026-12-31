using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private sealed record LineupPool(AdvicePet[] pool,uint[] owned,int[][] teams,int legal,int local);
    private void WeeklyRules(AdvicePet[] team)
    {
        if(team.Length!=6 || team.Select(p=>p.Species).Distinct().Count()!=6 ||
            team.Any(p=>catalog.Spirit(p.Species)?.Name is "黑小虎" or "迪斯佩尔" or "帝斯佩尔" or "凯路斯") ||
            team.GroupBy(p=>catalog.Spirit(p.Species)!.Features.FirstOrDefault())
                .Any(g=>g.Key is not (8 or 10 or 16) || g.Count()>3))
            throw new InvalidDataException("毒翼恶魔系别阵容不合规");
    }
    private sealed record LineupScore(int[] Order,string Team,bool Local,int Wins,int Losses,int Draws,int Unfinished,
        int[] Outcomes,double Score);

    private void HeadToHead(string sourceId,int visits)
    {
        const string folder=Dir+"/league30plus/primary";
        var model=LoadModel(Dir+"/league30plus","gen2");
        var input=JsonSerializer.Deserialize<LineupPool>(File.ReadAllText(folder+"/candidates.json"))!;
        using var doc=JsonDocument.Parse(File.ReadAllText(folder+"/finals.json"));
        var picked=doc.RootElement.GetProperty("rows")[0].GetProperty("Order").Deserialize<int[]>()!;
        var original=Load(sourceId).Steps[0].Before.Mine.OrderBy(p=>p.Index).ToArray();
        var selected=picked.Select((j,k)=>input.pool[j] with
            {Index=k+1,Active=k==0,Guardian=original[0].Guardian}).ToArray();
        var baseStar=selected.Single(p=>p.Species==2348);
        var stats=catalog.Spirit(2348)!.Stats;
        var gear=new BattleGear(0,90,90,0,0,120);
        // Level 100, Quiet, 0 Speed IV, other IVs 31, 灵犀, 252 HP / 252 SpA / 4 Def.
        ushort hp=checked((ushort)(2*stats.Hp+141+63+10+gear.Hp+baseStar.Guardian!.Energy));
        var star=baseStar with{Hp=hp,MaxHp=hp,Affiliation=4,Gear=gear,
            PanelSpeed=(ushort)((2*stats.Spd+5)*9/10),
            Panel=new((ushort)FixedDamageForecast.Stat(stats.Atk,100,0),
                (ushort)FixedDamageForecast.Stat(stats.Def,100,4),
                (ushort)(FixedDamageForecast.Stat(stats.Ma,100,252)*11/10+10),
                (ushort)FixedDamageForecast.Stat(stats.Md,100,0))};
        selected[star.Index-1]=star;
        var swapped=original.Select(p=>p.Species==3229?star with{Index=p.Index,Active=p.Active}:p).ToArray();
        foreach(var team in new[]{selected,original,swapped})WeeklyRules(team);
        foreach(var p in selected.Concat(original))
            if(p.Gear is not {Hp:120} g || g.Attack+g.Magic!=90 || g.Defense+g.Resist!=90 ||
                p.Panel==null || p.PanelSpeed==null || p.Guardian==null)throw new InvalidDataException($"装备或面板缺失 {p.Species}");
        var audit=new ExperienceBoard(0,0,false,false,selected,original);
        var check=BattleAdviceChecks.RestorePosition(new(1,audit,[],audit));
        var effective=BattlePanelEstimate.From(check.MySpirits.Single(p=>p.Id==2348),catalog.Spirit(2348),check.MyGuardianStats);
        Console.WriteLine($"双方满装，星耀 HP {hp} 魔攻 {effective.Magic} 速度 {effective.Speed} 防御 {effective.Defense} 魔抗 {effective.Resist}");
        var rows=new List<object>();
        foreach(int lead in visits>=4096?new[]{1}:Enumerable.Range(1,6))
        {
            int pairs=visits>=4096?6:lead==1?48:12;
            var right=original.Select(p=>p with{Active=p.Index==lead}).ToArray();
            var outcomes=new int[4*pairs];
            var turns=new int[outcomes.Length];
            int seed=(visits>=4096?97000:93000)+lead*100;
            Parallel.For(0,outcomes.Length,new ParallelOptions{MaxDegreeOfParallelism=12},i=>
            {
                bool flip=i%2==1;
                var left=i%4<2?selected:swapped;
                var board=new ExperienceBoard(0,0,false,false,flip?right:left,flip?left:right);
                var state=BattleAdviceChecks.RestorePosition(new(1,board,[],board));
                state.CombatType=21;
                var sim=Create(state,new("live",[]));
                var result=Game(new Start(0,0,state,sim.LegalActions(true)),seed+i/4,visits,model,0,null);
                outcomes[i]=result.Outcome is int s?(flip?-s:s):2;
                turns[i]=result.Rounds;
            });
            foreach(bool exact in new[]{true,false})
            {
                var scores=outcomes.Where((v,i)=>(i%4<2)==exact).ToArray();
                var rounds=turns.Where((v,i)=>(i%4<2)==exact).ToArray();
                string name=catalog.Spirit(right.Single(p=>p.Active).Species)!.Name;
                Console.WriteLine($"{name} {(exact?"原推荐":"只换星耀")} 胜{scores.Count(o=>o==1)} 负{scores.Count(o=>o==-1)} 平{scores.Count(o=>o==0)} 未决{scores.Count(o=>o==2)} 平均{rounds.Average():F1}回合");
                rows.Add(new{name,exact,seed,scores,rounds});
            }
            File.WriteAllText($"{folder}/equipped-{sourceId}-{visits}.json",JsonSerializer.Serialize(new{visits,star,effective,rows},Options));
        }
    }
    private void RankLineups()
    {
        const string folder=Dir+"/league30plus/primary";
        var model=LoadModel(Dir+"/league30plus","gen2");
        var input=JsonSerializer.Deserialize<LineupPool>(File.ReadAllText(folder+"/candidates.json"))!;
        var boards=Matches.Select(prefix=>Load(prefix).Steps[0].Before).ToArray();
        var guardian=boards[10].Mine[0].Guardian;
        AdvicePet[] Assemble(int[] order)=>order.Select((j,k)=>input.pool[j] with
            {Index=k+1,Active=k==0,Guardian=guardian}).ToArray();
        string Names(int[] order)=>string.Join(" / ",order.Select(j=>catalog.Spirit(input.pool[j].Species)!.Name));
        bool Local(int[] order)=>order.All(j=>input.owned.Contains(input.pool[j].Species));
        // Same formation, battle RNG and seat order for every candidate at a given stage.
        LineupScore[] Play(string label,int[][] teams,AdvicePet[][] rivals,int repeats,int visits,int seed)
        {
            int size=rivals.Length*repeats*2;
            int[][] scores=teams.Select(_=>new int[size]).ToArray();
            var lineups=teams.Select(Assemble).ToArray();
            foreach(var team in lineups.Concat(rivals))WeeklyRules(team);
            Parallel.For(0,teams.Length*size,new ParallelOptions{MaxDegreeOfParallelism=12},index=>
            {
                int group=index/size,k=index%size;
                int run=k/2,which=run%rivals.Length,repeat=run/rivals.Length;
                bool flip=k%2==1;
                var left=lineups[group];
                var original=rivals[which];
                int lead=repeat==0?original.Single(q=>q.Active).Index:
                    (original.Single(q=>q.Active).Index-1+repeat)%6+1;
                var right=original.Select(q=>q with{Guardian=guardian,Active=q.Index==lead}).ToArray();
                var board=new ExperienceBoard(0,0,false,false,flip?right:left,flip?left:right);
                var state=BattleAdviceChecks.RestorePosition(new(1,board,[],board));
                state.CombatType=21;
                var sim=Create(state,new("live",[]));
                var result=Game(new Start(which,0,state,sim.LegalActions(true)),seed+run,visits,model,0,null);
                scores[group][k]=result.Outcome is int s?(flip?-s:s):2;
            });
            var rows=teams.Select((order,i)=>
            {
                var a=scores[i];
                int win=a.Count(s=>s==1),loss=a.Count(s=>s==-1),tie=a.Count(s=>s==0);
                return new LineupScore(order,Names(order),Local(order),win,loss,tie,size-win-loss-tie,a,(win+.5*tie)/size);
            }).OrderByDescending(x=>x.Score).ThenBy(x=>x.Losses).ToArray();
            File.WriteAllText($"{folder}/{label}.json",JsonSerializer.Serialize(new{visits,repeats,seed,
                opponents=rivals.Select(r=>r.Select(p=>p.Species)),rows},Options));
            Console.WriteLine($"{label} {teams.Length} x {size} games");
            foreach(var s in rows.Take(3).Concat(rows.Where(x=>x.Local).Take(2)))
                Console.WriteLine($"{s.Team} {s.Wins}/{s.Losses}/{s.Draws}/{s.Unfinished}");
            return rows;
        }
        int[][] Cut(LineupScore[] scores,int count)=>scores.Take(count).Concat(scores.Where(s=>s.Local).Take(count/2))
            .Select(r=>r.Order).DistinctBy(v=>string.Join(",",v)).ToArray();
        AdvicePet[][] Rivals(params int[] indices)=>indices.Select(i=>boards[i].Rival).ToArray();
        var pool=Rivals(0,2,3,4,5,7,8,11,12);
        var screen=Play("screen",input.teams,pool,1,32,70000);
        var shortlist=Cut(screen,16);
        var variation=shortlist.Take(6).Concat(shortlist.Where(Local).Take(4))
            .SelectMany(x=>x.Select(y=>new[]{y}.Concat(x.Where(i=>i!=y).Order()).ToArray()));
        var second=Play("semis",shortlist.Concat(variation).DistinctBy(o=>string.Join(",",o)).ToArray(),pool,2,56,71000);
        // Include the original player's starting line as a fixed reference.
        int[] Reference(int id)=>boards[id].Mine.OrderByDescending(p=>p.Active).ThenBy(p=>p.Index)
            .Select(p=>Array.FindIndex(input.pool,x=>x.Species==p.Species)).ToArray();
        var finals=Cut(second,5).Concat(new[]{Reference(10),Reference(11)})
            .DistinctBy(o=>string.Join(",",o)).ToArray();
        var results=Play("finals",finals,pool,4,96,74000);
        // Untouched formations and seeds. Do not reselect after validation.
        var verify=Cut(results,2).Concat(new[]{Reference(10),Reference(11)}).DistinctBy(o=>string.Join(",",o)).ToArray();
        Play("verify",verify,Rivals(1,6,9,10).Concat(new[]{boards[0].Mine}).ToArray(),6,128,77000);
    }
}
