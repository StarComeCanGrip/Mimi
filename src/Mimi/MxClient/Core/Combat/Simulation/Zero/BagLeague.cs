using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace MxClient.Core.Combat;

internal sealed record LeaguePet(uint Id,ushort Talent,ushort[] Moves)
{
    internal static LeaguePet From(AdvicePet p)=>new(p.Species,p.TalentLevel>0?p.TalentId:(ushort)0,
        [p.Slot1?.Id??0,p.Slot2?.Id??0,p.Slot3?.Id??0,p.Slot4?.Id??0]);
}

internal sealed record BagMember(LeaguePet Pet,ushort Hp,BattlePanelStats Stats,ushort Speed,byte Bond,byte Sex,byte Close,string Source)
{
    public ushort? OpeningHp {get;init;}
    public byte[]? OpeningPp {get;init;}
    internal static BagMember Read(TeamPet p,AdvicePet? seen)
    {
        if(p.Level!=100 || p.PanelAttack is not >0 || p.PanelDefense is not >0 || p.PanelMagic is not >0 ||
           p.PanelMagicDefense is not >0 || p.PanelSpeed is not >0 || p.BagMaxHp is not >0)
            throw new InvalidDataException($"第 {p.Slot} 位需要百级完整面板，请刷新背包。");
        var moves=p.Skills.Select(x=>x.Id).ToArray();
        if(seen!=null && !Matches(p,seen))seen=null;
        var g=seen?.Gear;
        var h=seen?.Guardian;
        ushort Total(ushort? raw,int? gear,int? guardian)=>checked((ushort)(raw!.Value+(gear??0)+(guardian??50)));
        var stats=new BattlePanelStats(Total(p.PanelAttack,g?.Attack,h?.Attack),Total(p.PanelDefense,g?.Defense,h?.Defend),
            Total(p.PanelMagic,g?.Magic,h?.MagicAttack),Total(p.PanelMagicDefense,g?.Resist,h?.MagicDefend));
        var id=(uint)p.Species;
        ushort talent=seen==null?TalentCatalog.Known(id):seen.TalentLevel>0?seen.TalentId:(ushort)0;
        return new(new(id,talent,moves),seen?.MaxHp??Total(p.BagMaxHp,0,null),stats,Total(p.PanelSpeed,g?.Speed,0),
            seen?.Affiliation??0,seen?.Sex??0,seen?.Closeness??100,
            seen!=null && g!=null && h!=null?"背包＋历史配装":"估计，需核对");
    }
    internal static bool Matches(TeamPet p,AdvicePet q)=>q.Species==p.Species && q.Level==p.Level &&
        q.PanelSpeed==p.PanelSpeed && q.Panel==new BattlePanelStats(p.PanelAttack,p.PanelDefense,p.PanelMagic,p.PanelMagicDefense) &&
        q.Moves().Select(m=>m.Id).Order().SequenceEqual(p.Skills.Select(m=>m.Id).Order());

    internal static BagMember[] Calibrate(TeamPet[] bag,BattleState state)
    {
        if(!bag.Select(x=>x.Slot).Order().SequenceEqual(Enumerable.Range(1,6)) ||
            state.Round!=0 || state.MyActiveIndex!=1 || state.MyGuardianStats==null || state.MySpirits.Count(x=>x.Id>0)!=6)
            throw new InvalidDataException("开局未读到六只宠物或守护数据，未覆盖原面板。");
        return bag.OrderBy(x=>x.Slot).Select(p=>{
            var live=state.MySpirits.SingleOrDefault(x=>x.Index==p.Slot);
            if(live==null || live.MaxHp==0 || live.Hp==0 || live.Hp>live.MaxHp || live.Id!=p.Species || live.Level!=p.Level ||
                !live.SkillIds.SequenceEqual(p.Skills.Select(m=>m.Id)))
                throw new InvalidDataException($"第 {p.Slot} 位与开局宠物或配招不符，请重新读取背包。");
            var panel=new BattlePanelStats(p.PanelAttack,p.PanelDefense,p.PanelMagic,p.PanelMagicDefense);
            if(live.OwnStats!=null && live.OwnStats!=panel || live.OwnPanelSpeed!=null && live.OwnPanelSpeed!=p.PanelSpeed)
                throw new InvalidDataException($"第 {p.Slot} 位面板发生变化，请重新读取背包。");
            var q=AdviceBoard.Project(live,live.Index==state.MyActiveIndex,null,state.Round) with
            {
                Panel=panel,PanelSpeed=p.PanelSpeed,Guardian=state.MyGuardianStats,
                Gear=BattleGear.From(live)??new BattleGear(0,0,0,0,0,0)
            };
            if(!Matches(p,q))throw new InvalidDataException("开局数据不完整，请重试。");
            var pp=p.Skills.Select((m,i)=>live.KnownPpAt(i)??checked((byte)m.Pp)).ToArray();
            return Read(p,q) with {Source="实战开局",OpeningHp=live.Hp,OpeningPp=pp};
        }).ToArray();
    }

