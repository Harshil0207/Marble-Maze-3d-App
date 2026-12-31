# Marble Maze 3D 1.9 • Marble customization

Open the steel marble or balance on Home. Tap a card to preview it without spending coins. Drag the sphere or focus it and use arrow keys. Buy & equip spends earned coins once. Equip switches to an owned marble for free. Unequip restores Classic Steel. Select Trails → Signature and claim the free trail for a changing glow matched to the equipped marble. Select None to turn it off. Reduced motion keeps manual rotation and removes automatic spin and gameplay trails.

| Marble | Rarity | Unlock |
|---|---|---|
| Polished Gold | Rare | 75 coins, existing ownership retained |
| Galaxy | Legendary | 260 coins, existing ownership retained |
| Diamond | Epic | 420 coins |
| Crystal | Epic | Star Collector, 30 Classic stars |
| Lava | Legendary | Perfect Balance, 10 Classic levels without falls |

The 13 cards include the original ten IDs. Existing saves keep their purchased skins and trail selection. The extra materials and thumbnails are generated locally. Three.js uses physical materials and environment reflections. The software preview samples a rotating sphere with simulated reflections. Canvas gameplay rotates a cached shaded sprite.

## Test evidence

- [WebGL2](j-web.log) and [Canvas](j-canvas.log) tested on http://127.0.0.1:5197/ in muted temporary profiles. Tests covered inspection, blocked storage rollback, Gold purchase, repeat purchase without duplicate charge, unequip, locked Lava, Diamond purchase, insufficient funds for Galaxy, Signature, reload and free claims with seeded medals. Starting with 500 coins left 5. All five featured skins plus steel produced identical XYZ coordinates and fall counts over 180 scripted physics steps each on Classic level 1 in each renderer.
- [Touch tests](j-touch.log) used Chrome touch emulation, reduced motion, offline reload and offline purchases in both renderers. [29 unit tests](j-test.log) include ten Classic reward events earning both medals, claiming both marbles and restoring a previous Galaxy purchase. [Browser flows](j-browser.log), [input and save round trips](j-interactions.log), [52 layouts](j-layout.log), [portable build](j-portable.log), [map](j-map-web.log), [Living Labyrinth](j-living.log), [world mechanics](j-fields.log) and [Daily, Vault and ghost regressions](j-daily-web.log) all [exited successfully](j-status.log).
- [Compare twelve screenshots](Customization.html) or open [Diamond on the emulator](Jewel-emulator.png). The browser gallery shows the five material previews and Lava during gameplay in each renderer.
- [Signed test APK](../Builds/MarbleMaze-Customization.apk) uses Android version 1.9 code 10, 5,667,194 bytes. [v2 and v3 verification](Jewel-signing.txt). SHA-256 4fc22d254b5899e376acadf31579dadd05ec0729bc29011855b948ccebb677e0.

Tests use isolated progress. No physical phone, sound evaluation, concurrent save writers or complete campaign replay in this release. Startup and first shader compilation on the emulator can be slow.

## Emulator

The [isolated Android WebView](Jewel-android.txt) passed the shop sequence, including rollback, unlock checks, reload, rotation and launching [Lava on level 1](Android-jewel-play.png). Touch gestures were tested in Chrome. The emulator used scripted activation and keyboard rotation. The temporary package was removed and the signed game installed in place with adb install -r. Android reported 1.9 and the installed APK hash matched the build. [Installed game](Jewel-home.png).
