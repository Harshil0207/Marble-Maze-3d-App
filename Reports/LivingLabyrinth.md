# Living Labyrinth · Marble Maze 3D 1.6

[Signed Android test APK](../Builds/MarbleMaze-LivingLabyrinth.apk) · [Local browser game](http://127.0.0.1:5197/) · [Opening tutorial](../../marble-maze-3d/qa/living-menu.png)

## Playing

Choose **Modes → Living Labyrinth → Classic Oak**. Drag, tilt or use the arrows to reach the first star. The star holds the marble, lowers a brass latch and turns the ring. Follow the new opening inward. Align all three rings and reach the center flag. Hold the camera button or C to inspect the board.

Ten layouts vary the starting angle, route direction, lane length, holes and timber dividers. Each has its own finish and best time. A first clear unlocks the next layout and pays 50 coins. Replays can improve the best time. Classic progression stays separate. The first two falls return to the last star pad or the start. The third resets the current board with three lives.

## Implementation

The shared maze generator defines the paths and wall chords. The Rapier simulation moves kinematic walls and latches at a fixed step. Each star holds the ball outside the moving wall until the opening has settled. WebGL and Canvas read the same angle and latch depth. A direction cue and progress label identify the active ring. Reduced motion replaces the sweep with a short hold and a single alignment step. Turning time counts toward the recorded time.

[Before rotation](../../marble-maze-3d/qa/turn-webgl-0.15.png) · [During rotation](../../marble-maze-3d/qa/turn-webgl-0.92.png) · [Open passage](../../marble-maze-3d/qa/turn-webgl-1.7.png) · [Canvas turn](../../marble-maze-3d/qa/turn-canvas-0.92.png) · [Android board 6](Android-living-six.png) · [Android first clear](Android-living-win.png)

## Verification

- All ten boards solved with tilt inputs and zero falls at [60 Hz](../../marble-maze-3d/qa/trials60living-1-10.json) and [120 Hz](../../marble-maze-3d/qa/trials120living-1-10.json).
- [120 turn checks](../../marble-maze-3d/qa/living-safety.log) across both frequencies and motion settings verified the closed wall, angle, latch position, safe hold, open crossing and center lock. [Renderer checks](../../marble-maze-3d/qa/living-turns.log) sampled the actual physics turn before, during and after opening.
- [WebGL](../../marble-maze-3d/qa/living-living-web.log), [Canvas](../../marble-maze-3d/qa/living-canvas.log) and [Android WebView](living-android.txt) used isolated saves. Automated runs used tilt to solve, and placed the ball on a star and holes for targeted pause, respawn and restart checks. They checked replay protection, 500 total coins after ten first wins, reload and separate Classic unlocks.
- [Production controls](../../marble-maze-3d/qa/living-controls.log) checked four menu sizes, touch, drag, pause, resume, restart, hints, camera hold and keyboard input. [28 baseline tests](../../marble-maze-3d/qa/living-unit.log), [Daily and Star Vault](../../marble-maze-3d/qa/living-daily-web.log), [offline](../../marble-maze-3d/qa/living-static.log) and [browser regression exit codes](../../marble-maze-3d/qa/living-status.log).
- [Debug signing](living-signing.txt) passed v2 and v3. The shipped entry script matched the isolated Android build after removing the QA hook. The emulator showed slow rendering during WebGL tests. Physical devices, motion sensors and audible playback were not evaluated. No publication or Unity changes.

Android version 1.6 (7) installed in place with the existing package ID. The installed SHA-256 matched e5d35ac9499e242df9be7fca43a01aa42393e53386934d8892fbdfd758552ac3. [Installed game](Living-home.png)
