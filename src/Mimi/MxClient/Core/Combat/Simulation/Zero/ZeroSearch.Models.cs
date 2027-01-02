using System;
using System.IO;
using System.Linq;
using System.Threading;

namespace MxClient.Core.Combat;

internal partial class ZeroSearch
{
    internal const string BuiltIn="内置系别版 · 38 宠";
    internal const string DefaultModel="灿灿号 V16-A";
    internal static string ModelDirectory=>Path.Combine(AppContext.BaseDirectory,"模型");
    private static string Preference=>Path.Combine(ModelDirectory,"当前模型.txt");
    private sealed record Loaded(string Name,(int[] Keys,Network Net,bool Panels) Data)
    {
        public string DisplayName=>Name.StartsWith("灿灿号 ",StringComparison.Ordinal)?Name:"灿灿号 · "+Name;
    }
    private static readonly Lazy<Loaded> Initial=new(RestoreModel);
    private static Loaded? chosen;
    private static Loaded SelectedModel=>Volatile.Read(ref chosen)??Initial.Value;
    internal static string SelectedName=>SelectedModel.Name;
    internal static string? ModelWarning {get;private set;}

    internal static string[] ModelNames(string directory)
    {
        try
        {
            if(!Directory.Exists(directory))return [];
            return Directory.EnumerateFiles(directory,"*.net").Select(x=>Path.GetFileNameWithoutExtension(x))
                .Where(x=>!string.IsNullOrWhiteSpace(x) && x!=BuiltIn).Order(StringComparer.OrdinalIgnoreCase).ToArray();
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException){return [];}
    }

    // The binary includes the full ordered vocabulary and a PyTorch reference vector.
    // Read both from the same handle so a refresh cannot combine different versions.
    protected static (int[] Keys,Network Net,bool Panels) ReadExternal(string directory,string name)
    {
        if(string.IsNullOrWhiteSpace(name) || name.IndexOfAny(Path.GetInvalidFileNameChars())>=0)
            throw new InvalidDataException("模型文件名无效");
        using var stream=File.OpenRead(Path.Combine(directory,name+".net"));
        using var r=new BinaryReader(stream,System.Text.Encoding.UTF8,true);
        if(r.ReadInt32() is <0x5a455231 or >0x5a45523a)throw new InvalidDataException("不是灿灿号模型");
        int width=r.ReadInt32(),count=r.ReadInt32();
        if(count is <3 or >4096 || stream.Length>64*1024*1024)throw new InvalidDataException("模型大小不受支持");
        bool panels=width==4+2*(90+3*count);
        if(!panels && width!=4+2*(20+3*count))throw new InvalidDataException("输入维度不符");
        var keys=Enumerable.Range(0,count).Select(_=>r.ReadInt32()).ToArray();
        if(keys[0]!=int.MinValue || keys[1]!=0 || keys.Distinct().Count()!=count)
            throw new InvalidDataException("模型词表无效");
        stream.Position=0;
        return (keys,new Network(stream,keys,width),panels);
    }

    private static Loaded RestoreModel()
    {
        try
        {
            // Preserve an explicit choice. A retired file should not bypass the new default.
            string name=File.Exists(Preference)?File.ReadAllText(Preference).Trim():DefaultModel;
            if(name!=BuiltIn)
            {
                if(name!=DefaultModel && (name.IndexOfAny(Path.GetInvalidFileNameChars())>=0 ||
                    !File.Exists(Path.Combine(ModelDirectory,name+".net"))))
                {
                    name=DefaultModel;
                    ModelWarning="原模型已移除，已切换到"+DefaultModel+"。";
                }
                if(File.Exists(Path.Combine(ModelDirectory,name+".net")))
                    return new(name,ReadExternal(ModelDirectory,name));
                ModelWarning="默认模型缺失，已回到内置系别版。";
            }
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException)
        {
            ModelWarning="已回到内置系别版。"+e.Message;
        }
        return new(BuiltIn,LoadLiveModel());
    }

    internal static bool SelectLiveModel(string name,out string message)
    {
        try
        {
            var next=new Loaded(name,name==BuiltIn?LoadLiveModel():ReadExternal(ModelDirectory,name));
            Directory.CreateDirectory(ModelDirectory);
            string temp=Preference+"."+Guid.NewGuid().ToString("N")+".tmp";
            try
            {
                File.WriteAllText(temp,name);
                File.Move(temp,Preference,true);
            }
            finally {if(File.Exists(temp))File.Delete(temp);}
            Interlocked.Exchange(ref chosen,next);
            ModelWarning=null;
            message="已选择"+next.DisplayName;
            return true;
        }
        catch(Exception e) when(e is IOException or UnauthorizedAccessException or InvalidDataException or ArgumentException)
        {
            message="切换失败，继续使用"+SelectedName+"。"+e.Message;
            return false;
        }
    }
}
