# Marble Maze 3D privacy policy draft
Effective date [date] • Developer [legal name] • Contact [email]

Marble Maze 3D is designed for offline play. You can play without creating an account. Your level scores, earned coins, unlocked finishes, puzzle streaks and settings stay in the app’s private storage on your device. You can erase progress by choosing Reset progress and confirming, or by clearing app data in Android Settings.

If you choose motion controls, the game uses gravity or acceleration readings on your phone to steer the marble. It does not save a motion history or send these readings to us. You can switch back to drag controls at any time. Vibration can also be turned off.

We do not operate a game server, show ads, sell data or add tracking to the game. Your operating system and app store may separately process device, backup and crash information under their own policies. If you contact support, we receive information you choose to send and use it to respond. [Add support retention and deletion procedure.]

For privacy questions contact [developer contact]. Publish a publicly accessible HTTPS version before completing the Play listing.

## Internal data safety worksheet — remove before publishing
| Source | Local handling | Release checks |
|---|---|---|
| Progress, scores and settings | Application.persistentDataPath/progress.json plus temporary and backup files | Reset and clear-data behaviour, retention, Android device transfer |
| UTC clock | Local daily board and streak | No location or calendar permission |
| Gravity, accelerometer, touch | Transient input only | Optional sensors, absent hardware and background suspension |
| Vibration, audio | On-device effects | Verify VIBRATE, no microphone |
| Frame timings and device model | Local frames.csv in diagnostic players only | Verify code excluded from release and development data removed from test phones |
| SDKs | Unity engine, URP, uGUI/TMP and Input System. Test Framework excluded from player tests in release | Inspect final Gradle dependencies, Unity services configuration, merged manifest, network traffic and crash reporting |

The Android postprocessor requests allowBackup=false. Verify the final launcher manifest, manufacturer device migration and cloud backup behaviour. Do not make a guaranteed no-backup claim. No external collection or sharing is intended by the game logic. An actual build audit is required before answering Play Data safety questions. Exclude app signing and test artifacts from public distribution.