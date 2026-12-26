using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

Console.OutputEncoding = new UTF8Encoding(false);
try
{
    return Run();
}
catch (Exception error) when (error is IOException or UnauthorizedAccessException)
{
    Console.Error.WriteLine("无法读取 src 下的项目或源文件。");
    return 1;
}

static int Run()
{
    string[] projects = ["Mimi", "Mimi.Security", "ReplayVideoWorker"];
    var sourceRoot = Path.GetFullPath("src");
    if (projects.Any(project => !File.Exists(Path.Combine(sourceRoot, project, project + ".csproj"))))
    {
        Console.Error.WriteLine("请从项目根目录运行，三个源项目必须齐全。");
        return 1;
    }

    var allPaths = SourcePaths(sourceRoot).Select(path => RelativePath(sourceRoot, path))
        .ToHashSet(StringComparer.Ordinal);
    var sources = projects.SelectMany(project => SourcePaths(Path.Combine(sourceRoot, project)))
        .Select(path => ReadSource(sourceRoot, path)).ToArray();
    var modules = sources.GroupBy(source => source.Module).OrderBy(group => group.Key, StringComparer.Ordinal).ToArray();
    var assignedCount = modules.Sum(group => group.Count());
    var covered = assignedCount == allPaths.Count && allPaths.SetEquals(sources.Select(source => source.Path));

    Console.WriteLine("# 项目模块盘点\n");
    Console.WriteLine("范围为 `src` 下三个项目的 `.cs`，排除 `obj`、`bin` 和文件系统链接。行数包含空行及注释，资源模块只计 C#。\n");
    Console.WriteLine("| 模块 | 文件数 | 行数 | 最大文件（行数） |");
    Console.WriteLine("| --- | ---: | ---: | --- |");
    foreach (var group in modules)
    {
        var largest = group.OrderByDescending(source => source.Lines)
            .ThenBy(source => source.Path, StringComparer.Ordinal).First();
        var maximum = group.Key == "安全项目" ? "—" : $"`src/{largest.Path}`（{largest.Lines}）";
        Console.WriteLine($"| {group.Key} | {group.Count()} | {group.Sum(source => source.Lines)} | {maximum} |");
    }

    var status = covered ? "通过" : "失败";
    Console.WriteLine($"\n覆盖核对：模块合计 **{assignedCount}** 个文件 / **{sources.Sum(source => source.Lines)}** 行，`src` 独立枚举 **{allPaths.Count}** 个文件，文件集合一致性检查**{status}**。");
    if (!covered)
        return 1;

    WriteDependencies(sources);
    Console.WriteLine("\n## 配套工程\n");
    Console.WriteLine("不计入生产代码总量。列出独立 `.csproj`，脚本和仅有测试夹具的目录不等于可独立运行的工程。\n");
    foreach (string folder in new[] { "tests", "tools" })
    {
        if (!Directory.Exists(folder)) continue;
        var names = SourcePaths(folder, ".csproj").Select(path => RelativePath(folder, path))
            .Order(StringComparer.Ordinal).ToArray();
        Console.WriteLine($"- `{folder}`（{names.Length}）：{string.Join("、", names.Select(name => $"`{name}`"))}");
    }
    return 0;
}

static IEnumerable<string> SourcePaths(string root, string extension = ".cs")
{
    foreach (var path in Directory.EnumerateFiles(root))
    {
        if (Path.GetExtension(path).Equals(extension, StringComparison.OrdinalIgnoreCase) &&
            !File.GetAttributes(path).HasFlag(FileAttributes.ReparsePoint))
            yield return path;
    }

    foreach (var directory in Directory.EnumerateDirectories(root))
    {
        var name = Path.GetFileName(directory);
        if (name.Equals("bin", StringComparison.OrdinalIgnoreCase) ||
            name.Equals("obj", StringComparison.OrdinalIgnoreCase) ||
            File.GetAttributes(directory).HasFlag(FileAttributes.ReparsePoint))
            continue;

        foreach (var path in SourcePaths(directory, extension))
            yield return path;
    }
}

static string RelativePath(string root, string path) => Path.GetRelativePath(root, path).Replace('\\', '/');

static SourceFile ReadSource(string sourceRoot, string path)
{
    var relative = RelativePath(sourceRoot, path);
    var module = ModuleFor(relative.Split('/'));
    if (module == "安全项目")
        return new SourceFile(relative, module, File.ReadLines(path).Count(), null);

    var contents = File.ReadAllText(path);
    using var reader = new StringReader(contents);
    var lines = 0;
    while (reader.ReadLine() is not null)
        lines++;

    var syntax = module == "独立进程 / ReplayVideoWorker" ? null :
        CSharpSyntaxTree.ParseText(contents, new CSharpParseOptions(LanguageVersion.Latest)).GetRoot();
    return new SourceFile(relative, module, lines, syntax);
}

