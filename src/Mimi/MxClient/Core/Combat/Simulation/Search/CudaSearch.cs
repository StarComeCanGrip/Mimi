using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace MxClient.Core.Combat;

// Optional CUDA backend. NVRTC compiles in memory. No system changes,
// no native dependencies for the ordinary CPU simulator.
internal sealed class CudaSearch : IDisposable
{
    private const string Driver="nvcuda.dll", Compiler="nvrtc64_120_0.dll";
    [DllImport(Driver)] private static extern int cuInit(uint flags);
    [DllImport(Driver)] private static extern int cuDeviceGet(out int device,int ordinal);
    [DllImport(Driver)] private static extern int cuDeviceGetName(StringBuilder text,int count,int device);
    [DllImport(Driver)] private static extern int cuDevicePrimaryCtxRetain(out nint context,int device);
    [DllImport(Driver)] private static extern int cuDevicePrimaryCtxRelease_v2(int device);
    [DllImport(Driver)] private static extern int cuCtxPushCurrent_v2(nint context);
    [DllImport(Driver)] private static extern int cuCtxPopCurrent_v2(out nint context);
    [DllImport(Driver)] private static extern int cuModuleLoadData(out nint module,byte[] image);
    [DllImport(Driver)] private static extern int cuModuleUnload(nint module);
    [DllImport(Driver)] private static extern int cuModuleGetFunction(out nint fn,nint module,string name);
    [DllImport(Driver)] private static extern int cuMemAlloc_v2(out ulong ptr,nuint bytes);
    [DllImport(Driver)] private static extern int cuMemFree_v2(ulong ptr);
    [DllImport(Driver)] private static extern int cuMemcpyHtoD_v2(ulong dest,int[] src,nuint bytes);
    [DllImport(Driver)] private static extern int cuMemcpyDtoH_v2(nint dest,ulong src,nuint bytes);
    [DllImport(Driver)] private static extern int cuMemsetD32_v2(ulong dest,uint value,nuint count);
    [DllImport(Driver)] private static extern int cuLaunchKernel(nint fn,uint gx,uint gy,uint gz,uint bx,uint by,uint bz,
        uint shared,nint stream,nint[] arguments,nint extra);
    [DllImport(Compiler)] private static extern int nvrtcCreateProgram(out nint p,string code,string name,int n,nint headers,nint names);
    [DllImport(Compiler)] private static extern int nvrtcCompileProgram(nint p,int count,string[] options);
    [DllImport(Compiler)] private static extern int nvrtcGetProgramLogSize(nint p,out nuint size);
    [DllImport(Compiler)] private static extern int nvrtcGetProgramLog(nint p,[Out]byte[] log);
    [DllImport(Compiler)] private static extern int nvrtcGetPTXSize(nint p,out nuint size);
    [DllImport(Compiler)] private static extern int nvrtcGetPTX(nint p,[Out]byte[] data);
    [DllImport(Compiler)] private static extern int nvrtcDestroyProgram(ref nint p);
    private int device;
    private nint context,module,fn;
    private ulong config,output;
    private ulong treeInput,weights;
    private int networkCapacity;
    [DllImport(Driver,EntryPoint="cuMemcpyHtoD_v2")]
    private static extern int UploadFloats(ulong dest,float[] src,nuint bytes);
    // Offline neural arena. Keep both networks resident across all search steps.
    internal void LoadNetworks(float[] packed,int capacity)
    {
        if(weights!=0 || treeInput!=0 || capacity<=0 || packed.Length==0)throw new InvalidOperationException();
        networkCapacity=capacity;
        Check(cuMemAlloc_v2(out weights,checked((nuint)packed.Length*4)));
        Check(UploadFloats(weights,packed,(nuint)packed.Length*4));
        Check(cuMemAlloc_v2(out treeInput,checked((nuint)capacity*4)));
    }
    internal unsafe void PredictBatch(float[] rows,float[] result,int count,int stride,int outputs)
    {
        int n=checked(count*stride),m=checked(count*outputs);
        if(weights==0 || count<1 || stride<=0 || outputs<=0 || n>networkCapacity || n>rows.Length ||
            m>Batch || m>result.Length)throw new ArgumentOutOfRangeException(nameof(count));
        Check(UploadFloats(treeInput,rows,(nuint)n*4));
        ulong* args=stackalloc ulong[]{weights,treeInput,output,(ulong)stride,(ulong)outputs};
        nint[] addresses=[(nint)args,(nint)(args+1),(nint)(args+2),(nint)(args+3),(nint)(args+4)];
        Check(cuLaunchKernel(fn,(uint)count,1,1,256,1,1,0,0,addresses,0));
        fixed(float* dest=result)Check(cuMemcpyDtoH_v2((nint)dest,output,(nuint)m*4));
    }
    private nint treeFn;
    private bool pushed;
    // Keep one idle primary-context reference across adjacent decisions.
    // Each search still owns its push/pop pair, module and device buffers.
    private static readonly object warmLock=new();
    private static nint idleContext;
    private static int idleDevice;
    private static long releaseAt;
    private static readonly System.Threading.Timer cooldown=new(_=>
    {
        lock(warmLock)
        {
            if(idleContext==0) return;
            long remaining=releaseAt-Environment.TickCount64;
            if(remaining>0)
            {
                cooldown!.Change((int)remaining,System.Threading.Timeout.Infinite);
                return;
            }
            cuDevicePrimaryCtxRelease_v2(idleDevice);
            idleContext=0;
        }
    });
    private readonly bool treeSearch;

