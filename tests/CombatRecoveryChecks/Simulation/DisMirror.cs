using MxClient.Core.Combat;
using static MirrorSearch;
using Pet = MxClient.Core.Combat.DuelPet;
using Board = MxClient.Core.Combat.DuelBoard;

// Dispel mirror. The front pets stay in. Compare orders and timing assumptions
// independently instead of rolling an unknown hit rate for an unlocked target.
internal sealed partial class DisMirror
{
    private const int Eat = 0, Fang = 1, Howl = 2, Moon = 3;
    private static readonly string[] Names = ["贪吃","巨口","呼啸","吞月"];
    private readonly MirrorStock max;
    private readonly int[] power;
    private readonly int[] priority;
    private readonly double[] relation;
    private int hp = 554, attack = 421, defense = 301, magic = 292, resist = 266;
    private int order = -1;
    private double roll = .5;
    private bool cancelOnEmpty, earlyCover, missUnlocked, blockWeather, keepBonus, reserveCost;
    private double ppWeight = 1;

    private DisMirror(CombatCatalog c)
    {
        var moves = new uint[]{3907,3908,2399,1112}.Select(id=>c.Skill(id)!).ToArray();
        max = new(moves[0].PpMax,moves[1].PpMax,moves[2].PpMax,moves[3].PpMax);
        power = moves.Select(m=>m.PowerValue).ToArray();
        priority = moves.Select(m=>m.Speed).ToArray();
        relation = moves.Select(m=>BattleMatchup.DamageMultiplier(BattleMatchup.Relation(m.Property,c.Spirit(3406),0,false))).ToArray();
        if (!priority.SequenceEqual([12,10,10,10]) || !relation.SequenceEqual([.5,.5,.5,1.0])
            || !moves.Select(m=>m.DamageType).SequenceEqual([2,1,2,1])) throw new InvalidOperationException("迪斯配招数据变动");
    }
    private Board Start()
    {
        Pet p = new(){Hp=hp,Pp=max};
        return new(){A=p,B=p};
    }
    private void Act(ref Pet p,ref Pet t,int move,int reply,ref int weather,bool hurt,bool cover,
        ref bool stop,bool opponentActs,bool first)
    {
        if (!p.Repeat && !reserveCost) p.Pp.Change(move,-1,max);
        var action=new DuelAction {
            Id=move switch {Eat=>3907,Fang=>3908,Howl=>2399,_=>1112}, Level=100,
            Power=power[move], Slot=move, Reply=opponentActs?reply:-1, EnemyPower=opponentActs,
            Max=max,EnemyPp=max, MaxHp=hp,EnemyMax=hp,Offense=move is Fang or Moon?attack:magic,
            Defense=move is Fang or Moon?defense:resist, Relation=relation[move], Rate=1, Roll=roll,
            Glutton=true, Cunning=true, TargetGlutton=true, Demon=true, First=first, Hurt=hurt,
            Miss=move==Fang && !t.Marked && missUnlocked, ImmuneFear=t.Guard>0, TripleImmune=t.Guard>0,
            BlockWeather=blockWeather, LateCover=cover, KeepBonus=keepBonus
        };
        action.Resolve(ref p,ref t,ref weather);
        stop=action.Stopped;
    }
    private Board Step(Board s,int a,int b,bool tieA)
    {
        bool canA=s.A.Lock==0,canB=s.B.Lock==0;
        if (!canA) { s.A.Lock--; s.A.Repeat=false; }
        if (!canB) { s.B.Lock--; s.B.Repeat=false; }
        bool first=canA && (!canB || priority[a]>priority[b] || priority[a]==priority[b] && tieA);
        ref Pet p=ref (first?ref s.A:ref s.B);
        ref Pet t=ref (first?ref s.B:ref s.A);
        int i=first?a:b,j=first?b:a;
        bool stop=false,both=canA && canB;
        if (reserveCost)
        {
            if (canA && !s.A.Repeat) s.A.Pp.Change(a,-1,max);
            if (canB && !s.B.Repeat) s.B.Pp.Change(b,-1,max);
        }
        int before=t.Hp;
        bool shield=i==Moon && !p.Repeat;
        if (canA || canB) Act(ref p,ref t,i,j,ref s.Weather,false,earlyCover && both && j==Moon && !t.Repeat,ref stop,both,true);
        if (both && !stop && t.Hp>0 && (!cancelOnEmpty || t.Pp[j]>0 || t.Repeat)) Act(ref t,ref p,j,i,ref s.Weather,t.Hp<before,shield,ref stop,true,false);
        else if (stop) t.Repeat=false;
        p.Cover=t.Cover=false;
        if (s.Weather>0) s.Weather--;
        if (p.Guard>0) p.Guard--;
        if (t.Guard>0) t.Guard--;
        return s;
    }
    private double Score(Pet p) => p.Hp + 12*p.Sat + 23*p.Attack + 18*Math.Min(p.Guard,2)
        - 165*p.Lock + (p.Marked?0:18) + ppWeight*(14*Math.Min(3,p.Pp.A)+12*Math.Min(5,p.Pp.B)+
        p.Pp.A*3+p.Pp.B*3+p.Pp.C*4+p.Pp.D*5);
    private double Value(Board s,int depth,Span<double> policy,bool detail=false)
    {
        if (s.A.Hp==0 || s.B.Hp==0) return (s.A.Hp==0?-1:1)*(1600+depth*10);
        int rows=s.A.Actions,cols=s.B.Actions;
        if (rows==0 || cols==0) return rows==cols?0:rows==0?-900:900;
        if (depth==0) return Score(s.A)-Score(s.B);
        Span<double> m=stackalloc double[16],sub=stackalloc double[4];
        for (int i=0;i<4;i++) if (Has(rows,i))
        {
            for (int j=0;j<4;j++) if (Has(cols,j))
            {
                double v=Value(Step(s,i,j,order>=0),depth-1,sub);
                if (order==0 && priority[i]==priority[j] && s.A.Lock+s.B.Lock==0)
                    v=(v+Value(Step(s,i,j,false),depth-1,sub))/2;
                m[4*i+j]=v;
            }
            if (detail && cols==15) Console.WriteLine($"  {Names[i]} {string.Join(" ",m.Slice(4*i,4).ToArray().Select(v=>v.ToString("0")))}");
        }
        return Solve(m,rows,cols,policy);
    }
    private void Report(string label,Board s,int depth,bool detail=false)
    {
        double[] p=new double[4];
        double v=Value(s,depth,p,detail);
        Console.WriteLine($"{label} 深{depth} {v:F1} {Plan(Names,p)}");
    }
    private Board Trace(Board s,int i,int j)
    {
        var t=Step(s,i,j,order>0);
        Console.WriteLine($"  {Names[i]}/{Names[j]} 我 {t.A} 对 {t.B} 月{t.Weather}");
        return t;
    }
    // Re-solve both sides without revealing the other's choice. Equal
    // states use a fixed seed per trial for reproducible mixed strategies.
    private void Attrition(int depth)
    {
        int both=0,ours=0,theirs=0,empty=0,recovered=0;
        int Choose(Board s, Random random)
        {
            if (s.A.Lock>0) return Eat;
            if (s.A.Repeat) return Moon;
            double[] policy=new double[4];
            Value(s,depth,policy);
            double draw=random.NextDouble();
            for (int i=0;i<4;i++) if ((draw-=policy[i])<0) return i;
            return First(s.A.Actions);
        }
        for (int seed=0;seed<24;seed++)
        {
            var rng=new Random(seed);
            var s=Start();
            bool lostFang=false,back=false;
            for (int turn=1;turn<=12 && s.A.Hp*s.B.Hp>0 && s.A.Actions*s.B.Actions>0;turn++)
            {
                int i=Choose(s,rng);
                order=-order;
                int j=Choose(new Board {A=s.B,B=s.A,Weather=s.Weather},rng);
                order=-order;
                if (seed==0 && depth==3) Console.Write($"轮{turn}");
                s=seed==0 && depth==3 ? Trace(s,i,j) : Step(s,i,j,false);
                if (lostFang && s.B.Pp.B>0) back=true;
                if (s.B.Pp.B==0) lostFang=true;
            }
            if (s.A.Hp==0) ours++; else if (s.B.Hp==0) theirs++; else both++;
            if (lostFang) empty++;
            if (back) recovered++;
        }
        Console.WriteLine($"滚动深{depth} 24组固定种子12轮 双存{both} 我倒{ours} 敌倒{theirs} 敌巨口曾空{empty} 随后回补{recovered}");
    }
    private void Explore(int depth)
    {
        Console.WriteLine("迪斯佩尔 勇敢0速204 vs 勇敢232 双方554/421/301/292/266。矩阵行我列敌，顺序贪吃/巨口/呼啸/吞月。百分比是短线混合策略权重。");
        var start=Start();
        var guarded=Trace(start,Eat,Eat);
        for (int i=0;i<4;i++) Trace(guarded,i,Fang);
        var moon=Trace(guarded,Moon,Eat);
        Trace(moon,Moon,Fang);
        var exchange=Trace(guarded,Fang,Fang);
        var last=Trace(exchange,Fang,Fang);
        Trace(exchange,Howl,Fang);
        Trace(last,Fang,Fang);
        Trace(last,Howl,Fang);
        Trace(last,Eat,Fang);
        Trace(exchange,Eat,Fang);
        for (int d=2;d<=depth;d++)
        {
            Report("慢速裸场",start,d,d==depth);
            Report("慢速互贪后",guarded,d,d==depth);
        }
        for (int d=2;d<=depth;d++)
        {
            Report("互巨后",exchange,d,d==depth);
            Report("互巨两次后",last,d,d==depth);
        }
        cancelOnEmpty=true;
        Trace(last,Fang,Fang);
        Report("删空断招互巨后",exchange,4);
        Report("删空断招1PP",last,4);
        cancelOnEmpty=false;
        var other=guarded;
        other.B.Pp.B=0;
        Report("敌无巨口",other,4,true);
        other.B.Repeat=true;
        Report("敌只能续吞",other,4);
        other.A.Guard=0;
        Report("我断防敌续吞",other,4);
        var low=guarded; low.A.Hp=180;
        Report("我180血",low,depth);
        var pp=guarded; pp.A.Pp.B=3;
        Report("我巨口3PP",pp,depth);
        var expired=guarded; expired.B.Guard=0;
        Report("敌断防",expired,depth);
        int n=Math.Min(4,depth);
        foreach (int speed in new[]{1,0,-1})
        {
            order=speed;
            Report($"快1平0慢-1 {order} 开局",start,n);
            if (order==0)
            {
                Report("同速互贪且我先出过",Step(start,Eat,Eat,true),n);
                Report("同速互贪且我后出过",Step(start,Eat,Eat,false),n);
            }
            else Report($"快1慢-1 {order} 互贪后",Step(start,Eat,Eat,order>0),n);
        }
        void Pair(string label)
        {
            Report(label+"开局",Start(),n);
            Report(label+"互贪后",Step(Start(),Eat,Eat,false),n);
        }
        missUnlocked=true; Pair("未锁巨口未中"); missUnlocked=false;
        earlyCover=true; Pair("吞月从轮初减伤"); earlyCover=false;
        keepBonus=true; Pair("增威保留至续段"); keepBonus=false;
        reserveCost=true; Pair("选招时先扣PP"); reserveCost=false;
        ppWeight=0; Pair("不估余PP"); ppWeight=1;
        blockWeather=true; Pair("挡天气"); blockWeather=false;
        roll=0; Pair("全低伤"); roll=1; Pair("全高伤"); roll=.5;
        Attrition(3);
        Attrition(4);
        hp=670; attack+=30; defense+=60; resist+=40;
        Pair("高耐");
        Attrition(3);
    }
    internal static void Run(string directory,string[] args)
    {
        if (args.FirstOrDefault()=="all")
        {
            new DisMirror(CombatCatalog.Load(Path.Combine(directory,"data"))).Exhaust();
            return;
        }
        int depth=args.Length==0?5:int.Parse(args[0]);
        if (depth is <2 or >6) throw new ArgumentOutOfRangeException(nameof(depth));
        new DisMirror(CombatCatalog.Load(Path.Combine(directory,"data"))).Explore(depth);
    }
    internal static void Check(CombatCatalog catalog) => new DisMirror(catalog).Test();
    private void Test()
    {
        var s=Start();
        var g=Step(s,Eat,Eat,false);
        void Test(bool ok,string name) { if (!ok) throw new InvalidOperationException("迪斯内战 "+name); }
        Test(g.A.Marked && g.B.Marked && g.A.Guard==5 && g.Weather==5,"互锁与免控");
        var f=Step(g,Fang,Fang,false);
        Test(f.A.Pp.B==6 && f.B.Pp.B==6 && f.A.Pp.A==8 && f.A.Attack==1,"巨口删四回其他");
        var h=Step(g,Howl,Fang,false);
        Test(h.B.Pp is {A:6,B:7,C:8,D:4} && h.B.Attack==0 && h.B.Lock==0,"后手呼啸清强增强删");
        Test(Step(s,Howl,Howl,false) is { A.Lock:2,B.Lock:2 },"禁锢当轮可动");
        var m=Step(g,Moon,Eat,false);
        var m2=Step(m,Moon,Eat,false);
        Test(m is {Weather:0,A.Repeat:true,A.Attack:1} && m2 is {Weather:5,A.Repeat:false,A.Attack:1,A.Pp.D:4},"吞月续段");
        Pet t=g.A; Test(DuelAction.Hit(ref t,200,true,false)==200 && DuelAction.Hit(ref t,201,true,false)==200 && t.Sat==g.A.Sat+1,"按段限伤");
        order=0;
        Test(Math.Abs(Value(s,3,new double[4]))<.001,"同速对称");
        Console.WriteLine("迪斯内战机制与同速对称性通过");
    }
}