    internal static (BagMember[] Team,LeaguePet[][] Foes) Snapshot(TeamPet[] pets)
    {
        var ordered=pets.OrderBy(p=>p.Slot).ToArray();
        if(!ordered.Select(x=>x.Slot).SequenceEqual(Enumerable.Range(1,6)))
            throw new InvalidDataException("请在背包中放满六只出战宠物。");
        var seen=new AdvicePet?[6];
        var teams=new List<LeaguePet[]>();
        string dir=BattleExperienceStore.Root;
        if(Directory.Exists(dir))
        foreach(string file in Directory.EnumerateFiles(dir,"*.json").OrderDescending().Take(100))
        {
            try
            {
                using var stream=File.OpenRead(file);
                var match=JsonSerializer.Deserialize<BattleExperience>(stream);
                if(match?.Steps is not {Length:>0})continue;
                var board=match.Steps[0].Before;
                if(board.Mine==null || board.Rival==null)continue;
                for(int i=0;i<6;i++)seen[i]??=board.Mine.FirstOrDefault(p=>Matches(ordered[i],p));
                if(match.Mode==21 && board.Rival.Length==6)
                    teams.Add(board.Rival.OrderByDescending(q=>q.Active).ThenBy(q=>q.Index).Select(LeaguePet.From).ToArray());
            }
            catch(Exception e) when(e is IOException or JsonException or UnauthorizedAccessException){ }
        }
        return (ordered.Select((p,i)=>Read(p,seen[i])).ToArray(),teams.ToArray());
    }
}

