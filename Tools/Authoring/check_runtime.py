"""Run the actual C# puzzle engine without requiring a Unity license.
Uses the .NET runtime and compiler bundled with Unity. Optional UNITY_CONTENTS override.
"""
import json
import os
import subprocess
import tempfile
from pathlib import Path
ROOT=Path(__file__).resolve().parents[2]
UNITY=Path(os.environ.get('UNITY_CONTENTS','/Applications/Unity/Hub/Editor/6000.3.26f1/Unity.app/Contents'))
DOTNET=UNITY/'Resources/Scripting/NetCoreRuntime/dotnet'
CSC=UNITY/'Resources/Scripting/DotNetSdkRoslyn/csc.dll'
FRAMEWORK=next((DOTNET.parent/'shared/Microsoft.NETCore.App').iterdir())
with tempfile.TemporaryDirectory(prefix='soluna-runtime-') as tmp:
    out=Path(tmp)/'RuntimeChecks.dll'
    args=['-nologo','-target:exe','-out:'+str(out)]
    args += ['-r:'+str(p) for p in FRAMEWORK.glob('*.dll')]
    args += [str(ROOT/'Assets/Scripts/SolunaPuzzle.cs'),str(ROOT/'Assets/Scripts/SolunaLinkedLogic.cs'),str(ROOT/'Assets/Scripts/SolunaAdPolicy.cs'),str(ROOT/'Assets/Scripts/SolunaPhases.cs'),str(ROOT/'Assets/Scripts/SolunaConnectionPolicy.cs'),str(ROOT/'Tools/Authoring/RuntimeChecks.cs')]
    subprocess.run([str(DOTNET),str(CSC),*args],check=True,cwd=ROOT)
    out.with_suffix('.runtimeconfig.json').write_text(json.dumps({'runtimeOptions':{'tfm':'net6.0','framework':{'name':'Microsoft.NETCore.App','version':FRAMEWORK.name}}}))
    subprocess.run([str(DOTNET),str(out)],check=True,cwd=ROOT)
