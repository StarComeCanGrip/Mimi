using MxClient.Core.Combat;

// One independent branch. A positive command is a skill ID, negative a team index, 0 asks our local advisor.
internal sealed partial class BattleSimulation
{
    internal sealed record Snapshot(int Active, int[] Hp, int Shield, int[] Pp, int[] Stages,
        int Lock, bool Dodge, int[] Guards, int[] Skills, int ExtraCost, bool Marked, bool Confused)
    {
        public override string ToString() => $"#{Active} 血[{string.Join("/",Hp)}] 盾{Shield} PP[{string.Join("/",Pp)}]" +
            (Lock > 0 ? $" 禁锢{Lock}" : "") + (Dodge ? " 闪避" : "");
    }

    internal sealed record Turn(uint Round, string[] Actions, int Field, int FieldLeft, Snapshot Mine,
        Snapshot Rival, int MineLoss, int RivalLoss, bool Finished)
    {
        public override string ToString() => $"R{Round} {string.Join(" → ",Actions)}\n  我{Mine}  敌{Rival}  场{Field}余{FieldLeft}  全队净损{MineLoss}/{RivalLoss}";
    }

    private sealed class Status
    {
        internal int Locked, Extra, Electron, Record, RecordedSkill, Confused, ExtraFloor, PriorityPenalty;
        internal bool HadShield, Dodge, Reverse, Mark, MatrixUsed, FullSoul, Hurt, Paralyzed, Ink, NeutralAttack;
        internal DuelPet Duel;
        internal bool Fear;
        internal int Pierced, PierceTurns, MoonCharge;
        internal int LastSkill;
    }

    private readonly CombatCatalog catalog;
    private readonly SimLine line;
    private readonly Dictionary<SpiritState,Status> effects = new();
    private readonly List<string> log = [];
    private readonly int[] initialHp;
    internal BattleState State { get; }
    private int turn;
    private bool rivalMissed;
    private SpiritState Mine => State.MyActive!;
    private SpiritState Rival => State.RivalActive!;
    private List<SpiritState> Team(bool mine) => mine ? State.MySpirits : State.RivalSpirits;
    private SpiritState Lead(bool mine) => mine ? Mine : Rival;
    private Status Fx(SpiritState p) => effects[p];
    private int Health(bool mine) => Team(mine).Sum(p => (int)p.Hp);
    private int Field => State.Weather.ActiveId;

    internal BattleSimulation(CombatCatalog catalog, BattleState initial, SimLine line, bool priorColdHit = false, int? rivalExtraActions = null)
    {
        this.catalog = catalog;
        this.line = line;
        if (line.Roll is < 0 or > 1) throw new ArgumentException("Roll 范围为 0 到 1");
        State = initial.Copy();
        initialHp = [Health(true), Health(false)];
        foreach (var p in State.MySpirits.Concat(State.RivalSpirits))
        {
            var mark = p.TalentDisplayMarks.Values.FirstOrDefault(m => m.Key == "crystal_electron");
            var left = System.Text.RegularExpressions.Regex.Match(mark?.Summary ?? "", @"剩([1-9])回合");
            int duration = left.Success ? int.Parse(left.Groups[1].Value) : mark == null ? 0 : 1;
            effects[p] = new Status { Extra = p.ExtraPp && mark == null ? 1 : 0, Electron = duration,
                MatrixUsed = p.Id == 3300 && p.Stages[1] > 0 && p.Stages[3] > 0 };
        }
        Fx(Rival).ExtraFloor = rivalExtraActions ?? 0;
        Fx(Rival).Dodge = priorColdHit || State.RivalHistory.Current(State.Round, Rival).ColdHit;
    }

    private Snapshot Capture(bool mine)
    {
        var p = Lead(mine);
        return new(p.Index, Team(mine).OrderBy(a => a.Index).Select(a => (int)a.Hp).ToArray(), p.Shield,
            Enumerable.Range(0,4).Select(i => (int?)p.KnownPpAt(i) ?? -1).ToArray(), p.Stages.ToArray(),
            Fx(p).Locked, Fx(p).Dodge, p.Guards.Where(g => g.Active).Select(g => g.Turns).ToArray(),
            p.SkillIds.Select(id => (int)id).ToArray(), Math.Max(Fx(p).ExtraFloor,Math.Max(Fx(p).Extra,Fx(p).Electron)), Fx(p).Mark, Fx(p).Confused > 0);
    }

