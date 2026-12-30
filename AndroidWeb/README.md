# Marble Maze 3D offline Android test

From the Unity workspace run

    powershell.exe -NoProfile -ExecutionPolicy Bypass -File AndroidWeb/build.ps1 -Run

Omit -Run to build only. Override -Source or -Serial for a different browser checkout or emulator. The defaults are C:\Projects\marble-maze-3d and emulator-5554. Use Node 22.18+ with the browser dependencies installed, Android Studio JBR, SDK 36 with build tools 36.0.0 and the local Android debug keystore.

The script builds directly from browser source using its Vite configuration. It replaces the web download action with Android document export and skips service worker registration. The local WebView serves APK assets without a network permission. Keep the package ID, origin and signing key stable for upgrades. Browser and Unity saves remain separate. Use the browser game's JSON export and import controls to transfer compatible browser saves.

Output is Builds/MarbleMaze-Audit.apk. This debug build uses WebGL 2 with a Canvas fallback. The Unity APK report is unrelated.
After changing world designs, run node tools/world-previews.mjs in the browser project before rebuilding.
