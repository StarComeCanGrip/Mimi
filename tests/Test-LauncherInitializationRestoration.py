"""Exercise exact startup bodies, with the two task-reset defects tracked explicitly."""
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
parser.add_argument('--variant', choices=['original', 'corrected', 'restored'], action='append', required=True)
parser.add_argument('--names', type=Path)
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
for variant in args.variant:
    source = args.restored if variant == 'restored' else args.original
    code = source.read_text(encoding='utf-8-sig')
    pattern = r'(?m)^(?:\t\[[^\n]+\]\n)*\tprotected override (?:async )?void OnShown\(EventArgs e\)\n\t\{.*?^\t}\n'
    matches = list(re.finditer(pattern, code, re.S))
    assert len(matches) == 1, 'OnShown extraction must be unique'
    members = matches[0].group(0)
    machine = re.search(r'AsyncStateMachine\(typeof\((\w+)\)\)', members)
    if machine:
        pattern = r'(?m)^\t\[StructLayout\(LayoutKind.Auto\)\]\n\t\[CompilerGenerated\]\n\tprivate struct ' + machine[1] + r'\b.*?^\t}\n'
        matches = list(re.finditer(pattern, code, re.S))
        assert len(matches) == 1
        state = matches[0].group(0)
        if variant == 'corrected':
            first = '\t\t\t\tTask<bool> sjxptFu1h = default(Task<bool>);\n'
            second = '\t\t\t\tbrkpwkpikD = default(Task);\n'
            assert state.count(first) == state.count(second) == 1
            state = state.replace(first, '').replace(second, '')
            anchor = 'Task brkpwkpikD = default;\n'
            assert state.count(anchor) == 1
            state = state.replace(anchor, anchor + 'Task<bool> sjxptFu1h = default;\n')
        members += '\n' + state
    elif variant != 'restored':
        raise RuntimeError('Original source no longer contains the state machine')
    fixture = (root/'tests/LauncherInitializationRestoration/BoundaryFixture.cs').read_text(encoding='utf-8')
    if variant == 'restored' and args.names:
        names = json.loads(args.names.read_text(encoding='utf-8-sig'))
        fixture = re.sub(r'\b(?:' + '|'.join(map(re.escape, names)) + r')\b', lambda m: names[m[0]], fixture)
    folder = args.stage/variant
    folder.mkdir(parents=True, exist_ok=True)
    (folder/'Fixture.csproj').write_text('<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup><OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><LangVersion>12</LangVersion><ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><UseSharedCompilation>false</UseSharedCompilation></PropertyGroup></Project>', encoding='utf-8')
    (folder/'BoundaryFixture.cs').write_text(fixture, encoding='utf-8')
    (folder/'LauncherForm.cs').write_text('using System.Diagnostics;\nusing System.Runtime.CompilerServices;\nusing System.Runtime.InteropServices;\nusing Mimi.Deobfuscation;\ninternal partial class LauncherForm\n{\n' + members + '}\n', encoding='utf-8')
    (folder/'source.json').write_text(json.dumps({'source':str(source), 'sha256':hashlib.sha256(source.read_bytes()).hexdigest(), 'variant':variant, 'corrections':['Hoist verification task declaration without resetting the assigned task', 'Remove loading task reset before awaiting'] if variant == 'corrected' else []}, indent=2), encoding='utf-8')
    run = subprocess.run(['dotnet','run','--project',str(folder/'Fixture.csproj'),'-c','Release','--',str((folder/'observations.json').resolve())],cwd=root,capture_output=True,text=True,encoding='utf-8',errors='replace',timeout=120)
    (folder/'run.log').write_text(run.stdout+run.stderr,encoding='utf-8')
    if run.returncode:
        print('\n'.join((run.stdout+run.stderr).splitlines()[-20:]))
        raise RuntimeError(variant+' fixture failed')
    print(variant,run.stdout.strip().splitlines()[-1],flush=True)