internal sealed class BagLeague
{
    private readonly CombatCatalog catalog;
    internal string Allowed {get;}
    internal string Excluded {get;}
    internal string Conflicts {get;}
    private readonly HashSet<int> types;
    private readonly HashSet<uint> bans=[];
    private readonly Dictionary<(uint,ushort,ushort),bool> complete=[];
    internal const string DefaultGroups="吉祥武王 圣尊武王\n柴可司机 普之舜舜 禁之舜舜 立春 桃夭\n紫薇莨儿 堇楹仙子 蔓羽毒后\n朝曦冰夕 圣域白狐 美狄亚 夜礼伊芙 踏云蹦影 墨菲斯\n伊里斯 伊莉斯";
    private readonly List<HashSet<string>> groups=[];
    internal BagLeague(CombatCatalog catalog,string allowed,string excluded,string conflicts=DefaultGroups)
    {
        this.catalog=catalog;
        Allowed=allowed;Excluded=excluded;Conflicts=conflicts;
        static string[] Split(string s)=>s.Split([' ',',','，','、',';','；','\r','\n','\t','/'],StringSplitOptions.TrimEntries|StringSplitOptions.RemoveEmptyEntries);
        types=[];
        foreach(string part in Split(allowed))
        {
            int type=Array.IndexOf(AttrChart.Names,part.TrimEnd('系'))+1;
            if(type==0)throw new InvalidDataException($"无法识别系别「{part}」。");
            types.Add(type);
        }
        if(types.Count<2)throw new InvalidDataException("六只宠物至少要有两个可用主系，请填写本周开放的系别。");
        foreach(string word in Split(excluded))
        {
            if(uint.TryParse(word,out uint id) && catalog.Spirit(id)!=null){bans.Add(id);continue;}
            var matches=catalog.AllSpirits.Where(x=>x.Name==word).ToArray();
            if(matches.Length==0)throw new InvalidDataException($"未找到禁宠「{word}」，请用图鉴全名或编号。");
            foreach(var p in matches)bans.Add(p.Id);
        }
        foreach(string line in conflicts.Split('\n',StringSplitOptions.RemoveEmptyEntries|StringSplitOptions.TrimEntries))
        {
            var group=Split(line).ToHashSet();
            foreach(string name in group)
                if(!catalog.AllSpirits.Any(p=>p.Name==name))throw new InvalidDataException($"互斥名单中的「{name}」不在图鉴内");
            if(group.Count<2)throw new InvalidDataException("每行互斥名单至少填写两只宠物");
            groups.Add(group);
        }
    }
    internal int Element(LeaguePet pet)=>catalog.Spirit(pet.Id)?.Element??0;
    // 普通开局探测不会触发寒冰裂地的解冻分支，不能把探测上下界当成自博弈伤害。
    internal static string? TrainingGap(LeaguePet pet)=>pet.Moves.Contains((ushort)1038)
        ?"寒冰裂地(1038)冰冻目标伤害待实测":null;
    private bool Modeled(LeaguePet pet,ushort id)
    {
        if(BattleSimulation.HasDedicatedRule(id) || pet.Id==2348 && id==1680)return true;
        var key=(pet.Id,pet.Talent,id);
        if(complete.TryGetValue(key,out bool result))return result;
        var state=new CombatModel().State;
        state.MyActiveIndex=state.RivalActiveIndex=1;
        var actor=new SpiritState{Index=1,Id=pet.Id,Level=100,Hp=600,MaxHp=600,TalentId=pet.Talent,
            TalentLevel=(ushort)(pet.Talent==0?0:1)};
        actor.SkillIds[0]=id;
        state.MySpirits.Add(actor);
        state.RivalSpirits.Add(new SpiritState{Index=1,Id=pet.Id,Level=100,Hp=600,MaxHp=600});
        return complete[key]=new BattleSimulation(catalog,state,new SimLine("检查配招",[])).PartialMoves.Length==0;
    }
    internal string? Issue(LeaguePet p)
    {
        var species=catalog.Spirit(p.Id);
        if(species==null)return $"未知宠物 #{p.Id}";
        if(bans.Contains(p.Id))return $"{species.Name} 已禁赛";
        if(!types.Contains(species.Element))return $"{species.Name} 的主属性{AttrChart.Name(species.Element)}系未开放";
        if(p.Moves.Length!=4 || p.Moves.Distinct().Count()!=4)return $"{species.Name} 需要四个不同技能";
        if(TrainingGap(p) is string gap)return gap;
        foreach(ushort id in p.Moves)
        {
            var m=catalog.Skill(id);
            if(m==null || m.PpMax is <1 or >255 || !Modeled(p,id))
                return $"{species.Name} 的 {m?.Name}（{id}）缺少完整模拟规则";
        }
        return null;
    }
    internal string? Check(LeaguePet[] team)
    {
        if(team.Length!=6)return "系别训练需要六只宠物";
        foreach(var p in team)if(Issue(p) is string error)return error;
        foreach(var group in team.GroupBy(Element))
            if(group.Count()>3)return $"{AttrChart.Name(group.Key)}系有 {group.Count()} 只，每个主系最多 3 只";
        foreach(var group in groups)
        {
            var present=team.Select(p=>catalog.Spirit(p.Id)!.Name).Where(group.Contains).ToArray();
            if(present.Length>1)return string.Join("、",present)+" 不可同时参赛";
        }
        return null;
    }
    // 一个物种共用血脉和技能池。实战模板保留格位，只有新增组合按技能首次出现顺序排位。
    private sealed record SpeciesPool(uint Id,int[] Talents,ushort[][] Presets)
    {
        internal IEnumerable<ushort[]> Moves(bool combine)
        {
            foreach(var preset in Presets)yield return preset;
            if(!combine || Presets.Length==1)yield break;
            var skills=Presets.SelectMany(m=>m).Distinct().ToArray();
            var known=Presets.Select(m=>string.Join(",",m.Order())).ToHashSet();
            for(int a=0;a<skills.Length-3;a++)
            for(int b=a+1;b<skills.Length-2;b++)
            for(int c=b+1;c<skills.Length-1;c++)
            for(int d=c+1;d<skills.Length;d++)
            {
                ushort[] moves=[skills[a],skills[b],skills[c],skills[d]];
                if(!known.Contains(string.Join(",",moves.Order())))yield return moves;
            }
        }
    }
    private static readonly Lazy<SpeciesPool[]> Pools=new(()=>
    {
        using var file=typeof(BagLeague).Assembly.GetManifestResourceStream("Mimi.Zero.Moves")!;
        var pools=JsonSerializer.Deserialize<SpeciesPool[]>(file)!;
        var seen=new HashSet<uint>();
        foreach(var p in pools)
            if(p.Id==0 || !seen.Add(p.Id) || p.Talents.Length==0 || p.Presets.Length==0 ||
               p.Presets.Any(m=>m.Length!=4 || m.Contains((ushort)0) || m.Distinct().Count()!=4))
                throw new InvalidDataException($"物种或配招配置无效 #{p.Id}");
        return pools;
    });
    internal static LeaguePet[] Defaults(bool combine=false)
    {
        return (from p in Pools.Value
                from talent in p.Talents.Select(t=>t==-1?TalentCatalog.Known(p.Id):checked((ushort)t)).Distinct()
                from moves in p.Moves(combine)
                select new LeaguePet(p.Id,talent,[..moves])).ToArray();
    }

