using MxClient.Core.Combat;
using static MirrorSearch;
using Board=MxClient.Core.Combat.DuelBoard;
using Pet=MxClient.Core.Combat.DuelPet;

internal sealed partial class DisMirror
{
    private int opening;
    private void Configure(CudaSearch gpu)
    {
        int flags=(reserveCost?1:0)|(missUnlocked?2:0)|(blockWeather?4:0)|(keepBonus?8:0)|
            (earlyCover?16:0)|(cancelOnEmpty?32:0);
        gpu.Configure([hp,attack,defense,magic,resist,order,(int)(roll*2),flags,(int)ppWeight,opening]);
    }
    private Board Position()
    {
        var s=Start();
        for(int i=0;i<Math.Min(opening,3);i++)
            s=Step(s,i==2 && opening>=4?Howl:i==0?Eat:Fang,i==0?Eat:Fang,order>0);
        if(opening>=5) s=Step(s,Eat,opening-5,order>0);
        return s;
    }
    private static uint Hash(in Pet p)
    {
        uint h=(uint)(p.Pp.A|(p.Pp.B<<8)|(p.Pp.C<<16)|(p.Pp.D<<24));
        foreach(int n in new[]{p.Hp,p.Sat,p.Attack,p.Guard,p.Lock,p.Marked?1:0,p.Repeat?1:0,p.Bonus?1:0,p.DodgeStage})
            h=unchecked(h*31u+(uint)n);
        return h;
    }
    private uint Replay(long key,int depth)
    {
        var s=Position();
        int status=0,last=0;
        for(int r=0;r<depth;r++)
        {
            int pair=(int)(key>>((order==0?5:4)*(depth-1-r)))&31;
            int i=(pair>>2)&3,j=pair&3;
            bool a=Has(s.A.Actions,i),b=Has(s.B.Actions,j);
            if (!a || !b) { status=!a?(!b?6:4):5; break; }
            s=Step(s,i,j,order==0?(pair&16)!=0:order>0);
            last=r+1;
            if(s.A.Hp*s.B.Hp==0) { status=s.A.Hp==0?2:1; break; }
            if(s.A.Actions*s.B.Actions==0) { status=3; break; }
        }
        return unchecked((Hash(s.A)*37u+Hash(s.B))*31u+(uint)(s.Weather+status*1234567+last));
    }
    private void Verify(CudaSearch gpu)
    {
        Configure(gpu);
        uint[] states=new uint[4096];
        for(int first=0;first<16;first++)
        {
            long key=first*(1L<<(order==0?25:20))+31488;
            gpu.Run(states,0,key,states.Length,6,0,0,true);
            for(int i=0;i<states.Length;i++) if(Replay(key+i,6)!=states[i])
                throw new InvalidOperationException($"迪斯 CPU/CUDA 终态不一致 order={order} opening={opening} key={key+i}");
        }
    }
    private void SolveGpu(CudaSearch gpu,string label,int depth,bool detail=false)
    {
        Configure(gpu);
        bool tied=order==0;
        int bits=tied?5:4;
        int partialDepth=Math.Min(depth-1,tied?4:5);
        int length=1<<(bits*partialDepth),groups=1<<(bits*(depth-partialDepth));
        var scores=new double[groups];
        double[][] policies=Enumerable.Range(0,groups).Select(_=>new double[4]).ToArray();
        // Keep only a few batches in flight, even when testing 4^8 x 4^8.
        var buffers=Enumerable.Range(0,6).Select(_=>new uint[length]).ToArray();
        Task[] jobs=Enumerable.Repeat(Task.CompletedTask,buffers.Length).ToArray();
        for(int i=0;i<groups;i++)
        {
            int index=i,slot=i%buffers.Length;
            jobs[slot].GetAwaiter().GetResult();
            var data=buffers[slot];
            gpu.Run(data,0,(long)i*length,length,depth,0,0);
            jobs[slot]=Task.Run(()=>scores[index]=CudaMatrix.Reduce(data,0,partialDepth,depth,policies[index],tied));
        }
        Task.WaitAll(jobs);
        // Prefix turns can already have forced continuations, KOs or no PP.
        // Reconstruct the small prefix using the same CPU state transitions.
        double[] policy=new double[4],matrix=new double[16];
        var root=Position();
        double value=Prefix(root,0,depth,policy);
        if(depth<=6 && (!tied || depth<=4))
        {
            double cpu=Value(root,depth,new double[4]);
            if(Math.Abs(cpu-value)>.001) throw new InvalidOperationException($"迪斯策略值不一致 {cpu} / {value}");
        }
        Console.WriteLine($"{label} 深{depth} {(long)groups*length:N0}对 {Plan(Names,policy)} 值{value:F1}");
        if(detail)
            for(int i=0;i<4;i++) Console.WriteLine("  "+Names[i]+" "+string.Join(" ",matrix.Skip(4*i).Take(4).Select(v=>v.ToString("F1"))));
        double Prefix(Board s,int key,int left,Span<double> pick)
        {
            if(s.A.Hp*s.B.Hp==0) return (s.A.Hp==0?-1:1)*(1600+left*10);
            if(left==partialDepth) return scores[key];
            int rows=s.A.Actions,cols=s.B.Actions;
            if(rows==0 || cols==0) return rows==cols?0:rows==0?-900:900;
            Span<double> m=stackalloc double[16],sub=stackalloc double[4];
            for(int i=0;i<4;i++) if(Has(rows,i))
                for(int j=0;j<4;j++) if(Has(cols,j))
                {
                    int k=(key<<bits)+i*4+j;
                    double v=Prefix(Step(s,i,j,order>0),k,left-1,sub);
                    if(tied) v=(v+Prefix(Step(s,i,j,true),k+16,left-1,sub))/2;
                    m[i*4+j]=v;
                }
            double result=Solve(m,rows,cols,pick);
            if(left==depth) m.CopyTo(matrix);
            return result;
        }
    }
    private void Exhaust()
    {
        using var gpu=new CudaSearch("DisSearch.cu");
        var timer=System.Diagnostics.Stopwatch.StartNew();
        Console.WriteLine("迪斯佩尔 勇敢204。行我列敌贪吃/巨口/呼啸/吞月。百分数是同步选招模型权重，不是胜率。");
        foreach (int o in new[]{-1,1,0})
        {
            order=o;opening=0;Verify(gpu);
            opening=2;Verify(gpu);
        }
        Console.WriteLine("CPU 与 CUDA 393,216 条终态哈希相同");
        foreach(int o in new[]{-1,1,0})
        {
            order=o;
            string name=o<0?"慢":o==0?"平":"快";
            for(opening=0;opening<=3;opening++)
            {
                string pos=opening switch {0=>"裸场",1=>"互贪后",2=>"互巨一次",_=>"互巨两次"};
                if(o==0)
                {
                    // At a tied midgame, condition on the observed past order.
                    // The default prefix uses our side last. Future ties are fresh.
                    SolveGpu(gpu,name+pos,4);
                    SolveGpu(gpu,name+pos,5,true);
                }
                else
                {
                    SolveGpu(gpu,name+pos,6,true);
                    SolveGpu(gpu,name+pos,7,true);
                }
            }
        }
        order=-1;
        for(opening=4;opening<=7;opening++)
        {
            string label="慢呼啸接巨口"+(opening==4?"":$"再贪吃接{Names[opening-5]}");
            var s=Position();
            Console.WriteLine($"起点{opening} 我{s.A} 对{s.B}");
            Verify(gpu);
            SolveGpu(gpu,label,6,true);
            SolveGpu(gpu,label,7,true);
        }
        opening=0;
        SolveGpu(gpu,"慢裸场",8,true);
        opening=2;
        SolveGpu(gpu,"慢互巨一次",8,true);
        void Compare(string name)
        {
            for(opening=1;opening<=3;opening++) SolveGpu(gpu,$"{name} 起点{opening}",6);
        }
        cancelOnEmpty=true; Compare("删空断招"); cancelOnEmpty=false;
        ppWeight=2;Compare("关键PP双倍权重");ppWeight=0;Compare("忽略PP余量");ppWeight=1;
        earlyCover=true;Compare("吞月轮初减伤");earlyCover=false;
        keepBonus=true;Compare("续段保留增威");keepBonus=false;
        roll=0;Compare("全低伤");roll=1;Compare("全高伤");roll=.5;
        blockWeather=true;Compare("挡血月");blockWeather=false;
        missUnlocked=true;opening=0;SolveGpu(gpu,"未锁巨口落空",6);missUnlocked=false;
        hp=670;attack+=30;defense+=60;resist+=40;Compare("高耐");
        Console.WriteLine($"耗时{timer.Elapsed.TotalSeconds:F1}秒");
    }
}
