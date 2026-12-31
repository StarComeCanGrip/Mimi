using System;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using MxClient.Core.Combat;

namespace MxClient.UI;

public sealed partial class GameForm
{
    private void OpenCancanLocalDuel()
    {
        string? root=FindCancanWorkspace();
        if(root==null)
        {
            MessageBox.Show(this,
                "找不到灿灿号本地对弈宿主。请按 tests/CombatRecoveryChecks/Simulation/Zero/README.md 构建 ZeroCheck。",
                "灿灿号",MessageBoxButtons.OK,MessageBoxIcon.Information);
            return;
        }
        bool portable=File.Exists(Path.Combine(root,"Mimi.dll"));
        var start=new ProcessStartInfo("dotnet"){WorkingDirectory=root,UseShellExecute=false,CreateNoWindow=true};
        start.Environment["MIMI_ZERO_DIRECTORY"]=ZeroSearch.ModelDirectory;
        start.Environment["MIMI_ZERO_SELECTED"]=ZeroSearch.SelectedName;
        foreach(string arg in new[]{"artifacts/ZeroCheck/CombatRecoveryChecks.dll",
            portable?".":"artifacts/BattleLabCancan","--simulate","--zero",portable?"demo":"window"})
            start.ArgumentList.Add(arg);
        try
        {
            if(Process.Start(start)==null)throw new InvalidOperationException("dotnet 没有启动本地对弈窗口");
        }
        catch(Exception error)
        {
            MessageBox.Show(this,$"灿灿号本地窗口启动失败。{error.Message}",
                "灿灿号",MessageBoxButtons.OK,MessageBoxIcon.Warning);
        }
    }
    private static string? FindCancanWorkspace()
    {
        for(DirectoryInfo? dir=new(AppContext.BaseDirectory);dir!=null;dir=dir.Parent)
        {
            string host=Path.Combine(dir.FullName,"artifacts","ZeroCheck","CombatRecoveryChecks.dll");
            string data=Path.Combine(dir.FullName,"artifacts","BattleLabCancan");
            bool portable=File.Exists(Path.Combine(dir.FullName,"Mimi.dll")) &&
                File.Exists(Path.Combine(dir.FullName,"artifacts","ZeroTrial","league30","gen2.net"));
            if(File.Exists(host)&&(portable||Directory.Exists(data)))return dir.FullName;
        }
        return null;
    }
}
