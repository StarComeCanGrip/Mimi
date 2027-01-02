using MxClient.Core.Combat;
using static MirrorSearch;
using Board = MxClient.Core.Combat.DuelBoard;
using Pet = MxClient.Core.Combat.DuelPet;

// Both players commit before either talent roll. Decisions on the next turn
// are conditioned on the resulting marks, stages, protection and PP.
internal sealed partial class VeilMirror
{
    private const int Guard=0, Pierce=1, Chain=2, Branch=3, Fog=1, Blade=2;
    private static readonly string[] Names=["囚界","骸灵","烙轨","独妙"];
    private readonly CombatSkill[] moves;
    private readonly MirrorStock max;
    private readonly double[] relation;
    private int hp=526,attack=449,defense=307,speed=247,enemySpeed=275;
    private double roll=.5,crit=2;
    private int forcedMask;
    private bool noReverse,noMoon,miss,bench=true,dropPhysical;
    private VeilMirror(CombatCatalog c)
    {
        moves=new uint[]{3817,3819,3818,3008}.Select(id=>c.Skill(id)!).ToArray();
        max=new(moves[0].PpMax,moves[1].PpMax,moves[2].PpMax,moves[3].PpMax);
        relation=moves.Select(m=>BattleMatchup.DamageMultiplier(BattleMatchup.Relation(m.Property,c.Spirit(3366),0,false))).ToArray();
        if (!moves.Select(m=>m.Speed).SequenceEqual([14,10,8,8]) || !relation.SequenceEqual([.25,.25,.5,.5]))
            throw new InvalidOperationException("列车长配招变动");
    }
    private Board Start()
    {
        Pet p=new(){Hp=hp,Pp=max};
        return new(){A=p,B=p};
    }
    private static int Mark(int move,int draw) => move>=Chain?0:draw==0?Fog:Blade;
    private int Priority(in Pet p,int move,int draw) => moves[move].Speed+
        (move<Chain?(draw==0?1:-1):move==Chain && (p.Marks&Blade)!=0?-1:0);
    private int Order(in Board s,int i,int j,int x,int y)
    {
        int d=Priority(s.A,i,x)-Priority(s.B,j,y);
        return d!=0 ? d : (int)(speed*BattleDamageCalculator.StageMultiplier(s.A.Speed))-
            (int)(enemySpeed*BattleDamageCalculator.StageMultiplier(s.B.Speed));
    }
    private bool Act(ref Pet p,ref Pet t,int i,int j,int x,int y,ref int weather,bool first,bool hurt,int mask)
    {
        p.Pp.Change(i,-1,max);
        int mark=Mark(i,x);
        var action=new DuelAction {
            Id=(int)moves[i].Id,Slot=i,Reply=j,Level=100,Max=max,EnemyPp=max,MaxHp=hp,EnemyMax=hp,
            Offense=attack,Defense=defense,Relation=relation[i],Power=moves[i].PowerValue,
            Roll=roll,Crit=crit,First=first,Hurt=hurt,Mark=mark,Demon=true,Prison=true,TargetPrison=true,Veil=true,
            Rate=(mark==Blade?1.15:1)*(Mark(j,y)==Fog?.85:1),ImmuneFear=t.Guard>0,BlockReset=t.Guard>0,BlockWeather=noMoon,
            NoBench=!bench,Miss=miss && (i==Pierce && !first || i==Chain && (p.Marks&Blade)==0),
            Refund=x,PierceSlot=Pierce,DropMask=mask!=0?mask:forcedMask!=0?forcedMask:dropPhysical?23:x==Pierce?12:112
        };
        action.Resolve(ref p,ref t,ref weather);
        return action.Stopped;
    }
    private Board Step(Board s,int i,int j,int x,int y,bool tie=true,int aMask=0,int bMask=0)
    {
        int d=Order(s,i,j,x,y);
        bool first=d>0 || d==0 && tie;
        ref Pet p=ref (first?ref s.A:ref s.B);
        ref Pet t=ref (first?ref s.B:ref s.A);
        if (!first) { (i,j)=(j,i); (x,y)=(y,x); (aMask,bMask)=(bMask,aMask); }
        int before=t.Hp;
        bool stop=Act(ref p,ref t,i,j,x,y,ref s.Weather,true,false,aMask);
        p.Reverse=0;
        if (!stop && p.Hp>0 && t.Hp>0) Act(ref t,ref p,j,i,y,x,ref s.Weather,false,t.Hp<before,bMask);
        t.Reverse=0;
        if (noReverse) p.Reverse=0;
        if (s.Weather>0) s.Weather--;
        if (p.Guard>0) p.Guard--;
        if (t.Guard>0) t.Guard--;
        return s;
    }
    private static double Score(in Pet p,bool expelled)
    {
        double stock=12*Math.Min(3,p.Pp.A)+4*p.Pp.B+3*p.Pp.C+4*p.Pp.D;
        double permanent=p.Hp+stock+.4*p.Splash;
        if (expelled) return permanent;
        return permanent+22*p.Attack+15*p.Defense+20*Math.Min(3,p.Guard)
            +(p.Guard>0 && p.Marks==3?55:p.Marks==Blade?22:p.Marks==Fog?12:0)
            -100*p.Reverse+6*Math.Min(3,p.Uses);
    }
    private double Value(in Board s,int depth,Span<double> policy,bool detail=false)
    {
        if (s.A.Hp==0 || s.B.Hp==0) return (s.A.Hp==0?-1:1)*(1600+depth*10);
        bool expelled=s.A.Expel || s.B.Expel;
        if (depth==0 || expelled) return Score(s.A,expelled)-Score(s.B,expelled);
        int rows=s.A.Pp.Ready,cols=s.B.Pp.Ready;
        if (rows==0 || cols==0) return rows==cols?0:rows==0?-900:900;
        Span<double> m=stackalloc double[16],sub=stackalloc double[4];
        for (int i=0;i<4;i++) if (Has(rows,i))
        {
            for (int j=0;j<4;j++) if (Has(cols,j))
            {
                int nx=i<Chain?2:4,ny=j<Chain?2:4;
                double total=0;
                for (int x=0;x<nx;x++)
                    for (int y=0;y<ny;y++)
                    {
                        double v=Value(Step(s,i,j,x,y),depth-1,sub);
                        if (Order(s,i,j,x,y)==0) v=(v+Value(Step(s,i,j,x,y,false),depth-1,sub))/2;
                        total+=v;
                    }
                m[4*i+j]=total/(nx*ny);
            }
            if (detail && cols==15) Console.WriteLine($"  {Names[i]} {string.Join(" ",m.Slice(4*i,4).ToArray().Select(v=>v.ToString("0")))}");
        }
        return Solve(m,rows,cols,policy);
    }
    private void Report(string label,Board s,int depth,bool detail=false)
    {
        double[] p=new double[4];
        double value=Value(s,depth,p,detail);
        Console.WriteLine($"{label} 深{depth} {value:F1} {Plan(Names,p)}");
    }
    private static string Show(in Pet p) => $"{p.Hp}血 标{p.Marks} 防{p.Guard} 攻防{p.Attack}/{p.Defense} PP{p.Pp} 倒疗{p.Reverse} 波及{p.Splash} 驱{p.Expel}";
    private void Trace(Board s,int i,int j,int x=0,int y=0)
    {
        var t=Step(s,i,j,x,y);
        Console.WriteLine($" {Names[i]}/{Names[j]} 我{Show(t.A)} 对{Show(t.B)}");
    }
    private void Explore(int depth)
    {
        Console.WriteLine("列车长 勇敢247对275。行我列敌 囚界/骸灵/烙轨/独妙。标1雾2剑3双，权重仅供短线比较。");
        var s=Start();
        for (int d=1;d<=depth;d++) Report("无标",s,d,d==depth);
        var sword=Step(s,Guard,Guard,1,1);
        var both=sword; both.A.Marks=both.B.Marks=3;
        for (int x=0;x<2;x++) for (int y=0;y<2;y++)
        {
            var g=Step(s,Guard,Guard,x,y);
            var name=$"我{g.A.Marks}防{g.A.Guard} 对{g.B.Marks}防{g.B.Guard}";
            Report(name,g,2);
            Report(name,g,depth,true);
            Trace(g,Chain,Chain);
            Trace(g,Branch,Chain);
            Trace(g,Pierce,Chain,1-x,0);
        }
        var covered=Step(s,Guard,Guard,1,0);
        var pressured=Step(covered,Branch,Branch,0,0);
        Report("慢独妙已挂倒疗",pressured,depth,true);
        foreach (int j in new[]{Guard,Pierce,Chain,Branch}) Trace(pressured,Branch,j);
        var counter=Step(covered,Branch,Guard,0,1);
        Report("敌补囚界凑双标",counter,depth,true);
        foreach (int i in new[]{Guard,Pierce,Chain,Branch}) Trace(counter,i,Chain);
        var critical=Step(counter,Branch,Chain,0,0);
        Report("硬吃双标烙后剩90",critical,depth,true);
        Trace(critical,Guard,Pierce,0,1);
        Report("双方双标",both,depth,true);
        Trace(both,Chain,Chain);
        Trace(both,Branch,Chain);
        Trace(both,Branch,Branch);
        var mixed=both; mixed.B.Marks=Fog;
        Report("我双敌雾",mixed,depth,true);
        mixed.A.Marks=Fog; mixed.B.Marks=3;
        Report("我雾敌双",mixed,depth,true);
        var low=sword; low.A.Hp=190;
        Report("双剑我190",low,depth);
        low.A.Hp=350; low.B.Hp=200;
        Report("双剑我350敌200",low,depth);
        var stock=sword; stock.A.Pp=new(0,6,2,4);
        Report("囚空烙轨2",stock,depth);
        Trace(stock,Chain,Guard,3,0);
        Trace(stock,Pierce,Chain);
        foreach (int speed in new[]{247,306,369})
        {
            enemySpeed=speed;
            Report($"敌速{speed}开局",s,2);
            Report($"敌速{speed}双方剑",sword,2);
            Report($"敌速{speed}双方双标",both,2);
        }
        enemySpeed=275;
        void Pair(string name)
        {
            Report(name+"开局",Start(),2);
            var g=Step(Start(),Guard,Guard,1,1);
            Report(name+"双方剑",g,2);
            g.A.Marks=g.B.Marks=3;
            Report(name+"双方双标",g,2);
        }
        crit=1.5; Pair("暴击1.5"); crit=2;
        noReverse=true; Pair("倒疗不跨轮"); noReverse=false;
        miss=true; Pair("普通命中全落空"); miss=false;
        dropPhysical=true; Pair("降四项含双物"); dropPhysical=false;
        noMoon=true; Pair("挡血月"); noMoon=false;
        bench=false; Pair("无后排"); bench=true;
        roll=0; Pair("全低伤"); roll=1; Pair("全高伤"); roll=.5;
        hp=650;attack=479;defense=367;Pair("高耐");
    }
    internal static void Run(string directory,string[] args)
    {
        if (args.FirstOrDefault()=="all")
        {
            var catalog=CombatCatalog.Load(Path.Combine(directory,"data"));
            new VeilMirror(catalog).Exhaust(args.Length>1?int.Parse(args[1]):6);
            return;
        }
        int depth=args.Length==0?3:int.Parse(args[0]);
        if (depth is <2 or >3) throw new ArgumentOutOfRangeException(nameof(depth));
        new VeilMirror(CombatCatalog.Load(Path.Combine(directory,"data"))).Explore(depth);
    }
    internal static void Check(CombatCatalog c) => new VeilMirror(c).Test();
    private void Test()
    {
        void Check(bool ok,string message) { if (!ok) throw new InvalidOperationException("列车长 "+message); }
        var g=Step(Start(),Guard,Guard,1,0);
        Check(g is {A.Marks:2,A.Guard:7,B.Marks:1,B.Guard:4,Weather:7},"随机先手与后手八轮");
        var p=Step(g,Pierce,Pierce,0,1);
        Check(p.A.Marks==3 && p.A.Pp.A==6 && p.A.Pp.B==9 && p.A.Splash>0,"免恐回其他");
        var m=Step(p,Chain,Chain,0,0);
        Check(m.A.Marks==1 && m.B.Marks==1 && m.A.Pp.C==12 && m.B.Pp.C==12,"双标清仗剑与额耗");
        var b=Step(g,Branch,Branch,0,0);
        Check(b.B.Reverse==1 && b.A.Defense==1 && b.A.Attack==1,"后手独妙");
        g.A.Pp=new(0,6,2,4);
        Check(Step(g,Chain,Guard,3,0).A is {Expel:true,Pp.A:1,Pp.C:1},"机械回补后双空");
        Check(!Step(g,Chain,Guard,2,0).A.Expel,"回到本槽免退场");
        g.A.Exits=2;
        Check(!Step(g,Chain,Guard,3,0).A.Expel,"驱逐上限");
        enemySpeed=speed;
        Check(Math.Abs(Value(Start(),2,new double[4]))<.001,"同速对称");
        Console.WriteLine("列车长内战机制与同速对称性通过");
    }
}
