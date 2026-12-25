# GamePanelHUD — SPT 5.0 port

A community port of [kmyuhkyuk's GamePanelHUD](https://github.com/kmyuhkyuk/GamePanelHUD),
adapted to **SPT 5.0** (IL2CPP client, BepInEx 6). It needs
[KmyTarkovApi 3.0.0](https://github.com/Hazeofdream/KmyTarkovApi/tree/spt-5.0-port), the 5.0 port of its library.

Upstream last published **GamePanelHUD 3.4.0** for SPT 4.0. No 4.1 or 5.0 build has ever been released upstream.
The last version for SPT 4.1.6 is **4.0.3**, commit `9e917aa`.

> If you are reading `master` and see `ToolsVersion 15.0` / `net472` project files,
> you are looking at upstream's 4.0 code, not this port.

---

## Modules

| Project | Ships as | Shows |
|---|---|---|
| `GamePanelHUDCore` | `core\GamePanelHUDCore.dll` | Nothing itself, the other modules need it |
| `GamePanelHUDCompass` | `GamePanelHUDCompass.dll` | Compass with shots, exits, quest locations and airdrops |
| `GamePanelHUDGrenade` | `GamePanelHUDGrenade.dll` | Grenades you carry, by type |
| `GamePanelHUDHealth` | `GamePanelHUDHealth.dll` | Health, hydration and energy with their rates |
| `GamePanelHUDHit` | `GamePanelHUDHit.dll` | Hit marker, damage and armor damage |
| `GamePanelHUDKill` | `GamePanelHUDKill.dll` | Kill feed and experience |
| `GamePanelHUDWeapon` | `GamePanelHUDWeapon.dll` | Ammo, fire mode and weapon name |

`Build/`, `GamePanelHUDMap/` and `GamePanelHUDDebug/` are kept from upstream but are **not** part of
`GamePanelHUD.sln`: they are still `ToolsVersion 15.0` / `net472` projects (upstream's packer and two dev tools)
and produce nothing that ships.

---

## How to build

### 1. Requirements

| Tool | Version |
|---|---|
| .NET SDK | 10.0 or newer |
| SPT | **5.0.x** client, started once so BepInEx has generated `BepInEx\interop` |
| KmyTarkovApi | **3.0.0**, installed in that client or built in a `KmyTarkovApi` folder next to this repository |

The projects reference the assemblies directly in your SPT folder. Nothing is copied into the
repository, and none of those assemblies may be redistributed.

### 2. Build

```powershell
dotnet build GamePanelHUD.sln -c Release -p:SPTPath="C:\SPT"
```

If KmyTarkovApi is somewhere else, add `-p:KmyTarkovApiPath="<folder with its DLLs>"`.

Output: `bin\Release\BepInEx\plugins\GamePanelHUD\`, laid out like the installed mod, and the same packed as
`kmyuhkyuk-GamePanelHUD.zip` next to `GamePanelHUD.sln`. `Package/Package.csproj` packs it.

### 3. Install

Extract the zip into the SPT folder. It puts these into `BepInEx\plugins\GamePanelHUD`:

| File | From |
|---|---|
| `core\GamePanelHUDCore.dll` | `GamePanelHUDCore` |
| The six other DLLs | Their projects |
| `bundles\*.bundle` | `Build\bundles\` |
| `localized\<module>\*.json` | `Build\localized\` |

Remove the DLLs of a 4.x install first, they don't load in SPT 5.0. Earlier 5.0 builds put the same files directly into
`BepInEx\plugins`, remove those too, otherwise the mod is installed twice.

The bundles of the 4.x releases don't work in SPT 5.0 either. `Build\bundles` has the converted ones, made with
`python tools/convert-bundles.py <folder with the 4.1 bundles> <output folder>`. The script only changes the assembly
name of the mod's scripts, the art is upstream's.

---

## What this port changes

| Area | Change |
|---|---|
| Target framework | `netstandard2.1` → `net10.0`; plugins are `BasePlugin` with `Load()` |
| Plugin GUIDs | `com.dustinmoon78.*` (4.x) → `com.kmyuhkyuk.*`. BepInEx names the settings files after them, so settings from 4.x are not carried over |
| Dependencies | KmyTarkovApi `>=3.0.0`, `com.sptushonka.core` `~5.0.0` |
| HUD components | Injected into il2cpp, the asset bundles are converted to find them |
| Patches and hooks | The hit marker's IL patch is a normal postfix now, game methods have no IL in 5.0 |
| Compass | Quest conditions can name several zones in 5.0, each one gets a marker |
| Weapon | Reads the first layer of the weapon animators, 5.0 removed the empty one in front of it |
| VisitAPI zones | Parsed with `System.Text.Json`, the game's Newtonsoft.Json can't read into .NET objects |

`tools/collect-refs.ps1` belongs to the 4.1 build and is no longer used.

### VisitAPI story-zone markers

If VisitAPI (`com.sora.visitapi`) is installed, its story quests place objectives at coordinates defined by content
packs. The Compass module reads those zones and draws them as static markers, using the quest's trader avatar as
the icon:

| File | Role |
|---|---|
| `GamePanelHUDCompass/VisitApi/VisitZone.cs` | Parses `{ data: [...] }` from the server; field names follow `VisitAPI.Native.QuestZones` |
| `GamePanelHUDCompass/VisitApi/VisitZoneClient.cs` | `POST /visitapi/zones` on a background thread, cached |
| `GamePanelHUDCompass/VisitApi/VisitZoneStaticBuilder.cs` | Matches quest condition zones → zone → `StaticModel` |
| `GamePanelHUDCompass/Controllers/CompassStaticHUDController.cs` | Refresh loop, 5 s throttle |

It is a soft dependency: without the VisitAPI client plugin no request is sent, and the
other markers are unaffected. The toggle is under *Quest Display Settings* in the mod settings.
In 5.0 this part has only been tested with made-up zones, not with a VisitAPI server.

---

## License and attribution

Upstream GamePanelHUD is **CC BY-NC-ND 4.0**; KmyTarkovApi is **GPL-3.0**.
This repository is a fork; the original `LICENSE` is kept unchanged.

The 4.1 port was submitted upstream as pull requests
[kmyuhkyuk/GamePanelHUD#6](https://github.com/kmyuhkyuk/GamePanelHUD/pull/6) and
[kmyuhkyuk/KmyTarkovApi#3](https://github.com/kmyuhkyuk/KmyTarkovApi/pull/3) and merged
on 2026-09-06 without review comments; the follow-up fix
[#11](https://github.com/kmyuhkyuk/GamePanelHUD/pull/11) was merged on 2026-11-14.
No upstream 4.1 release has followed.

If the original author wants this distribution taken down or moved, open an issue here
and it will be handled.
