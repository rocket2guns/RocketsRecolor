# Rocket's Recoloring

A RimWorld 1.6 and 1.7 mod that adds a **recolor clothing** work order to crafting spots and tailoring benches. Pawns haul existing clothing and one dye to the bench, then recolor the clothing to the colour chosen on the bill.

## What you get in-game

- **Recolor bill**: add "recolor clothing" at a crafting spot, hand tailoring bench or electric tailoring bench. The ingredient filter picks which apparel is eligible; dye is a fixed cost and is hidden from the filter.
- **Colour on the bill**: the bill's config dialog shows a colour swatch and its hex code. Clicking the swatch opens a menu with:
  - **Select...**: a colour dialog with RGB sliders, hex and decimal entry, and a grid of the standard colours.
  - **Random**: every item completed by the bill gets a newly rolled colour.
  - **Favorite**: each colonist's favourite colour.
  - **Ideoligion**: each ideoligion's apparel colour (hidden in classic mode).
  - **Saved Colors**: the Craft With Color palette, when that mod is active.
- **No wasted work**: clothing that is already the chosen colour is not picked up by the bill.

## Dependencies

- [Harmony](https://steamcommunity.com/sharedfiles/filedetails/?id=2009463077)
- [Float Sub-Menus](https://steamcommunity.com/sharedfiles/filedetails/?id=2864015430)
- [Craft with Color](https://steamcommunity.com/sharedfiles/filedetails/?id=2795998250) (optional): when active, the colour dialog shows and edits its saved colours. It is found by type name at startup, so it is not a compile-time reference.

## Project layout

```
About/              Mod metadata.
LoadFolders.xml     Maps each game version to its folder.
1.6/                Defs for RimWorld 1.6; its Assemblies folder holds the frozen 1.6 DLL.
1.7/                Defs for RimWorld 1.7; build output goes to its Assemblies folder.
Source/             C# source (csproj + .cs files).
```

Built DLLs are not tracked in git.

## Building from source

1. Open `Source/RocketsRecolor.csproj` in Rider or Visual Studio. Requires the .NET 10 SDK.
2. Game and Harmony references restore from NuGet (`Krafs.Rimworld.Ref`, `Lib.Harmony.Ref`).
3. Float Sub-Menus is referenced from its Steam Workshop folder. If yours is elsewhere, pass `-p:FloatSubMenuDir=<path to its 1.7\Assemblies>`.
4. Build. Output goes to `1.7/Assemblies/`.

The source no longer builds for 1.6.
