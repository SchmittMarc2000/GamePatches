# Agent notes — GamePatches

## Environment

- Game Managed DLLs: `D:\SteamLibrary\steamapps\common\From The Depths\From_The_Depths_Data\Managed`
  - Override with `-p:GameDir=...` on build or `$env:FTD_MANAGED=...` for the decompile script.
- Mod deploy folder: `C:\Users\Admin\AppData\LocalLow\Brilliant Skies\From_The_Depths\Mods\GamePatches`
  - Override with `-p:ModDir=...`.
- Decompiler: `ilspycmd` is installed globally (`C:\Users\Admin\.dotnet\tools\ilspycmd.cmd`).
  Install/update with `dotnet tool install -g ilspycmd` if missing.

## Reading decompiled game code

Use the wrapper `tools\decompile.ps1`:

```powershell
# Find types in an assembly
.\tools\decompile.ps1 -Dll Ftd.dll -Find Blueprint
.\tools\decompile.ps1 -Dll Ftd.dll -Kind e -Find FactionController

# Decompile a single type
.\tools\decompile.ps1 -Dll Ftd.dll -Type Blueprint
.\tools\decompile.ps1 -Dll Ftd.dll -Type WorldSpecificationFactionDesign -Il

# Dump a whole assembly (keep Decompiled/ out of git)
.\tools\decompile.ps1 -Dll Ftd.dll -ProjectOut .\Decompiled\Ftd
```

Useful assemblies:

- `Ftd.dll` — gameplay types, blueprints, blocks, UI, options, menus.
- `Modding.dll` — `GamePlugin`, `Configured`, mod containers, item definitions.
- `Core.dll` — logging, networking, timing, types.
- `PlayerProfiles.dll` — `ProfileModule<T>`, `ProfileManager`.
- `Ui.dll` — `SuperScreen<T>`, `OptionsMenuUi`, console UI interpretter widgets.
- `Common.dll`, `DataManagement.dll`, `Localisation.dll`, `NetInfrastructure.dll`, `UnityEngine*.dll` as needed.

PowerShell tip: if `ilspycmd` output is large, filter it:

```powershell
.\tools\decompile.ps1 -Dll Ftd.dll -Type Block | Select-String -Pattern 'Item|Structural|Armour' -Context 2,3
```

Do not commit decompiled game source (`Decompiled/` is gitignored).

## Project layout

- `GamePatchesPlugin.cs` — `GamePlugin` entry point (`OnLoad` registers Harmony patches).
- `GamePatchesConfig.cs` — `ProfileModule<InternalData>` settings backend, persisted in the player profile.
- `GamePatchesUi.cs` — options menu screen (`SuperScreen<GamePatchesConfig>`).
- `OptionsMenuPatch.cs` — Harmony postfix injecting the screen into `OptionsMenuUi`.
- `0Harmony.dll`, `plugin.json`, `header.header`, `header.jpg` — runtime/mod-loader files copied alongside the built DLL.

## Build & deploy

```powershell
dotnet build GamePatches.csproj
```

The post-build target copies `GamePatches.dll`, `0Harmony.dll`, and the manifest files into the game's `Mods\GamePatches` folder. If the game is running, the copy may be locked; compilation still succeeds and post-build copy errors are ignored so you can deploy after closing the game.