static string ModuleFor(string[] parts)
{
    if (parts[0] == "Mimi.Security")
        return "安全项目";
    if (parts[0] == "ReplayVideoWorker")
        return "独立进程 / ReplayVideoWorker";
    if (parts.Length > 3 && parts[1] == "MxClient")
    {
        var area = parts[2];
        if (area == "UI")
            return $"UI / {(parts.Length > 4 ? parts[3] : UiArea(parts[^1]))}";
        if (area == "Core")
        {
            var domain = parts.Length > 4 ? parts[3] : "基础";
            return domain switch
            {
                "Resources" => "资源 / Core.Resources",
                "Data" when parts.Length > 5 && parts[4] == "Update" => "Core / Data / Update",
                _ => $"Core / {domain}"
            };
        }
        if (area == "Startup")
            return "启动";
        return $"应用 / {area}";
    }

    return parts.Length switch
    {
        2 => "应用 / 根目录",
        _ when parts[1] == "Resources" => "资源 / 应用",
        _ when parts[1] == "Properties" => "应用 / 项目属性",
        _ when parts[1] == "Mimi" && parts.Length > 3 => $"应用 / {parts[2]}",
        _ => $"应用 / {parts[1]}"
    };
}

static string UiArea(string name) => name switch
{
    "LauncherForm.cs" or "GameForm.Login.cs" or "GameForm.Loading.cs" or "GameForm.Account.cs" => "启动与登录",
    "GameForm.InGameReplaySession.cs" or "GameForm.InGameReplay.cs" or "GameForm.ReplayVideoExport.cs"
        or "GameForm.ReplayPlayback.cs" or "GameForm.ReplayLibrary.cs" => "回放",
    "GameForm.Pets.cs" or "GameForm.Intimacy.cs" or "PetOption.cs" => "宠物",
    "GameForm.OneHpPressure.cs" or "GameForm.HealthPressure.cs" or "GameForm.BattleRoutines.cs"
        or "CommonRoutineChoice.cs" or "SpecialRoutineChoice.cs" or "RoutinePreferences.cs" => "战斗操作",
    "GameForm.Music.cs" or "MusicBounceFrameTimer.cs" or "MusicBouncePreview.cs" => "音频",
    _ => "主窗口与通用界面"
};

static void WriteDependencies(SourceFile[] sources)
{
    var declarations = sources.Where(source => source.Syntax is not null)
        .SelectMany(source => source.Syntax!.DescendantNodes().Select(node => node switch
        {
            BaseTypeDeclarationSyntax type => type.Identifier.ValueText,
            DelegateDeclarationSyntax type => type.Identifier.ValueText,
            _ => ""
        }).Where(name => name.Length > 0).Select(name => (Name: name, source.Module)))
        .Distinct().ToLookup(entry => entry.Name, entry => entry.Module, StringComparer.Ordinal);

    var dependencies = sources.Where(source => source.Syntax != null)
        .SelectMany(source => source.Syntax!.DescendantNodes().OfType<SimpleNameSyntax>()
            .Where(name => !name.Ancestors().OfType<UsingDirectiveSyntax>().Any())
            .Select(name => declarations[name.Identifier.ValueText])
            .Where(matches => matches.Count() == 1)
            .Select(matches => matches.Single())
            .Where(target => target != source.Module)
            .Distinct().Select(target => (source.Module, Target: target)))
        .GroupBy(edge => edge)
        .Select(group => (group.Key.Module, group.Key.Target, Files: group.Count()))
        .OrderByDescending(edge => edge.Files).ThenBy(edge => edge.Module, StringComparer.Ordinal)
        .ThenBy(edge => edge.Target, StringComparer.Ordinal).ToArray();

    Console.WriteLine("\n## 主程序跨模块引用线索\n");
    Console.WriteLine("括号内是命中目标的源文件数，每个文件对同一目标只计一次。Roslyn 按名称匹配类型和委托，跳过 `using`、本模块、跨模块同名声明。未做语义绑定，同名成员可能误报；别名、隐式类型、条件编译、跨模块 partial 类型和传递依赖可能漏计。独立进程和安全项目只计规模。\n");
    Console.WriteLine("| 来源 | 目标（命中文件数） |");
    Console.WriteLine("| --- | --- |");
    foreach (var group in dependencies.GroupBy(edge => edge.Module).OrderBy(group => group.Key, StringComparer.Ordinal))
    {
        var targets = group.Select(edge => $"{edge.Target}（{edge.Files}）");
        Console.WriteLine($"| {group.Key} | {string.Join("、", targets)} |");
    }
}

sealed record SourceFile(string Path, string Module, int Lines, SyntaxNode? Syntax);
