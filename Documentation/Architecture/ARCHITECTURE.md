# Architecture

```mermaid
graph LR
  Editor[PirateCove.Editor] --> Game[PirateCove.Game]
  Game --> Core[PirateCove.Core]
  Game --> Tweens[Framework.Animation]
  Core --> SlotKit[SlotKit.Core]
  Game --> SlotKit
```

- A spin is decided in `SpinFlow` before anything moves. `MachineView` turns the reels to those stops, and `WinPresenter` shows the win that was already paid.
- Each reel has six symbol views that circle a drum and swap meshes, so spinning creates no objects.
- Two texture atlases cover every model, so most of the scene shares two materials.
- The sky, sea and ship are one rendered picture; gold and steel reflect a small rendered light map.
- **Not used:** DI, Addressables, networking, URP. The test does not need them.
- Outcomes are decided on the device. Real-money play would need a server and legal review.
