# Marble Maze 3D 2.0 • Daily missions and weekly treasure

Choose Missions on Home. A red dot marks a reward ready to collect. All dates use UTC. The timer shows the time remaining until midnight. Mission progress is local to each browser profile or app installation.

## Rules

A successful solo maze finish counts on the UTC date of completion. Replays count, including Daily Challenge replays. Local multiplayer, abandoned runs and failed runs do not contribute. Stars count only at a successful finish. Missions never spend stars. The Daily Challenge still pays 100 coins once per challenge date independently of Missions.

| Daily objective | Coins | XP |
|---|---:|---:|
| Complete one or two mazes, alternating daily | 10 | 15 |
| Bring home one, two or three stars across wins, rotating daily | 15 | 25 |
| Win without a fall, win Classic, finish with at least two stars or win Zen, rotating daily | 20 | 35 |

Tap each completed objective before midnight. After collecting all three, tap the daily calendar reward for 20 XP plus 10, 15, 20, 25, 30, 35 or 50 coins on Monday through Sunday respectively. Missed days expire and do not block later days. Only the three objective claims count toward weekly treasure.

| Missions collected this UTC week | Coins | XP | First claim also unlocks |
|---|---:|---:|---|
| 3 | 60 | 75 | Comet in Collection → Trails |
| 6 | 120 | 150 | Legendary Aurora in Collection → Marbles |

Both chests can be claimed once each week. Claim before Monday 00:00 UTC. Coins and XP repeat in future weeks. Cosmetics remain owned, are never duplicated and can be equipped for free. XP counts toward existing ranks and Prism. No purchases or paid rerolls are required.

## Verification

- [WebGL2](m-gl.log) and [Canvas](m-canvas.log) at http://127.0.0.1:5197/ used isolated saves and simulated UTC dates. A tilt controller cleared Zen 1 with stars, reloaded with partial progress, then cleared Classic 1 to complete Monday. Tuesday's Classic clear filled all three objectives. The run collected six missions, Monday's calendar reward and both chests for 280 bonus coins and 395 XP. It attempted duplicate claims, forced a blocked save, checked a backwards date, crossed New Year and Monday, then equipped both cosmetics and started a game.
- [Concurrent browser test](m-tabs.log) used two same-origin tabs sharing seeded eligible progress. Two clicks on one mission and one chest paid once each. Concurrent claims of different objectives both persisted. Offline reload, calendar claim, animated feedback and another reload passed.
- [Unit tests](m-test.log) include two full Monday–Sunday cycles, all seven calendar amounts, exclusion of multiplayer, year boundary, rollback, reward totals, repeated chests, ownership and selection round trips. [Daily Challenge regression](m-daily-web.log) used actual tilt wins, including repeat play and streak changes. [52 layouts](m-layout.log) include portrait and landscape.
- [Seven-day calendar](missions-calendar.png) · [Weekly treasure](missions-treasure.png) · [Aurora](missions-aurora.png) · [Canvas](canvas-missions-treasure.png) · [Reward animation](missions-payout.png)

## Limits

The game uses the local UTC clock. A date earlier than the saved mission date cannot earn or collect rewards until the date catches up. This is an offline safeguard, not server time verification. Editing the save, resetting data or restoring an old backup can change the recorded history. Tabs use Web Locks for claims when available and check the last stored save before writing. The same-origin concurrency test used Chrome with Web Locks. Without Web Locks cross-tab serialization is best effort. Independent devices do not synchronize. No system clock was changed. No physical phone or full campaign replay was tested.

## Android and delivery

[Signed test APK](../Builds/MarbleMaze-Missions.apk) version 2.0 code 11, 5,671,288 bytes. [v2 and v3 signature verification](Missions-signing.txt) passed. The SHA-256 of the emulator installation matched the local build at e3409ab87f0ec0a901cbaa69a8d9395e4d983e07f7061c685f07276c4bccea4f.

The [muted isolated emulator run](Missions-android.txt) passed the same tilt-controlled progression and rewards with reduced motion enabled. [Android chest](Android-missions-treasure.png) and [partial progress](Missions-check.png). After this run a visual-only adjustment prevented the dialog opening animation from replaying during mission refresh. The browser mission suite and concurrent claim test were rerun after this adjustment, which was also verified in the packaged JavaScript. The temporary app was removed, then the final APK was installed with adb install -r and [launched](Missions-home.png) without clearing user data. The final package excludes the injected test driver. Emulator startup can take tens of seconds.

[Regression exit codes](m-status.log) cover unit tests, layouts, Daily, map, shop, browser gameplay, interactions, portable build, Living Labyrinth and world mechanics.
