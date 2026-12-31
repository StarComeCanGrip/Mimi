using MxClient.Core.Combat;
using Board=MxClient.Core.Combat.DuelBoard;
using Pet=MxClient.Core.Combat.DuelPet;

internal sealed partial class VeilMirror
{
    private static uint Hash(in Pet p)
    {
        uint h=(uint)(p.Pp.A|(p.Pp.B<<8)|(p.Pp.C<<16)|(p.Pp.D<<24));
        foreach(int n in new[]{p.Hp,p.Attack,p.Defense,p.Speed,p.Magic,p.Resist,p.Aim,p.DodgeStage,
            p.Guard,p.Uses,p.Marks,p.Reverse,p.Splash,p.Expel?1:0}) h=unchecked(h*31u+(uint)n);
        return h;
    }
    private void Setup(CudaSearch gpu) => gpu.Configure([hp,attack,defense,speed,enemySpeed,(int)(crit*100),
        (int)(roll*2),noReverse?1:0,forcedMask,noMoon?1:0]);
    private static (int,int) Draw(int n) => n<4?(n/2,n%2):(1+n/4,n%4);
    private uint Replay(long key,int depth,int scenario,int mode,bool write=false)
    {
        var s=Start();
        int status=0,last=0;
        for (int r=0;r<depth;r++)
        {
            int i,j,x,y;
            if (mode==1)
            {
                if (r==0) { i=j=0;x=scenario>>1;y=scenario&1; }
                else { int n=(int)(key%48);key/=48;i=3;x=n/12;(j,y)=Draw(n%12); }
            }
            else if (mode==3)
            {
                int n=(int)(key%144);key/=144;(i,x)=Draw(n/12);(j,y)=Draw(n%12);
            }
            else
            {
                int n=(int)((key>>(4*(depth-1-r)))&15);
                i=n>>2;j=n&3;
                x=i<2?(scenario>>1)&1:(scenario>>2)&3;
                y=j<2?scenario&1:(scenario>>4)&3;
            }
            if (s.A.Pp[i]==0 || s.B.Pp[j]==0)
            {
                status=s.A.Pp[i]==0?(s.B.Pp[j]==0?6:4):5;
                if(write) Console.WriteLine($"  断招{status}");
                break;
            }
            last=r+1;
            s=Step(s,i,j,x,y,(scenario&64)==0);
            if(write) Console.WriteLine($"  R{last} {Names[i]}{x}/{Names[j]}{y} 我{Show(s.A)} 敌{Show(s.B)}");
            if (s.A.Hp==0 || s.B.Hp==0) { status=s.A.Hp==0?2:1;break; }
            if (s.A.Expel || s.B.Expel) { status=3;break; }
        }
        return unchecked((Hash(s.A)*37u+Hash(s.B))*31u+(uint)(s.Weather+status*1234567+last));
    }
    private void Verify(CudaSearch gpu,int depth,int scenario,int mode,long start)
    {
        uint[] output=new uint[4096];
        gpu.Run(output,0,start,output.Length,depth,scenario,mode,true);
        for(int i=0;i<output.Length;i++)
        {
            uint expected=Replay(start+i,depth,scenario,mode);
            if (output[i]!=expected)
            {
                Replay(start+i,depth,scenario,mode,true);
                throw new InvalidOperationException($"GPU分支不一致 {mode} {scenario} {start+i} 预期{expected} 实际{output[i]}");
            }
        }
    }
    private void Exhaust(int depth)
    {
        if(depth is <3 or >6) throw new ArgumentOutOfRangeException(nameof(depth));
        using var gpu=new CudaSearch();
        Setup(gpu);
        foreach(int sc in new[]{0,1,2,3,21,42,63,64}) Verify(gpu,6,sc,0,11986080);
        for(int sc=0;sc<4;sc++) Verify(gpu,6,sc,1,121996835);
        Verify(gpu,5,0,3,1200000001);
        Console.WriteLine("CPU 与 CUDA 53,248 条终态哈希一致");
        BranchChecks();
        Search(gpu,depth);
    }
    private static string Counts(long[] n) => $"双方在场{n[0]} 敌倒{n[1]} 我倒{n[2]} 驱逐{n[3]} 我断{n[4]} 敌断{n[5]} 双断{n[6]}";
    private void Matrix(CudaSearch gpu,int depth,int sc,uint[] output,string label)
    {
        for(int offset=0;offset<output.Length;offset+=CudaSearch.Batch)
            gpu.Run(output,offset,offset,Math.Min(output.Length-offset,CudaSearch.Batch),depth,sc,0);
        // Reduce independent subtrees on the CPU. Results where PP ran out
        // are removed at the first illegal node, not scored as losses.
        var m=new double[16];
        var policies=Enumerable.Range(0,16).Select(_=>new double[4]).ToArray();
        Parallel.For(0,16,new ParallelOptions{MaxDegreeOfParallelism=8},i=>
            m[i]=CudaMatrix.Reduce(output,i*(output.Length/16),depth-1,depth,policies[i]));
        double[] policy=new double[4];
        double value=FourMoveGame.Equilibrium(m,policy);
        Console.WriteLine($"{label} 场景{sc} {output.Length:N0}对 开局{MirrorSearch.Plan(Names,policy)} 分{value:F1} 互囚后{MirrorSearch.Plan(Names,policies[0])}");
        long[] n=new long[7];
        long witness=-1;
        for(int j=0;j<1<<(2*(depth-1));j++)
        {
            int key=0;
            for(int r=depth-2;r>=0;r--) key=key*16+12+((j>>(2*r))&3);
            int status=(int)(output[key]>>24);
            n[status]++;
            if (status==2 && witness<0) witness=key;
        }
        Console.WriteLine("  互囚后固定独妙 "+Counts(n));
        if (witness>=0 && sc<=3) Replay(witness,depth,sc,0,true);
    }
    private void Histogram(CudaSearch gpu,int depth,int scenario,int mode,string label)
    {
        long total=mode==1?(long)Math.Pow(48,depth-1):(long)Math.Pow(144,depth);
        uint[] batch=new uint[136];
        long[] count=new long[128],witness=Enumerable.Repeat(-1L,8).ToArray();
        for(long k=0;k<total;k+=CudaSearch.Batch)
        {
            gpu.Run(batch,0,k,(int)Math.Min(total-k,CudaSearch.Batch),depth,scenario,mode);
            for(int i=0;i<count.Length;i++) count[i]+=batch[i];
            for(int i=0;i<7;i++) if(witness[i]<0 && batch[i]>0) witness[i]=k+batch[128+i];
        }
        if (count.Take(7).Sum()!=total) throw new InvalidOperationException("GPU 统计未覆盖所有路线");
        Console.WriteLine($"{label} 场景{scenario} 深{depth} {total:N0}条 "+Counts(count));
        if (mode!=1) return;
        for(int r=1;r<=depth;r++) if (count[8+r*8+2]+count[8+r*8+1]>0)
            Console.WriteLine($"  R{r}敌倒{count[8+r*8+1]} 我倒{count[8+r*8+2]}");
        if (witness[2]>=0)
        {
            Console.WriteLine($"  败例编号 {witness[2]}");
            Replay(witness[2],depth,scenario,mode,true);
        }
    }
    private void Search(CudaSearch gpu,int depth)
    {
        var timer=System.Diagnostics.Stopwatch.StartNew();
        uint[] output=new uint[1<<(4*depth)];
        Console.WriteLine("固定抽取场景。恶魔每轮按雾雾/雾剑/剑雾/剑剑，机械回补0囚1骸2烙3独。重复终局按剩余招序展开，断招在求解前排除。");
        for(int mechanical=0;mechanical<16;mechanical++)
            for(int mark=0;mark<4;mark++)
                Matrix(gpu,depth,4*mechanical+mark,output,$"机械我回{mechanical%4}敌回{mechanical/4} 标记{mark}");
        Console.WriteLine($"双边全招序耗时{timer.Elapsed.TotalSeconds:F1}秒");
        Console.WriteLine("每轮独立枚举恶魔两档、机械四槽，降项采用代表组合。仅计路径覆盖，不作胜率。");
        for(int mark=0;mark<4;mark++) Histogram(gpu,depth,mark,1,"囚后固定独妙");
        Histogram(gpu,Math.Min(depth,4),0,3,"全招序含每轮抽取");
        if (depth==6) Rollout(gpu);
        Console.WriteLine($"总耗时{timer.Elapsed.TotalSeconds:F1}秒");
    }
    // Post-order reduction of a full four-round chance tree. Each of 12
    // choices per player encodes a move with its own independent talent roll.
    // Average within that move pair BEFORE solving simultaneous actions.
    private static int SlotOf(int code) => code<4?code>>1:1+(code>>2);
    private static double Expected(ReadOnlySpan<double> branches,Span<double> policy,Span<double> values,int rows=15,int cols=15)
    {
        values.Clear();
        for(int i=0;i<12;i++)
            for(int j=0;j<12;j++) values[4*SlotOf(i)+SlotOf(j)]+=branches[12*i+j];
        for(int n=0;n<16;n++) values[n]/=(n<8?2:4)*((n&3)<2?2:4);
        return MirrorSearch.Solve(values,rows,cols,policy);
    }
    private static double Collapse(uint[] leaves,int offset,int depth,Span<double> policy,Span<double> values)
    {
        Span<double> branches=stackalloc double[144],sub=stackalloc double[4],matrix=stackalloc double[16];
        int stride=depth==1?1:depth==2?144:20736;
        int rows=15,cols=15;
        for(int n=0;n<144;n++)
        {
            int k=offset+stride*n;
            uint leaf=leaves[k];
            if(depth==1 && (leaf>>24)>=4)
            {
                int status=(int)(leaf>>24);
                if(status is 4 or 6) rows&=~(1<<SlotOf(n/12));
                if(status is 5 or 6) cols&=~(1<<SlotOf(n%12));
                branches[n]=0;
                continue;
            }
            branches[n]=depth==1?((int)(leaf&65535)-32768)/5.0:Collapse(leaves,k,depth-1,sub,matrix);
        }
        if (rows==0 || cols==0) return rows==cols?0:rows==0?-900:900;
        return Expected(branches,policy,values,rows,cols);
    }
    private void Chance(CudaSearch gpu,int opening,int rounds,string label)
    {
        int size=rounds==4?144*144*144:144*144;
        int sc=opening+1;
        uint[][] buffers=Enumerable.Range(0,4).Select(_=>new uint[size]).ToArray();
        Task[] tasks=Enumerable.Repeat(Task.CompletedTask,4).ToArray();
        double[] branches=new double[144],policy=new double[4],m=new double[16];
        for(int i=0;i<144;i++)
        {
            int slot=i%4,branch=i;
            tasks[slot].GetAwaiter().GetResult();
            var data=buffers[slot];
            for(int j=0;j<size;j+=CudaSearch.Batch)
                gpu.Run(data,j,(long)i*size+j,Math.Min(CudaSearch.Batch,size-j),rounds,sc,4);
            tasks[slot]=Task.Run(()=>branches[branch]=Collapse(data,0,rounds-1,new double[4],new double[16]));
        }
        Task.WaitAll(tasks);
        double v=Expected(branches,policy,m);
        Console.WriteLine($"独立抽取 {label} 起点{opening} 后续{rounds}轮 {MirrorSearch.Plan(Names,policy)} 值{v:F1}");
        for(int i=0;i<4;i++) Console.WriteLine($"  {Names[i]} {string.Join(" ",m.Skip(i*4).Take(4).Select(x=>x.ToString("F1")))}");
        if (rounds==3)
        {
            var s=opening<0?Start():Step(Start(),0,0,opening/2,opening%2);
            double cpu=Value(s,rounds,new double[4]);
            if (Math.Abs(cpu-v)>.01) throw new InvalidOperationException($"三轮求解不一致 {cpu} / {v}");
        }
    }
    private void Rollout(CudaSearch gpu)
    {
        Console.WriteLine("独立抽取矩阵，-1为裸场，0雾雾 1雾剑 2剑雾 3剑剑。行我列敌依次囚界、骸灵、烙轨、独妙。");
        for(int sc=-1;sc<4;sc++) Chance(gpu,sc,3,"CPU复核");
        for(int sc=-1;sc<4;sc++) Chance(gpu,sc,4,"基准");
        foreach(int sc in new[]{0,1,2,3})
        {
            forcedMask=23; Setup(gpu); Chance(gpu,sc,4,"必降项取物攻物防魔攻速度");
            forcedMask=0;
            crit=1.5; Setup(gpu); Chance(gpu,sc,4,"暴击1.5");
            crit=2;
        }
        Setup(gpu);
    }
    // Enumerate the complete proc set at the turn where both choose Branch.
    // Independent masks matter because a speed drop can flip who heals last.
    private void BranchChecks()
    {
        int[] masks=Enumerable.Range(1,127).Where(v=>System.Numerics.BitOperations.PopCount((uint)v) is >=2 and <=4).ToArray();
        var draws=new List<(int slot,int mask)>{(0,0),(2,0)};
        foreach (int x in new[]{1,3}) foreach(int mask in masks) draws.Add((x,mask));
        for(int mark=0;mark<4;mark++)
        {
            var g=Step(Start(),Guard,Guard,mark/2,mark%2);
            int faster=0,won=0,dead=0,healed=0,reset=0,stayed=0;
            foreach (var x in draws) foreach(var y in draws)
            {
                var s=Step(g,Branch,Branch,x.slot,y.slot,true,x.mask,y.mask);
                bool flip=Order(s,Branch,Branch,0,0)>0;
                if (flip) faster++;
                var next=Step(s,Branch,Branch,0,0);
                if (next.B.Hp==0) won++;
                if (next.A.Hp==0) dead++;
                if (next.A.Hp>0 && next.B.Hp>0 && next.B.Reverse>0) stayed++;
                if (Step(s,Branch,Guard,0,0).B.Hp==0) healed++;
                if (Step(s,Branch,Chain,0,0).B.Hp==0) reset++;
            }
            Console.WriteLine($"双独妙 标记{mark} 每侧{draws.Count}个回补降项结果 共{draws.Count*draws.Count} 反超{faster} 续互独敌倒{won} 我倒{dead} 双存且续压{stayed} 对面改雾囚倒{healed} 改烙倒{reset}");
        }
        foreach(int j in new[]{Guard,Pierce,Chain,Branch})
        {
            var s=Step(Start(),Guard,Guard,1,0);
            Console.WriteLine($"我剑敌雾，固定回囚，对手反复{Names[j]}");
            for(int r=2;r<=8 && s.A.Hp*s.B.Hp>0 && !s.A.Expel && !s.B.Expel && s.A.Pp.D>0 && s.B.Pp[j]>0;r++)
            {
                s=Step(s,Branch,j,0,0);
                Console.WriteLine($"  R{r} 我{Show(s.A)} 敌{Show(s.B)}");
            }
        }
    }
}
