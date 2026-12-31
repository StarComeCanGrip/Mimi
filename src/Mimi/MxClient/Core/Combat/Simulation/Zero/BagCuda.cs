using System;
using System.IO;
using System.Collections.Generic;
using System.Threading;
using System.Diagnostics;
using System.ComponentModel;

namespace MxClient.Core.Combat;
internal static class BagCuda
{
    internal static void Fit(string dir,List<float[]>? rows,int seed,CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        string path=Path.Combine(dir,"fit.py");
        using(var output=File.Create(path))
        using(var input=typeof(BagCuda).Assembly.GetManifestResourceStream("Mimi.Zero.BagFit")!)
            input.CopyTo(output);
        if(rows!=null)
        {
            using var data=File.Create(Path.Combine(dir,"batch.bin"));
            foreach(var row in rows)data.Write(System.Runtime.InteropServices.MemoryMarshal.AsBytes(row.AsSpan()));
        }
        foreach(string exe in new[]{"py.exe","python.exe"})
        {
            var info=new ProcessStartInfo(exe){UseShellExecute=false,CreateNoWindow=true,WorkingDirectory=dir,
                RedirectStandardError=true,RedirectStandardOutput=true};
            if(exe=="py.exe")info.ArgumentList.Add("-3");
            foreach(string arg in new[]{"-X","utf8",path,rows==null?"check":seed.ToString()})info.ArgumentList.Add(arg);
            try
            {
                using var process=Process.Start(info)!;
                var error=process.StandardError.ReadToEndAsync();
                var output=process.StandardOutput.ReadToEndAsync();
                using var stop=token.Register(()=>{try{process.Kill(true);}catch(InvalidOperationException){}});
                process.WaitForExit();
                token.ThrowIfCancellationRequested();
                if(process.ExitCode==0 && (rows!=null || output.Result.Trim().Length>0))return;
                if(rows!=null)throw new InvalidDataException("CUDA 训练失败，可改用 CPU。"+error.Result);
            }
            catch(Win32Exception){ }
        }
        throw new InvalidDataException("未检测到可用的 Python、PyTorch 和 CUDA，请选择 CPU 训练。");
    }
}
