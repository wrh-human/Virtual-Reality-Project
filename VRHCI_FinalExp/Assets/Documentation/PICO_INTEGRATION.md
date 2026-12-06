# PICO Headset Integration Notes

The runtime now selects the input and camera backend by platform. Windows builds use the mouse and keyboard preview; Android builds instantiate the PICO SDK camera and controller prefabs automatically.

## Already included

- `Assets/PicoMobileSDK`
- `Assets/Plugins`
- Original PICO controller prefabs and API source
- Unity 2019.4 compilation compatibility

## Runtime implementation

1. `Assets/Resources/Pico/Pvr_UnitySDK.prefab` provides the stereo camera.
2. `Assets/Resources/Pico/ControllerManager.prefab` initializes controller tracking.
3. `PicoRuntimeSession` creates both prefabs only on Android.
4. `WorldPointer` uses the PICO `Head` transform for gaze and ray direction.
5. `PlayerView` moves the PICO session root during the two scripted viewpoint changes.
6. The desktop camera and AudioListener are disabled in headset mode.

## Input mapping

The project input surface is intentionally small:

- `WorldPointer.OnPointerStay(deltaTime, pressed)`: trigger or touchpad click.
- `WorldButton.OnPointerClick()`: trigger click confirmation.
- `HelmWheel.Steer(degrees)`: feed horizontal touchpad movement while the wheel is selected.
- `SailLever.OnPointerClick()`: trigger click during the storm step.

`PicoInputBridge` uses:

```csharp
Controller.UPvr_GetKey(1, Pvr_KeyCode.TRIGGER)
Controller.UPvr_GetKey(1, Pvr_KeyCode.APP)
Controller.UPvr_GetTouchPadPosition(1)
Controller.UPvr_VibrateNeo2Controller(...)
```

The calls are isolated in `PicoInputBridge`, so desktop behavior is unchanged.

## Device verification still required

1. Install Android Build Support for Unity 2019.4.
2. Run `VRHCI > Build PICO Android APK`.
3. Confirm the app starts without duplicate Camera or AudioListener warnings.
4. Confirm head tracking, trigger selection, APP-button grabbing, touchpad steering and the final reset flow.
5. Measure frame rate during the storm and reduce rain particles if needed.

## VR overlay HUD

`VrOverlayHud`（`Assets/Scripts/UI/VrOverlayHud.cs`）在 PICO 模式下挂到 EyeCamera 前方 0.55m，镜像屏幕 HUD 的黑场转场、Toast 提示与状态栏——Screen Space Overlay 画布在头显内不可见，转场与提示必须依赖该世界空间覆盖层。`HudController.AttachVrOverlay` 在启动时自动接入。

详细的头显验收步骤与排障表见工程根目录 `HEADSET_ACCEPTANCE.md`。

## Comfort settings

- Do not apply the ship's full roll and pitch to the head camera.
- Keep locomotion on the moving environment or a low-speed navigation root.
- Keep the camera transitions short and fade through black.
- Avoid high-frequency head bob in the storm.
