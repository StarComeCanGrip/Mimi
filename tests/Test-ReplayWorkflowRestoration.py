"""Compare extracted replay bodies with controlled time, storage and UI boundaries.

The corrected variant changes only the two mismatched FrameIn subscription pairs.
All variants use identical clock/task boundaries; no production assembly is patched.
"""
import argparse
import hashlib
import json
from pathlib import Path
import re
import subprocess

parser = argparse.ArgumentParser()
parser.add_argument('original', type=Path)
parser.add_argument('restored', type=Path)
parser.add_argument('stage', type=Path)
parser.add_argument('--variant', action='append', choices=['original', 'corrected', 'restored'], required=True)
parser.add_argument('--names', type=Path)
parser.add_argument('--core-names', type=Path, help='Map current replay-core identifiers back to the existing boundary fixture')
parser.add_argument('--library-members', type=Path, help='Adapt only panel/storage member access to the existing boundary fixture')
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
methods = ['P1oWCxvn3k', 'IoXWksqoTj', 'vDJWRw3t7x', 'WT9WQYQTRo', 'hEsWN7R2D5']
types = ['RefreshReplayListAsyncStateMachine', 'RemoveReplaysAsyncStateMachine', 'PlayReplayAsyncStateMachine',
         'PlayReplayBroadcastAsyncStateMachine', 'PlayReplayInGameAsyncStateMachine', 'CallbackScope1036_0',
         'CallbackScope1044_0', 'CallbackScope1040_0', 'CallbackScope1040_1', 'CallbackScope1041_0']
helper_names = dict(zip(
    ['CallbackScope1041_0','TJ10gwpdFqC','hJF0gCaZ881','mOV0ghPPq3t','rl30gX4vSUr','KBa0gRC6bpb','D0r0gQoTKp8',
     'O200gNmEwwy','q3a0g2Hj2Sq','iw10g9AYVAP','LEp0gkY5fDl','VRk0gpA5UPM','Sgh0gsEeej1','CBL0gT1V7UY',
     'mTo0gA8ehBq','icy0g1SE1eJ','BY50gfxtnXb','mZ80gzR3JJ5','Dev0HbundJF','WMV0gWMPYH8','Jge0gqO8LqY',
     'N1P0gvJTGYq','roI0gBWsbjW','HjE0gjiWNsx','aGr0gZk5C0X','cc80gUucdkx','XJN0gm7QdTX','o0T0gtEP3We'],
    ['InGameReplaySession','LiveBattleDetected','Watcher','OriginalRecordFrames','Owner','Host','TotalRounds',
     'Rounds','AwaitingAnimation','Cancellation','Mirror','RoundCounter','StartDelivered','BroadcastGeneration',
     'ReadyDelivered','LastResultBody','LastResultStep','FinishDelivered','File','OnLiveFrame','IsCurrent',
     'HasExitedBattle','SetFastForward','UpdateFastForward','DeliverFramesAsync','WaitForClientCommandAsync',
     'WaitForNotificationAsync','WaitForRoundAnimationAsync']))

def rename(text, names):
    if not names:
        return text
    return re.sub(r'\b(?:'+'|'.join(map(re.escape,names))+r')\b',lambda m:names[m[0]],text)

def extract(source, name):
    pattern = r'(?m)^(?:\t\[[^\n]+\]\n)*\tprivate [^\n]*\b'+re.escape(name)+r'\b[^\n]*\n\t\{.*?^\t}\n'
    matches = list(re.finditer(pattern,source,re.S))
    assert len(matches)==1,(name,len(matches))
    return matches[0][0]

