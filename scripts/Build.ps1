param([ValidateSet('Debug','Release')][string]$Configuration = 'Debug')
$ErrorActionPreference = 'Stop'
$projectRoot = Split-Path -Parent $PSScriptRoot
Push-Location -LiteralPath $projectRoot
try {
    if (!(Get-Command dotnet -ErrorAction SilentlyContinue)) { throw '请先安装 .NET 8 SDK（不是只安装 Runtime）。' }
    & dotnet build (Join-Path $projectRoot 'Mimi.sln') -c $Configuration --nologo --verbosity quiet '-clp:ErrorsOnly;Summary'
    if ($LASTEXITCODE -ne 0) { throw "编译失败，退出码：$LASTEXITCODE" }
    $version = ([xml](Get-Content -LiteralPath (Join-Path $projectRoot 'src\Mimi\Mimi.csproj') -Raw -Encoding UTF8)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
    Write-Host ('生成位置：' + (Join-Path $projectRoot ('src\Mimi\bin\'+$Configuration+'\net8.0-windows\奶龙微端'+$version+'.exe')))
} finally { Pop-Location }
