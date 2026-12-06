# Charizard AR

A Unity-based Android augmented-reality project featuring a Charizard model. The project is set up for image-tracked AR using AR Foundation and ARCore.

## Features

- Image-tracked AR spawning via `ARTrackedImageSpawner`
- Charizard model, prefab, and animation assets
- Character behavior managed by `CharizardController`
- Android AR configuration with ARCore

## Requirements

- Unity Editor version specified in `ProjectSettings/ProjectVersion.txt`
- Android Build Support for that Unity version, including its SDK, NDK, and OpenJDK modules
- An ARCore-supported Android device for on-device testing

## Open and run

1. Open the project root in Unity Hub and use the Editor version specified in `ProjectSettings/ProjectVersion.txt`.
2. Wait for Unity to import assets and resolve packages.
3. Open `Assets/Scenes/SampleScene.unity`.
4. In Build Profiles, select Android and build the project.
5. Install the build on an ARCore-supported device and grant camera access when prompted.

## Project structure

- `Assets/Scenes/` — Unity scenes
- `Assets/scripts/` — AR tracked-image and Charizard behavior scripts
- `Assets/assests/` — Charizard model, prefab, and animation assets
- `Assets/XR/` — XR and ARCore settings
- `Packages/` — Unity package manifest and lock file
- `ProjectSettings/` — Unity and platform settings

## Steps to Run
Download the apk fileDownload & Install: Tap the downloaded .apk file and enable Allow from this source in Android settings if prompted.

Allow Permissions: Open the app and select While using the app for camera access so AR tracking works.

Scan the Photo: Point your rear camera steadily at the target image in good lighting until Charizard spawns on top of it.

Control Charizard: Use the on-screen joystick to fly and steer Charizard around your space.

Unity's generated folders and local build outputs should not be committed. Keep the Unity assets, `Packages/`, and `ProjectSettings/` files in version control so the project can be opened and rebuilt.