    private int Choose(bool mine, int id)
    {
        var p = Lead(mine);
        if (p.Died) throw new InvalidOperationException("前台已阵亡，请先补位");
        if (Fx(p).Locked > 0) return 0;
        if (Fx(p).Duel.Repeat) return 1112;
        if (id == 0 && mine)
        {
            var advice = BattleAdvisor.Recommend(State,catalog) ?? throw new InvalidOperationException("本地无建议");
            id = advice.Slot < 0 ? advice.Slot : p.SkillIds[advice.Slot - 1];
        }
        if (id < 0)
        {
            if (!Team(mine).Any(t => t.Index == -id && t != p && !t.Died))
                throw new ArgumentException($"无效换宠 {id}");
            return id;
        }
        int slot = id is > 0 and <= ushort.MaxValue ? Array.IndexOf(p.SkillIds,(ushort)id) : -1;
        if (slot < 0 || p.KnownPpAt(slot) is not > 0) throw new ArgumentException($"技能 {id} 未携带、无PP或PP未知");
        if (!Shared(id) && !Supported(id)) throw new NotSupportedException($"尚未实现技能 {id} {catalog.Skill((uint)id)?.Name}");
        return id;
    }

    private bool First(int a, int b)
    {
        if (State.ForcedMineFirst is bool forced) return forced;
        int Speed(SpiritState pet)
        {
            int panel = pet.OwnPanelSpeed ?? BattlePetSpeeds.Maximum(pet,catalog) ??
                throw new InvalidOperationException("同先手时没有速度数据");
            return BattlePetSpeeds.Effective(pet,panel).Low;
        }
        int diff = Initiative(true,a) - (a > 0 ? Fx(Mine).PriorityPenalty : 0) - Initiative(false,b) + (b > 0 ? Fx(Rival).PriorityPenalty : 0);
        if (diff == 0) diff = Speed(Mine) - Speed(Rival);
        return diff == 0 ? line.MineWinsTie : Field == 7 ? diff < 0 : diff > 0;
    }

    internal Turn Play(int mine, int rival)
    {
        log.Clear();
        rivalMissed = false;
        turn++;
        if (Mine.Died && !Rival.Died && rival != 0 || Rival.Died && !Mine.Died && mine != 0)
            throw new ArgumentException("补位是独立步骤，存活方请填 0");
        foreach (var side in new[]{true,false})
        {
            if (!Lead(side).Died) continue;
            int id = side ? mine : rival;
            if (id >= 0 || !Team(side).Any(p => p.Index == -id && !p.Died))
                throw new ArgumentException("阵亡后请给出负阵位补位，另一侧填 0");
            Switch(side, -id);
            log.Add((side ? "我" : "敌") + $"补位{-id}");
        }
        if (log.Count > 0) return Result(false);
        var originalRival = Rival;
        var a = Choose(true,mine);
        var b = Choose(false,rival);
        foreach (var p in new[] { Mine, Rival }) { Fx(p).Hurt = false; Fx(p).Reverse = false; Fx(p).HadShield = p.Shield > 0; }
        foreach(var pet in new[]{Mine,Rival})
            if (FixedDamageForecast.Protected(pet,1952)) pet.Shield=Math.Max(150,pet.Shield);
        bool first = First(a,b);
        Fx(Mine).PriorityPenalty = Fx(Rival).PriorityPenalty = 0;
        Act(first, first ? a : b, first ? b : a, true);
        if (!Mine.Died && !Rival.Died) Act(!first, first ? b : a, first ? a : b, false);
        FinishDuel();
        State.Round++;
        State.RivalHistory = b > 0 && originalRival == Rival && !Rival.Died
            ? State.RivalHistory.Observe(State.Round,Rival,Rival.Index,(uint)b,missed:rivalMissed) : default;
        return Result(true);

        Turn Result(bool played) => new(State.Round + (played ? 0u : 1u),log.ToArray(),Field,State.WeatherLeft,
            Capture(true),Capture(false),initialHp[0]-Health(true),initialHp[1]-Health(false),
            Health(true)==0 || Health(false)==0);
    }

    private void Switch(bool mine,int index)
    {
        var old = Lead(mine);
        var next = Team(mine).Single(p => p.Index == index);
        Fx(old).Mark = Fx(old).Dodge = false;
        Fx(old).Electron = 0;
        Fx(old).Duel.Marks=Fx(old).Duel.Uses=Fx(old).Duel.Reverse=0;
        Fx(old).PierceTurns=0;
        old.TalentDisplayMarks.Remove("veil_fog");
        old.TalentDisplayMarks.Remove("veil_blade");
        old.ExtraPp = Fx(old).Extra > 0;
        if (mine) State.MyActiveIndex = index; else State.RivalActiveIndex = index;
        if (next.Id == 3446 && next.TalentLevel > 0)
            next.Shield = Math.Min(200,100+(next.MaxHp-next.Hp)/2);
    }

