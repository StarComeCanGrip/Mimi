$ErrorActionPreference = 'Stop'
$workspace = [IO.Path]::GetFullPath((Split-Path -Parent $PSScriptRoot)).TrimEnd('\')
$manifestPath = Join-Path $workspace 'docs\中间文件清理清单-2026-12-01.json'
$plan = @(Get-Content -LiteralPath $manifestPath -Raw -Encoding UTF8 | ConvertFrom-Json)
$targets = @()

foreach ($entry in $plan) {
    $path = [IO.Path]::GetFullPath([string]$entry.Path).TrimEnd('\')
    if (-not $path.StartsWith($workspace + '\', [StringComparison]::OrdinalIgnoreCase)) {
        throw "清理目标不在当前项目内：$path"
    }
    $relative = $path.Substring($workspace.Length + 1)
    $parts = $relative.Split('\')
    $isTemporaryArtifact = $parts.Length -eq 2 -and $parts[0] -eq 'artifacts' -and $parts[1] -notin @('single-exe', 'source')
    $isBuildIntermediate = $relative -match '^(tests|tools)\\.+\\(bin|obj|__pycache__)$|^src\\.+\\obj$'
    if (-not ($isTemporaryArtifact -or $isBuildIntermediate)) {
        throw "目标不属于允许清理的中间目录：$path"
    }
    if (-not (Test-Path -LiteralPath $path)) { continue }
    $directory = Get-Item -LiteralPath $path -Force
    if (-not $directory.PSIsContainer -or ($directory.Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw "目标不是普通目录：$path"
    }
    $pending = New-Object 'System.Collections.Generic.Stack[string]'
    $pending.Push($path)
    while ($pending.Count -gt 0) {
        foreach ($child in Get-ChildItem -LiteralPath $pending.Pop() -Force) {
            if ($child.Attributes -band [IO.FileAttributes]::ReparsePoint) {
                throw "目录包含链接，停止清理：$($child.FullName)"
            }
            if ($child.PSIsContainer) { $pending.Push($child.FullName) }
        }
    }
    $targets += $path
}

foreach ($path in $targets) {
    Write-Host ('清理：' + $path)
    Remove-Item -LiteralPath $path -Recurse -Force
}
Write-Host ("完成：已清理 {0} 个中间目录。源码、依赖、现有发布文件和 Visual Studio 工作目录均已保留。" -f $targets.Count)
