using System.Runtime.InteropServices;
using System.Text;

// Optional offline CUDA backend. NVRTC compiles in memory. No system changes,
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
    private bool pushed;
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

    internal const int Batch=1<<20;
    internal CudaSearch(string file="VeilSearch.cu")
    {
        try
        {
            Check(cuInit(0)); Check(cuDeviceGet(out device,0));
            var name=new StringBuilder(128); Check(cuDeviceGetName(name,128,device));
            Console.WriteLine($"CUDA {name}，每批最多 {Batch:N0} 条");
            string path=Path.Combine(AppContext.BaseDirectory,"Simulation",file);
            var code=Compile(File.ReadAllText(path),file);
            Check(cuDevicePrimaryCtxRetain(out context,device));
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
    public void Dispose()
    {
        if (output!=0) cuMemFree_v2(output);
        if (config!=0) cuMemFree_v2(config);
        if (module!=0) cuModuleUnload(module);
        if (pushed) cuCtxPopCurrent_v2(out _);
        if (context!=0) cuDevicePrimaryCtxRelease_v2(device);
        pushed=false;context=module=0;output=config=0;
    }
}
