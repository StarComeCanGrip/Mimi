using MxClient.Core.Combat;

internal static class DragonflyShieldChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool, string> check)
    {
        foreach (bool dragonflyIsMine in new[] { true, false })
        {
            var model = new CombatModel();
            var rules = new CombatRules(model);
            var broadcast = new BattleBroadcast();
            var start = new StartResponse { CombatType = 17, CanCombat = 1 };
            start.MyInfo.Id = 987654321;
            start.RivalInfo.Id = 876543210;
            start.MyInfo.CIndex = start.RivalInfo.CIndex = 1;
            var owner = dragonflyIsMine ? start.MyInfo : start.RivalInfo;
            var opponent = dragonflyIsMine ? start.RivalInfo : start.MyInfo;
            var dragonfly = new SpiritInfo { Index = 1, Id = 3305, MaxHp = 720, CurHp = 520 };
            dragonfly.Skills.Add(new SpiritSkillInfo(3653, 5, 0));
            dragonfly.Skills.Add(new SpiritSkillInfo(1457, 5, 0));
            owner.Spirits.Add(dragonfly);
            opponent.Spirits.Add(new SpiritInfo { Index = 1, Id = 3174, MaxHp = 654, CurHp = 654 });
            opponent.Spirits.Add(new SpiritInfo { Index = 2, Id = 2528, MaxHp = 654, CurHp = 654 });
            CombatRound.Start(model, rules, broadcast, start);
            var session = rules.Experience = BattleExperienceSession.Start(model.State, live: true, routine: false, enabled: true)!;
            SpiritState Front() => (dragonflyIsMine ? model.MyActive : model.RivalActive)!;
            SpiritState Foe() => (dragonflyIsMine ? model.RivalActive : model.MyActive)!;

            void Settle(params AttackResInfo[] attacks)
            {
                var result = new FightResult
                {
                    Round = model.Round + 1, CombatResInfo = new CombatResultInfo { CanCombat = 1 }
                };
                foreach (var attack in attacks)
                    result.Blocks.Add(new FightBlock(0, FightBlockKind.Attack, attack));
                check(CombatRound.Settle(model, rules, broadcast, result, catalog, null), "护盾测试使用正常对局结算");
            }

            AttackResInfo Cast(uint skill, ushort shield) => new()
            {
                OffenseId = owner.Id, OffenseIndex = 1, DefenseId = opponent.Id, DefenseIndex = (byte)Foe().Index,
                SkillType = 1, SkillId = skill, MyProxy = shield
            };
            AttackResInfo Switch(byte to, ushort otherShield = 0) => new()
            {
                OffenseId = opponent.Id, OffenseIndex = (byte)Foe().Index, DefenseId = owner.Id, DefenseIndex = 1,
                SkillType = 2, SkillId = to, OtherProxy = otherShield
            };
            AttackResInfo BreakShield() => new()
            {
                OffenseId = opponent.Id, OffenseIndex = (byte)Foe().Index, DefenseId = owner.Id, DefenseIndex = 1,
                SkillType = 1, SkillId = 551, IsHurt = true
            };

            Settle(Cast(3653, 286));
            Settle(Cast(1457, 286), Switch(2));
            check(Front().Shield == 286 && Foe().Index == 2, "迷之旅途驱逐后，留场方保留上个结算给出的护盾");
            var recorded = session.AuditSnapshot(17)!.Steps[^1];
            var before = dragonflyIsMine ? recorded.Before.Mine : recorded.Before.Rival;
            var after = dragonflyIsMine ? recorded.After.Mine : recorded.After.Rival;
            check(before.Single(p => p.Active).Shield == 286 && after.Single(p => p.Active).Shield == 286,
                "对局经验保留驱逐前后的已知护盾");

            Settle(Cast(1457, 250), Switch(1));
            check(Front().Shield == 250, "换宠缺报时只保留本轮已经更新的护盾读数");
            Settle(Switch(2, 130));
            check(Front().Shield == 130, "正常接受换宠报告中的正护盾读数");

            var absorbed = Switch(1);
            absorbed.AttackAffects.Add(new AttackAffect { Id = owner.Id, Index = 1, HpVar = new(1, -130, Front().Hp) });
            Settle(absorbed);
            check(Front().Shield == 0 && Front().Hp == 520, "换宠帧有明确承伤、精力未降，仍可确认破盾");

            Settle(Cast(3653, 600));
            Settle(BreakShield(), Switch(2));
            check(Front().Shield == 0 && Foe().Index == 2, "同回合攻击已破盾，后续换宠不会恢复破掉的护盾");

            Settle(Cast(3653, 200));
            Settle(BreakShield());
            check(Front().Shield == 0, "普通技能结算继续接受护盾归零");

            var star = Cast(3655, 250);
            star.IsShaut = true;
            star.AttackAffects.Add(new() { Id = owner.Id, Index = 1, ProVars = new(0,0,1,0,0,0,0,0) });
            star.AttackAffects.Add(new() { Id = opponent.Id, Index = 2, HpVar = new(1,-100,554) });
            star.AttackAffects.Add(new() { Id = opponent.Id, Index = 1, HpVar = new(1,-40,614) });
            star.AttackAffects.Add(new() { Id = opponent.Id, Index = 2, IsPp = true, HpVar = new(1,-3,0) });
            star.AttackAffects.Add(new() { Id = opponent.Id, Index = 2, HpVar = new(2,-300,254) });
            Settle(star);
            var action = session.AuditSnapshot(17)!.Steps[^1].Actions.Single();
            var copy = System.Text.Json.JsonSerializer.Deserialize<ExperienceAction>(
                System.Text.Json.JsonSerializer.Serialize(action));
            check(copy is { Critical: true, TargetLoss: 400, DirectHit: 0,
                    Star: { TargetSlot: 2, MagicDelta: 1, ResistDelta: 0,
                        Changes: [{HpV:-100, HpLeft:554}, {HitTimes:2, HpV:-300, HpLeft:254}] } },
                "星瀚回放保留目标精力变化顺序和合并段数，排除后排与PP，不作单击样本");
            check(recorded.Actions.All(x => x.Star == null), "其他技能和换宠不写入星瀚结算记录");
        }
    }
}
