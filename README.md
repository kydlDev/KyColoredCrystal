# KyColoredCrystal

Recolor and retexture crystal walls with a brush and colour wheel. Adds crystal pieces in more sizes, thicknesses and arch fillers, plus copy-and-place for sets of pieces.

This mod is inspired by `ColoredCrystalGlass` mod created by `bid`, but it does not contain any code from it.

**Status: in development, nothing is playable yet.**

## Planned features
- Tint or fully recolor the vanilla crystal wall (`crystal_wall_1x1`) and every piece this mod adds.
- New crystal pieces: arch fillers for the vanilla stone, grausten, black marble, ashwood and darkwood arches; wall sizes 4x4, 3x3, 2x2, 0.5x0.5 and 0.25x0.25 m; 25% and 50% thickness variants.
- A brush item, a colour wheel, copying a colour from one piece to many, and extra textures per piece.
- Copy, multiply and place sets of pieces with snapping to existing structures.
- Structural support like the stone wall, switchable off in the config.

## How to use
- Requires **KydlCore** (installed automatically by the mod manager).
- Build pieces of this mod are in the hammer's **KY-Items** category.

## Configuration
`BepInEx/config/com.kydldev.KyColoredCrystal.cfg` (or the in-game config manager):

| Section | Setting | Default | What it does |
|---------|---------|---------|--------------|
| General | Enable Mod | true | Switches the whole mod on / off while playing |
| DebugLog | Enable | false | Detailed lines in the BepInEx log for bug reports |
| General | Enable <Category> (one per functionality) | true | Switches that one functionality on / off (only when the mod has several; delete this row otherwise) |

Edits to the file are picked up while the game runs.

## Multiplayer
The mod is designed so that players without it can join a server that has it and use the vanilla crystal wall (not yet verified in game). Pieces and colours added by this mod are shown only to players who have the mod (same version on both sides).

## Bug reports
Turn on `[DebugLog] Enable`, reproduce the problem, and attach `BepInEx/LogOutput.log`.

---

![KydlDev](https://raw.githubusercontent.com/kydlDev/.github/main/branding/KydlDev-banner-960x240.png)

## Get help and stay in touch
Questions, bug reports, ideas or mod requests? Come say hi in the **KydlDev Discord**: **https://discord.gg/tX2CcTNC4W**
Everyone is welcome, and it is the quickest way to reach me. Source code and issues: https://github.com/kydlDev
