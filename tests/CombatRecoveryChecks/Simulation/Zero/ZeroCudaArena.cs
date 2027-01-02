using System.Diagnostics;
using System.Runtime.InteropServices;
using MxClient.Core.Combat;

internal sealed partial class ZeroTrial
{
    // Simultaneous moves: raw arm means can compare different mixes of replies.
    // Keep the pair table at the root only. Both players use the same completed
    // simulations and neither sees the other's current choice.
    private sealed class ReplyTable(Node root)
    {
        private readonly (double Sum,int Count)[] cells=new (double,int)[root.A.Length*root.B.Length];

        public void Record(Arm a,Arm b,double value)
        {
            ref var cell=ref cells[Array.IndexOf(root.A,a)*root.B.Length+Array.IndexOf(root.B,b)];
            cell.Sum+=value;
            cell.Count++;
        }

        public double Mean(bool mine,int index)
        {
            var arm=(mine?root.A:root.B)[index];
            if(arm.Visits==0)return 0;
            double fallback=arm.Sum/arm.Visits;
            var replies=mine?root.B:root.A;
            double total=0;
            for(int j=0;j<replies.Length;j++)
            {
                var cell=cells[mine?index*root.B.Length+j:j*root.B.Length+index];
                // Unsampled combinations have no evidence of an interaction.
                double value=cell.Count==0?fallback:(mine?cell.Sum:-cell.Sum)/cell.Count;
                total+=replies[j].Visits*value;
            }
            return total/root.Visits;
        }
    }
    private static Arm PickReply(Arm[] arms,int visits,Random rng,ReplyTable replies,bool mine=true)
    {
        double best=double.NegativeInfinity,scale=1.65*Math.Sqrt(1+visits);
        Arm? pick=null;
        int ties=0;
        for(int i=0;i<arms.Length;i++)
        {
            var arm=arms[i];
            double q=replies.Mean(mine,i);
            double score=q+scale*arm.Prior/(1+arm.Visits);
            if(score>best) {best=score;pick=arm;ties=1;}
            else if(score==best && rng.Next(++ties)==0) pick=arm;
        }
        return pick!;
    }

    // Preserve the file's ordered vocabulary and vector. Reorder only the dense
    // matrices so adjacent GPU lanes load adjacent weights.
    private static float[] PackNetwork(string path,ZeroTrial engine)
    {
        byte[] bytes=File.ReadAllBytes(path);
        var meta=MemoryMarshal.Cast<byte,int>(bytes.AsSpan());
        var data=MemoryMarshal.Cast<byte,float>(bytes.AsSpan()).ToArray();
        int version=meta[0]-0x5a455230,width=meta[1],n=meta[2];
        if(version is <1 or >10 || width!=engine.Width || n!=engine.Actions ||
           !meta.Slice(3,n).SequenceEqual(engine.ids))throw new InvalidDataException("CUDA model header");
        int h=meta[n+3],depth=version==1?1:meta[n+4],cursor=n+(version==1?4:5);
        void Matrix(int rows,int cols)
        {
            var w=data.AsSpan(cursor,checked(rows*cols));
            var original=w.ToArray();
            for(int i=0;i<rows;i++)
            for(int j=0;j<cols;j++)w[j*rows+i]=original[i*cols+j];
            cursor+=rows*(cols+1);
        }
        Matrix(h,width);
        for(int k=1;k<depth;k++)Matrix(h,h);
        Matrix(n+1,h);
        if(version>=3)
        {
            cursor+=n*9;
            Matrix(16,61);
            Matrix(32,h+(version>=5?144:version==4?112:64));
            Matrix(n+1,32);
            if(version>=4)Matrix(8,32);
            if(version>=6)cursor+=2*8*16+16*16+1;
            if(version>=7)cursor+=(2*8+32)*16;
            if(version>=8)
            {
                // The packed copy uses the vocabulary for a count and per-slot offsets.
                var columns=Network.ActionColumns(engine.ids);
                var packed=MemoryMarshal.Cast<float,int>(data.AsSpan(3,n));
                packed[0]=columns.Length/4;
                columns.CopyTo(packed[1..]);
                Matrix(16,40+columns.Length*3/4);
                cursor+=16;
                cursor+=version switch {9=>2160,10=>7808,_=>0}; // row-major attention weights
            }
        }
        if(cursor+width+(version>=3?TeamWidth:0)+n+1!=data.Length)
            throw new InvalidDataException("CUDA model length");
        return data;
    }

    // Each lane pauses on a single unexpanded node. No virtual loss, changed
    // random stream or out-of-order backups within the same search tree.
    private sealed class Leaf
    {
        public ZeroTrial Engine=null!;
        public ZeroTrial? RightEngine;
        public BattleSimulation Position=null!;
        public Node Result=null!;
        public int Move,Visits,BaseMove;
        public int Deepest;
        public long DepthSum;
        public int Row;

