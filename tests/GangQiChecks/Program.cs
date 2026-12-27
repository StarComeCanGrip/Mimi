using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using MxClient.Core.Combat;
using MxClient.Core.Data;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: GangQiChecks <Mimi.dll>");
    return 2;
}

try
{
    Console.OutputEncoding = new UTF8Encoding(false);
    CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
    AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
    return Checks.Run();
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

static partial class Checks
{
    const uint Mine = 101, Rival = 202;
    const uint Match = 60001, Secondary = 60002, Other = 60003, Status = 60004;
    const ushort Layer = 2483, QiYun = 3268;
    static readonly CombatCatalog Catalog = MakeCatalog();
    static readonly JsonSerializerOptions Json = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
    static int failures;

    static void Report(string name, object actual, bool passed)
    {
        Console.Write(JsonSerializer.Serialize(new { name, actual }, Json) + "\n");
        if (passed) return;
        Console.Error.WriteLine($"FAIL: {name}");
        failures++;
    }

    static CombatCatalog MakeCatalog()
    {
        static CombatSkillRow Skill(uint id, int property, int damage = 1) => new()
        {
            Id = id, Name = $"技能{id}", Property = property, DamageType = damage, Power = "90"
        };
        CombatSkillRow[] skills =
        [
            Skill(Match, 2), Skill(Secondary, 3, 2), Skill(Other, 8), Skill(Status, 2, 3),
            Skill(Layer, 2), Skill(QiYun, 2, 3)
        ];
        CombatSpiritRow[] spirits =
        [
            new() { Id = 61001, Name = "甲", Features = [2, 3] },
            new() { Id = 61002, Name = "乙", Features = [19, 21] },
            new() { Id = 3219, Name = "复生", Features = [2] }
        ];
        var factory = typeof(CombatCatalog).GetMethod("FromRows", BindingFlags.Static | BindingFlags.NonPublic)
            ?? throw new MissingMethodException(nameof(CombatCatalog), "FromRows");
        return (CombatCatalog)factory.Invoke(null,
            [skills, spirits, Array.Empty<CombatItemRow>(), Array.Empty<CombatWeatherRow>()])!;
    }

    static SpiritState Pet(int slot, ushort talent = 0, ushort level = 1, uint id = 61001) => new()
    {
        Index = slot, Id = id, Hp = 100, MaxHp = 100, TalentId = talent, TalentLevel = level
    };

    static AttackResInfo Cast(uint skill = Match, byte type = 1, byte source = 1, byte target = 1,
        uint owner = Mine, uint defender = Rival) => new()
    {
        OffenseId = owner, OffenseIndex = source, DefenseId = defender, DefenseIndex = target,
        SkillType = type, SkillId = skill
    };

    static AttackAffect Hp(short delta = -100, ushort left = 0, byte hits = 1, bool pp = false,
        byte slot = 1, uint owner = Rival) => new()
    {
        Id = owner, Index = slot, IsPp = pp, HpVar = new HpVar(hits, delta, left)
    };

    static AttackResInfo With(AttackResInfo action, params AttackAffect[] effects)
    {
        action.AttackAffects.AddRange(effects);
        return action;
    }

    static FightResult Round(uint number, params object[] events)
    {
        var result = new FightResult { Round = number };
        foreach (var entry in events)
        {
            var kind = entry is BuffAffect ? FightBlockKind.Buff : FightBlockKind.Attack;
            result.Blocks.Add(new FightBlock(0, kind, entry));
        }
        return result;
    }

    sealed class Battle
    {
        public CombatModel Model { get; } = new();
        public CombatRules Rules { get; }
        public SpiritState Lead => Model.MySpirits[0];
        public SpiritState Foe => Model.RivalSpirits[0];

        public Battle(ushort talent = 78, ushort level = 1, SpiritState? opponent = null, ushort reserveTalent = 79)
        {
            Model.State.MyUin = Mine;
            Model.State.RivalUin = Rival;
            Model.State.MyActiveIndex = Model.State.RivalActiveIndex = 1;
            Model.MySpirits.AddRange([Pet(1, talent, level), Pet(2, reserveTalent), Pet(3)]);
            Model.RivalSpirits.AddRange([opponent ?? Pet(1), Pet(2, id: 61002), Pet(3), Pet(4)]);
            Rules = new CombatRules(Model);
            Rules.OnBattleStart(Catalog);
        }

        public void Observe(uint number, params object[] events)
        {
            Rules.ObserveGangQiRound(Round(number, events), Catalog);
            Rules.RefreshGang(Catalog);
        }

        public void Switch(uint owner, byte from, byte to)
        {
            var replacement = new ReplaceSpirit { Id = owner, OldIndex = from, NewIndex = to };
            Model.ApplyReplaceSpirit(replacement);
            Rules.OnReplace(replacement);
        }

        public void Check(string name, int remaining, int total, bool extra = true)
        {
            object View(SpiritState pet, bool mine) => new
            {
                pet.Index, pet.Hp, pet.GangA, pet.GangB, pet.GangCap, pet.GangTip,
                label = Rules.GangQiLabel(mine, pet.Index), layer = Rules.LayerOf(mine, pet.Index), pet.QiYunTurns
            };
            bool Consistent(SpiritState pet, bool mine) => Rules.GangQiLabel(mine, pet.Index) ==
                (pet.GangB == 0 ? "" : $"罡气{pet.GangB}/{pet.GangCap}");
            var mine = Model.MySpirits;
            var foes = Model.RivalSpirits;
            var theirB = Rules.FoeGangB(true);
            var ourB = Rules.FoeGangB(false);
            Report(name, new
            {
                Model.MyActiveIndex, Model.RivalActiveIndex, theirB, ourB,
                mine = mine.Select(pet => View(pet, true)), foes = foes.Select(pet => View(pet, false))
            }, extra && Lead.GangA == remaining && theirB == total && foes.Sum(pet => pet.GangB) == total &&
                mine.Sum(pet => pet.GangB) == ourB && mine.All(pet => Consistent(pet, true)) &&
                foes.All(pet => Consistent(pet, false)));
        }
    }
}
