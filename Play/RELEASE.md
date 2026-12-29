# Android test and release runbook
No Android binary has been produced. All paths below describe expected build outputs. Work in the Unity project root. Do not distribute the development APK.

## Development
Install and activate the pinned editor and Hub modules in README. Resolve packages and run setup and tests first. Use an API 36 SDK platform, Vulkan with GLES3 fallback, IL2CPP, and a provisional API 26 minimum. Minimum API is a coverage decision pending actual Android 8 testing. The target for the phone game is API 36. Recheck [Google Play target SDK rules](https://developer.android.com/google/play/requirements/target-sdk) before submission and raise the target if required. Check [Unity Android build documentation](https://docs.unity3d.com/6000.0/Documentation/Manual/android-BuildProcess.html).

```powershell
.\Tools\unity.ps1 Apk
$env:JAVA_HOME='C:\Program Files\Microsoft\jdk-17.0.21.103-hotspot'
$env:ANDROID_AVD_HOME="$env:USERPROFILE\.android\avd"
& "$env:LOCALAPPDATA/Android/Sdk/emulator/emulator.exe" -list-avds
.\Tools\emulator.ps1 -Avd Pixel_10_Pro_XL
```

The emulator helper starts a read-only AVD, waits for boot and runs Tools/android.ps1 against Builds/MarbleMaze-test.apk. Use Device Manager if the AVD folder cannot create locks. For an already running emulator or connected authorized test device use `.\Tools\android.ps1 -Install -Serial emulator-5554` with its actual serial. Script checks zip alignment, APK signature and manifest before installing with -r. Use an isolated test profile for clean-install testing. Do not erase owner data. If ABI filters reject x86-64, verify emulator translation of arm64-v8a or use ARM64 hardware and switch off x64 in Editor/Emulator.asset. If the editor lacks the x86-64 backend, rebuild ARM64 only. Review Builds/Apk.log, adb logcat and Builds/manifest.txt. No WebView fallback is used.

## 16 KB and release gates
Read [Android 16 KB guidance](https://developer.android.com/guide/practices/page-sizes). Use a new empty extraction directory each run. Inspect every native library including Unity, IL2CPP and plugins, with Tools/pages.mjs and cross-check PT_LOAD alignment with the NDK llvm-objdump -p. Expected minimum is 2**14. For APKs also run zipalign -c -P 16 -v 4. For bundles inspect bundletool dump config and require PAGE_ALIGNMENT_16K where applicable. Verify actual installable splits as well. Run on a device where adb shell getconf PAGE_SIZE returns 16384, then retest on 4 KB devices. Confirm the Play Console native compatibility report.

```powershell
New-Item -ItemType Directory Builds/inspect-apk
tar.exe -xf Builds/MarbleMaze-test.apk -C Builds/inspect-apk
node Tools/pages.mjs Builds/inspect-apk
```

Resolve every failed or missing campaign test. Preserve per-board TiltTrials or manual evidence, especially the six joint puzzles and upper galleries. After review, record each accepted layout SHA-256 on a separate line in Reports/release-approved.txt in campaign order. This file is intentionally absent until review. Bundle creation checks the exact ordered set against the report, then recomputes board hashes. Repeat verification after changing physics, generation or dependencies.

## Signing and distribution
1. Confirm product ownership, application ID, target, code and key lineage. Version 1.0.0 starts at code 1 for a new app. Existing apps must keep their original ID, signing lineage and a higher code. Check for security patches on the chosen Unity LTS line and repeat QA after changing editors.
2. Follow [Android app signing](https://developer.android.com/studio/publish/app-signing). With owner approval, use Android Studio's Generate Signed Bundle or APK → Create new key store, store the upload keystore outside the repository and back it up securely. For a new Play app enroll in Play App Signing with the owner. Never put passwords on command lines or in project files.
3. Inject process-scoped MM_APP_ID, MM_CODE, MM_STORE (absolute external keystore path), MM_ALIAS, MM_STORE_PASS and MM_KEY_PASS through a private CI secret store. Use a disposable workspace, restrict build logs and remove injected values afterward. Run `.\Tools\unity.ps1 Bundle`. Release selects ARM64, clean build, development off, no script debugging or profiler autoconnect. Verify stripping, symbols, launcher masks and merged manifest. Check the signer with jarsigner -verify -verbose -certs. Archive Builds/MarbleMaze.aab, its .sha256 and .report.txt, debug symbol files and any generated mapping.txt from the matching build. Do not mix symbols across versions.
4. With an installed trusted bundletool use `java -jar bundletool.jar validate --bundle=Builds/MarbleMaze.aab` then `java -jar bundletool.jar build-apks --bundle=Builds/MarbleMaze.aab --output=Builds/test.apks --connected-device` and `java -jar bundletool.jar install-apks --apks=Builds/test.apks`. Local splits may use a debug test certificate. Use a separate test device for that signature. Only an authorized Play internal track can verify Play-delivered signing and updates. In App bundle explorer inspect the specific version's downloads and native symbols. Supply matching native debug symbols and mapping if missing.
5. No upload is authorized. Before any release, complete privacy and content declarations, assign support contact, capture genuine screenshots and investigate pre-launch crashes, ANRs and accessibility findings. Check [account-specific testing rules](https://support.google.com/googleplay/android-developer/answer/14151465). New personal accounts created after 13 November 2023 currently require at least 12 opted-in testers for 14 consecutive days before applying for production access. Verify the account dashboard. After approval, use an internal group, any required closed test and staged rollout for eligible updates. For a first release use controlled availability where supported. Monitor Android vitals and pause expansion on regressions.