for variant in args.variant:
    if variant == 'restored':
        replay = args.restored / 'Replay' if (args.restored / 'Replay' / 'GameForm.ReplayLibrary.cs').is_file() else args.restored
        files = [replay / f'GameForm.{part}.cs' for part in
                 ('ReplayLibrary', 'ReplayPlayback', 'InGameReplay', 'InGameReplaySession')]
        code = '\n'.join(p.read_text(encoding='utf-8-sig') for p in files)
        names = json.loads(args.names.read_text(encoding='utf-8-sig')) if args.names else {}
        members = '\n'.join(extract(code,names.get(n,n)) for n in methods)
        members += '\n'+'\n'.join(extract(code,n) for n in ['ReplayRemovalSession','BroadcastReplaySession','InGameReplaySession'])
        members = rename(members, {'PruneReplayAccount': 'jWcWWYZS8Q'})
        hashes = {str(p):hashlib.sha256(p.read_bytes()).hexdigest() for p in files}
    else:
        code = args.original.read_text(encoding='utf-8-sig')
        members = '\n'.join(extract(code,n) for n in methods+types)
        if variant=='corrected':
            for index,scope,target,method,operation in [
                (62,'_003C_003E8__2','b','p0M0gYsOpen','+='),
                (64,'_003C_003E8__2','b','p0M0gYsOpen','-='),
                (77,'_003C_003E8__1','_003C_003E8__1.hJF0gCaZ881','WMV0gWMPYH8','+='),
                (78,'_003C_003E8__1','_003C_003E8__1.hJF0gCaZ881','WMV0gWMPYH8','-=')]:
                pattern=r'var callbackState'+str(index)+r' = this;\s*'+re.escape(target+'.FrameIn '+operation)+r' delegate\(Adf.Frame f\).*?\n\s*};'
                members,count=re.subn(pattern,target+'.FrameIn '+operation+' '+scope+'.'+method+';',members,flags=re.S)
                assert count==1,(index,count)
        members=rename(members,helper_names)
        names={}
        hashes={str(args.original):hashlib.sha256(args.original.read_bytes()).hexdigest()}
    members=members.replace('Task.Delay(', 'Clock.Delay(').replace('Task.Run(', 'Work.Run(')
    if variant == 'restored' and args.core_names:
        core_names=json.loads(args.core_names.read_text(encoding='utf-8-sig'))
        members=rename(members,{new:old for old,new in core_names.items()})
        members=members.replace('opening.Decision','opening.syy0ZXO4cj3()').replace('opening.BattleStarted','opening.jpq0ZQNtFNS()')
        for name,value in [('BattleStarted',0),('InvitationAccepted',1),('InvitationDeclined',2)]:
            members=members.replace('InGameReplay.ReplayWaitOutcome.'+name,'(InGameReplay.ReplayWaitOutcome)'+str(value))
    if variant == 'restored' and args.library_members:
        library_map=json.loads(args.library_members.read_text(encoding='utf-8-sig'))
        receiver=r'(\b(?:panel|_recordingPanel)\??\.)'
        for old in ['RNey50yHOK5','dSHy5H4JlWh','oCHyrAxTYGU','k1byr1RdPhA','SsTy5PiNSXd','vX6y5gHH6r1']:
            members=re.sub(receiver+re.escape(library_map['Names'][old])+r'(?=\()',lambda m:m[1]+old,members)
        for old in ['Iihy5BH5Jkl','r9ly5Zg8dpB']:
            members=re.sub(receiver+library_map['Access'][old]['Name']+r'\b',lambda m:m[1]+old+'()',members)
        members=members.replace('ReplayAccountStorage.TryDelete(', 'ReplayAccountStorage.rSFyT7n5HaZ(')
    members=members.replace('Environment.TickCount64','Clock.Ticks').replace('DateTime.Now','Clock.Now')
    members=re.sub(r'(\b\w+)\.WaitAsync\(TimeSpan.FromMilliseconds\(',r'Clock.WaitAsync(\1, TimeSpan.FromMilliseconds(',members)
    fixture=rename((root/'tests/ReplayWorkflowRestoration/BoundaryFixture.cs').read_text(encoding='utf-8'),names)
    folder=args.stage/variant;folder.mkdir(parents=True,exist_ok=True)
    (folder/'Fixture.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><LangVersion>12</LangVersion><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><UseSharedCompilation>false</UseSharedCompilation></PropertyGroup></Project>',encoding='utf-8')
    (folder/'BoundaryFixture.cs').write_text(fixture,encoding='utf-8')
    (folder/'GameForm.cs').write_text('using System.Buffers.Binary;\nusing System.ComponentModel;\nusing System.Diagnostics;\nusing System.Runtime.CompilerServices;\nusing System.Runtime.ExceptionServices;\nusing System.Runtime.InteropServices;\ninternal partial class GameForm\n{\n'+members+'}\n',encoding='utf-8')
    (folder/'source.json').write_text(json.dumps({'variant':variant,'hashes':hashes,'boundarySubstitutions':['Task.Delay','Task.Run','Environment.TickCount64','DateTime.Now','Task.WaitAsync'],'corrections':['Reuse the broadcast FrameIn handler for removal','Reuse the in-game FrameIn handler for removal'] if variant=='corrected' else []},ensure_ascii=False,indent=2),encoding='utf-8')
    run=subprocess.run(['dotnet','run','--project',str(folder/'Fixture.csproj'),'-c','Release','--',str((folder/'observations.json').resolve())],cwd=root,capture_output=True,text=True,encoding='utf-8',errors='replace',timeout=180)
    (folder/'run.log').write_text(run.stdout+run.stderr,encoding='utf-8')
    if run.returncode:
        print('\n'.join((run.stdout+run.stderr).splitlines()[-25:]))
        raise RuntimeError(variant+' fixture failed')
    print(variant,run.stdout.strip().splitlines()[-1],flush=True)

if all((args.stage/v/'observations.json').exists() for v in ['original','corrected','restored']):
    observations={v:json.loads((args.stage/v/'observations.json').read_text(encoding='utf-8-sig'))
                  for v in ['original','corrected','restored']}
    assert observations['corrected']==observations['restored'], 'Restoration differs from the corrected original'
    rows=observations['restored']['results']
    by_name={row['Name']:row for row in rows}
    for row in rows:
        assert not row['after']['refreshRunning'],row['Name']
        assert all(row['after'][key]==0 for key in ['FrameHandlers','ClientHandlers','BodyHandlers']),row['Name']
        assert not row['laterSessionCancelled'],row['Name']
        assert not row['error'] or ('limit' not in row['error'] and 'Fixture' not in row['error']),row['Name']
    for deferred in ['False','True']:
        normal=by_name[f'ingame-normal-{deferred}']
        assert normal['error'] is None and 'progress:2/2' in normal['events']
        assert any('继续播放普通战报' in event for event in by_name[f'ingame-animation-timeout-{deferred}']['events'])
        for option in ['wait-timeout','wait-zero','notification-timeout']:
            assert by_name[f'helper-{option}-{deferred}']['returnValue'] is False
        for change in ['account','root','panel-disposed']:
            assert by_name[f'remove-normal-{change}-{deferred}']['after']['Deletes']==0
    report={'status':'passed','scenarios':len(rows),
            'observations':sum(len(row['events'])+len(row['after'])+3 for row in rows),
            'correctedOriginalMatched':True,
            'rawOriginalDifferences':sum(a!=b for a,b in zip(observations['original']['results'],rows)),
            'productionCorrections':['Reuse broadcast FrameIn delegate when unsubscribing','Reuse in-game FrameIn delegate when unsubscribing'],
            'scope':'Exact extracted method bodies with controlled time, storage and UI/session boundaries; not a live-game test.'}
    (args.stage/'comparison.json').write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding='utf-8')
    print(f"Matched {len(rows)} scenarios and verified cleanup, cancellation, deletion and timeout invariants.")
