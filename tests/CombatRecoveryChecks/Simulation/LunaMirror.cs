using MxClient.Core.Combat;
using static MirrorSearch;

internal sealed class LunaMirror
{
    private const int Guard=0,Finish=1,Bomb=2,Strike=3;
    private static readonly string[] Names=["圆月","暗月","天魔","半月"];
    private static readonly MirrorStock Max=new(1,6,10,10);
    private int hpA=438,hpB=438,atkA=391,atkB=430,defA=310,defB=310,opening,flags,roll=1,wave;
    private struct Pet
    {
        public int Hp,Shield,Guard,Negative,Attack,Charge,Last,Wave;
        public bool Ward;
        public MirrorStock Pp;
        public void Hit(int n)
        {
            int covered=Math.Min(Shield,n);
            Shield-=covered;Hp=Math.Max(0,Hp-(n-covered));
        }
        public void Change(int i,int delta)
        {
            bool ready=Pp.A>0;
            Pp.Change(i,delta,Max);
            if(ready && Pp.A==0) Charge=0;
        }
        public override readonly string ToString()=>$"{Hp}血盾{Shield} 免{Guard} 负{Negative} 攻{Attack} 回防{Charge} PP{Pp}";
    }
    private struct State {public Pet A,B;public int Moon;}
    private bool Act(ref Pet p,ref Pet t,int i,ref int moon,bool mine)
    {
        int hp=mine?hpA:hpB,attack=mine?atkA:atkB,defense=mine?defB:defA;
        p.Change(i,-1);
        bool fear=false;
        switch(i)
        {
            case Guard:
                if((flags&1)==0) moon=6;
                p.Guard=4;p.Shield=150;p.Negative=2;
                p.Hp=Math.Min(hp,p.Hp+LunaRules.Heal(hp,(flags&1)==0));
                p.Pp.All(1,Max,Guard);
                break;
            case Finish:
                p.Ward=true;
                if(LunaRules.Finishes(t.Hp,p.Negative))
                {t.Hit(9999);p.Attack=Math.Min(6,p.Attack+1);}
                else if(t.Last>=0) t.Change(t.Last,-4);
                p.Negative=0;
                break;
            case Bomb:
                if((flags&2)!=0) p.Hp=0; else p.Hit(p.Hp);
                int damage=LunaRules.Sacrifice(attack,p.Attack,roll/2.0);
                t.Hit(damage);p.Wave+=LunaRules.Splash(damage);
                break;
            case Strike:
                if(t.Guard>0 || t.Ward)
                {
                    if(t.Attack>0) {p.Attack=Math.Max(-6,p.Attack-1);t.Attack=0;}
                }
                else fear=true;
                int n=p.Negative+(p.Attack<0?1:0);
                if(n>=3)
                {
                    if(t.Last>=0) t.Change(t.Last,-LunaRules.Delete(Max[t.Last]));
                    p.Attack=Math.Min(6,Math.Max(0,p.Attack)+1);
                }
                else for(int k=0;k<4;k++) t.Change(k,-2);
                var range=BattleDamageCalculator.Power(100,LunaRules.Strength(n),attack,defense,p.Attack,0,moon>0?.65:.5)!.Value;
                t.Hit(range.Min+(int)Math.Round((range.Max-range.Min)*roll/2.0));
                p.Negative=0;p.Attack=Math.Max(0,p.Attack);
                break;
        }
        if(i!=Guard && p.Pp.A==0 && ++p.Charge==3){p.Change(Guard,1);p.Charge=0;}
        p.Last=i;
        if(moon>0 && (p.Hp>0 || i==Bomb && (flags&4)==0)) p.Hp=Math.Min(hp,p.Hp+80);
        return fear;
    }
    private State Step(State s,int i,int j)
    {
        if(s.A.Guard>0)s.A.Shield=150;
        if(s.B.Guard>0)s.B.Shield=150;
        bool first=i<j || i==j && (flags&8)==0;
        ref Pet p=ref (first?ref s.A:ref s.B);
        ref Pet t=ref (first?ref s.B:ref s.A);
        int a=first?i:j,b=first?j:i;
        bool fear=Act(ref p,ref t,a,ref s.Moon,first);
        if(p.Hp*t.Hp!=0 && !fear && ((flags&16)==0 || t.Pp[b]>0))Act(ref t,ref p,b,ref s.Moon,!first);
        p.Guard=Math.Max(0,p.Guard-1);t.Guard=Math.Max(0,t.Guard-1);
        p.Ward=t.Ward=false;
        s.Moon=Math.Max(0,s.Moon-1);
        return s;
    }
    private State Start()
    {
        State s=new(){A=new(){Hp=hpA,Pp=Max,Last=-1},B=new(){Hp=hpB,Pp=Max,Last=-1}};
        if(opening>=40)
        {
            s=Step(s,Strike,Guard);s=Step(s,Guard,Strike);s=Step(s,Finish,Finish);
            s=Step(s,Strike,opening-39);
        }
        else if(opening>=36)
        {
            s=Step(s,Strike,Guard);s=Step(s,Guard,Strike);s=Step(s,Finish,opening-35);
        }
        else if(opening>=16)
        {
            s=Step(s,Strike,opening>=20?Guard:(opening-16)%4);
            if(opening>=20)s=Step(s,(opening-20)/4,(opening-20)%4);
        }
        else
        {
            if(opening>0)s=Step(s,Guard,Guard);
            if(opening>=2)s=Step(s,1+(opening-2)/4,(opening-2)%4);
        }
        return s;
    }
    private static uint Hash(Pet p)
    {
        uint h=(uint)(p.Pp.A|(p.Pp.B<<8)|(p.Pp.C<<16)|(p.Pp.D<<24));
        foreach(int n in new[]{p.Hp,p.Shield,p.Guard,p.Negative,p.Attack,p.Charge,p.Last,p.Wave})
            h=unchecked(h*31u+(uint)n);
        return h;
    }
    private uint Replay(int key)
    {
        State s=Start();int status=0,last=0;
        for(int r=0;r<6;r++)
        {
            int n=(key>>(4*(5-r)))&15;
            int i=n/4,j=n%4;
            if(s.A.Pp[i]==0 || s.B.Pp[j]==0)
            {
                status=s.A.Pp[i]==0?(s.B.Pp[j]==0?6:4):5;break;
            }
            s=Step(s,i,j);last=r+1;
            if(s.A.Hp*s.B.Hp==0){status=s.A.Hp==0?(s.B.Hp==0?3:2):1;break;}
            if(s.A.Pp.Ready*s.B.Pp.Ready==0){status=3;break;}
        }
        return unchecked((Hash(s.A)*37u+Hash(s.B))*31u+(uint)(s.Moon+status*1234567+last));
    }
    private void Configure(CudaSearch gpu) => gpu.Configure([hpA,hpB,atkA,atkB,defA,defB,roll,flags,opening,wave]);
    private void Verify(CudaSearch gpu)
    {
        Configure(gpu);
        uint[] data=new uint[4096];
        for(int i=0;i<16;i++)
        {
            int start=(i<<20)+0xF9A00;
            gpu.Run(data,0,start,data.Length,6,0,0,true);
            for(int k=0;k<data.Length;k++) if(Replay(start+k)!=data[k])
                throw new InvalidOperationException($"赛施尔 CPU/CUDA 不符 key={start+k}");
        }
    }
    private void Evaluate(CudaSearch gpu,string label,int depth,bool details=false)
    {
        Configure(gpu);
        var root=Start();
        double[] m=new double[16],policy=new double[4];
        var buffer=new uint[1<<20];
        int size=1<<(4*(depth-1));
        for(int n=0;n<16;n++)
        {
            int i=n/4,j=n%4;
            if(root.A.Pp[i]==0 || root.B.Pp[j]==0)continue;
            if(depth<=6)
            {
                gpu.Run(buffer,0,n*size,size,depth,0,0);
                m[n]=CudaMatrix.Reduce(buffer,0,depth-1,depth,new double[4]);
            }
            else
            {
                var next=Step(root,i,j);
                if(next.A.Hp*next.B.Hp==0)
                {
                    m[n]=Math.Sign(next.A.Hp-next.B.Hp)*(1600+(depth-1)*10);
                    continue;
                }
                int childSize=size/16;
                double[] child=new double[16];
                for(int k=0;k<16;k++)
                {
                    if(next.A.Pp[k/4]==0 || next.B.Pp[k%4]==0)continue;
                    gpu.Run(buffer,0,n*size+k*childSize,childSize,depth,0,0);
                    child[k]=CudaMatrix.Reduce(buffer,0,depth-2,depth,new double[4]);
                }
                m[n]=Solve(child,next.A.Pp.Ready,next.B.Pp.Ready,new double[4]);
            }
        }
        double v=Solve(m,root.A.Pp.Ready,root.B.Pp.Ready,policy);
        Console.WriteLine($"{label} 起点{opening} 深{depth} {Plan(Names,policy)} 值{v:F1}");
        if(details)
            for(int i=0;i<4;i++) if(root.A.Pp[i]>0)
                Console.WriteLine($"  {Names[i]} "+string.Join(" ",Enumerable.Range(0,4).Select(j=>root.B.Pp[j]>0?m[4*i+j].ToString("F1"):"-")));
    }
    internal static void Run(string directory)
    {
        var c=CombatCatalog.Load(Path.Combine(directory,"data"));
        Check(c);
        new LunaMirror().Exhaust();
    }
    internal static void Check(CombatCatalog c)
    {
        uint[] moves=[1952,1955,1429,1953];
        if (!moves.Select(id=>c.Skill(id)!.Speed).SequenceEqual([14,12,11,10]) ||
            !moves.Select(id=>c.Skill(id)!.PpMax).SequenceEqual([1,6,10,10]) ||
            BattleMatchup.Relation(16,c.Spirit(2542),0,false)!=-1) throw new InvalidOperationException("刀妹配招变动");
        var duel=new LunaMirror{opening=1};
        var g=duel.Start();
        if(g.A is not {Shield:150,Negative:2,Guard:3} || g.Moon!=5 ||
            !LunaRules.Finishes(249,2) || LunaRules.Finishes(250,2) || LunaRules.Finishes(450,7))
            throw new InvalidOperationException("刀妹暗月边界");
        var clash=duel.Step(g,Strike,Strike);
        if(clash.A.Pp.D!=7 || clash.B.Pp.B!=4 || clash.A.Negative!=0 || clash.A.Attack!=0)
            throw new InvalidOperationException("刀妹半月群删");
        g.B.Attack=1;
        var steal=g;
        duel.Act(ref steal.A,ref steal.B,Strike,ref steal.Moon,true);
        if(steal.A.Attack!=1 || steal.B.Attack!=0 || steal.A.Pp.D!=9)throw new InvalidOperationException("半月强清与三负面");
        var cycle=duel.Step(duel.Step(clash,Strike,Strike),Strike,Strike);
        if(cycle.A.Pp.A!=0 || cycle.B.Pp.A!=1) throw new InvalidOperationException("圆月回补需按先后顺序可被再删");
        Console.WriteLine("刀妹四招与圆月回补检查通过");
    }
    private void Exhaust()
    {
        using var gpu=new CudaSearch("LunaSearch.cu");
        var timer=System.Diagnostics.Stopwatch.StartNew();
        Console.WriteLine("赛施尔 开朗355 vs 固执323或260，双方固定圆月佑/暗月绝/天魔解体/半月黯。按此顺序行我列敌。开局0，互圆月1。");
        foreach(int f in new[]{0,1,2,4,8,16}) {flags=f;Verify(gpu);}
        flags=0;
        Console.WriteLine("CPU/CUDA 393,216 条终态哈希一致");
        foreach(int health in new[]{438,500})
        {
            hpB=health;
            string name=health==438?"双方攻速":"敌精攻";
            Console.WriteLine(name);
            for(opening=0;opening<2;opening++)
                for(int depth=4;depth<=7;depth++) Evaluate(gpu,name,depth,depth>=6);
            foreach(int code in new[]{16,17,19,21,22,23,25,26,27,33,34,35})
            {
                opening=code;
                var s=Start();
                string pos=code<20?$"半月接{Names[code-16]}":$"半月接圆月再{Names[(code-20)/4]}接{Names[(code-20)%4]}";
                Console.WriteLine($"  {pos} 我{s.A} 敌{s.B}");
                if(s.A.Hp*s.B.Hp==0)continue;
                Verify(gpu);
                Evaluate(gpu,pos,6,code==16);
                Evaluate(gpu,pos,7,code==16 || code==23);
            }
            for(opening=40;opening<=42;opening++)
            {
                var fourth=Start();
                Console.WriteLine($"对面12反删后我10接{Names[opening-39]} 我{fourth.A} 敌{fourth.B}");
                Verify(gpu);
                Evaluate(gpu,"反删后第5轮",6,true);
                Evaluate(gpu,"反删后第5轮",7);
            }
            for(opening=36;opening<=38;opening++)
            {
                var g=Start();
                Console.WriteLine($"10-14-12 对14-10-{Names[opening-35]} 我{g.A} 敌{g.B}");
                Verify(gpu);
                for(int d=4;d<=7;d++) Evaluate(gpu,"单删后",d,d==7);
            }
            for(int i=1;i<4;i++)for(int j=1;j<4;j++)
            {
                opening=2+(i-1)*4+j;
                var s=Start();
                Console.WriteLine($"  互圆月后{Names[i]}/{Names[j]} 我{s.A} 敌{s.B}");
                if(s.A.Hp*s.B.Hp==0) continue;
                Evaluate(gpu,name,6);
            }
        }
        hpB=438;
        for(opening=0;opening<=1;opening++)
        {
            foreach(int f in new[]{1,2,4,6,8,16})
            {
                flags=f;
                Evaluate(gpu,f switch {1=>"挡血月",2=>"天魔自伤穿盾",4=>"不复活",6=>"穿盾不复活",8=>"我同招后出",_=>"删空断招"},6);
            }
            flags=0;
            roll=0;Evaluate(gpu,"全低伤",6);roll=2;Evaluate(gpu,"全高伤",6);roll=1;
            wave=5;Evaluate(gpu,"重视后排波及",6);wave=0;
        }
        Console.WriteLine($"耗时{timer.Elapsed.TotalSeconds:F1}秒");
    }
}
