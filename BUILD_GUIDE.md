# Cinema 1.7.13 — Build Guide for BS 1.42.3

## What was fixed
- `EnvironmentOverridePatch.cs`: `TargetMethod()` in both `StandardLevel` and `MissionLevel`
  patches now finds `Init` by the presence of named parameters rather than by excluding
  `IBeatmapLevelData`. In BS 1.42 (Unity 6) Beat Games removed the non-IBeatmapLevelData
  overload, so the old filter returned null and Harmony failed.
- `manifest.json`: gameVersion bumped to `1.42.3`, version bumped to `1.7.13`
- `BeatSaberCinema.csproj.user`: pre-created pointing to your E: drive install

## Prerequisites
- Visual Studio 2022 (any edition — Community is free)
  - Workload: **.NET desktop development**
- .NET Framework 4.8 developer pack (likely already installed with VS)
- BetterSongList.dll already in your Plugins folder ✅

## Build steps

### 1. Open the solution
Open `BeatSaberCinema.sln` in Visual Studio 2022

### 2. Verify the .csproj.user file
The file `BeatSaberCinema/BeatSaberCinema.csproj.user` is already created with your path:
```
E:\SteamLibrary\steamapps\common\Beat Saber
```
If your install is elsewhere, edit that file.

### 3. Build
- Menu → Build → **Build Solution** (or Ctrl+Shift+B)
- Watch the Output window for errors

### 4. Common build errors and fixes

**Missing BeatSaberPlaylistsLib.dll**
```
Copy from: Beat Saber\Libs\BeatSaberPlaylistsLib.dll
```
If it's not there, this ref can be removed from the .csproj since Cinema's playlist
feature is optional.

**Publicizer errors** (AccessTools can't see private members)
The project uses `Publicize="true"` on references. If that attribute isn't supported,
install the NuGet package: `BepInEx.AssemblyPublicizer.MSBuild`

**Any "type not found" error for a BS class**
That DLL's API changed in 1.42. Note the class name and tell me — it'll be a 5-minute fix.

### 5. Install the output
After a successful build, find the output:
```
BeatSaberCinema\bin\Release\BeatSaberCinema.dll
```
Copy it to:
```
E:\SteamLibrary\steamapps\common\Beat Saber\Plugins\BeatSaberCinema.dll
```
(overwrite the existing one)

The Libs files from the original 1.7.12 zip don't need to be replaced — they're the same.

### 6. Launch and check the log
Launch Beat Saber, then open:
```
E:\SteamLibrary\steamapps\common\Beat Saber\Logs\_latest.log
```
Look for Cinema lines — you should see hardware info and NO Harmony errors.
