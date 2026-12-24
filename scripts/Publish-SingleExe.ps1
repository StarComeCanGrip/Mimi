$ErrorActionPreference = 'Stop'
$sourceRoot = Split-Path -Parent $PSScriptRoot
$output = Join-Path $sourceRoot 'artifacts\single-exe'
Push-Location -LiteralPath $sourceRoot
try {
    & dotnet publish .\src\Mimi\Mimi.csproj -p:PublishProfile=SingleExe -o $output --nologo --verbosity quiet '-clp:ErrorsOnly;Summary'
    if ($LASTEXITCODE -ne 0) { throw "发布失败，退出码：$LASTEXITCODE" }
    $version = ([xml](Get-Content -LiteralPath (Join-Path $sourceRoot 'src\Mimi\Mimi.csproj') -Raw -Encoding UTF8)).Project.PropertyGroup.Version | Where-Object { $_ } | Select-Object -First 1
    $exe = Join-Path $output ('奶龙微端'+$version+'.exe')
    if (!(Test-Path -LiteralPath $exe)) { throw '没有生成单文件程序' }
    if (!(Test-Path -LiteralPath (Join-Path $output 'data\spirit_skills.json'))) { throw '没有生成外置数据库' }
    Write-Host "发布目录：$output；没有 data 时直接使用内置资料，分享修改过的资料时请带上 data 文件夹"
} finally { Pop-Location }