    // 只在生成新训练阵容时替换旧缓存及历史配招，保留回放、实战背包和既有对测阵容。
    internal static IEnumerable<LeaguePet> TrainingLoadouts(IEnumerable<LeaguePet> source)
    {
        bool emittedMonarch=false;
        var rescue=new HashSet<uint>();
        foreach(var pet in source)
        {
            // 保留真实录像和不带复活的配招。复活套按实战槽序，避免混搭出缺少神圣庇护的组合。
            if(pet.Id is 2297 or 2717 && pet.Moves.Contains((ushort)1369))
            {
                if(rescue.Add(pet.Id))
                    foreach(var preset in Defaults().Where(x=>x.Id==pet.Id && x.Moves.Contains((ushort)1369)))
                        yield return preset;
                continue;
            }
            if(pet.Id!=2374){yield return pet;continue;}
            if(emittedMonarch)continue;
            emittedMonarch=true;
            yield return Defaults().Single(p=>p.Id==2374);
        }
    }

    internal static IEnumerable<LeaguePet> CompleteObserved(LeaguePet observed, IEnumerable<LeaguePet> presets)
    {
        if (observed.Moves.Length != 4) yield break;
        if (observed.Moves.All(id => id != 0))
        {
            yield return observed;
            yield break;
        }
        if (observed.Id is not (2528 or 2941)) yield break;
        var known = observed.Moves.Where(id => id != 0).ToArray();
        if (known.Length == 0 || known.Distinct().Count() != known.Length) yield break;

        foreach (var preset in presets)
        {
            if (preset.Id != observed.Id || preset.Talent != observed.Talent || !preset.Moves.Contains((ushort)1132) ||
                !known.All(preset.Moves.Contains)) continue;
            var moves = (ushort[])observed.Moves.Clone();
            var missing = preset.Moves.Where(id => !known.Contains(id)).ToArray();
            int next = 0;
            for (int slot = 0; slot < moves.Length; slot++)
                if (moves[slot] == 0) moves[slot] = missing[next++];
            yield return observed with { Moves = moves };
        }
    }

    internal sealed record Pool(LeaguePet[][] Train,LeaguePet[][] Test,int Species);
    internal Pool Opponents(LeaguePet[] mine,LeaguePet[][] history,int seed,int games=256,int tests=32)
    {
        if(Check(mine) is string error)throw new InvalidDataException(error);
        // Each species is drawn independently of our own roster. Replays supply
        // move sets only. No old policy, team weights or win labels enter the draw.
        var presets=Defaults();
        var options=TrainingLoadouts(Defaults(combine:true).Concat(history.SelectMany(t=>t).SelectMany(p=>CompleteObserved(p,presets))).Concat(mine)).Where(p=>Issue(p)==null)
            .GroupBy(p=>p.Id).Select(g=>g.DistinctBy(p=>(p.Talent,string.Join(",",p.Moves))).ToArray()).ToArray();
        var random=new Random(seed);
        string Key(LeaguePet[] team)=>string.Join(",",team.Select(x=>x.Id).Order());
        var choices=new List<LeaguePet[]>();
        int target=games+tests;
        for(int i=0;i<target*32 && choices.Count<target;i++)
        {
            random.Shuffle(options);
            var team=options.Take(6).Select(g=>g[random.Next(g.Length)]).ToArray();
            if(Check(team)==null)choices.Add(team);
        }
        if(choices.Count==0)throw new InvalidDataException("本期无法组成六只合规对手。");
        var ownKey=Key(mine);
        var hold=choices.Where(t=>Key(t)!=ownKey).DistinctBy(Key).Take(tests).ToArray();
        if(hold.Length>0)
        {
            var held=hold.Select(Key).ToHashSet();
            choices.RemoveAll(t=>held.Contains(Key(t)));
        }
        else
        {
            // A single legal six can still be tested against unseen leads.
            hold=choices.Where(t=>t[0].Id!=mine[0].Id).Take(1).ToArray();
            if(hold.Length==0)throw new InvalidDataException("本期没有可分开的验证首发。");
            choices.RemoveAll(t=>t[0].Id==hold[0][0].Id);
        }
        // Include one exact mirror. Its stats are still sampled independently.
        var train=new LeaguePet[games][];
        train[0]=mine.ToArray();
        for(int i=1;i<games;i++)train[i]=choices.Count>0?choices[(i-1)%choices.Count]:mine.ToArray();
        return new(train,hold,options.Length);
    }
}
