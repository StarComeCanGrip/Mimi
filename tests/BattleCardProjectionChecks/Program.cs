using System.Collections;
using System.Globalization;
using System.Reflection;
using System.Runtime.Loader;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using MxClient.Core;
using MxClient.Core.Combat;

if (args.Length != 1)
{
    Console.Error.WriteLine("Usage: BattleCardProjectionChecks <Mimi.dll>");
    return 2;
}

try
{
    CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
    Console.OutputEncoding = new UTF8Encoding(false);
    var assembly = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(args[0]));
    return CardChecks.Run(assembly);
}
catch (Exception error)
{
    Console.Error.WriteLine(error);
    return 1;
}

static class CardChecks
{
    private const BindingFlags Instance = BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public;
    private const BindingFlags Static = BindingFlags.Static | BindingFlags.NonPublic | BindingFlags.Public;

    public static int Run(Assembly assembly)
    {
        var catalog = CombatCatalog.Load(Path.Combine(Path.GetDirectoryName(assembly.Location)!, "data"));
        var cardType = assembly.GetType("MxClient.UI.Recovered.BattlePetCardViewModel", true)!;
        var projection = assembly.GetType("MxClient.UI.BattleCardProjection");
        var methods = projection ?? assembly.GetType("MxClient.UI.GameForm+BattlePetCardBuilder", true)!;
        var fill = methods.GetMethod("FillSkills", projection == null ? Instance : Static)!;
        var mark = methods.GetMethod("MarkHealingTargets", Static)!;
        var json = new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
        int failures = 0;

        void Observe(string name, object result, bool valid)
        {
            Console.Write(JsonSerializer.Serialize(new { name, result }, json) + "\n");
            if (!valid)
            {
                failures++;
                Console.Error.WriteLine($"Unexpected projection: {name}");
            }
        }

        void Skills(string name, SpiritState pet, bool mine, bool showBlind, string[] expectedPp,
            int[] expectedUses, int[] expectedRounds, params string[] tipFragments)
        {
            var opponent = new SpiritState { Index = 5, Id = 2, RecordedSkillId = 143 };
            var state = new BattleState();
            state.MySpirits.Add(mine ? pet : opponent);
            state.RivalSpirits.Add(mine ? opponent : pet);
            state.MyActiveIndex = state.MySpirits[0].Index;
            state.RivalActiveIndex = state.RivalSpirits[0].Index;
            var config = new AppConfig { MarkShiYuan = true, MarkEquation = true };
            config.BattleDisplayMarks["skill_blind"] = showBlind;
            var card = Activator.CreateInstance(cardType)!;
            if (projection == null)
            {
                var snapshot = new BattleSnapshot { State = state };
                var builder = Activator.CreateInstance(methods, Instance, null, [null, snapshot, catalog], null);
                fill.Invoke(builder, [card, pet, config, mine]);
            }
            else
            {
                fill.Invoke(null, [card, pet, config, opponent, catalog]);
            }

            T[] Read<T>(string field) => (T[])cardType.GetField(field)!.GetValue(card)!;
            var pp = Read<string>("SkillPpLabels");
            var tips = Read<string?>("SkillTips");
            var uses = Read<int>("BlindUses");
            var rounds = Read<int>("BlindRounds");
            Observe(name, new
            {
                ids = pet.SkillIds, names = Read<string>("SkillNames"), pp, tips, uses, rounds,
                power = Read<int>("SkillPower"), damaging = Read<bool>("IsDamagingSkill"),
                control = Read<bool>("IsControlSkill")
            }, pp.SequenceEqual(expectedPp) && uses.SequenceEqual(expectedUses) && rounds.SequenceEqual(expectedRounds)
                && tipFragments.Select((fragment, slot) => tips[slot]?.Contains(fragment, StringComparison.Ordinal) == true).All(found => found)
                && (showBlind || tips.All(tip => tip?.Contains("抓瞎剩余") != true)));
        }

        var mixed = new SpiritState { Index = 2, Id = 1, PpKnown = true };
        new ushort[] { 143, 4, 65535, 0 }.CopyTo(mixed.SkillIds, 0);
        new byte[] { 5, 0, 7, 0 }.CopyTo(mixed.Pps, 0);
        typeof(SpiritState).GetMethod("PreviewSkillUse", Instance)!.Invoke(mixed, [0]);
        mixed.BlindUsesBySkill[143] = 2;
        mixed.BlindUsesBySkill[0x80000000u | 143] = 3;
        mixed.BlindUsesBySkill[4] = 1;
        Skills("preview-blind-immunity", mixed, true, true, ["4/10", "0/20", "7", ""],
            [2, 0, 0, 0], [3, 0, 0, 0], "抓瞎剩余次数：2", "投弹");
        Skills("blind-disabled", mixed, true, false, ["4/10", "0/20", "7", ""],
            new int[4], new int[4], "三角之力");

        var rival = new SpiritState { Index = 3, Id = 1, BlockedSkillId = 4, PowerBonus = 8, EquationNote = "test-note" };
        new ushort[] { 3454, 3016, 3148, 1 }.CopyTo(rival.SkillIds, 0);
        Skills("rival-unknown-pp", rival, false, true, ["—/12", "—/10", "—/12", "—/20"],
            new int[4], new int[4], "对手被记录「三角之力」", "格挡了「投弹」", "test-note", "能力变强");

        var frost = new SpiritState { Index = 1, Id = 3448 };
        new ushort[] { 4002, 4003, 4004, 4005 }.CopyTo(frost.SkillIds, 0);
        Skills("frost-sword", frost, true, true, ["—/6", "—/10", "—/12", "—/12"],
            new int[4], new int[4], "霜刺血脉", "霜刺血脉", "霜刺血脉", "霜刺血脉");

        void Healing(string name, ushort skill, byte pp, bool extraCost, int activeIndex, params int[] expected)
        {
            var healer = new SpiritState
            {
                Index = 4, Id = 1, Hp = 80, MaxHp = 100, TalentId = 114, TalentLevel = 1,
                PpKnown = true, ExtraPp = extraCost
            };
            healer.SkillIds[0] = skill;
            healer.Pps[0] = pp;
            List<SpiritState> team =
            [
                new() { Index = 5, Id = 2, Hp = 8, MaxHp = 180 },
                healer,
                new() { Index = 1, Id = 3, Hp = 0, MaxHp = 30 },
                new() { Index = 3, Id = 4, Hp = 40, MaxHp = 70 },
                new() { Index = 2, Id = 5, Hp = 16, MaxHp = 120 }
            ];
            var cards = (IList)Activator.CreateInstance(typeof(List<>).MakeGenericType(cardType))!;
            foreach (var pet in team)
                cards.Add(Activator.CreateInstance(cardType));
            mark.Invoke(null, [team, cards, activeIndex]);
            var target = cardType.GetField("IsHealingTarget")!;
            var flags = cards.Cast<object>().Select(card => (bool)target.GetValue(card)!).ToArray();
            var indices = team.Where((pet, slot) => flags[slot]).Select(pet => pet.Index).ToArray();
            Observe(name, new { flags, indices }, indices.SequenceEqual(expected));
        }

        Healing("no-heal", 143, 2, false, 5);
        Healing("depleted", 1871, 0, false, 5);
        Healing("lowest-bench-hp", 1871, 1, false, 5, 2);
        Healing("lowest-max-hp", 3748, 3, false, 4, 3);
        Healing("extra-cost", 3748, 3, true, 4);
        Healing("awakened-double", 3748, 5, false, 5, 5, 3);
        return failures == 0 ? 0 : 1;
    }
}