        public void EncodeRow(Span<float> row,bool mine,int offset)
        {
            row[0]=BitConverter.Int32BitsToSingle(offset);
            var engine=mine?Engine:RightEngine??Engine;
            engine.Encode(Position.State,mine,row.Slice(1,engine.Width),simulation:Position);
            engine.EncodeTeams(Position.State,mine,row.Slice(1+engine.Width,TeamWidth));
        }

        public void Finish(ReadOnlySpan<float> left,ReadOnlySpan<float> right)
        {
            var state=Position.State;
            int n=Engine.Actions;
            var rival=RightEngine??Engine;
            Result=new Node(Engine.PolicyArms(state,true,Position.LegalActions(true),left),
                rival.PolicyArms(state,false,Position.LegalActions(false),right),
                .5*(Math.Tanh(left[n])-Math.Tanh(right[rival.Actions])));
        }
    }

    private IEnumerable<Leaf> SearchCuda(Leaf leaf,Frame probe,BattleSimulation actual,
        bool left,int visits,Random rng,bool compareReplies=false,bool allowPartial=false,bool adaptive=false,bool both=false,
        int factor=AdaptiveTree.MaxFactor)
    {
        leaf.Engine=this;
        leaf.Position=actual;
        leaf.Deepest=0;
        leaf.DepthSum=0;
        yield return leaf;
        var root=leaf.Result;
        var replies=compareReplies && root.A.Length>1 && root.B.Length>1?new ReplyTable(root):null;
        var tree=adaptive ? new AdaptiveTree(visits,left,both,factor) : null;
        var path=new (Node Node,Arm A,Arm B)[adaptive?AdaptiveTree.MaxDepth:SearchDepth];
        for(int i=0;tree?.Continue(root) ?? (i<visits);i++)
        {
            probe.Sim.ResetSearchFrame(actual);
            int turn=actual.SimulatedTurns,depth=0;
            var node=root;
            double value;
            while(true)
            {
                var table=depth==0?replies:null;
                var (a,b)=tree?.Select(node,depth,rng) ?? (table==null?Pick(node.A,node.Visits,rng):PickReply(node.A,node.Visits,rng,table),
                    table==null?Pick(node.B,node.Visits,rng):PickReply(node.B,node.Visits,rng,table,false));
                path[depth++]=(node,a,b);
                long chance;
                try { chance=probe.Play(a.Move,b.Move,ref turn,rng,catalog,allowUnknown:allowPartial,searching:true); }
                catch (ArgumentException e)
                {
                    var s=probe.Sim.State;
                    string Describe(bool mine,Arm[] arms)=>string.Join(",",arms.Select(x=>x.Move))+" => "+
                        string.Join(",",probe.Sim.LegalActions(mine));
                    throw new InvalidDataException($"turn {turn} visit {i} depth {depth}, {s.MyActive!.Id}#{s.MyActiveIndex} vs {s.RivalActive!.Id}#{s.RivalActiveIndex}, actions {a.Move}/{b.Move}, " +
                        $"A {Describe(true,node.A)} B {Describe(false,node.B)}",e);
                }
                if(allowPartial && (probe.Sim.Unresolved || probe.Sim.AppliedPartial))root.LimitedVisits++;
                if(allowPartial && probe.Sim.Unresolved){value=node.Estimate;break;}
                if(allowPartial && probe.Sim.AppliedPartial)
                {
                    leaf.Position=probe.Sim;
                    yield return leaf;
                    value=leaf.Result.Estimate;
                    break;
                }
                if(probe.Sim.Unresolved || probe.Sim.AppliedPartial)
                    throw new InvalidDataException("incomplete CUDA arena simulation");
                if(Done(probe.Sim.State,out int score)){value=score;break;}
                var key=ChildKey(probe,a.Move,b.Move,chance);
                node.Next??=new();
                if(!node.Next.TryGetValue(key,out var child))
                {
                    leaf.Position=probe.Sim;
                    yield return leaf;
                    node.Next.Add(key,leaf.Result);
                    value=leaf.Result.Estimate;
                    break;
                }
                if(depth==(tree?.DepthLimit??SearchDepth)){value=child.Estimate;break;}
                node=child;
            }
            tree?.ObserveDepth(depth);
            leaf.Deepest=Math.Max(leaf.Deepest,depth);
            leaf.DepthSum+=depth;
            while(depth>0)
            {
                var (parent,a,b)=path[--depth];
                if(depth==0)replies?.Record(a,b,value);
                if(depth==0)tree?.Record(root,a,b,value);
                a.Sum+=value; b.Sum-=value;
                a.Visits++; b.Visits++; parent.Visits++;
            }
        }
        if(root.Visits<visits || root.Visits>visits*(adaptive?AdaptiveTree.MaxFactor:1))
            throw new InvalidDataException("incomplete CUDA search");
        leaf.Visits=root.Visits;
        leaf.Move=tree is {CompletedVisits:>0}?tree.Committed:Choose(left?root.A:root.B);
        leaf.BaseMove=tree is {CompletedVisits:>0}?tree.BaseMove:leaf.Move;
    }

