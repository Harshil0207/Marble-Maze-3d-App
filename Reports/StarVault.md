# Marble Maze 3D · Star Vault 1.5

[Signed Android test build](../Builds/MarbleMaze-StarVault.apk) · [Local browser game](http://127.0.0.1:5197/) · [Installed home](StarVault-home.png)

## Playing the update

Pause any Classic level or finish it and select **Star Vault**. This restarts that board. Collect all three stars and satisfy its existing key and switch requirements to lower the gate. Dock both marbles on twin boards. The original three-life rule applies. Replay repeats the Vault. Next level continues the normal Classic campaign.

| Area | Change |
|---|---|
| Lighting | World-specific moving rim light and star-dependent intensity in WebGL. |
| Materials | Reflective marble responds to collected stars and changing light. |
| Effects | Animated lock, teal and brass detailing, new trails and Canvas glow, trail and spark colors. |
| Mechanics | Optional star lock on all 500 boards, with existing bridges, switches and twin controls. |
| Interface | Challenge badges, completion markers, animated reward panels and rank progress in Achievements. |
| Music | Existing loop changes gain with play, stars and urgent Time Attack. No new track or playback speed changes. |
| Sound effects | Rolling pitch responds to world and speed. Impact pitch responds to force and material. |
| Progression | First Vault clear awards 40–85 extra coins depending on world and 75 XP. Rank increases every 250 XP. Orchid costs 240 coins. Prism can be claimed for free at 500 XP in Collection → Trails. Existing records earn XP retroactively. |
| Replay | Classic best routes appear as a translucent mint ghost. Up to 12 recent qualifying best runs under ten minutes are stored locally at eight samples per second. The ghost follows the main marble only. Reduced motion and the Settings toggle suppress playback. |

[WebGL Vault](../../marble-maze-3d/qa/vault.png) · [Canvas Vault](../../marble-maze-3d/qa/canvas-vault.png) · [Ghost race](../../marble-maze-3d/qa/ghost-race.png) · [Career](../../marble-maze-3d/qa/career.png) · [Android reward](Android-vault-win.png) · [Android shop](Android-prism.png)

## Evidence and limits

- [28 checks](../../marble-maze-3d/qa/vault-unit.log) cover physics, saves, rewards, gates, unlocks and ghost isolation.
- [500 Vault routes](../../marble-maze-3d/qa/trials120vault.json) were solved using tilt input at 120 Hz. One initial solver route exceeded two falls. Level 449 passed with zero falls after docking the second marble first and visiting the near bank before crossing the bridge at [120 Hz](../../marble-maze-3d/qa/trials120vault-449-449.json) and [60 Hz](../../marble-maze-3d/qa/trials60vault-449-449.json). These are headless physics trials, not 500 manual playthroughs.
- [WebGL](../../marble-maze-3d/qa/vault-daily-web.log), [Canvas](../../marble-maze-3d/qa/vault-canvas.log) and [isolated Android WebView](vault-android.txt) covered nine modes, Daily reward and date boundaries, ghost playback, Vault replay protection, XP and cosmetics. QA used isolated saves and simulated dates. The final HUD, Vault-best recording and style refinements were retested in Chrome. [Ghost reload](../../marble-maze-3d/qa/ghost-reload.log)
- [Regression exit codes](../../marble-maze-3d/qa/vault-run.log) include layout, touch, world switching, static offline, portable HTML and stress tests. Audio parameters were checked using tests/mix.mjs without listening. No physical handset testing, public deployment or subjective design rating.
- [Signing](vault-signing.txt) verified v2 and v3. The installed APK matched SHA-256 4d4a71cfa1cfca59b84605cef7a0df47b096aa615bfe6a5fbd22c13d34adfb95. The test-only QA package was removed. The original Unity source remains separate.