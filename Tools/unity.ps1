param([ValidateSet("Setup","Apk","Bundle","EditMode","PlayMode")][string]$Task="Setup",[string]$Editor="C:\Program Files\Unity\Hub\Editor\6000.3.14f1\Editor\Unity.exe")
$ErrorActionPreference='Stop'
Set-Location "$PSScriptRoot/.."
if (!(Test-Path $Editor)) {throw "Unity 6000.3.14f1 missing at $Editor. Install Android Build Support, SDK and NDK Tools, OpenJDK in Hub."}
if (!(Test-Path "$(Split-Path $Editor)/Data/PlaybackEngines/AndroidPlayer")) {throw "Android player module missing"}
New-Item -Force -ItemType Directory Builds | Out-Null
$root=(Get-Location).Path
$options=@('-batchmode','-projectPath',"`"$root`"",'-logFile',"`"$root/Builds/$Task.log`"")
if ($Task -in @('EditMode','PlayMode')) {
  $options+=@('-runTests','-testPlatform',$Task,'-testResults',"`"$root/Reports/$Task.xml`"")
} else {
  $method=if($Task -eq 'Setup'){'MM.Editor.Setup.Run'}else{"MM.Editor.AndroidBuildTools.$Task"}
  $options+=@('-buildTarget','Android','-executeMethod',$method,'-quit')
}
# First pass imports package dependencies. Rerun the public setup if a TMP import requested an asset refresh.
$p=Start-Process -FilePath $Editor -ArgumentList $options -WindowStyle Hidden -Wait -PassThru
if ($p.ExitCode -and $Task -eq 'Setup' -and (Test-Path 'Assets/TextMesh Pro/Resources/TMP Settings.asset') -and (Select-String -Path Builds/Setup.log -Pattern 'Import TMP Essential Resources' -Quiet)){
  Copy-Item Builds/Setup.log Builds/Setup-first.log -Force
  $p=Start-Process -FilePath $Editor -ArgumentList $options -WindowStyle Hidden -Wait -PassThru
}
if ($p.ExitCode) {throw "Unity exited $($p.ExitCode), inspect Builds/$Task.log"}