using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    private sealed record TrainingBuild(uint Species,int Nature,byte Bond,int[] Effort,int Hp,
        int Attack,int Defense,int Magic,int Resist,int Speed,BattleGear Gear);

    // Five distinct separators in 510 stars + 5 bars. Every admissible integer
    // allocation has exactly one sorted separator set, including 255/255/0/0/0/0.
    private static int[] Efforts(Random rng)
    {
        Span<int> bars=stackalloc int[5];
        int[] effort=new int[6];
        while(true)
        {
            for(int i=0;i<5;i++)bars[i]=rng.Next(515);
            bars.Sort();
            int previous=-1;
            bool ok=true;
            for(int i=0;i<6;i++)
            {
                int next=i==5?515:bars[i];
                int n=next-previous-1;
                if(n is <0 or >255){ok=false;break;}
                effort[i]=n;
                previous=next;
            }
            if(ok)return effort;
        }
    }

    // Sample only on the episode copy. Historical moves, PP, injuries, guard
    // durations and the real client stay untouched. Paired seats share a seed.
    private Start RandomBuilds(Start original,int seed,out TrainingBuild[] audit)
    {
        var rng=new Random(seed^0x6a09e667);
        var state=original.State.Copy();
        state.MyGuardianStats??=new(50,50,50,50,50);
        state.RivalGuardianStats??=new(50,50,50,50,50);
        var builds=new List<TrainingBuild>(12);
        foreach(bool mine in new[]{true,false})
        {
            var guardian=(mine?state.MyGuardianStats:state.RivalGuardianStats)!;
            foreach(var p in mine?state.MySpirits:state.RivalSpirits)
            {
                var s=catalog.Spirit(p.Id)!.Stats;
                if(p.MaxHp==0 || p.Level==0 || s.Hp<=0)throw new InvalidDataException($"缺少种族或等级 {p.Id}");
                int nature=rng.Next(25),up=nature/5,down=nature%5;
                p.Affiliation=(byte)rng.Next(1,5);
                int bond=p.Affiliation switch{1=>1,2=>3,3=>0,_=>2};
                int[] ev=Efforts(rng);
                ushort Stat(int i,double basis)
                {
                    int factor=up==down?10:i==up?11:i==down?9:10;
                    return checked((ushort)(FixedDamageForecast.Stat(basis,p.Level,ev[i+1])*factor/10+(i==bond?10:0)));
                }
                p.OwnStats=new(Stat(0,s.Atk),Stat(1,s.Def),Stat(2,s.Ma),Stat(3,s.Md));
                p.OwnPanelSpeed=Stat(4,s.Spd);
                p.OwnPanelEvidence=null;
                var old=BattleGear.From(p);
                bool physical=old!=null && old.Attack!=old.Magic ? old.Attack>old.Magic : s.Atk>=s.Ma;
                bool defense=old!=null && old.Defense!=old.Resist ? old.Defense>old.Resist : s.Def<=s.Md;
                var gear=new BattleGear(physical?90:0,defense?90:0,physical?0:90,defense?0:90,0,120);
                p.Equips.Clear();
                gear.Restore(p);
                int hp=(int)((2*s.Hp+31+ev[0]/4)*p.Level/100)+p.Level+10+10+gear.Hp+guardian.Energy;
                p.Hp=p.Hp==0?(ushort)0:checked((ushort)Math.Max(1,((long)p.Hp*hp+p.MaxHp/2)/p.MaxHp));
                p.MaxHp=checked((ushort)hp);
                var final=BattlePanelEstimate.From(p,catalog.Spirit(p.Id),guardian);
                if(ev.Sum()!=510 || ev.Any(n=>n is <0 or >255) || p.Hp>p.MaxHp ||
                    BattleGear.From(p)!=gear || final.Speed!=p.OwnPanelSpeed ||
                    final.Magic!=p.OwnStats.MagicAttack+gear.Magic+guardian.MagicAttack)
                    throw new InvalidDataException("训练属性或装备校验失败");
                builds.Add(new(p.Id,nature,p.Affiliation,ev,hp,final.Attack,final.Defense,final.Magic,final.Resist,final.Speed,gear));
            }
        }
        audit=builds.ToArray();
        return original with{State=state};
    }
}
