# Pirate Cove

3D slot game prototype. The shared standard in `~/Documents/Unity/CLAUDE.md` applies.

- Unity 6000.3.10f1, Built-in pipeline, uGUI + TextMeshPro, old Input Manager, landscape.
- `SlotKit.Core` decides every outcome; the 3D views only show it. Never change strips or pays in a visual task.
- `GameBootstrap` is the composition root. References are serialized; runtime code never looks things up.
- The scene, prefab and materials are generated: change `PirateCoveBuilder`, not the scene. Models and textures come from `Tools/Blender`.
- Animation goes through `TweenRunner` (the framework's built-in engine).
- `SlotKit` is a copy of Royal Vault's. Keep it unmodified so the two can be shared later.
- `ForceChestWin` is a testing aid and must stay out of release builds.
- Allman braces, one statement per line, full names; `CodingStandardsTests` enforces them.
