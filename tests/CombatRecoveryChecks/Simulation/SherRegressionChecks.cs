using MxClient.Core.Combat;

internal static class SherRegressionChecks
{
    internal static void Run(CombatCatalog catalog,Action<bool,string> check)
    {
        const int targetHp=3000;
        check(BagLeague.Defaults().Any(p=>p.Id==2368 && p.Moves.Contains((ushort)1751)),
            "光之雪莉的训练配招包含永恒思念");
        SimPet sher=new(2368,700,[1751],310,700,Panel:new(250,300,400,300));
        SimPet target=new(2378,targetHp,[551],200,targetHp,Panel:new(300,300,300,300));

        (int Damage, int Power, bool Complete) Cast(byte closeness,bool miss=false,bool critical=false)
        {
            var state=BattleLab.Load(new([],[sher],[target]),catalog);
            state.MyActive!.Closeness=closeness;
            int power=0;
            var line=new SimLine("永恒思念",[],MissMine:miss?[1]:null,CriticalMine:critical?[1]:null)
            {
                ObservePower=(mine,id,hit)=>{if(mine && id==1751)power+=hit;}
            };
            var simulation=new BattleSimulation(catalog,state,line);
            var result=simulation.Play(1751,551);
            return (targetHp-result.Rival.Hp[0],power,simulation.PartialMoves.Length==0);
        }

        var full=Cast(100);
        var below=Cast(99);
        var missed=Cast(100,true);
        var crit=Cast(100,critical:true);
        check(full.Complete && full.Power>0 && full.Damage==full.Power+full.Power/2,
            "亲密值100时永恒思念追加实际威力伤害一半的固伤");
        check(below.Complete && below.Power==full.Power && below.Damage==below.Power,
            "亲密值99时永恒思念只造成威力伤害");
        check(crit.Complete && crit.Power>full.Power && crit.Damage==crit.Power+crit.Power/2,
            "永恒思念使用暴击后威力伤害追加固伤，固伤不重复暴击");
        check(missed.Complete && missed.Power==0 && missed.Damage==0,
            "永恒思念落空时没有威力伤害和追加固伤");
    }
}
