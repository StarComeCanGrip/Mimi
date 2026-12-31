[CmdletBinding()]
param(
    [string]$Plan = 'tests/CombatRecoveryChecks/Simulation/violet.json',
    [ValidateSet('Veil', 'Dis', 'Luna')]
    [string]$CudaMirror,
    [switch]$Matrix,
    [switch]$Summary,
    [switch]$Json,
    [switch]$TwoPly,
    [switch]$TwoPlyCuda,
    [switch]$TodaySearch,
    [switch]$TodayCuda,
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
    $configuration = if ($CudaMirror -or $TwoPlyCuda -or $TodayCuda) { 'Release' } else { 'Debug' }
    if (!$NoBuild) {
        $buildLog = & dotnet build src/Mimi/Mimi.csproj -c Debug -p:Optimize=true --nologo -v:q '-clp:ErrorsOnly' -o $out
        if ($LASTEXITCODE -ne 0) { $buildLog | Out-Host; throw 'Mimi build failed' }
        $buildLog = & dotnet build "$checks/CombatRecoveryChecks.csproj" -c $configuration --nologo -v:q '-clp:ErrorsOnly' "-p:MimiBuildDir=../../$out"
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
    $runner = "$checks/bin/$configuration/net8.0-windows/CombatRecoveryChecks.dll"
    if ($TodayCuda) {
        if ($Check -or $Matrix -or $Summary -or $Json -or $TwoPly -or $TwoPlyCuda -or $CudaMirror -or ($TodayCuda -and $TodaySearch) -or $PSBoundParameters.ContainsKey('Plan')) {
            throw 'Use -TodayCuda by itself.'
        }
        & dotnet $runner $out --simulate --today-cuda
    }
    elseif ($TodaySearch) {
        if ($Check -or $Matrix -or $Summary -or $Json -or $TwoPly -or $TwoPlyCuda -or $CudaMirror -or ($TodayCuda -and $TodaySearch) -or $PSBoundParameters.ContainsKey('Plan')) {
            throw 'Use -TodaySearch by itself.'
        }
        & dotnet $runner $out --simulate --today
    }
    elseif ($TwoPlyCuda) {
        if ($Check -or $Matrix -or $Summary -or $Json -or $TwoPly -or $CudaMirror) {
            throw 'Use -TwoPlyCuda by itself, optionally with -Plan.'
        }
        & dotnet $runner $out --simulate $Plan --two-ply --cuda
    }
    elseif ($TwoPly) {
        if ($Check -or $Matrix -or $Summary -or $Json -or $CudaMirror) {
            throw 'Use -TwoPly by itself, optionally with -Plan.'
        }
        & dotnet $runner $out --simulate $Plan --two-ply
    }
    elseif ($CudaMirror) {
        if ($Check -or $Matrix -or $Summary -or $Json -or $PSBoundParameters.ContainsKey('Plan')) {
            throw 'Use -CudaMirror separately from CPU simulator options.'
        }
        & dotnet $runner $out ("--" + $CudaMirror.ToLowerInvariant()) all
    }
    else { & dotnet $runner $out --simulate @options }
    if ($LASTEXITCODE -ne 0) { throw "Simulation failed ($LASTEXITCODE)" }
}
finally {
    [Console]::OutputEncoding = $oldEncoding
    Pop-Location
}
