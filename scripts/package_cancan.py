from pathlib import Path
import zipfile, json, hashlib, re, sys, tempfile, subprocess
root=Path(__file__).resolve().parents[1]
art=root/'artifacts'
stage=art/'GroupTestR4'
build=stage/'Runtime'
target=stage/'灿灿号-Release-内部验证.zip'
target.parent.mkdir(parents=True,exist_ok=True)
files={}
def add(source,name=None):
    assert source.is_file() and not source.is_symlink(),source.name
    dest=name or source.name
    assert dest not in files and not Path(dest).is_absolute() and '..' not in Path(dest).parts
    assert not re.search(r"(?i)(?:\.pdb|\.log|\.pfx|\.pem|\.key|\.m4a|\.pcap|\.pcapng|\.har|\.db|\.bin|\.bak)$|BattleExperience|human-games|data-backup|webview2userdata|password|token|advice\.json",dest)
    files[dest]=source.read_bytes()
for name in ['Mimi.exe','奶龙微端78.91.exe','Mimi.deps.json','Mimi.runtimeconfig.json','Mimi.dll','Mimi.Security.dll','NAudio.Core.dll','NAudio.Wasapi.dll','Microsoft.Web.WebView2.Core.dll','Microsoft.Web.WebView2.WinForms.dll','PacketDotNet.dll','SharpPcap.dll','System.Text.Encoding.CodePages.dll','WebView2Loader.dll']:
    add(build/name)
for d in ['assets','data','runtimes','game_swf']:
    for p in (build/d).rglob('*'):
        if not p.is_file() or 'music' in p.parts or 'wpe' in p.parts:continue
        if d=='data' and p.name not in ['combat_items.json','items.json','manifest.json','skill_desc.json','spirits.json','spirit_skills.json','talents.json','weathers.json']:continue
        if p.suffix.lower() in ('.json','.png','.xml','.svg','.dll','.swf'):add(p,p.relative_to(build).as_posix())
for name in ['CombatRecoveryChecks.dll','CombatRecoveryChecks.runtimeconfig.json','CombatRecoveryChecks.deps.json','System.Text.Encoding.CodePages.dll']:
    add(stage/'Checks'/name,'artifacts/ZeroCheck/'+name)
for name in ['schema.json','gen2.net']:
    add(art/'ZeroTrial'/name,'artifacts/ZeroTrial/'+name)
    add(art/'ZeroTrial/league29'/name,'artifacts/ZeroTrial/league29/'+name)
    p=root/'src/Mimi/MxClient/Core/Combat/Simulation/Zero'/('league30'+Path(name).suffix)
    assert p.read_bytes()==(art/'ZeroTrial/league30'/name).read_bytes()
    add(p,'artifacts/ZeroTrial/league30/'+name)
for name in ['使用说明.txt','致谢乘物游心.txt','许可与来源说明.md','LICENSE.MIT.txt']:
    add(root/'docs'/name,'说明/'+name)
files['先读我.txt']='''奶龙微端 78.91 · R4 群测版 · Windows x64 Release

请完整解压到有写入权限的新目录。保留子目录和所有 DLL。不要直接在压缩包内启动。
运行「奶龙微端78.91.exe」或 Mimi.exe 即可，两个入口相同。

本版保留正常群验证。R4 沿用 R3 的模型和对战逻辑，主界面下方的「AI助手」集中管理推荐、实战操作和本地人机练习。
测试阵亡补位时请先开启「AI联动」。如果出现问题，请记录回合、双方宠物、推荐动作和实际结果。分享截图前请遮挡账号、昵称和登录二维码。

本包依赖 .NET 8 桌面运行时（Windows x64，含 dotnet）。灿灿号本地推理无需 .NET SDK、Python、CUDA 或 AI 密钥。
登录页使用 WebView2 Runtime。游戏画面依赖原微端兼容的 Flash ActiveX x64 环境，实时对战数据采集依赖兼容驱动。这些系统组件未随包分发。
实战建议在「AI助手 → 推荐来源」选择「灿灿号系别版」。当前启动有效，默认手动出招。
本机 CPU 每步搜索 4096 次。模拟会估算部分面板、PP 和随机分支，建议仅供参考。
点击「AI助手 → 人机练习 → 灿灿号」打开本地人机窗口。「对局设置」可切换三组示例阵容和模型，含元夕白鄂练习赛和 12 月 30 日系别版。示例数值为练习配置。
人机战报会写入 artifacts/ZeroTrial/human-games，再次分享时请使用原始压缩包。
此轻量包未附快速视频导出组件、音乐及预设方案。通用使用说明中单文件版本的运行库说明不适用于本包。
请阅读「说明」目录中的许可、来源与致谢，第三方内容的再分发许可须另行确认。
'''.replace('\n','\r\n').encode('utf-8-sig')
assert b'EnableDebugEntry' not in files['Mimi.dll'] and b'CombatRecoveryChecks' in files['Mimi.dll']
assert files['Mimi.exe']==files['奶龙微端78.91.exe']
with tempfile.TemporaryDirectory(dir=art,prefix='verify-cancan-') as temp:
    pending=Path(temp)/target.name
    runtime=Path(temp)/'runtime'
    with zipfile.ZipFile(pending,'w',zipfile.ZIP_DEFLATED,compresslevel=6) as z:
        for dest,content in sorted(files.items()):z.writestr(dest,content)
    with zipfile.ZipFile(pending) as z:
        assert z.testzip() is None
        z.extractall(runtime)
        for dest,content in files.items():assert (runtime/dest).read_bytes()==content
    for command in [['--zero','demo-check'],['--check']]:
        result=subprocess.run(['dotnet','artifacts/ZeroCheck/CombatRecoveryChecks.dll','.','--simulate',*command],
                              cwd=runtime,capture_output=True,timeout=100)
        print((result.stdout+result.stderr).decode('utf-8','replace')[-650:])
        result.check_returncode()
    pending.replace(target)
print(target,len(files),target.stat().st_size,hashlib.sha256(target.read_bytes()).hexdigest())
