# BodyWalkVR Unity SDK Template

This folder contains a lightweight, zero-dependency integration for Unity games to support physical locomotion via BodyWalkVR (or any other standard OSC tracker like SlimeVR).

## Features
- **Zero Dependencies**: Does not require bulky third-party OSC libraries. Uses standard C# `System.Net.Sockets.UdpClient`.
- **Plug and Play**: Drop the scripts onto a player object and it instantly works.
- **VR Ready**: Calculates movement direction relative to the VR headset (Camera).

## Files
1. `BodyWalkOSCReceiver.cs` - A background UDP listener that parses OSC packets on port 9000 and exposes `Vertical`, `Horizontal`, and `Jump` values.
2. `BodyWalkCharacterController.cs` - An example implementation showing how to read those values and move a standard Unity `CharacterController`.

## Setup Instructions

1. Copy both `.cs` scripts into your Unity project's `Assets/Scripts` folder.
2. Ensure your Player object has a standard Unity `CharacterController` component attached.
3. Attach both `BodyWalkOSCReceiver` and `BodyWalkCharacterController` to your Player object.
4. In the Inspector for `BodyWalkCharacterController`, drag your VR Camera (or Main Camera) into the `Head Transform` field.
5. Hit Play!

If BodyWalkVR (or any VRChat-compatible OSC emulator) is sending data on port `9000`, your character will now walk and jump based on physical movement.
