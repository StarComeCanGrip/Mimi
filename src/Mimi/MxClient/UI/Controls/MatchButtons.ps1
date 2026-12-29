# Windows PowerShell 5.1 provides the WinRT projection for the system OCR engine.
# One PNG per line, one UTF-8 JSON array in reply. No image files or network calls.
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [Text.UTF8Encoding]::new($false)
Add-Type -AssemblyName System.Runtime.WindowsRuntime
$asTask = [System.WindowsRuntimeSystemExtensions].GetMethods() | Where-Object {
    $_.Name -eq 'AsTask' -and $_.IsGenericMethodDefinition -and
    $_.GetParameters().Length -eq 1 -and $_.GetParameters()[0].ParameterType.Name -like 'IAsyncOperation?1'
} | Select-Object -First 1
function Wait-WindowsResult($operation, [Type]$resultType) {
    $task = $asTask.MakeGenericMethod($resultType).Invoke($null, @($operation))
    $task.GetAwaiter().GetResult()
}
$ocrType = [Windows.Media.Ocr.OcrEngine,Windows.Foundation,ContentType=WindowsRuntime]
$decoderType = [Windows.Graphics.Imaging.BitmapDecoder,Windows.Foundation,ContentType=WindowsRuntime]
$bitmapType = [Windows.Graphics.Imaging.SoftwareBitmap,Windows.Foundation,ContentType=WindowsRuntime]
$resultType = [Windows.Media.Ocr.OcrResult,Windows.Foundation,ContentType=WindowsRuntime]
$language = $ocrType::AvailableRecognizerLanguages | Where-Object LanguageTag -like 'zh-Hans*' | Select-Object -First 1
if (!$language) { [Console]::WriteLine('NO_LANGUAGE'); exit 1 }
$engine = $ocrType::TryCreateFromLanguage($language)
[Console]::WriteLine('READY')
while ($null -ne ($inputLine = [Console]::ReadLine())) {
    $stream = [IO.MemoryStream]::new([Convert]::FromBase64String($inputLine))
    $random = [System.IO.WindowsRuntimeStreamExtensions]::AsRandomAccessStream($stream)
    $bitmap = $null
    try {
        $decoder = Wait-WindowsResult ($decoderType::CreateAsync($random)) $decoderType
        $bitmap = Wait-WindowsResult ($decoder.GetSoftwareBitmapAsync()) $bitmapType
        $result = Wait-WindowsResult ($engine.RecognizeAsync($bitmap)) $resultType
        $lines = foreach ($line in $result.Lines) {
            $words = @($line.Words)
            $first = $words[0].BoundingRect
            $last = $words[-1].BoundingRect
            [pscustomobject]@{
                Text = $line.Text
                X = [int](($first.X + $last.X + $last.Width) / 2)
                Y = [int](($first.Y + $last.Y + $last.Height) / 2)
            }
        }
        [Console]::WriteLine((ConvertTo-Json -InputObject @($lines | Where-Object { $_ }) -Compress))
    } finally {
        if ($bitmap) { $bitmap.Dispose() }
        $random.Dispose()
        $stream.Dispose()
    }
}
