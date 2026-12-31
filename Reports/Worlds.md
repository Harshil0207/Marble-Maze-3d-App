# Marble Maze 3D · Worlds update 1.7

[Signed Android test APK](../Builds/MarbleMaze-Worlds.apk) · [Local game](http://127.0.0.1:5197/) · [Interactive screenshot gallery](Worlds.html)

## How it works

Classic Hard and its Star Vault replay now have **850 marked pads across 500 boards**. The marks share their positions and directions with the physics simulation. A short tip appears at entry, and Pause shows the rule again. Timed effects show seconds remaining next to the level number. The existing three-life rules still apply.

World artwork is rendered behind the board, with individual motifs and light palettes. User-selected board finishes and tables remain available. Reduced motion disables decorative arrivals and pulsing pad outlines. Other challenge modes retain their prior gameplay. Living Labyrinth keeps its rotating rings and checkpoints.

| Levels | World | Mechanic | How to use it |
|---|---|---|---|
| 1–50 | [Classic Oak](../../marble-maze-3d/qa/world-oak.png) | Resin strips | Amber ridges increase rolling resistance. Use them to slow down before a turn. |
| 51–100 | [Dark Walnut](../../marble-maze-3d/qa/world-walnut.png) | Copper wells | Copper rings pull the marble toward their center. Tilt away to break free. |
| 101–150 | [Bamboo Garden](../../marble-maze-3d/qa/world-bamboo.png) | Bamboo wind | Follow the leaves and green arrows. Gusts push in the marked direction, with strength that rises and falls. |
| 151–200 | [Marble Palace](../../marble-maze-3d/qa/world-palace.png) | Fluted stone | Parallel grooves reduce sideways drift. Enter along the lines for a straighter roll. |
| 201–250 | [Frozen Kingdom](../../marble-maze-3d/qa/world-ice.png) | Snow grips | Release the controls over a snowflake to brake on ice. |
| 251–300 | [Steampunk Factory](../../marble-maze-3d/qa/world-steam.png) | Steam valves | Roll over a brass gear to lower the rotating arm for six seconds. Watch the timer in the HUD. |
| 301–350 | [Ancient Temple](../../marble-maze-3d/qa/world-temple.png) | Temple wards | Cross a jade seal to protect an intact bridge for eight seconds. A collapsed bridge must reset first. |
| 351–400 | [Neon Circuit](../../marble-maze-3d/qa/world-circuit.png) | Pulse lanes | Roll with the pink arrows for a forward burst. Backward travel does not trigger the boost. |
| 401–450 | [Galaxy Maze](../../marble-maze-3d/qa/world-galaxy.png) | Orbit wells | Violet spirals bend motion clockwise in low gravity. Countersteer to escape the curve. |
| 451–500 | [Master Labyrinth](../../marble-maze-3d/qa/world-master.png) | Crown anchors | Touch a golden crown to make it your return point after a fall. The third fall still resets the level. |

## Test evidence

- [Placement and interaction tests](../../marble-maze-3d/qa/fields.log) checked all positions and exercised all ten mechanics at 60 and 120 Hz. The first version of the stationary brake cancelled weak forces at 120 Hz. The corrected version lets wind, wells and orbit pads move a resting marble.
- [Classic at 120 Hz](../../marble-maze-3d/qa/trials120no.json) and [Star Vault at 60 Hz](../../marble-maze-3d/qa/trials60vault.json) each cleared all 500 layouts with at most one fall per run using an automated tilt controller. Vault requires three stars. These are headless physics runs.
- [WebGL](../../marble-maze-3d/qa/check-gl.log) and [Canvas](../../marble-maze-3d/qa/check-2d.log) on port 5197 exercised a representative board from each world. The driver placed the ball on each pad, measured the physical response and checked the Pause cue. These successful runs and the [Daily rerun](../../marble-maze-3d/qa/worlds-daily-final.log) supersede the initial batch errors from a palette lookup.
- [28 automated checks](../../marble-maze-3d/qa/env-test.log), [52 layouts](../../marble-maze-3d/qa/env-layout.log), [ghost reload](../../marble-maze-3d/qa/env-ghost-browser.log), [Living Labyrinth](../../marble-maze-3d/qa/env-living-web.log), [touch and saves](../../marble-maze-3d/qa/env-interactions.log), [offline reload](../../marble-maze-3d/qa/env-static.log), [portable HTML](../../marble-maze-3d/qa/env-portable.log) and [scene resources](../../marble-maze-3d/qa/env-stress.log).
- [Signing](worlds-signing.txt) verified v2 and v3. The distributed game script matched the isolated Android WebView script after removing the QA hook. No QA driver is shipped.

## Limits

The existing save format, level geometry and ghost coordinate system are unchanged. Older ghost paths can reflect the previous surface behavior. The emulator was slow to initialize WebGL and change scenes. Hardware sensors, audible output and physical handset performance were not evaluated. The project stays local and the Unity prototype is unchanged.

## Android verification

The [isolated emulator run](worlds-android.txt) exercised all ten mechanics in WebGL on one representative board per world by placing the ball on the marked pad. The separate test app was removed. The signed [v1.7 test APK](../Builds/MarbleMaze-Worlds.apk) was installed in place without clearing app data. Its installed SHA-256 matched the build (a41f3d0085df258ca2b5bccbb0f50a096956d3d14980673a170c013319c31eaa). The installed app reached [Home](Worlds-home.png). Full route simulations ran on desktop. No physical phone was tested.

[Bamboo Garden](Android-world-bamboo.png) | [Steampunk Factory](Android-world-steam.png) | [Neon Circuit](Android-world-circuit.png) | [Master Labyrinth](Android-world-master.png)