    private void AcquireContext()
    {
        if(treeSearch) lock(warmLock)
        {
            if(idleContext!=0 && device==idleDevice)
            {
                context=idleContext;
                idleContext=0;
                return;
            }
        }
        Check(cuDevicePrimaryCtxRetain(out context,device));
    }

    private void ReleaseContext()
    {
        if(treeSearch && module!=0 && output!=0) lock(warmLock)
        {
            if(idleContext==0)
            {
                idleContext=context;
                idleDevice=device;
                releaseAt=Environment.TickCount64+30000;
                cooldown.Change(30000,System.Threading.Timeout.Infinite);
                return;
            }
        }
        cuDevicePrimaryCtxRelease_v2(device);
    }
    private static void Check(int error,[System.Runtime.CompilerServices.CallerArgumentExpression("error")]string? operation=null)
    {
        if (error!=0) throw new InvalidOperationException($"CUDA {operation} 返回 {error}");
    }
    private static byte[] Compile(string source,string file)
    {
        Check(nvrtcCreateProgram(out var p,source,file,0,0,0));
        try
        {
            int result=nvrtcCompileProgram(p,3,["--std=c++17","--gpu-architecture=compute_75","--fmad=false"]);
            Check(nvrtcGetProgramLogSize(p,out var n));
            byte[] log=new byte[n]; Check(nvrtcGetProgramLog(p,log));
            if (n>1) Console.WriteLine(Encoding.UTF8.GetString(log).TrimEnd('\0'));
            Check(result);
            Check(nvrtcGetPTXSize(p,out var size));
            byte[] code=new byte[size]; Check(nvrtcGetPTX(p,code));
            return code;
        }
        finally { nvrtcDestroyProgram(ref p); }
    }

    private static readonly Lazy<byte[]> TreeCode = new(() =>
    {
        using var stream=typeof(CudaSearch).Assembly.GetManifestResourceStream("Mimi.TreeSearch.cu")
            ?? throw new InvalidOperationException("缺少 CUDA 内核");
        using var reader=new StreamReader(stream);
        return Compile(reader.ReadToEnd(),"PoisonTreeSearch.cu");
    });
    internal const int Batch=1<<20;
    internal CudaSearch(string file="VeilSearch.cu")
    {
        try
        {
            Check(cuInit(0)); Check(cuDeviceGet(out device,0));
            var name=new StringBuilder(128); Check(cuDeviceGetName(name,128,device));
            if(file!="PoisonTreeSearch.cu") Console.WriteLine($"CUDA {name}，每批最多 {Batch:N0} 条");
            string path=Path.Combine(AppContext.BaseDirectory,"Simulation",file);
            var code=file=="PoisonTreeSearch.cu" ? TreeCode.Value : Compile(File.ReadAllText(path),file);
            treeSearch=file=="PoisonTreeSearch.cu";
            AcquireContext();
            Check(cuCtxPushCurrent_v2(context)); pushed=true;
            Check(cuModuleLoadData(out module,code)); Check(cuModuleGetFunction(out fn,module,"search"));
            Check(cuMemAlloc_v2(out config,40)); Check(cuMemAlloc_v2(out output,4*Batch));
        }
        catch { Dispose(); throw; }
    }
    internal void Configure(int[] settings)
    {
        if (settings.Length!=10) throw new ArgumentException("CUDA 参数数目");
        Check(cuMemcpyHtoD_v2(config,settings,40));
    }
    internal void Run(uint[] target,int offset,long start,int length,int depth,int scenario,int mode,bool trace=false)
    {
        bool histogram=mode is 1 or 3 && !trace;
        int count=histogram?136:length;
        if (length<1 || length>Batch || offset<0 || offset+count>target.Length || depth is <1 or >13)
            throw new ArgumentOutOfRangeException(nameof(length));
        if (histogram)
        {
            Check(cuMemsetD32_v2(output,0,128));
            Check(cuMemsetD32_v2(output+512,uint.MaxValue,8));
        }
        long[] args=[(long)config,(long)output,start,length,depth,scenario,mode,trace?1:0];
        var a=GCHandle.Alloc(args,GCHandleType.Pinned);
        var b=GCHandle.Alloc(target,GCHandleType.Pinned);
        try
        {
            nint[] addresses=Enumerable.Range(0,args.Length).Select(i=>a.AddrOfPinnedObject()+8*i).ToArray();
            Check(cuLaunchKernel(fn,(uint)((length+127)/128),1,1,128,1,1,0,0,addresses,0));
            Check(cuMemcpyDtoH_v2(b.AddrOfPinnedObject()+4*offset,output,(nuint)(4*count)));
        }
        finally { a.Free(); b.Free(); }
    }
    // Reuse the existing output buffer on the context-owning worker.
    internal double[] ReserveExposure(double[] table,int actors,int foes)
    {
        if(actors is <1 or >6 || foes is <1 or >6 || table.Length!=6+16*actors*foes)
            throw new ArgumentOutOfRangeException(nameof(table));
        int count=(1+16*actors)<<(actors+foes);
        if(count>Batch/2) throw new ArgumentOutOfRangeException(nameof(count));
        Check(cuModuleGetFunction(out var kernel,module,"reserve_exposure"));
        int[] input=new int[table.Length*2];
        Buffer.BlockCopy(table,0,input,0,input.Length*4);
        double[] values=new double[count];
        Check(cuMemAlloc_v2(out var ptr,(nuint)(input.Length*4)));
        try
        {
            Check(cuMemcpyHtoD_v2(ptr,input,(nuint)(input.Length*4)));
            long[] args=[(long)ptr,(long)output,actors,foes,count];
            var pinned=GCHandle.Alloc(args,GCHandleType.Pinned);
            var target=GCHandle.Alloc(values,GCHandleType.Pinned);
            try
            {
                nint[] addresses=Enumerable.Range(0,args.Length).Select(i=>pinned.AddrOfPinnedObject()+8*i).ToArray();
                Check(cuLaunchKernel(kernel,(uint)((count+127)/128),1,1,128,1,1,0,0,addresses,0));
                Check(cuMemcpyDtoH_v2(target.AddrOfPinnedObject(),output,(nuint)(count*8)));
            }
            finally { pinned.Free(); target.Free(); }
        }
        finally { cuMemFree_v2(ptr); }
        return values;
    }

