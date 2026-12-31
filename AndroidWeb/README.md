# Marble Maze 3D offline Android test

This Android package runs the browser game from local assets. For the native Unity project, see the [Unity README](../README.md).

## Android screenshots

These portrait captures show the home screen, mode selection, a level in Bamboo Garden and the Diamond marble preview. Select any image to inspect the controls at full size.

| Home | Game modes | Level 101 | Collection |
|:---:|:---:|:---:|:---:|
| [![Oak board above the Play button and menu shortcuts](docs/screenshots/home.webp)](docs/screenshots/home.webp) | [![Scrollable mode list with rules for each challenge](docs/screenshots/modes.webp)](docs/screenshots/modes.webp) | [![Bamboo board with a green tabletop and three lives](docs/screenshots/bamboo.webp)](docs/screenshots/bamboo.webp) | [![Diamond marble preview with the unlock price](docs/screenshots/collection.webp)](docs/screenshots/collection.webp) |

## Build and run

From the Unity workspace run

    powershell.exe -NoProfile -ExecutionPolicy Bypass -File AndroidWeb/build.ps1 -Run

Omit -Run to build only. Override -Source or -Serial for a different browser checkout or emulator. The defaults are C:\Projects\marble-maze-3d and emulator-5554. Use Node 22.18+ with the browser dependencies installed, Android Studio JBR, SDK 36 with build tools 36.0.0 and the local Android debug keystore.

The script builds directly from browser source using its Vite configuration. It replaces the web download action with Android document export and skips service worker registration. The local WebView serves APK assets without a network permission. Keep the package ID, origin and signing key stable for upgrades. Browser and Unity saves remain separate. Use the browser game's JSON export and import controls to transfer compatible browser saves.

Output is Builds/MarbleMaze-Performance.apk. This debug build uses WebGL 2 with a Canvas fallback. The Unity APK report is unrelated.
After changing world designs, run node tools/world-previews.mjs in the browser project before rebuilding.
