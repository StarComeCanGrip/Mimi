"""Exercise the current 奥德诺 workflow against the offline roster and battle fixture."""

from pathlib import Path
import re
import subprocess
import tempfile
from xml.sax.saxutils import escape

here = Path(__file__).resolve().parent
project = here.parents[1] / "src/Mimi"
import os
build = Path(os.environ.get("MIMI_BUILD_DIR", project / "bin/Debug/net8.0-windows"))
if not (build / "Mimi.dll").exists():
    raise SystemExit("Run dotnet build src/Mimi/Mimi.csproj -c Debug first")

names = {
    "cy27u15QAk": "RunAodenuoSuppressionAsync",
    "H8kHTBTAtHF": "ResumeRosterRecoveryAsync",
    "Ci3HTIpKldw": "ReadRoutineRosterAsync",
    "EPNHTW02q2Z": "ReadRoutineWarehouseAsync",
    "BQGHTavp2bp": "RegisterRecoveryPet",
    "EiEHTqsThBd": "SetRoutineRosterAsync",
    "U8OHTjg3DQt": "ReviveRoutinePetAsync",
    "F3dHTvsucng": "RestoreRoutineRosterAsync",
    "NHGHkUWE5mU": "ReadPressureInventoryAsync",
    "c3RHkn3XZA8": "StartRoutineBattleAsync",
    "xa9HkCGBeL7": "PressLeadHealthAsync",
    "W30HkhsAQZW": "ClosePressureBattleAsync",
    "RuAHkBmkKNk": "SetExpectedRoutineRoster",
    "iplHk332CvV": "UseRoutineSkillAsync",
}
fixture = (here / "BoundaryFixture.cs").read_text(encoding="utf-8-sig")
fixture = re.sub(r"\b(?:" + "|".join(names) + r")\b", lambda m: names[m[0]], fixture)
source = (project / "MxClient/UI/Pets/GameForm.HealthPressure.cs").read_text(encoding="utf-8-sig")
method = re.search(r"^    private async Task<[^\n]+ RunAodenuoSuppressionAsync\(.*?\n    }", source, re.M | re.S)
if not method:
    raise ValueError("Missing RunAodenuoSuppressionAsync")
with tempfile.TemporaryDirectory() as stage:
    folder = Path(stage)
    (folder / "Check.csproj").write_text(f"""<Project Sdk="Microsoft.NET.Sdk">
<PropertyGroup>
  <OutputType>Exe</OutputType><TargetFramework>net8.0-windows</TargetFramework>
  <UseWindowsForms>true</UseWindowsForms><PlatformTarget>x64</PlatformTarget>
  <ImplicitUsings>enable</ImplicitUsings><Nullable>annotations</Nullable>
  <DefineConstants>AODENUO;CURRENT_AODENUO</DefineConstants>
</PropertyGroup>
<ItemGroup>
  <Reference Include="System.Text.Encoding.CodePages"><HintPath>{escape(str(build / 'System.Text.Encoding.CodePages.dll'))}</HintPath></Reference>
  <Reference Include="Mimi"><HintPath>{escape(str(build / 'Mimi.dll'))}</HintPath></Reference>
  <Reference Include="Mimi.Security"><HintPath>{escape(str(build / 'Mimi.Security.dll'))}</HintPath></Reference>
</ItemGroup></Project>""", encoding="utf-8")
    (folder / "Fixture.cs").write_text(fixture, encoding="utf-8")
    (folder / "Current.cs").write_text("""using Mimi.Huiying;
using MxClient.Core.Combat;
namespace HealthPressureRestoration;
internal partial class GameForm
{
    private const uint ControlPressureNpc = AodenuoSuppression.PpBoss;
""" + method[0] + "\n}\n", encoding="utf-8")
    subprocess.run(["dotnet", "run", "--project", str(folder / "Check.csproj"), "--",
                    str(folder / "observations.json")], check=True, timeout=120)
