# Universal Game OSC Integration Schema Guide

BodyWalkVR supports real-time motion streaming to third-party games, simulations, and virtual environments via the **Open Sound Control (OSC)** protocol over UDP. 

To ensure the game developer's integration is **universal** (compatible with not only BodyWalkVR, but any locomotion/treadmill driver supporting VRChat standard inputs), the SDK defines two message schemas:
1. **Universal VRChat Compatible Schema:** (Recommended for maximum hardware compatibility)
2. **BodyWalkVR Extended High-Fidelity Schema:** (For precise crouch, speed percentage, and advanced tracking)

---

## ⚙️ UDP Configuration

By default, locomotion software broadcasts OSC messages to:
- **Default IP:** `127.0.0.1` (localhost)
- **Default Port:** `9000` (Matches VRChat OSC port; customizable in user settings)

Ensure your game client opens a UDP listener socket on the matching port to receive incoming message bundles.

---

## 📊 OSC Schema Specification

### 1. Universal VRChat Compatible Schema (Recommended)
This schema maps directly to VRChat's input system, allowing the game to work out-of-the-box with any standard VR locomotion software or treadmill:

| OSC Address | Argument Type | Description |
|---|---|---|
| `/input/Horizontal` | `float` (range `-1.0` to `1.0`) | Left/Right strafe speed. |
| `/input/Vertical` | `float` (range `-1.0` to `1.0`) | Forward/Backward speed (positive is forward). |
| `/input/Jump` | `int32` (0 or 1) or `bool` | Jump trigger (1/true starts jump). |
| `/input/Crouch` | `int32` (0 or 1) or `bool` | Crouch trigger (1/true starts crouch). |
| `/input/Run` | `int32` (0 or 1) or `bool` | Run modifier (1/true maps to running speed). |

---

### 2. BodyWalkVR Extended High-Fidelity Schema
For games that require precise analog tracking (e.g. continuous crouching depth, fine speed scaling):

| OSC Address | Argument Type | Description |
|---|---|---|
| `/bodywalkvr/motion/speed` | `float` (range `0.0` to `1.0`) | Relative velocity magnitude (walking/running speed %). |
| `/bodywalkvr/motion/direction` | `float array: [x, y]` | Normalized 2D movement vector (x: strafe, y: forward/backward). |
| `/bodywalkvr/motion/jump` | `bool` or `int32` | Trigger dispatching `true`/`1` on jump event. |
| `/bodywalkvr/motion/crouch` | `float` (value in cm) | Head offset from calibrated height (negative cm displacement). |

---

## 📁 Engine Starter Templates

Pre-written script templates supporting **both** schemas out-of-the-box are located in this repository:
- **Unity (C# UDP Script):** [templates/unity/BodyWalkVROSCReceiver.cs](templates/unity/BodyWalkVROSCReceiver.cs)
- **Unreal Engine (Integration Guide):** [templates/unreal/UnrealOSCIntegration.md](templates/unreal/UnrealOSCIntegration.md)
- **Godot (GDScript Addon):** [templates/godot/bodywalkvr_osc_receiver.gd](templates/godot/bodywalkvr_osc_receiver.gd)
