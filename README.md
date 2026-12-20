# Travel Between Visited Traders

7 Days to Die mod for V3.3, V3.4 and V3.5 that adds a trader dialog option to travel to traders the player has already visited.

Older game versions need an older build: 0.7.11 for 3.0 to 3.2, and the V2.x build on the [Nexus Mods Files tab](https://www.nexusmods.com/7daystodie/mods/10425?tab=files) for 2.x.

## What This Mod Does

- Talking to a trader records that trader as visited for the current save.
- The trader dialog gains a `Travel to a visited trader` option.
- Selecting it shows dynamically generated destinations with trader name, distance, direction, and coordinates.
- Destination screen status is shown in the trader heading, keeping actual selectable actions easier to scan.
- Long destination lists are split into pages so every visited trader remains reachable.
- Known vanilla and Wasteland Mod trader names are displayed cleanly when recognized.
- The destination screen shows the active access mode and explains when no destinations are available.
- Choosing a destination shows a full-screen trader-transport overlay while travel is preparing and in progress, then moves the player to that trader's recorded position.
- Optional distance-based travel costs can be enabled in config. The default cost item is gas, and the dialog shows the configured rate plus the trip cost before travel.
- If the destination area is not loaded yet, the mod briefly prepares travel before teleporting. If the area still is not ready, the teleport is aborted instead of forcing the player into an unsafe destination.
- In multiplayer, the client also warms and refreshes destination visuals around teleport to reduce transparent POI objects after travel.
- Newly recorded visit data is saved in the current save folder as `VisitedTraderTeleportData.json`.
- Server-side visit data is normalized to stable trader keys when possible, reducing duplicate destinations from older position-based records.
- Old TXT/JSON records with compatible raw trader ID variations are matched to the same trader when possible.
- Older `VisitedTraderTeleportVisited.txt` save data remains readable for compatibility.

## Access Modes

Access modes are mainly for multiplayer. Single-player users can keep the default `personal` mode and use the mod much like older versions.

- `personal`
  Only traders visited by that player are available. This is the default mode.
- `party`
  Traders visited by that player or their current party members are available.
- `shared`
  Traders visited by anyone in the active save or server data are available to everyone.

In multiplayer, the server-side setting is authoritative. Clients use the destination list allowed by the server.

The config is loaded from the installed mod folder beside `VisitedTraderTeleport.dll`, so custom folder names still work as long as the `Config` folder is kept with the mod.

## Which Mode Should I Use

- Use `personal` for individual unlocks or normal single-player use.
- Use `party` for co-op groups that should share discoveries only while grouped.
- Use `shared` for server-wide unlocks.

## How To Change The Mode

After installation, edit:

```text
7 Days To Die\Mods\VisitedTraderTeleport\Config\VisitedTraderTeleport.xml
```

Change this value:

```xml
<AccessMode value="personal" />
```

to one of:

```xml
<AccessMode value="personal" />
<AccessMode value="party" />
<AccessMode value="shared" />
```

For multiplayer, change the config on the server. Client-side config does not decide multiplayer behavior.

Restart the affected game process after changing the file:

- Single-player: restart the game.
- Multiplayer server: restart the dedicated server or host process.

## Travel Cost And Transition

Travel is free by default. To charge for travel, edit:

```text
7 Days To Die\Mods\VisitedTraderTeleport\Config\VisitedTraderTeleport.xml
```

Change `TravelCost`:

```xml
<TravelCost enabled="false" item="ammoGasCan" perMeter="0.1" minimum="0" />
```

Useful values:

- `enabled`
  Set to `true` to charge for travel.
- `item`
  Internal item name to consume. The default `ammoGasCan` is vanilla gas.
- `displayName`
  Optional fallback text for custom items that do not have a game localization entry. Vanilla items use the game's localized item name.
- `perMeter`
  Item count charged per meter of straight-line distance. Decimal values are supported, so `0.001` means 1 item per kilometer.
- `minimum`
  Minimum item count for any paid trip.

Older configs that use `perKilometer` still work. If both `perMeter` and `perKilometer` are present, `perMeter` is used. Invalid negative, zero, or extremely large cost values are corrected during config load and logged.

To charge Duke's casino tokens instead of gas, use `casinoCoin`:

```xml
<TravelCost enabled="true" item="casinoCoin" perMeter="1" minimum="0" />
```

The travel transition is enabled by default:

```xml
<TravelTransition enabled="true" durationSeconds="5" sound="suv_startup" soundRepeatSeconds="2" />
```

Set `enabled="false"` to keep travel instant. Leave `sound` empty to disable only the audio. Set `soundRepeatSeconds="0"` to play the configured sound only once. The sound value must match a loaded game audio key; if it cannot be found, the mod writes a warning to the log.

## Travel Confirmation

To avoid an accidental click sending you (and your travel-cost items) somewhere you did not intend, the mod can ask before traveling:

```xml
<Confirmation mode="whenCost" />
```

`mode` options:

- `off`
  Travel immediately when a destination is picked. This is the original behavior.
- `always`
  Always show a `Travel to X?` prompt with Yes/No before moving.
- `whenCost`
  Show the prompt only when the trip actually consumes travel cost items. Free trips stay instant.

The default is `whenCost`. Picking `No` returns to the destination list; `Yes` travels as before. In multiplayer, the server-side setting is authoritative, matching access mode and travel cost behavior.

## Multiplayer Behavior

For multiplayer saves, the server owns trader access:

- When a client talks to a trader, the client reports that visit to the server.
- The server records the visit, applies `personal`, `party`, or `shared`, and returns the allowed destination list.
- The client shows the server's active access mode and travel cost on the destination screen.
- When a client chooses a teleport destination, the server validates that destination again before performing the teleport.
- If travel costs are enabled, the client checks the required item against its own inventory before sending the request, and consumes the item locally once travel begins. This keeps the configured cost in sync with what the player actually sees in the inventory window on dedicated servers.
- `party` mode checks the player's current party when the destination list is requested.

## Existing Users Upgrading From Version 0.2.x Or Older

You do not need to reset your save when upgrading. Existing visited trader data is kept and loaded automatically.

Version `0.2.x` and older saved visited traders in:

```text
VisitedTraderTeleportVisited.txt
```

Version `0.3.0` and newer save new visit ownership in:

```text
VisitedTraderTeleportData.json
```

Upgrade behavior:

- Existing data is not deleted by the upgrade.
- Existing `VisitedTraderTeleportVisited.txt` entries from `0.2.x` or older continue to load after upgrading.
- Those legacy entries are treated as a compatibility-wide shared pool, so already available destinations do not suddenly disappear.
- Legacy entries are not auto-rewritten into the new ownership-aware JSON schema.
- New trader visits after upgrading are written to `VisitedTraderTeleportData.json`.
- The new JSON format keeps trader destination data separate from player ownership, so changing between `personal`, `party`, and `shared` later does not require resetting new-version data.
- If old or duplicate entries are found, the mod may automatically tidy the JSON data on load while keeping player visit ownership linked to the correct trader records.
- Version `0.4.16` and newer normalize duplicate JSON entries caused by older position-based trader keys when the matching trader area can be resolved.
- Version `0.4.17` and newer include local trader position in normalized keys to better support mods with multiple traders in one trader area.
- Version `0.4.18` and newer normalize legacy TXT destinations in memory and de-duplicate destination lists when old TXT and new JSON records refer to the same nearby trader.
- Version `0.4.19` and newer separate trader identity from teleport destination position, so visiting the same trader from slightly different interaction spots no longer creates duplicate destinations.
- Version `0.4.20` and newer abort travel when an unloaded destination still is not ready after preparation, with clearer server logs for diagnosis.
- Version `0.4.21` and newer merge same-name destinations in the same trader area while still keeping different named traders in that area separate.
- Version `0.4.22` and newer add friendly name mappings for Wasteland Mod traders Gene, Johnny, and Rad Cat.
- Version `0.4.24` and newer also match compatible raw/internal trader ID variations and reuse existing matching records when recording visits, further reducing duplicate destinations from older data.
- Version `0.4.25` and newer load `VisitedTraderTeleport.xml` from the actual installed mod folder, so access mode settings work even if the folder is renamed.
- Version `0.4.26` and newer add paging controls for long destination lists.
- Version `0.5.3` and newer support `perMeter` travel cost tuning while still reading older `perKilometer` configs.
- Before automatic JSON normalization, a one-time backup is created as `VisitedTraderTeleportData.before-0.4.16.json`.

If you want extra safety before upgrading a server, stop the server and copy `VisitedTraderTeleportData.json` and `VisitedTraderTeleportVisited.txt` from the save folder first.

For dedicated-server migration, legacy data is read from the machine that owns the active save. Old TXT files that exist only on former clients are not transferred automatically.

## New Users Starting Fresh

If this is your first install:

- There is no legacy migration step.
- The default mode is `personal`.
- New trader visits are recorded in `VisitedTraderTeleportData.json`.
- You can switch to `party` or `shared` later without resetting new-version data.

## Build

Reference DLLs and vanilla config copies are expected under `refs/`.

```powershell
dotnet build src\VisitedTraderTeleport\VisitedTraderTeleport.csproj -c Release
```

The build copies `VisitedTraderTeleport.dll` into `mod\VisitedTraderTeleport`.
It also creates a versioned package under `dist\`, for example `VisitedTraderTeleport-0.4.2.zip`.
The package contains a top-level `VisitedTraderTeleport` folder ready to extract into the game's `Mods` directory.

For the Linux-orchestrated workflow that invokes compilation on a Windows game host over SSH, see [Windows builds initiated from Linux](docs/WindowsSshBuild.md).

Update `CHANGELOG.md` whenever behavior, packaging, or project-facing workflow changes. The build copies it into the packaged mod as `Changelog.txt`.

Why the mod is shaped the way it is - which features were deliberately not shipped, and what the
netcode forces - is recorded in [Decisions](docs/Decisions.md). Read it before adding anything that
needs a new net package.

## Install

For normal users, download the versioned ZIP from GitHub Releases and extract the `VisitedTraderTeleport` folder to the game's `Mods` directory:

```text
7 Days To Die\Mods\VisitedTraderTeleport
```

The mod requires the vanilla `0_TFP_Harmony` mod that ships with current 7 Days to Die versions.

For multiplayer, install this mod on both the server and every client. The server owns multiplayer visit records and access decisions, while each client needs the dialog/UI patch and the network request handling.

Anti-cheat should be disabled for this DLL mod.

## License

This project is licensed under the MIT License. It does not include or license any 7 Days to Die game assets. 7 Days to Die is property of The Fun Pimps.
