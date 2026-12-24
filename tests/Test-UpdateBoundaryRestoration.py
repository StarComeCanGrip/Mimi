"""Compare unchanged extracted production bodies at controlled update-service boundaries."""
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
parser.add_argument('report', type=Path)
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
observations = []
source_hashes = {}
for label, source_root in [('original', args.original), ('restored', args.restored)]:
    folder = args.stage / label
    folder.mkdir(parents=True, exist_ok=True)
    members_by_type = {}
    source_hashes[label] = {}
    for relative, owner, selected, helpers in [
        ('MxClient/Core/Update/SelfUpdate.cs', 'SelfUpdate',
         ['GetManifestTextAsync' if label == 'restored' else 'trDyZ1uCHXZ'], []),
        ('MxClient/Core/Server/MimiUpdateClient.cs', 'MimiUpdateClient',
         ['FetchManifestAsync', 'DownloadAsync'],
         ['Sha256File', 'ResolveDownloadPath' if label == 'restored' else 'VASykRDMvIF',
          'ReadErrorMessageProperty' if label == 'restored' else 'dDLykQlOZGr'])
    ]:
        path = source_root / relative
        text = path.read_text(encoding='utf-8-sig')
        source_hashes[label][relative] = hashlib.sha256(path.read_bytes()).hexdigest()
        members = []
        for name in selected + helpers:
            pattern = (r'(?m)^(?:\t\[[^\n]+\]\n)*\t(?:public|private) static (?:async )?[^\n]*\b'
                       + re.escape(name) + r'\([^\n]*\)\n\t\{.*?^\t}\n')
            matches = list(re.finditer(pattern, text, re.S))
            if name == 'DownloadAsync':
                matches = [m for m in matches if 'IProgress<' in m.group(0).split('{', 1)[0]]
            if len(matches) != 1:
                raise RuntimeError(f'{label} {owner}.{name}: expected one member, found {len(matches)}')
            member = matches[0].group(0)
            members.append(member)
            machine = re.search(r'AsyncStateMachine\(typeof\((\w+)\)\)', member)
            if machine:
                pattern = (r'(?m)^\t\[StructLayout\(LayoutKind.Auto\)\]\n\t\[CompilerGenerated\]\n'
                           r'\tprivate struct ' + machine[1] + r'\b.*?^\t}\n')
                types = list(re.finditer(pattern, text, re.S))
                if len(types) != 1:
                    raise RuntimeError('State machine extraction is not unique: ' + machine[1])
                members.append(types[0].group(0))
        members_by_type[owner] = members
    (folder / 'Fixture.csproj').write_text('''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>
<OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><LangVersion>12</LangVersion>
<ImplicitUsings>enable</ImplicitUsings><Nullable>enable</Nullable><UseSharedCompilation>false</UseSharedCompilation>
</PropertyGroup></Project>''', encoding='utf-8')
    for owner, members in members_by_type.items():
        namespace = 'MxClient.Core.Update' if owner == 'SelfUpdate' else 'MxClient.Core.Server'
        code = ('using System.Diagnostics;\nusing System.Runtime.CompilerServices;\nusing System.Runtime.InteropServices;\n'
                'using System.Runtime.ExceptionServices;\nusing System.Net;\nusing System.Net.Http.Headers;\n'
                'using System.Security.Cryptography;\nusing System.Text.Json;\nusing Mimi.Deobfuscation;\n'
                'using MxClient.Core.Server;\nnamespace ' + namespace + ';\npublic static partial class ' + owner
                + '\n{\n' + '\n'.join(members) + '\n}\n')
        (folder / (owner + '.cs')).write_text(code, encoding='utf-8')
    (folder / 'BoundaryFixture.cs').write_text((root / 'tests/UpdateBoundaryRestoration/BoundaryFixture.cs').read_text(encoding='utf-8-sig'), encoding='utf-8')
    output = folder.resolve() / 'observations.json'
    command = ['dotnet', 'run', '--project', str(folder / 'Fixture.csproj'), '-c', 'Release', '--', str(output)]
    run = subprocess.run(command, cwd=root, capture_output=True, text=True, encoding='utf-8', errors='replace', timeout=180)
    (folder / 'run.log').write_text(run.stdout + run.stderr, encoding='utf-8')
    if run.returncode:
        print('\n'.join((run.stdout + run.stderr).splitlines()[-20:]))
        raise RuntimeError(f'{label} fixture failed; see {folder / "run.log"}')
    values = json.loads(output.read_text(encoding='utf-8-sig'))
    for value in values:
        if value['delayed'] and value['requests'] > 0 and value['suspensions'] == 0:
            raise RuntimeError('No real suspension: ' + str(value))
        if value['scenario'] == 'success' and value['error'] is not None:
            raise RuntimeError('Success scenario failed: ' + str(value))
    observations.append(values)
    print(label, len(values), 'boundary scenarios completed', flush=True)
if len(observations[0]) != len(observations[1]):
    raise RuntimeError('Scenario inventory differs')
differences = [{'index': i, 'before': a, 'after': b} for i, (a, b) in enumerate(zip(*observations)) if a != b]
result = {'passed': not differences, 'methods': 3, 'scenarios': len(observations[0]), 'sourceHashes': source_hashes,
          'scope': 'Exact extracted production wrappers, state machines and restored methods; controlled HTTP/config/manifest validation boundaries; real temporary files, streams and cancellation; no live operator services.',
          'differences': differences}
args.report.write_text(json.dumps(result, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({k: v for k, v in result.items() if k not in ['differences', 'sourceHashes']}, ensure_ascii=False))
if differences:
    raise RuntimeError(f'{len(differences)} boundary observations differ')
