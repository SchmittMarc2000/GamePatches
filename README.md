# GamePatches

Starting scaffold for a From The Depths mod using Harmony and the game's `GamePlugin` loader.

## What is included

- **Plugin loader entry:** `GamePatchesPlugin : GamePlugin` in `GamePatchesPlugin.cs`. `OnLoad` creates `new Harmony("GamePatches")` and calls `PatchAll()`.
- **Mod manifests:** `plugin.json`, `header.header`, `header.jpg`, and `0Harmony.dll` alongside `GamePatches.dll`.
- **Settings backend:** `GamePatchesConfig : ProfileModule<GamePatchesConfig.InternalData>`; persisted automatically through `ProfileManager.Instance.GetModule<GamePatchesConfig>()`.
- **Options page:** `GamePatchesUi : SuperScreen<GamePatchesConfig>` injected into the Options menu by the Harmony postfix in `OptionsMenuPatch.cs`.
- **Decompiler helper:** `tools/decompile.ps1` wraps `ilspycmd` for listing/decompiling game types. See `AGENTS.md`.

## Build

```powershell
dotnet build GamePatches.csproj
```

Optional overrides:

```powershell
dotnet build GamePatches.csproj -p:GameDir="C:\Program Files (x86)\Steam\steamapps\common\From The Depths\From_The_Depths_Data\Managed" -p:ModDir="C:\path\to\Mods\GamePatches"
```
