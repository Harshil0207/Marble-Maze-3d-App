# Marble Maze 3D 1.8 • World map

Open Levels and choose Map. Grid remains the initial view. Pick a world from the menu, use the arrows or swipe sideways. Scroll along the carved path. Tap an unlocked marker to play. In the focused map use Up, Down, Home or End to move between available buttons and Enter to activate.

The shared map uses a Canvas 2D carved path with CSS 3D perspective, individually raised markers and chest faces, animated camera transforms and layered fog. It runs over either gameplay renderer without creating another WebGL context. Reduced motion skips the camera, hovering and fog animation. The terrain is painted on a plane. There is no free orbit.

Each tenth Classic level with a completion record grants one claimable chest, including pre-existing results. Each pays 25 coins except the final chest of each world, which pays 100 instead. A single save tracks 50 claims across modes. Failed writes roll back the award. Claims are local to the save. Restoring a prior backup also restores its earlier balance and claim history.

## Evidence

- [Browser WebGL2](map3d.log) and [Canvas](map2d.log) on http://127.0.0.1:5197/ used temporary profiles. Each selected all ten worlds, counted 50 markers per world, checked fog and locked controls, claimed levels 10 and 50, attempted repeat claims before and after reload, checked 7 + 25 + 100 = 132 coins, switched to grid and back and launched Classic 51.
- [Input test](map-input.log) used Chrome touch emulation, reduced motion, keyboard focus, offline reload and a touch launch. [Regression exit codes](map-status.log) cover 28 unit tests, world browsing, fields, Living Labyrinth, Daily Challenge, 52 layouts, portable build and ghost replay.
- [Android WebView log](Map-android.txt) covers the same scripted map sequence in an isolated muted test package with seeded progress and reduced motion. It was removed after testing. [Emulator map](Map-check.png) and [installed home](Map-home.png).
- [Signed test APK](../Builds/MarbleMaze-WorldMap.apk) version 1.8 code 9, 5,663,097 bytes. [Signature verification](Map-signing.txt) passed v2 and v3. Installed with adb install -r without clearing app data. Installed and local SHA-256 matched d37da4e3d6efc2782143bea47ee9cda2596fac75a8c907e144e8afe3508c034f.
- Gameplay logic and route generation were unchanged. Coverage sampled launches and rewards. No full 500-level replay, concurrent-tab save test or physical phone run in this release. Emulator cold startup can take tens of seconds.

## Screenshots

| Game renderer | Treasure | Fog | Level 51 |
|---|---|---|---|
| WebGL2 | [Chest](map-prize.png) | [Locked](map-fog.png) | [Path](map-play.png) |
| Canvas | [Chest](canvas-map-prize.png) | [Locked](canvas-map-fog.png) | [Path](canvas-map-play.png) |