    internal double[] EvaluateTreeMatrices(double[][,] matrices)
    {
        if (matrices.Length==0) return [];
        if (matrices.Length>Batch) throw new ArgumentOutOfRangeException(nameof(matrices));
        if (treeFn==0) Check(cuModuleGetFunction(out treeFn,module,"tree_minimax"));
        const int side=16, stride=2+side*side;
        int[] packed=new int[matrices.Length*stride];
        for(int m=0;m<matrices.Length;m++)
        {
            var matrix=matrices[m];
            int rows=matrix.GetLength(0),cols=matrix.GetLength(1);
            if(rows is <1 or >side || cols is <1 or >side) throw new ArgumentOutOfRangeException(nameof(matrices));
            packed[m*stride]=rows; packed[m*stride+1]=cols;
            for(int r=0;r<rows;r++) for(int c=0;c<cols;c++)
                packed[m*stride+2+r*side+c]=checked((int)Math.Round(matrix[r,c]*100));
        }
        if(treeInput!=0) { Check(cuMemFree_v2(treeInput)); treeInput=0; }
        Check(cuMemAlloc_v2(out treeInput,(nuint)(packed.Length*4)));
        Check(cuMemcpyHtoD_v2(treeInput,packed,(nuint)(packed.Length*4)));
        int[] outputValues=new int[matrices.Length];
        long[] args=[(long)treeInput,(long)output,matrices.Length,stride,side];
        var pinned=GCHandle.Alloc(args,GCHandleType.Pinned);
        var target=GCHandle.Alloc(outputValues,GCHandleType.Pinned);
        try
        {
            nint[] addresses=Enumerable.Range(0,args.Length).Select(i=>pinned.AddrOfPinnedObject()+8*i).ToArray();
            Check(cuLaunchKernel(treeFn,(uint)matrices.Length,1,1,16,1,1,0,0,addresses,0));
            Check(cuMemcpyDtoH_v2(target.AddrOfPinnedObject(),output,(nuint)(outputValues.Length*4)));
        }
        finally { pinned.Free(); target.Free(); }
        return outputValues.Select(v=>v/100.0).ToArray();
    }
    public void Dispose()
    {
        if(weights!=0){cuMemFree_v2(weights);weights=0;}
        if (output!=0) cuMemFree_v2(output);
        if (treeInput!=0) cuMemFree_v2(treeInput);
        if (config!=0) cuMemFree_v2(config);
        if (module!=0) cuModuleUnload(module);
        if (pushed) cuCtxPopCurrent_v2(out _);
        if (context!=0) ReleaseContext();
        pushed=false;context=module=treeFn=0;output=config=treeInput=0;
    }
}
