# Pirate Cove

A 3D slot game: a ship-timber machine on a heap of gold, with reels that really turn and treasure chests that open. Playable test, single player, play credits only.

- Unity 6000.3.10f1, Built-in render pipeline, uGUI with TextMeshPro. Landscape.
- Open `Assets/_Project/Scenes/PirateCove.unity` and press Play.
- SPIN button or space bar spins. Pressing it during a win skips the show and spins again. In the Editor and development builds, **C** forces a chest win.

## Where things are

| Folder | Holds |
| --- | --- |
| `Assets/_Project/Code/SlotKit` | Slot rules, copied from Royal Vault without its MathLab |
| `Assets/_Project/Code/Core` | This machine's strips, pays and reel maths (plain C#) |
| `Assets/_Project/Code/Game` | Reels, button, wins, camera and HUD |
| `Assets/_Project/Code/Editor` | **Pirate Cove > Build Everything**: import settings, materials, prefab and scene |
| `Assets/_Project/Tests` | EditMode and PlayMode tests |
| `Tools/Blender` | Scripts that make the models and textures |

The tween engine comes from `~/Developer/Unity/UnityFramework` through a `file:` reference in `Packages/manifest.json`.

## Rebuild the art

From `Tools/Blender`, then run **Pirate Cove > Build Everything** in Unity:

```bash
LOD=0.45 /Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup -P game_models.py
/Applications/Blender.app/Contents/MacOS/Blender -b --factory-startup -P backdrop.py
```

## Tests

Run in the Test Runner window, or in batch mode with `-runTests -testPlatform EditMode` (or `PlayMode`). Set `PIRATECOVE_SHOTS` to an existing folder to save pictures from the PlayMode run.
