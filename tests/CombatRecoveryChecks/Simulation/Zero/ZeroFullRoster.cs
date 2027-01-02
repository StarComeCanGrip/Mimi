using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private static LeaguePet[] ReadTrainingLoadouts(string folder)
    {
        var builds=JsonSerializer.Deserialize<LeaguePet[]>(File.ReadAllText(Path.Combine(folder,"builds.json")))
            ?? throw new InvalidDataException("训练配招为空");
        return BagLeague.TrainingLoadouts(builds).ToArray();
    }

    private BattleState MixedStart(LeaguePet[] left,LeaguePet[] right,int seed,bool lightSnowBelow20=false)
    {
        var state=new CombatModel().State;
        state.CombatType=17;
        state.Bar=CombatBar.From(17);
        state.MyActiveIndex=state.RivalActiveIndex=1;
        var rng=new Random(seed);
        void Add(List<SpiritState> side,LeaguePet p)
        {
            var actor=new SpiritState{Id=p.Id,Index=side.Count+1,Hp=600,MaxHp=600,Level=100,
                TalentId=p.Talent,TalentLevel=(ushort)(p.Talent>0?1:0),Sex=(byte)rng.Next(1,3),Closeness=100,
                IsOpeningEntry=side.Count==0};
            for(int j=0;j<4;j++)
            {
                ushort id=actor.SkillIds[j]=p.Moves[j];
                actor.SetKnownPp(j,(byte)(id==0?0:catalog.Skill(id)!.PpMax));
            }
            side.Add(actor);
        }
        foreach(var pet in left)Add(state.MySpirits,pet);
        foreach(var pet in right)Add(state.RivalSpirits,pet);
        var initial=RandomBuilds(new(17,0,state,[]),seed,out _).State;
        if(lightSnowBelow20)ApplyLightSnowOpening(initial);
        return initial;
    }

    // Derive HP from the final panel. No change to species frequency, PP or lock threshold.
    internal static void ApplyLightSnowOpening(BattleState state)
    {
        foreach(var pet in state.MySpirits.Concat(state.RivalSpirits))
            if(pet.Id==2368 && !pet.Died && pet.MaxHp>5)
                pet.Hp=(ushort)Math.Min((int)pet.Hp,(pet.MaxHp-1)/5);
    }

    private void AllRoster(string dir)
    {
        Directory.CreateDirectory(dir);
        var all=BagLeague.Defaults(combine:true).ToList();
        // Three-slot fixture and incomplete candidates kept outside the shared four-skill pool.
        all.AddRange(new LeaguePet[]{
            new(1400,0,[241,232,247,0]),new(2427,5,[1805,1806,1807,1808]),
            new(3244,95,[3452,3454,3455,3456]),new(3147,66,[3208,3209,1540,1429])
        });
        var logs=Path.Combine(dir,"observed.json");
        if(!File.Exists(logs) && Directory.Exists(BattleExperienceStore.Root))
        {
            var observed=new List<LeaguePet>();
            foreach(string file in Directory.EnumerateFiles(BattleExperienceStore.Root,"*.json").Order())
            {
                using var stream=File.OpenRead(file);
                var game=JsonSerializer.Deserialize<BattleExperience>(stream);
                if(game?.Steps is not {Length:>0})continue;
                var board=game.Steps[0].Before;
                foreach(var p in board.Mine.Concat(board.Rival))
                {
                    var moves=p.Moves().Select(m=>m.Id).ToArray();
                    if(p.Species==0 || moves.Length>4 || moves.Distinct().Count()!=moves.Length || moves.Length<3)continue;
                    Array.Resize(ref moves,4);
                    observed.Add(new(p.Species,p.TalentLevel>0?p.TalentId:(ushort)0,moves));
                }
            }
            Save("observed",observed.DistinctBy(p=>(p.Id,p.Talent,string.Join(",",p.Moves))));
        }
        if(File.Exists(logs))all.AddRange(JsonSerializer.Deserialize<LeaguePet[]>(File.ReadAllText(logs))!);
        var builds=new List<LeaguePet>();
        var rejected=new List<object>();
        var test=all.First(p=>p.Id==3048);
        foreach(var p in BagLeague.TrainingLoadouts(all).DistinctBy(p=>(p.Id,p.Talent,string.Join(",",p.Moves))))
        {
            if(p.Moves.Length!=4 || p.Moves.Where(m=>m>0).Distinct().Count()<3 ||
               p.Moves.Any(m=>m!=0 && catalog.Skill(m)?.PpMax is not (>0 and <=255)) || catalog.Spirit(p.Id)==null)
                throw new InvalidDataException($"invalid move set for {p.Id}");
            var sim=new BattleSimulation(catalog,MixedStart([p],[test],91),new("audit",[]));
            string[] missing=BagLeague.TrainingGap(p) is string gap?[..sim.PartialMoves,gap]:sim.PartialMoves;
            if(missing.Length!=0)
                rejected.Add(new{p.Id,name=catalog.Spirit(p.Id)!.Name,p.Talent,p.Moves,missing});
            else builds.Add(p);
        }
        var roster=builds.Select(p=>p.Id).Distinct().Order().ToArray();
        var labels=new[]{int.MinValue,0}.Concat(builds.SelectMany(p=>p.Moves.Where(m=>m!=0)
            .Select(id=>(int)id).Append(-(int)p.Id)).Distinct().Order()).Concat(ContextKeys(builds.Select(p=>p.Talent)))
            .Concat(Enumerable.Range(SkillEffectBase,SkillEffectColumns)).Append(EndgameKey)
            .Concat(Enumerable.Range(OutcomeBase,OutcomeColumns+4)).ToArray();
        void Save(string name,object value)=>File.WriteAllText(Path.Combine(dir,name+".json"),JsonSerializer.Serialize(value,Options));
        Save("roster",roster.Select(id=>new {id,name=catalog.Spirit(id)!.Name}));
        Save("rejected",rejected);
        Save("builds",builds);
        Save("schema",new {ids=labels,Width=184+6*labels.Length,panels=true});
        Console.WriteLine($"species {roster.Length}, loadouts {builds.Count}, rejected variants {rejected.Count}");
        Mechanics(dir);
    }
}
