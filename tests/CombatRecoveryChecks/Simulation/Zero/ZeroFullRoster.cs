using System.Text.Json;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private BattleState MixedStart(LeaguePet[] left,LeaguePet[] right,int seed)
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
        return RandomBuilds(new(17,0,state,[]),seed,out _).State;
    }

    private void AllRoster(string dir)
    {
        Directory.CreateDirectory(dir);
        var all=BagLeague.Defaults().ToList();
        // Dedicated simulator fixtures, including a sibling with the same move rules.
        all.AddRange(new LeaguePet[]{
            new(2377,0,[1762,1438,1763,1761]),new(2377,0,[1762,1763,1761,1764]),
            new(2179,1,[1460,437,1459,1442]),new(1400,0,[241,232,247,0]),
            new(2528,0,[1992,1993,500,1994]),
            new(3406,75,[3907,3908,2399,1112]),new(3300,105,[3652,3651,1768,3650]),
            new(3446,126,[3994,3995,3996,3993]),new(3338,114,[3748,3746,3747,3744]),
            new(3423,TalentCatalog.Known(3423),[3938,3939,3940,3941]),
            new(3244,95,[3452,3454,3455,3456]),new(3147,66,[3208,3209,1540,1429]),
            new(3004,0,[2796,2797,2798,2799]),new(2792,0,[2397,2398,2399,1284]),
            new(2665,0,[2379,2380,1455,614]),new(3409,128,[3917,3916,3919,3915])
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
                    observed.Add(new(p.Species,p.TalentId,moves));
                }
            }
            Save("observed",observed.DistinctBy(p=>(p.Id,p.Talent,string.Join(",",p.Moves))));
        }
        if(File.Exists(logs))all.AddRange(JsonSerializer.Deserialize<LeaguePet[]>(File.ReadAllText(logs))!);
        var builds=new List<LeaguePet>();
        var rejected=new List<object>();
        var test=all.First(p=>p.Id==3048);
        foreach(var p in all.DistinctBy(p=>(p.Id,p.Talent,string.Join(",",p.Moves.Order()))))
        {
            if(p.Moves.Length!=4 || p.Moves.Where(m=>m>0).Distinct().Count()<3 ||
               p.Moves.Any(m=>m!=0 && catalog.Skill(m)?.PpMax is not (>0 and <=255)) || catalog.Spirit(p.Id)==null)
                throw new InvalidDataException($"invalid move set for {p.Id}");
            var sim=new BattleSimulation(catalog,MixedStart([p],[test],91),new("audit",[]));
            if(sim.PartialMoves.Length!=0)
                rejected.Add(new{p.Id,name=catalog.Spirit(p.Id)!.Name,p.Moves,missing=sim.PartialMoves});
            else builds.Add(p);
        }
        var roster=builds.Select(p=>p.Id).Distinct().Order().ToArray();
        var labels=new[]{int.MinValue,0}.Concat(builds.SelectMany(p=>p.Moves.Where(m=>m!=0)
            .Select(id=>(int)id).Append(-(int)p.Id)).Distinct().Order()).Append(BattleContextKey).ToArray();
        void Save(string name,object value)=>File.WriteAllText(Path.Combine(dir,name+".json"),JsonSerializer.Serialize(value,Options));
        Save("roster",roster.Select(id=>new {id,name=catalog.Spirit(id)!.Name}));
        Save("rejected",rejected);
        Save("builds",builds);
        Save("schema",new {ids=labels,Width=184+6*labels.Length,panels=true});
        Console.WriteLine($"species {roster.Length}, loadouts {builds.Count}, rejected variants {rejected.Count}");
        Mechanics(dir);
    }
}
