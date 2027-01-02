using MxClient.Core.Combat;

internal static class DianaChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        SimPet diana=new(2665,500,[2379,2380,1038,614],MaxHp:2000,Pp:[6,1,2,3]);
        SimPet target=new(3039,2000,[232,512,551,258],MaxHp:2000,Pp:[15,8,8,8]);
        SimPet reserve=new(2941,500,[551],MaxHp:2000);

        BattleSimulation Game(SimPet[] mine,SimPet[] rival,Action<BattleState>? setup=null,int roll=159999)
        {
            var state=BattleLab.Load(new([],mine,rival),catalog);
            setup?.Invoke(state);
            return new(catalog,state,new("戴安娜",[]){RecordedAccuracy=true,RivalFollowOnly=true}){SkillRoll=roll};
        }

        var jade=Game([diana,reserve],[target]);
        var opened=jade.Play(2379,232);
        check(opened.Mine.Hp[0] is >500 and <1300 && opened.Mine.Guards.Contains(5) &&
            opened.Mine.Pp.SequenceEqual([5,3,4,5]) && opened.Rival.Pp.SequenceEqual([12,6,6,6]),
            "玉凝回复四成最大精力，受威力伤害后冰冻失败时双方技能各删回2PP");
        for(int i=0;i<2;i++)jade.Play(2379,232);
        var fourth=jade.Play(2379,232);
        check(fourth.Rival.Pp.SequenceEqual([4,1,1,1]),"玉凝累积至第4层月蚀后将删回量降至1PP");
        jade.Play(-2,551);
        jade.Play(-1,258);
        check(jade.Play(2379,232).Rival.Pp[0]==1,"戴安娜换下清空月蚀，重新受击时按低层数结算");

        var frozen=Game([diana],[target],roll:0);
        var freeze=frozen.Play(2379,232);
        check(frozen.State.RivalActive!.Buffs.Any(b=>b.Id==4) && freeze.Rival.Pp[0]==14 && freeze.Mine.Pp[1]==1,
            "玉凝成功冰冻时保留正常出招费用，不触发删回PP");
        var fallen=Game([diana,reserve with {Hp=0}],[target],roll:10);
        var solo=Game([diana],[target],roll:10);
        fallen.Play(2379,232);
        solo.Play(2379,232);
        check(fallen.State.RivalActive!.Buffs.Any(b=>b.Id==4) && !solo.State.RivalActive!.Buffs.Any(b=>b.Id==4),
            "玉凝每名阵亡队友为受击冰冻增加10个百分点");

        var fixedHit=Game([diana],[target with {Skills=[1038],Pp=[10]}]);
        var firstFixed=fixedHit.Play(2379,1038);
        check(firstFixed.Mine.Hp[0]==1279 && firstFixed.Mine.Pp.SequenceEqual([5,1,2,3]) && firstFixed.Rival.Pp[0]==9,
            "玉凝将固伤30减至21，固伤叠月蚀但没有冰冻与删回PP");

        var lethal=Game([diana with {Hp=1,MaxHp=3}],[target]);
        var faint=lethal.Play(2379,232);
        check(faint.Mine.Hp[0]==0 && faint.Rival.Pp[0]==12 && faint.Mine.Pp[1]==3,
            "玉凝受致命威力伤害仍结算冰冻失败的PP交易");

        void ProtectedTarget(BattleState state)
        {
            var rival=state.RivalActive!;
            rival.FieldStatusKnown=true;
            rival.ImmuneStatus=32768;
            rival.ImmuneDebuff=true;
            rival.Stages[0]=3;
            rival.Stages[4]=-1;
        }
        var clear=Game([diana],[target,reserve,reserve],ProtectedTarget).Play(2380,0);
        check(clear.Field==3 && clear.Mine.Hp[0]==591 && clear.Rival.Hp.Skip(1).SequenceEqual([409,409]) &&
            clear.Rival.Stages.All(s=>s==0),"清辉冰冻被免疫时按种族基础速度等额回复与波及，强制重置正负强化");
        var clearFreeze=Game([diana],[target,reserve]);
        var cleanTarget=clearFreeze.Play(2380,0);
        check(clearFreeze.State.RivalActive!.Buffs.Any(b=>b.Id==4) && cleanTarget.Mine.Hp[0]==500 &&
            cleanTarget.Rival.Hp[1]==500,"清辉成功冰冻时不触发被免疫后的回复和波及");
        var boss=Game([diana],[target,reserve],state=>{ProtectedTarget(state);state.CombatType=2;}).Play(2380,0);
        check(boss.Mine.Hp[0]==500 && boss.Rival.Hp[1]==500,"清辉被Boss免疫时不回复或波及");

        var restored=Game([diana,reserve],[target],state=>{
            state.Round=7;
            SimEvent.Append(state,true,1,2379,round:7);
            SimEvent.Append(state,false,1,1540,round:7,targetDamageHits:2);
            SimEvent.Append(state,false,1,2965,round:7,follow:true,targetDamageHits:1);
            state.RivalActive!.Buffs.Add(new BuffInfo(5,1,0));
        }).Play(2380,0);
        check(restored.Mine.Hp[1]==610,"清辉从录像恢复三层月蚀，已有异常时为存活队友回复110精力");

        var plainShatter=Game([diana],[target]);
        check(plainShatter.Play(1038,0).Rival.Hp[0]==1970 && !plainShatter.AppliedPartial,
            "寒冰裂地命中无冰冻目标时结算30点固伤");
        var icedShatter=Game([diana],[target],state=>state.RivalActive!.Buffs.Add(new BuffInfo(4,1,0)));
        check(icedShatter.NeedsProbe,"冻结目标的寒冰裂地应检查伤害范围");
        check(BagLeague.TrainingGap(new(2665,0,[2379,2380,1038,614]))!=null &&
            BagLeague.TrainingGap(new(2665,0,[2379,2380,1455,614]))==null,"只隔离有未定分支的配招");
        icedShatter.Play(1038,0);
        check(!icedShatter.State.RivalActive!.Buffs.Any(b=>b.Id==4) && icedShatter.AppliedPartial,
            "寒冰裂地解除冰冻，冰冻目标的伤害额度标记为待实测");
    }
}
