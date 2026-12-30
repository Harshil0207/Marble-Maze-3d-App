# Marble Maze 3D · 1.4 audit

30 December 2026 · [Local game](http://127.0.0.1:5197/) · [Android test APK](../Builds/MarbleMaze-Audit.apk) · [Signing log](audit-build.txt)

## Scope

Reviewed the shared TypeScript game, packaging, generated offline worker, Android WebView wrapper and tests. The Unity prototype is separate from this active application and unchanged. One game document hosts the menus, gameplay and results. No deployment, analytics or changes to the device clock.

## Findings and changes

- Android Back dispatched an event to window. Calling Element.closest on that target could throw. The handler now checks the target, closes the guide first and handles Escape from settings fields. Back at home backgrounds the Android task. File selection handles missing picker apps and cancelled exports, checks output streams and reports export failure.
- Inaccessible storage could produce a convincing success message after a reset or import. The game now warns when the change is temporary. Existing save keys and format stay intact. Future-format saves remain protected against automatic writes.
- The daily countdown repeated formatting and DOM searches every frame. It now skips these operations while the displayed second is unchanged and resets on redraw.
- Landscape hints intersected the rim during whole-board preview at 667×375, 844×390 and 915×412. Preview now hides the hint until release. Follow remains at 2.4×.
- Dialogs now have accessible names and receive focus, with focus restored to matching controls on redraw. Removed the viewport zoom restriction. The guide starts at its heading even on a short screen. The game still captures gameplay gestures.
- The loopback worker cached 28 responses including duplicate entry HTML and redundant copies of bundled assets. The local build now caches one self-contained index. Both root and explicit index navigation use it offline. Ordinary multi-file builds still cache their dependencies.

## Performance evidence

The previous worker manifest summed to 28,835,179 bytes counting root as index. The new local Cache Storage response measured 9,977,728 bytes, down 65.4% in uncompressed response bodies. This is a cache comparison, not a network speed measurement. Local HTML remains about 10 MB. Use the normal split production build for public hosting. [Offline checks](../../marble-maze-3d/qa/guide-final.log)

[Thirty scene changes](../../marble-maze-3d/qa/final-stress.log) returned to the same 41 geometries, 13 textures, 8 programs, 6 bodies and 154 colliders. This checks resource counts, not long-term heap or physical-device frame rates.

## Search and AI readability

Applied the installed ai-seo skill for the requested seo-ai audit. The previous initial HTML provided a title and loading screen with little descriptive text. The new title, description, Open Graph summary and VideoGame JSON-LD describe the actual game. A [How to play guide](../../marble-maze-3d/qa/guide.png) in Settings answers questions about steering, lives, all nine modes, daily rewards and local saves. The same text ships in the initial HTML and is readable with scripting disabled. No invented ratings, URLs or ranking claims.

Before publication, choose the public HTTPS address, add canonical and social URLs and an absolute preview image, then verify crawler access, indexing, schema and query impressions on that host. Keep private progress screens out of search listings. No public domain or search analytics were supplied. Local checks cannot establish search rankings, AI recommendations or indexing.

## Regression coverage

| Area | Evidence |
|---|---|
| Geometry, hazards, modes, rewards, migration and storage failures | [25 passing tests](../../marble-maze-3d/qa/audit-test.log) |
| All 500 levels, tilt solver at 120 Hz collecting three stars, 22 falls across all routes, zero failed boards | [Summary](../../marble-maze-3d/qa/roll-audit.txt) and [trials](../../marble-maze-3d/qa/trials120stars.json) |
| Home, play, joystick on either side, 13 viewport sizes | [52 layouts](../../marble-maze-3d/qa/final-layout.log) |
| Shop, results, reset, controls, sensors, timers and player handoff | [Browser](../../marble-maze-3d/qa/audit-retest.log) |
| Settings, import/export, pause, touch and context recovery | [Interactions](../../marble-maze-3d/qa/audit-interactions.log) |
| Level picker, scrolling, rapid world changes, reduced motion | [Worlds](../../marble-maze-3d/qa/audit-worlds.log) |
| Pinch, camera and life loss in Classic, Hardcore, Perfect Run and Endless | [Input](../../marble-maze-3d/qa/audit-inspect.log) |
| Port 5197 rendering, play and reload | [WebGL](../../marble-maze-3d/qa/final-local-desktop.log) and [Canvas](../../marble-maze-3d/qa/final-fallback.log) |
| Offline entry points and saved preferences | [Nested site](../../marble-maze-3d/qa/final-static.log) and [portable HTML](../../marble-maze-3d/qa/audit-portable.log) |
| Mode completions, achievements, Daily reset, first reward, replay, reload, streak, gap and midnight | [Browser](../../marble-maze-3d/qa/audit-daily-web.log) and [Android](audit-android.txt) |

Final individual reruns supersede earlier batch failures for a broad h2 selector, the old full-board assumption and the guide scroll position. Android QA used a separate instrumented package and simulated dates. The final preview hint and guide heading adjustments were checked in Chrome. The solver runs physics directly. It does not complete every combination of mode, control, device and level. Physical sensors, native file providers, assistive technology, audible playback and public hosting remain unverified.

[Daily reward](Android-daily-win.png) · [Streak](Android-daily-week.png) · [Modes](Android-modes.png) · [Achievements](Android-medals.png) · [Installed game](Audit-home.png)
## Installation check

Android 1.4 (5), 5,650,810 bytes, debug-signed v2 and v3. Installed package SHA-256 matched 407553cc3942cfe2011ceb4e93102fa4c18a1987a527e3a7dec192a908f6b1fd. The shipped entry includes the guide and preview change and excludes test hooks. Emulator cold startup took tens of seconds to reach the menu, with skipped frames and GFXSTREAM messages during graphics initialization. Startup performance remains an open issue for physical-device profiling.
