# KyColoredCrystal

Recolour the crystal wall with a brush and a colour wheel, and build with more crystal pieces: walls in more sizes and thicknesses, and glass fillers for the vanilla arches.

This mod is inspired by `ColoredCrystalGlass` mod created by `bid`, but it does not contain any code from it.

## Features
- **KY Brush**: paint the vanilla crystal wall (`crystal_wall_1x1`) and every crystal piece of this mod. Colour wheel plus red / green / blue sliders and HEX, opacity (100% is solid) and reflection, with Preview and Save.
- **Many pieces or just one**: choose a colour in F6 and paint piece after piece with Mouse-1, or press Mouse-3 on a piece to design only that one.
- **Replace or Tint**: give a piece the brush colour, or tint the original glass as strong as you like. Tinting again never adds more colour.
- **Eight textures**: Bubbles and Stars (both move), Frosted, Cracked, Chipped, Faceted, Stained crystal and Honeycomb. They are light on dark crystal and dark on bright crystal, and run on over neighbouring pieces.
- **Glow**: crystal can glow a little in its own colour, switched on or off per piece. It is not a light source, so it stays cheap.
- **Copy design**: look at a painted piece and press `V` to take its colour, opacity, reflection, glow and texture into the brush.
- **Set copy**: select placed crystal pieces, carry them as a preview, turn and multiply them, and build them again for their normal cost. Up to 200 pieces per selection and 10 copies at once.
- **17 new crystal walls**: 4, 3, 2, 1, 0.5 and 0.25 m squares in full, half and quarter thickness.
- **Arch fillers**: a glass filler for each of the 8 vanilla arches (Grausten wall, small Grausten pillar, Grausten pillar, stone, black marble, ashwood wall, big ashwood, darkwood), in three thicknesses.
- **Weight bearing**: crystal walls can carry weight like stone walls and be stacked 16 m high, whatever their size or thickness (setting, on by default).
- **Fair refund**: a broken crystal piece returns what was paid when it was built.
- **Admin control**: on a server an admin can stop other players from repainting built pieces, or make the pieces of this mod free for everybody.
- All new pieces are in the hammer's **KY-Items** category; the brush recipe is configurable.

## How to use
- Requires **KydlCore** (installed automatically by the mod manager).
- Craft the KY Brush (2 leather scraps and 2 wood, no crafting station needed) and take it in hand.
- Open the **F6** menu, Brush tab, choose a colour and press Save. Close the menu and left-click the crystal pieces you want to paint.
- Opening F6 with the brush in hand forgets the last colour, so save a new one before you paint again.
- To design a single piece, middle-click it. The menu that opens is only for that piece; its values are forgotten when you close it, and your brush colour stays as it was.
- Build the new pieces from the hammer, category **KY-Items**. They cost crystal, by size and thickness, and need a workbench.

## Controls
With the KY Brush in hand. The most important ones are also shown at the bottom right of the screen.

| Key | What it does |
|-----|--------------|
| Mouse-1 (attack) | Paints the crystal piece you look at with the colour chosen in F6 |
| Mouse-3 (secondary attack) | Opens the menu to design only the piece you look at |
| `V` | Copies the design of the piece you look at into the brush |
| `B` | Switches between painting and set copy |

In set copy:

| Key | What it does |
|-----|--------------|
| Mouse-1 | Selects a piece or takes it out of the selection; builds the set while you carry it |
| `H` | Selects every crystal piece joined to the one you look at |
| `G` | Carries the selection as a preview; press again to go back to selecting |
| Left / Right arrow | Turns the preview by 22.5 degrees |
| Up / Down arrow | One copy more / fewer |
| `U` | Copies side by side or on top of each other |

The keys can be changed in F6, Controls tab. The mouse buttons follow the game's own attack and secondary attack.

### Gamepad
Painting and the menu for one piece use the game's own attack and secondary attack buttons. For everything else hold **LT + LB** and press:

| Button | What it does |
|--------|--------------|
| X | Copies the design of the piece you look at |
| Y | Switches between painting and set copy |
| A | Selects every crystal piece joined to the one you look at |
| B | Carries the selection, or goes back to selecting |
| D-pad left / right | Turns the preview |
| D-pad up / down | One copy more / fewer |
| R3 (right stick) | Copies side by side or on top of each other |

The buttons can be changed in F6, Gamepad controls tab; `None` switches one off. Other KydlDev mods use some of the same buttons: if two of them react to one combo, change one. Gamepad support has not been tested with a real controller yet, so please report anything that feels wrong.

## Configuration
`BepInEx/config/com.kydldev.KyColoredCrystal.cfg`, or the F6 menu:

| Section | Setting | Default | What it does |
|---------|---------|---------|--------------|
| General | Enable Mod | true | Switches the whole mod on / off while playing |
| General | Enable Arch Fillers | true | Shows the arch fillers in the hammer |
| General | Enable Copy-Paste | true | Set copy with the brush |
| General | Enable Textures | true | The brush puts textures on crystal |
| General | Enable Glow | true | The brush can make crystal glow |
| General | Enable Opacity Adjustments | true | The brush changes the opacity |
| General | Enable Reflection Adjustments | true | The brush changes the reflection |
| General | Crystal walls bear weight | true | Crystal walls carry weight like stone walls, up to 16 m high |
| Brush | Colour, Opacity, Reflection, Paint Mode, Tint Strength, Texture, Glow | | The design of the brush, edited on the Brush tab |
| Controls | | see above | Every key of the mod |
| Gamepad controls | | see above | Every gamepad combo of the mod |
| Admin | Players can change designs | true | Off stops other players from repainting built pieces |
| Admin | Free crafting for everybody | false | The walls and arch fillers of this mod cost nothing |
| Admin - KY Brush recipe | Crafting station, Station level, Amount, Resources | none, 1, 1, LeatherScraps:2, Wood:2 | The recipe of the brush |
| DebugLog | Enable | false | Detailed lines in the BepInEx log for bug reports |

The Admin tab is shown only to admins. Edits to the file are picked up while the game runs.

## Multiplayer
**The mod has to be installed on the server** (or on the PC of the player who hosts the world), together with KydlCore.

It is optional for the other players: those without it can still join and see the vanilla crystal wall. The new pieces and the colours are shown only to players who have the mod. Players who have it need the same version as the server.

- **Recommended: everybody who plays near crystal buildings installs the mod.** Without it the new pieces are invisible and can be walked through, and many of them close by can slow the game down.
- **Do not host or play a world without the mod once it has pieces of this mod.** The game then deletes the new pieces near the player for good. Make a backup of the world before you remove the mod.

## Bug reports
Turn on `[DebugLog] Enable`, reproduce the problem, and attach `BepInEx/LogOutput.log`.

---

![KydlDev](https://raw.githubusercontent.com/kydlDev/.github/main/branding/KydlDev-banner-960x240.png)

## Get help and stay in touch
Questions, bug reports, ideas or mod requests? Come say hi in the **KydlDev Discord**: **https://discord.gg/tX2CcTNC4W**
Everyone is welcome, and it is the quickest way to reach me. Source code and issues: https://github.com/kydlDev