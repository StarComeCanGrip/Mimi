using System.Text.Json;
using MxClient.Core.Combat;

internal static class BattleExperienceChecks
{
    internal static void Run()
    {
        int checks = 0;
        void Check(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
            checks++;
        }

        var model = new CombatModel();
        var state = model.State;
        var rules = new CombatRules(model);
        var broadcast = new BattleBroadcast();
        var start = new StartResponse { CombatType = 17, CanCombat = 1 };
        start.MyInfo.Id = 987654321;
        start.RivalInfo.Id = 876543210;
        start.MyInfo.NickName = "SECRET_LOCAL";
        start.RivalInfo.NickName = "SECRET_RIVAL";
        start.MyInfo.CIndex = start.RivalInfo.CIndex = 1;
        var dragon = new SpiritInfo { Index = 1, Id = 3447, Level = 100, MaxHp = 500, CurHp = 400 };
        dragon.Skills.Add(new SpiritSkillInfo(3998, 5, 0));
        start.MyInfo.Spirits.Add(dragon);
        start.RivalInfo.Spirits.Add(new SpiritInfo { Index = 1, Id = 3448, Level = 100, MaxHp = 500, CurHp = 450 });
        start.RivalInfo.Spirits.Add(new SpiritInfo { Index = 2, Id = 3431, Level = 100, MaxHp = 500, CurHp = 410 });
        CombatRound.Start(model, rules, broadcast, start);
        BattleExperienceSession? Start(bool live = true, bool routine = false, bool enabled = true) =>
            BattleExperienceSession.Start(state, live, routine, enabled);
        Check(Start(false) == null && Start(routine: true) == null && Start(enabled: false) == null, "回放、例程和关闭状态不得记录");
        state.CombatType = 2;
        Check(Start() == null, "排除野怪");
        state.CombatType = 17;
        state.RivalUin = 777;
        Check(Start() == null, "排除 NPC");
        state.RivalUin = start.RivalInfo.Id;
        var session = rules.Experience = Start()!;
        Check(session.Finish(17, 0) == null, "未结束不能入库");
        CombatRound.Ready(model, rules, broadcast, null, Environment.TickCount64);
        model.NoteSkillSent(3998, 1);
        model.NoteActionAck(1, 1, 1, 4);
        var first = new FightResult { Round = 1, CombatResInfo = new CombatResultInfo { CanCombat = 1 } };
        first.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, new AttackResInfo
        {
            OffenseId = model.MyUin, OffenseIndex = 1, DefenseId = model.RivalUin, DefenseIndex = 1, SkillId = 3998, SkillType = 1
        }));
        first.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, new AttackResInfo
        {
            OffenseId = model.RivalUin, OffenseIndex = 1, DefenseId = model.MyUin, DefenseIndex = 1, SkillId = 4004, SkillType = 1, IsMiss = true
        }));
        Check(CombatRound.ReceiveReport(model, rules, broadcast, first, null, null), "真实回合结算失败");
        var change = new ReplaceSpirit { Id = model.RivalUin, OldIndex = 1, NewIndex = 2, CanCombat = 1 };
        CombatRound.Switch(model, rules, broadcast, change, null);
        CombatRound.Switch(model, rules, broadcast, change, null);
        var next = new FightResult { Round = 2, CombatResInfo = new CombatResultInfo() };
        void Add(uint owner, byte type, uint skill) => next.Blocks.Add(new FightBlock(0, FightBlockKind.Attack,
            new AttackResInfo { OffenseId = owner, OffenseIndex = 1, SkillType = type, SkillId = skill, IsShaut = true }));
        Add(model.RivalUin, 2, 2);
        Add(model.MyUin, 5, 3997);
        Add(765432109, 1, 123);
        session.Settled(session.Before(state), state, next, rules.Continuations);
        next.Blocks.Clear();
        Add(model.MyUin, 1, 4000);
        session.Settled(session.Before(state), state, next, rules.Continuations);
        var loss = session.Finish(17, 1)!;
        Check(loss is { Winner: "Rival", Outcome: "Loss" } && session.Finish(17, 1) == null, "败局向对方学习，重复结算只能提取一次");
        Check(loss.Steps.Length == 4 && loss.Steps[0].Actions is [{ Side: "Mine", Skill: 3998 }, { Side: "Rival", Miss: true }], "顺序和未命中");
        Check(loss.Steps[0].Before.Mine[0].Slot1?.Pp == 5 && loss.Steps[0].After.Mine[0].Slot1?.Pp == 4, "应保存选招前而非预扣后的 PP");
        Check(loss.Steps[0].Before.Mine[0].FrostPact == 6 && loss.Steps[0].After.Mine[0].IceFrost, "标记快照不能被后续回合改写");
        Check(loss.Steps[1].Actions is [{ Side: "Rival", Kind: "Switch", SwitchTo: 2 }] && loss.Steps[1].After.Rival[1].Active, "换宠去重");
        Check(loss.Steps[2].Actions is [{ Kind: "Effect", Critical: true }] && loss.Steps[3].Actions is [{ Skill: 4000 }], "同回合多段、换宠回显和无关角色");
        CombatRound.Start(model, rules, broadcast, start);
        Check(rules.Experience == null, "新对局必须丢弃上局会话");
        var win = Start()!.Finish(17, 2)!;
        Check(win is { Winner: "Mine", Outcome: "Win", Steps.Length: 0 }, "胜局学习我方且不串局");
        Check(Start()!.Finish(17, 3) is { Winner: null, Outcome: "Escape" } && Start()!.Finish(17, 9) is { Winner: null, Outcome: "Unknown" }, "逃跑和未知结算不能当成胜负");

        var directory = Directory.CreateTempSubdirectory("MimiExperience-");
        try
        {
            var store = new BattleExperienceStore(directory.FullName);
            store.Enqueue(loss);
            store.Enqueue(win);
            Check(store.Drain(TimeSpan.FromSeconds(5)), "未能排空写入队列");
            var files = directory.GetFiles();
            Check(files.Length == 2 && files.All(file => file.Extension == ".json"), "每局一个完整文件，无残留临时文件");
            string json = File.ReadAllText(files.Single(file => file.Name.Contains("Loss")).FullName);
            Check(!new[] { "987654321", "876543210", "765432109", "SECRET", "Uin", "NickName", "OffenseId", "Cookie", "FlagsRaw" }
                .Any(value => json.Contains(value, StringComparison.OrdinalIgnoreCase)), "经验文件含身份或原始字段");
            using var data = JsonDocument.Parse(json);
            Check(data.RootElement.GetProperty("Steps").GetArrayLength() == 4 && data.RootElement.GetProperty("Winner").GetString() == "Rival", "经验文件数据不完整");
            var broken = new BattleExperienceStore(files[0].FullName);
            broken.Enqueue(loss);
            Check(broken.Drain(TimeSpan.FromSeconds(5)), "目录不可写时不应影响战斗");
        }
        finally
        {
            foreach (var file in directory.GetFiles()) file.Delete();
            directory.Delete();
        }
        Console.WriteLine($"自动提取对局经验：{checks} 项检查通过");
    }
}
