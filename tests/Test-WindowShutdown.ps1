param([Parameter(Mandatory=$true)][string]$Exe,[Parameter(Mandatory=$true)][string]$Report)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -TypeDefinition @"
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
public static class FirstRunWindows {
 public delegate bool Callback(IntPtr h,IntPtr p);
 [DllImport("user32.dll")] static extern bool EnumWindows(Callback c,IntPtr p);
 [DllImport("user32.dll")] static extern bool EnumChildWindows(IntPtr h,Callback c,IntPtr p);
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h,out uint id);
 [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern IntPtr SendMessageTimeout(IntPtr h,uint msg,IntPtr w,StringBuilder text,uint flags,uint timeout,out IntPtr result);
 [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h,uint msg,IntPtr w,IntPtr l);
 [DllImport("user32.dll")] public static extern bool PrintWindow(IntPtr h,IntPtr dc,uint flags);
 [StructLayout(LayoutKind.Sequential)] public struct Rect {public int Left,Top,Right,Bottom;}
 [DllImport("user32.dll")] public static extern bool GetWindowRect(IntPtr h,out Rect rect);
 public static string Text(IntPtr h){var b=new StringBuilder(32768);IntPtr result;SendMessageTimeout(h,13,(IntPtr)b.Capacity,b,2,1000,out result);return b.ToString();}
 public static IntPtr[] Windows(uint id){var r=new List<IntPtr>();EnumWindows((h,p)=>{uint owner;GetWindowThreadProcessId(h,out owner);if(owner==id&&IsWindowVisible(h))r.Add(h);return true;},IntPtr.Zero);return r.ToArray();}
 public static IntPtr[] Children(IntPtr h){var r=new List<IntPtr>();EnumChildWindows(h,(c,p)=>{r.Add(c);return true;},IntPtr.Zero);return r.ToArray();}
}
"@
$Exe=[IO.Path]::GetFullPath($Exe)
$Report=[IO.Path]::GetFullPath($Report)
$config=Join-Path ([Environment]::GetFolderPath('ApplicationData')) 'Tianji\tianji.config'
if(@(Get-Process -ErrorAction SilentlyContinue | Where-Object {$_.ProcessName -match '^(Mimi|奶龙微端)(\d|$)'}).Count){throw 'Close running Mimi before testing'}
$hadConfig=Test-Path -LiteralPath $config
$original=if($hadConfig){[IO.File]::ReadAllBytes($config)}else{$null}
$oldWebArgs=$env:WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS
$env:WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS='--proxy-server=127.0.0.1:9 --proxy-bypass-list=<-loopback> --disable-background-networking'
$reportData=[ordered]@{version='78.91';executable=$Exe;captionClose=$true;debuggerAttached=$false;scenarios=@();applicationShutdownPassed=$false;allDescendantsExited=$true;passed=$false}
$app=$null
$children=@()
function Press-Confirmation([uint32]$processId,[bool]$yes) {
 foreach($dialog in [FirstRunWindows]::Windows($processId)) {
  if([FirstRunWindows]::Text($dialog) -like '*误点保护*') {
   $pattern=if($yes){'^是|^Yes'}else{'^否|^No'}
   $button=@([FirstRunWindows]::Children($dialog) | Where-Object {[FirstRunWindows]::Text($_) -match $pattern})[0]
   if(!$button){throw 'Confirmation button unavailable'}
   [FirstRunWindows]::PostMessage($button,245,[IntPtr]::Zero,[IntPtr]::Zero) | Out-Null
   return $true
  }
 }
 return $false
}
try {
 $legacy=Start-Process -FilePath $Exe -ArgumentList '--game-flash-print-guard' -PassThru
 $handle=$legacy.Handle
 if(!$legacy.WaitForExit(5000) -or $legacy.ExitCode -ne 0){throw 'Retired helper did not exit'}
 $reportData['retiredHelperExits']=$true
 $legacy.Dispose()
 foreach($scenario in @('existing-config','fresh-tray-config')) {
  if($scenario -eq 'fresh-tray-config') {
   [IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($config)) | Out-Null
   [IO.File]::WriteAllText($config,'{"config":{"HelpShownOnce":true,"MisclickGuard":false,"TrayIcon":true}}',[Text.UTF8Encoding]::new($false))
  }
  $app=Start-Process -FilePath $Exe -WorkingDirectory (Split-Path $Exe) -PassThru
  $handle=$app.Handle
  $deadline=(Get-Date).AddSeconds(30)
  $window=[IntPtr]::Zero
  do {
   Start-Sleep -Milliseconds 250
   foreach($candidate in [FirstRunWindows]::Windows($app.Id)){if([FirstRunWindows]::Text($candidate) -like '*本地测试*'){$window=$candidate}}
  } while($window -eq [IntPtr]::Zero -and !$app.HasExited -and (Get-Date) -lt $deadline)
  if($window -eq [IntPtr]::Zero){throw 'Main window did not open'}
  Start-Sleep -Seconds 3
  $windowControls=@([FirstRunWindows]::Children($window))
  $liveButtons=@($windowControls | Where-Object {[FirstRunWindows]::Text($_) -eq '直播模式'})
  $printButtons=@($windowControls | Where-Object {[FirstRunWindows]::Text($_) -eq '一键打印'})
  if($liveButtons.Count -ne 1 -or $printButtons.Count -ne 1){throw 'Live/print button missing or duplicated'}
  $liveRect=New-Object FirstRunWindows+Rect;$printRect=New-Object FirstRunWindows+Rect
  [FirstRunWindows]::GetWindowRect($liveButtons[0],[ref]$liveRect)|Out-Null
  [FirstRunWindows]::GetWindowRect($printButtons[0],[ref]$printRect)|Out-Null
  if($printRect.Left -le $liveRect.Right -or $printRect.Top -ne $liveRect.Top){throw 'Print button overlaps or is not next to live mode'}
  $reportData['printButtonNextToLiveMode']=$true
  $all=@(Get-CimInstance Win32_Process | Where-Object { $_.CreationDate -ge $app.StartTime })
  $treeIds=[Collections.Generic.HashSet[uint32]]::new();$treeIds.Add([uint32]$app.Id)|Out-Null
  do {$added=$false;foreach($process in $all){if($treeIds.Contains([uint32]$process.ParentProcessId) -and $treeIds.Add([uint32]$process.ProcessId)){$added=$true}}}while($added)
  $children=@($all | Where-Object {$treeIds.Contains([uint32]$_.ProcessId) -and $_.ProcessId -ne $app.Id})
  if(@($children | Where-Object {$_.CommandLine -like '*--game-flash-print-guard*'}).Count){throw 'Forbidden helper spawned'}
  $entry=[ordered]@{scenario=$scenario;childNames=@($children.Name);childIds=@($children.ProcessId);helperAbsent=$true;confirmationCancelVerified=$false}
  if($scenario -eq 'existing-config') {
   $rect=New-Object FirstRunWindows+Rect
   [FirstRunWindows]::GetWindowRect($window,[ref]$rect)|Out-Null
   $bitmap=New-Object Drawing.Bitmap ($rect.Right-$rect.Left),($rect.Bottom-$rect.Top)
   $graphics=[Drawing.Graphics]::FromImage($bitmap);$dc=$graphics.GetHdc()
   [FirstRunWindows]::PrintWindow($window,$dc,2)|Out-Null
   $graphics.ReleaseHdc($dc);$bitmap.Save([IO.Path]::ChangeExtension($Report,'.png'),[Drawing.Imaging.ImageFormat]::Png)
   $graphics.Dispose();$bitmap.Dispose()
  }
  [FirstRunWindows]::PostMessage($window,0x112,[IntPtr]0xF060,[IntPtr]::Zero)|Out-Null
  Start-Sleep -Milliseconds 800
  if(Press-Confirmation $app.Id $false) {
   Start-Sleep -Milliseconds 800
   if($app.HasExited){throw 'Cancel unexpectedly closed the application'}
   $entry['confirmationCancelVerified']=$true
   [FirstRunWindows]::PostMessage($window,0x112,[IntPtr]0xF060,[IntPtr]::Zero)|Out-Null
   Start-Sleep -Milliseconds 800
   if(!(Press-Confirmation $app.Id $true)){throw 'Second confirmation absent'}
  }
  $watch=[Diagnostics.Stopwatch]::StartNew()
  if(!$app.WaitForExit(12000) -or $app.ExitCode -ne 0){throw 'Main process did not exit cleanly'}
  $entry['exitCode']=$app.ExitCode;$entry['exitWaitMs']=$watch.ElapsedMilliseconds
  $app.Dispose();$app=$null
  $deadline=(Get-Date).AddSeconds(25)
  do {$remaining=@($children | Where-Object {$childProcess=Get-Process -Id $_.ProcessId -ErrorAction SilentlyContinue; if($childProcess){try{!$childProcess.HasExited}finally{$childProcess.Dispose()}}});if($remaining.Count){Start-Sleep -Milliseconds 250}}while($remaining.Count -and (Get-Date) -lt $deadline)
  $entry['remainingChildCount']=$remaining.Count
  $entry['childExitWaitMs']=$watch.ElapsedMilliseconds
  $entry['remainingChildren']=@($remaining | Select-Object ProcessId,ParentProcessId,@{n='role';e={if($_.CommandLine -like '*--type=crashpad-handler*'){'WebView2 crash diagnostics'}else{$_.Name}}})
  $reportData.scenarios+=,$entry
  if($remaining.Count){$reportData['allDescendantsExited']=$false}
  if(@($remaining | Where-Object {$_.CommandLine -notlike '*--type=crashpad-handler*'}).Count){throw 'Non-diagnostic child processes remained after main exit'}
 }
 $reportData['applicationShutdownPassed']=$true
 $reportData['passed']=$reportData['allDescendantsExited']
} finally {
 if($app -and !$app.HasExited){Stop-Process -Id $app.Id}
 if($hadConfig){[IO.File]::WriteAllBytes($config,$original);$reportData['originalConfigRestored']=[Convert]::ToBase64String([IO.File]::ReadAllBytes($config)) -eq [Convert]::ToBase64String($original)}
 else {if(Test-Path -LiteralPath $config){Move-Item -LiteralPath $config -Destination ($Report+'.test-config')};$reportData['originalConfigRestored']=$true}
 $env:WEBVIEW2_ADDITIONAL_BROWSER_ARGUMENTS=$oldWebArgs
 $reportData | ConvertTo-Json -Depth 5 | Set-Content -Encoding UTF8 -LiteralPath $Report
 $reportData | ConvertTo-Json -Depth 5
}
if(!$reportData['passed']){exit 2}
