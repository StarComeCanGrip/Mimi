"""Compare extracted query bodies, keeping the original handler leak visible.

Only the corrected reference replaces its mismatched event delegates. Clock,
transport and parser boundaries are controlled; this is not a live-game test.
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
parser.add_argument('--member-names', type=Path)
args = parser.parse_args()
member_names = json.loads(args.member_names.read_text(encoding='utf-8-sig')) if args.member_names else {}
root = Path(__file__).resolve().parents[1]
names = dict(zip(
    ['exWymZXsjLE', 'O0ZymCIxfhs', 'yNUymh6JscC', 'E5lymRRFP5E', 'loHymNWPqJx', 'TAiym2tpPeK', 'iPcymwRMuHQ', 'Mtlym935hOv', 'PaAymQslq2K'],
    ['QueryRankAsync', 'QueryOwnGuardianAsync', 'QueryPlayerAsync', 'QueryLadderAsync', 'QueryOnlineSecondsAsync', 'RefreshElementLadderTeamAsync', 'RefreshSettledRankAsync', 'RequestQueryFrameAsync', 'NextQuerySerial']))
support = ['CallbackScope430_0', 'CallbackScope435_0', 'CallbackScope436_0', 'CallbackScope438_0', 'CallbackScope442_0']


def extract(text, name):
    pattern = r'(?m)^(?:\t\[[^\n]+\]\n)*\t(?:private|internal) [^\n]*\b' + re.escape(name) + r'\b[^\n]*(?:\n\t\t[^\n]+)*\n\t\{.*?^\t}\n'
    matches = list(re.finditer(pattern, text, re.S))
    assert len(matches) == 1, (name, len(matches))
    return matches[0][0]


for variant in ['original', 'corrected', 'restored']:
    path = args.restored if variant == 'restored' else args.original
    source = path.read_text(encoding='utf-8-sig')
    members = []
    machines = []
    for old, new in names.items():
        if old == 'PaAymQslq2K':
            continue  # A deterministic serial belongs to the test boundary.
        block = extract(source, new if variant == 'restored' else old)
        members.append(block)
        machine = re.search(r'AsyncStateMachine\(typeof\((\w+)\)\)', block)
        if machine:
            machines.append(machine[1])
    if variant != 'restored':
        members += [extract(source, n) for n in machines + support]
    code = '\n'.join(members)
    if variant == 'corrected':
        # Preserve the old machine and all branches; change delegate identity only.
        target = 'private struct RequestQueryFrameAsyncStateMachine : IAsyncStateMachine\n\t{'
        assert code.count(target) == 1
        code = code.replace(target, target + '\n\t\tprivate Action<Adf.Frame> registeredHandler;')
        assert code.count('battleWatcher.FrameIn += delegate(Adf.Frame frame2)') == 1
        code = code.replace('battleWatcher.FrameIn += delegate(Adf.Frame frame2)', 'registeredHandler = delegate(Adf.Frame frame2)')
        marker = '\n\t\t\t\t\t\tgoto IL_0116;'
        assert code.count(marker) == 1
        code = code.replace(marker, '\n\t\t\t\t\t\tbattleWatcher.FrameIn += registeredHandler;' + marker)
        code, count = re.subn(r'RequestQueryFrameAsyncStateMachine callbackState2 = this;\s*battleWatcher.FrameIn -= delegate\(Adf.Frame frame2\).*?\n\s*};',
                              'battleWatcher.FrameIn -= registeredHandler;', code, flags=re.S)
        assert count == 1
    code = re.sub(r'\b(?:' + '|'.join(names) + r')\b', lambda m: names[m[0]], code)
    if member_names:
        code = re.sub(r'\b(?:' + '|'.join(member_names) + r')\b', lambda m: member_names[m[0]], code)
    code = re.sub(r'(\b[\w.]+)\.WaitAsync\(TimeSpan\.FromSeconds\(', r'TestClock.Wait(\1, TimeSpan.FromSeconds(', code)
    code = code.replace('Environment.TickCount64', 'TestClock.Ticks')
    folder = args.stage / variant
    folder.mkdir(parents=True, exist_ok=True)
    (folder / 'Fixture.csproj').write_text('''<Project Sdk="Microsoft.NET.Sdk"><PropertyGroup>
<OutputType>Exe</OutputType><TargetFramework>net8.0</TargetFramework><LangVersion>12</LangVersion>
<ImplicitUsings>enable</ImplicitUsings><Nullable>annotations</Nullable><UseSharedCompilation>false</UseSharedCompilation>
</PropertyGroup></Project>''', encoding='utf-8')
    fixture = (root / 'tests/BattleQueryRestoration/BoundaryFixture.cs').read_text(encoding='utf-8')
    if member_names:
        fixture = re.sub(r'\b(?:' + '|'.join(member_names) + r')\b', lambda m: member_names[m[0]], fixture)
    (folder / 'BoundaryFixture.cs').write_text(fixture, encoding='utf-8')
    (folder / 'Extracted.cs').write_text('using System.Buffers.Binary;\nusing System.Diagnostics;\nusing System.Runtime.CompilerServices;\nusing System.Runtime.InteropServices;\npartial class BattleWatcher\n{\n' + code + '}\n', encoding='utf-8')
    (folder / 'source.json').write_text(json.dumps({'variant': variant, 'file': str(path), 'sha256': hashlib.sha256(path.read_bytes()).hexdigest(),
        'boundarySubstitutions': ['transport', 'parsers', 'query cache', 'serial', 'clock', 'Task.WaitAsync'],
        'correction': 'One stored delegate used for both FrameIn subscription and unsubscription' if variant == 'corrected' else None}, indent=2), encoding='utf-8')
    run = subprocess.run(['dotnet', 'run', '--project', str(folder / 'Fixture.csproj'), '-c', 'Debug', '--', str((folder / 'observations.json').resolve())],
        cwd=root, capture_output=True, text=True, encoding='utf-8', errors='replace', timeout=180)
    (folder / 'run.log').write_text(run.stdout + run.stderr, encoding='utf-8')
    if run.returncode:
        print((run.stdout + run.stderr)[-7000:])
        raise RuntimeError(variant + ' fixture failed')
    print(variant, run.stdout.strip().splitlines()[-1], flush=True)

reports = {v: json.loads((args.stage / v / 'observations.json').read_text(encoding='utf-8-sig')) for v in ['original', 'corrected', 'restored']}
differences = [{'before': a, 'after': b} for a, b in zip(reports['corrected'], reports['restored']) if a != b]
assert len(reports['corrected']) == len(reports['restored'])
(args.stage / 'differences.json').write_text(json.dumps(differences, ensure_ascii=False, indent=2), encoding='utf-8')
assert not differences, 'Restored workflow differs from identity-corrected original'
rows = reports['restored']
assert all(r['after']['handlers'] == 0 and not r['after']['lockHeld'] for r in rows)
for row in rows:
    if row['mode'] == 'normal':
        assert row['error'] is None, row
        assert row['after']['injections'] == 1, row
        assert row['value'] is not None or row['method'] == 'settled', row
        if row['deferred']:
            assert row['pending']['suspended'] and row['pending']['handlers'] == 1 and not row['pending']['lockHeld'], row
raw_differences = sum(a != b for a, b in zip(reports['original'], rows))
assert raw_differences > 0, 'The reference fixture did not reproduce the event leak'
report = {'status': 'passed', 'methods': 8, 'scenarios': len(rows), 'rawOriginalDifferences': raw_differences,
          'correctedOriginalMatched': True, 'handlerCleanupPassed': True,
          'scope': 'Exact extracted production bodies with controlled transport/parser/cache/time boundaries; not live-game coverage.'}
(args.stage / 'comparison.json').write_text(json.dumps(report, indent=2), encoding='utf-8')
print(json.dumps(report))
