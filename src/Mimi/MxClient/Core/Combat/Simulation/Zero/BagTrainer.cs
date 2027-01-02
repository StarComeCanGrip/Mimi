using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Text.Json;

namespace MxClient.Core.Combat;

internal sealed class BagTrainer(CombatCatalog source):ZeroSearch(source)
{
    internal sealed record Report(string Name,bool Passed,int Completed,int Rows,int[] Baseline,int[] Candidate,string Backend);
    internal sealed record Settings(string EvaluationName,int Games,int Visits,int Tests,int Seed,bool Cuda,
        bool CompareStages=false);
    internal BattleState Start(BagMember[] mine,LeaguePet[] enemies,int seed)
    {
        var state=new CombatModel().State;
        state.Bar=CombatBar.From(17);
        state.CombatType=21;
        state.MyActiveIndex=state.RivalActiveIndex=1;
        var random=new Random(seed);
        SpiritState Build(int index,BagMember member)
        {
            var p=member.Pet;
            var spirit=new SpiritState{Index=index+1,Id=p.Id,Level=100,Hp=member.OpeningHp??member.Hp,MaxHp=member.Hp,
                IsOpeningEntry=index==0,
                OwnStats=member.Stats,OwnPanelSpeed=member.Speed,Sex=member.Sex,Affiliation=member.Bond,
                Closeness=member.Close,TalentId=p.Talent,TalentLevel=(ushort)(p.Talent==0?0:1)};
            for(int i=0;i<4;i++)
            {
                spirit.SkillIds[i]=p.Moves[i];
                spirit.SetKnownPp(i,member.OpeningPp?[i]??(byte)catalog.Skill(p.Moves[i])!.PpMax);
            }
            return spirit;
        }
        for(int i=0;i<6;i++)
        {
            state.MySpirits.Add(Build(i,mine[i]));
            var foe=enemies[i];
            var s=catalog.Spirit(foe.Id)!.Stats;
            int up=random.Next(5),down=random.Next(5),bond=random.Next(4);
            int[] order=[0,1,2,3,4,5],ev=new int[6];
            random.Shuffle(order);
            int left=510;
            for(int j=0;j<6;j++)
            {
                int n=random.Next(Math.Max(0,left-255*(5-j)),Math.Min(255,left)+1);
                ev[order[j]]=n;left-=n;
            }
            bool physical=s.Atk==s.Ma?random.Next(2)==0:s.Atk>s.Ma,armor=random.Next(2)==0;
            ushort Stat(int j,double value,bool gear)=>checked((ushort)(
                FixedDamageForecast.Stat(value,100,ev[j+1])*(up==down?10:up==j?11:down==j?9:10)/10+
                (bond==j?10:0)+(gear?90:0)+(j==4?0:50)));
            var stats=new BattlePanelStats(Stat(0,s.Atk,physical),Stat(1,s.Def,armor),Stat(2,s.Ma,!physical),Stat(3,s.Md,!armor));
            var enemy=new BagMember(foe,checked((ushort)(2*s.Hp+141+ev[0]/4+180)),stats,Stat(4,s.Spd,false),
                new byte[]{3,1,4,2}[bond],(byte)random.Next(1,3),100,"模拟");
            state.RivalSpirits.Add(Build(i,enemy));
        }
        return state;
    }

    private int? Game(BattleState initial,Network? mine,Network? rival,int seed,int visits,List<float[]>? rows,
        CancellationToken token,BagTrainer? rivalSearch=null)
    {
        var actual=new Frame(this,initial);
        var probe=new Frame(this,initial);
        if(actual.Sim.PartialMoves.Length!=0)throw new InvalidDataException(string.Join("、",actual.Sim.PartialMoves));
        var env=new Random(seed);
        var moves=new Random(seed^713);
        int turn=0;
        for(int step=0;step<LadderSteps && turn<LadderRounds;step++)
        {
            int key=unchecked(seed*397+step*7919);
            Node Decide(BagTrainer engine,Network? model,int k)=>engine.Search(probe,actual.Sim,turn,null,model,visits,new Random(k),
                cancellation:token,selfPlay:rows!=null);
            var first=Decide(this,mine,key);
            var other=rows!=null?first:Decide(rivalSearch??this,rival,~key);
            void Record(Arm[] arms,bool own)
            {
                if(rows==null || arms.Length<=1)return;
                var row=new float[Width+Actions+1];
                Encode(actual.Sim.State,own,row,simulation:actual.Sim);
                row.AsSpan(Width,Actions).Fill(-1);
                foreach(var arm in arms)
                {
                    if(arm.Key==0)throw new InvalidDataException("训练动作缺少词表项");
                    int i=Width+arm.Key;
                    row[i]=Math.Max(0,row[i])+(float)arm.Visits/visits;
                }
                row[^1]=own?1:-1;
                rows.Add(row);
            }
            Record(first.A,true);
            Record(first.B,false);
            var explore=rows!=null && (turn<12 || moves.NextDouble()<.15)?moves:null;
            actual.Play(Choose(first.A,explore),Choose(other.B,explore),ref turn,env,catalog);
            if(actual.Sim.Unresolved || actual.Sim.AppliedPartial)throw new InvalidDataException("有未完整模拟的回合，已停止本次训练");
            if(!Done(actual.Sim.State,out int result))continue;
            if(rows!=null)foreach(var row in rows)row[^1]*=result;
            return result;
        }
        return null;
    }

