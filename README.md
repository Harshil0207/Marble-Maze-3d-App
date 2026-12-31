> **Campaign 3 update** See the [current difficulty report](Reports/REPORT.md) for new controls, version 3 layouts, validation and limitations. Earlier campaign descriptions and test counts below are historical.

# Marble Maze 3D
**Tilt. Navigate. Master the Maze.**

Editable Unity 6 Android project source. This workspace did not have Unity installed. There is no compiled game, signed artifact, imported scene, UPM lockfile or Unity test result in this handoff. The setup command authors Unity objects on the first machine with an activated Editor. See [evidence and milestones](Reports/STATUS.md).

![Marble Maze 3D campaign artwork with a steel ball and a gold labyrinth](Play/feature.png)

## Inside the Unity campaign

These diagrams come from the [baked board files](Assets/MarbleMaze/Resources/Boards). White marks the starting position, turquoise marks the goal, gold marks the stars and dark circles mark holes. The diagrams show the fixed layout only. Moving parts, gates and floor transitions are omitted.

| 001 - Oak Workshop | 250 - Frozen Lake | 500 - Master Labyrinth |
|:---:|:---:|:---:|
| [![Concentric oak passages with the start near the outer rim](Docs/boards/001.png)](Docs/boards/001.png) | [![Circular passages with holes around the inner turns](Docs/boards/250.png)](Docs/boards/250.png) | [![Two rectangular mazes connected by a narrow crossing](Docs/boards/500.png)](Docs/boards/500.png) |

The [Android WebView gallery](AndroidWeb/README.md) shows the separate browser-based APK. The Unity images above are artwork and layout diagrams, not device captures.

## First import
1. Use Unity Hub to install [6000.3.14f1 LTS](https://unity.com/releases/editor/whats-new/6000.3.14f1) with Android Build Support, Android SDK & NDK Tools and OpenJDK. An owner must handle Unity terms and activation. Use the Hub toolchain in External Tools. Ensure the SDK has platform android-36 and Build Tools 36.0.0. Use JDK 17 for external Android commands. Initial package resolution needs Unity registry access or a populated cache.
2. Close other instances of this project. From the project root in Windows PowerShell run the following. Specify an alternate editor with `-Editor 'D:\...\Editor\Unity.exe'` if necessary.
```powershell
.\Tools\unity.ps1 Setup
.\Tools\unity.ps1 EditMode
.\Tools\unity.ps1 PlayMode
.\Tools\unity.ps1 Apk
```
3. Alternatively open this folder as a project and choose **Marble Maze → Setup project**. Allow Input System restart. If TextMeshPro import needs interaction, use Window → TextMeshPro → Import TMP Essential Resources, let compilation finish and rerun setup. The public method is `MM.Editor.Setup.Run`. It creates or rewrites its generated scene and prefab paths. Keep custom scene edits in separate copies. Close the Editor before batch runs.
4. Open Assets/MarbleMaze/Scenes/Bootstrap.unity and press Play. The scene sequence is Bootstrap → Home → Gameplay. Bootstrap owns persistent audio, input, UI and scene flow. The other scenes own their camera and lights. The active board is built from one baked layout on scene entry. In the Inspector start at Assets/MarbleMaze/Data/Game.asset. Inspect both mixer groups, TMP atlas, softbox cubemap and URP renderer references. If mixer creation warns, create Audio/Workshop.mixer with Effects, Ambience and Music children, assign the first two in Game.asset and save. A missing mixer falls back to default audio routing. No music track is required or included.
5. Review Unity's generated ProjectSettings, Packages/packages-lock.json, metadata, TMP import, scenes, prefabs and serialized assets, then commit those outputs on the first validated import. Never commit Library, Builds, credentials or keys.

## Playing
Drag from a neutral anchor and release to return to level. The first two boards have no traps. Tilt toward the brass socket and settle in the cup. Stars are optional. Dark openings cost three seconds outside Zen. Blue discs mark checkpoints or paired portals. A gold key or red switch opens the red latch. Wait for spinning rails to retract. Fragile red bridges reset after collapse. On split boards seat the first marble, then steer the remaining one. The upper gallery has cyan landing guides.

On desktop use WASD or arrows, mouse drag, H for hint, C for camera, R for restart and Escape for pause. On Android use Controls for stick or calibrated motion. Hold the device comfortably when selecting motion or pressing Center. No sensor is required. Saved progress is native JSON in Application.persistentDataPath. Browser saves are a separate format.

## Offline catalog
The app needs no Node, browser, WebView, server or online service. The Tools directory is excluded from the Unity player. Run `node Tools/verify.mjs` with Node 22.18 or newer to verify the shipped data. Rebuilding the catalog additionally uses Three's polygon triangulator as an offline tool. Use `npm ci --prefix Tools` and `node Tools/bake.mjs` or the Campaign window's Generate button. Rebuild from a clean branch because this writes the catalog. Regenerating the art via `node Tools/art.mjs` needs locally installed Chrome. All player images are already in Assets. The deterministic GUID utility `node Tools/metas.mjs` only fills missing source metadata.

* Assets/MarbleMaze/Data/Campaign.json contains the 500-entry manifest. Resources/Boards/NNN.bytes contains each gzip-compressed JSON board in metres. Generator version 2 uses a stable seed, retry number, stored links and curved paths, wall centre lines, hole radii, indexed floor, cup positions and star indices. IDs 001–010 have specified circular cuts. The last ten use a selected shape sequence. 500 uses a fixed two-chamber design.
* The bake uses bounded retries, swept segments and a constructive ordered walk. Wall width is 9 mm. Ball radii are 14, 13 and 11.5 mm. Clock limits are estimates from graph length. Reports/validation.csv records structural status separately from physical evidence. Reports/rejected.csv lists rejected candidates. Re-running the generator resets its report to unverified for PhysX and manual play.
* **Marble Maze → Campaign** supports generation, jumping to a board, drawing the solution and collision centerlines in Scene view, playing in Zen and exporting the report. Use Unity Physics Debugger in Play Mode for cooked colliders.
* Tests/PlayMode contains an explicit long trial. Select TiltTrials individually in Test Runner. Set MM_FROM and MM_TO before opening Unity to constrain it. Commands are bounded tilt vectors, stored in Builds/Replays. Failures must be reproduced, classified and investigated. PlayMode fixture tests also place balls deliberately for impact, fall and cup tests. Those tests are not tilt-only completions.

## Android
See [Android build and release](Play/RELEASE.md), [store draft](Play/STORE.md), [privacy](Play/PRIVACY.md) and [test plan](Reports/STATUS.md). The provisional application ID is com.oakorbit.marblemaze3d. Confirm ownership and uniqueness before signing. Do not reuse this ID for an existing game. The build methods use two project-specific ScriptableObject recipes and BuildPipeline, independent of the Build Profiles window.

## Credits
Original maps and topology utilities were adapted from the previous Marble Maze 3D workspace. Native code, procedural meshes, interface graphics, icon, panorama and sound synthesis were created for this edition. Droid Sans is bundled under Apache 2.0. See Assets/MarbleMaze/Art/NOTICE.txt. Unity and its packages remain subject to their respective terms. Offline developer dependencies are Three (MIT) and Playwright Core (Apache 2.0).