"""Compare exact old/new UI workflows against the same real planning/data assembly."""
import argparse
import hashlib
import json
from pathlib import Path
import re
import subprocess
from xml.sax.saxutils import escape

parser = argparse.ArgumentParser()
parser.add_argument('original', type=Path)
parser.add_argument('restored', type=Path)
parser.add_argument('baseline', type=Path)
parser.add_argument('stage', type=Path)
parser.add_argument('report', type=Path)
parser.add_argument('--names', type=Path)
parser.add_argument('--restored-names', type=Path)
parser.add_argument('--workflow', choices=['health', 'aodenuo', 'onehp'], default='health')
parser.add_argument('--settlement-method', choices=['wEbHPLkYK6I', 'ReadSettledHpAsync'], default='wEbHPLkYK6I')
args = parser.parse_args()
root = Path(__file__).resolve().parents[1]
names = {'njSVOvwpc4': 'RunCustomHealthPressureAsync', 'kW3WLolcnZ': 'RunSnowHealthPressureAsync'}
machines = ['RunPressureAsyncStateMachine', 'RunSnowFortyPressureAsyncStateMachine']
support = [f'CallbackScope592_{i}' for i in range(4)] + [f'CallbackScope978_{i}' for i in range(6)]
if args.workflow == 'aodenuo':
    if not args.names:
        parser.error('--workflow aodenuo requires the reviewed shared-session --names mapping')
    names = {'cy27u15QAk': 'RunAodenuoSuppressionAsync'}
    machines = ['RunAodenuoSuppressionAsyncStateMachine']
    support = [f'CallbackScope19_{i}' for i in range(3)]
if args.workflow == 'onehp':
    if not args.names:
        parser.error('--workflow onehp requires the reviewed shared-session --names mapping')
    names = {'caaWc4q87u': 'RunOneHpHealthPressureAsync'}
    machines = ['RunOneHpPressureAsyncStateMachine']
    support = [f'CallbackScope973_{i}' for i in range(10)]
