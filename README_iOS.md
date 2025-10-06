# iOS Notes & Mobile Controls (Max Payne 2-like)

This project was updated to include 5 new scenes (placeholders) and mobile touch control scripts suitable for iOS builds.
The scenes are referenced in `Assets/Data/levels.json` with names like `WarehouseScene_iOS`, `RooftopPursuitScene_iOS`, etc.
These are placeholders — create actual Unity scenes with these exact names or rename the entries to match your scenes.

## Mobile controls included (place in a UI Canvas)
- VirtualJoystick (Prefab idea):
  - Background: RectTransform (anchored bottom-left)
  - Handle: RectTransform (child of background)
  - Hook MobileInput.MoveAxis in your PlayerController's Update by reading joystick.GetInput()

- MobileUIButton (Prefab idea):
  - Create UI Buttons for Fire and BulletTime and attach MobileUIButton component.
  - Set ButtonType to Fire or BulletTime accordingly.
  - These buttons set MobileInput.FirePressed and MobileInput.BulletTimePressed for PlayerController to read.

## Suggested PlayerController changes
- In Update(), read movement from `MobileInput.MoveAxis` (if non-zero) or fallback to `Input.GetAxis`.
- For firing, check `MobileInput.FirePressed || InputHelper.GetButton("Fire")`.
- For bullet time, check `MobileInput.BulletTimePressed || InputHelper.GetButton("BulletTime")` and call `BulletTimeAdvanced.Instance` accordingly.

## iOS Build tips
- In Unity Editor: File -> Build Settings -> iOS. Switch Platform to iOS.
- Install required iOS modules for your Unity Editor version (Xcode will be required on Mac to build).
- Player Settings: set package identifier, enable required capabilities, set orientation, etc.
- Input System: this project includes an InputHelper that works with the old Input API and will attempt to detect the new Input System via reflection. No forced change required.

## Art / Prefabs
- Scenes are placeholders. If you want, I can generate simple placeholder scenes with basic geometry and prefabs (cubes, capsules) and sample spawn points for each of the 5 new levels so you can run them directly on iOS simulator/device.
