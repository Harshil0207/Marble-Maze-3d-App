param([string]$Serial,[string]$Sdk="$env:LOCALAPPDATA/Android/Sdk",[string]$APK="Builds/MarbleMaze-test.apk",[string]$App="com.oakorbit.marblemaze3d",[switch]$Install)
$ErrorActionPreference="Stop"
Set-Location "$PSScriptRoot/.."
if(!(Test-Path $APK)){throw "No APK at $APK"}
$bt="$Sdk/build-tools/36.0.0"
& "$bt/zipalign.exe" -c -P 16 -v 4 $APK
if($LASTEXITCODE){throw "APK alignment failed"}
& "$bt/apksigner.bat" verify --verbose --print-certs $APK
if($LASTEXITCODE){throw "Signature verification failed"}
& "$bt/aapt2.exe" dump permissions $APK
if($LASTEXITCODE){throw "Permission dump failed"}
& "$bt/aapt2.exe" dump xmltree --file AndroidManifest.xml $APK | Set-Content Builds/manifest.txt
if($LASTEXITCODE){throw "Merged manifest inspection failed"}
$adb="$Sdk/platform-tools/adb.exe"
if($Install){
 if(!$Serial){throw "Select an emulator with -Serial emulator-XXXX"}
 & $adb -s $Serial shell getconf PAGE_SIZE
 & $adb -s $Serial shell getprop ro.product.cpu.abilist
 & $adb -s $Serial install -r $APK
 if($LASTEXITCODE){throw "APK install failed"}
 & $adb -s $Serial shell monkey -p $App -c android.intent.category.LAUNCHER 1
 if($LASTEXITCODE){throw "Launch failed"}
}