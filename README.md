# StS2 Map Legend Count

A tiny **Slay the Spire 2** mod that adds a **count** to each icon in the map legend — so you can see, at a glance, how many rooms of each type the current act map holds.

> `Enemy ×25`, `Elite ×25`, `Merchant ×1`, `Rest ×5`, `Treasure ×7`, `Unknown ×4` …

[한국어 README](README.ko.md)

![Map legend with per-type counts](docs/screenshot.png)

---

## What it does

Whenever an act map is (re)built, the mod counts the map's nodes by type and appends the total to the matching legend entry's label. Nothing else changes — it's a pure, read-only display overlay.

The legend covers the six room types the game lists:

| Legend entry | Counts |
|---|---|
| Unknown `?` | mystery / event tiles |
| Merchant | shops |
| Treasure | fixed relic rooms |
| Rest | campfires |
| Enemy | normal monsters |
| Elite | elites |

The **boss** and your **starting node** have no legend entry, so they're intentionally not counted.

Pairs nicely with theming mods like [Concept Maps] and [Random Map] — e.g. an *Elite Gauntlet* map instantly shows `Elite ×25`.

## Why

The legend tells you *which* icons exist; it never tells you *how many*. That number is exactly what you want when deciding whether a given act is elite-heavy, shop-rich, or rest-starved — information you'd otherwise get only by squinting at the whole map and counting by hand.

## Notes

- **Display only.** Room types, contents, RNG, and multiplayer sync are never touched — the mod only rewrites the legend's text labels on your own screen.
- Safe alongside other map mods (it reads the final map after they've shaped it).
- Localization-aware: the type name is pulled from the game's own strings in your language, with `×N` appended.

## Installation

1. Download the latest `Sts2MapLegendCount-vX.Y.Z.zip` from [GitHub Releases](../../releases) (or the Steam Workshop page).
2. Extract the `Sts2MapLegendCount/` folder into `<Slay the Spire 2 install>/mods/` so you end up with:
   ```
   <Slay the Spire 2>/mods/Sts2MapLegendCount/Sts2MapLegendCount.dll
   <Slay the Spire 2>/mods/Sts2MapLegendCount/Sts2MapLegendCount.json
   ```
3. Launch the game and open the map.

## Building from source

Requirements: .NET SDK 9.0, Godot.NET.Sdk 4.5.1 (auto-resolved), a local Slay the Spire 2 install (auto-detected).

```sh
dotnet build Sts2MapLegendCount.csproj -c Release
```

The build copies `Sts2MapLegendCount.dll` and `Sts2MapLegendCount.json` into `<sts2>/mods/Sts2MapLegendCount/`.

## Configuration

- **Disable the mod:** set `STS2_LEGEND_COUNT_DISABLED=1` before launching.

## How it works

A single Harmony postfix on `NMapScreen.SetMap` (called once per act with the freshly built `ActMap`) counts `map.GetAllMapPoints()` by `PointType`, then walks the legend items under `MapLegend/LegendItems` and rewrites each `NMapLegendItem`'s label from the game's own `LocString` plus `  ×<count>`. Rebuilding from the localized source each act keeps it idempotent (counts never stack up).

## Credits

- **MegaCrit** — for Slay the Spire 2.
- **HarmonyX** — runtime patching library (bundled with the game; not redistributed here).

## License

[MIT](LICENSE).

[Concept Maps]: https://github.com/ing-gom/sts2-concept-map
[Random Map]: https://github.com/ing-gom/sts2-random-map
