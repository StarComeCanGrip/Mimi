import argparse
import json
import os
from pathlib import Path
import subprocess
import tempfile


ROOT = Path(__file__).resolve().parents[1]


def main():
    parser = argparse.ArgumentParser(description='Compare two trusted local Mimi builds without starting the game.')
    parser.add_argument('baseline', type=Path, help='Directory containing the earlier Mimi.dll and dependencies')
    parser.add_argument('candidate', type=Path, help='Directory containing the new Mimi.dll and dependencies')
    parser.add_argument('--records', type=Path, help='Optional local BattleExperience directory for PP and weather')
    options = parser.parse_args()
    builds = [folder.resolve() for folder in (options.baseline, options.candidate)]
    assemblies = [folder / 'Mimi.dll' for folder in builds]
    if not all(path.is_file() for path in assemblies) or assemblies[0].samefile(assemblies[1]):
        parser.error('Expected two separate builds containing Mimi.dll')
    if options.records and not options.records.is_dir():
        parser.error('Experience directory does not exist')
    records = [options.records.resolve()] if options.records else []

    with tempfile.TemporaryDirectory(prefix='Mimi-ModuleChecks-') as temporary:
        workspace = Path(temporary)
        environment = dict(os.environ, TEMP=temporary, TMP=temporary)
        compiled = {}

        def run(name, *arguments, capture=False):
            if name not in compiled:
                project = ROOT / 'tests' / name
                output = workspace / name
                subprocess.run(['dotnet', 'build', project, '-c', 'Release', '-o', output, '--source', project,
                                '--nologo', '-v:q', '-p:NuGetAudit=false'], cwd=ROOT, env=environment, check=True)
                compiled[name] = output / (name + '.dll')
            print(f'Running {name}', flush=True)
            return subprocess.run(['dotnet', compiled[name], *arguments], check=True, env=environment,
                                  cwd=workspace, stdout=subprocess.PIPE if capture else None).stdout

        def compare(name, values):
            if values[0] != values[1]:
                raise SystemExit(f'{name}: baseline and candidate differ')
            print(f'Matched {name}', flush=True)

        compare('DesktopRuntimeChecks', [run('DesktopRuntimeChecks', path, capture=True) for path in assemblies])
        for name in ('GameDataChecks', 'DataDirectoryChecks', 'BitmapCacheChecks'):
            compare(name, [run(name, path, capture=True) for path in assemblies])
        run('GameDataChecks', '--reload', assemblies[1])
        run('IconPathChecks', assemblies[1])
        for name in ('ReplayCoreChecks', 'ReplayAssemblyChecks', 'CombatHpChecks', 'ProtocolAndUpdateChecks'):
            reports = []
            for index, folder in enumerate(builds):
                report = workspace / f'{name}-{index}.json'
                run(name, assemblies[index] if name == 'CombatHpChecks' else folder, report)
                document = json.loads(report.read_bytes())
                if name == 'ReplayCoreChecks':
                    if document['assertions'] <= 0 or document['checks'] != len(document['observations']):
                        raise SystemExit('Invalid replay report')
                    del document['assertions']
                reports.append(document)
            compare(name, reports)

        run('DesktopRuntimeChecks', '--controller', assemblies[1], capture=True)
        run('ReplayAssemblyChecks', '--delete-many', builds[1])
        run('TeamOrderChecks', assemblies[1])
        run('HoverAnimationChecks', assemblies[1])
        run('PpMigrationChecks', *assemblies, *records)
        for path in assemblies:
            run('WeatherMigrationChecks', path, *records)
        print('Module migration checks passed.')


if __name__ == '__main__':
    main()
