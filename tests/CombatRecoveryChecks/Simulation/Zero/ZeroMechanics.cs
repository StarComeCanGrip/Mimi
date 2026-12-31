using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    // Standardized one-turn experiments on clones. They are offline inputs,
    // never extra search visits or a second implementation of skill rules.
    private void Mechanics(string folder)
    {
        var builds=JsonSerializer.Deserialize<LeaguePet[]>(File.ReadAllText(Path.Combine(folder,"builds.json")))!;
        var template=BagLeague.Defaults().Where(p=>new uint[]{3048,2941,3229,2378,3174,3109}.Contains(p.Id))
            .DistinctBy(p=>p.Id).OrderBy(p=>p.Id==3048?0:1).ToArray();
        var runner=new BagTrainer(catalog);
        var result=new List<object>();
        foreach(var build in builds)
        {
            var team=template.Select((p,i)=>new BagMember(i==0?build:p,700,new(480,400,480,400),355,3,1,100,"probe")).ToArray();
            if(build.Moves.Contains((ushort)0))
                team[0]=team[0] with {OpeningPp=build.Moves.Select(id=>(byte)(id==0?0:catalog.Skill(id)!.PpMax)).ToArray()};
            var state=runner.Start(team,template,331);
            var enemy=state.RivalActive!;
            enemy.OwnStats=new(440,400,440,400);
            enemy.MaxHp=700;
            var own=state.MyActive!;
            foreach(var reserve in state.MySpirits.Skip(1))reserve.Hp=350;
            foreach(var pet in state.MySpirits.Concat(state.RivalSpirits))
                for(int i=0;i<4;i++)if(pet.SkillIds[i]!=0)pet.SetKnownPp(i,(byte)Math.Max(1,pet.KnownPpAt(i)!.Value-2));
            foreach(var id in build.Moves)
            {
                if(id==0)continue;
                var skill=catalog.Skill(id)!;
                var probes=new List<float[]>();
                for(int mode=0;mode<6;mode++)
                {
                    bool first=mode%2==0;
                    own.Hp=(ushort)(mode<2?600:310);
                    enemy.Hp=(ushort)(mode<2?350:700);
                    enemy.Stages[0]=mode>=2?2:0;
                    enemy.Stages[2]=mode>=2?1:0;
                    int power=0,received=0;
                    var line=new SimLine("技能特征",[]){ReplayFirst=first,
                        ObservePower=(mine,_,amount)=>{if(mine)power+=amount;else received+=amount;}};
                    enemy.SkillIds[0]=(ushort)(mode>=4?1097:template[0].Moves[0]);
                    enemy.SetKnownPp(0,(byte)(mode>=4?3:Math.Max(1,catalog.Skill(template[0].Moves[0])!.PpMax-2)));
                    var sim=new BattleSimulation(catalog,state,line);
                    if(sim.PartialMoves.Length>0)
                        throw new InvalidDataException($"{build.Id} {string.Join(',',sim.PartialMoves)}");
                    var rule=BattleAccuracy.Rule(skill,own,enemy,0,state,catalog,first:first);
                    int foeMove=mode>=4?1097:261;
                    int Total(SpiritState p)=>Enumerable.Range(0,4).Sum(i=>(int)p.KnownPpAt(i)!.Value);
                    int prev=Total(sim.State.RivalActive!);
                    int init=sim.Initiative(true,id);
                    var turn=sim.Play(id,foeMove);
                    if(sim.AppliedPartial || sim.Unresolved)throw new InvalidDataException($"未完整模拟 {id}");
                    var p=sim.State.MySpirits[0];
                    var t=sim.State.RivalSpirits[0];
                    int change=Total(p)-Total(own)+1;
                    probes.Add([
                        init/16f,skill.PowerValue/200f,skill.PpMax/30f,
                        rule==HitRule.Guaranteed?1:0,rule==HitRule.GuaranteedEffects?1:0,
                        power/700f,received/700f,(enemy.Hp-t.Hp)/700f,(p.Hp-own.Hp)/700f,
                        (p.Hp-own.Hp+received)/700f,p.AbsorbingShield/500f,
                        turn.Mine.Guards.DefaultIfEmpty().Max()/8f,turn.Mine.Dodge?1:0,
                        turn.Rival.ControlLeft/4f,turn.Rival.Lock/4f,BindRules.Active(t)?1:0,
                        (prev-Total(t)-1)/8f,change/8f,turn.Rival.ExtraCost/4f,
                        (float)p.Stages.Sum(x=>Math.Max(0,(int)x))/6,
                        (float)(enemy.Stages.Sum()-t.Stages.Sum())/6,
                        (sim.State.MySpirits.Skip(1).Sum(q=>q.Hp)-1750)/1750f,
                        (state.RivalSpirits.Skip(1).Sum(q=>q.Hp)-sim.State.RivalSpirits.Skip(1).Sum(q=>q.Hp))/2000f,
                        turn.FieldLeft/8f,turn.Rival.Active!=1?1:0,turn.Mine.Active!=1?1:0,
                        t.Buffs.Count/4f,sim.LegalActions(true).Length==1?1:0
                    ]);
                }
                result.Add(new{pet=build.Id,move=id,name=skill.Name,probes});
            }
        }
        File.WriteAllText(Path.Combine(folder,"probes.json"),JsonSerializer.Serialize(result,Options));
        Console.WriteLine($"{builds.Length} loadouts, {result.Count*6} simulations");
    }

    private void MechanicsArena(string report,string folder,string[] models)
    {
        var root=JsonSerializer.Deserialize<JsonElement>(File.ReadAllText(report));
        var held=root.GetProperty("validation").Deserialize<LeaguePet[][]>()!;
        var mine=root.GetProperty("mine").Deserialize<BagMember[]>()!;
        var rules=new BagLeague(catalog,root.GetProperty("Allowed").GetString()!,root.GetProperty("Excluded").GetString()!);
        if(held.Length!=128 || held.Any(t=>rules.Check(t)!=null))throw new InvalidDataException("验证阵容无效");
        var rival=Path.Combine(Directory.GetParent(Path.GetDirectoryName(report)!)!.FullName,"灿灿号 3072局 · 78宠.net");
        foreach(var name in models)
        {
            var model=Path.Combine(folder,name+".net");
            var timer=System.Diagnostics.Stopwatch.StartNew();
            var outcomes=new BagTrainer(catalog).ReplayEvaluation(mine,held,model,rival,128,331,default);
            var expected=root.GetProperty("baselineOutcomes").Deserialize<int[]>()!;
            if(name=="reference" && !outcomes.SequenceEqual(expected))throw new InvalidDataException("原版复测不一致");
            var score=Enumerable.Range(0,4).Select(i=>outcomes.Count(x=>x==i)).ToArray();
            Console.WriteLine($"{name} {string.Join('/',score)} {timer.Elapsed.TotalSeconds:f1}s");
            File.WriteAllText(Path.Combine(folder,name+".arena.json"),JsonSerializer.Serialize(new{outcomes,score}));
        }
    }
}