    // Replay a saved evaluation with a different policy or a different search budget.
    internal int[] ReplayEvaluation(BagMember[] mine,LeaguePet[][] opponents,string candidatePath,string rivalPath,
        int visits,int seed,CancellationToken token)
    {
        Network LoadPolicy(BagTrainer engine,string path)
        {
            var (vocabulary,policy,panels)=ReadExternal(Path.GetDirectoryName(path)!,Path.GetFileNameWithoutExtension(path));
            engine.Vocabulary(vocabulary,panels);
            return policy;
        }
        var rival=new BagTrainer(catalog);
        var model=LoadPolicy(this,candidatePath);
        var other=LoadPolicy(rival,rivalPath);
        var results=new int[opponents.Length];
        Parallel.For(0,opponents.Length,new ParallelOptions{MaxDegreeOfParallelism=6,CancellationToken=token},i=>{
            int draw=unchecked(seed+100000+i);
            var initial=Start(mine,opponents[i],draw);
            results[i]=Game(initial,model,other,draw,visits,null,token,rival) switch{1=>0,-1=>1,0=>2,_=>3};
        });
        return results;
    }

    internal Report Run(BagMember[] mine,BagLeague league,LeaguePet[][] history,Settings cfg,string directory,
        Action<string> progress,CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        if(cfg.Games is <1 or >4096 || cfg.Visits is <10 or >512 || cfg.Tests is <1 or >256)
            throw new InvalidDataException("训练参数超出范围");
        var team=mine.Select(m=>m.Pet).ToArray();
        var pool=league.Opponents(team,history,cfg.Seed,cfg.Games,cfg.Tests);
        progress($"从零训练 · 对手池 {pool.Species} 种 · 留出 {pool.Test.Length} 组验证");
        var pets=pool.Train.Concat(pool.Test).SelectMany(t=>t).Concat(team);
        var keys=pets.SelectMany(p=>p.Moves.Select(id=>(int)id).Append(-(int)p.Id)).Distinct().Order();
        Vocabulary([int.MinValue,0,..keys,..ContextKeys(pets.Select(p=>p.Talent))],true);
        var student=Network.FromScratch(Width,Actions,cfg.Seed);
        int done=0,attempts=0,total=0;
        string backend="CPU";
        int threads=cfg.CompareStages?Math.Clamp(Environment.ProcessorCount-4,1,16):Math.Clamp(Environment.ProcessorCount/2,1,8);
        var parallel=new ParallelOptions{CancellationToken=token,MaxDegreeOfParallelism=threads};
        var baselineOutcomes=new int[cfg.Tests];
        var reference=new Lazy<(BagTrainer Engine,Network Model)>(()=>
        {
            var (oldKeys,baseline,panels)=cfg.EvaluationName==BuiltIn?LoadLiveModel():ReadExternal(directory,cfg.EvaluationName);
            var engine=new BagTrainer(catalog);
            engine.Vocabulary(oldKeys,panels);
            return (engine,baseline);
        });
        bool baselineReady=false;
        float[]? sample=null;
        Directory.CreateDirectory(directory);
        string session=Guid.NewGuid().ToString("N");
        string work=Path.Combine(Path.GetTempPath(),"MimiLeague-"+session);
        Directory.CreateDirectory(work);
        try
        {
            if(cfg.Cuda){progress("检查本机 PyTorch 和 CUDA");BagCuda.Fit(work,null,0,token);}
            while(done<cfg.Games)
            {
                var batch=new List<float[]>();
                int goal=Math.Min(cfg.Games,done+(done<64?16:64));
                var pending=new Queue<int>(Enumerable.Range(done,goal-done));
                while(done<goal)
                {
                    int n=Math.Min(threads,goal-done);
                    var scheduled=Enumerable.Range(0,n).Select(_=>pending.Dequeue()).ToArray();
                    var results=new List<float[]>?[n];
                    Parallel.For(0,n,parallel,j=>{
                        int seed=unchecked(cfg.Seed+attempts+j);
                        var rows=new List<float[]>();
                        var initial=Start(mine,pool.Train[scheduled[j]%pool.Train.Length],seed);
                        var policy=done==0?null:student;
                        if(Game(initial,policy,policy,seed,cfg.Visits,rows,token)!=null && rows.Count>0)results[j]=rows;
                    });
                    attempts+=n;
                    for(int j=0;j<n;j++)
                    {
                        if(results[j] is not {} rows){pending.Enqueue(scheduled[j]);continue;}
                        done++;
                        batch.AddRange(rows);
                    }
                    progress($"自我对弈 {done}/{cfg.Games} 局 · 未决 {attempts-done} · 每步搜索 {cfg.Visits} 次");
                    if(attempts>cfg.Games*3+16)throw new InvalidDataException("未决过多，已停止并保留原模型");
                }
                total+=batch.Count;
                sample??=batch[0][..Width];
                progress($"从零训练 · 第 {done} 局 · 本批 {batch.Count} 个双方决策");
                if(cfg.Cuda)
                {
                    student.Save(Path.Combine(work,"seed.net"),ids,sample);
                    BagCuda.Fit(work,batch,cfg.Seed+done,token);
                    student=new Network(Path.Combine(work,"fit.net"),ids,Width);
                    backend="CUDA";
                }
                else student.Fit(batch.ToArray(),cfg.Seed+done,token);
                if(cfg.CompareStages && done<cfg.Games && done is 512 or 1024 or 2048)
                    Evaluate();
            }
            return Evaluate();
        }
        finally
        {
            foreach(string f in Directory.EnumerateFiles(work))File.Delete(f);
            Directory.Delete(work);
        }

        Report Evaluate()
        {
            string stage=cfg.CompareStages?Path.Combine(directory,"阶段存档",session):work;
            Directory.CreateDirectory(stage);
            string checkpoint=$"stage-{done}";
            string saved=Path.Combine(stage,checkpoint+".net");
            student.Save(saved,ids,sample!);
            var (checkKeys,candidate,hasPanels)=ReadExternal(stage,checkpoint);
            if(!hasPanels || !checkKeys.SequenceEqual(ids))throw new InvalidDataException("新模型词表校验失败");
            progress($"已保存 {done} 局模型，开始对战 {cfg.EvaluationName}");
            var (opponent,baseline)=reference.Value;
            var outcomes=new int[cfg.Tests];
            int[] old=new int[4],fresh=new int[4];
            // Both policies play the user's six against the same baseline opponent,
            // same opponent build, same random streams, and no exploration.
            int groupSize=cfg.CompareStages?threads:4;
            for(int pos=0;pos<cfg.Tests;pos+=groupSize)
            {
                int n=Math.Min(groupSize,cfg.Tests-pos);
                Parallel.For(0,n,parallel,j=>{
                    int seed=unchecked(cfg.Seed+100000+pos+j);
                    var initial=Start(mine,pool.Test[(pos+j)%pool.Test.Length],seed);
                    int Index(BagTrainer engine,Network net)=>engine.Game(initial,net,baseline,seed,cfg.Visits,null,token,opponent)
                        switch{1=>0,-1=>1,0=>2,_=>3};
                    if(!baselineReady)baselineOutcomes[pos+j]=Index(opponent,baseline);
                    outcomes[pos+j]=Index(this,candidate);
                    Interlocked.Increment(ref old[baselineOutcomes[pos+j]]);
                    Interlocked.Increment(ref fresh[outcomes[pos+j]]);
                });
                progress($"对测 {pos+n}/{cfg.Tests} 组 · 原模型 {old[0]} 胜 {old[1]} 负 · 新模型 {fresh[0]} 胜 {fresh[1]} 负");
            }
            baselineReady=true;
            token.ThrowIfCancellationRequested();
            bool pass=fresh[0]>=old[0] && fresh[1]<=old[1] && fresh[3]<=old[3] && fresh[0]+fresh[1]>=Math.Ceiling(.75*cfg.Tests);
            string name=$"系别·{catalog.Spirit(team[0].Id)!.Name}·{done}局·{DateTime.Now:MMdd-HHmmss}-{session[..5]}";
            string dest=pass?directory:Path.Combine(directory,"未通过");
            Directory.CreateDirectory(dest);
            var report=new Report(name,pass,done,total,old,fresh,backend);
            string path=Path.Combine(dest,name);
            File.WriteAllText(path+".json",JsonSerializer.Serialize(new{report,cfg,fromScratch=true,mine,league.Allowed,league.Excluded,league.Conflicts,pool.Species,
                unresolvedTrainingGames=attempts-done,validation=pool.Test,session,baselineOutcomes,outcomes,
                outcomeLabels=new[]{"胜","负","平","未决"}},new JsonSerializerOptions{WriteIndented=true,Encoder=System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping}));
            string temp=path+".partial";
            try
            {
                File.Copy(saved,temp);
                token.ThrowIfCancellationRequested();
                File.Move(temp,path+".net");
            }
            finally{if(File.Exists(temp))File.Delete(temp);}
            progress($"阶段结果 {done} 局 · {fresh[0]} 胜 {fresh[1]} 负 {fresh[2]} 平 {fresh[3]} 未决 · {name}");
            return report;
        }
    }
}