results, provenance = [], {}
for label, source in [('original', args.original), ('restored', args.restored)]:
    text = source.read_text(encoding='utf-8-sig')
    members = []
    for old, new in names.items():
        name = old if label == 'original' else new
        match = re.search(r'(?m)^(?:(?:\t| {4})\[[^\n]*\]\n)*(?:\t| {4})private (?:async )?Task<[^\n]*\b'
                          + name + r'\([^\n]*\)\s*\n(?:\t| {4})\{.*?\n(?:\t| {4})}', text, re.S)
        if not match:
            raise ValueError(f'Missing method: {name}')
        members.append(match[0])
    if label == 'original':
        for name in machines + support:
            match = re.search(r'(?m)^(?:\t\[[^\n]*\]\n)*\tprivate (?:sealed )?(?:struct|class) '
                              + name + r'\b.*?\n\t}', text, re.S)
            if not match:
                raise ValueError(f'Missing type: {name}')
            members.append(match[0])
    if args.workflow == 'onehp':
        original_text = args.original.read_text(encoding='utf-8-sig')
        for pattern in [r'(?m)^\tprivate static bool PLfWrvo3DF\([^\n]*\)\s*\n\t\{.*?\n\t}',
                        r'(?m)^(?:\t\[[^\n]*\]\n)*\tprivate sealed class CallbackScope974_0\b.*?\n\t}']:
            match = re.search(pattern, original_text, re.S)
            if not match:
                raise ValueError('Missing actual transition attack predicate')
            members.append(match[0])
    folder = args.stage.resolve() / label
    folder.mkdir(parents=True, exist_ok=True)
    assembly = args.baseline.resolve() / 'Mimi.dll'
    security = args.baseline.resolve() / 'Mimi.Security.dll'
    project = f'''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>
<OutputType>Exe</OutputType><TargetFramework>net8.0-windows</TargetFramework><UseWindowsForms>true</UseWindowsForms>
<LangVersion>12</LangVersion><PlatformTarget>x64</PlatformTarget><ImplicitUsings>enable</ImplicitUsings>
<Nullable>annotations</Nullable><UseSharedCompilation>false</UseSharedCompilation>
<DefineConstants>{args.workflow.upper() if args.workflow != 'health' else ''}</DefineConstants>
</PropertyGroup><ItemGroup><Reference Include="Mimi"><HintPath>{escape(str(assembly))}</HintPath></Reference>
<Reference Include="Mimi.Security"><HintPath>{escape(str(security))}</HintPath></Reference></ItemGroup></Project>'''
    (folder / 'Fixture.csproj').write_text(project, encoding='utf-8')
    fixture = (root / 'tests/HealthPressureRestoration/BoundaryFixture.cs').read_text(encoding='utf-8-sig')
    if label == 'restored' or args.workflow in ['aodenuo', 'onehp']:
        fixture_names = dict(names) if label == 'restored' else {}
        if args.names:
            fixture_names.update(json.loads(args.names.read_text(encoding='utf-8-sig')))
        if label == 'restored' and args.restored_names:
            fixture_names.update(json.loads(args.restored_names.read_text(encoding='utf-8-sig')))
        fixture = re.sub(r'\b(?:' + '|'.join(map(re.escape, fixture_names)) + r')\b', lambda m: fixture_names[m[0]], fixture)
    (folder / 'BoundaryFixture.cs').write_text(fixture, encoding='utf-8')
    if args.workflow == 'onehp':
        extra = (root / 'tests/HealthPressureRestoration/OneHpBoundaryFixture.cs').read_text(encoding='utf-8-sig')
        extra = re.sub(r'\b(?:' + '|'.join(map(re.escape, fixture_names)) + r')\b', lambda m: fixture_names[m[0]], extra)
        binding = '.GetMethod("wEbHPLkYK6I", BindingFlags.NonPublic | BindingFlags.Static)'
        if extra.count(binding) != 1:
            raise ValueError('Expected one settlement delegate binding')
        extra = extra.replace(binding, f'.GetMethod("{args.settlement_method}", BindingFlags.NonPublic | BindingFlags.Static)', 1)
        (folder / 'OneHpBoundaryFixture.cs').write_text(extra, encoding='utf-8')
    extracted = ('using System.Diagnostics;\nusing System.Runtime.CompilerServices;\nusing System.Runtime.InteropServices;\n'
                 'using System.Runtime.ExceptionServices;\nusing Mimi.Huiying;\nusing MxClient.Core.Combat;\n'
                 'namespace HealthPressureRestoration;\ninternal partial class GameForm\n{\n'
                 + '\n\n'.join(members) + '\n}\n')
    if args.workflow == 'onehp':
        # Bind either reviewed source name to the selected real assembly method.
        for name in ['wEbHPLkYK6I', 'ReadSettledHpAsync']:
            extracted = extracted.replace(f'PressureOneHp.{name}(', 'Probe.ReadSettledHpAsync(')
    if label == 'restored' and args.restored_names:
        restored_names = json.loads(args.restored_names.read_text(encoding='utf-8-sig'))
        extracted = re.sub(r'\b(?:' + '|'.join(map(re.escape, restored_names)) + r')\b', lambda m: restored_names[m[0]], extracted)
    (folder / 'Extracted.cs').write_text(extracted, encoding='utf-8')
    output = folder / 'observations.json'
    run = subprocess.run(['dotnet', 'run', '--project', str(folder / 'Fixture.csproj'), '-c', 'Debug', '--', str(output)],
                         cwd=root, capture_output=True, text=True, encoding='utf-8', errors='replace', timeout=180)
    (folder / 'run.log').write_text(run.stdout + run.stderr, encoding='utf-8')
    if run.returncode:
        print((run.stdout + run.stderr)[-10000:])
        raise RuntimeError(f'{label} fixture failed')
    results.append(json.loads(output.read_text(encoding='utf-8-sig')))
    provenance[label] = {'file': str(source), 'sha256': hashlib.sha256(source.read_bytes()).hexdigest(),
                         'extractedSha256': hashlib.sha256(extracted.encode()).hexdigest()}
if len(results[0]) != len(results[1]):
    raise RuntimeError(f'Scenario inventory differs: {len(results[0])} vs {len(results[1])}')
differences = [{'index': i, 'before': a, 'after': b} for i, (a, b) in enumerate(zip(*results)) if a != b]
report = {'passed': not differences, 'scenarios': len(results[0]), 'provenance': provenance,
          'planningAssemblySha256': hashlib.sha256((args.baseline / 'Mimi.dll').read_bytes()).hexdigest(),
          'workflow': args.workflow,
          'settlementMethod': args.settlement_method if args.workflow == 'onehp' else None,
          'scope': 'Extracted production workflows; real TeamPet/PressurePotions/SnowPressurePlan/PressureOneHp/AodenuoSuppression and controlled UI/session/roster boundaries. No live game.',
          'differences': differences}
args.report.write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')
print(json.dumps({k: v for k, v in report.items() if k != 'differences'}, ensure_ascii=False))
if differences:
    raise RuntimeError(f'{len(differences)} observations differ; inspect {args.report}')
