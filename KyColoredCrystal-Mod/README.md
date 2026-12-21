# KyColoredCrystal

Recolour the crystal wall with a brush and a colour wheel, and build with more crystal pieces: walls in more sizes and thicknesses, and glass fillers for the vanilla arches.

This mod is inspired by `ColoredCrystalGlass` by `bid`, but it does not contain any code from it.

## Features
- **KY Brush**: paint the vanilla crystal wall (`crystal_wall_1x1`) and every crystal piece of this mod. Colour wheel plus red / green / blue sliders, opacity and reflection, a Preview and a Save button per section.
- **Replace or Tint**: replace a piece's colour, or only move it a step towards the brush colour so strokes build up.
- **Copy colour**: look at a painted piece and press `V` to take its look into the brush.
- **17 new crystal walls**: 4, 3, 2, 1, 0.5 and 0.25 m squares in full, half and quarter thickness.
- **Arch fillers**: a glass filler for each of the 8 vanilla arches (Grausten wall, small Grausten pillar, Grausten pillar, stone, black marble, ashwood wall, big ashwood, darkwood), in three thicknesses.
- **Weight bearing**: crystal walls can carry weight like stone walls (setting, on by default).
- **Admin control**: on a server an admin can stop other players from repainting built pieces.
- All new pieces are in the hammer's **KY-Items** category; the brush recipe is configurable.

## How to use
- Requires **KydlCore** (installed automatically by the mod manager).
- Craft the KY Brush, equip it, look at a crystal piece and press attack. Open the **F6** menu, Brush tab, to choose colour, opacity, reflection and paint mode.
- Build the new pieces from the hammer, category **KY-Items**.

## Configuration
`BepInEx/config/com.kydldev.KyColoredCrystal.cfg`, or the F6 menu:

| Section | Setting | Default | What it does |
|---------|---------|---------|--------------|
| General | Enable Mod | true | Switches the whole mod on / off while playing |
| General | Players can change designs | true | Admins: off stops other players from repainting built pieces |
| General | Crystal walls bear weight | true | Crystal walls carry weight like stone walls |
| General | Brush copy colour key | V | Copies the look of the piece you look at into the brush |
| Brush | Recipe settings | | Crafting station, level, amount and ingredients of the brush |
| DebugLog | Enable | false | Detailed lines in the BepInEx log for bug reports |

Brush colour, opacity, reflection and paint mode are edited on the Brush tab of the F6 menu. Edits to the file are picked up while the game runs.

## Multiplayer
The mod is optional on clients. Players without it can join a server that has it and see the vanilla crystal wall. The new pieces and the colours are shown only to players who have the mod in the same version.

## Bug reports
Turn on `[DebugLog] Enable`, reproduce the problem, and attach `BepInEx/LogOutput.log`.

---

![KydlDev](https://raw.githubusercontent.com/kydlDev/.github/main/branding/KydlDev-banner-960x240.png)

## Get help and stay in touch
Questions, bug reports, ideas or mod requests? Come say hi in the **KydlDev Discord**: **https://discord.gg/tX2CcTNC4W**
Everyone is welcome, and it is the quickest way to reach me. Source code and issues: https://github.com/kydlDev