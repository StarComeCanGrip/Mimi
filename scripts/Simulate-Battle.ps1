[CmdletBinding()]
param(
    [string]$Plan = 'tests/CombatRecoveryChecks/Simulation/violet.json',
    [switch]$Matrix,
    [switch]$Summary,
    [switch]$Json,
    [switch]$Check,
    [switch]$NoBuild
)
$ErrorActionPreference = 'Stop'
Push-Location -LiteralPath (Split-Path -Parent $PSScriptRoot)
$oldEncoding = [Console]::OutputEncoding
try {
    [Console]::OutputEncoding = [System.Text.UTF8Encoding]::new($false)
    $out = 'artifacts/BattleLab'
    $checks = 'tests/CombatRecoveryChecks'
    if (!$NoBuild) {
        $buildLog = & dotnet build src/Mimi/Mimi.csproj -c Debug --nologo -v:q '-clp:ErrorsOnly' -o $out
        if ($LASTEXITCODE -ne 0) { $buildLog | Out-Host; throw 'Mimi build failed' }
        $buildLog = & dotnet build "$checks/CombatRecoveryChecks.csproj" -c Debug --nologo -v:q '-clp:ErrorsOnly' "-p:MimiBuildDir=../../$out"
        if ($LASTEXITCODE -ne 0) { $buildLog | Out-Host; throw 'Simulation build failed' }
    }
    $options = @()
    if ($Check) { $options += '--check' }
    else {
        $options += $Plan
        if ($Matrix) { $options += '--matrix' }
        if ($Summary) { $options += '--summary' }
        if ($Json) { $options += '--json' }
    }
    & dotnet "$checks/bin/Debug/net8.0-windows/CombatRecoveryChecks.dll" $out --simulate @options
    if ($LASTEXITCODE -ne 0) { throw "Simulation failed ($LASTEXITCODE)" }
}
finally {
    [Console]::OutputEncoding = $oldEncoding
    Pop-Location
}
