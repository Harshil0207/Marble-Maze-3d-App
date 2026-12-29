> **Campaign 3 update** See the [current difficulty report](REPORT.md) for new controls, version 3 layouts, validation and limitations. Earlier campaign descriptions and test counts below are historical.

# Milestone and evidence ledger
| Milestone | Status | Evidence |
|---|---|---|
| Source, native runtime and libraries | Partial | C# under Assets/MarbleMaze. Full Unity compilation pending. |
| Offline 500-board catalog | Complete | Campaign.json, validation.csv, rejected.csv and payloads.txt. Two bakes returned identical validation CSV SHA-256 4F496BF4B3992D138BD02E5C1B77AA21F544489DC1B4C02A98FDE4EB6FB457B5. |
| Structural validation | Complete | Unique start-relative wall signatures including mirrored comparisons, primary walk order, swept wall and trap distances, graph edges, deck triangle area and separate second routes. Minimum primary wall margin 2.2603 mm. 613 rejected candidates. |
| Dynamic and joint solvability | Untested | No PhysX, timed traversal, upper drop or manual completion result. 460, 469, 480, 489, 494 and 500 require shared-tilt evidence. Independent routes are insufficient. |
| Unity setup, assets, scenes, profiles | Partial | Source art, metadata, ScriptableObject config, setup and two custom build recipes. UPM lockfile, Unity settings, serialized objects and scene wiring require first import. |
| Rules compilation | Partial | Windows .NET Framework csc compiled RunSession, SaveService and Tools/Check.cs using OFFLINE_CHECK with a non-Unity JSON adapter. Windows Application Control blocked execution. No assertions reported as passed. |
| EditMode, PlayMode, replay and UI tests | Untested | Included under Tests. Seven safe-rectangle arithmetic cases only were checked externally. |
| Android environment | Complete | SDK platforms 36 and 37.0, build tools 36.0.0, NDKs 27.1.12297006 and 28.2.13676358, Microsoft JDK 17, Android Studio JBR 25. Isolated x86-64 API 37 emulator booted at 720 × 1600, density 320 and 16 KB pages. See emulator.txt. Temporary AVD removed. |
| APK, AAB, debug symbols, screenshots | Blocked | No Unity.exe or Hub Android player module found. APK script stopped at its prerequisite check. No binary was installed. No owner signing configuration used. |
| Store materials | Partial | Launcher layers, icon, banner, text, policy and runbook. Real images, owner details, policy URL and release audit pending. |

## Implementation boundaries
- The project uses generated meshes, a shared GameConfig, runtime panel construction and prefab templates. It uses mixed-material approximations for the worlds, simple floor discs and bars, a studio panorama, opaque gemstone shaders, a short elevated drop lane and rotating bridge plates. Fully independent moving ring mazes, hidden passage puzzles, detailed gear sets and final art polish are incomplete.
- The generated layouts and clocks await human balancing. The last ten shapes are curated, with authored links for the finale. Difficulty scores and time windows are heuristic. The hint path uses current inventory and conservative waiting points, without continuous prediction of motor collisions. The tilt trial controller is experimental.
- AudioMixer setup uses version-sensitive Editor reflection. Verify actual group routing, texture maps, TMP import, Input System activation, Android toolchain, player stripping and serialized object references. Code may need fixes after import. No third-party music is bundled.
- Batch builds use custom recipe assets rather than built-in Build Profile assets. Adaptive masks, optional mono wiring, Android Back, API minimum, Vulkan/GLES and backup behaviour require validation.

## Remaining test protocol
1. Run setup twice in a clean checkout, inspect console, open Bootstrap and execute both test suites. Verify results XML counts and failures. Check pause, resume and reward idempotency during rapid taps, timeout, unlock, reset and interrupted writes.
2. In Device Simulator exercise 360 × 800, 412 × 915, 800 × 360, 915 × 412, 768 × 1024, 1920 × 1080 and offset cutouts. Resize during gestures, rotate, test safe margins, enlarged labels and at least 48 dp touch areas. Verify direction and calibration with a real phone. Test sensor absence, mouse, keyboard, gesture Back and lost focus.
3. Run TiltTrials in groups. Record actual results per current hash. Retain input sequences and inspect failures for contact offset, timing, ball docking, portal cooldown and bridge resets. Check high speed rim passes, maximum tilt and starts near corners. Compare 60 Hz against 90 or 120 only on capable devices if needed.
4. Test clean install and same-signature update with progress. Exercise offline cold launch, task switching, process death, low memory, incoming audio interruptions and recovery. Verify the APK and delivered splits on 4 KB and 16 KB systems.
5. On budget and modern Android hardware record model, OS, graphics API, refresh and quality. Use a development build with Unity Profiler attached manually. Check CPU/GPU frame times, allocation rate, managed heap and native memory before and after 50 restarts and 50 level changes. Run a 20-minute session, record temperatures, battery drain, thermal throttling and peak memory. Diagnostics writes frames.csv on pause or interval end in development builds. It measures elapsed frames and Unity memory, not GPU execution. Check against 16.7 ms at 60 fps and 33.3 ms at 30 fps. Repeat without Profiler in release configuration. No benchmark measurements exist yet.
6. Review Play/RELEASE.md gates and owner decisions. Do not publish an untested build.