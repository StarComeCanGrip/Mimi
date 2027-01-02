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
        var command = new DecisionKey(1, 1, 3998, 0);
        var recommended = new DisplayedChoice(1, 3998, true);
        session.Decisions.Show(1, 1, recommended);
        session.Submit(command, DecisionSource.Native, session.Decisions.Current(1, 1));
        session.Decisions.Show(1, 1, new(-2, null, false));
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
        var switchTail=state.SimHistory;
        CombatRound.Switch(model, rules, broadcast, change, null);
        Check(switchTail is {Mine:false,Actor:1,Move:-2} && state.SimHistory==switchTail,
            "重复换宠通知只记一次离场");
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
        Check(loss.Steps[0].Before.Mine[0] is {EntryTier:6,FrostPact:0,IceFrost:false} &&
            loss.Steps[0].After.Mine[0].IceFrost, "首发霜契按6层入场后耗尽，冰霜快照不能被后续回合改写");
        Check(loss.Steps[1].Actions is [{ Side: "Rival", Kind: "Switch", SwitchTo: 2 }] && loss.Steps[1].After.Rival[1].Active, "换宠去重");
        Check(loss.Steps[2].Actions is [{ Kind: "Effect", Critical: true }] && loss.Steps[3].Actions is [{ Skill: 4000 }], "同回合多段、换宠回显和无关角色");
        Check(loss.Steps[0].Actions[0].Decision is { Source: DecisionSource.Native, Matches: true, Recommendation.FromAI: true },
            "原生同招不算联动，晚到推荐不能改写");
        Check(loss.Steps.SelectMany(step => step.Actions).Skip(1).All(action => action.Decision == null), "无提交不猜来源");
        // One report with critical/non-critical actions in both directions.
        // Decode a synthetic attack header, including a nonstandard indicator.
        var chains=Start()!;
        var casts=new FightResult { Round=3, CombatResInfo=new CombatResultInfo() };
        void Cast(bool mine,uint move,byte indicator,bool miss=false,byte type=1)
        {
            var packet=new byte[41];
            packet[20]=1;
            packet[21]=indicator;
            packet[22]=(byte)(miss?1:0);
            var attack=CombatCodec.ReadAttackResInfo(new CombatReader(packet));
            attack.OffenseId=mine?model.MyUin:model.RivalUin;
            attack.OffenseIndex=mine?(byte)1:(byte)2;
            attack.DefenseId=mine?model.RivalUin:model.MyUin;
            attack.DefenseIndex=mine?(byte)2:(byte)1;
            attack.SkillId=move;
            attack.SkillType=type;
            if(!miss)attack.AttackAffects.Add(new AttackAffect {Id=attack.DefenseId,Index=attack.DefenseIndex,HpVar=new(2,-80,320)});
            casts.Blocks.Add(new(0,FightBlockKind.Attack,attack));
        }
        Cast(false,3424,1);
        Cast(false,3425,0);
        Cast(true,2638,0);
        Cast(true,2640,1);
        Cast(true,2640,2,true);
        chains.Settled(chains.Before(state),state,casts,rules.Continuations,
            new Dictionary<int,int?> { [2]=2, [4]=2, [5]=null });
        var chainLog=chains.Finish(17,2)!;
        var actionsWithChains=JsonSerializer.Deserialize<BattleExperience>(JsonSerializer.Serialize(chainLog))!.Steps.Single().Actions;
        Check(actionsWithChains is [
            {Critical:true,Continuation:null},
            {Kind:"Continuation",Critical:false,CriticalFlag:0,Continuation:{Order:2,Phase:2,TargetSlot:1,Critical:false}},
            {Critical:false,Continuation:null},
            {Kind:"Continuation",Critical:true,CriticalFlag:1,TargetDamageHits:2,Continuation:{Order:4,TargetSlot:2,Critical:true,Hurt:true}},
            {Kind:"Continuation",Miss:true,Critical:false,CriticalFlag:2,Continuation:{Order:5,Critical:null,Phase:null}}],
            "双方连段独立保存出手顺序、目标、暴击和未命中，保留未知标志，不从主技能或合并伤害推断");
        Check(JsonSerializer.Deserialize<ExperienceAction>("""{"Side":"Rival","Index":2,"Kind":"Continuation","Type":1,"Skill":3425,"Critical":true}""")
            is {Critical:true,CriticalFlag:null,Continuation:null},"旧续段仍读取原始暴击结论，不补造段次和标志");
        var sample = Start()!;
        var decisions = sample.Decisions;
        var skill = new ExperienceAction("Mine", 1, "Skill", 1, 3998);
        var swap = new ExperienceAction("Mine", 2, "Switch", 2, SwitchTo: 2);
        sample.Submit(command, DecisionSource.Native, null);
        sample.Submit(command, DecisionSource.Linked, recommended);
        sample.Submit(command, DecisionSource.Native, null);
        Check(decisions.Confirm(2, skill).Decision == null && decisions.Confirm(1, skill with { Index = 2 }).Decision == null &&
            decisions.Confirm(1, skill with { Skill = 3997 }).Decision == null, "回合、阵位和技能必须匹配");
        Check(new[] { "Effect", "Continuation", "Other" }.All(kind => decisions.Confirm(1, skill with { Kind = kind }).Decision == null)
            && decisions.Confirm(1, skill with { Side = "Rival" }).Decision == null, "附加段和敌方不认领提交");
        Check(decisions.Confirm(1, skill).Decision is { Source: DecisionSource.Linked, Matches: true } &&
            decisions.Confirm(1, skill).Decision == null, "联动优先于原生回显，只记一次");
        sample.Submit(new(2, 1, 0, 2), DecisionSource.ManualReservation, recommended);
        sample.Submit(new(2, 2, 3998, 0), DecisionSource.ManualAdvice, recommended);
        Check(decisions.Confirm(2, swap with { SwitchTo = 3 }).Decision == null &&
            decisions.Confirm(2, swap).Decision is { Source: DecisionSource.ManualReservation, Matches: false } &&
            decisions.Confirm(2, skill with { Index = 2 }).Decision is { Source: DecisionSource.ManualAdvice, Matches: true },
            "补位目标按新宠上报，同轮手动出招独立匹配");
        sample.Submit(new(3, 1, 0, 2), DecisionSource.ManualEmergency, new(-2, null, false));
        Check(decisions.Confirm(3, swap with { Index = 1 }).Decision is { Source: DecisionSource.ManualEmergency, Matches: true,
            Recommendation.FromAI: false }, "应急换宠与本地推荐一致");
        sample.Submit(new(4, 1, 3998, 0), DecisionSource.Native, null);
        Check(decisions.Confirm(4, skill).Decision is { Matches: null, Recommendation: null }, "无推荐不比较");
        sample.Submit(new(5, 1, 3998, 0), DecisionSource.ManualEmergency, recommended);
        var interrupted = sample.Finish(17, 1)!;
        Check(interrupted.Steps.Length == 0 && interrupted.UnresolvedChoices is
            [{ Choice.Round: 5, Decision.Source: DecisionSource.ManualEmergency }], "未出手的选择单列，不伪造结算");
        Check(loss.UnresolvedChoices == null, "已确认的提交不重复出现在未结算列表");
        var reentrant = Start()!;
        reentrant.Submit(command, DecisionSource.Native, null);
        reentrant.Settled(reentrant.Before(state), state, first, rules.Continuations);
        reentrant.Submit(command, DecisionSource.ManualAdvice, recommended);
        Check(reentrant.Finish(17, 2)!.Steps[0].Actions[0].Decision?.Source == DecisionSource.ManualAdvice,
            "点选返回前发生结算也能识别点击来源");
        Check(JsonSerializer.Deserialize<ExperienceAction>("""{"Side":"Mine","Index":1,"Kind":"Skill","Type":1,"Skill":3998}""")!.Decision == null,
            "旧记录不追认手动");
        CombatRound.Start(model, rules, broadcast, start);
        Check(rules.Experience == null, "新对局必须丢弃上局会话");
        var win = Start()!.Finish(17, 2)!;
        Check(win is { Winner: "Mine", Outcome: "Win", Steps.Length: 0 }, "胜局学习我方且不串局");
        Check(Start()!.Finish(17, 3) is { Winner: null, Outcome: "Escape" } && Start()!.Finish(17, 9) is { Winner: null, Outcome: "Unknown" }, "逃跑和未知结算不能当成胜负");

        var beforeExpel=ExperienceBoard.Capture(state);
        var forced=new FightResult {Round=1, CombatResInfo=new CombatResultInfo {CanCombat=1}};
        void Report(uint owner,byte index,byte type,uint id,byte target) =>
            forced.Blocks.Add(new FightBlock(0,FightBlockKind.Attack,new AttackResInfo {
                OffenseId=owner, OffenseIndex=index, SkillType=type, SkillId=id,
                DefenseId=owner==model.MyUin?model.RivalUin:model.MyUin, DefenseIndex=target }));
        Report(model.MyUin,1,1,1457,1);
        Report(model.RivalUin,1,2,2,1);
        CombatRound.Settle(model,rules,broadcast,forced,null,null);
        var afterExpel=ExperienceBoard.Capture(state);
        var expelled=state.SimHistory;
        Check(state.RivalActiveIndex==2 && expelled is {Mine:false,Actor:1,Move:-2,Target:1,
            Previous:{Mine:true,Move:1457,Target:1}},"仅结算帧驱逐，先记旅途再记目标退场");
        CombatRound.Switch(model,rules,broadcast,change,null);
        Check(state.SimHistory==expelled,"结算后换宠回显不重复记退场");
        foreach(var actions in new ExperienceAction[][] {[],[new("Rival",1,"Switch",2,SwitchTo:2)]})
            Check(BattleSimulation.RecordedEvents([new(1,beforeExpel,actions,afterExpel)]) is
                {Mine:false,Actor:1,Move:-2,Target:1,Previous:null},"回放用最终阵位补漏，已记退场不重复");
        forced=new FightResult {Round=2, CombatResInfo=new CombatResultInfo {CanCombat=1}};
        Report(model.RivalUin,1,2,2,1);
        Report(model.MyUin,1,1,3998,2);
        CombatRound.Settle(model,rules,broadcast,forced,null,null);
        Check(state.SimHistory is {Mine:true,Target:2,Move:3998} && state.SimHistory.Previous==expelled,
            "显式通知后重复换宠帧不污染下一招目标");
        // Exercise the settlement readout itself, without supplying phases.
        var recorded = rules.Experience = Start()!;
        casts = new FightResult { Round=3, CombatResInfo=new CombatResultInfo { CanCombat=1 } };
        Cast(true,1693,0);
        Check(CombatRound.Settle(model,rules,broadcast,casts,null,null),"连段首回合结算");
        casts = new FightResult { Round=4, CombatResInfo=new CombatResultInfo { CanCombat=1 } };
        Cast(true,3998,0);
        Cast(true,1693,1,type:5);
        Check(CombatRound.Settle(model,rules,broadcast,casts,null,null),"连段次回合结算");
        var recordedChain = recorded.Finish(17,3)!;
        var directory = Directory.CreateTempSubdirectory("MimiExperience-");
        try
        {
            var store = new BattleExperienceStore(directory.FullName);
            store.Enqueue(loss);
            store.Enqueue(win);
            store.Enqueue(recordedChain);
            Check(store.Drain(TimeSpan.FromSeconds(5)), "未能排空写入队列");
            var files = directory.GetFiles();
            Check(files.Length == 3 && files.All(file => file.Extension == ".json"), "每局一个完整文件，无残留临时文件");
            var saved = JsonSerializer.Deserialize<BattleExperience>(
                File.ReadAllText(files.Single(file => file.Name.Contains("Escape")).FullName))!;
            Check(saved.Steps is [
                { Actions: [{ Skill:1693, Critical:false, Continuation:null }] },
                { Actions: [{ Skill:3998, Critical:false, Continuation:null },
                    { Skill:1693, Kind:"Effect", Critical:true, CriticalFlag:1,
                      Continuation:{ Phase:2, Order:2, Critical:true, TargetSlot:2 } }] }],
                "实际结算并写入文件后，自动带出的第二段独立记录暴击");
            string json = File.ReadAllText(files.Single(file => file.Name.Contains("Loss")).FullName);
            Check(!new[] { "987654321", "876543210", "765432109", "SECRET", "Uin", "NickName", "OffenseId", "Cookie", "FlagsRaw" }
                .Any(value => json.Contains(value, StringComparison.OrdinalIgnoreCase)), "经验文件含身份或原始字段");
            using var data = JsonDocument.Parse(json);
            Check(data.RootElement.GetProperty("Steps").GetArrayLength() == 4 && data.RootElement.GetProperty("Winner").GetString() == "Rival", "经验文件数据不完整");
            Check(JsonSerializer.Deserialize<BattleExperience>(json)!.Steps[0].Actions[0].Decision?.Source == DecisionSource.Native
                && json.Contains("\"Source\":\"Native\""), "保留可读来源及版本兼容");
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
