param([string]$Avd="Pixel_10_Pro_XL",[int]$Port=5592,[string]$Sdk="$env:LOCALAPPDATA/Android/Sdk")
$ErrorActionPreference="Stop"
$env:ANDROID_AVD_HOME="$env:USERPROFILE/.android/avd"
$env:ANDROID_SDK_ROOT=$Sdk
$adb="$Sdk/platform-tools/adb.exe"
$serial="emulator-$Port"
if($Avd -notmatch '^[a-zA-Z0-9_\-]+$' -or $Port%2 -or $Port -lt 5554 -or $Port -gt 5682){throw "Invalid emulator selection"}
if(!(& "$Sdk/emulator/emulator.exe" -list-avds | Where-Object {$_ -eq $Avd})){throw "AVD unavailable"}
if(& $adb devices | Select-String "^$serial\s"){throw "Emulator port already in use"}
Start-Process -FilePath "$Sdk/emulator/emulator.exe" -WindowStyle Hidden -ArgumentList @('-avd',$Avd,'-port',$Port,'-no-snapshot','-read-only')
for ($i=0;$i -lt 150;$i++){
  Start-Sleep -Seconds 2
  if((& $adb devices | Select-String "^$serial\s+device$") -and ((& $adb -s $serial shell getprop sys.boot_completed) -eq "1")){
    & $adb -s $serial shell getconf PAGE_SIZE
    & $adb -s $serial shell getprop ro.product.cpu.abilist
    & "$PSScriptRoot/android.ps1" -Serial $serial -Install -Sdk $Sdk
    return
  }
}
throw "No completed boot after 5 minutes. Inspect Android Studio Device Manager."