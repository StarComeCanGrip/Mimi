using MxClient.Core.Combat;

internal static class MilkAndTorrentChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet milk=new(3403,129,[3901,3902,1426,3903],300,637,126,Panel:new(400,320,220,320));
        SimPet idle=new(3229,2000,[1097,258,551],250,2000,Panel:new(320,320,320,320));
        SimPet panda=new(3407,500,[3911,1097,3912,3910],300,1000,127,Pp:[5,1,2,1]);
        BattleSimulation Game(SimPet[] mine,SimPet[] rival,int field=0,Action<BattleState>? setup=null,bool first=true)
        {
            var board=BattleLab.Load(new([],mine,rival,Weather:field,WeatherLeft:6),catalog);
            setup?.Invoke(board);
            return new(catalog,board,new("柴可与潘多拉",[]){ReplayFirst=first});
        }
        var maze=Game([panda],[idle],14,s=>s.MyActive!.GetOrCreateGuard(3910).SetDuration(1));
        check(maze.Play(1097,1097).Mine.Hp[0]==480,"魔能初现末回合仍减免迷宫固伤60点");
        var ending=Game([panda],[idle],setup:s=>{
            s.Round=2;
            s.MyActive!.GetOrCreateGuard(3910).SetDuration(1);
            SimEvent.Append(s,true,1,3911,target:1,round:1);
            SimEvent.Append(s,true,1,1097,target:1,round:2);
            SimEvent.Append(s,true,1,3911,target:1,round:2,follow:true);
        });
        ending.Play(3912,1097);
        check(ending.State.MyActive is {Demon:1,ImmuneDebuff:true} &&
            !ending.State.MyActive.Guards.Any(g=>g.SkillId==3910 && g.Active),
            "204024 R29 湮沦末段获得魔能，防控结束不清被动免负");
        var start=Game([milk,idle with{Hp=1000}],[idle]);
        check(start.State.MyActive is {Shield:200,ImmuneStatus:32768},"柴可半血以下登场盾及异常免疫");
        var half=Game([milk with{Hp=200,MaxHp=400}],[idle]);
        check(half.State.MyActive is {Shield:200,ImmuneStatus:0},"柴可正好半血不触发免疫");
        var guard=start.Play(3901,1097);
        check(guard.Mine.Hp[0]==447 && guard.Field==24 && guard.Mine.Shield==200,"柴华横溢先回复再召乐园");
        check(start.Play(-2,1097).Mine.Shield==145,"退出时按已损190转移145盾");
        var cast=start.Play(258,1097);
        check(cast.Mine.Hp.SequenceEqual([387,1060]),"威力技后吸取60精力");
        start.State.MySpirits[0].Hp=19;
        check(start.Play(258,1097).Mine.Hp.SequenceEqual([1,1078]),"吸取柴可保留最后一点");
        var miss=Game([milk],[idle],setup:s=>s.CombatType=2).Play(1426,1097);
        check(miss.Actions.Any(a=>a.Contains("瞬间萌化未中")),"瞬间萌化对首领无效");
        var drain=Game([milk with{Hp=637},idle with{Hp=500}],[idle with{Hp=300,Shield=80},idle]);
        var clear=drain.Play(3902,1097);
        check(clear.Mine.Shield==0 && clear.Rival.Shield==0 && clear.Mine.Hp[1]==580 &&
            clear.Rival.Hp[1]==1920,"柴影奶光清双方护盾，满足条件后吸取后排");
        var dream=Game([milk],[idle]).Play(3902,1097);
        check(dream.Field==7 && dream.Mine.Stages[4]==-2 && dream.Mine.Hp[0]==229,
            "柴影奶光低血召梦境降速并治疗");
        var punch=Game([milk with{Hp=500}],[idle],24);
        var hit=punch.Play(3903,551);
        check(hit.Mine.Stages[0]==1 && hit.Mine.Stages[4]==-1 && hit.Rival.Stages[0]==0 &&
            hit.Rival.Pp[2]==37,"奶汪拳锁强化、扣本回合技能PP并降速");
        check(punch.Play(3901,551).Rival.Stages[0]==1,"一回合锁强解除");
        var raised=new AttackResInfo{OffenseId=2,OffenseIndex=1,SkillId=551};
        raised.AttackAffects.Add(new(){Id=2,Index=1,ProVars=new(1,0,0,0,0,0,0,0)});
        var milkPunch=new AttackResInfo{OffenseId=1,OffenseIndex=1,SkillId=3903};
        var locked=SimEvent.ReadReceipt(milkPunch,2,1,[raised]);
        check(locked?.MilkLock==true && SimEvent.ReadReceipt(milkPunch,2,1)==null,
            "只读取奶汪拳之前的强化证据");
        var heldLock=Game([milk,idle],[idle,idle],setup:s=>{
            s.Round=1;
            s.SimHistory=new(null,true,1,1,3903,false){Round=1,Receipt=locked};
        });
        heldLock.Play(-2,551);
        check(heldLock.Play(1097,551).Rival.Stages[0]==0 && heldLock.State.RivalSpirits[1].StageLockTurns==1,
            "后手奶汪拳读盘后柴可先退场，整队锁强保留");
        heldLock.Play(1097,-2);
        check(heldLock.Play(1097,551).Rival.Stages[0]==1,"奶汪拳的目标离场后整队解锁");

        var doubleFixed=idle with{Hp=1900,Skills=[2648,551,258,1097],Pp=[10,20,0,0]};
        var guardFixed=Game([milk with{Hp=637,Talent=0,Skills=[3901,1097]}],[doubleFixed]);
        guardFixed.Play(3901,551);
        check(guardFixed.Play(1097,2648).Mine.Hp[0]==586 &&
            guardFixed.Play(1097,2648).Mine.Hp[0]==535,"防控期变化技每自然回合仅首段固伤减40，至少为1");
        var plainFixed=Game([milk with{Hp=637,Talent=0,Skills=[3901,1097]}],[doubleFixed]);
        check(plainFixed.Play(1097,2648).Mine.Hp[0]==552,"未开启防控时两段固伤全额结算");

        var singleFixed=idle with{Hp=1875,Skills=[1666,551],Pp=[5,20]};
        var guardSingle=Game([milk with{Hp=637,Talent=0,Skills=[3901,1097]}],
            [singleFixed with{Hp=1900}]);
        guardSingle.Play(3901,551);
        check(guardSingle.Play(1097,1666).Mine.Hp[0]==597,"防控期变化技将首段80固伤减至40");
        foreach(var (source,shield,remaining) in new[]{(singleFixed,0,1),(doubleFixed,0,5),(doubleFixed,100,7)})
        {
            var beforePunch=Game([milk with{Hp=637,Talent=0,Shield=shield}],[source],24,first:false);
            var result=beforePunch.Play(3903,source.Skills[0]);
            check(result.Rival.Pp[0]==remaining && result.Rival.Pp[1]==20,
                $"奶汪拳按实际受固伤段数额外删当前技能PP（技能{source.Skills[0]}，盾{shield}）");
            check(beforePunch.Play(3903,551).Rival.Pp[1]==17,"奶汪拳额外删PP只记本自然回合的固伤");
        }
        var tripleFixed=idle with{Skills=[3279,551],Pp=[12,20]};
        var triple=Game([milk with{Hp=2000,MaxHp=2000,Talent=0}],[tripleFixed],24,first:false);
        var capped=triple.Play(3903,3279);
        check(capped.Rival.Pp[0]==8 && capped.Rival.Pp[1]==20,
            "承受锁敌之爪三段固伤后，奶汪拳至多额外删2PP");

        var weakenUser=idle with{Skills=[1426,258,1097]};
        var baseline=Game([weakenUser],[idle]).Play(258,258);
        int mineDamage=2000-baseline.Rival.Hp[0],rivalDamage=2000-baseline.Mine.Hp[0];
        var switchUser=Game([weakenUser,idle],[idle]);
        switchUser.Play(1426,1097);
        for(int i=0;i<4;i++)
        {
            int hp=switchUser.State.MyActive!.Hp;
            var result=switchUser.Play(i==0?-2:1097,258);
            check(hp-result.Mine.Hp[1]==rivalDamage/4,
                $"施术方换下后，对方仍保留弱化（第{i+1}次出招）");
        }
        var switchTarget=Game([weakenUser],[idle,idle],first:false);
        switchTarget.Play(1426,1097);
        check(2000-switchTarget.Play(258,-2).Rival.Hp[1]==mineDamage/4,"目标换下时保留施术方自身弱化");
        var targetBack=switchTarget.Play(1097,-1);
        check(targetBack.Rival.Hp[0]==2000 &&
            targetBack.Mine.Hp[0]-switchTarget.Play(1097,258).Mine.Hp[0]==rivalDamage,
            "目标重新上场时原有弱化已清除");

        var opening=Game([panda,idle with{Hp=21}],[idle with{Hp=1000}]);
        var low=opening.Play(3911,1097);
        check(low.Mine.Hp[1]==2000 && low.Rival.Hp[0]==1020 && low.Rival.Pp[1]==23 &&
            low.Mine.Pp[0]==4 && low.Mine.Pp[1]==3,"半血翻倍按实际耗20，首次出招后回满队友，删二回二");
        check(!opening.State.MySpirits[1].PandoraShadow && opening.State.MyActive!.PandoraShadowUnlocked,
            "首次使用结束后才开启厄影");
        var second=opening.Play(1097,1097);
        check(second.Mine.Hp[0]==570 && second.Rival.Hp[0]==950,"续段按首回合实际回复20计算70点");
        var third=opening.Play(1097,1097);
        check(third.Mine.Hp[0]==640 && third.Rival.Hp[0]==880 && opening.State.MyActive!.Demon==1 &&
            opening.State.MySpirits[1].Stages[6]==-1,"末段获得一层魔能，降低队友闪避");
        check(opening.Play(1097,551).Rival.Hp[0]==880,"湮沦暗涌不多带出第四段");
        var high=Game([panda,idle],[idle with{Hp=1500}]);
        var normal=high.Play(3911,1097);
        check(normal.Rival.Hp[0]==1520 && normal.Rival.Pp[1]==25 && normal.Mine.Pp[1]==1,
            "高于半血回复消耗的一半，不删回PP");
        check(normal.Mine.Hp[1]==1960,"220719 R4 湮沦首用不回补满血邻位刚付出的40");
        var mixed=Game([idle,panda,idle with {Hp=1000,MaxHp=2000}],[idle],setup:s=>s.MyActiveIndex=2);
        check(mixed.Play(3911,1097).Mine.Hp.SequenceEqual([1960,500,2000]),
            "湮沦按左右队友各自的出招前精力决定首用回复");
        var party=Game([panda with{Pp=null},idle with{Hp=1000}],[idle with{Species=3407}],24,s=>{
            s.MyActive!.PandoraShadowUnlocked=true;
            s.MyActive.Demon=4;
        });
        party.Play(3911,1097);
        check(party.State.MySpirits[1].PandoraShadow && party.State.MySpirits[1].Stages[4]==-1,
            "队友被耗至半血以下时标记厄影并降速");
        var pulse=party.Play(1097,1097);
        check(pulse.Rival.Hp[0]==1923 && pulse.Mine.Hp[0]==596,
            "满血仍记录乐园回复25，后续固伤77，自己回血96");
        party.Play(1097,1097);
        check(party.State.MySpirits[1].Hp==1480 && party.State.MyActive!.Demon==4,"厄影回一半已损，魔能上限四层");
        var linked=Game([milk,panda],[idle],setup:s=>s.MySpirits[1].PandoraShadowUnlocked=true);
        linked.Play(3901,1097);
        linked.Play(-2,1097);
        linked.State.MySpirits[0].Hp=410;
        linked.Play(3912,1097);
        check(linked.State.MySpirits[0] is {Hp:310,PandoraShadow:true} && linked.State.MySpirits[0].Stages[4]==-1,
            "主动威力耗40再吸取柴可60，跨过半血时仍能标记厄影");
        var rescue=Game([panda with{Hp=1},idle],[idle],setup:s=>s.MySpirits[1].PandoraShadow=true,first:false);
        var restored=rescue.Play(1097,258);
        check(restored.Mine.Hp.SequenceEqual([1000,0]) && restored.Mine.Stages[2]==1 &&
            rescue.State.MyActive!.Demon==1,"厄影代死时赋予魔能和魔攻，首次出招不能救回祭品");
        var reset=Game([panda],[idle],setup:s=>{
            var stages=s.RivalActive!.Stages;
            stages[0]=stages[1]=1;stages[2]=3;
        }).Play(3912,1097);
        check(reset.Rival.Stages[0]==0 && reset.Rival.Stages[1]==1 && reset.Rival.Stages[2]==0,
            "缚影漩涡优先重置较高等级的强化");
        foreach(int count in new[]{0,1,2,3})
        {
            var vortex=Game([panda with {Talent=0,Pp=[1,1,2,1]},idle with {Hp=31}],
                [idle with {Skills=[1097],Pp=[5]}],setup:s=>{
                    s.MyActive!.Stages[2]=count==0?2:1;
                    for(int i=0;i<count;i++)s.RivalActive!.Stages[i]=1;
                },first:false).Play(3912,1097);
            bool cleared=count is 1 or 2;
            check(vortex.Mine.Stages[2]==2 && vortex.Mine.Pp[3]==(count==0?1:2) &&
                vortex.Mine.Pp[0]==(cleared?2:1) && vortex.Rival.Pp[0]==(cleared?0:1) &&
                // 剩一项时追加80固伤，乐园下萌系回复80×1.25。
                vortex.Mine.Hp[1]==(count==0?31:1) && vortex.Mine.Hp[0]==(count==3?600:500) &&
                vortex.Field==(count==0?0:24),
                $"缚影面对{count}项正面，魔攻、返删PP、相邻消耗和重置后追伤回血 {vortex}");
        }

        var attack=new AttackResInfo{OffenseId=2,OffenseIndex=2,DefenseIndex=1,SkillId=3911};
        attack.AttackAffects.Add(new(){Id=1,Index=1,HpVar=new(1,100,216)});
        var receipt=SimEvent.ReadReceipt(attack,1,1);
        var replay=Game([panda,idle],[idle],setup:s=>{
            s.Round=1;
            s.SimHistory=new(null,true,1,1,3911,false){Receipt=receipt,Round=1};
        });
        check(replay.Play(1097,1097).Rival.Hp[0]==1810,"回放按首段回执100恢复后续190固伤");
        attack.AttackAffects.Clear();
        attack.AttackAffects.Add(new(){Id=1,Index=1,HpVar=new(1,758,667)});
        var revived=Game([panda with{Hp=98,MaxHp=667}],[idle]);
        var facts=SimEvent.Inspect(attack,revived.State.MyActive,1);
        check(facts.HasFlag(SimEvent.HitFacts.Rebirth),"增疗后758落至满血667仍识别复活");
        var spent=Game([panda with{Hp=1},idle],[idle],setup:s=>{
            s.Round=1;s.MySpirits[1].PandoraShadow=true;
            s.SimHistory=new(null,false,1,1,3911,false,true){Facts=facts,Round=1};
        },first:false);
        check(spent.Play(3912,258).Mine.Hp.SequenceEqual([0,2000]),"续段消耗过复活后不可再次献祭");
    }
}
