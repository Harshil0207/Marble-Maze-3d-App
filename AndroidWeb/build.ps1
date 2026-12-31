param([string]$Source="C:\Projects\marble-maze-3d",[switch]$Run,[string]$Serial="emulator-5554")
$ErrorActionPreference='Stop'
$sdk="$env:LOCALAPPDATA\Android\Sdk"
$env:JAVA_HOME='C:\Program Files\Android\Android Studio\jbr'
$env:Path="$env:JAVA_HOME\bin;$sdk\build-tools\36.0.0;$env:Path"
$android="$sdk\platforms\android-36\android.jar"
function Assert-Success {if($LASTEXITCODE){throw "Build step failed ($LASTEXITCODE)"}}
$root=(Resolve-Path "$PSScriptRoot\..").Path
$work="$root\Builds\Performance22\WebBuild"
$apk="$root\Builds\MarbleMaze-Performance.apk"
$env:MAZE_ASSETS="$work\assets"
New-Item -Force -Type Directory "$work\res\drawable-nodpi","$work\classes","$work\dex" | Out-Null
Push-Location $Source
try {
  Get-Content "$PSScriptRoot\bundle.mjs" -Raw | node --input-type=module
  Assert-Success
} finally {Pop-Location}
Push-Location $work
try {
 Copy-Item assets/icon-512.png res/drawable-nodpi/icon.png -Force
 aapt2.exe compile --dir res -o res.zip
 Assert-Success
 aapt2.exe link -o base.apk -I $android --manifest "$PSScriptRoot\AndroidManifest.xml" res.zip
 Assert-Success
 Copy-Item -LiteralPath $android -Destination "$work/android.jar" -Force
 $android="$work/android.jar"
 javac.exe -encoding UTF-8 -source 8 -target 8 -classpath $android -d classes "$PSScriptRoot\Main.java"
 Assert-Success
 $classes=(Get-ChildItem classes -Recurse -Filter '*.class').FullName
 d8.bat --lib $android --min-api 26 --output dex @classes
 Assert-Success
 jar.exe uf base.apk assets -C dex classes.dex
 Assert-Success
 zipalign.exe -f 4 base.apk aligned.apk
 Assert-Success
 apksigner.bat sign --ks "$HOME\.android\debug.keystore" --ks-pass pass:android --out $apk aligned.apk
 Assert-Success
 apksigner.bat verify --verbose $apk
 Assert-Success
 zipalign.exe -c 4 $apk
 Assert-Success
 if($Run){
   & "$sdk\platform-tools\adb.exe" -s $Serial install --no-incremental -r $apk
   Assert-Success
   & "$sdk\platform-tools\adb.exe" -s $Serial shell am start -W -n com.oakorbit.marblemaze3d.web/.Main
   Assert-Success
 }
} finally {Pop-Location}