    private sealed record GpuRun(int Batches,long Rows,int MaxBatch,double Seconds,float ReferenceError);

    private GpuRun BatchArena(string firstFile,string secondFile,ZeroTrial other,int games,
        Func<int,IEnumerable<Leaf>> play)
    {
        int capacity=Math.Min(256,games);
        int stride=1+Math.Max(Width,other.Width)+TeamWidth,outputs=Math.Max(Actions,other.Actions)+1;
        if(capacity<=0 || 2*capacity*outputs>CudaSearch.Batch)throw new InvalidDataException("CUDA batch size");
        var first=PackNetwork(firstFile,this);
        var second=PackNetwork(secondFile,other);
        bool sharedEncoding=Width==other.Width && ids.AsSpan().SequenceEqual(other.ids);
        var rows=new float[2*capacity*stride];
        var predictions=new float[2*capacity*outputs];
        using var cuda=new CudaSearch("ZeroBatchSearch.cu");
        cuda.LoadNetworks([..first,..second],rows.Length);
        // Compare both networks to their serialized PyTorch vectors before any game.
        float CheckVector(float[] model,int offset)
        {
            int n=BitConverter.SingleToInt32Bits(model[2])+1;
            int len=BitConverter.SingleToInt32Bits(model[1])+
                (BitConverter.SingleToInt32Bits(model[0])>=0x5a455233?TeamWidth:0);
            rows[0]=BitConverter.Int32BitsToSingle(offset);
            model.AsSpan(model.Length-len-n,len).CopyTo(rows.AsSpan(1));
            cuda.PredictBatch(rows,predictions,1,stride,outputs);
            float delta=0;
            for(int j=0;j<n;j++)delta=Math.Max(delta,Math.Abs(predictions[j]-model[model.Length-n+j]));
            if(!(delta<1e-4f))throw new InvalidDataException($"CUDA model check failed {delta}");
            return delta;
        }
        float error=Math.Max(CheckVector(first,0),CheckVector(second,first.Length));
        Console.WriteLine($"CUDA PyTorch max error {error:g3}, {capacity} games in flight");
        var lanes=new IEnumerator<Leaf>?[capacity];
        var options=new ParallelOptions{MaxDegreeOfParallelism=Math.Clamp(Environment.ProcessorCount-2,1,12)};
        int next=-1,batches=0,peak=0;
        long total=0;
        var clock=Stopwatch.StartNew();
        try
        {
            while(true)
            {
                int pending=0;
                Parallel.For(0,capacity,options,j=>{
                    var lane=lanes[j];
                    if(lane!=null)
                    {
                        var last=lane.Current;
                        last.Finish(predictions.AsSpan(last.Row*outputs,outputs),predictions.AsSpan((last.Row+1)*outputs,outputs));
                    }
                    else if(Volatile.Read(ref next)>=games-1)return;
                    while(lane==null || !lane.MoveNext())
                    {
                        lane?.Dispose();
                        lanes[j]=null;
                        int index=Interlocked.Increment(ref next);
                        if(index>=games)return;
                        lane=lanes[j]=play(index).GetEnumerator();
                    }
                    var req=lane.Current;
                    int offset=req.Engine==this?0:first.Length;
                    int row=req.Row=Interlocked.Add(ref pending,2)-2;
                    var left=rows.AsSpan(row*stride,stride);
                    var right=rows.AsSpan((row+1)*stride,stride);
                    req.EncodeRow(left,true,offset);
                    int rightOffset=(req.RightEngine??req.Engine)==this?0:first.Length;
                    if(!sharedEncoding && req.RightEngine!=null && req.RightEngine!=req.Engine)
                    {
                        req.EncodeRow(right,false,rightOffset);
                        return;
                    }
                    // Same features from opposite seats. Preserve both model offsets
                    // and the four global features, swap side and team blocks.
                    right[0]=BitConverter.Int32BitsToSingle(rightOffset);
                    left.Slice(1,4).CopyTo(right[1..]);
                    int side=(req.Engine.Width-4)/2,team=1+req.Engine.Width;
                    left.Slice(5,side).CopyTo(right[(5+side)..]);
                    left.Slice(5+side,side).CopyTo(right[5..]);
                    left.Slice(team,TeamWidth/2).CopyTo(right[(team+TeamWidth/2)..]);
                    left.Slice(team+TeamWidth/2,TeamWidth/2).CopyTo(right[team..]);
                });
                if(pending==0)break;
                cuda.PredictBatch(rows,predictions,pending,stride,outputs);
                batches++;
                peak=Math.Max(peak,pending);
                total+=pending;
            }
        }
        finally { foreach(var lane in lanes)lane?.Dispose(); }
        if(total==0)throw new InvalidDataException("arena produced no network decisions");
        Console.WriteLine($"CUDA {total} positions in {batches} batches, {clock.Elapsed.TotalSeconds:F2}s");
        return new(batches,total,peak,clock.Elapsed.TotalSeconds,error);
    }
}