    private void Act(bool mine,int id,int opponent,bool first)
    {
        string side = mine ? "我" : "敌";
        var p = Lead(mine);
        var target = Lead(!mine);
        var fx = Fx(p);
        if (id == 0) { fx.Locked--; fx.Duel.Repeat=false; log.Add(side+"禁锢停动"); return; }
        if (id < 0) { Switch(mine,-id); log.Add(side+"换"+(-id)); return; }
        if (fx.Fear) { fx.Duel.Repeat=false; log.Add(side+"恐惧停动"); return; }
        if (fx.Paralyzed && line.Paralyzed?.Contains(turn) == true)
        { log.Add(side+"麻醉停动"); fx.Paralyzed = false; return; }
        fx.Paralyzed = false;
        var move = catalog.Skill((uint)id)!;
        int slot = Array.IndexOf(p.SkillIds,(ushort)id);
        int cost = 1 + (fx.Extra > 0 || fx.ExtraFloor > 0 && fx.Electron == 0 ? 1 : 0) + (fx.Electron > 0 ? 1 : 0);
        if (fx.ExtraFloor > 0) fx.ExtraFloor--;
        if (!fx.Duel.Repeat) Change(p,slot,-cost);
        if (fx.Extra > 0) fx.Extra--;
        if (fx.Electron > 0) fx.Electron--;
        p.ExtraPp = fx.Extra > 0 || fx.Electron > 0 || fx.ExtraFloor > 0;
        fx.Dodge = false;
        fx.LastSkill = id;
        var rule = BattleAccuracy.Rule(move,p,target,Field,State,catalog,first:first);
        if (id==3908 && Fx(target).Duel.Marked) rule=HitRule.Guaranteed;
        bool dodge = Fx(target).Dodge && id is not (2397 or 3650);
        bool forcedMiss = (mine ? line.MissMine : line.MissRival)?.Contains(turn) == true;
        bool miss = !BattleAccuracy.Lands(rule,false,dodge && !(rule == HitRule.Conditional && line.ThroughDodge?.Contains(id) == true),forcedMiss);
        if (dodge && !miss) log.Add(rule == HitRule.Guaranteed ? "必中穿闪" : "按指定穿闪假设");
        if (!mine) rivalMissed = miss;
        log.Add(side + move.Name + (miss ? "未中" : ""));
        var existing = p.Guards.Where(g => g.Active && !g.Permanent && g.SkillId != id && g.SkillId is not (1952 or 1955 or 3817 or 3907)).ToArray();
        if (miss && BattleAccuracy.Lands(rule,true,dodge,forcedMiss)) log.Add("必中附效仍结算");
        if (fx.Ink && move.DamageType is 1 or 2)
        {
            fx.Ink = false;
            fx.NeutralAttack = true;
            if (target.ImmuneDebuff)
            {
                p.Stages[2] = 1;
                if (Array.IndexOf(p.SkillIds,(ushort)2592) is >= 0 and var brush) Change(p,brush,1);
            }
            else target.Stages[3] = -2;
        }
        if (id is 1952 or 1953 or 1955 or 1429) LunaMove(p,target,mine,move,first);
        else if (Shared(id)) SharedMove(mine,p,target,move,opponent,first,miss);
        else
        {
            Resolve(mine,p,target,move,opponent,first,miss);
            if (Field==13 && catalog.Spirit(p.Id)!.Features.Contains(16)) Heal(p,80);
            fx.Duel.Reverse=0;
        }
        if (Array.IndexOf(p.SkillIds,(ushort)1952) is >=0 and var lunar)
        {
            if (id==1952 || p.KnownPpAt(lunar)>0) fx.MoonCharge=0;
            else if (++fx.MoonCharge>=3) { Change(p,lunar,1); fx.MoonCharge=0; log.Add("三动回圆月"); }
        }
        if (fx.PierceTurns>0)
        {
            if (fx.Pierced==id && move.DamageType is not (1 or 2)) Change(p,slot,-1);
            fx.PierceTurns--;
        }
        fx.NeutralAttack = false;
        if (!miss && move.DamageType is 1 or 2 && Fx(target).Dodge && !target.Died)
            OtherPp(target,2398,1);
        if (fx.Mark && !target.Died && !AdviceControl.Immune(target,7,Field))
        { Fx(target).Confused = 1; log.Add("标记使对方混乱"); }
        foreach (var pet in new[]{p,target})
        {
            const string key = "timed-target/crystal_electron";
            if (Fx(pet).Electron == 0) pet.TalentDisplayMarks.Remove(key);
            else pet.TalentDisplayMarks[key] = new TalentDisplayMark("crystal_electron","电子","1",false,$"电子1层·剩{Fx(pet).Electron}回合");
        }
        foreach (var guard in existing)
            if (guard.Turns > 0) guard.Turns--;
        if (existing.Length > 0 && !p.Guards.Any(g => g.Active && !g.Permanent))
        { p.FieldStatusKnown = false; p.ImmuneStatus = 0; p.ImmuneDebuff = false; }
    }

    private void Change(SpiritState p, int slot, int delta)
    {
        if (p.SkillIds[slot] == 0) return;
        int pp = p.KnownPpAt(slot) ?? throw new InvalidOperationException("无法推算未知 PP");
        int maximum = catalog.Skill(p.SkillIds[slot])!.PpMax;
        p.SetKnownPp(slot,(byte)Math.Clamp(pp+delta,0,maximum));
    }

    private void OtherPp(SpiritState p, int except, int amount)
    {
        for (int i=0;i<4;i++) if (p.SkillIds[i] != except) Change(p,i,amount);
    }
}
