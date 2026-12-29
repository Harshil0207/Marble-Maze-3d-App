$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot/.."
New-Item -Force -ItemType Directory Builds | Out-Null
& "$env:windir/Microsoft.NET/Framework64/v4.0.30319/csc.exe" /nologo /define:OFFLINE_CHECK /r:System.Web.Extensions.dll /out:Builds\check.exe Tools\Check.cs Assets\MarbleMaze\Core\RunSession.cs Assets\MarbleMaze\Progression\SaveService.cs
if ($LASTEXITCODE) { throw 'Compiler failed' }
& ./Builds/check.exe | Tee-Object Reports/logic.txt
if ($LASTEXITCODE) {throw 'Test failed'}
