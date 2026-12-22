# UnitySlotGame

2D slot machine assignment built in **Unity 6.7 LTS** for the Underpin Services / Underpin Technology Unity Developer Intern assessment.

## Playable Build
- **Direct Browser Play (Unity Play):** https://play.unity.com/en/games/da75e442-5f13-4b08-8a9f-368476ad092c/build1
- **GitHub Releases:** Uncompressed WebGL archive (`.gz`) uploaded under Releases for offline/local inspection.

## Gameplay & Controls
- **Spin:** Click **SpinButton** (Raycast Target enabled).
- **Economy:** Starts with **500 credits** and deducts **50 credits** per spin (`SlotGameManager.cs`).
- **Reels & Payouts:** 3 reels (`ReelController.cs`) with staggered stop delays (`0.8s`, `1.25s`, `1.7s`) using `SymbolData.cs` entries (7, Cherry, Bell). Matching all 3 symbols awards `betAmount * payoutMultiplier`.
- **Audio:** SFX wired on `Gamemanager` (`AudioSource` + clips in `Assets/Scenes/Sounds/`: `spin`, `stop`, `win`, `lose`).

## Project Structure
- `Assets/Scenes/SampleScene.unity` — Main 2D cabinet, UI, reels, and `Gamemanager` setup
- `Assets/Scenes/Scripts/` — `SlotGameManager.cs`, `ReelController.cs`, `SymbolData.cs`
- `Assets/Scenes/Sounds/` — Spin, stop, win, and lose audio clips
- `ProjectSettings/` — Build profile and project configuration

## Notes & Simplifications
- **Lever animation:** The two-frame lever toggle is wired in `SlotGameManager.cs`, currently locked to a single sprite frame (`slot-machine2_0`) to avoid visual overlap/stretching on the cabinet under deadline pressure.
- **WebGL build:** Exported locally using the **Web - Desktop - Release** build profile with **Compression Format: Disabled** (kept out of Git to avoid bloating `main`; attached as a `.gz` archive under Releases, plus hosted on Unity Play).

## Running the WebGL Build Locally
Double-clicking `index.html` is usually blocked by browser security policies. Serve the extracted folder over HTTP:

```bash
cd Builds/Build1
python3 -m http.server 8000
