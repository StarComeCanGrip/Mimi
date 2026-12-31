param([int]$Limit=5000, [string]$Output='baodian-skills.jsonl')
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '../../.deploy_tmp/baodian-ui.ps1')
$file=$ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Output)
$utf8=[Text.UTF8Encoding]::new($false)
$seen=@{}
if(Test-Path -LiteralPath $file){
 foreach($line in [IO.File]::ReadLines($file,$utf8)){
  $record=$line | ConvertFrom-Json
  $seen[$record.key]=$true
 }
}
$docCondition=[Windows.Automation.PropertyCondition]::new([Windows.Automation.AutomationElement]::NameProperty,'Page-Frame')
$textCondition=[Windows.Automation.PropertyCondition]::new([Windows.Automation.AutomationElement]::ControlTypeProperty,[Windows.Automation.ControlType]::Text)
$scope=[Windows.Automation.TreeScope]::Descendants
$cache=[Windows.Automation.CacheRequest]::new()
$cache.Add([Windows.Automation.AutomationElement]::NameProperty)
function Get-BookDocument {
 $docs=$root.FindAll($scope,$docCondition)
 if($docs.Count -lt 1){throw 'Cannot find Baodian page'}
 return $docs[$docs.Count-1]
}
function Get-BookText($doc){
 $token=$cache.Activate()
 try {return $doc.FindAll($scope,$textCondition)} finally {$token.Dispose()}
}
function Read-List {
 $doc=Get-BookDocument
 $items=@(Get-BookText $doc)
 $names=@($items | ForEach-Object {$_.Cached.Name})
 if($names[1] -ne '点此搜索' -or $names[6] -ne '排序' -or $names[8] -ne '筛选'){throw 'Expected skill query list'}
 $entries=[Collections.Generic.List[object]]::new()
 for($index=2;$index -lt $names.Count-7;$index++){
  if($names[$index] -ne '调整' -or $names[$index+2] -ne '威力' -or $names[$index+4] -ne 'PP' -or $names[$index+6] -ne '速度'){continue}
  $key=@($names[$index-2],$names[$index+1],$names[$index+3],$names[$index+5],$names[$index+7]) -join '|'
  $entries.Add([pscustomobject]@{Key=$key;Name=$names[$index-2];Control=$items[$index-2]})
 }
 if(!$entries.Count){throw 'No skill rows'}
 $more=[array]::LastIndexOf($names,'点击加载更多')
 [pscustomobject]@{Rows=$entries; More=if($more -ge 0){$items[$more]};Last=$names[-1]}
}
function Get-Position($item){
 $point=New-Object BookWindow+Point
 [void][BookWindow]::ClientToScreen($handle,[ref]$point)
 $rect=$item.Current.BoundingRectangle
 if($rect.IsEmpty){throw 'Stale item'}
 [pscustomobject]@{X=[int]($rect.X-$point.X+8);Y=[int]($rect.Y-$point.Y+8)}
}
function Bring-IntoView($item){
 $pos=Get-Position $item
 if($pos.Y -lt 186 -or $pos.Y -gt 791){
  $item.GetCurrentPattern([Windows.Automation.ScrollItemPattern]::Pattern).ScrollIntoView()
  Start-Sleep -Milliseconds 320
  $pos=Get-Position $item
 }
 if($pos.Y -lt 186 -or $pos.Y -gt 801){
  $point=New-Object BookWindow+Point
  [void][BookWindow]::ClientToScreen($handle,[ref]$point)
  $delta=if($pos.Y -lt 186){480}else{-480}
  [void][BookWindow]::PostMessage($handle,522,($delta -shl 16),((($point.Y+500) -shl 16) -bor ($point.X+160)))
  Start-Sleep -Milliseconds 380
  $pos=Get-Position $item
 }
 if($pos.Y -lt 180 -or $pos.Y -gt 808){throw ('Outside list: '+$pos.Y)}
 return $pos
}
function Read-Detail($entry){
 for($attempt=0;$attempt -lt 12;$attempt++){
  Start-Sleep -Milliseconds 320
  $detail=Get-BookDocument
  $nodes=@(Get-BookText $detail)
  $texts=@($nodes | ForEach-Object {$_.Cached.Name})
  if($texts[0] -ne '技能资料'){continue}
  $speed=[array]::IndexOf($texts,'速度')
  $from=[array]::IndexOf($texts,'转自')
  $none=[array]::IndexOf($texts,'暂无测试')
  if($speed -lt 6 -or ($from -lt 0 -and $none -lt 0)){continue}
  if($texts[2] -ne $entry.Name){throw ('Wrong detail: '+$texts[2]+' expected '+$entry.Name)}
  $key=@($texts[2],$texts[$speed-5],$texts[$speed-3],$texts[$speed-1],$texts[$speed+1]) -join '|'
  if($key -ne $entry.Key){throw ('Detail metadata mismatch: '+$key+' / '+$entry.Key)}
  $start=$speed+2
  $hit=''
  if($texts[$start] -match '必中|命中率'){$hit=$texts[$start];$start++}
  $desc=$texts[$start]
  $analysis=''; $author=''; $date=''
  if($from -ge 0){
   if($from -le $start+1){throw 'Missing analysis body'}
   $analysis=($texts[($start+1)..($from-1)] | Where-Object {$_.Trim()}) -join "`n"
   $author=$texts[$from+1]
   if($texts[$from+2] -match '^(\d{4}年)?\d{1,2}月\d{1,2}日$'){$date=$texts[$from+2]}
  }
  return [ordered]@{key=$entry.Key;name=$entry.Name;hit=$hit;description=$desc;analysis=$analysis;author=$author;date=$date;status=if($analysis){'verified'}else{'no_test'}}
 }
 throw ('Detail not ready: '+$entry.Name+' / '+(($texts | Select-Object -First 23) -join '|'))
}
$added=0; $stalled=0; $prevLast=''
while($added -lt $Limit){
 if(Test-Path -LiteralPath ($file+'.stop')){break}
 $list=Read-List
 $entry=$null
 foreach($candidate in $list.Rows){if(!$seen.ContainsKey($candidate.Key)){$entry=$candidate;break}}
 if(!$entry){
  if(!$list.More){if($list.Last -match '到底了|没有更多'){Write-Output 'Reached end';break};throw ('Unexpected list end: '+$list.Last)}
  if($list.Rows[-1].Key -eq $prevLast){$stalled++}else{$stalled=0}
  if($stalled -gt 3){throw 'Loading more stalled'}
  $prevLast=$list.Rows[-1].Key
  try{$pos=Bring-IntoView $list.More; if($pos.X -ge 145 -and $pos.X -lt 210){Select-BookItem $pos.X $pos.Y}}catch [Windows.Automation.ElementNotAvailableException]{}
  Start-Sleep -Milliseconds 1100
  continue
 }
 $pos=Bring-IntoView $entry.Control
 if($pos.X -lt 55 -or $pos.X -gt 90 -or $entry.Control.Current.Name -ne $entry.Name){throw 'Skill row changed'}
 Select-BookItem $pos.X $pos.Y
 $record=Read-Detail $entry
 [IO.File]::AppendAllText($file,(ConvertTo-Json -InputObject $record -Compress)+"`n",$utf8)
 $seen[$entry.Key]=$true
 $added++
 Write-Output ('{0} {1} {2} chars={3}' -f $seen.Count,$entry.Name,$record.status,$record.analysis.Length)
 Start-Sleep -Milliseconds 330
 Select-BookItem 21 42
 Start-Sleep -Milliseconds 520
}
