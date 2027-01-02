using MxClient.Core.Combat;

internal static class HickoryChecks
{
    internal static void Run(CombatCatalog catalog, Action<bool, string> check)
    {
        SimPet dancer = new(3285, 400, [3619, 3618, 3616, 3615], 341, MaxHp: 1000,
            Talent: 102, Panel: new(226, 460, 476, 425), Pp: [15, 15, 12, 2]);
        SimPet ally = new(3159, 500, [232], 337, MaxHp: 1000, Panel: new(350, 370, 549, 460));
        SimPet opponent = new(3362, 3500, [3814, 3812, 3813, 3810], 387, Panel: new(286, 370, 549, 460));
        BattleState Board(bool expulsion = false) => BattleLab.Load(new([], [dancer, ally],
            expulsion ? [opponent, ally] : [opponent with {Skills = []}]), catalog);
        BattleSimulation Game(BattleState board, bool first = true, int[]? miss = null, Action<int>? hit = null) =>
            new(catalog, board, new("希柯莉", [], MissMine: miss)
            {
                ReplayFirst = first, ExpelChoice = 0,
                ObservePower = (mine, _, damage) => { if (mine) hit?.Invoke(damage); }
            });

        check(dancer.Skills.All(id => BattleSimulation.HasDedicatedRule(id)), "希柯莉四招均有专用结算");
        var lotus=BattleLab.Load(new([], [dancer with {Skills=[3617,3618,3619,3615],Pp=[12,15,15,2]}],
            [opponent with {Hp=9000,Skills=[]}]),catalog);
        lotus.MyActive!.Stages[1]=1;
        var bloom=Game(lotus);
        var initialBloom=bloom.Play(3617,0);
        check(initialBloom.Mine.Stages[1]==0 && initialBloom.Mine.Stages[2]==0 && initialBloom.RivalLoss>0,
            "莲步生花先将物防转魔攻，威力后重置魔攻");
        var lastBloom=bloom.Play(3615,0);
        var afterBloom=bloom.Play(3615,0);
        check(lastBloom.RivalLoss>initialBloom.RivalLoss && lastBloom.Mine.Stages[2]==2 && afterBloom.RivalLoss==lastBloom.RivalLoss,
            $"莲步一层仅带出一次，提魔攻后末回合返还一层 {lastBloom} {afterBloom}");
        var lion=BattleLab.Load(new([], [ally with {Skills=[3230],Talent=76}, dancer with {Hp=0}],
            [opponent with {Hp=1},opponent]),catalog);
        lion.MyActive!.Stages[1]=-2;
        var assault=Game(lion,miss:[1]).Play(3230,3814);
        check(assault.Rival.Hp[0]==0 && assault.Rival.Hp[1]==opponent.Hp-40 &&
            assault.Mine.Stages[1]==2 && assault.Mine.Hp[0]>=700,
            "凌阵相邻阵亡时必中，倒置后波及、击杀返还强化并群疗");

        var openingGuard = Board();
        openingGuard.MyActive!.SetKnownPp(3, 0);
        var guard = Game(openingGuard);
        check(AdviceControl.Immune(guard.State.MyActive!,4,0) && !AdviceControl.Immune(Game(Board()).State.MyActive!,4,0),
            "携带妙舞只有零PP登场才获得两回合异常免疫，非零PP不被动免疫冰冻");
        var targeted=BattleLab.Load(new([], [dancer with {Skills=[429,3616,3618,3615],Pp=[2,3,3,1]}],
            [opponent with {Skills=[]}]),catalog);
        targeted.MyActive!.GetOrCreateGuard(3615).SetDuration(6);
        var enemyCast=Game(targeted);
        var trick=enemyCast.Play(429,0);
        check(trick.Field==6 && trick.FieldLeft==3 && enemyCast.State.MyDanceHits.GetValueOrDefault(1)==1,
            $"裁虹姿态对敌变化招同样先召疾风并计入舞伴次数 {trick}");
        var neutralCast=Game(Board());
        neutralCast.Play(3615,0);
        check(neutralCast.State.MyDanceHits.Count==0,"自身防控不计入敌方舞伴次数");
        guard.Play(3619, 0);
        var ember = guard.Play(3615, 0);
        check(ember.Field == 6 && ember.FieldLeft == 6 && ember.Mine.Guards.Contains(6) && ember.Mine.Pp[3] == 2,
            "妙舞读取最近烬羽回两 PP，开启六回合疾风与防控");
        guard.Play(3618, 0);
        var rainbow = guard.Play(3615, 0);
        check(rainbow.Mine.Pp[3] == 1, "妙舞读取最近裁虹置一 PP");
        var refresh = guard.Play(3618, 0);
        check(refresh.Field == 6 && refresh.FieldLeft == 3 && refresh.Mine.Guards.Contains(5) &&
            refresh.Rival.Stages[0] == -1 && refresh.Rival.Stages[2] == -1 && refresh.Mine.Pp[3] == 1,
            "裁虹重开三回合疾风，妙舞防控继续倒数，强制压双攻并保留妙舞 PP");
        check(guard.State.MyDancePartners.Enemy == 1 && refresh.Rival.Stages[5] == 1,
            "三次主动攻击同一宠后标记敌方舞伴并提升命中");
        var spinning = Board(expulsion: true);
        spinning.MyDancePartners = spinning.MyDancePartners.Bind(1, false);
        spinning.RivalActive!.Stages[0] = -1;
        var expel = Game(spinning);
        var spinout = expel.Play(3616, 3813);
        check(spinout.Mine.Stages[2] == 1 && expel.State.RivalActive!.Index == 2 && spinout.Mine.Guards.Contains(2),
            "旋裳同速强化魔攻并将存在负面的敌方舞伴驱逐出场");

        var streak = Game(Board());
        check(streak.Play(3615, 0).Mine.Pp[3] == 2, "未使用过姿态招的妙舞扣一回一，保留烬羽");
        check(streak.Play(3615, 0).Mine.Pp[3] == 2, "连续第二次妙舞仍保留两 PP");
        var single = Board();
        single.MyActive!.SetKnownPp(3, 1);
        check(Game(single).Play(3615, 0).Mine.Pp[3] == 1, "从一 PP 开始使用妙舞仍保留裁虹");
        var third = streak.Play(3615, 0);
        check(third.Mine.Pp[3] == 0 && third.Mine.Guards.Contains(6), "三次连续妙舞置零，第三次仍生效");
        check(streak.Play(3616, 0).Mine.Pp[3] == 2, "空 PP 后由非妙舞主动招将末格妙舞恢复为两 PP");

        var missed = Game(Board(), miss: [1]);
        var missedSpin = missed.Play(3616, 0);
        check(missedSpin.RivalLoss == 0 && !missedSpin.Mine.Guards.Contains(2), "旋裳未中时无伤害及防控");

        var opening = Board();
        opening.MyActive!.SetKnownPp(3, 1);
        int power = 0;
        var partnership = Game(opening, hit: damage => power = damage);
        var leave = partnership.Play(-2, 0);
        check(partnership.State.MyActive!.Shield == 100 && partnership.State.MyDancePartners.Ally == 2,
            "裁虹退场时换上的友方舞伴获得百点护盾");
        var initial = partnership.Play(232, 0);
        check(initial.RivalLoss - power == 70 && partnership.State.MySpirits[0].KnownPpAt(3) == 0,
            "友方舞伴威力招追加固定 70 并消耗一 PP");
        var refill = partnership.Play(232, 0);
        check(refill.RivalLoss - initial.RivalLoss == power && partnership.State.MySpirits[0].Pps.SequenceEqual(new byte[] {15, 15, 12, 2}) &&
            partnership.State.MySpirits[0].Stages[2] == 1, "舞伴空档回复技能 PP 和希柯莉魔攻，当前招只结基础伤害");

        var history = Board();
        history.MyActive!.SetKnownPp(3, 1);
        var before = ExperienceBoard.Capture(history);
        history.MyActiveIndex = 2;
        history.Round = 8;
        var after = ExperienceBoard.Capture(history);
        history.SimHistory = BattleSimulation.RecordedEvents([new(8, before, [new("Mine", 1, "Switch", 1, SwitchTo: 2)], after)]);
        var restored = Game(history, hit: damage => power = damage);
        var openingHit = restored.Play(232, 0);
        check(restored.State.MyActive!.Shield == 100 && openingHit.RivalLoss - power == 70 &&
            restored.State.MySpirits[0].KnownPpAt(3) == 0,
            "从成品战报换宠恢复友方舞伴，补记滞后的护盾并结算下一次共舞固伤");

        var firstSlot=BattleLab.Load(new([], [dancer with {Skills=[3615,3616,3618,3619],Pp=[0,12,15,15]}],
            [opponent with {Skills=[]}]),catalog);
        check(Game(firstSlot).Play(3616,0).Mine.Pp[0]==1,"共舞空PP首格妙舞只回1");
        var high=Board();
        high.MyActive!.SetKnownPp(3,0);
        high.MyActive.Stages[2]=4;
        var support=Game(high);
        support.Play(-2,0);
        support.Play(232,0);
        check(support.State.MySpirits[0].Stages[2]==5 && support.State.MySpirits[0].KnownPpAt(3)==2,
            "R19 共舞空PP支援魔攻从4升5，不按旧资料封顶3级");
        var emberGift=Game(Board());
        emberGift.Play(-2,0);
        check(emberGift.State.MyActive!.DanceGift==2,"烬羽退场赋予一次增威");
        emberGift.Play(232,0);
        check(emberGift.State.MyActive.DanceGift==0 && emberGift.State.MySpirits[0].KnownPpAt(3)==1,
            "烬羽只在首次威力伤害增威，共舞按两PP追加后余一PP");
    }
}
