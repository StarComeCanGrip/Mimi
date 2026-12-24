param([Parameter(Mandatory=$true)][string]$Destination)
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.IO.Compression
Add-Type -AssemblyName System.IO.Compression.FileSystem
$sourceRoot = Split-Path -Parent $PSScriptRoot
$Destination = [System.IO.Path]::GetFullPath($Destination)
[System.IO.Directory]::CreateDirectory([System.IO.Path]::GetDirectoryName($Destination)) | Out-Null
$files = @()
foreach($directory in @('src','dependencies','content','scripts','tests','tools','docs')) {
    $files += @(Get-ChildItem -LiteralPath (Join-Path $sourceRoot $directory) -Recurse -File | Where-Object {
        $relative = $_.FullName.Substring($sourceRoot.Length + 1)
        $relative -notmatch '(^|\\)(bin|obj|artifacts|\.vs|\.git|__pycache__|archive)(\\|$)' -and
        $_.Extension.ToLowerInvariant() -notin @('.pfx','.p12','.key','.pem','.user','.suo','.exe','.pdb','.log','.bak') -and
        $_.Name -ne '文件清单.sha256'
    })
}
foreach($file in @('Mimi.sln','global.json','.gitignore','build.cmd')) {
    $files += Get-Item -LiteralPath (Join-Path $sourceRoot $file) -Force
}
$stream = [System.IO.File]::Open($Destination,[System.IO.FileMode]::Create,[System.IO.FileAccess]::ReadWrite,[System.IO.FileShare]::None)
$archive = [System.IO.Compression.ZipArchive]::new($stream,[System.IO.Compression.ZipArchiveMode]::Create,$false)
try {
    $hashes = [System.Collections.Generic.List[string]]::new()
    foreach($file in ($files | Sort-Object FullName)) {
        $relative = $file.FullName.Substring($sourceRoot.Length + 1).Replace('\','/')
        [System.IO.Compression.ZipFileExtensions]::CreateEntryFromFile($archive,$file.FullName,$relative,[System.IO.Compression.CompressionLevel]::Optimal) | Out-Null
        $hashes.Add((Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash.ToLowerInvariant() + '  ' + $relative)
    }
    $entry=$archive.CreateEntry('docs/文件清单.sha256')
    $writer=[System.IO.StreamWriter]::new($entry.Open(),[System.Text.UTF8Encoding]::new($false))
    try { $writer.Write(($hashes -join "`n") + "`n") } finally {$writer.Dispose()}
} finally { $archive.Dispose() }
Write-Output ('Source bundle: ' + $files.Count + ' files')
