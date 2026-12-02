# UI Overflow Patches

A BepInEx 5 plugin for Slots & Daggers that fixes UI backgrounds sticking out past their borders.

## Fixes

- The skill check Go button background no longer pokes out of its border at the corners
- The platform the Go button sits on no longer has a background sticking out on the sides or corners
- The enemy health and shield bar background no longer sticks out at the top right corner
- The round damage bonus display background no longer leaves a see-through gap on the right side of its border
- The wheel windows no longer have see-through gaps at some of the outside corners

## Install

1. Install BepInEx 5 into the game folder.
2. Copy `UIOverflowPatches.dll` into `BepInEx/plugins/UIOverflowPatches/`.
3. Launch the game.

## Build

1. Create a `libs/` folder next to the `.csproj` and copy in the Unity, `UnityEngine.UI`, `Unity.TextMeshPro`, and `Assembly-CSharp` DLLs from your game install. BepInEx and Harmony come from the `BepInEx.Core` NuGet package.
2. Run `dotnet build -c Release`. The package is written to `dist/`.
